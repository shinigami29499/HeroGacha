using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>Builds the game: the Android file and, since the owner asked for it on 28 December 2026, the Windows program. Tools/release.py calls it in a second, clean copy of the project and does the rest: version, signature, note for the phones, the zip.
/// The file made here has only Unity's test signature. No password ever comes near Unity.</summary>
public static class Release
{
    const string Scene = "Assets/Scenes/Fight.unity", Apk = "Build/HeroGacha.apk", Answer = "Build/result.txt", Contents = "Build/contents.txt", Link = "E:/Secrets/HeroGacha/link.txt";
    const string Windows64 = "Build/Windows", Exe = Windows64 + "/Afterquiet.exe", WindowsAnswer = "Build/result-windows.txt", WindowsContents = "Build/contents-windows.txt";
    const int Wide = 1600, High = 900;          // the window on a PC at its first start; Alt+Enter gives the whole screen
    static string answer = Answer;
    // Not ours to hand out, or only for work in the editor.
    static readonly string[] Never = { "Assets/Guest/", "Assets/UnityChan/", "Assets/Editor/", "Packages/com.unity.ai." };

    /// <summary>For the command line: builds the scene anew, then the file, and closes Unity.</summary>
    public static void Batch()
    {
        bool good = false;
        try { good = Make(true); } catch (Exception e) { Debug.LogException(e); Tell("failed: " + e.Message); }
        EditorApplication.Exit(good ? 0 : 1);
    }

    /// <summary>For the command line: the same game for Windows, in a folder that is handed on as a zip. Like the phone it asks for newer versions, at the address written beside it.</summary>
    public static void Windows()
    {
        answer = WindowsAnswer; bool good = false;
        try { good = MakeWindows(); } catch (Exception e) { Debug.LogException(e); Tell("failed: " + e.Message); }
        EditorApplication.Exit(good ? 0 : 1);
    }

    static bool MakeWindows()
    {
        Directory.CreateDirectory("Build"); File.Delete(WindowsAnswer); File.Delete(WindowsContents); if (Directory.Exists(Windows64)) Directory.Delete(Windows64, true);
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64)) return Tell("failed: Windows Build Support is not installed");
        if (File.ReadAllText("Packages/manifest.json").Contains("com.unity.ai.")) return Tell("failed: com.unity.ai packages are in Packages/manifest.json and would come into the game");
        if (!Fresh()) return Tell("failed: the fight could not be built, see the log");
        var bad = Borrowed(); if (bad.Length > 0) return Tell("failed: must not be in the game: " + string.Join(", ", bad));

        var version = File.ReadAllText("version.json"); int build = int.Parse(Regex.Match(version, "\"build\":\\s*(\\d+)").Groups[1].Value); string name = Regex.Match(version, "\"name\":\\s*\"([\\d.]+)\"").Groups[1].Value;
        if (build < 1 || name == "") return Tell("failed: version.json has no version yet");

        // Only for this build. A window of a size that fits most screens, and no waiting for the screen's own rate, or the player's choice of frames would not count.
        var (oldName, oldMode, oldNative, oldWide, oldHigh) = (PlayerSettings.bundleVersion, PlayerSettings.fullScreenMode, PlayerSettings.defaultIsNativeResolution, PlayerSettings.defaultScreenWidth, PlayerSettings.defaultScreenHeight);
        int level = QualitySettings.GetQualityLevel(); var waits = new int[QualitySettings.names.Length];
        try
        {
            PlayerSettings.bundleVersion = name; PlayerSettings.resizableWindow = true; PlayerSettings.fullScreenMode = FullScreenMode.Windowed; PlayerSettings.defaultIsNativeResolution = false; PlayerSettings.defaultScreenWidth = Wide; PlayerSettings.defaultScreenHeight = High;
            for (int i = 0; i < waits.Length; i++) { QualitySettings.SetQualityLevel(i, false); waits[i] = QualitySettings.vSyncCount; QualitySettings.vSyncCount = 0; }
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, locationPathName = Exe, target = BuildTarget.StandaloneWindows64, targetGroup = BuildTargetGroup.Standalone, options = BuildOptions.CompressWithLz4HC });
            if (report.summary.result != BuildResult.Succeeded) return Tell($"failed: {report.summary.result}, {report.summary.totalErrors} errors, see the log");
            List(report, WindowsContents); bad = File.ReadAllLines(WindowsContents).Where(l => Never.Any(n => l.Contains("KB  " + n))).ToArray(); if (bad.Length > 0) return Tell("failed: must not be in the game: " + string.Join(", ", bad));
            // The address of the updates and the number of this build, for Updates.cs. It lies only in the built folder, never in the repository.
            string link = File.Exists(Link) ? File.ReadAllText(Link).Trim() : "";
            if (link.StartsWith("https://")) { Directory.CreateDirectory(Windows64 + "/Afterquiet_Data/StreamingAssets"); File.WriteAllText(Windows64 + "/Afterquiet_Data/StreamingAssets/update.txt", link + "\n" + build + "\n"); }
            else Debug.LogWarning("No address for updates in " + Link + ": this build never asks for a newer one.");
            return Tell($"ok {build} {name} {report.summary.totalTime.TotalSeconds:0}s");
        }
        finally
        {
            for (int i = 0; i < waits.Length; i++) { QualitySettings.SetQualityLevel(i, false); QualitySettings.vSyncCount = waits[i]; }
            QualitySettings.SetQualityLevel(level, true);
            PlayerSettings.bundleVersion = oldName; PlayerSettings.fullScreenMode = oldMode; PlayerSettings.defaultIsNativeResolution = oldNative; PlayerSettings.defaultScreenWidth = oldWide; PlayerSettings.defaultScreenHeight = oldHigh; AssetDatabase.SaveAssets();
        }
    }

    /// <summary>For the open window (Tools/live.sh apk). It cannot be used for anything else meanwhile, and it changes to Android and back.</summary>
    public static void Here()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop the game first");
        var group = EditorUserBuildSettings.selectedBuildTargetGroup; var target = EditorUserBuildSettings.activeBuildTarget;
        try { if (!Make(false)) throw new InvalidOperationException(File.ReadAllText(Answer)); }
        finally { if (EditorUserBuildSettings.activeBuildTarget != target) EditorUserBuildSettings.SwitchActiveBuildTarget(group, target); }
    }

    static bool Make(bool anew)
    {
        Directory.CreateDirectory("Build"); foreach (var f in new[] { Apk, Answer, Contents }) File.Delete(f);
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android, BuildTarget.Android)) return Tell("failed: Android Build Support is not installed");
        if (File.ReadAllText("Packages/manifest.json").Contains("com.unity.ai.")) return Tell("failed: com.unity.ai packages are in Packages/manifest.json and would come into the game");
        if (anew && !Fresh()) return Tell("failed: the fight could not be built, see the log");
        var bad = Borrowed(); if (bad.Length > 0) return Tell("failed: must not be in the game: " + string.Join(", ", bad));

        var version = File.ReadAllText("version.json"); int build = int.Parse(Regex.Match(version, "\"build\":\\s*(\\d+)").Groups[1].Value); string name = Regex.Match(version, "\"name\":\\s*\"([\\d.]+)\"").Groups[1].Value;
        if (build < 1 || name == "") return Tell("failed: version.json has no version yet");

        // Only for this build: version.json stays the one place for the version.
        var (oldName, oldCode, oldKey, oldBundle) = (PlayerSettings.bundleVersion, PlayerSettings.Android.bundleVersionCode, PlayerSettings.Android.useCustomKeystore, EditorUserBuildSettings.buildAppBundle);
        try
        {
            PlayerSettings.bundleVersion = name; PlayerSettings.Android.bundleVersionCode = build; PlayerSettings.Android.useCustomKeystore = false; EditorUserBuildSettings.buildAppBundle = false;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP); PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { Scene }, locationPathName = Apk, target = BuildTarget.Android, targetGroup = BuildTargetGroup.Android, options = BuildOptions.CompressWithLz4HC });
            if (report.summary.result != BuildResult.Succeeded) return Tell($"failed: {report.summary.result}, {report.summary.totalErrors} errors, see the log");
            List(report, Contents); bad = File.ReadAllLines(Contents).Where(l => Never.Any(n => l.Contains("KB  " + n))).ToArray(); if (bad.Length > 0) return Tell("failed: must not be in the game: " + string.Join(", ", bad));
            return Tell($"ok {build} {name} {report.summary.totalTime.TotalSeconds:0}s");
        }
        finally
        {
            PlayerSettings.bundleVersion = oldName; PlayerSettings.Android.bundleVersionCode = oldCode; PlayerSettings.Android.useCustomKeystore = oldKey; EditorUserBuildSettings.buildAppBundle = oldBundle; AssetDatabase.SaveAssets();
        }
    }

    /// <summary>Setup only writes errors to the log, so its last sentence is what counts.</summary>
    static bool Fresh()
    {
        bool done = false; void Hear(string text, string trace, LogType type) => done |= text.StartsWith("Test fight is ready");
        Application.logMessageReceived += Hear; try { Setup.Build(); } finally { Application.logMessageReceived -= Hear; }
        return done;
    }

    /// <summary>Everything the scene and the Resources folders pull in, checked before the long part begins.</summary>
    static string[] Borrowed()
    {
        var roots = AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/") && p.Contains("/Resources/") && !AssetDatabase.IsValidFolder(p)).Append(Scene).ToArray();
        return AssetDatabase.GetDependencies(roots, true).Where(p => !p.EndsWith(".cs") && Never.Any(p.StartsWith)).ToArray();
    }

    /// <summary>What the game consists of, the largest first. Sizes are before packing.</summary>
    static void List(BuildReport report, string file)
    {
        var sizes = new Dictionary<string, ulong>();
        foreach (var pack in report.packedAssets) foreach (var c in pack.contents) { string p = string.IsNullOrEmpty(c.sourceAssetPath) ? "(made by Unity)" : c.sourceAssetPath; sizes[p] = sizes.TryGetValue(p, out var s) ? s + c.packedSize : c.packedSize; }
        File.WriteAllLines(file, sizes.OrderByDescending(x => x.Value).Select(x => $"{x.Value / 1024f,10:0.0} KB  {x.Key}"));
    }

    static bool Tell(string text) { File.WriteAllText(answer, text + "\n"); Debug.Log("RELEASE " + text); return text.StartsWith("ok"); }

    /// <summary>What the update needs in the Android project: its permissions, the provider that shows the file to the installer, the daily look with its notification, and the address of the note.
    /// The address is hard to guess and stays outside the repository; without it the game asks nobody.</summary>
    class Manifest : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 100;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            XNamespace a = "http://schemas.android.com/apk/res/android"; string file = Path.Combine(path, "src/main/AndroidManifest.xml"); var all = XDocument.Load(file); var app = all.Root.Element("application");
            // ACCESS_NETWORK_STATE and RECEIVE_BOOT_COMPLETED: the daily look waits for a connection and stays over a restart of the phone.
            foreach (var p in new[] { "INTERNET", "REQUEST_INSTALL_PACKAGES", "POST_NOTIFICATIONS", "ACCESS_NETWORK_STATE", "RECEIVE_BOOT_COMPLETED" }) { string full = "android.permission." + p; if (!all.Root.Elements("uses-permission").Any(e => (string)e.Attribute(a + "name") == full)) all.Root.Add(new XElement("uses-permission", new XAttribute(a + "name", full))); }
            void Put(string kind, string name, params object[] rest) { app.Elements(kind).Where(e => (string)e.Attribute(a + "name") == name).Remove(); app.Add(new XElement(kind, new XAttribute(a + "name", name), rest)); }
            Put("provider", "com.herogacha.game.UpdateFiles", new XAttribute(a + "authorities", "${applicationId}.updates"), new XAttribute(a + "exported", "false"), new XAttribute(a + "grantUriPermissions", "true"),
                new XElement("meta-data", new XAttribute(a + "name", "android.support.FILE_PROVIDER_PATHS"), new XAttribute(a + "resource", "@xml/update_files")));
            Put("service", "com.herogacha.game.UpdateJob", new XAttribute(a + "permission", "android.permission.BIND_JOB_SERVICE"), new XAttribute(a + "exported", "false"));
            Put("activity", "com.herogacha.game.OpenNews", new XAttribute(a + "exported", "false"), new XAttribute(a + "theme", "@android:style/Theme.NoDisplay"), new XAttribute(a + "excludeFromRecents", "true"), new XAttribute(a + "taskAffinity", ""));
            Put("meta-data", "unityplayer.SkipPermissionsDialog", new XAttribute(a + "value", "true"));          // Unity asks for nothing at the first start; Updates.cs asks later
            string link = File.Exists(Link) ? File.ReadAllText(Link).Trim() : "";
            if (link.StartsWith("https://")) Put("meta-data", "com.herogacha.updates", new XAttribute(a + "value", link)); else Debug.LogWarning("No address for updates in " + Link + ": this build never asks for a newer one.");
            all.Save(file);
            string res = Path.Combine(path, "src/main/res/xml"); Directory.CreateDirectory(res);
            File.WriteAllText(Path.Combine(res, "update_files.xml"), "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<paths xmlns:android=\"http://schemas.android.com/apk/res/android\">\n    <cache-path name=\"updates\" path=\"updates/\" />\n</paths>\n");
            // The provider comes from androidx.core. Unity brings it along with its GameActivity; if that ever changes, the build says so here and not on the phone.
            string gradle = File.ReadAllText(Path.Combine(path, "build.gradle"));
            if (!gradle.Contains("androidx.core") && !gradle.Contains("androidx.appcompat") && !gradle.Contains("androidx.games")) throw new BuildFailedException("androidx.core is missing in unityLibrary/build.gradle, the update needs its FileProvider");
        }
    }
}
