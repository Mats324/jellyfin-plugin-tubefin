using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Jellyfin.Plugin.TubeFin.Core;

/// <summary>Text clean-up and recognition of YouTube naming conventions.</summary>
public static partial class Text
{
    /// <summary>Lower-cases and strips accents, so that "Università" equals "universita".</summary>
    public static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        // Titles cut by other tools may end with half an emoji, which .NET refuses to normalize.
        var valid = string.Concat(text.EnumerateRunes());
        var builder = new StringBuilder(valid.Length);
        foreach (var c in valid.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormKD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(c);
            }
        }

        return builder.ToString();
    }

    /// <summary>Removes file-name leftovers and the "Channel - " prefix from a title.</summary>
    /// <param name="title">The title.</param>
    /// <param name="channel">The channel.</param>
    /// <param name="videoId">The YouTube ID, if known.</param>
    /// <param name="numbered">Whether the file has a made-up track number in front, see <see cref="IsNumbered"/>.</param>
    public static string CleanTitle(string? title, string channel, string? videoId, bool numbered = false)
    {
        var original = title?.Trim() ?? string.Empty;
        var clean = EpisodePrefix().Replace(original, string.Empty);
        if (numbered)
        {
            clean = TrackNumber().Replace(clean, string.Empty);
        }

        if (videoId is not null)
        {
            clean = clean.Replace($"[YouTubeVideo-{videoId}]", string.Empty, StringComparison.Ordinal)
                .Replace($"[YouTubeAudio-{videoId}]", string.Empty, StringComparison.Ordinal)
                .Replace($"[{videoId}]", string.Empty, StringComparison.Ordinal).Trim();
        }

        var prefix = channel + " - ";
        if (channel.Length > 0 && clean.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
        {
            clean = clean[prefix.Length..].Trim();
        }

        return clean.Length > 0 ? clean : original;
    }

    /// <summary>Removes whole words or phrases, ignoring case, and the separators they leave behind.</summary>
    public static string RemovePhrases(string title, IEnumerable<string> phrases)
    {
        var clean = phrases.Where(p => !string.IsNullOrWhiteSpace(p))
            .Aggregate(title, (t, p) => Regex.Replace(
                t, (char.IsLetterOrDigit(p.Trim()[0]) ? @"(?<!\w)" : string.Empty) + Regex.Escape(p.Trim()) + (char.IsLetterOrDigit(p.Trim()[^1]) ? @"(?!\w)" : string.Empty),
                string.Empty, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant));
        if (clean == title)
        {
            return title;
        }

        clean = Spaces().Replace(clean, " ").Trim(' ', '-', '|', '·', '•', ':');
        return clean.Length > 0 ? clean : title;
    }

    /// <summary>
    /// The FaserF plugin names music "4379 - Title [YouTubeAudio-ID]", with a number computed from the ID.
    /// Without that mark a number belongs to the title, as in "1984 - George Orwell".
    /// </summary>
    public static bool IsNumbered(string? path) => path?.Contains("[YouTubeAudio-", StringComparison.Ordinal) == true;

    /// <summary>Removes the statistics line that some plugins put above the description.</summary>
    public static string CleanDescription(string? description)
        => StatisticsLine().Replace(description ?? string.Empty, string.Empty).Trim();

    public static bool HasStatistics(string description) => StatisticsLine().IsMatch(description);

    /// <summary>Finds the YouTube video ID in a file name such as "Title [dQw4w9WgXcQ].mkv".</summary>
    public static string? VideoIdFromPath(string? path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return null;
        }

        var match = VideoFile().Match(Path.GetFileNameWithoutExtension(FileName(path)));
        return match.Success ? match.Groups[1].Value : null;
    }

    /// <summary>Splits on both separators: a server may hold paths written on another system.</summary>
    public static string[] Segments(string path)
        => path.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries);

    public static string? PlaylistFromFolder(string folder)
    {
        var match = PlaylistFolder().Match(folder);
        return match.Success ? match.Groups[1].Value.Trim() : null;
    }

    /// <summary>The name to draw on a cover, without the "YouTube:" that the FaserF plugin puts before its collections.</summary>
    public static string CollectionTitle(string name)
        => name.StartsWith("YouTube: ", StringComparison.Ordinal) && name[9..].Trim() is { Length: > 0 } title ? title : name;

    public static string? ChannelFromFolder(string folder)
    {
        var match = ChannelFolder().Match(folder);
        return match.Success ? match.Groups[1].Value.Trim() : null;
    }

    private static string FileName(string path) => Segments(path).LastOrDefault() ?? string.Empty;

    [GeneratedRegex(@"^S\d+E\d+ - ", RegexOptions.CultureInvariant)]
    private static partial Regex EpisodePrefix();

    [GeneratedRegex(@"\s{2,}", RegexOptions.CultureInvariant)]
    private static partial Regex Spaces();

    [GeneratedRegex(@"^\d{4} - ", RegexOptions.CultureInvariant)]
    private static partial Regex TrackNumber();

    [GeneratedRegex(@"^👤[^\n]*\n?", RegexOptions.CultureInvariant)]
    private static partial Regex StatisticsLine();

    [GeneratedRegex(@"\[(?:YouTubeVideo-|YouTubeAudio-|youtube-)?([A-Za-z0-9_-]{11})\]$", RegexOptions.CultureInvariant)]
    private static partial Regex VideoFile();

    [GeneratedRegex(@"^(?:Playlist - )?(.+?) \[(?:YouTubePlaylist-|PL)[^\]]*\]$", RegexOptions.CultureInvariant)]
    private static partial Regex PlaylistFolder();

    [GeneratedRegex(@"^(.+?) \[(?:YouTubeChannel-|UC)[^\]]*\]$", RegexOptions.CultureInvariant)]
    private static partial Regex ChannelFolder();
}
