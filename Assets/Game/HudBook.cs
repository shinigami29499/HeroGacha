using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The page of the hero (owner's drawing, 26 December 2026): the large card on the left, the numbers above, then two tall cards, the skill and the wider ultimate, and the three passives lying one below the other.
/// The texts come out of Kit.cs with their marks (Glossary, Passage). Words with a dotted line below explain themselves on press and hold (Hint).</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- the large pictures

    /// <summary>A large picture of the hero page. In memory only while the page is open. part: what is seen of the drawing.</summary>
    class Large { public Slab on; public string file; public Rect part; public Func<Pic> old; public Texture held; }
    readonly List<Large> larges = new();
    Slab Late(RectTransform r, Kit k, string name, Rect part, Func<Pic> old) { var s = Draw(r, null, part, Color.white); larges.Add(new Large { on = s, file = k.art == null ? null : File(k, name), part = part, old = old }); return s; }
    void Hold(bool open)
    {
        if (open && book && Glass() != built) { Hold(false); larges.Clear(); book.gameObject.SetActive(false); Destroy(book.gameObject); Book(); }          // another glass or another hero: the page is made anew
        foreach (var l in larges)
        {
            if (open == (l.on.picture != null)) continue;
            if (open) { l.held = l.file == null ? null : Resources.Load<Texture>(l.file); var p = l.held ? new Pic { from = l.held, part = l.part } : l.old(); l.on.picture = p.from; l.on.part = p.part; }
            else { l.on.picture = null; if (l.held) Resources.UnloadAsset(l.held); l.held = null; }
            l.on.SetAllDirty();
        }
    }

    /// <summary>Only for checks: how many large pictures the hero page has, how many show their drawing now, how many show nothing, and how many of the drawings are in memory (known by name and size).</summary>
    public static (int all, int drawn, int empty, int loaded) Larges()
    {
        int n = 0, bare = 0, there = 0; foreach (var l in one.larges) { if (l.on.picture == null) bare++; else if (l.held && l.on.picture == l.held) n++; }
        foreach (var t in Resources.FindObjectsOfTypeAll<Texture2D>()) if (t.name == "portrait" && t.width == 668 || t.name.StartsWith("skill") && t.width == 392) there++;
        return (one.larges.Count, n, bare, there);
    }

    // ---------------------------------------------------------------- the page

    public const float Smallest = 20;                 // no text of a skill is smaller than this, of 1080
    const float CardsY = 262, CardsH = 750, Long = 800f / 392;          // where the cards begin and how high they are; height of a drawing by its width
    static readonly Color Deep = new(.071f, .024f, .035f);
    Job shown = Job.Warrior; (Job, Vector2, float) built; Hint hint; Func<char, bool, float, float> ruler;
    (Job, Vector2, float) Glass() { var r = ((RectTransform)pages).rect; return (shown, r.size, pages.GetComponent<Canvas>().scaleFactor); }

    /// <summary>What a text has got and what it needs. ok: large enough to read, whole, and every mark known.</summary>
    public struct Fitted { public string name, wrong; public float size, high, room; public bool ok; }
    readonly List<Fitted> fits = new();

    void Book()
    {
        var k = Kit.Of(shown); built = Glass(); fits.Clear(); ruler = Prose.Ruler(plain, heavy, built.Item3); book = Whole(pages, "Heroes"); Draw(Whole(book, "Ground"), page, new Rect(0, 0, 1, 1), Color.white).raycastTarget = true; var all = Box(book, Mid, 0, 0, 1920, 1080); all.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.width / 1920);
        var back = At(all, 40, 28, 118, 64); places["back"] = back; Flat(back, Ink).Round(8); Sign(At(back, 40, 13, 38, 38), "back", White); OnTap(Flat(At(back, 0, 0, 118, 64), Clear), () => Open("pause")); Word(At(all, 184, 28, 500, 64), "Heroes", 36, Ink, dark: false);
        var where = At(all, 1470, 28, 380, 64); places["positions"] = where; Flat(where, Color.white).Round(32); Flat(At(where, 0, 0, 380, 64), Hair).Round(32).Line(1.5f); Sign(At(where, 30, 15, 34, 34), "melee", Fire); Word(At(where, 82, 0, 270, 64), "Team positions", 29, Ink, dark: false); OnTap(Flat(At(where, 0, 0, 380, 64), Clear), () => Open("team"));
        // The clear pane that catches the finger lies over the cards, but below nothing that can be touched.
        hint = null; var words = new List<Hint.Word>();
        // The large card.
        const float W = 500, H = 866; var card = At(all, 70, 146, W, H); Flat(At(card, 0, 6, W, H), new Color(.1f, .1f, .18f, .4f)).Round(16).Soft(40); var deep = new Color(.045f, .015f, .025f); Flat(At(card, 0, 0, W, H), new Color(.40f, .16f, .15f)).Round(16).Foot(deep);
        Late(At(card, 0, 0, W, H), k, "portrait", new Rect(0, 0, 1, 1), () => OldFace(0, W / H)).Round(16); Flat(At(card, 0, H - 330, W, 330), A(deep, 0)).Foot(A(deep, .93f)).Ramp(0, .8f).Round(16).free = true; Edge(card, 20, Fire); Flat(At(card, -12, -12, W + 24, H + 24), A(Lead, .55f)).Round(26).Line(1.5f); Flat(At(card, 0, 0, W, H), A(Color.white, .9f)).Round(16).Line(4);
        bool lin = k.job == Job.Warrior; Word(At(card, 48, H - 142, 300, 84), k.hero, (int)Mathf.Min(82, 82 * 420 / Measure(k.hero, 82)), White, thick: true); Word(At(card, 52, H - 60, 420, 32), lin ? "Fire warrior" : k.about, 25, Gold);
        for (int i = 0; i < 2; i++) { Flat(At(card, 38, 24 + i * 62, 52, 52), i == 0 ? Ink : Fire).Round(8); Sign(At(card, 45, 31 + i * 62, 38, 38), i == 0 ? Names[(int)k.job] : "burn", White); }
        // Numbers.
        (string sign, string name, float v, string text)[] list = { ("health", "Health", k.health / 200, k.health.ToString("0")), ("power", "Attack", k.might / 1.3f, "7 - 20"), ("guard", "Evade", k.evade / .6f, (k.evade * 100).ToString("0") + "%"), ("pace", "Speed", k.pace / 7, k.pace.ToString("0.0")) };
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
            float full = w * Long, cut = great ? 24 : 0, seen = Mathf.Min(CardsH, full - cut); Late(At(r, 0, 0, w, seen), k, "skill" + Array.IndexOf(k.skills, s), new Rect(0, 1 - (cut + seen) / full, 1, seen / full), () => OldSkill(s, w / seen)).Round(round);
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
            const float x = 1382, w = 468, h = (CardsH - 2 * 18) / 3, round = 14, wide = 152, left = 168, inner = w - left - 14; var from = new Vector2(x, y); var r = At(all, x, y, w, h); bool own = s == k.Own;
            Flat(At(r, 0, 5, w, h), new Color(.1f, .1f, .18f, .38f)).Round(round).Soft(26); Flat(At(r, 0, 0, w, h), Deep).Round(round);
            if (own) { Flat(At(r, 32, (h - 96) / 2, 96, 96), new Color(.94f, .478f, .11f)).Round(16); Sign(At(r, 48, (h - 64) / 2, 64, 64), s.icon, Color.white); }
            else
            {
                // The heart of the drawing, large enough to be read in the small field.
                const float part = .94f; float high = part * h / wide / Long; Late(At(r, 0, 0, wide, h), k, "skill" + Array.IndexOf(k.skills, s), new Rect(.04f, 1 - .07f - high, part, high), () => OldSkill(s, wide / h)).Round(round); Flat(At(r, 104, 0, wide - 103, h), A(Deep, 0)).Far(Deep);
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
            Fill_(new Color(0, 0, .03f, .75f), 6).Soft(34); Fill_(new Color(.085f, .08f, .13f)); var line = Fill_(White).Line(2.5f); var disc = Flat(At(p, side, 20, 48, 48), White).Round(24); var sign = Sign(At(p, side + 8, 28, 32, 32), "", new Color(.085f, .08f, .13f)); var name = Word(At(p, side + 62, 20, w - side * 2 - 62, 48), "", 29, White, thick: true, dark: false);
            var thin = At(p, side, 82, w - 2 * side, 10); var usual = thin.gameObject.AddComponent<Prose>(); var fat = At(p, side, 82, w - 2 * side, 10); var thick = fat.gameObject.AddComponent<Prose>(); usual.raycastTarget = thick.raycastTarget = false;
            hint.fill = id =>
            {
                var e = Glossary.Of(id); var t = Passage.Lay(e.text, kit, w - 2 * side, 23, ruler, flat: true); name.text = e.name; name.color = line.color = disc.color = e.color; sign.part = e.sign == "star" ? Star : Cell(e.sign); sign.SetVerticesDirty(); usual.Say(t, plain, false); thick.Say(t, heavy, true); return new Vector2(w, 82 + t.high + 22);
            };
            p.gameObject.SetActive(false);
        }
    }

    float Measure(string text, float size) { float w = 0; foreach (char c in text) w += ruler(c, true, size); return w; }

    // ---------------------------------------------------------------- only for checks

    /// <summary>Only for checks: the page shows this class from now on.</summary>
    public static void Turn(Job job) { one.shown = job; if (one.book && one.book.gameObject.activeSelf) Open("heroes"); }
    /// <summary>Only for checks: all texts of the page, and the pane with the words that can be held.</summary>
    public static IReadOnlyList<Fitted> Fits => one.fits; public static Hint Held => one.hint;
    /// <summary>Only for checks: how this text would fit on the narrow tall card (great: on the wide one) or on a lying one.</summary>
    public static Passage Try(string text, float width, float size) => Passage.Lay(text, Kit.Of(one.shown), width, size, one.ruler);
    /// <summary>Only for checks: a place on the page in points of the glass.</summary>
    public static Vector2 OnGlass(Vector2 board) { var r = one.hint.board.rect; return one.hint.board.TransformPoint(new Vector3(r.xMin + board.x, r.yMax - board.y)); }
}
