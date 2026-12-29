using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Turns a grown-up looking humanoid model into a chibi one: big head, short arms and legs.
/// The mesh is reshaped once and gets a new, ordinary skeleton and avatar, so Unity fits every recorded move to the new body.
/// </summary>
public static class Chibi
{
    // Length along the bone and thickness across it, compared with the original.
    // The first set fits Unity-chan. Our own hero is taller and has a smaller head, so she needs more.
    static float Head = 1.32f, Hair = 1.02f, Hand = 1.25f, Foot = 1.2f;
    static float collar = .75f;                        // where the skin between top and collar begins, set anew for our own hero
    static bool own;
    static float Thigh = 1;                            // thickness of the thigh, on top of Leg
    static float Skirt = .78f;                         // our own hero's ends between knee and ankle
    static Vector2 Torso = new(.95f, 1.02f), Neck = new(.45f, .95f), Shoulder = new(.86f, .95f), Arm = new(.76f, 1.14f), Leg = new(.56f, 1.12f);

    public static void SizesForOwnHero()
    {
        own = true; plain = false; Skirt = .78f; Thigh = 1;
        Head = 1.55f; Hair = 1.42f; Hand = 1.25f; Foot = 1.15f;
        Torso = new(.92f, 1.03f); Neck = new(.5f, 1); Shoulder = new(.88f, .96f); Arm = new(.74f, 1.12f); Leg = new(.5f, 1.12f);
    }

    /// <summary>The stand-in keeps her head; body, arms and legs get a bit shorter. About five heads tall, as in team games.</summary>
    public static void SizesForGuest()
    {
        own = plain = false; Skirt = .88f; Thigh = .75f;
        Head = Hand = Foot = 1; Hair = .86f;
        Torso = new(.9f, .97f); Neck = new(.8f, 1); Shoulder = new(.92f, .97f); Arm = new(.85f, 1); Leg = new(.8f, .92f);
    }

    /// <summary>A borrowed model keeps her own shape, she only becomes a little smaller as a whole.</summary>
    public static void SizesForBorrowed()
    {
        const float all = .86f; plain = true;
        own = false; Skirt = Head = Hair = Hand = Foot = all; Thigh = 1;
        Torso = Neck = Shoulder = Arm = Leg = new(all, all);
    }

    static bool plain;                                // the face stays as it is, too

    class Part
    {
        public Vector3 from, to;                      // joint before and after
        public Matrix4x4 stretch;                     // how the flesh around it is scaled, in world directions
        public Vector3 Move(Vector3 p) => to + stretch.MultiplyVector(p - from);
    }

    public static GameObject Make(GameObject source, string folder)
    {
        var go = Object.Instantiate(source, Vector3.zero, Quaternion.identity);
        go.name = source.name;                        // the avatar finds the top of the skeleton by its name
        try
        {
            var body = go.GetComponent<Animator>();
            var human = body.avatar.humanDescription;
            var all = go.GetComponentsInChildren<Transform>(true);
            foreach (var s in human.skeleton)         // stand in the pose the avatar was made with
            {
                var t = all.FirstOrDefault(x => x.name == s.name);
                if (t && t != go.transform) { t.localPosition = s.position; t.localRotation = s.rotation; t.localScale = s.scale; }
            }

            var skins = go.GetComponentsInChildren<SkinnedMeshRenderer>(true).Where(r => r.bones.Length > 0).ToArray();
            var bones = new HashSet<Transform>();
            foreach (var b in skins.SelectMany(r => r.bones).Where(b => b)) for (var t = b; t && t != go.transform; t = t.parent) bones.Add(t);
            var known = new Dictionary<Transform, HumanBodyBones>();
            for (var b = HumanBodyBones.Hips; b < HumanBodyBones.LastBone; b++) if (body.GetBoneTransform(b) is var t && t) { known[t] = b; for (var up = t; up && up != go.transform; up = up.parent) bones.Add(up); }          // under a long robe nothing hangs on the feet, but the body stands on them
            var hips = body.GetBoneTransform(HumanBodyBones.Hips);
            var foot = body.GetBoneTransform(HumanBodyBones.LeftFoot);

            // First pass finds out how far the shorter legs lift the feet, the second one puts the soles back on the ground.
            var parts = new Dictionary<Transform, Part>();
            Shape(hips, hips.position, Matrix4x4.identity, body, bones, known, parts);
            float drop = foot.position.y * Foot - parts[foot].to.y;
            parts.Clear();
            Shape(hips, hips.position + Vector3.up * drop, Matrix4x4.identity, body, bones, known, parts);
            foreach (var b in bones) if (!parts.ContainsKey(b)) parts[b] = new Part { from = b.position, to = b.position, stretch = Matrix4x4.identity };

            if (own) collar = parts[body.GetBoneTransform(HumanBodyBones.Head)].to.y - .18f;
            var before = bones.ToDictionary(b => b, b => b.localToWorldMatrix);
            // Things that hang on a bone as a whole, such as eyes and mouth: they grow with it.
            var loose = all.Where(t => t != go.transform && !bones.Contains(t) && t.parent && bones.Contains(t.parent)).Select(t => (t, at: parts[t.parent].Move(t.position), size: parts[t.parent].stretch.MultiplyVector(Vector3.up).magnitude)).ToArray();
            foreach (var b in all.Where(bones.Contains)) b.position = parts[b].to;             // parents come first in this list
            foreach (var (t, at, size) in loose) { t.position = at; t.localScale *= size; }

            string path = folder + "/Chibi.asset";
            AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<MoveSet>(), path);       // only a box that holds meshes and avatar
            foreach (var r in skins) { r.sharedMesh = Reshape(r, before, parts); AssetDatabase.AddObjectToAsset(r.sharedMesh, path); }

            // The list in the download misses some bones and has another top name, so it is written anew from the model.
            human.skeleton = all.Select(t => new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale }).ToArray();
            var rest = all.Where(t => t != go.transform).Select(t => (t, t.localPosition, t.localRotation, t.localScale)).ToArray();
            var avatar = AvatarBuilder.BuildHumanAvatar(go, human);
            if (!avatar.isValid || !avatar.isHuman) { Debug.LogError("Chibi skeleton is not valid, the original body is used."); return source; }
            avatar.name = "ChibiAvatar";
            AssetDatabase.AddObjectToAsset(avatar, path);
            body.avatar = avatar;
            // A new avatar puts the bones back where they were, so they are moved once more.
            foreach (var (t, at, turn, size) in rest) { t.localPosition = at; t.localRotation = turn; t.localScale = size; }
            // Face, eyes, lashes and brows are loose parts of the head without bones of their own.
            var skull = body.GetBoneTransform(HumanBodyBones.Head);
            foreach (var r in skull.GetComponentsInChildren<Renderer>(true))
            {
                var skin = r as SkinnedMeshRenderer; var filter = r.GetComponent<MeshFilter>();
                if (skin && skin.bones.Length > 0 || !skin && !filter) continue;
                var mesh = Object.Instantiate(skin ? skin.sharedMesh : filter.sharedMesh); mesh.name = r.name;
                mesh.vertices = mesh.vertices.Select(v => r.transform.InverseTransformPoint(skull.position + Face((r.transform.TransformPoint(v) - skull.position) / Head) * Head)).ToArray();
                mesh.RecalculateBounds(); Round(mesh);
                AssetDatabase.AddObjectToAsset(mesh, path);
                if (skin) skin.sharedMesh = mesh; else filter.sharedMesh = mesh;
            }
            // Our own hero's face is one skinned mesh. It gets the same treatment, but milder: she stays a grown-up.
            foreach (var r in skins.Where(r => r.name == "Face" && !plain))
            {
                r.sharedMesh.vertices = r.sharedMesh.vertices.Select(v => r.transform.InverseTransformPoint(skull.position + OwnFace((r.transform.TransformPoint(v) - skull.position) / Head) * Head)).ToArray();
                Round(r.sharedMesh);
            }
            AssetDatabase.SaveAssets();
            var head = body.GetBoneTransform(HumanBodyBones.Head);
            // Lighter copies of the triangles inside the same mesh: seven heroes and eight enemies at full weight are too much for a phone.
            foreach (var r in skins) { MeshLodUtility.GenerateMeshLods(r.sharedMesh, 3); EditorUtility.SetDirty(r.sharedMesh); Debug.Log($"Mesh {r.name}: " + string.Join(", ", Enumerable.Range(0, r.sharedMesh.lodCount).Select(l => Enumerable.Range(0, r.sharedMesh.subMeshCount).Sum(s => r.sharedMesh.GetIndexCount(s, l)) / 3)) + " triangles"); }
            float top = skins.SelectMany(r => r.sharedMesh.vertices.Select(v => r.transform.TransformPoint(v).y))
                .Concat(go.GetComponentsInChildren<MeshFilter>(true).Where(f => f.sharedMesh).SelectMany(f => f.sharedMesh.vertices.Select(v => f.transform.TransformPoint(v).y))).Max();
            Debug.Log($"Chibi: {top:0.00} m tall, head from {head.position.y:0.00}, {top / (top - head.position.y):0.0} heads, legs {body.GetBoneTransform(HumanBodyBones.LeftUpperLeg).position.y / top:P0} of the height");
            return PrefabUtility.SaveAsPrefabAsset(go, folder + "/Chibi.prefab");
        }
        finally { Object.DestroyImmediate(go); }
    }

    /// <summary>For the ink line: the mean direction of all corners at one spot, kept in the tangents. Corners of the other side of thin cloth do not count.</summary>
    public static void Round(Mesh mesh)
    {
        Vector3[] v = mesh.vertices, n = mesh.normals;
        var spots = Enumerable.Range(0, v.Length).ToLookup(i => Vector3Int.RoundToInt(v[i] * 1e4f / Mathf.Max(mesh.bounds.size.magnitude, 1e-4f)));
        mesh.tangents = v.Select((p, i) =>
        {
            var sum = Vector3.zero;
            foreach (int k in spots[Vector3Int.RoundToInt(p * 1e4f / Mathf.Max(mesh.bounds.size.magnitude, 1e-4f))]) if (Vector3.Dot(n[k], n[i]) > -.3f) sum += n[k];
            sum.Normalize();
            return new Vector4(sum.x, sum.y, sum.z, 1);
        }).ToArray();
    }

    /// <summary>Chibi face: bigger eyes, short round chin. In metres of the original head, seen from the head bone.</summary>
    static Vector3 Face(Vector3 p)
    {
        float front = Mathf.SmoothStep(0, 1, (p.z - .01f) / .03f);
        // Eyes grow around their own middle; the skin around them gives way softly.
        var d = new Vector2(Mathf.Abs(p.x) - .044f, p.y - .05f);
        float r = new Vector2(d.x / .046f, d.y / .056f).sqrMagnitude, grow = r < 1 ? (1 - r) * (1 - r) * front : 0;
        p.x += Mathf.Sign(p.x) * d.x * .3f * grow;
        p.y += d.y * .75f * grow;
        // Everything below the eyes moves up, the cheeks get wider.
        const float line = .03f;
        float low = Mathf.Max(0, line - p.y);
        p.x *= 1 + .16f * Mathf.SmoothStep(0, 1, low / .045f) * Mathf.SmoothStep(0, 1, (p.z + .06f) / .06f);
        p.y += low * .3f;
        return p;
    }

    /// <summary>Eyes a little bigger, chin a little higher. In metres of the original head, seen from the head bone.</summary>
    static Vector3 OwnFace(Vector3 p)
    {
        float front = Mathf.SmoothStep(0, 1, (p.z - .01f) / .03f);
        var d = new Vector2(Mathf.Abs(p.x) - .045f, p.y - .052f);
        float r = new Vector2(d.x / .06f, d.y / .055f).sqrMagnitude, grow = r < 1 ? (1 - r) * (1 - r) * front : 0;
        p.x += Mathf.Sign(p.x) * d.x * .28f * grow;
        p.y += d.y * .6f * grow;
        p.y += Mathf.Max(0, .03f - p.y) * .28f;
        return p;
    }

    static void Shape(Transform t, Vector3 to, Matrix4x4 stretch, Animator body, HashSet<Transform> bones, Dictionary<Transform, HumanBodyBones> known, Dictionary<Transform, Part> parts)
    {
        string name = t.name.ToLowerInvariant();
        if (known.TryGetValue(t, out var b)) stretch = Stretch(b, t, body);
        else if (name.StartsWith("cloth_skirt")) stretch = Matrix4x4.Scale(new Vector3(1, Skirt, 1));
        else if (name.Contains("hair") || name.Contains("tail")) stretch = Matrix4x4.Scale(Vector3.one * Hair);   // hair does not grow with the head, or it would reach the ground
        var p = parts[t] = new Part { from = t.position, to = to, stretch = stretch };
        foreach (Transform c in t) if (bones.Contains(c)) Shape(c, p.Move(c.position), stretch, body, bones, known, parts);
    }

    static Matrix4x4 Stretch(HumanBodyBones b, Transform t, Animator body)
    {
        string n = b.ToString();
        if (n is "Head" or "Jaw" || n.EndsWith("Eye")) return Matrix4x4.Scale(Vector3.one * Head);
        if (n.EndsWith("Hand") || n.Contains("Thumb") || n.Contains("Index") || n.Contains("Middle") || n.Contains("Ring") || n.Contains("Little")) return Matrix4x4.Scale(Vector3.one * Hand);
        if (n.EndsWith("Foot") || n.EndsWith("Toes")) return Matrix4x4.Scale(Vector3.one * Foot);
        string side = n.StartsWith("Left") ? "Left" : "Right";
        (Vector2 size, string next) = n switch
        {
            "Neck" => (Neck, "Head"),
            "LeftShoulder" or "RightShoulder" => (Shoulder, side + "UpperArm"),
            "LeftUpperArm" or "RightUpperArm" => (Arm, side + "LowerArm"),
            "LeftLowerArm" or "RightLowerArm" => (Arm, side + "Hand"),
            "LeftUpperLeg" or "RightUpperLeg" => (new Vector2(Leg.x, Leg.y * Thigh), side + "LowerLeg"),
            "LeftLowerLeg" or "RightLowerLeg" => (Leg, side + "Foot"),
            _ => (Torso, null),
        };
        var to = next == null ? null : body.GetBoneTransform((HumanBodyBones)System.Enum.Parse(typeof(HumanBodyBones), next));
        var a = to ? (to.position - t.position).normalized : Vector3.up;
        // across * identity + (along - across) * a aT
        var m = Matrix4x4.identity;
        for (int i = 0; i < 3; i++) for (int k = 0; k < 3; k++) m[i, k] = (i == k ? size.y : 0) + (size.x - size.y) * a[i] * a[k];
        return m;
    }

    static Mesh Reshape(SkinnedMeshRenderer r, Dictionary<Transform, Matrix4x4> before, Dictionary<Transform, Part> parts)
    {
        var old = r.sharedMesh;
        var mesh = Object.Instantiate(old); mesh.name = old.name;
        var bones = r.bones;
        var bind = old.bindposes;
        var part = bones.Select(b => parts[b]).ToArray();
        var rest = bones.Select((b, i) => before[b] * bind[i]).ToArray();
        var turn = part.Select(p => p.stretch.inverse).ToArray();
        var back = r.transform.worldToLocalMatrix;
        Vector3[] v = old.vertices, n = old.normals;
        var w = old.boneWeights;
        IEnumerable<(int, float)> Of(BoneWeight b) { yield return (b.boneIndex0, b.weight0); if (b.weight1 > 0) yield return (b.boneIndex1, b.weight1); if (b.weight2 > 0) yield return (b.boneIndex2, b.weight2); if (b.weight3 > 0) yield return (b.boneIndex3, b.weight3); }

        var bare = new Color[v.Length];                 // black marks the skin between top and collar: an undershirt closes the neckline
        var newV = new Vector3[v.Length]; var newN = new Vector3[n.Length];
        for (int i = 0; i < v.Length; i++)
        {
            Vector3 p = Vector3.zero, d = Vector3.zero;
            foreach (var (k, x) in Of(w[i])) { p += x * part[k].Move(rest[k].MultiplyPoint3x4(v[i])); if (n.Length > 0) d += x * turn[k].MultiplyVector(rest[k].MultiplyVector(n[i])); }
            bare[i] = p.y > collar && p.y < collar + .15f && Mathf.Abs(p.x) < .1f ? Color.black : Color.white;
            newV[i] = back.MultiplyPoint3x4(p); if (n.Length > 0) newN[i] = back.MultiplyVector(d).normalized;
        }
        mesh.colors = bare;
        mesh.vertices = newV; if (n.Length > 0) mesh.normals = newN;
        Round(mesh);
        mesh.bindposes = bones.Select(b => b.worldToLocalMatrix * r.transform.localToWorldMatrix).ToArray();

        // Faces made of blend shapes grow with their part.
        mesh.ClearBlendShapes();
        for (int s = 0; s < old.blendShapeCount; s++)
            for (int f = 0; f < old.GetBlendShapeFrameCount(s); f++)
            {
                Vector3[] dv = new Vector3[v.Length], dn = new Vector3[v.Length], dt = new Vector3[v.Length];
                old.GetBlendShapeFrameVertices(s, f, dv, dn, dt);
                for (int i = 0; i < v.Length; i++)
                {
                    if (dv[i] == Vector3.zero) continue;
                    var p = Vector3.zero;
                    foreach (var (k, x) in Of(w[i])) p += x * part[k].stretch.MultiplyVector(rest[k].MultiplyVector(dv[i]));
                    dv[i] = back.MultiplyVector(p);
                }
                mesh.AddBlendShapeFrame(old.GetBlendShapeName(s), old.GetBlendShapeFrameWeight(s, f), dv, dn, dt);
            }
        mesh.RecalculateBounds();
        var root = r.rootBone ? r.rootBone : r.transform;
        var box = new Bounds(root.InverseTransformPoint(r.transform.TransformPoint(newV[0])), Vector3.zero);
        foreach (var p in newV) box.Encapsulate(root.InverseTransformPoint(r.transform.TransformPoint(p)));
        box.Expand(box.size.magnitude * .5f);
        r.localBounds = box;
        return mesh;
    }
}
