using UnityEngine;
using UnityEngine.Rendering.Universal;
#if ENABLE_UPSCALER_FRAMEWORK && ENABLE_NVIDIA && UNITY_STANDALONE_WIN
using UnityEngine.NVIDIA;
#endif

/// <summary>NVIDIA DLSS in the Windows game (owner, 30 December 2026: "add dlss for window"): the picture is drawn smaller and the graphics card enlarges it. Offered only where the card can do it; anywhere else nothing changes.
/// The parts for it are in Unity itself. They need ENABLE_UPSCALER_FRAMEWORK among the script symbols of the Windows target (Setup.cs) and the module com.unity.modules.nvidia.</summary>
public static class Dlss
{
    /// <summary>0: off, 1: quality, 2: balanced, 3: performance.</summary>
    public const int Count = 4;
    public static int Chosen { get => Mathf.Clamp(PlayerPrefs.GetInt("dlss", 0), 0, Count - 1); set { PlayerPrefs.SetInt("dlss", value); PlayerPrefs.Save(); Quality.Apply(); } }
    public static bool On => Offered && Chosen > 0;

#if ENABLE_UPSCALER_FRAMEWORK && ENABLE_NVIDIA && UNITY_STANDALONE_WIN
    /// <summary>The parts for DLSS are in this build, whether the card can do it or not.</summary>
    public const bool Built = true;
    static bool? can;
    public static bool Offered => can ??= NVUnityPlugin.IsLoaded() && SystemInfo.graphicsDeviceVendor.ToLowerInvariant().Contains("nvidia") && GraphicsDevice.CreateGraphicsDevice() is { } card && card.IsFeatureAvailable(GraphicsDeviceFeature.DLSS);

    static DLSSOptions options;
    /// <summary>For the game's own copy of the pipeline, before it is used for the first time.</summary>
    public static void Prepare(UniversalRenderPipelineAsset own)
    {
        if (!Offered) return; own.upscalerOptions.RemoveAll(o => o is DLSSOptions); options = ScriptableObject.CreateInstance<DLSSOptions>(); options.upscalerName = DLSSIUpscaler.upscalerName; options.hideFlags = HideFlags.DontSave; own.upscalerOptions.Add(options);
    }
    /// <summary>After the level has been set. With DLSS on it decides the size of the drawn picture itself, and smooth edges by samples do not go with it.</summary>
    public static void Set(UniversalRenderPipelineAsset own, UniversalRenderPipelineAsset given)
    {
        if (!On || !options) { own.upscalerName = given.upscalerName; return; }
        options.dlssQualityMode = Chosen == 1 ? DLSSQuality.MaximumQuality : Chosen == 2 ? DLSSQuality.Balanced : DLSSQuality.MaximumPerformance;
        own.upscalerName = DLSSIUpscaler.upscalerName; own.renderScale = 1; own.msaaSampleCount = 1;
    }
#else
    public const bool Built = false;
    public static bool Offered => false;
    public static void Prepare(UniversalRenderPipelineAsset own) { }
    public static void Set(UniversalRenderPipelineAsset own, UniversalRenderPipelineAsset given) { }
#endif
}
