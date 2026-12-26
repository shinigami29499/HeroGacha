using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Draws the phoenix of flames at several moments into Logs/bird.png, without playing. Live command "bird".</summary>
public static class Birds
{
    public static void Sheet()
    {
        const int w = 640, h = 520, wide = 4; var skin = new Material(Shader.Find("Game/Fire")); var eye = new GameObject("Eye") { hideFlags = HideFlags.HideAndDontSave }; var part = new GameObject("Part") { hideFlags = HideFlags.HideAndDontSave }; var mesh = new Mesh(); RenderTexture rt = null;
        try
        {
            var cam = eye.AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.16f, .20f, .20f); cam.nearClipPlane = 1; cam.farClipPlane = 60; cam.enabled = false; rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 }; cam.targetTexture = rt;
            part.AddComponent<MeshFilter>().sharedMesh = mesh; part.AddComponent<MeshRenderer>().sharedMaterial = skin; var sheet = new Texture2D(w * wide, h * 2, TextureFormat.RGB24, false); var at = new Vector3(500, 1.15f, 0); var view = Quaternion.Euler(6, 0, 0);
            for (int i = 0; i < 8; i++)
            {
                var f = i == 0 ? Blaze.Flap.Mix(Blaze.Flap.Shut, Blaze.Flap.Beat(0, 20, 16), .35f) : i == 7 ? Blaze.Flap.Dive : Blaze.Flap.Beat(i * 1.05f, 24, 14); Blaze.Bird(at, i == 7 ? view * Quaternion.Euler(0, 0, -60) : view, .78f, 1, f, i == 1 ? 0 : i == 2 ? .5f : 1, 1, 3 + i, i == 6 ? .5f : 0); Blaze.Bake(mesh);
                cam.fieldOfView = 16; eye.transform.SetPositionAndRotation(at + view * Vector3.back * 13, view); cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, w, h), i % wide * w, (1 - i / wide) * h);
            }
            RenderTexture.active = null; File.WriteAllBytes("Logs/bird.png", sheet.EncodeToPNG()); Object.DestroyImmediate(sheet);
        }
        finally { Object.DestroyImmediate(part); Object.DestroyImmediate(eye); Object.DestroyImmediate(skin); Object.DestroyImmediate(mesh); if (rt) Object.DestroyImmediate(rt); }
    }
}
