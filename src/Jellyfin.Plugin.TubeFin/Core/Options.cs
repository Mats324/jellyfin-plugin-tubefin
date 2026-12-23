namespace Jellyfin.Plugin.TubeFin.Core;

/// <summary>The settings that affect planning.</summary>
public interface IOrganizerOptions
{
    string[] IgnoredChannels { get; }

    bool CleanTitles { get; }

    /// <summary>Gets the phrases to remove from titles.</summary>
    string[] TitleRemovals { get; }

    bool CleanDescriptions { get; }

    bool SetGenres { get; }

    bool KeepOriginalGenres { get; }

    bool ReduceTags { get; }

    int MinTagChannels { get; }

    int MaxTags { get; }

    string[] AlwaysKeepTags { get; }

    string[] NeverKeepTags { get; }

    bool CreateCollections { get; }

    string CollectionPrefix { get; }

    SmartCollection[] SmartCollections { get; }

    CollectionGroup[] CollectionGroups { get; }

    int TitlePoints { get; }

    int TagPoints { get; }

    int DescriptionPoints { get; }

    int Threshold { get; }

    int DescriptionLength { get; }

    Category[] Categories { get; }
}
