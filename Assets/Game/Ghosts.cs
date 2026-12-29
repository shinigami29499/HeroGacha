using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The after-images of an evade: a few clear copies of the body along its way, each hero's in a look of its own (Wakes.cs). The oldest goes first, all are gone about half a second later. Drawn behind all fighters with the other shades of Fx. The meshes are made once and used again.</summary>
public static class Ghosts
{
    const int Most = 14; const float In = .05f, Later = .035f;          // images at once; seconds in which one comes, so that nothing flashes; seconds between the images of a jump
    class Image { public readonly List<Mesh> meshes = new(); public readonly List<Matrix4x4> at = new(); public int parts, last = -9, copies; public float age; public Vector3 jump; public float share; public Fighter who; }
    static readonly Image[] all = new Image[Most]; static readonly List<SkinnedMeshRenderer> skins = new(); static readonly Dictionary<Mesh, int[]> light = new(); static readonly Dictionary<Wake, Material> looks = new();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { System.Array.Clear(all, 0, Most); looks.Clear(); Wake.Clear(); flakes = null; flake = null; }          // the editor keeps them from the last play, with a picture number far ahead

    /// <summary>For the checks: how many were left so far, and how many are seen now.</summary>
    public static int Left { get; private set; }
    public static int Seen { get { int n = 0; foreach (var i in all) if (i != null && i.last >= Time.frameCount - 1) n += i.copies; return n; } }

    /// <summary>From now on so many images along the next metres.</summary>
    public static void Leave(Hero who, int count, float way, float seconds) => who.StartCoroutine(Trail(who, new Wake.Steps(count, way, seconds, who.Drawn), default));
    /// <summary>She is gone from here and stands there at once: so many images on the line between, all in the pose she leaves in. To be called before she is moved.</summary>
    public static void Jump(Hero who, int count, Vector3 to) { to -= who.transform.position; to.y = 0; who.StartCoroutine(Trail(who, new Wake.Steps(count, 0, 0, who.Drawn), to)); }

    static IEnumerator Trail(Hero who, Wake.Steps steps, Vector3 jump)
    {
        var wake = Wake.Of(who); var look = Look(wake); if (!look) yield break; int count = steps.count; bool jumps = jump != default;
        if (jumps) { Bake(who, 1, count, jump); Left += count; for (int k = 0; k < count; k++) wake.Shed(who.Drawn + jump * k / count, k * Later); }
        for (bool first = true; ; first = false)
        {
            if (!jumps && steps.Next(who.Drawn, first ? 0 : Time.deltaTime)) { Bake(who, steps.left / (float)count, 1, default); Left++; wake.Shed(who.Drawn); }
            int seen = 0; foreach (var i in all)
            {
                if (i == null || i.who != who || i.last < Time.frameCount - 2) continue; i.age += Time.deltaTime; if (i.age >= wake.life + (i.copies - 1) * Later) { i.last = -9; continue; } i.last = Time.frameCount; seen++;
                for (int n = 0; n < i.copies; n++)
                {
                    float age = i.age - n * Later, share = i.copies > 1 ? (n + 1f) / i.copies : i.share; if (age < 0 || age >= wake.life) continue; var move = Matrix4x4.Translate(i.jump * n / i.copies);
                    var c = Color.Lerp(wake.old, wake.young, share); c.a *= Mathf.SmoothStep(0, 1, age / In); var copy = new Vector4(age / wake.life, (1 - share) * count, share, 0);
                    for (int k = 0; k < i.parts; k++) Fx.Ghost(i.meshes[k], move * i.at[k], look, c.linear, copy);          // linear: a command buffer hands a colour on as it is, a material would turn it
                }
            }
            if (seen == 0 && (jumps || steps.Over)) yield break; yield return null;
        }
    }

    /// <summary>One material for each look: it holds what never changes about it.</summary>
    static Material Look(Wake wake)
    {
        if (looks.TryGetValue(wake, out var m) && m) return m; var shader = Resources.Load<Shader>("Ghost"); if (!shader || !shader.isSupported) { Debug.LogWarning("Ghost.shader is missing"); return null; }
        m = new Material(shader) { name = "Ghost " + wake.name }; m.SetColor("_Line", wake.line); m.SetColor("_Heart", wake.heart); m.SetVector("_Melt", new Vector4(wake.grain, wake.order, (int)wake.ends, wake.begins)); m.SetVector("_Flow", new Vector4(wake.sway, wake.waves, wake.rise, wake.swell)); return looks[wake] = m;
    }

    static void Bake(Hero who, float share, int copies, Vector3 jump)
    {
        int at = 0; for (int i = 0; i < Most; i++) { all[i] ??= new Image(); if (all[i].last < all[at].last) at = i; } var image = all[at];          // a free one, else the one that was seen longest ago
        who.GetComponentsInChildren(false, skins); image.parts = 0; image.at.Clear(); image.who = who; image.age = 0; image.share = share; image.copies = copies; image.jump = jump; image.last = Time.frameCount;
        foreach (var s in skins)
        {
            if (!s.enabled || !s.sharedMesh) continue; if (image.meshes.Count <= image.parts) image.meshes.Add(null); var m = image.meshes[image.parts]; if (!m) { m = image.meshes[image.parts] = new Mesh { name = "Ghost" }; m.MarkDynamic(); }
            s.BakeMesh(m, true); if (!light.TryGetValue(s.sharedMesh, out var corners)) light[s.sharedMesh] = corners = Lightest(s.sharedMesh);
            m.lodCount = 1; m.subMeshCount = 1; m.SetTriangles(corners, 0, false); image.at.Add(s.transform.localToWorldMatrix); image.parts++;
        }
    }

    /// <summary>All parts of the lightest version as one, so that a body needs one draw for each of its meshes.</summary>
    static int[] Lightest(Mesh from) { var list = new List<int>(); for (int k = 0; k < from.subMeshCount; k++) list.AddRange(from.GetIndices(k, from.lodCount - 1, true)); return list.ToArray(); }

    // ---------------------------------------------------------------- what comes off the images: one mesh and one draw for all heroes together

    static Mesh flakes; static Material flake; static readonly List<Vector3> points = new(); static readonly List<Vector4> corner = new(), low = new(), top = new(); static readonly List<int> tris = new(); static readonly Wake.Lay lay = Put; static Vector3 right, up;
    static void Put(Vector3 at, float half, float turn, Wake.Bit kind, Color dark, Color bright, float there)
    {
        int n = points.Count; float c = Mathf.Cos(turn) * half, s = Mathf.Sin(turn) * half; Vector3 a = right * c + up * s, b = up * c - right * s; dark.a = bright.a = there;
        for (int k = 0; k < 4; k++) { float x = k % 2 * 2 - 1, y = k / 2 * 2 - 1; points.Add(at + a * x + b * y); corner.Add(new Vector4(x, y, (int)kind, 0)); low.Add(dark.linear); top.Add(bright.linear); }
        tris.Add(n); tris.Add(n + 2); tris.Add(n + 1); tris.Add(n + 1); tris.Add(n + 2); tris.Add(n + 3);
    }
    /// <summary>Fx calls it once in every picture, after all images are laid, so that they lie in front of them.</summary>
    public static void Flakes()
    {
        points.Clear(); corner.Clear(); low.Clear(); top.Clear(); tris.Clear(); var cam = Camera.main; if (cam) { right = cam.transform.right; up = cam.transform.up; } Wake.Step(Time.deltaTime, lay); if (points.Count == 0) return;
        if (!flake) { var shader = Resources.Load<Shader>("Flake"); if (!shader || !shader.isSupported) { Debug.LogWarning("Flake.shader is missing"); Wake.Clear(); return; } flake = new Material(shader); }
        if (!flakes) { flakes = new Mesh { name = "Flakes" }; flakes.MarkDynamic(); }
        flakes.Clear(); flakes.SetVertices(points); flakes.SetUVs(0, corner); flakes.SetUVs(1, low); flakes.SetUVs(2, top); flakes.SetTriangles(tris, 0, false); Fx.Ghost(flakes, Matrix4x4.identity, flake, Color.white, default);
    }
}
