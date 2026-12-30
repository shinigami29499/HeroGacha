using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>The window of the Windows game (owner, 30 December 2026: "allow .exe game to snap to window. allow change resolution. full screen window, borderless mod"): as a window, borderless or full screen, and its resolution, kept between starts.
/// That the window can be dragged to an edge and resized is a setting of the build (Release.cs). On a phone there is none of this.</summary>
public static class WindowShape
{
    public static bool Offered => Application.platform is RuntimePlatform.WindowsPlayer or RuntimePlatform.WindowsEditor;

    /// <summary>0: a window, 1: borderless, over the whole screen, 2: full screen.</summary>
    static readonly FullScreenMode[] modes = { FullScreenMode.Windowed, FullScreenMode.FullScreenWindow, FullScreenMode.ExclusiveFullScreen };
    public const int Modes = 3;
    public static int Mode => Screen.fullScreenMode switch { FullScreenMode.Windowed => 0, FullScreenMode.ExclusiveFullScreen => 2, _ => 1 };
    public static Vector2Int Size => new(Screen.width, Screen.height);
    static Vector2Int Desk => new(Display.main.systemWidth, Display.main.systemHeight);

    /// <summary>What can be chosen now, the smallest first: the usual sizes of 16:9 that fit the screen and, without a window frame, the screen's own.</summary>
    public static List<Vector2Int> Sizes()
    {
        var desk = Desk; var all = new[] { 720, 900, 1080, 1440 }.Select(h => new Vector2Int(h * 16 / 9, h)).Where(s => s.x <= desk.x && s.y <= desk.y && (Mode != 0 || s.y < desk.y)).ToList();
        if (Mode != 0 && !all.Contains(desk)) all.Add(desk); return all;
    }

    public static void Choose(int mode, Vector2Int size)
    {
        PlayerPrefs.SetInt("window mode", mode); PlayerPrefs.SetInt("window wide", size.x); PlayerPrefs.SetInt("window high", size.y); PlayerPrefs.Save(); Screen.SetResolution(size.x, size.y, modes[mode]);
    }

    /// <summary>Another mode: borderless and full screen begin with the screen's own resolution, a window with one that fits inside it.</summary>
    public static void ChooseMode(int mode)
    {
        if (mode == Mode) return; var desk = Desk; int high = desk.y > 900 ? 900 : 720; Choose(mode, mode == 0 ? new Vector2Int(high * 16 / 9, high) : desk);
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        if (Application.platform != RuntimePlatform.WindowsPlayer || !PlayerPrefs.HasKey("window mode")) return;
        Screen.SetResolution(PlayerPrefs.GetInt("window wide"), PlayerPrefs.GetInt("window high"), modes[Mathf.Clamp(PlayerPrefs.GetInt("window mode"), 0, Modes - 1)]);
    }
}
