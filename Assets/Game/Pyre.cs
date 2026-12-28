using System.Collections.Generic;
using UnityEngine;

/// <summary>The drawn fire (owner, 28 December 2026: "this kind of ing fire is out of placed.."): closed flame shapes with a dark drawn edge and flat steps of colour, like her dragon, and flat puffs of dark see-through smoke ("fire spell should have some form of smoke"). Looks only.
/// The sprites are Resources/Drawn.png (Tools/fire_atlas.py). All flames of a picture are one mesh, cut out and not blended (Resources/Cels.shader); smoke and the small glows are a second one, blended (Resources/Wisp.shader).
/// Flames live nowhere: whoever wants one stamps it again in every picture. Smoke rises and lives by itself, by the clock of the game, so a paused picture stands still.</summary>
[DefaultExecutionOrder(600)]
public class Pyre : MonoBehaviour
{
    /// <summary>A sprite of one flame with a root and a tip: its cell, and where both lie in it, in pixels of the cell of 256 from its upper left.</summary>
    public readonly struct Cel
    {
        public readonly int col, row; public readonly Vector2 root, tip; public readonly float half;          // half: half its width, pixels
        public Cel(int col, int row, float x0, float y0, float x1, float y1, float half) { this.col = col; this.row = row; root = new Vector2(x0, y0); tip = new Vector2(x1, y1); this.half = half; }
    }
    public static readonly Cel Tall = new(3, 1, 128, 204, 148, 8, 52), Curled = new(0, 2, 128, 208, 168, 10, 46), Round = new(3, 2, 128, 190, 134, 26, 58);

    struct Puff { public Vector3 at, rise; public float size, life, age, push, own; public int cell; }
    struct Ball { public Vector3 at, way; public float size, life, age, own; }          // a curling puff of fire that flies out of a burst
    static readonly List<Vector3> v = new(), sv = new(); static readonly List<Vector2> uv = new(), deep = new(), suv = new(), sdeep = new(); static readonly List<Color> sc = new(); static readonly List<int> tri = new(), stri = new();
    static readonly List<Puff> puffs = new(48); static readonly List<Ball> balls = new(48); static Pyre one; Mesh mesh, smoke; Material skin, mist;
    const int Most = 40, MostFlames = 2000;          // puffs at once; flame sprites at once

    /// <summary>For the checks: puffs of smoke in the air; flame sprites of the last picture.</summary>
    public static int Smoking => puffs.Count;
    public static int Burning { get; private set; }

    /// <summary>Begins with the first call. False: the sprites or a shader are missing, nothing can be drawn.</summary>
    public static bool Wake() { if (!one) one = new GameObject("Pyre").AddComponent<Pyre>(); return one.skin && one.mist; }

    void Awake()
    {
        Clear(); puffs.Clear(); balls.Clear(); mesh = new Mesh { name = "Drawn fire" }; mesh.MarkDynamic(); smoke = new Mesh { name = "Drawn smoke" }; smoke.MarkDynamic();
        var sprites = Resources.Load<Texture2D>("Drawn"); var cut = Resources.Load<Shader>("Cels"); var blend = Resources.Load<Shader>("Wisp");
        if (!sprites || !cut || !cut.isSupported || !blend || !blend.isSupported) { Debug.LogWarning("The drawn fire is missing (Drawn.png, Cels.shader or Wisp.shader)"); return; }
        skin = new Material(cut); skin.SetTexture("_Tex", sprites); mist = new Material(blend); mist.SetTexture("_Tex", sprites);
    }
    void OnDestroy() { Destroy(mesh); Destroy(smoke); if (skin) Destroy(skin); if (mist) Destroy(mist); if (one == this) { one = null; puffs.Clear(); balls.Clear(); } }
    static void Clear() { v.Clear(); uv.Clear(); deep.Clear(); tri.Clear(); sv.Clear(); suv.Clear(); sdeep.Clear(); sc.Clear(); stri.Clear(); }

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

    /// <summary>A flame from its root to its tip, both in the world, turned to the camera. half: half its width at the widest place, metres.</summary>
    public static void Lick(in Cel cel, Vector3 root, Vector3 tip, float half, bool mirror = false, float push = 0)
    {
        if (!Wake() || v.Count > MostFlames * 4 || half <= .001f) return;
        var right = Right; var up = Up; var go = tip - root; var dir = new Vector2(Vector3.Dot(go, right), Vector3.Dot(go, up)); float length = dir.magnitude; if (length < .005f) return; dir /= length;
        var axis = new Vector2(cel.tip.x - cel.root.x, cel.root.y - cel.tip.y); float pixels = axis.magnitude; axis /= pixels;          // y upwards
        float along = length / pixels, across = half / cel.half * (mirror ? -1 : 1);
        int first = v.Count;
        for (int i = 0; i < 4; i++)
        {
            float px = i < 2 ? 0 : 256, py = i == 1 || i == 2 ? 0 : 256;          // pixels from the upper left
            var d = new Vector2(px - cel.root.x, cel.root.y - py); float a = Vector2.Dot(d, axis) * along, b = (d.x * axis.y - d.y * axis.x) * across;
            var flat = dir * a + new Vector2(dir.y, -dir.x) * b; v.Add(root + right * flat.x + up * flat.y);
        }
        Corners(uv, cel.col, cel.row); var z = new Vector2(push, 0); deep.Add(z); deep.Add(z); deep.Add(z); deep.Add(z); Quad(tri, first);
    }

    /// <summary>A strip of fire along the first n points, turned to the camera, pointed at both ends: thin deep red at its sides, white-hot in the middle. half: half its width at the widest place, metres. It lies in space: what goes round behind an arm is hidden by it.</summary>
    public static void Ribbon(Vector3[] line, int n, float half, float push = 0)
    {
        if (!Wake() || v.Count > MostFlames * 4 || n < 2 || half <= .0005f) return; var eye = FollowCam.Near; var side = Vector3.zero; int first = v.Count; var d = new Vector2(push, 0);
        for (int i = 0; i < n; i++)
        {
            var go = line[Mathf.Min(n - 1, i + 1)] - line[Mathf.Max(0, i - 1)]; var s = Vector3.Cross(go, eye); if (s.sqrMagnitude > 1e-10f) { s = s.normalized; if (i > 0 && Vector3.Dot(s, side) < 0) s = -s; side = s; }
            float t = i / (n - 1f), w = half * Mathf.Pow(Mathf.Sin(Mathf.PI * (.04f + .92f * t)), .7f) * (.45f + .55f * t);          // the head is at the end
            v.Add(line[i] - side * w); v.Add(line[i] + side * w); uv.Add(new Vector2(.875f, .008f)); uv.Add(new Vector2(.875f, .242f)); deep.Add(d); deep.Add(d);          // cell (3,3), across
            if (i > 0) { int q = first + i * 2; tri.Add(q - 2); tri.Add(q); tri.Add(q - 1); tri.Add(q - 1); tri.Add(q); tri.Add(q + 1); }
        }
    }

    static readonly Vector3[] needle = new Vector3[3];
    /// <summary>A spark: a short pointed streak along its flight.</summary>
    public static void Spark(Vector3 from, Vector3 to, float half, float push = 0) { needle[0] = from; needle[1] = Vector3.Lerp(from, to, .65f); needle[2] = to; Ribbon(needle, 3, half, push); }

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

    static void See(Vector3 at, float wide, float high, int col, int row, Color tone, float push, bool mirror)
    {
        if (sv.Count > 1200) return; var x = Right * (mirror ? -wide : wide) * .5f; var y = Up * high * .5f; int first = sv.Count;
        sv.Add(at - x - y); sv.Add(at - x + y); sv.Add(at + x + y); sv.Add(at + x - y);
        Corners(suv, col, row); var d = new Vector2(push, 0); for (int i = 0; i < 4; i++) { sdeep.Add(d); sc.Add(tone); } Quad(stri, first);
    }

    /// <summary>A small soft light for one picture. size: across; power: 0..1.</summary>
    public static void Glow(Vector3 at, float size, float power, float push = 0) { if (Wake() && power > .01f) See(at, size, size, 2, 2, new Color(1, 0, 0, power), push, false); }

    /// <summary>A puff of smoke that rises, grows and is eaten away. size: across, at its largest; rise: metres a second.</summary>
    public static bool Smoke(Vector3 at, Vector3 rise, float size, float life, float push = .2f)
    {
        if (!Wake()) return false; if (puffs.Count >= Most) puffs.RemoveAt(0);
        puffs.Add(new Puff { at = at, rise = rise, size = size, life = life, push = push, own = Random.value, cell = Random.Range(0, 4) }); return true;
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        for (int i = puffs.Count - 1; i >= 0; i--)
        {
            var p = puffs[i]; p.age += dt; if (p.age >= p.life) { puffs.RemoveAt(i); continue; }
            p.at += p.rise * dt; p.rise *= 1 - .8f * dt; puffs[i] = p;
        }
        for (int i = balls.Count - 1; i >= 0; i--)
        {
            var b = balls[i]; b.age += dt; b.at += b.way * dt; b.way *= Mathf.Max(0, 1 - 7 * dt); float u = b.age / b.life;
            if (u >= 1) { balls.RemoveAt(i); Smoke(b.at, Vector3.up * .45f, b.size * 1.1f, Random.Range(.7f, 1.1f), .15f); continue; }
            balls[i] = b;
            float size = b.size * (.5f + .5f * (1 - (1 - u) * (1 - u) * (1 - u))) * (1 - .55f * Mathf.InverseLerp(.6f, 1, u));
            Stamp(2, 3, b.at, size, size, new Vector2(.5f, .5f), b.own + u * (b.own > 180 ? 70 : -70), b.own > 180);
        }
        foreach (var p in puffs)
        {
            float u = p.age / p.life, grow = .55f + .45f * (1 - (1 - u) * (1 - u) * (1 - u)), size = p.size * grow;          // quickly to its size
            See(p.at, size, size, p.cell % 2, 3, new Color(0, Mathf.InverseLerp(.45f, 1, u), p.own, .66f * Mathf.Min(1, u * 9)), p.push, p.cell > 1);
        }
        Burning = v.Count / 4;
        if (skin && tri.Count > 0) { mesh.Clear(); mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetUVs(1, deep); mesh.SetTriangles(tri, 0); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f); Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, null, false, false); }
        if (mist && stri.Count > 0) { smoke.Clear(); smoke.SetVertices(sv); smoke.SetUVs(0, suv); smoke.SetUVs(1, sdeep); smoke.SetColors(sc); smoke.SetTriangles(stri, 0); smoke.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f); Graphics.DrawMesh(smoke, Matrix4x4.identity, mist, 0, null, 0, null, false, false); }
        Clear();
    }
}
