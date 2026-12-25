using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>Lets Claude work in the open editor: it reads one command at a time from Logs/live.txt.</summary>
[InitializeOnLoad]
public static class Live
{
    const string Command = "Logs/live.txt", Answer = "Logs/live-done.txt";
    static double next;

    static Live()
    {
        EditorApplication.update += Look;
        Application.logMessageReceived += (text, trace, type) =>
        {
            if (type is LogType.Error or LogType.Exception or LogType.Assert) Write("Logs/live-errors.txt", type + ": " + text + "\n" + trace + "\n");
        };
    }

    static void Write(string path, string text)
    {
        try { File.AppendAllText(path, text); } catch (IOException) { }
    }

    static void Look()
    {
        if (EditorApplication.isPlaying && !EditorApplication.isPaused && !UnityEditorInternal.InternalEditorUtility.isApplicationActive)
        {
            // Unity rests while its window is behind others; the live test must go on.
            Application.runInBackground = true;
            EditorApplication.QueuePlayerLoopUpdate();
            UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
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
                case "play": EditorApplication.EnterPlaymode(); break;
                case "state": Write(Answer, $"playing {EditorApplication.isPlaying} paused {EditorApplication.isPaused} frame {Time.frameCount} time {Time.time:0.00} hero {(Hero.One ? Hero.One.transform.position.ToString() : "none")} foes {Foe.Left} autopilot {UnityEngine.Object.FindAnyObjectByType<Autopilot>()}\n"); break;
                case "demo": EditorApplication.isPaused = false; EditorApplication.ExecuteMenuItem("Window/General/Game"); File.WriteAllText("Logs/demo.txt", ""); EditorApplication.EnterPlaymode(); break;
                case "stop": EditorApplication.ExitPlaymode(); break;
                default: throw new ArgumentException("Unknown command " + word);
            }
            Write(Answer, word + " ok\n");
        }
        catch (Exception e) { Write(Answer, word + " failed: " + e + "\n"); }
    }
}
