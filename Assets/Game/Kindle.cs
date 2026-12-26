using System.Collections.Generic;
using UnityEngine;

/// <summary>Shows how far Last Ember is awake, the passive of the warrior: a warm glow around the body and on the floor, embers that rise around it, and small red-gold sparks that fly back to her when she steals life.
/// Everything of all warriors is one mesh, drawn once a picture (Resources/Kindle.shader). The embers are worked out from the time alone; only the sparks are remembered. Nothing here may flash: all of it swells and fades.</summary>
[DefaultExecutionOrder(400)]
public class Kindle : MonoBehaviour
{
    const int Embers = 14, Most = 36;                 // around one body when the passive is fully awake; sparks in the air at once, for all together
    const float Flight = .62f, Apart = .28f;          // seconds a spark flies; seconds until the same one draws new sparks
    struct Spark { public Hero to; public Vector3 from, bow; public float age, size; }
    class Glow { public float awake, rest; public Vector3 trail; public bool known; }          // awake: shown, follows the real value slowly; trail: where the body was a moment ago, the older embers stay behind there

    static Kindle one; static readonly Spark[] sparks = new Spark[Most]; static int next;
    readonly Dictionary<Hero, Glow> all = new(); readonly List<Vector3> v = new(); readonly List<Vector2> uv = new(); readonly List<Color> c = new(); readonly List<int> tri = new(); Mesh mesh; Material skin;

    /// <summary>Begins with the first call; every hero may call it.</summary>
    public static void Wake() { if (!one) one = new GameObject("Kindle").AddComponent<Kindle>(); }

    /// <summary>For the checks: how strongly the glow around this one is shown, 0 to 1; sparks in the air.</summary>
    public static float Shown(Hero h) => one && one.all.TryGetValue(h, out var g) ? g.awake : 0;
    public static int Flying { get { int n = 0; foreach (var s in sparks) if (s.to) n++; return n; } }

    /// <summary>She has stolen life: a few sparks fly from the one who was struck back to her. much: health she got.</summary>
    public static void Back(Hero to, Vector3 from, float much)
    {
        if (!one || !one.all.TryGetValue(to, out var g) || g.rest > 0) return; g.rest = Apart; int count = much < 1 ? 1 : much < 4 ? 2 : 3;
        for (int i = 0; i < count; i++) { sparks[next] = new Spark { to = to, from = from + Random.insideUnitSphere * .12f, bow = new Vector3(Random.Range(-.45f, .45f), Random.Range(.25f, .60f), Random.Range(-.25f, .25f)), age = -.07f * i, size = Random.Range(.045f, .065f) }; next = (next + 1) % Most; }
    }

    void Awake()
    {
        System.Array.Clear(sparks, 0, Most); mesh = new Mesh { name = "Kindle" }; mesh.MarkDynamic(); var shader = Resources.Load<Shader>("Kindle"); if (shader && shader.isSupported) skin = new Material(shader); else Debug.LogWarning("Kindle.shader is missing");
    }
    void OnDestroy() { Destroy(mesh); if (skin) Destroy(skin); if (one == this) one = null; }

    static float R(float n) { n = Mathf.Sin(n * 12.9898f) * 43758.547f; return n - Mathf.Floor(n); }

    void LateUpdate()
    {
        float dt = Time.deltaTime, near = 1 - FollowCam.Closeup; v.Clear(); uv.Clear(); c.Clear(); tri.Clear(); var eye = FollowCam.Near; Vector3 right = FollowCam.View * Vector3.right, up = FollowCam.View * Vector3.up;
        for (int i = 0; i < Hero.Team.Count; i++)
        {
            var h = Hero.Team[i]; if (!h || h.job != Job.Warrior) continue; if (!all.TryGetValue(h, out var g)) all[h] = g = new Glow(); g.rest -= dt;
            g.awake = Mathf.MoveTowards(g.awake, h.Alive ? h.Ember : 0, dt * .7f); var at = h.transform.position; if (!g.known) { g.known = true; g.trail = at; } g.trail = Vector3.Lerp(g.trail, at, 1 - Mathf.Exp(-3.2f * dt));
            float awake = g.awake * near; if (awake > .04f) Body(at, g.trail, awake, h.Place * 17.3f, h == Hero.One ? 1 : .8f, right, up, eye);
        }
        for (int i = 0; i < Most; i++)
        {
            var s = sparks[i]; if (!s.to) continue; s.age += dt; if (s.age >= Flight || !s.to.Alive) { sparks[i] = default; continue; } sparks[i] = s; if (s.age < 0) continue;
            // Slowly away from the enemy, faster and faster to her, with a short tail.
            float t = s.age / Flight; var end = s.to.transform.position + Vector3.up * .62f; Vector3 a = Way(s, end, t), b = Way(s, end, t - .10f); float light = Mathf.SmoothStep(0, 1, t * 5) * Mathf.SmoothStep(0, 1, (1 - t) * 5) * near;
            var along = a - b; float long_ = along.magnitude; along = long_ > .01f ? along / long_ : up; var side = Vector3.Cross(along, eye).normalized; float r = s.size * (1 - .25f * t);
            Quad((a + b) / 2 + eye * .15f, side * r, along * (long_ / 2 + r), Color.Lerp(new Color(1.25f, .20f, .04f), new Color(1.5f, .74f, .16f), t), light);
        }
        if (tri.Count == 0 || !skin) return;
        mesh.Clear(); mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetColors(c); mesh.SetTriangles(tri, 0); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f); Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, null, false, false);
    }

    static Vector3 Way(in Spark s, Vector3 end, float t) { t = Mathf.Clamp01(t); float u = t * t * (1.6f - .6f * t); return Vector3.Lerp(s.from, end, u) + s.bow * (4 * u * (1 - u)); }

    /// <summary>Glow and embers of one body. part: the leader's is a little stronger.</summary>
    void Body(Vector3 at, Vector3 trail, float awake, float own, float part, Vector3 right, Vector3 up, Vector3 eye)
    {
        float time = Time.time, breath = 1 + .10f * Mathf.Sin(time * 1.9f + own), soft = awake * awake * (3 - 2 * awake); at.y = Mathf.Max(0, at.y);
        // Behind the body, so that it stands before its glow; low enough to touch the floor, never in it.
        float size = .52f + .18f * soft; Quad(at + Vector3.up * (.70f + .10f * soft) - eye * .22f, right * size * .92f, up * size, new Color(.95f, .20f, .035f), .30f * soft * part * breath);
        Quad(new Vector3(at.x, .025f, at.z), Vector3.right * (.55f + .30f * soft), Vector3.forward * (.42f + .24f * soft), new Color(.90f, .17f, .03f), .26f * soft * part * breath);
        for (int i = 0; i < Embers; i++)
        {
            float full = Mathf.Clamp01(awake * Embers - i); if (full <= 0) break;          // one after the other they come, each swelling
            float life = 1.5f + .9f * R(own + i), run = time / life + R(own + i * 3.1f), turn = Mathf.Floor(run), t = run - turn, seed = own + i * 7.7f + turn % 97 * 1.37f, a = R(seed) * 6.283f, r = .20f + .22f * R(seed + 1);
            var p = Vector3.Lerp(at, trail, t) + new Vector3(Mathf.Cos(a) * r + .06f * Mathf.Sin(time * 2.3f + seed), .10f + .55f * R(seed + 2) + (.45f + .40f * awake) * t, Mathf.Sin(a) * r * .8f); float s = (.018f + .016f * R(seed + 3)) * (1 - .4f * t);
            Quad(p, right * s, up * s, Color.Lerp(new Color(1.45f, .62f, .12f), new Color(1.0f, .16f, .03f), t), full * part * Mathf.Sin(Mathf.PI * t) * (.55f + .45f * awake));
        }
    }

    void Quad(Vector3 mid, Vector3 side, Vector3 high, Color tone, float light)
    {
        int n = v.Count; tone.a = light; v.Add(mid - side - high); v.Add(mid - side + high); v.Add(mid + side + high); v.Add(mid + side - high); uv.Add(new Vector2(-1, -1)); uv.Add(new Vector2(-1, 1)); uv.Add(new Vector2(1, 1)); uv.Add(new Vector2(1, -1));
        for (int i = 0; i < 4; i++) c.Add(tone); tri.Add(n); tri.Add(n + 1); tri.Add(n + 2); tri.Add(n); tri.Add(n + 2); tri.Add(n + 3);
    }
}
