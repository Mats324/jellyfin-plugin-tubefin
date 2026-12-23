using System.Text.Json;

namespace Jellyfin.Plugin.TubeFin.Core;

/// <summary>Keeps the state in one JSON file, replaced atomically so that a crash cannot damage it.</summary>
public sealed class StateStore(string path)
{
    private static readonly JsonSerializerOptions _json = new() { WriteIndented = false };

    public PluginState Load()
    {
        if (!File.Exists(path))
        {
            return new PluginState();
        }

        using var stream = File.OpenRead(path);
        var state = JsonSerializer.Deserialize<PluginState>(stream, _json)
            ?? throw new InvalidDataException("The TubeFin state file is empty: " + path);
        return state.Version == 1
            ? state
            : throw new InvalidDataException($"The TubeFin state file has version {state.Version}, written by a newer plugin: {path}");
    }

    public void Save(PluginState state)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporary = path + ".tmp";
        var options = new FileStreamOptions { Mode = FileMode.Create, Access = FileAccess.Write, Share = FileShare.None };
        if (!OperatingSystem.IsWindows())
        {
            // Titles and tags tell what somebody watches: only the Jellyfin account may read them.
            options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
        }

        using (var stream = new FileStream(temporary, options))
        {
            JsonSerializer.Serialize(stream, state, _json);
            stream.Flush(true);
        }

        File.Move(temporary, path, true);
    }

    public void Delete()
    {
        File.Delete(path);
        File.Delete(path + ".tmp");
    }
}
