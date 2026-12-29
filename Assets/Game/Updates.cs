using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

/// <summary>Tells the player about a newer version of the game and installs it. Only logic and texts: the Hud draws them, and only on its pages, never in the fight.
/// The work is done on the phone's side by Assets/Plugins/Android/Updates.java. It asks at the start and once an hour, and then says nothing unless there is something new;
/// only the player's own question, Check(), is always answered, also without a connection.
/// In the editor a file Logs/update.txt plays a new version: first line its name, then the lines of news; a line "fail" lets the first download fail,
/// a line "offline" lets every question find no connection. Without the file the answer is: up to date.</summary>
public class Updates : MonoBehaviour
{
    /// <summary>None: nothing to say. Offer: there is a new one. Loading, Ready (to install), Failed.</summary>
    public enum Step { None, Offer, Loading, Ready, Failed }
    /// <summary>The answer to a question about a newer version. NotYet: nobody has had one since the start; Checking: the player has asked and waits.</summary>
    public enum Answer { NotYet, Checking, UpToDate, Offline, NewVersion }
    const float Often = 3600;                         // seconds between two questions
    const float Seen = .7f;                           // seconds "Checking" stands at least, so that a tap on the button is seen
    const string Stamp = "update checked";            // when the server last answered, in Unix seconds, kept by the phone
    const string Starts = "update starts";            // how often the game was started, up to the one at which the player is asked about notifications
    const int Later = 3;                              // not at the first start: at this one, on a page
    static Step now; static string fresh = "", trouble = ""; static List<Notes.Note> missed = new(); static long size, loaded; static bool waits, asked, preparing; static float next, look;
    static Updates one; static Answer answer; static int heard, awaited; static float since; static bool news;

    /// <summary>Where the update stands. The notice is shown for everything but None.</summary>
    public static Step Now => now;
    /// <summary>There is a newer version: for a mark on the buttons that lead to it. Also while it loads or waits to be installed.</summary>
    public static bool HasNew => now != Step.None;
    /// <summary>The button "Check for update". Checked is Checking until the answer is there, at least for a moment, then UpToDate, Offline or NewVersion.</summary>
    public static void Check() { if (one) { one.Question(); Permit(); } }          // whoever looks for news may want to hear of them
    /// <summary>The answer to the last question. The quiet questions change it only when the server has answered.</summary>
    public static Answer Checked => answer;
    /// <summary>The answer in words; empty before the first one.</summary>
    public static string CheckLine => answer switch
    {
        Answer.Checking => "Checking...",
        Answer.UpToDate => "You have the newest version",
        Answer.Offline => "No connection",
        Answer.NewVersion => Title,
        _ => "",
    };
    /// <summary>When the server last answered, on this phone's clock; null if never.</summary>
    public static DateTime? LastCheck => long.TryParse(PlayerPrefs.GetString(Stamp, ""), out long s) ? DateTimeOffset.FromUnixTimeSeconds(s).LocalDateTime : null;
    /// <summary>"Last checked today 14:05", "Last checked 27 Dec 14:05"; empty if never.</summary>
    public static string LastCheckLine => LastCheck is { } t ? "Last checked " + (t.Date == DateTime.Today ? "today" : t.ToString("d MMM", CultureInfo.InvariantCulture)) + " " + t.ToString("HH:mm", CultureInfo.InvariantCulture) : "";
    /// <summary>True once after the player has tapped the phone's notification, as soon as the answer is there (or cannot come): open the page "What's new" with Missed, or with all notes if Missed is empty.</summary>
    public static bool TakeNews() { if (!news || answer is Answer.NotYet or Answer.Checking) return false; news = false; return true; }
    /// <summary>For the pause menu: "Version 1.22". The editor has no version of its own, so it shows the newest of the notes.</summary>
    public static string Installed => "Version " + (Application.isEditor && Notes.All.Count > 0 ? Notes.All[0].name : Application.version);
    public static string Title => "New version " + fresh;
    /// <summary>What is new in short: the first one or two lines of the newest version.</summary>
    public static string News { get { if (missed.Count == 0) return ""; var l = missed[0].lines; return string.Join("\n", l.GetRange(0, Mathf.Min(2, l.Count))); } }
    /// <summary>What is new in every version this phone has missed, the newest first.</summary>
    public static IReadOnlyList<Notes.Note> Missed => missed;
    /// <summary>The small line beside the button: size, progress, what to do, or what went wrong.</summary>
    public static string Line => now switch
    {
        Step.Offer => Mega(size) + " MB",
        Step.Loading => preparing ? "Preparing update" : $"{Mega(loaded)} of {Mega(size)} MB",
        Step.Ready => asked ? "Allow installs for Afterquiet" : ComesByItself ? "Ready" : "The game will restart",
        Step.Failed => trouble switch { "space" => "Not enough space", "invalid" => "The file is damaged", "folder" => "The game folder is locked", _ => "No connection" },
        _ => "",
    };
    public static string Button => now switch { Step.Loading => "Loading", Step.Ready => "Install", Step.Failed => "Try again", _ => "Update" };
    /// <summary>How much is loaded, 0 to 1.</summary>
    public static float Share => now == Step.Ready ? 1 : now == Step.Loading && size > 0 ? Mathf.Clamp01((float)loaded / size) : 0;

    /// <summary>The button. It loads, and when that is done and the player stayed on the pages, Android's installer comes by itself.</summary>
    public static void Go()
    {
        if (now is Step.Offer or Step.Failed) { waits = ComesByItself; loaded = 0; now = Step.Loading; look = 0; Load(); }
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
        now = Step.None; fresh = trouble = ""; missed = new(); size = loaded = 0; waits = asked = news = preparing = false; next = look = since = 0; answer = Answer.NotYet; heard = awaited = 0; one = null;          // the editor keeps them from the last run
        if (Application.platform != RuntimePlatform.Android && !Application.isEditor && !Prepared()) return;
        var go = new GameObject("Updates"); DontDestroyOnLoad(go); one = go.AddComponent<Updates>();
        PlayerPrefs.SetInt(Starts, Mathf.Min(PlayerPrefs.GetInt(Starts, 0) + 1, Later + 1)); PlayerPrefs.Save();
        Watch();
    }

    void Question()
    {
        if (answer == Answer.Checking) return; since = Time.realtimeSinceStartup;
        // A download holds the line; what there is to say is known.
        if (now == Step.Loading) { answer = Answer.NewVersion; return; }
        answer = Answer.Checking; awaited = Ask(); look = 0;
    }

    /// <summary>Takes over the answer of a question, the player's or a quiet one.</summary>
    void Listen(float t)
    {
        int got = Answers(); if (got == heard) return;
        bool mine = answer == Answer.Checking; if (mine && (got < awaited || t - since < Seen)) return;
        heard = got; bool reached = Reached(); Read(true);
        if (reached) { PlayerPrefs.SetString(Stamp, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()); PlayerPrefs.Save(); }
        if (reached) answer = HasNew ? Answer.NewVersion : Answer.UpToDate; else if (mine) answer = Answer.Offline;
    }

    void Update()
    {
        float t = Time.realtimeSinceStartup;
        if (t >= next && now != Step.Loading) { next = t + Often; look = t + 1; Ask(); }
        // Whoever goes back into the fight is not disturbed later, not even on the next page: from then on only the button opens the installer.
        if (Hud.Page == "") waits = false;
        // In the fight nobody sees it, so it is looked at seldom.
        if (t < look) return; look = t + (Hud.Page != "" ? .2f : 2);
        // The notification was tapped: ask anew, so that the page shows what is new now.
        if (Tapped()) { news = true; Question(); }
        // Once, on a page of a later start; never in the fight, and not over the title.
        if (Hud.Page is not ("" or "title") && PlayerPrefs.GetInt(Starts, 0) == Later) { PlayerPrefs.SetInt(Starts, Later + 1); PlayerPrefs.Save(); Permit(); }
        Listen(t);
        Read(false);
        if (waits && !asked && now == Step.Ready) Put();
        if (now != Step.Loading && now != Step.Ready) waits = false;
    }

    /// <summary>Back from Android's screen for the permission.</summary>
    void OnApplicationFocus(bool here) { if (here && asked && waits && Hud.Page != "" && now == Step.Ready && Allowed()) Put(); }

#if UNITY_ANDROID && !UNITY_EDITOR
    static AndroidJavaClass java; static AndroidJavaObject screen;
    static AndroidJavaClass Java => java ??= new AndroidJavaClass("com.herogacha.game.Updates");
    static AndroidJavaObject Screen { get { if (screen == null) { using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"); screen = player.GetStatic<AndroidJavaObject>("currentActivity"); } return screen; } }
    const bool ComesByItself = true;                                  // Android's installer asks the player before anything happens
    static bool Prepared() => false;
    static int Ask() => Java.CallStatic<int>("ask", Screen);          // the number of this question
    static int Answers() => Java.CallStatic<int>("answers");          // the number of the last question that has its answer
    static bool Reached() => Java.CallStatic<bool>("reached");        // whether the server gave it
    static bool Tapped() => Java.CallStatic<bool>("tapped");
    static void Permit() => Java.CallStatic("permit", Screen);
    static void Watch() => Java.CallStatic("watch", Screen);
    static void Load() => Java.CallStatic("load", Screen);
    static bool Allowed() => Java.CallStatic<bool>("allowed", Screen);
    static void Allow() => Java.CallStatic("allow", Screen);
    static void Install() => Java.CallStatic("install", Screen);
    static void Read(bool anew)
    {
        var before = now; now = (Step)Java.CallStatic<int>("step"); if (now == Step.Loading) { loaded = Java.CallStatic<long>("loaded"); size = Java.CallStatic<long>("size"); preparing = Java.CallStatic<bool>("preparing"); } if (now == before && !anew) return;          // the size changes if the small update gives way to the whole file
        fresh = Plain(Java.CallStatic<string>("name")); missed = Notes.Read(Java.CallStatic<string>("news")); size = Java.CallStatic<long>("size"); trouble = Java.CallStatic<string>("trouble");
    }
#elif UNITY_STANDALONE_WIN && !UNITY_EDITOR
    const bool ComesByItself = false;          // the game closes for it, so only the player's button starts it
    static WindowsUpdate pc;
    /// <summary>The build wrote the address of the server and its own number beside the game (Release.cs). Without that file it asks nobody.</summary>
    static bool Prepared()
    {
        var file = Path.Combine(Application.streamingAssetsPath, "update.txt"); if (!File.Exists(file)) return false;
        var lines = File.ReadAllLines(file); if (lines.Length < 2 || !lines[0].StartsWith("https://") || !int.TryParse(lines[1], out int build)) return false;
        pc = new WindowsUpdate(lines[0], build, Path.GetDirectoryName(Application.dataPath)); return true;
    }
    static int Ask() => pc.Ask();
    static int Answers() => pc.Answers;
    static bool Reached() => pc.Reached;
    static bool Tapped() => false;
    static void Permit() { }
    static void Watch() { }
    static void Load() => pc.Load();
    static bool Allowed() => true;
    static void Allow() { }
    static void Install() { if (pc.Install()) Application.Quit(); }
    static void Read(bool anew)
    {
        var before = now; now = (Step)pc.Step; if (now == Step.Loading) { loaded = pc.Done; size = pc.Size; preparing = pc.Preparing; } if (now == before && !anew) return;
        fresh = Plain(pc.Name); missed = Notes.Read(pc.News); size = pc.Size; trouble = pc.Trouble;
    }
#else
    const bool ComesByItself = true;
    static bool Prepared() => false;
    static float began = -1; static bool fails, offline; static int asks;
    static int Ask()
    {
        var lines = File.Exists(Play) ? File.ReadAllLines(Play) : new string[0]; fails = Array.IndexOf(lines, "fail") >= 0; offline = Array.IndexOf(lines, "offline") >= 0; lines = Array.FindAll(lines, l => l.Trim() != "" && l != "fail" && l != "offline");
        if (!offline && lines.Length > 0 && now == Step.None) { fresh = Plain(lines[0]); missed = Notes.Read("# 9999 " + fresh + "\n- " + string.Join("\n- ", lines, 1, lines.Length - 1)); size = 96L << 20; now = Step.Offer; }
        return ++asks;
    }
    static int Answers() => asks;
    static bool Reached() => !offline;
    static bool Tapped() => false;
    static void Permit() { }
    static void Watch() { }
    static void Load() => began = Time.realtimeSinceStartup;
    static bool Allowed() => true;
    static void Allow() { }
    static void Install() => Debug.Log("Updates: here Android's installer opens");
    static void Read(bool anew)
    {
        if (now != Step.Loading) return; float s = (Time.realtimeSinceStartup - began) / 5; loaded = (long)(size * Mathf.Clamp01(s));
        if (fails && s > .4f) { fails = false; trouble = "network"; now = Step.Failed; } else if (s >= 1) now = Step.Ready;
    }
#endif
    const string Play = "Logs/update.txt";
    /// <summary>The texts of the Hud read marks in angle brackets.</summary>
    public static string Plain(string s) => (s ?? "").Replace("<", "").Replace(">", "");
}
