using System.Collections.Generic;
using UnityEngine;

/// <summary>The hole a slam leaves in the floor for some seconds: a sunken middle, a broken rim with tilted slabs, cracks that run out, stones that fly, fall and bounce once.
/// The ground itself never changes. The hole is one mesh, built once, whose points below and above the floor are drawn at the place where we see them, but as deep as the floor (Crater.shader):
/// so it looks hollow, figures and their shadows always lie on top of it, and nothing has to be cut out. Everything moves in the shader; here only the age of each hole is counted.</summary>
[DefaultExecutionOrder(400)]
public class Crater : MonoBehaviour
{
    /// <summary>So many stay open at once; a new one makes the oldest close softly.</summary>
    public const int Most = 4;
    /// <summary>Seconds a hole stays, and how long it takes to close: at its own time, or early because of a new one.</summary>
    public const float Stay = 3.4f, Close = .9f, Early = .7f;

    class Hole { public Vector3 at; public float size, side, fire, own, age, gone, pace; public bool on; public bool Small => fire > 1; public readonly float[] up = new float[Clay.Rings]; }          // up: how far each ring of the ground has given way, 0..1
    readonly Hole[] holes = new Hole[Most * 3]; static Crater one;
    class Break { public Vector3 at; public float reach, own, fire, age, gone; public bool on; public Mesh mesh; }
    readonly Break[] breaks = new Break[6]; readonly Dictionary<(int, int), Mesh> rims = new();          // one mesh for each reach and fill, built the first time
    /// <summary>Seconds the broken rim of a marker stays, before it closes.</summary>
    public const float RimStays = 2.2f;
    Mesh ground, mirrored, stones, foot, rock; Material skin, solid; MaterialPropertyBlock look;
    static readonly int Life = Shader.PropertyToID("_Life"), Write = Shader.PropertyToID("_Write");

    /// <summary>Holes that are open and stay; all that are still seen, also those that are closing.</summary>
    public static int Open { get { int n = 0; if (one) foreach (var h in one.holes) if (h.on && h.gone <= 0) n++; return n; } }
    public static int Seen { get { int n = 0; if (one) foreach (var h in one.holes) if (h.on) n++; return n; } }
    /// <summary>Those of the open ones that are not from a lightning.</summary>
    public static int Big { get { int n = 0; if (one) foreach (var h in one.holes) if (h.on && h.gone <= 0 && !h.Small) n++; return n; } }
    /// <summary>For the checks: a hole is open at this place.</summary>
    public static bool At(Vector3 at) { at.y = 0; if (one) foreach (var h in one.holes) if (h.on && h.gone <= 0 && (h.at - at).magnitude < .05f) return true; return false; }
    /// <summary>Triangles of the hole and of its stones, for the notes.</summary>
    public static (int ground, int stones) Cost => one ? ((int)one.ground.GetIndexCount(0) / 3, (int)one.stones.GetIndexCount(0) / 3) : default;

    // ---------------------------------------------------------------- the height of the ground

    static int told = -1; static bool any; static Vector3 eye;

    /// <summary>Counts the age of the holes, once a picture: whoever asks first for the ground does it, so figures and ground are never one picture apart.</summary>
    static void Count()
    {
        if (!one || told == Time.frameCount) return; told = Time.frameCount; float dt = Time.deltaTime; any = false; var cam = Camera.main; if (cam) eye = cam.transform.position;
        foreach (var h in one.holes)
        {
            if (!h.on) continue; h.age += dt; if (h.gone > 0 || h.age > Stay) h.gone += dt * h.pace; if (h.gone >= 1) { h.on = false; continue; }
            any = true; float back = 1 - Mathf.SmoothStep(0, 1, h.gone); for (int k = 0; k < Clay.Rings; k++) { float d = Mathf.Max(0, h.age - Clay.Waits(k)); h.up[k] = (1 - Mathf.Exp(-24 * d) * (1 + 10 * d)) * back; }          // the same curve as in Crater.shader
        }
    }

    /// <summary>False: the floor is flat everywhere.</summary>
    public static bool Any { get { Count(); return one && any; } }

    /// <summary>The height of the drawn ground at this place, metres: below 0 in a hole, a little above 0 on its rim. The rules know nothing of it, they go on over a flat floor.</summary>
    public static float Ground(Vector3 at) => Height(at, 0);
    /// <summary>The same, evened out over the width of a stance: the height of a body, while each foot finds its own ground. The rim is almost a wall, over it a body would jump.</summary>
    public static float Level(Vector3 at) => Height(at, Width);
    const float Width = .50f;

    static float Height(Vector3 at, float wide)
    {
        if (!Any) return 0; float low = 0, high = 0;
        foreach (var h in one.holes)
        {
            if (!h.on) continue; float x = (at.x - h.at.x) / h.size * h.side, z = (at.z - h.at.z) / h.size, r = x * x + z * z; if (r > Clay.Far * Clay.Far) continue;
            r = Mathf.Sqrt(r); float y = (wide > 0 ? Clay.Mean(x, z, r, wide / h.size, h.up) : Clay.Height(x, z, r, h.up)) * h.size; if (y < low) low = y; else if (y > high) high = y;
        }
        return low + high * Mathf.Clamp01(1 + low * 8);          // where holes overlap the deeper one counts; the rim of another ends softly in it
    }

    /// <summary>What lies at this height is seen at another place of the flat floor: so far from its own one. The ground is drawn there, and whatever stands on it has to be drawn there too:
    /// really lower it would disappear behind the floor.</summary>
    public static Vector3 Shift(Vector3 at, float height) { if (height == 0) return Vector3.zero; float s = height / Mathf.Max(.5f, eye.y - height); return new Vector3((at.x - eye.x) * s, 0, (at.z - eye.z) * s); }
    /// <summary>The same for the ground itself at this place.</summary>
    public static Vector3 Shift(Vector3 at) => Any ? Shift(at, Ground(at)) : Vector3.zero;

    /// <summary>Without a material (the scene has not been built again) nothing is made, and Dig says so.</summary>
    public static void Begin(GameObject on, Material skin)
    {
        if (!skin) return; var c = on.AddComponent<Crater>(); one = c; c.skin = Pass(skin, false, 2002); c.solid = Pass(skin, false, 2020); c.solid.SetFloat(Write, 1); c.look = new MaterialPropertyBlock();
        for (int i = 0; i < c.holes.Length; i++) c.holes[i] = new Hole(); for (int i = 0; i < c.breaks.Length; i++) c.breaks[i] = new Break(); c.ground = Clay.Ground().Make("Crater"); c.mirrored = Clay.Ground().Mirror().Make("Crater, mirrored"); c.stones = Clay.Stones().Make("Crater stones"); c.foot = Clay.Foot().Make("Dome foot"); c.rock = Clay.Rock().Make("Loose stone");
    }

    /// <summary>A copy of the material that draws only craters or only the flat marks of Marks.cs.</summary>
    public static Material Pass(Material skin, bool flat, int queue) { var m = new Material(skin) { renderQueue = queue }; m.SetShaderPassEnabled("UniversalForward", !flat); m.SetShaderPassEnabled("UniversalForwardOnly", flat); return m; }

    /// <summary>The floor of a place of the story (Scenery.cs): what breaks open shows its picture.</summary>
    public static void Paved(Texture picture) { if (!one) return; one.skin.SetTexture(Paving, picture); one.solid.SetTexture(Paving, picture); }
    static readonly int Paving = Shader.PropertyToID("_Map");

    void OnDestroy() { if (one == this) one = null; Destroy(ground); Destroy(skin); Destroy(mirrored); Destroy(stones); Destroy(solid); Destroy(foot); Destroy(rock); foreach (var m in rims.Values) Destroy(m); }

    /// <summary>The floor gives way. size: radius of the hole in metres; fire: 1 embers glow in it, 0 none, 2 struck by lightning; such a small hole never makes a big one close. False: there is nothing to draw it with.</summary>
    public static bool Dig(Vector3 at, float size, float fire)
    {
        if (!one) return false; at.y = 0; Hole free = null, first = null; int open = 0; bool small = fire > 1;
        if (small) { int big = 0; foreach (var h in one.holes) if (h.on && h.gone <= 0 && !h.Small) { big++; if ((h.at - at).magnitude < h.size * 1.3f + size) return true; } if (big >= Most) return true; }          // no room beside the big ones: its burns are enough
        foreach (var h in one.holes)
        {
            if (!h.on) { if (free == null || free.on) free = h; continue; } if (h.gone > 0) { if (free == null || free.on && h.gone > free.gone) free = h; continue; }
            if ((h.at - at).magnitude < (h.size + size) * .55f) { h.gone = .001f; h.pace = 1 / Early; continue; }          // two holes in one place would only disturb each other
            open++; if (first == null || h.Small == first.Small ? first == null || h.age > first.age : h.Small) first = h;          // the oldest, small ones before big ones
        }
        if (open >= Most) { first.gone = .001f; first.pace = 1 / Early; }
        free ??= first; free.at = at; free.size = size; free.fire = fire; free.side = Random.value < .5f ? -1 : 1; free.own = Mathf.Floor(Random.Range(0, 40f)); free.age = free.gone = 0; System.Array.Clear(free.up, 0, free.up.Length); any = true; free.pace = 1 / Close; free.on = true; if (Weather.Raining || Weather.Snowing) Marks.Put(Marks.Kind.Melt, at, size * 1.55f); return true;
    }

    /// <summary>The broken floor under a dome, for one picture: no hole, the ground stays flat for every rule and every foot. size: radius of the dome's foot, metres; age: seconds since it broke up (it cools after about a second, so who holds it gives less); back: how far it has closed again 0..1; heat: how much its cracks glow 0..1.</summary>
    public static void Foot(Vector3 at, float size, float age, float back, float heat, float own)
    {
        if (!one) return; one.look.SetVector(Life, new Vector4(age, back, own, heat)); at.y = 0; Graphics.DrawMesh(one.foot, Matrix4x4.TRS(at, Quaternion.identity, Vector3.one * size), one.skin, 0, null, 0, one.look, false, false);
    }

    /// <summary>A loose stone in the air, for one picture. size: about its radius, metres; back: it shrinks away 0..1.</summary>
    public static void Rock(Vector3 at, Quaternion turn, float size, float back)
    {
        if (!one) return; one.look.SetVector(Life, new Vector4(.3f, back, 0, 1)); Graphics.DrawMesh(one.rock, Matrix4x4.TRS(at, turn, Vector3.one * size), one.solid, 0, null, 0, one.look, false, false);
    }

    /// <summary>The floor breaks along the rim of one of our markers as its skill lands (Areas.cs): cracks across and along the line and small pieces that stand up, for some seconds. reach: that of the rule, metres. fire: embers glow in the cracks.</summary>
    public static void Rim(Vector3 at, float reach, bool fire)
    {
        if (!one || reach < .5f) return; at.y = 0; Break free = one.breaks[0]; foreach (var b in one.breaks) { if (!b.on) { free = b; break; } if (b.age > free.age) free = b; }
        int pieces = Mathf.RoundToInt(Mathf.Clamp(reach * 6, 8, 24) * Quality.Now.rich); var key = (Mathf.RoundToInt(reach * 20), pieces); if (!one.rims.TryGetValue(key, out var mesh)) one.rims[key] = mesh = Clay.Rim(key.Item1 / 20f, pieces).Make("Broken rim");
        free.on = true; free.at = at; free.reach = reach; free.mesh = mesh; free.fire = fire ? 1 : 0; free.own = Mathf.Floor(Random.Range(0, 40f)); free.age = free.gone = 0;
    }

    /// <summary>All of them close now, softly.</summary>
    public static void Shut() { if (one) foreach (var h in one.holes) if (h.on && h.gone <= 0) { h.gone = .001f; h.pace = 1 / Early; } if (one) foreach (var b in one.breaks) if (b.on && b.gone <= 0) b.gone = .001f; }

    void LateUpdate()
    {
        Count();
        foreach (var b in breaks)
        {
            if (!b.on) continue; b.age += Time.deltaTime; if (b.gone > 0 || b.age > RimStays) b.gone += Time.deltaTime / Close; if (b.gone >= 1) { b.on = false; continue; }
            look.SetVector(Life, new Vector4(b.age, b.gone, b.own, b.fire)); Graphics.DrawMesh(b.mesh, Matrix4x4.TRS(b.at, Quaternion.identity, Vector3.one * b.reach), skin, 0, null, 0, look, false, false);
        }
        foreach (var h in holes)
        {
            if (!h.on) continue; look.SetVector(Life, new Vector4(h.age, h.gone, h.own, h.fire)); var place = Matrix4x4.TRS(h.at, Quaternion.identity, Vector3.one * h.size);          // never turned: the mesh is sorted for our view
            Graphics.DrawMesh(h.side < 0 ? mirrored : ground, place, skin, 0, null, 0, look, false, false); Graphics.DrawMesh(stones, place, solid, 0, null, 0, look, false, false);
        }
    }

    /// <summary>Builds the two meshes. The radius of the hole is 1. For every point:
    /// position: where it lies in the open crater (stones: its place on the stone); tangent: xyz where it lay in the whole floor (stones: speed of the throw), w seconds it waits (stones: how fast it turns);
    /// uv: x what it is (0 ground, 1 slab, 2 crack, 3 stone), y how much earth instead of paving, z how solid, w how much light reaches it (cracks: place across, -1..1);
    /// uv2: xyz where a stone starts, w how much it glows (cracks: place along, 0..1);
    /// uv3: the drawn line. Faces: x 0 at every edge .. 1 in the middle, y how thick the line is (0 none). The ground: x its ring, counted from the middle, y -1.</summary>
    public class Clay
    {
        public readonly List<Vector3> v = new(), n = new(); public readonly List<Vector4> flat = new(), kind = new(), start = new(); public readonly List<Vector2> edge = new(); public readonly List<int> tri = new(); readonly System.Random dice = new(23);
        float R(float a, float b) => a + (float)dice.NextDouble() * (b - a);

        int Put(Vector3 at, Vector3 up, Vector4 was, Vector4 what, Vector4 from, float x = 0, float line = 0) { edge.Add(new Vector2(x, line)); v.Add(at); n.Add(up); flat.Add(was); kind.Add(what); start.Add(from); return v.Count - 1; }

        /// <summary>A flat face that looks away from the middle of its body, in triangles around a point in its middle, so that the shader knows how far every place is from the edge. line: how thick its edge is drawn.</summary>
        void Face(Vector3 middle, Vector4 what, Vector3[] p, Vector4[] was, Vector4 from, float line)
        {
            var up = Vector3.zero; for (int i = 0; i < p.Length; i++) up += Vector3.Cross(p[i] - p[0], p[(i + 1) % p.Length] - p[0]); up = up.normalized; var mid = Vector3.zero; foreach (var q in p) mid += q / p.Length;
            bool turned = Vector3.Dot(up, mid - middle) < 0; if (turned) up = -up; int f = v.Count, m = f + p.Length; var rest = Vector4.zero; for (int i = 0; i < p.Length; i++) { Put(p[i], up, was[i], what, from, 0, line); rest += was[i] / p.Length; } Put(mid, up, rest, what, from, 1, line);
            for (int i = 0; i < p.Length; i++) { int j = (i + 1) % p.Length; tri.Add(m); tri.Add(f + (turned ? j : i)); tri.Add(f + (turned ? i : j)); }
        }

        // The profile from the middle outwards: radius, height, share of earth, solid, light, glow, seconds it waits.
        static readonly float[][] Rows =
        {
            new[] { 0, -.58f, 1, 1, .13f, 1, 0 }, new[] { .26f, -.56f, 1, 1, .14f, 1, 0 }, new[] { .50f, -.47f, 1, 1, .19f, .85f, .01f }, new[] { .72f, -.34f, 1, 1, .29f, .55f, .02f }, new[] { .90f, -.21f, 1, 1, .42f, .26f, .03f }, new[] { .97f, -.13f, 1, 1, .36f, .10f, .03f },
            new[] { .995f, -.03f, .85f, 1, .62f, 0, .03f }, new[] { 1.01f, .085f, .45f, 1, 1.12f, 0, .03f }, new[] { 1.15f, .095f, .70f, 1, .80f, 0, .04f }, new[] { 1.42f, .045f, .60f, .85f, .62f, 0, .05f }, new[] { 1.78f, .008f, .25f, .34f, .78f, 0, .06f }, new[] { 2.15f, 0, 0, 0, 1, 0, .06f },
        };

        // The shape of the ground as it was built, for Height: how far each spoke stands out, and the bumps.
        const int Spokes = 40; static float[] edges, bumps; public const int Rings = 12; public const float Far = 2.7f; public static float Waits(int ring) => Rows[ring][6];

        static float Radius(int k, float edge) => Rows[k][0] * Mathf.Lerp(1, edge, Mathf.Clamp01(Rows[k][0] * 1.2f));

        /// <summary>The height of the built ground at this place of the mesh, r metres from its middle, straight between its points. up: how far each ring has given way.</summary>
        public static float Height(float x, float z, float r, float[] up)
        {
            if (edges == null) return 0; float a = Mathf.Atan2(z, x) * (Spokes / (2 * Mathf.PI)); if (a < 0) a += Spokes; int i = Mathf.Min((int)a, Spokes - 1); float f = a - i, edge = Mathf.Lerp(edges[i], edges[i + 1], f), inner = 0, before = Rows[0][1] * up[0];
            for (int k = 1; k < Rings; k++)
            {
                float outer = Radius(k, edge), y = (Rows[k][1] + Mathf.Lerp(bumps[i * Rings + k], bumps[(i + 1) * Rings + k], f)) * up[k];
                if (r <= outer) return Mathf.Lerp(before, y, (r - inner) / (outer - inner)); inner = outer; before = y;
            }
            return 0;
        }

        /// <summary>The mean height along the spoke through this place, from wide before it to wide behind it.</summary>
        public static float Mean(float x, float z, float r, float wide, float[] up)
        {
            if (edges == null) return 0; float a = Mathf.Atan2(z, x) * (Spokes / (2 * Mathf.PI)); if (a < 0) a += Spokes; int i = Mathf.Min((int)a, Spokes - 1); float f = a - i, edge = Mathf.Lerp(edges[i], edges[i + 1], f), inner = 0, before = Rows[0][1] * up[0], sum = 0, from = r - wide, to = r + wide, side = from < 0 ? 1 : -1; from = Mathf.Abs(from);          // over the middle it comes back on the other side
            for (int k = 1; k < Rings; k++)
            {
                float outer = Radius(k, edge), y = (Rows[k][1] + Mathf.Lerp(bumps[i * Rings + k], bumps[(i + 1) * Rings + k], f)) * up[k], rise = (y - before) / (outer - inner);
                if (to > inner) { float d = Mathf.Min(to, outer) - inner; sum += d * (before + rise * d / 2); } if (from > inner) { float d = Mathf.Min(from, outer) - inner; sum += side * d * (before + rise * d / 2); }
                inner = outer; before = y;
            }
            return sum / (2 * wide);
        }

        /// <summary>For the checks: the greatest difference between Height and the points of the drawn mesh, metres.</summary>
        public static float Wrong()
        {
            var c = Ground(); var up = new float[Rings]; System.Array.Fill(up, 1); float most = 0; for (int i = 0; i < (Spokes + 1) * Rings; i++) { var p = c.v[i]; most = Mathf.Max(most, Mathf.Abs(Height(p.x, p.z, Mathf.Sqrt(p.x * p.x + p.z * p.z), up) - p.y)); } return most;
        }

        /// <summary>Hole, rim, cracks, slabs. The order is the order of drawing, for our slanted view: far things first. There is no depth between them.</summary>
        public static Clay Ground()
        {
            var c = new Clay(); const int w = Spokes; int m = Rows.Length; var edge = new float[w + 1]; var lump = new float[(w + 1) * m]; var p = new Vector3[(w + 1) * m];
            for (int i = 0; i < w; i++) edge[i] = 1 + .07f * Mathf.Sin(i * .47f + 1) + .05f * Mathf.Sin(i * 1.1f) + (i % 3 == 0 ? .06f : -.03f) + c.R(-.03f, .03f); edge[w] = edge[0];
            for (int k = 0; k < m; k++) for (int i = 0; i <= w; i++) lump[i * m + k] = i == w ? lump[k] : k is 0 or > 9 ? 0 : k < 5 ? c.R(-.035f, .035f) : c.R(-.012f, .022f);
            edges = edge; bumps = lump;
            for (int i = 0; i <= w; i++) for (int k = 0; k < m; k++) { float a = i * Mathf.PI * 2 / w, r = Rows[k][0] * Mathf.Lerp(1, edge[i], Mathf.Clamp01(Rows[k][0] * 1.2f)); p[i * m + k] = new Vector3(Mathf.Cos(a) * r, Rows[k][1] + lump[i * m + k], Mathf.Sin(a) * r); }
            for (int i = 0; i <= w; i++)
                for (int k = 0; k < m; k++)
                {
                    int l = (i + w - 1) % w, r = (i + 1) % w; var across = p[r * m + k] - p[l * m + k]; var out_ = p[i * m + Mathf.Min(m - 1, k + 1)] - p[i * m + Mathf.Max(0, k - 1)]; var up = k == 0 ? Vector3.up : Vector3.Cross(across, out_).normalized; if (up.y < 0) up = -up;
                    var q = p[i * m + k]; var s = Rows[k]; c.Put(q, up, new Vector4(q.x, 0, q.z, s[6]), new Vector4(0, s[2], s[3], s[4]), new Vector4(0, 0, 0, s[5]), k, -1);
                }
            // far fields first, so the near lip covers what lies behind it
            var fields = new List<(float z, int q)>(); for (int i = 0; i < w; i++) for (int k = 0; k < m - 1; k++) { int q = i * m + k; fields.Add((-(p[q].z + p[q + 1].z + p[q + m].z + p[q + m + 1].z), q)); } fields.Sort();
            foreach (var (_, q) in fields) { if (q % m > 0) c.tri.AddRange(new[] { q, q + m, q + 1 }); c.tri.AddRange(new[] { q + 1, q + m, q + m + 1 }); }

            // Cracks run out from the rim, bend and split.
            for (int i = 0; i < 13; i++) c.Crack((i + c.R(-.3f, .3f)) * Mathf.PI * 2 / 13, 1.02f, c.R(1.75f, 2.55f), c.R(.030f, .058f), 7, i % 2 == 0);

            // Slabs: most stand up like petals with their inner edge high, some slide into the hole, smaller ones lie loose further out; a few lumps rest at the bottom.
            var slabs = new List<(float z, System.Action lay)>();
            for (int i = 0; i < 12; i++)
            {
                float a = (i + c.R(-.22f, .22f)) * Mathf.PI * 2 / 12; float l = c.R(.36f, .52f), wide = c.R(.40f, .54f);
                if (i % 4 == 2) c.Slab(slabs, a, c.R(.88f, .96f), l * .9f, wide * .9f, -c.R(.38f, .55f), -.06f, .09f, .03f); else c.Slab(slabs, a, 1.03f + l * .5f, l, wide, c.R(.32f, .68f), .015f, .12f, c.R(.03f, .07f));
            }
            for (int i = 0; i < 9; i++) c.Slab(slabs, (i + .5f + c.R(-.35f, .35f)) * Mathf.PI * 2 / 9, c.R(1.62f, 1.95f), c.R(.20f, .32f), c.R(.22f, .34f), c.R(.10f, .26f), .03f, .07f, c.R(.07f, .12f));
            for (int i = 0; i < 7; i++) { float a = c.R(0, 6.28f), r = c.R(.15f, .68f), b = c.R(.06f, .12f), y = -.57f + .45f * r * r; var at = new Vector3(Mathf.Cos(a) * r, y + b * .35f, Mathf.Sin(a) * r); slabs.Add((-at.z + 3, () => c.Lump(at, b, new Vector4(1, .85f, 1, .40f), at, .02f, .8f))); }
            // lumps lie inside the hole: before the slabs, each group from far to near
            slabs.Sort((x, y) => (x.z > 2 ? x.z - 100 : x.z).CompareTo(y.z > 2 ? y.z - 100 : y.z)); foreach (var s in slabs) s.lay(); return c;
        }

        /// <summary>A crack on the floor from radius from to radius to, bending, sometimes splitting once.</summary>
        void Crack(float a, float from, float to, float wide, int steps, bool splits)
        {
            float bend = a, t0 = R(0, 6); var line = new Vector3[steps + 1]; for (int k = 0; k <= steps; k++) { float r = Mathf.Lerp(from, to, k / (float)steps); line[k] = new Vector3(Mathf.Cos(bend), 0, Mathf.Sin(bend)) * r; bend += R(-.13f, .13f) + .03f * Mathf.Sin(t0 + k); }
            for (int k = 0; k <= steps; k++)
            {
                float t = k / (float)steps; var go = (line[Mathf.Min(steps, k + 1)] - line[Mathf.Max(0, k - 1)]).normalized; var x = new Vector3(go.z, 0, -go.x) * (wide * (1 - .85f * t) * R(.75f, 1.2f)); float far = Mathf.InverseLerp(1, 2.6f, Mathf.Lerp(from, to, t)), late = .03f + .16f * far;
                foreach (int s in new[] { -1, 1 }) { var q = line[k] + x * s; Put(q, Vector3.up, new Vector4(q.x, 0, q.z, late), new Vector4(2, 1, 1 - .5f * t, s), new Vector4(0, 0, 0, far)); }
                if (k > 0) { int f = v.Count - 4; tri.AddRange(new[] { f, f + 2, f + 1, f + 1, f + 2, f + 3 }); }
                // the split is laid after its stem: remember where
            }
            if (splits) { int k = steps / 2; var q = line[k]; float b = Mathf.Atan2(q.z, q.x); Crack(b + .02f, q.magnitude, Mathf.Min(2.5f, q.magnitude + R(.35f, .7f)), wide * .55f, 4, false); }
        }

        /// <summary>A slab of broken paving, hinged on its outer or inner edge; it is laid when its list is sorted.</summary>
        void Slab(List<(float z, System.Action lay)> slabs, float a, float r, float l, float wide, float tilt, float lift, float thick, float wait)
        {
            var out_ = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var x = new Vector3(-out_.z, 0, out_.x); const int e = 6; var top = new Vector3[e]; var low = new Vector3[e]; var was = new Vector4[e]; var none = new Vector4[e]; float s = Mathf.Sin(tilt), k = Mathf.Cos(tilt), skew = R(-.10f, .10f), hinge = l / 2;
            for (int i = 0; i < e; i++)
            {
                float b = (i + .5f + R(-.34f, .34f)) * Mathf.PI * 2 / e, big = R(.78f, 1.16f), u = Mathf.Cos(b) * l * .56f * big, t = Mathf.Sin(b) * wide * .56f * big; was[i] = none[i] = out_ * (r + u) + x * t; was[i].w = none[i].w = wait;
                // turned around its outer edge (or around the inner one if it slides down)
                float turn = tilt > 0 ? hinge : -hinge * .2f, d = u - turn; Vector3 P(float h) => out_ * (r + turn + d * k + h * s) + x * t + Vector3.up * (lift - d * s + h * k + t * skew); top[i] = P(0); low[i] = P(-thick);
                if (tilt > 0) { top[i].y = Mathf.Max(top[i].y, .012f); low[i].y = Mathf.Max(low[i].y, 0); }
            }
            slabs.Add((-r * Mathf.Sin(a), () =>
            {
                var mid = Vector3.zero; foreach (var q in top) mid += q / e; mid -= Vector3.up * thick * .5f; float tone = R(.84f, 1.12f), glow = r < 1.5f ? .55f : .1f;
                // its shadow on the ground, then the sides, then the paving on top
                if (tilt > 0) { var dark = new Vector3[e]; var foot = Vector3.zero; foreach (var q in low) foot += q / e; for (int i = 0; i < e; i++) { dark[i] = foot + (low[i] - foot) * 1.22f + new Vector3(.03f, 0, -.035f); dark[i].y = .002f; } Face(Vector3.down, new Vector4(0, 1, .55f, .12f), dark, was, default, 0); }
                for (int i = 0; i < e; i++) { int j = (i + 1) % e; Face(mid, new Vector4(1, .45f, 1, .50f), new[] { top[i], top[j], low[j], low[i] }, new[] { was[i], was[j], none[j], none[i] }, new Vector4(0, 0, 0, glow), .8f); }
                Face(mid, new Vector4(1, 0, 1, tone), top, was, default, 1.5f);
            }));
        }

        /// <summary>The floor under Lin's Fire Dome (owner, 29 December 2026: "u see the cradle is better?"): cracks that glow, slabs that break up and stand, pieces lying loose. The radius of the dome's foot is 1. Nothing inside it: a dark middle looked like a hole (owner, 28 December 2026).</summary>
        public static Clay Foot()
        {
            var c = new Clay(); for (int i = 0; i < 15; i++) c.Crack((i + c.R(-.3f, .3f)) * Mathf.PI * 2 / 15, c.R(.94f, 1.02f), c.R(1.42f, 1.85f), c.R(.055f, .085f), 6, i % 2 == 0);
            // Short breaks that run round between them, so that the outline of the burnt floor is a broken one.
            for (int i = 0; i < 20; i++) { float a = (i + c.R(-.3f, .3f)) * Mathf.PI * 2 / 20; c.Crack(a, c.R(.97f, 1.04f), c.R(1.14f, 1.28f), c.R(.030f, .048f), 3, false); }
            var slabs = new List<(float z, System.Action lay)>();
            for (int i = 0; i < 11; i++) c.Slab(slabs, (i + c.R(-.25f, .25f)) * Mathf.PI * 2 / 11, c.R(1.16f, 1.30f), c.R(.24f, .36f), c.R(.26f, .40f), c.R(.45f, .95f), .02f, .12f, c.R(.02f, .10f));
            for (int i = 0; i < 9; i++) c.Slab(slabs, (i + .5f + c.R(-.35f, .35f)) * Mathf.PI * 2 / 9, c.R(1.52f, 1.85f), c.R(.11f, .19f), c.R(.12f, .20f), c.R(.15f, .5f), .015f, .065f, c.R(.08f, .16f));
            slabs.Sort((x, y) => x.z.CompareTo(y.z)); foreach (var s in slabs) s.lay(); return c;
        }

        /// <summary>The broken rim of a marker. The radius 1 is the rim, reach metres: everything is divided by it, so the pieces keep their size on a small and a large circle.</summary>
        public static Clay Rim(float reach, int pieces)
        {
            var c = new Clay(); float u = 1 / reach;
            for (int i = 0; i < pieces; i++) c.Crack((i + c.R(-.3f, .3f)) * Mathf.PI * 2 / pieces, 1 - c.R(.20f, .45f) * u, 1 + c.R(.35f, .75f) * u, c.R(.055f, .085f) * u, 5, i % 3 == 0);          // across the line
            // Along the line: broken stretches with gaps, a little off it.
            for (int i = 0; i < pieces; i++)
            {
                float from = (i + c.R(-.2f, .2f)) * Mathf.PI * 2 / pieces, span = c.R(.55f, .85f) * Mathf.PI * 2 / pieces, off = c.R(-.05f, .05f) * u, wide = c.R(.040f, .062f) * u;
                for (int k = 0; k <= 4; k++)
                {
                    float a = from + span * k / 4, r = 1 + off + c.R(-.04f, .04f) * u; var out_ = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); float thick = wide * (1 - .7f * Mathf.Abs(k - 2) / 2f);
                    foreach (int s in new[] { -1, 1 }) { var q = out_ * (r + thick * s); c.Put(q, Vector3.up, new Vector4(q.x, 0, q.z, .03f), new Vector4(2, 1, 1, s), new Vector4(0, 0, 0, .1f)); }
                    if (k > 0) { int f = c.v.Count - 4; c.tri.AddRange(new[] { f, f + 2, f + 1, f + 1, f + 2, f + 3 }); }
                }
            }
            var slabs = new List<(float z, System.Action lay)>();
            for (int i = 0; i < pieces; i++) { bool big = i % 3 == 0; c.Slab(slabs, (i + .5f + c.R(-.3f, .3f)) * Mathf.PI * 2 / pieces, 1 + c.R(.08f, .20f) * u, c.R(.20f, .28f) * (big ? 1.35f : 1) * u, c.R(.28f, .40f) * (big ? 1.3f : 1) * u, c.R(.40f, .85f), .012f * u, .14f * u, c.R(0, .07f)); }
            // Small chips that lie loose on both sides of the line.
            for (int i = 0; i < pieces; i++) c.Slab(slabs, c.R(0, Mathf.PI * 2), 1 + c.R(-.22f, .46f) * u, c.R(.07f, .13f) * u, c.R(.08f, .15f) * u, c.R(.15f, .5f), .012f * u, .045f * u, c.R(.02f, .12f));
            slabs.Sort((x, y) => x.z.CompareTo(y.z)); foreach (var s in slabs) s.lay(); return c;
        }

        /// <summary>One loose stone around its own middle, radius about 1, drawn where its mesh is put.</summary>
        public static Clay Rock() { var c = new Clay(); c.Lump(default, 1, new Vector4(3, .55f, 0, .95f), default, 0, .8f, true); return c; }

        /// <summary>A crooked block. Lying still it grows out of the floor at its place.</summary>
        void Lump(Vector3 at, float big, Vector4 what, Vector3 from, float wait, float glow, bool flies = false, Vector4 speed = default)
        {
            var q = new Vector3[8]; float ca = Mathf.Cos(R(0, 6)), sa = Mathf.Sin(R(0, 6)); var size = new Vector3(R(.75f, 1.2f), R(.5f, .8f), R(.7f, 1.1f)) * big; float norm = Mathf.Sqrt(ca * ca + sa * sa) + .001f; ca /= norm; sa /= norm;
            for (int i = 0; i < 8; i++) { var d = new Vector3((i & 1) * 2 - 1, (i >> 1 & 1) * 2 - 1, (i >> 2) * 2 - 1); d = Vector3.Scale(d, size) * R(.72f, 1.05f); if (d.y > 0) { d.x *= .78f; d.z *= .78f; } q[i] = (flies ? Vector3.zero : at) + new Vector3(d.x * ca - d.z * sa, d.y, d.x * sa + d.z * ca); }
            var mid = flies ? Vector3.zero : at; var f = new[] { 0, 1, 3, 2, 4, 5, 7, 6, 0, 1, 5, 4, 2, 3, 7, 6, 0, 2, 6, 4, 1, 3, 7, 5 }; Vector4 was = flies ? speed : new Vector4(from.x, 0, from.z, wait), begin = flies ? new Vector4(from.x, from.y, from.z, glow) : new Vector4(0, 0, 0, glow);
            for (int i = 0; i < 24; i += 4) Face(mid, what, new[] { q[f[i]], q[f[i + 1]], q[f[i + 2]], q[f[i + 3]] }, new[] { was, was, was, was }, begin, 1);
        }

        /// <summary>Stones that are thrown: a few heavy ones, many small. The small ones fly further.</summary>
        public static Clay Stones()
        {
            var c = new Clay();
            for (int i = 0; i < 26; i++)
            {
                float a = (i * .382f + c.R(-.05f, .05f)) * Mathf.PI * 2, big = i < 5 ? c.R(.095f, .135f) : i < 13 ? c.R(.055f, .085f) : c.R(.024f, .045f), up = i < 5 ? c.R(2.6f, 3.6f) : c.R(3.0f, 5.4f), r = c.R(.35f, .8f), air = 2 * up / 14, go = c.R(1.45f, i < 5 ? 1.75f : 2.5f); var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); float v = (go - r) / air;
                c.Lump(default, big, new Vector4(3, .55f, big * .55f, .95f), d * r, 0, .5f, true, new Vector4(d.x * v, up, d.z * v, c.R(5, 11) * (i % 2 == 0 ? 1 : -1)));
            }
            return c;
        }

        /// <summary>Left and right changed. A negative size of the drawn mesh will not do: Unity then leaves out the front faces instead of the back ones, and there is no hole to be seen.</summary>
        public Clay Mirror()
        {
            for (int i = 0; i < v.Count; i++) { var p = v[i]; p.x = -p.x; v[i] = p; p = n[i]; p.x = -p.x; n[i] = p; var f = flat[i]; f.x = -f.x; flat[i] = f; }
            for (int i = 0; i < tri.Count; i += 3) (tri[i + 1], tri[i + 2]) = (tri[i + 2], tri[i + 1]); return this;
        }

        public Mesh Make(string name)
        {
            var m = new Mesh { name = name }; m.SetVertices(v); m.SetNormals(n); m.SetTangents(flat); m.SetUVs(0, kind); m.SetUVs(1, start); m.SetUVs(2, edge); m.SetTriangles(tri, 0); m.bounds = new Bounds(Vector3.up * .5f, new Vector3(5.4f, 2.4f, 5.4f)); m.UploadMeshData(true); return m;
        }
    }
}
