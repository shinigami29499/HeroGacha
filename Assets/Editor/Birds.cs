using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Draws the phoenix at several moments into Logs/bird.png, without playing. Live command "bird".</summary>
public static class Birds
{
    public static void Sheet()
    {
        const int w = 640, h = 520, wide = 4; var skin = new Material(Shader.Find("Game/Phoenix")); var eye = new GameObject("Eye") { hideFlags = HideFlags.HideAndDontSave }; var parts = new GameObject[3]; RenderTexture rt = null;
        try
        {
            var cam = eye.AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.20f, .27f, .26f); cam.nearClipPlane = 1; cam.farClipPlane = 60; cam.enabled = false; cam.allowHDR = true; rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 }; cam.targetTexture = rt;
            for (int i = 0; i < 3; i++) { parts[i] = new GameObject("Part") { hideFlags = HideFlags.HideAndDontSave }; parts[i].AddComponent<MeshFilter>().sharedMesh = i == 0 ? Phoenix.Trunk : Phoenix.Wing; parts[i].AddComponent<MeshRenderer>().sharedMaterial = skin; }
            var shots = new (float a, bool burst)[] { (.14f, false), (.30f, false), (.45f, false), (.60f, false), (.90f, false), (.12f, true), (.40f, true), (.72f, true) }; var sheet = new Texture2D(w * wide, h * 2, TextureFormat.RGB24, false); var block = new MaterialPropertyBlock(); var at = new Vector3(500, 1.15f, 0);
            for (int i = 0; i < shots.Length; i++)
            {
                var (a, burst) = shots[i]; var view = burst ? Quaternion.Euler(FollowCam.Slope, 0, 0) : Quaternion.Euler(6, 0, 0); Phoenix.Place(a, burst, at, 1, 1, view, 3, block, out var trunk, out var right, out var left); var all = new[] { trunk, right, left };
                for (int k = 0; k < 3; k++) { var m = all[k]; float big = right.lossyScale.x; parts[k].transform.SetPositionAndRotation(m.GetColumn(3), right.rotation); parts[k].transform.localScale = new Vector3(k == 2 ? -big : big, big, big); parts[k].GetComponent<MeshRenderer>().SetPropertyBlock(block); }
                cam.fieldOfView = 16; eye.transform.SetPositionAndRotation(at + view * Vector3.back * 13, view); cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, w, h), i % wide * w, (1 - i / wide) * h);
            }
            RenderTexture.active = null; File.WriteAllBytes("Logs/bird.png", sheet.EncodeToPNG()); Object.DestroyImmediate(sheet);
        }
        finally { foreach (var p in parts) if (p) Object.DestroyImmediate(p); Object.DestroyImmediate(eye); Object.DestroyImmediate(skin); if (rt) Object.DestroyImmediate(rt); }
    }
}
