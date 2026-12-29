using System;
using System.Collections.Generic;
using UnityEngine;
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
    /// <summary>The element of a hero: its sign, its word, the colour of the word on dark cards and of the strip.</summary>
    static (string sign, string word, Color tone, Color strip) Element(Kit k) => k.hero is "Evamor" or "Eva" or "Mor" ? ("aura", "Spirit", new Color(.86f, .82f, 1), new Color(.56f, .50f, .74f)) : k.hero == "Celestia" ? ("light", "Light", new Color(1, .90f, .66f), new Color(.96f, .76f, .34f)) : k.hero == "Lielle" ? ("water", "Water", new Color(.62f, .84f, 1), new Color(.20f, .52f, .86f)) : ("burn", "Fire", Gold, Fire);
    /// <summary>The part of a drawing that fills a window of this shape. at: middle of the picture, from the left; top: how much of it is left out above; zoom: 1 = as much as possible is seen.</summary>
    static Rect Behind(float shape, float own, float at, float top, float zoom) { float w = Mathf.Min(1, shape / own) / zoom, h = w * own / shape; return new Rect(Mathf.Clamp(at - w / 2, 0, 1 - w), 1 - top - h, w, h); }

    // ---------------------------------------------------------------- all heroes

    RectTransform galleryBack, bookBack;              // both are the place "back": Open says which one counts
    Job? onlyClass; string onlyElement; (Vector2 size, Job? job, string element, string state) hung;

    /// <summary>All heroes as a grid that is pushed up and down (owner, 29 December 2026: "Heroe now show list with filtered calss elemenetal system"). At the left the elements and the classes, a second tap takes the choice back; a tap on a card opens the page of the hero.</summary>
    void Gallery()
    {
        inStory = false; string now = ""; foreach (var j in Progress.Fielded()) now += Kit.Of(j).hero + " "; foreach (var j in Everybody()) now += Progress.Level(j) + (Progress.Owns(j) ? "+" : "-"); var want = (((RectTransform)pages).rect.size, onlyClass, onlyElement, now); if (gallery && hung == want) return; hung = want; Forget("heroes", ref gallery);
        var all = Hall("Gallery", out gallery); galleryBack = Header(all, "back", "Heroes", () => Open(Back_("heroes"))); Where_(all); var every = Everybody();
        // The elements that heroes have, and all classes; what nobody has is pale and takes no finger.
        const float RailY = 200; float y = RailY; var elements = new List<(string sign, string word, Color tone, Color strip)>(); foreach (var j in every) { var e = Element(Kit.Of(j)); if (!elements.Exists(x => x.word == e.word)) elements.Add(e); }
        foreach (var e in elements) { string word = e.word; Choice(56, y, "element" + word, e.sign, word, e.strip, onlyElement == word, true, () => { onlyElement = onlyElement == word ? null : word; Open("heroes"); }); y += ChoiceH; }
        y = RailY; foreach (Job job in Enum.GetValues(typeof(Job))) { var c = job; Choice(56 + Finger + 6, y, "class" + job, Names[(int)job], Kit.Of(job).Name, Ink, onlyClass == job, every.Contains(job), () => { onlyClass = onlyClass == c ? null : c; Open("heroes"); }); y += ChoiceH; }
        Flat(At(all, GridX - 32, RailY, 2, PageH - RailY - 60), A(Hair, .5f));

        var list = every.FindAll(j => (onlyClass is not { } o || j == o) && (onlyElement == null || Element(Kit.Of(j)).word == onlyElement)); if (list.Count == 0) { Word(At(all, GridX, 0, PageW - GridX, PageH), Said("heroes.none"), 34, Lead, TextAnchor.MiddleCenter, dark: false); return; }
        const float Top = 150, Gap = 26; const int Columns = 6; float room = PageW - GridX - 50, wide = (room - (Columns - 1) * Gap) / Columns, high = wide * 7 / 5 + 6; int rows = (list.Count + Columns - 1) / Columns; float whole = rows * (high + Gap) + 70, seen = PageH - Top;
        var view = At(all, GridX - 20, Top, room + 40, seen); Flat(view, Clear).raycastTarget = true; places["heroeslist"] = view; var sheet = At(view, 0, 0, room + 40, Mathf.Max(seen, whole)); bool moves_ = whole > seen;
        if (moves_) { var mask = view.gameObject.AddComponent<RectMask2D>(); mask.softness = new Vector2Int(0, 30); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = sheet; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; }
        Come(view, Vector2.zero, 0); for (int i = 0; i < list.Count; i++) { var r = Plate_(sheet, list[i], 20 + i % Columns * (wide + Gap), 26 + i / Columns * (high + Gap), wide, high, list.Count > Many, moves_); if (i < 3 * Columns) Come(r, new Vector2(0, -Rise * 1.6f), .03f * (i % Columns + 2 * (i / Columns))); }

        void Choice(float x, float at, string place, string sign, string word, Color tone, bool on, bool there, Action act)
        {
            var r = At(all, x, at, Finger, ChoiceH); if (there) places[place] = r; const float d = 74; var plate = At(r, (Finger - d) / 2, 10, d, d); if (on) { Flat(At(r, (Finger - d) / 2, 14, d, d), A(tone, .45f)).Capsule(d / 2).Soft(20); Flat(plate, tone).Capsule(d / 2); }
            float pale = there ? 1 : .3f; Sign(At(r, (Finger - 44) / 2, 25, 44, 44), sign, on ? tone.maxColorComponent > .9f ? Ink : Color.white : A(tone, pale)); Word(At(r, 0, 92, Finger, 34), word, (int)Mathf.Min(24, 24 * (Finger - 8) / Wide(word, 24)), A(on ? Ink : Lead, pale), TextAnchor.MiddleCenter, on, false); if (there) OnTap(Flat(At(r, 0, 0, Finger, ChoiceH), Clear), act);
        }
    }
    const float ChoiceH = Finger - 1, GridX = 56 + 2 * Finger + 70; const int Many = 8;          // Many: with more heroes the cards take the face from the sheet of the fight, which is in memory anyway, and do not move
    /// <summary>The way to the places of the team.</summary>
    void Where_(RectTransform all) { var r = At(all, 1470, 28, 380, 64); places["positions"] = r; Flat(r, Color.white).Capsule(32); Flat(At(r, 0, 0, 380, 64), Hair).Capsule(32).Line(1.5f); Sign(At(r, 30, 15, 34, 34), "melee", Fire); Word(At(r, 82, 0, 270, 64), "Team positions", 29, Ink, dark: false); OnTap(Flat(At(r, 0, -28, 380, Finger), Clear), () => Open("team")); }

    /// <summary>A hero in the grid: the drawing to its edges, no frame; the words lie on a dark that comes out of the drawing itself. late: the grid can be pushed, so a tap counts when the finger goes.</summary>
    RectTransform Plate_(RectTransform on, Job job, float x, float y, float w, float h, bool small, bool late)
    {
        var k = Kit.Of(job); var e = Element(k); var deep = new Color(.045f, .02f, .035f); var r = At(on, x, y, w, h); places["hero" + job] = r; bool owned = Progress.Owns(job);
        Flat(At(r, 0, 8, w, h), new Color(.1f, .1f, .18f, .32f)).Round(24).Soft(28); Flat(At(r, 0, 0, w, h), deep).Round(24); var tone = owned ? Color.white : new Color(.45f, .45f, .5f);
        if (small) Draw(At(r, 0, 0, w, h), Portrait(k, 0, w / h, .72f), tone).Round(24); else Late("heroes", Draw(At(r, 0, 0, w, h), null, new Rect(0, 0, 1, 1), tone).Round(24), k, "portrait", () => OldFace(0, w / h));
        Flat(At(r, 0, h - 210, w, 210), A(deep, 0)).Foot(A(deep, .92f)).Ramp(0, .75f).Round(24).free = true;
        Word(At(r, 22, h - 108, w - 40, 50), k.hero, (int)Mathf.Min(38, 38 * (w - 44) / Wide(k.hero, 38)), White, thick: true);
        Sign(At(r, 22, h - 52, 30, 30), e.sign, e.tone); Sign(At(r, 62, h - 52, 30, 30), Names[(int)job], White); if (owned) Word(At(r, w - 172, h - 56, 150, 38), Said("level", Progress.Level(job)), 25, White, TextAnchor.MiddleRight);
        if (Fights(k)) { Flat(At(r, w - 62, 14, 48, 48), A(deep, .7f)).Capsule(24); Member(r, w - 52, 24, 28, Gold); }
        var tap = Flat(At(r, 0, 0, w, h), Clear); OnTap(tap, () => Turn(job)); tap.GetComponent<Tap>().late = late; return r;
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
