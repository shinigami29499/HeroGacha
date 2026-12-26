using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Stand-in hero for trying out body size: reads a MikuMikuDance model (.pmx) from outside the project.
/// Only for tests on the owner's computer. Not ours: everything made from it stays in Assets/Generated, never in git and never in a released game.
/// Set Wanted to false, or take the file away, and our own hero is back.
/// </summary>
public static class Guest
{
    static readonly bool Wanted = false;
    const string Source = "F:/Mei_Lin.pmx", Mark = "Guest_";
    const float Metre = .08f;                         // one unit of these models is 8 cm

    class Bone { public string name; public Vector3 at; public int parent; }

    public static bool Owns(Material m) => m.name.StartsWith(Mark);

    public static GameObject Load(string folder)
    {
        if (!Wanted || !File.Exists(Source)) return null;
        using var f = new BinaryReader(File.OpenRead(Source));
        f.ReadBytes(8); var g = f.ReadBytes(f.ReadByte());
        var letters = g[0] == 0 ? Encoding.Unicode : Encoding.UTF8;
        string Text() => letters.GetString(f.ReadBytes(f.ReadInt32()));
        int Index(int size) => size == 1 ? f.ReadSByte() : size == 2 ? f.ReadInt16() : f.ReadInt32();
        int Corner() => g[2] == 1 ? f.ReadByte() : g[2] == 2 ? f.ReadUInt16() : f.ReadInt32();
        // These models look at the viewer along -z; Unity wants them to look along +z.
        Vector3 Turned() { float x = f.ReadSingle(), y = f.ReadSingle(), z = f.ReadSingle(); return new Vector3(-x, y, -z); }
        void Skip(int n) => f.BaseStream.Seek(n, SeekOrigin.Current);
        for (int i = 0; i < 4; i++) Text();

        int count = f.ReadInt32();
        Vector3[] at = new Vector3[count], normal = new Vector3[count]; var uv = new Vector2[count]; var pull = new (int bone, float share)[count][];
        for (int i = 0; i < count; i++)
        {
            at[i] = Turned() * Metre; normal[i] = Turned(); uv[i] = new Vector2(f.ReadSingle(), 1 - f.ReadSingle()); Skip(16 * g[1]);
            int kind = f.ReadByte(), n = kind == 0 ? 1 : kind is 1 or 3 ? 2 : 4;
            var b = Enumerable.Range(0, n).Select(_ => Index(g[5])).ToArray();
            float[] w = { 1, 0, 0, 0 };
            if (n == 2) { w[0] = f.ReadSingle(); w[1] = 1 - w[0]; } else if (n == 4) for (int k = 0; k < 4; k++) w[k] = f.ReadSingle();
            if (kind == 3) Skip(36);
            pull[i] = b.Select((x, k) => (x, w[k])).ToArray(); Skip(4);
        }
        var faces = Enumerable.Range(0, f.ReadInt32()).Select(_ => Corner()).ToArray();
        var pictures = Enumerable.Range(0, f.ReadInt32()).Select(_ => Text()).ToArray();
        var parts = new List<(string name, string picture, int corners)>();
        for (int i = f.ReadInt32(); i > 0; i--)
        {
            string name = Text(); Text(); Skip(65); int p = Index(g[3]); Index(g[3]); Skip(1);
            if (f.ReadByte() == 0) Index(g[3]); else Skip(1);
            Text(); parts.Add((name, p < 0 ? null : pictures[p], f.ReadInt32()));
        }
        var bones = new Bone[f.ReadInt32()];
        for (int i = 0; i < bones.Length; i++)
        {
            var b = bones[i] = new Bone { name = Text() }; Text(); b.at = Turned() * Metre; b.parent = Index(g[5]); Skip(4);
            int has = f.ReadUInt16();
            if ((has & 1) != 0) Index(g[5]); else Skip(12);
            if ((has & 0x300) != 0) { Index(g[5]); Skip(4); }
            if ((has & 0x400) != 0) Skip(12);
            if ((has & 0x800) != 0) Skip(24);
            if ((has & 0x2000) != 0) Skip(4);
            if ((has & 0x20) != 0) { Index(g[5]); Skip(8); for (int n = f.ReadInt32(); n > 0; n--) { Index(g[5]); if (f.ReadByte() != 0) Skip(24); } }
        }

        var go = new GameObject("Hero");
        try
        {
            var made = new Dictionary<string, Transform>();
            Vector3 Where(string name) => bones.First(b => b.name == name).at;
            Transform Make(string name, Vector3 place, Transform parent) { var t = new GameObject(name).transform; t.SetParent(parent, false); t.position = place; return made[name] = t; }
            var human = new List<HumanBone>(); var home = new Dictionary<string, Transform>();       // home: model bone -> our bone
            Transform Human(string part, string model, Transform parent, Vector3? place = null)
            {
                var t = Make(part.Replace(" ", ""), place ?? Where(model), parent); home[model] = t;
                human.Add(new HumanBone { humanName = part, boneName = t.name, limit = new HumanLimit { useDefaultValues = true } });
                return t;
            }
            var legs = (Where("左足") + Where("右足")) / 2;
            var hips = Human("Hips", "下半身", go.transform, Vector3.Lerp(legs, Where("下半身"), .35f));
            var spine = Human("Spine", "上半身", hips); var chest = Human("Chest", "上半身2", spine);
            var head = Human("Head", "頭", Human("Neck", "首", chest));
            foreach (var (side, s) in new[] { ("Left", "左"), ("Right", "右") })
            {
                var arm = Human(side + "UpperArm", s + "腕", Human(side + "Shoulder", s + "肩", chest));
                var low = Human(side + "LowerArm", s + "ひじ", arm); var hand = Human(side + "Hand", s + "手首", low);
                foreach (var (finger, m, links) in new[] { ("Thumb", "親指", "０１２"), ("Index", "人指", "１２３"), ("Middle", "中指", "１２３"), ("Ring", "薬指", "１２３"), ("Little", "小指", "１２３") })
                {
                    var t = hand;
                    for (int k = 0; k < 3; k++) t = Human($"{side} {finger} {new[] { "Proximal", "Intermediate", "Distal" }[k]}", s + m + links[k], t);
                }
                var thigh = Human(side + "UpperLeg", s + "足", hips); var shin = Human(side + "LowerLeg", s + "ひざ", thigh); var foot = Human(side + "Foot", s + "足首", shin);
                var toes = Human(side + "Toes", s + "つま先", foot);
                home[s + "足D"] = thigh; home[s + "ひざD"] = shin; home[s + "足首D"] = foot; home[s + "足先EX"] = toes;
                home[s + "腕捩"] = arm; home[s + "手捩"] = low;
                var lockOfHair = head;
                for (int k = 0; k < 8; k++) home[$"{s}髪_{k}_1"] = lockOfHair = Make($"Hair_{side}_{k}", Where($"{s}髪_{k}_1"), lockOfHair);
            }
            // Skirt: twelve chains of four, with one more link so that the hem has a free end.
            for (int c = 0; c < 12; c++)
            {
                var chain = bones.Where(b => Regex.IsMatch(b.name, $"^q_{c}_")).ToArray(); var t = hips;
                for (int k = 0; k < chain.Length; k++) home[chain[k].name] = t = Make($"Cloth_Skirt_{c}_{k}", chain[k].at, t);
                Make($"Cloth_Skirt_{c}_{chain.Length}", chain[^1].at * 2 - chain[^2].at, t);
            }
            Transform Home(int b) { for (; b >= 0; b = bones[b].parent) if (home.TryGetValue(bones[b].name, out var t)) return t; return hips; }

            var joints = go.GetComponentsInChildren<Transform>().Where(t => t != go.transform).ToArray();
            var number = joints.Select((t, i) => (t, i)).ToDictionary(x => x.t, x => x.i); var goal = bones.Select((_, i) => number[Home(i)]).ToArray();
            var mesh = new Mesh { name = "Guest", indexFormat = count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            mesh.vertices = at; mesh.normals = normal; mesh.uv = uv;
            mesh.boneWeights = pull.Select(p =>
            {
                var best = p.Where(x => x.bone >= 0 && x.share > 0).GroupBy(x => goal[x.bone]).Select(x => (b: x.Key, w: x.Sum(y => y.share))).OrderByDescending(x => x.w).ToArray(); float sum = best.Sum(x => x.w);
                (int b, float w) At(int k) => k < best.Length ? (best[k].b, best[k].w / sum) : (0, 0);
                return new BoneWeight { boneIndex0 = At(0).b, weight0 = At(0).w, boneIndex1 = At(1).b, weight1 = At(1).w, boneIndex2 = At(2).b, weight2 = At(2).w, boneIndex3 = At(3).b, weight3 = At(3).w };
            }).ToArray();
            mesh.bindposes = joints.Select(t => t.worldToLocalMatrix).ToArray();
            var shown = parts.Select((p, i) => (p, i, from: parts.Take(i).Sum(x => x.corners))).ToArray();
            mesh.subMeshCount = shown.Length;
            foreach (var x in shown) mesh.SetTriangles(faces.Skip(x.from).Take(x.p.corners).ToArray(), x.i);
            mesh.RecalculateBounds(); Chibi.Round(mesh);

            // Unity wants to know her standing upright with the arms out to the sides.
            void Point(string from, string to, Vector3 way) { var t = made[from]; t.rotation = Quaternion.FromToRotation(made[to].position - t.position, way) * t.rotation; }
            foreach (var (side, way) in new[] { ("Left", Vector3.left), ("Right", Vector3.right) })
            {
                Point(side + "UpperArm", side + "LowerArm", way); Point(side + "LowerArm", side + "Hand", way); Point(side + "Hand", side + "MiddleProximal", way);
                foreach (string finger in new[] { "Index", "Middle", "Ring", "Little" }) { Point(side + finger + "Proximal", side + finger + "Intermediate", way); Point(side + finger + "Intermediate", side + finger + "Distal", way); }
                Point(side + "UpperLeg", side + "LowerLeg", Vector3.down); Point(side + "LowerLeg", side + "Foot", Vector3.down); made[side + "Foot"].rotation = Quaternion.identity;
            }
            hips.position += Vector3.up * (Where("左足首").y - made["LeftFoot"].position.y);

            string box = folder + "/Guest.asset";
            AssetDatabase.DeleteAsset(box); AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<MoveSet>(), box);
            AssetDatabase.AddObjectToAsset(mesh, box);
            var skin = new GameObject("Body").AddComponent<SkinnedMeshRenderer>(); skin.transform.SetParent(go.transform, false);
            skin.sharedMesh = mesh; skin.bones = joints; skin.rootBone = hips;
            skin.localBounds = new Bounds(Vector3.zero, Vector3.one * 3);
            skin.sharedMaterials = parts.Select(p =>
            {
                var m = new Material(Shader.Find("Game/Toon")) { name = Mark + p.name }; m.SetTexture("_BaseMap", Picture(p.picture, folder));
                AssetDatabase.AddObjectToAsset(m, box); return m;
            }).ToArray();
            var avatar = AvatarBuilder.BuildHumanAvatar(go, new HumanDescription
            {
                human = human.ToArray(),
                skeleton = go.GetComponentsInChildren<Transform>().Select(t => new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale }).ToArray(),
                upperArmTwist = .5f, lowerArmTwist = .5f, upperLegTwist = .5f, lowerLegTwist = .5f, armStretch = .05f, legStretch = .05f,
            });
            if (!avatar.isValid || !avatar.isHuman) { Debug.LogError("The skeleton of the guest is not valid."); return null; }
            avatar.name = "GuestAvatar"; AssetDatabase.AddObjectToAsset(avatar, box);
            go.AddComponent<Animator>().avatar = avatar;
            Debug.Log($"Guest: {Source}, {at.Max(p => p.y):0.00} m tall, {at.Max(p => p.y) / (at.Max(p => p.y) - Where("頭").y):0.0} heads, {faces.Length / 3} triangles");
            return PrefabUtility.SaveAsPrefabAsset(go, folder + "/Guest.prefab");
        }
        finally { Object.DestroyImmediate(go); }
    }

    static Texture Picture(string name, string folder)
    {
        if (name == null) return null;
        // One picture is noted without its folder, so it is looked up by name.
        string file = Path.GetFileName(name.Replace('\\', '/')), from = Directory.GetFiles(Path.GetDirectoryName(Source) + "/Tex_All", file).FirstOrDefault();
        if (from == null) { Debug.LogWarning("No picture " + name); return null; }
        string to = folder + "/Guest-" + file;
        if (!File.Exists(to)) File.Copy(from, to);
        AssetDatabase.ImportAsset(to);
        var im = (TextureImporter)AssetImporter.GetAtPath(to);
        if (im.maxTextureSize != 1024 || !im.alphaIsTransparency) { im.maxTextureSize = 1024; im.alphaIsTransparency = true; im.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Texture>(to);
    }

    /// <summary>Her own colours, in the drawing style of our game.</summary>
    public static void Colour(Material m, string name, Texture picture, bool foe)
    {
        bool hair = name.Contains("Hair"), face = Regex.IsMatch(name, "Face|Eye|expression");
        m.SetTexture("_BaseMap", picture); m.SetFloat("_Fighter", 1); m.renderQueue = 2010;
        m.SetColor("_Tint", foe ? Color.white : new Color(1.2f, 1.17f, 1.17f)); m.SetFloat("_Grade", 0); m.SetFloat("_Dye", 0);
        m.SetColor("_Shade", face ? new Color(.8f, .64f, .7f) : foe ? new Color(.2f, .2f, .3f) : new Color(.72f, .6f, .74f));
        m.SetColor("_Rim", foe ? new Color(.12f, .8f, .72f, .6f) : new Color(1, .93f, .85f, .35f));
        m.SetFloat("_Void", foe ? 1 : 0); m.SetColor("_Crack", new Color(.08f, 1.5f, 1.25f)); m.SetFloat("_Dense", hair ? .1f : 1); m.SetFloat("_Eye", foe && name.Contains("Eye") ? 1 : 0);
        m.SetFloat("_Cutoff", .4f); m.SetFloat("_Line", face ? 0 : hair ? 1 : .7f); m.SetFloat("_Face", face ? 1 : 0);
    }
}
