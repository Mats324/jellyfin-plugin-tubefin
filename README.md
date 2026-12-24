# TubeFin

*[Italiano](README.it.md)*

A Jellyfin plugin that sorts your YouTube videos into categories, and tidies up what other tools leave behind.

| Before | After |
| --- | --- |
| **Maple Science - Why the sky is blue** | **Why the sky is blue** |
| Genres: Education, YouTube | Genres: Science |
| Tags: maple science, maplescience, maple sci… | Tags: only those shared by several channels |

- **Categories by rules you can edit**: channels, playlists, keywords and YouTube genres. The preview shows why each video got its category.
- **Collections** for every category, with covers, and others that refill themselves by date, such as the latest 50 videos about one topic.
- **Video-shaped collections.** Jellyfin crops thumbnails into upright posters; choose a wide grid, a large grid or a list instead.
- **Your edits win.** Change a title, a genre or a tag in Jellyfin, and TubeFin keeps it.
- **Reversible.** The original metadata is saved before anything is changed, and *Restore originals* brings it back.
- **Private.** It never connects to the internet: no accounts, no AI, no statistics. See [Privacy](#privacy).
- **Yours to shape.** Every rule can be changed from the settings page, and the preview follows each change.

Categories and collections use standard Jellyfin fields, so they show up in every app. Only the layout of collections is limited to the web client.

> **Early version (0.x).** It works, but settings may still change between versions. Tested on Windows with Jellyfin 12.4; Linux and Docker have not been tried yet.

## Requirements

- Jellyfin 12.4 or later
- Videos already in a Jellyfin library, with the YouTube ID known from either:
  - the file name, such as `Title [dQw4w9WgXcQ].mkv`, the default of yt-dlp and many downloaders
  - the `.strm` files of the [FaserF YouTube plugin](https://github.com/FaserF/youtube-jellyfin)
  - a YouTube provider ID set by another metadata plugin

TubeFin does not download videos.

## Installation

**From a repository:** in *Dashboard → Plugins → Repositories*, add this address, then install TubeFin from the catalog and restart Jellyfin.

```
https://github.com/Mats324/jellyfin-plugin-tubefin/releases/latest/download/manifest.json
```

**By hand:** unzip the release into a folder named `TubeFin` inside Jellyfin's `plugins` folder, and restart Jellyfin.

## First use

1. Open *Dashboard → TubeFin* and, in **General**, choose the libraries that hold YouTube videos.
2. In **Categories**, press **Load starter categories**. They recognize common topics; your own channels make them much better.
3. Open **Preview**. Nothing is changed yet. Channels without a category are listed, and each can be assigned from there.
4. Press **Save and organize**.
5. In **General**, turn on the automation to organize new videos after every library scan.

## How rules work

| Rule | Effect |
| --- | --- |
| Channels, playlists | Always assign the category. The name must match exactly. |
| YouTube genres | Assign the category, unless an excluded word is present. |
| Keywords | Add 3 points in the title, 2 in the tags, 1 in the description. The category needs 3. All four numbers can be changed. |
| Exclude | Words that switch off the keywords and genres of that category. |

Case and accents do not matter. Keywords match whole words, and a final `*` accepts any ending: `math*` finds *maths* and *mathematics*.

*Export to share* saves the categories to a file and leaves out channels and playlists, which tell what you watch.

## What you can change

- **Per category:** its rules, whether it is in use, whether it gets a collection, the cover color.
- **Titles and descriptions:** phrases to remove, such as *(Official Video)*.
- **Genres and tags:** keep the YouTube genres too, tags to keep or remove always, how many, how common they must be.
- **Collections:** a text in front of the names, covers with thumbnails, with color only, or none, and any number of collections by date.
- **Covers for other collections:** optionally, TubeFin also draws the missing covers of collections made by you or by other plugins, if they hold YouTube videos.
- **Groups:** collections that hold other collections, like folders. Jellyfin still lists the inner ones on its Collections page too.
- **Layout of collections:** Jellyfin's own, wide grid, large grid with full titles, or list. See [Layout](#layout).
- **Channels to leave alone:** they get their original data back.

Changes apply from the next run, without restarting Jellyfin. *Data and privacy* can save all the settings to a file and load them again.

## Layout

Jellyfin has no setting for the shape of videos inside collections, so TubeFin adds a marked block to the custom CSS of the server and leaves the rest of it alone. This means that:

- it applies to every collection that holds episodes or videos, for all users
- it works in the web client and in the apps based on it, not in apps with their own design, such as those for TV. Moonfin has its own setting: under *Appearance → Details Page*, the *Stage*, *Premiere* and *Classic* styles show episodes wide
- a change shows up after about a minute, once the page is reloaded

Choosing *Jellyfin's own*, restoring the originals or uninstalling the plugin removes the block.

## Privacy

- TubeFin contains no code that connects to the network, and a test checks this for every version.
- Only administrators can open its settings or start it.
- It saves the original metadata and your edits in one file on your server, `data/tubefin/state.json`. On Linux and macOS only Jellyfin's own account can read it.
- Its log messages contain no titles, channels or collection names, so they are safe to share when asking for help.
- Other users see a collection only if they can open videos in it.
- Videos removed from Jellyfin are forgotten after 90 days, or as long as you choose.
- *Restore originals and erase TubeFin data* removes everything.

Jellyfin itself serves pictures to anyone who knows their address, without signing in. That includes collection covers: choose *Color and name only* or *None* if your server is reachable from the internet and this matters to you.

## Good to know

- Changed fields are locked in Jellyfin, so that metadata refreshes do not undo them. Turning an option off restores and unlocks the field.
- If the library saves `.nfo` files, Jellyfin writes the new values there too.
- Include `data/tubefin/state.json`, inside Jellyfin's data folder, in your backups. **Run *Restore originals* before uninstalling**, if you want the old metadata back.
- When the FaserF plugin is signed out, it fills Watch Later with generic search results. TubeFin notices, ignores them and tells you.

## Development

Requires the .NET 10 SDK.

```sh
dotnet test tests/Jellyfin.Plugin.TubeFin.Tests
python tools/package.py --url https://example.com/download   # zip and manifest in dist/
```

Pushing a tag such as `v0.2.0.0` builds a GitHub release with the zip and the manifest.

## License

GPL-3.0, as Jellyfin requires of plugins that link to its libraries.
