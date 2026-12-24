using System.Text.Json;
using Jellyfin.Plugin.TubeFin.Core;
using Jellyfin.Plugin.TubeFin.Server;
using MediaBrowser.Common.Api;
using Microsoft.AspNetCore.Authorization;
using SkiaSharp;
using Xunit;

namespace Jellyfin.Plugin.TubeFin.Tests;

public class TextTests
{
    [Theory]
    [InlineData(@"C:\YT\Chan\S01E1 - A [YouTubeVideo-dQw4w9WgXcQ].strm", "dQw4w9WgXcQ")]
    [InlineData("/media/Chan/A video [dQw4w9WgXcQ].mkv", "dQw4w9WgXcQ")]
    [InlineData("/media/Chan/A video [Remastered].mkv", null)]
    [InlineData("/media/[dQw4w9WgXcQ]/A video.mkv", null)]
    [InlineData(null, null)]
    public void FindsVideoId(string? path, string? expected) => Assert.Equal(expected, Text.VideoIdFromPath(path));

    [Theory]
    [InlineData("Chan - Title", "Title")]
    [InlineData("S01E4133 - Chan - Title", "Title")]
    [InlineData("Title [dQw4w9WgXcQ]", "Title")]
    [InlineData("Channel - Title", "Channel - Title")]
    [InlineData("Chan - ", "Chan -")]
    public void CleansTitles(string title, string expected) => Assert.Equal(expected, Text.CleanTitle(title, "Chan", "dQw4w9WgXcQ"));

    [Theory]
    [InlineData("/m/4379 - Chan - Title [YouTubeAudio-dQw4w9WgXcQ].strm", "4379 - Chan - Title", "Title")]
    [InlineData("/m/4379 - 1984 - Orwell [YouTubeAudio-dQw4w9WgXcQ].strm", "4379 - 1984 - Orwell", "1984 - Orwell")]
    [InlineData("/m/1984 - Orwell [dQw4w9WgXcQ].mkv", "1984 - Orwell", "1984 - Orwell")]
    public void RemovesOnlyMadeUpNumbers(string path, string title, string expected)
    {
        Assert.Equal("dQw4w9WgXcQ", Text.VideoIdFromPath(path));
        Assert.Equal(expected, Text.CleanTitle(title, "Chan", "dQw4w9WgXcQ", Text.IsNumbered(path)));
    }

    [Theory]
    [InlineData("Song (Official Video)", "(official video)", "Song")]
    [InlineData("Title | Channel News", "channel news", "Title")]
    [InlineData("Limiti", "i", "Limiti")]
    [InlineData("Ad", "ad", "Ad")]
    public void RemovesWholePhrases(string title, string phrase, string expected) => Assert.Equal(expected, Text.RemovePhrases(title, [phrase, " "]));

    [Fact]
    public void CleansDescriptions()
    {
        Assert.Equal("Real text", Text.CleanDescription("👤 Chan • 1K\n\nReal text"));
        Assert.Equal(string.Empty, Text.CleanDescription(null));
    }

    [Theory]
    [InlineData("YouTube: Chess openings", "Chess openings")]
    [InlineData("YouTube: ", "YouTube: ")]
    [InlineData("My YouTube: list", "My YouTube: list")]
    public void ShortensCollectionTitles(string name, string expected) => Assert.Equal(expected, Text.CollectionTitle(name));

    [Fact]
    public void ReadsFolders()
    {
        Assert.Equal("C#", Text.PlaylistFromFolder("Playlist - C# [YouTubePlaylist-PL1]"));
        Assert.Equal("Maple Science", Text.ChannelFromFolder("Maple Science [UC0123456789abcdefghijkl]"));
        Assert.Null(Text.ChannelFromFolder("Season 01"));
    }
}

public class ClassifierTests
{
    private static bool Matches(Category rule, string title = "", string description = "", string[]? tags = null, string[]? genres = null, string channel = "", string[]? playlists = null)
    {
        rule.Name = "C";
        return new Classifier(new PluginConfiguration { Categories = [rule] }).Classify(new VideoSource(title, channel, description, genres ?? [], tags ?? [], playlists ?? [])).ContainsKey("C");
    }

    [Theory]
    [InlineData("universita", "Vita all'Università", true)]
    [InlineData("c#", "Impara C# oggi", true)]
    [InlineData("ai", "Mai dire mai", false)]
    [InlineData("matematic*", "I matematici", true)]
    [InlineData("matematic", "I matematici", false)]
    [InlineData("*", "Anything", false)]
    [InlineData("a(b", "x a(b y", true)]
    public void MatchesWholeWords(string keyword, string title, bool expected) => Assert.Equal(expected, Matches(new Category { Keywords = [keyword] }, title));

    [Fact]
    public void AcceptsTextCutInsideAnEmoji()
    {
        var rule = new Category { Keywords = ["docker"] };
        Assert.True(Matches(rule, "docker \ud83e", new string('x', 499) + "🧪"));
    }

    [Fact]
    public void NeedsEnoughEvidence()
    {
        var rule = new Category { Keywords = ["docker"] };
        Assert.False(Matches(rule, description: "docker docker docker"));
        Assert.False(Matches(rule, tags: ["docker"]));
        Assert.True(Matches(rule, tags: ["docker"], description: "docker"));
    }

    [Fact]
    public void ExcludeStopsKeywordsAndGenresButNotNames()
    {
        var rule = new Category { Keywords = ["server"], Genres = ["Gaming"], Exclude = ["game server"], Playlists = ["P"], Channels = ["Chan"] };
        const string Title = "My game server";
        Assert.False(Matches(rule, Title, genres: ["Gaming"]));
        Assert.True(Matches(rule, Title, playlists: ["p"]));
        Assert.True(Matches(rule, Title, channel: "CHAN"));
        Assert.True(Matches(rule, "Other", genres: ["gaming"]));
    }

    [Theory]
    [InlineData("en")]
    [InlineData("it")]
    public void PresetsAreValid(string language)
    {
        using var stream = typeof(Plugin).Assembly.GetManifestResourceStream($"Jellyfin.Plugin.TubeFin.Presets.{language}.json")!;
        var categories = JsonSerializer.Deserialize<Category[]>(stream)!;
        Assert.Equal(categories.Length, categories.Select(c => c.Name).Distinct().Count());
        Assert.All(categories, c => Assert.NotEmpty(c.Name));
        Assert.All(categories, c => Assert.Empty(c.Channels));
        _ = new Classifier(new PluginConfiguration { Categories = categories });
    }
}

public class LayoutTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("body { color: red; }")]
    [InlineData("/* mine */\n.a { margin: 0; }")]
    public void LeavesTheRestOfTheCssAlone(string? css)
    {
        var wide = Layout.Merge(css, CollectionLayout.Wide);
        var list = Layout.Merge(wide, CollectionLayout.List);
        Assert.StartsWith(css ?? string.Empty, wide);
        Assert.Equal(wide, Layout.Merge(wide, CollectionLayout.Wide));
        Assert.Equal(Layout.Merge(css, CollectionLayout.List), list);
        Assert.Equal(css ?? string.Empty, Layout.Merge(list, CollectionLayout.Original));
    }

    [Fact]
    public void KeepsCssAddedAfterTheBlock()
        => Assert.Equal("a { }\nb { }", Layout.Merge(Layout.Merge("a { }", CollectionLayout.Large) + "b { }", CollectionLayout.Original));

    [Fact]
    public void WithoutALayoutNothingIsRewritten() => Assert.Equal("a { }\n\n", Layout.Merge("a { }\n\n", CollectionLayout.Original));
}

public class PlannerTests
{
    private readonly PluginConfiguration _options = new()
    {
        MinTagChannels = 2,
        SmartCollections =
        [
            new() { Name = "Recent", Order = CollectionOrder.RecentlyAdded, Size = 2 },
            new() { Name = "Oldest", Order = CollectionOrder.OldestPublished, Size = 2 }
        ],
        Categories = [new() { Name = "Mat", Keywords = ["limiti"] }, new() { Name = "Studio", Keywords = ["analisi"] }]
    };

    private readonly PluginState _state = new();
    private readonly Dictionary<Guid, LibraryVideo> _library = [];

    public PlannerTests()
    {
        Add(1, "v1", "A");
        Add(2, "v2", "B");
        Add(3, "v3", "C");
    }

    private static Guid Id(int n) => new(n, 0, 0, new byte[8]);

    private void Add(int id, string video, string channel, string? feed = null, string? playlist = null, bool ready = true)
        => _library[Id(id)] = new LibraryVideo
        {
            Id = Id(id), Video = video, VideoId = video, Channel = channel, Feed = feed, Playlist = playlist, Ready = ready,
            Added = new DateTime(2026, 1, id), Published = new DateTime(2020, 1, id),
            Live = new ItemValues { Name = channel + " - I limiti", Overview = "👤 x\nTesto", Genres = ["Education"], Tags = ["analisi", "solo " + channel] }
        };

    private Plan Build() => Planner.Build(_library.Values, _state, _options);

    /// <summary>Does what the server part does with a plan.</summary>
    private Plan Apply()
    {
        var plan = Build();
        foreach (var (video, edits) in plan.Manual)
        {
            _state.Manual[video] = edits;
        }

        foreach (var (id, record) in plan.Confirmed)
        {
            _state.Items[id] = record;
        }

        foreach (var c in plan.Changes)
        {
            _state.Items[c.Id] = new ItemRecord { Video = c.Video, Channel = c.Channel, Original = c.Original, Applied = c.After };
            _library[c.Id] = _library[c.Id] with { Live = c.After };
        }

        return plan;
    }

    private ItemValues Live(int id) => _library[Id(id)].Live;

    private void Edit(int id, Func<ItemValues, ItemValues> edit) => _library[Id(id)] = _library[Id(id)] with { Live = edit(Live(id)) };

    [Fact]
    public void OrganizesOnceAndThenHasNothingToDo()
    {
        var plan = Apply();
        Assert.Equal("I limiti", Live(1).Name);
        Assert.Equal("Testo", Live(1).Overview);
        Assert.Equal(["Mat"], Live(1).Genres);
        Assert.Equal(["analisi"], Live(1).Tags);
        Assert.Equal(["Genres", "Name", "Overview", "Tags"], Live(1).Locked);
        Assert.Equal(3, plan.Collections["Mat"].Members.Count);
        Assert.Empty(Build().Changes);
    }

    [Fact]
    public void GroupsHoldOnlyCollectionsThatExist()
    {
        _options.CollectionPrefix = "YT";
        _options.Categories = [.. _options.Categories, new() { Name = "Empty", Keywords = ["nothing"] }];
        _options.CollectionGroups =
        [
            new() { Name = "Group", Collections = ["Mat", " Recent ", "Mat", "Empty", "Missing", "Outer", "Group"] },
            new() { Name = "Outer", Collections = ["Group"] },
            new() { Name = "Mat", Collections = ["Recent"] },
            new() { Name = " ", Collections = ["Mat"] }
        ];

        var found = Build().Collections;
        Assert.Equal(["YT Mat", "YT Recent"], found["YT Group"].Parts);
        Assert.Equal(3, found["YT Group"].Members.Count);
        Assert.Equal("YT Group", found.Keys.Last());
        Assert.DoesNotContain("YT Outer", found.Keys);
        Assert.Empty(found["YT Mat"].Parts);
    }

    [Fact]
    public void ManualEditsWinAndMoveTheVideo()
    {
        Apply();
        Edit(1, v => v with { Name = "Mio", Genres = ["Studio"], Tags = ["mio"] });
        Apply();
        _options.Categories = [new() { Name = "Mat", Keywords = ["niente"] }, new() { Name = "Studio", Keywords = ["analisi"] }];
        var plan = Apply();
        Assert.Equal(("Mio", "Studio", "mio"), (Live(1).Name, Live(1).Genres.Single(), Live(1).Tags.Single()));
        Assert.Equal([Id(1)], plan.Collections["Studio"].Members);
        Assert.Empty(plan.Collections["Mat"].Members);
    }

    [Fact]
    public void AMetadataResetIsNotAnEdit()
    {
        var original = Live(1);
        Apply();
        Edit(1, _ => original);
        Assert.Empty(Apply().Manual);
        Assert.Equal(["Mat"], Live(1).Genres);
    }

    [Fact]
    public void ARefreshIsNotAnEditAndRenewsTheOriginal()
    {
        Apply();
        Edit(1, v => v with { Overview = "👤 x • 2K\nNuovo", Tags = ["analisi", "fresco"], Locked = [] });
        Assert.Empty(Apply().Manual);
        Assert.Equal("Nuovo", Live(1).Overview);
        Assert.Equal(["analisi"], Live(1).Tags);
        Assert.Equal(["analisi", "fresco"], _state.Items[Id(1)].Original.Tags);
        Assert.Equal("A - I limiti", _state.Items[Id(1)].Original.Name);
        Assert.Empty(Build().Changes);
    }

    [Fact]
    public void ARefreshThatOverlappedTheWriteIsNotAnEdit()
    {
        var original = Live(1);
        Apply();
        Edit(1, v => v with { Overview = "👤 x • 9K\nTesto", Tags = original.Tags }); // locks still there
        Assert.Empty(Apply().Manual);
        Assert.Equal(("Testo", "analisi"), (Live(1).Overview, Live(1).Tags.Single()));
    }

    [Fact]
    public void ARecreatedItemKeepsEditsAndOriginals()
    {
        Apply();
        Edit(1, v => v with { Tags = ["analisi", "mio"] });
        Apply();
        var written = Live(1);
        _library.Remove(Id(1));
        Add(9, "v1", "A");
        Edit(9, _ => written with { Locked = [] }); // read back from the .nfo file
        Apply();
        Assert.Equal(["analisi", "mio"], Live(9).Tags.Order());
        Assert.Equal("A - I limiti", _state.Items[Id(9)].Original.Name);
    }

    [Fact]
    public void SwitchingAnOptionOffBringsTheOriginalBack()
    {
        Apply();
        _options.CleanTitles = false;
        _options.SetGenres = false;
        var plan = Apply();
        Assert.Equal("A - I limiti", Live(1).Name);
        Assert.Equal(["Education"], Live(1).Genres);
        Assert.Equal(["Overview", "Tags"], Live(1).Locked);
        Assert.Equal(3, plan.Collections["Mat"].Members.Count);
        Assert.Empty(Build().Changes);
    }

    [Fact]
    public void RestoreKeepsConfirmedAndNewEdits()
    {
        Apply();
        Edit(1, v => v with { Genres = ["Studio"], Tags = ["mio"] });
        Apply();
        Edit(1, v => v with { Name = "Nuovo" });
        var restored = Metadata.Restored(Live(1), _state.Items[Id(1)], _state.Manual["v1"]);
        Assert.Equal(("Nuovo", "👤 x\nTesto"), (restored.Name, restored.Overview));
        Assert.Equal(["Studio"], restored.Genres);
        Assert.Equal(["mio", "solo A"], restored.Tags.Order());
        Assert.Empty(restored.Locked);
    }

    [Fact]
    public void TheUsersOwnLocksStay()
    {
        Edit(1, v => v with { Locked = ["Name", "Cast"] });
        Apply();
        _options.CleanTitles = false;
        Apply();
        Assert.Contains("Name", Live(1).Locked);
        Assert.Contains("Cast", Live(1).Locked);
    }

    [Fact]
    public void WatchLaterIsUsedOnlyWhenReal()
    {
        Add(4, "v4", "D", feed: "04 - Watch Later");
        Add(5, "v5", "E", feed: "06 - Trends");
        Assert.Equal(4, Build().Videos);
        Add(6, "v4", "D", feed: "06 - Trends");
        var plan = Build();
        Assert.Equal(3, plan.Videos);
        Assert.True(plan.FeedsIgnored);
    }

    [Fact]
    public void UnreadVideosWait()
    {
        Add(4, "v4", "D", ready: false);
        var plan = Build();
        Assert.Equal((3, 1), (plan.Videos, plan.Waiting));
    }

    [Fact]
    public void ACopyIsNeitherListedTwiceNorNew()
    {
        Add(8, "v1", "P", playlist: "P");
        var plan = Build();
        Assert.Equal(3, plan.Collections["Mat"].Members.Count);
        Assert.Equal([Id(3), Id(2)], plan.Collections["Recent"].Members);
        Assert.Equal([Id(1), Id(2)], plan.Collections["Oldest"].Members);
    }

    [Fact]
    public void TagsSurviveWhenOtherChannelsLeave()
    {
        Apply();
        _library.Remove(Id(2));
        _library.Remove(Id(3));
        Assert.Empty(Build().Changes);
    }

    [Fact]
    public void AnIgnoredChannelGetsItsOriginalBack()
    {
        var original = Live(1);
        Apply();
        _options.IgnoredChannels = ["a"];
        var plan = Apply();
        Assert.True(Metadata.Same(original, Live(1)));
        Assert.Equal((2, 2), (plan.Videos, plan.Collections["Mat"].Members.Count));
        Assert.Empty(Build().Changes);
        _options.IgnoredChannels = [];
        Apply();
        Assert.Equal("I limiti", Live(1).Name);
        Assert.Empty(_state.Manual);
    }

    [Fact]
    public void EverySettingTakesEffectAtOnce()
    {
        Apply();
        _options.TitleRemovals = ["I "];
        _options.KeepOriginalGenres = true;
        _options.AlwaysKeepTags = ["Solo A"];
        _options.NeverKeepTags = ["analisi"];
        _options.CollectionPrefix = "YT";
        _options.Categories[1].CreateCollection = false;
        _options.SmartCollections = [new() { Name = "New Mat", Category = "Mat", Order = CollectionOrder.NewestPublished, Size = 1 }];
        var plan = Apply();
        Assert.Equal("limiti", Live(1).Name);
        Assert.Equal(["Education", "Mat"], Live(1).Genres.Order());
        Assert.Equal(["solo A"], Live(1).Tags);
        Assert.Equal(["YT Mat", "YT New Mat"], plan.Collections.Keys.Order());
        Assert.Equal([Id(3)], plan.Collections["YT New Mat"].Members);
        Assert.Empty(Build().Changes);
        _options.Categories[0].Enabled = false;
        Assert.Equal(["Education"], Build().Changes[0].After.Genres);
    }

    [Fact]
    public void PointsAndThresholdAreConfigurable()
    {
        _options.TitlePoints = 0;
        Assert.Empty(Build().Collections["Mat"].Members);
        _options.TagPoints = 5;
        _options.Threshold = 5;
        Assert.Equal(3, Build().Collections["Studio"].Members.Count);
        _options.DescriptionLength = -1;
        _options.MaxTags = -1;
        _ = Build();
    }

    [Fact]
    public void ReportsChannelsWithoutCategory()
    {
        _options.Categories = [new() { Name = "X", Channels = ["A"] }];
        Assert.Equal(["B", "C"], Build().Uncategorized.Keys.Order());
    }
}

public class PrivacyTests
{
    [Fact]
    public void ThePluginCannotReachTheNetwork()
        => Assert.DoesNotContain(typeof(Plugin).Assembly.GetReferencedAssemblies(), a => a.Name!.StartsWith("System.Net", StringComparison.Ordinal) && a.Name != "System.Net.Mime" && a.Name != "System.Net.Mail");

    [Fact]
    public void OnlyAdministratorsReachTheApi()
    {
        var policy = typeof(TubeFinController).GetCustomAttributes(typeof(AuthorizeAttribute), true).Cast<AuthorizeAttribute>().Single();
        Assert.Equal(Policies.RequiresElevation, policy.Policy);
        Assert.DoesNotContain(typeof(TubeFinController).GetMethods(), m => m.IsDefined(typeof(AllowAnonymousAttribute), true));
    }

    [Fact]
    public void NothingHappensByDefault()
    {
        var options = new PluginConfiguration();
        Assert.False(options.AutoRun);
        Assert.Empty(options.Libraries);
        Assert.Empty(options.Categories);
    }
}

public sealed class FileTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("tubefin").FullName;

    public void Dispose() => Directory.Delete(_folder, true);

    [Fact]
    public void StateRoundTrips()
    {
        var store = new StateStore(Path.Combine(_folder, "sub", "state.json"));
        Assert.Empty(store.Load().Items);
        var id = Guid.NewGuid();
        store.Save(new PluginState
        {
            Items = { [id] = new ItemRecord { Video = "v", Original = new ItemValues { Name = "Perché 🧪" } } },
            Manual = { ["v"] = new ManualEdits { AddedTags = ["mio"] } }
        });
        var loaded = store.Load();
        Assert.Equal("Perché 🧪", loaded.Items[id].Original.Name);
        Assert.Equal(["mio"], loaded.Manual["v"].AddedTags);
    }

    [Fact]
    public void ADamagedStateStopsInsteadOfStartingOver()
    {
        var path = Path.Combine(_folder, "state.json");
        File.WriteAllText(path, "{\"Items\":");
        Assert.ThrowsAny<Exception>(() => new StateStore(path).Load());
        File.WriteAllText(path, "{\"Version\":2}");
        Assert.Throws<InvalidDataException>(() => new StateStore(path).Load());
    }

    [Fact]
    public void PaintsCoversEvenWithBrokenPictures()
    {
        var good = Path.Combine(_folder, "good.png");
        var bad = Path.Combine(_folder, "bad.jpg");
        using (var bitmap = new SKBitmap(480, 360))
        using (var file = File.Create(good))
        {
            bitmap.Encode(file, SKEncodedImageFormat.Png, 90);
        }

        File.WriteAllText(bad, "not a picture");
        foreach (var pictures in new string[][] { [], [bad], [good, bad], [good, good, good, good, good] })
        {
            using var cover = SKBitmap.Decode(CoverPainter.Paint("Psicologia e crescita personale", "#ffee00", pictures));
            Assert.Equal((600, 900), (cover.Width, cover.Height));
        }
    }
}
