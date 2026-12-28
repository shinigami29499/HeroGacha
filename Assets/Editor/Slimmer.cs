using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Cuts the meshes of a fighter down to the corners the fight needs (Slim.cs). The full meshes stay in the project for the tools of the editor, but nothing in the fight points at them any more, so they are not in the game.</summary>
public static class Slimmer
{
    /// <summary>Gives every skinned mesh of this body its two small ones. They lie beside the full mesh, in the same file. A mesh that cannot be cut without a difference stays as it is.</summary>
    public static void Cut(GameObject body)
    {
        var points = body.GetComponent<Animator>(); var trunk = new HashSet<Transform>();
        foreach (var b in new[] { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.Head }) if (points.GetBoneTransform(b) is { } t && t) trunk.Add(t);
        foreach (var r in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var full = r.sharedMesh; string path = AssetDatabase.GetAssetPath(full); if (!full || full.lodCount < 4 || path == "") continue;
            if (r.name == "Full") { if (body.name is "Hero" or "Foe") r.gameObject.tag = "EditorOnly"; else Object.DestroyImmediate(r.gameObject); continue; }          // the grown body for close-ups: no code shows it, only the tools of the editor, and they take the hero of the scene. Unity leaves such objects out of a scene, but not out of a prefab in Resources
            var hold = Outermost(full, r.bones, trunk); var near = Of(full, path, " near", Slim.Near, hold); var far = Of(full, path, " far", Slim.Far, hold); if (!near || !far) continue;
            var s = r.gameObject.AddComponent<Slim>(); s.near = near; s.far = far; var box = r.localBounds; r.sharedMesh = far; r.localBounds = box;
        }
    }

    /// <summary>The full meshes again, for the tools that look at a body from close by.</summary>
    public static void Whole(GameObject body)
    {
        foreach (var s in body.GetComponentsInChildren<Slim>(true)) { var r = s.GetComponent<SkinnedMeshRenderer>(); if (AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(s.far)).OfType<Mesh>().FirstOrDefault(m => m.name + " far" == s.far.name) is { } full) r.sharedMesh = full; }
    }

    static Mesh Of(Mesh full, string path, string name, int[] levels, HashSet<int> hold)
    {
        var there = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>().FirstOrDefault(m => m.name == full.name + name); if (there) return there;          // the enemy wears the same body as the hero
        var made = Make(full, levels, hold); if (!made) return null; made.name = full.name + name; AssetDatabase.AddObjectToAsset(made, path);
        Debug.Log($"Mesh {made.name}: {made.vertexCount} of {full.vertexCount} corners"); return made;
    }

    static Mesh Make(Mesh full, int[] levels, HashSet<int> hold)
    {
        int parts = full.subMeshCount; var corners = new int[parts, levels.Length][]; var used = new SortedSet<int>(hold);
        for (int s = 0; s < parts; s++) for (int l = 0; l < levels.Length; l++) used.UnionWith(corners[s, l] = full.GetIndices(s, levels[l], true));
        var from = used.ToArray(); var to = new Dictionary<int, int>(); for (int i = 0; i < from.Length; i++) to[from[i]] = i; T[] Take<T>(T[] all) => all.Length == 0 ? all : from.Select(i => all[i]).ToArray();

        var m = new Mesh { indexFormat = from.Length > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
        m.vertices = Take(full.vertices); m.normals = Take(full.normals); m.tangents = Take(full.tangents); m.uv = Take(full.uv); m.colors32 = Take(full.colors32); m.boneWeights = Take(full.boneWeights); m.bindposes = full.bindposes;
        Vector3[] at = new Vector3[full.vertexCount], n = new Vector3[full.vertexCount], t = new Vector3[full.vertexCount]; Vector3[] Any(Vector3[] all) => all.Any(v => v != Vector3.zero) ? Take(all) : null;
        for (int k = 0; k < full.blendShapeCount; k++) for (int f = 0; f < full.GetBlendShapeFrameCount(k); f++) { full.GetBlendShapeFrameVertices(k, f, at, n, t); m.AddBlendShapeFrame(full.GetBlendShapeName(k), full.GetBlendShapeFrameWeight(k, f), Take(at), Any(n), Any(t)); }

        m.subMeshCount = parts; for (int s = 0; s < parts; s++) m.SetTriangles(Enumerable.Range(0, levels.Length).SelectMany(l => corners[s, l]).Select(i => to[i]).ToArray(), s, false);
        m.lodCount = levels.Length; for (int s = 0; s < parts; s++) for (int l = 0, start = 0; l < levels.Length; start += corners[s, l++].Length) m.SetLod(s, l, new MeshLodRange((uint)start, (uint)corners[s, l].Length));
        m.bounds = full.bounds; m.UploadMeshData(false);

        // Every triangle has to come back as it was, or the full mesh stays.
        bool same = m.lodCount == levels.Length && m.blendShapeCount == full.blendShapeCount; for (int s = 0; same && s < parts; s++) for (int l = 0; same && l < levels.Length; l++) same = m.GetIndices(s, l, true).Select(i => from[i]).SequenceEqual(corners[s, l]);
        if (same) return m; Debug.LogError($"Mesh {full.name} could not be cut down, the full one is used"); Object.DestroyImmediate(m); return null;
    }

    /// <summary>The outermost corners of trunk and head: the fallen lie on them (Daze.Touch), so they stay in every version and a body lies as high as before.</summary>
    static HashSet<int> Outermost(Mesh full, Transform[] bones, HashSet<Transform> trunk)
    {
        var at = full.vertices; var weight = full.boneWeights; var bind = full.bindposes; var hold = new HashSet<int>();
        foreach (var bone in Enumerable.Range(0, bones.Length).Where(b => trunk.Contains(bones[b])))
        {
            var own = Enumerable.Range(0, at.Length).Where(i => weight[i].boneIndex0 == bone && weight[i].weight0 >= .7f).Select(i => (i, p: bind[bone].MultiplyPoint3x4(at[i]))).ToList(); if (own.Count == 0) continue;
            for (int x = -1; x < 2; x++) for (int y = -1; y < 2; y++) for (int z = -1; z < 2; z++) { if (x == 0 && y == 0 && z == 0) continue; var way = new Vector3(x, y, z).normalized; int best = 0; for (int k = 1; k < own.Count; k++) if (Vector3.Dot(own[k].p, way) > Vector3.Dot(own[best].p, way)) best = k; hold.Add(own[best].i); }
        }
        return hold;
    }
}
