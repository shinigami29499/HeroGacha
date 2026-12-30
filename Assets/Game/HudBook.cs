using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>All heroes, and the page of one of them.
/// Gallery: every hero once in a grid, with a choice of element and class; a star marks who is in the team.
/// Page: the hero cut out, large, with the name, the numbers and the skills; a tap on a skill opens its page (HudSkill.cs), where the text and every marked word stand in large letters.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- the large pictures

    /// <summary>A large picture. In memory only while its page is open. part: what is seen of the drawing.</summary>
    class Large { public string page; public Slab on; public string file; public Rect part; public Func<Pic> old; public float window; public Texture held; public Slab film; public string loop; public Vector2Int grid; }          // film, loop, grid: the moving card over it and the size of its picture (HudFilm.cs), only for the drawing "portrait"
    readonly List<Large> larges = new();
    void Late(string page, Slab s, Kit k, string name, Func<Pic> old) { var l = new Large { page = page, on = s, file = k.art == null ? null : File(k, name), part = s.part, old = old }; larges.Add(l); if (name == "portrait") { var size = s.rectTransform.sizeDelta; l.window = size.x / size.y; Film(l, k); } }
    /// <summary>Loads the pictures of this page. They are given back when nothing of the page is seen any more (Away).</summary>
    void Hold(string page)
    {
        foreach (var l in larges)
        {
            if (l.page != page || l.on.picture) continue; l.held = l.file == null ? null : Resources.Load<Texture>(l.file); if (l.window > 0 && l.held) l.part = Behind(l.window, (float)l.held.width / l.held.height, .5f, 0, 1);          // a card is 5:7, a drawing not yet redone is taller and is cut at the foot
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
    // sorted: 0 by level, 1 by strength, 2 by element.
    Job? onlyClass; string onlyElement; int sorted; (Vector2 size, Job? job, string element, string state) hung; (Vector2 size, float scale, bool alone) framed; RectTransform roster;
    /// <summary>A story fight that Lin fights by herself is running: another team would change nothing in it, so the page shows the heroes without the field.</summary>
    static bool Lone => StoryRun.On && Trial.Now.alone;

    /// <summary>Heroes and team on one page (owner, 29 December 2026: "change the heroes ui and combine with team", "Heroe now show list with filtered calss elemenetal system"): at the left the field with the five places of the team (HudTeam.cs), at the right the elements, the classes and all heroes as cards. A tap on a card opens the page of the hero, pushed to the left the hero comes along with the finger onto the field.</summary>
    void Gallery()
    {
        inStory = false; bool fresh = Page != "heroes"; var glass = (((RectTransform)pages).rect.size, pages.GetComponent<Canvas>().scaleFactor, Lone);
        if (!gallery || framed != glass) { EndStage(); Forget("heroes", ref gallery); framed = glass; (sorted, onlyElement, onlyClass) = Progress.Shelf; roster = null; hung = default; teamAll = Hall("Heroes", out gallery); if (!Lone) Field(teamAll); Header(teamAll, "back", "Heroes", () => Open(Back_("heroes"))); galleryBack = places["back"]; teamChips = Lone ? null : At(teamAll, TeamsX, 0, FieldX + FieldW + 30 - TeamsX, Finger); fresh = true; }
        Roster(); if (!Lone) { Lined(fresh); Teams_(); }
    }

    /// <summary>The right side: which heroes are seen, and the heroes themselves. Made anew only when something of it has changed; the field stays.</summary>
    void Roster()
    {
        string now = ""; foreach (var j in Everybody()) now += Progress.Level(j) + (Progress.Owns(j) ? "+" : "-"); now += sorted; var want = (framed.size, onlyClass, onlyElement, now); if (roster && hung == want) return; hung = want; if (roster) { foreach (var x in larges) if (x.page == "heroes") { x.page = "old"; Leave(x); } larges.RemoveAll(x => x.page == "old" && x.on && x.on.transform.IsChildOf(roster)); Destroy(roster.gameObject); }
        float x0 = Lone ? 60 : FieldX + FieldW + 50, room = PageW - 40 - x0; var all = roster = At(teamAll, x0, 0, room, PageH); marks_.Clear(); var every = Everybody();
        if (onlyElement != null && !every.Exists(j => Element(Kit.Of(j)).word == onlyElement)) onlyElement = null; if (onlyClass is { } gone && !every.Exists(j => Kit.Of(j).Class == gone)) onlyClass = null;          // what was kept may name what there is no more
        // The elements in the head, the classes and the sorting at the foot, so that the cards have the best place (owner, 30 December 2026: "bad filter"). The first part of the head shows everybody and is filled when nothing is chosen; a second tap on a chosen part takes it back.
        var elements = new List<(string sign, string word, Color tone, Color strip)>(); foreach (var j in every) { var e = Element(Kit.Of(j)); if (!elements.Exists(o => o.word == e.word)) elements.Add(e); }
        elements.Sort((a, b) => Order(a.sign).CompareTo(Order(b.sign)));
        static int Order(string sign) { for (var e = global::Element.Fire; e <= global::Element.Spirit; e++) if (Look(e).sign == sign) return (int)e; return 0; }
        // More than four elements: the word goes under the sign, so that no word becomes small.
        bool many = elements.Count > 4;
        float Whole_ = many ? 120 : 190; const float Order_ = 170; float each = (room - Whole_) / elements.Count, at = Whole_, foot = PageH - EdgeB - Finger; Bar(0, 0, room); Choice(0, 0, Whole_, "elementAll", "heroes", "", Ink, onlyElement == null && onlyClass == null, () => Shelve(sorted, null, null)); foreach (var e in elements) { string word = e.word; Action tap = () => Shelve(sorted, onlyElement == word ? null : word, onlyClass); if (many) Stacked(at, 0, each, "element" + word, e.sign, word, onlyElement == word, tap, e.strip); else Choice(at, 0, each, "element" + word, e.sign, word, e.strip, onlyElement == word, tap); at += each; }
        var classes = new List<Job>(); foreach (var j in every) if (!classes.Contains(Kit.Of(j).Class)) classes.Add(Kit.Of(j).Class); classes.Sort();          // one chip for each class, however many heroes it has
        at = 0; Bar(0, foot, room - Order_ - 8);
        // Each chip is as wide as its word needs, and what is left is shared: the letters cannot become smaller to fit equal parts.
        var needs = classes.ConvertAll(j => Mathf.Max(Finger, Wide(Kit.Of(j).Name, 30) + 24)); float spare = room - Order_ - 8; foreach (float n in needs) spare -= n; spare /= classes.Count;
        for (int i = 0; i < classes.Count; i++) { var c = classes[i]; float w = needs[i] + spare; Stacked(at, foot, w, "class" + c, Names[(int)c], Kit.Of(c).Name, onlyClass == c, () => Shelve(sorted, onlyElement, onlyClass == c ? null : c)); at += w; }
        // The sorting goes round with each tap. No word for "element" is in the game yet: its sign stands alone.
        Bar(room - Order_, foot, Order_); Stacked(room - Order_, foot, Order_, "herosort", sorted == 0 ? "raise" : sorted == 1 ? "power" : "aura", sorted == 0 ? Said("raise.level") : sorted == 1 ? Said("power") : "", false, () => Shelve((sorted + 1) % 3, onlyElement, onlyClass));

        const float Top = Finger + 24, Gap = 24; var list = every.FindAll(j => (onlyClass is not { } o || Kit.Of(j).Class == o) && (onlyElement == null || Element(Kit.Of(j)).word == onlyElement)); if (list.Count == 0) { Word(At(all, 0, Top, room, foot - Top), Said("heroes.none"), 34, Lead, TextAnchor.MiddleCenter, dark: false); return; }
        var ranked = sorted == 2 ? System.Linq.Enumerable.OrderBy(list, j => elements.FindIndex(e => e.word == Element(Kit.Of(j)).word)) : System.Linq.Enumerable.OrderByDescending(list, j => sorted == 1 ? PowerOf(Kit.Of(j), Grown(Progress.Level(j), Progress.Stars(j))) : Progress.Level(j)); list = new List<Job>(ranked);          // equals keep their order
        // Four heroes or fewer stand as large cards in two rows that fill the room.
        bool few = every.Count <= 4; int columns = few ? Lone ? 4 : 2 : Mathf.Max(3, Mathf.RoundToInt(room / (every.Count > 6 ? 300 : 380))); float wide = (room - (columns - 1) * Gap) / columns, seen = foot - 8 - Top, high = few ? Mathf.Min(wide * 7 / 5, Lone ? seen - 26 : (seen - 26 - Gap) / 2) : Mathf.Min(wide * 7 / 5, Mathf.Max(wide * 1.12f, (seen - 26 - Gap) / 2)); int rows = (list.Count + columns - 1) / columns; float whole = rows * (high + Gap) + 26 - Gap;          // two rows are seen whole
        bool moves_ = whole > seen;
        var view = At(all, -20, Top, room + 40, seen); Flat(view, Clear).raycastTarget = true; places["heroeslist"] = view; var sheet = At(view, 0, 0, room + 40, Mathf.Max(seen, whole)); ScrollRect push = null;
        if (moves_) { var mask = view.gameObject.AddComponent<RectMask2D>(); mask.softness = new Vector2Int(0, 30); push = view.gameObject.AddComponent<ScrollRect>(); push.content = sheet; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; }
        for (int i = 0; i < list.Count; i++) { var r = Plate_(sheet, list[i], 20 + i % columns * (wide + Gap), 26 + i / columns * (high + Gap), wide, high, list.Count > Many, push); if (i < 3 * columns) Come(r, new Vector2(0, -Rise * 1.6f), .03f * (i % columns + 2 * (i / columns))); }

        void Shelve(int sort, string element, Job? job) { (sorted, onlyElement, onlyClass) = Progress.Shelf = (sort, element, job); Open("heroes"); }
        void Bar(float x, float y, float w) => Flat(At(all, x, y + (Finger - 120) / 2, w, 120), A(Color.white, .7f)).Cut(28);
        // A choice with its word under its sign: the classes and the sorting fit side by side, each as wide as a finger.
        void Stacked(float x, float y, float w, string place, string sign, string word, bool on, Action act, Color? tone = null)
        {
            var r = At(all, x, y, w - 1, Finger); places[place] = r; var back = At(r, 6, (Finger - 108) / 2, w - 12, 108); if (on) Flat(back, tone ?? Ink).Cut(24);
            var ink = !on ? Ink : tone is { g: > .6f, maxColorComponent: > .9f } ? Ink : Color.white; Sign(At(back, (w - 12 - 44) / 2, word == "" ? 32 : 12, 44, 44), sign, on ? ink : tone ?? ink); if (word != "") Word(At(back, 0, 60, w - 12, 40), word, (int)Mathf.Min(30, 30 * (w - 20) / Wide(word, 30)), ink, TextAnchor.MiddleCenter, true, false); OnTap(Flat(At(r, 0, 0, w - 1, Finger), Clear), act);
        }
        void Choice(float x, float y, float w, string place, string sign, string word, Color tone, bool on, Action act)
        {
            const float h = 96; var r = At(all, x, y, w - 1, Finger); places[place] = r; var back = At(r, 8, (Finger - h) / 2, w - 16, h); if (on) Flat(back, tone).Capsule(h / 2);
            var ink = !on ? Ink : tone.maxColorComponent > .9f && tone.g > .6f ? Ink : Color.white; float wide_ = word == "" ? 0 : Wide(word, 30), size = word == "" ? 30 : Mathf.Min(30, 30 * (w - 92) / wide_), own = word == "" ? 44 : 54 + Wide(word, size), from = (w - 16 - own) / 2;
            Sign(At(back, from, (h - 44) / 2, 44, 44), sign, on ? ink : word == "" ? Ink : tone); if (word != "") Word(At(back, from + 54, 0, w, h), word, (int)size, ink, thick: true, dark: false); OnTap(Flat(At(r, 0, 0, w - 1, Finger), Clear), act);
        }
    }
    const int Many = 8;          // with more heroes the cards take the face from the sheet of the fight, which is in memory anyway, and do not move
    /// <summary>What the field changes on a card: the star of who is in the team, and how many stand there.</summary>
    readonly Dictionary<Job, (GameObject star, Text many)> marks_ = new();

    /// <summary>A hero in the grid: the drawing to its edges, no frame; the words lie on a dark that comes out of the drawing itself. push: the grid, if it can be pushed. A tap counts when the finger goes, because the card may be pulled onto the field.</summary>
    RectTransform Plate_(RectTransform on, Job job, float x, float y, float w, float h, bool small, ScrollRect push)
    {
        var k = Kit.Of(job); var e = Element(k); var deep = new Color(.045f, .02f, .035f); var r = At(on, x, y, w, h); places["hero" + job] = r; bool owned = Progress.Owns(job);
        Flat(At(r, 0, 8, w, h), new Color(.1f, .1f, .18f, .32f)).Round(24).Soft(28); Flat(At(r, 0, 0, w, h), deep).Round(24); var tone = owned ? Color.white : new Color(.45f, .45f, .5f);
        if (small) Draw(At(r, 0, 0, w, h), Portrait(k, 0, w / h, .72f), tone).Round(24); else Late("heroes", Draw(At(r, 0, 0, w, h), null, new Rect(0, 0, 1, 1), tone).Round(24), k, "portrait", () => OldFace(0, w / h));
        Flat(At(r, 0, h - 210, w, 210), A(deep, 0)).Foot(A(deep, .92f)).Ramp(0, .75f).Round(24).free = true;
        Word(At(r, 22, h - 116, w - 40, 58), k.hero, (int)Mathf.Min(44, 44 * (w - 44) / Wide(k.hero, 44)), White, thick: true);
        Sign(At(r, 22, h - 52, 30, 30), e.sign, e.tone); Sign(At(r, 62, h - 52, 30, 30), Names[(int)Kit.Of(job).Class], White); if (owned) Word(At(r, w - 172, h - 56, 150, 38), Said("level", Progress.Level(job)), 25, White, TextAnchor.MiddleRight);
        var star = At(r, w - 74, 14, 60, 60); Flat(star, A(deep, .75f)).Capsule(30); Member(star, 14, 14, 32, Gold); marks_[job] = (star.gameObject, Word(At(r, w - 170, 14, 86, 60), "", 32, Gold, TextAnchor.MiddleRight, true)); Marked(job);
        var tap = Flat(At(r, 0, 0, w, h), Clear); OnTap(tap, () => { if (awaits > 0 && owned) Called_(job); else Turn(job); }); tap.GetComponent<Tap>().late = true; if (owned && !Lone) Pulled(tap, job, push); return r;
    }
    void Marked(Job job) { if (!marks_.TryGetValue(job, out var m) || !m.star) return; int n = Fielding(Kit.Of(job)); m.star.SetActive(n > 0); m.many.text = n > 1 ? "x" + n : ""; }
    float Wide(string text, float size) { size = Sized(size); ruler ??= Prose.Ruler(plain, heavy, pages.GetComponent<Canvas>().scaleFactor); float w = 0; foreach (char c in text) w += ruler(c, false, size); return w; }

    // ---------------------------------------------------------------- the page of one hero

    public const float Smallest = Least / Size;      // no text of a skill is smaller than this, in units
    const float SideH = 820;          // the right side of the page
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

    /// <summary>The page of one hero (Design/UI.md, "Where a hero stands"): the hero stands large at the left, cut out, alone on a ground that goes from the colour of the element into dark, nothing over her. At the right the name with element and class, what the hero does and says, the numbers, the skills as pictures (a tap opens the skill page, where every word is explained) and the way to the next level.</summary>
    void Book()
    {
        if (book && built == Glass()) return; Forget("hero", ref book); var k = Kit.Of(shown); var e = Element(k); built = Glass(); heroFault = ""; ruler = Prose.Ruler(plain, heavy, built.Item3);
        // As the owner's picture of a detail page (29 December 2026): the heroes in a rail at the left, the sections as a list beside it, the hero large in the middle, one framed panel with everything about her at the right.
        var all = Whole(pages, "Hero"); book = all; float wide = built.Item2.x; const float Rail = 170, Pad = 44, Top_ = 440;
        float PanelW_ = Mathf.Clamp(wide * .44f, 1020, 1300), panelX = wide - EdgeR - PanelW_ + 20, SideW = PanelW_ - 2 * Pad, right = panelX + Pad, panelH = PageH - EdgeT - EdgeB, down = EdgeT + Top_;          // the lower part stands under the thumb
        Dusk(all, k.hero);

        bool cut = k.art != null; float region = panelX - EdgeL - Rail; Staged(all, "hero", k, panelX * Size / 2, panelX);
        var push = Flat(At(all, EdgeL + Rail, Finger, region, PageH - Finger), Clear); push.raycastTarget = true; push.gameObject.AddComponent<Swipe>().act = Next; if (cut) { OnTap(push, () => ShowCard(k.hero, k.art)); push.GetComponent<Tap>().late = true; CardWay(all, panelX - 112, EdgeT + 8, "herocard", k.hero, k.art); }          // a tap opens the whole card, a push the next hero

        // The way back, the help and the places of the team.
        Header(all, "back", came.ContainsKey("hero") ? Said("recruit") : "Heroes", () => Open(Back_Hero), true); bookBack = places["back"];
        var frame = At(all, panelX, EdgeT, PanelW_, panelH); Flat(frame, A(Deep, .66f)).Round(18); Flat(At(frame, 10, 10, PanelW_ - 20, panelH - 20), A(White, .14f)).Round(12).Line(1.5f); Flat(At(frame, 0, 40, 6, 120), e.tone);
        if (HelpWay) HelpButton(At(all, wide - EdgeR + 40 - PageW - 28, 14, PageW, Finger));
        // Level with the tabs, left of the help button: what her element beats and fears.
        Matchup(all, wide - EdgeR - 124, EdgeT + 10, k.element);

        // Who it is, at a glance: name and title, element, class and level; the one large number at the right says how strong she is. No plates: the words stand on her own colour.
        bool owned = Progress.Owns(shown); int level = Progress.Level(shown); int stars = Progress.Stars(shown); float grown = Grown(level, stars);
        var name = At(all, right, EdgeT + 150, SideW, 290); Slide(name, 50); float full = SideW - 420, big = Mathf.Min(88, 88 * full / Wide(k.hero, 88)); Word(At(name, 0, -20, full, 100), k.hero, (int)big, White, thick: true); TitleOf(name, k.hero, 2, 82, full, 31, TextAnchor.MiddleLeft);
        Word(At(name, SideW - 400, 0, 300, 76), PowerOf(k, grown).ToString("#,0", System.Globalization.CultureInfo.InvariantCulture), 66, Gold, TextAnchor.MiddleRight, true); Word(At(name, SideW - 400, 78, 300, 36), Said("power"), 24, Dim, TextAnchor.MiddleRight);
        float next = 0; const float Facts = 140; Fact(e.sign, e.word, e.tone); Fact(Names[(int)k.Class], k.Name, White); if (owned) Fact(null, Said("level", level), White); if (owned) { for (int i = 0; i < Amounts.StarsMost; i++) { Flat(At(name, next, Facts + 13, 20, 20), i < stars ? Gold : A(White, .22f)).Cut(10); next += 25; } next += 18; } if (Fights(k)) { Member(name, next, Facts + 9, 28, Gold); Word(At(name, next + 38, Facts, 240, 46), "In the team", 26, Gold); }
        void Fact(string sign, string word, Color c) { if (sign != null) { Sign(At(name, next, Facts + 6, 34, 34), sign, c); next += 44; } Word(At(name, next, Facts, 300, 46), word, 28, c, thick: true); next += Wide(word, 28) + 44; }
        // What the hero does; in the quiet of the story what the hero says stands there instead.
        if (cut) { if (inStory && Stories.ContainsKey(k.hero)) { Flat(At(name, 0, 208, 4, 76), Fire); Fit("spoken", Word(At(name, 26, 206, SideW - 26, 80), Said("spoken." + k.hero), 29, Pale, TextAnchor.MiddleLeft), 80); } else Fit("role", Word(At(name, 0, 208, SideW, 86), Said("role." + k.hero), 30, Pale, TextAnchor.UpperLeft, wrap: true), 86); }

        // The heroes to change to stand in a rail at the left, under the way back.
        Others(all, EdgeL + 6, Finger + 50, PageH - Finger - 50 - EdgeB, k);

        // Her three faces, fierce, calm and smiling, at the foot of the drawing, large enough to read (owner, 30 December 2026: "missing 3 emotion card").
        places.Remove("herofaces");
        if (FaceCard(k, 0) is { })
        {
            const float Apart = 18; float from_ = EdgeL + Rail + 16, room = panelX - 24 - from_, s_ = Mathf.Min(290, (room - 2 * Apart) / 3), x_ = from_ + (room - 3 * s_ - 2 * Apart) / 2; var row = At(all, x_, PageH - EdgeB - s_, 3 * s_ + 2 * Apart, s_); places["herofaces"] = row;
            for (int i = 0; i < 3; i++) { var card_ = At(row, i * (s_ + Apart), 0, s_, s_); Flat(At(card_, 0, 8, s_, s_), new Color(0, 0, .02f, .45f)).Round(20).Soft(24); Flat(At(card_, -4, -4, s_ + 8, s_ + 8), A(White, .9f)).Round(22); Draw(At(card_, 0, 0, s_, s_), FaceCard(k, i).Value, Color.white).Round(18); }
        }

        // The right side: skills or story.
        var story = Stories.GetValueOrDefault(k.hero); storyTabs = story != null; var column = At(all, right, down, SideW, SideH); Slide(column, 50);
        if (story != null) { StoryTabs(all, right, EdgeT - 20, 220); if (inStory) { StoryPanel(column, story, SideW); return; } }

        // Evamor: whose numbers and skills these are, with the sign of the class she fights in.
        if (Forms_(k) is { } forms)
        {
            const float from = 0; float w = (SideW - from) / forms.Length; Flat(At(column, 0, 0, SideW, 64), new Color(0, 0, .02f, .35f)).Capsule(32); bool brief = false; foreach (var (tab, _) in forms) brief |= 29 * (w - 72) / Wide(tab, 29) < 24;          // the writer's short names ("Spear", "Bow") when the long ones would shrink
            for (int i = 0; i < forms.Length; i++) { int n = i; var (word, kit) = forms[i]; if (brief && word.IndexOf(", ") is > 0 and var c) word = char.ToUpper(word[c + 2]) + word.Substring(c + 3); bool on = form == i; var r = At(column, from + i * w, (64 - Finger) / 2, w - 1, Finger); places["heroform" + i] = r; float size = Mathf.Min(29, 29 * (w - 72) / Wide(word, 29)), all_ = 38 + Wide(word, size), x = (w - all_) / 2, y = (Finger - 64) / 2; if (on) Flat(At(r, 4, y + 4, w - 9, 56), A(e.tone, .34f)).Capsule(28); Sign(At(r, x, y + 17, 30, 30), Names[(int)kit.job], on ? White : Dim); Word(At(r, x + 38, y, w, 64), word, (int)size, on ? White : Dim, thick: true); OnTap(Flat(At(r, 0, 0, w - 1, Finger), Clear), () => { if (form == n) return; form = n; Open("hero"); }); }
            k = Seen_Kit;
        }

        // The numbers stand on the panel itself, one like the other, parted by thin lines (owner, 30 December 2026: "can be better"): at the left the three that decide a fight, at the right the four others. Defense is the part of a hit that never arrives.
        static string Part(float v) => (v * 100).ToString("0") + "%";
        bool sisters = Forms_(Kit.Of(shown)) != null; float StatY = sisters ? 84 : 0, Row_ = sisters ? 56 : 62, Stats_ = 4 * Row_; const float Gap_ = 40; var stats = At(column, 0, StatY, SideW, Stats_);
        (string sign, string name, string text)[] first = { ("health", "Health", (k.health * grown).ToString("0")), ("power", "Attack", Hits(k, grown)), ("knight", "Defense", Part(1 - k.soak)) }, rest = { ("vanish", "Evade", Part(k.evade)), ("guard", "Block", Part(k.block)), ("assassin", "Attack speed", (1 / k.interval).ToString("0.0") + "/sec"), ("step", "Movement speed", Travels(k).ToString("0.0") + " m/sec") };
        for (int side = 0; side < 2; side++)
        {
            var list = side == 0 ? first : rest; float w = (SideW - Gap_) / 2;
            for (int i = 0; i < list.Length; i++)
            {
                var (sign, what, text) = list[i]; var c = At(stats, side * (w + Gap_), i * Row_, w, Row_); float value = Wide(text, 36), named = w - 42 - value - 12;
                Sign(At(c, 0, (Row_ - 32) / 2, 32, 32), sign, side == 0 ? e.tone : Dim); Word(At(c, 42, 0, named, Row_), what, (int)Mathf.Min(30, 30 * named / Wide(what, 30)), Dim, TextAnchor.MiddleLeft, dark: false); Word(At(c, w - value - 12, 0, value + 12, Row_), text, 36, White, TextAnchor.MiddleRight, true, false); Flat(At(c, 0, Row_ - 1.5f, w, 1.5f), A(White, .12f));
            }
        }

        // The skills in two rows, each its picture with name and kind under it, wide enough that no word can run into another, and as high as a finger needs. The ultimate has a golden edge and name. A tap opens a short note over them, another one on the same picture or on the note the whole skill page.
        var told = Told(k); heroSkills = told.Count; float SkillY = StatY + Stats_ + (sisters ? 14 : 28); const float High_ = 172, Pic = 96; int across = told.Count == 4 ? 2 : 3; float Cell_ = (SideW - (across - 1) * 12) / across; RectTransform note = null; int noted = -1; places.Remove("herotip");
        for (int i = 0; i < told.Count; i++)
        {
            int n = i; var s = told[i]; bool great = Greater(k, s), passive = !great && (s != k.Active || !k.Cools); float from = i % across * (Cell_ + 12), x = (Cell_ - Pic) / 2; var r = At(column, from, SkillY + i / across * (High_ + 12), Cell_, High_); places["heroskill" + i] = r; const float round = 22;
            Flat(At(r, x, 6, Pic, Pic), great ? A(Gold, .55f) : new Color(.02f, .02f, .05f, .45f)).Round(round).Soft(great ? 24 : 16); SkillTile(r, x, 2, Pic, k, s, "hero", round); if (great) Flat(At(r, x, 2, Pic, Pic), Gold).Round(round).Line(4);
            string kind = Kind(k, s); float size = Mathf.Min(33, 33 * Cell_ / Wide(s.name, 33)), small = Mathf.Min(31, 31 * Cell_ / Wide(kind, 31)); if (size < Smallest || small < Smallest) heroFault += $" {s.name}: letters of {Mathf.Min(size, small):0};";
            Word(At(r, 0, 100, Cell_, 40), s.name, (int)size, great ? Gold : White, TextAnchor.MiddleCenter, true, false); Word(At(r, 0, 136, Cell_, 36), kind, (int)small, great ? A(Gold, .8f) : passive ? Dim : Glossary.Event, TextAnchor.MiddleCenter, true, false);
            OnTap(Flat(At(r, 0, 0, Cell_, High_), Clear), () => { if (noted == n) ShowSkill(n); else Note(n, from + Cell_ / 2); });
        }
        if (owned && level < Amounts.Top && !Amounts.FreeUpgrades)
        {
            // What the next level costs, beside the button.
            var (coins, books) = Progress.RaiseCost(shown); float x = SideW - MainW - 60; foreach (var (what, much, has) in new[] { (Reward.Of.Books, books, Progress.Books), (Reward.Of.Coins, coins, Progress.Coins) }) { string text = Amount(much); float w = Wide(text, 36); x -= w; Word(At(column, x, SideH - MainH - 10, w + 20, MainH), text, 36, much <= has ? White : new Color(1, .45f, .40f), TextAnchor.MiddleLeft, true, false); x -= 60; Worth(column, x, SideH - MainH / 2 - 10 - 24, 48, what); x -= 44; }
        }
        if (owned) { Orange(column, SideW - MainW, SideH - MainH - 10, true, "raise", Said("raise"), () => Open("raise")); }

        // The short note: name, kind and the text, grown out of the picture it belongs to.
        void Note(int n, float from)
        {
            if (note) Destroy(note.gameObject); noted = n; if (n < 0) { places.Remove("herotip"); return; } var s = told[n]; bool great = Greater(k, s); const float pad = 34; float letters = 27; Passage text; float most = 420; do text = Passage.Lay(s.text, k, SideW - 2 * pad, letters, ruler); while ((text.high > most + 90 || text.torn) && --letters >= Smallest);
            float high = Mathf.Max(Finger, text.high + 128); note = At(column, 0, SkillY - 14 - high, SideW, high); places["herotip"] = note; Flat(At(note, 0, 8, SideW, high), new Color(0, 0, .03f, .6f)).Round(26).Soft(40); Flat(At(note, 0, 0, SideW, high), new Color(.075f, .07f, .105f, 1)).Round(26);
            Word(At(note, pad, 22, 600, 48), s.name, (int)Mathf.Min(34, 34 * 600 / Wide(s.name, 34)), great ? Gold : White, thick: true, dark: false); Word(At(note, SideW - pad - 280, 22, 280, 48), Kind(k, s), 21, great ? Glossary.Burn : Glossary.Event, TextAnchor.MiddleRight, true, false); Flat(At(note, pad, 80, SideW - 2 * pad, 1.5f), A(White, .16f));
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
    static float Travels(Kit k) => k.role == Role.Support ? Pace.WalkFast : k.Class == Job.Warrior ? Pace.RunMedium : k.job == Job.Assassin ? Pace.RunFast : k.pace;

    /// <summary>The faces of the heroes under each other in a rail at the left: a tap opens the page of that hero, a push on the figure the next one.</summary>
    void Others(RectTransform all, float x, float y, float room, Kit k)
    {
        const float Step_ = Finger + 6, d = 132; var list = Everybody(); if (list.Count < 2) return; int seen = Mathf.Min(list.Count, (int)(room / Step_)), here = Mathf.Max(0, list.FindIndex(j => Kit.Of(j).hero == k.hero)), from = Mathf.Clamp(here - seen / 2, 0, list.Count - seen);
        for (int i = from; i < from + seen; i++)
        {
            var job = list[i]; bool on = i == here; var r = At(all, x, y + (i - from) * Step_ + (Finger - d) / 2, d, d); Flat(At(r, -6, -6, d + 12, d + 12), on ? Fire : A(White, .22f)).Cut(18);
            Draw(At(r, 0, 0, d, d), Head(Kit.Of(job)), on ? Color.white : new Color(.62f, .62f, .68f)).Cut(14); var tap = Flat(At(r, (d - Finger) / 2, (d - Finger) / 2, Finger, Finger), Clear); places["to" + job] = tap.rectTransform; OnTap(tap, () => { if (job != shown) Turn(job); });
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
