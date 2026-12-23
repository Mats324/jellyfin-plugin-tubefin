using System.Net.Mime;
using System.Text.Json;
using Jellyfin.Plugin.TubeFin.Core;
using MediaBrowser.Common.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.TubeFin.Server;

/// <summary>Used by the settings page. Administrators only.</summary>
[ApiController]
[Authorize(Policy = Policies.RequiresElevation)]
[Route("TubeFin")]
[Produces(MediaTypeNames.Application.Json)]
public class TubeFinController(Organizer organizer) : ControllerBase
{
    private const int ShownChanges = 100;

    [HttpGet("Status")]
    public object Status() => new { organizer.Running, organizer.Progress, organizer.LastResult };

    /// <summary>Shows what the given settings would do, without saving them or changing anything.</summary>
    [HttpPost("Preview")]
    public async Task<object> Preview([FromBody] PluginConfiguration options, CancellationToken cancellationToken)
    {
        var plan = await organizer.Preview(options, cancellationToken).ConfigureAwait(false);
        return new
        {
            plan.Videos,
            plan.Items,
            plan.Waiting,
            plan.FeedsIgnored,
            Edited = plan.Manual.Count,
            Changes = plan.Changes.Count,
            Samples = Sample(plan.Changes).Select(c => new { Before = c.Live, c.After, c.Channel, c.Reasons }),
            Collections = plan.Collections.Select(c => new { Name = c.Key, c.Value.Members.Count, c.Value.Parts }),
            Uncategorized = plan.Uncategorized.OrderByDescending(u => u.Value).Select(u => new { Channel = u.Key, Count = u.Value })
        };
    }

    [HttpPost("Organize")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Organize() => organizer.TryStart(o => o.Organize(null, CancellationToken.None)) ? Accepted() : Conflict();

    [HttpPost("Restore")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Restore() => organizer.TryStart(o => o.Restore(CancellationToken.None)) ? Accepted() : Conflict();

    [HttpPost("Erase")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public IActionResult Erase() => organizer.TryStart(o => o.Erase(CancellationToken.None)) ? Accepted() : Conflict();

    [HttpGet("Presets/{language}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Category[]> Preset(string language)
    {
        var type = typeof(Plugin);
        using var stream = language is "en" or "it"
            ? type.Assembly.GetManifestResourceStream($"{type.Namespace}.Presets.{language}.json")
            : null;
        return stream is null ? NotFound() : JsonSerializer.Deserialize<Category[]>(stream)!;
    }

    /// <summary>Spreads the examples over the whole library instead of showing one channel.</summary>
    private static IEnumerable<PlannedChange> Sample(IReadOnlyList<PlannedChange> changes)
    {
        var step = Math.Max(1, (changes.Count + ShownChanges - 1) / ShownChanges);
        return changes.Where((_, i) => i % step == 0);
    }
}
