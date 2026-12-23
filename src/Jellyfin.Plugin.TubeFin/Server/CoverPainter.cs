using System.Text;
using SkiaSharp;

namespace Jellyfin.Plugin.TubeFin.Server;

/// <summary>Draws collection covers: four video thumbnails above the collection name.</summary>
public static class CoverPainter
{
    private const int Width = 600;
    private const int Height = 900; // The 2:3 shape Jellyfin uses for collections.
    private const int PictureHeight = 640;
    private const int Margin = 40;

    public static byte[] Paint(string name, string color, IEnumerable<string> picturePaths)
    {
        var pictures = new List<SKBitmap>();
        try
        {
            foreach (var path in picturePaths)
            {
                // Broken or empty thumbnails decode to nothing and are skipped.
                if (File.Exists(path) && SKBitmap.Decode(path) is { Width: > 0 } picture)
                {
                    pictures.Add(picture);
                }

                if (pictures.Count == 4)
                {
                    break;
                }
            }

            return Paint(name, color, pictures);
        }
        finally
        {
            pictures.ForEach(p => p.Dispose());
        }
    }

    private static byte[] Paint(string name, string color, List<SKBitmap> pictures)
    {
        using var surface = SKSurface.Create(new SKImageInfo(Width, Height));
        var canvas = surface.Canvas;
        canvas.Clear(SKColor.TryParse(color, out var chosen) ? chosen.WithAlpha(255) : Color(name));

        var columns = pictures.Count == 4 ? 2 : 1;
        var shown = columns == 2 ? 4 : Math.Min(pictures.Count, 2);
        for (var i = 0; i < shown; i++)
        {
            var width = (float)Width / columns;
            var height = (float)PictureHeight / (shown / columns);
            var target = SKRect.Create(i % columns * width, i / columns * height, width, height);
            using var image = SKImage.FromBitmap(pictures[i]);
            canvas.DrawImage(image, Crop(pictures[i], width / height), target, new SKSamplingOptions(SKCubicResampler.Mitchell));
        }

        DrawName(canvas, name, shown > 0 ? PictureHeight : 0, chosen.Alpha > 0 && Brightness(chosen) > 150 ? SKColors.Black : SKColors.White);
        using var output = surface.Snapshot().Encode(SKEncodedImageFormat.Jpeg, 90);
        return output.ToArray();
    }

    private static SKRect Crop(SKBitmap picture, float ratio)
    {
        float width = picture.Width;
        float height = picture.Height;

        // YouTube's 4:3 thumbnails are 16:9 pictures between two black bands.
        if (Math.Abs((width / height) - (4f / 3)) < 0.02f)
        {
            height = width * 9 / 16;
        }

        var cropWidth = Math.Min(width, height * ratio);
        var cropHeight = Math.Min(height, width / ratio);
        return SKRect.Create((picture.Width - cropWidth) / 2, (picture.Height - cropHeight) / 2, cropWidth, cropHeight);
    }

    /// <summary>Uses the largest size at which the whole name fits without splitting words.</summary>
    private static void DrawName(SKCanvas canvas, string name, float top, SKColor text)
    {
        using var paint = new SKPaint { Color = text, IsAntialias = true };
        using var font = new SKFont(Typeface(name)) { Edging = SKFontEdging.Antialias };
        var lines = new List<string>();
        for (font.Size = 72; font.Size > 20; font.Size -= 2)
        {
            lines = Wrap(name, font);
            if (lines.TrueForAll(l => font.MeasureText(l) <= Width - (2 * Margin)) && lines.Count * font.Size * 1.2f <= Height - top - (2 * Margin))
            {
                break;
            }
        }

        var step = font.Size * 1.2f;
        var baseline = top + ((Height - top - (lines.Count * step)) / 2) + (font.Size * 0.95f);
        foreach (var line in lines)
        {
            canvas.DrawText(line, Width / 2f, baseline, SKTextAlign.Center, font, paint);
            baseline += step;
        }
    }

    private static List<string> Wrap(string text, SKFont font)
    {
        var lines = new List<string> { string.Empty };
        foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var candidate = (lines[^1] + " " + word).Trim();
            if (lines[^1].Length == 0 || font.MeasureText(candidate) <= Width - (2 * Margin))
            {
                lines[^1] = candidate;
            }
            else
            {
                lines.Add(word);
            }
        }

        return lines;
    }

    private static SKTypeface Typeface(string name)
    {
        var bold = SKTypeface.FromFamilyName(null, SKFontStyle.Bold) ?? SKTypeface.Default;
        var missing = name.EnumerateRunes().FirstOrDefault(r => !Rune.IsWhiteSpace(r) && !bold.ContainsGlyph(r.Value));
        return missing == default ? bold : SKFontManager.Default.MatchCharacter(null, SKFontStyle.Bold, null, missing.Value) ?? bold;
    }

    private static double Brightness(SKColor color) => (0.299 * color.Red) + (0.587 * color.Green) + (0.114 * color.Blue);

    /// <summary>A fixed hue per name, dark enough for white text.</summary>
    private static SKColor Color(string name)
    {
        var hash = name.Aggregate(2166136261u, (h, c) => (h ^ c) * 16777619u);
        return SKColor.FromHsl(hash % 360, 55, 24);
    }
}
