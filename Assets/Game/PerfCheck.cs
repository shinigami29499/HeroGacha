using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>Only for checks (Autopilot, command "perf"): what a picture of the game costs. The same fight with the same seed for 60 s, a crowded field with the heaviest effects, and the pages
/// standing still. Writes Logs/perf.txt and one picture of each scene into Logs/perf. Time runs by 60 pictures a second of the game, so that two runs play the same fight; what a picture costs is
/// taken from the real clock. While it measures it gives out no memory of its own.
/// "weather=Evening|Rain|Thunder|Snow|Night" selects one weather for the run (default Evening). Compare levels within the same weather: lightning can change a fight.
/// Words after "perf": "fight", "crowd", "pages" take only these scenes. "nosmaa", "nopost", "nomsaa", "nohdr" switch this off on the camera for the run, to see what it costs and how the picture
/// looks without it; nothing of it is kept. "where" (editor only): Unity's profiler runs along and the report says for each scene which script or part of the drawing takes the time of the main
/// thread and gives out memory. "evamor": Evamor leads a fixed team of five and in the crowd the ultimates of both sisters are seen in turn; "nospirit": the same without drawing her weapons and skills, so that the difference of the two runs is their cost. "sway": the hair is also moved the old way and the report says how far the two came apart (SwayCheck).
/// "squad8", "squad10": the crowd is the round of the endless fight with that many of the Bright Guard; with "nosquad" the same round without them, so that the difference is what they cost. No enemy falls in these.
/// "round5" (or another number): the crowd is that round of the endless fight, and no enemy falls. "nopack": every enemy comes alone, not in packs of three. "seven": a team of seven.
/// The other figures of a "where" or "sway" run are not to be compared: the profiler and the second count take time themselves.</summary>
public static class PerfCheck
{
    const int Seed = 4711, Rate = 60, Room = 8000, Warm = 90;

    // What is counted, by the names Unity gives them. kind: how it is written.
    enum Kind { Time, Count, Bytes, Size }
    static readonly (string name, Kind kind, string label)[] Stats =
    {
        ("Main Thread", Kind.Time, "main thread, whole"), ("WaitForTargetFPS", Kind.Time, "  of that waiting for the cap"), ("Gfx.WaitForPresentOnGfxThread", Kind.Time, "  of that waiting for the screen or the GPU"),
        ("EditorLoop", Kind.Time, "  of that the editor itself"), ("Render Thread", Kind.Time, "render thread, whole"), ("Gfx.WaitForCommands", Kind.Time, "  of that waiting for work"), ("GPU Frame Time", Kind.Time, "GPU"),
        ("Draw Calls Count", Kind.Count, "draw calls"), ("SetPass Calls Count", Kind.Count, "set-pass calls"), ("Triangles Count", Kind.Count, "triangles"), ("Vertices Count", Kind.Count, "vertices"),
        ("GC Allocated In Frame", Kind.Bytes, "memory given out for a picture"), ("GC.Collect", Kind.Time, "collector"),
        ("Texture Memory", Kind.Size, "textures"), ("Mesh Memory", Kind.Size, "meshes"), ("Render Textures Bytes", Kind.Size, "render textures"), ("Gfx Used Memory", Kind.Size, "graphics, all"), ("GC Used Memory", Kind.Size, "managed, in use"), ("Total Used Memory", Kind.Size, "all")
    };
    const int Main = 0, Cap = 1, Present = 2, Editor = 3, Draws = 7, Vertices = 10;          // places in Stats
    // Series of its own, after those of Unity: the whole picture by the clock, the main thread without any waiting, and what was on the field.
    static readonly (Kind kind, string label)[] Own = { (Kind.Time, "picture, by the clock"), (Kind.Time, "main thread, at work"), (Kind.Count, "fighters"), (Kind.Count, "domes up"), (Kind.Count, "ultimates under way"), (Kind.Count, "heroes burning"), (Kind.Time, "render thread (Unity's own figure)") };

    static readonly ProfilerRecorder[] recorders = new ProfilerRecorder[Stats.Length];
    static float[][] taken;
    static int count;
    static bool where;

    public static IEnumerator Run(string path, string[] only)
    {
        var log = new Diary(path); var words = new HashSet<string>(); foreach (var w in only) foreach (var x in w.Split(' ')) if (x != "") words.Add(x);
        int weather = -1;
        foreach (var word in words)
        {
            const string prefix = "weather=";
            if (!word.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) continue;
            int pick = Array.FindIndex(Weather.Names, name => name.Equals(word.Substring(prefix.Length), StringComparison.OrdinalIgnoreCase));
            if (weather >= 0 || pick < 0) { log.WriteLine($"WRONG: expected one weather name ({string.Join(", ", Weather.Names)}), got {word}"); log.WriteLine("--- end"); yield break; }
            weather = pick;
        }
        if (weather < 0) weather = 0;
        bool all = !words.Contains("fight") && !words.Contains("crowd") && !words.Contains("pages");
        int rate = Time.captureFramerate, best = Arena.Best, sky = Weather.Kind; bool auto = Hero.Auto, plain = Hero.Plain, sisters = words.Contains("evamor"), mixed = Arena.Mixed; float speed = Fx.Speed; var places = Formation.Saved(); var mix = Arena.Mix;
        if (words.Contains("nopack")) Foe.InPacks = false; if (words.Contains("seven")) { Arena.Mix = new[] { Job.Warrior, Job.Knight, Job.Assassin, Job.Mage, Job.Healer, Job.Guard, Job.Frost }; Arena.Mixed = true; }
        int crowd = 0; foreach (var w in words) if (w.StartsWith("round") && int.TryParse(w.Substring(5), out int n_)) crowd = n_;
        if (sisters) { Arena.Mix = new[] { Job.Supporter, Job.Warrior, Job.Assassin, Job.Warrior, Job.Healer }; Arena.Mixed = true; } SpiritDraw.Hidden = words.Contains("nospirit");
        for (int i = 0; i < Quality.Count; i++) if (words.Contains("level" + i)) Quality.Hold(i);          // "level0" to "level3": that level of the picture
        where = words.Contains("where") && Application.isEditor; Open(); taken = new float[Stats.Length + Own.Length][]; for (int i = 0; i < taken.Length; i++) taken[i] = new float[Room];
        UnityEngine.Events.UnityAction<Scene, LoadSceneMode> seed = (_, _) => UnityEngine.Random.InitState(Seed);
        Time.captureFramerate = Rate; yield return null; Formation.Restore(new int[5]); Tell(log, words);
        log.WriteLine($"measurement weather: {Weather.Names[weather]}");
        Sway.Proving = words.Contains("sway"); Sway.Forget();

        if (all || words.Contains("fight"))
        {
            SceneManager.sceneLoaded += seed; Arena.Restart(); yield return null; yield return null; SceneManager.sceneLoaded -= seed;
            Begin(words, 1, weather); for (int i = 0; i < Warm; i++) yield return null;
            yield return Measure(log, "fight", 60 * Rate, null); Mark(log);
            yield return Shot("fight", words);
        }
        lasting = words.Contains("squad8") || words.Contains("squad10") || crowd > 0; if (words.Contains("nosquad")) Foe.Watches = false;
        if (all || words.Contains("crowd"))
        {
            SceneManager.sceneLoaded += seed; Arena.Restart(); yield return null; yield return null; SceneManager.sceneLoaded -= seed;
            Begin(words, crowd > 0 ? crowd : words.Contains("squad8") ? Foe.WatchFrom : words.Contains("squad10") ? Foe.WatchFrom + Foe.WatchEvery : 12, weather); for (int i = 0; i < Warm + 3 * Rate; i++) { Heavy(i); yield return null; }          // until both teams have met
            log.WriteLine($"enemies on the field: {Foe.Left}, place: {(Scenery.Here == "" ? "the court" : Scenery.Here)}"); yield return Measure(log, "crowd with domes, Dragon Flame, cold fire and Sanctuary", 30 * Rate, n => Heavy(Warm + 3 * Rate + n)); Mark(log);
            yield return Shot("crowd", words);
        }
        if (all || words.Contains("pages"))
        {
            SceneManager.sceneLoaded += seed; Arena.Restart(); yield return null; yield return null; SceneManager.sceneLoaded -= seed;
            Begin(words, 1, weather); for (int i = 0; i < Warm + 5 * Rate; i++) yield return null;
            Hud.Open("pause"); yield return Still(log, "pause page, standing still", "pause", words);
            Hud.Open("heroes"); yield return Still(log, "hero page with all heroes", "heroes", words);
            Tap("heroWarrior"); yield return Still(log, "page of one hero", "hero", words);
            Hud.Open("");
        }
        if (Sway.Proving)
        {
            log.WriteLine($"sway, old against new from the same state: largest distance of a drawn end {Sway.Apart * 1000:0.0000} mm, of what a piece remembers {Sway.Remembered * 1000:0.0000} mm, over {Sway.Compared} pieces, {Sway.Over} of them more than 1 mm");
            log.WriteLine($"sway, furthest apart: {Sway.Worst}");
            log.WriteLine($"sway, the old code against itself, start moved by a millionth of a metre: {Sway.SelfOver} of the same pieces more than 1 mm apart, furthest {Sway.SelfApart * 1000:0.0000} mm");
            log.WriteLine($"sway, old against new, the first pieces more than 1 mm apart:\n{Sway.Cases()}"); log.WriteLine($"sway, the job's forms against the engine's: {Sway.Forms()}");
        }
        Sway.Proving = false; Weather.Free(); Memory(log);

        for (int i = 0; i < recorders.Length; i++) if (recorders[i].Valid) recorders[i].Dispose();
        taken = null; lasting = false; Foe.Watches = true; Foe.InPacks = true; SpiritDraw.Hidden = false; if (Quality.Held >= 0) Quality.Hold(-1); Arena.Mix = mix; Arena.Mixed = mixed; Formation.Restore(places); Arena.Forget(best); Hud.SetAuto(auto); Hero.Plain = plain; Fx.Speed = speed; Weather.Set(sky); Time.captureFramerate = rate; Arena.Restart();
        log.WriteLine("--- end");
    }

    /// <summary>Read from Unity's own statistics in the editor: its recorders for these stay at 0 here.</summary>
    static bool Own_(int i) => Application.isEditor && i is Draws or Vertices;

    /// <summary>Finds what Unity can count here. Some names are there only in the editor or only on some graphics drivers.</summary>
    static void Open()
    {
        var there = new List<ProfilerRecorderHandle>(); ProfilerRecorderHandle.GetAvailable(there);
        for (int i = 0; i < Stats.Length; i++) recorders[i] = default;
        foreach (var h in there) { var name = ProfilerRecorderHandle.GetDescription(h).Name; for (int i = 0; i < Stats.Length; i++) if (!recorders[i].Valid && Stats[i].name == name) { recorders[i] = new ProfilerRecorder(h, 1, ProfilerRecorderOptions.Default); recorders[i].Start(); } }
    }

    static void Tell(Diary log, HashSet<string> words)
    {
        var pipe = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset; var cam = Camera.main; var view = cam ? cam.GetComponent<UniversalAdditionalCameraData>() : null;
        log.WriteLine($"perf, {DateTime.Now:yyyy-MM-dd HH:mm}, Unity {Application.unityVersion}, {(Application.isEditor ? "editor" : "player")}, {SystemInfo.graphicsDeviceType}, {SystemInfo.graphicsDeviceName}, {Screen.width} x {Screen.height}");
        log.WriteLine($"quality \"{QualitySettings.names[QualitySettings.GetQualityLevel()]}\", target {Application.targetFrameRate} pictures a second, vSync {QualitySettings.vSyncCount}, window in front {Application.isFocused}");
        if (pipe) log.WriteLine($"MSAA {pipe.msaaSampleCount}, HDR {pipe.supportsHDR}, depth texture {pipe.supportsCameraDepthTexture}, render scale {pipe.renderScale:0.00}, level {Quality.Level}, shadows {(Quality.Now.Real ? pipe.mainLightShadowmapResolution : 0)}; camera post {(view ? view.renderPostProcessing : false)}, anti-aliasing {(view ? view.antialiasing.ToString() : "-")}");
        log.WriteLine($"seed {Seed}, words: {(words.Count == 0 ? "none" : string.Join(" ", words))}");
        var missing = new List<string>(); for (int i = 0; i < Stats.Length; i++) if (!recorders[i].Valid && !Own_(i)) missing.Add(Stats[i].name); if (missing.Count > 0) log.WriteLine("not counted here: " + string.Join(", ", missing));
        log.WriteLine("each line: middle / slowest 5 % begin at / worst");
    }

    /// <summary>After a new start of the scene: the same settings in every run, whatever the player had chosen.</summary>
    static void Begin(HashSet<string> words, int round, int weather)
    {
        Hero.Auto = true; Hero.Plain = false; Fx.Speed = 1; Weather.Set(weather); Weather.Hold(); Arena.Jump(round);
        var cam = Camera.main; if (!cam) return; var view = cam.GetComponent<UniversalAdditionalCameraData>();
        if (words.Contains("nomsaa")) cam.allowMSAA = false; if (words.Contains("nohdr")) cam.allowHDR = false;
        if (view && words.Contains("nosmaa")) view.antialiasing = AntialiasingMode.None; if (view && words.Contains("nopost")) view.renderPostProcessing = false;
    }

    static bool lasting;
    /// <summary>A fixed run of skills, so that the heaviest effects are there again and again: domes, Sanctuary, Dragon Flame, the cold fire of the enemies. Nobody falls.</summary>
    static void Heavy(int n)
    {
        if (lasting && n % 5 == 0) foreach (var f in Fighter.All) if (f is Foe { Alive: true }) { f.maxHealth = 99999; f.Leave(1); }
        const int Turn = 8 * Rate; int at = n % Turn, lin = 0; var team = Hero.Team;
        for (int i = 0; i < team.Count; i++)
        {
            var h = team[i]; if (!h.Alive) { h.Rise(1, false); continue; } if (at % Rate == 0 && h.Health < h.maxHealth * .5f) h.Leave(1);
            if (h.job == Job.Healer) { if (at == 40) { h.Refresh(); h.AskSkill(); } continue; }
            var foe = Nearest(h); if (!foe) { lin++; continue; }
            if (at == 10 + lin * 12) h.Rear(foe);
            if (at == 3 * Rate + lin * 40) { h.Fill(); h.Ask(); }
            if (at == 6 * Rate + lin * 6) h.Ignite(foe, 3, 1);
            lin++;
        }
    }
    static Foe Nearest(Hero h) { Foe best = null; float least = 1e9f; var all = Fighter.All; for (int i = 0; i < all.Count; i++) if (all[i] is Foe { Alive: true } f) { float far = (f.transform.position - h.transform.position).sqrMagnitude; if (far < least) { least = far; best = f; } } return best; }

    /// <summary>So many pictures, each counted; then one line for each thing counted.</summary>
    static IEnumerator Measure(Diary log, string name, int pictures, Action<int> each)
    {
        yield return null; Listen(); count = 0; int collected = GC.CollectionCount(0); long last = Stopwatch.GetTimestamp(), began = last;
        for (int n = 0; n < pictures && count < Room; n++)
        {
            each?.Invoke(n); yield return null; if (where && n % 100 == 99) Gather();
            long now = Stopwatch.GetTimestamp(); Take((float)((now - last) * 1000.0 / Stopwatch.Frequency)); last = now;
        }
        int runs = GC.CollectionCount(0) - collected; double seconds = (Stopwatch.GetTimestamp() - began) / (double)Stopwatch.Frequency;
        log.WriteLine(""); log.WriteLine($"== {name}: {count} pictures in {seconds:0.0} s, {count / seconds:0.0} a second; the collector ran {runs} times");
        for (int i = 0; i < Own.Length; i++) log.WriteLine(Line(Own[i].label, Own[i].kind, Stats.Length + i));
        for (int i = 0; i < Stats.Length; i++) if (recorders[i].Valid || Own_(i)) log.WriteLine(Line(Stats[i].label, Stats[i].kind, i));
        Tell(log);
    }

    static void Take(float wall)
    {
        for (int i = 0; i < Stats.Length; i++) taken[i][count] = !recorders[i].Valid ? 0 : Stats[i].kind == Kind.Time ? recorders[i].LastValue / 1e6f : recorders[i].LastValue;
#if UNITY_EDITOR
        taken[Draws][count] = UnityEditor.UnityStats.drawCalls; taken[Vertices][count] = UnityEditor.UnityStats.vertices;
#endif
        float busy = taken[Main][count] - taken[Cap][count] - taken[Present][count] - taken[Editor][count];
        int domes = 0, casts = 0, burning = 0; var team = Hero.Team; for (int i = 0; i < team.Count; i++) { var h = team[i]; if (h.Guarding) domes++; if (h.Casting) casts++; if (((Fighter)h).Burning) burning++; }
        int o = Stats.Length; taken[o][count] = wall; taken[o + 1][count] = busy; taken[o + 2][count] = Fighter.All.Count; taken[o + 3][count] = domes; taken[o + 4][count] = casts; taken[o + 5][count] = burning;
#if UNITY_EDITOR
        taken[o + 6][count] = UnityEditor.UnityStats.renderTime * 1000;
#endif
        count++;
    }

    /// <summary>Sorts the series: only after the measuring is over.</summary>
    static string Line(string label, Kind kind, int series)
    {
        var all = taken[series]; if (count == 0) return label + ": nothing"; Array.Sort(all, 0, count); double sum = 0; for (int i = 0; i < count; i++) sum += all[i];
        float middle = all[count / 2], slow = all[count * 95 / 100], worst = all[count - 1]; double mean = sum / count;
        return kind switch
        {
            Kind.Time => $"{label,-46} {middle,8:0.00} / {slow,8:0.00} / {worst,8:0.00} ms, mean {mean:0.00}",
            Kind.Bytes => $"{label,-46} {middle,8:0} / {slow,8:0} / {worst,8:0} bytes, mean {mean:0}",
            Kind.Size => $"{label,-46} {middle / 1048576f,8:0.0} / {slow / 1048576f,8:0.0} / {worst / 1048576f,8:0.0} MB",
            _ => $"{label,-46} {middle,8:0} / {slow,8:0} / {worst,8:0}, mean {mean:0.0}"
        };
    }

    // ---------------------------------------------------------------- where it goes (word "where")

#if UNITY_EDITOR
    static readonly Dictionary<string, (double self, double total, double bytes, double calls)> spots = new(); static int heard, frames;
    static Dictionary<string, double> one = new(), worst = new(); static double most;          // memory by place: of the picture at hand, of the one that gave out most

    static void Listen()
    {
        if (!where) return; spots.Clear(); worst.Clear(); most = 0; frames = 0; UnityEditorInternal.ProfilerDriver.profileEditor = false; UnityEditorInternal.ProfilerDriver.ClearAllFrames(); UnityEditorInternal.ProfilerDriver.enabled = true; heard = UnityEditorInternal.ProfilerDriver.lastFrameIndex;
    }

    /// <summary>Takes over the pictures the profiler has kept since the last time. It keeps only some hundred of them.</summary>
    static void Gather()
    {
        int first = Mathf.Max(heard + 1, UnityEditorInternal.ProfilerDriver.firstFrameIndex), last = UnityEditorInternal.ProfilerDriver.lastFrameIndex;
        for (int f = first; f <= last; f++)
        {
            using var view = UnityEditorInternal.ProfilerDriver.GetHierarchyFrameDataView(f, 0, UnityEditor.Profiling.HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, UnityEditor.Profiling.HierarchyFrameDataView.columnSelfTime, false);
            if (view == null || !view.valid) continue; frames++; one.Clear(); Walk(view, view.GetRootItemID(), "", "");
            double all = 0; foreach (var b in one.Values) all += b;
            if (all > most) { most = all; (one, worst) = (worst, one); }
        }
        heard = Mathf.Max(heard, last);
    }

    /// <summary>A place is named by itself and the one it stands in. Memory lies under "GC.Alloc" and counts for the place that asked for it.</summary>
    static void Walk(UnityEditor.Profiling.HierarchyFrameDataView view, int item, string above, string path)
    {
        var below = new List<int>(); view.GetItemChildren(item, below);
        foreach (var id in below)
        {
            var name = view.GetItemName(id); if (name.Contains("PerfCheck") || name.StartsWith("Autopilot")) continue;          // the check itself: its coroutines go by the name of Autopilot, which runs them
            var key = name == "GC.Alloc" ? path : above == "" ? name : above + " > " + name; if (!spots.TryGetValue(key, out var s)) s = default;
            if (name == "GC.Alloc") { double bytes = view.GetItemColumnDataAsFloat(id, UnityEditor.Profiling.HierarchyFrameDataView.columnGcMemory); s.bytes += bytes; spots[key] = s; one[key] = one.GetValueOrDefault(key) + bytes; continue; }
            s.self += view.GetItemColumnDataAsFloat(id, UnityEditor.Profiling.HierarchyFrameDataView.columnSelfTime); s.total += view.GetItemColumnDataAsFloat(id, UnityEditor.Profiling.HierarchyFrameDataView.columnTotalTime);
            s.calls += view.GetItemColumnDataAsFloat(id, UnityEditor.Profiling.HierarchyFrameDataView.columnCalls); spots[key] = s; Walk(view, id, name, key);
        }
    }

    static void Tell(Diary log)
    {
        if (!where) return; Gather(); UnityEditorInternal.ProfilerDriver.enabled = false; if (frames == 0) { log.WriteLine("where: the profiler kept no picture"); return; }
        var list = new List<KeyValuePair<string, (double self, double total, double bytes, double calls)>>(spots);
        log.WriteLine($"-- where the main thread goes, mean of {frames} pictures: own ms, with all below, calls");
        list.Sort((a, b) => b.Value.self.CompareTo(a.Value.self));
        for (int i = 0; i < list.Count && i < 60; i++) { var v = list[i].Value; log.WriteLine($"{v.self / frames,7:0.000} {v.total / frames,7:0.000} {v.calls / frames,7:0.0}  {list[i].Key}"); }
        log.WriteLine("-- who gives out memory: mean bytes a picture");
        list.Sort((a, b) => b.Value.bytes.CompareTo(a.Value.bytes));
        for (int i = 0; i < list.Count && i < 40 && list[i].Value.bytes > 0; i++) log.WriteLine($"{list[i].Value.bytes / frames,9:0}  {list[i].Key}");
        var top = new List<KeyValuePair<string, double>>(worst); top.Sort((a, b) => b.Value.CompareTo(a.Value));
        log.WriteLine($"-- the picture that gave out most, {most:0} bytes: by whom");
        for (int i = 0; i < top.Count && i < 15; i++) log.WriteLine($"{top[i].Value,9:0}  {top[i].Key}");
    }
#else
    static void Listen() { }
    static void Gather() { }
    static void Tell(Diary log) { }
#endif

    /// <summary>Where the fight stands: two runs that played the same fight say the same.</summary>
    static void Mark(Diary log)
    {
        float health = 0; foreach (var f in Fighter.All) health += f.Health;
        log.WriteLine($"same fight if the same: round {Arena.Round}, enemies {Foe.Left} + {Arena.Coming}, fighters {Fighter.All.Count}, health of all {health:0}");
    }

    static IEnumerator Still(Diary log, string name, string file, HashSet<string> words)
    {
        for (int i = 0; i < 2 * Rate || Hud.Fading; i++) yield return null;
        yield return Measure(log, $"{name} (\"{Hud.Page}\")", 10 * Rate, null);
        yield return Shot(file, words);
    }

    static IEnumerator Shot(string name, HashSet<string> words)
    {
        foreach (var w in new[] { "nosmaa", "nopost", "nomsaa", "nohdr" }) if (words.Contains(w)) name += "-" + w;
        ScreenCapture.CaptureScreenshot($"Logs/perf/{name}.png"); yield return null; yield return null;
    }

    static void Tap(string name)
    {
        var e = new PointerEventData(EventSystem.current) { position = Hud.Where(name), pointerId = 1 }; var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(e, hits); if (hits.Count == 0) return;
        var on = ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, e, ExecuteEvents.pointerDownHandler); if (on) ExecuteEvents.Execute(on, e, ExecuteEvents.pointerUpHandler);
    }

    /// <summary>What lies in memory: the biggest textures of the project and every picture that is drawn into.</summary>
    static void Memory(Diary log)
    {
        var sized = new List<(long bytes, string line)>(); long total = 0;
        foreach (var t in Resources.FindObjectsOfTypeAll<Texture>())
        {
            long bytes = UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(t); string where = "";
#if UNITY_EDITOR
            where = UnityEditor.AssetDatabase.GetAssetPath(t); if (where != "" && !where.StartsWith("Assets/")) continue; if (where == "" && t is not RenderTexture) continue;
#endif
            total += bytes; var more = t is RenderTexture r ? $"drawn into, samples {r.antiAliasing}, depth {r.depth}" : $"mips {t.mipmapCount}";
            sized.Add((bytes, $"{bytes / 1048576f,7:0.00} MB  {t.width,5} x {t.height,-5} {t.graphicsFormat,-28} {more}  {t.name}  {where}"));
        }
        sized.Sort((a, b) => b.bytes.CompareTo(a.bytes)); log.WriteLine(""); log.WriteLine($"== textures of the project and drawn pictures in memory: {sized.Count}, {total / 1048576f:0.0} MB; the biggest");
        for (int i = 0; i < sized.Count && i < 40; i++) log.WriteLine(sized[i].line);
    }
}
