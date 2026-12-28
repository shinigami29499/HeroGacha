using System.Collections.Generic;
using UnityEngine;

/// <summary>Solid shapes for effects, made in code: the great fist, the head of the dragon, the plates of the barrier.</summary>
public static class Forge
{
    /// <summary>Joins rounded blocks and thorns to one mesh. uv.x says what a part is made of (see Molten.shader).</summary>
    class Mould
    {
        readonly List<Vector3> v = new(), n = new(); readonly List<Vector2> uv = new(); readonly List<int> tri = new();

        /// <summary>A block with round edges. soft: 1 = an egg, less = more of a box.</summary>
        public Mould Block(Vector3 at, Vector3 size, float soft = .5f, Vector3 turn = default, float kind = 0)
        {
            const int w = 16, h = 10; int first = v.Count; var q = Quaternion.Euler(turn); float S(float x) => Mathf.Sign(x) * Mathf.Pow(Mathf.Abs(x), soft); float N(float x) => Mathf.Sign(x) * Mathf.Pow(Mathf.Abs(x), 2 - soft);
            for (int k = 0; k <= h; k++)
                for (int i = 0; i <= w; i++)
                {
                    float a = i * Mathf.PI * 2 / w, b = Mathf.Clamp(k * Mathf.PI / h, .001f, Mathf.PI - .001f); float x = Mathf.Cos(a), z = Mathf.Sin(a), sb = Mathf.Sin(b), cb = Mathf.Cos(b);
                    v.Add(at + q * Vector3.Scale(size * .5f, new Vector3(S(x) * S(sb), S(cb), S(z) * S(sb)))); n.Add(q * new Vector3(N(x) * N(sb) / size.x, N(cb) / size.y, N(z) * N(sb) / size.z).normalized); uv.Add(new Vector2(kind, 0));
                    if (k < h && i < w) { int p = first + k * (w + 1) + i; tri.AddRange(new[] { p, p + 1, p + w + 1, p + 1, p + w + 2, p + w + 1 }); }
                }
            return this;
        }

        /// <summary>A bent thorn along some points.</summary>
        public Mould Thorn(float thick, float kind, params Vector3[] way)
        {
            const int w = 8, m = 9; int first = v.Count;
            for (int k = 0; k <= m; k++)
            {
                float t = k / (float)m; Vector3 At(float s) { s = Mathf.Clamp01(s) * (way.Length - 1); int j = Mathf.Min(way.Length - 2, (int)s); return Vector3.Lerp(way[j], way[j + 1], s - j); }
                var p = (At(t - .15f) + At(t) * 2 + At(t + .15f)) / 4; if (k == 0) p = way[0]; if (k == m) p = way[^1]; var go = (At(t + .1f) - At(t - .1f)).normalized; var x = Vector3.Cross(go, Mathf.Abs(go.y) > .9f ? Vector3.right : Vector3.up).normalized; var y = Vector3.Cross(go, x);
                for (int i = 0; i <= w; i++)
                {
                    float a = i * Mathf.PI * 2 / w; var d = x * Mathf.Cos(a) + y * Mathf.Sin(a); v.Add(p + d * (thick * Mathf.Pow(1 - t, .75f))); n.Add(d); uv.Add(new Vector2(kind, 0));
                    if (k < m && i < w) { int q = first + k * (w + 1) + i; tri.AddRange(new[] { q, q + w + 1, q + 1, q + 1, q + w + 1, q + w + 2 }); }
                }
            }
            return this;
        }

        public Mesh Make()
        {
            // outside is the front, for every triangle
            for (int i = 0; i < tri.Count; i += 3) if (Vector3.Dot(Vector3.Cross(v[tri[i + 1]] - v[tri[i]], v[tri[i + 2]] - v[tri[i]]), n[tri[i]] + n[tri[i + 1]] + n[tri[i + 2]]) < 0) (tri[i + 1], tri[i + 2]) = (tri[i + 2], tri[i + 1]);
            var m = new Mesh { name = "Forged" }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(tri, 0); m.bounds = new Bounds(Vector3.zero, Vector3.one * 6); return m;
        }
    }

    /// <summary>A closed fist, about 1 m, that strikes along +z; the back of the hand is up.</summary>
    public static Mesh Fist()
    {
        var m = new Mould().Block(new(0, .02f, -.22f), new(1.02f, .72f, .86f), .55f).Block(new(0, 0, -.80f), new(.66f, .60f, .60f), .7f);
        for (int i = 0; i < 4; i++)
        {
            float x = -.375f + .25f * i, long_ = i is 1 or 2 ? 1 : .93f;
            m.Block(new(x, .16f, .30f * long_), new(.262f, .40f, .46f), .55f, new(14, 0, 0)).Block(new(x, -.17f, .36f * long_), new(.256f, .36f, .34f), .55f, new(-8, 0, 0)).Block(new(x, -.34f, .10f), new(.245f, .24f, .40f), .6f);
        }
        return m.Block(new(-.40f, -.22f, .20f), new(.30f, .28f, .62f), .6f, new(0, 34, 0)).Block(new(-.12f, -.30f, .47f), new(.50f, .25f, .25f), .6f, new(0, 12, 0)).Make();
    }

    /// <summary>The head of the dragon, about 1.6 m long, looks along +z with an open mouth.</summary>
    public static Mesh Head()
    {
        var m = new Mould().Block(new(0, .02f, -.10f), new(.84f, .70f, .98f), .8f).Block(new(0, .06f, .58f), new(.60f, .38f, .92f), .65f, new(6, 0, 0)).Block(new(0, .17f, .98f), new(.50f, .30f, .30f), .8f)
            .Block(new(0, -.36f, .40f), new(.46f, .17f, 1.02f), .6f, new(26, 0, 0)).Block(new(0, -.14f, .20f), new(.40f, .16f, .8f), .8f, new(12, 0, 0), 1);
        foreach (int s in new[] { -1, 1 })
        {
            m.Block(new(.31f * s, .30f, .20f), new(.30f, .17f, .56f), .7f, new(18, 14 * s, -20 * s)).Block(new(.375f * s, .15f, .27f), new(.12f, .13f, .24f), 1, new(0, 10 * s, 0), 2)
             .Block(new(.18f * s, .24f, 1.06f), new(.17f, .15f, .17f), 1).Block(new(.36f * s, -.12f, -.06f), new(.28f, .40f, .62f), .8f)
             .Thorn(.115f, 1, new(.24f * s, .30f, -.12f), new(.34f * s, .66f, -.42f), new(.44f * s, .80f, -.92f), new(.36f * s, 1.12f, -1.36f)).Thorn(.06f, 1, new(.38f * s, .68f, -.56f), new(.62f * s, .92f, -.74f), new(.66f * s, 1.18f, -.98f))
             .Thorn(.13f, 0, new(.40f * s, .04f, -.22f), new(.76f * s, .14f, -.60f), new(.90f * s, .06f, -1.0f)).Thorn(.10f, 0, new(.36f * s, -.22f, -.10f), new(.62f * s, -.34f, -.50f), new(.66f * s, -.52f, -.82f));
            for (int k = 0; k < 4; k++) m.Thorn(.045f, 1, new((.23f - .02f * k) * s, -.08f, .52f + .15f * k), new((.22f - .02f * k) * s, -.26f + .02f * k, .55f + .15f * k)).Thorn(.035f, 1, new((.19f - .01f * k) * s, -.30f - .06f * k, .40f + .14f * k), new((.18f - .01f * k) * s, -.16f - .05f * k, .45f + .14f * k));
        }
        return m.Make();
    }

    /// <summary>The plates of the barrier: hexagons and a few pentagons over a whole ball, each bent like the ball, so that its outline is round. normal: middle of the plate; uv: 0 middle .. 1 rim, own number; uv2: place on the plate.</summary>
    public static Mesh Plates()
    {
        const int f = 3; float g = (1 + Mathf.Sqrt(5)) / 2;
        var c = new[] { new Vector3(-1, g, 0), new Vector3(1, g, 0), new Vector3(-1, -g, 0), new Vector3(1, -g, 0), new Vector3(0, -1, g), new Vector3(0, 1, g), new Vector3(0, -1, -g), new Vector3(0, 1, -g), new Vector3(g, 0, -1), new Vector3(g, 0, 1), new Vector3(-g, 0, -1), new Vector3(-g, 0, 1) };
        var face = new[] { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 };
        var spots = new List<Vector3>(); var round = new List<List<Vector3>>(); var tilt = Quaternion.FromToRotation((c[0] + c[1] + c[5]).normalized, Vector3.up);
        int Spot(Vector3 p) { p = p.normalized; int i = spots.FindIndex(q => (q - p).sqrMagnitude < 1e-4f); if (i < 0) { i = spots.Count; spots.Add(p); round.Add(new()); } return i; }
        for (int t = 0; t < 60; t += 3)
        {
            Vector3 a = tilt * c[face[t]], b = tilt * c[face[t + 1]], d = tilt * c[face[t + 2]]; Vector3 At(int i, int j) => a + (b - a) * i / f + (d - a) * j / f;
            void Three(Vector3 p, Vector3 q, Vector3 r) { var mid = (p.normalized + q.normalized + r.normalized).normalized; round[Spot(p)].Add(mid); round[Spot(q)].Add(mid); round[Spot(r)].Add(mid); }
            for (int i = 0; i < f; i++) for (int j = 0; j < f - i; j++) { Three(At(i, j), At(i + 1, j), At(i, j + 1)); if (i + j < f - 1) Three(At(i + 1, j), At(i + 1, j + 1), At(i, j + 1)); }
        }
        var v = new List<Vector3>(); var no = new List<Vector3>(); var uv = new List<Vector2>(); var on = new List<Vector2>(); var tri = new List<int>(); var dice = new System.Random(8);
        for (int i = 0; i < spots.Count; i++)
        {
            var n = spots[i]; if (round[i].TrueForAll(p => p.y < .001f - Fx.BallHigh / Fx.BallWide)) continue;          // below the ground there is nothing, Dome.shader cuts the plates that cross it
            var x = Vector3.Cross(Mathf.Abs(n.y) > .95f ? Vector3.forward : Vector3.up, n).normalized; var y = Vector3.Cross(n, x); float own = (float)dice.NextDouble(); int first = v.Count;
            var rim = round[i]; rim.Sort((p, q) => Mathf.Atan2(Vector3.Dot(p, y), Vector3.Dot(p, x)).CompareTo(Mathf.Atan2(Vector3.Dot(q, y), Vector3.Dot(q, x))));
            float corner = 0; foreach (var p in rim) corner += Vector3.Distance(p, n) / rim.Count;
            void Put(Vector3 p, float d) { v.Add(p); no.Add(n); uv.Add(new Vector2(d, own)); on.Add(new Vector2(-Vector3.Dot(p, x), Vector3.Dot(p, y)) / corner); }
            const int rings = 3, parts = 2; int round_ = rim.Count * parts; Put(n, 0);
            for (int j = 1; j <= rings; j++) for (int k = 0; k < round_; k++) { var edge = Vector3.Lerp(rim[k / parts], rim[(k / parts + 1) % rim.Count], k % parts / (float)parts); Put(Vector3.Lerp(n, edge, j / (float)rings).normalized, j / (float)rings); }
            for (int k = 0; k < round_; k++) Put(v[first + 1 + (rings - 1) * round_ + k], 2);          // the lower rim of the edge: a plate that stands out is thick, Dome.shader pulls it inwards
            for (int k = 0; k < round_; k++)
            {
                int next = (k + 1) % round_; tri.AddRange(new[] { first, first + 1 + next, first + 1 + k });
                for (int j = 1; j <= rings; j++) { int a = first + 1 + (j - 1) * round_, b = a + round_; tri.AddRange(new[] { a + k, a + next, b + next, a + k, b + next, b + k }); }
            }
        }
        if (Vector3.Dot(Vector3.Cross(v[tri[1]] - v[tri[0]], v[tri[2]] - v[tri[0]]), no[0]) < 0) tri.Reverse();
        return new Mesh { vertices = v.ToArray(), normals = no.ToArray(), uv = uv.ToArray(), uv2 = on.ToArray(), triangles = tri.ToArray(), bounds = new Bounds(Vector3.zero, Vector3.one * 6) };
    }
}

/// <summary>A dragon of fire. Only its head is led; the body follows on the way the head has taken, and winds wherever that way looks straight.</summary>
public class Dragon
{
    const int Rings = 52, Sides = 10; static Mesh head; static readonly int Age = Shader.PropertyToID("_Burst");
    readonly List<Vector3> way = new(); readonly float own = Random.Range(0, 50f); Mesh body; Vector3 up = Vector3.up; readonly MaterialPropertyBlock look = new();
    readonly Vector3[] at = new Vector3[Rings], back = new Vector3[Rings]; readonly List<Vector3> v = new(), n = new(); readonly List<Vector2> uv = new(), more = new(); static int[] tri; float run;          // run: metres the head has gone
    static readonly Vector3[] plain = new Vector3[Rings]; static readonly float[] lies = new float[Rings];

    /// <summary>The head moves to this place.</summary>
    public void Go(Vector3 to)
    {
        if (way.Count == 0) { way.Add(to); return; }
        var last = way[^1]; float far = (to - last).magnitude; for (float s = .04f; s < far; s += .04f) way.Add(Vector3.Lerp(last, to, s / far)); if (far > .02f) { way.Add(to); run += far; }
        if (way.Count > 900) way.RemoveRange(0, 300);
    }

    /// <summary>thick: radius of the body; length: metres from head to tail; gone: eaten away 0..1; turn: where the head looks instead of along its way; turned: how much.</summary>
    public void Draw(Material skin, float thick, float length, float gone, Vector3 turn = default, float turned = 0)
    {
        if (way.Count < 4 || gone >= 1) return;
        // even steps back along the way
        float step = length / (Rings - 1), left = 0; int k = way.Count - 1, used = 1; at[0] = way[k];
        while (used < Rings && k > 0) { float d = (way[k] - way[k - 1]).magnitude; while (left + d >= step * used && used < Rings) { at[used] = Vector3.Lerp(way[k], way[k - 1], d > 0 ? (step * used - left) / d : 0); used++; } left += d; k--; }
        for (int i = used; i < Rings; i++) at[i] = at[used - 1];
        for (int pass = 0; pass < 2; pass++) for (int i = 1; i < used - 1; i++) at[i] = (at[i - 1] + at[i] * 2 + at[i + 1]) / 4;
        if (used < 6) return; Wind(used, step, thick);
        if (!body) { body = new Mesh { name = "Dragon" }; body.MarkDynamic(); }
        if (tri == null) { var t = new List<int>(); for (int i = 0; i < Rings - 1; i++) for (int s = 0; s < Sides; s++) { int q = i * (Sides + 1) + s; t.AddRange(new[] { q, q + 1, q + Sides + 1, q + 1, q + Sides + 2, q + Sides + 1 }); } tri = t.ToArray(); }
        v.Clear(); n.Clear(); uv.Clear(); more.Clear(); var eye = FollowCam.Near; var ridge = up; float grown = Mathf.Clamp01(used / (float)Rings * 1.2f);
        for (int i = 0; i < Rings; i++)
        {
            float t = i / (Rings - 1f); var go = at[Mathf.Max(0, i - 1)] - at[Mathf.Min(Mathf.Max(i, 1), used - 1)]; if (go.sqrMagnitude < 1e-8f) go = i > 0 && used > 2 ? at[used - 3] - at[used - 2] : Vector3.forward; go.Normalize();
            ridge = Vector3.ProjectOnPlane(ridge, go); ridge = ridge.sqrMagnitude < 1e-5f ? Vector3.Cross(go, Vector3.right).normalized : ridge.normalized; ridge = Vector3.ProjectOnPlane(Vector3.Lerp(ridge, (Vector3.up * .5f + eye * .25f), .10f), go).normalized; back[i] = ridge; if (i == 0) up = ridge;
            var x = Vector3.Cross(ridge, go); float r = thick * (t < .12f ? Mathf.Lerp(.86f, .78f, t / .12f) : t < .4f ? Mathf.Lerp(.78f, 1, (t - .12f) / .28f) : Mathf.Lerp(1, .10f, Mathf.Pow((t - .4f) / .6f, 1.25f))) * (i >= used - 1 ? .02f : 1);
            for (int s = 0; s <= Sides; s++) { float a = s * Mathf.PI * 2 / Sides; var d = ridge * Mathf.Cos(a) + x * Mathf.Sin(a); v.Add(at[i] + d * r); n.Add(d); uv.Add(new Vector2(3, t * length)); more.Add(new Vector2(.5f - .5f * Mathf.Cos(a), 0)); }
        }
        body.Clear(); body.SetVertices(v); body.SetNormals(n); body.SetUVs(0, uv); body.SetUVs(1, more); body.SetTriangles(tri, 0); body.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f);
        look.SetVector(Age, new Vector4(gone, 1, own, 0)); Graphics.DrawMesh(body, Matrix4x4.identity, skin, 0, null, 0, look, false, false);
        // head
        var ahead = (at[0] - at[Mathf.Min(4, used - 1)]).normalized; if (turned > 0) ahead = Vector3.Slerp(ahead, turn.normalized, turned).normalized; var crest = Vector3.ProjectOnPlane(Vector3.up * .8f + eye * .5f + up * .2f, ahead).normalized; var face = Quaternion.LookRotation(ahead, crest); float big = thick * 2.35f * grown;
        head ??= Forge.Head(); if (!head) head = Forge.Head(); Graphics.DrawMesh(head, Matrix4x4.TRS(at[0] + ahead * big * .3f, face, Vector3.one * big), skin, 0, null, 0, look, false, false);
        // mane, beard, whiskers, the flames along the back, claws and the tail
        float time = Time.time; Vector3 H(float x, float y, float z) => at[0] + ahead * big * .3f + face * new Vector3(x, y, z) * big; var P = Blaze.P;
        for (int i = 0; i < 9; i++) { float a = (i - 4) * .52f, w = Mathf.Sin(time * 9 + i * 1.7f) * .12f; for (int j = 0; j < 7; j++) { float s = j / 6f; P[j] = H(Mathf.Sin(a) * (.36f + .52f * s), Mathf.Cos(a) * (.32f + .42f * s) + w * s, -.30f - 1.25f * s + .25f * s * s); } Thrust.Tongue(7, big * .30f, i % 3 == 0 ? .92f : i % 3 == 1 ? .68f : .48f, own + i * 3, gone); }
        foreach (int s in new[] { -1, 1 }) { for (int j = 0; j < 10; j++) { float q = j / 9f; P[j] = H(s * (.22f + .62f * q), .14f + .30f * Mathf.Sin(q * 3 + time * 5) * q - .25f * q, 1.02f - 1.5f * q); } Blaze.Strip(10, big * .035f, 0, .3f, 1, own + 40 + s, gone); }
        for (int i = 3; i < used - 3; i += 2) { float t = i / (Rings - 1f), r = thick * Mathf.Lerp(1.5f, .8f, t); var go = (at[i + 1] - at[i - 1]).normalized; for (int j = 0; j < 5; j++) { float q = j / 4f; P[j] = at[i] + back[i] * (r * (.4f + .95f * q)) + go * (r * 1.15f * q * q); } Thrust.Tongue(5, r * .80f, i % 4 == 3 ? .88f : .56f, own + i, gone); }
        foreach (float t in new[] { .22f, .52f })
            foreach (int s in new[] { -1, 1 })
            {
                int i = (int)(t * (Rings - 1)); if (i + 3 >= used) continue; var go = (at[i - 2] - at[i + 2]).normalized; var x = Vector3.Cross(back[i], go) * s; var root = at[i] + x * thick * .6f - back[i] * thick * .4f; var knee = root + x * thick * .9f - go * thick * .8f - back[i] * thick * .5f; var paw = knee + go * thick * 1.3f - back[i] * thick * (.9f + .2f * Mathf.Sin(time * 7 + s));
                for (int j = 0; j < 6; j++) { float q = j / 5f; P[j] = q < .5f ? Vector3.Lerp(root, knee, q * 2) : Vector3.Lerp(knee, paw, q * 2 - 1); } Blaze.Strip(6, thick * .34f, 0, .30f, 1, own + 60 + i + s, gone);
                for (int c = -1; c < 2; c++) { for (int j = 0; j < 4; j++) { float q = j / 3f; P[j] = paw + (go * .8f + x * (.45f * c) - back[i] * (.5f * q)) * (thick * .75f * q); } Blaze.Strip(4, thick * .13f, 0, .2f, 1, own + 70 + c, gone); }
            }
        var end = at[used - 1]; var tail = (end - at[Mathf.Max(0, used - 5)]).normalized; for (int i = -1; i < 2; i++) { for (int j = 0; j < 6; j++) { float q = j / 5f; P[j] = end + tail * (thick * 3.4f * q) + back[used - 2] * (thick * (i * 1.1f * q + .5f * Mathf.Sin(time * 8 + q * 3) * q)); } Thrust.Tongue(6, thick * .66f, i == 0 ? .90f : .60f, own + 80 + i, gone); }
        // Wisps stream back off its flanks, now on one side, now on the other.
        for (int i = 5; i < used - 6; i += 4) { var go = (at[i - 1] - at[i + 1]).normalized; var x = Vector3.Cross(back[i], go) * (i % 8 == 1 ? 1 : -1); float r = thick * Mathf.Lerp(1.3f, .7f, i / (Rings - 1f)); for (int j = 0; j < 6; j++) { float q = j / 5f; P[j] = at[i] + x * (r * (.55f + .9f * q)) - go * (r * 3.2f * q) + back[i] * (r * .6f * q * Mathf.Sin(time * 9 + i)); } Thrust.Tongue(6, r * .75f, i % 8 == 1 ? .88f : .56f, own + 90 + i, gone); }
    }

    /// <summary>A snake never lies straight. Where the body looks straight from our side it swings to the left and right of its way, all the more the straighter it is. The bends belong to the place, so the body glides through them; the head stays on its way.</summary>
    void Wind(int used, float step, float thick)
    {
        const int w = 5; if (used < 14) return; var eye = FollowCam.Near; float time = Time.time; System.Array.Copy(at, plain, used);
        for (int i = w; i < used - w; i++) lies[i] = 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.03f, .15f, Vector3.ProjectOnPlane(plain[i] - (plain[i - w] + plain[i + w]) / 2, eye).magnitude));
        for (int i = 0; i < w; i++) { lies[i] = lies[w]; lies[used - 1 - i] = lies[used - 1 - w]; }
        for (int pass = 0; pass < 6; pass++) { float was = lies[0]; for (int i = 1; i < used - 1; i++) { float now = lies[i]; lies[i] = (was + now * 2 + lies[i + 1]) / 4; was = now; } }
        for (int i = 1; i < used; i++)
        {
            var side = Vector3.Cross((plain[Mathf.Max(0, i - 2)] - plain[Mathf.Min(used - 1, i + 2)]).normalized, eye); side /= Mathf.Max(side.magnitude, .5f);          // little where it comes straight at us
            float x = run - i * step, swing = Mathf.Sin(x * 2.9f - time * 2.5f) + .25f * Mathf.Sin(x * 1.7f + time * 1.7f); at[i] = plain[i] + side * (thick * 1.5f * lies[i] * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.2f, 1.1f, i * step)) * swing);
            at[i].y = Mathf.Max(at[i].y, Mathf.Min(plain[i].y, .1f));          // not into the floor
        }
    }

    public void Free() { if (body) Object.Destroy(body); }
}
