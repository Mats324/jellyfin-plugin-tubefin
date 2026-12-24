using System.Security.Cryptography;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.TubeFin.Core;
using MediaBrowser.Controller.Collections;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.Movies;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.Providers;
using MediaBrowser.Model.Entities;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.TubeFin.Server;

/// <summary>Keeps the collections in line with the plan. Members added by hand are never removed.</summary>
public sealed class CollectionWriter(
    ILibraryManager library, ICollectionManager collections, IProviderManager providers, ILogger<CollectionWriter> logger)
{
    public async Task<List<string>> Sync(Plan plan, PluginState state, PluginConfiguration options, CancellationToken cancellationToken)
    {
        var covers = options.CoverStyle;
        var errors = new List<string>();
        foreach (var name in state.Collections.Keys.Except(plan.Collections.Keys).ToList())
        {
            await Remove(name, state).ConfigureAwait(false);
        }

        foreach (var (name, planned) in plan.Collections)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                var members = planned.Parts.Count > 0 ? Parts(name, planned, state) : planned.Members;
                var box = await SyncMembers(name, members, state).ConfigureAwait(false);
                if (box is not null && covers != CoverStyle.None && planned.Members.Count > 0)
                {
                    state.Collections[name] = await UpdateCover(box, planned, covers, plan, state.Collections[name], cancellationToken).ConfigureAwait(false);
                }
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                Report(name, e, errors);
            }
        }

        if (!options.CreateCollections || !options.CoverOthers)
        {
            await RemoveOtherCovers(state).ConfigureAwait(false);
        }
        else if (covers != CoverStyle.None)
        {
            await CoverOthers(plan, state, covers, errors, cancellationToken).ConfigureAwait(false);
        }

        return errors;
    }

    /// <summary>Takes back the covers drawn for collections of others, except those replaced since.</summary>
    public async Task RemoveOtherCovers(PluginState state)
    {
        foreach (var (id, record) in state.OtherCovers.ToList())
        {
            if (Get(id) is { } box && box.HasImage(ImageType.Primary, 0) && Hash(box) == record.CoverHash)
            {
                await box.DeleteImageAsync(ImageType.Primary, 0).ConfigureAwait(false);
            }

            state.OtherCovers.Remove(id);
        }
    }

    /// <summary>Takes out what the plugin added, and deletes the collection if nothing else is left.</summary>
    public async Task Remove(string name, PluginState state)
    {
        if (!state.Collections.Remove(name, out var record) || Get(record.Id) is not { } box)
        {
            return;
        }

        var present = Members(box);
        if (present.All(record.Members.Contains))
        {
            library.DeleteItem(box, new DeleteOptions { DeleteFileLocation = true });
            return;
        }

        await collections.RemoveFromCollectionAsync(box.Id, present.Intersect(record.Members).ToList()).ConfigureAwait(false);
    }

    /// <summary>
    /// Draws the missing covers of collections made by the user or by other plugins, if they hold videos from the chosen libraries.
    /// </summary>
    private async Task CoverOthers(Plan plan, PluginState state, CoverStyle style, List<string> errors, CancellationToken cancellationToken)
    {
        var own = state.Collections.Values.Select(c => c.Id).ToHashSet();
        var others = Find(null).Where(b => !own.Contains(b.Id)).ToList();
        foreach (var gone in state.OtherCovers.Keys.Except(others.Select(b => b.Id)).ToList())
        {
            state.OtherCovers.Remove(gone);
        }

        foreach (var box in others)
        {
            cancellationToken.ThrowIfCancellationRequested();
            // One known video is enough to recognize the collection. The others may be in folders that are not organized.
            var videos = Members(box).ToList();
            if (!videos.Exists(plan.Channels.ContainsKey))
            {
                continue;
            }

            try
            {
                var record = state.OtherCovers.GetValueOrDefault(box.Id) ?? new CollectionRecord { Id = box.Id };
                record = await UpdateCover(box, new PlannedCollection(videos, Text.CollectionTitle(box.Name), string.Empty), style, plan, record, cancellationToken).ConfigureAwait(false);
                if (record.CoverHash.Length > 0)
                {
                    state.OtherCovers[box.Id] = record;
                }
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                Report(box.Name, e, errors);
            }
        }
    }

    /// <summary>Logs get shared when asking for help, so they never name what somebody watches.</summary>
    private void Report(string name, Exception e, List<string> errors)
    {
        logger.LogError("Could not update a collection: {Error}", e.GetType().Name + e.StackTrace);
        errors.Add($"{name}: {e.Message}");
    }

    private static HashSet<Guid> Members(BoxSet box) => box.GetLinkedChildren().Select(i => i.Id).ToHashSet();

    /// <summary>Finds the collections a group holds, except one the user put the group into: that would be a loop.</summary>
    private List<Guid> Parts(string name, PlannedCollection group, PluginState state)
    {
        var own = state.Collections.GetValueOrDefault(name)?.Id ?? Find(name).FirstOrDefault()?.Id;
        return group.Parts.Select(p => Get(state.Collections.GetValueOrDefault(p)?.Id ?? Guid.Empty)).OfType<BoxSet>()
            .Where(b => own is null || !Members(b).Contains(own.Value))
            .Select(b => b.Id).ToList();
    }

    private async Task<BoxSet?> SyncMembers(string name, IReadOnlyList<Guid> wanted, PluginState state)
    {
        var record = state.Collections.GetValueOrDefault(name) ?? new CollectionRecord();
        var box = Get(record.Id) ?? Find(name).FirstOrDefault();
        if (box is null)
        {
            if (wanted.Count == 0)
            {
                return null;
            }

            // Locked, so that no online provider mistakes "Travel" for a film series.
            box = await collections.CreateCollectionAsync(new CollectionCreationOptions { Name = name, IsLocked = true }).ConfigureAwait(false);
        }

        var present = Members(box);
        var add = wanted.Where(i => !present.Contains(i)).ToList();
        var remove = record.Members.Where(i => present.Contains(i) && !wanted.Contains(i)).ToList();
        if (add.Count > 0)
        {
            await collections.AddToCollectionAsync(box.Id, add).ConfigureAwait(false);
        }

        if (remove.Count > 0)
        {
            await collections.RemoveFromCollectionAsync(box.Id, remove).ConfigureAwait(false);
        }

        // Videos the user had already added stay the user's.
        state.Collections[name] = record with { Id = box.Id, Members = wanted.Where(i => add.Contains(i) || record.Members.Contains(i)).ToArray() };
        return Get(box.Id) ?? box;
    }

    /// <summary>Jellyfin refuses to look up an empty ID, which a new collection still has.</summary>
    private BoxSet? Get(Guid id) => id == Guid.Empty ? null : library.GetItemById(id) as BoxSet;

    /// <summary>Finds collections by name, or all of them.</summary>
    private IEnumerable<BoxSet> Find(string? name) => library
        .GetItemList(new InternalItemsQuery { IncludeItemTypes = [BaseItemKind.BoxSet], Recursive = true, Name = name })
        .OfType<BoxSet>();

    /// <summary>Draws a missing cover, or redraws ours after a change of design. A picture chosen by the user stays.</summary>
    private async Task<CollectionRecord> UpdateCover(
        BoxSet box, PlannedCollection planned, CoverStyle style, Plan plan, CollectionRecord record, CancellationToken cancellationToken)
    {
        var design = $"{style}|{planned.Color}|{planned.Title}";
        if (box.HasImage(ImageType.Primary, 0) && (record.CoverDesign == design || record.CoverHash.Length == 0 || Hash(box) != record.CoverHash))
        {
            return record;
        }

        // One video per channel in turn, starting with the channels most present in the collection.
        var pictures = style != CoverStyle.Collage ? [] : planned.Members.GroupBy(i => plan.Channels.GetValueOrDefault(i))
            .OrderByDescending(g => g.Count())
            .SelectMany(g => g.Select((id, depth) => (id, depth)))
            .OrderBy(p => p.depth)
            .Select(p => library.GetItemById(p.id))
            .Where(i => i?.HasImage(ImageType.Primary, 0) == true)
            .Select(i => i!.GetImagePath(ImageType.Primary, 0))
            .Take(20);
        using var cover = new MemoryStream(CoverPainter.Paint(planned.Title, planned.Color, pictures));
        await providers.SaveImage(box, cover, "image/jpeg", ImageType.Primary, null, cancellationToken).ConfigureAwait(false);
        await box.UpdateToRepositoryAsync(ItemUpdateType.ImageUpdate, cancellationToken).ConfigureAwait(false);
        return record with { CoverDesign = design, CoverHash = Hash(box) };
    }

    private static string Hash(BoxSet box)
    {
        var path = box.GetImagePath(ImageType.Primary, 0);
        return File.Exists(path) ? Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))) : string.Empty;
    }
}
