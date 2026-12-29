using System.Collections.Generic;
using UnityEngine;

/// <summary>The fire. Its flames live (owner, 28 December 2026: "i want sth more of a burning"): each is one square that Resources/Blaze.shader fills with moving noise, so no picture repeats and no flame has a drawn outline. The same mesh holds balls of fire with their trails, cords, their light, embers and round puffs of smoke, which lie under all fire ("fire spell should have some form of smoke"): one draw.
/// Only the curling puffs of a burst are drawn sprites (Resources/Drawn.png, Tools/fire_atlas.py, cut out by Resources/Cels.shader). Looks only.
/// Flames live nowhere: whoever wants one asks again in every picture. Smoke rises and lives by itself, by the clock of the game, so a paused picture stands still.</summary>
[DefaultExecutionOrder(600)]
public class Pyre : MonoBehaviour
{
    struct Puff { public Vector3 at, rise; public float size, life, age, push, own; }
    struct Ball { public Vector3 at, way; public float size, life, age, own; }          // a curling puff of fire that flies out of a burst
    const int OfFlame = 0, OfStrip = 1, OfGlow = 2, OfSmoke = 3, OfEmber = 4, OfBall = 5, OfTail = 6, OfBurnt = 7;          // the kinds of Blaze.shader
    static readonly List<Vector3> v = new(), fv = new(); static readonly List<Vector2> uv = new(), deep = new(), fuv = new(); static readonly List<Vector4> fone = new(), ftwo = new(); static readonly List<int> tri = new(), ftri = new(), under = new();          // under: smoke, drawn before all fire so that it never lies over it
    static readonly List<Puff> puffs = new(48); static readonly List<Ball> balls = new(48); static Pyre one; Mesh mesh, live; Material skin, fire;
    const int Most = 56, MostFlames = 2000;          // puffs at once; squares of fire at once

    /// <summary>For the checks: puffs of smoke in the air; flame sprites of the last picture.</summary>
    public static int Smoking => puffs.Count;
    public static int Burning { get; private set; }

    /// <summary>Begins with the first call. False: the sprites or a shader are missing, nothing can be drawn.</summary>
    public static bool Wake() { if (!one) one = new GameObject("Pyre").AddComponent<Pyre>(); return one.skin && one.fire; }

    void Awake()
    {
        Clear(); puffs.Clear(); balls.Clear(); mesh = new Mesh { name = "Drawn fire" }; mesh.MarkDynamic(); live = new Mesh { name = "Live fire" }; live.MarkDynamic();
        var sprites = Resources.Load<Texture2D>("Drawn"); var cut = Resources.Load<Shader>("Cels"); var burn = Resources.Load<Shader>("Blaze");
        if (!sprites || !cut || !cut.isSupported || !burn || !burn.isSupported) { Debug.LogWarning("The fire is missing (Drawn.png, Cels.shader or Blaze.shader)"); return; }
        skin = new Material(cut); skin.SetTexture("_Tex", sprites); fire = new Material(burn);
    }
    void OnDestroy() { Destroy(mesh); Destroy(live); if (skin) Destroy(skin); if (fire) Destroy(fire); if (one == this) { one = null; puffs.Clear(); balls.Clear(); } }
    static void Clear() { v.Clear(); uv.Clear(); deep.Clear(); tri.Clear(); fv.Clear(); fuv.Clear(); fone.Clear(); ftwo.Clear(); ftri.Clear(); under.Clear(); }

    static Vector3 Right => FollowCam.View * Vector3.right;
    static Vector3 Up => FollowCam.View * Vector3.up;

    static void Quad(List<int> into, int first) { into.Add(first); into.Add(first + 1); into.Add(first + 2); into.Add(first); into.Add(first + 2); into.Add(first + 3); }

    static void Corners(List<Vector2> into, int col, int row) { float u = col * .25f, w = 1 - (row + 1) * .25f; into.Add(new Vector2(u, w)); into.Add(new Vector2(u, w + .25f)); into.Add(new Vector2(u + .25f, w + .25f)); into.Add(new Vector2(u + .25f, w)); }

    /// <summary>A whole cell that faces the camera. at: where its pivot comes to stand; pivot: the point of the cell, 0..1 from its lower left; angle: degrees, to the left is positive; push: metres behind (+) or in front (-) for the depth alone.</summary>
    public static void Stamp(int col, int row, Vector3 at, float wide, float high, Vector2 pivot, float angle = 0, bool mirror = false, float push = 0)
    {
        if (!Wake() || v.Count > MostFlames * 4 || wide <= .001f || high <= .001f) return;
        float a = angle * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a); var x = Right * c + Up * s; var y = Up * c - Right * s; if (mirror) x = -x;
        int first = v.Count; float left = -pivot.x * wide, right = left + wide, low = -pivot.y * high, top = low + high;
        v.Add(at + x * left + y * low); v.Add(at + x * left + y * top); v.Add(at + x * right + y * top); v.Add(at + x * right + y * low);
        Corners(uv, col, row); var d = new Vector2(push, 0); deep.Add(d); deep.Add(d); deep.Add(d); deep.Add(d); Quad(tri, first);
    }

    static bool Room => Wake() && fv.Count < MostFlames * 4;

    static Vector3 face, faceRight, faceUp; static float faceSize;
    /// <summary>All fire asked for from now on burns away before this head, so that nobody's face is hidden by flames (28 December 2026). reach: half the size of the head, metres. Without a place: no head any more. Who sets it takes it back.</summary>
    public static void Face(Vector3 at, float reach) { face = at; faceSize = reach; faceRight = Right / reach; faceUp = Up / reach; }
    public static void Face() => faceSize = 0;

    // The last two numbers: how far beside and above that head the point lies in the picture, counted in heads.
    static void Point(Vector3 at, float x, float y, float push, int kind, float seed, float rate, float power, float hollow)
    {
        fv.Add(at); fuv.Add(new Vector2(x, y)); fone.Add(new Vector4(push, kind, seed, rate)); var off = at - face; ftwo.Add(faceSize > 0 ? new Vector4(power, hollow, Vector3.Dot(off, faceRight), Vector3.Dot(off, faceUp)) : new Vector4(power, hollow, 9, 9));
    }

    /// <summary>One square from its root to its tip, side to both sides of that line.</summary>
    static void Square(int kind, Vector3 root, Vector3 tip, Vector3 side, float seed, float rate, float power, float hollow, float push)
    {
        int first = fv.Count;
        Point(root - side, -1, 0, push, kind, seed, rate, power, hollow); Point(tip - side, -1, 1, push, kind, seed, rate, power, hollow); Point(tip + side, 1, 1, push, kind, seed, rate, power, hollow); Point(root + side, 1, 0, push, kind, seed, rate, power, hollow);
        Quad(kind == OfSmoke ? under : ftri, first);
    }

    /// <summary>A flame from its root to its tip, both in the world, turned to the camera. half: half its width, metres; seed: its own number, so no two burn alike; push: metres behind (+) or in front (-) for the depth alone; rate: how fast its own clock runs; hollow: 0..1 its middle is left open, so what it holds is seen.</summary>
    public static void Lick(Vector3 root, Vector3 tip, float half, float seed, float push = 0, float power = 1, float rate = 1, float hollow = 0)
    {
        if (!Room || half <= .001f || power <= .01f) return;
        var right = Right; var up = Up; var go = tip - root; var dir = new Vector2(Vector3.Dot(go, right), Vector3.Dot(go, up)); if (dir.magnitude < .005f) return; dir = dir * (1 / dir.magnitude);
        Square(OfFlame, root, tip, (right * dir.y - up * dir.x) * half, seed, rate, power, hollow, push);
    }

    /// <summary>A soft cord of fire along the first n points, turned to the camera, round at both ends. It lies in space: what goes round behind an arm is hidden by it.</summary>
    public static void Ribbon(Vector3[] line, int n, float half, float seed, float push = 0, float power = 1)
    {
        if (!Room || n < 2 || half <= .0005f || power <= .01f) return;
        float all = 0; for (int i = 1; i < n; i++) all += (line[i] - line[i - 1]).magnitude; if (all < .005f) return;
        Band(OfStrip, line, n, half, all, seed, power, all / half, push);
    }

    static void Band(int kind, Vector3[] line, int n, float half, float all, float seed, float power, float hollow, float push)
    {
        if (!Room || n < 2 || half <= .0005f || power <= .01f) return;
        var eye = FollowCam.Near; var side = Vector3.zero; int first = fv.Count; float gone = 0;
        for (int i = 0; i < n; i++)
        {
            var go = line[Mathf.Min(n - 1, i + 1)] - line[Mathf.Max(0, i - 1)]; var s = Vector3.Cross(go, eye); if (s.sqrMagnitude > 1e-10f) { s = s.normalized; if (i > 0 && Vector3.Dot(s, side) < 0) s = -s; side = s; }
            if (i > 0) gone += (line[i] - line[i - 1]).magnitude;
            Point(line[i] - side * half, -1, gone / all, push, kind, seed, 1, power, hollow); Point(line[i] + side * half, 1, gone / all, push, kind, seed, 1, power, hollow);
            if (i > 0) { int q = first + i * 2; ftri.Add(q - 2); ftri.Add(q); ftri.Add(q - 1); ftri.Add(q - 1); ftri.Add(q); ftri.Add(q + 1); }
        }
    }

    /// <summary>Share of its size up to which a ball is closed: nothing shows through there, before a face neither.</summary>
    public const float Solid = .875f;
    /// <summary>A ball of fire round this place. size: its radius, metres; back: against its way; the longer that is (0..1), the longer it is drawn; along: half the line round which it lies, for a foot; zero: a ball; warm: 1 with a white-yellow heart, less: calmer and only orange.</summary>
    public static void Orb(Vector3 at, float size, Vector3 back, float seed, float push = 0, float power = 1, Vector3 along = default, float warm = 1)
    {
        if (!Room || size <= .004f || power <= .01f) return;
        var right = Right; var up = Up; var dir = new Vector2(Vector3.Dot(back, right), Vector3.Dot(back, up)); float pull = Mathf.Min(1, dir.magnitude); dir = pull > .01f ? dir * (1 / dir.magnitude) : new Vector2(0, 1); var on = right * dir.x + up * dir.y; var side = right * dir.y - up * dir.x;
        // Length and angle of that line on the picture go into one number for Blaze.shader (Ball): whole part its length in 64ths, rest its angle.
        float half = size * 1.75f, sx = Vector3.Dot(along, side) / half, sy = Vector3.Dot(along, on) / (half * (1 + .275f * pull)), far = Mathf.Min(3, Mathf.Sqrt(sx * sx + sy * sy)), line = far < .02f ? 0 : Mathf.Floor(far * 64) + 1 + .01f + .98f * Mathf.Repeat(Mathf.Atan2(sy, sx) / (2 * Mathf.PI), 1);
        half *= 1 + Mathf.Floor(line) / 64; float tall = half * (2 + .55f * pull); Square(OfBall, at - on * (tall * .37f), at + on * (tall * .63f), side * half, seed, warm, power, line, push);
    }

    /// <summary>The trail of a ball of fire along the first n points, the first is the ball. half: half its width there, metres.</summary>
    public static void Tail(Vector3[] line, int n, float half, float seed, float push = 0, float power = 1)
    {
        float all = 0; for (int i = 1; i < n; i++) all += (line[i] - line[i - 1]).magnitude; if (all < half) return; Band(OfTail, line, n, half, all, seed, power, all / half, push);
    }

    /// <summary>A burnt spot, flat on the floor. along: its long side; heat: 1 fresh .. 0 cold.</summary>
    public static void Burnt(Vector3 at, Vector3 along, float half, float length, float seed, float heat, float power)
    {
        if (!Room || power <= .01f) return; along.y = 0; along.Normalize(); at.y += .012f; along *= length;
        Square(OfBurnt, at - along, at + along, new Vector3(along.z, 0, -along.x).normalized * half, seed, heat, power, 0, 0);
    }

    /// <summary>A burnt ring, flat on the floor, with nothing in its middle: no point of the open middle is drawn at all. reach: the radius of its hottest line, metres.</summary>
    public static void Scorch(Vector3 at, float reach, float seed, float heat, float power)
    {
        if (!Room || power <= .01f) return; const int n = 20; float wide = reach / .82f; int first = fv.Count; at.y += .012f;
        for (int i = 0; i <= n; i++)
        {
            float w = i * Mathf.PI * 2 / n, x = Mathf.Cos(w), z = Mathf.Sin(w); for (int k = 0; k < 2; k++) { float r = k == 0 ? .64f : 1; Point(at + new Vector3(x, 0, z) * (wide * r), x * r, z * r * .5f + .5f, 0, OfBurnt, seed, heat, power, 1); }
            if (i > 0) { int q = first + i * 2; ftri.Add(q - 2); ftri.Add(q - 1); ftri.Add(q); ftri.Add(q); ftri.Add(q - 1); ftri.Add(q + 1); }
        }
    }

    /// <summary>A spark: a short bright speck, drawn long along its flight.</summary>
    public static void Spark(Vector3 from, Vector3 to, float half, float push = 0, float power = 1)
    {
        if (!Room || half <= .0005f || power <= .01f) return; var go = to - from; if (go.sqrMagnitude < 1e-8f) return;
        Square(OfEmber, from, to, Vector3.Cross(go, FollowCam.Near).normalized * half, 0, 1, power, 0, push);
    }

    /// <summary>Embers that rise from a fire and go out, never the same way twice. reach: the size of the fire (half a fist), metres; spread: how wide they start; drift: where the air takes them in a life.</summary>
    public static void Embers(Vector3 at, float reach, float own, int count, float spread, Vector3 drift, float push = 0, float power = 1)
    {
        var right = Right; var up = Up;
        for (int k = 0; k < count; k++)
        {
            float go = Time.time * (.85f + .046f * (k * 7 % 5)) + own * 1.7f + k * .41f, turn = Mathf.Floor(go) % 977, f = go - Mathf.Floor(go), a = Chance(turn + k + own), b = Chance(turn * 1.7f + k * 5.3f + own * 2.1f);
            var p = at + right * ((a - .5f) * spread + Mathf.Sin(f * 7 + k) * reach * .5f) + up * (reach * (1 + 6.5f * f) * (.6f + .6f * b)) + drift * f; var size = up * (reach * (.34f + .24f * b) * (1 - .7f * f));
            Spark(p - size, p + size, size.magnitude * .5f, push, power * Mathf.Min(1, (1 - f) * 1.6f));
        }
    }
    static float Chance(float n) { n = Mathf.Sin(n * 12.9898f) * 43758.547f; return n - Mathf.Floor(n); }

    /// <summary>A burst: curling puffs of fire fly out, swell, and leave smoke where they end. size: of one puff, metres. False: it cannot be drawn.</summary>
    public static bool Burst(Vector3 at, int count, float size)
    {
        if (!Wake()) return false;
        for (int i = 0; i < count; i++)
        {
            float a = (i + Random.Range(-.3f, .3f)) * Mathf.PI * 2 / count; var way = Right * Mathf.Cos(a) + Up * (Mathf.Sin(a) * .8f + .3f);
            if (balls.Count >= Most) balls.RemoveAt(0);
            balls.Add(new Ball { at = at + way * (size * .3f), way = way * (size * Random.Range(4.5f, 7f)), size = size * Random.Range(.75f, 1.25f), life = Random.Range(.30f, .48f), own = Random.Range(0, 360f) });
        }
        return true;
    }

    /// <summary>A soft light for one picture, turned to the camera. power: 0..1.</summary>
    public static void Glow(Vector3 at, float size, float power, float push = 0) => Glow(at, size, size, power, push);
    public static void Glow(Vector3 at, float wide, float high, float power, float push)
    {
        if (!Room || power <= .01f) return; var up = Up * high * .5f;
        Square(OfGlow, at - up, at + up, Right * wide * .5f, 0, 1, power, 0, push);
    }

    /// <summary>The light of a fire on the floor, lying flat. wide, deep: across the picture and into it, metres.</summary>
    public static void Floor(Vector3 at, float wide, float deep, float power)
    {
        if (!Room || power <= .01f) return; var side = Right; side.y = 0; side.Normalize(); var on = new Vector3(-side.z, 0, side.x) * deep * .5f; at.y += .015f;
        Square(OfGlow, at - on, at + on, side * wide * .5f, 0, 1, power, 0, 0);
    }

    /// <summary>A thin wisp of smoke for one picture: who holds a fire moves it.</summary>
    public static void Fume(Vector3 at, float wide, float high, float seed, float power, float push = 0)
    {
        if (!Room || power <= .01f) return; var up = Up * high * .5f;
        Square(OfSmoke, at - up, at + up, Right * wide * .5f, seed, 1, power, 0, push);
    }

    /// <summary>A wisp of smoke that rises by itself, grows and thins away. size: across, at its largest; rise: metres a second.</summary>
    public static bool Smoke(Vector3 at, Vector3 rise, float size, float life, float push = .2f)
    {
        if (!Wake()) return false; if (puffs.Count >= Most) puffs.RemoveAt(0);
        puffs.Add(new Puff { at = at, rise = rise, size = size, life = life, push = push, own = Random.Range(0, 60f) }); return true;
    }

    /// <summary>The smoke that puffs up where a blow of fire has landed, behind the struck body. size: of the blow, metres; lit: 0..1 how much fire the one who struck has.</summary>
    public static void Puffs(Vector3 at, Vector3 away, float size, int count, float lit)
    {
        for (int i = 0; i < count; i++) { float w = (i + Random.value) * 2.4f; Smoke(at + away * (.10f + .05f * i) + new Vector3(Mathf.Cos(w), .6f + .5f * Mathf.Sin(w), 0) * (size * .28f), away * Random.Range(.5f, 1.0f) + Vector3.up * Random.Range(.45f, .85f), size * Mathf.Lerp(1.35f, 1.6f, lit) * Random.Range(.85f, 1.15f), Random.Range(.75f, 1.05f), .45f); }
    }

    /// <summary>Smoke and flying puffs go on and are laid for this picture.</summary>
    static void Step(float dt)
    {
        for (int i = puffs.Count - 1; i >= 0; i--)
        {
            var p = puffs[i]; p.age += dt; if (p.age >= p.life) { puffs.RemoveAt(i); continue; }
            p.at += p.rise * dt; p.rise *= 1 - .8f * dt; puffs[i] = p;
        }
        for (int i = balls.Count - 1; i >= 0; i--)
        {
            var b = balls[i]; b.age += dt; b.at += b.way * dt; b.way *= Mathf.Max(0, 1 - 7 * dt); float u = b.age / b.life;
            if (u >= 1) { balls.RemoveAt(i); if (i % 3 == 0) Smoke(b.at, Vector3.up * .45f, b.size * 1.7f, Random.Range(.7f, 1.1f), .15f); continue; }          // every third leaves smoke: many small puffs look like stones
            balls[i] = b;
            float size = b.size * (.5f + .5f * (1 - (1 - u) * (1 - u) * (1 - u))) * (1 - .55f * Mathf.InverseLerp(.6f, 1, u));
            Stamp(2, 3, b.at, size, size, new Vector2(.5f, .5f), b.own + u * (b.own > 180 ? 70 : -70), b.own > 180);
        }
        foreach (var p in puffs)
        {
            float u = p.age / p.life, size = p.size * (.55f + .45f * (1 - (1 - u) * (1 - u) * (1 - u)));          // quickly to its size
            Fume(p.at, size, size, p.own, 1.5f * Mathf.Min(1, u * 5) * (1 - u), p.push);
        }
    }

    void LateUpdate()
    {
        Step(Time.deltaTime); Burning = (v.Count + fv.Count) / 4;
        if (skin && tri.Count > 0) { mesh.Clear(); mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetUVs(1, deep); mesh.SetTriangles(tri, 0); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f); Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, null, false, false); }
        if (fire && fv.Count > 0) { under.AddRange(ftri); live.Clear(); live.SetVertices(fv); live.SetUVs(0, fuv); live.SetUVs(1, fone); live.SetUVs(2, ftwo); live.SetTriangles(under, 0); live.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f); Graphics.DrawMesh(live, Matrix4x4.identity, fire, 0, null, 0, null, false, false); }
        Clear(); Face();
    }
}
