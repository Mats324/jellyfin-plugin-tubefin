namespace Jellyfin.Plugin.TubeFin.Core;

/// <summary>A category and the rules that assign it. Also the format of exported rules.</summary>
public class Category
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the category is in use.</summary>
    public bool Enabled { get; set; } = true;

    public bool CreateCollection { get; set; } = true;

    /// <summary>Gets or sets the cover color, such as #335577. Empty picks one from the name.</summary>
    public string Color { get; set; } = string.Empty;

    public string[] Channels { get; set; } = [];

    public string[] Playlists { get; set; } = [];

    public string[] Genres { get; set; } = [];

    public string[] Keywords { get; set; } = [];

    public string[] Exclude { get; set; } = [];
}

public enum CollectionOrder
{
    RecentlyAdded,
    NewestPublished,
    OldestPublished
}

public enum CoverStyle
{
    None,
    Color,
    Collage
}

/// <summary>How the web client shows the videos of a collection.</summary>
public enum CollectionLayout
{
    /// <summary>Jellyfin's own: upright posters.</summary>
    Original,
    Wide,
    Large,
    List
}

/// <summary>A collection that holds other collections.</summary>
public class CollectionGroup
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the cover color, such as #335577. Empty picks one from the name.</summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>Gets or sets the names of the categories and collections by date to hold.</summary>
    public string[] Collections { get; set; } = [];
}

/// <summary>A collection filled by date instead of by category.</summary>
public class SmartCollection
{
    public string Name { get; set; } = string.Empty;

    public CollectionOrder Order { get; set; }

    public int Size { get; set; } = 50;

    /// <summary>Gets or sets the category to choose from. Empty means all videos.</summary>
    public string Category { get; set; } = string.Empty;
}

/// <summary>The metadata the plugin manages.</summary>
public sealed record ItemValues
{
    public string Name { get; init; } = string.Empty;

    public string Overview { get; init; } = string.Empty;

    public string[] Genres { get; init; } = [];

    public string[] Tags { get; init; } = [];

    public string[] Locked { get; init; } = [];
}

/// <summary>Changes the user made in Jellyfin. They always win over the rules.</summary>
public sealed record ManualEdits
{
    public string? Name { get; init; }

    public string? Overview { get; init; }

    public string[]? Genres { get; init; }

    public string[] AddedTags { get; init; } = [];

    public string[] RemovedTags { get; init; } = [];

    public bool IsEmpty() => Name is null && Overview is null && Genres is null && AddedTags.Length == 0 && RemovedTags.Length == 0;
}

/// <summary>What was found and what was last written for one library item.</summary>
public sealed record ItemRecord
{
    public string Video { get; init; } = string.Empty;

    public string Channel { get; init; } = string.Empty;

    public ItemValues Original { get; init; } = new();

    public ItemValues Applied { get; init; } = new();

    /// <summary>Gets the day the item was first found missing from Jellyfin.</summary>
    public DateTime? MissingSince { get; init; }
}

public sealed record CollectionRecord
{
    public Guid Id { get; init; }

    public Guid[] Members { get; init; } = [];

    /// <summary>Gets what the cover was drawn from, to redraw it when that changes.</summary>
    public string CoverDesign { get; init; } = string.Empty;

    /// <summary>Gets the hash of the drawn cover, to recognize a picture chosen by the user.</summary>
    public string CoverHash { get; init; } = string.Empty;
}

/// <summary>Everything that cannot be computed again.</summary>
public sealed class PluginState
{
    public int Version { get; set; } = 1;

    public Dictionary<Guid, ItemRecord> Items { get; set; } = [];

    public Dictionary<string, ManualEdits> Manual { get; set; } = [];

    public Dictionary<string, CollectionRecord> Collections { get; set; } = [];

    /// <summary>Gets or sets the covers drawn for collections that are not the plugin's.</summary>
    public Dictionary<Guid, CollectionRecord> OtherCovers { get; set; } = [];
}

/// <summary>A library item as read from Jellyfin.</summary>
public sealed record LibraryVideo
{
    public required Guid Id { get; init; }

    public required string Video { get; init; }

    public string? VideoId { get; init; }

    public string Channel { get; init; } = string.Empty;

    public string? Playlist { get; init; }

    /// <summary>Gets the name of the generated feed folder that holds the file, if any.</summary>
    public string? Feed { get; init; }

    /// <summary>Gets a value indicating whether the title may start with a made-up track number.</summary>
    public bool Numbered { get; init; }

    public bool Ready { get; init; } = true;

    public bool HasImage { get; init; }

    public DateTime Added { get; init; }

    public DateTime? Published { get; init; }

    public required ItemValues Live { get; init; }
}

public sealed record PlannedCollection(IReadOnlyList<Guid> Members, string Title, string Color)
{
    /// <summary>Gets the names of the collections to hold. If there are any, the videos only serve to draw the cover.</summary>
    public IReadOnlyList<string> Parts { get; init; } = [];
}

public sealed record PlannedChange(Guid Id, string Video, string Channel, ItemValues Live, ItemValues Original, ItemValues After, IReadOnlyList<string> Reasons);

public sealed record Plan
{
    public required IReadOnlyList<PlannedChange> Changes { get; init; }

    public required IReadOnlyDictionary<string, ManualEdits> Manual { get; init; }

    /// <summary>Gets the records of items that are already right, usually because the user edited them.</summary>
    public required IReadOnlyDictionary<Guid, ItemRecord> Confirmed { get; init; }

    /// <summary>Gets the wanted members of each collection.</summary>
    public required IReadOnlyDictionary<string, PlannedCollection> Collections { get; init; }

    /// <summary>Gets the channels having videos without a category, with their number.</summary>
    public required IReadOnlyDictionary<string, int> Uncategorized { get; init; }

    public required IReadOnlyDictionary<Guid, string> Channels { get; init; }

    public int Videos { get; init; }

    public int Items { get; init; }

    public int Waiting { get; init; }

    public bool FeedsIgnored { get; init; }
}
