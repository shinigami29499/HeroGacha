using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>Lets Claude work in the open editor: it reads one command at a time from Logs/live.txt.</summary>
[InitializeOnLoad]
public static class Live
{
    const string Command = "Logs/live.txt", Answer = "Logs/live-done.txt";
    static double next;
    static EditorWindow game;
    static readonly System.Collections.Generic.List<double> beats = new();
    static double beat;

    static Live()
    {
        EditorApplication.update += Look;
        Application.logMessageReceived += (text, trace, type) =>
        {
            if (type is LogType.Error or LogType.Exception or LogType.Assert) Write("Logs/live-errors.txt", type + ": " + text + "\n" + trace + "\n");
        };
    }

    static readonly Type TextSettings = typeof(EditorWindow).Assembly.GetType("UnityEditor.EditorTextSettings");
    const System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
    static System.Reflection.MethodInfo TextMode => TextSettings.GetMethod("GetEditorTextRenderingMode", Any);

    /// <summary>How Unity draws its own text (SDF is its default, Bitmap is crisper); the same switch as Preferences, General.</summary>
    static void SetTextMode(string mode)
    {
        var set = TextSettings.GetMethod("SetEditorTextRenderingMode", Any);
        var value = Enum.Parse(set.GetParameters()[0].ParameterType, mode);
        set.Invoke(null, new[] { value });
        // Without this Unity forgets the choice at the next code reload.
        EditorPrefs.SetInt("EditorTextRenderingMode", Convert.ToInt32(value));
        UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
    }

    /// <summary>Arranges Unity's panels from Tools/Layouts and keeps the window where the owner put it.</summary>
    static void Layout(string name)
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop the game first");
        var place = EditorGUIUtility.GetMainWindowPosition();
        // Unity's public call may also maximise the window; the inner one can leave the window itself alone.
        var load = typeof(EditorWindow).Assembly.GetType("UnityEditor.WindowLayout").GetMethods(Any).First(m => m.Name == "TryLoadWindowLayout" && m.GetParameters().Length == 5);
        var given = load.GetParameters().Select(q => (object)(q.ParameterType == typeof(string) ? Path.GetFullPath("Tools/Layouts/" + name + ".dwlt") : q.Name is "keepMainWindow" or "logErrorsToConsole")).ToArray();
        if (!(bool)load.Invoke(null, given)) throw new InvalidOperationException("Unity refused the layout");
        if (EditorGUIUtility.GetMainWindowPosition() != place) EditorGUIUtility.SetMainWindowPosition(place);
        Wide();
    }

    /// <summary>Shows the game in the wide shape of a phone.</summary>
    static void Wide()
    {
        var view = Resources.FindObjectsOfTypeAll<EditorWindow>().First(w => w.GetType().Name == "GameView");
        var sizes = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameViewSizes");
        var all = typeof(ScriptableSingleton<>).MakeGenericType(sizes).GetProperty("instance").GetValue(null);
        var group = sizes.GetProperty("currentGroup", Any).GetValue(all);
        var names = (string[])group.GetType().GetMethod("GetDisplayTexts", Any).Invoke(group, null);
        view.GetType().GetProperty("selectedSizeIndex", Any).SetValue(view, Array.FindIndex(names, n => n.StartsWith("16:9")));
        view.Focus();
    }

    const string GlassName = "Hero Gacha phone";
    /// <summary>Shows the game at exactly this size, whatever the panel is, or takes that size out of Unity's list again (0).</summary>
    static void Glass(int wide, int high)
    {
        var editor = typeof(EditorWindow).Assembly; var view = Resources.FindObjectsOfTypeAll<EditorWindow>().First(w => w.GetType().Name == "GameView"); var sizes = editor.GetType("UnityEditor.GameViewSizes"); var all = typeof(ScriptableSingleton<>).MakeGenericType(sizes).GetProperty("instance").GetValue(null); var group = sizes.GetProperty("currentGroup", Any).GetValue(all); var kind = group.GetType();
        int At() => Array.FindIndex((string[])kind.GetMethod("GetDisplayTexts", Any).Invoke(group, null), n => n.StartsWith(GlassName)); int old = At(); if (old >= 0) kind.GetMethod("RemoveCustomSize", Any).Invoke(group, new object[] { old }); if (wide == 0) return;
        var type = editor.GetType("UnityEditor.GameViewSizeType"); var size = Activator.CreateInstance(editor.GetType("UnityEditor.GameViewSize"), Enum.Parse(type, "FixedResolution"), wide, high, GlassName); kind.GetMethod("AddCustomSize", Any).Invoke(group, new[] { size }); view.GetType().GetProperty("selectedSizeIndex", Any).SetValue(view, At()); view.Focus();
    }

    /// <summary>A run without a window (batch mode) has no game view to pick a size from: Unity's own call makes one of exactly this size.</summary>
    static void Sized(uint wide, uint high)
    {
        if (!Application.isBatchMode) { Glass((int)wide, (int)high); return; }
        PlayModeWindow.SetCustomRenderingResolution(wide, high, GlassName);
    }

    static string Beats()
    {
        var b = beats.OrderBy(x => x).ToArray();
        return b.Length == 0 ? "no beats" : $"window update: middle {b[b.Length / 2]:0.0} ms, slow {b[b.Length * 95 / 100]:0.0}, worst {b[^1]:0.0}, in front {UnityEditorInternal.InternalEditorUtility.isApplicationActive}";
    }

    static void Write(string path, string text)
    {
        try { File.AppendAllText(path, text); } catch (IOException) { }
    }

    static void Look()
    {
        // How evenly the window runs: the time between the last 600 updates, shown by "state".
        double time = EditorApplication.timeSinceStartup;
        if (beat > 0) beats.Add((time - beat) * 1000);
        beat = time;
        if (beats.Count > 600) beats.RemoveAt(0);
        if (EditorApplication.isPlaying && !EditorApplication.isPaused && !UnityEditorInternal.InternalEditorUtility.isApplicationActive)
        {
            // Unity rests while its window is behind others; the live test must go on.
            Application.runInBackground = true;
            EditorApplication.QueuePlayerLoopUpdate();
            // Only the game picture: redrawing every panel made the whole window sluggish.
            if (!game) game = Resources.FindObjectsOfTypeAll<EditorWindow>().FirstOrDefault(w => w.GetType().Name == "GameView");
            if (game) game.Repaint();
        }
        if (EditorApplication.timeSinceStartup < next || EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        next = EditorApplication.timeSinceStartup + .5;
        if (!File.Exists(Command)) return;
        string word = File.ReadAllText(Command).Trim();
        File.Delete(Command);
        try
        {
            switch (word)
            {
                case "refresh": AssetDatabase.Refresh(); break;
                case "build": Setup.Build(); break;
                case "healer": Setup.Healer(); break;                 // only the body of Tansy, built anew
                case "lielle": Setup.Assassin(); LielleMoves.OwnBody = true; break;                 // the body of Lielle built anew
                case "isveig": Setup.Frost(); Hero.FrostBody = true; break;                 // the body of Isveig built anew
                case "solenne": Setup.Night(); Hero.NightBody = true; break;                 // the body of Solenne built anew
                case "anselm": Setup.Paladin(); break;                 // the body of Anselm built anew; films show it with the word "anselm"
                case "celestia": Setup.Priestess(); break;                 // the body of Celestia built anew; films show it with the word "celestia"
                case "amarante": Setup.Knight(); Hero.KnightBody = true; break;                 // the body of Amarante built anew
                case "evamor": Setup.Sisters(); Hero.OwnBodies = true; break;                 // the two bodies of Evamor built anew
                case "unquiet": Setup.Unquiet(); break;               // the bodies of the new enemies
                case "common": Setup.Common(); break;                 // only the plain body of the playground
                case "apk": Release.Here(); break;                     // blocks the window for minutes; the usual way is Tools/release.py
                case "play": if (!EditorApplication.isPlaying) SessionState.SetBool(Autopilot.LiveRun, true); EditorApplication.EnterPlaymode(); break;
                case "state": Write(Answer, $"playing {EditorApplication.isPlaying} paused {EditorApplication.isPaused} frame {Time.frameCount} time {Time.time:0.00} hero {(Hero.One ? Hero.One.transform.position.ToString() : "none")} foes {Foe.Left} autopilot {UnityEngine.Object.FindAnyObjectByType<Autopilot>()}\n{Beats()}\n"); break;
                case "demo": case "show": case "combo": case "film": case "touch": case "perf": case "skills": case "holy": case "balance": case string _ when word.StartsWith("touch ") || word.StartsWith("film ") || word.StartsWith("perf "): EditorApplication.isPaused = false; EditorApplication.ExecuteMenuItem("Window/General/Game"); File.WriteAllText("Logs/demo.txt", word); EditorApplication.EnterPlaymode(); break;
                case "faces": Faces.Sheet(); break;
                case string _ when word.StartsWith("place"): SessionState.SetString("place", word.Substring(5).Trim()); break;          // "place lin-village": the next fields are there (Scenery.cs); "place" alone: as in the game
                case "forget": Arena.Forget(0); break;                 // the best round, after tests
                case "bird": Birds.Sheet(); break;
                case "bones": case "bones full": case "bones left": case "bones front": case "bones front full": Bones.Sheet(word); break;
                case "stop": EditorApplication.ExitPlaymode(); break;
                case "glass phone": Sized(2000, 923); break;                 // the game in the shape of the owner's phone; "glass wide" sets it back
                case "glass wide": if (Application.isBatchMode) Sized(1920, 1080); else { Wide(); Glass(0, 0); } break;
                case "quit": Write(Answer, "quit ok\n"); AssetDatabase.SaveAssets(); EditorApplication.Exit(0); return;
                case "window": Write(Answer, $"dark {EditorGUIUtility.isProSkin} scale {EditorGUIUtility.pixelsPerPoint} text {TextMode.Invoke(null, null)} idle {EditorPrefs.GetInt("ApplicationIdleTime", -1)} mode {EditorPrefs.GetInt("InteractionMode", -1)}\n"); break;
                case "layout BigGame": case "layout Old": Layout(word.Substring(7)); break;
                case "text SDF": case "text Bitmap": SetTextMode(word.Substring(5)); break;
                default: throw new ArgumentException("Unknown command " + word);
            }
            Write(Answer, word + " ok\n");
        }
        catch (Exception e) { Write(Answer, word + " failed: " + e + "\n"); }
    }
}
