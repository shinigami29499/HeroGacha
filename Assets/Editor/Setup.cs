using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>Builds the whole test fight from the files in Assets/Moves and any humanoid hero. Menu: Game / Build test fight.</summary>
public static class Setup
{
    const string Out = "Assets/Generated";

    // Our state name and the words that identify a downloaded file. The first match wins.
    static readonly (string state, string words)[] Names =
    {
        ("win", "victory|cheer"), ("fall", "death|knocked|falling"), ("react", "head hit|reaction|big hit"),
        ("dodge", "dodge|roll|dash"), ("finisher", "hurricane|flying|spin"), ("hit4", "roundhouse|round kick"),
        ("hit3", "hook|uppercut"), ("hit2", "cross|straight"), ("hit1", "jab"), ("run", "run|sprint|jog"), ("idle", "idle|stance"),
    };

    [MenuItem("Game/Build test fight")]
    public static void Build()
    {
        Directory.CreateDirectory(Out);
        AssetDatabase.Refresh();
        Pipeline();
        var hero = FindHero();
        if (!hero) { Debug.LogError("No humanoid hero found. Import one first (Asset Store: Unity-Chan! Model)."); return; }
        var clips = Names.Select(n => (n.state, clip: Import(n.state, n.words))).Where(x => x.clip).ToList();
        var missing = Names.Select(n => n.state).Except(clips.Select(c => c.state)).ToArray();
        if (missing.Length > 0) Debug.LogWarning("Missing moves: " + string.Join(", ", missing));
        if (!clips.Any(c => c.state == "idle")) { Debug.LogError("At least an idle move is needed in Assets/Moves."); return; }

        var controller = AnimatorController.CreateAnimatorControllerAtPath(Out + "/Fight.controller");
        var machine = controller.layers[0].stateMachine;
        foreach (var (state, clip) in clips)
        {
            var s = machine.AddState(state);
            s.motion = clip;
            if (state == "idle") machine.defaultState = s;
        }

        var set = ScriptableObject.CreateInstance<MoveSet>();
        set.moves = clips.Select(c => Measure(hero, c.state, c.clip)).ToArray();
        AssetDatabase.CreateAsset(set, Out + "/Moves.asset");
        foreach (var m in set.moves) Debug.Log($"{m.name}: {m.length:0.00}s, hit at {m.impact:0.00}s with {m.limb}, reach {m.reach:0.00}m");

        Scene(hero, controller, set);
        Debug.Log("Test fight is ready. Press Play.");
    }

    static AnimationClip Import(string state, string words)
    {
        if (!Directory.Exists("Assets/Moves")) return null;
        foreach (var path in Directory.GetFiles("Assets/Moves", "*.fbx").Select(p => p.Replace('\\', '/')).OrderBy(p => p))
        {
            string file = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            if (Names.FirstOrDefault(n => Regex.IsMatch(file, n.words)).state != state) continue;
            var im = (ModelImporter)AssetImporter.GetAtPath(path);
            im.animationType = ModelImporterAnimationType.Human;
            im.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            im.materialImportMode = ModelImporterMaterialImportMode.None;
            im.SaveAndReimport();
            var list = im.defaultClipAnimations;
            foreach (var c in list)
            {
                bool loop = state is "idle" or "run";
                c.loopTime = loop; c.loopPose = loop;
                c.lockRootRotation = true; c.keepOriginalOrientation = true;      // turns stay visible in the body
                c.lockRootHeightY = true; c.heightFromFeet = true;
                c.lockRootPositionXZ = false;                                     // travel is left to the game
            }
            im.clipAnimations = list;
            im.SaveAndReimport();
            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview"));
        }
        return null;
    }

    /// <summary>Finds the moment a hand or foot is stretched furthest from the hips.</summary>
    static MoveSet.Move Measure(GameObject hero, string state, AnimationClip clip)
    {
        var m = new MoveSet.Move { name = state, length = clip.length, limb = HumanBodyBones.RightHand };
        if (!state.StartsWith("hit") && state != "finisher") return m;
        var go = (GameObject)UnityEngine.Object.Instantiate(hero);
        try
        {
            var body = go.GetComponent<Animator>();
            body.applyRootMotion = false;
            var limbs = state is "hit4" or "finisher"
                ? new[] { HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot }
                : new[] { HumanBodyBones.LeftHand, HumanBodyBones.RightHand };
            var hips = body.GetBoneTransform(HumanBodyBones.Hips);
            AnimationMode.StartAnimationMode();
            for (float t = clip.length * .08f; t < clip.length * .92f; t += 1 / 60f)
            {
                AnimationMode.BeginSampling();
                AnimationMode.SampleAnimationClip(go, clip, t);
                AnimationMode.EndSampling();
                foreach (var limb in limbs)
                {
                    var d = body.GetBoneTransform(limb).position - hips.position;
                    if (limb is HumanBodyBones.LeftFoot or HumanBodyBones.RightFoot && d.y < -.45f) continue;   // standing leg
                    d.y = 0;
                    if (d.magnitude > m.reach) { m.reach = d.magnitude; m.impact = t; m.limb = limb; }
                }
            }
        }
        finally { AnimationMode.StopAnimationMode(); UnityEngine.Object.DestroyImmediate(go); }
        if (m.impact <= 0) { m.impact = clip.length * .4f; m.reach = 1; }
        return m;
    }

    static GameObject FindHero()
    {
        var all = AssetDatabase.FindAssets("t:Prefab").Concat(AssetDatabase.FindAssets("t:Model")).Distinct()
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => p.StartsWith("Assets/") && !p.StartsWith("Assets/Moves") && !p.StartsWith(Out))
            .OrderBy(p => p.ToLowerInvariant().Contains("unitychan") ? 0 : 1).ThenBy(p => p.Length);
        foreach (var p in all)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(p);
            var a = go ? go.GetComponent<Animator>() : null;
            if (a && a.avatar && a.avatar.isHuman && go.GetComponentInChildren<SkinnedMeshRenderer>()) { Debug.Log("Hero: " + p); return go; }
        }
        return null;
    }

    static void Pipeline()
    {
        const string r = Out + "/Renderer.asset", p = Out + "/Pipeline.asset";
        var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(r);
        if (!data) { data = ScriptableObject.CreateInstance<UniversalRendererData>(); AssetDatabase.CreateAsset(data, r); ResourceReloader.ReloadAllNullIn(data, UniversalRenderPipelineAsset.packagePath); }
        var pipe = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(p);
        if (!pipe) { pipe = UniversalRenderPipelineAsset.Create(data); pipe.msaaSampleCount = 4; pipe.shadowDistance = 18; AssetDatabase.CreateAsset(pipe, p); }
        GraphicsSettings.defaultRenderPipeline = pipe;
        int now = QualitySettings.GetQualityLevel();
        for (int i = 0; i < QualitySettings.names.Length; i++) { QualitySettings.SetQualityLevel(i, false); QualitySettings.renderPipeline = pipe; }
        QualitySettings.SetQualityLevel(now, true);
    }

    static Material Mat(string name, string shader, Action<Material> set)
    {
        string path = $"{Out}/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!m) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, path); }
        m.shader = Shader.Find(shader);
        set(m);
        EditorUtility.SetDirty(m);
        return m;
    }

    static GameObject Body(GameObject source, string name, Color tint, RuntimeAnimatorController moves)
    {
        var go = UnityEngine.Object.Instantiate(source);
        go.name = name;
        foreach (var s in go.GetComponentsInChildren<MonoBehaviour>(true)) if (s) UnityEngine.Object.DestroyImmediate(s);
        foreach (var c in go.GetComponentsInChildren<Collider>(true)) UnityEngine.Object.DestroyImmediate(c);
        foreach (var b in go.GetComponentsInChildren<Rigidbody>(true)) UnityEngine.Object.DestroyImmediate(b);
        foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            r.sharedMaterials = r.sharedMaterials.Select(old =>
            {
                if (!old) return null;
                var tex = old.HasProperty("_MainTex") ? old.GetTexture("_MainTex") : old.HasProperty("_BaseMap") ? old.GetTexture("_BaseMap") : null;
                bool cut = Regex.IsMatch(old.name + old.shader.name, "eyelash|eyeline|cheek|blush|transparent|cutout", RegexOptions.IgnoreCase);
                return Mat($"{name}-{old.name}", "Game/Toon", m =>
                {
                    m.SetTexture("_BaseMap", tex); m.SetColor("_Tint", tint);
                    m.SetFloat("_Cutoff", cut ? .35f : 0); m.SetFloat("_Line", cut || Regex.IsMatch(old.name, "eye|face", RegexOptions.IgnoreCase) ? 0 : 1);
                });
            }).ToArray();
        var a = go.GetComponent<Animator>();
        a.runtimeAnimatorController = moves; a.applyRootMotion = false; a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var w = go.AddComponent<CharacterController>();
        w.height = 1.5f; w.radius = .28f; w.center = new Vector3(0, .8f, 0);
        return go;
    }

    static void Scene(GameObject source, RuntimeAnimatorController moves, MoveSet set)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.transform.localScale = Vector3.one * 6;
        floor.GetComponent<Renderer>().sharedMaterial = Mat("Floor", "Universal Render Pipeline/Lit", m => { m.SetColor("_BaseColor", new Color(.36f, .42f, .52f)); m.SetFloat("_Smoothness", .2f); });
        var wall = Mat("Pillar", "Universal Render Pipeline/Lit", m => m.SetColor("_BaseColor", new Color(.25f, .3f, .42f)));
        for (int i = 0; i < 14; i++)
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            p.transform.position = Quaternion.Euler(0, i * 360f / 14, 0) * Vector3.forward * 13 + Vector3.up * 2.5f;
            p.transform.rotation = Quaternion.Euler(0, i * 360f / 14, 0);
            p.transform.localScale = new Vector3(5.8f, i % 2 == 0 ? 5 : 2.2f, .8f);
            p.transform.position = new Vector3(p.transform.position.x, p.transform.localScale.y / 2, p.transform.position.z);
            p.GetComponent<Renderer>().sharedMaterial = wall;
        }

        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = 1.25f; sun.color = new Color(1, .95f, .87f); sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(48, -35, 0);
        RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(.5f, .56f, .7f);
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 12; RenderSettings.fogEndDistance = 40; RenderSettings.fogColor = new Color(.5f, .62f, .8f);

        var cam = new GameObject("Camera") { tag = "MainCamera" }.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = RenderSettings.fogColor; cam.fieldOfView = 42; cam.nearClipPlane = .1f;
        cam.gameObject.AddComponent<AudioListener>(); cam.gameObject.AddComponent<FollowCam>();

        var hero = Body(source, "Hero", Color.white, moves).AddComponent<Hero>();
        hero.set = set; hero.maxHealth = 100;
        var foe = Body(source, "Foe", new Color(.42f, .3f, .55f), moves).AddComponent<Foe>();
        foe.set = set; foe.maxHealth = 70; foe.transform.position = new Vector3(0, 0, 30); foe.gameObject.SetActive(false);

        var game = new GameObject("Game");
        game.AddComponent<TouchPad>();
        game.AddComponent<Fx>().glow = Mat("Glow", "Game/Glow", _ => { });
        game.AddComponent<Arena>().foe = foe;

        const string path = "Assets/Scenes/Fight.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        AssetDatabase.SaveAssets();
    }
}
