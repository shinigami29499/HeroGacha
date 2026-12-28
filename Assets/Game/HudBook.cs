using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>All heroes, and the page of one of them.
/// Gallery: every hero stands there once, on a card with the strip of the element; a star marks who is in the team. Few heroes: one row of large cards. Many: two rows that are pushed sideways, and a choice of the class.
/// Page (owner's drawing, 26 December 2026): the large card on the left, the numbers above, then two tall cards, the skill and the wider ultimate, and the three passives lying one below the other. Arrows, the small portraits above or a push on the large card lead to the next hero.
/// The texts come out of Kit.cs with their marks (Glossary, Passage). Words with a dotted line below explain themselves on press and hold (Hint). A short tap on a card opens the skill page (HudSkill.cs).</summary>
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
    static (string sign, string word, Color tone, Color strip) Element(Kit k) => k.hero == "Celestia" ? ("light", "Light", new Color(1, .90f, .66f), new Color(.96f, .76f, .34f)) : ("burn", "Fire", Gold, Fire);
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
    void Where_(RectTransform all) { var r = At(all, 1470, 28, 380, 64); places["positions"] = r; Flat(r, Color.white).Capsule(32); Flat(At(r, 0, 0, 380, 64), Hair).Capsule(32).Line(1.5f); Sign(At(r, 30, 15, 34, 34), "melee", Fire); Word(At(r, 82, 0, 270, 64), "Team positions", 29, Ink, dark: false); OnTap(Flat(At(r, 0, 0, 380, 64), Clear), () => Open("team")); }

    /// <summary>One row of tall cards with the whole drawing seen, a place for every member a team can have (the empty ones marked as such), and below the team as it stands (owner, 27 December 2026).</summary>
    void Row(RectTransform all, List<Job> list)
    {
        int n = Mathf.Max(Slots, list.Count); float gap = n > 5 ? 18 : 24, W = Mathf.Min(340, (1800 - gap * (n - 1)) / n), high = W * 7 / 5 + Label, x = 960 - (n * W + (n - 1) * gap) / 2, y = 108 + (806 - high) / 2;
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
        const float H = 128; var r = At(all, 60, 930, 1800, H); Flat(At(r, 0, 6, 1800, H), new Color(.1f, .1f, .18f, .3f)).Round(14).Soft(26); Flat(At(r, 0, 0, 1800, H), Color.white).Round(14); Flat(At(r, 0, 20, 7, H - 40), Fire);
        Word(At(r, 36, 0, 220, H), "Your team", 32, Ink, thick: true, dark: false); int i = 0;
        foreach (var j in Progress.Fielded()) { if (i >= Slots) break; var k = Kit.Of(j); var f = At(r, 260 + i++ * 112, 14, 100, 100); Draw(At(f, 0, 0, 100, 100), Portrait(k, 0, 1, .8f), Color.white).Round(12); Flat(At(f, 0, 93, 100, 7), Element(k).strip); }
        for (; i < Slots; i++) { var f = At(r, 260 + i * 112, 14, 100, 100); Flat(f, A(Hair, .28f)).Round(12); Flat(At(f, 0, 0, 100, 100), A(Lead, .45f)).Round(12).Line(2); Flat(At(f, 36, 36, 28, 28), A(Lead, .35f)).Cut(14); }
        Orange(r, 1800 - 28 - SmallW, (H - SmallH) / 2, false, "positions", "Team positions", () => Open("team"), "melee");
    }

    /// <summary>Two rows that can be pushed sideways.</summary>
    void Wall(RectTransform all, List<Job> list)
    {
        const float W = 236, H = 430, Step = 260, High = 454; float half = ((RectTransform)pages).rect.width / all.localScale.x / 2; int columns = (list.Count + 1) / 2;
        var view = At(all, 960 - half, 116, half * 2, 964); Flat(view, Clear).raycastTarget = true; var long_ = At(view, 0, 0, Mathf.Max(half * 2, half - 960 + 70 + columns * Step + 60), 964); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = long_; push.viewport = view; push.vertical = false; push.scrollSensitivity = 40;
        for (int i = 0; i < list.Count; i++) Tile(long_, list[i], half - 960 + 70 + i / 2 * Step, 22 + i % 2 * High, W, H);
    }

    /// <summary>The classes to choose from, only when there are many heroes.</summary>
    void Classes(RectTransform all) { for (int i = 0; i < 8; i++) { Job? j = i == 0 ? null : (Job)(i - 1); bool on = only == j; var r = At(all, 990 + i * 110, 28, 98, 64); places["class" + i] = r; Flat(r, on ? Fire : Color.white).Round(32); Flat(At(r, 0, 0, 98, 64), on ? Fire : Hair).Round(32).Line(1.5f); if (i == 0) Word(At(r, 0, 0, 98, 64), "All", 28, on ? Color.white : Ink, TextAnchor.MiddleCenter, true, false); else Sign(At(r, 30, 13, 38, 38), Names[i - 1], on ? Color.white : Ink); OnTap(Flat(At(r, 0, -6, 98, 76), Clear), () => { only = j; Open("heroes"); }); } }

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
    float Wide(string text, float size) { ruler ??= Prose.Ruler(plain, heavy, pages.GetComponent<Canvas>().scaleFactor); float w = 0; foreach (char c in text) w += ruler(c, false, size); return w; }

    // ---------------------------------------------------------------- the page of one hero

    public const float Smallest = 20;                 // no text of a skill is smaller than this, of 1080
    const float CardsY = 262, CardsH = 750, Strip = 96, Between = 18;          // where the cards begin and how far down they reach; the flat card of the class passive below the others; room between two cards
    static readonly Color Deep = new(.071f, .024f, .035f);
    Job shown = Job.Warrior; (Job, Vector2, float, bool, bool, int) built; Hint hint; Func<char, bool, float, float> ruler;
    (Job, Vector2, float, bool, bool, int) Glass() { var r = ((RectTransform)pages).rect; return (shown, r.size, pages.GetComponent<Canvas>().scaleFactor, Fights(Kit.Of(shown)), inStory, Progress.Level(shown)); }

    /// <summary>What a text has got and what it needs. ok: large enough to read, whole, and every mark known.</summary>
    public struct Fitted { public string name, wrong; public float size, high, room; public bool ok; }
    readonly List<Fitted> fits = new();

    void Book()
    {
        if (book && built == Glass()) return; Forget("hero", ref book); var k = Kit.Of(shown); var e = Element(k); built = Glass(); fits.Clear(); bool light = e.sign == "light"; Color plate = light ? new Color(.97f, .82f, .47f) : new Color(.94f, .478f, .11f), frame = light ? new Color(1, .87f, .55f) : new Color(1, .698f, .243f), onPlate = light ? Ink : Color.white; ruler = Prose.Ruler(plain, heavy, built.Item3);
        var all = Hall("Hero", out book); bookBack = Header(all, "back", "Heroes", () => Open("heroes")); Where_(all); if (HelpWay) HelpButton(all);
        // The clear pane that catches the finger lies over the cards, but below nothing that can be touched.
        hint = null; var words = new List<Hint.Word>(); var cards = new List<(Rect at, int skill)>();
        // The large card.
        const float W = 530, H = 742; var card = At(all, 70, 146, W, H); Flat(At(card, 0, 6, W, H), new Color(.1f, .1f, .18f, .4f)).Round(16).Soft(40); var deep = new Color(.045f, .015f, .025f); Flat(At(card, 0, 0, W, H), new Color(.40f, .16f, .15f)).Round(16).Foot(deep);
        Late("hero", Draw(At(card, 0, 0, W, H), null, new Rect(0, 0, 1, 1), Color.white).Round(16), k, "portrait", () => OldFace(0, W / H)); Edge(card, 20, e.strip); Flat(At(card, -12, -12, W + 24, H + 24), A(Lead, .55f)).Round(26).Line(1.5f); Flat(At(card, 0, 0, W, H), A(Color.white, .9f)).Round(16).Line(4);
        // The name stands on a white plate of its own below the card, which is 5:7 and shows the whole drawing.
        var name = At(all, 70, 146 + H + 10, W, 122); Flat(At(name, 0, 6, W, 122), new Color(.1f, .1f, .18f, .28f)).Round(16).Soft(30); Flat(At(name, 0, 0, W, 122), Color.white).Round(16); Flat(At(name, 16, 24, 7, 74), e.strip);
        Word(At(name, 40, 4, 300, 80), k.hero, (int)Mathf.Min(68, 68 * 300 / Measure(k.hero, 68)), Ink, thick: true, dark: false); Word(At(name, 42, 80, 420, 32), e.word + " " + k.Name.ToLowerInvariant(), 27, Lead, dark: false); if (Fights(k)) { Member(name, 330, 47, 28, Fire); Word(At(name, 368, 43, 160, 36), "In the team", 25, Ink, thick: true, dark: false); }
        for (int i = 0; i < 2; i++) { Flat(At(card, 38, 24 + i * 62, 52, 52), i == 0 ? Ink : e.strip).Cut(10); Sign(At(card, 45, 31 + i * 62, 38, 38), i == 0 ? Names[(int)k.job] : e.sign, i == 0 || e.sign == "burn" ? White : Ink); }
        var story = Stories.GetValueOrDefault(k.hero); storyTabs = story != null;
        int faces = Others(all, card, W, H, k);
        // The level, and the way to raise it, at the top of the card.
        if (Progress.Owns(shown)) { Press(card, W - 236, 20, 216, 144, "raise", "", Kind_.White, () => Open("raise")); Word(At(card, W - 236, 38, 216, 50), Said("level", Progress.Level(shown)), 34, Fire, TextAnchor.MiddleCenter, true, false); Word(At(card, W - 236, 92, 216, 50), Said("raise"), 36, Ink, TextAnchor.MiddleCenter, true, false); }
        float grown = Grown(Progress.Level(shown));
        if (story != null) { float x = Mathf.Max(850, 620 + faces * 98 + 18); StoryTabs(all, x, Mathf.Min(224, (1312 - x) / 2)); if (inStory) { StoryPanel(all, story); return; } }
        // Numbers: seven in one row (owner, 27 December 2026). The name above over the whole width, below it sign and value. Defense is the part of a hit that never arrives.
        string Part(float v) => (v * 100).ToString("0") + "%";
        (string sign, string name, float v, string text)[] list = { ("health", "Health", k.health * grown / 200, (k.health * grown).ToString("0")), ("power", "Attack", k.attack * grown / Stats.VeryHighAttack, Hits(k, grown)), ("knight", "Defense", (1 - k.soak) / .6f, Part(1 - k.soak)), ("vanish", "Evade", k.evade / .6f, Part(k.evade)), ("guard", "Block", k.block / .6f, Part(k.block)), ("assassin", "Attack speed", 1 / k.interval / 1.8f, (1 / k.interval).ToString("0.0") + "/sec"), ("step", "Movement speed", k.pace / 7, k.pace.ToString("0.0") + " m/sec") };
        const float statH = 72, fast = 191, few = (1230 - 6 * 12 - 2 * fast) / 5; float statX = 620;          // the two speeds have long names and get wider plates
        for (int i = 0; i < list.Length; i++)
        {
            float statW = i < 5 ? few : fast; var r = At(all, statX, 134, statW, statH); statX += statW + 12; Flat(r, A(Color.white, .75f)).Round(6); Word(At(r, 12, 5, statW - 16, 24), list[i].name, 20, Lead, dark: false); Sign(At(r, 11, 32, 26, 26), list[i].sign, Lead); Word(At(r, 44, 28, statW - 56, 34), list[i].text, 25, Ink, TextAnchor.MiddleRight, true, false);
            Flat(At(r, 12, 63, statW - 24, 4), new Color(.80f, .82f, .85f)).Round(2); var v = Flat(At(r, 12, 63, statW - 24, 4), Fire).Far(Gold); v.round = 2; v.Fill = Mathf.Clamp01(list[i].v);
        }
        // Cards.
        // Both skills in the same size, the two passives in two rows beside them, the passive of the class as a flat card below, as wide as all of them (owner, 27 December 2026).
        const float skillW = 375, passiveX = 620 + 2 * (skillW + 20), passiveW = 1850 - passiveX; float high = k.Own != null ? CardsH - Strip - Between : CardsH;
        Head(620, "Skills", 2 * skillW + 20); Head(passiveX, "Passives", passiveW); Tall(620, k.Active, false); Tall(620 + skillW + 20, k.Ultimate, true);
        // The two passives are of the same height; where the text of one does not fit, it takes the room the other leaves free.
        float both = high - Between, need = Need(k.First), one = Mathf.Clamp(both / 2, need, Mathf.Max(need, both - Need(k.Other))); Lying(CardsY, one, k.First); Lying(CardsY + one + Between, both - one, k.Other); if (k.Own != null) Flat_(k.Own);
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

        // The picture of a skill as a square, in the form of the tiles of the fight.
        void Square(RectTransform r, Skill s, Color edge, float thick) { float w = r.sizeDelta.x; Late("hero", Draw(At(r, 0, 0, w, w), null, new Rect(0, 0, 1, 1), Color.white).Round(10), k, "skill" + Array.IndexOf(k.skills, s), () => OldSkill(s, 1)); Flat(At(r, 0, 0, w, w), A(edge, .9f)).Round(10).Line(thick); More(r, w > 150 ? 38 : 30); }

        void Tall(float x, Skill s, bool great)
        {
            cards.Add((new Rect(x, CardsY, skillW, high), great ? 1 : 0)); var from = new Vector2(x, CardsY); const float w = skillW, round = 14, left = 24, foot = 22, side = 184, aside = left + side + 16, narrow = w - aside - 22; var r = At(all, x, CardsY, w, high); float inner = w - left - 18; var line = great ? frame : s.auto ? Sky : light ? plate : Fire;
            Flat(At(r, 0, 6, w, high), great ? light ? new Color(.74f, .58f, .26f, .55f) : new Color(.80f, .34f, .10f, .62f) : new Color(.1f, .1f, .18f, .38f)).Round(round).Soft(great ? 38 : 26); Flat(At(r, 0, 0, w, high), Deep).Round(round);
            // Above the picture as a square like the tile of the fight, beside it name and cost, below the text over the whole width.
            Square(At(r, left, left, side, side), s, White, 3); var (rows, big) = Rows(s.name, 34, narrow); float y = left - 4; foreach (string part in rows) { Word(At(r, aside, y, narrow, big * 1.12f), part, (int)big, great ? new Color(1, .784f, .31f) : White, thick: true, dark: false); y += big * 1.12f; }
            Word(At(r, aside, y + 5, narrow, 24), great ? "ULTIMATE" : s.auto ? "AUTO SKILL" : "SKILL", 20, great ? light ? plate : Glossary.Burn : Glossary.Event, thick: true, dark: false); Cost(r, from, aside, left + side - 50, great ? "100" : k.rest.ToString("0.#"), great ? "[mana:mana]" : "[wait:sec]", great);
            float top = left + side + 18, room = high - foot - top; var p = Best(s.text, inner, room, 24); Note(s.name, p, room); Write(r, from, left, top, p); Flat(At(r, 0, 0, w, high), s.auto || great ? line : A(line, .8f)).Round(round).Line(great ? 4 : 3);
        }
        float Title(string text, float size, float width) => Mathf.Floor(Mathf.Min(size, size * width / Mathf.Max(1, Measure(text, size))));
        // A name in one row or more, broken between words, as large as the longest word allows.
        (List<string> rows, float size) Rows(string text, float size, float width)
        {
            var parts = text.Split(' '); foreach (string one in parts) size = Mathf.Min(size, Title(one, size, width)); var rows = new List<string>();
            foreach (string one in parts) if (rows.Count > 0 && Measure(rows[^1] + " " + one, size) <= width) rows[^1] += " " + one; else rows.Add(one); return (rows, size);
        }

        // What it costs, beside the picture.
        void Cost(RectTransform r, Vector2 from, float x, float y, string number, string unit, bool great)
        {
            float n = Measure(number, 32); var p = Passage.Lay(unit, k, 200, Smallest, ruler, great ? onPlate : null); var c = At(r, x, y, 12 + n + 7 + p.wide + 12, 50); Flat(c, great ? A(plate, .95f) : new Color(.13f, .12f, .19f)).Round(10);
            Word(At(c, 12, 0, n, 50), number, 32, great ? onPlate : Color.white, thick: true, dark: false); Write(c, from + new Vector2(x, y), 12 + n + 7, 14, p);
        }

        // Where the text of a passive begins on its card (below the name, and the word for its kind), and how high the card has to be for the text at the smallest size.
        float From(Skill s, out float big) { big = Title(s.name, 30, passiveW - 166); return 18 + big + 10 + (s.tag == "Passive" ? 0 : 27); }
        float Need(Skill s) => From(s, out _) + 14 + Passage.Lay(s.text, k, passiveW - 166, Smallest, ruler).high;

        void Lying(float y, float tall, Skill s)
        {
            const float x = passiveX, w = passiveW, round = 14, wide = 120, left = 154, inner = w - left - 12; cards.Add((new Rect(x, y, w, tall), s == k.First ? 2 : 3)); var from = new Vector2(x, y); var r = At(all, x, y, w, tall);
            Flat(At(r, 0, 5, w, tall), new Color(.1f, .1f, .18f, .38f)).Round(round).Soft(26); Flat(At(r, 0, 0, w, tall), Deep).Round(round); Square(At(r, 18, 20, wide, wide), s, White, 2);
            string tag = s.tag == "Passive" ? "" : s.tag.ToUpperInvariant(); float top = From(s, out float big); Word(At(r, left, 18, inner, big), s.name, (int)big, White, thick: true, dark: false);
            if (tag != "") Word(At(r, left, top - 30, inner, 24), tag, 20, Dim, thick: true, dark: false);
            float room = tall - 14 - top; var p = Best(s.text, inner, room, 23); Note(s.name, p, room); Write(r, from, left, top, p); Flat(At(r, 0, 0, w, tall), A(White, .5f)).Round(round).Line(2);
        }

        // The passive of the class: sign, name, a thin line, the text in the middle of the height.
        void Flat_(Skill s)
        {
            const float x = 620, w = 1230, round = 14, left = 330, inner = w - left - 20; float y = CardsY + CardsH - Strip; cards.Add((new Rect(x, y, w, Strip), 4)); var from = new Vector2(x, y); var r = At(all, x, y, w, Strip); Flat(At(r, 0, 5, w, Strip), new Color(.1f, .1f, .18f, .38f)).Round(round).Soft(26); Flat(At(r, 0, 0, w, Strip), Deep).Round(round);
            Flat(At(r, 16, 16, 64, 64), plate).Round(10); Sign(At(r, 28, 28, 40, 40), s.icon, onPlate); float big = Title(s.name, 29, left - 114); Word(At(r, 98, 16, left - 114, 34), s.name, (int)big, White, thick: true, dark: false); Word(At(r, 98, 52, left - 114, 26), s.tag.ToUpperInvariant(), 20, new Color(.957f, .76f, .353f), thick: true, dark: false); Flat(At(r, left - 18, 18, 1.5f, Strip - 36), A(White, .35f));
            const float room = Strip - 16; var p = Best(s.text, inner, room, 23); Note(s.name, p, room); Write(r, from, left, (Strip - p.high) / 2, p); Flat(At(r, 0, 0, w, Strip), plate).Round(round).Line(3);
        }

        // The panel with the explanation. One for all words; only its letters change.
        void Panel_(Kit kit, List<Hint.Word> held)
        {
            var r = At(all, 610, CardsY - 10, 1250, CardsH + 20); hint = r.gameObject.AddComponent<Hint>(); hint.board = all; hint.words.AddRange(held); hint.tap = p => { foreach (var c in cards) if (c.at.Contains(p)) { ShowSkill(c.skill); return; } }; hint.lights = new Graphic[2]; for (int i = 0; i < 2; i++) { hint.lights[i] = Flat(At(all, 0, 0, 10, 10), A(White, .16f)).Round(7); hint.lights[i].enabled = false; }
            var n = NewPane(all); hint.panel = n.at; hint.fade = n.fade; hint.fill = id => { var g = Glossary.Of(id); return n.Say(g.name, g.sign == "star" ? Star : Cell(g.sign), g.color, Passage.Lay(g.text, kit, Pane.Wide - 2 * Pane.Side, 23, ruler, flat: true)); };
        }
    }

    /// <summary>The way to the other heroes: the small portraits above, and a push on the large card. No arrows on the card (owner, 27 December 2026).
    /// Returns how many portraits stand there; fewer where the page has tabs beside them.</summary>
    int Others(RectTransform all, RectTransform card, float W, float H, Kit k)
    {
        var push = Flat(At(card, 0, 0, W, H), Clear); push.raycastTarget = true; push.gameObject.AddComponent<Swipe>().act = Next; var list = Everybody(); if (list.Count < 2) return 0; int here = Mathf.Max(0, list.FindIndex(j => Kit.Of(j).hero == k.hero));
        int Seen = storyTabs ? 3 : 6; int from = Mathf.Clamp(here - 2, 0, Mathf.Max(0, list.Count - Seen));
        for (int i = from; i < Mathf.Min(list.Count, from + Seen); i++) { var job = list[i]; bool on = i == here; var o = Kit.Of(job); var r = At(all, 620 + (i - from) * 98, 18, 86, 86); places["to" + job] = r; Draw(At(r, 0, 0, 86, 86), Portrait(o, 0, 1, .8f), on ? Color.white : new Color(.72f, .72f, .76f)).Round(12); Flat(At(r, 0, 0, 86, 86), on ? Fire : Hair).Round(12).Line(on ? 5 : 2); OnTap(Flat(At(r, -6, -14, 98, 110), Clear), () => { if (job != shown) Turn(job); }); }
        return Mathf.Min(Seen, list.Count);
    }

    float Measure(string text, float size) { float w = 0; foreach (char c in text) w += ruler(c, true, size); return w; }
    void Next(int way) { var list = Everybody(); if (list.Count < 2) return; int i = list.FindIndex(j => Kit.Of(j).hero == Kit.Of(shown).hero); Turn(list[((i + way) % list.Count + list.Count) % list.Count]); }

    /// <summary>Opens the page of the hero of this class.</summary>
    public static void Turn(Job job) { one.shown = job; Open("hero"); }

    // ---------------------------------------------------------------- only for checks

    /// <summary>Only for checks: who stands in the gallery, and whose page is open or was last.</summary>
    public static List<Job> Heroes => Everybody(); public static Job Shown => one.shown;
    /// <summary>Only for checks: as if the large card were pushed to the side.</summary>
    public static void Push(int way) => one.Next(way);
    /// <summary>Only for checks: all texts of the page, and the pane with the words that can be held.</summary>
    public static IReadOnlyList<Fitted> Fits => one.fits; public static Hint Held => one.hint;
    /// <summary>Only for checks: how this text would be broken into lines.</summary>
    public static Passage Try(string text, float width, float size) => Passage.Lay(text, Kit.Of(one.shown), width, size, one.ruler);
    /// <summary>Only for checks: a place on the page in points of the glass.</summary>
    public static Vector2 OnGlass(Vector2 board) { if (!one || !one.hint || !one.hint.board) return default; var r = one.hint.board.rect; return one.hint.board.TransformPoint(new Vector3(r.xMin + board.x, r.yMax - board.y)); }
}
