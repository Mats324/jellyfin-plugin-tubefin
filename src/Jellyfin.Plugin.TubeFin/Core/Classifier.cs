using System.Text.RegularExpressions;

namespace Jellyfin.Plugin.TubeFin.Core;

/// <summary>What the classifier knows about a video.</summary>
public sealed record VideoSource(
    string Title,
    string Channel,
    string Description,
    IReadOnlyCollection<string> Genres,
    IReadOnlyCollection<string> Tags,
    IReadOnlyCollection<string> Playlists);

/// <summary>Assigns categories by rules. Every assignment carries its reasons.</summary>
public sealed class Classifier
{
    private readonly IOrganizerOptions _options;
    private readonly List<Rule> _rules;

    public Classifier(IOrganizerOptions options)
    {
        _options = options;
        _rules = options.Categories
            .Where(c => c.Enabled && !string.IsNullOrWhiteSpace(c.Name))
            .Select(c => new Rule(c.Name.Trim(), Set(c.Channels), Set(c.Playlists), Set(c.Genres), Pattern(c.Keywords), Pattern(c.Exclude)))
            .ToList();
    }

    public Dictionary<string, List<string>> Classify(VideoSource video)
    {
        var title = Text.Normalize(video.Title);
        var channel = Text.Normalize(video.Channel);
        // The end of a description is mostly links, sponsors and social handles.
        var length = Math.Clamp(_options.DescriptionLength, 0, video.Description.Length);
        var description = Text.Normalize(video.Description[..length]);
        var threshold = Math.Max(1, _options.Threshold);
        var tags = string.Join(" | ", video.Tags.Select(Text.Normalize));
        var result = new Dictionary<string, List<string>>();

        foreach (var rule in _rules)
        {
            var reasons = new List<string>();
            if (rule.Channels.Contains(channel))
            {
                reasons.Add("channel: " + video.Channel);
            }

            reasons.AddRange(video.Playlists.Where(p => rule.Playlists.Contains(Text.Normalize(p))).Select(p => "playlist: " + p));
            if (reasons.Count > 0)
            {
                result.TryAdd(rule.Category, reasons);
                continue;
            }

            if (rule.Exclude?.IsMatch(string.Join(" | ", title, tags, description, channel)) == true)
            {
                continue;
            }

            var score = 0;
            foreach (var genre in video.Genres.Where(g => rule.Genres.Contains(Text.Normalize(g))))
            {
                score += threshold;
                reasons.Add("genre: " + genre);
            }

            score += Count(rule.Keywords, title, "title", _options.TitlePoints, reasons);
            score += Count(rule.Keywords, tags, "tag", _options.TagPoints, reasons);
            score += Count(rule.Keywords, description, "description", _options.DescriptionPoints, reasons);
            if (score >= threshold)
            {
                result.TryAdd(rule.Category, reasons);
            }
        }

        return result;
    }

    private static int Count(Regex? keywords, string text, string label, int points, List<string> reasons)
    {
        if (keywords is null || text.Length == 0 || points <= 0)
        {
            return 0;
        }

        // Distinct words only: repeating one word proves nothing more.
        var words = keywords.Matches(text).Select(m => m.Value).Distinct().ToList();
        reasons.AddRange(words.Select(w => $"{label}: {w}"));
        return words.Count * points;
    }

    private static HashSet<string> Set(IEnumerable<string>? names)
        => (names ?? []).Select(Text.Normalize).Where(n => n.Length > 0).ToHashSet();

    /// <summary>Matches whole words. A trailing * accepts any word ending.</summary>
    private static Regex? Pattern(IEnumerable<string>? phrases)
    {
        var parts = Set(phrases)
            .Where(p => p.Trim('*').Length > 0)
            .OrderByDescending(p => p.Length)
            .Select(p => Regex.Escape(p.TrimEnd('*')) + (p.EndsWith('*') ? @"\w*" : string.Empty))
            .ToList();
        return parts.Count == 0
            ? null
            : new Regex(@"(?<!\w)(?:" + string.Join('|', parts) + @")(?!\w)", RegexOptions.CultureInvariant);
    }

    private sealed record Rule(
        string Category, HashSet<string> Channels, HashSet<string> Playlists, HashSet<string> Genres, Regex? Keywords, Regex? Exclude);
}
