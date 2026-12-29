using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>All heroes, and the page of one of them.
/// Gallery: every hero stands there once, on a card with the strip of the element; a star marks who is in the team. Few heroes: one row of large cards. Many: two rows that are pushed sideways, and a choice of the class.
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
    /// <summary>The element of a hero: its sign, its word, the colour of the word on dark cards and of the strip.</summary>
    static (string sign, string word, Color tone, Color strip) Element(Kit k) => k.hero is "Evamor" or "Eva" or "Mor" ? ("aura", "Spirit", new Color(.86f, .82f, 1), new Color(.56f, .50f, .74f)) : k.hero == "Celestia" ? ("light", "Light", new Color(1, .90f, .66f), new Color(.96f, .76f, .34f)) : k.hero == "Lielle" ? ("water", "Water", new Color(.62f, .84f, 1), new Color(.20f, .52f, .86f)) : ("burn", "Fire", Gold, Fire);
    /// <summary>The part of a drawing that fills a window of this shape. at: middle of the picture, from the left; top: how much of it is left out above; zoom: 1 = as much as possible is seen.</summary>
    static Rect Behind(float shape, float own, float at, float top, float zoom) { float w = Mathf.Min(1, shape / own) / zoom, h = w * own / shape; return new Rect(Mathf.Clamp(at - w / 2, 0, 1 - w), 1 - top - h, w, h); }

    // ---------------------------------------------------------------- all heroes

    RectTransform galleryBack, bookBack;              // both are the place "back": Open says which one counts
    const int Few = 8; Job? only; (Vector2 size, Job? only, string team) hung;

    void Gallery()
    {
        inStory = false; string now = ""; foreach (var j in Progress.Fielded()) now += Kit.Of(j).hero + " "; var want = (((RectTransform)pages).rect.size, only, now); if (gallery && hung == want) return; hung = want; Forget("heroes", ref gallery);
        var all = Hall("Gallery", out gallery); galleryBack = Header(all, "back", "Heroes", () => Open(Back_("heroes"))); var list = Everybody(); if (list.Count > Few) { Classes(all); if (only is { } o) list.RemoveAll(j => j != o); } else only = null;
        if (list.Count <= Few && only == null) Row(all, list); else Wall(all, list);
    }
    /// <summary>The way to the places of the team.</summary>
    void Where_(RectTransform all) { var r = At(all, 1470, 28, 380, 64); places["positions"] = r; Flat(r, Color.white).Capsule(32); Flat(At(r, 0, 0, 380, 64), Hair).Capsule(32).Line(1.5f); Sign(At(r, 30, 15, 34, 34), "melee", Fire); Word(At(r, 82, 0, 270, 64), "Team positions", 29, Ink, dark: false); OnTap(Flat(At(r, 0, -28, 380, Finger), Clear), () => Open("team")); }

    /// <summary>One row of tall cards with the whole drawing seen, a place for every member a team can have (the empty ones marked as such), and below the team as it stands (owner, 27 December 2026).</summary>
    void Row(RectTransform all, List<Job> list)
    {
        int n = Mathf.Max(Slots, list.Count); float gap = n > 5 ? 18 : 24, W = Mathf.Min(360, (PageW - 120 - gap * (n - 1)) / n), high = W * 7 / 5 + Label, x = PageW / 2 - (n * W + (n - 1) * gap) / 2, y = 108 + (PageH - 274 - high) / 2;
        for (int i = 0; i < n; i++, x += W + gap) if (i < list.Count) Stand(all, list[i], x, y, W, high); else Vacant(At(all, x, y, W, high), W, high);
        Dock(all);
    }
    const int Slots = 5; const float Label = 110;

    /// <summary>A hero: the drawing, a strip of the element, and below on white the name, the class and the element.</summary>
    void Stand(RectTransform on, Job job, float x, float y, float w, float h)
    {
        var k = Kit.Of(job); var e = Element(k); float pic = h - Label; var r = At(on, x, y, w, h); places["hero" + job] = r;
        Flat(At(r, 0, 8, w, h), new Color(.1f, .1f, .18f, .34f)).Round(14).Soft(30); Flat(At(r, 0, 0, w, h), Color.white).Round(14); Flat(At(r, 0, 0, w, pic), new Color(.045f, .015f, .025f)).Round(14);
        Late("heroes", Draw(At(r, 0, 0, w, pic), null, new Rect(0, 0, 1, 1), Color.white).Round(14), k, "portrait", () => OldFace(0, w / pic));
        Flat(At(r, 0, pic - 3, w, 7), e.strip);
        Word(At(r, 18, pic + 10, w - 30, 52), k.hero, 40, Ink, thick: true, dark: false); float line = pic + 66; Sign(At(r, 18, line, 28, 28), Names[(int)job], Lead); Word(At(r, 52, line, 150, 28), k.Name, 23, Lead, dark: false);
        float word = Wide(e.word, 23), at = w - 18 - word; Word(At(r, at, line, word + 6, 28), e.word, 23, Lead, dark: false); Sign(At(r, at - 34, line, 28, 28), e.sign, e.strip);
        int many = Fielding(k);
        if (many > 0) { float tag = many > 1 ? 92 : 52; Flat(At(r, w - tag - 10, 10, tag, 44), A(Ink, .9f)).Round(10); Member(r, w - tag + 2, 19, 26, Gold); if (many > 1) Word(At(r, w - tag + 32, 10, 56, 44), "x" + many, 27, Color.white, thick: true); }
        Flat(At(r, 0, 0, w, h), A(Color.white, .9f)).Round(14).Line(3); OnTap(Flat(At(r, 0, 0, w, h), Clear), () => Turn(job));
    }

    /// <summary>A place no hero has taken yet: pale, with a thin frame and a plus in a diamond.</summary>
    void Vacant(RectTransform r, float w, float h)
    {
        float mid = (h - Label) / 2, d = Mathf.Min(110, w * .42f);
        Flat(At(r, 0, 0, w, h), A(Color.white, .42f)).Round(14); Flat(At(r, 0, 0, w, h), A(Lead, .45f)).Round(14).Line(2); Flat(At(r, 14, 14, w - 28, h - Label - 14), A(Hair, .30f)).Round(10);
        Flat(At(r, w / 2 - d / 2, mid - d / 2, d, d), A(Color.white, .9f)).Cut(d / 2); Flat(At(r, w / 2 - 20, mid - 3, 40, 6), Lead); Flat(At(r, w / 2 - 3, mid - 20, 6, 40), Lead);
        Flat(At(r, 18, h - Label + 28, w * .5f, 16), A(Hair, .7f)); Word(At(r, 18, h - 56, w - 30, 30), "Empty slot", 23, Lead, dark: false);
    }

    /// <summary>The team under the thumbs: a face for every place, and the way to the positions.</summary>
    void Dock(RectTransform all)
    {
        const float H = 128, W = PageW - 120; var r = At(all, 60, PageH - 150, W, H); Flat(At(r, 0, 6, W, H), new Color(.1f, .1f, .18f, .3f)).Round(14).Soft(26); Flat(At(r, 0, 0, W, H), Color.white).Round(14); Flat(At(r, 0, 20, 7, H - 40), Fire);
        Word(At(r, 36, 0, 220, H), "Your team", 32, Ink, thick: true, dark: false); int i = 0;
        foreach (var j in Progress.Fielded()) { if (i >= Slots) break; var k = Kit.Of(j); var f = At(r, 260 + i++ * 112, 14, 100, 100); Draw(At(f, 0, 0, 100, 100), Head(k), Color.white).Round(12); Flat(At(f, 0, 93, 100, 7), Element(k).strip); }
        for (; i < Slots; i++) { var f = At(r, 260 + i * 112, 14, 100, 100); Flat(f, A(Hair, .28f)).Round(12); Flat(At(f, 0, 0, 100, 100), A(Lead, .45f)).Round(12).Line(2); Flat(At(f, 36, 36, 28, 28), A(Lead, .35f)).Cut(14); }
        Orange(r, W - 28 - SmallW, (H - SmallH) / 2, false, "positions", "Team positions", () => Open("team"), "melee");
    }

    /// <summary>Two rows that can be pushed sideways.</summary>
    void Wall(RectTransform all, List<Job> list)
    {
        const float W = 236, H = 430, Step = 260, High = 454; float half = ((RectTransform)pages).rect.width / all.localScale.x / 2; int columns = (list.Count + 1) / 2;
        var view = At(all, PageW / 2 - half, 116, half * 2, PageH - 116); Flat(view, Clear).raycastTarget = true; var long_ = At(view, 0, 0, Mathf.Max(half * 2, half - PageW / 2 + 70 + columns * Step + 60), PageH - 116); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = long_; push.viewport = view; push.vertical = false; push.scrollSensitivity = 40;
        for (int i = 0; i < list.Count; i++) Tile(long_, list[i], half - PageW / 2 + 70 + i / 2 * Step, (PageH - 116 - 2 * High) / 2 + i % 2 * High, W, H);
    }

    /// <summary>The classes to choose from, only when there are many heroes.</summary>
    void Classes(RectTransform all) { for (int i = 0; i < 8; i++) { Job? j = i == 0 ? null : (Job)(i - 1); bool on = only == j; var r = At(all, PageW - 930 + i * 110, 28, 98, 64); places["class" + i] = r; Flat(r, on ? Fire : Color.white).Round(32); Flat(At(r, 0, 0, 98, 64), on ? Fire : Hair).Round(32).Line(1.5f); if (i == 0) Word(At(r, 0, 0, 98, 64), "All", 28, on ? Color.white : Ink, TextAnchor.MiddleCenter, true, false); else Sign(At(r, 30, 13, 38, 38), Names[i - 1], on ? Color.white : Ink); OnTap(Flat(At(r, 0, -6, 98, 76), Clear), () => { only = j; Open("heroes"); }); } }

    /// <summary>A small card of the wall of many heroes: the face from the sheet of the fight, which is in memory anyway.</summary>
    void Tile(RectTransform on, Job job, float x, float y, float w, float h)
    {
        var k = Kit.Of(job); var e = Element(k); const float edge = 10, round = 12, left = edge + 14, big = 34, small = 23, sign = small * 1.3f; var r = At(on, x, y, w, h); places["hero" + job] = r; var deep = new Color(.045f, .015f, .025f);
        Flat(At(r, 0, 6, w, h), new Color(.1f, .1f, .18f, .4f)).Round(round).Soft(20); Flat(At(r, 0, 0, w, h), deep).Round(round); Draw(At(r, 0, 0, w, h), Portrait(k, 0, w / h, .72f), Color.white).Round(round);
        Flat(At(r, 0, h - 190, w, 190), A(deep, 0)).Foot(A(deep, .95f)).Ramp(0, .7f).Round(round).free = true; Edge(r, edge, e.strip);
        float line = h - 26 - sign, name = line - big * 1.35f; if (Fights(k)) { Flat(At(r, w - 48, 12, 36, 36), A(Ink, .85f)).Cut(8); Member(r, w - 42, 18, 24, Gold); }
        Word(At(r, left, name, w - left - 10, big * 1.25f), k.hero, (int)big, White, thick: true); float at = left; Sign(At(r, at, line, sign, sign), Names[(int)job], White); at += sign + 8; Word(At(r, at, line, 160, sign), k.Name, (int)small, White); at += Wide(k.Name, small) + 14; Sign(At(r, at, line, sign, sign), e.sign, e.tone);
        Flat(At(r, 0, 0, w, h), A(Color.white, .9f)).Round(round).Line(3); var tap = Flat(At(r, 0, 0, w, h), Clear); OnTap(tap, () => Turn(job)); tap.GetComponent<Tap>().late = true;
    }
    float Wide(string text, float size) { size = Sized(size); ruler ??= Prose.Ruler(plain, heavy, pages.GetComponent<Canvas>().scaleFactor); float w = 0; foreach (char c in text) w += ruler(c, false, size); return w; }

    // ---------------------------------------------------------------- the page of one hero

    public const float Smallest = Least / Size;      // no text of a skill is smaller than this, in units
    const float SideW = 950, SideH = 760;          // the right side of the page
    static readonly Color Deep = new(.071f, .024f, .035f);
    Job shown = Job.Warrior; (Job, Vector2, float, bool, bool, int) built; Func<char, bool, float, float> ruler;
    (Job, Vector2, float, bool, bool, int) Glass() { var r = ((RectTransform)pages).rect; return (shown, r.size, pages.GetComponent<Canvas>().scaleFactor, Fights(Kit.Of(shown)), inStory, Progress.Level(shown)); }

    string heroFault = ""; int heroSkills;          // what does not fit on the page, "" if all does; how many skills it shows

    /// <summary>The page of one hero (Design/UI.md, "Where a hero stands"): the hero stands large at the left, cut out, alone on a ground that goes from the colour of the element into dark, nothing over her. At the right the name with element and class, what the hero does and says, the numbers, the skills as pictures (a tap opens the skill page, where every word is explained) and the way to the next level.</summary>
    void Book()
    {
        if (book && built == Glass()) return; Forget("hero", ref book); var k = Kit.Of(shown); var e = Element(k); built = Glass(); heroFault = ""; ruler = Prose.Ruler(plain, heavy, built.Item3);
        var all = Whole(pages, "Hero"); book = all; float wide = built.Item2.x, unit = PageH / Screen.height, edge = Mathf.Max(60, (Screen.width - Screen.safeArea.xMax) * unit + 16), left = Mathf.Max(0, Screen.safeArea.xMin * unit), right = wide - edge - SideW, down = PageH - SideH - 56;          // the right side stands low, under the thumb, and the hero has the rest
        Dusk(all, k.hero);

        bool cut = k.art != null; float region = right - 170 - left; Staged(all, "hero", k, left * Size + Mathf.Min(660, region * Size / 2));
        var push = Flat(At(all, left, Finger, region, PageH - Finger), Clear); push.raycastTarget = true; push.gameObject.AddComponent<Swipe>().act = Next; if (cut) { OnTap(push, () => ShowCard(k.hero, k.art)); push.GetComponent<Tap>().late = true; CardWay(all, left + 60, PageH - 130, "herocard", k.hero, k.art); }          // a tap opens the whole card, a push the next hero

        // The way back, the help and the places of the team.
        TopBack(all, "back", "Heroes", () => Open("heroes"), true); bookBack = places["back"]; var bar = At(all, wide - edge - 1850, 0, 1920, Finger); Where_(bar); if (HelpWay) HelpButton(bar);

        // Above the right side: the name, element and class, the title, what the hero does, and what the hero says behind a small line of its own.
        var name = At(all, right, 176, SideW, 290); Slide(name, 50); Word(At(name, 0, 0, 500, 60), k.hero, 52, White, thick: true); float next = Wide(k.hero, 52) + 34; Badge(e.sign, e.word, e.strip, e.sign == "light" ? Ink : Color.white); Badge(Names[(int)k.job], k.Name, White, Ink);
        if (Fights(k)) { Word(At(name, SideW - 240, 0, 200, 60), "In the team", 25, Gold, TextAnchor.MiddleRight, true); Member(name, SideW - 30, 16, 28, Gold); } TitleOf(name, k.hero, 0, 62, SideW, 28, TextAnchor.MiddleLeft);
        if (cut) { Fit("role", Word(At(name, 0, 110, SideW, 76), Said("role." + k.hero), 27, White, TextAnchor.UpperLeft, wrap: true), 76); Flat(At(name, 0, 206, 4, 72), Fire); Fit("spoken", Word(At(name, 24, 204, SideW - 24, 76), Said("spoken." + k.hero), 28, Pale, TextAnchor.MiddleLeft), 76); }
        void Badge(string sign, string word, Color plate, Color ink) { Flat(At(name, next, 10, 42, 42), plate).Cut(8); Sign(At(name, next + 6, 16, 30, 30), sign, ink); Word(At(name, next + 54, 8, 300, 46), word, 28, White, thick: true); next += Wide(word, 28) + 84; }

        // Her three faces, only to look at. The heroes to change to stand in the head of the page.
        for (int i = 0; i < 3; i++) if (FaceCard(k, i) is { } mood) { var r = At(all, right - 138, down + 84 + i * 126, 112, 112); Flat(At(r, 0, 4, 112, 112), new Color(.1f, .1f, .18f, .3f)).Cut(8).Soft(14); Draw(r, mood, Color.white).Cut(8); Flat(At(r, 0, 0, 112, 112), Color.white).Cut(8).Line(3); }
        Others(all, right - 170, k);

        // The right side: skills or story.
        var story = Stories.GetValueOrDefault(k.hero); storyTabs = story != null; var column = At(all, right, down, SideW, SideH); Slide(column, 50);
        if (story != null) { StoryTabs(column, 0, 0, 200); if (inStory) { StoryPanel(column, story); return; } }

        // The level and seven numbers. Defense is the part of a hit that never arrives.
        static string Part(float v) => (v * 100).ToString("0") + "%";
        bool owned = Progress.Owns(shown); int level = Progress.Level(shown); float grown = Grown(level);
        (string sign, string name, string text)[] list = { ("health", "Health", (k.health * grown).ToString("0")), ("power", "Attack", Hits(k, grown)), ("knight", "Defense", Part(1 - k.soak)), ("vanish", "Evade", Part(k.evade)), ("guard", "Block", Part(k.block)), ("assassin", "Attack speed", (1 / k.interval).ToString("0.0") + "/sec"), ("step", "Movement speed", Travels(k).ToString("0.0") + " m/sec") };
        const float StatY = 84, CellW = SideW / 4, CellH = 92; Flat(At(column, 0, StatY + 6, SideW, 2 * CellH), new Color(.1f, .1f, .18f, .22f)).Cut(12).Soft(24); Flat(At(column, 0, StatY, SideW, 2 * CellH), A(Color.white, .96f)).Cut(12); Flat(At(column, 24, StatY + CellH, SideW - 48, 1.5f), Hair);
        if (owned) { string text = Said("level", level); Word(At(column, 24, StatY, CellW - 30, CellH), text, (int)Mathf.Min(38, 38 * (CellW - 36) / Wide(text, 38)), Fire, thick: true, dark: false); }
        for (int i = 0; i < list.Length; i++)
        {
            var (sign, what, text) = list[i]; var c = At(column, (i + 1) % 4 * CellW, StatY + (i + 1) / 4 * CellH, CellW, CellH); Sign(At(c, 14, 14, 26, 26), sign, Lead);
            Word(At(c, 44, 9, CellW - 48, 36), what, (int)Mathf.Min(25, 25 * (CellW - 48) / Wide(what, 25)), Lead, dark: false); Word(At(c, 15, 43, CellW - 30, 40), text, (int)Mathf.Min(31, 31 * (CellW - 36) / Wide(text, 31)), Ink, thick: true, dark: false);
        }

        // The skills: picture, kind and name.
        var told = Told(k); heroSkills = told.Count; const float SkillY = 296, Gap = 14, Pic = (SideW - 4 * Gap) / 5, SkillH = 298;
        for (int i = 0; i < told.Count; i++)
        {
            int n = i; var s = told[i]; bool great = s == k.Ultimate; var r = At(column, i * (Pic + Gap), SkillY, Pic, SkillH); places["heroskill" + i] = r;
            Flat(At(r, 0, 5, Pic, Pic), new Color(.1f, .1f, .18f, .3f)).Cut(10).Soft(18); SkillTile(r, 0, 0, Pic, k, s, "hero"); Flat(At(r, 0, 0, Pic, Pic), great ? Amber : Color.white).Cut(10).Line(great ? 6 : 4);
            string kind = Kind(k, s); Word(At(r, 0, Pic + 10, Pic, 26), kind, (int)Mathf.Min(20, 20 * Pic / Wide(kind, 20)), great ? Amber : Dim, TextAnchor.MiddleCenter, true, false);
            var (rows, size) = Named(s.name, 27, Pic); if (rows.Count > 2 || size < Smallest) heroFault += $" {s.name}: {rows.Count} rows of {size:0};"; float y = Pic + 42; foreach (string part in rows) { Word(At(r, 0, y, Pic, size * 1.14f), part, (int)size, White, TextAnchor.MiddleCenter, true, false); y += size * 1.14f; }
            OnTap(Flat(At(r, 0, 0, Pic, SkillH), Clear), () => ShowSkill(n));
        }
        if (owned) Orange(column, SideW - SmallW, SideH - SmallH, false, "raise", Said("raise"), () => Open("raise"));

        void Fit(string what, Text t, float room) { if (t.preferredHeight > room + .5f) heroFault += $" {what}: needs {t.preferredHeight:0} of {room:0};"; }
    }

    /// <summary>The drawing "stand" of each hero, measured in its own points: its size, the middle between the eyes from its upper left corner, and how high the head is (hair to chin, evened out for a head that looks up or down). A new hero needs a line here.</summary>
    static (Vector2 size, Vector2 eyes, float head) Measures(string hero) => hero == "Celestia" ? (new(864, 1210), new(420, 284), 250) : hero == "Lielle" ? (new(893, 1250), new(440, 320), 262) : (new(1024, 1188), new(433, 200), 290);
    /// <summary>One rule for every hero on every page (owner, 29 December 2026: "Also diff postion see?"): the eyes at this height and the head this high, on a sheet 1080 high.</summary>
    const float EyeLine = 330, HeadHigh = 270;
    /// <summary>A box for the drawing of a hero that hangs on the middle between the eyes: its place is where the eyes are, its scale the size of the head.</summary>
    static RectTransform Hung(RectTransform on, string hero, float x, float eyes, float head, bool turned = false)
    {
        var (size, at, own) = Measures(hero); float side = at.x / size.x; var r = Box(on, Corner, x, -eyes, size.x, size.y, new Vector2(turned ? 1 - side : side, 1 - at.y / size.y)); r.localScale = Vector3.one * (head / own); return r;
    }
    /// <summary>Whether the heroes stand free, cut out. Off until the design lead's own standing drawings are there (owner, 29 December 2026: "Art card look bad whn cut out"): until then the whole card picture stands at the edge of the page, as high as the page, and fades into it at its inner side.</summary>
    static readonly bool Standing = false;
    const float PanelHigh = 1080, PanelWide = PanelHigh * 5 / 7;
    /// <summary>The colour of such a card, and which side is the outer one. Its inner side always ends in nothing.</summary>
    static void Tint(Slab s, Color c, bool left) { if (left) { s.color = c; s.Far(A(c, 0)).Ramp(.55f, 1); } else { s.color = A(c, 0); s.Far(c).Ramp(0, .45f); } s.free = true; }
    /// <summary>The hero cut out, large, cut by the lower edge of the page. eyes: how far from the left, on a sheet 1080 high. A class without a drawing of its own shows the old face.</summary>
    Slab Staged(RectTransform all, string page, Kit k, float eyes) => Staged(all, page, k.hero, k.art != null ? File(k, "stand") : null, eyes);
    /// <summary>The same for a hero who may have no class yet: the name and the drawing, null for none.</summary>
    Slab Staged(RectTransform all, string page, string hero, string file, float eyes)
    {
        if (!Standing && file != null)
        {
            // At the edge of the glass, also where the page itself is a board in its middle.
            bool board = all.parent != pages; var place = Painted(board ? all.parent : all, 0); if (board) place.SetSiblingIndex(1); var card = At(place, 0, 0, PanelWide, PanelHigh); var whole = Draw(card, null, new Rect(0, 0, 1, 1), Color.white); Tint(whole, Color.white, true);
            larges.Add(new Large { page = page, on = whole, file = file.Replace("/stand", "/portrait"), part = whole.part, old = () => OldFace(0, 5 / 7f) }); Slide(card, -70); Alive.Make(whole, .010f, Vector2.zero, 5.5f); return whole;
        }
        var on = Painted(all, 0); var figure = file != null ? Hung(on, hero, eyes, EyeLine, HeadHigh) : At(on, eyes - 295, 130, 590, 826); var size = figure.sizeDelta;
        var drawn = Draw(figure, null, new Rect(0, 0, 1, 1), Color.white); if (hero == "Celestia") { drawn.color = A(Color.white, 0); drawn.Far(Color.white).Ramp(0, .07f).free = true; }          // her drawing is cut off at the left: the edge would show
        larges.Add(new Large { page = page, on = drawn, file = file, part = new Rect(0, 0, 1, 1), old = () => OldFace(0, size.x / size.y) }); Slide(figure, -70); Alive.Make(drawn, .006f, Vector2.zero, 5.5f); return drawn;
    }

    /// <summary>Metres a second on the way outside of combat, as the fight does it (Locks.cs).</summary>
    static float Travels(Kit k) => k.role == Role.Support ? Pace.WalkFast : k.job == Job.Warrior ? Pace.RunMedium : k.job == Job.Assassin ? Pace.RunFast : k.pace;

    /// <summary>The faces of the heroes side by side in the head of the page: a tap opens the page of that hero, a push on the figure the next one.</summary>
    void Others(RectTransform all, float x, Kit k)
    {
        const int Seen = 3; var list = Everybody(); if (list.Count < 2) return; int here = Mathf.Max(0, list.FindIndex(j => Kit.Of(j).hero == k.hero)), from = Mathf.Clamp(here - 1, 0, Mathf.Max(0, list.Count - Seen));
        for (int i = from; i < Mathf.Min(list.Count, from + Seen); i++)
        {
            var job = list[i]; bool on = i == here; var r = At(all, x + (i - from) * Finger, 12, 104, 104); Flat(At(r, 0, 4, 104, 104), new Color(.1f, .1f, .18f, .3f)).Cut(8).Soft(14); Flat(At(r, 0, 0, 104, 104), Color.white).Cut(8);
            Draw(At(r, 0, 0, 104, 104), Head(Kit.Of(job)), on ? Color.white : new Color(.66f, .66f, .70f)).Cut(8); Flat(At(r, 0, 0, 104, 104), on ? Fire : Color.white).Cut(8).Line(on ? 6 : 3); var tap = Flat(At(r, (104 - Finger) / 2, -12, Finger, Finger), Clear); places["to" + job] = tap.rectTransform; OnTap(tap, () => { if (job != shown) Turn(job); });
        }
    }

    /// <summary>The title a hero carries behind the name (owner, 29 December 2026), a smaller line under it. Its words stand in screens.txt as "title." and the name; a hero without one has no such line.</summary>
    static string TitleKey(string hero) => "title." + hero;
    /// <summary>The title in this place, made smaller where it would not fit. It always stands on dark ground.</summary>
    void TitleOf(Transform on, string hero, float x, float y, float w, float size, TextAnchor how) { if (!Has(TitleKey(hero))) return; string title = Said(TitleKey(hero)); Word(At(on, x, y, w, size * 1.4f), title, (int)Mathf.Min(size, size * w / (Wide(title, size) * 1.05f)), Dim, how, false, false); }

    float Measure(string text, float size) { float w = 0; foreach (char c in text) w += ruler(c, true, size); return w; }
    void Next(int way) { var list = Everybody(); if (list.Count < 2) return; int i = list.FindIndex(j => Kit.Of(j).hero == Kit.Of(shown).hero); Turn(list[((i + way) % list.Count + list.Count) % list.Count]); }

    /// <summary>Opens the page of the hero of this class.</summary>
    public static void Turn(Job job) { one.shown = job; Open("hero"); }

    // ---------------------------------------------------------------- only for checks

    /// <summary>Only for checks: who stands in the gallery, and whose page is open or was last.</summary>
    public static List<Job> Heroes => Everybody(); public static Job Shown => one.shown;
    /// <summary>Only for checks: as if the large card were pushed to the side.</summary>
    public static void Push(int way) => one.Next(way);
    /// <summary>Only for checks: what does not fit on the page, "" if all does; and how many skills it shows, 0 while it shows the story.</summary>
    public static (string fault, int skills) HeroState => (one.heroFault, one.storyTabs && one.inStory ? 0 : one.heroSkills);
    /// <summary>Only for checks: how this text would be broken into lines.</summary>
    public static Passage Try(string text, float width, float size) => Passage.Lay(text, Kit.Of(one.shown), width, size, one.ruler);
}
