using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>All heroes, and the page of one of them.
/// Gallery: every hero stands there once, on a card with the strip of the element; a star marks who is in the team. Few heroes: one row of large cards. Many: two rows that are pushed sideways, and a choice of the class.
/// Page (owner's drawing, 26 December 2026): the large card on the left, the numbers above, then two tall cards, the skill and the wider ultimate, and the three passives lying one below the other. Arrows, the small portraits above or a push on the large card lead to the next hero.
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
    /// <summary>The element of a hero: its sign, its word, the colour of the word on dark cards and of the strip.</summary>
    static (string sign, string word, Color tone, Color strip) Element(Kit k) => k.hero == "Celeste" ? ("light", "Light", new Color(1, .90f, .66f), new Color(.96f, .76f, .34f)) : ("burn", "Fire", Gold, Fire);
    /// <summary>Whether this skill has a drawing of its own. Without one the page shows its sign, never the picture of another hero.</summary>
    static bool Drawn(Kit k, Skill s) => k.hero != "Celeste" || s == k.Active || s == k.Ultimate;
    /// <summary>The part of a drawing that fills a window of this shape. at: middle of the picture, from the left; top: how much of it is left out above; zoom: 1 = as much as possible is seen.</summary>
    static Rect Behind(float shape, float own, float at, float top, float zoom) { float w = Mathf.Min(1, shape / own) / zoom, h = w * own / shape; return new Rect(Mathf.Clamp(at - w / 2, 0, 1 - w), 1 - top - h, w, h); }

    // ---------------------------------------------------------------- all heroes

    RectTransform galleryBack, bookBack;              // both are the place "back": Open says which one counts
    const int Few = 8; Job? only; (Vector2 size, Job? only, string team) hung;

    void Gallery()
    {
        string now = ""; foreach (var h in Hero.Team) now += h.Kit.hero + " "; var want = (((RectTransform)pages).rect.size, only, now); if (gallery && hung == want) return; hung = want; Forget("heroes", ref gallery);
        var all = Hall("Gallery", out gallery); galleryBack = Header(all, "back", "Heroes", () => Open("pause")); var list = Everybody(); if (list.Count > Few) { Classes(all); if (only is { } o) list.RemoveAll(j => j != o); } else only = null;
        if (list.Count <= Few && only == null) { Row(all, list); Where_(all); } else Wall(all, list);
    }
    /// <summary>The way to the places of the team.</summary>
    void Where_(RectTransform all) { var r = At(all, 1470, 28, 380, 64); places["positions"] = r; Flat(r, Color.white).Round(32); Flat(At(r, 0, 0, 380, 64), Hair).Round(32).Line(1.5f); Sign(At(r, 30, 15, 34, 34), "melee", Fire); Word(At(r, 82, 0, 270, 64), "Team positions", 29, Ink, dark: false); OnTap(Flat(At(r, 0, 0, 380, 64), Clear), () => Open("team")); }

    /// <summary>One row of large cards; what is left of the row are empty places.</summary>
    void Row(RectTransform all, List<Job> list)
    {
        int n = Mathf.Max(5, list.Count); const float Y = 150, H = 840; float step = (1780 + 28f) / n, W = step - 28;
        for (int i = 0; i < n; i++)
        {
            float x = 70 + i * step; if (i < list.Count) { Tile(all, list[i], x, Y, W, H, true); continue; }
            var r = At(all, x, Y, W, H); Flat(r, A(Color.white, .30f)).Round(16); Flat(At(r, 0, 0, W, H), A(Hair, .6f)).Round(16).Line(2); Flat(At(r, W / 2 - 14, H / 2 - 14, 28, 28), A(Hair, .5f)).Cut(14);
        }
    }

    /// <summary>Two rows that can be pushed sideways.</summary>
    void Wall(RectTransform all, List<Job> list)
    {
        const float W = 236, H = 430, Step = 260, High = 454; float half = ((RectTransform)pages).rect.width / all.localScale.x / 2; int columns = (list.Count + 1) / 2;
        var view = At(all, 960 - half, 116, half * 2, 964); Flat(view, Clear).raycastTarget = true; var long_ = At(view, 0, 0, Mathf.Max(half * 2, half - 960 + 70 + columns * Step + 60), 964); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = long_; push.viewport = view; push.vertical = false; push.scrollSensitivity = 40;
        for (int i = 0; i < list.Count; i++) Tile(long_, list[i], half - 960 + 70 + i / 2 * Step, 22 + i % 2 * High, W, H, false);
    }

    /// <summary>The classes to choose from, only when there are many heroes.</summary>
    void Classes(RectTransform all) { for (int i = 0; i < 8; i++) { Job? j = i == 0 ? null : (Job)(i - 1); bool on = only == j; var r = At(all, 990 + i * 110, 28, 98, 64); places["class" + i] = r; Flat(r, on ? Fire : Color.white).Round(32); Flat(At(r, 0, 0, 98, 64), on ? Fire : Hair).Round(32).Line(1.5f); if (i == 0) Word(At(r, 0, 0, 98, 64), "All", 28, on ? Color.white : Ink, TextAnchor.MiddleCenter, true, false); else Sign(At(r, 30, 13, 38, 38), Names[i - 1], on ? Color.white : Ink); OnTap(Flat(At(r, 0, -6, 98, 76), Clear), () => { only = j; Open("heroes"); }); } }

    /// <summary>A hero on a card. Large cards show the drawing of the page, small ones the face from the sheet of the fight, which is in memory anyway.</summary>
    void Tile(RectTransform on, Job job, float x, float y, float w, float h, bool large)
    {
        var k = Kit.Of(job); var e = Element(k); float edge = large ? 14 : 10, round = large ? 16 : 12, left = edge + (large ? 22 : 14), big = large ? 54 : 34, small = large ? 28 : 23, sign = small * 1.3f; var r = At(on, x, y, w, h); places["hero" + job] = r; var deep = new Color(.045f, .015f, .025f);
        Flat(At(r, 0, 6, w, h), new Color(.1f, .1f, .18f, .4f)).Round(round).Soft(large ? 34 : 20); Flat(At(r, 0, 0, w, h), deep).Round(round);
        if (large) Late("heroes", Draw(At(r, 0, 0, w, h), null, k.hero == "Celeste" ? Behind(w / h, 668f / 1156, .53f, .015f, 1.05f) : Behind(w / h, 668f / 1156, .40f, 0, 1.05f), Color.white).Round(round), k, "portrait", () => OldFace(0, w / h)); else Draw(At(r, 0, 0, w, h), Portrait(k, 0, w / h, .72f), Color.white).Round(round);
        float fade = large ? 330 : 190; Flat(At(r, 0, h - fade, w, fade), A(deep, 0)).Foot(A(deep, .95f)).Ramp(0, .7f).Round(round).free = true; Edge(r, edge, e.strip);
        float foot = h - (large ? 40 : 26), line = foot - sign, name = line - big * 1.35f; if (Fights(k)) { if (large) { Member(r, left, foot - 22, 26, Gold); Word(At(r, left + 36, foot - 28, 200, 38), "In the team", 25, Gold); line -= 48; name -= 48; } else { Flat(At(r, w - 48, 12, 36, 36), A(Ink, .85f)).Cut(8); Member(r, w - 42, 18, 24, Gold); } }
        Word(At(r, left, name, w - left - 10, big * 1.25f), k.hero, (int)big, White, thick: true); float at = left; Sign(At(r, at, line, sign, sign), Names[(int)job], White); at += sign + 8; Word(At(r, at, line, 160, sign), k.Name, (int)small, White); at += Wide(k.Name, small) + (large ? 26 : 14); Sign(At(r, at, line, sign, sign), e.sign, e.tone); if (large) Word(At(r, at + sign + 8, line, 120, sign), e.word, (int)small, e.tone);
        Flat(At(r, 0, 0, w, h), A(Color.white, .9f)).Round(round).Line(large ? 4 : 3); var tap = Flat(At(r, 0, 0, w, h), Clear); OnTap(tap, () => Turn(job)); tap.GetComponent<Tap>().late = !large;
    }
    float Wide(string text, float size) { ruler ??= Prose.Ruler(plain, heavy, pages.GetComponent<Canvas>().scaleFactor); float w = 0; foreach (char c in text) w += ruler(c, false, size); return w; }

    // ---------------------------------------------------------------- the page of one hero

    public const float Smallest = 20;                 // no text of a skill is smaller than this, of 1080
    const float CardsY = 262, CardsH = 750, Long = 800f / 392;          // where the cards begin and how high they are; height of a drawing by its width
    static readonly Color Deep = new(.071f, .024f, .035f);
    Job shown = Job.Warrior; (Job, Vector2, float, bool) built; Hint hint; Func<char, bool, float, float> ruler;
    (Job, Vector2, float, bool) Glass() { var r = ((RectTransform)pages).rect; return (shown, r.size, pages.GetComponent<Canvas>().scaleFactor, Fights(Kit.Of(shown))); }

    /// <summary>What a text has got and what it needs. ok: large enough to read, whole, and every mark known.</summary>
    public struct Fitted { public string name, wrong; public float size, high, room; public bool ok; }
    readonly List<Fitted> fits = new();

    void Book()
    {
        if (book && built == Glass()) return; Forget("hero", ref book); var k = Kit.Of(shown); var e = Element(k); built = Glass(); fits.Clear(); ruler = Prose.Ruler(plain, heavy, built.Item3);
        var all = Hall("Hero", out book); bookBack = Header(all, "back", "Heroes", () => Open("heroes")); Where_(all);
        // The clear pane that catches the finger lies over the cards, but below nothing that can be touched.
        hint = null; var words = new List<Hint.Word>();
        // The large card.
        const float W = 500, H = 866; var card = At(all, 70, 146, W, H); Flat(At(card, 0, 6, W, H), new Color(.1f, .1f, .18f, .4f)).Round(16).Soft(40); var deep = new Color(.045f, .015f, .025f); Flat(At(card, 0, 0, W, H), new Color(.40f, .16f, .15f)).Round(16).Foot(deep);
        Late("hero", Draw(At(card, 0, 0, W, H), null, k.hero == "Celeste" ? new Rect(.10f, .10f, .90f, .90f) : new Rect(0, 0, 1, 1), Color.white).Round(16), k, "portrait", () => OldFace(0, W / H)); Flat(At(card, 0, H - 330, W, 330), A(deep, 0)).Foot(A(deep, .93f)).Ramp(0, .8f).Round(16).free = true; Edge(card, 20, e.strip); Flat(At(card, -12, -12, W + 24, H + 24), A(Lead, .55f)).Round(26).Line(1.5f); Flat(At(card, 0, 0, W, H), A(Color.white, .9f)).Round(16).Line(4);
        Word(At(card, 48, H - 142, 300, 84), k.hero, (int)Mathf.Min(82, 82 * 420 / Measure(k.hero, 82)), White, thick: true); Word(At(card, 52, H - 60, 420, 32), e.word + " " + k.Name.ToLowerInvariant(), 27, Gold); if (Fights(k)) { Member(card, 282, H - 58, 26, Gold); Word(At(card, 316, H - 62, 170, 36), "In the team", 25, Gold); }
        for (int i = 0; i < 2; i++) { Flat(At(card, 38, 24 + i * 62, 52, 52), i == 0 ? Ink : e.strip).Cut(10); Sign(At(card, 45, 31 + i * 62, 38, 38), i == 0 ? Names[(int)k.job] : e.sign, i == 0 || e.sign == "burn" ? White : Ink); }
        Others(all, card, W, H, k);
        // Numbers.
        (string sign, string name, float v, string text)[] list = { ("health", "Health", k.health / 200, k.health.ToString("0")), ("power", "Attack", (k.Far ? k.shot / 13 : 1) * k.might / 1.3f, k.Far ? $"{k.shot * k.might:0}" : $"{7 * k.might:0} - {20 * k.might:0}"), ("guard", "Dodge", k.evade / .6f, (k.evade * 100).ToString("0") + "%"), ("pace", "Speed", k.pace / 7, k.pace.ToString("0.0")) };
        for (int i = 0; i < 4; i++) { var r = At(all, 620 + i * 312, 142, 294, 60); Flat(r, A(Color.white, .75f)).Round(6); Sign(At(r, 14, 9, 32, 32), list[i].sign, Lead); Word(At(r, 56, 0, 130, 50), list[i].name, 25, Lead, dark: false); Flat(At(r, 16, 48, 262, 5), new Color(.80f, .82f, .85f)).Round(2.5f); var v = Flat(At(r, 16, 48, 262, 5), Fire).Far(Gold); v.round = 2.5f; v.Fill = list[i].v; Word(At(r, 182, 0, 96, 50), list[i].text, 26, Ink, TextAnchor.MiddleRight, true, false); }
        // Cards.
        Head(620, "Skills", 730); Head(1382, "Passives", 468);
        Tall(620, 330, k.Active, false); Tall(970, 380, k.Ultimate, true); var third = k.Own; const float step = (CardsH - 2 * 18) / 3 + 18;
        Lying(CardsY, k.First); Lying(CardsY + step, k.Other); if (third != null) Lying(CardsY + 2 * step, third);
        Panel_(k, words);

        void Head(float x, string text, float w) { Word(At(all, x, 212, 300, 40), text, 27, Ink, thick: true, dark: false); float after = x + 20 + Measure(text, 27); Flat(At(all, after, 232, x + w - after, 1.5f), Hair); Flat(At(all, x + w - 40, 230, 40, 5), Lead); }

        // Letters of a passage, its dotted lines, and what of it can be held.
        void Write(RectTransform on, Vector2 from, float x, float y, Passage p)
        {
            var r = At(on, x, y, p.wide, p.high); r.gameObject.AddComponent<Prose>().Say(p, plain, false); Still(r); r = At(on, x, y, p.wide, p.high); r.gameObject.AddComponent<Prose>().Say(p, heavy, true); Still(r); if (p.spots.Count == 0) return;
            r = At(on, x, y, p.wide, p.high); var d = r.gameObject.AddComponent<Dots>(); d.picture = icons; d.full = Cell("").center; d.say = p; Still(r); int first = words.Count == 0 ? 0 : words[^1].group + 1;
            foreach (var s in p.spots) words.Add(new Hint.Word { id = s.id, group = first + s.group, at = new Rect(from.x + x + s.at.x, from.y + y + s.at.y, s.at.width, s.at.height) });
        }
        static void Still(RectTransform r) => r.GetComponent<Graphic>().raycastTarget = false;

        // The largest size at which the text has room, not below the smallest one.
        Passage Best(string text, float width, float room, float size, float least = Smallest) { while (true) { var p = Passage.Lay(text, k, width, size, ruler); if (p.high <= room && !p.torn || size <= least) return p; size = Mathf.Max(least, size - 1); } }
        void Note(string name, Passage p, float room) => fits.Add(new Fitted { name = name, wrong = string.Join(" ", p.wrong), size = p.size, high = p.high, room = room, ok = p.high <= room + .5f && !p.torn && p.size >= Smallest && p.wrong.Count == 0 });

        void Tall(float x, float w, Skill s, bool great)
        {
            var from = new Vector2(x, CardsY); var r = At(all, x, CardsY, w, CardsH); const float round = 14, left = 26, foot = 28; float inner = w - left - 20; var line = great ? new Color(1, .698f, .243f) : s.auto ? Sky : Fire;
            Flat(At(r, 0, 6, w, CardsH), great ? new Color(.80f, .34f, .10f, .62f) : new Color(.1f, .1f, .18f, .38f)).Round(round).Soft(great ? 38 : 26); Flat(At(r, 0, 0, w, CardsH), Deep).Round(round);
            float full = w * Long, cut = great ? 24 : 0, seen = Mathf.Min(CardsH, full - cut); Late("hero", Draw(At(r, 0, 0, w, seen), null, new Rect(0, 1 - (cut + seen) / full, 1, seen / full), Color.white).Round(round), k, "skill" + Array.IndexOf(k.skills, s), () => OldSkill(s, w / seen));
            // The text stands at the foot of the card; a longer one reaches further up.
            float big = Title(s.name, great ? 42 : 34, inner), head = big + 41; const float highest = 270; float room = CardsH - foot - highest - head; var p = Best(s.text, inner, room, great ? 25 : 24); Note(s.name, p, room); float y = Mathf.Min(great ? 492 : 430, CardsH - foot - head - p.high);
            float fade = y - 120; Flat(At(r, 0, fade, w, CardsH - fade), A(Deep, 0)).Foot(Deep).Ramp(0, 132 / (CardsH - fade)).Round(round).free = true;
            Word(At(r, left, y, inner, big), s.name, (int)big, great ? new Color(1, .784f, .31f) : White, thick: true, dark: false); Word(At(r, left, y + big + 6, inner, 24), great ? "ULTIMATE" : s.auto ? "AUTO SKILL" : "SKILL", 20, great ? Glossary.Burn : Glossary.Event, thick: true, dark: false); Write(r, from, left, y + head, p);
            Cost(r, from, great ? "100" : k.rest.ToString("0.#"), great ? "[mana:mana]" : "[wait:sec]", great); Flat(At(r, 0, 0, w, CardsH), s.auto || great ? line : A(line, .8f)).Round(round).Line(great ? 4 : 3);
        }
        float Title(string text, float size, float width) => Mathf.Floor(Mathf.Min(size, size * width / Mathf.Max(1, Measure(text, size))));

        // What it costs, in the upper corner, never beside the name.
        void Cost(RectTransform r, Vector2 from, string number, string unit, bool great)
        {
            float n = Measure(number, 38); var p = Passage.Lay(unit, k, 200, Smallest, ruler, great ? Color.white : null); var c = At(r, 16, 16, 14 + n + 8 + p.wide + 14, 60); Flat(c, great ? new Color(.94f, .478f, .11f, .95f) : new Color(.047f, .04f, .08f, .88f)).Round(12);
            Word(At(c, 14, 0, n, 60), number, 38, Color.white, thick: true, dark: false); Write(c, from + new Vector2(16, 16), 14 + n + 8, 19, p);
        }

        void Lying(float y, Skill s)
        {
            const float x = 1382, w = 468, h = (CardsH - 2 * 18) / 3, round = 14, wide = 152, left = 168, inner = w - left - 14; var from = new Vector2(x, y); var r = At(all, x, y, w, h); bool own = s == k.Own, bare = own || !Drawn(k, s);
            Flat(At(r, 0, 5, w, h), new Color(.1f, .1f, .18f, .38f)).Round(round).Soft(26); Flat(At(r, 0, 0, w, h), Deep).Round(round);
            if (bare) { Flat(At(r, 32, (h - 96) / 2, 96, 96), own ? new Color(.94f, .478f, .11f) : new Color(.20f, .16f, .19f)).Cut(16); Sign(At(r, 48, (h - 64) / 2, 64, 64), s.icon, Color.white); }
            else
            {
                // The heart of the drawing, large enough to be read in the small field.
                const float part = .94f; float high = part * h / wide / Long; Late("hero", Draw(At(r, 0, 0, wide, h), null, new Rect(.04f, 1 - .07f - high, part, high), Color.white).Round(round), k, "skill" + Array.IndexOf(k.skills, s), () => OldSkill(s, wide / h)); Flat(At(r, 104, 0, wide - 103, h), A(Deep, 0)).Far(Deep);
            }
            string tag = own ? s.tag.ToUpperInvariant() : s.tag == "Passive" ? "" : s.tag.ToUpperInvariant(); float big = Title(s.name, 28, inner), top = 16 + big + 9; Word(At(r, left, 16, inner, big), s.name, (int)big, White, thick: true, dark: false);
            if (tag != "") { Word(At(r, left, top - 3, inner, 24), tag, 20, own ? new Color(.957f, .76f, .353f) : Dim, thick: true, dark: false); top += 27; }
            float room = h - 14 - top; var p = Best(s.text, inner, room, 22); Note(s.name, p, room); Write(r, from, left, top, p); Flat(At(r, 0, 0, w, h), own ? new Color(.94f, .478f, .11f) : A(White, .5f)).Round(round).Line(own ? 3 : 2);
        }

        // The panel with the explanation. One for all words; only its letters change.
        void Panel_(Kit kit, List<Hint.Word> held)
        {
            var r = At(all, 610, CardsY - 10, 1250, CardsH + 20); hint = r.gameObject.AddComponent<Hint>(); hint.board = all; hint.words.AddRange(held); hint.lights = new Graphic[2]; for (int i = 0; i < 2; i++) { hint.lights[i] = Flat(At(all, 0, 0, 10, 10), A(White, .16f)).Round(7); hint.lights[i].enabled = false; }
            const float w = 470, side = 26; var p = hint.panel = At(all, 0, 0, w, 200); hint.fade = p.gameObject.AddComponent<CanvasGroup>(); hint.fade.blocksRaycasts = false; hint.fade.alpha = 0;
            Slab Fill_(Color c, float drop = 0) { var f = Whole(p, "Plate"); f.offsetMin = f.offsetMax = new Vector2(0, -drop); return Flat(f, c).Round(14); }
            Fill_(new Color(0, 0, .03f, .75f), 6).Soft(34); Fill_(new Color(.085f, .08f, .13f)); var line = Fill_(White).Line(2.5f); var disc = Flat(At(p, side - 3, 17, 54, 54), White).Cut(27); var sign = Sign(At(p, side + 10, 30, 28, 28), "", new Color(.085f, .08f, .13f)); var name = Word(At(p, side + 62, 20, w - side * 2 - 62, 48), "", 29, White, thick: true, dark: false);
            var thin = At(p, side, 82, w - 2 * side, 10); var usual = thin.gameObject.AddComponent<Prose>(); var fat = At(p, side, 82, w - 2 * side, 10); var thick = fat.gameObject.AddComponent<Prose>(); usual.raycastTarget = thick.raycastTarget = false;
            hint.fill = id =>
            {
                var g = Glossary.Of(id); var t = Passage.Lay(g.text, kit, w - 2 * side, 23, ruler, flat: true); name.text = g.name; name.color = line.color = disc.color = g.color; sign.part = g.sign == "star" ? Star : Cell(g.sign); sign.SetVerticesDirty(); usual.Say(t, plain, false); thick.Say(t, heavy, true); return new Vector2(w, 82 + t.high + 22);
            };
            p.gameObject.SetActive(false);
        }
    }

    /// <summary>The way to the other heroes: arrows at the sides of the large card, a push on it, and small portraits above.</summary>
    void Others(RectTransform all, RectTransform card, float W, float H, Kit k)
    {
        var push = Flat(At(card, 0, 0, W, H), Clear); push.raycastTarget = true; push.gameObject.AddComponent<Swipe>().act = Next; var list = Everybody(); if (list.Count < 2) return; int here = Mathf.Max(0, list.FindIndex(j => Kit.Of(j).hero == k.hero));
        for (int i = 0; i < 2; i++) { int way = i * 2 - 1; var r = At(card, i == 0 ? -34 : W - 34, H / 2 - 34, 68, 68); places[i == 0 ? "before" : "next"] = r; Flat(At(r, 0, 4, 68, 68), new Color(.1f, .1f, .18f, .45f)).Round(34).Soft(14); Flat(At(r, 0, 0, 68, 68), Ink).Round(34); Flat(At(r, 0, 0, 68, 68), A(Color.white, .9f)).Round(34).Line(3); var s = Box(r, Mid, 0, 0, 34, 34); if (i == 1) s.localRotation = Quaternion.Euler(0, 0, 180); Sign(s, "back", White); OnTap(Flat(At(r, -16, -40, 100, 148), Clear), () => Next(way)); }
        const int Seen = 6; int from = Mathf.Clamp(here - 2, 0, Mathf.Max(0, list.Count - Seen));
        for (int i = from; i < Mathf.Min(list.Count, from + Seen); i++) { var job = list[i]; bool on = i == here; var o = Kit.Of(job); var r = At(all, 620 + (i - from) * 98, 18, 86, 86); places["other" + (i - from)] = r; Draw(At(r, 0, 0, 86, 86), Portrait(o, 0, 1, .8f), on ? Color.white : new Color(.72f, .72f, .76f)).Round(12); Flat(At(r, 0, 0, 86, 86), on ? Fire : Hair).Round(12).Line(on ? 5 : 2); OnTap(Flat(At(r, -6, -14, 98, 110), Clear), () => { if (job != shown) Turn(job); }); }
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
