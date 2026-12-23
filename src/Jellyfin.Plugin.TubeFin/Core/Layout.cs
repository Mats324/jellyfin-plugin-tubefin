using System.Text.RegularExpressions;

namespace Jellyfin.Plugin.TubeFin.Core;

/// <summary>
/// Jellyfin's web client shows every collection member as an upright poster, which crops video thumbnails.
/// Only custom CSS can change that, so the plugin keeps one marked block in the server's custom CSS.
/// </summary>
public static partial class Layout
{
    private const string Start = "/* TubeFin start: written by the plugin, changes here are lost */";
    private const string End = "/* TubeFin end */";

    /// <summary>The item types with wide pictures. Movies and series keep their posters.</summary>
    private static readonly string[] Types = ["Episode", "Video", "MusicVideo"];

    /// <summary>Replaces the plugin's block in the custom CSS and leaves the rest as it is.</summary>
    public static string Merge(string? css, CollectionLayout layout)
    {
        var others = css ?? string.Empty;
        if (Block().IsMatch(others))
        {
            others = Block().Replace(others, string.Empty).TrimEnd();
        }

        return layout == CollectionLayout.Original ? others : $"{others}{(others.Length > 0 ? "\n\n" : string.Empty)}{Start}\n{Css(layout)}\n{End}\n";
    }

    private static string Css(CollectionLayout layout)
    {
        var rules = new List<string>
        {
            Rule(" [class*=\"cardPadder-\"]", "padding-bottom: 56.25%"),
            Rule(" .cardImageContainer", "background-size: cover")
        };
        switch (layout)
        {
            case CollectionLayout.Wide:
                rules.AddRange([Width("50%"), From(50, Width("33.3333%")), From(100, Width("25%")), From(150, Width("20%"))]);
                break;
            case CollectionLayout.Large:
                rules.AddRange([Width("100%"), From(35, Width("50%")), From(75, Width("33.3333%")), From(150, Width("25%"))]);
                rules.Add(Rule(" .cardText", "white-space: normal"));
                break;
            case CollectionLayout.List:
                rules.AddRange(
                [
                    Width("100%"),
                    Rule(" .cardBox", "align-items: center; display: flex; margin-bottom: .6em"),
                    Rule(" .cardScalable", "flex: none; width: 10em"),
                    From(50, Rule(" .cardScalable", "width: 15em")),
                    // Jellyfin centers with !important.
                    Rule(" .cardText", "padding-inline-start: 1em; text-align: start !important; white-space: normal"),
                    Rule(" .textActionButton", "text-align: start !important")
                ]);
                break;
        }

        return string.Join('\n', rules);
    }

    private static string Width(string width) => Rule(string.Empty, $"width: {width}");

    private static string From(int width, string rule) => $"@media (min-width: {width}em) {{ {rule} }}";

    private static string Rule(string part, string style)
        => $"{string.Join(", ", Types.Select(t => $".collectionItemsContainer > .card[data-type=\"{t}\"]{part}"))} {{ {style}; }}";

    [GeneratedRegex(@"\s*/\* TubeFin start.*?/\* TubeFin end \*/", RegexOptions.Singleline)]
    private static partial Regex Block();
}
