using UnityEngine;

/// <summary>What spells and weather leave on the floor besides the holes of Crater.cs: scorched spots, shallow dents with cracks, the jagged burns around a lightning and melted snow. What the Fire Dome burns is Domefire.cs.
/// All of them are squares of one mesh, painted by the second pass of Crater.shader with the material of the craters: one draw, under the craters.
/// They are flat, never in the way of anybody, and lie under all figures and their shadows.</summary>
[DefaultExecutionOrder(400)]
public class Marks : MonoBehaviour
{
    // Scorch: a small burnt spot; Cracks: a shallow dent; Bolt: burns that run out from a lightning; Melt: only the heat of a crater, seen in snow and as steam in rain.
    public enum Kind { Scorch, Cracks, Bolt, Melt = 4 }
    /// <summary>So many marks stay open at once, together with the craters never more than Most + Crater.Most; a new one makes the oldest close softly.</summary>
    public const int Most = 12;
    /// <summary>Seconds a mark stays by its kind, seconds it takes to close.</summary>
    static readonly float[] Stays = { 2.2f, 2.8f, 3.4f, 0, 4.3f }; public const float Close = .9f, Early = .6f;
    const int Slots = 20, Room = 24;          // Room: length of the lists in the shader

    class Mark { public Vector3 at; public float size, own, age, gone, pace, next; public Kind kind; public int tone, id; public bool on, deep; }          // deep: it was left in an open hole and goes with its ground
    readonly Mark[] marks = new Mark[Slots]; static Marks one; static int count; float breath;
    Mesh mesh; Material under; MaterialPropertyBlock low; readonly Vector4[] spot = new Vector4[Room], life = new Vector4[Room];
    static readonly int Spot = Shader.PropertyToID("_Spot"), Age = Shader.PropertyToID("_Age");

    /// <summary>Marks that are open; all that are still seen, also those that are closing.</summary>
    public static int Open { get { int n = 0; if (one) foreach (var m in one.marks) if (m.on && m.gone <= 0) n++; return n; } }
    public static int Seen { get { int n = 0; if (one) foreach (var m in one.marks) if (m.on) n++; return n; } }
    /// <summary>For the checks: is the mark with this number still seen, and where; the number of the newest of a kind.</summary>
    public static bool Find(int id, out Vector3 at) { at = default; if (one) foreach (var m in one.marks) if (m.on && m.id == id) { at = m.at; return true; } return false; }
    public static int Newest(Kind kind) { int id = 0; if (one) foreach (var m in one.marks) if (m.on && m.kind == kind) id = Mathf.Max(id, m.id); return id; }

    /// <summary>skin: the material of the craters, whose second pass is used here.</summary>
    public static void Begin(GameObject on, Material skin)
    {
        if (!skin || skin.passCount < 2) return; var c = on.AddComponent<Marks>(); one = c; c.under = Crater.Pass(skin, true, 2001); c.low = new MaterialPropertyBlock(); c.mesh = Squares();
        for (int i = 0; i < Slots; i++) c.marks[i] = new Mark();
    }

    void OnDestroy() { if (one == this) one = null; Destroy(mesh); Destroy(under); }

    /// <summary>Squares with some points in between, because the light of the floor is taken at the points. x, y: place on the square -1..1, z: its number.</summary>
    static Mesh Squares()
    {
        const int n = 6; var v = new Vector3[Slots * (n + 1) * (n + 1)]; var tri = new int[Slots * n * n * 6]; int p = 0, q = 0;
        for (int k = 0; k < Slots; k++) for (int y = 0; y <= n; y++) for (int x = 0; x <= n; x++) { if (x < n && y < n) { tri[q++] = p; tri[q++] = p + n + 1; tri[q++] = p + 1; tri[q++] = p + 1; tri[q++] = p + n + 1; tri[q++] = p + n + 2; } v[p++] = new Vector3(x * 2f / n - 1, y * 2f / n - 1, k); }
        var m = new Mesh { name = "Marks", vertices = v, triangles = tri, bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f) }; m.UploadMeshData(true); return m;
    }

    /// <summary>Leaves a mark. size: its radius in metres; tone: colour of its glow, 0 fire, 1 lightning, 2 the cold fire of the enemies. Returns its number; 0: there is nothing to draw it with.</summary>
    public static int Put(Kind kind, Vector3 at, float size, int tone = 0)
    {
        if (!one) return 0; at.y = 0; Mark free = null, first = null; int open = 0;
        foreach (var m in one.marks)
        {
            if (!m.on) { if (free == null || free.on) free = m; continue; } if (m.gone > 0) { if (free == null || free.on && m.gone > free.gone) free = m; continue; }
            // Two marks in one place would only make a mess: a fresh one is enough, an old one gives way.
            if (kind != Kind.Melt && m.kind != Kind.Melt && (m.at - at).magnitude < (m.size + size) * .45f) { if (m.age < .8f && m.size > size * .8f) return m.id; m.gone = .001f; m.pace = 1 / Early; continue; }
            open++; if (first == null || (m.kind == Kind.Melt) == (first.kind == Kind.Melt) ? first == null || m.age > first.age : first.kind == Kind.Melt) first = m;          // the melted ground of a crater goes last
        }
        if (open >= Most) { first.gone = .001f; first.pace = 1 / Early; } free ??= first;
        free.kind = kind; free.at = at; free.deep = kind != Kind.Melt && Mathf.Abs(Crater.Ground(at)) > .01f; free.size = size; free.tone = tone; free.own = Mathf.Floor(Random.Range(0, 60f)); free.age = free.gone = 0; free.next = .15f; free.pace = 1 / Close; free.id = ++count; free.on = true; return count;
    }

    /// <summary>All of them close now, softly.</summary>
    public static void Shut() { if (!one) return; foreach (var m in one.marks) if (m.on && m.gone <= 0) { m.gone = .001f; m.pace = 1 / Early; } Domefire.Shut(); }

    void LateUpdate()
    {
        float dt = Time.deltaTime; bool any = false, rain = Weather.Raining; breath -= dt;
        for (int i = 0; i < Slots; i++)
        {
            var m = marks[i]; spot[i] = default; if (!m.on) continue; m.age += dt; if (m.gone > 0 || m.age > Stays[(int)m.kind]) m.gone += dt * m.pace; if (m.gone >= 1) { m.on = false; continue; }
            any |= m.kind != Kind.Melt || Weather.Snowing; var on = m.deep ? m.at + Crater.Shift(m.at) : m.at; spot[i] = new Vector4(on.x, on.z, m.size, (int)m.kind + .1f * m.tone); life[i] = new Vector4(m.age, m.gone, m.own, 0);
            // Hot ground hisses in the rain; where lightning struck a thin smoke rises. Never more than one puff in a few pictures, for all together.
            if ((m.next -= dt) < 0 && breath < 0 && m.age < (rain ? 1.7f : m.kind == Kind.Bolt ? 2.4f : 0)) { m.next = Random.Range(.20f, .34f); breath = .05f; float w = Random.Range(0, 6.28f), r = m.size * Random.Range(.05f, m.kind == Kind.Bolt ? .25f : .5f); Fx.Fume(m.at + new Vector3(Mathf.Cos(w) * r, .06f, Mathf.Sin(w) * r), rain); }
        }
        if (any) { low.SetVectorArray(Spot, spot); low.SetVectorArray(Age, life); Graphics.DrawMesh(mesh, Matrix4x4.identity, under, 0, null, 0, low, false, false); }
    }
}
