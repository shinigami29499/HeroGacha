using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>How richly the game is drawn: the player's choice out of four levels, 0 the lightest and 3 the richest. The fight gives the same results on every level: nothing here touches the time, the dice or what anybody does.
/// Whoever draws asks Now for what the level holds, and never for the number of the level.</summary>
public static class Quality
{
    /// <summary>What one level holds.</summary>
    public class Rung
    {
        /// <summary>Size of the drawn picture against the screen; samples at the edges of shapes.</summary>
        public float size = 1; public int samples = 4;
        public AntialiasingMode edges = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        /// <summary>How far the glow spreads, and whether it is filtered finely.</summary>
        public int bloom = 5; public bool fine;
        /// <summary>Real shadows of the sun: size of their picture (0: the flat painted ones) and samples for the soft edge.</summary>
        public int shadow, taps;
        /// <summary>How many lights of effects reach the ground, the stones and the bodies.</summary>
        public int glows;
        /// <summary>Stones of the ground stand out and shine; dark corners where things meet; bodies with all their triangles however far away.</summary>
        public bool relief, corners, whole;
        /// <summary>How many sparks, embers and motes there are, against the usual number.</summary>
        public float rich = 1;
        /// <summary>Whether the face bones move on top of the expressions (FaceRig.cs).</summary>
        public bool face = true;
        public bool Real => shadow > 0;
    }

    static readonly Rung[] all =
    {
        new() { size = .72f, samples = 1, edges = AntialiasingMode.FastApproximateAntialiasing, bloom = 3, rich = .6f, face = false },
        new(),
        new() { fine = true, bloom = 6, shadow = 2048, taps = 8, glows = 8, relief = true, whole = true, rich = 1.5f },
        new() { size = 1.5f, fine = true, bloom = 7, shadow = 4096, taps = 16, glows = 16, relief = true, corners = true, whole = true, rich = 2 },
    };

    public const int Count = 4;
    /// <summary>Called after the level has changed, for whatever has to be built anew.</summary>
    public static Action Changed;

    static readonly int Real = Shader.PropertyToID("_Real");
    static UniversalRenderPipelineAsset given, own; static Vector3 sun = new(.66f, .64f, -.39f); static int shown = -1;

    /// <summary>The level this device starts on. No phone has been measured, so phones start on the picture they have always had. Fights that ran too slowly bring it down, see Felt.</summary>
    public static int Suits => Mathf.Max(0, Guess - PlayerPrefs.GetInt("graphics down", 0));
    static int Guess
    {
        get
        {
            int here = SystemInfo.graphicsMemorySize; if (Application.isMobilePlatform) return SystemInfo.systemMemorySize < 3800 ? 0 : 1;
            string name = SystemInfo.graphicsDeviceName; bool built_in = name.Contains("Intel") && !name.Contains("Arc") || name.Contains("Radeon(TM) Graphics") || name.Contains("Vega");
            return built_in || here < 2500 ? 1 : here < 5500 ? 2 : 3;
        }
    }

    /// <summary>The player's choice, or the one that suits the device while nothing is chosen. A new one is saved and shown at once.</summary>
    public static int Level
    {
        get => Mathf.Clamp(Held >= 0 ? Held : PlayerPrefs.GetInt("graphics", Suits), 0, Count - 1);
        set { value = Mathf.Clamp(value, 0, Count - 1); bool other = value != Level; PlayerPrefs.SetInt("graphics", value); PlayerPrefs.Save(); if (other) { Apply(); Changed?.Invoke(); } }
    }

    /// <summary>Only for checks and films: this level is shown, whatever the player has chosen; -1: the player's again.</summary>
    public static int Held { get; private set; } = -1;
    public static void Hold(int level) { Held = level; Apply(); }

    /// <summary>How the camera smooths edges. DLSS does that itself.</summary>
    public static AntialiasingMode Edges => Dlss.On ? AntialiasingMode.None : Now.edges;
    /// <summary>What the level that is shown holds.</summary>
    public static Rung Now => all[shown < 0 ? Level : shown];

    /// <summary>A fight has ended and its middle picture took so many thousandths of a second. While the player has chosen nothing, a level that is too heavy goes down by one; it is seen from the next field on, never in the middle of one.</summary>
    public static void Felt(float middle)
    {
        if (Held >= 0 || PlayerPrefs.HasKey("graphics") || Frames.Held != 0 || Application.isEditor || Suits == 0 || shown != Level) return;
        float whole = 1000f / (Application.targetFrameRate > 0 ? Application.targetFrameRate : 60); if (middle > whole * 1.3f) PlayerPrefs.SetInt("graphics down", PlayerPrefs.GetInt("graphics down", 0) + 1);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { given = own = null; shown = Held = -1; Changed = null; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin() { SceneManager.sceneLoaded -= Loaded; SceneManager.sceneLoaded += Loaded; Application.quitting -= Back; Application.quitting += Back; }
    static void Loaded(Scene s, LoadSceneMode m) { if (m == LoadSceneMode.Single) Apply(); }
    /// <summary>The editor keeps what is set while the game runs, so the pipeline of the project comes back.</summary>
    static void Back() { SceneManager.sceneLoaded -= Loaded; if (given && QualitySettings.renderPipeline == own) QualitySettings.renderPipeline = given; Shader.SetGlobalVector(Real, Vector4.zero); shown = -1; }

    /// <summary>Sets everything a level holds.</summary>
    public static void Apply()
    {
        shown = Level; var r = all[shown];
        // The game changes a copy: the asset itself belongs to the project.
        if (!own) { given = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset; if (!given) return; own = UnityEngine.Object.Instantiate(given); own.name = given.name + " (own)"; own.hideFlags = HideFlags.DontSave; Dlss.Prepare(own); QualitySettings.renderPipeline = own; }
        own.renderScale = r.size > 1 ? Mathf.Clamp(Lines / Mathf.Max(1, Mathf.Min(Screen.width, Screen.height)), 1, r.size) : r.size; own.msaaSampleCount = r.samples; if (r.Real) own.mainLightShadowmapResolution = r.shadow; own.shadowDistance = Far; Dlss.Set(own, given);
        Shader.SetGlobalVector(Real, new Vector4(r.Real ? 1 : 0, r.taps, r.relief ? 1 : 0, Far));

        if (Camera.main is { } cam) { var eye = cam.GetUniversalAdditionalCameraData(); if (cam.cullingMask != 0) eye.antialiasing = Edges; eye.SetRenderer(r.corners && own.rendererDataList.Length > 1 ? 1 : 0); }          // nothing drawn: a page covers the fight, see HudRest
        var volume = UnityEngine.Object.FindAnyObjectByType<Volume>();
        if (volume && volume.profile.TryGet(out Bloom glow)) { glow.maxIterations.Override(r.bloom); glow.highQualityFiltering.Override(r.fine); glow.downscale.Override(shown == 0 ? BloomDownscaleMode.Quarter : BloomDownscaleMode.Half); }
        if (GameObject.Find("Stage") is { } stage) foreach (var part in stage.GetComponentsInChildren<MeshRenderer>(true)) if (part.sharedMaterial && part.sharedMaterial.shader.name == "Game/Stone") part.shadowCastingMode = r.Real ? ShadowCastingMode.On : ShadowCastingMode.Off;
        Turn(sun);
    }
    /// <summary>A picture is drawn larger than the screen only up to so many lines: a screen of 2160 lines is fine enough by itself, and half as much again on it would be too heavy for any device.</summary>
    const float Lines = 2200;
    /// <summary>Metres from the camera up to which there are real shadows.</summary>
    const float Far = 30;

    /// <summary>The sun or moon stands here now (Weather). The light source of the scene only makes the shadows: all light is computed in Light.hlsl.</summary>
    public static void Turn(Vector3 to)
    {
        sun = to; foreach (var l in UnityEngine.Object.FindObjectsByType<Light>()) if (l.type == LightType.Directional) { l.transform.rotation = Quaternion.LookRotation(-to); l.shadows = Now.Real ? LightShadows.Soft : LightShadows.None; l.shadowStrength = 1; }
    }
}
