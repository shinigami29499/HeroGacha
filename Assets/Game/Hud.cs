using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

/// <summary>Everything on the screen: a block for each of the five heroes (picture = lead this hero, health, mana, the skill and the ultimate to touch), round, pause menu, the page of the hero, the end of a game. Built in code from the painted sheets of Tools/ui.py; sizes are for a picture 1080 high.</summary>
public class Hud : MonoBehaviour
{
    public Texture icons, frames, faces, skills; public Font heavy, plain; static Hud one;

    // The order of Tools/ui.py.
    static readonly string[] Names = "warrior knight assassin mage ranger healer supporter melee range support pause play again heroes back auto speed skull stick fist dome step dragon hammer taunt wall fangs vanish hunt ball burn rain arrow leap eye storm light heart aura rebirth spark song inner bless health power guard pace reach lock".Split(' ');
    static readonly Color Bone = new(.98f, .94f, .86f), Dim = new(.74f, .66f, .60f), Ink = new(.06f, .03f, .05f, 1), Fire = new(1, .72f, .30f), Leaf = new(.60f, 1, .45f), Sea = new(.55f, .82f, 1), Clear = new(1, 1, 1, 0);
    enum Kind { Dark = 0, Lit = 1, Red = 2, Frame = 3, LitFrame = 4, Glow = 6, Ember = 7, Ring = 8, Knob = 9, Line = 10 }
    enum Fill { Trough, Health, Low, Mana, Light, Fire }

    static Rect Cell(string name) { int i = name == "" ? 63 : Array.IndexOf(Names, name); if (i < 0) i = 63; var r = new Rect(i % 8 / 8f, 1 - (i / 8 + 1) / 8f, 1 / 8f, 1 / 8f); return i == 63 ? new Rect(r.center, Vector2.zero) : r; }
    static Rect Field(int i) { const float e = .0008f; return new Rect(i % 4 / 4f + e, 1 - (i / 4 + 1) / 4f + e, .25f - 2 * e, .25f - 2 * e); }
    static Rect Face(int i) => new(i % 4 / 4f, i % 8 < 4 ? .5f : 0, .25f, .5f);
    static Rect Art(int i) { const float e = .004f; return new Rect(i % 2 / 2f + e, (i < 2 ? .5f : 0) + e, .5f - 2 * e, .5f - 2 * e); }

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
    Slab Flat(RectTransform r, Color c) => Draw(r, icons, Cell(""), c);
    Slab Sign(RectTransform r, string name) => Draw(r, icons, Cell(name), Color.white);
    /// <summary>A painted plate. edge: width of its frame on the screen.</summary>
    Slab Plate(RectTransform r, Kind kind, float edge = 0) { var s = Draw(r, frames, Field((int)kind), Color.white); s.edge = edge; s.cut = kind == Kind.Glow ? .19f : .135f; return s; }
    Slab Strip(RectTransform r, Fill fill) { return Draw(r, frames, Strip_(fill), Color.white); }
    Text Word(RectTransform r, string text, int size, Color c, TextAnchor side = TextAnchor.MiddleCenter, bool thick = true, bool line = true)
    {
        var t = r.gameObject.AddComponent<Text>(); t.font = thick ? heavy : plain; t.fontSize = size; t.color = c; t.alignment = side; t.text = text; t.raycastTarget = false; t.horizontalOverflow = thick ? HorizontalWrapMode.Overflow : HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.lineSpacing = 1.05f;
        if (line) { var o = r.gameObject.AddComponent<Outline>(); o.effectColor = new Color(.05f, .02f, .03f, .9f); o.effectDistance = size > 60 ? new Vector2(3, -3) : new Vector2(1.6f, -1.6f); } return t;
    }
    static void OnTap(Graphic g, Action act) { g.raycastTarget = true; g.gameObject.AddComponent<Tap>().act = act; }
    Canvas Sheet(string name, int order)
    {
        var go = new GameObject(name); go.transform.SetParent(transform, false); var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order;
        var s = go.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; return c;
    }
    /// <summary>The part of the glass without camera hole and round corners.</summary>
    static RectTransform Safe(Canvas c) { var r = Whole(c.transform, "Safe"); var a = Screen.safeArea; r.anchorMin = new Vector2(a.xMin / Screen.width, a.yMin / Screen.height); r.anchorMax = new Vector2(a.xMax / Screen.width, a.yMax / Screen.height); return r; }

    readonly Dictionary<string, RectTransform> places = new();
    /// <summary>Only for checks: where a button is on the glass.</summary>
    public static Vector2 Where(string name) => one.places.TryGetValue(name, out var r) ? (Vector2)r.TransformPoint(r.rect.center) : new Vector2(-1, -1);

    // ---------------------------------------------------------------- the fight

    /// <summary>One skill in a block: its picture, dark as long as it waits.</summary>
    class Slot { public Slab art, dark, frame, glow; public Text wait; public string shown = ""; public bool ready = true; }
    class Block { public Hero who; public RectTransform at; public Slab plate, face, life, late, mana, veil; public Text health, magic, fallen; public Slot skill, great; public bool leads; public int hp = -1, mp = -1; }
    class Bar { public RectTransform at; public Slab life, late, mana; public Text number; public Fighter who; }
    class Rising { public RectTransform at; public Text word; public float age = 9; public Vector3 from; }

    RectTransform row; readonly List<Block> blocks = new(); readonly List<Bar> bars = new(); readonly List<Rising> risers = new(); readonly Dictionary<Text, int> numbers = new();
    RectTransform fight, over, menu, page, end, call; Transform pages; Text round, left, best, big, small, callName, callWho, endRound, endBest; Slab callFace, auto_, speed_; float callTime, ended, tally; Hero called;

    void Awake()
    {
        one = this; Hero.Auto = PlayerPrefs.GetInt("auto", 0) == 1; Fx.Speed = PlayerPrefs.GetInt("speed", 1);
        if (!EventSystem.current) new GameObject("Touch", typeof(EventSystem), typeof(InputSystemUIInputModule));
        over = (RectTransform)Sheet("Bars", 1).transform; var main = Sheet("Fight", 2); main.gameObject.AddComponent<GraphicRaycaster>(); fight = Safe(main); var top = Sheet("Pages", 3); top.gameObject.AddComponent<GraphicRaycaster>(); pages = top.transform;
        Stick(); Top();
    }

    void Stick()
    {
        var r = Whole(fight, "Stick"); r.anchorMax = new Vector2(.42f, .80f); var pad = r.gameObject.AddComponent<Pad>(); Flat(r, Clear).raycastTarget = true;
        pad.ring = Box(r, Mid, 0, 0, 290, 290); Plate(pad.ring, Kind.Ring).color = new Color(1, 1, 1, .85f); pad.knob = Box(pad.ring, Mid, 0, 0, 130, 130); Plate(pad.knob, Kind.Knob); pad.ring.gameObject.SetActive(false);
    }

    void Top()
    {
        var a = At(fight, 28, 24, 372, 104); Plate(a, Kind.Dark, 34); round = Word(At(a, 28, 16, 300, 44), "Round 1", 40, Bone, TextAnchor.MiddleLeft); left = Word(At(a, 28, 60, 200, 28), "", 23, Fire, TextAnchor.MiddleLeft); best = Word(At(a, 144, 60, 200, 28), "", 23, Dim, TextAnchor.MiddleRight);
        Slab Button(int i, string sign, string name, Action act) { var r = Box(fight, Vector2.one, -28 - i * 112, -24, 104, 104, Vector2.one); places[name] = r; OnTap(Plate(r, Kind.Dark, 34), act); return Sign(Box(r, Mid, 0, 0, 72, 72), sign); }
        Button(0, "pause", "pause", () => Open("pause")); auto_ = Button(1, "auto", "auto", () => SetAuto(!Hero.Auto)); speed_ = Button(2, "speed", "speed", () => { Fx.Speed = Fx.Speed > 1 ? 1 : 2; PlayerPrefs.SetInt("speed", (int)Fx.Speed); });
        big = Word(Box(fight, Mid, 0, 404, 1000, 110), "", 92, Bone); small = Word(Box(fight, Mid, 0, 338, 1000, 44), "", 32, Fire);
        // Who calls the ultimate: a plate that shoots in from the left.
        call = Box(fight, new Vector2(0, .5f), 0, 130, 600, 164, new Vector2(0, .5f)); Plate(call, Kind.Red, 40); Plate(At(call, 14, 14, 150, 136), Kind.Ember); callFace = Draw(At(call, 14, 14, 150, 136), faces, Face(0), Color.white); Plate(At(call, 8, 8, 162, 148), Kind.LitFrame, 22);
        callName = Word(At(call, 192, 34, 380, 56), "", 46, Bone, TextAnchor.MiddleLeft); callWho = Word(At(call, 192, 92, 380, 36), "", 28, Fire, TextAnchor.MiddleLeft); call.gameObject.SetActive(false);
    }

    /// <summary>Five blocks along the lower edge. Each holds all that belongs to one hero.</summary>
    void Blocks()
    {
        const float w = 350, high = 184, gap = 12; int n = Hero.Team.Count; var row = Box(fight, new Vector2(.5f, 0), 0, 14, n * w + (n - 1) * gap, high, new Vector2(.5f, 0)); this.row = row;
        for (int i = 0; i < n; i++)
        {
            var h = Hero.Team[i]; var b = new Block { who = h }; blocks.Add(b); b.at = At(row, i * (w + gap), 0, w, high); b.plate = Plate(b.at, Kind.Dark, 34);
            var face = At(b.at, 13, 13, 124, 158); places["face" + i] = face; Plate(face, Kind.Ember); b.face = Draw(At(face, 0, 0, 124, 158), faces, Cut(Face(i), 124f / 158), Color.white); var tag = At(face, 0, 122, 124, 36); Flat(tag, new Color(.05f, .02f, .03f, .72f)); Word(At(tag, 0, 0, 124, 36), $"Lin  {i + 1}", 25, Bone); Plate(At(b.at, 9, 9, 132, 166), Kind.Frame, 17); OnTap(Flat(At(face, 0, 0, 124, 158), Clear), () => Hero.One = h.Alive ? h : Hero.One);
            Slab Line(float y, float tall, Fill what) { Flat(At(b.at, 146, y - 2, 190, tall + 4), Ink); Strip(At(b.at, 148, y, 186, tall), Fill.Trough); if (what == Fill.Health) b.late = Strip(At(b.at, 148, y, 186, tall), Fill.Light); return Strip(At(b.at, 148, y, 186, tall), what); }
            b.life = Line(17, 24, Fill.Health); b.mana = Line(47, 18, Fill.Mana); b.health = Word(At(b.at, 148, 17, 186, 24), "", 19, Bone); b.magic = Word(At(b.at, 148, 47, 186, 18), "", 15, Bone);
            b.skill = Place(b, 147, 74, h.Kit.Active.art, "skill" + i, () => { if (h.Alive) h.Use(); }); b.great = Place(b, 241, 74, h.Kit.Ultimate.art, "great" + i, () => { if (h.Alive) h.Ask(); });
            b.veil = Flat(At(b.at, 8, 8, w - 16, high - 16), new Color(.05f, .02f, .04f, .66f)); b.fallen = Word(At(b.at, 13, 60, 124, 40), "Down", 32, Fire); b.veil.enabled = b.fallen.enabled = false;
        }
        Slot Place(Block b, float x, float y, int art, string name, Action act)
        {
            const float s = 96; var r = At(b.at, x, y, s, s); places[name] = r; var k = new Slot(); k.glow = Plate(Box(r, Mid, 0, 0, s + 34, s + 34), Kind.Glow, 26); k.glow.color = new Color(1, .55f, .12f, .9f); k.art = Draw(Box(r, Mid, 0, 0, s - 8, s - 8), skills, Art(art), Color.white); k.dark = Flat(Box(r, Mid, 0, 0, s - 8, s - 8), new Color(.03f, .01f, .03f, .74f)); k.dark.up = true; k.frame = Plate(Box(r, Mid, 0, 0, s, s), Kind.Frame, 15);
            k.wait = Word(Box(r, Mid, 0, 0, s, s), "", 38, Bone); OnTap(Flat(Box(r, Mid, 0, 0, s, s), Clear), act); return k;
        }
    }

    /// <summary>The middle of a picture in another shape.</summary>
    static Rect Cut(Rect r, float shape, float own = .8f) { if (shape < own) { float w = r.width * shape / own; return new Rect(r.x + (r.width - w) / 2, r.y, w, r.height); } float h = r.height * own / shape; return new Rect(r.x, r.y + (r.height - h) * .55f, r.width, h); }

    public static void SetAuto(bool on) { Hero.Auto = on; PlayerPrefs.SetInt("auto", on ? 1 : 0); }

    /// <summary>This hero leads now.</summary>
    public static void Choose(Hero h) { if (h && h.Alive) Hero.One = h; }

    /// <summary>The back key: into the menu, out of a page.</summary>
    public static void Back() { if (!one || one.end && one.end.gameObject.activeSelf) return; Open(Fx.Paused ? one.page && one.page.gameObject.activeSelf ? "pause" : "" : "pause"); }

    /// <summary>Shows a page: "pause", "heroes", "end" or none.</summary>
    public static void Open(string what)
    {
        if (!one) return; var h = one; if (what == "pause" && !h.menu) h.Menu(); if (what == "heroes" && !h.page) h.Page(); if (what == "end" && !h.end) h.End();
        if (h.menu) h.menu.gameObject.SetActive(what == "pause"); if (h.page) h.page.gameObject.SetActive(what == "heroes"); if (h.end) h.end.gameObject.SetActive(what == "end");
        Fx.Paused = what is "pause" or "heroes"; h.fight.gameObject.SetActive(what == "");
    }

    void Update()
    {
        if (Hero.Team.Count == 0) return; if (blocks.Count == 0) Blocks();
        float dt = Time.unscaledDeltaTime, beat = .5f + .5f * Mathf.Sin(Time.unscaledTime * 6); var lead = Hero.One; if (!lead) return;
        if (fight.gameObject.activeSelf)
        {
            Say(round, Mathf.Max(1, Arena.Round), "Round "); Say(left, Foe.Left + Arena.Coming, "Enemies "); Say(best, Arena.Best, "Best "); auto_.color = Hero.Auto ? Color.white : new Color(.45f, .42f, .45f, .8f); speed_.color = Fx.Speed > 1 ? Color.white : new Color(.45f, .42f, .45f, .8f);
            float fit = Mathf.Min(1.06f, (fight.rect.width - 24) / row.sizeDelta.x); if (Mathf.Abs(row.localScale.x - fit) > .001f) row.localScale = Vector3.one * fit;       // narrow glass: smaller blocks
            foreach (var b in blocks) Live(b, b.who == lead, beat, dt);
            float since = Time.unscaledTime - Arena.Began; bool say = Arena.Round > 0 && since < 1.6f; big.gameObject.SetActive(say); small.gameObject.SetActive(say);
            if (say) { Say(big, Arena.Round, "Round "); float a = Mathf.Min(since * 6, 1) * Mathf.Min(1, (1.6f - since) * 4); big.color = new Color(Bone.r, Bone.g, Bone.b, a); small.color = new Color(Fire.r, Fire.g, Fire.b, a); small.text = Arena.Round % 5 == 0 ? "A giant is coming" : Arena.Round == 1 ? "Endless fight" : "Stronger enemies"; big.transform.localScale = Vector3.one * (1 + .5f * Mathf.Pow(1 - Mathf.Min(1, since * 5), 2)); }
            Call();
        }
        Bars(lead, dt); Numbers();
        // First the last fall is seen.
        if (Hero.Beaten) { ended += dt; if (ended > 2 && (!end || !end.gameObject.activeSelf)) { Open("end"); endRound.text = "Round " + Arena.Round; endBest.text = Arena.Round >= Arena.Best ? "Your best so far" : "Best: round " + Arena.Best; } } else ended = 0;
    }

    /// <summary>Changes a text only if the number is another one.</summary>
    void Say(Text t, int n, string before) { if (numbers.TryGetValue(t, out var old) && old == n) return; numbers[t] = n; t.text = before + n; }

    void Live(Block b, bool leads, float beat, float dt)
    {
        var h = b.who; if (!h) return; float life = h.Health / h.maxHealth; b.life.Fill = life; b.late.Fill = b.late.Fill < life ? life : Mathf.MoveTowards(b.late.Fill, life, dt * .5f); b.mana.Fill = h.Power;
        int hp = Mathf.CeilToInt(h.Health), mp = Mathf.FloorToInt(h.Power * 100 + .01f); if (hp != b.hp) { b.hp = hp; b.health.text = hp + " / " + Mathf.RoundToInt(h.maxHealth); } if (mp != b.mp) { b.mp = mp; b.magic.text = mp + " / 100"; }
        if (leads != b.leads) { b.leads = leads; b.plate.part = Field(leads ? 1 : 0); b.plate.SetVerticesDirty(); } var p = b.at.anchoredPosition; float y = Mathf.Lerp(p.y, leads ? 10 : 0, 1 - Mathf.Exp(-14 * dt)); if (Mathf.Abs(y - p.y) > .05f) b.at.anchoredPosition = new Vector2(p.x, y);
        b.veil.enabled = b.fallen.enabled = !h.Alive;
        Slot_(b.skill, 1 - h.Wait / h.Kit.rest, h.Wait > 0 ? Mathf.CeilToInt(h.Wait).ToString() : "", h.Alive && h.Wait <= 0, 0); Slot_(b.great, h.Power, "", h.Alive && h.Ready && !h.Casting, beat);
        void Slot_(Slot k, float full, string wait, bool ready, float shine)
        {
            k.dark.Fill = 1 - full; if (ready != k.ready) { k.ready = ready; k.frame.part = Field(ready ? 4 : 3); k.frame.SetVerticesDirty(); k.glow.enabled = ready && k == b.great; k.art.color = ready ? Color.white : new Color(.72f, .68f, .70f); } if (k == b.skill) k.glow.enabled = false;
            if (ready && k == b.great) k.glow.color = new Color(1, .42f + .30f * shine, .10f, .45f + .55f * shine); if (k.shown != wait) { k.shown = wait; k.wait.text = wait; }
        }
    }

    void Call()
    {
        if (Hero.Caller && Hero.CalledAt != callTime) { callTime = Hero.CalledAt; called = Hero.Caller; callFace.part = Cut(Face(called.Place), 150f / 136); callFace.SetVerticesDirty(); callName.text = called.Kit.Ultimate.name; callWho.text = "Lin " + (called.Place + 1); }
        float t = Time.unscaledTime - callTime; bool on = called && t < 1.5f; if (call.gameObject.activeSelf != on) call.gameObject.SetActive(on); if (!on) return;
        float x = t < .16f ? Mathf.Lerp(-660, 28, 1 - Mathf.Pow(1 - t / .16f, 3)) : t < 1.3f ? 28 + (t - .16f) * 8 : Mathf.Lerp(38, -660, (t - 1.3f) / .2f); call.anchoredPosition = new Vector2(x, 130);
    }

    /// <summary>Small bars over the heads; the heroes carry the number of their block.</summary>
    void Bars(Hero leader, float dt)
    {
        var cam = Camera.main; if (!cam) return; float k = 1080f / Screen.height; int n = 0; bool see = fight.gameObject.activeSelf; if (over.gameObject.activeSelf != see) over.gameObject.SetActive(see); if (!see) return;
        foreach (var f in Fighter.All)
        {
            if (!f.Alive || f is Hero { Casting: true }) continue; var h = f as Hero; if (!h && f.Health >= f.maxHealth) continue; float up = f.transform.lossyScale.y * 1.62f; var s = cam.WorldToScreenPoint(f.transform.position + Vector3.up * up); if (s.z <= 0 || s.x < -60 || s.x > Screen.width + 60) continue;
            if (n == bars.Count) { var r = Box(over, Vector2.zero, 0, 0, 104, 16); Flat(r, Ink); var b_ = new Bar { at = r }; Strip(At(r, 2, 2, 100, 12), Fill.Trough); b_.late = Strip(At(r, 2, 2, 100, 12), Fill.Light); b_.life = Strip(At(r, 2, 2, 100, 12), Fill.Health); b_.mana = Strip(At(r, 2, 15, 100, 5), Fill.Mana); b_.number = Word(Box(r, new Vector2(0, .5f), -14, -1, 24, 24), "", 25, Bone); bars.Add(b_); }
            var b = bars[n++]; if (!b.at.gameObject.activeSelf) b.at.gameObject.SetActive(true); float v = f.Health / f.maxHealth;
            if (b.who != f) { b.who = f; b.late.Fill = v; b.mana.enabled = b.number.enabled = h; if (h) b.number.text = (h.Place + 1).ToString(); var from = Strip_(h ? Fill.Health : Fill.Low); b.life.part = from; b.life.SetVerticesDirty(); }
            b.at.anchoredPosition = new Vector2(s.x, s.y) * k; b.at.localScale = Vector3.one * (f == leader ? 1.2f : f is Foe { Giant: true } ? 1.8f : h ? .95f : .75f); b.life.Fill = v; b.late.Fill = b.late.Fill < v ? v : Mathf.MoveTowards(b.late.Fill, v, dt * .6f); if (h) { b.mana.Fill = h.Power; b.number.color = h == leader ? Fire : Bone; }
        }
        for (; n < bars.Count; n++) if (bars[n].at.gameObject.activeSelf) { bars[n].at.gameObject.SetActive(false); bars[n].who = null; }
    }
    static Rect Strip_(Fill fill) { const float e = .0012f; var f = Field(5); return new Rect(f.x, .75f - (int)fill * .03125f - .03125f + e, f.width, .03125f - 2 * e); }

    /// <summary>Health that comes back floats up as a green number, twice a second at most.</summary>
    void Numbers()
    {
        float dt = Time.deltaTime; var cam = Camera.main; if (!cam) return; tally += dt;
        if (tally > .5f)
        {
            tally = 0;
            foreach (var h in Hero.Team)
            {
                if (h.Taken(true) < 1) continue; int much = Mathf.RoundToInt(h.Taken()); if (!h.Alive) continue; var r = risers.Find(x => x.age > 1);
                if (r == null) { r = new Rising { at = Box(over, Vector2.zero, 0, 0, 120, 40) }; r.word = Word(r.at, "", 34, Leaf); risers.Add(r); }
                r.age = 0; r.from = h.transform.position + new Vector3(UnityEngine.Random.Range(.25f, .45f), 1.1f, 0); r.word.text = "+" + much; r.word.fontSize = much > 9 ? 40 : 30; r.at.gameObject.SetActive(true);
            }
        }
        foreach (var r in risers)
        {
            if (r.age > 1) continue; r.age += dt * 1.1f; if (r.age > 1) { r.at.gameObject.SetActive(false); continue; }
            var s = cam.WorldToScreenPoint(r.from + Vector3.up * (.55f * (1 - (1 - r.age) * (1 - r.age)))); r.at.anchoredPosition = new Vector2(s.x, s.y) * (1080f / Screen.height); r.at.localScale = Vector3.one * (r.age < .12f ? .6f + r.age * 5 : 1.2f - .2f * Mathf.Min(1, (r.age - .12f) * 6)); r.word.color = new Color(Leaf.r, Leaf.g, Leaf.b, Mathf.Min(1, (1 - r.age) * 3));
        }
    }

    // ---------------------------------------------------------------- pages

    RectTransform Paper(string name, float dark) { var r = Whole(pages, name); Flat(r, new Color(.05f, .02f, .04f, dark)).raycastTarget = true; return r; }

    void Button(Transform on, float x, float y, string sign, string text, bool main, string name, Action act)
    {
        var r = Box(on, Mid, x, y, 540, 112); places[name] = r; OnTap(Plate(r, main ? Kind.Red : Kind.Dark, 38), act); Sign(At(r, 32, 24, 64, 64), sign); Word(At(r, 118, 0, 390, 110), text, 38, Bone, TextAnchor.MiddleLeft);
    }

    void Menu()
    {
        menu = Paper("Pause", .66f); Plate(Box(menu, Mid, 0, 0, 700, 660), Kind.Dark, 62); Word(Box(menu, Mid, 0, 232, 600, 100), "Paused", 78, Bone); Ornament(menu, 0, 166, 520);
        Button(menu, 0, 76, "play", "Resume", true, "resume", () => Open("")); Button(menu, 0, -52, "heroes", "Heroes and skills", false, "heroes", () => Open("heroes")); Button(menu, 0, -180, "again", "Start again", false, "restart", Again);
    }
    void Ornament(Transform on, float x, float y, float w) { var f = Field(10); Draw(Box(on, Mid, x, y, w, w / 4), frames, new Rect(f.x, f.y + f.height * .75f, f.width, f.height * .25f), Color.white); }

    static void Again() { Fx.Paused = false; Arena.Restart(); }

    void End()
    {
        end = Paper("End", .60f); Plate(Box(end, Mid, 0, 0, 760, 600), Kind.Dark, 62); Word(Box(end, Mid, 0, 196, 700, 110), "Defeated", 86, Bone); Ornament(end, 0, 124, 560); endRound = Word(Box(end, Mid, 0, 52, 700, 80), "", 64, Fire); endBest = Word(Box(end, Mid, 0, -16, 700, 44), "", 30, Dim);
        Button(end, 0, -150, "again", "Fight again", true, "again", Again);
    }

    /// <summary>The hero: picture and numbers on the left, skill, ultimate and the two passives on the right.</summary>
    void Page()
    {
        var k = Kit.Of(Job.Warrior); page = Paper("Heroes", .80f); var body = Box(page, Mid, 0, 0, 1640, 960); Plate(body, Kind.Dark, 62);
        var back = Box(page, Corner, 28, -24, 104, 104, Corner); places["back"] = back; OnTap(Plate(back, Kind.Dark, 34), () => Open("pause")); Sign(Box(back, Mid, -4, 0, 68, 68), "back");
        var pic = At(body, 56, 56, 520, 600); Plate(pic, Kind.Ember); Draw(At(pic, 0, 0, 520, 600), faces, Cut(Face(0), 520f / 600), Color.white); Plate(At(body, 48, 48, 536, 616), Kind.Frame, 44);
        Word(At(body, 60, 668, 300, 76), "Lin", 70, Bone, TextAnchor.MiddleLeft); Sign(At(body, 392, 676, 60, 60), "warrior"); Word(At(body, 460, 676, 130, 60), "Warrior\nMelee", 25, Fire, TextAnchor.MiddleLeft);
        (string sign, string name, float v, string text)[] all = { ("health", "Health", k.health / 200, k.health.ToString("0")), ("power", "Attack", k.might / 1.3f, "7 - 20"), ("guard", "Evade", k.evade / .6f, (k.evade * 100).ToString("0") + "%"), ("pace", "Speed", k.pace / 7, k.pace.ToString("0.0")) };
        for (int i = 0; i < all.Length; i++) { float y = 758 + i * 36; Sign(At(body, 60, y, 32, 32), all[i].sign); Word(At(body, 102, y, 110, 32), all[i].name, 23, Dim, TextAnchor.MiddleLeft, false); Flat(At(body, 212, y + 7, 274, 18), Ink); Strip(At(body, 214, y + 9, 270, 14), Fill.Trough); Strip(At(body, 214, y + 9, 270, 14), Fill.Fire).Fill = all[i].v; Word(At(body, 496, y, 88, 32), all[i].text, 23, Bone, TextAnchor.MiddleRight); }
        Skill[] list = { k.Active, k.Ultimate, k.First, k.Other }; string[] kind = { "Skill", "Ultimate", "Passive", "Passive" };
        for (int i = 0; i < 4; i++)
        {
            var r = At(body, 624, 52 + i * 216, 960, 204); Plate(r, Kind.Dark, 34); Draw(At(r, 26, 26, 152, 152), skills, Art(list[i].art), Color.white); Plate(At(r, 20, 20, 164, 164), i < 2 ? Kind.LitFrame : Kind.Frame, 22);
            Word(At(r, 212, 24, 480, 48), list[i].name, 38, Bone, TextAnchor.MiddleLeft); Word(At(r, 620, 24, 306, 48), i < 2 ? kind[i] + "  ·  " + list[i].tag : kind[i], 25, i == 1 ? Fire : i == 0 ? Sea : Dim, TextAnchor.MiddleRight); Word(At(r, 212, 80, 714, 104), list[i].text, 27, new Color(.90f, .85f, .80f), TextAnchor.UpperLeft, false, false);
        }
    }
}
