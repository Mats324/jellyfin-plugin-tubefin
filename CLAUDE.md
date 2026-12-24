# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

TubeFin is a Jellyfin plugin (C#, .NET 10) that sorts YouTube videos into categories by editable rules, cleans their metadata and builds collections. README.md describes it for users; README.it.md is its Italian version, so change both together.

**No separate interface:** results must appear in Jellyfin itself, through standard fields and collections, so that every client shows them.

## Commands

```sh
dotnet test tests/Jellyfin.Plugin.TubeFin.Tests                               # all tests
dotnet test tests/Jellyfin.Plugin.TubeFin.Tests --filter PlannerTests         # one class or test
python tools/package.py --url https://example.com/download                    # zip and manifest in dist/
```

To release, raise `<Version>` in the plugin's csproj and push the matching tag, such as `v0.2.0.0`. The workflow tests, packages and publishes it.

## Architecture

- `Core/` has no Jellyfin dependency. `Planner.Build(library, state, options)` returns a `Plan` and writes nothing. Rules are in `Classifier`, per-item values in `Metadata`, and the data that cannot be computed again in `StateStore` (`<data>/tubefin/state.json`, outside the plugin folder that updates replace).
- `Server/` reads the library, carries out the plan (`Organizer`, one operation at a time) and holds the API for the settings page. Originals are saved before each batch is written.
- `Web/` is the settings page. Its tabs follow the user's path: what to work on, rules, results, preview, data. Destructive actions stay in the last one, away from Save. All its text is in `strings` in `config.js`, in English and Italian.

## Rules that are easy to break

- **User edits always win.** A difference between Jellyfin and `ItemRecord.Applied` is a user edit, kept in `PluginState.Manual`. `Applied` includes confirmed edits, so restoring must go through `Metadata.Restored`.
- **Never write during a library scan.** A metadata refresh that is already running overwrites the change, sometimes leaving our locks in place. `Metadata.Absorb` tells such refreshes from user edits; mistaking one for the other makes junk permanent. Automatic mode runs as a post-scan task, when refreshes are over.
- `Core/Layout.cs` owns one marked block in the server's custom CSS and must never touch the rest. It depends on class names of jellyfin-web, so check it by eye after a Jellyfin update. The web client caches the CSS for a minute.
- Groups hold collections and never other groups. A user can still build a loop by hand, which `CollectionWriter.Parts` avoids closing.
- `library.GetItemById` throws on an empty ID.
- `Jellyfin.*` and `SkiaSharp` packages must match the server version and are never shipped with the plugin.
- Jellyfin's custom element polyfill takes `createElement(tag, 'emby-…')` with a plain string, and its text fields fail when created without a parent, so those are plain elements with the `emby-*` classes.

## Privacy is a feature

- No network code: `PrivacyTests` fails if the plugin references a `System.Net` client.
- Log messages never contain titles, channels, collection names or exception messages, which may quote them. Users paste logs in public.
- Every API endpoint requires an administrator.
- `tools/package.py` refuses a DLL that contains the builder's folders.
- Examples in code, tests, presets and docs must not come from anyone's real library.

## The FaserF YouTube plugin

Many users get their videos from it, and its habits shape the code (seen in 1.2.2.0):

- Signed out, it fills the feed folders (`01 - …` to `07 - …`, Watch Later included) with one generic search. Feeds are ignored, except Watch Later when it differs from Trends.
- Each sync deletes the files of videos no longer in the fetched list, so nothing personal may live only in the `.nfo`.
- It names videos `S01E1234 - Channel - Title [YouTubeVideo-ID]` and music `1234 - Channel - Title [YouTubeAudio-ID]`, with numbers computed from the ID.

## Testing against Jellyfin

Unit tests do not cover `Server/` or `Web/`. Use a separate instance, never a real one: run `jellyfin` with its own `--datadir`, `--configdir`, `--cachedir` and `--logdir`, and another port in `network.xml`. A loaded plugin DLL is locked on Windows: stop the server, or install the new version in its own `plugins/TubeFin_<version>` folder.
