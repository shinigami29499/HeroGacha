using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Tells the player about a newer version of the game and installs it. Only logic and texts: the Hud draws them, and only on its pages, never in the fight.
/// The work is done on the phone's side by Assets/Plugins/Android/Updates.java. No connection or no server: nothing is said.
/// In the editor a file Logs/update.txt plays a new version: first line its name, then the lines of news; a line "fail" lets the first download fail.</summary>
public class Updates : MonoBehaviour
{
    /// <summary>None: nothing to say. Offer: there is a new one. Loading, Ready (to install), Failed.</summary>
    public enum Step { None, Offer, Loading, Ready, Failed }
    const float Often = 3600;                         // seconds between two questions
    static Step now; static string fresh = "", trouble = ""; static List<Notes.Note> missed = new(); static long size, loaded; static bool waits, asked; static float next, look;

    /// <summary>Where the update stands. The notice is shown for everything but None.</summary>
    public static Step Now => now;
    /// <summary>For the pause menu: "Version 1.22".</summary>
    public static string Installed => "Version " + Application.version;
    public static string Title => "New version " + fresh;
    /// <summary>What is new in short: the first one or two lines of the newest version.</summary>
    public static string News { get { if (missed.Count == 0) return ""; var l = missed[0].lines; return string.Join("\n", l.GetRange(0, Mathf.Min(2, l.Count))); } }
    /// <summary>What is new in every version this phone has missed, the newest first.</summary>
    public static IReadOnlyList<Notes.Note> Missed => missed;
    /// <summary>The small line beside the button: size, progress, what to do, or what went wrong.</summary>
    public static string Line => now switch
    {
        Step.Offer => Mega(size) + " MB",
        Step.Loading => $"{Mega(loaded)} of {Mega(size)} MB",
        Step.Ready => asked ? "Allow installs for Hero Gacha" : "Ready",
        Step.Failed => trouble switch { "space" => "Not enough space", "invalid" => "The file is damaged", _ => "No connection" },
        _ => "",
    };
    public static string Button => now switch { Step.Loading => "Loading", Step.Ready => "Install", Step.Failed => "Try again", _ => "Update" };
    /// <summary>How much is loaded, 0 to 1.</summary>
    public static float Share => now == Step.Ready ? 1 : now == Step.Loading && size > 0 ? Mathf.Clamp01((float)loaded / size) : 0;

    /// <summary>The button. It loads, and when that is done and the player stayed on the pages, Android's installer comes by itself.</summary>
    public static void Go()
    {
        if (now is Step.Offer or Step.Failed) { waits = true; loaded = 0; now = Step.Loading; look = 0; Load(); }
        else if (now == Step.Ready) Put();
    }

    static void Put()
    {
        waits = false; if (Allowed()) { asked = false; Install(); } else { asked = waits = true; Allow(); }
    }

    static string Mega(long bytes) => Mathf.CeilToInt(bytes / 1048576f).ToString();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        now = Step.None; fresh = trouble = ""; missed = new(); size = loaded = 0; waits = asked = false; next = look = 0;          // the editor keeps them from the last run
        if (Application.platform != RuntimePlatform.Android && !(Application.isEditor && File.Exists(Play))) return;
        var go = new GameObject("Updates"); DontDestroyOnLoad(go); go.AddComponent<Updates>();
    }

    void Update()
    {
        float t = Time.realtimeSinceStartup;
        if (t >= next && now != Step.Loading) { next = t + Often; look = t + 1; Ask(); }
        // Whoever goes back into the fight is not disturbed later, not even on the next page: from then on only the button opens the installer.
        if (Hud.Page == "") waits = false;
        // In the fight nobody sees it, so it is looked at seldom.
        if (t < look) return; look = t + (Hud.Page != "" ? .2f : 2);
        Read();
        if (waits && !asked && now == Step.Ready) Put();
        if (now != Step.Loading && now != Step.Ready) waits = false;
    }

    /// <summary>Back from Android's screen for the permission.</summary>
    void OnApplicationFocus(bool here) { if (here && asked && waits && Hud.Page != "" && now == Step.Ready && Allowed()) Put(); }

#if UNITY_ANDROID && !UNITY_EDITOR
    static AndroidJavaClass java; static AndroidJavaObject screen;
    static AndroidJavaClass Java => java ??= new AndroidJavaClass("com.herogacha.game.Updates");
    static AndroidJavaObject Screen { get { if (screen == null) { using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"); screen = player.GetStatic<AndroidJavaObject>("currentActivity"); } return screen; } }
    static void Ask() => Java.CallStatic("ask", Screen);
    static void Load() => Java.CallStatic("load", Screen);
    static bool Allowed() => Java.CallStatic<bool>("allowed", Screen);
    static void Allow() => Java.CallStatic("allow", Screen);
    static void Install() => Java.CallStatic("install", Screen);
    static void Read()
    {
        var before = now; now = (Step)Java.CallStatic<int>("step"); if (now == Step.Loading) loaded = Java.CallStatic<long>("loaded"); if (now == before) return;
        fresh = Plain(Java.CallStatic<string>("name")); missed = Notes.Read(Java.CallStatic<string>("news")); size = Java.CallStatic<long>("size"); trouble = Java.CallStatic<string>("trouble");
    }
#else
    static float began = -1; static bool fails;
    static void Ask()
    {
        var lines = File.ReadAllLines(Play); fails = Array.IndexOf(lines, "fail") >= 0; lines = Array.FindAll(lines, l => l.Trim() != "" && l != "fail");
        fresh = lines.Length > 0 ? Plain(lines[0]) : "1.23"; missed = Notes.Read("# 9999 " + fresh + "\n- " + string.Join("\n- ", lines, Math.Min(1, lines.Length), Mathf.Max(lines.Length - 1, 0))); size = 96L << 20; now = Step.Offer;
    }
    static void Load() => began = Time.realtimeSinceStartup;
    static bool Allowed() => true;
    static void Allow() { }
    static void Install() => Debug.Log("Updates: here Android's installer opens");
    static void Read()
    {
        if (now != Step.Loading) return; float s = (Time.realtimeSinceStartup - began) / 5; loaded = (long)(size * Mathf.Clamp01(s));
        if (fails && s > .4f) { fails = false; trouble = "network"; now = Step.Failed; } else if (s >= 1) now = Step.Ready;
    }
#endif
    const string Play = "Logs/update.txt";
    /// <summary>The texts of the Hud read marks in angle brackets.</summary>
    public static string Plain(string s) => (s ?? "").Replace("<", "").Replace(">", "");
}
