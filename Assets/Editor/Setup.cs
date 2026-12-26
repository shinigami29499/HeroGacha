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
        var hero = Vrm.Load(Out);
        if (hero) Chibi.SizesForOwnHero(); else hero = FindHero();
        if (!hero) { Debug.LogError("No humanoid hero found. Import one first (Asset Store: Unity-Chan! Model)."); return; }
        original = hero; hero = Chibi.Make(hero, Out);
        Skeleton();
        var clips = Names.Select(n => (n.state, clip: Import(n.state, n.words))).Where(x => x.clip).ToList();
        var missing = Names.Select(n => n.state).Except(clips.Select(c => c.state)).ToArray();
        if (missing.Length > 0) Debug.LogWarning("Missing moves: " + string.Join(", ", missing));
        if (!clips.Any(c => c.state == "idle")) { Debug.LogError("At least an idle move is needed in Assets/Moves."); return; }

        var controller = AnimatorController.CreateAnimatorControllerAtPath(Out + "/Fight.controller");
        var machine = controller.layers[0].stateMachine;
        controller.AddParameter("Mirror", AnimatorControllerParameterType.Bool);
        foreach (var (state, clip) in clips)
        {
            var s = machine.AddState(state);
            s.motion = clip;
            s.mirrorParameterActive = true; s.mirrorParameter = "Mirror";
            s.iKOnFeet = true;                        // feet stay planted after moving the clip to another body
            if (state == "idle") machine.defaultState = s;
        }

        // The recorded dodge is a hop: crouch, spring, fly, land. Its middle part is played once for every hop.
        var spring = clips.FirstOrDefault(c => c.state == "dodge").clip;
        if (spring) { var s = machine.AddState("hop"); s.motion = spring; s.mirrorParameterActive = true; s.mirrorParameter = "Mirror"; s.iKOnFeet = true; }

        var set = ScriptableObject.CreateInstance<MoveSet>();
        set.moves = clips.Select(c => Measure(hero, c.state, c.clip)).ToArray();
        if (spring) set.moves = set.moves.Append(new MoveSet.Move { name = "hop", length = spring.length }).ToArray();
        AssetDatabase.CreateAsset(set, Out + "/Moves.asset");
        foreach (var m in set.moves) Debug.Log($"{m.name}: {m.length:0.00}s, hit at {m.impact:0.00}s with {m.limb}, reach {m.reach:0.00}m, pace {m.pace:0.00}m/s");

        PlayerSettings.runInBackground = true;
        Scene(hero, controller, set);
        Debug.Log("Test fight is ready. Press Play.");
    }

    /// <summary>For the command line: builds the fight and a Windows program to try it.</summary>
    public static void BuildAndPack()
    {
        Build();
        PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 592; PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.runInBackground = true;
        var r = BuildPipeline.BuildPlayer(new[] { "Assets/Scenes/Fight.unity" }, "Build/Windows/Fight.exe", BuildTarget.StandaloneWindows64, BuildOptions.None);
        Debug.Log("PACK " + r.summary.result + " errors " + r.summary.totalErrors);
        if (Application.isBatchMode) EditorApplication.Exit(r.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
    }

    /// <summary>Loaded anew each time: importing a file again replaces the old one.</summary>
    static Avatar Standing => AssetDatabase.LoadAllAssetsAtPath(StandingFile).OfType<Avatar>().First();
    static string StandingFile => Directory.GetFiles("Assets/Moves", "*.fbx").Select(p => p.Replace('\\', '/')).FirstOrDefault(p => Regex.IsMatch(p.ToLowerInvariant(), Names[0].words));

    /// <summary>
    /// Every move file starts in the middle of its move, and Unity would take that first pose for "feet flat on the ground": the feet then come out bent.
    /// Only the victory move starts standing straight, so its skeleton is used for all moves.
    /// </summary>
    static void Skeleton()
    {
        if (StandingFile == null) { Debug.LogWarning("No victory move: feet may come out bent."); return; }
        var im = (ModelImporter)AssetImporter.GetAtPath(StandingFile);
        im.animationType = ModelImporterAnimationType.Human;
        im.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        im.SaveAndReimport();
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
            if (StandingFile == null) im.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            else if (path != StandingFile) { im.avatarSetup = ModelImporterAvatarSetup.CopyFromOther; im.sourceAvatar = Standing; }
            im.materialImportMode = ModelImporterMaterialImportMode.None;
            im.SaveAndReimport();
            var list = im.defaultClipAnimations;
            foreach (var c in list)
            {
                bool loop = state is "idle" or "run";
                c.loopTime = loop; c.loopPose = loop;
                c.lockRootRotation = true; c.keepOriginalOrientation = true;      // turns stay visible in the body
                // Seen a little from the front, or the hair hides the face. Facing left is a mirror image, so it fits there too.
                if (state is "run" or "dodge" or "finisher" || state.StartsWith("hit")) c.rotationOffset = -24;
                c.lockRootHeightY = true; c.heightFromFeet = true;
                c.lockRootPositionXZ = loop;                                      // travel is left to the game; swaying on the spot stays in the body, or the feet slide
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
        if (state == "run") m.pace = Pace(hero, clip);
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
            float tall = hips.position.y;
            AnimationMode.StartAnimationMode();
            for (float t = clip.length * .08f; t < clip.length * .92f; t += 1 / 60f)
            {
                AnimationMode.BeginSampling();
                AnimationMode.SampleAnimationClip(go, clip, t);
                AnimationMode.EndSampling();
                foreach (var limb in limbs)
                {
                    var d = body.GetBoneTransform(limb).position - hips.position;
                    if (limb is HumanBodyBones.LeftFoot or HumanBodyBones.RightFoot && d.y < -.52f * tall) continue;   // standing leg
                    d.y = 0;
                    if (d.magnitude > m.reach) { m.reach = d.magnitude; m.impact = t; m.limb = limb; }
                }
            }
        }
        finally { AnimationMode.StopAnimationMode(); UnityEngine.Object.DestroyImmediate(go); }
        if (m.impact <= 0) { m.impact = clip.length * .4f; m.reach = 1; }
        return m;
    }

    /// <summary>How fast the running feet push the ground back, in metres a second. At this speed they do not slide.</summary>
    static float Pace(GameObject hero, AnimationClip clip)
    {
        var go = (GameObject)UnityEngine.Object.Instantiate(hero, Vector3.zero, Quaternion.identity);
        try
        {
            var body = go.GetComponent<Animator>();
            var toes = new[] { body.GetBoneTransform(HumanBodyBones.LeftToes), body.GetBoneTransform(HumanBodyBones.RightToes) };
            const int n = 60;
            var at = new Vector3[2, n + 1];
            AnimationMode.StartAnimationMode();
            for (int i = 0; i <= n; i++)
            {
                AnimationMode.BeginSampling();
                AnimationMode.SampleAnimationClip(go, clip, clip.length * i / n);
                AnimationMode.EndSampling();
                for (int s = 0; s < 2; s++) at[s, i] = toes[s].position;
            }
            float low = at.Cast<Vector3>().Min(p => p.y);
            var speeds = (from s in Enumerable.Range(0, 2) from i in Enumerable.Range(0, n)
                          where at[s, i].y < low + .03f && at[s, i + 1].y < low + .03f
                          select (at[s, i].z - at[s, i + 1].z) * n / clip.length).OrderBy(v => v).ToArray();
            return speeds.Length > 0 ? speeds[speeds.Length / 2] : 0;
        }
        finally { AnimationMode.StopAnimationMode(); UnityEngine.Object.DestroyImmediate(go); }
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
        if (!pipe) { pipe = UniversalRenderPipelineAsset.Create(data); pipe.msaaSampleCount = 4; AssetDatabase.CreateAsset(pipe, p); }
        if (!data.postProcessData) data.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
        EditorUtility.SetDirty(data);
        pipe.supportsHDR = true; pipe.shadowDistance = 26; EditorUtility.SetDirty(pipe);
        GraphicsSettings.defaultRenderPipeline = pipe;
        int now = QualitySettings.GetQualityLevel();
        for (int i = 0; i < QualitySettings.names.Length; i++) { QualitySettings.SetQualityLevel(i, false); QualitySettings.renderPipeline = pipe; }
        QualitySettings.SetQualityLevel(now, true);
    }

    /// <summary>Colour grading, glow and dark corners for the whole picture.</summary>
    static VolumeProfile Look()
    {
        const string path = Out + "/Look.asset";
        AssetDatabase.DeleteAsset(path);
        var p = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(p, path);
        var tone = p.Add<Tonemapping>(); tone.mode.Override(TonemappingMode.Neutral);
        var glow = p.Add<Bloom>(); glow.threshold.Override(1); glow.intensity.Override(.55f); glow.scatter.Override(.55f);
        var grade = p.Add<ColorAdjustments>(); grade.postExposure.Override(.35f); grade.contrast.Override(20); grade.saturation.Override(-6);
        var edge = p.Add<Vignette>(); edge.intensity.Override(.36f); edge.smoothness.Override(.55f); edge.color.Override(new Color(.01f, .01f, .03f));
        p.Add<ChromaticAberration>().intensity.Override(.12f);
        foreach (var c in p.components) AssetDatabase.AddObjectToAsset(c, p);
        EditorUtility.SetDirty(p);
        return p;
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

    /// <summary>The colour picture of a material, even when its old shader is gone.</summary>
    static Texture Picture(GameObject source, Material m)
    {
        string folder = Path.GetDirectoryName(AssetDatabase.GetAssetPath(source)).Replace('\\', '/');
        var same = AssetDatabase.FindAssets(m.name + " t:Material", new[] { folder }).Select(AssetDatabase.GUIDToAssetPath)
            .FirstOrDefault(p => Path.GetFileNameWithoutExtension(p) == m.name && p.EndsWith(".mat"));
        foreach (var mat in new[] { same != null ? AssetDatabase.LoadAssetAtPath<Material>(same) : null, m })
        {
            if (!mat) continue;
            var list = new SerializedObject(mat).FindProperty("m_SavedProperties.m_TexEnvs");
            for (int i = 0; i < list.arraySize; i++)
            {
                var e = list.GetArrayElementAtIndex(i);
                if (e.FindPropertyRelative("first").stringValue is "_MainTex" or "_BaseMap" && e.FindPropertyRelative("second.m_Texture").objectReferenceValue is Texture t && t) return t;
            }
        }
        Debug.LogWarning("No picture for material " + m.name);
        return null;
    }

    static GameObject original;                       // the hero as downloaded: its pictures are looked up beside it

    static GameObject Body(GameObject source, string name, bool foe, RuntimeAnimatorController moves)
    {
        var go = UnityEngine.Object.Instantiate(source);
        go.name = name; go.layer = 8;                  // fighters do not block each other
        foreach (var s in go.GetComponentsInChildren<MonoBehaviour>(true)) if (s) UnityEngine.Object.DestroyImmediate(s);
        foreach (var c in go.GetComponentsInChildren<Collider>(true)) UnityEngine.Object.DestroyImmediate(c);
        foreach (var b in go.GetComponentsInChildren<Rigidbody>(true)) UnityEngine.Object.DestroyImmediate(b);
        // The blush needs soft see-through edges, which this shader does not draw: it came out as hard stripes.
        foreach (var r in go.GetComponentsInChildren<Renderer>(true)) if (r.name == "cheek") r.gameObject.SetActive(false);
        foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            r.sharedMaterials = r.sharedMaterials.Select(old =>
            {
                if (!old) return null;
                if (Vrm.Owns(old)) return Mat($"{name}-{old.name}", "Game/Toon", m => Vrm.Colour(m, old.name, Vrm.Picture(old), foe));
                var tex = Picture(original, old);
                bool iris = Regex.IsMatch(old.name, "^eye_[LR]"), lash = Regex.IsMatch(old.name, "eyeline");
                bool cut = iris || Regex.IsMatch(old.name + old.shader.name, "eyelash|eyeline|cheek|blush|transparent|cutout", RegexOptions.IgnoreCase);
                return Mat($"{name}-{old.name}", "Game/Toon", m =>
                {
                    bool hair = Regex.IsMatch(old.name, "hair", RegexOptions.IgnoreCase), skin = Regex.IsMatch(old.name, "skin|face|cheek|eye", RegexOptions.IgnoreCase);
                    m.SetTexture("_BaseMap", tex); m.SetColor("_Tint", skin && !Regex.IsMatch(old.name, "eye", RegexOptions.IgnoreCase) ? new Color(.96f, .92f, .99f) : Color.white); m.SetFloat("_Fighter", 1); m.renderQueue = 2010;   // after the painted shadow
                    m.SetFloat("_Cover", old.name == "skin" ? 1 : 0); m.SetFloat("_Front", iris ? .006f : 0);              // the iris lies on the white of the eye
                    // Our own colours: silver hair, charcoal and crimson clothes. The enemy is a body of darkness with glowing cracks.
                    m.SetFloat("_Grade", skin && !lash ? 0 : 1);
                    m.SetColor("_Accent", lash ? new Color(.2f, .13f, .22f) : hair ? new Color(.76f, .78f, .89f) : new Color(.78f, .07f, .13f));
                    m.SetColor("_Plain", lash ? new Color(.2f, .13f, .22f) : hair ? new Color(.7f, .72f, .82f) : new Color(.36f, .37f, .44f));
                    m.SetColor("_Shade", skin ? new Color(.66f, .5f, .62f) : foe ? new Color(.2f, .2f, .3f) : new Color(.36f, .37f, .55f));
                    m.SetFloat("_Dense", hair ? .1f : 1); m.SetFloat("_Shine", hair && !foe ? 1 : 0);
                    m.SetColor("_Rim", foe ? new Color(.12f, .8f, .72f, .6f) : new Color(1, .24f, .2f, .85f));
                    m.SetFloat("_Void", foe ? 1 : 0); m.SetColor("_Crack", new Color(.08f, 1.5f, 1.25f));
                    m.SetFloat("_Eye", foe && Regex.IsMatch(old.name, "eye_|eyebase", RegexOptions.IgnoreCase) ? 1 : 0);
                    m.SetFloat("_Cutoff", cut ? .35f : 0); m.SetFloat("_Line", cut || Regex.IsMatch(old.name, "eye|face", RegexOptions.IgnoreCase) ? 0 : hair ? 1 : .7f);
                    m.SetFloat("_Face", Regex.IsMatch(old.name, "face|eye|mouth|cheek", RegexOptions.IgnoreCase) ? 1 : 0);
                });
            }).ToArray();
        var a = go.GetComponent<Animator>();
        a.runtimeAnimatorController = moves; a.applyRootMotion = false; a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        go.AddComponent<Sway>(); go.AddComponent<Cloth>();
        var blob = GameObject.CreatePrimitive(PrimitiveType.Quad);
        UnityEngine.Object.DestroyImmediate(blob.GetComponent<Collider>());
        blob.name = "Shadow"; blob.transform.SetParent(go.transform, false);
        blob.GetComponent<Renderer>().sharedMaterial = Mat("Blob", "Game/Blob", _ => { });
        var w = go.AddComponent<CharacterController>();
        w.height = 1.5f; w.radius = .28f; w.skinWidth = .03f; w.center = new Vector3(0, w.height / 2 + w.skinWidth, 0);   // soles exactly on the ground
        return go;
    }

    static void Scene(GameObject source, RuntimeAnimatorController moves, MoveSet set)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.transform.localScale = Vector3.one * 6;
        floor.GetComponent<Renderer>().sharedMaterial = Mat("Floor", "Game/Ground", m => { m.SetColor("_Near", new Color(.12f, .13f, .17f)); m.SetColor("_Far", new Color(.36f, .27f, .33f)); });
        var wall = Mat("Pillar", "Game/Toon", m => { m.SetColor("_Tint", new Color(.19f, .2f, .26f)); m.SetColor("_Shade", new Color(.3f, .3f, .42f)); m.SetColor("_Rim", new Color(.8f, .2f, .18f, .4f)); m.SetFloat("_Line", 0); });
        var house = Mat("House", "Game/Toon", m => { m.SetColor("_Tint", new Color(.17f, .18f, .24f)); m.SetColor("_Shade", new Color(.3f, .3f, .42f)); m.SetColor("_Rim", Color.clear); m.SetFloat("_Line", 0); m.SetFloat("_Windows", 1); });
        // A dead city in rows: they slide past at different speeds when the camera follows. Same numbers every time, so the place stays the same.
        var dice = new System.Random(7);
        float R(float a, float b) => a + (float)dice.NextDouble() * (b - a);
        var city = new GameObject("City").transform;
        void Block(Vector3 at, Vector3 size, Vector3 turn, Material mat, bool shadow = false)
        {
            var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            UnityEngine.Object.DestroyImmediate(p.GetComponent<Collider>());
            p.transform.SetParent(city); p.transform.SetPositionAndRotation(at, Quaternion.Euler(turn)); p.transform.localScale = size;
            var r = p.GetComponent<Renderer>(); r.sharedMaterial = mat;
            r.shadowCastingMode = shadow ? ShadowCastingMode.On : ShadowCastingMode.Off;
        }
        // Towers: a few upright slabs of different height side by side, so the top is torn; bare rods and a hanging floor.
        void Tower(float x, float z, float w, float h)
        {
            float lean = R(0, 1) < .25f ? R(-9, 9) : R(-1.5f, 1.5f);
            var turn = Quaternion.Euler(0, 0, lean);
            Vector3 At(float side, float up) => new Vector3(x, -.4f, z) + turn * new Vector3(side, up, 0);
            int parts = dice.Next(3, 6);
            for (int k = 0; k < parts; k++)
            {
                float tall = h * (k == parts / 2 ? 1 : R(.45f, .95f)), wide = w / parts;
                Block(At((k + .5f) * wide - w / 2, tall / 2), new Vector3(wide * 1.02f, tall, w * R(.5f, .8f)), new Vector3(0, 0, lean), house);
                for (int n = 0; n < 2; n++) Block(At((k + R(.1f, .9f)) * wide - w / 2, tall), new Vector3(.05f, R(.2f, .8f), .05f), new Vector3(0, 0, lean + R(-20, 20)), wall);
            }
            if (R(0, 1) < .5f) Block(At(w * .55f, h * R(.4f, .7f)), new Vector3(w * .6f, .1f, w * .4f), new Vector3(0, 0, lean - R(4, 24)), wall);
        }
        // Mostly low, so the black sun stays in sight; now and then one that reaches out of the picture.
        float Tall(float low, float high, float giant) => R(0, 1) < .16f ? giant : R(low, high);
        for (float x = -44; x < 44; x += R(3.4f, 6)) Tower(x, R(34, 38), R(2.2f, 4), Tall(1.6f, 3.4f, 7.5f));
        for (float x = -36; x < 36; x += R(5, 10)) Tower(x, R(20, 24), R(1.6f, 2.6f), Tall(1.2f, 2.9f, 6.5f));
        for (float x = -28; x < 28; x += R(7, 14)) Tower(x, R(9, 12), R(.9f, 1.5f), Tall(.6f, 1.7f, 5.5f));
        // Rubble behind the fighters, and pieces hanging in the air as if gravity had stopped.
        for (float x = -22; x < 22; x += R(.7f, 1.9f)) { float s = R(.18f, .62f); Block(new Vector3(x, s * .22f, R(2.4f, 4.4f)), new Vector3(s * R(1, 2.2f), s, s), new Vector3(R(-20, 20), R(0, 90), R(-32, 32)), wall); }
        for (int k = 0; k < 34; k++) { float s = R(.08f, .5f); Block(new Vector3(R(-30, 30), R(2.4f, 5), R(8, 22)), new Vector3(s * R(1, 2.4f), s, s), new Vector3(R(0, 90), R(0, 90), R(0, 90)), wall); }

        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = 1.2f; sun.color = new Color(.9f, .95f, 1); sun.shadows = LightShadows.None;
        sun.transform.rotation = Quaternion.Euler(48, -35, 0);
        RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(.5f, .56f, .7f);
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 14; RenderSettings.fogEndDistance = 58; RenderSettings.fogColor = new Color(.36f, .27f, .33f);

        var cam = new GameObject("Camera") { tag = "MainCamera" }.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox; RenderSettings.skybox = Mat("Sky", "Game/Sky", _ => { }); cam.fieldOfView = 42; cam.nearClipPlane = .1f;
        var view = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
        view.renderPostProcessing = true; view.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        new GameObject("Look").AddComponent<Volume>().sharedProfile = Look();
        cam.gameObject.AddComponent<AudioListener>(); cam.gameObject.AddComponent<FollowCam>();

        var hero = Body(source, "Hero", false, moves).AddComponent<Hero>();
        hero.set = set; hero.maxHealth = 100; hero.transform.rotation = Quaternion.LookRotation(Vector3.right);
        var foe = Body(source, "Foe", true, moves).AddComponent<Foe>();
        foe.set = set; foe.maxHealth = 70; foe.transform.position = new Vector3(30, 0, 0); foe.gameObject.SetActive(false);

        var game = new GameObject("Game");
        game.AddComponent<TouchPad>();
        var fx = game.AddComponent<Fx>(); fx.glow = Mat("Glow", "Game/Glow", _ => { }); fx.ink = Mat("Ink", "Game/Ink", _ => { });
        game.AddComponent<Arena>().foe = foe;

        const string path = "Assets/Scenes/Fight.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        AssetDatabase.SaveAssets();
    }
}
