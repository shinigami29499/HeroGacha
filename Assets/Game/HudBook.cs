using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>All heroes, and the page of one of them (the owner's choice of 27 December 2026: iron and coloured glass).
/// Gallery: every hero stands there once, in a window whose glass has the colour of the element; a star marks who is in the team. Few heroes: one row of large windows. Many: two rows that are pushed sideways, and a choice of the class.
/// Page: the drawing on the left, the skill and the ultimate as tall windows, the three passives on iron plates. Arrows, the small windows above or a push on the drawing lead to the next hero.
/// The texts come out of Kit.cs with their marks (Glossary, Passage). Words with a dotted line below explain themselves on press and hold (Hint).</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- the large pictures

    /// <summary>A large picture. In memory only while its page is open. part: what is seen of the drawing.</summary>
    class Large { public string page; public Slab on; public string file; public Rect part; public Func<Pic> old; public Texture held; }
    readonly List<Large> larges = new();
    void Late(string page, Slab s, Kit k, string name, Func<Pic> old) => larges.Add(new Large { page = page, on = s, file = k.art == null ? null : File(k, name), part = s.part, old = old });
    /// <summary>Loads the pictures of this page and gives back those of all others.</summary>
    void Hold(string page)
    {
        foreach (var l in larges)
        {
            if (l.page != page || l.on.picture) continue; l.held = l.file == null ? null : Resources.Load<Texture>(l.file); var p = l.held ? new Pic { from = l.held, part = l.part } : l.old(); l.on.picture = p.from; l.on.part = p.part; l.on.SetAllDirty();
        }
        foreach (var l in larges) if (l.page != page) Leave(l);
    }
    void Leave(Large l)
    {
        if (!l.on.picture) return; l.on.picture = null; l.on.SetAllDirty(); var t = l.held; l.held = null; if (!t) return; foreach (var x in larges) if (x.held == t) return; Resources.UnloadAsset(t);          // another page may still show the same drawing
    }
    /// <summary>A page is made anew: its pictures go first.</summary>
    void Forget(string page, ref RectTransform it) { foreach (var l in larges) if (l.page == page) Leave(l); larges.RemoveAll(l => l.page == page); if (it) { it.gameObject.SetActive(false); Destroy(it.gameObject); it = null; } }

    /// <summary>Only for checks: how many large pictures a page has ("hero" or "heroes"), how many show their drawing now, how many show nothing, and how many of the drawings are in memory (known by name and size).</summary>
    public static (int all, int drawn, int empty, int loaded) Larges(string page = "hero")
    {
        int all = 0, n = 0, bare = 0, there = 0; foreach (var l in one.larges) { if (l.page != page) continue; all++; if (l.on.picture == null) bare++; else if (l.held && l.on.picture == l.held) n++; }
        foreach (var t in Resources.FindObjectsOfTypeAll<Texture2D>()) if (t.name == "portrait" && t.width == 668 || t.name.StartsWith("skill") && t.width == 392) there++;
        return (all, n, bare, there);
    }

    // ---------------------------------------------------------------- who there is

    /// <summary>Every hero once, in the order of the classes. A class without a hero of its own, drawn and named, does not count.</summary>
    static List<Job> Everybody() { var list = new List<Job>(); var names = new HashSet<string>(); foreach (Job j in Enum.GetValues(typeof(Job))) { var k = Kit.Of(j); if (k.art != null && names.Add(k.hero)) list.Add(j); } return list; }
    static bool Fights(Kit k) { foreach (var h in Hero.Team) if (h.Kit.hero == k.hero) return true; return false; }
    /// <summary>The element of a hero: its sign, its word, the colour of the word and of the glass.</summary>
    static (string sign, string word, Color tone, Color glass) Element(Kit k) => k.hero == "Celeste" ? ("light", "Light", new Color(1, .90f, .66f), Amber) : ("burn", "Fire", new Color(1, .60f, .28f), Ruby);
    /// <summary>Whether this skill has a drawing of its own. Without one the page shows its sign, never the picture of another hero.</summary>
    static bool Drawn(Kit k, Skill s) => k.hero != "Celeste" || s == k.Active || s == k.Ultimate;
    static Color Glass_(Kit k) => Element(k).glass;
    /// <summary>The part of a drawing that fills a window of this shape. at: middle of the picture, from the left; top: how much of it is left out above; zoom: 1 = as much as possible is seen.</summary>
    static Rect Behind(float shape, float own, float at, float top, float zoom) { float w = Mathf.Min(1, shape / own) / zoom, h = w * own / shape; return new Rect(Mathf.Clamp(at - w / 2, 0, 1 - w), 1 - top - h, w, h); }

    // ---------------------------------------------------------------- all heroes

    RectTransform galleryBack, bookBack;              // both are the place "back": Open says which one counts
    const int Few = 8; Job? only; (Vector2 size, Job? only, string team) hung;

    void Gallery()
    {
        string now = ""; foreach (var h in Hero.Team) now += h.Kit.hero + " "; var want = (((RectTransform)pages).rect.size, only, now); if (gallery && hung == want) return; hung = want; Forget("heroes", ref gallery);
        var all = Hall("Gallery", out gallery); galleryBack = Header(all, "back", "Heroes", () => Open("pause")); var list = Everybody(); if (list.Count > Few) { Classes(all); if (only is { } o) list.RemoveAll(j => j != o); } else only = null;
        if (list.Count <= Few && only == null) { Row(all, list); Bar_(all, 1490, 32, 350, 84, "melee", "Team", false, "positions", () => Open("team")); } else Wall(all, list);
    }

    /// <summary>One row of large windows; what is left of the row stays dark.</summary>
    void Row(RectTransform all, List<Job> list)
    {
        float step = list.Count <= 5 ? 366 : 1830f / list.Count, W = step - 46, H = 660; int places_ = Mathf.Max(5, list.Count);
        for (int i = 0; i < places_; i++)
        {
            float x = 68 + i * step; const float Y = 158; if (i >= list.Count) { var none = Window(At(all, x, Y, W, H), null, new Rect(0, 0, 1, 1), Blue, 28, W * .62f); none.lit = 0; none.color = A(Blue, .55f); continue; }
            Card_(all, list[i], x, Y, W, H, true);
        }
    }

    /// <summary>Two rows that can be pushed sideways.</summary>
    void Wall(RectTransform all, List<Job> list)
    {
        const float W = 208, H = 334, Step = 240, High = 470; float half = ((RectTransform)pages).rect.width / all.localScale.x / 2; int columns = (list.Count + 1) / 2;
        var view = At(all, 960 - half, 130, half * 2, 950); Flat(view, Clear).raycastTarget = true; var long_ = At(view, 0, 0, Mathf.Max(half * 2, half - 960 + 70 + columns * Step + 60), 950); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = long_; push.viewport = view; push.vertical = false; push.scrollSensitivity = 40;
        for (int i = 0; i < list.Count; i++) Card_(long_, list[i], half - 960 + 60 + i / 2 * Step, 8 + i % 2 * High, W, H, false);
    }

    /// <summary>The classes to choose from, only when there are many heroes.</summary>
    void Classes(RectTransform all) { for (int i = 0; i < 8; i++) { Job? j = i == 0 ? null : (Job)(i - 1); var r = At(all, 990 + i * 110, 32, 98, 76); places["class" + i] = r; Forged(r, 0, 0, 98, 76, only == j); if (i == 0) Word(At(r, 0, 0, 98, 76), "All", 29, Bright, TextAnchor.MiddleCenter, true); else Sign(At(r, 28, 17, 42, 42), Names[i - 1], Bright); OnTap(Flat(At(r, 0, 0, 98, 76), Clear), () => { only = j; Open("heroes"); }); } }

    /// <summary>A hero in a window, the name on the sill below it.</summary>
    void Card_(RectTransform on, Job job, float x, float y, float w, float h, bool large)
    {
        var k = Kit.Of(job); var e = Element(k); float ring = large ? 28 : 17, low = large ? 206 : 112, big = large ? 50 : 32, small = large ? 28 : 22; var r = At(on, x, y, w, h + low - 26); places["hero" + job] = r;
        // Large windows show the drawing of the page, small ones the face from the sheet of the fight, which is in memory anyway.
        Flat(At(r, 0, w * .7f, w, h - w * .7f), A(Color.black, .5f)).Soft(26); var pane = large ? Window(At(r, 0, 0, w, h), null, Look(k, w / h), e.glass, ring, w * .62f) : Window(At(r, 0, 0, w, h), Portrait(k, 0, w / h, .8f), e.glass, ring, w * .62f); if (large) Late("heroes", pane, k, "portrait", () => OldFace(0, w / h));
        float sill = h - 26; Forged(r, -8, sill, w + 16, low); Word(At(r, 0, sill + (large ? 12 : 6), w, big * 1.2f), k.hero, (int)big, Bright, TextAnchor.MiddleCenter, true); float line = sill + (large ? 82 : 58);
        float first = Wide(k.Name, small), second = large ? Wide(e.word, small) : 0, sign = small * 1.3f, room = large ? first + second + 2 * sign + 16 + 30 : first + 2 * sign + 24, at = (w - room) / 2;
        Sign(At(r, at, line, sign, sign), Names[(int)job], Bright); Word(At(r, at + sign + 8, line, first, sign), k.Name, (int)small, Bright); at += sign + 8 + first + (large ? 30 : 16); Sign(At(r, at, line, sign, sign), e.sign, e.tone); if (large) Word(At(r, at + sign + 8, line, second, sign), e.word, (int)small, e.tone);
        if (Fights(k)) { if (large) { Flat(At(r, 22, sill + 132, w - 44, 1.5f), IronLine); float t = Wide("In the team", 26), a = (w - t - 36) / 2; Member(r, a, sill + 150, 28); Word(At(r, a + 38, sill + 144, t, 40), "In the team", 26, Glow); } else Member(r, w - 34, sill + 14, 24); }
        var tap = Flat(At(r, -8, 0, w + 16, sill + low), Clear); OnTap(tap, () => Turn(job)); tap.GetComponent<Tap>().late = !large;
    }
    /// <summary>What of the large drawing stands behind a window.</summary>
    static Rect Look(Kit k, float shape) => k.hero == "Celeste" ? Behind(shape, 668f / 1156, .53f, .025f, 1.12f) : Behind(shape, 668f / 1156, .42f, .01f, 1.12f);
    float Wide(string text, float size) { ruler ??= Prose.Ruler(plain, heavy, pages.GetComponent<Canvas>().scaleFactor); float w = 0; foreach (char c in text) w += ruler(c, false, size); return w; }

    // ---------------------------------------------------------------- the page of one hero

    public const float Smallest = 20;                 // no text of a skill is smaller than this, of 1080
    const float CardsY = 152, CardsH = 892, Long = 800f / 392;          // where the skills begin and how high they are; height of a drawing by its width
    static readonly Color Deep = new(.060f, .042f, .062f);
    Job shown = Job.Warrior; (Job, Vector2, float, bool) built; Hint hint; Func<char, bool, float, float> ruler;
    (Job, Vector2, float, bool) Glass() { var r = ((RectTransform)pages).rect; return (shown, r.size, pages.GetComponent<Canvas>().scaleFactor, Fights(Kit.Of(shown))); }

    /// <summary>What a text has got and what it needs. ok: large enough to read, whole, and every mark known.</summary>
    public struct Fitted { public string name, wrong; public float size, high, room; public bool ok; }
    readonly List<Fitted> fits = new();

    void Book()
    {
        if (book && built == Glass()) return; Forget("hero", ref book); var k = Kit.Of(shown); var e = Element(k); built = Glass(); fits.Clear(); ruler = Prose.Ruler(plain, heavy, built.Item3); var all = Hall("Hero", out book); hint = null; var words = new List<Hint.Word>();
        // The drawing, fading into the ground at its right side; on wide glass also at its left.
        const float W = 690; var ground = Color.Lerp(new Color(.105f, .13f, .19f), Ground, .5f); var art = Draw(At(all, 0, 0, W, 1080), null, k.hero == "Celeste" ? Behind(W / 1080, 668f / 1156, .6f, 0, 1.12f) : Behind(W / 1080, 668f / 1156, .5f, 0, 1), Color.white); Late("hero", art, k, "portrait", () => OldFace(0, W / 1080));
        var side = Flat(At(all, W - 260, 0, 261, 1080), A(ground, 0)); side.Far(ground).Ramp(0, 1).free = true; if (((RectTransform)pages).rect.width > 1930) { var left = Flat(At(all, -1, 0, 130, 1080), ground).Far(A(ground, 0)); left.free = true; }
        Flat(At(all, 0, 690, W, 390), A(Ground, 0)).Foot(A(Ground, .94f)).Ramp(0, .75f).free = true; var push = Flat(At(all, 0, 0, W, 1080), Clear); push.raycastTarget = true; push.gameObject.AddComponent<Swipe>().act = Next;
        bookBack = Header(all, "back", null, () => Open("heroes")); Word(At(all, 60, 830, 600, 116), k.hero, (int)Mathf.Min(104, 104 * 560 / Measure(k.hero, 104)), Bright, thick: true); float x = 62;
        Tag(Names[(int)k.job], k.Name, Bright); Tag(e.sign, e.word, e.tone); if (Fights(k)) { Member(all, x + 2, 962, 32); Word(At(all, x + 44, 954, 200, 48), "In the team", 29, Glow); }
        void Tag(string sign, string text, Color c) { Sign(At(all, x, 957, 42, 42), sign, c); Word(At(all, x + 52, 954, 200, 48), text, 31, c); x += 52 + Wide(text, 31) + 34; }

        // The others: arrows beside the drawing, small windows above.
        var list = Everybody(); int here = Mathf.Max(0, list.FindIndex(j => Kit.Of(j).hero == k.hero)); if (list.Count > 1) { Arrow(18, "before", -1); Arrow(W - 96, "next", 1); }
        const int Seen = 4; int from = Mathf.Clamp(here - 1, 0, Mathf.Max(0, list.Count - Seen));
        for (int i = from; i < Mathf.Min(list.Count, from + Seen); i++) { var job = list[i]; bool on = i == here; var o = Kit.Of(job); float s = on ? 1 : .88f; var r = At(all, 712 + (i - from) * 104, 6, 96, 112); places["other" + (i - from)] = r; var w = Window(At(r, 48 - 48 * s, 112 - 112 * s, 96 * s, 112 * s), Portrait(o, 0, 96f / 112, .8f), Glass_(o), 9, 60 * s); w.lit = on ? 1 : 0; OnTap(Flat(At(r, -4, -10, 104, 130), Clear), () => { if (job != shown) Turn(job); }); }
        void Arrow(float ax, string name, int way) { var r = At(all, ax, 470, 78, 140); places[name] = r; Forged(r, 0, 0, 78, 140); var s = At(r, 17, 48, 44, 44); if (way > 0) { s.localRotation = Quaternion.Euler(0, 0, 180); s.pivot = Mid; s.anchoredPosition = new Vector2(39, -70); } Sign(s, "back", Bright); OnTap(Flat(At(r, -14, -20, 106, 180), Clear), () => Next(way)); }

        // Numbers.
        (string sign, string name, string text)[] facts = { ("health", "Health", k.health.ToString("0")), ("power", "Attack", k.Far ? $"{k.shot * k.might:0}" : $"{7 * k.might:0} - {20 * k.might:0}"), ("guard", "Dodge", (k.evade * 100).ToString("0") + "%"), ("pace", "Speed", k.pace.ToString("0.0")) };
        for (int i = 0; i < 4; i++) { float at = 1146 + i * 176; Sign(At(all, at, 42, 46, 46), facts[i].sign, Brass); Word(At(all, at + 56, 22, 120, 36), facts[i].name, 25, Soft); Word(At(all, at + 56, 58, 120, 44), facts[i].text, 34, Bright, thick: true); }

        // Skills.
        float line = Mathf.Min(Lay(336, k.Active, false).y, Lay(340, k.Ultimate, true).y); Tall(712, 336, k.Active, false); Tall(1064, 340, k.Ultimate, true);          // both names stand at the same height
        const float step = (CardsH - 2 * 12) / 3 + 12; Plate(CardsY, k.First); Plate(CardsY + step, k.Other); if (k.Own != null) Plate(CardsY + 2 * step, k.Own);
        Panel_(k, words);

        // Letters of a passage, its dotted lines, and what of it can be held.
        void Write(RectTransform on, Vector2 start, float px, float py, Passage p)
        {
            var r = At(on, px, py, p.wide, p.high); r.gameObject.AddComponent<Prose>().Say(p, plain, false); Still(r); r = At(on, px, py, p.wide, p.high); r.gameObject.AddComponent<Prose>().Say(p, heavy, true); Still(r); if (p.spots.Count == 0) return;
            r = At(on, px, py, p.wide, p.high); var d = r.gameObject.AddComponent<Dots>(); d.picture = icons; d.full = Cell("").center; d.say = p; Still(r); int first = words.Count == 0 ? 0 : words[^1].group + 1;
            foreach (var s in p.spots) words.Add(new Hint.Word { id = s.id, group = first + s.group, at = new Rect(start.x + px + s.at.x, start.y + py + s.at.y, s.at.width, s.at.height) });
        }
        static void Still(RectTransform r) => r.GetComponent<Graphic>().raycastTarget = false;

        // The largest size at which the text has room, not below the smallest one.
        Passage Best(string text, float width, float room, float size) { while (true) { var p = Passage.Lay(text, k, width, size, ruler); if (p.high <= room && !p.torn || size <= Smallest) return p; size = Mathf.Max(Smallest, size - 1); } }
        void Note(string name, Passage p, float room) => fits.Add(new Fitted { name = name, wrong = string.Join(" ", p.wrong), size = p.size, high = p.high, room = room, ok = p.high <= room + .5f && !p.torn && p.size >= Smallest && p.wrong.Count == 0 });
        float Title(string text, float size, float width) => Mathf.Floor(Mathf.Min(size, size * width / Mathf.Max(1, Measure(text, size))));
        Func<Pic> Old(Skill s, float shape) => () => s == k.Active || s == k.Ultimate ? Small(k, s, shape) : OldSkill(s, shape);

        // Where the name begins in a tall window: as low as the text allows, so that much of the drawing is seen.
        (float y, float big, float room, Passage p) Lay(float w, Skill s, bool great) { float inner = w - 76, big = Title(s.name, great ? 42 : 38, inner), room = CardsH - 42 - 340 - big - 48; var p = Best(s.text, inner, room, 28); return (Mathf.Min(520, CardsH - 42 - big - 48 - p.high), big, room, p); }
        void Tall(float tx, float w, Skill s, bool great)
        {
            const float ring = 22, left = 42; var start = new Vector2(tx, CardsY); var r = At(all, tx, CardsY, w, CardsH); float inner = w - left - 34; var glass = great ? Glass_(k) : Blue;
            // The drawing fills the width; below it the window is dark.
            Flat(At(r, 0, w * .7f, w, CardsH - w * .7f), A(Color.black, .5f)).Soft(26); float share = CardsH / (w * 1.12f * Long); var pane = Window(At(r, 0, 0, w, CardsH), null, new Rect(.054f, 1 - share - (great ? .0f : .02f), .892f, share), glass, ring, w * .62f); Late("hero", pane, k, "skill" + Array.IndexOf(k.skills, s), Old(s, w / CardsH));
            var (_, big, room, p) = Lay(w, s, great); Note(s.name, p, room); float y = line, head = big + 48, fade = y - 110;
            Flat(At(r, ring + 1, fade, w - 2 * ring - 2, CardsH - fade - ring - 1), A(Deep, 0)).Foot(Deep).Ramp(0, 140 / (CardsH - fade - ring)).free = true;
            Word(At(r, left, y, inner, big), s.name, (int)big, great ? Glow : Bright, thick: true); Word(At(r, left, y + big + 9, inner, 26), great ? "ULTIMATE" : s.auto ? "AUTO SKILL" : "SKILL", 21, great ? Glossary.Burn : Glossary.Event, thick: true, dark: false); Write(r, start, left, y + head, p);
            // What it costs, in the keystone.
            const float g = 124; float gx = (w - g) / 2, gy = -30; Gem(r, gx, gy, g, great ? new Color(.70f, .22f, .13f) : Blue); Word(At(r, gx, gy + 24, g, 44), great ? "100" : k.rest.ToString("0.#"), 38, Color.white, TextAnchor.MiddleCenter, true); var unit = Passage.Lay(great ? "[mana:mana]" : "[wait:sec]", k, 200, Smallest, ruler, Color.white); Write(r, start, gx + (g - unit.wide) / 2, gy + 64, unit);
        }

        void Plate(float y, Skill s)
        {
            const float px = 1420, w = 432, h = (CardsH - 2 * 12) / 3, wide = 104, left = 130, inner = w - left - 14; var start = new Vector2(px, y); var r = At(all, px, y, w, h); bool plain_ = s == k.Own || !Drawn(k, s); Forged(r, 0, 0, w, h); float high = h - 32;
            if (plain_) { Window(At(r, 14, 16, wide, high), null, new Rect(0, 0, 1, 1), Glass_(k), 10, 64); Sign(At(r, 34, 16 + high / 2 - 26, 64, 64), s.icon, e.tone); }
            else { float shape = wide / high; Late("hero", Window(At(r, 14, 16, wide, high), null, Behind(shape, 392f / 800, .5f, .10f, 1.28f), Glass_(k), 10, 64), k, "skill" + Array.IndexOf(k.skills, s), Old(s, shape)); }
            float big = Title(s.name, 31, inner), top = 16 + big + 6; Word(At(r, left, 14, inner, big + 4), s.name, (int)big, Bright, thick: true); Word(At(r, left, top + 2, inner, 24), s.tag.ToUpperInvariant(), 20, Brass, thick: true, dark: false); top += 34;
            float room = h - 14 - top; var p = Best(s.text, inner, room, 24); Note(s.name, p, room); Write(r, start, left, top, p);
        }

        // The panel with the explanation. One for all words; only its letters change.
        void Panel_(Kit kit, List<Hint.Word> held)
        {
            var r = At(all, 706, CardsY - 24, 1160, CardsH + 34); hint = r.gameObject.AddComponent<Hint>(); hint.board = all; hint.words.AddRange(held); hint.lights = new Graphic[2]; for (int i = 0; i < 2; i++) { hint.lights[i] = Flat(At(all, 0, 0, 10, 10), A(White, .16f)).Round(7); hint.lights[i].enabled = false; }
            const float w = 470, margin = 26; var p = hint.panel = At(all, 0, 0, w, 200); hint.fade = p.gameObject.AddComponent<CanvasGroup>(); hint.fade.blocksRaycasts = false; hint.fade.alpha = 0;
            Slab Fill_(Color c, float drop = 0) { var f = Whole(p, "Plate"); f.offsetMin = f.offsetMax = new Vector2(0, -drop); return Flat(f, c).Cut(14); }
            Fill_(new Color(0, 0, .03f, .75f), 6).Round(14).Soft(34); Fill_(new Color(.085f, .095f, .135f)); var line = Fill_(White).Line(2.5f); var disc = Flat(At(p, margin - 4, 16, 56, 56), White).Cut(28); var sign = Sign(At(p, margin + 10, 30, 28, 28), "", new Color(.085f, .08f, .13f)); var name = Word(At(p, margin + 66, 20, w - margin * 2 - 66, 48), "", 29, White, thick: true, dark: false);
            var thin = At(p, margin, 82, w - 2 * margin, 10); var usual = thin.gameObject.AddComponent<Prose>(); var fat = At(p, margin, 82, w - 2 * margin, 10); var thick = fat.gameObject.AddComponent<Prose>(); usual.raycastTarget = thick.raycastTarget = false;
            hint.fill = id =>
            {
                var g = Glossary.Of(id); var t = Passage.Lay(g.text, kit, w - 2 * margin, 23, ruler, flat: true); name.text = g.name; name.color = line.color = disc.color = g.color; sign.part = g.sign == "star" ? Star : Cell(g.sign); sign.SetVerticesDirty(); usual.Say(t, plain, false); thick.Say(t, heavy, true); return new Vector2(w, 82 + t.high + 22);
            };
            p.gameObject.SetActive(false);
        }
    }

    float Measure(string text, float size) { float w = 0; foreach (char c in text) w += ruler(c, true, size); return w; }
    void Next(int way) { var list = Everybody(); if (list.Count < 2) return; int i = list.FindIndex(j => Kit.Of(j).hero == Kit.Of(shown).hero); Turn(list[((i + way) % list.Count + list.Count) % list.Count]); }

    /// <summary>Opens the page of the hero of this class.</summary>
    public static void Turn(Job job) { one.shown = job; Open("hero"); }

    // ---------------------------------------------------------------- only for checks

    /// <summary>Only for checks: who stands in the gallery, and whose page is open or was last.</summary>
    public static List<Job> Heroes => Everybody(); public static Job Shown => one.shown;
    /// <summary>Only for checks: all texts of the page, and the pane with the words that can be held.</summary>
    public static IReadOnlyList<Fitted> Fits => one.fits; public static Hint Held => one.hint;
    /// <summary>Only for checks: how this text would be broken into lines.</summary>
    public static Passage Try(string text, float width, float size) => Passage.Lay(text, Kit.Of(one.shown), width, size, one.ruler);
    /// <summary>Only for checks: a place on the page in points of the glass.</summary>
    public static Vector2 OnGlass(Vector2 board) { var r = one.hint.board.rect; return one.hint.board.TransformPoint(new Vector3(r.xMin + board.x, r.yMax - board.y)); }
}
