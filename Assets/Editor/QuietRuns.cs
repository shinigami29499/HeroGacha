using UnityEditor;
using UnityEngine;

/// <summary>Runs that a team starts make no sound. They are the runs without a window (batch mode); an editor that the owner opened keeps its sound.
/// Only the volume of the listener is set. EditorUtility.audioMasterMute would do the same, but Unity keeps it in the settings that all its editors on this PC share, and the owner's editor would then start without sound.</summary>
[InitializeOnLoad]
static class QuietRuns
{
    // The helpers that import files for an open editor run in batch mode too: they play nothing.
    static readonly bool quiet = Application.isBatchMode && !AssetDatabase.IsAssetImportWorkerProcess();

    static QuietRuns()
    {
        if (!quiet) return;
        Hush(); EditorApplication.update += Hush; EditorApplication.playModeStateChanged += Changed;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Hush() { if (quiet && AudioListener.volume != 0) AudioListener.volume = 0; }

    static void Changed(PlayModeStateChange now)
    {
        if (now is PlayModeStateChange.EnteredPlayMode or PlayModeStateChange.ExitingPlayMode) Debug.Log($"quiet run, {(now == PlayModeStateChange.EnteredPlayMode ? "start" : "end")} of play: AudioListener.volume {AudioListener.volume}");
    }
}
