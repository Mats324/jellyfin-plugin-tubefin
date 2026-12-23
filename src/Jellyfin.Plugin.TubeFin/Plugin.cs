using Jellyfin.Plugin.TubeFin.Core;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Common.Plugins;
using MediaBrowser.Model.Plugins;
using MediaBrowser.Model.Serialization;

namespace Jellyfin.Plugin.TubeFin;

/// <summary>The settings, saved by Jellyfin as XML. Until a library is chosen, nothing happens.</summary>
public class PluginConfiguration : BasePluginConfiguration, IOrganizerOptions
{
    /// <summary>Gets or sets a value indicating whether to organize by itself after scans and on schedule.</summary>
    public bool AutoRun { get; set; }

    public string[] Libraries { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether to include videos without a recognizable YouTube ID.</summary>
    public bool IncludeOtherVideos { get; set; }

    public string[] IgnoredChannels { get; set; } = [];

    public bool CleanTitles { get; set; } = true;

    public string[] TitleRemovals { get; set; } = [];

    public bool CleanDescriptions { get; set; } = true;

    public bool SetGenres { get; set; } = true;

    public bool KeepOriginalGenres { get; set; }

    public bool ReduceTags { get; set; } = true;

    public int MinTagChannels { get; set; } = 3;

    public int MaxTags { get; set; } = 8;

    public string[] AlwaysKeepTags { get; set; } = [];

    public string[] NeverKeepTags { get; set; } = [];

    public bool CreateCollections { get; set; } = true;

    public string CollectionPrefix { get; set; } = string.Empty;

    public CoverStyle CoverStyle { get; set; } = CoverStyle.Collage;

    public SmartCollection[] SmartCollections { get; set; } = [];

    public int TitlePoints { get; set; } = 3;

    public int TagPoints { get; set; } = 2;

    public int DescriptionPoints { get; set; } = 1;

    public int Threshold { get; set; } = 3;

    public int DescriptionLength { get; set; } = 500;

    /// <summary>Gets or sets the days to remember videos that left Jellyfin. Zero means forever.</summary>
    public int KeepRemovedDays { get; set; } = 90;

    public Category[] Categories { get; set; } = [];
}

public class Plugin : BasePlugin<PluginConfiguration>, IHasWebPages
{
    public Plugin(IApplicationPaths paths, IXmlSerializer serializer)
        : base(paths, serializer)
    {
        Instance = this;
    }

    public static Plugin? Instance { get; private set; }

    public override string Name => "TubeFin";

    public override string Description => "Organizes YouTube videos into categories, with clean titles, useful tags and collections.";

    public override Guid Id => new("6f0b1c52-3d0e-4d5a-9a57-2f6c1f1e7b94");

    public IEnumerable<PluginPageInfo> GetPages()
    {
        var prefix = GetType().Namespace + ".Web.";
        yield return new PluginPageInfo { Name = "TubeFin", DisplayName = "TubeFin", EmbeddedResourcePath = prefix + "config.html", EnableInMainMenu = true, MenuIcon = "video_library" };
        yield return new PluginPageInfo { Name = "TubeFinJs", EmbeddedResourcePath = prefix + "config.js" };
    }
}
