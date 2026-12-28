using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Random = System.Random;

/// <summary>Builds the arena, all of it solid and drawn like the figures: a court with railing, lanterns, fire bowls and trees, behind it gates, temples with tiled roofs, pagodas and a burning mountain. The owner's painting was the model for it.</summary>
public static class Stage
{
    class Clay
    {
        public readonly List<Vector3> v = new(), n = new(); public readonly List<Vector4> round = new(), size = new(); public readonly List<Vector2> uv = new(); public readonly List<Color> c = new(); public readonly List<int> tri = new();
        public int look;                                // surface of what is added next, see Stone.shader
        int done;

        /// <summary>Moves everything added since the last call to its place.</summary>
        public void Set(Vector3 at, float turn = 0, float big = 1)
        {
            var m = Matrix4x4.TRS(at, Quaternion.Euler(0, turn, 0), Vector3.one * big);
            for (int i = done; i < v.Count; i++) { v[i] = m.MultiplyPoint3x4(v[i]); n[i] = m.MultiplyVector(n[i]).normalized; round[i] = m.MultiplyVector(round[i]).normalized; }
            done = v.Count;
        }

        public Mesh Bake(string name)
        {
            var m = new Mesh { name = name, indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            m.SetVertices(v); m.SetNormals(n); m.SetTangents(round); m.SetUVs(0, uv); m.SetUVs(1, size); m.SetColors(c); m.SetTriangles(tri, 0); m.RecalculateBounds();
            var b = m.bounds; b.Expand(1); m.bounds = b; return m;
        }

        /// <summary>One flat face. a is its first corner, x and y its sides; middle: of the whole body, for the ink line.</summary>
        public void Face(Vector3 a, Vector3 x, Vector3 y, Color tone, Vector3 middle, float wave = 0, int rows = 1)
        {
            var up = Vector3.Cross(y, x).normalized; if (Vector3.Dot(up, a + (x + y) / 2 - middle) < 0) up = -up;
            bool turned = Vector3.Dot(Vector3.Cross(y, x), up) < 0; int first = v.Count;
            for (int r = 0; r <= rows; r++)
                for (int s = 0; s < 2; s++)
                {
                    float k = r / (float)rows; var p = a + x * s + y * k;
                    v.Add(p); n.Add(up); round.Add((p - middle).normalized); uv.Add(new Vector2(s * x.magnitude, k * y.magnitude)); size.Add(new Vector4(x.magnitude, y.magnitude, wave * (1 - k), look)); c.Add(tone);
                }
            for (int r = 0; r < rows; r++) { int i = first + r * 2; tri.AddRange(turned ? new[] { i, i + 1, i + 2, i + 1, i + 3, i + 2 } : new[] { i, i + 2, i + 1, i + 1, i + 2, i + 3 }); }
        }

        /// <summary>A block; top: how much narrower its upper side is.</summary>
        public void Box(Vector3 foot, Vector3 s, Color tone, Quaternion turn = default, float top = 1)
        {
            if (turn == default) turn = Quaternion.identity;
            Vector3 P(int x, int y, int z) { float k = y == 1 ? top : 1; return foot + turn * new Vector3((x - .5f) * s.x * k, y * s.y, (z - .5f) * s.z * k); }
            var mid = foot + turn * new Vector3(0, s.y / 2, 0);
            void F(Vector3 a, Vector3 b, Vector3 d) => Face(a, b - a, d - a, tone, mid);
            F(P(0, 0, 0), P(1, 0, 0), P(0, 1, 0)); F(P(0, 0, 1), P(1, 0, 1), P(0, 1, 1)); F(P(0, 0, 0), P(0, 0, 1), P(0, 1, 0)); F(P(1, 0, 0), P(1, 0, 1), P(1, 1, 0)); F(P(0, 1, 0), P(1, 1, 0), P(0, 1, 1)); F(P(0, 0, 0), P(1, 0, 0), P(0, 0, 1));
        }

        /// <summary>A turned body: pairs of radius and height from below upwards.</summary>
        public void Lathe(Vector3 foot, Color tone, int sides, Quaternion turn, params float[] shape)
        {
            if (turn == default) turn = Quaternion.identity;
            for (int k = 0; k + 3 < shape.Length; k += 2)
            {
                float r0 = shape[k], h0 = shape[k + 1], r1 = shape[k + 2], h1 = shape[k + 3], wide = Mathf.Max(r0, r1); int first = v.Count; float length = new Vector2(r1 - r0, h1 - h0).magnitude; if (length < 1e-4f) continue;
                for (int i = 0; i <= sides; i++)
                    for (int e = 0; e < 2; e++)
                    {
                        float a = i * Mathf.PI * 2 / sides; var way = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                        v.Add(foot + turn * (way * (e == 0 ? r0 : r1) + Vector3.up * (e == 0 ? h0 : h1)));
                        n.Add(turn * (way * (h1 - h0) + Vector3.up * (r0 - r1)).normalized); round.Add(turn * (way + Vector3.up * (r0 - r1) * .5f).normalized);
                        uv.Add(new Vector2(a * wide, e * length)); size.Add(new Vector4(99, length, 0, look)); c.Add(tone);
                    }
                for (int i = 0; i < sides; i++) { int q = first + i * 2; tri.AddRange(new[] { q, q + 1, q + 2, q + 1, q + 3, q + 2 }); }
            }
        }

        /// <summary>A bent surface from a function of two shares 0..1. wide, high: its size in metres for the drawn pattern.</summary>
        public void Sheet(Func<float, float, Vector3> at, int across, int up, float wide, float high, Color tone, bool flip = false)
        {
            int first = v.Count;
            for (int b = 0; b <= up; b++)
                for (int a = 0; a <= across; a++)
                {
                    float x = a / (float)across, y = b / (float)up; const float e = .004f; var p = at(x, y);
                    var q = Vector3.Cross(at(x, Mathf.Min(1, y + e)) - at(x, Mathf.Max(0, y - e)), at(Mathf.Min(1, x + e), y) - at(Mathf.Max(0, x - e), y)).normalized; if (flip) q = -q;
                    v.Add(p); n.Add(q); round.Add(q); uv.Add(new Vector2((x - .5f) * wide, y * high)); size.Add(new Vector4(99, 99, 0, look)); c.Add(tone); int i = first + b * (across + 1) + a;
                    if (a < across && b < up) tri.AddRange(flip ? new[] { i, i + 1, i + across + 1, i + 1, i + across + 2, i + across + 1 } : new[] { i, i + across + 1, i + 1, i + 1, i + across + 1, i + across + 2 });
                }
        }

        /// <summary>A bent pipe that gets thinner: branch, ridge of a roof, rope.</summary>
        public void Pipe(Vector3[] p, float r0, float r1, Color tone, int sides = 7)
        {
            Vector3 P(float k) { k = Mathf.Clamp01(k) * (p.Length - 1); int i = Mathf.Min((int)k, p.Length - 2); float t = k - i; Vector3 a = p[Mathf.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Mathf.Min(p.Length - 1, i + 2)]; return .5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t); }
            Sheet((x, y) => { var way = (P(y + .02f) - P(y - .02f)).normalized; var s = Vector3.Cross(way, Mathf.Abs(way.y) > .9f ? Vector3.right : Vector3.up).normalized; var u = Vector3.Cross(s, way); float a = x * Mathf.PI * 2; return P(y) + (s * Mathf.Cos(a) + u * Mathf.Sin(a)) * Mathf.Lerp(r0, r1, y); }, sides, (p.Length - 1) * 4, r0 * 6, (p[^1] - p[0]).magnitude, tone);
        }

        /// <summary>A broken boulder with plain facets.</summary>
        public void Rock(Vector3 at, float big, Color tone, Random dice)
        {
            float R(float a, float b) => a + (float)dice.NextDouble() * (b - a);
            var turn = Quaternion.Euler(R(-20, 20), R(0, 360), R(-20, 20)); var p = new List<Vector3> { new(0, R(.5f, .75f), 0) }; int m = 6;
            foreach (var (h, r) in new[] { (.32f, .62f), (-.15f, .8f) }) for (int i = 0; i < m; i++) { float a = i * Mathf.PI * 2 / m, k = r * R(.75f, 1.15f); p.Add(new Vector3(Mathf.Cos(a) * k, h * R(.6f, 1.3f), Mathf.Sin(a) * k * .8f)); }
            void T(int a, int b, int d)
            {
                Vector3 A = at + turn * p[a] * big, B = at + turn * p[b] * big, D = at + turn * p[d] * big, up = Vector3.Cross(B - A, D - A).normalized; bool turned = Vector3.Dot(up, (A + B + D) / 3 - at) < 0; int f = v.Count;
                foreach (var q in new[] { A, B, D }) { v.Add(q); n.Add(turned ? -up : up); round.Add((q - at).normalized); uv.Add(new Vector2(q.x + q.z, q.y + q.z * .5f)); size.Add(new Vector4(99, 99, 0, look)); c.Add(tone); }
                tri.AddRange(turned ? new[] { f, f + 2, f + 1 } : new[] { f, f + 1, f + 2 });
            }
            for (int i = 0; i < m; i++) { int j = (i + 1) % m; T(0, 1 + i, 1 + j); T(1 + i, 1 + m + i, 1 + j); T(1 + j, 1 + m + i, 1 + m + j); }
        }
    }

    static Color C(string hex, float solid = 1) { ColorUtility.TryParseHtmlString("#" + hex, out var c); c = c.linear; c.a = solid; return c; }
    static readonly Color Grey = C("8d8a92"), Pale = C("bdb5b4"), Dark = C("5d5a6b"), Red = C("a5402f"), Wine = C("6d2a2e"), Gold = C("dba24c"), Cloth = C("b0302b"), Tile = C("2f7a80"), Teal = C("3d9a94"), Wood = C("6b4640"), Leaf = C("e8963a"), Leaf2 = C("c9562f");

    const float Long = 14;                            // the solid part repeats after this many metres

    /// <summary>One stretch of the arena, 14 metres.</summary>
    static (Mesh solid, Mesh fire) Stretch(int kind)
    {
        var m = new Clay(); var f = new Clay(); var dice = new Random(5 + kind); float R(float a, float b) => a + (float)dice.NextDouble() * (b - a);
        void Fire(Vector3 at, float wide, float high) { int i = f.v.Count; f.Face(at - Vector3.right * wide / 2, Vector3.right * wide, Vector3.up * high, new Color(R(0, 1), 0, 0), at + Vector3.forward); for (int k = 0; k < 4; k++) f.uv[i + k] = new Vector2(k % 2, k / 2); }
        // railing at the far edge, one piece of it broken
        for (int i = 0; i < 7; i++)
        {
            float x = -Long / 2 + i * 2; const float z = 6.2f; bool broken = i == (kind == 0 ? 4 : 1);
            var lean = broken ? Quaternion.Euler(8, 6, -9) : Quaternion.identity;
            m.Box(new Vector3(x, -.1f, z), new Vector3(.34f, .22f, .34f), Dark); m.Box(new Vector3(x, .1f, z), new Vector3(.25f, 1.0f, .25f), Pale, lean);
            if (!broken) m.Lathe(new Vector3(x, 1.1f, z), Pale, 10, default, .15f, 0, .17f, .05f, .10f, .09f, .14f, .17f, .11f, .27f, 0, .34f);
            if (broken) { m.Box(new Vector3(x + .75f, .12f, z), new Vector3(1.1f, .13f, .16f), Grey, Quaternion.Euler(0, 9, -17)); m.Rock(new Vector3(x + 1.2f, .05f, z - .3f), .3f, Grey, dice); continue; }
            m.Box(new Vector3(x + 1, .84f, z), new Vector3(1.76f, .13f, .19f), Pale); m.Box(new Vector3(x + 1, .46f, z), new Vector3(1.76f, .09f, .13f), Grey); m.Box(new Vector3(x + 1, -.05f, z), new Vector3(1.76f, .46f, .13f), Dark);
            m.Box(new Vector3(x + 1, .56f, z), new Vector3(.12f, .28f, .11f), Grey); m.Box(new Vector3(x + 1, .06f, z - .06f), new Vector3(1.3f, .26f, .04f), Grey);
        }
        // stone lantern with a burning heart
        {
            float x = kind == 0 ? 1.1f : -.6f, z = 4.7f; var at = new Vector3(x, 0, z);
            m.Box(at, new Vector3(.72f, .16f, .72f), Dark); m.Lathe(at + Vector3.up * .16f, Grey, 8, default, .27f, 0, .20f, .12f, .15f, .55f, .20f, .72f, .33f, .82f, .33f, .90f);
            m.Box(at + Vector3.up * 1.06f, new Vector3(.36f, .36f, .36f), C("ffb347", 0)); foreach (var (a, b) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) }) m.Box(at + new Vector3(a * .19f, 1.06f, b * .19f), new Vector3(.09f, .36f, .09f), Grey);
            m.Lathe(at + Vector3.up * 1.42f, Pale, 6, default, 0, 0, .52f, .0f, .50f, .07f, .16f, .30f, .08f, .32f, .12f, .42f, 0, .54f);
        }
        // fire bowl
        foreach (float x in kind == 0 ? new[] { -3.6f } : new[] { 2.4f })
        {
            var at = new Vector3(x, 0, 5.2f); m.Box(at, new Vector3(.56f, .5f, .56f), Dark, default, .8f); m.Lathe(at + Vector3.up * .5f, C("4b4456"), 14, default, .16f, 0, .20f, .06f, .46f, .26f, .52f, .40f, .47f, .42f, .40f, .30f, 0, .28f);
            m.Lathe(at + Vector3.up * .82f, C("ff7a22", 0), 12, default, .40f, 0, 0, .04f); Fire(at + new Vector3(0, .80f, .05f), 1.0f, 1.25f); Fire(at + new Vector3(.06f, .80f, -.12f), .62f, .72f);
        }
        // rubble: behind the fight, and a few dark ones close to us
        for (int i = 0; i < 11; i++) { float b = R(.10f, .42f); m.Rock(new Vector3(R(-7, 7), b * .12f, R(3.9f, 5.9f)), b, i % 3 == 0 ? Dark : Grey, dice); }
        for (int i = 0; i < 4; i++) { float b = R(.16f, .34f); m.Rock(new Vector3(-5.6f + i * 3.7f + R(-1, 1), -.02f, R(-3.6f, -3.1f)), b, C("6f7f78"), dice); }
        return (m.Bake("Stretch " + kind), f.Bake("Fire " + kind));
    }

    /// <summary>A hollow curved roof: from the eaves (half sizes a, b) up to the inner edge (c, e). Its corners swing up.</summary>
    static void Roof(Clay m, float y, float a, float b, float c, float e, float high, float lift)
    {
        Vector3 At(int side, float x, float t)
        {
            float u = x * 2 - 1, k = Mathf.Pow(Mathf.Abs(u), 5) * (1 - t) * (1 - t); bool front = side < 2; float s = side % 2 == 0 ? -1 : 1;
            float w = Mathf.Lerp(front ? a : b, front ? c : e, t) + k * .30f, d = Mathf.Lerp(front ? b : a, front ? e : c, t) + k * .30f, h = y + high * Mathf.Pow(t, 1.55f) + lift * k;
            return front ? new Vector3(u * w * -s, h, d * s) : new Vector3(d * s, h, u * w * s);
        }
        float slope = new Vector2(high, Mathf.Max(b - e, a - c)).magnitude;
        for (int i = 0; i < 4; i++)
        {
            int s = i; float wide = (i < 2 ? a : b) * 2; m.look = 1; m.Sheet((x, t) => At(s, x, t), 22, 8, wide, slope, Tile);
            m.look = 0; m.Sheet((x, t) => At(s, x, 0) + Vector3.up * (t - 1) * .17f, 22, 1, wide, .17f, Gold);                                                                 // edge of the eaves
            m.look = 2; m.Sheet((x, t) => { var p = At(s, x, 0) + Vector3.down * .17f; var q = At(s, x, .55f); q.y = y - .12f; return Vector3.Lerp(p, q, t); }, 22, 1, wide, 1.5f, Wine, true);          // underside
            m.look = 0; m.Pipe(Enumerable.Range(0, 7).Select(k => At(s, 1, k / 6f) + Vector3.up * .07f).ToArray(), .13f, .10f, Teal, 6);                                  // corner ridge
            var tip = At(s, 1, 0); var way = new Vector3(Mathf.Sign(tip.x), 0, Mathf.Sign(tip.z)) * .3f; m.Pipe(new[] { tip + Vector3.up * .05f, tip + way + Vector3.up * .22f, tip + way * 1.3f + Vector3.up * .62f }, .13f, .02f, Gold, 6);
        }
    }

    /// <summary>A temple around the origin, its front to -z. Each floor is smaller than the one below.</summary>
    static void Temple(Clay m, float w, float d, int floors, float high, float shrink, float foot, bool stairs = true)
    {
        if (foot > 0)
        {
            m.look = 3; m.Box(Vector3.zero, new Vector3(w + 3, foot, d + 3), Grey); m.look = 0; m.Box(Vector3.up * foot, new Vector3(w + 3.3f, .16f, d + 3.3f), Pale);
            if (stairs) for (int i = 0; i < 5; i++) m.Box(new Vector3(0, 0, -d / 2 - 1.65f - i * .42f), new Vector3(w * .34f, foot * (1 - i / 5f), .44f), Pale);
            if (stairs) foreach (int s in new[] { -1, 1 }) m.Box(new Vector3(s * w * .19f, 0, -d / 2 - 2.5f), new Vector3(.34f, foot * .8f + .3f, 2), Grey);
            for (float x = -w / 2 - 1.2f; x <= w / 2 + 1.3f; x += 1.2f) if (!stairs || Mathf.Abs(x) > w * .20f) { m.Box(new Vector3(x, foot + .16f, -d / 2 - 1.4f), new Vector3(.18f, .75f, .18f), Pale); if (!stairs || Mathf.Abs(x + .6f) > w * .20f + .3f) if (x + 1.2f <= w / 2 + 1.3f) m.Box(new Vector3(x + .6f, foot + .66f, -d / 2 - 1.4f), new Vector3(1.1f, .12f, .1f), Pale); }
        }
        float y = foot + (foot > 0 ? .16f : 0);
        for (int f = 0; f < floors; f++)
        {
            float k = Mathf.Pow(shrink, f), a = w * k / 2, b = d * k / 2, h = high * (f == 0 ? 1 : .72f), over = 1.35f * Mathf.Lerp(1, k, .5f); int n = Mathf.Max(4, Mathf.RoundToInt(a * 2 / 1.9f)); n += n % 2;
            m.look = 2; m.Box(new Vector3(0, y, 0), new Vector3(a * 2 - .5f, h, b * 2 - .9f), Wine);
            for (int i = 0; i <= n; i++)
            {
                float x = Mathf.Lerp(-a, a, i / (float)n), wide = a * 2 / n; m.look = 0; m.Lathe(new Vector3(x, y, -b), Pale, 10, default, .24f, 0, .24f, .14f, .17f, .2f); m.Lathe(new Vector3(x, y, -b), Red, 10, default, .165f, .18f, .155f, h);
                m.Lathe(new Vector3(x, y, -b), Gold, 10, default, .165f, h - .62f, .185f, h - .60f, .185f, h - .5f, .165f, h - .48f);
                if (i == n) break;
                m.look = 4; bool door = f == 0 && (i == n / 2 || i == n / 2 - 1); float low = door ? .02f : .62f; m.Face(new Vector3(x + .24f, y + low, -b + .40f), Vector3.right * (wide - .48f), Vector3.up * (h - low - .55f), Wood, new Vector3(0, y, 0));
                if (!door) { m.look = 2; m.Box(new Vector3(x + wide / 2, y, -b + .42f), new Vector3(wide - .3f, .56f, .12f), Red); }
            }
            m.look = 0; m.Box(new Vector3(0, y + h - .30f, 0), new Vector3(a * 2 + .4f, .34f, b * 2 + .34f), Teal); m.Box(new Vector3(0, y + h - .02f, 0), new Vector3(a * 2 + .6f, .10f, b * 2 + .6f), Gold);
            for (float x = -a; x <= a + .01f; x += .62f) { m.Box(new Vector3(x, y + h + .08f, -b - .12f), new Vector3(.2f, .14f, .34f), Red); m.Box(new Vector3(x, y + h + .22f, -b - .30f), new Vector3(.34f, .13f, .5f), f % 2 == 0 ? Teal : Gold); }
            y += h + .38f; bool last = f == floors - 1; float na = last ? Mathf.Max(.12f, a - b * .75f) : a * shrink + .1f, nb = last ? .1f : b * shrink + .1f, rise = last ? Mathf.Clamp(b * 1.0f, 1.3f, 3.2f) : .95f + .1f * b;
            Roof(m, y, a + over, b + over, na, nb, rise, .55f); 
            if (last)
            {
                float top = y + rise; m.look = 0;
                if (na > .5f) { m.Box(new Vector3(0, top - .1f, 0), new Vector3(na * 2 + .3f, .42f, .3f), Teal); m.Box(new Vector3(0, top + .30f, 0), new Vector3(na * 2 + .4f, .1f, .38f), Gold); foreach (int s in new[] { -1, 1 }) m.Pipe(new[] { new Vector3(s * na, top, 0), new Vector3(s * (na + .34f), top + .35f, 0), new Vector3(s * (na + .24f), top + .95f, 0), new Vector3(s * (na - .22f), top + 1.12f, 0) }, .26f, .04f, Gold); }
                else m.Lathe(new Vector3(0, top - .1f, 0), Gold, 10, default, .34f, 0, .30f, .2f, .12f, .3f, .28f, .5f, .12f, .7f, .22f, .9f, .08f, 1.1f, .14f, 1.3f, 0, 2.3f);
            }
            y += last ? 0 : rise;
        }
    }

    /// <summary>A gate of two red pillars with a swung beam.</summary>
    static void Gate(Clay m, float w, float h)
    {
        foreach (int s in new[] { -1, 1 })
        {
            m.look = 0; m.Lathe(new Vector3(s * w / 2, 0, 0), Dark, 14, default, .62f, 0, .62f, .3f, .42f, .45f); m.Lathe(new Vector3(s * w / 2, .4f, 0), Red, 14, default, .34f, 0, .29f, h - .4f); m.Lathe(new Vector3(s * w / 2, .4f, 0), Gold, 14, default, .35f, .5f, .39f, .52f, .39f, .7f, .35f, .72f);
        }
        Vector3 Beam(float x, float up, float z, float over) { float u = x * 2 - 1; return new Vector3(u * (w / 2 + over), h + up + .42f * u * u * u * u, z); }
        void Bar(float low, float high, float deep, float over, Color tone, int look) { m.look = look; foreach (int s in new[] { -1, 1 }) m.Sheet((x, y) => Beam(x, Mathf.Lerp(low, high, y), s * deep, over), 14, 1, w, high - low, tone, s > 0); m.Sheet((x, y) => Beam(x, high, Mathf.Lerp(-deep, deep, y), over), 14, 1, w, deep * 2, tone); m.Sheet((x, y) => Beam(x, low, Mathf.Lerp(-deep, deep, y), over), 14, 1, w, deep * 2, tone, true); }
        Bar(0, .42f, .28f, 1.0f, Red, 0); Bar(.42f, .64f, .46f, 1.35f, Tile, 0); m.look = 0; m.Box(new Vector3(0, h - 1.05f, 0), new Vector3(w + 1.2f, .34f, .3f), Red); m.Box(new Vector3(0, h - .72f, -.02f), new Vector3(.8f, .74f, .36f), Teal); m.Box(new Vector3(0, h - .62f, -.06f), new Vector3(.56f, .52f, .34f), Gold);
        m.Pipe(new[] { new Vector3(-w / 2, h - 1.3f, -.36f), new Vector3(-w / 4, h - 1.62f, -.4f), new Vector3(0, h - 1.38f, -.42f), new Vector3(w / 4, h - 1.62f, -.4f), new Vector3(w / 2, h - 1.3f, -.36f) }, .10f, .10f, C("d9c08a"), 6);
    }

    /// <summary>A crooked tree with drawn clumps of leaves.</summary>
    static void Tree(Clay m, float h, Random dice)
    {
        float R(float a, float b) => a + (float)dice.NextDouble() * (b - a); m.look = 0; float side = R(0, 1) < .5f ? -1 : 1;
        var trunk = new[] { Vector3.zero, new Vector3(side * .25f, h * .22f, 0), new Vector3(side * -.12f, h * .45f, .1f), new Vector3(side * .35f, h * .68f, 0), new Vector3(side * .2f, h * .86f, 0) }; m.Pipe(trunk, .30f, .09f, Wood, 8);
        var ends = new List<Vector3> { trunk[4] };
        for (int i = 0; i < 6; i++) { var from = Vector3.Lerp(trunk[2], trunk[4], i / 6f); float s = i % 2 == 0 ? 1 : -1; var to = from + new Vector3(s * R(.8f, 1.7f), R(.25f, .9f), R(-.7f, .6f)) * (h / 5); m.Pipe(new[] { from, Vector3.Lerp(from, to, .5f) + Vector3.down * .12f, to }, .10f, .03f, Wood, 5); ends.Add(to); }
        m.look = 6;
        foreach (var e in ends)
            for (int k = 0; k < 6; k++)
            {
                float r = R(.26f, .58f) * h / 5; var c = e + new Vector3(R(-.8f, .8f), R(-.2f, .5f), R(-.4f, .4f)) * (h / 5); var tone = Color.Lerp(Leaf, Leaf2, R(0, 1) * (k == 0 ? 1 : .5f)); int first = m.v.Count; const int n = 11, q = 7;
                float[,] rough = new float[n + 1, q + 1]; for (int a = 0; a <= n; a++) for (int b = 0; b <= q; b++) rough[a, b] = a == n ? rough[0, b] : (b == 0 || b == q ? 1 : (a + b) % 2 == 0 ? R(1.02f, 1.24f) : R(.80f, .95f));
                for (int a = 0; a <= n; a++) for (int b = 0; b <= q; b++) { float x = a * Mathf.PI * 2 / n, y = b * Mathf.PI / q; var way = new Vector3(Mathf.Cos(x) * Mathf.Sin(y), Mathf.Cos(y) * .72f, Mathf.Sin(x) * Mathf.Sin(y)); m.v.Add(c + way * r * rough[a, b]); m.n.Add((way + Vector3.up * .15f + way * (rough[a, b] - 1) * 2).normalized); m.round.Add(way.normalized); m.uv.Add(new Vector2(x * r, y * r)); m.size.Add(new Vector4(99, 99, .10f, 6)); m.c.Add(tone); int i = first + a * (q + 1) + b; if (a < n && b < q) m.tri.AddRange(new[] { i, i + q + 1, i + 1, i + 1, i + q + 1, i + q + 2 }); }
            }
        m.look = 0;
    }

    /// <summary>A jagged mountain; lava: it burns.</summary>
    static void Mountain(Clay m, float wide, float high, bool lava, Random dice)
    {
        var bumps = Enumerable.Range(0, 5).Select(_ => (float)dice.NextDouble() * 6.28f).ToArray(); m.look = lava ? 5 : 0;
        float Edge(float a, float t) => 1 + (.16f * Mathf.Sin(a * 3 + bumps[0]) + .12f * Mathf.Sin(a * 5 + bumps[1] + t * 3) + .08f * Mathf.Sin(a * 11 + bumps[2] - t * 5)) * (1 - t * .5f);
        m.Sheet((x, t) => { float a = -x * Mathf.PI * 2, r = wide * (lava ? Mathf.Lerp(1, .13f, Mathf.Pow(t, .62f)) : Mathf.Pow(1 - t, .8f)) * Edge(a, t); return new Vector3(Mathf.Cos(a) * r, high * t + (lava && t > .95f ? .05f * high * Mathf.Sin(a * 4) : 0) + high * .035f * Mathf.Sin(a * 9 + t * 14) * t * (1 - t) * 4, Mathf.Sin(a) * r); }, 48, 12, wide * 5, high * 1.3f, lava ? C("4a3d58") : C("5d5478"));
        if (lava) { m.look = 0; m.Lathe(Vector3.up * high * .95f, C("ff8a2a", 0), 16, default, wide * .13f, 0, 0, .3f); }
    }

    /// <summary>A plant of broad bent leaves around one spot; flower: a ball of petals in its middle.</summary>
    static void Plant(Clay m, float big, Color low, Color high, Random dice, bool flower)
    {
        float R(float a, float b) => a + (float)dice.NextDouble() * (b - a); m.look = 6;
        for (int ring = 0; ring < 3; ring++)
        {
            int n = 8 - ring * 2;
            for (int i = 0; i < n; i++)
            {
                float a = (i + ring * .5f + R(-.25f, .25f)) * Mathf.PI * 2 / n, l = big * R(.8f, 1.15f) * (1 - .22f * ring), rise = .35f + .38f * ring, wide = l * R(.17f, .23f); var way = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); var side = new Vector3(-way.z, 0, way.x);
                m.Sheet((x, t) => { float w = wide * Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * .93f + .07f))), .75f), u = x * 2 - 1; return way * (l * t) + side * (w * u) + Vector3.up * (l * (rise * 1.7f * t - (rise + .55f) * t * t) + .06f + Mathf.Abs(u) * w * .35f); }, 4, 8, wide * 2, l, Color.Lerp(low, high, ring * .38f + R(0, .25f)));
            }
        }
        if (!flower) { m.look = 0; return; }
        Color petal = C("7a6488"), light = C("b897b4");
        for (int ring = 0; ring < 4; ring++)
            for (int i = 0; i < 9 - ring; i++)
            {
                float a = (i + ring * .5f) * Mathf.PI * 2 / (9 - ring), up = .15f + ring * .42f, l = big * .44f; var way = new Vector3(Mathf.Cos(a) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Sin(a) * Mathf.Cos(up)); var side = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)); var foot = Vector3.up * big * .30f;
                m.Sheet((x, t) => foot + way * (l * t) + side * (l * .30f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * .85f + .12f)) * (x * 2 - 1)) + Vector3.up * (l * .12f * t * t), 3, 5, l * .5f, l, Color.Lerp(petal, light, ring / 3f));
            }
        m.look = 0;
    }

    /// <summary>A sunken pillar of pale green stone, hollow on top.</summary>
    static void Stump(Clay m, float r, float h)
    {
        Color stone = C("8fae9d"), dark = C("5f8076"); m.look = 0; m.Lathe(Vector3.zero, dark, 20, default, r * 1.22f, 0, r * 1.18f, h * .16f, r * .96f, h * .22f); m.Lathe(Vector3.zero, stone, 20, default, r * .94f, h * .2f, r * .88f, h * .74f, r * 1.08f, h * .80f, r * 1.12f, h * .97f, r * 1.02f, h, r * .74f, h, r * .70f, h * .90f, 0, h * .89f);
        for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3 + .3f; m.Box(new Vector3(Mathf.Cos(a) * r * .92f, h * .28f, Mathf.Sin(a) * r * .92f), new Vector3(r * .10f, h * .40f, r * .30f), dark, Quaternion.Euler(0, -a * Mathf.Rad2Deg, 0)); }
    }

    static void Burn(Clay f, Vector3 at, float wide, float high, float own) { int i = f.v.Count; f.Face(at - Vector3.right * wide / 2, Vector3.right * wide, Vector3.up * high, new Color(own, 0, 0), at + Vector3.forward); for (int k = 0; k < 4; k++) f.uv[i + k] = new Vector2(k % 2, k / 2); }

    public static void Build(Func<string, string, Action<Material>, Material> mat, Func<string, Texture> layer)
    {
        const string store = "Assets/Stage/Arena.asset";
        AssetDatabase.DeleteAsset(store); var keep = new Mesh { name = "Arena" }; AssetDatabase.CreateAsset(keep, store);
        var root = new GameObject("Stage").transform; int corners = 0;
        void Put(string name, Mesh mesh, Material skin, Vector3 at)
        {
            if (!AssetDatabase.Contains(mesh)) AssetDatabase.AddObjectToAsset(mesh, store);
            var g = new GameObject(name); g.transform.SetParent(root); g.transform.position = at; g.AddComponent<MeshFilter>().sharedMesh = mesh; corners += mesh.vertexCount;
            var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = skin; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            if (name.StartsWith("Garden") || name is "Weapons" or "Court") r.sharedMaterials = new[] { skin, mat("Cast", "Game/Cast", _ => { }) };          // these stand on the court: they throw a shadow like the figures
        }
        Mesh Plane(float z0, float z1, float wide) { var c = new Clay(); c.Face(new Vector3(-wide, 0, z0), Vector3.right * wide * 2, Vector3.forward * (z1 - z0), Color.white, Vector3.down); return c.Bake("Plane"); }
        Put("Floor", Plane(-7, 6.9f, 30), mat("Floor", "Game/Floor", m => { m.SetTexture("_Map", layer("ground")); m.SetFloat("_Deep", 0); m.SetVector("_Size", new Vector4(20, 14, -7, 0)); }), Vector3.zero);
        const float low = -.7f; Put("Lower court", Plane(6.5f, 90, 90), mat("Ground", "Game/Floor", m => { m.SetTexture("_Map", layer("floor")); m.SetFloat("_Deep", 1); m.renderQueue = -1; }), Vector3.up * low);

        var stone = mat("Stone", "Game/Stone", m => m.SetTexture("_Brush", layer("stone"))); var flame = mat("Flame", "Game/Flame", _ => { });
        var parts = new[] { Stretch(0), Stretch(1) };
        for (int i = -2; i < 2; i++) { var (solid, fire) = parts[(i + 2) % 2]; var at = new Vector3((i + .5f) * Long, 0, 0); Put("Court", solid, stone, at); Put("Fires", fire, flame, at); }
        var dice = new Random(21); var fires = new Clay();
        var plain = mat("Stone far", "Game/Stone", m => { m.SetTexture("_Brush", layer("stone")); m.SetShaderPassEnabled("SRPDefaultUnlit", false); });       // no ink lines in the distance: calmer and cheaper
        void Piece(string name, Action<Clay> make, params (Vector3 at, float turn, float big)[] where) { var m = new Clay(); foreach (var (at, turn, big) in where) { make(m); m.Set(at, turn, big); } Put(name, m.Bake(name), where[0].at.z > 32 ? plain : stone, Vector3.zero); }

        // The great temple in the middle, lower halls beside it, pagodas and the burning mountain far behind.
        Piece("Great temple", m => Temple(m, 13, 7, 2, 2.5f, .66f, 1.3f), (new Vector3(-8, low, 31), 0, 1.05f));
        Piece("West hall", m => Temple(m, 8.5f, 5, 1, 2.3f, .7f, .7f), (new Vector3(-23, low, 24), -26, 1)); Piece("East hall", m => Temple(m, 8.5f, 5, 1, 2.3f, .7f, .7f), (new Vector3(15.5f, low, 27), 22, 1));
        Piece("Pagoda west", m => Temple(m, 5, 5, 5, 1.9f, .86f, .8f, false), (new Vector3(-21, low, 46), 8, 1.25f)); Piece("Pagoda east", m => Temple(m, 5, 5, 4, 1.9f, .86f, .8f, false), (new Vector3(27, low, 38), -10, 1.1f));
        Piece("Far halls", m => Temple(m, 8, 5, 1, 2.2f, .7f, .8f), (new Vector3(-38, low, 32), -20, 1), (new Vector3(-3, low, 52), 0, 1.1f), (new Vector3(41, low, 34), 16, 1));
        Piece("Volcano", m => Mountain(m, 21, 15, true, dice), (new Vector3(22, low - 1, 90), 0, 1)); Piece("Mountains", m => Mountain(m, 22, 11, false, dice), (new Vector3(-20, low, 92), 0, 1), (new Vector3(66, low, 90), 40, 1.25f), (new Vector3(-62, low, 88), 80, 1.1f));
        Piece("Wall", m => { for (int i = -5; i < 5; i++) { m.look = 3; m.Box(new Vector3(i * 11 + 5.5f, 0, 0), new Vector3(11, 2.3f, .6f), C("a98f88")); m.look = 1; foreach (int s in new[] { -1, 1 }) m.Sheet((x, t) => new Vector3((i + x) * 11, 2.2f + .55f * Mathf.Pow(t, 1.3f), s * Mathf.Lerp(.75f, .05f, t)), 2, 3, 11, .9f, Tile, s > 0); m.look = 0; m.Box(new Vector3(i * 11 + 5.5f, 2.72f, 0), new Vector3(11, .16f, .2f), Teal); } }, (new Vector3(0, low, 36), 0, 1));
        // Gates and trees between court and temple; they pass quickly when the fight moves.
        Piece("Gates", m => Gate(m, 4.6f, 5), (new Vector3(-13.5f, low, 14), 12, 1.1f), (new Vector3(12, low, 14.5f), -12, 1.1f)); 
        Piece("Trees", m => Tree(m, 4.8f, dice), (new Vector3(-5.6f, low, 11), 0, 1), (new Vector3(7.6f, low, 10), 0, .85f), (new Vector3(-19, low, 10.5f), 0, 1.05f), (new Vector3(20, low, 11), 0, 1.1f));
        // Strings of paper lanterns above the railing.
        Piece("Lanterns", m =>
        {
            for (int i = -3; i <= 3; i++)
            {
                float x = i * 7 + 3.4f; m.look = 0; m.Lathe(new Vector3(x, 0, 6.9f), Wood, 8, default, .13f, 0, .10f, 4.4f, 0, 4.6f); m.Box(new Vector3(x, 4.1f, 6.9f), new Vector3(1.1f, .1f, .1f), Gold); if (i == 3) break;
                Vector3 Rope(float t) => new(x + t * 7, 4.1f - 1.15f * 4 * t * (1 - t), 6.75f); m.Pipe(Enumerable.Range(0, 7).Select(k => Rope(k / 6f)).ToArray(), .022f, .022f, Dark, 4);
                for (int k = 1; k < 6; k++) { var p = Rope(k / 6f) + Vector3.down * .62f; var tone = k % 2 == 0 ? C("ff9a3c", .35f) : C("ff5a34", .45f); m.Lathe(p, Gold, 8, default, .09f, -.03f, .10f, .03f); m.Lathe(p, tone, 12, default, .10f, .03f, .20f, .12f, .24f, .24f, .20f, .37f, .10f, .46f); m.Lathe(p, Gold, 8, default, .10f, .46f, .09f, .52f, 0, .53f); m.Lathe(p, Cloth, 5, default, .012f, -.28f, .035f, -.03f); }
            }
        }, (Vector3.zero, 0, 1));
        // The garden around the court, seen from above: dense at the far edge, a few plants close to us, the middle stays free.
        Color deep = C("1f4a4c"), fresh = C("4f8f63"), violet = C("3f4159"), lilac = C("676783"); float D(float a, float b) => a + (float)dice.NextDouble() * (b - a);
        for (int part = 0; part < 5; part++)
        {
            var m = new Clay(); float x0 = -22.5f + part * 9;
            for (int i = 0; i < 13; i++)
            {
                bool front = i >= 9; float x = x0 + (front ? (i - 9) * 2.25f : i) + D(-.4f, .4f), z = front ? D(-4.3f, -3.5f) : i % 2 == 0 ? D(4.6f, 5.7f) : D(3.6f, 4.5f), big = front ? D(.55f, .85f) : D(.65f, 1.15f); bool cold = D(0, 1) < .32f;
                if (i % 5 == 3) { Stump(m, D(.38f, .52f), D(.55f, 1.05f)); m.Set(new Vector3(x, -.03f, z)); continue; }
                Plant(m, big, cold ? violet : deep, cold ? lilac : fresh, dice, D(0, 1) < .30f); m.Set(new Vector3(x, 0, z), D(0, 360));
            }
            Put("Garden " + part, m.Bake("Garden " + part), stone, Vector3.zero);
        }
        // Weapons of earlier fights.
        Piece("Weapons", m =>
        {
            for (int i = 0; i < 9; i++)
            {
                float x = -19 + i * 4.7f + (float)dice.NextDouble() * 1.6f, z = 3.6f + (float)dice.NextDouble() * 1.7f; var q = Quaternion.Euler((float)dice.NextDouble() * 24 - 12, 0, (float)dice.NextDouble() * 44 - 22); var at = new Vector3(x, -.06f, z); m.look = 0;
                if (i % 2 == 0) { m.Box(at, new Vector3(.10f, .72f, .03f), Pale, q); m.Box(at + q * Vector3.up * .72f, new Vector3(.34f, .06f, .08f), Gold, q); m.Box(at + q * Vector3.up * .78f, new Vector3(.055f, .26f, .055f), Wine, q); m.Box(at + q * Vector3.up * 1.04f, new Vector3(.09f, .08f, .09f), Gold, q); }
                else { m.Lathe(at, Wood, 6, q, .032f, 0, .028f, 1.75f); m.Lathe(at + q * Vector3.up * 1.72f, Pale, 4, q, .03f, 0, .085f, .12f, 0, .46f); m.Face(at + q * new Vector3(0, 1.36f, -.02f), q * Vector3.right * .34f, q * Vector3.up * .26f, C("4d5f72"), at + Vector3.forward * 5, .3f); }
            }
        }, (Vector3.zero, 0, 1));
        foreach (var (x, y, z, w) in new[] { (-11.4f, 5.4f, 27, 2.2f), (-3.2f, 5.2f, 27, 1.7f), (17, 3.8f, 24, 2.2f), (-21, 3.7f, 21, 1.9f), (1.5f, low, 18, 1.6f), (28, 7, 34, 2.4f) }) Burn(fires, new Vector3(x, y, z), w, w * 1.5f, (float)dice.NextDouble());
        Put("Roof fires", fires.Bake("Roof fires"), flame, Vector3.zero);
        var mist = new Clay(); mist.Face(new Vector3(-50, 0, 0), Vector3.right * 100, Vector3.up * 2.6f, Color.white, Vector3.forward); for (int k = 0; k < 4; k++) mist.uv[k] = new Vector2(k % 2, k / 2);
        Put("Mist", mist.Bake("Mist"), mat("Mist", "Game/Haze", k => k.renderQueue = 2600), new Vector3(0, low, 14.4f));
        // Nothing reads these meshes while the game runs, so the phone need not keep a second copy of them beside the one it draws from.
        foreach (var m in AssetDatabase.LoadAllAssetsAtPath(store).OfType<Mesh>()) { var o = new SerializedObject(m); o.FindProperty("m_IsReadable").boolValue = false; o.ApplyModifiedPropertiesWithoutUndo(); }
        Debug.Log("Arena: " + corners + " corners"); AssetDatabase.SaveAssets();
    }
}
