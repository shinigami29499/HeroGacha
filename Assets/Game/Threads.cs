using System.Collections.Generic;
using UnityEngine;

/// <summary>Fire made of many thin threads instead of one broad flame: streams, clean lines, small curls and sparks, all as strips of one mesh that is drawn once a picture (Resources/Thread.shader).
/// Nothing lives here: whoever wants fire lays it again in every picture, like the strips of Blaze. The points of a strip are taken from Blaze.P.</summary>
[DefaultExecutionOrder(500)]
public class Threads : MonoBehaviour
{
    static readonly List<Vector3> v = new(); static readonly List<Vector2> uv = new(), own = new(), run = new(); static readonly List<Color> c = new(); static readonly List<int> tri = new(); static Threads one; Mesh mesh; Material skin;
    const int Most = 24000;
    /// <summary>What lies on what among strips that lie in one another: a strip of a higher layer is drawn over all lower ones, whatever the distance says. Sorted by distance alone, two such strips cross piece by piece and show square patches. 0 unless set.</summary>
    public static int Layer; static readonly List<int> layers = new();

    /// <summary>Begins with the first call. False: the shader is missing, nothing can be drawn.</summary>
    public static bool Wake() { if (!one) one = new GameObject("Threads").AddComponent<Threads>(); return one.skin; }

    void Awake() { Clear(); mesh = new Mesh { name = "Threads" }; mesh.MarkDynamic(); var shader = Resources.Load<Shader>("Thread"); if (shader && shader.isSupported) skin = new Material(shader); else Debug.LogWarning("Thread.shader is missing"); }
    void OnDestroy() { Destroy(mesh); if (skin) Destroy(skin); if (one == this) one = null; }
    static void Clear() { v.Clear(); uv.Clear(); own.Clear(); run.Clear(); c.Clear(); tri.Clear(); layers.Clear(); }

    // What lies farther from us is drawn first, so that the strands of a column cross each other as they stand in space. Without garbage.
    static float[] depth = new float[4096]; static int[] order = new int[4096]; static readonly List<int> sorted = new();
    static List<int> Behind()
    {
        int n = tri.Count / 6; if (depth.Length < n) { depth = new float[n * 2]; order = new int[n * 2]; } var near = FollowCam.Near;
        for (int i = 0; i < n; i++) { order[i] = i; depth[i] = Vector3.Dot(v[tri[i * 6]] + v[tri[i * 6 + 5]], near) + layers[i] * 1000f; } System.Array.Sort(depth, order, 0, n);
        sorted.Clear(); for (int i = 0; i < n; i++) for (int k = 0, q = order[i] * 6; k < 6; k++) sorted.Add(tri[q + k]); return sorted;
    }

    /// <summary>Puts everything collected into a mesh.</summary>
    public static bool Bake(Mesh into)
    {
        into.Clear(); if (tri.Count == 0) return false;
        into.SetVertices(v); into.SetUVs(0, uv); into.SetUVs(1, own); into.SetUVs(2, run); into.SetColors(c); into.SetTriangles(Behind(), 0); into.bounds = new Bounds(Vector3.zero, Vector3.one * 1e4f); Clear(); return true;
    }
    void LateUpdate() { if (Bake(mesh) && skin) Graphics.DrawMesh(mesh, Matrix4x4.identity, skin, 0, null, 0, null, false, false); }

    /// <summary>A strip along the first n points of Blaze.P, as wide as wide * widths. many: threads side by side; heat: 0 dark red .. 1 cream; gone: 0 .. 1 burnt away; torn: how much the tip frays, below 0 the root; rough: 0 a clean line .. 1 all threads; speed: metres a second the threads run along it. face: for each point where the strip looks, instead of eye, for one that bends round something; warm: for each point what is added to the heat.</summary>
    public static void Lay(int n, float wide, float[] widths, Vector3 eye, float many, float heat, float seed, float gone = 0, float torn = 0, float rough = 1, float speed = 0, Vector3[] face = null, float[] warm = null)
    {
        if (gone >= 1 || wide <= .001f || v.Count > Most) return; Vector3 side = Vector3.zero; float far = 0; int first = v.Count; var tint = new Color(heat, gone, Mathf.Abs(torn), rough);
        for (int i = 0; i < n; i++)
        {
            var go = Blaze.P[Mathf.Min(n - 1, i + 1)] - Blaze.P[Mathf.Max(0, i - 1)]; var s = Vector3.Cross(go, face != null ? face[i] : eye); if (warm != null) tint.r = heat + warm[i]; if (s.sqrMagnitude > 1e-9f) { s = s.normalized; if (i > 0 && Vector3.Dot(s, side) < 0) s = -s; side = s; }
            if (i > 0) far += (Blaze.P[i] - Blaze.P[i - 1]).magnitude; float w = wide * widths[i] * .5f;
            for (int k = 0; k < 2; k++) { v.Add(Blaze.P[i] + side * (w * (k * 2 - 1))); uv.Add(new Vector2(far, k)); own.Add(new Vector2(seed, many)); run.Add(new Vector2(torn < 0 ? 1 - i / (n - 1f) : i / (n - 1f), speed)); c.Add(tint); }
            if (i > 0) { int q = first + i * 2; tri.Add(q - 2); tri.Add(q); tri.Add(q - 1); tri.Add(q - 1); tri.Add(q); tri.Add(q + 1); layers.Add(Layer); }
        }
    }

    /// <summary>For fire that must leave a face free: how far a flame that starts at from can go along way before, as we see it, it comes within keep of face. Much if it never does.</summary>
    public static float Room(Vector3 from, Vector3 way, Vector3 face, float keep)
    {
        var near = FollowCam.Near; var d = from - face; d -= near * Vector3.Dot(d, near); var w = way - near * Vector3.Dot(way, near);
        float seen = w.magnitude; if (seen < .01f) return 99; w /= seen;
        float b = Vector3.Dot(d, w), under = b * b - d.sqrMagnitude + keep * keep; if (under <= 0 || -b + Mathf.Sqrt(under) <= 0) return 99;
        return Mathf.Max(0, -b - Mathf.Sqrt(under)) / seen;
    }

    static readonly float[] needle = { .12f, 1, .12f };
    /// <summary>A spark: a short thin line along its flight.</summary>
    public static void Spark(Vector3 from, Vector3 to, float wide, float heat, float gone, Vector3 eye) { Blaze.P[0] = from; Blaze.P[1] = Vector3.Lerp(from, to, .7f); Blaze.P[2] = to; Lay(3, wide, needle, eye, 1, heat, 0, gone, 0, 0); }
}
