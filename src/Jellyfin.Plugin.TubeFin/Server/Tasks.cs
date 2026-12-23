using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Tasks;

namespace Jellyfin.Plugin.TubeFin.Server;

/// <summary>Shows up in Dashboard, Scheduled Tasks. Without automatic mode it only runs when started by hand.</summary>
public class OrganizeTask(Organizer organizer) : IScheduledTask
{
    public string Name => "Organize YouTube videos";

    public string Key => "TubeFinOrganize";

    public string Description => "Updates categories, titles, tags and collections in the libraries chosen in the TubeFin settings.";

    public string Category => "TubeFin";

    public Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
    {
        // In automatic mode the scan itself ends by organizing.
        return organizer.Scanning
            ? throw new InvalidOperationException("A library scan is running. Try again when it has finished.")
            : organizer.Organize(progress, cancellationToken);
    }

    public IEnumerable<TaskTriggerInfo> GetDefaultTriggers() => [];
}

/// <summary>New videos appear with a library scan, so that is when automatic mode works.</summary>
public class PostScanTask(Organizer organizer) : ILibraryPostScanTask
{
    public Task Run(IProgress<double> progress, CancellationToken cancellationToken)
        => Plugin.Instance?.Configuration.AutoRun == true ? organizer.Organize(progress, cancellationToken) : Task.CompletedTask;
}
