using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>Everything on the screen. In the fight: no frames, only cards full of picture with a coloured edge, thin bars, squared numbers and white signs over a dark fade. Pages: light paper, thin lines, dark letters, orange for the main button, the blurred fight behind (HudParts, HudPages, HudBook, HudTeam).
/// Five blocks belong to the five heroes (HudRow). Built in code; sizes are units of a sheet PageH high (HudSize.cs).</summary>
public partial class Hud : MonoBehaviour
{
    public Texture icons, page; public Material plates; public Font heavy, plain; static Hud one;

    // The order of Tools/ui.py.
    static readonly string[] Names = "warrior knight assassin mage ranger healer supporter melee range support pause play again heroes back auto snapped skull cracked fist dome step dragon hammer taunt wall fangs vanish hunt ball burn rain arrow leap eye storm light heart aura rebirth spark song inner bless health power guard pace reach lock".Split(' ');
    static readonly Color White = new(.97f, .98f, 1), Dim = new(.72f, .76f, .82f), Night = new(.03f, .035f, .055f), Clear = new(1, 1, 1, 0), Fire = new(1, .50f, .13f), Gold = new(1, .78f, .36f), Sky = new(.50f, .87f, 1), Ember = new(1, .60f, .06f),
        Paper = new(.935f, .94f, .95f), Ink = new(.11f, .12f, .15f), Lead = new(.42f, .45f, .50f), Hair = new(.62f, .65f, .70f);
    static Color A(Color c, float a) => new(c.r, c.g, c.b, a);


    // ---------------------------------------------------------------- the fight

    class Bar { public RectTransform at; public Slab life, late, mana, trough, stun, sign, disc, crush, dark, edge; public Fighter who; public Toll toll; public Sheen sheen; public Bond bond; public Ward ward; public CanvasGroup fade, held; public Badges signs; public Text name; public int seen; public RectTransform element; public Slab made, ring; public Color tone; public int hit; public float hitAt; }
    Canvas glass; readonly List<Bar> bars = new(); readonly Dictionary<Text, int> numbers = new();
    readonly Slab[] nodes = new Slab[5]; RectTransform wayLine, wayAt, roundAt; Text autoWord; int ways = -1, saidRound = -1; Slab giant, autoSign, autoGlow, callFace, menuBack, endBack, autoPlay; Figure round, pace, bigRound, endRound; Text best, small, callName, callWho, menuSub;
    RectTransform fight, over, texts, menu, gallery, book, end, call, big; CanvasGroup bigFade; Transform pages; RenderTexture blur; CanvasGroup callFade; Transform callHips; const float CallLow = 262, CallSize = .72f; float callTime, ended; Hero called;

    void Awake()
    {
        one = this; played = null; Fighter.Landed -= Struck; Fighter.Landed += Struck; _ = Notes.New;          // asked at the very start, so that a phone remembers the version it was installed with, even if nobody opens the menu
        Slab.Look = plates; Hero.Auto = Saved.Auto; Fx.Speed = Mathf.Clamp(Saved.Speed, 1, Speeds.Length); StoryRun.Ended += Heed; Voice.Spoken += Spoke;
        if (!EventSystem.current) new GameObject("Touch", typeof(EventSystem), typeof(InputSystemUIInputModule));
        over = (RectTransform)Sheet("Bars", 0).transform; texts = (RectTransform)Sheet("Texts", 1).transform; Print.Begin(texts, icons, heavy); var main = glass = Sheet("Fight", 2); main.gameObject.AddComponent<GraphicRaycaster>();
        // The fades reach to the edge of the glass.
        var low = Whole(main.transform, "Low"); low.anchorMax = new Vector2(1, 0); low.sizeDelta = new Vector2(0, 350); low.pivot = new Vector2(.5f, 0); low.anchoredPosition = Vector2.zero; Flat(low, A(Night, 0)).Foot(A(Night, .985f)).Ramp(0, .62f).free = true; var high = Whole(main.transform, "High"); high.anchorMin = new Vector2(0, 1); high.sizeDelta = new Vector2(0, 170); high.pivot = new Vector2(.5f, 1); high.anchoredPosition = Vector2.zero; Flat(high, A(Night, .62f)).Foot(A(Night, 0));
        fight = Safe(main); var top = Sheet("Pages", 3); top.gameObject.AddComponent<GraphicRaycaster>(); pages = Tap.Pages = top.transform; Touches.On(Sheet("Touches", 9)); Top();
    }
    void OnDestroy() { Fighter.Landed -= Struck; StoryRun.Ended -= Heed; Voice.Spoken -= Spoke; if (blur) blur.Release(); if (frost) frost.Release(); if (former) former.Release(); Rolled(); EndLoop(); }

    void Top()
    {
        // Round, and the way to the next giant: five points on a line.
        roundAt = At(fight, 64, 34, 120, 76); Word(At(roundAt, 0, 0, 120, 22), "ROUND", 19, Dim, thick: true); round = Number(At(roundAt, 0, 26, 120, 50), "1", White); wayAt = At(fight, 0, 0, 500, 100);
        var way = At(wayAt, 150, 58, 300, 30); wayLine = Flat(At(way, 14, 13.5f, 204, 3), A(White, .28f)).rectTransform; for (int i = 0; i < 5; i++) { float d = i == 4 ? 34 : 18; nodes[i] = Flat(Box(way, Corner, 14 + i * 51, -15, d, d), White).Round(d / 2); } giant = Sign(Box(way, Corner, 218, -15, 25, 25), "skull", Night);
        Balance_(); best = Word(At(wayAt, 316, 20, 220, 28), "", 21, Dim);
        RectTransform Button(float x, string name, Action act) { var r = Box(fight, Vector2.one, x - 24, -6, 144, 144, Vector2.one); places[name] = r; OnTap(Flat(r, Clear), act); return r; }
        var m = Button(0, "pause", () => Open("pause")); Sign(Box(m, Mid, 0, 0, 58, 58), "pause", White); fightMark = Flat(Box(m, Mid, 30, 26, 18, 18), Fire).Cut(9); fightMark.gameObject.SetActive(false); Flat(Box(fight, Vector2.one, -168, -78, 2, 34), A(White, .35f));
        var a = Button(-144, "auto", () => SetAuto(!Hero.Auto)); autoGlow = Flat(Box(a, Mid, -40, 0, 42, 42), A(Sky, .75f)).Round(23).Soft(20); autoSign = Sign(Box(a, Mid, -40, 0, 50, 50), "again", White); autoPlay = Sign(Box(a, Mid, -39, 0, 18, 18), "play", White); autoWord = Word(Box(a, Mid, 29, 0, 82, 32), "AUTO", 22, White, TextAnchor.MiddleCenter, true);          // on one line with "x1"; only the arrow turns (owner, 30 December 2026: "fix miss place and not rotate")
        var s = Button(-288, "speed", () => { Fx.Speed = Fx.Speed >= Speeds.Length ? 1 : (int)Fx.Speed + 1; Saved.Speed = (int)Fx.Speed; }); pace = Number(Box(s, Mid, 0, 0, 64, 32), "x1", White, .5f);
        // The new round, large in the middle for a moment.
        big = Box(fight, Mid, 0, 352 / Size, 900, 190); bigFade = big.gameObject.AddComponent<CanvasGroup>(); Flat(At(big, 0, 20, 450, 150), A(Night, 0)).Far(A(Night, .72f)).free = true; Flat(At(big, 450, 20, 450, 150), A(Night, .72f)).Far(A(Night, 0));
        Word(At(big, 0, 26, 900, 30), "ROUND", 25, Dim, TextAnchor.MiddleCenter, true); bigRound = Number(At(big, 0, 58, 900, 72), "1", White, .5f); Flat(At(big, 250, 92, 110, 2), A(White, .6f)); Flat(At(big, 540, 92, 110, 2), A(White, .6f)); small = Word(At(big, 0, 136, 900, 30), "", 24, Gold, TextAnchor.MiddleCenter);
        // Who calls the ultimate: her eyes on a dark strip that shoots in from the left.
        call = Box(fight, Vector2.zero, 0, CallLow, 860, 150, Vector2.zero); call.localScale = Vector3.one * CallSize; callFade = call.gameObject.AddComponent<CanvasGroup>(); Flat(At(call, 0, 0, 860, 150), A(Night, .94f)).Far(A(Night, 0)); callFace = Draw(At(call, 0, 3, 390, 144), null, Face(0), Color.white).Far(Clear).Ramp(.60f, 1);
        Flat(At(call, 0, 0, 860, 3), Fire).Far(A(Fire, 0)); Flat(At(call, 0, 147, 860, 3), Fire).Far(A(Fire, 0)); callName = Word(At(call, 404, 34, 420, 54), "", 48, White, thick: true); callWho = Word(At(call, 406, 90, 400, 30), "", 25, Gold); call.gameObject.SetActive(false);
    }

    static readonly string[] Speeds = { "x1", "x2", "x3" };          // how fast the player may watch

    public static void SetAuto(bool on) { Hero.Auto = on; Saved.Auto = on; }

    /// <summary>This hero leads now.</summary>
    public static void Choose(Hero h) { if (h && h.Alive) Hero.One = h; }

    /// <summary>The back key: into the menu, out of a page.</summary>
    public static void Back() { if (!one) return; if (Page == "end") { one.ToHome(); return; } if (Page == "play") { Quit(); return; } if (Page == "scene") { one.SceneBack(); return; } if (one.sheet && Page == "pause") { one.Got(); return; } if (Page == "pause" && one.Skies(false)) return; if (Page == "help") { one.HelpUp(); return; } if (Page == "recruit" && one.RecruitUp()) return; if (Page is "title" or "home") { Background(); return; } Open(Page switch { "hero" => one.Back_Hero, "chapter" => "chapters", "ready" => "chapter", "pause" => "", "play" => "", "raise" or "skill" => "hero", "card" => one.cardFrom, "result" => "chapters", "chapters" or "recruit" or "items" or "shop" or "missions" or "mail" or "heroes" => one.Back_(Page), _ => one.hub }); }

    /// <summary>Shows a page: "pause", "heroes" (the team and all heroes; "team" is another name for it), "hero" (one of them), "end" or none.</summary>
    public static void Open(string what)
    {
        if (!one) return; var h = one; string was = Page; if (what is "heroes" or "team") { if (h.came.Remove("hero")) h.built = default; } if (what == "home" && Newcomer) { h.hub = "home"; h.came.Clear(); h.chosen = 0; what = "chapter"; } if (what == "team") what = "heroes"; if (what == "help" && was != "help") h.helpFrom = was == "hero" ? "hero" : h.hub; if (what == "home") { h.hub = "home"; h.came.Clear(); } if (what is "pause" or "") { h.hub = "pause"; h.came.Clear(); } if (what != "recruit") { h.pulled = null; h.recruitNote = ""; h.EndDraw(); } if (what is "end" or "result" && was != what || what == "pause" && was is "" or "pause") h.Blur();
        if (what == "pause") { if (!h.menu) h.Menu(); h.menuSub.text = StoryRun.On ? Said("story.pause", Numbered(StoryRun.Chapter), Mathf.Max(1, Arena.Round), StoryRun.Rounds(StoryRun.Chapter)) : $"Round {Mathf.Max(1, Arena.Round)}"; h.Skies(false); h.showSky(); h.PauseNow(); h.Fresh_(); } if (what == "title") h.Title(); if (what == "home") h.Home(); if (what == "chapters") h.ChapterList(); if (what == "chapter") h.ChapterPage(); if (what == "ready") h.ReadyPage(); if (what == "news") h.News(); if (what == "settings") h.Settings(); if (what == "legend") h.Legend(); if (what == "heroes") h.Gallery(); if (what == "hero") h.Book(); if (what == "help") h.Help(); if (what == "play") h.Yard(); if (what == "end" && !h.end) h.End(); if (what == "recruit") h.RecruitPage(); if (what == "items") h.ItemsPage(); if (what == "shop") h.ShopPage(); if (what == "missions") h.MissionsPage(); if (what == "mail") h.MailPage(); if (what == "raise") h.RaisePage(); if (what == "skill") h.SkillPage(); if (what == "card") h.CardPage(); if (what == "scene") h.ScenePage(); if (what == "result") h.ResultPage();
        h.Show(what);
        if (what == "heroes") h.places["back"] = h.galleryBack; if (what == "hero") h.places["back"] = h.bookBack; if (what == "help") h.places["back"] = h.helpBack; if (what == "settings") h.places["back"] = h.settingsBack; if (what == "legend") h.places["back"] = h.places["legendback"];
        Fx.Paused = what is "title" or "home" or "chapters" or "chapter" or "ready" or "pause" or "settings" or "legend" or "news" or "heroes" or "hero" or "help" or "recruit" or "items" or "shop" or "missions" or "mail" or "raise" or "skill" or "card" or "scene" or "result"; if (what == "") h.fight.parent.gameObject.SetActive(true);
    }

    /// <summary>One small picture of the fight, made soft; it lies behind the pages.</summary>
    void Blur()
    {
        Snap(ref blur, "Blur", 5);
    }

    /// <summary>The fight as it looks now, made soft once (no work after that). steps: how often it is halved; more is softer.</summary>
    void Snap(ref RenderTexture blur, string name, int steps)
    {
        var cam = Camera.main; if (!cam) return; int w = 480, h = Mathf.Max(1, 480 * Screen.height / Screen.width); if (!blur) blur = new RenderTexture(w, h, 24) { name = name };
        bool dark = dimmed; Bare(false);          // behind a page the camera draws nothing: for this one picture it does
        var was = cam.targetTexture; cam.targetTexture = blur; cam.Render(); cam.targetTexture = was; var chain = new List<RenderTexture> { blur };
        for (int i = 1; i < steps; i++) { var next = RenderTexture.GetTemporary(w >> i, h >> i, 0); next.filterMode = FilterMode.Bilinear; Graphics.Blit(chain[^1], next); chain.Add(next); }
        for (int i = steps - 2; i >= 0; i--) { Graphics.Blit(chain[i + 1], chain[i]); } for (int i = 1; i < steps; i++) RenderTexture.ReleaseTemporary(chain[i]);
        Bare(dark);
    }

    void Update()
    {
        if (Hero.Team.Count == 0) return; if (blocks.Count == 0) Blocks(); if (!met) { met = true; FrameLog.Begin(); Greet(); } if (Playground.On && open == "") Open("play");          // every start of the playground loads the scene anew
        float dt = Time.unscaledDeltaTime, beat = .5f + .5f * Mathf.Sin(Time.unscaledTime * 6); var lead = Hero.One; if (!lead) return; if (stage) { if (gallery && gallery.gameObject.activeSelf) Glide(dt); else EndStage(); }
        if (fight.gameObject.activeInHierarchy)
        {
            int now = Mathf.Max(1, Arena.Round), step = (now - 1) % 5; Count(round, now); Weigh(dt); Rounds_(now); autoSign.color = autoPlay.color = autoWord.color = Hero.Auto ? White : A(White, .5f); autoGlow.enabled = Hero.Auto; if (Hero.Auto) autoSign.rectTransform.Rotate(0, 0, -180 * Time.unscaledDeltaTime); pace.Text = Speeds[Mathf.Clamp((int)Fx.Speed, 1, Speeds.Length) - 1]; pace.color = Fx.Speed > 1 ? Sky : A(White, .6f);
            for (int i = 0; i < 5; i++) nodes[i].color = i < step ? A(White, .75f) : i == step ? Color.Lerp(Fire, Gold, beat) : i == 4 ? A(Dim, .8f) : A(White, .28f);
            float fit = Mathf.Min(1.04f, (fight.rect.width - 32) / row.sizeDelta.x); if (Mathf.Abs(row.localScale.x - fit) > .001f) row.localScale = Vector3.one * fit;       // narrow glass: smaller blocks
            for (int i = 0; i < blocks.Count; i++) { var b = blocks[i] = Current(blocks[i], i); Live(b, lead && (b.who == lead || b.who.Twin == lead), dt); } Telling(dt); Shader.SetGlobalFloat(TurnId, Time.unscaledTime / Lap % 1);
            float since = Time.unscaledTime - Arena.Began; bool say = Arena.Round > 0 && since < 1.8f; if (big.gameObject.activeSelf != say) big.gameObject.SetActive(say);
            if (say) { Count(bigRound, Arena.Round); bigFade.alpha = Mathf.Min(since * 6, 1) * Mathf.Min(1, (1.8f - since) * 4); Headline(); big.localScale = new Vector3(1 + .25f * Mathf.Pow(1 - Mathf.Min(1, since * 5), 2), 1, 1); }
            Call(); Says(dt);
        }
        FrameLog.Take(open == "" && !Fx.Paused, dt); Bars(lead, dt); Tips(); if (open == "play") { Lamps(); return; } Notices(dt); Newsy(); Helping();
        // First the last fall is seen.
        Outcome(); if (Hero.Beaten && !fought && !StoryRun.On) { ended += dt; if (ended > 2 && open == "") { Open("end"); endRound.Text = Arena.Round.ToString(); } } else ended = 0;
    }

    /// <summary>This field is or was a story fight, also after its last round.</summary>
    bool InTale => StoryRun.On || fought;
    /// <summary>Above the field: as many points as the fight has rounds, a giant only where one comes, and which round of how many this is.</summary>
    void Rounds_(int now)
    {
        int all = InTale ? StoryRun.Rounds(StoryRun.Chapter) : 0; if (all > 0 && (!numbers.TryGetValue(best, out var old) || old != -now)) { numbers[best] = -now; best.text = Said("fight.round", now, all); }
        if (ways == all) return; ways = all; int shown = all == 0 ? 5 : Mathf.Min(5, all); for (int i = 0; i < 5; i++) nodes[i].enabled = i < shown; giant.enabled = shown == 5 && !(all > 0 && Trial.Of(StoryRun.Chapter).guard); wayLine.sizeDelta = new Vector2((shown - 1) * 51, 3);
        // "Round 1 of 3" says it all: the large number beside it would say the same once more, so it goes, and the rest moves to its place.
        bool tale = all > 0; roundAt.gameObject.SetActive(!tale); wayAt.anchoredPosition = new Vector2(tale ? -90 : 30, -12); best.rectTransform.anchoredPosition = new Vector2(tale ? 164 : 316, -20); best.fontSize = tale ? 26 : 21; best.color = tale ? White : Dim;
    }
    /// <summary>The name of the giant of this story fight, null for one without a name.</summary>
    string GiantName => InTale && Trial.Of(StoryRun.Chapter).named is var n && n > 0 && Has("giant." + n) ? Said("giant." + n) : null;
    /// <summary>The line under the number of a new round.</summary>
    void Headline()
    {
        int r = Arena.Round; if (saidRound == r) return; saidRound = r; bool great = r % Amounts.GiantEvery == 0 && !(InTale && Trial.Of(StoryRun.Chapter).guard);
        small.text = great ? GiantName is { } name ? Said("fight.named", name) : Said("fight.giant") : InTale ? r == 1 ? Said("fight.first", Numbered(StoryRun.Chapter)) : r == StoryRun.Rounds(StoryRun.Chapter) ? Said("fight.last") : Said("fight.next") : r == 1 ? "" : Said("fight.next");
    }

    readonly Dictionary<Figure, int> counts = new();
    /// <summary>A number in squared figures: its letters are made only when it is another one.</summary>
    void Count(Figure f, int n) { if (counts.TryGetValue(f, out var old) && old == n) return; counts[f] = n; f.Text = n.ToString(); }

    void Call()
    {
        if (Hero.Caller && Hero.CalledAt != callTime) { callTime = Hero.CalledAt; called = Hero.Caller; callHips = called.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips); callFade.alpha = Under(60) ? 0 : 1; var eyes = Eyes(called.Kit, called.Place, 390f / 144); callFace.picture = eyes.from; callFace.part = eyes.part; callFace.SetAllDirty(); callName.text = called.Kit.Ultimate.name; callWho.text = Greatest(called) ?? Called(called) + "   |   Ultimate"; bool rows = callWho.text.Contains("\n"); callName.rectTransform.anchoredPosition = new Vector2(404, rows ? -14 : -34); callWho.rectTransform.anchoredPosition = new Vector2(406, rows ? -91 : -90); }
        float t = Time.unscaledTime - callTime; bool on = called && t < 1.5f; if (call.gameObject.activeSelf != on) call.gameObject.SetActive(on); if (!on) return;
        Fade(callFade, !Under(60), Time.unscaledDeltaTime); float x = t < .16f ? Mathf.Lerp(-880, 0, 1 - Mathf.Pow(1 - t / .16f, 3)) : t < 1.3f ? (t - .16f) * 8 : Mathf.Lerp(10, -880, (t - 1.3f) / .2f); call.anchoredPosition = new Vector2(x - 12, CallLow);
    }

    /// <summary>The banner with her eyes must never hide her ultimate: it stands low, just above the cards, and fades while she, or the place where she will land, is behind it. more: how much earlier, in units.</summary>
    bool Under(float more)
    {
        var cam = Camera.main; if (!cam || !called || !callHips) return false; return At(callHips.position) || called.Leapt >= 0 && At(called.Landing + Vector3.up * .5f);
        bool At(Vector3 p) { var s = cam.WorldToScreenPoint(p) * (PageH / Screen.height); return s.z > 0 && s.x < Screen.safeArea.xMin * PageH / Screen.height + 860 * CallSize + more && s.y - 80 < CallLow + 150 * CallSize + more; }
    }
    /// <summary>Only for checks: how strongly the banner covers this hero now, 0 to 1.</summary>
    public static float Covers(Hero h) => one.call.gameObject.activeSelf && one.called == h && one.Under(0) ? one.callFade.alpha : 0;

    /// <summary>What is on this fighter now, into the list of states.</summary>
    int Read(Fighter f) => f.States(states);
    const float Low = -46, Up = -60;                  // where the signs over a health bar stand: a little above it, with room for the bar of a barrier, or above the bar of a stun

    Bar NewBar()
    {
        var r = Box(over, Vector2.zero, 0, 0, 100, 12); var b = new Bar { at = r, fade = r.gameObject.AddComponent<CanvasGroup>(), trough = Flat(At(r, -1.5f, -1.5f, 103, 15), A(Night, .85f)) }; b.late = Flat(At(r, 0, 0, 100, 12), White); b.life = Flat(At(r, 0, 0, 100, 12), White); b.toll = Segments(r, 0, 0, 100, 12); b.sheen = Sheened(r, 0, 0, 100, 12);
        b.mana = Shaded(Flat(At(r, 0, 14, 100, 4), Sky), Manaful); b.bond = Bond.Lay(r, 0, 0, 100, 12); b.edge = Flat(At(r, -4, -4, 108, 26), White).Line(2); b.edge.enabled = false;          // the hero the player leads has the white edge of the card
        b.dark = Flat(At(r, -1.5f, 14, 103, 11), A(Night, .85f)); b.crush = Flat(At(r, 0, 15.5f, 100, 8), new Color(1, .30f, .75f)); b.dark.enabled = b.crush.enabled = false;          // a crushing blow on its way; magenta stands for nothing else
        Elemental(b, r);          // enemies: the element, at the right end
        b.disc = Flat(At(r, -42, -12, 36, 36), A(Night, .82f)).Round(18); b.sign = Sign(At(r, -37, -7, 26, 26), "warrior", White);          // enemies: the class
        b.ward = Warded(r, 0, -8, 100, 4.5f);          // between the health and the signs over it
        // Crowd control: a white bar of its own above the health, clearly shorter and thinner than that, a star at its end. The dark ground keeps it readable on snow and before fire.
        var c = At(r, 0, -11, 66, 4); b.held = c.gameObject.AddComponent<CanvasGroup>(); Flat(At(c, -2, -2, 70, 8), A(Night, .92f)); b.stun = Flat(At(c, 0, 0, 66, 4), Color.white); Flat(At(c, 69, -13, 22, 22), A(Night, .92f)).Round(11); Draw(At(c, 71.5f, -10.5f, 17, 16.5f), icons, Star, Texts.Dazed); b.signs = Signs(At(r, 0, Low, 170, 32), 32, 5); b.signs.more = false; bars.Add(b); return b;
    }

    /// <summary>Thin bars over the heads; the hero the player leads has a larger one with a white edge, as on the card below. A bar stays with its fighter as long as it is seen.</summary>
    void Bars(Hero leader, float dt)
    {
        var cam = Camera.main; if (!cam) return; float k = PageH / Screen.height; int now = Time.frameCount; bool see = fight.gameObject.activeInHierarchy || open == "play"; if (over.gameObject.activeSelf != see) { over.gameObject.SetActive(see); texts.gameObject.SetActive(see); } if (!see) return;
        foreach (var f in Fighter.All)
        {
            if (!f.Alive || f is Hero { Casting: true }) continue; var h = f as Hero; Bar b = null, idle = null; foreach (var x in bars) if (x.who == f) { b = x; break; } else if (!x.who) idle = x;
            float left = f.StunLeft; bool role = f is Foe { Marked: true }, big_ = f is Foe { Giant: true } && GiantName != null, crushes = f is Foe { Crushing: >= 0 }, want = h || role || big_ || crushes || f.Health < f.maxHealth || left > 0; if (b == null && !want) continue;          // unhurt enemies carry no bar, unless they are stunned or have a class to show
            float up = f.transform.lossyScale.y * 1.62f; var s = cam.WorldToScreenPoint(f.Drawn + Vector3.up * (up + f.Aloft)); if (s.z <= 0 || s.x < -60 || s.x > Screen.width + 60) continue;
            float v = f.Health / f.maxHealth;
            if (b == null)
            {
                b = idle ?? NewBar(); b.who = f; Belongs(b, f); if (big_ && !b.name) b.name = Word(At(b.at, -100, -44, 300, 26), "", 17, White, TextAnchor.MiddleCenter, true); if (b.name) { b.name.enabled = big_; if (big_) b.name.text = GiantName; } b.late.Fill = v; b.toll.Clear(); b.sheen.Clear(); b.ward.Clear(); b.fade.alpha = b.held.alpha = 0; b.held.gameObject.SetActive(false); b.mana.enabled = h; b.edge.enabled = false; b.sign.enabled = b.disc.enabled = role; if (role) { b.sign.part = Cell(Names[(int)((Foe)f).job]); b.sign.SetVerticesDirty(); }
                Shaded(b.life, h ? Healthy : Hostile);          // a deep red, so that the orange of a burn stands out
                b.at.gameObject.SetActive(true);
            }
            Fade(b.fade, want, dt); if (!want && b.fade.alpha <= 0) continue; b.seen = now;
            b.at.anchoredPosition = new Vector2(s.x, s.y) * k; b.at.localScale = Vector3.one * (f == leader ? 1.2f : f is Foe { Giant: true } ? 1.8f : f is Foe { Boss: not Foe.Mini.None } ? 1.3f : h ? .95f : .85f); b.life.Fill = v; Pulse(b); if (b.crush.enabled != crushes) b.dark.enabled = b.crush.enabled = crushes; if (crushes) b.crush.Fill = ((Foe)f).Crushing; b.toll.Show(f, v, dt); b.ward.Show(h, dt); b.sheen.Show(h, dt); b.bond.Show(h, v, dt); b.late.Fill = b.late.Fill < v ? v : Mathf.MoveTowards(b.late.Fill, v, dt * .6f); if (h) { b.mana.Fill = h.Power; if (b.edge.enabled != (h == leader)) b.edge.enabled = h == leader; }
            Gather(f, b.signs, true); if (b.signs.spots.Count > 0) { var sign = b.signs.rectTransform; float y = Mathf.MoveTowards(sign.anchoredPosition.y, left > 0 ? -Up : -Low, dt * 160); if (y != sign.anchoredPosition.y) sign.anchoredPosition = new Vector2(0, y); }
            if (big_) { float y = b.signs.spots.Count > 0 ? 98 : 48; if (b.name.rectTransform.anchoredPosition.y != y) b.name.rectTransform.anchoredPosition = new Vector2(-100, y); }          // above the signs, if there are any
            bool held = b.held.gameObject.activeSelf; if (left <= 0 && !held) continue;
            if (left > 0) { float part = left / f.StunFull; b.stun.Fill = !held || part < b.stun.Fill ? part : Mathf.MoveTowards(b.stun.Fill, part, dt * 5); if (!held) b.held.gameObject.SetActive(true); }          // a new stun fills it up again quickly, but not in a jump
            Fade(b.held, left > 0, dt); if (left <= 0 && b.held.alpha <= 0) b.held.gameObject.SetActive(false);
        }
        foreach (var b in bars) if (b.seen != now && b.at.gameObject.activeSelf) { b.at.gameObject.SetActive(false); b.who = null; }
    }
    static void Fade(CanvasGroup g, bool on, float dt) { float to = on ? 1 : 0; if (g.alpha != to) g.alpha = Mathf.MoveTowards(g.alpha, to, dt * 5); }

    /// <summary>Only for checks: shares of the bar over the head, or of the block below, as they are drawn. -1: not drawn.</summary>
    public static (float burn, float life, float stun) Drawn(Fighter f, bool below = false)
    {
        if (below) { foreach (var b in one.blocks) foreach (var p in b.parts) if (p.who == f) return (p.toll.fire.Wide, p.life.Fill, -1); }
        else foreach (var b in one.bars) if (b.who == f) return (b.toll.fire.Wide, b.life.Fill, b.held.gameObject.activeSelf ? b.stun.Fill : -1);
        return (0, -1, -1);
    }

    /// <summary>Only for checks: the number on this sign in the block of this hero, 0: it is not there.</summary>
    public static int Count(Hero h, Fighter.Mark what) { foreach (var b in one.blocks) if (b.who == h) return b.signs.Count((int)what); return 0; }
}
