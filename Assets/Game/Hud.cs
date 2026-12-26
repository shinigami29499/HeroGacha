using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>Everything on the screen. In the fight: no frames, only cards full of picture with a coloured edge, thin bars, squared numbers and white signs over a dark fade. Pages: light paper, thin lines, dark letters, orange for the main button, the blurred fight behind (HudParts, HudPages, HudBook, HudTeam).
/// Five blocks belong to the five heroes (picture = lead this hero, health, mana, the skill and the ultimate to touch). Built in code; sizes are for a picture 1080 high.</summary>
public partial class Hud : MonoBehaviour
{
    public Texture icons, page; public Material plates; public Font heavy, plain; static Hud one;

    // The order of Tools/ui.py.
    static readonly string[] Names = "warrior knight assassin mage ranger healer supporter melee range support pause play again heroes back auto speed skull stick fist dome step dragon hammer taunt wall fangs vanish hunt ball burn rain arrow leap eye storm light heart aura rebirth spark song inner bless health power guard pace reach lock".Split(' ');
    static readonly Color White = new(.97f, .98f, 1), Dim = new(.72f, .76f, .82f), Night = new(.03f, .035f, .055f), Clear = new(1, 1, 1, 0), Fire = new(1, .50f, .13f), Gold = new(1, .78f, .36f), Sky = new(.50f, .87f, 1), Ember = new(1, .60f, .06f), Venom = Texts.Venom,
        Paper = new(.935f, .94f, .95f), Ink = new(.11f, .12f, .15f), Lead = new(.42f, .45f, .50f), Hair = new(.62f, .65f, .70f);
    static Color A(Color c, float a) => new(c.r, c.g, c.b, a);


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
    RectTransform fight, over, texts, menu, gallery, book, team, end, call, big; CanvasGroup bigFade; Transform pages; RenderTexture blur; CanvasGroup callFade; Transform callHips; const float CallLow = 262, CallSize = .72f; float callTime, ended; Hero called;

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
            Number(At(face, 20, 12, 40, 32), (i + 1).ToString(), White); Flat(At(face, 20, 49, 19, 3), White); Word(At(face, 22, high - 42, 80, 32), h.Kit.hero, h.Kit.hero.Length > 5 ? 21 : 27, White, thick: true); Flat(At(face, fw - 36, high - 38, 26, 26), A(Night, .9f)).Round(5); Sign(At(face, fw - 34, high - 36, 22, 22), Names[(int)h.job], White);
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
    public static void Back() { if (!one || one.end && one.end.gameObject.activeSelf) return; Open(Page switch { "team" => one.cameFrom, "hero" => "heroes", "heroes" => "pause", "pause" => "", _ => "pause" }); }

    string cameFrom = "heroes";                       // where the page with the places was opened from: its way back
    /// <summary>The page that is open, "" in the fight.</summary>
    public static string Page { get { bool On(RectTransform r) => r && r.gameObject.activeSelf; return On(one.end) ? "end" : On(one.team) ? "team" : On(one.book) ? "hero" : On(one.gallery) ? "heroes" : On(one.menu) ? "pause" : ""; } }

    /// <summary>Shows a page: "pause", "heroes" (all of them), "hero" (one of them), "team", "end" or none.</summary>
    public static void Open(string what)
    {
        if (!one) return; var h = one; string was = Page; if (what == "team" && was != "team") h.cameFrom = was == "heroes" ? "heroes" : "pause"; if (what == "end" || what == "pause" && was is "" or "pause") h.Blur();
        if (what == "pause") { if (!h.menu) h.Menu(); h.menuRound.Text = Mathf.Max(1, Arena.Round).ToString(); h.menuBest.Text = Mathf.Max(1, Arena.Best).ToString(); } if (what == "heroes") h.Gallery(); if (what == "hero") h.Book(); if (what == "team") h.Positions(); if (what == "end" && !h.end) h.End();
        if (h.menu) h.menu.gameObject.SetActive(what == "pause"); if (h.gallery) h.gallery.gameObject.SetActive(what == "heroes"); if (h.book) h.book.gameObject.SetActive(what == "hero"); h.Hold(what); if (h.team) h.team.gameObject.SetActive(what == "team"); if (h.end) h.end.gameObject.SetActive(what == "end");
        if (what == "heroes") h.places["back"] = h.galleryBack; if (what == "hero") h.places["back"] = h.bookBack;
        Fx.Paused = what is "pause" or "heroes" or "hero" or "team"; h.fight.parent.gameObject.SetActive(what == "");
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
        if (Hero.Caller && Hero.CalledAt != callTime) { callTime = Hero.CalledAt; called = Hero.Caller; callHips = called.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips); callFade.alpha = Under(60) ? 0 : 1; var eyes = Eyes(called.Kit, called.Place, 390f / 144); callFace.picture = eyes.from; callFace.part = eyes.part; callFace.SetAllDirty(); callName.text = called.Kit.Ultimate.name; callWho.text = Called(called) + "   |   Ultimate"; }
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
}
