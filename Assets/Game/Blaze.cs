using System.Collections.Generic;
using UnityEngine;

/// <summary>Which cold fire: none, the blue-green of the enemies, or the grey blue water of Lielle. Counts as true if it is cold at all. tint: what Fire.shader reads in blue.</summary>
public readonly struct Cool
{
    public readonly float tint; Cool(float t) => tint = t;
    public static readonly Cool Enemy = new(1), Water = new(.85f);
    public static implicit operator bool(Cool c) => c.tint > 0;
    public static implicit operator Cool(bool cold) => cold ? Enemy : default;
}

/// <summary>One fire for everything: hits, arcs, the dome, wings and the phoenix are all made of the same strips of flame (Fire.shader), collected during a picture and drawn as a single mesh.
/// Strips can be laid by hand for one picture (Strip, Wing, Bird, Spiral), or thrown as tongues that live by themselves (Throw, Burst, Wall).</summary>
[DefaultExecutionOrder(500)]
public class Blaze : MonoBehaviour
{
    static readonly List<Vector3> v = new(); static readonly List<Vector2> uv = new(), more = new(); static readonly List<Color> c = new(); static readonly List<int> tri = new(); static readonly List<Tongue> tongues = new();
    public Material skin; Mesh mesh;

    /// <summary>The line of the next strip, from the root to the end, and how wide it is at each point (used if own is set).</summary>
    public static readonly Vector3[] P = new Vector3[64]; static readonly float[] W = new float[64];

    /// <summary>Seconds of the picture, not slowed down. In the checks every picture counts the same.</summary>
    public static float Real => Fx.Paused ? 0 : Time.captureFramerate > 0 ? 1f / Time.captureFramerate : Time.unscaledDeltaTime;
    /// <summary>The clock of the flames that go on in slow motion. It stands still while the game is paused.</summary>
    static float Now { get { if (seen != Time.frameCount) { seen = Time.frameCount; now += Real; } return now; } } static float now; static int seen = -1;

    /// <summary>How deep a bird is layered: 1 in the air, almost 0 lying on the floor.</summary>
    public static float Flat = 1;
    /// <summary>How fine the fire is torn along a strip: 1 like on the fists, less for long feathers, so their shape stays.</summary>
    static float grain = 1;

    struct Tongue { public Vector3 at, way, bend, drift; public float wide, life, age, heat, own; public Cool cold; }

    void Awake() { tongues.Clear(); Clear(); mesh = new Mesh { name = "Fire" }; mesh.MarkDynamic(); }
    void OnDestroy() => Destroy(mesh);
    static void Clear() { v.Clear(); uv.Clear(); more.Clear(); c.Clear(); tri.Clear(); }

    /// <summary>Puts everything collected into a mesh.</summary>
    public static bool Bake(Mesh into)
    {
        into.Clear(); if (tri.Count == 0) return false;
        into.SetVertices(v); into.SetUVs(0, uv); into.SetUVs(1, more); into.SetColors(c); into.SetTriangles(tri, 0); into.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f); Clear(); return true;
    }

    void LateUpdate() { Fly(Time.deltaTime); if (Bake(mesh)) Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, null, false, false); }

    /// <summary>Moves the thrown tongues on and lays them for this picture.</summary>
    static void Fly(float dt)
    {
        for (int i = tongues.Count - 1; i >= 0; i--)
        {
            var g = tongues[i]; g.age += dt; if (g.age >= g.life) { tongues.RemoveAt(i); continue; }
            tongues[i] = g; if (g.age < 0) continue;
            float a = g.age / g.life, out_ = 1 - (1 - a) * (1 - a) * (1 - a), root = a * a * .80f; var at = g.at + g.drift * g.age;
            for (int k = 0; k < 9; k++) { float s = Mathf.Lerp(root, 1, k / 8f) * out_; P[k] = at + g.way * s + g.bend * (s * s); }
            Strip(9, g.wide * (1 - .35f * a), .04f + .22f * a, 1, g.heat, g.own, Mathf.InverseLerp(.55f, 1, a), g.cold);
        }
    }

    // ---------------------------------------------------------------- strips for one picture

    /// <summary>Lays a strip of flame along the first n points of P. from, to: how old the flame is at root and end (a high end is torn, a low one solid); shaped: use the widths in W, or the ones given here, instead of the usual tongue.</summary>
    public static void Strip(int n, float wide, float from, float to, float heat, float seed, float gone = 0, Cool cold = default, Vector3 eye = default, bool shaped = false, bool white = false, float[] widths = null)
    {
        if (gone >= 1 || wide <= .001f || v.Count > 60000) return;
        if (eye == default) eye = FollowCam.Near; var form = widths ?? W; shaped |= widths != null; Vector3 side = Vector3.zero; float far = 0; int first = v.Count; var tint = new Color(heat, gone, cold.tint, white ? 1 : 0);
        for (int i = 0; i < n; i++)
        {
            var go = P[Mathf.Min(n - 1, i + 1)] - P[Mathf.Max(0, i - 1)]; var s = Vector3.Cross(go, eye); if (s.sqrMagnitude > 1e-9f) { s = s.normalized; if (i > 0 && Vector3.Dot(s, side) < 0) s = -s; side = s; }
            if (i > 0) far += (P[i] - P[i - 1]).magnitude;
            float t = i / (n - 1f), w = wide * (shaped ? form[i] : Mathf.Lerp(.42f, 1, Mathf.SmoothStep(0, 1, t * 3.2f)) * (1 + .30f * Mathf.Sin(Mathf.Min(1, t * 1.5f) * Mathf.PI)));
            if (!shaped && !white && t < .16f) { float e = 1 - t / .16f; w *= Mathf.Sqrt(Mathf.Max(.0004f, 1 - e * e)); }                              // no cut-off roots
            if (!shaped && !white && to < .95f && t > .55f) { float e = (t - .55f) / .45f; w *= Mathf.Sqrt(Mathf.Max(.0004f, 1 - e * e)); }          // solid feathers end in a point
            for (int k = 0; k < 3; k++) { v.Add(P[i] + side * (w * (k - 1)) + eye * (k == 1 ? w * .4f : 0)); uv.Add(new Vector2(Mathf.Lerp(from, to, t), k * .5f)); more.Add(new Vector2(far * .105f / wide * grain, seed)); c.Add(tint); }
            if (i > 0) { int q = first + i * 3; tri.Add(q - 3); tri.Add(q); tri.Add(q - 2); tri.Add(q - 2); tri.Add(q); tri.Add(q + 1); tri.Add(q - 2); tri.Add(q + 1); tri.Add(q - 1); tri.Add(q - 1); tri.Add(q + 1); tri.Add(q + 2); }
        }
    }

    /// <summary>A strip that winds up around a middle line. turns: how often it goes round; r0, r1: radius below and above; belly: more radius halfway.</summary>
    public static void Spiral(Vector3 foot, float high, float r0, float r1, float belly, float start, float turns, float wide, float to, float heat, float seed, float gone = 0, Cool cold = default, float low = 0, float top = 1)
    {
        const int n = 34;
        for (int i = 0; i < n; i++) { float t = Mathf.Lerp(low, top, i / (n - 1f)), a = start + turns * t * Mathf.PI * 2, r = Mathf.Lerp(r0, r1, t) + belly * Mathf.Sin(t * Mathf.PI); P[i] = foot + new Vector3(Mathf.Cos(a) * r, high * t, Mathf.Sin(a) * r); }
        Strip(n, wide, 0, to, heat, seed, gone, cold);
    }

    /// <summary>A standing fire, for one picture: tongues that are born broad at the foot, sway and curl in while they climb, tear off and are eaten, each in its own time. Never straight.
    /// t: seconds it burns already; power: 0 out .. 1 full; high, wide: metres.</summary>
    public static void Column(Vector3 foot, float high, float wide, float t, float power, float seed, Cool cold = default)
    {
        if (power <= .02f) return; const int n = 16, count = 11; var x = FollowCam.View * Vector3.right; static float R(float s) { s = Mathf.Sin(s) * 43758.5f; return s - Mathf.Floor(s); }
        for (int i = 0; i < count; i++)
        {
            float age = t * 1.25f + i * .618f, turn = Mathf.Floor(age), a = age - turn, own = seed + i * 7.3f + turn * 3.1f, r0 = R(own), r1 = R(own + 1), r2 = R(own + 2), side = r1 < .5f ? -1 : 1;
            float root = high * .38f * a * a, tall = high * (.34f + .42f * r0) * Mathf.SmoothStep(.25f, 1, a * 2.4f) * (.35f + .65f * power), start = r1 * 6.283f + t * 1.1f * side, r = wide * (.15f + .62f * r2), fat = wide * (.36f + .20f * r1) * (.45f + .55f * power);
            for (int k = 0; k < n; k++)
            {
                float s = k / (n - 1f), w = start + side * s * 1.9f, near = r * (1 - .72f * s) * (1 - .5f * a), curl = side * s * s * wide * (.30f + .55f * r2) * Mathf.Sin(s * 4.4f - t * 5.5f + own) + wide * .20f * s * Mathf.Sin(s * 8 - t * 8 + own * 2);
                P[k] = foot + new Vector3(Mathf.Cos(w) * near, root + tall * s, Mathf.Sin(w) * near) + x * curl; float e = Mathf.Clamp01(s / .22f); W[k] = Mathf.Sqrt(Mathf.Max(.002f, 1 - (1 - e) * (1 - e))) * Mathf.Lerp(1, .22f, Mathf.Pow(s, .9f)) * (1 + .16f * Mathf.Sin(s * 9 - t * 9 + own));
            }
            Strip(n, fat, .02f + .16f * a, 1.05f, .80f, own, Mathf.Max(Mathf.InverseLerp(.42f, 1, a), (1 - power) * .8f), cold, default, true);
        }
    }

    // ---------------------------------------------------------------- wings and the phoenix

    /// <summary>How the wings are held. beat: degrees the arm is raised; lag: degrees the hand hangs behind; sweep: how the feathers bend against the air; fold: 0 spread .. 1 closed.</summary>
    public struct Flap
    {
        public float beat, lag, sweep, fold;
        /// <summary>A beating wing; w: where in the beat (radians); strong: degrees.</summary>
        public static Flap Beat(float w, float strong, float mid = 10, float fold = 0) => new() { beat = mid + strong * Mathf.Cos(w), lag = strong * 1.15f * Mathf.Cos(w - 1), sweep = strong * Mathf.Sin(w), fold = fold };
        public static Flap Mix(Flap a, Flap b, float t) => new() { beat = Mathf.Lerp(a.beat, b.beat, t), lag = Mathf.Lerp(a.lag, b.lag, t), sweep = Mathf.Lerp(a.sweep, b.sweep, t), fold = Mathf.Lerp(a.fold, b.fold, t) };
        public static readonly Flap Shut = new() { beat = -52, lag = -60, sweep = 0, fold = 1 }, Dive = new() { beat = 46, lag = 30, sweep = -30, fold = .45f };
    }

    static Vector2 Turn(Vector2 p, float degrees) { float a = degrees * Mathf.Deg2Rad, s = Mathf.Sin(a), k = Mathf.Cos(a); return new(p.x * k - p.y * s, p.x * s + p.y * k); }
    static readonly Vector2[] Bones = { new(0, 0), new(.30f, .12f), new(.70f, .36f), new(1.02f, .40f) };
    static Vector2 Arm(float t)
    {
        float x = Mathf.Clamp01(t) * 3; int i = Mathf.Min(2, (int)x); float f = x - i; Vector2 a = Bones[Mathf.Max(0, i - 1)], b = Bones[i], k = Bones[i + 1], d = Bones[Mathf.Min(3, i + 2)];
        return .5f * (2 * b + (k - a) * f + (2 * a - 5 * b + 4 * k - d) * (f * f) + (3 * b - a - 3 * k + d) * (f * f * f));
    }

    /// <summary>A wing of flames. at: the shoulder; view: its plane, x to the side, z away from us; side: 1 right, -1 left.</summary>
    public static void Wing(Vector3 at, Quaternion view, float size, float side, Flap f, float heat, float seed, float gone = 0, Cool cold = default)
    {
        grain = .42f; var eye = view * Vector3.back; float time = Now, hand = f.lag - 66 * f.fold; Vector2 wrist = Bones[2];
        float Bent(float t) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.42f, .85f, t));
        Vector2 Spot(float t) { var p = Arm(t) * new Vector2(1 - .25f * f.fold, 1); p = Vector2.Lerp(p, wrist + Turn(p - wrist, hand), Bent(t)); return Turn(p, f.beat); }
        Vector3 World(Vector2 p, float near) => at + view * new Vector3(p.x * side * size, p.y * size, -near * size * Flat);
        void Row(int count, float longer, float wide, float near, float drop, float torn)
        {
            for (int i = count - 1; i >= 0; i--)
            {
                float t = (i + .5f) / count, a = Mathf.Lerp(-104, 16, Mathf.Pow(t, 1.25f)) + f.beat + hand * Bent(t), l = longer * Mathf.Lerp(.60f, 1.30f, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.1f, .72f, t))) * (t > .9f ? .9f : 1) * (1 - .30f * f.fold); var p = Spot(.04f + .96f * t) + new Vector2(0, drop); const int n = 10;
                for (int k = 0; k < n; k++)
                {
                    float s = k / (n - 1f), way = (a + (14 - f.sweep * .9f) * s * s + 7 * s * Mathf.Sin(time * 7 + i * 1.3f + seed - s * 4)) * Mathf.Deg2Rad; P[k] = World(p, near + .01f * i / count); p += new Vector2(Mathf.Cos(way), Mathf.Sin(way)) * (l / (n - 1));
                }
                Strip(n, wide * size, 0, torn, heat, seed + i * 3.1f + near * 50, gone, cold, eye);
            }
        }
        Row(14, 1.10f, .135f, 0, 0, .74f); Row(10, .52f, .12f, .05f, .01f, .66f);
        for (int k = 0; k < 14; k++) P[k] = World(Spot(k / 13f), .10f); Strip(14, .092f * size, 0, .50f, Mathf.Min(1, heat + .3f), seed + 77, gone, cold, eye); grain = 1;
    }

    static readonly Vector2[] Spine = { new(.09f, .84f), new(.0f, .82f), new(-.06f, .66f), new(-.045f, .47f), new(.0f, .25f), new(.0f, .02f), new(-.01f, -.22f), new(-.02f, -.50f) };
    static readonly float[] Thick = { .060f, .104f, .092f, .112f, .190f, .195f, .125f, .06f };

    /// <summary>The phoenix, nothing but flames in the shape of a bird. at: its breast; view: its plane; side: which way it looks; shown: 0 only the wings, then the neck grows out .. 1 whole bird.</summary>
    public static void Bird(Vector3 at, Quaternion view, float size, float side, Flap f, float shown, float heat, float seed, float gone = 0)
    {
        var eye = view * Vector3.back; float time = Now; Vector3 World(float x, float y, float near) => at + view * new Vector3(x * side * size, y * size, -near * size * Flat);
        float Grow(float y) => y > .2f ? Mathf.Lerp(.2f, y, shown) : y;
        grain = .40f;
        if (shown > .02f)
            for (int i = -3; i <= 3; i++)                                    // long plumes stream behind it
            {
                float l = (1.75f - .22f * Mathf.Abs(i)) * shown; const int n = 16; var p = new Vector2(-.01f + .025f * i, -.36f);
                for (int k = 0; k < n; k++) { float s = k / (n - 1f), a = (-90 + i * 12 + i * 16 * s + 26 * s * Mathf.Sin(time * 4.2f + i * 1.1f - s * 4.5f) - f.sweep * .25f * s) * Mathf.Deg2Rad; P[k] = World(p.x, p.y, -.02f); p += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (l / (n - 1)); }
                Strip(n, .115f * size, 0, .84f, heat, seed + 20 + i * 5, gone, false, eye);
            }
        Wing(World(.10f * side, .20f, 0), view, size, 1, f, heat, seed, gone); Wing(World(-.10f * side, .20f, 0), view, size, -1, f, heat, seed + 9, gone);
        if (shown <= .02f) return;
        const int m = 22; grain = .8f;
        for (int k = 0; k < m; k++)
        {
            float x = k / (m - 1f) * 7; int i = Mathf.Min(6, (int)x); float s = x - i; Vector2 a = Spine[Mathf.Max(0, i - 1)], b = Spine[i], d = Spine[i + 1], e = Spine[Mathf.Min(7, i + 2)];
            var p = .5f * (2 * b + (d - a) * s + (2 * a - 5 * b + 4 * d - e) * (s * s) + (3 * b - a - 3 * d + e) * (s * s * s)); P[k] = World(p.x, Grow(p.y), .12f); W[k] = Mathf.Lerp(Thick[i], Thick[i + 1], Mathf.SmoothStep(0, 1, s)) * 1.25f;
        }
        Strip(m, size, .06f, .46f, heat * .75f, seed + 60, gone, false, eye, true);
        for (int r = 2; r >= 0; r--) for (int i = -1; i <= 1; i++)            // feathers of the breast
        {
            float x = i * .085f * (1 - .15f * r), y = .20f - .16f * r - Mathf.Abs(i) * .02f; for (int k = 0; k < 6; k++) P[k] = World(x + i * .012f * k, y - .055f * k, .17f - .01f * r); Strip(6, .072f * size, .05f, .80f, heat, seed + r * 7 + i * 3, gone, false, eye);
        }
        for (int i = 4; i >= 0; i--)                                          // crest
        {
            float l = .62f - .07f * i; var p = new Vector2(.03f - .022f * i, .88f - .012f * i);
            for (int k = 0; k < 9; k++) { float s = k / 8f, a = (102 + 15 * i + 42 * s + 9 * s * Mathf.Sin(time * 6 + i - s * 3)) * Mathf.Deg2Rad; P[k] = World(p.x, Grow(p.y), .13f); p += new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (l / 8); }
            Strip(9, .062f * size * shown, 0, .82f, heat, seed + 40 + i * 4, gone, false, eye);
        }
        for (int k = 0; k < 7; k++) { float s = k / 6f; P[k] = World(.10f + .21f * s, Grow(.855f - .085f * s * s), .15f); W[k] = .058f * Mathf.Sqrt(1 - s * .97f); } Strip(7, size, 0, .16f, 1, seed + 31, gone, false, eye, true);       // beak
        if (gone < .4f) { for (int k = 0; k < 3; k++) P[k] = World(.050f + .035f * k, Grow(.862f + .012f * k), .20f); Strip(3, .024f * size * shown, 0, 1, 1, 0, 0, false, eye, false, true); }
        grain = 1;
    }

    // ---------------------------------------------------------------- tongues that live by themselves

    /// <summary>One tongue shoots out from a spot, bends, and is eaten up from its root.</summary>
    public static void Throw(Vector3 at, Vector3 way, Vector3 bend, Vector3 drift, float wide, float life, Cool cold, float heat = .9f, float wait = 0) =>
        tongues.Add(new Tongue { at = at, way = way, bend = bend, drift = drift, wide = wide, life = life, age = -wait, heat = heat, own = Random.Range(0, 60f), cold = cold });

    /// <summary>Tongues into all directions, all curling the same way round. away: they are longer to this side.</summary>
    public static void Burst(Vector3 at, Vector3 away, int count, float size, float life, Cool cold)
    {
        var view = FollowCam.View; var lean = Quaternion.Inverse(view) * away; float spin = Random.value < .5f ? -1 : 1, start = Random.Range(0, 360);
        for (int i = 0; i < count; i++)
        {
            float a = (start + (i + Random.Range(-.3f, .3f)) * 360 / count) * Mathf.Deg2Rad; var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a)); float l = size * Random.Range(.55f, 1) * (1 + .55f * Mathf.Max(-.6f, Vector3.Dot(d, lean))); if (Vector3.Dot(d, lean) < -.15f) l *= .4f;          // those that would fly back over the one who strikes stay short: no fire before a face
            Throw(at + view * (d * size * .06f + Vector3.back * .02f * i), view * d * l, view * new Vector3(-d.y, d.x) * (spin * l * Random.Range(.25f, .60f)), Vector3.up * .5f, size * Random.Range(.13f, .20f), life * Random.Range(.8f, 1.15f), cold);
        }
    }

    /// <summary>A ring of flames that runs outwards over the floor.</summary>
    public static void Wall(Vector3 foot, float from, float to, float high, int count, float life, Cool cold, float wait = 0)
    {
        for (int i = 0; i < count; i++)
        {
            float a = (i + Random.Range(-.3f, .3f)) * Mathf.PI * 2 / count; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); float h = high * Random.Range(.6f, 1.15f);
            Throw(foot + d * from, Vector3.up * h + d * h * .15f, d * h * .55f + Vector3.Cross(Vector3.up, d) * h * .25f, d * ((to - from) / life), high * Random.Range(.21f, .30f), life * Random.Range(.8f, 1.1f), cold, .9f, wait);
        }
    }
}
