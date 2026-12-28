using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Draws every key pose large and still, seen like in the fight, into Logs/bones.png: to judge shoulders, elbows, hips and knees. Live command "bones"; "bones full" shows the complete body, "bones left" the other side, "bones front" from the height of her eyes.</summary>
public static class Bones
{
    const int Cell = 420, Wide = 6;

    public static void Sheet(string how)
    {
        bool full = how.Contains("full"), left = how.Contains("left"), front = how.Contains("front");
        var from = Object.FindObjectsByType<Hero>(FindObjectsInactive.Include, FindObjectsSortMode.None).First();
        var all = new List<Pose> { new() { lead = new(.2f, -1, .1f), rear = new(-.1f, -1, .1f), turn = 70, twist = 70, hip = new(0, 1), leadFoot = new(.1f, 0, 0), rearFoot = new(-.1f, 0, 0) }, Poses.Guard, Poses.Dome, Poses.Cover, Poses.Reel, Poses.Fold, Poses.Flung, Poses.Cheer };
        foreach (int i in Enumerable.Range(1, 9)) if (Poses.Find("hit" + i) is { } b) { all.Add(b.coil); all.Add(b.hit); }
        // The skin of a body is worked out once a picture, so every pose gets a body of its own.
        var made = new List<GameObject>(); var eye = new GameObject("Eye") { hideFlags = HideFlags.HideAndDontSave }; made.Add(eye); RenderTexture rt = null;
        try
        {
            var cam = eye.AddComponent<Camera>(); cam.fieldOfView = 6; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.30f, .42f, .36f); cam.nearClipPlane = 1; cam.farClipPlane = 60; cam.enabled = false;
            rt = new RenderTexture(Cell, Cell, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 }; cam.targetTexture = rt; var look = Quaternion.Euler(front ? 5 : FollowCam.Slope, 0, 0);
            int rows = (all.Count + Wide - 1) / Wide; var sheet = new Texture2D(Cell * Wide, Cell * rows, TextureFormat.RGB24, false);
            for (int i = 0; i < all.Count; i++)
            {
                var at = new Vector3(300 + i * 12, 0, 0); var go = Object.Instantiate(from.gameObject, at, Quaternion.LookRotation(left ? Vector3.left : Vector3.right)); go.SetActive(true); go.hideFlags = HideFlags.HideAndDontSave; made.Add(go); Slimmer.Whole(go);
                var body = go.GetComponent<Animator>(); body.enabled = false;
                foreach (var t in go.GetComponentsInChildren<Transform>(true)) if (t.name is "Full" or "Body") t.gameObject.SetActive(t.name == "Full" == full);
                var block = new MaterialPropertyBlock(); block.SetVector("_Stand", new Vector4(at.x, 0, 0, 0)); block.SetFloat("_Gone", 0); foreach (var s in go.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { s.SetPropertyBlock(block); s.updateWhenOffscreen = true; }
                var poser = new Poser(body) { East = !left }; var joints = go.AddComponent<Joints>(); joints.Wake(); joints.Build(!full); poser.Size(!full);
                var head = body.GetBoneTransform(HumanBodyBones.Head); var rest = Quaternion.Inverse(Quaternion.Inverse(head.rotation) * go.transform.rotation);
                poser.Apply(all[i], 1, 0); joints.Fit();
                if (!full) foreach (var s in go.GetComponentsInChildren<SkinnedMeshRenderer>(true)) for (int k = 0; k < s.sharedMesh.blendShapeCount; k++) if (s.sharedMesh.GetBlendShapeName(k).EndsWith("Round")) s.SetBlendShapeWeight(k, 100);
                if (!full) { var nod = Fighter.Gaze(new Vector3(2, 52, 0)); head.rotation = Quaternion.LookRotation(Quaternion.AngleAxis(nod.y * (left ? -1 : 1), Vector3.up) * go.transform.forward) * Quaternion.Euler(nod.x, 0, 0) * Quaternion.Inverse(rest); }
                eye.transform.SetPositionAndRotation(at + Vector3.up * (full ? .72f : .6f) + look * Vector3.back * 17.5f, look);
                cam.Render(); RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, Cell, Cell), i % Wide * Cell, (rows - 1 - i / Wide) * Cell);
            }
            RenderTexture.active = null; File.WriteAllBytes("Logs/bones.png", sheet.EncodeToPNG()); Object.DestroyImmediate(sheet);
        }
        finally { foreach (var g in made) Object.DestroyImmediate(g); if (rt) Object.DestroyImmediate(rt); }
    }
}
