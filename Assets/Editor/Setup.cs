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
        ("win", "victory|cheer"), ("hit7", "knee"), ("hit8", "right hook"), ("hit9", "step hook"), ("body", "hit to body"),
        ("block", "block|guard"), ("hit5", "counter|uppercut|elbow|mma kick"), ("fall", "death|knocked|falling"), ("react", "head hit|reaction|big hit"),
        ("dodge", "dodge|roll|dash"), ("hit6", "roundhouse"), ("hit4", "^(?!.*hurricane).*kick"),
        ("hit3", "hook"), ("hit2", "cross|straight"), ("hit1", "jab"), ("run", "run|sprint|jog"), ("rest", "^(x bot@)?idle$"), ("idle", "idle|stance"),
    };

    // Stretches of recordings shown as they are, as states of their own that no key pose is named after. Seconds of the recording: start, hit, end; limb: what hits. None at the moment (Design/BOXING.md).
    static readonly (string state, string of, float start, float hit, float end, HumanBodyBones limb)[] Cuts = { };

    [MenuItem("Game/Build test fight")]
    public static void Build()
    {
        // Rebuilt during play the scene comes out without its hero.
        if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogError("Stop the game first, then build."); return; }
        Directory.CreateDirectory(Out);
        AssetDatabase.Refresh();
        Pipeline();
        var hero = Vrm.Load(Out);
        if (!hero) { Debug.LogError("No hero: Assets/Design/Hero.fbx is missing or its skeleton is not valid."); return; }
        Chibi.SizesForBorrowed(); original = hero; hero = Chibi.Make(hero, Out);
        Skeleton();
        var clips = Names.Select(n => (n.state, clip: Import(n.state, n.words))).Where(x => x.clip).ToList();
        var missing = Names.Select(n => n.state).Except(clips.Select(c => c.state)).ToArray();
        if (missing.Length > 0) Debug.LogWarning("Missing moves: " + string.Join(", ", missing));
        if (!clips.Any(c => c.state == "idle")) { Debug.LogError("At least an idle move is needed in Assets/Moves."); return; }

        var controller = AnimatorController.CreateAnimatorControllerAtPath(Out + "/Fight.controller");
        var machine = controller.layers[0].stateMachine;
        controller.AddParameter("Mirror", AnimatorControllerParameterType.Bool); controller.AddParameter("Swap", AnimatorControllerParameterType.Bool);
        var cuts = Cuts.Where(c => clips.Any(x => x.state == c.of)).Select(c => (cut: c, clip: clips.First(x => x.state == c.of).clip)).ToArray();          // no recording, no cut: the blow then shows its key pose
        var moves = clips.Select(c => Measure(hero, c.state, c.clip)).Concat(cuts.Select(c => Measure(hero, c.cut.state, c.clip, c.cut))).ToArray();
        foreach (var (state, clip) in clips.Concat(cuts.Select(c => (state: c.cut.state, clip: c.clip))))
        {
            var s = machine.AddState(state);
            s.motion = clip;
            s.mirrorParameterActive = true; s.mirrorParameter = moves.First(m => m.name == state).swap ? "Swap" : "Mirror";
            s.iKOnFeet = true;                        // feet stay planted after moving the clip to another body
            if (state == "idle") machine.defaultState = s;
        }

        var layers = controller.layers; layers[0].iKPass = true; controller.layers = layers;        // Fighter lowers the body while running

        var set = ScriptableObject.CreateInstance<MoveSet>();
        set.moves = moves; var run = clips.FirstOrDefault(c => c.state == "run").clip; if (run) set.gait = Stride.Read(hero, run);
        AssetDatabase.CreateAsset(set, Out + "/Moves.asset");
        foreach (var m in set.moves) Debug.Log($"{m.name}: {m.length:0.00}s, hit at {m.impact:0.00}s with {m.limb}, reach {m.reach:0.00}m, pace {m.pace:0.00}m/s, raised at {m.raise:0.00}s, turn {m.turn:0}, swapped {m.swap}");

        PlayerSettings.runInBackground = true;
        Scene(hero, controller, set); Common(); Unquiet(); if (Directory.Exists("Assets/Tansy")) Healer(); if (File.Exists("Assets/Suyin/Hero.fbx")) Wanderer(); else AssetDatabase.DeleteAsset(Out + "/Resources/Suyin.prefab"); if (Directory.Exists("Assets/Reinhart")) Reinhart(); if (File.Exists("Assets/Anselm/Hero.fbx")) Paladin(); else AssetDatabase.DeleteAsset(Out + "/Resources/Anselm.prefab"); if (File.Exists("Assets/Celestia/Hero.fbx")) Priestess(); else AssetDatabase.DeleteAsset(Out + "/Resources/Celestia.prefab"); if (LielleMoves.OwnBody) Assassin(); else AssetDatabase.DeleteAsset(Out + "/Resources/Lielle.prefab"); if (Hero.FrostBody) Frost(); else AssetDatabase.DeleteAsset(Out + "/Resources/Isveig.prefab"); if (Hero.NightBody) Night(); else AssetDatabase.DeleteAsset(Out + "/Resources/Solenne.prefab"); if (Hero.KnightBody) Knight(); else AssetDatabase.DeleteAsset(Out + "/Resources/Amarante.prefab"); if (Hero.OwnBodies) { Sisters(); TrueForms(); } else { AssetDatabase.DeleteAsset(Out + "/Resources/Eva.prefab"); AssetDatabase.DeleteAsset(Out + "/Resources/Mor.prefab"); }          // what lies in Resources goes into the game, used or not
        Debug.Log("Test fight is ready. Press Play.");
    }

    /// <summary>The body of Tansy, the healer, from Assets/Tansy, with the moves of the fight that is built already. The game finds it by its name (Arena.Of).</summary>
    [MenuItem("Game/Build Tansy")]
    public static void Healer() => Heroine("Assets/Tansy", "Tansy");

    /// <summary>The body of Suyin, the second assassin, from Assets/Suyin.</summary>
    [MenuItem("Game/Build Suyin")]
    public static void Wanderer() => Heroine("Assets/Suyin", "Suyin");

    /// <summary>The body of Lielle from Assets/Lielle (Tools/make_lielle.py), with the rapier in her hand; the rest as for Tansy.</summary>
    [MenuItem("Game/Build Lielle")]
    public static void Assassin() => Heroine("Assets/Lielle", "Lielle");


    /// <summary>The body of Isveig from Assets/Isveig (Tools/make_isveig.py), with an axe in each hand and the long chains for the throws; the rest as for Tansy.</summary>
    [MenuItem("Game/Build Isveig")]
    public static void Frost() => Heroine("Assets/Isveig", "Isveig");

    /// <summary>The body of Solenne from Assets/Solenne (Tools/make_solenne.py); the rest as for Tansy.</summary>
    [MenuItem("Game/Build Solenne")]
    public static void Night() => Heroine("Assets/Solenne", "Solenne");

    /// <summary>The body of Celestia, the priestess, from Assets/Celestia (Tools/make_celestia.py); the rest as for Tansy.</summary>
    [MenuItem("Game/Build Celestia")]
    public static void Priestess() => Heroine("Assets/Celestia", "Celestia");

    /// <summary>The body of Anselm, the white knight, from Assets/Anselm (Tools/make_anselm.py); the rest as for Tansy. Films show it with the word "anselm", in the place of Reinhart.</summary>
    [MenuItem("Game/Build Anselm")]
    public static void Paladin() => Heroine("Assets/Anselm", "Anselm");

    [MenuItem("Game/Build Reinhart")]
    public static void Reinhart() => Heroine("Assets/Reinhart", "Reinhart");

    /// <summary>The body of Amarante from Assets/Amarante (Tools/make_amarante.py), with the katana in her hand; the rest as for Tansy.</summary>
    [MenuItem("Game/Build Amarante")]
    public static void Knight() => Heroine("Assets/Amarante", "Amarante");

    /// <summary>The two bodies of Evamor from Assets/Eva and Assets/Mor (Tools/make_evamor.py), with the plain shapes of their weapons on the bones that are made for them; the rest as for Tansy.</summary>
    [MenuItem("Game/Build Evamor")]
    public static void Sisters() { Heroine("Assets/Eva", "Eva"); Heroine("Assets/Mor", "Mor"); }

    /// <summary>Evamor's true forms from Assets/Angel and Assets/Wolf (Tools/make_evamor.py angel, Tools/make_wolf.py): bodies only, no fighter. FormBody.cs finds them in Resources by these names.</summary>
    [MenuItem("Game/Build the true forms")]
    public static void TrueForms()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop the game first");
        Directory.CreateDirectory(Out + "/Angel"); Directory.CreateDirectory(Out + "/Wolf"); Directory.CreateDirectory(Out + "/Resources"); AssetDatabase.Refresh(); GameObject go = null;
        try
        {
            // The angel stands in Eva's place and takes her poses, so she needs her own skin, hair and cloth and nothing of a fighter.
            Vrm.Of = "Assets/Angel"; var body = Vrm.Load(Out + "/Angel"); Chibi.SizesForBorrowed(); body = Chibi.Make(body, Out + "/Angel");
            go = Body(body, "Angel", false, null); UnityEngine.Object.DestroyImmediate(go.GetComponent<CharacterController>()); UnityEngine.Object.DestroyImmediate(go.transform.Find("Shadow").gameObject);
            PrefabUtility.SaveAsPrefabAsset(go, Out + "/Resources/Angel.prefab"); UnityEngine.Object.DestroyImmediate(go);
            // The wolf is no human body: WolfBody.cs moves it by the names of its bones. It hangs under an empty top, because FormBody sets the turn of the top.
            Vrm.Of = "Assets/Wolf"; go = new GameObject("Wolf"); var beast = UnityEngine.Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Wolf/Hero.fbx"), go.transform); beast.name = "Body";
            foreach (var a in go.GetComponentsInChildren<Animator>(true)) UnityEngine.Object.DestroyImmediate(a);
            foreach (var r in go.GetComponentsInChildren<Renderer>(true)) r.sharedMaterials = r.sharedMaterials.Select(old => Mat($"Wolf-{old.name}", "Game/Toon", m => Vrm.Colour(m, old.name, Vrm.Picture(old), false))).ToArray();
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 8;
            PrefabUtility.SaveAsPrefabAsset(go, Out + "/Resources/Wolf.prefab"); AssetDatabase.SaveAssets(); Debug.Log("The true forms are ready");
        }
        finally { Vrm.Of = null; if (go) UnityEngine.Object.DestroyImmediate(go); }
    }

    /// <summary>Weapons that lie beside a body as files of their own (Weapons/, Tools/make_evamor_weapons.py) go onto the bones of the same names. Their origin is the place of the bone, their axes are those of the standing body.</summary>
    static void Arm(GameObject go, string from, string name)
    {
        if (!Directory.Exists(from + "/Weapons")) return;
        foreach (var file in Directory.GetFiles(from + "/Weapons", "*.fbx"))
        {
            string kind = Path.GetFileNameWithoutExtension(file); var bone = go.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == kind); var shape = AssetDatabase.LoadAssetAtPath<GameObject>(file.Replace('\\', '/'));
            if (!bone || !shape) { Debug.LogError($"{name}: no {(bone ? "shape" : "bone")} for {kind}"); continue; }
            var w = UnityEngine.Object.Instantiate(shape); w.name = kind + " shape"; w.transform.SetPositionAndRotation(bone.position, go.transform.rotation * w.transform.rotation); w.transform.SetParent(bone, true); bool dark = kind == "Bow";
            foreach (var t in w.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = go.layer;
            foreach (var r in w.GetComponentsInChildren<Renderer>(true)) r.sharedMaterial = Mat($"{name}-{kind}", "Game/Toon", m => { m.SetColor("_Tint", dark ? new Color(.16f, .15f, .22f) : new Color(.92f, .97f, 1)); m.SetColor("_Shade", dark ? new Color(.5f, .45f, .7f) : new Color(.72f, .78f, .95f)); m.SetColor("_Rim", dark ? new Color(.72f, .66f, 1, .8f) : new Color(1, 1, 1, .8f)); m.SetFloat("_Painted", 1); m.SetFloat("_Fighter", 1); m.SetFloat("_Line", dark ? 0 : .6f); m.renderQueue = 2010; });
        }
    }

    /// <summary>What hangs on Isveig and Amarante (Dangle) and the long chains of Isveig's throws (ChainLinks). The link lies beside the body as a file of its own.</summary>
    static void Fetter(GameObject go, string from, string name)
    {
        if (!go.GetComponentsInChildren<Transform>(true).Any(t => t.name is "Drake_0" or "Thigh_ribbon_0" or "Hang_sun_0")) return; go.AddComponent<Dangle>(); string file = from + "/Link.fbx"; if (!File.Exists(file)) return;
        if (AssetImporter.GetAtPath(file) is ModelImporter { isReadable: false } m) { m.isReadable = true; m.SaveAndReimport(); }
        var shape = AssetDatabase.LoadAssetAtPath<GameObject>(file)?.GetComponentInChildren<MeshFilter>(); if (!shape) { Debug.LogError($"{name}: no mesh in {file}"); return; }
        var o = new GameObject("Chains") { layer = go.layer }; o.transform.SetParent(go.transform, false); o.AddComponent<MeshFilter>(); var r = o.AddComponent<MeshRenderer>(); r.enabled = false;
        r.sharedMaterial = Mat($"{name}-Link", "Game/Toon", x => { x.SetColor("_Tint", new Color(.56f, .82f, .94f)); x.SetColor("_Shade", new Color(.62f, .72f, .92f)); x.SetColor("_Rim", new Color(.85f, .97f, 1, .8f)); x.SetFloat("_Painted", 1); x.SetFloat("_Fighter", 1); x.SetFloat("_Line", .45f); x.renderQueue = 2010; });
        var chains = go.AddComponent<ChainLinks>(); chains.link = shape.sharedMesh; chains.shown = r;
    }

    static void Heroine(string from, string name)
    {
        string folder = Out + "/" + Path.GetFileName(from); if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop the game first"); if (!File.Exists(from + "/Hero.fbx")) { Debug.LogError(from + "/Hero.fbx is missing"); return; }
        Directory.CreateDirectory(folder); Directory.CreateDirectory(Out + "/Resources"); AssetDatabase.Refresh(); GameObject go = null;
        try
        {
            Vrm.Of = from; var body = Vrm.Load(folder); Chibi.SizesForBorrowed(); body = Chibi.Make(body, folder);
            go = Body(body, name, false, AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(Out + "/Fight.controller")); Arm(go, from, name); Fetter(go, from, name); var hero = go.AddComponent<Hero>(); hero.set = AssetDatabase.LoadAssetAtPath<MoveSet>(Out + "/Moves.asset"); hero.maxHealth = 100; go.SetActive(false);
            PrefabUtility.SaveAsPrefabAsset(go, Out + "/Resources/" + name + ".prefab"); AssetDatabase.SaveAssets(); Debug.Log(name + " is ready");
        }
        finally { Vrm.Of = null; if (go) UnityEngine.Object.DestroyImmediate(go); }
    }

    /// <summary>The plain body of the playground from Assets/Base, on Lin's skeleton, with the moves of the fight that is built already. The game finds it by its name (Arena.Of). Until Assets/Base is there, the plain model has Lin's body.</summary>
    [MenuItem("Game/Build the plain body")]
    public static void Common()
    {
        const string folder = Out + "/Common"; if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop the game first"); if (!File.Exists("Assets/Base/Hero.fbx")) { Debug.Log("Assets/Base is not there yet: the plain model of the playground has Lin's body"); return; }
        Directory.CreateDirectory(folder); Directory.CreateDirectory(Out + "/Resources"); AssetDatabase.Refresh(); GameObject go = null;
        try
        {
            Vrm.Of = "Assets/Base"; var body = Vrm.Load(folder); Chibi.SizesForBorrowed(); body = Chibi.Make(body, folder);
            go = Body(body, "Common", false, AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(Out + "/Fight.controller")); var hero = go.AddComponent<Hero>(); hero.set = AssetDatabase.LoadAssetAtPath<MoveSet>(Out + "/Moves.asset"); hero.maxHealth = 100; go.SetActive(false);
            PrefabUtility.SaveAsPrefabAsset(go, Out + "/Resources/Common.prefab"); AssetDatabase.SaveAssets(); Debug.Log("The plain body is ready");
        }
        finally { Vrm.Of = null; if (go) UnityEngine.Object.DestroyImmediate(go); }
    }

    /// <summary>The bodies of the Unquiet from Assets/Unquiet (design lead, Design/unquiet/UNQUIET.md), with the moves of the fight that is built already. The game finds each by its name (Arena.Body); while one is missing, that enemy keeps the dark body.</summary>
    [MenuItem("Game/Build the Unquiet")]
    public static void Unquiet()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop the game first"); if (!Directory.Exists("Assets/Unquiet")) { Debug.Log("Assets/Unquiet is not there yet"); return; }
        AssetDatabase.Refresh(); Directory.CreateDirectory(Out + "/Resources");
        foreach (var home in Directory.GetDirectories("Assets/Unquiet").Select(p => p.Replace('\\', '/')).Where(p => File.Exists(p + "/Hero.fbx")))
        {
            string kind = Path.GetFileName(home), folder = Out + "/Unquiet/" + kind; Directory.CreateDirectory(folder); GameObject go = null;
            try
            {
                Vrm.Of = home; var body = Vrm.Load(folder); Chibi.SizesForBorrowed(); body = Chibi.Make(body, folder);
                go = Body(body, "Unquiet " + kind, true, AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(Out + "/Fight.controller")); if (Foe.RankOf(kind) != Foe.Watch.None) Held_(go, kind); if (kind == "highcaptain") go.transform.localScale = Vector3.one * 1.08f; if (kind == "kilnbrute") go.transform.localScale = Vector3.one * 1.32f; var foe = go.AddComponent<Foe>(); foe.set = AssetDatabase.LoadAssetAtPath<MoveSet>(Out + "/Moves.asset"); foe.maxHealth = 110; foe.kind = kind; go.SetActive(false);
                PrefabUtility.SaveAsPrefabAsset(go, Out + "/Resources/Unquiet " + kind + ".prefab"); AssetDatabase.SaveAssets(); Debug.Log("Unquiet " + kind + " is ready");
            }
            finally { Vrm.Of = null; if (go) UnityEngine.Object.DestroyImmediate(go); }
        }
    }

    /// <summary>Gives the weapon in the left hand of a soldier a bone of its own below the hand, so that he can drop it (Dropped.cs). A weapon is all pieces that hang on the hand alone, except the glove: of the pieces round the fist the thickest. The gloves of those who fight from afar hang on the arm as well, so there every such piece is the weapon; an archer has his bow in the right hand. The body stands with its arms spread.</summary>
    static void Held_(GameObject body, string kind)
    {
        var man = body.GetComponentInChildren<Animator>(); bool far = Foe.RankOf(kind) is Foe.Watch.Bow or Foe.Watch.Mage or Foe.Watch.Extra, right = kind is "goldbow" or "silverbow"; var hand = man.GetBoneTransform(right ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand); var fist = hand.position + (hand.position - man.GetBoneTransform(right ? HumanBodyBones.RightLowerArm : HumanBodyBones.LeftLowerArm).position).normalized * .045f; var held = new GameObject(Dropped.Bone).transform; held.SetParent(hand, false); int moved = 0, pieces = 0, stay = 0;
        foreach (var skin in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var mesh = skin.sharedMesh; int h = Array.IndexOf(skin.bones, hand); if (h < 0) continue; var w = mesh.boneWeights; var world = mesh.vertices.Select(skin.transform.TransformPoint).ToArray(); var root = Enumerable.Range(0, w.Length).ToArray(); int Top(int i) { while (root[i] != i) i = root[i] = root[root[i]]; return i; }
            var same = new System.Collections.Generic.Dictionary<Vector3Int, int>(); for (int i = 0; i < w.Length; i++) { var key = Vector3Int.RoundToInt(world[i] * 20000); if (same.TryGetValue(key, out int k)) root[Top(i)] = Top(k); else same[key] = i; }
            var t = mesh.triangles; for (int i = 0; i < t.Length; i += 3) { root[Top(t[i])] = Top(t[i + 1]); root[Top(t[i + 1])] = Top(t[i + 2]); }
            var own = Enumerable.Range(0, w.Length).GroupBy(Top).Where(g => g.All(i => w[i].boneIndex0 == h && w[i].weight0 > .99f)).Select(g => (all: g.ToArray(), high: Round(g.Select(i => world[i])))).ToArray(); if (own.Length == 0) continue; float glove = own.Max(g => g.high); float Round(System.Collections.Generic.IEnumerable<Vector3> v) { var b = new Bounds(v.First(), Vector3.zero); foreach (var p in v) b.Encapsulate(p); return b.Contains(fist) ? b.size.y : 0; }
            foreach (var (all, high) in own) { if (!far && high > glove * .6f) { stay++; continue; }          // the grip goes through the fist as well, and is thin
                pieces++; moved += all.Length; foreach (int i in all) w[i].boneIndex0 = skin.bones.Length; }
            mesh.bindposes = mesh.bindposes.Append(mesh.bindposes[h]).ToArray(); mesh.boneWeights = w; skin.bones = skin.bones.Append(held).ToArray(); EditorUtility.SetDirty(mesh);
        }
        Debug.Log($"Held: {moved} corners in {pieces} pieces can be dropped, {stay} stay on the hand {((far ? pieces > 0 && stay == 0 : pieces is >= 3 and <= 24 && stay == 1) ? "ok" : "WRONG")} {kind}");
    }

    /// <summary>The script symbol that brings Unity's upscaling, and DLSS with it, into the Windows game (Dlss.cs). The phone does not get it.</summary>
    public static void Upscaling()
    {
        var windows = UnityEditor.Build.NamedBuildTarget.Standalone; var has = PlayerSettings.GetScriptingDefineSymbols(windows);
        if (!has.Contains("ENABLE_UPSCALER_FRAMEWORK")) PlayerSettings.SetScriptingDefineSymbols(windows, has == "" ? "ENABLE_UPSCALER_FRAMEWORK" : has + ";ENABLE_UPSCALER_FRAMEWORK");
        AssetDatabase.SaveAssets();
    }

    /// <summary>For the command line: builds the fight and a Windows program to try it.</summary>
    public static void BuildAndPack()
    {
        Build();
        PlayerSettings.defaultScreenWidth = 1280; PlayerSettings.defaultScreenHeight = 592; PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.runInBackground = true; PlayerSettings.resizableWindow = true; Upscaling();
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
                bool loop = state is "idle" or "rest" or "run";
                c.loopTime = loop; c.loopPose = loop;
                c.lockRootRotation = true; c.keepOriginalOrientation = true;      // turns stay visible in the body
                // Seen a little from the front, or the hair hides the face. Facing left is a mirror image, so it fits there too.
                if (state is "dodge" or "win" or "block" || state.StartsWith("hit")) c.rotationOffset = -24;
                c.lockRootHeightY = true; c.heightFromFeet = true;
                c.lockRootPositionXZ = loop && state != "run";                    // travel is left to the game; swaying on the spot stays in the body, or the feet slide. The run may travel in its file: that way is taken out, Runner tells everything from the hips
            }
            im.clipAnimations = list;
            im.SaveAndReimport();
            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview"));
        }
        return null;
    }

    /// <summary>Finds the moment a hand or foot is stretched furthest from the hips.</summary>
    static MoveSet.Move Measure(GameObject hero, string state, AnimationClip clip, (string state, string of, float start, float hit, float end, HumanBodyBones limb)? cut = null)
    {
        var m = new MoveSet.Move { name = state, length = clip.length, limb = HumanBodyBones.RightHand };
        if (state == "run") { m.pace = Pace(hero, clip); var (feet, turn) = Stride.Measure(hero, clip); m.turn = -feet; Debug.Log($"run: feet point {feet:0.0} degrees aside, hips {turn:0.0}"); }
        if (state == "block") m.impact = Guard(hero, clip);
        if (cut == null && !state.StartsWith("hit")) return m;
        var go = (GameObject)UnityEngine.Object.Instantiate(hero);
        try
        {
            var body = go.GetComponent<Animator>();
            body.applyRootMotion = false;
            var limbs = cut is { } only ? new[] { only.limb }
                : state is "hit4" or "hit6"
                ? new[] { HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot }
                : state is "hit7" ? new[] { HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg }        // the knee itself
                : state is "hit5" ? new[] { HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot, HumanBodyBones.LeftHand, HumanBodyBones.RightHand }        // the counter may be a kick or a punch
                : new[] { HumanBodyBones.LeftHand, HumanBodyBones.RightHand };
            var hips = body.GetBoneTransform(HumanBodyBones.Hips);
            float tall = hips.position.y;
            AnimationMode.StartAnimationMode();
            for (float t = cut?.hit ?? clip.length * .08f; t < (cut is { } one ? one.hit + .001f : clip.length * .92f); t += 1 / 60f)          // a cut says when it hits
            {
                AnimationMode.BeginSampling();
                AnimationMode.SampleAnimationClip(go, clip, t);
                AnimationMode.EndSampling();
                foreach (var limb in limbs)
                {
                    var d = body.GetBoneTransform(limb).position - hips.position;
                    if (limb is HumanBodyBones.LeftFoot or HumanBodyBones.RightFoot && d.y < -.52f * tall) continue;   // standing leg
                    if (limb is HumanBodyBones.LeftLowerLeg or HumanBodyBones.RightLowerLeg && d.y < -.15f * tall) continue;
                    d.y = 0;
                    if (d.magnitude > m.reach) { m.reach = d.magnitude; m.impact = t; m.limb = limb; }
                }
            }
            void At(float t) { AnimationMode.BeginSampling(); AnimationMode.SampleAnimationClip(go, clip, t); AnimationMode.EndSampling(); }
            Vector3 Level(Vector3 v) { v.y = 0; return v; }
            // The limb must stretch exactly to the side in the picture, and we must see her chest, not her back.
            if (cut is { } said) { m.impact = said.hit; m.raise = said.start; m.end = said.end; m.limb = said.limb; }
            At(m.impact);
            float aim = Vector3.SignedAngle(Vector3.forward, Level(body.GetBoneTransform(m.limb).position - hips.position), Vector3.up);
            var chest = Vector3.Cross(Level(body.GetBoneTransform(HumanBodyBones.RightUpperArm).position - body.GetBoneTransform(HumanBodyBones.LeftUpperArm).position), Vector3.up);
            float open = Mathf.DeltaAngle(aim, Vector3.SignedAngle(Vector3.forward, chest, Vector3.up));
            m.swap = cut == null && open < 0; m.turn = m.swap ? aim : -aim;          // a cut is never mirrored: front hand and front foot have to stay in front
            if (cut != null) return m;
            // The raised pose: hand or foot closest to its own shoulder or hip in the last moments before the hit.
            bool foot = m.limb is not (HumanBodyBones.LeftHand or HumanBodyBones.RightHand), isLeft = m.limb is HumanBodyBones.LeftFoot or HumanBodyBones.LeftHand or HumanBodyBones.LeftLowerLeg;
            var root = body.GetBoneTransform(foot ? isLeft ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg : isLeft ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
            float least = 9; m.raise = Mathf.Max(0, m.impact - .2f);
            for (float t = Mathf.Max(0, m.impact - .6f); t < m.impact - .08f; t += 1 / 60f)
            {
                At(t); float d = Vector3.Distance(body.GetBoneTransform(m.limb).position, root.position);
                if (d < least) { least = d; m.raise = t; }
            }
            Debug.Log($"{state}: limb points {aim:0} degrees, chest opens {open:0} to us");
        }
        finally { AnimationMode.StopAnimationMode(); UnityEngine.Object.DestroyImmediate(go); }
        if (m.impact <= 0) { m.impact = clip.length * .4f; m.reach = 1; }
        return m;
    }

    /// <summary>The moment she stands tall with both hands in front of the face: this pose is held while blocking.</summary>
    static float Guard(GameObject hero, AnimationClip clip)
    {
        var go = (GameObject)UnityEngine.Object.Instantiate(hero);
        try
        {
            var body = go.GetComponent<Animator>();
            Transform l = body.GetBoneTransform(HumanBodyBones.LeftHand), r = body.GetBoneTransform(HumanBodyBones.RightHand), head = body.GetBoneTransform(HumanBodyBones.Head);
            float best = -9, at = 0;
            AnimationMode.StartAnimationMode();
            for (float t = 0; t < clip.length * .9f; t += 1 / 60f)
            {
                AnimationMode.BeginSampling(); AnimationMode.SampleAnimationClip(go, clip, t); AnimationMode.EndSampling();
                float up = head.position.y * 2 - (Vector3.Distance(l.position, head.position) + Vector3.Distance(r.position, head.position)) / 2;
                if (up > best) { best = up; at = t; }
            }
            Debug.Log($"block: guard is up at {at:0.00}s of {clip.length:0.00}s");
            return at;
        }
        finally { AnimationMode.StopAnimationMode(); UnityEngine.Object.DestroyImmediate(go); }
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
            var at = new Vector3[2, n + 1]; var hips = new Vector3[n + 1];
            AnimationMode.StartAnimationMode();
            for (int i = 0; i <= n; i++)
            {
                AnimationMode.BeginSampling();
                AnimationMode.SampleAnimationClip(go, clip, clip.length * i / n);
                AnimationMode.EndSampling();
                for (int s = 0; s < 2; s++) at[s, i] = toes[s].position; hips[i] = body.GetBoneTransform(HumanBodyBones.Hips).position;
            }
            Stride.Stay(at, hips);
            float low = at.Cast<Vector3>().Min(p => p.y);
            var speeds = (from s in Enumerable.Range(0, 2) from i in Enumerable.Range(0, n)
                          where at[s, i].y < low + .03f && at[s, i + 1].y < low + .03f
                          select (at[s, i].z - at[s, i + 1].z) * n / clip.length).OrderBy(v => v).ToArray();
            return speeds.Length > 0 ? speeds[speeds.Length / 2] : 0;
        }
        finally { AnimationMode.StopAnimationMode(); UnityEngine.Object.DestroyImmediate(go); }
    }

    static void Pipeline()
    {
        const string r = Out + "/Renderer.asset", p = Out + "/Pipeline.asset";
        var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(r);
        if (!data) { data = ScriptableObject.CreateInstance<UniversalRendererData>(); AssetDatabase.CreateAsset(data, r); ResourceReloader.ReloadAllNullIn(data, UniversalRenderPipelineAsset.packagePath); }
        var pipe = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(p);
        if (!pipe) { pipe = UniversalRenderPipelineAsset.Create(data); pipe.msaaSampleCount = 4; AssetDatabase.CreateAsset(pipe, p); }
        if (!data.postProcessData) data.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset");
        data.copyDepthMode = CopyDepthMode.ForcePrepass;                    // the figures read the depth while they are drawn, for the lines inside them
        EditorUtility.SetDirty(data); Fine(data, pipe);
        pipe.supportsCameraDepthTexture = true; pipe.supportsHDR = true; pipe.shadowDistance = 26; EditorUtility.SetDirty(pipe);
        GraphicsSettings.defaultRenderPipeline = pipe;
        int now = QualitySettings.GetQualityLevel();
        for (int i = 0; i < QualitySettings.names.Length; i++) { QualitySettings.SetQualityLevel(i, false); QualitySettings.renderPipeline = pipe; }
        QualitySettings.SetQualityLevel(now, true);
    }

    /// <summary>The second renderer, for the richest level of the picture (Quality): the same one with dark corners where things meet. It has to be there, and switched on, in every build: Unity leaves out what no renderer uses.</summary>
    static void Fine(UniversalRendererData data, UniversalRenderPipelineAsset pipe)
    {
        const string path = Out + "/Renderer fine.asset"; AssetDatabase.DeleteAsset(path);
        var rich = UnityEngine.Object.Instantiate(data); rich.name = "Renderer fine"; AssetDatabase.CreateAsset(rich, path);
        var corners = ScriptableObject.CreateInstance<ScreenSpaceAmbientOcclusion>(); corners.name = "Corners"; AssetDatabase.AddObjectToAsset(corners, rich); AssetDatabase.TryGetGUIDAndLocalFileIdentifier(corners, out _, out long id);
        var c = new SerializedObject(corners); void Set(string name, float to) { var p = c.FindProperty("m_Settings." + name); if (p == null) Debug.LogError("Corner shading has no setting " + name); else if (p.propertyType == SerializedPropertyType.Float) p.floatValue = to; else if (p.propertyType == SerializedPropertyType.Boolean) p.boolValue = to > 0; else p.intValue = (int)to; }
        Set("AfterOpaque", 1); Set("Source", 0); Set("NormalSamples", 2); Set("Intensity", 1.6f); Set("Radius", .28f); Set("Samples", 1); Set("BlurQuality", 0); Set("Falloff", 40); c.ApplyModifiedPropertiesWithoutUndo();          // after the solid things: our own shaders know nothing of it
        var s = new SerializedObject(rich); void Add(string list, Action<SerializedProperty> put) { var l = s.FindProperty(list); l.arraySize = 1; put(l.GetArrayElementAtIndex(0)); }
        Add("m_RendererFeatures", p => p.objectReferenceValue = corners); Add("m_RendererFeatureMap", p => p.longValue = id); s.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(rich);
        var both = new SerializedObject(pipe); var all = both.FindProperty("m_RendererDataList"); all.arraySize = 2; all.GetArrayElementAtIndex(0).objectReferenceValue = data; all.GetArrayElementAtIndex(1).objectReferenceValue = rich; both.FindProperty("m_DefaultRendererIndex").intValue = 0; both.ApplyModifiedPropertiesWithoutUndo();
    }

    /// <summary>Colour grading, glow and dark corners for the whole picture.</summary>
    static VolumeProfile Look()
    {
        const string path = Out + "/Look.asset";
        AssetDatabase.DeleteAsset(path);
        var p = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(p, path);
        var tone = p.Add<Tonemapping>(); tone.mode.Override(TonemappingMode.Neutral);
        var glow = p.Add<Bloom>(); glow.threshold.Override(.95f); glow.intensity.Override(.85f); glow.scatter.Override(.66f); glow.clamp.Override(3); glow.tint.Override(new Color(1, .86f, .74f)); glow.maxIterations.Override(5);
        var grade = p.Add<ColorAdjustments>(); grade.postExposure.Override(.2f); grade.contrast.Override(0); grade.saturation.Override(-5);
        var edge = p.Add<Vignette>(); edge.intensity.Override(.2f); edge.smoothness.Override(.55f); edge.color.Override(new Color(.01f, .01f, .03f));
        foreach (var c in p.components) AssetDatabase.AddObjectToAsset(c, p);
        EditorUtility.SetDirty(p);
        // The upper levels filter the glow finely (Quality). A build keeps only what some profile uses, so this one stands there for it; nothing else needs it.
        const string kept = Out + "/Look kept.asset"; AssetDatabase.DeleteAsset(kept); var fine = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(fine, kept);
        fine.Add<Tonemapping>().mode.Override(TonemappingMode.Neutral); var bloom = fine.Add<Bloom>(); bloom.intensity.Override(.85f); bloom.highQualityFiltering.Override(true); foreach (var c in fine.components) AssetDatabase.AddObjectToAsset(c, fine); EditorUtility.SetDirty(fine);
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
        // Two bodies on one skeleton: "Body" is the chibi one for fights, "Full" the complete grown one for close-ups.
        foreach (var r in go.GetComponentsInChildren<Renderer>(true)) if (r.name == "Full") r.gameObject.SetActive(false);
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
                    m.SetColor("_Shade", skin ? new Color(.80f, .66f, .72f) : foe ? new Color(.30f, .31f, .42f) : new Color(.58f, .57f, .70f));
                    m.SetFloat("_Dense", hair ? .1f : 1); m.SetFloat("_Shine", hair && !foe ? 1 : 0);
                    m.SetColor("_Rim", foe ? new Color(.12f, .8f, .72f, .6f) : new Color(1, .24f, .2f, .85f));
                    m.SetFloat("_Void", foe ? 1 : 0); m.SetColor("_Crack", new Color(.08f, 1.5f, 1.25f));
                    m.SetFloat("_Eye", foe && Regex.IsMatch(old.name, "eye_|eyebase", RegexOptions.IgnoreCase) ? 1 : 0);
                    m.SetFloat("_Cutoff", cut ? .35f : 0); m.SetFloat("_Line", cut || Regex.IsMatch(old.name, "eye|face", RegexOptions.IgnoreCase) ? 0 : hair ? .60f : .45f);
                    m.SetFloat("_Face", Regex.IsMatch(old.name, "face|eye|mouth|cheek", RegexOptions.IgnoreCase) ? 1 : 0);
                });
            }).ToArray();
        var a = go.GetComponent<Animator>();
        a.runtimeAnimatorController = moves; a.applyRootMotion = false; a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        go.AddComponent<Sway>(); go.AddComponent<Cloth>(); go.AddComponent<Mood>(); if (go.GetComponentsInChildren<Transform>().Any(t => t.name == "Spirit_0")) go.AddComponent<SpiritTail>();
        var blob = GameObject.CreatePrimitive(PrimitiveType.Quad);
        UnityEngine.Object.DestroyImmediate(blob.GetComponent<Collider>());
        blob.name = "Shadow"; blob.transform.SetParent(go.transform, false);
        blob.GetComponent<Renderer>().sharedMaterial = Mat("Blob", "Game/Blob", _ => { });
        var w = go.AddComponent<CharacterController>();
        w.height = 1.5f; w.radius = .28f; w.skinWidth = .03f; w.center = new Vector3(0, w.height / 2 + w.skinWidth, 0);   // soles exactly on the ground
        return go;
    }

    /// <summary>A drawn texture of the stage (Tools/floor.py, clouds.py, stage.py).</summary>
    static Texture Layer(string name)
    {
        string path = name.StartsWith("../") ? $"Assets/{name.Substring(3)}.png" : $"Assets/Stage/{name}.png";
        var t = (TextureImporter)AssetImporter.GetAtPath(path);
        var wrap = name is "clouds" or "floor" or "ground" ? TextureWrapMode.Repeat : TextureWrapMode.Mirror;
        if (t.wrapMode != wrap || t.mipmapEnabled != (name is "floor" or "ground" or "stone") || t.npotScale != TextureImporterNPOTScale.None)
        {
            t.textureType = TextureImporterType.Default; t.wrapMode = wrap; t.npotScale = TextureImporterNPOTScale.None; t.maxTextureSize = 4096; t.mipmapEnabled = name is "floor" or "ground" or "stone"; t.filterMode = t.mipmapEnabled ? FilterMode.Trilinear : FilterMode.Bilinear; t.anisoLevel = t.mipmapEnabled ? 6 : 1; t.alphaIsTransparency = false;
            t.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Texture>(path);
    }

    static void Scene(GameObject source, RuntimeAnimatorController moves, MoveSet set)
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        // Only to stand on; the one that is seen belongs to the stage.
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.transform.localScale = Vector3.one * 6;
        UnityEngine.Object.DestroyImmediate(floor.GetComponent<Renderer>());
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional; sun.intensity = 1.2f; sun.color = new Color(.9f, .95f, 1); sun.shadows = LightShadows.None;
        sun.transform.rotation = Quaternion.Euler(48, -35, 0);
        RenderSettings.ambientMode = AmbientMode.Flat; RenderSettings.ambientLight = new Color(.5f, .56f, .7f);
        RenderSettings.fog = false;

        var cam = new GameObject("Camera") { tag = "MainCamera" }.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.Skybox; RenderSettings.skybox = Mat("Sky", "Game/Sky", m => m.SetTexture("_Clouds", Layer("clouds"))); cam.fieldOfView = 42; cam.nearClipPlane = .1f;
        var view = cam.gameObject.AddComponent<UniversalAdditionalCameraData>();
        view.renderPostProcessing = true; view.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        new GameObject("Look").AddComponent<Volume>().sharedProfile = Look();
        cam.gameObject.AddComponent<AudioListener>(); cam.gameObject.AddComponent<FollowCam>();

        Stage.Build(Mat, Layer);
        var hero = Body(source, "Hero", false, moves).AddComponent<Hero>();
        hero.set = set; hero.gameObject.SetActive(false); hero.maxHealth = 100; hero.transform.rotation = Quaternion.LookRotation(Vector3.right);
        var foe = Body(source, "Foe", true, moves).AddComponent<Foe>();
        foe.set = set; foe.maxHealth = 110; foe.transform.position = new Vector3(30, 0, 0); foe.gameObject.SetActive(false);

        var game = new GameObject("Game");
        game.AddComponent<TouchPad>();
        var fx = game.AddComponent<Fx>(); fx.glow = Mat("Glow", "Game/Glow", _ => { }); fx.rock = Mat("Rock", "Game/Rock", _ => { }); fx.cel = Mat("Cel", "Game/Cel", _ => { }); fx.fume = Mat("Smoke", "Game/Smoke", _ => { }); fx.fire = Mat("Fire", "Game/Puff", m => { m.SetFloat("_Heat", 1); m.SetFloat("_Lump", .13f); }); fx.flame = Mat("Fire flame", "Game/Fire", _ => { }); fx.shell = Mat("Barrier", "Game/Shell", _ => { }); fx.molten = Mat("Molten", "Game/Molten", _ => { }); fx.dome = Mat("Dome", "Game/Dome", _ => { }); fx.crack = Mat("Crack", "Game/Crack", _ => { }); fx.soft = Mat("Soft", "Game/Soft", _ => { }); fx.puff = Mat("Puff", "Game/Puff", m => m.SetFloat("_Lump", .05f));
        // The crater of a slam and the dust that rolls away from it.
        fx.crater = Mat("Crater", "Game/Crater", m => { m.SetTexture("_Map", Layer("ground")); m.SetVector("_Size", new Vector4(20, 14, -7, 0)); m.SetFloat("_Write", 0); });          // the same picture and size as the floor in Stage.cs
        fx.surge = Mat("Surge", "Game/Surge", _ => { });
        var weather = game.AddComponent<Weather>(); weather.drops = Mat("Rain", "Game/Rain", _ => { }); weather.bolt = Mat("Bolt", "Game/Bolt", _ => { }); weather.beam = Mat("Beam", "Game/Beam", _ => { });
        var arena = game.AddComponent<Arena>(); arena.foe = foe; arena.hero = hero;
        if (!File.Exists(Faces.Path)) Faces.Sheet();
        Faces.Load(Faces.Path); Faces.Load("Assets/UI/skills.png");          // only the import settings; the Hud finds them through Resources/OldPictures
        var hud = game.AddComponent<Hud>(); hud.icons = Faces.Load("Assets/UI/icons.png"); hud.page = Faces.Load("Assets/UI/page.png"); hud.plates = Mat("Slab", "Game/Slab", _ => { }); hud.heavy = AssetDatabase.LoadAssetAtPath<Font>("Assets/UI/Fonts/Roboto-Bold.ttf"); hud.plain = AssetDatabase.LoadAssetAtPath<Font>("Assets/UI/Fonts/Roboto-Medium.ttf");

        const string path = "Assets/Scenes/Fight.unity";
        EditorSceneManager.SaveScene(scene, path);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
        AssetDatabase.SaveAssets();
    }
}
