using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Takes the old portraits, which only stand in where a drawn one is missing (Tools/cards.py): Assets/UI/faces.png, four by two fields on a clear ground. Live command "faces". As long as all share one body, pose, look and expression tell them apart.</summary>
public static class Faces
{
    const int W = 512, H = 640; public const string Path = "Assets/UI/faces.png";

    public static void Sheet()
    {
        var from = Object.FindObjectsByType<Hero>(FindObjectsInactive.Include, FindObjectsSortMode.None).First();
        Pose Hit(string n) => Poses.Find(n) is { } b ? b.hit : Poses.Guard; Pose Coil(string n) => Poses.Find(n) is { } b ? b.coil : Poses.Guard;
        // pose, where she looks (up/down, to the side), turn of the camera, closeness, face
        var all = new (Pose pose, Vector2 look, float side, float near, (string, float)[] face)[]
        {
            (Poses.Guard, new(4, 0), 28, 1, new[] { ("BRW_Angry", 80f), ("EYE_Angry", 50f), ("MTH_Joy", 90f) }),
            (Poses.Dome, new(2, 0), -14, 1.06f, new[] { ("BRW_Angry", 100f), ("EYE_Angry", 60f), ("MTH_Angry", 40f) }),
            (Coil("hit2"), new(8, 0), 52, .96f, new[] { ("BRW_Angry", 100f), ("EYE_Angry", 90f), ("MTH_I", 45f) }),
            (Hit("cast"), new(-2, 0), 12, 1.10f, new[] { ("BRW_Angry", 60f), ("EYE_Surprised", 20f), ("MTH_A", 55f) }),
            (Hit("hit1"), new(3, 0), -38, 1.02f, new[] { ("BRW_Angry", 50f), ("MTH_Joy", 40f) }),
            (Poses.Cheer, new(2, 0), 18, .98f, new[] { ("BRW_Joy", 100f), ("EYE_Joy", 100f), ("EYE_Iris_Hide", 100f), ("EYE_Highlight_Hide", 100f), ("MTH_Joy", 100f) }),
            (Poses.Cheer, new(-2, 0), -26, 1.06f, new[] { ("BRW_Joy", 60f), ("MTH_A", 60f), ("MTH_Joy", 80f) }),
        };
        var made = new List<GameObject>(); var eye = new GameObject("Eye") { hideFlags = HideFlags.HideAndDontSave }; made.Add(eye); RenderTexture rt = null;
        try
        {
            var cam = eye.AddComponent<Camera>(); cam.fieldOfView = 12; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Color.clear; cam.nearClipPlane = 1; cam.farClipPlane = 12; cam.enabled = false; cam.allowHDR = false;
            rt = new RenderTexture(W * 2, H * 2, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 }; cam.targetTexture = rt; var sheet = new Texture2D(W * 4, H * 2, TextureFormat.RGBA32, false); sheet.SetPixels32(new Color32[W * H * 8]); var one = new Texture2D(W * 2, H * 2, TextureFormat.RGBA32, false);
            for (int i = 0; i < all.Length; i++)
            {
                var (pose, look, side, near, face) = all[i]; var at = new Vector3(300 + i * 30, 0, 0); var go = Object.Instantiate(from.gameObject, at, Quaternion.LookRotation(Vector3.right)); go.SetActive(true); go.hideFlags = HideFlags.HideAndDontSave; made.Add(go); Slimmer.Whole(go);
                var body = go.GetComponent<Animator>(); body.enabled = false; foreach (var t in go.GetComponentsInChildren<Transform>(true)) if (t.name is "Full" or "Body") t.gameObject.SetActive(t.name == "Body");
                var block = new MaterialPropertyBlock(); block.SetVector("_Stand", new Vector4(at.x, 0, 0, 0)); block.SetFloat("_Gone", 0); foreach (var s in go.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { s.SetPropertyBlock(block); s.updateWhenOffscreen = true; }
                var poser = new Poser(body) { East = true }; var joints = go.AddComponent<Joints>(); joints.Wake(); joints.Build(true); poser.Size(true); var head = body.GetBoneTransform(HumanBodyBones.Head); var rest = Quaternion.Inverse(Quaternion.Inverse(head.rotation) * go.transform.rotation);
                poser.Apply(pose, 1, 0); joints.Fit(); var chest = body.GetBoneTransform(HumanBodyBones.UpperChest) ?? body.GetBoneTransform(HumanBodyBones.Chest);
                var way = Quaternion.AngleAxis(side, Vector3.up) * Vector3.ProjectOnPlane(Vector3.right + Vector3.back * .8f, Vector3.up).normalized;       // from her to us
                head.rotation = Quaternion.LookRotation(Quaternion.AngleAxis(-side * .45f, Vector3.up) * way) * Quaternion.Euler(look.x, 0, 0) * Quaternion.Inverse(rest);
                foreach (var s in go.GetComponentsInChildren<SkinnedMeshRenderer>(true)) for (int k = 0; k < s.sharedMesh.blendShapeCount; k++) { string n = s.sharedMesh.GetBlendShapeName(k); if (n.EndsWith("Round")) s.SetBlendShapeWeight(k, 100); foreach (var (name, v) in face) if (n.EndsWith(name)) s.SetBlendShapeWeight(k, v); }
                var mid = head.position + Vector3.up * .035f; eye.transform.position = mid + way * 2.55f * near + Vector3.up * .20f; eye.transform.LookAt(mid);
                cam.Render(); RenderTexture.active = rt; one.ReadPixels(new Rect(0, 0, W * 2, H * 2), 0, 0); var px = one.GetPixels32(); var small = new Color32[W * H];
                for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { Vector4 c = default; float a = 0; for (int q = 0; q < 4; q++) { var p = px[(y * 2 + q / 2) * W * 2 + x * 2 + q % 2]; c += new Vector4(p.r, p.g, p.b, 0) * p.a; a += p.a; } small[y * W + x] = a > 0 ? new Color32((byte)(c.x / a), (byte)(c.y / a), (byte)(c.z / a), (byte)(a / 4)) : new Color32(0, 0, 0, 0); }
                sheet.SetPixels32(i % 4 * W, (1 - i / 4) * H, W, H, small);
            }
            RenderTexture.active = null; File.WriteAllBytes(Path, sheet.EncodeToPNG()); Object.DestroyImmediate(sheet); Object.DestroyImmediate(one);
        }
        finally { foreach (var g in made) Object.DestroyImmediate(g); if (rt) Object.DestroyImmediate(rt); }
        AssetDatabase.ImportAsset(Path);
    }

    /// <summary>Loads a picture of the screen with the right import settings.</summary>
    public static Texture Load(string path)
    {
        if (!File.Exists(path)) return null; AssetDatabase.ImportAsset(path); var t = (TextureImporter)AssetImporter.GetAtPath(path);
        if (!t.alphaIsTransparency || !t.mipmapEnabled || t.wrapMode != TextureWrapMode.Clamp || t.textureCompression != TextureImporterCompression.CompressedHQ) { t.textureType = TextureImporterType.Default; t.alphaIsTransparency = true; t.mipmapEnabled = true; t.wrapMode = TextureWrapMode.Clamp; t.npotScale = TextureImporterNPOTScale.None; t.filterMode = FilterMode.Trilinear; t.maxTextureSize = 2048; t.anisoLevel = 4; t.mipMapBias = -.6f; t.textureCompression = TextureImporterCompression.CompressedHQ; t.SaveAndReimport(); }
        return AssetDatabase.LoadAssetAtPath<Texture>(path);
    }
}
