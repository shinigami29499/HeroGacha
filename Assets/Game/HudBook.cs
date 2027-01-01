using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>All heroes, and the page of one of them.
/// Gallery: every hero once as a tall card in a grid, the classes as a column of filters at the left; a star marks who is in the team, and the way to the team page stands at the upper right.
/// Page: the hero cut out, large, with the name, the numbers and the skills; a tap on a skill opens its page (HudSkill.cs), where the text and every marked word stand in large letters.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- the large pictures

    /// <summary>A large picture. In memory only while its page is open. part: what is seen of the drawing.</summary>
    class Large { public string page; public Slab on; public string file; public Rect part; public Func<Pic> old; public float window; public Texture held; public Slab film; public string loop; public Vector2Int grid; }          // film, loop, grid: the moving card over it and the size of its picture (HudFilm.cs), only for the drawing "portrait"
    readonly List<Large> larges = new();
    void Late(string page, Slab s, Kit k, string name, Func<Pic> old, bool moving = true) { var l = new Large { page = page, on = s, file = k.art == null ? null : File(k, name), part = s.part, old = old }; larges.Add(l); if (name == "portrait") { var size = s.rectTransform.sizeDelta; l.window = size.x / size.y; if (moving) Film(l, k); } }
    // A tall, narrow card shows every hero alike: head to waist, the face the same size and at the same height (owner, 31 December 2026). The drawing is only cut, never drawn out.
    // Where the face is, in points of the 720 x 1008 card: between the eyes, and from there down to the chin (the numbers of "head" in Tools/cards.py; Evamor's own, beside her sister).
    static readonly Dictionary<string, Vector3> Faces = new() { { "lin", new(358, 262, 68) }, { "evamor", new(438, 262, 68) }, { "severine", new(338, 260, 82) }, { "lielle", new(362, 262, 66) }, { "tansy", new(352, 262, 88) }, { "reinhart", new(359, 262, 66) }, { "suyin", new(358, 264, 90) }, { "nashira", new(360, 265, 66) }, { "isveig", new(356, 264, 70) } };
    const float Narrow = .65f, ToWaist = 10.5f, EyesAt = .27f;          // below this width to height; the card shows this many times the way from eyes to chin, with the eyes this far down
    static Rect Waist(float shape, float own, Vector3 face)
    {
        float h = Mathf.Min(1, ToWaist * face.z / 1008), w = h * shape / own; return new Rect(Mathf.Clamp(face.x / 720 - w / 2, 0, 1 - w), 1 - Mathf.Clamp(face.y / 1008 - EyesAt * h, 0, 1 - h) - h, w, h);
    }
    /// <summary>Loads the pictures of this page. They are given back when nothing of the page is seen any more (Away).</summary>
    void Hold(string page)
    {
        foreach (var l in larges)
        {
            if (l.page != page || l.on.picture) continue; l.held = l.file == null ? null : Resources.Load<Texture>(l.file); if (l.window > 0 && l.held) l.part = l.window < Narrow && Faces.TryGetValue(l.file.Split('/')[1], out var f) ? Waist(l.window, (float)l.held.width / l.held.height, f) : Behind(l.window, (float)l.held.width / l.held.height, .5f, 0, 1);          // a card is 5:7, a drawing not yet redone is taller and is cut at the foot
            var p = l.held ? new Pic { from = l.held, part = l.part } : l.old(); l.on.picture = p.from; l.on.part = p.part; l.on.SetAllDirty();
        }
        Choose(page);
    }
    void Leave(Large l)
    {
        Dark(l); if (!l.on.picture) return; l.on.picture = null; l.on.SetAllDirty(); var t = l.held; l.held = null; if (!t) return; foreach (var x in larges) if (x.held == t) return; Resources.UnloadAsset(t);          // another page may still show the same drawing
    }

    /// <summary>Only for checks: how many large pictures a page has ("hero" or "heroes"), how many show their drawing now, how many show nothing, and how many of the drawings are in memory (known by name and size).</summary>
    public static (int all, int drawn, int empty, int loaded) Larges(string page = "hero")
    {
        int all = 0, n = 0, bare = 0, there = 0; foreach (var l in one.larges) { if (l.page != page) continue; all++; if (l.on.picture == null) bare++; else if (l.held && l.on.picture == l.held) n++; }
        foreach (var t in Resources.FindObjectsOfTypeAll<Texture2D>()) if (t.name == "portrait" && t.width == 668 || t.name.StartsWith("skill") && t.width is 440 or 176) there++;
        return (all, n, bare, there);
    }

    // ---------------------------------------------------------------- who there is

    /// <summary>Every hero once, in the order of the classes. A class without a hero of its own, drawn and named, does not count.</summary>
    static List<Job> Everybody() { var list = new List<Job>(); var names = new HashSet<string>(); foreach (Job j in Enum.GetValues(typeof(Job))) { var k = Kit.Of(j); if (k.art != null && names.Add(k.hero)) list.Add(j); } return list; }
    /// <summary>How often this hero stands in the team the player has chosen.</summary>
    static int Fielding(Kit k) { int n = 0; foreach (var j in Progress.Fielded()) if (Kit.Of(j).hero == k.hero) n++; return n; }
    static bool Fights(Kit k) => Fielding(k) > 0;
    /// <summary>The part of a drawing that fills a window of this shape. at: middle of the picture, from the left; top: how much of it is left out above; zoom: 1 = as much as possible is seen.</summary>
    static Rect Behind(float shape, float own, float at, float top, float zoom) { float w = Mathf.Min(1, shape / own) / zoom, h = w * own / shape; return new Rect(Mathf.Clamp(at - w / 2, 0, 1 - w), 1 - top - h, w, h); }

    // ---------------------------------------------------------------- all heroes

    RectTransform galleryBack, bookBack;              // both are the place "back": Open says which one counts
    // sorted: 0 by level, 1 by strength.
    Job? onlyClass; int sorted; (Vector2 size, float scale, bool alone) framed; (Vector2 size, Job? job, string state) hung; RectTransform roster, heroesAll;
    /// <summary>A story fight that Lin fights by herself is running: another team would change nothing in it, so the page shows no way to the team.</summary>
    static bool Lone => StoryRun.On && Trial.Now.alone;

    /// <summary>The list of all heroes (owner, 1 January 2027: "show hero list like this"): tall cards in a grid, the class stacked at the upper left of each, the level large at the lower left, the name at the lower right on a band of the hero's colour; the classes as a column of filters at the left with all heroes first, the sorting and the team at the top. A tap on a card opens the page of the hero.</summary>
    void Gallery()
    {
        inStory = false; var glass = (((RectTransform)pages).rect.size, pages.GetComponent<Canvas>().scaleFactor, Lone);
        if (!gallery || framed != glass) { Forget("heroes", ref gallery); framed = glass; (sorted, onlyClass) = Progress.Shelf; roster = null; hung = default; heroesAll = Hall("Heroes", out gallery); Header(heroesAll, "back", "Heroes", () => Open(Back_("heroes"))); galleryBack = places["back"]; }
        Roster();
    }

    /// <summary>What stands under the head of the page. Made anew only when something of it has changed.</summary>
    void Roster()
    {
        var every = Everybody(); string now = sorted + "/" + Progress.Taken; foreach (var j in every) now += Progress.Level(j) + (Progress.Owns(j) ? "+" : "-") + (Fights(Kit.Of(j)) ? "t" : "");
        if (onlyClass is { } gone && !every.Exists(j => Kit.Of(j).Class == gone)) onlyClass = null;          // what was kept may name what there is no more
        var want = (framed.size, onlyClass, now); if (roster && hung == want) return; hung = want; if (roster) { foreach (var x in larges) if (x.page == "heroes") { x.page = "old"; Leave(x); } larges.RemoveAll(x => x.page == "old" && x.on && x.on.transform.IsChildOf(roster)); Destroy(roster.gameObject); }
        var all = roster = At(heroesAll, 0, 0, PageW, PageH);

        // At the top right the team with how many of its places are taken, beside it the sorting, which goes round with each tap.
        const float TeamW = 260, SortW = 300; float right = PageW - 40;
        if (!Lone) { var team = Plate(right - TeamW, TeamW, "teamway", new Color(.17f, .17f, .20f), () => Go("team")); Sign(At(team, 36, (BackH - IconM) / 2, IconM, IconM), "heroes", White); Word(At(team, 36 + IconM, 0, TeamW - 36 - IconM - 16, BackH), Progress.Taken + " / " + Amounts.TeamMost, TextRow, White, TextAnchor.MiddleCenter, true, false); right -= TeamW + Gap3; }
        var sort = Plate(right - SortW, SortW, "herosort", Color.white, () => Shelve((sorted + 1) % 2, onlyClass)); Sign(At(sort, 32, (BackH - IconM) / 2, IconM, IconM), sorted == 0 ? "raise" : "power", Ink); Word(At(sort, 32 + IconM, 0, SortW - 32 - IconM - 16, BackH), sorted == 0 ? Said("raise.level") : Said("power"), TextRow, Ink, TextAnchor.MiddleCenter, true, false);

        // The filter at the left: all heroes first, then one tile for each class there is. A second tap on a chosen class takes it back.
        var classes = new List<Job>(); foreach (var j in every) if (!classes.Contains(Kit.Of(j).Class)) classes.Add(Kit.Of(j).Class); classes.Sort();
        const float Rail = Finger; float top = Finger, step = Mathf.Min(Finger, (PageH - top - Mathf.Max(0, EdgeB - Gap3 / 2)) / (classes.Count + 1)), side = step - Gap3;          // under the Back button, and clear of the margin at the foot
        for (int i = 0; i <= classes.Count; i++)
        {
            Job? c = i == 0 ? null : classes[i - 1]; var r = At(all, 40, top + (i) * step, Rail, step); places["class" + (c is { } named ? named.ToString() : "all")] = r; bool on = onlyClass == c; float x = (Rail - side) / 2, y = (step - side) / 2;
            if (on) Flat(At(r, x - 8, y - 8, side + 16, side + 16), Ink).Cut(CornerL);
            Flat(At(r, x, y, side, side), c is { } job ? Color.Lerp(Theme(Kit.Of(job)).strip, Color.black, .1f) : Color.white).Cut(CornerM); Sign(At(r, (Rail - IconXL) / 2, (step - IconXL) / 2, IconXL, IconXL), c is { } sign ? Names[(int)sign] : "heroes", c == null ? Ink : White);
            OnTap(Flat(At(r, 0, 0, Rail, step), Clear), () => Shelve(sorted, on ? null : c));
        }

        var list = every.FindAll(j => onlyClass is not { } o || Kit.Of(j).Class == o);
        list = new List<Job>(System.Linq.Enumerable.OrderByDescending(list, j => sorted == 1 ? PowerOf(Kit.Of(j), Grown(Progress.Level(j), Progress.Stars(j))) : Progress.Level(j)));          // equals keep their order
        // Two rows are seen whole; a card is never wider than two thirds of its height.
        float x0 = 40 + Rail + Gap4, room = PageW - 40 - x0, seen = PageH - EdgeB - top; int columns = Mathf.Clamp(Mathf.RoundToInt(room / 340), 5, 7);
        float high = Mathf.Min((room - (columns - 1) * Gap3) / columns * 1.75f, (seen - 8 - Gap3) / 2), wide = Mathf.Min((room - (columns - 1) * Gap3) / columns, high / 1.5f);
        float whole = 8 + (list.Count + columns - 1) / columns * (high + Gap3) - Gap3 + 8;
        var view = At(all, x0 - 20, top, room + 40, seen); Flat(view, Clear).raycastTarget = true; places["heroeslist"] = view; var sheet = At(view, 0, 0, room + 40, Mathf.Max(seen, whole));
        if (whole > seen) { var mask = view.gameObject.AddComponent<RectMask2D>(); mask.softness = new Vector2Int(0, 30); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = sheet; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; }
        for (int i = 0; i < list.Count; i++) { var r = Plate_(sheet, list[i], 20 + i % columns * (wide + Gap3), 8 + i / columns * (high + Gap3), wide, high); if (i < 2 * columns) Come(r, new Vector2(0, -Rise * 1.6f), .03f * (i % columns + 2 * (i / columns))); }

        void Shelve(int sort_, Job? job) { (sorted, onlyClass) = Progress.Shelf = (sort_, job); Open("heroes"); }
        // A plate of the head of the page, as high as the Back button, and as high as a finger to touch.
        RectTransform Plate(float x, float w, string place, Color fill, Action act)
        {
            var r = At(all, x, EdgeT, w, BackH); Flat(At(r, 0, 5, w, BackH), Shade).Round(CornerM).Soft(16); Flat(At(r, 0, 0, w, BackH), fill).Round(CornerM); var tap = Flat(At(r, 0, -Mathf.Min(EdgeT, (Finger - BackH) / 2), w, Finger), Clear); places[place] = tap.rectTransform; OnTap(tap, act); return r;
        }
    }

    /// <summary>The class of a hero as a small coloured tile with its sign.</summary>
    void ClassTile(Transform on, float x, float y, float s, Job job)
    {
        var c = Kit.Of(job).Class; var r = At(on, x, y, s, s); Flat(r, Color.Lerp(Theme(Kit.Of(c)).strip, Color.black, .1f)).Cut(CornerS); float sign = s * .7f; Sign(At(r, (s - sign) / 2, (s - sign) / 2, sign, sign), Names[(int)c], White);
    }

    /// <summary>A hero in the grid: the drawing to its edges, standing still; the level and the name lie on a band that comes out of the drawing in the hero's colour.</summary>
    RectTransform Plate_(RectTransform on, Job job, float x, float y, float w, float h)
    {
        var k = Kit.Of(job); var deep = new Color(.045f, .02f, .035f); var r = At(on, x, y, w, h); places["hero" + job] = r; bool owned = Progress.Owns(job);
        Flat(At(r, 0, 8, w, h), A(Shade, .32f)).Round(CornerL).Soft(28); Flat(At(r, 0, 0, w, h), deep).Round(CornerL); var tone = owned ? Color.white : new Color(.45f, .45f, .5f);
        Late("heroes", Draw(At(r, 0, 0, w, h), null, new Rect(0, 0, 1, 1), tone).Round(CornerL), k, "portrait", () => OldFace(0, w / h), false);
        var band = Theme(k).strip; var low = Color.Lerp(band, Color.black, .45f);
        Flat(At(r, 0, h - 200, w, 200), A(low, 0)).Foot(A(low, .96f)).Ramp(0, .8f).Round(CornerL).free = true; Flat(At(r, CornerL, h - 9, w - 2 * CornerL, 8), band).Capsule(4);
        if (owned) { Word(At(r, 20, h - 122, 120, 38), Said("raise.level"), TextNote, Pale); Word(At(r, 20, h - 90, 130, 76), Progress.Level(job).ToString(), TextGreat, White, thick: true); }
        float named = w - 136 - 16; Word(At(r, w - 16 - named, h - 68, named, 52), k.hero, Into(k.hero, TextHead, named), White, TextAnchor.MiddleRight, true);
        ClassTile(r, 14, 14, 72, job);
        if (Fights(k)) { var star = At(r, w - 74, 14, 60, 60); Flat(star, A(deep, .75f)).Capsule(30); Member(star, 14, 14, IconS, Gold); }
        var tap = Flat(At(r, 0, 0, w, h), Clear); OnTap(tap, () => Turn(job)); tap.GetComponent<Tap>().late = true; return r;
    }
    float Wide(string text, float size) { size = Sized(size); ruler ??= Prose.Ruler(plain, heavy, pages.GetComponent<Canvas>().scaleFactor); float w = 0; foreach (char c in text) w += ruler(c, false, size); return w; }

    // ---------------------------------------------------------------- the page of one hero

    public const float Smallest = Least / Size;      // no text of a skill is smaller than this, in units
    const float SideH = 920;          // the right side of the page, under the name
    static float GlassW => ((RectTransform)one.pages).rect.width;
    /// <summary>How wide the hero stands on her page: almost half of the glass, whatever its shape; the words have the rest.</summary>
    static float ArtW => GlassW * .48f;
    static float SideW => GlassW - EdgeR - ArtW - 50;
    static readonly Color Deep = new(.071f, .024f, .035f);
    /// <summary>What a hero can be in the fight, each with its own numbers and skills: Evamor's two sisters and their true forms, the angel in both of her roles. Null: the hero is always the same.</summary>
    static (string name, Kit kit)[] Forms_(Kit k) => k.second != Kit.Second.Spirit ? null : new[] { ("Eva", Kit.EvaPair), ("Mor", Kit.MorPair), ("Wolf", Kit.Wolf), ("Angel, spear", Kit.Spear), ("Angel, bow", Kit.Bow) };
    int form;          // which of them the page shows
    Kit Seen_Kit { get { var k = Kit.Of(shown); return Forms_(k) is { } all ? all[Mathf.Clamp(form, 0, all.Length - 1)].kit : k; } }
    Job shown = Job.Warrior; (Job, Vector2, float, bool, bool, int, int, int) built; Func<char, bool, float, float> ruler;
    (Job, Vector2, float, bool, bool, int, int, int) Glass() { var r = ((RectTransform)pages).rect; return (shown, r.size, pages.GetComponent<Canvas>().scaleFactor, Fights(Kit.Of(shown)), inStory, Progress.Level(shown), Progress.Stars(shown), form); }

    string heroFault = ""; int heroSkills;          // what does not fit on the page, "" if all does; how many skills it shows

    /// <summary>The page of one hero (owner, 1 January 2027: "hero detail screen show like this"; Design/UI.md, "Where a hero stands"): the way back and the title at the upper left, the faces of the heroes under each other to change between them, beside them the list of what the page can show with the chosen one on a dark pill, the hero's card large in the middle on a light quiet ground, and at the right one panel: name, class, level, the numbers as a plain table, the skills as pictures (a tap opens the skill page, where every word is explained) and the way to the next level.</summary>
    void Book()
    {
        if (book && built == Glass()) return; Forget("hero", ref book); var k = Kit.Of(shown); var e = Theme(k); built = Glass(); heroFault = ""; ruler = Prose.Ruler(plain, heavy, built.Item3);
        var all = Whole(pages, "Hero"); book = all; float wide = built.Item2.x; const float Rail = 170, List_ = 250, Pad = 44, Top_ = 326;
        float PanelW_ = Mathf.Clamp(wide * .4f, 940, 1160), panelX = wide - EdgeR - PanelW_ + 20, SideW = PanelW_ - 2 * Pad, right = panelX + Pad, panelH = PageH - EdgeT - EdgeB, down = EdgeT + Top_;
        // Paper with a little of the hero's colour towards the foot.
        var ground = Flat(Whole(all, "Ground"), Paper).Far(Color.Lerp(Paper, e.strip, .28f)).Ramp(.2f, 1); ground.raycastTarget = true;

        // The hero's card, whole, between the list and the panel.
        bool cut = k.art != null; float from_ = EdgeL + Rail + List_ + Gap3, room = panelX - Gap3 - from_, tall = Mathf.Min(panelH, room / .7f), broad = Mathf.Min(room, tall * 5 / 7), x_ = from_ + (room - broad) / 2, y_ = EdgeT + (panelH - tall) / 2;
        var card = At(all, x_, y_, broad, tall); Slide(card, -70); Flat(At(card, 0, 12, broad, tall), Shade).Round(CornerL).Soft(40); Late("hero", Draw(At(card, 0, 0, broad, tall), null, new Rect(0, 0, 1, 1), Color.white).Round(CornerL), k, "portrait", () => OldFace(0, broad / tall), false);          // the drawing stands still on every screen (owner, 30 December 2026: "Stop it everywhere")
        var push = Flat(At(all, from_, Finger, room, PageH - Finger), Clear); push.raycastTarget = true; push.gameObject.AddComponent<Swipe>().act = Next; if (cut) { OnTap(push, () => ShowCard(k.hero, k.art)); push.GetComponent<Tap>().late = true; CardWay(all, x_ + broad - 88 - Gap2, y_ + Gap2, "herocard", k.hero, k.art); }          // a tap opens the whole card, a push the next hero

        // Her three faces, fierce, calm and smiling, at the foot of the card (owner, 30 December 2026: "missing 3 emotion card").
        places.Remove("herofaces");
        if (FaceCard(k, 0) is { })
        {
            const float Apart = 18; float s_ = Mathf.Min(220, (broad - 2 * Gap3 - 2 * Apart) / 3); var row = At(all, x_ + (broad - 3 * s_ - 2 * Apart) / 2, y_ + tall - s_ - Gap2, 3 * s_ + 2 * Apart, s_); places["herofaces"] = row;
            for (int i = 0; i < 3; i++) { var one_ = At(row, i * (s_ + Apart), 0, s_, s_); Flat(At(one_, -4, -4, s_ + 8, s_ + 8), A(White, .7f)).Round(CornerM); Draw(At(one_, 0, 0, s_, s_), FaceCard(k, i).Value, Color.white).Round(CornerM); }
        }

        // The way back, the help and the places of the team.
        Header(all, "back", came.ContainsKey("hero") ? Said("recruit") : "Heroes", () => Open(Back_Hero)); bookBack = places["back"];
        var frame = At(all, panelX, EdgeT, PanelW_, panelH); Flat(At(frame, 0, 10, PanelW_, panelH), Shade).Round(CornerM).Soft(30); Flat(At(frame, 0, 0, PanelW_, panelH), A(Deep, .95f)).Round(CornerM); Flat(At(frame, 10, 10, PanelW_ - 20, panelH - 20), A(White, .14f)).Round(CornerS).Line(1.5f); Flat(At(frame, 0, 40, 6, 120), e.tone);
        if (HelpWay) HelpButton(At(all, wide - EdgeR + 40 - PageW - 28, 14, PageW, Finger));

        // Who it is, at a glance: name and title, class and level; the one large number at the right says how strong she is. No plates: the words stand on the panel.
        bool owned = Progress.Owns(shown); int level = Progress.Level(shown); int stars = Progress.Stars(shown); float grown = Grown(level, stars);
        var name = At(all, right, EdgeT + 24, SideW, 290); Slide(name, 50); float full = SideW - 420, big = Into(k.hero, TextHuge, full); Word(At(name, 0, -4, full, 100), k.hero, (int)big, White, thick: true); TitleOf(name, k.hero, 2, 90, full, 31, TextAnchor.MiddleLeft);
        Word(At(name, SideW - 400, 0, 300, 76), PowerOf(k, grown).ToString("#,0", System.Globalization.CultureInfo.InvariantCulture), TextGreat, Gold, TextAnchor.MiddleRight, true); Word(At(name, SideW - 400, 78, 300, 36), Said("power"), TextNote, Dim, TextAnchor.MiddleRight);
        float next = 58; const float Facts = 140; ClassTile(name, 0, Facts, 46, shown); Fact(k.Name, White); if (owned) Fact(Said("level", level), White); if (owned) { for (int i = 0; i < Amounts.StarsMost; i++) { Flat(At(name, next, Facts + 13, 20, 20), i < stars ? Gold : A(White, .22f)).Cut(10); next += 25; } next += 18; } if (Fights(k)) { Member(name, next, Facts + 9, 28, Gold); Word(At(name, next + 38, Facts, 240, 46), "In the team", TextNote, Gold); }
        void Fact(string word, Color c) { Word(At(name, next, Facts, 300, 46), word, TextNote, c, thick: true); next += Wide(word, 28) + 44; }
        // What the hero does; in the quiet of the story what the hero says stands there instead.
        if (cut) { if (inStory && Stories.ContainsKey(k.hero)) { Flat(At(name, 0, 202, 4, 76), Fire); Fit("spoken", Word(At(name, 26, 200, SideW - 26, 80), Said("spoken." + k.hero), TextNote, Pale, TextAnchor.MiddleLeft), 80); } else Fit("role", Word(At(name, 0, 200, SideW, 86), Said("role." + k.hero), TextNote, Pale, TextAnchor.UpperLeft, wrap: true), 86); }

        // The heroes to change to stand in a rail at the left, under the way back.
        Others(all, EdgeL + 6, Finger + 50, PageH - Finger - 50 - EdgeB, k);

        // The right side: skills or story.
        var story = Stories.GetValueOrDefault(k.hero); storyTabs = story != null; var column = At(all, right, down, SideW, SideH); Slide(column, 50);
        if (story != null) { StoryTabs(all, EdgeL + Rail, Finger + 50, List_ - Gap3); if (inStory) { StoryPanel(column, story, SideW); return; } }

        // Evamor: whose numbers and skills these are, with the sign of the class she fights in.
        if (Forms_(k) is { } forms)
        {
            const float from = 0; float w = (SideW - from) / forms.Length; Flat(At(column, 0, 0, SideW, 64), new Color(0, 0, .02f, .35f)).Capsule(32); bool brief = false; foreach (var (tab, _) in forms) brief |= 29 * (w - 72) / Wide(tab, 29) < 24;          // the writer's short names ("Spear", "Bow") when the long ones would shrink
            for (int i = 0; i < forms.Length; i++) { int n = i; var (word, kit) = forms[i]; if (brief && word.IndexOf(", ") is > 0 and var c) word = char.ToUpper(word[c + 2]) + word.Substring(c + 3); bool on = form == i; var r = At(column, from + i * w, (64 - Finger) / 2, w - 1, Finger); places["heroform" + i] = r; float size = Into(word, TextNote, w - 72), all_ = 38 + Wide(word, size), x = (w - all_) / 2, y = (Finger - 64) / 2; if (on) Flat(At(r, 4, y + 4, w - 9, 56), A(e.tone, .34f)).Capsule(28); Sign(At(r, x, y + 16, IconS, IconS), Names[(int)kit.job], on ? White : Dim); Word(At(r, x + 38, y, w, 64), word, (int)size, on ? White : Dim, thick: true); OnTap(Flat(At(r, 0, 0, w - 1, Finger), Clear), () => { if (form == n) return; form = n; Open("hero"); }); }
            k = Seen_Kit;
        }

        // The numbers as a plain table, one under the other, parted by thin lines; for Evamor, whose forms take a row above, two tables side by side. Defense is the part of a hit that never arrives.
        static string Part(float v) => (v * 100).ToString("0") + "%";
        bool sisters = Forms_(Kit.Of(shown)) != null; float StatY = sisters ? 84 : 0, Row_ = sisters ? 56 : 54; const float Gap_ = 40; int tables = sisters ? 2 : 1;
        (string sign, string name, string text)[] rows = { ("health", "Health", (k.health * grown).ToString("0")), ("power", "Attack", Hits(k, grown)), ("knight", "Defense", Part(1 - k.soak)), ("vanish", "Evade", Part(k.evade)), ("guard", "Block", Part(k.block)), ("assassin", "Attack speed", (1 / k.interval).ToString("0.0") + "/sec"), ("step", "Movement speed", Travels(k).ToString("0.0") + " m/sec") };
        int down_ = sisters ? 4 : rows.Length; float Stats_ = down_ * Row_; var stats = At(column, 0, StatY, SideW, Stats_);
        for (int i = 0; i < rows.Length; i++)
        {
            var (sign, what, text) = rows[i]; float share = tables == 1 ? 1 : .43f, w = tables == 1 ? SideW : (SideW - Gap_) * (i < down_ ? share : 1 - share); var c = At(stats, i < down_ ? 0 : (SideW - Gap_) * share + Gap_, i % down_ * Row_, w, Row_); float value = Wide(text, 36), named = w - 42 - value - 12;
            Sign(At(c, 0, (Row_ - IconS) / 2, IconS, IconS), sign, i < 3 ? e.tone : Dim); Word(At(c, 42, 0, named, Row_), what, Into(what, TextNote, named), Dim, TextAnchor.MiddleLeft, dark: false); Word(At(c, w - value - 12, 0, value + 12, Row_), text, TextRow, White, TextAnchor.MiddleRight, true, false); Flat(At(c, 0, Row_ - 1.5f, w, 1.5f), A(White, .12f));
        }

        // The skills in two rows, each its picture with name and kind under it, wide enough that no word can run into another, and as high as a finger needs. The ultimate has a golden edge and name. A tap opens a short note over them, another one on the same picture or on the note the whole skill page.
        var told = Told(k); heroSkills = told.Count; float SkillY = StatY + Stats_ + (sisters ? 14 : 24); const float High_ = 172, Pic = 96; int across = told.Count == 4 ? 2 : 3; float Cell_ = (SideW - (across - 1) * 12) / across; RectTransform note = null; int noted = -1; places.Remove("herotip");
        for (int i = 0; i < told.Count; i++)
        {
            int n = i; var s = told[i]; bool great = Greater(k, s), passive = !great && (s != k.Active || !k.Cools); float from = i % across * (Cell_ + 12), x = (Cell_ - Pic) / 2; var r = At(column, from, SkillY + i / across * (High_ + 12), Cell_, High_); places["heroskill" + i] = r; const float round = 22;
            Flat(At(r, x, 6, Pic, Pic), great ? A(Gold, .55f) : new Color(.02f, .02f, .05f, .45f)).Round(round).Soft(great ? 24 : 16); SkillTile(r, x, 2, Pic, k, s, "hero", round); if (great) Flat(At(r, x, 2, Pic, Pic), Gold).Round(round).Line(4);
            string kind = Kind(k, s); float size = Into(s.name, TextBody, Cell_), small = Into(kind, TextBody, Cell_); if (size < Smallest || small < Smallest) heroFault += $" {s.name}: letters of {Mathf.Min(size, small):0};";
            Word(At(r, 0, 100, Cell_, 40), s.name, (int)size, great ? Gold : White, TextAnchor.MiddleCenter, true, false); Word(At(r, 0, 136, Cell_, 36), kind, (int)small, great ? A(Gold, .8f) : passive ? Dim : Glossary.Event, TextAnchor.MiddleCenter, true, false);
            OnTap(Flat(At(r, 0, 0, Cell_, High_), Clear), () => { if (noted == n) ShowSkill(n); else Note(n, from + Cell_ / 2); });
        }
        if (owned && level < Amounts.Top && !Amounts.FreeUpgrades)
        {
            // What the next level costs, beside the button.
            var (coins, books) = Progress.RaiseCost(shown); float x = SideW - MainW - 60; foreach (var (what, much, has) in new[] { (Reward.Of.Books, books, Progress.Books), (Reward.Of.Coins, coins, Progress.Coins) }) { string text = Amount(much); float w = Wide(text, 36); x -= w; Word(At(column, x, SideH - MainH - 10, w + 20, MainH), text, TextRow, much <= has ? White : new Color(1, .45f, .40f), TextAnchor.MiddleLeft, true, false); x -= 60; Worth(column, x, SideH - MainH / 2 - 10 - IconM / 2, IconM, what); x -= 44; }
        }
        if (owned) { Orange(column, SideW - MainW, SideH - MainH - 10, true, "raise", Said("raise"), () => Open("raise")); }

        // The short note: name, kind and the text, grown out of the picture it belongs to.
        void Note(int n, float from)
        {
            if (note) Destroy(note.gameObject); noted = n; if (n < 0) { places.Remove("herotip"); return; } var s = told[n]; bool great = Greater(k, s); const float pad = 34; float letters = TextNote; Passage text; float most = 420; do text = Passage.Lay(s.text, k, SideW - 2 * pad, letters, ruler); while ((text.high > most + 90 || text.torn) && --letters >= Smallest);
            float high = Mathf.Max(Finger, text.high + 128); note = At(column, 0, SkillY - 14 - high, SideW, high); places["herotip"] = note; Flat(At(note, 0, 8, SideW, high), new Color(0, 0, .03f, .6f)).Round(CornerL).Soft(40); Flat(At(note, 0, 0, SideW, high), new Color(.075f, .07f, .105f, 1)).Round(CornerL);
            Word(At(note, pad, 22, 600, 48), s.name, Into(s.name, TextBody, 600), great ? Gold : White, thick: true, dark: false); Word(At(note, SideW - pad - 280, 22, 280, 48), Kind(k, s), TextNote, great ? Glossary.Burn : Glossary.Event, TextAnchor.MiddleRight, true, false); Flat(At(note, pad, 80, SideW - 2 * pad, 1.5f), A(White, .16f));
            foreach (bool thick in new[] { false, true }) { var r = At(note, pad, 98, text.wide, text.high); var letters_ = r.gameObject.AddComponent<Prose>(); letters_.Say(text, thick ? heavy : plain, thick); letters_.raycastTarget = false; }
            OnTap(Flat(At(note, 0, 0, SideW, high), Clear), () => ShowSkill(n));
            var focus = note.gameObject.AddComponent<Focus>(); focus.keep = new RectTransform[told.Count + 1]; focus.keep[told.Count] = note; for (int i = 0; i < told.Count; i++) focus.keep[i] = places["heroskill" + i]; focus.lost = () => Note(-1, 0); Grow(note, new Vector2(from / SideW, 0));
        }
        var off = Flat(At(column, 0, StatY - 8, SideW, SkillY - StatY), Clear); OnTap(off, () => { if (noted >= 0) Note(-1, 0); }); off.transform.SetSiblingIndex(stats.GetSiblingIndex() + 1);

        void Fit(string what, Text t, float room) { if (t.preferredHeight > room + .5f) heroFault += $" {what}: needs {t.preferredHeight:0} of {room:0};"; }
    }

    /// <summary>The note of a skill goes as soon as its skill is no longer looked at (owner, 29 December 2026): a press anywhere but on the note or on a skill, or the window losing the focus.</summary>
    class Focus : MonoBehaviour
    {
        public RectTransform[] keep; public System.Action lost;
        void Update()
        {
            Vector2? at = null;
            if (Touchscreen.current is { } glass) { var all = glass.touches; for (int i = 0; i < all.Count; i++) if (all[i].press.wasPressedThisFrame) at = all[i].position.ReadValue(); }
            if (at == null && Mouse.current is { } mouse && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame)) at = mouse.position.ReadValue();
            if (at is not { } p) return; foreach (var k in keep) if (k && RectTransformUtility.RectangleContainsScreenPoint(k, p)) return; lost();
        }
        void OnApplicationFocus(bool on) { if (!on) lost(); }
    }

    /// <summary>One number for how strong a hero is, only to compare: how much she can take times how much she deals in a second, both as the fight counts them, and more for a class that heals. The root keeps it in step with the level.</summary>
    static float PowerOf(Kit k, float grown)
    {
        float takes = k.health * grown / Mathf.Max(.05f, k.soak * (1 - k.evade) * (1 - k.block * .5f)), deals = (k.Far ? k.shot : 13.5f * k.blow) * grown / k.interval * (1 + k.often * (k.times - 1)); return Mathf.Round(Mathf.Sqrt(takes * deals) * 10 * Mathf.Max(1, k.healing));
    }

    const float PanelHigh = 1080, PanelWide = PanelHigh * 5 / 7;
    /// <summary>The colour of such a card, and which side is the outer one. Its inner side always ends in nothing.</summary>
    static void Tint(Slab s, Color c, bool left) { if (left) { s.color = c; s.Far(A(c, 0)).Ramp(.55f, 1); } else { s.color = A(c, 0); s.Far(c).Ramp(0, .45f); } s.free = true; }
    /// <summary>The card of the hero, as high as the page. eyes: how far from the left, on a sheet 1080 high. A class without a drawing of its own shows the old face.</summary>
    Slab Staged(RectTransform all, string page, Kit k, float eyes, float wide = 0) => Staged(all, page, k.hero, k.art != null ? File(k, "portrait") : null, eyes, wide);
    /// <summary>The same for a hero who may have no class yet: the name and the drawing, null for none. wide: the card fills so many units from the edge of the glass and is cut at its foot, 0: the whole card is seen.</summary>
    Slab Staged(RectTransform all, string page, string hero, string file, float eyes, float wide = 0)
    {
        if (file != null)
        {
            // At the edge of the glass, also where the page itself is a board in its middle.
            bool board = all.parent != pages; var place = Painted(board ? all.parent : all, 0); if (board) place.SetSiblingIndex(1); float broad = Mathf.Max(PanelWide, wide * Size); var card = At(place, 0, 0, broad, PanelHigh); var whole = Draw(card, null, new Rect(0, 0, 1, 1), Color.white); Tint(whole, Color.white, true); if (wide > 0) whole.Ramp(.84f, 1);
            larges.Add(new Large { page = page, on = whole, file = file, part = whole.part, window = broad / PanelHigh, old = () => OldFace(0, broad / PanelHigh) }); Slide(card, -70); return whole;          // the drawing stands still on every screen (owner, 30 December 2026: "Stop it everywhere")
        }
        var figure = At(Painted(all, 0), eyes - 295, 130, 590, 826); var drawn = Draw(figure, OldFace(0, 590f / 826), Color.white); Slide(figure, -70); return drawn;
    }

    /// <summary>Metres a second on the way outside of combat, as the fight does it (Locks.cs).</summary>
    static float Travels(Kit k) => k.role == Role.Support || k.job == Job.Guard || k.job == Job.Knight && k.hero != Kit.Spear.hero ? Pace.WalkFast : k.Class == Job.Warrior ? Pace.RunMedium : k.job == Job.Assassin ? Pace.RunFast : k.pace;

    /// <summary>The faces of the heroes under each other in a rail at the left: a tap opens the page of that hero, a push on the figure the next one.</summary>
    void Others(RectTransform all, float x, float y, float room, Kit k)
    {
        const float Step_ = Finger + 6, d = 132; var list = Everybody(); if (list.Count < 2) return; int seen = Mathf.Min(list.Count, (int)(room / Step_)), here = Mathf.Max(0, list.FindIndex(j => Kit.Of(j).hero == k.hero)), from = Mathf.Clamp(here - seen / 2, 0, list.Count - seen);
        for (int i = from; i < from + seen; i++)
        {
            var job = list[i]; bool on = i == here; var r = At(all, x, y + (i - from) * Step_ + (Finger - d) / 2, d, d); Flat(At(r, -6, -6, d + 12, d + 12), on ? Fire : A(Ink, .25f)).Cut(CornerM);
            Draw(At(r, 0, 0, d, d), Head(Kit.Of(job)), on ? Color.white : new Color(.8f, .8f, .84f)).Cut(CornerS); var tap = Flat(At(r, (d - Finger) / 2, (d - Finger) / 2, Finger, Finger), Clear); places["to" + job] = tap.rectTransform; OnTap(tap, () => { if (job != shown) Turn(job); });
        }
    }

    /// <summary>The title a hero carries behind the name (owner, 29 December 2026), a smaller line under it. Its words stand in screens.txt as "title." and the name; a hero without one has no such line.</summary>
    static string TitleKey(string hero) => "title." + hero;
    /// <summary>The title in this place, made smaller where it would not fit. It always stands on dark ground.</summary>
    void TitleOf(Transform on, string hero, float x, float y, float w, float size, TextAnchor how) { if (!Has(TitleKey(hero))) return; string title = Said(TitleKey(hero)); Word(At(on, x, y, w, size * 1.4f), title, (int)Mathf.Min(size, size * w / (Wide(title, size) * 1.05f)), Dim, how, false, false); }

    float Measure(string text, float size) { float w = 0; foreach (char c in text) w += ruler(c, true, size); return w; }
    void Next(int way) { var list = Everybody(); if (list.Count < 2) return; int i = list.FindIndex(j => Kit.Of(j).hero == Kit.Of(shown).hero); Turn(list[((i + way) % list.Count + list.Count) % list.Count]); }

    /// <summary>Opens the page of the hero of this class.</summary>
    public static void Turn(Job job) { if (one.shown != job) one.form = 0; one.shown = job; Open("hero"); }

    // ---------------------------------------------------------------- only for checks

    /// <summary>Only for checks: who stands in the gallery, and whose page is open or was last.</summary>
    public static List<Job> Heroes => Everybody(); public static Job Shown => one.shown;
    /// <summary>Only for checks: as if the large card were pushed to the side.</summary>
    public static void Push(int way) => one.Next(way);
    /// <summary>Only for checks: what does not fit on the page, "" if all does; and how many skills it shows, 0 while it shows the story.</summary>
    public static (string fault, int skills) HeroState => (one.heroFault, one.storyTabs && one.inStory ? 0 : one.heroSkills);
    /// <summary>Only for checks: how this text would be broken into lines.</summary>
    public static Passage Try(string text, float width, float size) => Passage.Lay(text, one.Seen_Kit, width, size, one.ruler);
}
