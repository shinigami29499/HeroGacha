using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The after-images of a dodge: a few clear copies of the body along its way, in the colours of fire with a dark edge. The oldest goes first, all are gone half a second later. Drawn behind all fighters with the other shades of Fx. The meshes are made once and used again.</summary>
public static class Ghosts
{
    const int Most = 14; const float Life = .50f, In = .05f;          // images at once; seconds one is seen; seconds in which it comes, so that nothing flashes
    class Image { public readonly List<Mesh> meshes = new(); public readonly List<Matrix4x4> at = new(); public int parts, last = -9; public float age, share; public Fighter who; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() => System.Array.Clear(all, 0, Most);          // the editor keeps them from the last play, with a picture number far ahead
    static readonly Image[] all = new Image[Most]; static readonly List<SkinnedMeshRenderer> skins = new(); static readonly Dictionary<Mesh, int[]> light = new(); static Material look;

    /// <summary>For the checks: how many were left so far, and how many are seen now.</summary>
    public static int Left { get; private set; }
    public static int Seen { get { int n = 0; foreach (var i in all) if (i != null && i.last >= Time.frameCount - 1) n++; return n; } }

    static readonly Color Old = new(.80f, .13f, .05f), Young = new(1, .60f, .15f), OldLight = new(.86f, .50f, .20f), YoungLight = new(1, .88f, .58f);

    /// <summary>From now on so many images along the next metres.</summary>
    public static void Leave(Hero who, int count, float way, float seconds) => who.StartCoroutine(Trail(who, count, way, seconds));

    static IEnumerator Trail(Hero who, int count, float way, float seconds)
    {
        if (!look) { var shader = Resources.Load<Shader>("Ghost"); if (!shader || !shader.isSupported) { Debug.LogWarning("Ghost.shader is missing"); yield break; } look = new Material(shader); }
        float went = 0, time = 0; var last = who.Drawn; int left = 0; bool soft = who.job == Job.Healer; Color a = soft ? OldLight : Old, b = soft ? YoungLight : Young;
        while (true)
        {
            went += (who.Drawn - last).magnitude; last = who.Drawn; time += Time.deltaTime;
            if (left < count && time < seconds + .1f && went >= way * left / count) { Bake(who, (left + 1f) / count); left++; Left++; }
            int seen = 0; foreach (var i in all)
            {
                if (i == null || i.who != who || i.last < Time.frameCount - 2) continue; i.age += Time.deltaTime; if (i.age >= Life) { i.last = -9; continue; } i.last = Time.frameCount; seen++;
                var c = Color.Lerp(a, b, i.share); c.a = (.62f + .22f * i.share) * Mathf.SmoothStep(0, 1, i.age / In) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.30f, 1, i.age / Life)));
                for (int k = 0; k < i.parts; k++) Fx.Ghost(i.meshes[k], i.at[k], look, c, new Vector4(0, (1 - i.share) * count, i.share, 0));
            }
            if (seen == 0 && (left >= count || time > seconds + .1f)) yield break; yield return null;
        }
    }

    static void Bake(Hero who, float share)
    {
        int at = 0; for (int i = 0; i < Most; i++) { all[i] ??= new Image(); if (all[i].last < all[at].last) at = i; } var image = all[at];          // a free one, else the one that was seen longest ago
        who.GetComponentsInChildren(false, skins); image.parts = 0; image.at.Clear(); image.who = who; image.age = 0; image.share = share; image.last = Time.frameCount;
        foreach (var s in skins)
        {
            if (!s.enabled || !s.sharedMesh) continue; if (image.meshes.Count <= image.parts) image.meshes.Add(null); var m = image.meshes[image.parts]; if (!m) { m = image.meshes[image.parts] = new Mesh { name = "Ghost" }; m.MarkDynamic(); }
            s.BakeMesh(m, true); if (!light.TryGetValue(s.sharedMesh, out var corners)) light[s.sharedMesh] = corners = Lightest(s.sharedMesh);
            m.lodCount = 1; m.subMeshCount = 1; m.SetTriangles(corners, 0, false); image.at.Add(s.transform.localToWorldMatrix); image.parts++;
        }
    }

    /// <summary>All parts of the lightest version as one, so that a body needs one draw for each of its meshes.</summary>
    static int[] Lightest(Mesh from) { var list = new List<int>(); for (int k = 0; k < from.subMeshCount; k++) list.AddRange(from.GetIndices(k, from.lodCount - 1, true)); return list.ToArray(); }
}
