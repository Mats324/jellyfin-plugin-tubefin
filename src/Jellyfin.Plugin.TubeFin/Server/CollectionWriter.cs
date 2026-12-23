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
    public async Task<List<string>> Sync(Plan plan, PluginState state, CoverStyle covers, CancellationToken cancellationToken)
    {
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
                    await UpdateCover(box, name, planned, covers, plan, state, cancellationToken).ConfigureAwait(false);
                }
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                // Logs get shared when asking for help, so they never name what somebody watches.
                logger.LogError("Could not update a collection: {Error}", e.GetType().Name + e.StackTrace);
                errors.Add($"{name}: {e.Message}");
            }
        }

        return errors;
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

    private static HashSet<Guid> Members(BoxSet box) => box.GetLinkedChildren().Select(i => i.Id).ToHashSet();

    /// <summary>Finds the collections a group holds, except one the user put the group into: that would be a loop.</summary>
    private List<Guid> Parts(string name, PlannedCollection group, PluginState state)
    {
        var own = state.Collections.GetValueOrDefault(name)?.Id ?? Find(name)?.Id;
        return group.Parts.Select(p => Get(state.Collections.GetValueOrDefault(p)?.Id ?? Guid.Empty)).OfType<BoxSet>()
            .Where(b => own is null || !Members(b).Contains(own.Value))
            .Select(b => b.Id).ToList();
    }

    private async Task<BoxSet?> SyncMembers(string name, IReadOnlyList<Guid> wanted, PluginState state)
    {
        var record = state.Collections.GetValueOrDefault(name) ?? new CollectionRecord();
        var box = Get(record.Id) ?? Find(name);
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

    private BoxSet? Find(string name) => library
        .GetItemList(new InternalItemsQuery { IncludeItemTypes = [BaseItemKind.BoxSet], Recursive = true, Name = name })
        .OfType<BoxSet>().FirstOrDefault();

    /// <summary>Draws a missing cover, or redraws ours after a change of design. A picture chosen by the user stays.</summary>
    private async Task UpdateCover(
        BoxSet box, string name, PlannedCollection planned, CoverStyle style, Plan plan, PluginState state, CancellationToken cancellationToken)
    {
        var record = state.Collections[name];
        var design = $"{style}|{planned.Color}|{planned.Title}";
        if (box.HasImage(ImageType.Primary, 0) && (record.CoverDesign == design || record.CoverHash.Length == 0 || Hash(box) != record.CoverHash))
        {
            return;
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
        state.Collections[name] = record with { CoverDesign = design, CoverHash = Hash(box) };
    }

    private static string Hash(BoxSet box)
    {
        var path = box.GetImagePath(ImageType.Primary, 0);
        return File.Exists(path) ? Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))) : string.Empty;
    }
}
