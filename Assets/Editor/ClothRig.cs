using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The dress comes with six coarse skirt chains and stiff sleeves. This puts finer rings of bones into both and ties the cloth to them.
/// Works on the standing model with arms stretched out, in metres of the original.
/// </summary>
public static class ClothRig
{
    public static void Make(GameObject go, string path, bool ownDress = true)
    {
        var skins = go.GetComponentsInChildren<SkinnedMeshRenderer>();
        Transform Bone(string n) => go.GetComponentsInChildren<Transform>().First(t => t.name == n);
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<MoveSet>(), path);                       // only a box for the meshes

        var r = skins.First(s => s.name == "Body");
        var mesh = Object.Instantiate(r.sharedMesh);
        var bones = r.bones.ToList(); var bind = mesh.bindposes.ToList();
        var at = mesh.vertices.Select(v => r.transform.TransformPoint(v)).ToArray();
        var weights = mesh.boneWeights.Select(Read).ToArray();

        // Skirt: everything that hung on the old skirt bones.
        // A model that brings its own cloth bones (Cloth_Skirt_...) keeps them: a second set under the same names made Lielle's skirt collapse (29 December 2026).
        var loose = weights.Select(w => w.Where(x => bones[x.Key].name.Contains("Skirt") && !bones[x.Key].name.StartsWith("Cloth_")).Sum(x => x.Value)).ToArray();
        var dress = Enumerable.Range(0, at.Length).Where(i => loose[i] > .02f).ToArray();
        // A tight skirt has no bones of its own: it simply goes with hips and thighs.
        float high = ownDress || dress.Length == 0 ? 1.04f : dress.Max(i => at[i].y), low = dress.Length == 0 ? 0 : dress.Min(i => at[i].y);
        if (dress.Length > 0) Ring("Skirt", Bone("J_Bip_C_Hips"), 14, 4, dress, i => loose[i], i => (high - at[i].y) / (high - low), h => new Vector3(0, Mathf.Lerp(high, low, h), Mathf.Lerp(.005f, -.02f, h) * Front()), Vector3.right, Vector3.forward);
        for (int i = 0; i < weights.Length; i++) foreach (int k in weights[i].Keys.Where(k => bones[k].name.Contains("Skirt") && !bones[k].name.StartsWith("Cloth_")).ToArray()) weights[i].Remove(k);

        // Sleeves: the wide part below the elbow.
        var jacket = new HashSet<int>(Enumerable.Range(0, mesh.subMeshCount).Where(k => r.sharedMaterials[k].name.Contains("007_01_Tops")).SelectMany(k => mesh.GetTriangles(k)));
        if (ownDress) foreach (string side in new[] { "L", "R" })
        {
            var elbow = Bone($"J_Bip_{side}_LowerArm");
            float s = Mathf.Sign(elbow.position.x), from = Mathf.Abs(elbow.position.x) + .03f;
            var part = jacket.Where(i => at[i].x * s > from).ToArray();
            float to = part.Max(i => at[i].x * s);
            Vector3 mid = elbow.position, rim = part.Where(i => at[i].x * s > to - .03f).Aggregate(new Bounds(at[part.First(i => at[i].x * s > to - .03f)], Vector3.zero), (b, i) => { b.Encapsulate(at[i]); return b; }).center;
            Ring("Sleeve" + side, elbow, 10, 3, part, i => Mathf.SmoothStep(0, 1, (at[i].x * s - from) / (to - from) / .35f), i => (at[i].x * s - from) / (to - from),
                 h => new Vector3(Mathf.Lerp(from, to, h) * s, Mathf.Lerp(mid.y, rim.y, h), Mathf.Lerp(mid.z, rim.z, h)), Vector3.up, Vector3.forward);
        }
        mesh.boneWeights = weights.Select(Write).ToArray();
        mesh.bindposes = bind.ToArray();
        r.bones = bones.ToArray(); r.sharedMesh = mesh;

        // Bones that carry nothing any more cost time in every picture: out with them.
        foreach (var skin in skins)
        {
            var m = skin == r ? mesh : Object.Instantiate(skin.sharedMesh); m.name = skin.name;
            var w = m.boneWeights.Select(Read).ToArray();
            var used = w.SelectMany(x => x.Keys).Distinct().OrderBy(k => k).ToList();
            var place = used.Select((k, i) => (k, i)).ToDictionary(x => x.k, x => x.i);
            m.boneWeights = w.Select(x => Write(x.ToDictionary(y => place[y.Key], y => y.Value))).ToArray();
            var b = m.bindposes; m.bindposes = used.Select(k => b[k]).ToArray();
            var old = skin.bones; skin.bones = used.Select(k => old[k]).ToArray();
            skin.sharedMesh = m;
            AssetDatabase.AddObjectToAsset(m, path);
        }
        foreach (var t in go.GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("J_Sec") && t.name.Contains("Skirt")).ToArray()) if (t) Object.DestroyImmediate(t.gameObject);

        float Front() => Mathf.Sign(Bone("J_Bip_L_ToeBase").position.z - Bone("J_Bip_L_Foot").position.z);

        // One tube of cloth: chains around, rows along. depth 0 is the fixed edge, 1 the free one.
        void Ring(string name, Transform anchor, int chains, int parts, int[] points, System.Func<int, float> share, System.Func<int, float> depth, System.Func<float, Vector3> middle, Vector3 u, Vector3 v)
        {
            float Angle(int i) { var d = at[i] - middle(depth(i)); return Mathf.Atan2(Vector3.Dot(d, v), Vector3.Dot(d, u)); }
            var angles = points.ToDictionary(i => i, Angle);
            var first = bones.Count;
            for (int c = 0; c < chains; c++)
            {
                float a = c * Mathf.PI * 2 / chains; var way = u * Mathf.Cos(a) + v * Mathf.Sin(a);
                var parent = anchor;
                for (int row = 0; row <= parts; row++)
                {
                    float h = (float)row / parts, sum = 0, wide = 0;
                    foreach (int i in points)
                    {
                        float da = Mathf.DeltaAngle(angles[i] * Mathf.Rad2Deg, a * Mathf.Rad2Deg) / 18, dh = (depth(i) - h) / .13f, w = Mathf.Exp(-da * da - dh * dh) + 1e-9f;
                        var d = at[i] - middle(depth(i));
                        sum += w; wide += w * new Vector2(Vector3.Dot(d, u), Vector3.Dot(d, v)).magnitude;
                    }
                    var t = new GameObject($"Cloth_{name}_{c}_{row}").transform;
                    t.SetPositionAndRotation(middle(h) + way * (wide / sum), Quaternion.identity); t.SetParent(parent, true);
                    bones.Add(t); bind.Add(t.worldToLocalMatrix * r.transform.localToWorldMatrix);
                    parent = t;
                }
            }
            foreach (int i in points)
            {
                float own = Mathf.Clamp01(share(i)); if (own <= 0) continue;
                foreach (int k in weights[i].Keys.ToArray()) if (name != "Skirt" || !bones[k].name.Contains("Skirt")) weights[i][k] *= name == "Skirt" ? 1 : 1 - own;
                float round = Mathf.Repeat(angles[i] / (Mathf.PI * 2), 1) * chains, along = Mathf.Clamp(depth(i), 0, 1) * parts - .5f;
                int c0 = (int)round % chains, r0 = Mathf.FloorToInt(along); float fc = round - Mathf.Floor(round), fr = along - r0;
                void Add(int c, int row, float w)
                {
                    int k = first + c % chains * (parts + 1) + Mathf.Clamp(row, 0, parts - 1);
                    weights[i][k] = (weights[i].TryGetValue(k, out var x) ? x : 0) + w * own;
                }
                Add(c0, r0, (1 - fc) * (1 - fr)); Add(c0 + 1, r0, fc * (1 - fr)); Add(c0, r0 + 1, (1 - fc) * fr); Add(c0 + 1, r0 + 1, fc * fr);
            }
        }
    }

    static Dictionary<int, float> Read(BoneWeight b)
    {
        var d = new Dictionary<int, float>();
        void Add(int k, float w) { if (w > 0) d[k] = (d.TryGetValue(k, out var x) ? x : 0) + w; }
        Add(b.boneIndex0, b.weight0); Add(b.boneIndex1, b.weight1); Add(b.boneIndex2, b.weight2); Add(b.boneIndex3, b.weight3);
        return d;
    }

    static BoneWeight Write(Dictionary<int, float> d)
    {
        var best = d.Where(x => x.Value > 0).OrderByDescending(x => x.Value).Take(4).ToArray(); float sum = best.Sum(x => x.Value);
        var b = new BoneWeight();
        if (best.Length > 0) { b.boneIndex0 = best[0].Key; b.weight0 = best[0].Value / sum; }
        if (best.Length > 1) { b.boneIndex1 = best[1].Key; b.weight1 = best[1].Value / sum; }
        if (best.Length > 2) { b.boneIndex2 = best[2].Key; b.weight2 = best[2].Value / sum; }
        if (best.Length > 3) { b.boneIndex3 = best[3].Key; b.weight3 = best[3].Value / sum; }
        return b;
    }
}
