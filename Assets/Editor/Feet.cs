using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Rendering.Universal;

/// <summary>Check of the feet: close pictures of standing and running plus numbers, written to Logs/feet.png and Logs/feet.txt.</summary>
public static class Feet
{
    const int Cell = 300, Steps = 8, Layer = 30;

    public static void Film()
    {
        var source = Object.FindObjectsByType<Hero>(FindObjectsInactive.Include, FindObjectsSortMode.None).First().gameObject;
        var fight = (AnimatorController)source.GetComponent<Animator>().runtimeAnimatorController;
        var at = new Vector3(500, 0, 0);
        var go = Object.Instantiate(source, at, Quaternion.LookRotation(Vector3.right));
        Slimmer.Whole(go);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
        var cam = new GameObject("FeetCam").AddComponent<Camera>();
        var target = new RenderTexture(Cell, Cell, 24);
        var test = new AnimatorController();
        var log = new StringBuilder();
        string[] states = { "idle", "run" };
        var sheet = new Texture2D(Cell * Steps, Cell * 6, TextureFormat.RGB24, false);
        try
        {
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = Layer;
            foreach (var r in go.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { r.forceMatrixRecalculationPerRender = true; r.updateWhenOffscreen = true; }  // several poses in one editor frame
            floor.layer = Layer; floor.transform.position = at + Vector3.down * .05f; floor.transform.localScale = new Vector3(4, .1f, 2);
            floor.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Generated/Pillar.mat");
            cam.cullingMask = 1 << Layer; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.75f, .8f, .85f);
            cam.orthographic = true; cam.orthographicSize = .5f; cam.targetTexture = target; cam.nearClipPlane = .1f;
            cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            cam.transform.position = at + new Vector3(0, .42f, -5);

            test.AddLayer("All"); test.AddParameter("Mirror", AnimatorControllerParameterType.Bool);
            foreach (var state in states)
                foreach (bool ik in new[] { true, false })
                {
                    var old = fight.layers[0].stateMachine.states.First(s => s.state.name == state).state;
                    var s = test.layers[0].stateMachine.AddState(state + (ik ? "-ik" : "-raw"));
                    s.motion = old.motion; s.iKOnFeet = ik; s.mirrorParameterActive = true; s.mirrorParameter = "Mirror";
                }
            var body = go.GetComponent<Animator>();
            var bones = new[] { HumanBodyBones.LeftFoot, HumanBodyBones.LeftToes, HumanBodyBones.RightFoot, HumanBodyBones.RightToes }.Select(body.GetBoneTransform).ToArray();
            // Rest pose: how foot and toes sit when she simply stands.
            log.AppendLine("rest  " + Line(bones, at));
            log.AppendLine($"scale {body.humanScale:0.000} bottoms {body.leftFeetBottomHeight:0.000} {body.rightFeetBottomHeight:0.000}");
            body.runtimeAnimatorController = test; body.applyRootMotion = false;
            int row = 0;
            foreach (var (name, mirror) in new[] { ("idle-ik", false), ("idle-raw", false), ("run-ik", false), ("run-raw", false), ("idle-ik", true), ("run-ik", true) })
            {
                go.transform.rotation = Quaternion.LookRotation(mirror ? Vector3.left : Vector3.right);
                body.SetBool("Mirror", mirror);
                for (int i = 0; i < Steps; i++)
                {
                    body.Play(name, 0, i / (float)Steps); body.Update(0); body.Update(0);
                    log.AppendLine($"{name}{(mirror ? "-left" : "")} {i}  " + Line(bones, at) + $" lowest {Lowest(go) - at.y:0.000}");
                    cam.Render();
                    RenderTexture.active = target;
                    sheet.ReadPixels(new Rect(0, 0, Cell, Cell), i * Cell, (5 - row) * Cell);
                }
                row++;
            }
            sheet.Apply();
            File.WriteAllBytes("Logs/feet.png", sheet.EncodeToPNG());
            File.WriteAllText("Logs/feet.txt", log.ToString());
        }
        finally
        {
            RenderTexture.active = null; cam.targetTexture = null;
            foreach (var o in new Object[] { go, floor, cam.gameObject, target, sheet, test }) Object.DestroyImmediate(o);
        }
    }

    /// <summary>Ankle and toe place (forward, up) and how steeply the foot points down, for both feet.</summary>
    static string Line(Transform[] b, Vector3 at)
    {
        string One(Transform foot, Transform toe)
        {
            var d = toe.position - foot.position;
            float down = Mathf.Atan2(-d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg;
            return $"ankle {foot.position.x - at.x,6:0.000} {foot.position.y,6:0.000} side {foot.position.z,6:0.000} toe {toe.position.y,6:0.000} down {down,4:0} out {Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg,4:0} toebend {Quaternion.Angle(Quaternion.identity, toe.localRotation),4:0}";
        }
        return "L " + One(b[0], b[1]) + " | R " + One(b[2], b[3]);
    }

    static float Lowest(GameObject go)
    {
        float y = 99;
        foreach (var r in go.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            var m = new Mesh();
            r.BakeMesh(m, true);
            foreach (var v in m.vertices) y = Mathf.Min(y, r.transform.TransformPoint(v).y);
            Object.DestroyImmediate(m);
        }
        return y;
    }
}
