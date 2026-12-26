using System.Collections.Generic;
using UnityEngine;

/// <summary>The fire phoenix, built like a real bird: arm, wrist and hand with ten long primaries, secondaries on the forearm, three rows of coverts like roof tiles, a feathered body with a curved neck, crest, beak and long plumes. Made in code; Phoenix.shader bends the wings (the hand lags behind the arm) and burns the feather ends.</summary>
public static class Phoenix
{
    static readonly int Move = Shader.PropertyToID("_Move"), Fire = Shader.PropertyToID("_Fire");
    static Mesh body, wing;
    public static Mesh Trunk => body ? body : body = Body(); public static Mesh Wing => wing ? wing : wing = MakeWing();

    /// <summary>Where all parts stand at a moment. a: age 0..1; burst: it rears up over the enemy and burns away, otherwise it rises behind her and dives. way: which way and how far it dives.</summary>
    public static void Place(float a, bool burst, Vector3 at, float size, float way, Quaternion view, float own, MaterialPropertyBlock look, out Matrix4x4 trunk, out Matrix4x4 right, out Matrix4x4 left)
    {
        float Smooth(float x) => Mathf.SmoothStep(0, 1, x); float side = Mathf.Sign(way), up = Smooth(a / .34f), dive = burst ? 0 : Smooth((a - .66f) / .34f);
        // Wings: folded while it rises, one mighty beat that opens them, a slow hover, swept back for the dive.
        float beat, fold, lag, sweep;
        if (burst) { float w = a * 10.5f; beat = 26 * Mathf.Cos(w) + 8; lag = 30 * Mathf.Cos(w - 1.0f) - 4; fold = 0; sweep = 20 * Mathf.Sin(w); }
        else
        {
            float w = (a - .16f) * 11; float live = Smooth((a - .10f) / .2f); beat = Mathf.Lerp(-58, 24 * Mathf.Cos(w) + 10, live); lag = Mathf.Lerp(-70, 30 * Mathf.Cos(w - 1.0f) - 2, live); fold = 1 - Smooth(a / .26f); sweep = 22 * Mathf.Sin(w) * live;
            beat = Mathf.Lerp(beat, 34, dive); lag = Mathf.Lerp(lag, 26, dive); fold = Mathf.Max(fold, dive * .55f); sweep = Mathf.Lerp(sweep, -38, dive);
        }
        float big = size * (burst ? .80f + .35f * Mathf.Sqrt(a) : Mathf.Lerp(.45f, 1, up)), bob = burst ? 0 : -.05f * beat / 26;
        var spot = at + new Vector3(way * dive, burst ? .30f * a : -.75f + 1.05f * up + bob - .75f * dive, 0);
        var turn = Quaternion.Slerp(Quaternion.identity, view, .7f) * Quaternion.Euler(10 * dive, side * (burst ? 8 : 20), side * -62 * dive);
        look.SetVector(Move, new Vector4(beat, lag, sweep, fold)); look.SetVector(Fire, new Vector4(burst ? Mathf.InverseLerp(.42f, 1, a) : 0, own, burst ? 1 : Mathf.Clamp01(a * 6), side));
        trunk = Matrix4x4.TRS(spot, turn, new Vector3(big * side, big, big));
        right = Matrix4x4.TRS(spot + turn * new Vector3(.10f, .20f, .0f) * big, turn, Vector3.one * big); left = Matrix4x4.TRS(spot + turn * new Vector3(-.10f, .20f, .0f) * big, turn, new Vector3(-big, big, big));
    }

    /// <summary>Collects feathers. Corner data: uv (across, along), colour (place on the wing 0..1, chance, layer, kind: 1 wing, .5 tail, 0 body).</summary>
    class Skin
    {
        public readonly List<Vector3> v = new(), n = new(); public readonly List<Vector2> uv = new(); public readonly List<Color> c = new(); public readonly List<int> tri = new(); readonly System.Random dice = new(4);
        public float Dice(float a, float b) => a + (float)dice.NextDouble() * (b - a);

        /// <summary>way: where it points; face: where its outer side looks; point: 0 round tip .. 1 pointed; droop: degrees it bends in its plane; lift: how far the tip stands off the body.</summary>
        public void Feather(Vector3 root, Vector3 way, Vector3 face, float length, float wide, float point, float droop, float lift, float place, float layer, float kind)
        {
            const int n_ = 14, m = 5; int first = v.Count; float chance = Dice(0, 1); way = way.normalized; face = Vector3.ProjectOnPlane(face, way).normalized; var side0 = Vector3.Cross(face, way); var p = root;
            for (int i = 0; i <= n_; i++)
            {
                float t = i / (float)n_, a = droop * t * t * Mathf.Deg2Rad; var go = way * Mathf.Cos(a) + side0 * Mathf.Sin(a); var side = side0 * Mathf.Cos(a) - way * Mathf.Sin(a); if (i > 0) p += go * length / n_ + face * (lift * 2 * t / n_);
                // narrow quill, full vane, then the tip
                float tip = Mathf.Lerp(Mathf.Sqrt(Mathf.Max(0, 1 - Mathf.Pow(Mathf.InverseLerp(.72f, 1, t), 2))), Mathf.Pow(1 - Mathf.InverseLerp(.45f, 1, t), .8f), point), w = wide * Mathf.Lerp(.35f, 1, Mathf.SmoothStep(0, 1, t / .28f)) * tip + .002f;
                for (int k = 0; k < m; k++)
                {
                    float x = k / (m - 1f) * 2 - 1; v.Add(p + side * (w * x) + face * (w * .30f * (1 - x * x) - w * .10f * x)); n.Add((face + side * (x * .55f) + go * -.1f).normalized); uv.Add(new Vector2(x * .5f + .5f, t)); c.Add(new Color(place, chance, layer, kind));
                    if (i < n_ && k < m - 1) { int q = first + i * m + k; tri.AddRange(new[] { q, q + m, q + 1, q + 1, q + m, q + m + 1 }); }
                }
            }
        }
        public Mesh Make(string name) { var mesh = new Mesh { name = name, vertices = v.ToArray(), normals = n.ToArray(), uv = uv.ToArray(), colors = c.ToArray(), triangles = tri.ToArray(), bounds = new Bounds(Vector3.zero, Vector3.one * 8) }; return mesh; }
    }

    static Vector3 Way(float degrees, float z = 0) => new(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad), z);

    /// <summary>The bones of the right wing, spread: shoulder, elbow, wrist, tip of the hand.</summary>
    static Vector3 Arm(float t)
    {
        var p = new[] { new Vector3(0, 0, 0), new Vector3(.30f, .10f, .03f), new Vector3(.74f, .36f, 0), new Vector3(1.06f, .40f, 0) }; float x = Mathf.Clamp01(t) * 3; int i = Mathf.Min(2, (int)x); float f = x - i;
        Vector3 a = p[Mathf.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Mathf.Min(3, i + 2)]; return .5f * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f * f * f);
    }

    static Mesh MakeWing()
    {
        var s = new Skin(); var near = Vector3.back; Vector3 At(float t, float z) => Arm(t) + new Vector3(0, 0, z);
        // flight feathers, the outermost lies behind
        for (int i = 0; i < 10; i++) { float t = i / 9f; s.Feather(At(Mathf.Lerp(.70f, 1, t), .045f + .003f * i), Way(Mathf.Lerp(-72, 14, Mathf.Pow(t, .9f))), near, Mathf.Lerp(1.02f, 1.42f, Mathf.Sin(Mathf.PI * (.18f + .62f * t))), .076f, .60f, Mathf.Lerp(4, 16, t), -.05f, Mathf.Lerp(.70f, 1, t), 0, 1); }
        for (int i = 0; i < 13; i++) { float t = i / 12f; s.Feather(At(Mathf.Lerp(.06f, .70f, t), .035f + .002f * i), Way(Mathf.Lerp(-102, -72, t)), near, Mathf.Lerp(.62f, 1.0f, Mathf.Pow(t, .7f)), .074f, .25f, 5, -.03f, Mathf.Lerp(.06f, .70f, t), .12f, 1); }
        // coverts: three rows, each covers the roots of the one below
        for (int i = 0; i < 24; i++) { float t = i / 23f; s.Feather(At(Mathf.Lerp(.04f, .98f, t), .012f), Way(Mathf.Lerp(-104, 8, Mathf.Pow(t, 1.5f))), near, Mathf.Lerp(.36f, .52f, t), .052f, .2f, 6, .03f, Mathf.Lerp(.04f, .98f, t), .35f, 1); }
        for (int i = 0; i < 24; i++) { float t = i / 23f; s.Feather(At(Mathf.Lerp(.02f, .96f, t), -.012f), Way(Mathf.Lerp(-106, 2, Mathf.Pow(t, 1.5f))), near, Mathf.Lerp(.23f, .30f, t), .043f, .1f, 6, .03f, Mathf.Lerp(.02f, .96f, t), .55f, 1); }
        for (int r = 0; r < 3; r++) for (int i = 0; i < 22; i++) { float t = (i + r * .33f) / 22f; s.Feather(At(t * .97f, -.030f - .012f * r) + Vector3.up * (.012f + .026f * r), Way(Mathf.Lerp(-100, -8, Mathf.Pow(t, 1.4f)) + s.Dice(-5, 5)), near, .15f - .018f * r, .032f, .05f, 4, .025f, t * .97f, .75f + .08f * r, 1); }
        for (int i = 0; i < 3; i++) s.Feather(At(.68f, -.05f) + Vector3.up * .03f, Way(26 - 13 * i), near, .27f - .04f * i, .026f, .6f, 8, .02f, .70f, .7f, 1);                  // the small thumb feathers
        return s.Make("Phoenix wing");
    }

    /// <summary>The line of the body from the tail root over breast and neck into the head: middle and radius. It is seen half from the side, the head looks along +x.</summary>
    static (Vector3 at, float r) Spine(float t)
    {
        var p = new[] { new Vector3(-.02f, -.42f, .06f), new Vector3(-.01f, -.22f, .02f), new Vector3(.0f, .02f, -.02f), new Vector3(.0f, .24f, -.02f), new Vector3(-.040f, .43f, .02f), new Vector3(-.050f, .58f, .01f), new Vector3(.0f, .70f, -.03f), new Vector3(.075f, .735f, -.05f) };
        var w = new[] { .030f, .100f, .170f, .190f, .100f, .066f, .092f, .052f }; float x = Mathf.Clamp01(t) * 7; int i = Mathf.Min(6, (int)x); float f = x - i; Vector3 a = p[Mathf.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Mathf.Min(7, i + 2)];
        return (.5f * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f * f * f), Mathf.Lerp(w[i], w[i + 1], Mathf.SmoothStep(0, 1, f)));
    }

    static Mesh Body()
    {
        var s = new Skin();
        // the skin below the feathers
        const int n = 56, m = 20; int first = s.v.Count;
        for (int i = 0; i <= n; i++)
        {
            float t = i / (float)n; var (at, r) = Spine(t); var go = (Spine(Mathf.Min(1, t + .02f)).at - Spine(Mathf.Max(0, t - .02f)).at).normalized; var x = Vector3.Cross(go, Vector3.back).normalized; var z = Vector3.Cross(x, go);
            for (int k = 0; k <= m; k++) { float a = k * Mathf.PI * 2 / m; var o = x * Mathf.Cos(a) + z * Mathf.Sin(a); s.v.Add(at + o * r * .93f); s.n.Add(o); s.uv.Add(new Vector2(.5f, .35f)); s.c.Add(new Color(t, .5f, .9f, 0)); if (i < n && k < m) { int q = first + i * (m + 1) + k; s.tri.AddRange(new[] { q, q + m + 1, q + 1, q + 1, q + m + 1, q + m + 2 }); } }
        }
        // rings of small feathers, from the head down, each ring covers the next
        const int rings = 21;
        for (int j = 0; j < rings; j++)
        {
            float t = Mathf.Lerp(.93f, .07f, j / (rings - 1f)); var (at, r) = Spine(t); var go = (Spine(t - .03f).at - Spine(t + .03f).at).normalized; var x = Vector3.Cross(go, Vector3.back).normalized; var z = Vector3.Cross(x, go); int count = Mathf.RoundToInt(Mathf.Lerp(9, 17, r / .175f));
            for (int k = 0; k < count; k++) { float a = (k + j % 2 * .5f + s.Dice(-.15f, .15f)) * Mathf.PI * 2 / count; var o = x * Mathf.Cos(a) + z * Mathf.Sin(a); s.Feather(at + o * r * .95f, go + o * .10f, o, .055f + .85f * r, .010f + .19f * r, .25f, s.Dice(-10, 10), .012f, t, .8f, 0); }
        }
        // crest, beak, eye
        for (int i = 0; i < 7; i++) s.Feather(new Vector3(.035f - .017f * i, .765f - .010f * i, -.03f + .008f * (i % 2)), Way(112 + 11 * i), Vector3.back, (i % 2 == 0 ? .40f : .27f) - .012f * i, .024f, .85f, -30, 0, .95f, .3f, .5f);
        void Horn(Vector3 root, Vector3 end, float r, float bend) { int f0 = s.v.Count; for (int i = 0; i <= 8; i++) { float t = i / 8f; var at = Vector3.Lerp(root, end, t) + Vector3.down * (bend * t * t); float w = r * Mathf.Sqrt(1 - t * .985f); for (int k = 0; k <= 8; k++) { float a = k * Mathf.PI / 4; var o = new Vector3(0, Mathf.Sin(a), Mathf.Cos(a)); s.v.Add(at + o * w); s.n.Add(o); s.uv.Add(new Vector2(.5f, t)); s.c.Add(new Color(1, 0, 1, .25f)); if (i < 8 && k < 8) { int q = f0 + i * 9 + k; s.tri.AddRange(new[] { q, q + 9, q + 1, q + 1, q + 9, q + 10 }); } } } }
        Horn(new Vector3(.085f, .735f, -.05f), new Vector3(.225f, .725f, -.05f), .038f, .055f); Horn(new Vector3(.085f, .712f, -.05f), new Vector3(.185f, .690f, -.05f), .024f, .012f);
        { int f0 = s.v.Count; for (int k = 0; k <= 12; k++) { float a = k * Mathf.PI / 6; s.v.Add(new Vector3(.055f, .748f, -.124f) + (k == 12 ? Vector3.back * .008f : new Vector3(Mathf.Cos(a) * .020f, Mathf.Sin(a) * .013f))); s.n.Add(Vector3.back); s.uv.Add(new Vector2(.5f, k == 12 ? 0 : 1)); s.c.Add(new Color(1, 1, 1, .75f)); } for (int k = 0; k < 12; k++) s.tri.AddRange(new[] { f0 + 12, f0 + (k + 1) % 12, f0 + k }); }
        // tail: a fan of broad feathers and five long plumes
        for (int i = -4; i <= 4; i++) s.Feather(new Vector3(.012f * i - .01f, -.36f, .055f + .004f * Mathf.Abs(i)), Way(-90 + i * 10), Vector3.back, .72f - .035f * Mathf.Abs(i), .062f, .15f, i * 2, -.04f, .5f + i * .1f, .2f, .5f);
        for (int i = -2; i <= 2; i++) s.Feather(new Vector3(.015f * i - .01f, -.34f, .030f), Way(-90 + i * 15), Vector3.back, 1.62f - .20f * Mathf.Abs(i), .050f, .8f, i * -22 + 6, -.10f, .5f + i * .2f, .05f, .5f);
        return s.Make("Phoenix");
    }
}
