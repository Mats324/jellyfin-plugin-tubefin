using System.Text.RegularExpressions;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.TubeFin.Core;
using MediaBrowser.Controller.Dto;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Entities.TV;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Entities;

namespace Jellyfin.Plugin.TubeFin.Server;

/// <summary>Reads the chosen libraries.</summary>
public sealed partial class LibraryReader(ILibraryManager library)
{
    public List<LibraryVideo> Read(PluginConfiguration options)
    {
        var chosen = options.Libraries.Select(l => Guid.TryParse(l, out var id) ? id : Guid.Empty).ToHashSet();
        var result = new Dictionary<Guid, LibraryVideo>();
        foreach (var folder in library.GetVirtualFolders())
        {
            if (!Guid.TryParse(folder.ItemId, out var id) || !chosen.Contains(id))
            {
                continue;
            }

            var items = library.GetItemList(new InternalItemsQuery
            {
                AncestorIds = [id],
                Recursive = true,
                IsVirtualItem = false,
                IncludeItemTypes = [BaseItemKind.Episode, BaseItemKind.Movie, BaseItemKind.MusicVideo, BaseItemKind.Video],
                DtoOptions = new DtoOptions(true)
            });
            foreach (var item in items)
            {
                if (Describe(item, folder.Locations, options.IncludeOtherVideos) is { } video)
                {
                    result[item.Id] = video;
                }
            }
        }

        return result.Values.ToList();
    }

    public static ItemValues Values(BaseItem item) => new()
    {
        Name = item.Name ?? string.Empty,
        Overview = item.Overview ?? string.Empty,
        Genres = item.Genres ?? [],
        Tags = item.Tags ?? [],
        Locked = (item.LockedFields ?? []).Select(f => f.ToString()).ToArray()
    };

    private static LibraryVideo? Describe(BaseItem item, string[] roots, bool includeOthers)
    {
        var videoId = Text.VideoIdFromPath(item.Path) ?? ProviderId(item);
        if (videoId is null && !includeOthers)
        {
            return null;
        }

        var root = roots.FirstOrDefault(r => item.Path?.StartsWith(r, StringComparison.OrdinalIgnoreCase) == true);
        var folders = root is null ? [] : Text.Segments(item.Path![root.Length..]).SkipLast(1).ToArray();
        var playlist = folders.Select(Text.PlaylistFromFolder).FirstOrDefault(p => p is not null);

        // Only the FaserF plugin names files this way, so other libraries may have folders like "01 - Intro".
        var feed = item.Path?.Contains("[YouTubeVideo-", StringComparison.Ordinal) == true
            ? folders.FirstOrDefault(f => FeedFolder().IsMatch(f))
            : null;
        var channel = folders.Select(Text.ChannelFromFolder).FirstOrDefault(c => c is not null)
            ?? item.Studios?.FirstOrDefault(s => !string.IsNullOrWhiteSpace(s))?.Trim()
            ?? (playlist is null && feed is null ? (item as Episode)?.SeriesName : null)
            ?? string.Empty;

        return new LibraryVideo
        {
            Id = item.Id,
            Video = videoId ?? item.Id.ToString("N"),
            VideoId = videoId,
            Channel = channel,
            Playlist = playlist,
            Feed = feed,
            Numbered = Text.IsNumbered(item.Path),
            Ready = item.DateLastRefreshed > DateTime.MinValue.AddYears(1),
            HasImage = item.HasImage(ImageType.Primary, 0),
            Added = item.DateCreated,
            Published = item.PremiereDate,
            Live = Values(item)
        };
    }

    private static string? ProviderId(BaseItem item)
        => item.ProviderIds?.FirstOrDefault(p => p.Key.StartsWith("youtube", StringComparison.OrdinalIgnoreCase) && p.Value?.Length == 11).Value;

    [GeneratedRegex(@"^0[1-7] - ", RegexOptions.CultureInvariant)]
    private static partial Regex FeedFolder();
}
