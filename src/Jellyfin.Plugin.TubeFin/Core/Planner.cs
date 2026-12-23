namespace Jellyfin.Plugin.TubeFin.Core;

/// <summary>Turns the library and the saved state into a list of changes. Writes nothing.</summary>
public static class Planner
{
    private const string WatchLaterFeed = "04 - ";
    private const string TrendsFeed = "06 - ";

    public static Plan Build(IReadOnlyCollection<LibraryVideo> library, PluginState state, IOrganizerOptions options)
    {
        var feedsIgnored = !WatchLaterIsReal(library);
        var ready = library.Where(i => i.Ready || state.Items.ContainsKey(i.Id)).ToList();

        // Generated feeds are noise, but their copies of tracked videos are kept consistent.
        var tracked = ready.Where(i => IsTrusted(i, feedsIgnored)).Select(i => i.Video).ToHashSet();
        var groups = ready.Where(i => tracked.Contains(i.Video)).GroupBy(i => i.Video).ToList();

        var archive = state.Items.Values.GroupBy(r => r.Video).ToDictionary(g => g.Key, g => g.ToList());
        var originals = new Dictionary<Guid, ItemValues>();
        var sources = new Dictionary<string, VideoSource>();
        foreach (var group in groups)
        {
            var records = archive.GetValueOrDefault(group.Key) ?? [];
            foreach (var item in group)
            {
                originals[item.Id] = Original(item, state, records);
            }

            sources[group.Key] = Source(group, records, originals);
        }

        // Archived videos count too: otherwise tags would come and go as videos leave the library.
        var tagChannels = Metadata.TagChannels(
            sources.Values.Select(s => (s.Channel, s.Tags.ToArray()))
                .Concat(state.Items.Values.Select(r => (r.Channel, r.Original.Tags))));

        var classifier = new Classifier(options);
        var ignored = options.IgnoredChannels.Select(Text.Normalize).Where(c => c.Length > 0).ToHashSet();
        var managed = Metadata.ManagedFields(options);
        var manual = new Dictionary<string, ManualEdits>(state.Manual);
        var changes = new List<PlannedChange>();
        var confirmed = new Dictionary<Guid, ItemRecord>();
        var byCategory = options.Categories.Where(c => c.Enabled && c.Name.Trim().Length > 0)
            .Select(c => c.Name.Trim()).Distinct().ToDictionary(n => n, _ => new List<Guid>());
        var uncategorized = new Dictionary<string, int>();
        var representatives = new List<Representative>();
        var videos = 0;

        foreach (var group in groups)
        {
            var edits = manual.GetValueOrDefault(group.Key) ?? new ManualEdits();
            foreach (var item in group)
            {
                if (state.Items.TryGetValue(item.Id, out var known))
                {
                    edits = Metadata.Absorb(item.Live, known, edits, managed);
                }
            }

            if (!edits.IsEmpty())
            {
                manual[group.Key] = edits;
            }

            var source = sources[group.Key];
            if (ignored.Contains(Text.Normalize(source.Channel)))
            {
                RestoreIgnored(group, state, edits, source.Channel, changes);
                continue;
            }

            videos++;
            var found = classifier.Classify(source);
            foreach (var item in group)
            {
                var record = state.Items.GetValueOrDefault(item.Id);
                var after = Metadata.Desired(item, originals[item.Id], record, source.Channel, found.Keys, tagChannels, edits, options);
                if (!Metadata.Same(item.Live, after))
                {
                    var reasons = found.Select(f => $"{f.Key} ({string.Join("; ", f.Value)})").ToList();
                    changes.Add(new PlannedChange(item.Id, item.Video, source.Channel, item.Live, originals[item.Id], after, reasons));
                }
                else if (record is not null && !Metadata.Same(record.Applied, after))
                {
                    confirmed[item.Id] = record with { Applied = after };
                }
            }

            // One copy per video. Feeds rotate, so the copy in a stable folder is preferred.
            var main = group.OrderBy(i => i.Feed is not null).ThenBy(i => i.Id).First();
            var final = (managed.Contains(Metadata.Genres) ? edits.Genres : null) ?? found.Keys.ToArray();
            var assigned = final.Where(byCategory.ContainsKey).ToList();
            assigned.ForEach(c => byCategory[c].Add(main.Id));
            representatives.Add(new Representative(main, group.Min(i => i.Added), assigned));
            if (assigned.Count == 0)
            {
                uncategorized[source.Channel] = uncategorized.GetValueOrDefault(source.Channel) + 1;
            }
        }

        return new Plan
        {
            Changes = changes,
            Manual = manual,
            Confirmed = confirmed,
            Collections = options.CreateCollections ? Collections(byCategory, representatives, options) : new Dictionary<string, PlannedCollection>(),
            Uncategorized = uncategorized,
            Channels = groups.SelectMany(g => g).ToDictionary(i => i.Id, i => sources[i.Video].Channel),
            Videos = videos,
            Items = groups.Sum(g => g.Count()),
            Waiting = library.Count - ready.Count,
            FeedsIgnored = feedsIgnored && library.Any(i => i.Feed is not null)
        };
    }

    /// <summary>
    /// Without a valid login the FaserF plugin fills Watch Later and Trends with the same generic search.
    /// </summary>
    private static bool WatchLaterIsReal(IReadOnlyCollection<LibraryVideo> library)
    {
        var watchLater = Feed(WatchLaterFeed);
        return watchLater.Count > 0 && watchLater.Intersect(Feed(TrendsFeed)).Count() * 2 < watchLater.Count;

        HashSet<string> Feed(string prefix) => library
            .Where(i => i.Feed?.StartsWith(prefix, StringComparison.Ordinal) == true).Select(i => i.Video).ToHashSet();
    }

    private static bool IsTrusted(LibraryVideo item, bool feedsIgnored)
        => item.Feed is null || (!feedsIgnored && item.Feed.StartsWith(WatchLaterFeed, StringComparison.Ordinal));

    /// <summary>
    /// Finds the values from before the plugin. A re-created item may already carry ours, read back from an .nfo file.
    /// </summary>
    private static ItemValues Original(LibraryVideo item, PluginState state, List<ItemRecord> records)
        => state.Items.TryGetValue(item.Id, out var known)
            ? Metadata.WasRefreshed(item.Live, known) ? Metadata.Refreshed(item.Live, known) : known.Original
            : records.Find(r => Metadata.SameContent(r.Applied, item.Live))?.Original
                ?? item.Live;

    private static VideoSource Source(IGrouping<string, LibraryVideo> group, List<ItemRecord> records, Dictionary<Guid, ItemValues> originals)
    {
        // Archived copies only matter for videos that were created again.
        var values = group.Select(i => originals[i.Id]).Concat(records.Select(r => r.Original)).ToList();
        var channel = records.Select(r => r.Channel).FirstOrDefault(c => c.Length > 0)
            ?? group.OrderBy(i => i.Playlist is not null || i.Feed is not null).Select(i => i.Channel).FirstOrDefault(c => c.Length > 0)
            ?? string.Empty;
        return new VideoSource(
            Text.CleanTitle(values[0].Name, channel, group.First().VideoId, group.First().Numbered),
            channel,
            values.Select(v => Text.CleanDescription(v.Overview)).MaxBy(d => d.Length)!,
            values.SelectMany(v => v.Genres).Distinct().ToArray(),
            values.SelectMany(v => v.Tags).Distinct().ToArray(),
            group.Select(i => i.Playlist).OfType<string>().Distinct().ToArray());
    }

    /// <summary>Gives the videos of an ignored channel their original metadata back.</summary>
    private static void RestoreIgnored(IEnumerable<LibraryVideo> copies, PluginState state, ManualEdits edits, string channel, List<PlannedChange> changes)
    {
        foreach (var item in copies)
        {
            if (state.Items.TryGetValue(item.Id, out var record) && !Metadata.WasRefreshed(item.Live, record))
            {
                var after = Metadata.Restored(item.Live, record, edits);
                if (!Metadata.Same(item.Live, after))
                {
                    changes.Add(new PlannedChange(item.Id, item.Video, channel, item.Live, record.Original, after, []));
                }
            }
        }
    }

    private static Dictionary<string, PlannedCollection> Collections(
        Dictionary<string, List<Guid>> byCategory, List<Representative> videos, IOrganizerOptions options)
    {
        var prefix = string.IsNullOrWhiteSpace(options.CollectionPrefix) ? string.Empty : options.CollectionPrefix.Trim() + " ";
        var result = new Dictionary<string, PlannedCollection>();
        foreach (var category in options.Categories.Where(c => c.CreateCollection))
        {
            var name = category.Name.Trim();
            if (byCategory.TryGetValue(name, out var members))
            {
                result.TryAdd(prefix + name, new PlannedCollection(members, name, category.Color));
            }
        }

        foreach (var smart in options.SmartCollections.Where(s => !string.IsNullOrWhiteSpace(s.Name)))
        {
            var name = smart.Name.Trim();
            var category = smart.Category.Trim();
            var pool = videos.Where(v => category.Length == 0 || v.Categories.Contains(category));
            var ordered = smart.Order switch
            {
                CollectionOrder.NewestPublished => pool.Where(v => v.Item.Published is not null).OrderByDescending(v => v.Item.Published),
                CollectionOrder.OldestPublished => pool.Where(v => v.Item.Published is not null).OrderBy(v => v.Item.Published),
                _ => pool.OrderByDescending(v => v.Added)
            };
            var members = ordered.ThenBy(v => v.Item.Id).Take(smart.Size).Select(v => v.Item.Id).ToList();
            result.TryAdd(prefix + name, new PlannedCollection(members, name, string.Empty));
        }

        // Last, because a group can only hold collections that exist. Groups never hold groups, so there are no loops.
        var single = result.Where(c => c.Value.Members.Count > 0).ToDictionary(c => c.Key, c => c.Value);
        foreach (var group in options.CollectionGroups.Where(g => !string.IsNullOrWhiteSpace(g.Name)))
        {
            var name = group.Name.Trim();
            var parts = group.Collections.Select(c => prefix + c.Trim()).Distinct().Where(single.ContainsKey).ToList();
            if (parts.Count > 0)
            {
                var members = parts.SelectMany(p => single[p].Members).Distinct().ToList();
                result.TryAdd(prefix + name, new PlannedCollection(members, name, group.Color) { Parts = parts });
            }
        }

        return result;
    }

    /// <summary>The copy that stands for a video in collections.</summary>
    private sealed record Representative(LibraryVideo Item, DateTime Added, IReadOnlyList<string> Categories);
}
