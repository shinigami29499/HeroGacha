using UnityEngine;

/// <summary>A window that is resized, snapped to a side or given another mode: what was built for the old size is built anew, once the size stands still.</summary>
public partial class Hud
{
    (int wide, int high, FullScreenMode mode) window; float windowWait;

    void Resized()
    {
        if (Application.platform != RuntimePlatform.WindowsPlayer) return;          // the checks change the size of the editor's picture themselves
        var now = (Screen.width, Screen.height, Screen.fullScreenMode);
        if (now != window) { if (window != default) windowWait = .25f; window = now; return; }
        if (windowWait <= 0 || (windowWait -= Time.unscaledDeltaTime) > 0) return;
        Quality.Apply(); BuildAnew(); if (Page is not ("" or "scene" or "result" or "play" or "card")) Open(Page);
    }

    /// <summary>Forgets everything that was built for one size of the glass.</summary>
    void BuildAnew()
    {
        Fitted(fight); homeBuilt = default; built = default; framed = default; settingsBuilt = null; helpBuilt = default; Forget("legend", ref legend); Forget("pause", ref menu); Forget("title", ref title); Forget("end", ref end); tales.Clear();
    }
}
