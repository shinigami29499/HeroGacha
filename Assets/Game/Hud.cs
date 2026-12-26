using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>Everything on the screen: the seven hero cards (touch = lead this hero, and call the ultimate when it is ready), the leader's skills, round, pause menu, the page of heroes and skills, the end of a game. Built in code; sizes are for a picture 1080 high.</summary>
public class Hud : MonoBehaviour
{
    public Texture icons, faces; static Hud one;

    // The order of Tools/ui.py.
    static readonly string[] Names = "warrior knight assassin mage ranger healer supporter melee range support pause play again heroes back auto speed skull stick fist dome step dragon hammer taunt wall fangs vanish hunt ball burn rain arrow leap eye storm light heart aura rebirth spark song inner bless health power guard pace reach lock".Split(' ');
    static readonly Color Red = new(.88f, .12f, .15f), Deep = new(.42f, .03f, .08f), Bone = new(.96f, .92f, .86f), Dim = new(.66f, .60f, .60f), Ink = new(.055f, .035f, .055f, .90f), Fire = new(1, .66f, .20f), Leaf = new(.46f, .84f, .30f);
    /// <summary>One colour a main class.</summary>
    static Color Tint(Role r) => r switch { Role.Melee => new(.93f, .24f, .20f), Role.Range => new(1, .64f, .18f), _ => new(.24f, .80f, .66f) };

    static Rect Cell(string name) { int i = name == "" ? 63 : Array.IndexOf(Names, name); if (i < 0) i = 63; const float e = .004f; var r = new Rect(i % 8 / 8f, 1 - (i / 8 + 1) / 8f, 1 / 8f, 1 / 8f); return i == 63 ? new Rect(r.center, Vector2.zero) : new Rect(r.x + e, r.y + e, r.width - 2 * e, r.height - 2 * e); }
    static Rect Face(Job j) { int i = (int)j; return new Rect(i % 4 / 4f, i < 4 ? .5f : 0, .25f, .5f); }

    // ---------------------------------------------------------------- building blocks

    Font font;
    static RectTransform Box(Transform on, Vector2 anchor, float x, float y, float w, float h, Vector2? pivot = null)
    {
        var r = (RectTransform)new GameObject("Box", typeof(RectTransform)).transform; r.SetParent(on, false); r.anchorMin = r.anchorMax = anchor; r.pivot = pivot ?? new Vector2(.5f, .5f); r.sizeDelta = new Vector2(w, h); r.anchoredPosition = new Vector2(x, y); return r;
    }
    static RectTransform Whole(Transform on, string name) { var r = (RectTransform)new GameObject(name, typeof(RectTransform)).transform; r.SetParent(on, false); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; return r; }
    Slab Plate(RectTransform r, Color c, float skew = 0, string sign = "", bool touch = false) { var s = r.gameObject.AddComponent<Slab>(); s.picture = icons; s.part = Cell(sign); s.color = c; s.skew = skew; s.raycastTarget = touch; return s; }
    Slab Plate(Transform on, float x, float y, float w, float h, Color c, float skew = 0, string sign = "") => Plate(Box(on, new Vector2(.5f, .5f), x, y, w, h), c, skew, sign);
    Text Word(Transform on, float x, float y, float w, float h, string text, int size, Color c, TextAnchor side = TextAnchor.MiddleCenter, bool bold = true)
    {
        var t = Box(on, new Vector2(.5f, .5f), x, y, w, h).gameObject.AddComponent<Text>(); t.font = font; t.fontSize = size; t.fontStyle = bold ? FontStyle.BoldAndItalic : FontStyle.Normal; t.color = c; t.alignment = side; t.text = text; t.raycastTarget = false; t.horizontalOverflow = bold ? HorizontalWrapMode.Overflow : HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; return t;
    }
    static void OnTap(Component c, Action act) { foreach (var g in c.GetComponents<Graphic>()) g.raycastTarget = true; c.gameObject.AddComponent<Tap>().act = act; }
    Canvas Sheet(string name, int order)
    {
        var go = new GameObject(name); go.transform.SetParent(transform, false); var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order;
        var s = go.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; return c;
    }
    /// <summary>The part of the glass without camera hole and round corners.</summary>
    static RectTransform Safe(Canvas c) { var r = Whole(c.transform, "Safe"); var a = Screen.safeArea; r.anchorMin = new Vector2(a.xMin / Screen.width, a.yMin / Screen.height); r.anchorMax = new Vector2(a.xMax / Screen.width, a.yMax / Screen.height); return r; }

    // ---------------------------------------------------------------- the fight

    class Card { public RectTransform at; public Slab edge, face, dark, life, late, power, glow; public Text ready; public Hero who; public float lift; }
    class Icon { public Slab plate, full, sign; public Text wait, name; public string shown = ""; }
    class Bar { public RectTransform at; public Slab back, life, late, power, sign; public Fighter who; }

    readonly List<Card> cards = new(); readonly List<Icon> skills = new(); readonly List<Bar> bars = new(); readonly Dictionary<Text, int> numbers = new();
    RectTransform fight, over, menu, page, end, call; Text round, left, best, big, small, callName, callWho, endRound, endBest; Slab callFace, auto_, speed_, flash; Text speedWord;
    float callTime, ended; Hero shownLeader; Hero called;

    void Awake()
    {
        one = this; font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); Hero.Auto = PlayerPrefs.GetInt("auto", 0) == 1; Fx.Speed = PlayerPrefs.GetInt("speed", 1);
        if (!EventSystem.current) new GameObject("Touch", typeof(EventSystem), typeof(InputSystemUIInputModule));
        over = (RectTransform)Sheet("Bars", 1).transform; var main = Sheet("Fight", 2); main.gameObject.AddComponent<GraphicRaycaster>(); fight = Safe(main); var top = Sheet("Pages", 3); top.gameObject.AddComponent<GraphicRaycaster>(); pages = top.transform;
        Stick_(); Top();
    }
    Transform pages;

    void Stick_()
    {
        var r = Whole(fight, "Stick"); r.anchorMax = new Vector2(.42f, .80f); var pad = r.gameObject.AddComponent<Pad>(); Plate(r, Color.clear, 0, "", true);
        pad.ring = Box(r, new Vector2(.5f, .5f), 0, 0, 280, 280); Plate(pad.ring, new Color(1, 1, 1, .55f), 0, "stick").part = Cell("stick"); pad.knob = Box(pad.ring, new Vector2(.5f, .5f), 0, 0, 120, 120); Plate(pad.knob, new Color(1, 1, 1, .9f), 0, "light"); pad.ring.gameObject.SetActive(false);
    }

    void Top()
    {
        var a = Box(fight, new Vector2(0, 1), 40, -34, 380, 92, new Vector2(0, 1)); Plate(a, Ink, 26); Plate(a, -184, 0, 10, 92, Red, 26);
        round = Word(a, 8, 14, 330, 50, "Round 1", 44, Bone, TextAnchor.MiddleLeft); left = Word(a, 0, -25, 330, 30, "", 24, Dim, TextAnchor.MiddleLeft); best = Word(a, -6, -25, 320, 30, "", 24, Dim, TextAnchor.MiddleRight);
        Slab Button(int i, string sign, Action act) { var r = Box(fight, new Vector2(1, 1), -40 - i * 112, -34, 98, 92, new Vector2(1, 1)); var p = Plate(r, Ink, 20, "", true); OnTap(p, act); return Plate(r, 0, 0, 58, 58, Bone, 0, sign); }
        Button(0, "pause", () => Open("pause")); auto_ = Button(1, "auto", () => SetAuto(!Hero.Auto)); speed_ = Button(2, "speed", () => { Fx.Speed = Fx.Speed > 1 ? 1 : 2; PlayerPrefs.SetInt("speed", (int)Fx.Speed); });
        big = Word(fight, 0, 356, 1000, 130, "", 118, Bone); small = Word(fight, 0, 278, 1000, 50, "", 36, Fire); foreach (var t in new[] { big, small }) { var o = t.gameObject.AddComponent<Outline>(); o.effectColor = Ink; o.effectDistance = new Vector2(4, -4); }
        // Who calls the ultimate: a strip that shoots in from the left.
        call = Box(fight, new Vector2(0, .5f), 0, 120, 640, 150, new Vector2(0, .5f)); Plate(call, Ink, 60).Foot(Deep); Plate(call, 316, 0, 12, 150, Red, 60); callFace = Plate(call, -190, 0, 188, 150, Color.white, 60); callFace.picture = faces;
        callName = Word(call, 96, 20, 360, 60, "", 46, Bone, TextAnchor.MiddleLeft); callWho = Word(call, 80, -34, 360, 40, "", 28, Fire, TextAnchor.MiddleLeft); call.gameObject.SetActive(false);
    }

    /// <summary>Seven cards along the lower edge, the leader's skills to the right of them.</summary>
    void Cards()
    {
        for (int i = 0; i < Hero.Team.Count; i++)
        {
            var h = Hero.Team[i]; var c = new Card { who = h }; cards.Add(c); const float w = 126, high = 158; c.at = Box(fight, new Vector2(.5f, 0), -212 + (i - 3) * (w + 12), 26, w, high, new Vector2(.5f, 0));
            c.glow = Plate(c.at, 0, 0, w + 26, high + 26, Fire, 22); c.edge = Plate(c.at, 0, 0, w + 8, high + 8, Dim, 20); var back = Plate(c.at, 0, 0, w, high, Tint(h.Kit.role) * .55f, 18); back.color = Color.Lerp(Ink, Tint(h.Kit.role), .42f); back.Foot(new Color(.10f, .05f, .08f));
            c.face = Plate(c.at, 0, 0, w, high, Color.white, 18); c.face.picture = faces; c.face.part = Face(h.job); c.dark = Plate(c.at, 0, 0, w, high, new Color(.03f, .01f, .03f, .72f), 18); c.dark.up = true;
            Plate(c.at, -6, -high / 2 + 17, w, 34, Ink, 4); c.late = Plate(c.at, -8, -high / 2 + 23, w - 12, 11, new Color(1, .85f, .6f), 1.3f); c.life = Plate(c.at, -8, -high / 2 + 23, w - 12, 11, Leaf, 1.3f); c.power = Plate(c.at, -9, -high / 2 + 9, w - 12, 7, Fire, 1);
            Plate(c.at, -w / 2 + 25, high / 2 - 20, 44, 40, Ink, 5); Plate(c.at, -w / 2 + 26, high / 2 - 20, 32, 32, Tint(h.Kit.role), 0, h.Kit.Name.ToLower()); c.ready = Word(c.at, 0, -28, w, 34, "READY", 27, Bone); var o = c.ready.gameObject.AddComponent<Outline>(); o.effectColor = Deep; o.effectDistance = new Vector2(3, -3);
            var hit = Box(c.at, new Vector2(.5f, .5f), 0, 0, w + 10, high + 30); Plate(hit, Color.clear, 18, "", true); hit.gameObject.AddComponent<Tap>().act = () => Choose(h);
        }
        for (int i = 0; i < 4; i++)
        {
            bool great = i == 3; float s = great ? 168 : 104; var r = Box(fight, new Vector2(1, 0), great ? -44 : -238 - (2 - i) * 118, great ? 30 : 52, s, s, new Vector2(1, 0)); var k = new Icon(); skills.Add(k); int n = i;
            r.sizeDelta = new Vector2(s + 8, s + 8); k.plate = Plate(r, new Color(.52f, .42f, .42f, .9f), s * .165f, "", true); Plate(r, 0, 0, s, s, new Color(.10f, .06f, .09f, 1), s * .16f); k.full = Plate(r, 0, 0, s, s, Red, s * .16f).Foot(Deep); k.full.up = true; k.sign = Plate(r, 0, great ? 10 : 6, s * .60f, s * .60f, Bone);
            k.wait = Word(r, 0, great ? 10 : 6, s, s, "", great ? 60 : 46, Bone); var o = k.wait.gameObject.AddComponent<Outline>(); o.effectColor = Ink; o.effectDistance = new Vector2(3, -3); k.name = Word(r, 0, -s / 2 - 13, s, 24, "", 19, Bone); k.name.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(2, -2);
            OnTap(k.plate, () => { if (n == 3 && Hero.One && Hero.One.Ready) Hero.One.Ask(); else Open("heroes"); });
        }
    }

    public static void SetAuto(bool on) { Hero.Auto = on; PlayerPrefs.SetInt("auto", on ? 1 : 0); }

    /// <summary>A card was touched: this hero leads now; is the ultimate ready, it is called.</summary>
    public static void Choose(Hero h) { if (!h || !h.Alive) return; Hero.One = h; if (h.Ready) h.Ask(); }

    /// <summary>The back key: into the menu, out of a page.</summary>
    public static void Back() { if (!one || one.end && one.end.gameObject.activeSelf) return; Open(Fx.Paused ? one.page && one.page.gameObject.activeSelf ? "pause" : "" : "pause"); }

    /// <summary>Shows a page: "pause", "heroes", "end" or none.</summary>
    public static void Open(string what)
    {
        if (!one) return; var h = one; if (what == "pause" && !h.menu) h.Menu(); if (what == "heroes" && !h.page) h.Page(); if (what == "end" && !h.end) h.End();
        if (what == "heroes") h.Read(Hero.One ? Hero.One.job : Job.Warrior);
        if (h.menu) h.menu.gameObject.SetActive(what == "pause"); if (h.page) h.page.gameObject.SetActive(what == "heroes"); if (h.end) h.end.gameObject.SetActive(what == "end");
        Fx.Paused = what is "pause" or "heroes"; h.fight.gameObject.SetActive(what == "");
    }

    void Update()
    {
        if (Hero.Team.Count == 0) return; if (cards.Count == 0) Cards();
        float dt = Time.unscaledDeltaTime, beat = .5f + .5f * Mathf.Sin(Time.unscaledTime * 7); var one_ = Hero.One; if (!one_) return;
        if (fight.gameObject.activeSelf)
        {
            Say(round, Mathf.Max(1, Arena.Round), "Round "); Say(left, Foe.Left + Arena.Coming, "Enemies "); Say(best, Arena.Best, "Best "); auto_.color = Hero.Auto ? Fire : Dim; speed_.color = Fx.Speed > 1 ? Fire : Dim;
            foreach (var c in cards) Live(c, c.who == one_, beat, dt);
            Skills(one_, beat);
            float since = Time.unscaledTime - Arena.Began; bool say = since < 1.6f; big.gameObject.SetActive(say); small.gameObject.SetActive(say);
            if (say) { Say(big, Arena.Round, "Round "); float a = Mathf.Min(since * 6, 1) * Mathf.Min(1, (1.6f - since) * 4); big.color = new Color(Bone.r, Bone.g, Bone.b, a); small.color = new Color(Fire.r, Fire.g, Fire.b, a); small.text = Arena.Round % 5 == 0 ? "A giant is coming" : Arena.Round == 1 ? "Endless fight" : "Stronger enemies"; big.transform.localScale = Vector3.one * (1 + .5f * Mathf.Pow(1 - Mathf.Min(1, since * 5), 2)); }
            Call();
        }
        Bars(one_, dt);
        // First the last fall is seen.
        if (Hero.Beaten) { ended += dt; if (ended > 2 && (!end || !end.gameObject.activeSelf)) { Open("end"); endRound.text = "Round " + Arena.Round; endBest.text = Arena.Round >= Arena.Best ? "Your best so far" : "Best: round " + Arena.Best; } } else ended = 0;
    }

    /// <summary>Changes a text only if the number is another one.</summary>
    void Say(Text t, int n, string before) { if (numbers.TryGetValue(t, out var old) && old == n) return; numbers[t] = n; t.text = before + n; }

    void Live(Card c, bool leads, float beat, float dt)
    {
        var h = c.who; bool ready = h.Ready && !h.Casting; float life = h.Health / h.maxHealth; c.life.Fill = life; c.late.Fill = c.late.Fill < life ? life : Mathf.MoveTowards(c.late.Fill, life, dt * .5f); c.life.color = life < .3f ? Red : Leaf; c.power.Fill = h.Power;
        c.lift = Mathf.Lerp(c.lift, (leads ? 14 : 0) + (ready ? 8 : 0), 1 - Mathf.Exp(-14 * dt)); var p = c.at.anchoredPosition; if (Mathf.Abs(p.y - 26 - c.lift) > .2f) c.at.anchoredPosition = new Vector2(p.x, 26 + c.lift);
        c.edge.color = leads ? Bone : new Color(.35f, .28f, .30f, .9f); c.glow.enabled = ready; if (ready) c.glow.color = new Color(1, .45f + .25f * beat, .15f, .55f + .45f * beat); c.ready.enabled = ready; c.dark.Fill = h.Alive ? 0 : 1; c.face.color = h.Alive ? Color.white : new Color(.55f, .5f, .55f);
    }

    void Skills(Hero h, float beat)
    {
        if (h != shownLeader) { shownLeader = h; for (int i = 0; i < 4; i++) { var s = h.Kit.skills[i]; skills[i].sign.part = Cell(s.icon); skills[i].sign.SetVerticesDirty(); skills[i].name.text = s.name; } }
        for (int i = 0; i < 4; i++)
        {
            var k = skills[i]; float full = i == 1 ? 1 - h.Wait / h.Kit.rest : i == 3 ? h.Power : i == 0 && h.job == Job.Warrior ? h.Stacks / (float)Hero.Most : 1; bool on = full >= 1 || i == 0; string wait = i == 1 && h.Wait > 0 ? Mathf.CeilToInt(h.Wait).ToString() : i == 3 && !on ? Mathf.FloorToInt(full * 100) + "%" : "";
            k.full.Fill = full; k.full.color = i == 3 && on ? Color.Lerp(Red, Fire, beat * .8f) : i == 3 || i == 1 ? Red : i == 0 ? new Color(.70f, .22f, .16f) : new Color(.34f, .25f, .27f); k.sign.color = new Color(1, .96f, .9f, wait == "" ? 1 : .28f); if (k.shown != wait) { k.shown = wait; k.wait.text = wait; }
        }
    }

    void Call()
    {
        if (Hero.Caller && Hero.CalledAt != callTime) { callTime = Hero.CalledAt; called = Hero.Caller; callFace.part = Face(called.job); callFace.SetVerticesDirty(); callName.text = called.Kit.skills[3].name; callWho.text = called.Kit.Name; }
        float t = Time.unscaledTime - callTime; bool on = called && t < 1.5f; if (call.gameObject.activeSelf != on) call.gameObject.SetActive(on); if (!on) return;
        float x = t < .16f ? Mathf.Lerp(-720, 30, 1 - Mathf.Pow(1 - t / .16f, 3)) : t < 1.3f ? 30 + (t - .16f) * 12 : Mathf.Lerp(44, -720, (t - 1.3f) / .2f); call.anchoredPosition = new Vector2(x, 120);
    }

    /// <summary>Small bars over the heads.</summary>
    void Bars(Hero leader, float dt)
    {
        var cam = Camera.main; if (!cam) return; float k = 1080f / Screen.height; int n = 0; bool see = fight.gameObject.activeSelf; if (over.gameObject.activeSelf != see) over.gameObject.SetActive(see); if (!see) return;
        foreach (var f in Fighter.All)
        {
            if (!f.Alive || f is Hero { Casting: true }) continue; var h = f as Hero; float up = f.transform.lossyScale.y * 1.62f; var s = cam.WorldToScreenPoint(f.transform.position + Vector3.up * up); if (s.z <= 0 || s.x < -60 || s.x > Screen.width + 60) continue; if (!h && f.Health >= f.maxHealth) continue;
            if (n == bars.Count) { var r = Box(over, Vector2.zero, 0, 0, 96, 12); bars.Add(new Bar { at = r, back = Plate(r, Ink, 4), late = Plate(r, 0, 0, 92, 8, new Color(1, .85f, .6f), 3), life = Plate(r, 0, 0, 92, 8, Leaf, 3), power = Plate(r, 0, -8, 92, 3, Fire, 1), sign = Plate(r, -62, 0, 30, 30, Color.white) }); }
            var b = bars[n++]; if (!b.at.gameObject.activeSelf) b.at.gameObject.SetActive(true); float v = f.Health / f.maxHealth; if (b.who != f) { b.who = f; b.late.Fill = v; if (h) { b.sign.part = Cell(h.Kit.Name.ToLower()); b.sign.SetVerticesDirty(); } }
            b.at.anchoredPosition = new Vector2(s.x, s.y) * k; b.at.localScale = Vector3.one * (f == leader ? 1.25f : f is Foe { Giant: true } ? 1.8f : h ? .95f : .75f); b.life.Fill = v; b.late.Fill = b.late.Fill < v ? v : Mathf.MoveTowards(b.late.Fill, v, dt * .6f); b.life.color = h ? v < .3f ? Fire : Leaf : Red; b.sign.enabled = h; b.power.enabled = h; if (h) { b.power.Fill = h.Power; b.sign.color = h == leader ? Bone : Tint(h.Kit.role); }
        }
        for (; n < bars.Count; n++) if (bars[n].at.gameObject.activeSelf) { bars[n].at.gameObject.SetActive(false); bars[n].who = null; }
    }

    // ---------------------------------------------------------------- pages

    RectTransform Paper(string name, float dark) { var r = Whole(pages, name); Plate(r, new Color(.04f, .02f, .04f, dark), 0, "", true); return r; }

    /// <summary>A wide slanted button with a sign.</summary>
    void Wide(Transform on, float x, float y, string sign, string text, bool main, Action act)
    {
        var r = Box(on, new Vector2(.5f, .5f), x, y, 530, 110); var p = Plate(r, main ? Fire : new Color(.42f, .34f, .36f, 1), 36, "", true); OnTap(p, act); var q = Plate(r, 0, 0, 520, 100, main ? Red : new Color(.09f, .05f, .08f, 1), 34); if (main) q.Foot(Deep);
        Plate(r, -190, 0, 56, 56, Bone, 0, sign); Word(r, 40, 0, 360, 80, text, 40, Bone, TextAnchor.MiddleLeft);
    }

    void Menu()
    {
        menu = Paper("Pause", .78f); Plate(menu, -40, 258, 640, 8, Red, 4); Word(menu, 0, 330, 900, 120, "Paused", 96, Bone);
        Wide(menu, 20, 140, "play", "Resume", true, () => Open("")); Wide(menu, 0, 10, "heroes", "Heroes and skills", false, () => Open("heroes")); Wide(menu, -20, -120, "again", "Start again", false, Again);
    }

    static void Again() { Fx.Paused = false; Arena.Restart(); }

    void End()
    {
        end = Paper("End", .72f); Plate(end, -40, 188, 720, 8, Red, 4); Word(end, 0, 262, 1000, 120, "Defeated", 104, Bone); endRound = Word(end, 0, 112, 900, 90, "", 72, Fire); endBest = Word(end, 0, 40, 900, 50, "", 34, Dim);
        Wide(end, 10, -90, "again", "Fight again", true, Again);
    }

    readonly List<(Job job, Slab edge)> list = new(); Slab pageFace, pageSign; Text pageName, pageRole, pageAbout; readonly List<(Slab plate, Slab sign, Text name, Text tag, Text text)> rows = new(); readonly List<(Slab fill, Text number)> marks = new();

    /// <summary>All heroes by main class on the left, the chosen one in the middle, the four skills on the right.</summary>
    void Page()
    {
        page = Paper("Heroes", .93f); var back = Box(page, new Vector2(0, 1), 50, -34, 98, 92, new Vector2(0, 1)); OnTap(Plate(back, Ink, 20), () => Open("pause")); Plate(back, 0, 0, 54, 54, Bone, 0, "back"); var head = Box(page, new Vector2(0, 1), 180, -34, 600, 92, new Vector2(0, 1)); Word(head, 0, 0, 600, 92, "Heroes and skills", 50, Bone, TextAnchor.MiddleLeft);
        var body = Box(page, new Vector2(.5f, .5f), 0, -40, 1800, 900); float y = 350;
        foreach (Role role in Enum.GetValues(typeof(Role)))
        {
            Plate(body, -845, y, 40, 40, Tint(role), 0, role.ToString().ToLower()); Word(body, -640, y, 340, 44, role.ToString(), 32, Tint(role), TextAnchor.MiddleLeft); y -= 118; int x = 0;
            foreach (Job j in Enum.GetValues(typeof(Job))) if (Kit.Of(j).role == role)
                {
                    var r = Box(body, new Vector2(.5f, .5f), -800 + x++ * 146, y, 128, 160); var e = Plate(r, 0, 0, 136, 168, Dim, 20); Plate(r, 0, 0, 128, 160, Color.Lerp(Ink, Tint(role), .42f), 19).Foot(new Color(.10f, .05f, .08f)); var f = Plate(r, Color.white, 19, "", true); f.picture = faces; f.part = Face(j); list.Add((j, e)); f.transform.SetAsLastSibling(); var face = Plate(r, 0, 0, 128, 160, Color.white, 19); face.picture = faces; face.part = Face(j); f.color = Color.clear;
                    Plate(r, -4, -64, 128, 32, Ink, 4); Word(r, -4, -64, 128, 32, Kit.Of(j).Name, 21, Bone); OnTap(f, () => Read(j));
                }
            y -= 142;
        }
        // The chosen one.
        var mid = Box(body, new Vector2(.5f, .5f), -120, 0, 470, 860); Plate(mid, new Color(.12f, .06f, .09f, 1), 0).Foot(new Color(.30f, .05f, .08f)); pageFace = Plate(mid, 0, 150, 440, 550, Color.white); pageFace.picture = faces; Plate(mid, 0, -95, 470, 120, new Color(.055f, .035f, .055f), 0);
        pageSign = Plate(mid, -180, -84, 70, 70, Bone); pageName = Word(mid, 40, -68, 340, 60, "", 52, Bone, TextAnchor.MiddleLeft); pageRole = Word(mid, 40, -116, 340, 40, "", 26, Fire, TextAnchor.MiddleLeft); pageAbout = Word(mid, 0, -186, 420, 60, "", 24, Dim, TextAnchor.MiddleLeft, false);
        string[] what = { "Health", "Power", "Guard", "Speed", "Reach" }, sign = { "health", "power", "guard", "pace", "reach" };
        for (int i = 0; i < 5; i++) { float at = -240 - i * 40; Plate(mid, -204, at, 28, 28, Bone, 0, sign[i]); Word(mid, -120, at, 120, 30, what[i], 22, Bone, TextAnchor.MiddleLeft, false); Plate(mid, 72, at, 264, 14, new Color(0, 0, 0, .6f), 5); marks.Add((Plate(mid, 72, at, 264, 14, Fire, 5), null)); }
        for (int i = 0; i < 4; i++)
        {
            var r = Box(body, new Vector2(.5f, .5f), 520, 326 - i * 217, 740, 200); Plate(r, new Color(.12f, .06f, .09f, .95f), 0); Plate(r, -365, 0, 10, 200, i == 3 ? Fire : Red); var p = Plate(r, -282, 0, 116, 116, i == 3 ? Fire : Red, 18).Foot(Deep); var s = Plate(r, -282, 0, 74, 74, Bone);
            rows.Add((p, s, Word(r, 70, 62, 540, 44, "", 34, Bone, TextAnchor.MiddleLeft), Word(r, 70, 62, 540, 44, "", 24, Fire, TextAnchor.MiddleRight), Word(r, 70, -24, 540, 110, "", 25, new Color(.86f, .81f, .79f), TextAnchor.UpperLeft, false)));
        }
    }

    void Read(Job j)
    {
        var k = Kit.Of(j); foreach (var (job, edge) in list) edge.color = job == j ? Bone : new Color(.35f, .28f, .30f, .9f);
        pageFace.part = Face(j); pageFace.SetVerticesDirty(); pageSign.part = Cell(k.Name.ToLower()); pageSign.color = Tint(k.role); pageSign.SetVerticesDirty(); pageName.text = k.Name; pageRole.text = k.role.ToString(); pageRole.color = Tint(k.role); pageAbout.text = k.about;
        float[] v = { k.health / 210, k.might / k.interval / 1.75f, (1 - k.soak) * 1.2f + k.evade * .9f + .08f, (k.pace - 4) / 2.8f, k.reach / 6.6f }; for (int i = 0; i < 5; i++) marks[i].fill.Fill = Mathf.Clamp(v[i], .06f, 1);
        for (int i = 0; i < 4; i++) { var s = k.skills[i]; rows[i].sign.part = Cell(s.icon); rows[i].sign.SetVerticesDirty(); rows[i].name.text = s.name; rows[i].tag.text = s.tag; rows[i].text.text = s.text; }
    }
}
