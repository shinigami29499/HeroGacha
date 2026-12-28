using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>Close pictures of the hero's face and body from several sides, and a list of the head's parts. Needs a built fight. Result in Logs/face.</summary>
public static class FaceView
{
    [MenuItem("Game/Face pictures")]
    public static void Shoot()
    {
        Directory.CreateDirectory("Logs/face");
        UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/Scenes/Fight.unity");
        var hero = Object.FindFirstObjectByType<Hero>().gameObject; Slimmer.Whole(hero);
        var body = hero.GetComponent<Animator>();
        var head = body.GetBoneTransform(HumanBodyBones.Head);
        var text = new StringBuilder("head bone " + head.position.ToString("F3") + "\n");
        foreach (var r in hero.GetComponentsInChildren<Renderer>(true))
        {
            var s = r as SkinnedMeshRenderer;
            var m = s ? s.sharedMesh : r.GetComponent<MeshFilter>().sharedMesh;
            var at = m.vertices.Select(v => hero.transform.InverseTransformPoint(r.transform.TransformPoint(v))).ToArray();
            Vector3 low = at.Aggregate(Vector3.Min), high = at.Aggregate(Vector3.Max);
            text.AppendLine($"{r.name} under {r.transform.parent.name} skinned {(s ? s.bones.Length : -1)} shapes {m.blendShapeCount} points {m.vertexCount} from {low:F3} to {high:F3} materials {string.Join(",", r.sharedMaterials.Select(x => x ? x.name : "-"))}");
        }
        File.WriteAllText("Logs/face/parts.txt", text.ToString());
        var cam = Camera.main; cam.fieldOfView = 12;
        cam.GetComponent<UniversalAdditionalCameraData>().renderPostProcessing = false;
        var tex = new RenderTexture(560, 560, 24) { antiAliasing = 4 };
        var all = new Texture2D(560 * 4, 560);
        cam.targetTexture = tex;
        for (int i = 0; i < 4; i++)
        {
            hero.transform.rotation = Quaternion.Euler(0, new[] { 180, 215, 260, 200 }[i], 0);
            float high = i < 3 ? .62f : 1.9f;
            var mid = i < 3 ? head.position + Vector3.up * .16f : hero.transform.position + Vector3.up * .84f;
            cam.transform.SetPositionAndRotation(mid + Vector3.back * (high / 2 / Mathf.Tan(6 * Mathf.Deg2Rad)), Quaternion.identity);
            cam.Render();
            RenderTexture.active = tex;
            all.ReadPixels(new Rect(0, 0, 560, 560), i * 560, 0);
        }
        File.WriteAllBytes("Logs/face/face.png", all.EncodeToPNG());
        Debug.Log("FACE done");
    }

    /// <summary>For the command line.</summary>
    public static void Check() { Setup.Build(); Shoot(); }
}
