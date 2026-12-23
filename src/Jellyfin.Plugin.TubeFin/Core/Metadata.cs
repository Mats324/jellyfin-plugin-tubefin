namespace Jellyfin.Plugin.TubeFin.Core;

/// <summary>Computes the values Jellyfin should show for one item.</summary>
public static class Metadata
{
    public const string Name = "Name";
    public const string Overview = "Overview";
    public const string Genres = "Genres";
    public const string Tags = "Tags";

    public static bool Same(string[] a, string[] b)
        => a.Length == b.Length && a.Order(StringComparer.Ordinal).SequenceEqual(b.Order(StringComparer.Ordinal));

    /// <summary>Compares everything but the locks.</summary>
    public static bool SameContent(ItemValues a, ItemValues b)
        => a.Name == b.Name && a.Overview == b.Overview && Same(a.Genres, b.Genres) && Same(a.Tags, b.Tags);

    public static bool Same(ItemValues a, ItemValues b) => SameContent(a, b) && Same(a.Locked, b.Locked);

    public static HashSet<string> ManagedFields(IOrganizerOptions options)
    {
        var fields = new HashSet<string>();
        Add(options.CleanTitles, Name);
        Add(options.CleanDescriptions, Overview);
        Add(options.SetGenres, Genres);
        Add(options.ReduceTags, Tags);
        return fields;

        void Add(bool enabled, string field)
        {
            if (enabled)
            {
                fields.Add(field);
            }
        }
    }

    /// <summary>
    /// Tells whether a metadata refresh replaced what was written. It drops the locks, while an edit keeps them.
    /// </summary>
    public static bool WasRefreshed(ItemValues live, ItemRecord record) => record.Applied.Locked.Except(live.Locked).Any();

    /// <summary>Takes the refreshed fields as the new originals. Fields still holding our values keep the old ones.</summary>
    public static ItemValues Refreshed(ItemValues live, ItemRecord record)
    {
        var (original, applied) = (record.Original, record.Applied);
        return new ItemValues
        {
            Name = live.Name == applied.Name ? original.Name : live.Name,
            Overview = live.Overview == applied.Overview ? original.Overview : live.Overview,
            Genres = Same(live.Genres, applied.Genres) ? original.Genres : live.Genres,
            Tags = Same(live.Tags, applied.Tags) ? original.Tags : live.Tags,
            Locked = original.Locked
        };
    }

    /// <summary>Adds to the known edits whatever the user changed since the last write.</summary>
    public static ManualEdits Absorb(ItemValues live, ItemRecord record, ManualEdits manual, HashSet<string> managed)
    {
        if (SameContent(live, record.Original) || WasRefreshed(live, record))
        {
            return manual; // Metadata was reset or fetched again: not an edit.
        }

        var applied = record.Applied;
        if (managed.Contains(Name) && live.Name != applied.Name)
        {
            manual = manual with { Name = live.Name };
        }

        // These two can also come back on their own, from a refresh that was already running during the write.
        if (managed.Contains(Overview) && live.Overview != applied.Overview && live.Overview != record.Original.Overview && !Text.HasStatistics(live.Overview))
        {
            manual = manual with { Overview = live.Overview };
        }

        if (managed.Contains(Genres) && !Same(live.Genres, applied.Genres))
        {
            manual = manual with { Genres = live.Genres };
        }

        if (managed.Contains(Tags) && !Same(live.Tags, applied.Tags) && !Same(live.Tags, record.Original.Tags))
        {
            var added = live.Tags.Except(applied.Tags).ToArray();
            var removed = applied.Tags.Except(live.Tags).ToArray();
            manual = manual with
            {
                AddedTags = manual.AddedTags.Union(added).Except(removed).ToArray(),
                RemovedTags = manual.RemovedTags.Union(removed).Except(added).ToArray()
            };
        }

        return manual;
    }

    public static ItemValues Desired(
        LibraryVideo item,
        ItemValues original,
        ItemRecord? record,
        string channel,
        IReadOnlyCollection<string> categories,
        IReadOnlyDictionary<string, int> tagChannels,
        ManualEdits manual,
        IOrganizerOptions options)
    {
        var managed = ManagedFields(options);
        var live = item.Live;

        // A field that is switched off goes back to its original, unless something else changed it since.
        T Unmanaged<T>(Func<ItemValues, T> field, Func<T, T, bool> same)
            => record is not null && same(field(live), field(record.Applied)) ? field(original) : field(live);

        var skip = categories.Append(channel).Select(Text.Normalize).ToHashSet();
        return new ItemValues
        {
            Name = managed.Contains(Name)
                ? manual.Name ?? Text.RemovePhrases(Text.CleanTitle(original.Name, channel, item.VideoId, item.Numbered), options.TitleRemovals)
                : Unmanaged(v => v.Name, (a, b) => a == b),
            Overview = managed.Contains(Overview)
                ? manual.Overview ?? Text.CleanDescription(original.Overview)
                : Unmanaged(v => v.Overview, (a, b) => a == b),
            Genres = managed.Contains(Genres)
                ? manual.Genres ?? (categories.Count == 0 ? original.Genres : options.KeepOriginalGenres ? categories.Union(original.Genres).ToArray() : categories.ToArray())
                : Unmanaged(v => v.Genres, Same),
            Tags = managed.Contains(Tags)
                ? UsefulTags(original.Tags, tagChannels, skip, options).Union(manual.AddedTags).Except(manual.RemovedTags).ToArray()
                : Unmanaged(v => v.Tags, Same),
            // Locks keep metadata refreshes from undoing the changes. Only our own are ever released.
            Locked = live.Locked
                .Where(f => managed.Contains(f) || original.Locked.Contains(f) || record?.Applied.Locked.Contains(f) != true)
                .Union(managed).Order(StringComparer.Ordinal).ToArray()
        };
    }

    /// <summary>Puts the original back, field by field, but keeps whatever the user edited.</summary>
    public static ItemValues Restored(ItemValues live, ItemRecord record, ManualEdits? manual)
    {
        var (original, applied) = (record.Original, record.Applied);
        manual ??= new ManualEdits();
        return new ItemValues
        {
            Name = live.Name == applied.Name ? manual.Name ?? original.Name : live.Name,
            Overview = live.Overview == applied.Overview ? manual.Overview ?? original.Overview : live.Overview,
            Genres = Same(live.Genres, applied.Genres) ? manual.Genres ?? original.Genres : live.Genres,
            Tags = Same(live.Tags, applied.Tags)
                ? original.Tags.Union(manual.AddedTags).Except(manual.RemovedTags).ToArray()
                : live.Tags,
            Locked = Same(live.Locked, applied.Locked) ? original.Locked : live.Locked
        };
    }

    /// <summary>Counts how many channels use each tag.</summary>
    public static Dictionary<string, int> TagChannels(IEnumerable<(string Channel, string[] Tags)> videos)
        => videos.SelectMany(v => v.Tags.Select(t => (Tag: Text.Normalize(t), v.Channel)))
            .Distinct().GroupBy(p => p.Tag).ToDictionary(g => g.Key, g => g.Count());

    /// <summary>Keeps the tags shared by several channels: they are topics, not one channel's jargon.</summary>
    private static IEnumerable<string> UsefulTags(string[] tags, IReadOnlyDictionary<string, int> channels, HashSet<string> skip, IOrganizerOptions options)
    {
        var always = options.AlwaysKeepTags.Select(Text.Normalize).ToHashSet();
        var never = options.NeverKeepTags.Select(Text.Normalize).ToHashSet();
        return tags.DistinctBy(Text.Normalize)
            .Select(t => (Tag: t, Key: Text.Normalize(t)))
            .Where(t => !never.Contains(t.Key))
            .Where(t => always.Contains(t.Key) || (!skip.Contains(t.Key) && channels.GetValueOrDefault(t.Key) >= options.MinTagChannels))
            .OrderByDescending(t => always.Contains(t.Key)).ThenByDescending(t => channels.GetValueOrDefault(t.Key)).ThenBy(t => t.Key, StringComparer.Ordinal)
            .Take(options.MaxTags).Select(t => t.Tag);
    }
}
