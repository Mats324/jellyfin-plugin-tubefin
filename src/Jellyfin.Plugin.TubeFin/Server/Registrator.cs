using Jellyfin.Plugin.TubeFin.Core;
using MediaBrowser.Common.Configuration;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Plugins;
using Microsoft.Extensions.DependencyInjection;

namespace Jellyfin.Plugin.TubeFin.Server;

public class Registrator : IPluginServiceRegistrator
{
    public void RegisterServices(IServiceCollection serviceCollection, IServerApplicationHost applicationHost)
    {
        // Outside the plugin's own folder, which is replaced at every update.
        serviceCollection.AddSingleton(p => new StateStore(
            Path.Combine(p.GetRequiredService<IApplicationPaths>().DataPath, "tubefin", "state.json")));
        serviceCollection.AddSingleton<LibraryReader>();
        serviceCollection.AddSingleton<CollectionWriter>();
        serviceCollection.AddSingleton<Organizer>();
    }
}
