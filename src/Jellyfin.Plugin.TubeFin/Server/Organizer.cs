using Jellyfin.Plugin.TubeFin.Core;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.TubeFin.Server;

public sealed record RunResult(DateTime Finished, string Action, int Changed, int Videos, IReadOnlyList<string> Errors);

/// <summary>Runs one operation at a time: preview, organize or restore.</summary>
public sealed class Organizer(LibraryReader reader, CollectionWriter collections, StateStore store, ILibraryManager library, ILogger<Organizer> logger)
{
    private const int BatchSize = 200;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public bool Running => _lock.CurrentCount == 0;

    /// <summary>Gets a value indicating whether a library scan is running: its refreshes would overwrite the changes.</summary>
    public bool Scanning => library.IsScanRunning;

    public double Progress { get; private set; }

    public RunResult? LastResult { get; private set; }

    private static PluginConfiguration Options => Plugin.Instance!.Configuration;

    public async Task<Plan> Preview(PluginConfiguration options, CancellationToken cancellationToken)
    {
        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return Planner.Build(reader.Read(options), store.Load(), options);
        }
        finally
        {
            _lock.Release();
        }
    }

    public Task Organize(IProgress<double>? progress, CancellationToken cancellationToken)
        => Run("organize", progress, OrganizeCore, cancellationToken);

    public Task Restore(CancellationToken cancellationToken)
        => Run("restore", null, RestoreCore, cancellationToken);

    /// <summary>Restores the originals, then deletes everything the plugin saved, settings included.</summary>
    public Task Erase(CancellationToken cancellationToken)
        => Run("erase", null, EraseCore, cancellationToken);

    /// <summary>Starts an operation in the background. Returns false if Jellyfin or the plugin is busy.</summary>
    public bool TryStart(Func<Organizer, Task> operation)
    {
        if (Running || Scanning)
        {
            return false;
        }

        _ = Task.Run(async () =>
        {
            try
            {
                await operation(this).ConfigureAwait(false);
            }
            catch (Exception e)
            {
                logger.LogError("TubeFin stopped: {Error}", e.GetType().Name + e.StackTrace);
            }
        });
        return true;
    }

    private static void Assign(BaseItem item, ItemValues values)
    {
        item.Name = values.Name;
        item.Overview = values.Overview;
        item.Genres = values.Genres;
        item.Tags = values.Tags;
        item.LockedFields = values.Locked.Select(f => Enum.Parse<MetadataField>(f)).ToArray();
    }

    private async Task Run(
        string action, IProgress<double>? progress, Func<Action<double>, List<string>, CancellationToken, Task<(int Changed, int Videos)>> work, CancellationToken cancellationToken)
    {
        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        var errors = new List<string>();
        try
        {
            Report(0);
            var (changed, videos) = await work(Report, errors, cancellationToken).ConfigureAwait(false);
            LastResult = new RunResult(DateTime.UtcNow, action, changed, videos, errors);
            logger.LogInformation("TubeFin {Action}: {Videos} videos, {Changed} items changed, {Errors} errors", action, videos, changed, errors.Count);
        }
        catch (Exception e)
        {
            errors.Add(e.Message);
            LastResult = new RunResult(DateTime.UtcNow, action, 0, 0, errors);
            throw;
        }
        finally
        {
            _lock.Release();
        }

        void Report(double value)
        {
            Progress = value;
            progress?.Report(value);
        }
    }

    private async Task<(int Changed, int Videos)> OrganizeCore(Action<double> report, List<string> errors, CancellationToken cancellationToken)
    {
        var options = Options;
        if (options.Libraries.Length == 0)
        {
            return (0, 0);
        }

        // A new version of the plugin may bring a better style.
        Plugin.Instance!.ApplyLayout();
        var state = store.Load();
        var plan = Planner.Build(reader.Read(options), state, options);
        foreach (var (video, edits) in plan.Manual)
        {
            state.Manual[video] = edits;
        }

        foreach (var (id, record) in plan.Confirmed)
        {
            state.Items[id] = record;
        }

        var done = 0;
        var changed = 0;
        foreach (var batch in plan.Changes.Chunk(BatchSize))
        {
            var ready = new List<(BaseItem Item, PlannedChange Change)>();
            foreach (var change in batch)
            {
                // Skip what disappeared or was edited since the library was read: the next run handles it.
                if (library.GetItemById(change.Id) is { } item && Metadata.Same(LibraryReader.Values(item), change.Live))
                {
                    state.Items[change.Id] = new ItemRecord { Video = change.Video, Channel = change.Channel, Original = change.Original, Applied = change.After };
                    ready.Add((item, change));
                }
            }

            // The originals must be on disk before anything is changed.
            store.Save(state);
            foreach (var (item, change) in ready)
            {
                cancellationToken.ThrowIfCancellationRequested();
                changed += await Write(item, change.After, errors).ConfigureAwait(false) ? 1 : 0;
                report(90.0 * ++done / plan.Changes.Count);
            }
        }

        ForgetRemoved(state, options.KeepRemovedDays);
        report(90);
        errors.AddRange(await collections.Sync(plan, state, options, cancellationToken).ConfigureAwait(false));
        store.Save(state);
        report(100);
        return (changed, plan.Videos);
    }

    /// <summary>Forgets videos that left Jellyfin long ago. The delay covers a drive that is offline for a while.</summary>
    private void ForgetRemoved(PluginState state, int days)
    {
        foreach (var (id, record) in state.Items.ToList())
        {
            if (library.GetItemById(id) is not null)
            {
                if (record.MissingSince is not null)
                {
                    state.Items[id] = record with { MissingSince = null };
                }
            }
            else if (record.MissingSince is null)
            {
                state.Items[id] = record with { MissingSince = DateTime.UtcNow };
            }
            else if (days > 0 && record.MissingSince < DateTime.UtcNow.AddDays(-days))
            {
                state.Items.Remove(id);
                if (!state.Items.Values.Any(r => r.Video == record.Video))
                {
                    state.Manual.Remove(record.Video);
                }
            }
        }
    }

    private async Task<(int Changed, int Videos)> EraseCore(Action<double> report, List<string> errors, CancellationToken cancellationToken)
    {
        var result = await RestoreCore(report, errors, cancellationToken).ConfigureAwait(false);
        if (errors.Count == 0)
        {
            store.Delete();
            Plugin.Instance!.UpdateConfiguration(new PluginConfiguration());
        }

        return result;
    }

    /// <summary>Puts the originals back, field by field, except where the user edited them since.</summary>
    private async Task<(int Changed, int Videos)> RestoreCore(Action<double> report, List<string> errors, CancellationToken cancellationToken)
    {
        // Otherwise the next scheduled run would undo the restore.
        if (Options.AutoRun || Options.CollectionLayout != CollectionLayout.Original)
        {
            Options.AutoRun = false;
            Options.CollectionLayout = CollectionLayout.Original;
            Plugin.Instance!.SaveConfiguration();
            Plugin.Instance.ApplyLayout();
        }

        var state = store.Load();
        var records = state.Items.ToList();
        var changed = 0;
        for (var i = 0; i < records.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (id, record) = records[i];
            if (library.GetItemById(id) is { } item)
            {
                var live = LibraryReader.Values(item);
                var values = Metadata.Restored(live, record, state.Manual.GetValueOrDefault(record.Video));
                if (!Metadata.Same(live, values))
                {
                    if (!await Write(item, values, errors).ConfigureAwait(false))
                    {
                        continue;
                    }

                    changed++;
                }
            }

            state.Items.Remove(id);
            report(90.0 * (i + 1) / records.Count);
        }

        foreach (var name in state.Collections.Keys.ToList())
        {
            await collections.Remove(name, state).ConfigureAwait(false);
        }

        await collections.RemoveOtherCovers(state).ConfigureAwait(false);

        store.Save(state);
        report(100);
        return (changed, records.Select(r => r.Value.Video).Distinct().Count());
    }

    private async Task<bool> Write(BaseItem item, ItemValues values, List<string> errors)
    {
        var before = LibraryReader.Values(item);
        try
        {
            Assign(item, values);
            await item.UpdateToRepositoryAsync(ItemUpdateType.MetadataEdit, CancellationToken.None).ConfigureAwait(false);
            return true;
        }
        catch (Exception e)
        {
            // Items are cached and shared by the whole server: do not leave unsaved values in memory.
            Assign(item, before);
            // Logs get shared when asking for help, so they never name what somebody watches.
            logger.LogError("Could not update item {Id}: {Error}", item.Id, e.GetType().Name + e.StackTrace);
            errors.Add($"{before.Name}: {e.Message}");
            return false;
        }
    }
}
