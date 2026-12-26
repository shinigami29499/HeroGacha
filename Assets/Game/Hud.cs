using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>Everything on the screen. In the fight: no frames, only cards full of picture with a coloured edge, thin bars, squared numbers and white signs over a dark fade. Pages: light paper, thin lines, dark letters, orange for the main button, the blurred fight behind.
/// Five blocks belong to the five heroes (picture = lead this hero, health, mana, the skill and the ultimate to touch). Built in code; sizes are for a picture 1080 high.</summary>
public class Hud : MonoBehaviour
{
    public Texture icons, page; public Material plates; public Font heavy, plain; static Hud one;

    // The order of Tools/ui.py.
    static readonly string[] Names = "warrior knight assassin mage ranger healer supporter melee range support pause play again heroes back auto speed skull stick fist dome step dragon hammer taunt wall fangs vanish hunt ball burn rain arrow leap eye storm light heart aura rebirth spark song inner bless health power guard pace reach lock".Split(' ');
    static readonly Color White = new(.97f, .98f, 1), Dim = new(.72f, .76f, .82f), Night = new(.03f, .035f, .055f), Clear = new(1, 1, 1, 0), Fire = new(1, .50f, .13f), Gold = new(1, .78f, .36f), Sky = new(.50f, .87f, 1), Ember = new(1, .60f, .06f), Venom = Texts.Venom,
        Paper = new(.935f, .94f, .95f), Ink = new(.11f, .12f, .15f), Lead = new(.42f, .45f, .50f), Hair = new(.62f, .65f, .70f);
    static Color A(Color c, float a) => new(c.r, c.g, c.b, a);

    static Rect Cell(string name) { int i = name == "" ? 63 : Array.IndexOf(Names, name); if (i < 0) i = 63; var r = new Rect(i % 8 / 8f, 1 - (i / 8 + 1) / 8f, 1 / 8f, 1 / 8f); return i == 63 ? new Rect(r.center, Vector2.zero) : r; }
    // ---------------------------------------------------------------- pictures of the heroes

    /// <summary>A picture or a part of one. old: a render that stands in because the drawing is missing.</summary>
    struct Pic { public Texture from; public Rect part; public bool old; public float shape; }
    readonly Dictionary<string, Texture> drawn = new(); OldPictures older;
    /// <summary>The renders from before the drawings. Loaded only when one is needed.</summary>
    OldPictures Older => older ? older : older = Resources.Load<OldPictures>("OldPictures");
    static string File(Kit k, string name) => "Cards/" + k.art + "/" + name;
    /// <summary>The sheet with everything the fight shows of this hero, or null.</summary>
    Texture Fight(Kit k) { if (k.art == null) return null; string f = File(k, "fight"); if (!drawn.TryGetValue(f, out var t)) drawn[f] = t = Resources.Load<Texture>(f); return t; }
    /// <summary>A field of that sheet as Tools/cards.py lays it out: 1024 x 1024 points, y from the top.</summary>
    static Pic Field(Texture sheet, float x, float y, float w, float h) => new() { from = sheet, part = new Rect(x / 1024, 1 - (y + h) / 1024, w / 1024, h / 1024), shape = w / h };
    static Pic Fit(Pic p, float shape, float at = .55f) { p.part = Cut(p.part, shape, p.shape, at); return p; }
    /// <summary>Whose portrait: her own, else Lin's.</summary>
    Kit Whose(Kit k) => Fight(k) ? k : Kit.Of(Job.Warrior);
    Pic Portrait(Kit k, int place, float shape, float at = .55f) { k = Whose(k); return Fight(k) is { } t ? Fit(Field(t, 2 + place % k.faces * 204, 2, 200, 299), shape, at) : OldFace(place, shape); }
    /// <summary>Her eyes, for the band that names the ultimate.</summary>
    Pic Eyes(Kit k, int place, float shape) { k = Whose(k); int i = place % k.faces; return Fight(k) is { } t ? Fit(Field(t, 2 + i % 2 * 508, 306 + i / 2 * 190, 504, 186), shape) : OldFace(place, shape, .58f); }
    /// <summary>The picture of a skill in the fight: the ultimate, or the skill beside it.</summary>
    Pic Small(Kit k, Skill s, float shape) => Fight(k) is { } t ? Fit(s == k.Ultimate ? Field(t, 700, 686, 125, 186) : Field(t, 510, 686, 186, 186), shape) : OldSkill(s, shape);
    Pic OldFace(int place, float shape, float at = .55f) => new() { from = Older ? Older.faces : null, part = Cut(Face(place), shape, .8f, at), old = true };
    Pic OldSkill(Skill s, float shape) => new() { from = Older ? Older.skills : null, part = Cut(Art(s.art), shape, 1), old = true };

    /// <summary>A large picture of the hero page. In memory only while the page is open.</summary>
    class Large { public Slab on; public string file; public Func<Pic> old; public Texture held; }
    readonly List<Large> larges = new();
    Slab Late(RectTransform r, Kit k, string name, Func<Pic> old) { var s = Draw(r, null, new Rect(0, 0, 1, 1), Color.white); larges.Add(new Large { on = s, file = k.art == null ? null : File(k, name), old = old }); return s; }
    void Hold(bool open)
    {
        foreach (var l in larges)
        {
            if (open == (l.on.picture != null)) continue;
            if (open) { l.held = l.file == null ? null : Resources.Load<Texture>(l.file); var p = l.held ? new Pic { from = l.held, part = new Rect(0, 0, 1, 1) } : l.old(); l.on.picture = p.from; l.on.part = p.part; }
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

    static Rect Face(int i) => new(i % 4 / 4f, i % 8 < 4 ? .5f : 0, .25f, .5f);
    static Rect Art(int i) { const float e = .004f; return new Rect(i % 2 / 2f + e, (i < 2 ? .5f : 0) + e, .5f - 2 * e, .5f - 2 * e); }
    /// <summary>A part of a picture in another shape. shape: width by height; own: that of the picture; at: how far up the part lies.</summary>
    static Rect Cut(Rect r, float shape, float own = .8f, float at = .55f) { if (shape < own) { float w = r.width * shape / own; return new Rect(r.x + (r.width - w) / 2, r.y, w, r.height); } float h = r.height * own / shape; return new Rect(r.x, r.y + (r.height - h) * at, r.width, h); }

    // ---------------------------------------------------------------- building blocks

    static readonly Vector2 Mid = new(.5f, .5f), Corner = new(0, 1);
    static RectTransform Box(Transform on, Vector2 anchor, float x, float y, float w, float h, Vector2? pivot = null)
    {
        var r = (RectTransform)new GameObject("Box", typeof(RectTransform)).transform; r.SetParent(on, false); r.anchorMin = r.anchorMax = anchor; r.pivot = pivot ?? Mid; r.sizeDelta = new Vector2(w, h); r.anchoredPosition = new Vector2(x, y); return r;
    }
    /// <summary>A box measured from the upper left corner of what it stands on.</summary>
    static RectTransform At(Transform on, float x, float y, float w, float h) => Box(on, Corner, x, -y, w, h, Corner);
    static RectTransform Whole(Transform on, string name) { var r = (RectTransform)new GameObject(name, typeof(RectTransform)).transform; r.SetParent(on, false); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; return r; }

    static Slab Draw(RectTransform r, Texture from, Rect part, Color c) { var s = r.gameObject.AddComponent<Slab>(); s.picture = from; s.part = part; s.color = c; s.raycastTarget = false; return s; }
    static Slab Draw(RectTransform r, Pic p, Color c) => Draw(r, p.from, p.part, c);
    Slab Flat(RectTransform r, Color c) => Draw(r, icons, Cell(""), c);
    Slab Sign(RectTransform r, string name, Color c) => Draw(r, icons, Cell(name), c);
    Figure Number(RectTransform r, string text, Color c, float side = 0) { var f = r.gameObject.AddComponent<Figure>(); f.picture = icons; f.side = side; f.color = c; f.raycastTarget = false; f.Text = text; return f; }
    /// <summary>Letters. dark: they stand over the fight and get a soft shadow.</summary>
    Text Word(RectTransform r, string text, int size, Color c, TextAnchor side = TextAnchor.MiddleLeft, bool thick = false, bool dark = true, bool wrap = false)
    {
        var t = r.gameObject.AddComponent<Text>(); t.font = thick ? heavy : plain; t.fontSize = size; t.color = c; t.alignment = side; t.text = text; t.raycastTarget = false; t.horizontalOverflow = wrap ? HorizontalWrapMode.Wrap : HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow; t.lineSpacing = 1.08f;
        if (dark) { var o = r.gameObject.AddComponent<Shadow>(); o.effectColor = new Color(0, 0, .03f, .75f); o.effectDistance = new Vector2(1.5f, -1.5f); } return t;
    }
    static void OnTap(Graphic g, Action act) { g.raycastTarget = true; g.gameObject.AddComponent<Tap>().act = act; }
    Canvas Sheet(string name, int order)
    {
        var go = new GameObject(name); go.transform.SetParent(transform, false); var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order; c.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.TexCoord2;
        var s = go.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; return c;
    }
    /// <summary>The part of the glass without camera hole and round corners.</summary>
    static RectTransform Safe(Canvas c) { var r = Whole(c.transform, "Safe"); var a = Screen.safeArea; r.anchorMin = new Vector2(a.xMin / Screen.width, a.yMin / Screen.height); r.anchorMax = new Vector2(a.xMax / Screen.width, a.yMax / Screen.height); return r; }

    readonly Dictionary<string, RectTransform> places = new();
    /// <summary>Only for checks: where a button is on the glass.</summary>
    public static Vector2 Where(string name) => one.places.TryGetValue(name, out var r) ? (Vector2)r.TransformPoint(r.rect.center) : new Vector2(-1, -1);

    /// <summary>The coloured edge of a card with its little marks.</summary>
    void Edge(RectTransform card, float wide, Color c)
    {
        float h = card.sizeDelta.y; Flat(At(card, 0, 0, wide, h), c).Round(Mathf.Min(8, wide * .8f)).Foot(new Color(c.r * .72f, c.g * .35f, c.b * .5f)); float d = wide * .34f; for (int i = 0; i < 3; i++) Flat(At(card, (wide - d) / 2, h * .10f + i * d * 2.4f, d, d), A(White, .85f)).Round(d / 2); for (int i = 0; i < 5; i++) Flat(At(card, (wide - d) / 2, h * .70f + i * d * 2, d, d * .7f), A(White, .35f));
    }
    /// <summary>The thin divider of the pages: a line, thicker in the middle, three points below.</summary>
    void Divider(Transform on, float y, float w) { Flat(Box(on, new Vector2(.5f, 1), 0, -y, w, 2), Hair); Flat(Box(on, new Vector2(.5f, 1), 0, -y, 54, 5), Lead); for (int i = -1; i < 2; i++) Flat(Box(on, new Vector2(.5f, 1), i * 11, -y - 11, 4, 4), Hair).Round(2); }

    // ---------------------------------------------------------------- the fight

    /// <summary>One skill in a block: its picture, grey and dark as long as it waits.</summary>
    class Slot { public Slab art, dark, line, glow, tag; public Figure wait; public bool ready = true; }
    class Block { public Hero who; public RectTransform at; public Slab face, life, late, mana, line, glow, veil; public Toll toll; public Figure health, magic; public Text most, fallen; public Slot skill, great; public bool leads = true; public float heat; public int hp = -1, mp = -1; }
    class Bar { public RectTransform at; public Slab life, late, mana, trough, stun, sign, disc; public Figure number; public Fighter who; public Toll toll; public CanvasGroup fade, held; public int seen; }
    /// <summary>The end of a health bar that burn and poison will still take, each in its own colour: burn at the very end, poison before it. What stays in the colour of the bar is the health that will be left. It grows softly and shrinks with the damage.</summary>
    class Toll
    {
        public Slab fire, venom, cut, slit; public float thin; float burn, poison;          // cut and slit: the dark lines in front of burn and poison; thin: their share of the width
        public void Clear() { burn = poison = 0; fire.Span(0, 0); venom.Span(0, 0); cut.Span(0, 0); slit.Span(0, 0); }
        public void Show(Fighter f, float life, float dt)
        {
            burn = Grow(burn, Mathf.Min(life, f.BurnLeft / f.maxHealth), dt); poison = Grow(poison, Mathf.Min(life, f.PoisonLeft / f.maxHealth), dt);
            float both = burn + poison, k = both > life ? life / both : 1, mid = life - burn * k, low = life - both * k; fire.Span(mid, life); venom.Span(low, mid);      // together never more than the health that is left
            Line(cut, mid, burn * k); Line(slit, low, poison * k);
        }
        /// <summary>It grows with its part, so it never pops up, and there is none where nothing lies before it.</summary>
        void Line(Slab s, float at, float part) => s.Span(at, at + Mathf.Min(thin, Mathf.Min(part * .4f, at)));
        static float Grow(float was, float to, float dt) => to < was ? to : Mathf.MoveTowards(was, to, dt * 1.2f);
    }
    /// <summary>Both segments, laid over a health bar of the same size.</summary>
    Toll Segments(Transform on, float x, float y, float w, float h) { var t = new Toll { venom = Flat(At(on, x, y, w, h), Venom), fire = Flat(At(on, x, y, w, h), Ember), slit = Flat(At(on, x, y, w, h), A(Night, .9f)), cut = Flat(At(on, x, y, w, h), A(Night, .9f)), thin = 1.8f / w }; t.Clear(); return t; }
    /// <summary>The star out of the sign of the supporter: the sign for a stun.</summary>
    static Rect Star { get { var r = Cell("supporter"); return new Rect(r.x + r.width * .234f, r.y + r.height * .406f, r.width * .531f, r.height * .516f); } }

    RectTransform row; readonly List<Block> blocks = new(); readonly List<Bar> bars = new(); readonly Dictionary<Text, int> numbers = new();
    readonly Slab[] nodes = new Slab[5]; Slab giant, autoSign, autoGlow, callFace, menuBack, endBack; Figure round, pace, bigRound, endRound, menuRound, menuBest; Text left, best, small, callName, callWho, endBest;
    RectTransform fight, over, texts, menu, book, team, end, call, big; CanvasGroup bigFade; Transform pages; RenderTexture blur; CanvasGroup callFade; Transform callHips; const float CallLow = 262, CallSize = .72f; float callTime, ended; Hero called;

    void Awake()
    {
        one = this; Slab.Look = plates; Hero.Auto = PlayerPrefs.GetInt("auto", 0) == 1; Fx.Speed = PlayerPrefs.GetInt("speed", 1);
        if (!EventSystem.current) new GameObject("Touch", typeof(EventSystem), typeof(InputSystemUIInputModule));
        over = (RectTransform)Sheet("Bars", 0).transform; texts = (RectTransform)Sheet("Texts", 1).transform; Print.Begin(texts, icons, heavy); var main = Sheet("Fight", 2); main.gameObject.AddComponent<GraphicRaycaster>();
        // The fades reach to the edge of the glass.
        var low = Whole(main.transform, "Low"); low.anchorMax = new Vector2(1, 0); low.sizeDelta = new Vector2(0, 330); low.pivot = new Vector2(.5f, 0); low.anchoredPosition = Vector2.zero; Flat(low, A(Night, 0)).Foot(A(Night, .97f)).free = true; var high = Whole(main.transform, "High"); high.anchorMin = new Vector2(0, 1); high.sizeDelta = new Vector2(0, 170); high.pivot = new Vector2(.5f, 1); high.anchoredPosition = Vector2.zero; Flat(high, A(Night, .62f)).Foot(A(Night, 0));
        fight = Safe(main); var top = Sheet("Pages", 3); top.gameObject.AddComponent<GraphicRaycaster>(); pages = top.transform; Touches.On(Sheet("Touches", 9)); Stick(); Top();
    }
    void OnDestroy() { if (blur) blur.Release(); }

    void Stick()
    {
        var r = Whole(fight, "Stick"); r.anchorMax = new Vector2(.42f, .80f); var pad = r.gameObject.AddComponent<Pad>(); Flat(r, Clear).raycastTarget = true;
        pad.ring = Box(r, Mid, 0, 0, 270, 270); Flat(pad.ring, A(Night, .34f)).Round(135); Flat(Box(pad.ring, Mid, 0, 0, 270, 270), A(White, .75f)).Round(135).Line(2.5f); Flat(Box(pad.ring, Mid, 0, 0, 236, 236), A(White, .25f)).Round(118).Line(1.5f);
        foreach (var (x, y) in new[] { (0, 1), (1, 0), (0, -1), (-1, 0) }) Flat(Box(pad.ring, Mid, x * 126, y * 126, x == 0 ? 26 : 5, x == 0 ? 5 : 26), White);
        pad.knob = Box(pad.ring, Mid, 0, 0, 112, 112); Flat(pad.knob, A(White, .92f)).Round(56); Flat(Box(pad.knob, Mid, 0, 0, 92, 92), Fire).Round(46).Line(4); Flat(Box(pad.knob, Mid, 0, 0, 18, 18), Fire).Round(9); pad.ring.gameObject.SetActive(false);
    }

    void Top()
    {
        // Round, and the way to the next giant: five points on a line.
        Word(At(fight, 34, 22, 90, 22), "ROUND", 19, Dim, thick: true); round = Number(At(fight, 34, 48, 120, 50), "1", White);
        var way = At(fight, 150, 58, 300, 30); Flat(At(way, 14, 13.5f, 204, 3), A(White, .28f)); for (int i = 0; i < 5; i++) { float d = i == 4 ? 34 : 18; nodes[i] = Flat(Box(way, Corner, 14 + i * 51, -15, d, d), White).Round(d / 2); } giant = Sign(Box(way, Corner, 218, -15, 25, 25), "skull", Night);
        left = Word(At(fight, 164, 20, 200, 26), "", 21, White); best = Word(At(fight, 316, 20, 160, 26), "", 21, Dim);
        RectTransform Button(float x, string name, Action act) { var r = Box(fight, Vector2.one, x, -12, 92, 92, Vector2.one); places[name] = r; OnTap(Flat(r, Clear), act); return r; }
        var m = Button(-22, "pause", () => Open("pause")); Sign(Box(m, Mid, 0, 0, 58, 58), "pause", White); Flat(Box(fight, Vector2.one, -126, -58, 2, 34), A(White, .35f));
        var a = Button(-140, "auto", () => SetAuto(!Hero.Auto)); autoGlow = Flat(Box(a, Mid, 0, 0, 52, 52), A(Sky, .75f)).Round(26).Soft(20); autoSign = Sign(Box(a, Mid, 0, 0, 66, 66), "auto", White);
        var s = Button(-240, "speed", () => { Fx.Speed = Fx.Speed > 1 ? 1 : 2; PlayerPrefs.SetInt("speed", (int)Fx.Speed); }); pace = Number(Box(s, Mid, 0, 0, 64, 32), "x1", White, .5f);
        // The new round, large in the middle for a moment.
        big = Box(fight, Mid, 0, 352, 900, 190); bigFade = big.gameObject.AddComponent<CanvasGroup>(); Flat(At(big, 0, 20, 450, 150), A(Night, 0)).Far(A(Night, .72f)).free = true; Flat(At(big, 450, 20, 450, 150), A(Night, .72f)).Far(A(Night, 0));
        Word(At(big, 0, 26, 900, 30), "ROUND", 25, Dim, TextAnchor.MiddleCenter, true); bigRound = Number(At(big, 0, 58, 900, 72), "1", White, .5f); Flat(At(big, 250, 92, 110, 2), A(White, .6f)); Flat(At(big, 540, 92, 110, 2), A(White, .6f)); small = Word(At(big, 0, 136, 900, 30), "", 24, Gold, TextAnchor.MiddleCenter);
        // Who calls the ultimate: her eyes on a dark strip that shoots in from the left.
        call = Box(fight, Vector2.zero, 0, CallLow, 860, 150, Vector2.zero); call.localScale = Vector3.one * CallSize; callFade = call.gameObject.AddComponent<CanvasGroup>(); Flat(At(call, 0, 0, 860, 150), A(Night, .94f)).Far(A(Night, 0)); callFace = Draw(At(call, 0, 3, 390, 144), null, Face(0), Color.white).Far(Clear).Ramp(.60f, 1);
        Flat(At(call, 0, 0, 860, 3), Fire).Far(A(Fire, 0)); Flat(At(call, 0, 147, 860, 3), Fire).Far(A(Fire, 0)); callName = Word(At(call, 404, 34, 420, 54), "", 48, White, thick: true); callWho = Word(At(call, 406, 90, 400, 30), "", 25, Gold); call.gameObject.SetActive(false);
    }

    /// <summary>Five blocks along the lower edge. Each holds all that belongs to one hero.</summary>
    void Blocks()
    {
        const float w = 352, high = 206, gap = 16, fw = 138, right = fw + 10, rest = w - right; int n = Hero.Team.Count; row = Box(fight, new Vector2(.5f, 0), 0, 20, n * w + (n - 1) * gap, high, new Vector2(.5f, 0));
        for (int i = 0; i < n; i++)
        {
            var h = Hero.Team[i]; var b = new Block { who = h }; blocks.Add(b); b.at = At(row, i * (w + gap), 0, w, high);
            var face = At(b.at, 0, 0, fw, high); places["face" + i] = face; b.glow = Flat(At(face, 0, 0, fw, high), A(Fire, .9f)).Round(10).Soft(24); var look = Portrait(h.Kit, i, fw / high); if (look.old) Flat(At(face, 0, 0, fw, high), new Color(.46f, .15f, .13f)).Round(10).Foot(new Color(.10f, .04f, .07f));
            b.face = Draw(At(face, 0, 0, fw, high), look, Color.white).Round(10); Flat(At(face, 0, 0, fw, 76), A(Night, .60f)).Round(10).Foot(A(Night, 0)).free = true; var fade = Flat(At(face, 0, high - 84, fw, 84), A(Night, 0)).Foot(A(Night, .95f)).Round(10); fade.free = true; Edge(face, 10, Fire);
            Number(At(face, 20, 12, 40, 32), (i + 1).ToString(), White); Flat(At(face, 20, 49, 19, 3), White); Word(At(face, 22, high - 42, 80, 32), "Lin", 27, White, thick: true); Flat(At(face, fw - 36, high - 38, 26, 26), A(Night, .9f)).Round(5); Sign(At(face, fw - 34, high - 36, 22, 22), Names[(int)h.job], White);
            b.line = Flat(At(face, 0, 0, fw, high), White).Round(10); b.line.line = 3; OnTap(Flat(At(face, 0, 0, fw, high), Clear), () => Hero.One = h.Alive ? h : Hero.One);
            b.health = Number(At(b.at, right, 2, 90, 23), "", White); b.most = Word(At(b.at, right + 54, 4, 70, 22), "/" + Mathf.RoundToInt(h.maxHealth), 18, Dim); b.magic = Number(At(b.at, w - 80, 7, 80, 17), "", Sky, 1);
            Flat(At(b.at, right, 30, rest, 13), A(Night, .85f)); b.late = Flat(At(b.at, right, 30, rest, 13), new Color(1, .42f, .36f)); b.life = Flat(At(b.at, right, 30, rest, 13), new Color(.45f, .95f, .42f)).Far(new Color(.22f, .86f, .66f)); b.toll = Segments(b.at, right, 30, rest, 13);
            Flat(At(b.at, right, 46, rest, 7), A(Night, .85f)); b.mana = Flat(At(b.at, right, 46, rest, 7), new Color(.30f, .66f, 1)).Far(new Color(.62f, .94f, 1)); for (int k = 1; k < 10; k++) Flat(At(b.at, right + rest * k / 10 - 1.5f, 46, 3, 7), Night);
            float cw = (rest - 10) / 2; b.skill = Medal(b, right, cw, h.Kit.Active, "skill" + i); b.great = Place(b, right + cw + 10, cw, h.Kit.Ultimate, "great" + i, () => { if (h.Alive) h.Ask(); });
            b.veil = Flat(At(b.at, -3, -3, w + 6, high + 6), A(Night, .72f)); b.fallen = Word(At(b.at, 0, 84, fw, 40), "DOWN", 28, White, TextAnchor.MiddleCenter, true); b.veil.enabled = b.fallen.enabled = false;
        }
        // A skill that triggers by itself: a round medal with a turning sign. No frame, no button.
        Slot Medal(Block b, float x, float w, Skill s, string name)
        {
            var r = At(b.at, x, 62, w, 144); places[name] = r; var k = new Slot(); float d = w - 6; k.glow = Flat(At(r, 3, 6, d, d), Sky).Round(d / 2).Soft(18); Flat(At(r, 3, 6, d, d), Night).Round(d / 2); k.art = Draw(At(r, 8, 11, d - 10, d - 10), Small(b.who.Kit, s, 1), Color.white).Round((d - 10) / 2); k.dark = Flat(At(r, 8, 11, d - 10, d - 10), A(Night, .62f)).Round(d / 2); k.dark.up = true;
            k.line = Flat(At(r, 3, 6, d, d), Sky).Round(d / 2).Line(2.5f); k.wait = Number(At(r, 3, 6 + d / 2 - 20, d, 40), "", White, .5f); var tag = At(r, w / 2 - 34, d - 7, 68, 24); Flat(tag, Night).Round(12); k.tag = Flat(At(tag, 0, 0, 68, 24), Sky).Round(12).Line(1.5f); Word(At(tag, 0, 0, 68, 24), "AUTO", 15, Sky, TextAnchor.MiddleCenter, true); Word(At(r, 0, d + 23, w, 20), s.name, 16, Dim, TextAnchor.MiddleCenter); return k;
        }
        Slot Place(Block b, float x, float w, Skill s, string name, Action act)
        {
            const float y = 62, h = 144; var r = At(b.at, x, y, w, h); places[name] = r; var k = new Slot(); bool great = s == b.who.Kit.Ultimate; k.glow = Flat(At(r, 0, 0, w, h), Fire).Round(8).Soft(26); k.art = Draw(At(r, 0, 0, w, h), Small(b.who.Kit, s, w / h), Color.white).Round(8);
            Flat(At(r, 0, h - 62, w, 62), A(Night, 0)).Foot(A(Night, .95f)).Round(8).free = true; k.dark = Flat(At(r, 0, 0, w, h), A(Night, .66f)).Round(8); k.dark.up = true; Edge(r, 7, great ? Gold : Fire); k.line = Flat(At(r, 0, 0, w, h), White).Round(8).Line(2);
            int cut = s.name.LastIndexOf(' '); if (cut > 0) Word(At(r, 7, h - 48, w - 7, 20), s.name[..cut], 16, White, TextAnchor.MiddleCenter, true); Word(At(r, 7, h - 28, w - 7, 20), s.name[(cut + 1)..], 16, White, TextAnchor.MiddleCenter, true); k.wait = Number(At(r, 4, 32, w - 4, 46), "", White, .5f); OnTap(Flat(At(r, 0, 0, w, h), Clear), act); return k;
        }
    }

    public static void SetAuto(bool on) { Hero.Auto = on; PlayerPrefs.SetInt("auto", on ? 1 : 0); }

    /// <summary>This hero leads now.</summary>
    public static void Choose(Hero h) { if (h && h.Alive) Hero.One = h; }

    /// <summary>The back key: into the menu, out of a page.</summary>
    public static void Back() { if (!one || one.end && one.end.gameObject.activeSelf) return; Open(one.team && one.team.gameObject.activeSelf ? one.cameFrom : one.book && one.book.gameObject.activeSelf || !Fx.Paused ? "pause" : ""); }

    string cameFrom = "heroes";                       // where the page with the places was opened from: its way back
    /// <summary>The page that is open, "" in the fight.</summary>
    public static string Page { get { bool On(RectTransform r) => r && r.gameObject.activeSelf; return On(one.end) ? "end" : On(one.team) ? "team" : On(one.book) ? "heroes" : On(one.menu) ? "pause" : ""; } }

    /// <summary>Shows a page: "pause", "heroes", "team", "end" or none.</summary>
    public static void Open(string what)
    {
        if (!one) return; var h = one; if (what == "team" && Page != "team") h.cameFrom = Page == "heroes" ? "heroes" : "pause"; if (what is "pause" or "end" && !(h.book && h.book.gameObject.activeSelf)) h.Blur(); if (what == "pause" && !h.menu) h.Menu(); if (what == "heroes" && !h.book) h.Book(); if (what == "team") h.Positions(); if (what == "end" && !h.end) h.End();
        if (what == "pause") { h.menuRound.Text = Mathf.Max(1, Arena.Round).ToString(); h.menuBest.Text = Mathf.Max(1, Arena.Best).ToString(); }
        if (h.menu) h.menu.gameObject.SetActive(what == "pause"); if (h.book) h.book.gameObject.SetActive(what == "heroes"); h.Hold(what == "heroes"); if (h.team) h.team.gameObject.SetActive(what == "team"); if (h.end) h.end.gameObject.SetActive(what == "end");
        Fx.Paused = what is "pause" or "heroes" or "team"; h.fight.parent.gameObject.SetActive(what == "");
    }

    /// <summary>One small picture of the fight, made soft; it lies behind the pages.</summary>
    void Blur()
    {
        var cam = Camera.main; if (!cam) return; int w = 480, h = Mathf.Max(1, 480 * Screen.height / Screen.width); if (!blur) blur = new RenderTexture(w, h, 24) { name = "Blur" };
        var was = cam.targetTexture; cam.targetTexture = blur; cam.Render(); cam.targetTexture = was; var chain = new List<RenderTexture> { blur };
        for (int i = 1; i < 5; i++) { var next = RenderTexture.GetTemporary(w >> i, h >> i, 0); next.filterMode = FilterMode.Bilinear; Graphics.Blit(chain[^1], next); chain.Add(next); }
        for (int i = 3; i >= 0; i--) { Graphics.Blit(chain[i + 1], chain[i]); } for (int i = 1; i < 5; i++) RenderTexture.ReleaseTemporary(chain[i]);
    }

    void Update()
    {
        if (Hero.Team.Count == 0) return; if (blocks.Count == 0) Blocks();
        float dt = Time.unscaledDeltaTime, beat = .5f + .5f * Mathf.Sin(Time.unscaledTime * 6); var lead = Hero.One; if (!lead) return; if (team && team.gameObject.activeSelf) Glide(dt);
        if (fight.gameObject.activeInHierarchy)
        {
            int now = Mathf.Max(1, Arena.Round), step = (now - 1) % 5; round.Text = now.ToString(); Say(left, Foe.Left + Arena.Coming, "Enemies  "); Say(best, Arena.Best, "Best  "); autoSign.color = Hero.Auto ? White : A(White, .5f); autoGlow.enabled = Hero.Auto; pace.Text = Fx.Speed > 1 ? "x2" : "x1"; pace.color = Fx.Speed > 1 ? Sky : A(White, .6f);
            for (int i = 0; i < 5; i++) nodes[i].color = i < step ? A(White, .75f) : i == step ? Color.Lerp(Fire, Gold, beat) : i == 4 ? A(Dim, .8f) : A(White, .28f);
            float fit = Mathf.Min(1.04f, (fight.rect.width - 32) / row.sizeDelta.x); if (Mathf.Abs(row.localScale.x - fit) > .001f) row.localScale = Vector3.one * fit;       // narrow glass: smaller blocks
            foreach (var b in blocks) Live(b, b.who == lead, beat, dt);
            float since = Time.unscaledTime - Arena.Began; bool say = Arena.Round > 0 && since < 1.8f; if (big.gameObject.activeSelf != say) big.gameObject.SetActive(say);
            if (say) { bigRound.Text = Arena.Round.ToString(); bigFade.alpha = Mathf.Min(since * 6, 1) * Mathf.Min(1, (1.8f - since) * 4); small.text = Arena.Round % 5 == 0 ? "A giant is coming" : Arena.Round == 1 ? "Endless fight" : "Stronger enemies"; big.localScale = new Vector3(1 + .25f * Mathf.Pow(1 - Mathf.Min(1, since * 5), 2), 1, 1); }
            Call();
        }
        Bars(lead, dt);
        // First the last fall is seen.
        if (Hero.Beaten) { ended += dt; if (ended > 2 && (!end || !end.gameObject.activeSelf)) { Open("end"); endRound.Text = Arena.Round.ToString(); endBest.text = Arena.Round >= Arena.Best ? "Your best so far" : "Best: round " + Arena.Best; } } else ended = 0;
    }

    /// <summary>Changes a text only if the number is another one.</summary>
    void Say(Text t, int n, string before) { if (numbers.TryGetValue(t, out var old) && old == n) return; numbers[t] = n; t.text = before + n; }

    void Live(Block b, bool leads, float beat, float dt)
    {
        var h = b.who; if (!h) return; float life = h.Health / h.maxHealth; b.life.Fill = life; b.toll.Show(h, life, dt); b.late.Fill = b.late.Fill < life ? life : Mathf.MoveTowards(b.late.Fill, life, dt * .5f); b.mana.Fill = h.Power;
        int hp = Mathf.CeilToInt(h.Health), mp = Mathf.FloorToInt(h.Power * 100 + .01f); if (hp != b.hp) { b.hp = hp; b.health.Text = hp.ToString(); b.health.color = life < .3f ? new Color(1, .45f, .40f) : White; b.most.rectTransform.anchoredPosition = new Vector2(148 + 15.2f * b.health.Text.Length + 4, -5); } if (mp != b.mp) { b.mp = mp; b.magic.Text = mp.ToString(); }
        // The line around the picture slowly warms to orange while her Last Ember is awake. No pulse.
        float was = b.heat; b.heat = Mathf.MoveTowards(was, h.Alive ? h.Ember : 0, dt * .6f);
        if (leads != b.leads || b.heat != was) { b.leads = leads; b.line.color = Color.Lerp(leads ? White : A(White, .30f), Fire, b.heat); b.line.line = Mathf.Lerp(leads ? 3 : 1.5f, 4, b.heat); b.line.SetVerticesDirty(); b.glow.enabled = leads; } var p = b.at.anchoredPosition; float y = Mathf.Lerp(p.y, leads ? 12 : 0, 1 - Mathf.Exp(-14 * dt)); if (Mathf.Abs(y - p.y) > .05f) b.at.anchoredPosition = new Vector2(p.x, y);
        b.veil.enabled = b.fallen.enabled = !h.Alive; b.face.Grey(h.Alive ? 0 : 1);
        Slot_(b.skill, 1 - h.Wait / h.Kit.rest, h.Wait > 0 ? Mathf.CeilToInt(h.Wait).ToString() : "", h.Alive && h.Wait <= 0); Slot_(b.great, h.Power, "", h.Alive && h.Ready && !h.Casting);
        void Slot_(Slot k, float full, string wait, bool ready)
        {
            bool great = k == b.great; k.dark.Fill = 1 - full; k.wait.Text = wait; k.art.Grey(ready ? 0 : great ? .15f : .85f); if (great) k.art.color = ready ? Color.white : new Color(.62f, .58f, .62f); if (ready != k.ready) { k.ready = ready; k.line.color = ready ? great ? Gold : Sky : A(great ? White : Sky, .28f); k.glow.enabled = ready; if (!great) k.glow.color = A(Sky, .45f); }
            if (ready && great) { k.glow.color = new Color(1, .44f + .30f * beat, .12f, .55f + .45f * beat); k.line.color = Color.Lerp(Gold, White, beat); }
        }
    }

    void Call()
    {
        if (Hero.Caller && Hero.CalledAt != callTime) { callTime = Hero.CalledAt; called = Hero.Caller; callHips = called.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips); callFade.alpha = Under(60) ? 0 : 1; var eyes = Eyes(called.Kit, called.Place, 390f / 144); callFace.picture = eyes.from; callFace.part = eyes.part; callFace.SetAllDirty(); callName.text = called.Kit.Ultimate.name; callWho.text = "Lin " + (called.Place + 1) + "   |   Ultimate"; }
        float t = Time.unscaledTime - callTime; bool on = called && t < 1.5f; if (call.gameObject.activeSelf != on) call.gameObject.SetActive(on); if (!on) return;
        Fade(callFade, !Under(60), Time.unscaledDeltaTime); float x = t < .16f ? Mathf.Lerp(-880, 0, 1 - Mathf.Pow(1 - t / .16f, 3)) : t < 1.3f ? (t - .16f) * 8 : Mathf.Lerp(10, -880, (t - 1.3f) / .2f); call.anchoredPosition = new Vector2(x - 12, CallLow);
    }

    /// <summary>The banner with her eyes must never hide her ultimate: it stands low, just above the cards, and fades while she, or the place where she will land, is behind it. more: how much earlier, of 1080.</summary>
    bool Under(float more)
    {
        var cam = Camera.main; if (!cam || !called || !callHips) return false; return At(callHips.position) || called.Leapt >= 0 && At(called.Landing + Vector3.up * .5f);
        bool At(Vector3 p) { var s = cam.WorldToScreenPoint(p) * (1080f / Screen.height); return s.z > 0 && s.x < Screen.safeArea.xMin * 1080f / Screen.height + 860 * CallSize + more && s.y - 80 < CallLow + 150 * CallSize + more; }
    }
    /// <summary>Only for checks: how strongly the banner covers this hero now, 0 to 1.</summary>
    public static float Covers(Hero h) => one.call.gameObject.activeSelf && one.called == h && one.Under(0) ? one.callFade.alpha : 0;

    Bar NewBar()
    {
        var r = Box(over, Vector2.zero, 0, 0, 100, 12); var b = new Bar { at = r, fade = r.gameObject.AddComponent<CanvasGroup>(), trough = Flat(At(r, -1.5f, -1.5f, 103, 15), A(Night, .85f)) }; b.late = Flat(At(r, 0, 0, 100, 12), White); b.life = Flat(At(r, 0, 0, 100, 12), White); b.toll = Segments(r, 0, 0, 100, 12);
        b.mana = Flat(At(r, 0, 14, 100, 4), Sky); b.number = Number(Box(r, new Vector2(0, .5f), -8, -1, 20, 22, new Vector2(1, .5f)), "", White, 1);
        b.disc = Flat(At(r, -42, -12, 36, 36), A(Night, .82f)).Round(18); b.sign = Sign(At(r, -37, -7, 26, 26), "warrior", White);          // enemies: the class
        // Crowd control: a white bar of its own above the health, clearly shorter and thinner than that, a star at its end. The dark ground keeps it readable on snow and before fire.
        var c = At(r, 0, -11, 66, 4); b.held = c.gameObject.AddComponent<CanvasGroup>(); Flat(At(c, -2, -2, 70, 8), A(Night, .92f)); b.stun = Flat(At(c, 0, 0, 66, 4), Color.white); Flat(At(c, 69, -13, 22, 22), A(Night, .92f)).Round(11); Draw(At(c, 71.5f, -10.5f, 17, 16.5f), icons, Star, Texts.Dazed); bars.Add(b); return b;
    }

    /// <summary>Thin bars over the heads; the heroes carry the number of their block. A bar stays with its fighter as long as it is seen.</summary>
    void Bars(Hero leader, float dt)
    {
        var cam = Camera.main; if (!cam) return; float k = 1080f / Screen.height; int now = Time.frameCount; bool see = fight.gameObject.activeInHierarchy; if (over.gameObject.activeSelf != see) { over.gameObject.SetActive(see); texts.gameObject.SetActive(see); } if (!see) return;
        foreach (var f in Fighter.All)
        {
            if (!f.Alive || f is Hero { Casting: true }) continue; var h = f as Hero; Bar b = null, idle = null; foreach (var x in bars) if (x.who == f) { b = x; break; } else if (!x.who) idle = x;
            float left = f.StunLeft; bool role = f is Foe { Marked: true }, want = h || role || f.Health < f.maxHealth || left > 0; if (b == null && !want) continue;          // unhurt enemies carry no bar, unless they are stunned or have a class to show
            float up = f.transform.lossyScale.y * 1.62f; var s = cam.WorldToScreenPoint(f.transform.position + Vector3.up * up); if (s.z <= 0 || s.x < -60 || s.x > Screen.width + 60) continue;
            float v = f.Health / f.maxHealth;
            if (b == null)
            {
                b = idle ?? NewBar(); b.who = f; b.late.Fill = v; b.toll.Clear(); b.fade.alpha = b.held.alpha = 0; b.held.gameObject.SetActive(false); b.mana.enabled = b.number.enabled = h; if (h) b.number.Text = (h.Place + 1).ToString(); b.sign.enabled = b.disc.enabled = role; if (role) { b.sign.part = Cell(Names[(int)((Foe)f).job]); b.sign.SetVerticesDirty(); }
                b.life.color = h ? new Color(.45f, .95f, .42f) : new Color(.90f, .12f, .20f); b.life.Far(h ? new Color(.22f, .86f, .66f) : new Color(.72f, .08f, .24f));          // a deep red, so that the orange of a burn stands out
                b.at.gameObject.SetActive(true);
            }
            Fade(b.fade, want, dt); if (!want && b.fade.alpha <= 0) continue; b.seen = now;
            b.at.anchoredPosition = new Vector2(s.x, s.y) * k; b.at.localScale = Vector3.one * (f == leader ? 1.2f : f is Foe { Giant: true } ? 1.8f : h ? .95f : .85f); b.life.Fill = v; b.toll.Show(f, v, dt); b.late.Fill = b.late.Fill < v ? v : Mathf.MoveTowards(b.late.Fill, v, dt * .6f); if (h) { b.mana.Fill = h.Power; b.number.color = h == leader ? Gold : White; }
            bool held = b.held.gameObject.activeSelf; if (left <= 0 && !held) continue;
            if (left > 0) { float part = left / f.StunFull; b.stun.Fill = !held || part < b.stun.Fill ? part : Mathf.MoveTowards(b.stun.Fill, part, dt * 5); if (!held) b.held.gameObject.SetActive(true); }          // a new stun fills it up again quickly, but not in a jump
            Fade(b.held, left > 0, dt); if (left <= 0 && b.held.alpha <= 0) b.held.gameObject.SetActive(false);
        }
        foreach (var b in bars) if (b.seen != now && b.at.gameObject.activeSelf) { b.at.gameObject.SetActive(false); b.who = null; }
    }
    static void Fade(CanvasGroup g, bool on, float dt) { float to = on ? 1 : 0; if (g.alpha != to) g.alpha = Mathf.MoveTowards(g.alpha, to, dt * 5); }

    /// <summary>Only for checks: shares of the bar over the head, or of the block below, as they are drawn. -1: not drawn.</summary>
    public static (float burn, float poison, float life, float stun) Drawn(Fighter f, bool below = false)
    {
        if (below) { foreach (var b in one.blocks) if (b.who == f) return (b.toll.fire.Wide, b.toll.venom.Wide, b.life.Fill, -1); }
        else foreach (var b in one.bars) if (b.who == f) return (b.toll.fire.Wide, b.toll.venom.Wide, b.life.Fill, b.held.gameObject.activeSelf ? b.stun.Fill : -1);
        return (0, 0, -1, -1);
    }

    /// <summary>Only for checks: how warm the line of her block is, 0 to 1.</summary>
    public static float Heat(Hero h) { foreach (var b in one.blocks) if (b.who == h) return b.heat; return -1; }

    // ---------------------------------------------------------------- pages

    /// <summary>The soft picture of the fight and a light panel in the middle of it.</summary>
    RectTransform Panel(string name, float w, float h, string title, out Slab back)
    {
        var r = Whole(pages, name); back = Draw(Whole(r, "Back"), blur, new Rect(0, 0, 1, 1), new Color(.62f, .66f, .74f)); back.raycastTarget = true; var p = Box(r, Mid, 0, 0, w, h); Flat(At(p, 0, 0, w, h), new Color(0, 0, .04f, .55f)).Round(14).Soft(46); Flat(At(p, 0, 0, w, h), Paper).Round(14).Foot(new Color(.86f, .87f, .89f)); Flat(At(p, 12, 12, w - 24, h - 24), A(Hair, .55f)).Round(9).Line(1.5f);
        foreach (var (x, y) in new[] { (0f, 0f), (1f, 0f), (0f, 1f), (1f, 1f) }) Flat(At(p, 22 + (w - 50) * x, 22 + (h - 50) * y, 6, 6), Hair).Round(3);
        Word(At(p, 0, 30, w, 48), title, 38, Ink, TextAnchor.MiddleCenter, true, false); Divider(p, 92, w - 72); return p;
    }

    /// <summary>A long round button: orange for what is meant, white for the rest.</summary>
    void Pill(Transform on, float y, float w, string sign, string text, bool main, string name, Action act)
    {
        const float h = 84; var r = Box(on, new Vector2(.5f, 1), 0, -y, w, h, new Vector2(.5f, 1)); places[name] = r; Flat(At(r, 2, 5, w - 4, h), new Color(.1f, .1f, .16f, .30f)).Round(h / 2).Soft(14); var plate = Flat(At(r, 0, 0, w, h), main ? new Color(.96f, .49f, .14f) : Color.white).Round(h / 2); if (main) plate.Foot(new Color(.90f, .38f, .09f));
        var ink = main ? Color.white : Ink; Flat(At(r, 18, 17, 50, 50), main ? Color.white : Lead).Round(25).Line(3); Sign(At(r, 28, 27, 30, 30), sign, ink); Word(At(r, 0, 0, w, h), text, 31, ink, TextAnchor.MiddleCenter, main, false); for (int i = 0; i < 3; i++) Flat(At(r, w - 50, 30 + i * 11, 4, 4), A(ink, .45f)).Round(2); OnTap(Flat(At(r, 0, 0, w, h), Clear), act);
    }

    /// <summary>Left what to do (play, team), right how it looks (settings, weather). Wide instead of high, so that everything stays large enough for a thumb.</summary>
    void Menu()
    {
        const float half = 550; var p = Panel("Pause", 1240, 700, "Paused", out menuBack); menu = (RectTransform)p.parent;
        Flat(At(p, 50, 118, 1140, 62), Plate).Round(6); Word(At(p, 74, 118, 120, 62), "Round", 25, Lead, dark: false); menuRound = Number(At(p, 380, 134, 194, 30), "1", Ink, 1); Flat(At(p, 619, 132, 2, 34), Hair); Word(At(p, 664, 118, 120, 62), "Best", 25, Lead, dark: false); menuBest = Number(At(p, 970, 134, 194, 30), "1", Fire, 1);
        var left = At(p, 50, 0, half, 700); Pill(left, 208, half, "play", "Resume", true, "resume", () => Open("")); Pill(left, 310, half, "again", "Start again", false, "restart", Again); Divider(left, 422, half - 40); Pill(left, 458, half, "heroes", "Heroes and skills", false, "heroes", () => Open("heroes")); Pill(left, 560, half, "melee", "Team positions", false, "team", () => Open("team"));
        Switch(208, "Damage numbers", "numbers", () => Texts.Numbers, on => Texts.Numbers = on); Switch(290, "Status words", "words", () => Texts.Words, on => Texts.Words = on); Switch(372, "Screen shake", "shake", () => FollowCam.Shaking, on => FollowCam.Shaking = on);
        // The weathers. The soft picture behind the panel shows the choice at once.
        Word(At(p, 664, 466, 300, 40), "Weather", 25, Lead, dark: false); var plates_ = new Slab[5]; var words = new Text[5];
        for (int i = 0; i < 5; i++) { int k = i; var r = At(p, 640 + i * 111, 514, 106, 130); places["weather" + i] = r; plates_[i] = Flat(At(r, 0, 0, 106, 130), Color.white).Round(10); Flat(At(r, 0, 0, 106, 130), Hair).Round(10).Line(1.5f); words[i] = Word(At(r, 0, 0, 106, 130), Weather.Names[i], 22, Ink, TextAnchor.MiddleCenter, true, false); OnTap(Flat(At(r, 0, 0, 106, 130), Clear), () => { Weather.Set(k); Pick(); Blur(); }); }
        void Pick() { for (int i = 0; i < 5; i++) { bool on = i == Weather.Kind; plates_[i].color = on ? Fire : Color.white; words[i].color = on ? Color.white : Ink; } } Pick();
        void Switch(float y, string text, string name, Func<bool> get, Action<bool> set)
        {
            var line = At(p, 640, y, half, 72); places[name] = line; Flat(line, Plate).Round(6); Word(At(line, 24, 0, 300, 72), text, 26, Ink, dark: false); var rail = Flat(At(line, 440, 17, 84, 38), Lead).Round(19); var dot = Flat(At(line, 444, 21, 30, 30), Color.white).Round(15); var word = Word(At(line, 360, 0, 62, 72), "", 24, Lead, TextAnchor.MiddleRight, dark: false);
            void Show() { bool on = get(); rail.color = on ? Fire : Hair; dot.rectTransform.anchoredPosition = new Vector2(on ? 490 : 444, -21); word.text = on ? "On" : "Off"; } Show(); OnTap(Flat(At(line, 0, 0, half, 72), Clear), () => { set(!get()); Show(); });
        }
    }
    static readonly Color Plate = new(.86f, .875f, .895f);

    static void Again() { Fx.Paused = false; Arena.Restart(); }

    void End()
    {
        var p = Panel("End", 660, 520, "Defeated", out endBack); end = (RectTransform)p.parent; Word(At(p, 0, 124, 660, 30), "ROUND", 24, Lead, TextAnchor.MiddleCenter, true, false); endRound = Number(At(p, 0, 164, 660, 116), "1", Ink, .5f); Flat(At(p, 80, 221, 130, 2), Hair); Flat(At(p, 450, 221, 130, 2), Hair);
        endBest = Word(At(p, 0, 298, 660, 40), "", 27, Fire, TextAnchor.MiddleCenter, true, false); Pill(p, 378, 560, "again", "Fight again", true, "again", Again);
    }

    /// <summary>The hero: large picture on the left, numbers on top, below them four cards: skill, ultimate and the two passives, and a strip with the passive of the class.</summary>
    void Book()
    {
        var k = Kit.Of(Job.Warrior); book = Whole(pages, "Heroes"); Draw(Whole(book, "Ground"), page, new Rect(0, 0, 1, 1), Color.white).raycastTarget = true; var all = Box(book, Mid, 0, 0, 1920, 1080); all.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.width / 1920);
        var back = At(all, 40, 28, 118, 64); places["back"] = back; Flat(back, Ink).Round(8); Sign(At(back, 40, 13, 38, 38), "back", White); OnTap(Flat(At(back, 0, 0, 118, 64), Clear), () => Open("pause")); Word(At(all, 184, 28, 500, 64), "Heroes", 36, Ink, dark: false);
        var where = At(all, 1470, 28, 380, 64); places["positions"] = where; Flat(where, Color.white).Round(32); Flat(At(where, 0, 0, 380, 64), Hair).Round(32).Line(1.5f); Sign(At(where, 30, 15, 34, 34), "melee", Fire); Word(At(where, 82, 0, 270, 64), "Team positions", 29, Ink, dark: false); OnTap(Flat(At(where, 0, 0, 380, 64), Clear), () => Open("team"));
        // The large card.
        const float W = 500, H = 866; var card = At(all, 70, 146, W, H); Flat(At(card, 0, 6, W, H), new Color(.1f, .1f, .18f, .4f)).Round(16).Soft(40); var deep = new Color(.045f, .015f, .025f); Flat(At(card, 0, 0, W, H), new Color(.40f, .16f, .15f)).Round(16).Foot(deep);
        Late(At(card, 0, 0, W, H), k, "portrait", () => OldFace(0, W / H)).Round(16); Flat(At(card, 0, H - 330, W, 330), A(deep, 0)).Foot(A(deep, .93f)).Ramp(0, .8f).Round(16).free = true; Edge(card, 20, Fire); Flat(At(card, -12, -12, W + 24, H + 24), A(Lead, .55f)).Round(26).Line(1.5f); Flat(At(card, 0, 0, W, H), A(Color.white, .9f)).Round(16).Line(4);
        Word(At(card, 48, H - 142, 300, 84), "Lin", 82, White, thick: true); Word(At(card, 52, H - 60, 300, 32), "Fire warrior", 25, Gold);
        for (int i = 0; i < 2; i++) { Flat(At(card, 38, 24 + i * 62, 52, 52), i == 0 ? Ink : Fire).Round(8); Sign(At(card, 45, 31 + i * 62, 38, 38), i == 0 ? "warrior" : "burn", White); }
        // Numbers.
        Head(620, 132, "Stats", "power", 1230); (string sign, string name, float v, string text)[] list = { ("health", "Health", k.health / 200, k.health.ToString("0")), ("power", "Attack", k.might / 1.3f, "7 - 20"), ("guard", "Evade", k.evade / .6f, (k.evade * 100).ToString("0") + "%"), ("pace", "Speed", k.pace / 7, k.pace.ToString("0.0")) };
        for (int i = 0; i < 4; i++) { var r = At(all, 620 + i * 312, 184, 294, 66); Flat(r, A(Color.white, .75f)).Round(6); Sign(At(r, 14, 11, 32, 32), list[i].sign, Lead); Word(At(r, 56, 2, 130, 50), list[i].name, 25, Lead, dark: false); Flat(At(r, 16, 52, 262, 6), new Color(.80f, .82f, .85f)).Round(3); var v = Flat(At(r, 16, 52, 262, 6), Fire).Far(Gold); v.round = 3; v.Fill = list[i].v; Word(At(r, 182, 2, 96, 50), list[i].text, 26, Ink, TextAnchor.MiddleRight, true, false); }
        // Cards.
        Head(620, 266, "Skills", "burn", 606); Head(1244, 266, "Passives", "aura", 606); Skill[] cards = { k.Active, k.Ultimate, k.First, k.Other }; string[] kind = { k.Active.auto ? "Triggers by itself" : "Skill", "Ultimate", "Passive", "Passive" };
        for (int i = 0; i < 4; i++)
        {
            // The picture fills the card. Below, where the drawing is calm, it fades into the dark, and there stand name, cost and text.
            const float w = 294, h = 600, y = 342; var s = cards[i]; var r = At(all, 620 + i * 312, 326, w, h); Flat(At(r, 0, 5, w, h), new Color(.1f, .1f, .18f, .38f)).Round(12).Soft(26); Late(At(r, 0, 0, w, h), k, "skill" + Array.IndexOf(k.skills, s), () => OldSkill(s, w / h)).Round(12);
            Flat(At(r, 0, 205, w, h - 205), A(deep, 0)).Foot(A(deep, .94f)).Ramp(0, .46f).Round(12).free = true; Edge(r, 13, i == 1 ? Gold : i == 0 ? s.auto ? Sky : Fire : new Color(.55f, .62f, .74f));
            const float x = 26, right = w - 14; Word(At(r, x, y, w - 40, 36), s.name, 29, i == 1 ? Gold : White, thick: true); Word(At(r, x, y + 39, 200, 28), kind[i], 21, i == 0 ? Sky : i == 1 ? Fire : Dim);
            if (i < 2) { var unit = Word(At(r, right - 80, y + 58, 80, 24), i == 0 ? "sec" : "mana", 20, Sky, TextAnchor.MiddleRight); Number(At(r, x, y + 36, right - x - unit.preferredWidth - 7, 42), i == 0 ? k.rest.ToString("0") : "100", White, 1); }
            Flat(At(r, x, y + 85, right - x, 1.5f), A(White, .4f)); Word(At(r, x, y + 93, w - x - 10, 160), s.text, 23, new Color(.93f, .94f, .96f), TextAnchor.UpperLeft, wrap: true); Flat(At(r, 0, 0, w, h), A(White, .5f)).Round(12).Line(2);
        }
        // The passive that belongs to the class: a strip below the cards, as wide as all four.
        if (k.Own != null)
        {
            const float w = 1230, h = 82; var r = At(all, 620, 942, w, h); var dark = new Color(.06f, .02f, .03f); Flat(At(r, 0, 5, w, h), new Color(.1f, .1f, .18f, .38f)).Round(12).Soft(26); Flat(At(r, 0, 0, w, h), dark).Round(12); Flat(At(r, 0, 0, 13, h), Fire).Round(8).Foot(new Color(.72f, .18f, .07f));
            Flat(At(r, 30, 15, 52, 52), Fire).Round(8); Sign(At(r, 37, 22, 38, 38), k.Own.icon, White); Word(At(r, 100, 9, 220, 36), k.Own.name, 29, White, thick: true); Word(At(r, 100, 43, 220, 28), k.Own.tag, 21, Gold); Flat(At(r, 296, 17, 1.5f, h - 34), A(White, .4f));
            Word(At(r, 322, 0, w - 350, h), k.Own.text, 23, new Color(.88f, .90f, .93f), wrap: true); Flat(At(r, 0, 0, w, h), A(White, .5f)).Round(12).Line(2);
        }
        void Head(float x, float y, string text, string sign, float w) { Sign(At(all, x, y + 6, 32, 32), sign, Ink); Word(At(all, x + 42, y, 300, 44), text, 27, Ink, thick: true, dark: false); Flat(At(all, x + 190, y + 22, w - 190, 1.5f), Hair); Flat(At(all, x + w - 40, y + 20, 40, 5), Lead); }
    }

    // ---------------------------------------------------------------- team positions

    class Card { public Hero who; public RectTransform at; public Slab line; public Vector2 goal; public bool held; }
    class Lane { public Slab plate, line, sign; public Figure number; public Text name, who; }
    readonly List<Card> cards = new(); readonly Lane[] lanes = new Lane[Formation.Columns + 1]; Card picked; Text advice, when; RectTransform redo;
    const float LaneW = 380, LaneGap = 24, LaneY = 146, LaneH = 880, CardW = 340, CardH = 140;
    /// <summary>Column 1 is on the right, next to the enemies, as in the fight.</summary>
    static float LaneX(int column) => 500 + (Formation.Columns - column) * (LaneW + LaneGap);

    /// <summary>Three columns seen as in the fight, the enemies on the right. Drag a hero into a column, or touch the hero and then the column.</summary>
    void Positions()
    {
        if (!team)
        {
            team = Whole(pages, "Team"); Draw(Whole(team, "Ground"), page, new Rect(0, 0, 1, 1), Color.white).raycastTarget = true; var all = Box(team, Mid, 0, 0, 1920, 1080); all.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.width / 1920);
            var back = At(all, 40, 28, 118, 64); places["teamback"] = back; Flat(back, Ink).Round(8); Sign(At(back, 40, 13, 38, 38), "back", White); OnTap(Flat(At(back, 0, 0, 118, 64), Clear), () => Open(cameFrom)); Word(At(all, 184, 28, 500, 64), "Team positions", 36, Ink, dark: false);
            // What the rule is, and the answer to the last touch.
            Rule(LaneY, "melee", "Melee", "Column 1 or 2"); Rule(LaneY + 118, "range", "Ranged and support", "Column 2 or 3");
            advice = Word(At(all, 76, LaneY + 268, 380, 200), "", 28, Ink, TextAnchor.UpperLeft, dark: false, wrap: true); when = Word(At(all, 76, LaneY + 590, 380, 170), "", 23, Lead, TextAnchor.LowerLeft, dark: false, wrap: true); redo = At(all, 70, LaneY + LaneH - 100, 390, 90); Pill(redo, 0, 390, "again", "Restart round", true, "redo", Arena.Redo);
            string[] names = { "", "Front", "Middle", "Back" }, whom = { "", "Melee", "Everybody", "Ranged, support" };
            for (int i = 1; i <= Formation.Columns; i++)
            {
                int c = i; var r = At(all, LaneX(c), LaneY, LaneW, LaneH); places["column" + c] = At(r, 0, 0, LaneW, 104); var l = lanes[c] = new Lane { plate = Flat(At(r, 0, 0, LaneW, LaneH), Color.white).Round(14), line = Flat(At(r, 0, 0, LaneW, LaneH), Hair).Round(14) }; l.line.line = 1.5f;
                l.number = Number(At(r, 28, 26, 60, 54), c.ToString(), Ink); l.name = Word(At(r, 86, 18, 220, 40), names[c], 30, Ink, thick: true, dark: false); l.who = Word(At(r, 86, 56, 240, 30), whom[c], 22, Lead, dark: false); l.sign = Sign(At(r, LaneW - 66, 32, 38, 38), "lock", Lead); Flat(At(r, 24, 103, LaneW - 48, 1.5f), Hair);
                OnTap(Flat(At(r, 0, 0, LaneW, LaneH), Clear), () => { if (picked == null) advice.text = "First touch a hero."; else Send(picked, c); });
            }
            // Where the enemies are.
            var foes = At(all, LaneX(1) + LaneW + LaneGap, LaneY, 138, LaneH); Flat(foes, new Color(.80f, .81f, .84f)).Round(14); Sign(At(foes, 41, LaneH / 2 - 62, 56, 56), "skull", Ink); Word(At(foes, 0, LaneH / 2 + 6, 138, 40), "Enemies", 25, Ink, TextAnchor.MiddleCenter, dark: false);
            for (int i = 0; i < Hero.Team.Count; i++)
            {
                var h = Hero.Team[i]; var r = At(all, 0, 0, CardW, CardH); places["card" + i] = r; var k = new Card { who = h, at = r }; cards.Add(k); Flat(At(r, 0, 5, CardW, CardH), new Color(.1f, .1f, .18f, .35f)).Round(12).Soft(18); Flat(At(r, 0, 0, CardW, CardH), new Color(.16f, .10f, .13f)).Round(12);
                Draw(At(r, 10, 0, 118, CardH), Portrait(h.Kit, i, 118 / CardH, .80f), Color.white); Edge(r, 11, Fire); Number(At(r, 148, 20, 40, 32), (i + 1).ToString(), White); Word(At(r, 184, 14, 140, 42), "Lin", 33, White, thick: true); Sign(At(r, 148, 78, 34, 34), Names[(int)h.job], Gold); Word(At(r, 192, 74, 140, 42), h.Kit.Name, 25, Dim);
                k.line = Flat(At(r, 0, 0, CardW, CardH), White).Round(12); var glass = Flat(At(r, 0, 0, CardW, CardH), Clear); OnTap(glass, () => Pick(k)); var grip = glass.gameObject.AddComponent<Grip>(); grip.board = all; grip.moved = at => { k.held = true; k.at.SetAsLastSibling(); k.at.anchoredPosition = at + new Vector2(-CardW / 2, CardH / 2); }; grip.dropped = () => Drop(k);
            }
            void Rule(float y, string sign, string text, string more) { var r = At(all, 70, y, 390, 100); Flat(r, A(Color.white, .75f)).Round(8); Flat(At(r, 20, 22, 56, 56), Ink).Round(8); Sign(At(r, 29, 31, 38, 38), sign, White); Word(At(r, 94, 14, 290, 38), text, 27, Ink, thick: true, dark: false); Word(At(r, 94, 52, 290, 32), more, 24, Lead, dark: false); }
        }
        Pick(null); Settle(); Ask(); foreach (var k in cards) { k.held = false; k.at.anchoredPosition = k.goal; }
    }

    /// <summary>This hero is meant. Columns the class may not take turn grey and show a lock.</summary>
    void Pick(Card k)
    {
        picked = k; foreach (var x in cards) { bool on = x == k; x.line.color = on ? Fire : A(White, .30f); x.line.line = on ? 5 : 2; x.line.SetVerticesDirty(); }
        for (int c = 1; c <= Formation.Columns; c++)
        {
            bool open = k == null || Formation.Allowed(k.who.job, c), good = open && k != null; var l = lanes[c]; l.plate.color = open ? A(Color.white, .85f) : new Color(.70f, .715f, .745f); l.line.color = good ? Fire : Hair; l.line.line = good ? 3 : 1.5f; l.line.SetVerticesDirty(); l.sign.enabled = !open; l.number.color = l.name.color = open ? Ink : A(Ink, .40f); l.who.color = open ? Lead : A(Lead, .55f);
        }
        advice.text = k == null ? "Drag a hero into a column. Or touch the hero, then the column." : "Now choose a column\nfor " + Title(k) + ".";
    }
    /// <summary>What becomes of the change. In a fight the player chooses: wait for the next round, or begin this one again with the new places.</summary>
    void Ask()
    {
        bool moved = false; foreach (var k in cards) moved |= Formation.Of(k.who.Place, k.who.job) != k.who.Column; moved &= Arena.Fighting; redo.gameObject.SetActive(moved);
        when.text = !Arena.Fighting ? "Your heroes go there at once." : moved ? "The new places count from the next round. To use them now, restart this round: everybody is as at its beginning." : "Changes count from the next round.";
    }
    static string Title(Card k) => "Lin " + (k.who.Place + 1);

    void Send(Card k, int column)
    {
        bool was = Formation.Of(k.who.Place, k.who.job) == column, done = Formation.Put(k.who.Place, k.who.job, column); Settle(); Ask();
        advice.text = !done ? k.who.Kit.Far ? "Ranged and support heroes never stand in front." : "Melee heroes never stand in the back." : was ? Title(k) + " stays\nin column " + column + "." : Title(k) + " now stands\nin column " + column + ".";
    }

    /// <summary>The finger lets go: the column under the middle of the card counts, else the card goes back.</summary>
    void Drop(Card k)
    {
        if (!k.held) return; k.held = false; float x = k.at.anchoredPosition.x + CardW / 2;
        for (int c = 1; c <= Formation.Columns; c++) if (x >= LaneX(c) - LaneGap / 2 && x < LaneX(c) + LaneW + LaneGap / 2) { Send(k, c); return; }
    }

    /// <summary>Whoever shares a column is spread evenly, in the same order as on the court.</summary>
    void Settle()
    {
        for (int c = 1; c <= Formation.Columns; c++)
        {
            int n = 0, i = 0; foreach (var k in cards) if (Formation.Of(k.who.Place, k.who.job) == c) n++; float room = Mathf.Min(CardH + 40, (LaneH - 124 - CardH) / Mathf.Max(1, n - 1)), mid = LaneY + 104 + (LaneH - 104) / 2;
            foreach (var k in cards) if (Formation.Of(k.who.Place, k.who.job) == c) k.goal = new Vector2(LaneX(c) + (LaneW - CardW) / 2, -(mid + (i++ - (n - 1) / 2f) * room - CardH / 2));
        }
    }
    void Glide(float dt) { foreach (var k in cards) if (!k.held && k.at.anchoredPosition != k.goal) { var p = Vector2.Lerp(k.at.anchoredPosition, k.goal, 1 - Mathf.Exp(-14 * dt)); k.at.anchoredPosition = (p - k.goal).sqrMagnitude < .2f ? k.goal : p; } }
}

/// <summary>Something a finger can carry over a page. moved: where the finger is, measured from the upper left corner of the board.</summary>
public class Grip : MonoBehaviour, IDragHandler, IPointerUpHandler
{
    public RectTransform board; public Action<Vector2> moved; public Action dropped; int id = int.MinValue;
    public void OnDrag(PointerEventData e)
    {
        if (id == int.MinValue) id = e.pointerId; if (id != e.pointerId || !RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, null, out var p)) return; var r = board.rect; moved(new Vector2(p.x - r.xMin, p.y - r.yMax));
    }
    public void OnPointerUp(PointerEventData e) { if (e.pointerId == id) { id = int.MinValue; dropped(); } }
    void OnDisable() => id = int.MinValue;          // the page was closed: nothing was dropped
}
