using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>A body with a VRoid skeleton, made by Tools/vrm2fbx.py or our Blender scripts: this gives it a human skeleton and its colours.</summary>
public static class Vrm
{
    /// <summary>The folder of another body of ours while it is made (Setup.Healer, Setup.Common); null: the first hero.</summary>
    public static string Of;
    /// <summary>Without it: the hero the owner drew, built by Tools/make_red.py.</summary>
    static string Home => Of ?? "Assets/Design";
    static string File_ => Home + "/Hero.fbx";

    public static GameObject Load(string folder)
    {
        if (!File.Exists(File_)) return null;
        foreach (var p in Directory.GetFiles(Home, "*.png").Select(p => p.Replace('\\', '/')))
        {
            var t = (TextureImporter)AssetImporter.GetAtPath(p);
            if (t.maxTextureSize == 2048 && t.alphaIsTransparency) continue;
            t.maxTextureSize = 2048; t.alphaIsTransparency = true; t.SaveAndReimport();          // 2048: the face pictures are that wide (30 December 2026)
        }
        var im = (ModelImporter)AssetImporter.GetAtPath(File_);
        if (!im.isReadable || !im.bakeAxisConversion || !im.importBlendShapes)
        {
            im.isReadable = true; im.bakeAxisConversion = true; im.importBlendShapes = true; im.importBlendShapeNormals = ModelImporterNormals.None; im.importAnimation = false;
            im.animationType = ModelImporterAnimationType.Generic; im.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
            im.SaveAndReimport();
        }
        var go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(File_), Vector3.zero, Quaternion.identity);
        go.name = "Hero";                             // the avatar finds the top of the skeleton by its name
        try
        {
            // Newer files come in with her back to us, older ones do not.
            float Toes() { var all = go.GetComponentsInChildren<Transform>(true); return all.First(t => t.name == "J_Bip_L_ToeBase").position.z - all.First(t => t.name == "J_Bip_L_Foot").position.z; }
            if (Toes() < 0) foreach (Transform t in go.transform) { t.localPosition = Quaternion.Euler(0, 180, 0) * t.localPosition; t.localRotation = Quaternion.Euler(0, 180, 0) * t.localRotation; }
            ClothRig.Make(go, folder + "/HeroCloth.asset");
            var all = go.GetComponentsInChildren<Transform>(true);
            var human = new HumanDescription
            {
                human = File.ReadAllLines(Home + "/bones.txt").Where(l => l.Contains('=')).Select(l => l.Split('='))
                    .Select(l => new HumanBone { humanName = HumanTrait.BoneName.First(n => n.Replace(" ", "") == l[0]), boneName = l[1], limit = new HumanLimit { useDefaultValues = true } }).ToArray(),
                skeleton = all.Select(t => new SkeletonBone { name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale }).ToArray(),
                upperArmTwist = .5f, lowerArmTwist = .5f, upperLegTwist = .5f, lowerLegTwist = .5f, armStretch = .05f, legStretch = .05f,
            };
            var avatar = AvatarBuilder.BuildHumanAvatar(go, human);
            if (!avatar.isValid || !avatar.isHuman) { Debug.LogError($"The skeleton of {Home} is not valid."); return null; }
            avatar.name = "HeroAvatar";
            AssetDatabase.DeleteAsset(folder + "/HeroAvatar.asset");
            AssetDatabase.CreateAsset(avatar, folder + "/HeroAvatar.asset");
            var body = go.GetComponent<Animator>(); if (!body) body = go.AddComponent<Animator>();
            body.avatar = avatar;
            int build = File.ReadAllLines(Home + "/bones.txt").Where(l => l.StartsWith("build ")).Select(l => int.Parse(l.Substring(6))).DefaultIfEmpty(1).First(); if (build > 1) go.AddComponent<Joints>().number = build;          // Builds.cs
            Debug.Log("Hero: " + File_);
            return PrefabUtility.SaveAsPrefabAsset(go, folder + "/Hero.prefab");
        }
        finally { Object.DestroyImmediate(go); }
    }

    public static bool Owns(Material m) => m.name.StartsWith("N00_");

    public static Texture Picture(Material m)
    {
        string line = File.ReadAllLines(Home + "/materials.txt").FirstOrDefault(l => l.StartsWith(m.name + "="));
        return line == null ? null : AssetDatabase.LoadAssetAtPath<Texture>(Home + "/" + line.Split('=')[1]);
    }

    /// <summary>The main colour of a picture (a bright one, but not its highlights). bright: only its light part, which is skin.</summary>
    static Color Usual(string material, bool bright)
    {
        string line = File.ReadAllLines(Home + "/materials.txt").FirstOrDefault(l => l.StartsWith(material + "="));
        if (line == null) return Color.clear;
        var t = new Texture2D(2, 2);
        try
        {
            t.LoadImage(File.ReadAllBytes(Home + "/" + line.Split('=')[1]));
            var p = t.GetPixels32(); int step = Mathf.Max(1, p.Length / 20000);
            var all = Enumerable.Range(0, p.Length / step).Select(i => (Color)p[i * step]).Where(c => c.a > .9f && (!bright || c.grayscale > .7f)).OrderBy(c => c.grayscale).ToArray();
            return all.Length == 0 ? Color.clear : all[all.Length * 4 / 5];
        }
        finally { Object.DestroyImmediate(t); }
    }

    /// <summary>Heroes built by us: their pictures are palettes of plain colours.</summary>
    const string Hers = "_Red_|_Healer_|_Celeste_|_Lielle_|_Eva_|_Mor_|_Assassin_|_Solenne_|_Reinhart_|_Amarante_|_Celestia_|_Anselm_";

    /// <summary>Very flat look: hair and skin are one colour each, light and folds do not show in them.</summary>
    static void Flat(Material m, string name)
    {
        var c = Color.clear;
        m.SetFloat("_Painted", Regex.IsMatch(name, Hers) ? 1 : 0);
        if (Regex.IsMatch(name, Hers)) { }              // her picture is already made of plain colours
        else if (name.Contains("HAIR")) { c = Usual("N00_000_Hair_00_HAIR", false); if (c.a > 0) c.a = 1; }
        else if (name.Contains("Body_00_SKIN")) { c = Usual("N00_000_00_Face_00_SKIN", true); if (c.a > 0) c.a = .5f; }
        m.SetColor("_One", c);
    }

    /// <summary>Her own colours, only drawn in the style of the game.</summary>
    static void Lent(Material m, string name, Texture picture, bool foe)
    {
        bool Is(string words) => Regex.IsMatch(name, words);
        bool hair = Is("HAIR"), face = Is("_Face|_Eye"), skin = Is("SKIN"), iris = Is("EyeIris"), light = Is("EyeHighlight"), ink = Is("FaceBrow|FaceEyelash|FaceEyeline"), pale = Is("_Healer_|_Celeste_|_Lielle_|_Assassin_|_Solenne_|_Celestia_|_Anselm_");
        m.SetTexture("_BaseMap", picture); m.SetFloat("_Fighter", 1); m.renderQueue = 2010;
        m.SetColor("_Tint", Is("SKIN") ? new Color(.95f, .86f, .82f) : Is("CLOTH") ? Is("_Red_") ? new Color(1.32f, 1.28f, 1.3f) : new Color(1.25f, 1.22f, 1.35f) : Color.white); m.SetFloat("_Grade", 0); m.SetFloat("_Dye", 0);
        m.SetColor("_Shade", foe ? new Color(.2f, .2f, .3f) : face ? new Color(.8f, .64f, .7f) : skin && Is("_Red_|_Solenne_|_Celestia_") ? new Color(.90f, .77f, .71f) : skin ? new Color(.74f, .58f, .66f) : hair ? new Color(.6f, .42f, .55f) : new Color(.55f, .52f, .7f));
        if (pale && !skin) { if (!hair) m.SetColor("_Tint", Is("_Assassin_") ? new Color(.99f, 1, 1.05f) : Is("_Solenne_") ? new Color(1.05f, 1.05f, 1.09f) : new Color(.94f, 1, 1.14f)); m.SetColor("_Shade", hair ? Is("_Lielle_|_Assassin_") ? new Color(.77f, .82f, .91f) : new Color(.74f, .60f, .60f) : Is("_Solenne_") ? new Color(.76f, .73f, .86f) : new Color(.62f, .64f, .84f)); }          // Lin's dark cloth is lifted, white must not be; a little blue, or the warm light turns it into skin; Lielle's silver hair keeps cool shades, or it turns pink
        m.SetColor("_Rim", foe ? new Color(.12f, .8f, .72f, .6f) : new Color(1, .9f, .85f, .4f));
        m.SetFloat("_Void", foe ? 1 : 0); m.SetColor("_Crack", new Color(.08f, 1.5f, 1.25f)); m.SetFloat("_Dense", hair ? .1f : 1); m.SetFloat("_Eye", foe && iris ? 1 : 0);
        m.SetFloat("_Shine", hair && !foe ? 1 : 0); m.SetFloat("_Cover", 0);
        m.SetFloat("_Front", iris ? .005f : light ? .008f : Is("FaceBrow") ? .035f : ink ? .006f : 0);        // brows show through the fringe, as in drawn figures
        m.SetFloat("_Cutoff", ink || iris ? .35f : .5f); m.SetFloat("_Line", Is("_Face_00_SKIN") ? .8f : face ? 0 : hair ? 1.15f : 1); m.SetFloat("_Face", face ? 1 : 0);
        // Solenne's thin sleeves and the pale hair inside her orange hair: both lie in the shade of something nearly always. With the shade of the dress the sleeves turned grey like metal, with that of the orange hair the peach turned brown. Thin things, so their line is thin as well.
        if (Is("_Solenne_VEIL_")) { m.SetColor("_Shade", new Color(.95f, .92f, 1)); m.SetFloat("_Line", .5f); }
        if (Is("_Solenne_INNER_")) { m.SetColor("_Shade", new Color(.97f, .84f, .84f)); m.SetColor("_Tint", new Color(1.10f, 1, 1.14f)); m.SetFloat("_Line", .35f); m.SetFloat("_Shine", 0); }
        // Suyin: her white dress and her sheer sleeves. With the shade of Lielle's cloth every white turned blue and violet in the evening light, and the sleeves were lilac. Green stands a little above blue, so the deep shade of Toon.shader is the warm one.
        if (Is("_Assassin_WHITE_")) { m.SetColor("_Shade", new Color(.80f, .795f, .76f)); m.SetColor("_Tint", new Color(1, .995f, 1.01f)); }
        if (Is("_Assassin_VEIL_")) { m.SetColor("_Shade", new Color(.90f, .87f, .835f)); m.SetColor("_Tint", new Color(1.01f, 1, 1)); m.SetFloat("_Line", .4f); }
        // Celestia: white and gold lie on one picture. The shade is warm and light, or the white turns violet and the gold green; her blonde hair keeps a honey shade. Her puffed sleeves and the streamers are thin white cloth, so they stay lighter still and their line is thin.
        if (Is("_Celestia_") && !skin && !face) { if (hair) { m.SetColor("_Shade", new Color(.90f, .76f, .66f)); m.SetFloat("_Shine", .5f); m.SetFloat("_Line", .8f); } else { m.SetColor("_Tint", new Color(1.02f, 1.01f, 1.03f)); m.SetColor("_Shade", new Color(.83f, .78f, .82f)); } }
        if (Is("_Celestia_GOLD_")) { m.SetColor("_Shade", new Color(.86f, .74f, .62f)); m.SetFloat("_Line", .4f); }
        if (Is("_Celestia_VEIL_")) { m.SetColor("_Shade", new Color(.95f, .92f, .95f)); m.SetFloat("_Line", .5f); }
        // Anselm: white steel, cream cloth and gold lie on one picture, like Celestia's. The shade is warm and light, or the white turns violet and the gold green; his fair hair keeps a honey shade.
        if (Is("_Anselm_") && !skin && !face) { if (hair) { m.SetColor("_Shade", new Color(.90f, .76f, .66f)); m.SetFloat("_Shine", .5f); m.SetFloat("_Line", .8f); } else { m.SetColor("_Tint", new Color(1.0f, .99f, 1.02f)); m.SetColor("_Shade", new Color(.80f, .76f, .80f)); } }
        // Amarante: her dark hair takes only a fifth of the edge lights from behind, or the whole crown turns blonde when her head is turned to the camera; its shade stays close to its brown. Her white, red and gold are painted bright already, so the cloth is not lifted.
        if (Is("_Amarante_")) { if (hair) { if (m.HasProperty("_Backlight")) m.SetFloat("_Backlight", .2f); m.SetFloat("_Shine", .3f); m.SetColor("_Shade", new Color(.80f, .70f, .72f)); } else if (Is("CLOTH")) { m.SetColor("_Tint", new Color(.95f, .97f, 1.06f)); m.SetColor("_Shade", new Color(.64f, .59f, .76f)); } }
        // The Unquiet wear painted colours, not the dark look with cracks. Their one light is the brightest spot: _Lamp makes it glow (Toon.shader, VFX lead), the rim stays below it.
        if (Is("_Unquiet_")) { m.SetFloat("_Void", 0); m.SetFloat("_Eye", 0); m.SetFloat("_Painted", 1); m.SetColor("_Tint", Color.white); m.SetColor("_Shade", new Color(.55f, .52f, .7f)); m.SetColor("_Rim", new Color(.12f, .8f, .72f, .25f)); m.SetFloat("_Face", 0); m.SetFloat("_Line", 1); if (m.HasProperty("_Lamp")) m.SetFloat("_Lamp", 1); if (Of != null && Of.EndsWith("/eater") && m.HasProperty("_Lamps")) m.SetFloat("_Lamps", 1); }
        if (Is("_Unquiet_") && Of != null && Of.EndsWith("/kilnbrute")) { m.SetColor("_Shade", new Color(.56f, .50f, .66f)); m.SetColor("_Rim", new Color(1, .50f, .16f, .28f)); if (m.HasProperty("_Lamps")) m.SetFloat("_Lamps", 7); }          // the Kiln Brute, a demon: black clay, the seams of field 9 burn warm
        // The soldiers of the golden kingdom, people as well: warm shades and a warm pale edge; a little darker than painted, or the whole helmet glows.
        if (Is("_Unquiet_") && Of != null && Regex.IsMatch(Of, "/gold[a-z]+$")) { m.SetColor("_Tint", new Color(.93f, .88f, .86f)); m.SetColor("_Shade", new Color(.72f, .52f, .46f)); m.SetColor("_Rim", new Color(1, .92f, .74f, .20f)); if (m.HasProperty("_Lamp")) m.SetFloat("_Lamp", Of.EndsWith("goldspear") || Of.EndsWith("goldmage") || Of.EndsWith("goldcaster") ? 1 : 0); if (m.HasProperty("_Lamps")) m.SetFloat("_Lamps", 1); }          // the Lamp Spear carries a small lamp in the ring below the blade: field 9 of the palette burns warm, like one light of the Lantern Eater
        // The soldiers of the silver kingdom are people in armour: no light in the slit of the helmet, silver with cool shades, and a pale edge instead of the green one.
        if (Is("_Unquiet_") && Of != null && Regex.IsMatch(Of, "/(soldier|spearman|captain|highcaptain|crossbow|alchemist|silverbow)$")) { m.SetColor("_Tint", new Color(.89f, .92f, .97f)); m.SetColor("_Shade", new Color(.50f, .57f, .80f)); m.SetColor("_Rim", new Color(.86f, .94f, 1, .30f)); if (m.HasProperty("_Lamp")) m.SetFloat("_Lamp", 0); }
    }

    /// <summary>The colours of a material of such a body. foe: an enemy.</summary>
    public static void Colour(Material m, string name, Texture picture, bool foe) { Flat(m, name); Lent(m, name, picture, foe); }
}
