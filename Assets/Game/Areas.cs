using UnityEngine;

/// <summary>The one marker for every area skill, ours and theirs. One rule for all: the shape says where, and its outer rim is exactly the reach of the rule, so hand over the constant of the rule, never an own number. Colour and edge say who. The surface grows from its beginning to the edge and touches it at the moment of impact, then the marker closes with one soft pulse.
/// For something that lasts the surface is there at once and shrinks back while the time runs out. Skills so quick that nobody could read a surface get only the edge.
/// Only for real areas with some time before the impact or a lasting effect; a single blow gets none.
/// Call: int id = Areas.Show(Kind.Attack, Sign.Fire, at, reach, seconds). A skill with a clock of its own (freeze, slow motion) gives 0 seconds and calls Grow(id, share) every picture; share 1 is the impact.
/// All of them are one mesh and one draw (Resources/Area.shader), above craters and burns, below figures and their shadows. Danger is drawn over ours, and ours steps back where the two meet.</summary>
[DefaultExecutionOrder(420)]
public class Areas : MonoBehaviour
{
    /// <summary>Break: a heavy attack that an ultimate can break. Show(Kind.Break, Sign.None, at, 3, 2.6f) fills by itself and closes with the blow; Shatter when it was broken in time. Its colour is used for nothing else. Aim: nothing has happened yet, the player only chooses a place (Aim.cs): pale, so that it stands out from fire, craters and the marker of the blow itself; one that is only an edge is fainter still.</summary>
    public enum Kind { Attack, Danger, Help, Break, Aim }
    public enum Shape { Circle, Fan, Line }
    /// <summary>The element, drawn in the middle. Smoke has no drawing: it paints the whole marker of ours in dark smoke with a pale line instead of fire (Mor).</summary>
    public enum Sign { None, Fire, Light, Bolt, Smoke }
    /// <summary>What a skill of a hero adds to the common marker, a drawing of its own between edge and sign: Dragon Flame two coiling dragons, the counter tongues of fire, Dragon Wall scales, Rain of Fire falling drops, Sanctuary petals, Unbroken Vow feathers of light, Herb Screen a wreath of leaves, Last Draught four sprigs. Enemies and weather have none, so whatever carries a drawing is ours.</summary>
    public enum Add { None, Dragons, Tongues, Scales, Drops, Petals, Feathers, Leaves, Sprigs }
    /// <summary>Whose marker it is: the colour of the hero's element and a row of its shapes inside the edge (Area.shader). None: the common look, and always for danger, whose colours say what it is.</summary>
    public enum Theme { None, Fire, Herb, Water, Ice, Ink, Steel, Gourd, Night, Light, Dark }
    /// <summary>Markers at once: the first ones for ours, the rest only for danger, so ours can never push out a warning.</summary>
    public const int Most = 12, Ours = 8;
    /// <summary>Seconds: to appear, to close after the impact, to vanish without one; a skill shorter than Quick gets only the edge; so long a marker waits for Grow before it takes the skill for broken off.</summary>
    public const float Opens = .26f, Closes = .45f, Leaves = .22f, Quick = .35f, Patience = .3f, Shatters = .50f;
    const int Side = 12;                              // the squares have points in between, so that they can follow a crater

    struct Mark { public bool on, thin, lasts, landed; public int id; public Shape shape; public Kind kind; public Sign sign; public Add add; public Theme theme; public Vector3 at, way; public float reach, wide, seconds, age, grown, there, fed, hit, gone, broke, calm, hush; }          // seconds 0: the skill feeds it; hit: seconds since the impact, gone: since it was dropped, both -1 before; calm: how strong it is beside a danger; hush: 1 its drawing is gone, because an older one with the same lies close by
    static readonly Mark[] all = new Mark[Most]; static Areas one; static int count;
    readonly Vector4[] place = new Vector4[Most], look = new Vector4[Most], now = new Vector4[Most]; Vector3[] points; Vector2[] ride; Mesh mesh; Material skin; MaterialPropertyBlock block; bool bent;
    static readonly int Place = Shader.PropertyToID("_Place"), Look = Shader.PropertyToID("_Look"), Now = Shader.PropertyToID("_Now");

    /// <summary>For checks: a step of time by hand while the game stands still, below 0 the time of the game; markers that are seen. Ready: the shader is there, true before the first marker too, so others may ask it to decide whether they draw a circle of their own.</summary>
    public static float Hand = -1; public static bool Ready { get { Wake(); return one && one.skin; } } public static int Live { get { int n = 0; foreach (var m in all) if (m.on) n++; return n; } }

    // ---------------------------------------------------------------- calls

    /// <summary>A circle around a place. reach: metres; seconds: until the impact, 0: the skill calls Grow. Returns its number, 0: there is no room or nothing to draw with.</summary>
    public static int Show(Kind kind, Sign sign, Vector3 at, float reach, float seconds, Add add = Add.None) => Put(Shape.Circle, kind, sign, at, Vector3.right, reach, 0, seconds, false, add);
    /// <summary>A fan in front of somebody. degrees: the whole angle, at most 170.</summary>
    public static int Fan(Kind kind, Sign sign, Vector3 from, Vector3 way, float reach, float degrees, float seconds, Add add = Add.None) => Put(Shape.Fan, kind, sign, from, way, reach, Mathf.Clamp(degrees, 5, 170) * .5f * Mathf.Deg2Rad, seconds, false, add);
    /// <summary>A lane that begins at somebody. reach: its length; wide: from its middle to its side.</summary>
    public static int Line(Kind kind, Sign sign, Vector3 from, Vector3 way, float reach, float wide, float seconds, Add add = Add.None) => Put(Shape.Line, kind, sign, from, way, reach, wide, seconds, false, add);
    /// <summary>A circle of something that works for so many seconds from now on.</summary>
    public static int Last(Kind kind, Sign sign, Vector3 at, float reach, float seconds, Add add = Add.None) => Put(Shape.Circle, kind, sign, at, Vector3.right, reach, 0, seconds, true, add);

    /// <summary>The marker of a hero: it takes this theme. Returns the number again. A marker of danger keeps its own colours.</summary>
    public static int Dress(int id, Theme theme) { int i = Find(id); if (i >= 0 && all[i].kind is Kind.Attack or Kind.Help) all[i].theme = theme; return id; }
    /// <summary>For skills with a clock of their own: share 0..1 of the time until the impact. 1 closes it with the pulse.</summary>
    public static void Grow(int id, float share) { int i = Find(id); if (i < 0 || all[i].hit >= 0 || all[i].gone >= 0 || all[i].broke >= 0) return; all[i].fed = 0; all[i].grown = Mathf.Clamp01(share); if (share >= 1) all[i].hit = 0; }
    /// <summary>A circle with two areas: the inner one reaches so many metres. It is drawn hotter, with an edge that points outwards, because whoever stands outside it is thrown away from it.</summary>
    public static void Core(int id, float reach) { int i = Find(id); if (i >= 0 && all[i].shape == Shape.Circle) all[i].wide = reach; }
    /// <summary>It is there at once instead of opening softly: for a marker that follows a finger, also while the game stands still.</summary>
    public static void Open(int id) { int i = Find(id); if (i >= 0) all[i].age = Mathf.Max(all[i].age, Opens); }
    /// <summary>It goes with somebody.</summary>
    public static void Move(int id, Vector3 at) { int i = Find(id); if (i >= 0) { at.y = 0; all[i].at = at; } }
    public static void Move(int id, Vector3 at, Vector3 way) { Move(id, at); int i = Find(id); way.y = 0; if (i >= 0 && way.sqrMagnitude > .0001f) all[i].way = way.normalized; }
    /// <summary>The impact is now, whatever the clock says.</summary>
    public static void Hit(int id) => Grow(id, 1);
    /// <summary>A skill that feeds its marker is too quick for a surface: only the edge.</summary>
    public static void Thin(int id) { int i = Find(id); if (i >= 0) all[i].thin = true; }
    /// <summary>The skill was broken off: the marker goes softly, without the pulse.</summary>
    public static void Drop(int id) { int i = Find(id); if (i >= 0 && all[i].hit < 0 && all[i].gone < 0 && all[i].broke < 0) all[i].gone = 0; }

    /// <summary>The heavy attack was broken: its plate falls to pieces. The rest of the effect: Fx.Broken.</summary>
    public static void Shatter(int id) { int i = Find(id); if (i >= 0 && all[i].hit < 0 && all[i].gone < 0 && all[i].broke < 0) all[i].broke = 0; }

    /// <summary>For the checks: how far the surface has grown and how much of the marker is there; -1: it is gone.</summary>
    public static (float grown, float there) State(int id) { int i = Find(id); return i < 0 ? (-1, -1) : (all[i].grown, all[i].there); }

    /// <summary>For the checks: the number of the newest marker with this drawing or of this kind, 0: none is seen; where it lies and how far it reaches.</summary>
    public static int Newest(Kind kind, Add add) { int id = 0; foreach (var m in all) if (m.on && m.kind == kind && m.add == add && m.id > id) id = m.id; return id; }
    public static (Vector3 at, float reach) Where(int id) { int i = Find(id); return i < 0 ? default : (all[i].at, all[i].reach); } public static float Inner(int id) { int i = Find(id); return i < 0 || all[i].shape != Shape.Circle ? 0 : all[i].wide; }

    static void Wake() { if (!one && Application.isPlaying) new GameObject("Areas").AddComponent<Areas>(); }
    static int Find(int id) { if (id <= 0) return -1; int i = id % Most; return all[i].on && all[i].id == id ? i : -1; }

    static int Put(Shape shape, Kind kind, Sign sign, Vector3 at, Vector3 way, float reach, float wide, float seconds, bool lasts, Add add = Add.None)
    {
        if (!Ready || reach <= 0) return 0;
        // A free place, else the one that is closing or the oldest.
        bool theirs = kind is Kind.Danger or Kind.Break; int from = theirs ? Ours : 0, to = theirs ? Most : Ours, best = from; float most = -1; for (int i = from; i < to; i++) { ref var m = ref all[i]; float v = !m.on ? 1e9f : m.age + (m.hit >= 0 || m.gone >= 0 ? 1e6f : 0); if (v > most) { most = v; best = i; } }
        at.y = way.y = 0; way = way.sqrMagnitude > .0001f ? way.normalized : Vector3.right; int id = ++count * Most + best;
        all[best] = new Mark { on = true, id = id, shape = shape, kind = kind, sign = sign, add = add, at = at, way = way, reach = reach, wide = wide, seconds = Mathf.Max(0, seconds), lasts = lasts, thin = !lasts && seconds > 0 && seconds < Quick, hit = -1, gone = -1, broke = -1, calm = 1 }; return id;
    }

    // ---------------------------------------------------------------- one mesh for all

    /// <summary>A new scene begins: nothing is left over from the old one.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { System.Array.Clear(all, 0, Most); one = null; Hand = -1; }

    void Awake()
    {
        one = this; System.Array.Clear(all, 0, Most); var shader = Resources.Load<Shader>("Area"); if (!shader || !shader.isSupported) { Debug.LogWarning("Area.shader is missing"); return; }
        skin = new Material(shader) { renderQueue = 2004 }; block = new MaterialPropertyBlock(); const int row = Side + 1; points = new Vector3[Most * row * row]; ride = new Vector2[points.Length]; var tri = new int[Most * Side * Side * 6]; int p = 0, q = 0;
        for (int k = 0; k < Most; k++) for (int y = 0; y < row; y++) for (int x = 0; x < row; x++) { if (x < Side && y < Side) { tri[q++] = p; tri[q++] = p + row; tri[q++] = p + 1; tri[q++] = p + 1; tri[q++] = p + row; tri[q++] = p + row + 1; } points[p++] = new Vector3(x * 2f / Side - 1, y * 2f / Side - 1, k); }
        mesh = new Mesh { name = "Areas", vertices = points, triangles = tri, bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f) }; mesh.MarkDynamic(); mesh.SetUVs(0, ride);
    }
    void OnDestroy() { Destroy(mesh); Destroy(skin); if (one == this) { one = null; System.Array.Clear(all, 0, Most); } }

    void LateUpdate() { foreach (var h in Hero.Team) if (h) h.Follow(); if (skin && Step(Hand >= 0 ? Hand : Time.deltaTime)) Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, block, false, false); }

    static float Soft(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }

    /// <summary>The clock of all markers. False: there is nothing to draw.</summary>
    bool Step(float dt)
    {
        bool any = false;
        for (int i = 0; i < Most; i++)
        {
            ref var m = ref all[i]; now[i] = default; if (!m.on) continue; m.age += dt; float pulse = 0, open = Soft(m.age / Opens);
            if (m.broke >= 0) m.broke += dt;
            else if (m.hit >= 0) m.hit += dt;
            else if (m.gone >= 0) m.gone += dt;
            else if (m.lasts) { m.grown = Mathf.Min(open, 1 - Mathf.Clamp01(m.age / Mathf.Max(m.seconds, .01f))); if (m.age >= m.seconds) m.gone = 0; }
            else if (m.seconds > 0) { m.grown = Mathf.Clamp01(m.age / m.seconds); if (m.age >= m.seconds) m.hit = m.age - m.seconds; }
            else if ((m.fed += dt) > Patience) m.gone = 0;
            // Our skill lands: the floor breaks along the rim (owner, 29 December 2026: "u see the cradle is better?"). The line itself stays exactly where it is.
            if (m.hit >= 0 && !m.landed) { m.landed = true; if (m.kind == Kind.Attack && m.shape == Shape.Circle && !m.thin) Crater.Rim(m.at, m.reach, m.sign == Sign.Fire); }
            m.there = open; if (m.hit >= 0) { pulse = Soft(m.hit / .10f) * (1 - Soft((m.hit - .10f) / (Closes - .10f))); m.there *= 1 - Soft((m.hit - .08f) / (Closes - .08f)); } if (m.gone >= 0) m.there *= 1 - Soft(m.gone / Leaves);
            if (m.broke >= 0) pulse = 1 + Mathf.Min(1, m.broke / Shatters);
            if (m.hit >= Closes || m.gone >= Leaves || m.broke >= Shatters) { m.on = false; continue; }
            // Where a danger touches one of ours, ours steps back.
            float want = 1; if (i < Ours) for (int k = Ours; k < Most; k++) if (all[k].on && Meet(m, all[k])) want = m.kind == Kind.Help ? .8f : .6f; m.calm = Mathf.MoveTowards(m.calm, want, dt * 3);
            // Two of the same drawings through each other would be a tangle: the newer one keeps only its edge.
            float quiet = 0; if (m.add != Add.None) for (int k = 0; k < Ours; k++) if (all[k].on && all[k].add == m.add && all[k].id < m.id && (all[k].at - m.at).sqrMagnitude < 1.7f * m.reach * m.reach) quiet = 1; m.hush = m.age <= dt ? quiet : Mathf.MoveTowards(m.hush, quiet, dt * 4);
            place[i] = new Vector4(m.at.x, m.at.z, m.reach, (int)m.shape + 4 * (int)m.theme); look[i] = new Vector4(m.way.x, m.way.z, m.wide, (int)m.kind + .1f * (int)m.sign); now[i] = new Vector4(m.grown, m.there * m.calm, pulse, (m.thin ? 1 : 0) + .4f * m.hush + 2 * (int)m.add); any = true;
        }
        if (!any) return false; Bend(); block.SetVectorArray(Place, place); block.SetVectorArray(Look, look); block.SetVectorArray(Now, now); return true;
    }

    /// <summary>The middle of a marker and a circle around all of it.</summary>
    static float Around(in Mark m, out Vector3 mid) { if (m.shape == Shape.Circle) { mid = m.at; return m.reach; } mid = m.at + m.way * (m.reach * .5f); return m.shape == Shape.Fan ? m.reach * Mathf.Max(.5f, Mathf.Sin(m.wide)) : m.reach * .5f + m.wide; }
    static bool Meet(in Mark a, in Mark b) { float ra = Around(a, out var pa), rb = Around(b, out var pb); return (pa - pb).sqrMagnitude < (ra + rb) * (ra + rb); }

    /// <summary>Where a point of the square lies on the flat floor. The same sum as in Area.shader.</summary>
    static Vector3 Point(in Mark m, float x, float y)
    {
        float far = m.reach + .06f; var q = new Vector2(x, y) * far;
        if (m.shape == Shape.Line) q = new Vector2((x * .5f + .5f) * (m.reach + .12f) - .06f, y * (m.wide + .06f)); else if (m.shape == Shape.Fan) q = new Vector2((x * .5f + .5f) * (far + .06f) - .06f, y * (m.reach * Mathf.Sin(m.wide) + .06f));
        return m.at + m.way * q.x + new Vector3(-m.way.z, 0, m.way.x) * q.y;
    }

    /// <summary>In an open crater every point moves with the ground, as the feet do (Crater.Shift). Without one nothing is sent.</summary>
    void Bend()
    {
        bool open = Crater.Any; if (!open && !bent) return; bent = open; const int row = (Side + 1) * (Side + 1);
        for (int i = 0; i < Most; i++) for (int k = i * row; k < (i + 1) * row; k++) { if (!open || !all[i].on || all[i].kind == Kind.Aim) { ride[k] = default; continue; } var s = Crater.Shift(Point(all[i], points[k].x, points[k].y)); ride[k] = new Vector2(s.x, s.z); }          // where the player only chooses, the circle stays round over a crater
        mesh.SetUVs(0, ride);
    }

    /// <summary>Only for checks: milliseconds of so many steps with all places taken, and the memory they leave behind.</summary>
    public static (float ms, long bytes) Cost(int steps)
    {
        if (!Ready) return (0, 0); for (int i = 0; i < Most; i++) Put(Shape.Circle, i < Ours ? Kind.Attack : Kind.Danger, Sign.Fire, new Vector3(i - 6, 0, 0), Vector3.right, 2, 0, 1e6f, false);
        one.Step(0); long was = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(); var clock = System.Diagnostics.Stopwatch.StartNew(); for (int i = 0; i < steps; i++) one.Step(.001f); float ms = (float)clock.Elapsed.TotalMilliseconds / steps; long bytes = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong() - was; System.Array.Clear(all, 0, Most); return (ms, bytes);
    }
}
