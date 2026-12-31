using System.Linq;
using System;
using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>Only for checks: started with "-demo folder" the game plays itself, saves pictures and quits.</summary>
public class Autopilot : MonoBehaviour
{
    // The editor keeps statics from the last play: a test that hung in the middle of the mixed team would hand that team to the next one.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() => Arena.Mixed = false;

#if UNITY_EDITOR
    /// <summary>Live.cs sets it when it starts the game itself.</summary>
    public const string LiveRun = "live run";
#endif
    /// <summary>Checks and films must not touch the saved game of the player, nor be changed by it: they get a folder of their own with a new player. This comes before the first scene wakes, so before anything reads the saved file, and before others take the word from Logs/demo.txt.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    static void OwnSave()
    {
        bool check = Array.IndexOf(Environment.GetCommandLineArgs(), "-demo") >= 0;
#if UNITY_EDITOR
        check |= File.Exists("Logs/demo.txt") || UnityEditor.SessionState.GetBool(LiveRun, false); UnityEditor.SessionState.EraseBool(LiveRun);
#endif
        Progress.Apart(check ? Path.GetFullPath(Application.isEditor ? "Logs/check-save" : Path.Combine(Application.temporaryCachePath, "check-save")) : null);
    }

    [RuntimeInitializeOnLoadMethod]
    static void Begin()
    {
        bool show = false, combo = false, touch = false, skills = false, film = false, perf = false; Hero.Plain = false; Hero.Blocks = Hero.Dodges = Hero.Counters = Hero.Deflects = Hero.Slams = Hero.Fires = Hero.Flights = Hero.Calls = 0;      // the editor keeps them from the last run
        var args = Environment.GetCommandLineArgs(); string parts = "";          // what touch is to run: empty, everything
        int i = Array.IndexOf(args, "-demo");
        string folder = i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        if (Application.isEditor && File.Exists("Logs/demo.txt")) { string word = File.ReadAllText("Logs/demo.txt").Trim(); show = word == "show"; combo = word == "combo"; touch = word == "touch" || word.StartsWith("touch "); if (touch) parts = word.Substring(5); skills = word == "skills"; film = word.Split(' ')[0] == "film"; if (film) parts = word.Substring(4); perf = word.Split(' ')[0] == "perf"; if (perf) parts = word.Substring(4); File.Delete("Logs/demo.txt"); folder = show ? "Logs/show" : film ? "Logs/film" : perf ? "Logs/perf" : "Logs/demo"; }
        if (folder == null) return;
        if (!Application.isEditor) AudioListener.volume = 0;          // a build that a check starts makes no sound; in the editor QuietRuns.cs sees to it
        Frames.Held = 60; Frames.Apply();          // the checks count pictures; the player's choice waits and holds again in the next play
        var a = new GameObject("Autopilot").AddComponent<Autopilot>();
        a.folder = folder; a.combo = combo; a.asked = parts.ToLowerInvariant().Split(',').Select(x => x.Trim()).Where(x => x.Length > 0).ToArray();
        DontDestroyOnLoad(a.gameObject);
        Directory.CreateDirectory(folder); a.StartCoroutine(perf ? PerfCheck.Run("Logs/perf.txt", a.asked) : film ? FilmCheck.Run(folder, a.asked) : skills ? a.Skills() : touch ? a.Touch() : show ? a.Show() : a.Run());
    }

#if UNITY_EDITOR
    static int Triangles => UnityEditor.UnityStats.triangles; static int Draws => UnityEditor.UnityStats.drawCalls;
#else
    const int Triangles = 0, Draws = 0;
#endif
    string folder, said;
    int shots, turn, until, single;
    bool combo;                                // combo: she only attacks, to see the plain chain
    readonly System.Collections.Generic.Dictionary<string, float> sunk = new();

    /// <summary>Every attack once to the right and once to the left, without enemies, each picture cut out around her.</summary>
    IEnumerator Show()
    {
        Directory.CreateDirectory(folder);
        foreach (var old in Directory.GetFiles(folder, "*.png")) File.Delete(old);
        Time.captureFramerate = 60;
        var end = new WaitForEndOfFrame();
        yield return null;
        FindAnyObjectByType<Arena>().StopAllCoroutines();
        foreach (var f in FindObjectsByType<Foe>(FindObjectsSortMode.None)) f.gameObject.SetActive(false);
        var hero = Hero.One; Hero.Plain = true; foreach (var h in Hero.Team) if (h != hero) Destroy(h.gameObject);
        for (int d = 0; d < 8; d++)                   // running in all eight directions
        {
            TouchPad.Demo = new Vector2(Mathf.Cos(d * Mathf.PI / 4), Mathf.Sin(d * Mathf.PI / 4));
            for (int f = 0; f < 27; f++) { yield return null; if (f is 16 or 21 or 26) yield return Cut($"run-{d}-{f}"); }
        }
        for (int side = 0; side < 2; side++)          // the left side is the mirror image: fewer pictures
            for (int n = -1; n < (side == 0 ? 11 : 3); n++)
            {
                TouchPad.Demo = Vector2.right * (side == 0 ? 1 : -1);
                for (int f = 0; f < (n < 0 ? 34 : 14); f++) yield return null;
                if (n < 0) { yield return Cut($"{side}-run"); }
                TouchPad.Demo = Vector2.zero;
                for (int f = 0; f < (n < 0 ? 40 : 22); f++) yield return null;
                if (n < 0) { yield return Cut($"{side}-idle"); continue; }
                hero.Show(n);
                for (int f = 0; f < (n == 5 ? 78 : 48); f++) { yield return null; if (f % 3 == 0 && (side == 0 || f is 3 or 15 or 24)) yield return Cut($"{side}-{n}-{f:00}"); }
            }
        Time.captureFramerate = 0;
        File.WriteAllText(folder + "/done.txt", "");

        IEnumerator Cut(string name)
        {
            yield return end;
            var cam = Camera.main; var at = cam.WorldToScreenPoint(hero.transform.position + Vector3.up * .7f);
            int h = (int)(Screen.height * .52f), x = Mathf.Clamp((int)at.x - h / 2, 0, Screen.width - h), y = Mathf.Clamp((int)at.y - h / 2, 0, Screen.height - h);
            var t = new Texture2D(h, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(x, y, h, h), 0, 0);
            File.WriteAllBytes($"{folder}/{name}.png", t.EncodeToPNG()); Destroy(t);
        }
    }

    // touch in parts: "touch status,flinches" runs these two, "touch" everything. Every part sets up its own fight. "watch" adds the lines of the watchers,
    // which look on during the whole run (hits, bodies, crowd, locks, run, dome, guard); in a partial run they only know what ran.
    static readonly string[] Parts = { "skills of a hero", "status", "bottom row", "flinches", "ember", "slam", "ground", "way back", "dodge", "leap", "text", "hits", "marks", "buttons and menus", "camera drag", "late rounds", "teams", "columns", "celeste", "playground", "light hit", "music", "pages", "places" };
    static readonly string[] Mixes = { "afar", "firm", "dome", "ball", "daze", "reactions", "areas", "run", "lin", "cyclone" };          // they need the mixed team, which is set up for them
    string[] asked = Array.Empty<string>();
    bool Wanted(string name) => asked.Length == 0 || Array.IndexOf(asked, name) >= 0;
    static void Watchers(StringWriter into) { HitCheck.Tell(into); BodyCheck.Tell(into); CrowdCheck.Tell(into); LockCheck.Tell(into); RunCheck.Tell(into); DomeCheck.Tell(into); LinCheck.Tell(into); }

    /// <summary>Touches the buttons like a finger would, then lets the endless fight run quickly until the team falls.</summary>
    IEnumerator Touch()
    {
        Directory.CreateDirectory(folder); HitCheck.Begin(); StartCoroutine(BodyCheck.Watch()); StartCoroutine(CrowdCheck.Watch()); StartCoroutine(LockCheck.Watch()); StartCoroutine(RunCheck.Watch()); StartCoroutine(DomeCheck.Watch()); StartCoroutine(LinCheck.Watch()); var log = new Diary(folder + "/progress.txt"); int before = Arena.Best; bool auto = Hero.Auto; float speed = Fx.Speed; Time.captureFramerate = 60; for (int i = 0; i < 90; i++) yield return null;
        string At(string name)
        {
            var e = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current) { position = Hud.Where(name), pointerId = 1 }; var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
            UnityEngine.EventSystems.EventSystem.current.RaycastAll(e, hits); if (hits.Count == 0) return name + ": nothing there"; var on = UnityEngine.EventSystems.ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, e, UnityEngine.EventSystems.ExecuteEvents.pointerDownHandler); if (on) { UnityEngine.EventSystems.ExecuteEvents.Execute(on, e, UnityEngine.EventSystems.ExecuteEvents.pointerUpHandler); if (on) UnityEngine.EventSystems.ExecuteEvents.Execute(on, e, UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler); } return name + (on && on.GetComponent<Tap>() ? ": ok" : ": no button");
        }
        IEnumerator Shot(string name) { yield return null; yield return null; while (Hud.Fading) yield return null; ScreenCapture.CaptureScreenshot(folder + "/" + name + ".png"); yield return null; yield return null; }
        // The ring under the finger: does it come, also while the time stands, does it go again, and does the button below it still react? The finger itself is not simulated: Press is what a real touch calls.
        IEnumerator Taps(string shot, Vector2 at, string button, Func<bool> state)
        {
            string when = $"tap {shot}, {(Fx.Paused ? "paused" : "in the fight")}, time scale {Time.timeScale}"; int i; for (i = 0; i < 120 && Touches.Alive > 0; i++) yield return null;
            Touches.Press(at); bool shown = Touches.Alive == 1; for (i = 0; i < 120 && Touches.Youngest is >= 0 and < .4f; i++) yield return null; float share = Touches.Youngest; ScreenCapture.CaptureScreenshot(folder + "/" + shot + ".png"); yield return null; yield return null;
            for (i = 0; i < 120 && Touches.Alive > 0; i++) yield return null; log.WriteLine($"{when}: shown {(shown ? "ok" : "WRONG")}, picture at {share * 100:0} % of it {(share is >= .4f and < .8f ? "ok" : "WRONG")}, gone again {(Touches.Alive == 0 ? "ok" : "WRONG")}");
            bool was = state(); Touches.Press(Hud.Where(button)); yield return null; yield return null; string hit = At(button); bool turned = state() != was; At(button); yield return null; log.WriteLine($"{when}: button below the ring, {hit}, reacts {(turned && state() == was ? "ok" : "WRONG")}");
            for (i = 0; i < 20; i++) Touches.Press(at + Vector2.right * i); int most = Touches.Alive; for (i = 0; i < 120 && Touches.Alive > 0; i++) yield return null; log.WriteLine($"{when}: 20 touches at once draw {most} rings {(most is > 0 and <= Touches.Most ? "ok" : "WRONG")}");
        }
        // Before the menus are checked: everybody stands and is healthy. If the team has lost, the box covers all buttons, so the fight begins again. Ends on the wanted page.
        IEnumerator Sure(string what, string page)
        {
            bool box = Hud.Page == "end"; int lost = Arena.Round, i;
            if (box || Hero.Beaten) { string how = box ? At("again") : "restart"; if (how != "again: ok") { Fx.Paused = false; Arena.Restart(); } yield return null; for (i = 0; i < 300 && (Hud.Page == "end" || Hero.Team.Count == 0 || Hero.Beaten); i++) yield return null; for (i = 0; i < 60; i++) yield return null; log.WriteLine($"before {what}: the team had lost in round {lost}, box {(box ? "open" : "not open yet")}, fight begun again ({how})"); }
            int raised = 0; foreach (var h in Hero.Team) { if (!h.Alive) { h.Rise(1, false); raised++; } h.Leave(1); } if (Hud.Page != page) Hud.Open(page); while (Hud.Fading) yield return null; yield return null;
            bool good = Hud.Page == page && !Hero.Beaten; if (raised > 0 || !good) log.WriteLine($"before {what}: raised {raised}, page \"{Hud.Page}\" {(good ? "ok" : Hud.Page == "end" ? "the box \"Defeated\" is open, the menu checks after this do not count WRONG" : "WRONG")}");
        }
        // The large pictures of the hero page: there each time it is open, given back in between. Begins and ends in the pause menu.
        IEnumerator Pictures()
        {
            for (int i = 1; i < 3; i++)
            {
                At("heroes"); yield return null; At("heroWarrior"); yield return null; yield return null; var open = Hud.Larges(); At("back"); yield return null; At("back"); yield return null; while (Hud.Fading) yield return null; yield return null; var shut = Hud.Larges();
                log.WriteLine($"hero page, opened again {i}: {open.drawn} of {open.all} large pictures drawn {(open.all == 5 && open.drawn == 5 ? "ok" : "WRONG")}; closed: {shut.empty} of {shut.all} given back {(shut.all == 5 && shut.empty == 5 ? "ok" : "WRONG")}; in memory {open.loaded} open, {shut.loaded} closed");
            }
        }
        // Every part has a longest time (CheckPart): one that hangs does not take the rest with it.
        IEnumerator Part(string name, IEnumerator body, float seconds = 300) => Wanted(name) ? CheckPart.Run(this, log, name, body, seconds) : Enumerable.Empty<object>().GetEnumerator();
        string s; var places = Formation.Saved(); Hero.Auto = false; Fx.Speed = 1;
        var unknown = asked.Where(x => x != "watch" && !Parts.Contains(x) && !Mixes.Contains(x)).ToArray(); string only = string.Join(", ", asked.Except(unknown));
        if (unknown.Length > 0) log.WriteLine($"touch: WRONG, there is no part \"{string.Join("\", \"", unknown)}\". Parts: {string.Join(", ", Parts)}; with the mixed team: {string.Join(", ", Mixes)}; and watch");
        if (asked.Length > 0) log.WriteLine($"touch: PARTIAL RUN, only: {(only == "" ? "nothing" : only)}. Everything else is not checked.");
        yield return Part("skills of a hero", First()); yield return Part("status", Status(log, Shot)); yield return Part("bottom row", RowCheck.Run(log, Shot)); yield return Part("flinches", Flinches(log, Shot)); yield return Part("ember", Embers(log, Shot));
        yield return Part("slam", Slams(log)); yield return Part("ground", GroundCheck.Run(log, Shot, Busy), 420); yield return Part("way back", BodyCheck.Run(log)); yield return Part("dodge", DodgeCheck.Run(log, n => ScreenCapture.CaptureScreenshot(folder + "/" + n + ".png"), Busy), 420); yield return Part("leap", Leap(log), 420); yield return Part("text", Prints(log, Shot), 420); yield return Part("hits", HitCheck.Run(log, folder, Mean, () => Draws, InPicture), 420); yield return Part("marks", Traces(log), 420);
        yield return Part("buttons and menus", Menus(), 1200); yield return Part("camera drag", CamCheck.Run(log, Shot)); yield return Part("late rounds", Late());
        yield return Part("teams", Teams(log, At)); Normal(); if (Wanted("columns") || Mixes.Any(Wanted)) yield return CheckPart.Run(this, log, "columns", Columns(log, At, Shot, before), 3000); Normal(); yield return Part("pages", Hud.Edges(log, At, Shot), 900); yield return Part("celeste", HolyCheck.Run(log, Shot), 420); yield return Part("playground", PlayCheck.Run(log), 1500); yield return Part("light hit", LightCheck.Run(log), 420); yield return Part("music", MusicCheck.Run(log), 300); if (Wanted("places")) yield return Part("places", SceneryCheck.Run(log, Shot), 1500);
        if (asked.Length > 0) { Watchers(Wanted("watch") ? log : new StringWriter()); Arena.Forget(before); Hud.SetAuto(auto); Fx.Speed = speed; log.WriteLine($"touch: end of a PARTIAL RUN, only: {(only == "" ? "nothing" : only)}"); }
        Time.captureFramerate = 0; File.WriteAllText(folder + "/log.txt", log.ToString()); log.Note("--- end");
        void Normal() { if (!Arena.Mixed) return; Arena.Mixed = false; Formation.Restore(places); Arena.Forget(before); Arena.Restart(); }          // only if the part before gave up with the mixed team
        IEnumerator First()
        {
        var third = Hero.Team[2]; s = At("face2"); yield return null; log.WriteLine($"{s}, leader {Hero.One.name}");
        while (Foe.Left < 2) yield return null; third.Ignite(FindAnyObjectByType<Foe>(), .4f, 170); for (int i = 0; i < 30; i++) yield return null; log.WriteLine($"burnt down to {third.Health:0}");
        while (third.Wait > 0 || third.Guarding) yield return null; s = At("skill2"); yield return null; log.WriteLine($"{s}, must do nothing: guard {third.Guarding}"); for (int i = 0; i < 260 && !third.Guarding; i++) { third.Hurt(FindAnyObjectByType<Foe>(), new Fighter.Strike { damage = 1, push = 1 }, third.transform.position + Vector3.up * .7f); yield return null; }
        for (int i = 0; i < 24; i++) yield return null; log.WriteLine($"triggered by a blow, guard {third.Guarding}, wait {third.Wait:0.0}"); yield return Shot("dome");
        s = At("great2"); yield return null; yield return null; log.WriteLine($"{s} without mana, calls {Hero.Calls}"); while (third.Guarding) yield return null; for (int i = 0; i < 26; i++) yield return null; yield return Shot("heal"); for (int i = 0; i < 26; i++) yield return null; yield return Shot("heal2"); log.WriteLine($"after the dome {third.Health:0}"); third.Fill(); yield return null; At("great2"); for (int i = 0; i < 40; i++) yield return null; log.WriteLine($"with mana: caller {(Hero.Caller ? Hero.Caller.name : "none")}, calls {Hero.Calls}, mana {third.Power * 100:0}"); yield return Shot("ultimate");
        }
        IEnumerator Menus()
        {
        yield return Sure("the buttons", ""); yield return Taps("tap0", new Vector2(Screen.width * .5f, Screen.height * .56f), "auto", () => Hero.Auto);
        s = At("speed"); yield return null; log.WriteLine($"{s} {Fx.Speed}"); s = At("auto"); yield return null; log.WriteLine($"{s} {Hero.Auto}");
        yield return Sure("the menu", ""); s = At("pause"); yield return Shot("pause"); float held = Time.time; for (int i = 0; i < 10; i++) yield return null; log.WriteLine($"{s} {Fx.Paused}, time stands {Mathf.Approximately(held, Time.time)}"); At("settings"); yield return null; while (Hud.Fading) yield return null; At("setgroup1"); yield return null; while (Hud.Fading) yield return null; for (int i = 0; i < 30; i++) yield return null; yield return Taps("tap1", Hud.Where("shake"), "shake", () => FollowCam.Shaking);
        bool shook = FollowCam.Shaking; s = At("shake"); yield return null; log.WriteLine($"{s}, shaking {shook} to {FollowCam.Shaking}"); At("shake"); yield return null; At("setgroup0"); yield return null; At("setback"); yield return null; while (Hud.Fading) yield return null; int sky = Weather.Kind; for (int k = 0; k < 5; k++) { yield return Sure("weather " + k, "pause"); At("weather"); yield return null; yield return null; if (k == 0) yield return Shot("pause-weathers"); s = At("weather" + k); yield return null; log.WriteLine($"{s}, weather {Weather.Names[Weather.Kind]}"); if (k == 2) yield return Shot("pause-storm"); At("resume"); for (int i = 0; i < 78; i++) { if (i == 24 && k == 2) Weather.Thunder(); yield return null; } yield return Shot("weather" + k); At("pause"); yield return null; }
        Weather.Set(sky); yield return Sure("the hero pages", "pause"); s = At("heroes"); yield return Shot("heroes"); log.WriteLine(s); s = At("back"); yield return null; log.WriteLine(s); yield return Pictures(); yield return BookCheck.Run(log, At, Shot, Mean); s = At("resume"); yield return null; yield return null; log.WriteLine($"{s}, paused {Fx.Paused}, time scale {Time.timeScale}");
        }
        IEnumerator Late()
        {
        Hero.Auto = true; Fx.Speed = 2; int round = 0; var low = new System.Collections.Generic.Dictionary<Hero, float>(); float start = Time.realtimeSinceStartup, healed = 0; Time.captureFramerate = 30; foreach (var h in Hero.Team) h.Got += v => healed += v;
        var fell = new System.Collections.Generic.Dictionary<Fighter, (float when, Vector3 at)>(); float dragged = 0; int bodies = 0;          // how far a dead body still moves once it has come to rest
        float farSum = 0, nearSum = 0; int farN = 0, nearN = 0;          // how far throwers and the others stay from the nearest hero
        int own = Weather.Kind; Weather.Set(2);          // under lightning, the hardest weather
        // Who does nothing for too long? stuck: a blow that never ends; idle: stands still, unhurt, with every opponent out of reach. Short pauses in between, as a player makes them.
        var busy = new System.Collections.Generic.Dictionary<Fighter, (float when, Vector3 at)>(); var swing = new System.Collections.Generic.Dictionary<Fighter, float>(); int stuck = 0, idles = 0, pauses = 0, tick = 0; var watch = new Footwork();
        while (!Hero.Beaten && Time.realtimeSinceStartup - start < 26)
        {
            if (++tick % 45 == 0) { bool was = Fx.Paused; Fx.Paused = true; pauses++; yield return null; yield return null; yield return null; Fx.Paused = was; yield return null; watch.Skip(); }
            watch.Look(log);
            foreach (var x in Fighter.All)
            {
                if (!x.Alive) continue; if (!x.Striking || x is Hero { Casting: true }) swing[x] = Time.time; else if (swing.TryGetValue(x, out var since) && Time.time - since > 4) { stuck++; log.WriteLine($"STUCK in a blow: {x.name} {x.Showing} at {Time.time:0.0}"); swing[x] = Time.time + 999; }
                float gap = 99; foreach (var y in Fighter.All) if (y.Alive && y is Hero != x is Hero) gap = Mathf.Min(gap, (y.transform.position - x.transform.position).magnitude);
                if (!Judged.It(x) || gap > 90 || gap < 3.4f || x.Stunned || x.Striking || !busy.TryGetValue(x, out var b) || (x.transform.position - b.at).magnitude > .4f) busy[x] = (Time.time, x.transform.position); else if (Time.time - b.when > 3) { idles++; log.WriteLine($"IDLE: {x.name} {x.Showing} at {Time.time:0.0}, place {x.transform.position.x:0.0} {x.transform.position.z:0.0}, nearest opponent {gap:0.0} m, {(x is Foe { Thrower: true } ? "a thrower" : "no thrower")}, after {Footwork.Name(Footwork.Target(x))}{(Footwork.Target(x) is { } goal ? $" {(goal.transform.position - x.transform.position).magnitude:0.0} m away" : "")}"); busy[x] = (Time.time, x.transform.position); }
            }
            foreach (var x in Fighter.All)
            {
                if (!x.Alive) { if (!fell.TryGetValue(x, out var v)) fell[x] = (Time.time + 1.5f, Vector3.positiveInfinity); else if (Time.time > v.when) { var p = x.transform.position; p.y = 0; if (float.IsInfinity(v.at.x)) { fell[x] = (v.when, p); bodies++; } else dragged = Mathf.Max(dragged, (p - v.at).magnitude); } }
                if (x is not Foe f || !f.Alive || Mathf.Abs(f.transform.position.x) > Fighter.Edge) continue; float d = 99; foreach (var h in Hero.Team) if (h.Alive) d = Mathf.Min(d, (h.transform.position - f.transform.position).magnitude); if (d > 9) continue;
                if (f.Thrower) { farSum += d; farN++; } else { nearSum += d; nearN++; }
            }
            if (Arena.Round != round) { round = Arena.Round; if (round == 3) Arena.Jump(late); log.WriteLine($"round {round} at {Time.time:0} s, lowest {Hero.Team.ConvertAll(h => low.TryGetValue(h, out var v) ? v : 130).ConvertAll(v => v.ToString("0")).Aggregate((a, b) => a + " " + b)}: " + string.Join(" ", Hero.Team.ConvertAll(h => $"{h.Health:0}")) + $", calls {Hero.Calls} blocks {Hero.Blocks} dodges {Hero.Dodges} counters {Hero.Counters} healed {healed:0}"); }
            if (Arena.Round != round) low.Clear(); foreach (var h in Hero.Team) low[h] = Mathf.Min(low.TryGetValue(h, out var v) ? v : 999, h.Health); yield return null;
        }
        log.WriteLine($"stuck in a blow {stuck}, standing idle {idles}, after {pauses} pauses"); watch.Tell(log); log.WriteLine($"fallen bodies {bodies}, dragged at most {dragged:0.00} m"); Weather.Set(own); log.WriteLine($"lightning {Weather.Strikes}, enemies hit {Weather.Hits}, heroes hit {Weather.Burnt}"); log.WriteLine($"throwers stay {farSum / Mathf.Max(1, farN):0.0} m away, the others {nearSum / Mathf.Max(1, nearN):0.0} m"); log.WriteLine($"end: round {Arena.Round}, beaten {Hero.Beaten}, {Time.time:0} s of play"); Arena.Forget(before); Hud.SetAuto(auto); Fx.Speed = speed; Time.captureFramerate = 0;
        if (Hero.Beaten) { for (float t = 0; t < 2.6f; t += Time.unscaledDeltaTime) yield return null; yield return Shot("end");
            // The way home from the defeat, by the back key; nothing opens over the home screen after it. Then once more by hand to the box, whose other button starts anew.
            Hud.Back(); for (float t = 0; t < 2.6f; t += Time.unscaledDeltaTime) yield return null; log.WriteLine($"defeated, back: page {Hud.Page} {(Hud.Page == "home" ? "ok" : "WRONG")}"); Hud.Open("end"); while (Hud.Fading) yield return null; yield return null;
            s = At("endhome"); for (float t = 0; t < 1; t += Time.unscaledDeltaTime) yield return null; log.WriteLine($"defeated, {s}: page {Hud.Page} {(Hud.Page == "home" ? "ok" : "WRONG")}"); Hud.Open("end"); while (Hud.Fading) yield return null; yield return null;
            s = At("again"); yield return null; yield return null; yield return null; log.WriteLine($"{s}, round {Arena.Round}, heroes {Hero.Team.Count}, alive {!Hero.Beaten}"); }
        }
    }
    const int late = 12;

    /// <summary>Takes the screen into photo and gives its mean brightness 0..255. Only after WaitForEndOfFrame.</summary>
    static float Mean(Texture2D photo)
    {
        photo.ReadPixels(new Rect(0, 0, photo.width, photo.height), 0, 0); var px = photo.GetPixelData<byte>(0); float sum = 0; int n = 0, wide = px.Length / photo.height; for (int y = 4; y < photo.height; y += 9) for (int x = 4 + y % 7; x < photo.width; x += 9) { int i = y * wide + x * 3; sum += .3f * px[i] + .59f * px[i + 1] + .11f * px[i + 2]; n++; } return sum / n;
    }

    /// <summary>What spells and weather leave on the floor: a lightning, a giant fist and a dome, each at its place and gone in time; the ring after the dome; the dome in snow; the limit for all marks. About 15 s of play.</summary>
    IEnumerator Traces(StringWriter log)
    {
        bool plain = Hero.Plain; int sky = Weather.Kind; Hero.Plain = true; Hero hero = null; yield return Busy(); for (int i = 0; i < 90 && !hero; i++) { bool Free(Hero h) => h && h.Alive && !h.Casting && !h.Guarding; hero = Free(Hero.One) ? Hero.One : i > 45 ? Hero.Team.Find(Free) : null; yield return null; }
        if (!hero) { log.WriteLine("marks: nobody was free for it"); Hero.Plain = plain; yield break; }
        static string Say(bool ok) => ok ? "ok" : "WRONG"; static float Away(Vector3 a, Vector3 b) { a.y = b.y = 0; return (a - b).magnitude; }
        var end = new WaitForEndOfFrame(); var photo = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); float last = -1, worst = 0, dark = 999, bright = 0; string worstAt = "-", part = ""; int before = Draws, most = 0, shots = 0;
        IEnumerator Step(string picture = null)
        {
            foreach (var h in Hero.Team) if (h.Alive) h.Leave(1); yield return null; most = Mathf.Max(most, Draws); yield return end; float mean = Mean(photo); dark = Mathf.Min(dark, mean); bright = Mathf.Max(bright, mean); if (last > 0 && Mathf.Abs(mean / last - 1) > worst) { worst = Mathf.Abs(mean / last - 1); worstAt = part; } last = mean;
            if (picture != null) { shots++; File.WriteAllBytes($"{folder}/{picture}.png", photo.EncodeToPNG()); }
        }
        IEnumerator Pass(float seconds) { for (float from = Time.time; Time.time - from < seconds;) yield return Step(); }
        IEnumerator Sky(int k) { Weather.Set(k); yield return null; yield return null; last = -1; }          // changing the weather in the menu may change the picture at once

        // How well a place can be seen: 0 outside the picture or under the cards, else how far the next fighter (not: herself) is away, at most 2.5 m.
        static float Seen(Vector3 at, Fighter self = null) { var v = Camera.main.WorldToViewportPoint(at); if (v.x < .18f || v.x > .82f || v.y < .38f || v.y > .78f) return 0; float room = 2.5f; foreach (var f in Fighter.All) if (f && f != self) room = Mathf.Min(room, Away(f.transform.position, at)); return room + .01f; }
        Hero Best() { Hero best = null; float most_ = -1; foreach (var h in Hero.Team) if (h.Alive && !h.Casting && !h.Guarding && Seen(h.transform.position, h) is var s && s > most_) { most_ = s; best = h; } return best; }

        // Lightning, and a second later the fist, in the storm. No crater may be open, or the hole would find no room.
        yield return Sky(2); part = "lightning"; Crater.Shut(); for (float from = Time.time; Time.time - from < 1.5f && Crater.Seen > 0;) yield return Step();
        Vector3 goal = hero.transform.position; float open_ = -1; for (int i = 0; i < 77; i++) { var p = new Vector3(hero.transform.position.x + (i % 11 - 5) * .8f, 0, -1.8f + i / 11 * .7f); float s = Seen(p) - .05f * Away(p, hero.transform.position); if (s > open_ && Mathf.Abs(p.x) < Fighter.Edge) { open_ = s; goal = p; } }
        int round = Arena.Round, old = Marks.Newest(Marks.Kind.Bolt); Weather.Thunder(goal); int bolt = 0; for (float from = Time.time; Time.time - from < 3 && bolt == 0;) { yield return Step(); if (Marks.Newest(Marks.Kind.Bolt) is var now and not 0 && now != old) bolt = now; }
        if (!Marks.Find(bolt, out var struck)) log.WriteLine("marks: WRONG, the lightning left nothing");
        else
        {
            float born = Time.time, gone = -1, fistBorn = -1, fistGone = -1; bool hole = Crater.At(struck); int fist = 0, step = 0; Vector3 aim = default, dent = default; float place = Away(struck, Weather.Struck);
            while (Time.time - born < 7 && (gone < 0 || fistGone < 0))
            {
                float t = Time.time - born; string picture = null;
                if (step == 0 && t > .12f) { step++; picture = "mark0"; } else if (step == 1 && t >= 1) { step++; picture = "mark1"; part = "fist"; var from = hero.transform.position; var way = Vector3.zero; foreach (var w in new[] { 3.2f, -3.2f, 5.5f, -5.5f }) { way = Vector3.right * w; if (Mathf.Abs(from.x + w) < Fighter.Edge - 1 && Away(from + way, struck) > 1.8f) break; } aim = from + way; Fx.Fist(from + Vector3.up * .78f, way, .4f); }
                else if (step == 2 && fist != 0 && Time.time - fistBorn > .3f) { step++; picture = "mark2"; }
                yield return Step(picture); if (gone < 0 && !Marks.Find(bolt, out _)) gone = Time.time - born;
                if (step >= 2 && fist == 0) { int k = Marks.Newest(Marks.Kind.Cracks); if (Marks.Find(k, out var at) && Away(at, aim) < .9f) { fist = k; dent = at; fistBorn = Time.time; } else if (t > 2.6f) break; }
                if (fist != 0 && fistGone < 0 && !Marks.Find(fist, out _)) fistGone = Time.time - fistBorn;
            }
            bool same = Arena.Round == round; string early = same ? "" : ", a new round began and closed them early";
            log.WriteLine($"marks: lightning {place:0.00} m from where it struck {Say(place < .05f)}, with a hole {(hole ? "ok" : Crater.Big > 0 ? "not checked, somebody slammed there" : "WRONG")}, seen for {gone:0.00} s {Say(gone is > 0 and < 5 && (gone > 3 || !same))}{early}");
            log.WriteLine(fist == 0 ? "marks: WRONG, the giant fist left nothing" : $"marks: giant fist {Away(dent, aim):0.00} m from its end {Say(Away(dent, aim) < .9f)}, seen for {fistGone:0.00} s {Say(fistGone is > 0 and < 4.5f)}{early}");
        }

        // The dome and what it leaves, in the evening.
        yield return Sky(0); part = "after the storm"; yield return Pass(.5f); part = "dome"; hero = Best(); for (float from = Time.time; !hero && Time.time - from < 5; hero = Best()) yield return Step();          // the one who stands most alone, so that the ground around her can be seen
        if (hero)
        {
            int circles = Domefire.Seen, rings = Domefire.Left; Fx.Shield(hero, 1.5f); yield return Pass(.95f); float off = Domefire.Off(hero.transform.position); Fx.Block(hero.transform.position + hero.transform.forward * .9f + Vector3.up * .7f, hero.transform.forward, true, hero); yield return Pass(.08f); yield return Step("mark3");
            for (float from = Time.time; Time.time - from < 4 && Domefire.Left <= rings;) yield return Step(); bool left = Domefire.Left > rings; float began = Time.time, stayed = -1; part = "ring"; yield return Pass(.35f); yield return Step("mark4"); while (Time.time - began < 4 && stayed < 0) { yield return Step(); if (Domefire.Seen <= circles) stayed = Time.time - began; }
            log.WriteLine($"marks: circle of the dome {off:0.00} m from her feet {Say(off < .1f)}, leaves a ring {Say(left)}, seen for {stayed:0.00} s {Say(stayed is > 0 and < 2.6f)}");
            yield return Sky(3); part = "snow"; hero = Best(); for (float from = Time.time; !hero && Time.time - from < 5; hero = Best()) yield return Step(); if (hero) { Fx.Shield(hero, 1.2f); yield return Pass(1.05f); yield return Step("mark5"); }
        }

        // More than there is room for. Big craters must stay.
        part = "limit"; var mid = hero ? hero.transform.position : Vector3.zero; for (int i = 0; i < 3; i++) { Crater.Dig(new Vector3(mid.x + (i - 1) * 3.2f, 0, mid.z), 1, 1); yield return Step(); } int big = Crater.Big, peak = 0, kept = 9; var made = new System.Collections.Generic.List<int>();
        for (int i = 0; i < 26; i++) { made.Add(Marks.Put(i % 3 == 0 ? Marks.Kind.Cracks : Marks.Kind.Scorch, new Vector3(mid.x - 5 + i % 13 * .8f, 0, i < 13 ? 2.4f : -1.8f), i % 3 == 0 ? .5f : .25f)); if (i % 6 == 5) Crater.Dig(new Vector3(mid.x - 4 + i * .3f, 0, 3.4f), .55f, 2); yield return Step(); peak = Mathf.Max(peak, Marks.Open); kept = Mathf.Min(kept, Crater.Big); }
        int craters = Crater.Open; Marks.Shut(); Crater.Shut(); yield return Pass(Crater.Early + .1f); int still = made.FindAll(k => Marks.Find(k, out _)).Count;
        log.WriteLine($"marks: at most {peak} open {Say(peak <= Marks.Most && peak > 6)}, craters {craters} {Say(craters <= Crater.Most)}, big ones {big} before and at least {kept} during it {Say(kept >= big)}, {still} left after all were closed {Say(still == 0)}");
        log.WriteLine($"marks: greatest change of brightness between two pictures {worst * 100:0.0} % ({worstAt}) {Say(worst <= .08f && dark > 8)}, mean brightness {dark:0} to {bright:0} of 255 {(dark > 8 ? "ok" : "WRONG, the picture is black")}, pictures {shots} of 6 {Say(shots == 6)}, draws {before} before, at most {most}");
        Destroy(photo); Hero.Plain = plain; Weather.Set(sky);
    }

    static bool InPicture(Fighter f) { var v = Camera.main.WorldToViewportPoint(f.transform.position + Vector3.up); return v.z > 0 && v.x > .05f && v.x < .95f && v.y > .1f && v.y < .95f; }

    /// <summary>Waits for a fight that will last for some seconds more: a new round closes all craters and marks.</summary>
    static IEnumerator Busy() { for (float from = Time.time; Time.time - from < 25 && !Hero.Beaten && (!Arena.Fighting || Foe.Left + Arena.Coming < 6 || Foe.Left < 2);) yield return null; }

    /// <summary>One slam of a hero with its crater: pictures, how long the hole stays, how much the brightness changes from one picture to the next; then five holes at once.</summary>
    IEnumerator Slams(StringWriter log)
    {
        bool plain = Hero.Plain; int sky = Weather.Kind; Hero.Plain = true; Hero hero = null; Weather.Set(0); yield return Busy();          // evening: no lightning in between
        for (int i = 0; i < 90 && !hero; i++) { bool Free(Hero h) => h && h.job == Job.Warrior && h.Alive && !h.Casting && !h.Guarding && !h.Safe && !h.Stunned; hero = Free(Hero.One) ? Hero.One : i > 45 ? Hero.Team.Find(Free) : null; yield return null; }
        if (!hero) { log.WriteLine("slam: nobody was free for it"); Hero.Plain = plain; Weather.Set(sky); yield break; }
        var end = new WaitForEndOfFrame(); var photo = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        // Picture and measure come from the same copy of the screen, taken as in Show. ScreenCapture into a texture and ScreenCapture into a file disturbed each other: all pictures were black.
        int round = Arena.Round, before = Hero.Slams, holes = Crater.Seen, shown = 0, drawn = Draws, most = 0; float[] when = { 0, .15f, .6f, 2 }; float hit = -1, dug = -1, life = -1, last = -1, worst = 0, at = 0, dark = 999, bright = 0, shut = -1; Vector3 hole = default; bool again = false;
        void Start_() { round = Arena.Round; before = Hero.Slams; holes = Crater.Seen; shown = 0; hit = dug = shut = life = last = -1; hero.Show(5); }
        Start_();
        for (int f = 0; f < 480 && life < 0; f++)
        {
            // A new round has closed the crater before its time: once more, in the new fight.
            if (!again && Arena.Round != round) { again = true; yield return Busy(); if (hero && hero.Alive) { Start_(); f = 0; } }
            yield return null; float now = Time.time; if (hit < 0 && Hero.Slams > before) hit = now; if (hit < 0 && f > 200) break;
            if (hit < 0) holes = Crater.Seen; else if (dug < 0 && (Crater.At(hole = hero.transform.position + hero.Aim * .5f) || Crater.Seen > holes)) dug = now; if (dug >= 0 && shut < 0 && !Crater.At(hole)) shut = now; if (shut >= 0 && now - shut > Crater.Close) life = now - dug; if (hit >= 0 && now - hit > 1 && dug < 0) break;          // old holes may close while she winds up, so not their number counts but the place
            most = Mathf.Max(most, Draws); yield return end; float mean = Mean(photo); dark = Mathf.Min(dark, mean); bright = Mathf.Max(bright, mean); if (life >= 0) File.WriteAllBytes(folder + "/slam4.png", photo.EncodeToPNG()); else if (hit >= 0 && shown < when.Length && now - hit >= when[shown] - .001f) File.WriteAllBytes($"{folder}/slam{shown++}.png", photo.EncodeToPNG()); if (hit >= 0 && last > 0 && Mathf.Abs(mean / last - 1) > worst) { worst = Mathf.Abs(mean / last - 1); at = now - hit; } last = mean;
        }
        Destroy(photo);
        if (hit < 0) log.WriteLine("slam: WRONG, it never landed"); else if (dug < 0) log.WriteLine($"slam: WRONG, no crater at {hole}, {Crater.Seen} holes in all, {holes} before. Has the scene been built since Crater.shader came?");
        else log.WriteLine($"slam: crater open for {life:0.00} s of play {(life is > 3 and < 5 ? "ok" : Arena.Round != round ? "closed early by a new round" : Hero.Slams > before + 1 ? "closed early by another slam, not judged" : "WRONG")}, greatest change of brightness between two pictures {worst * 100:0.0} % at {at:0.00} s {(worst <= .08f && dark > 8 ? "ok" : "WRONG")}, mean brightness {dark:0} to {bright:0} of 255 {(dark > 8 ? "ok" : "WRONG, the picture is black")}, pictures {shown} of {when.Length} {(shown == when.Length ? "ok" : "WRONG")}, draws {drawn} before, at most {most}, triangles of hole and stones {Crater.Cost.ground} + {Crater.Cost.stones}");
        if (dug >= 0)
        {
            // Five holes side by side, dug directly: five heroes would need far longer.
            var mid = hero.transform.position; int peak = 0; for (int i = 0; i < 5; i++) { Crater.Dig(new Vector3(mid.x + (i - 2) * 2.4f, 0, mid.z), 1, 1); yield return null; peak = Mathf.Max(peak, Crater.Open); } int open = Crater.Open, seen = Crater.Seen; int fight = Arena.Round, struck = Hero.Slams, waited = 0; for (; waited < 50 || waited < 260 && Crater.Seen != Crater.Most && Arena.Round == fight; waited++) yield return null;          // somebody who slams meanwhile digs one more: then it takes longer until the oldest has closed
            log.WriteLine($"slam: after five holes {open} stay open, at most {peak} {(open == Crater.Most && peak <= Crater.Most ? "ok" : "WRONG")}, {seen} still seen while the oldest closes, {Crater.Seen} later {(Crater.Seen == Crater.Most ? "ok" : Arena.Round != fight ? "not judged, a new round closed them" : "WRONG")} (after {waited} pictures, {Hero.Slams - struck} slams meanwhile)"); Crater.Shut();
        }
        Hero.Plain = plain; Weather.Set(sky);
    }

    /// <summary>Dragon Flame from far off, from close by, and with nobody in reach: how far she leaps, where she lands, whom she hits, whether anything slides or jumps. Pictures of the far one. About 12 s.</summary>
    IEnumerator Leap(StringWriter log)
    {
        static string Say(bool ok) => ok ? "ok" : "WRONG"; static float Gap(Vector3 a, Vector3 b) { a.y = b.y = 0; return (a - b).magnitude; }
        bool plain = Hero.Plain, auto = Hero.Auto; int sky = Weather.Kind; Hero.Plain = true; Hero.Auto = false; Weather.Set(0);
        foreach (string way in new[] { "far", "near", "out of reach" })
        {
            string said = "not tried, nobody was free for it";
            for (int n = 0; n < 4 && said[0] == 'n'; n++)
            {
                yield return Busy(); Hero hero = null; for (int i = 0; i < 240 && !hero; i++) { bool Free(Hero h) => h && h.job == Job.Warrior && h.Alive && !h.Casting && !h.Safe && !h.Stunned && !h.Carried && !h.Firm; hero = Free(Hero.One) ? Hero.One : i > 60 ? Hero.Team.Find(Free) : null; if (!hero) yield return null; } if (!hero) break;
                Foe nearest = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x && Mathf.Abs(x.transform.position.x) < Fighter.Edge && (!nearest || x.transform.position.x < nearest.transform.position.x)) nearest = x; if (!nearest) continue;
                float want = way == "far" ? 6 : way == "near" ? .9f : 10; var goal = nearest.transform.position; bool turn = goal.x - want < -Fighter.Edge + .8f; if (turn) { foreach (var f in Fighter.All) if (f is Foe { Alive: true } x && x.transform.position.x > goal.x) goal = x.transform.position; } if (turn && goal.x + want > Fighter.Edge - .8f) continue;
                foreach (var h in Hero.Team) h.Leave(1); hero.Put(new Vector3(goal.x + (turn ? want : -want), 0, Mathf.Clamp(goal.z, -1.5f, 2.3f))); yield return null; float least = 99; foreach (var f in Fighter.All) if (f is Foe { Alive: true }) least = Mathf.Min(least, Gap(f.transform.position, hero.transform.position));
                var here = hero.transform.position; var stay = new System.Collections.Generic.Dictionary<Fighter, Vector3>(); foreach (var f in Fighter.All) if (f is Foe { Alive: true }) stay[f] = f.transform.position; for (int i = 0; i < 70; i++) { nearest = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x && (!nearest || Gap(x.transform.position, hero.transform.position) < Gap(nearest.transform.position, hero.transform.position))) nearest = x; if (!nearest) break; foreach (var f in Fighter.All) f.Leave(1); if (way != "near") { hero.Put(here); foreach (var (f, at) in stay) if (f && f.Alive) ((Foe)f).Put(at); yield return null; continue; } goal = nearest.transform.position; hero.Put(new Vector3(goal.x + (goal.x < -Fighter.Edge + 2 ? want : -want), 0, Mathf.Clamp(goal.z, -1.5f, 2.3f))); yield return null; }          // the camera first has to come after her, or its way is measured too
                var from = hero.transform.position; var last = from; int before = Hero.Slams, holes = Crater.Seen, shot = 0; Vector3 aim = default; bool aimed = false, moved = false, outside = false; float floor = 0, fast = 0, turned = 0, over = 0, start = Time.time, angle = 0; var look = hero.Aim; hero.Show(5); float height = 0; var first = hero.Aim;
                float hidden = 0; float[] when = { .26f, .64f, .92f }; Vector3 view = Camera.main.transform.position; float swing = 0;
                while (Hero.Slams == before && Time.time - start < 3 && hero.Alive)
                {
                    yield return null; if (!hero) break; float dt = Mathf.Max(.0001f, Time.deltaTime), u = hero.Leapt; var at = hero.transform.position; float step = Gap(at, last); last = at; if (Hero.Slams != before) break; if (u > .16f) hidden = Mathf.Max(hidden, Hud.Covers(hero)); if (u is >= 0 and < .15f) floor += step; fast = Mathf.Max(fast, step / dt);
                    if (u > .2f) { turned = Mathf.Max(turned, Vector3.Angle(look, hero.Aim)); angle = Mathf.Max(angle, Vector3.Angle(first, hero.Aim)); } look = hero.Aim; if (hero.Aimed) { if (!aimed) { aimed = true; aim = hero.Landing; } else moved |= Gap(aim, hero.Landing) > .001f; } outside |= Mathf.Abs(at.x) > Fighter.Edge || at.z < Fighter.Front_ || at.z > Fighter.Back;
                    height = Mathf.Max(height, Gap(at, from)); over = Mathf.Max(over, Mathf.Min(Gap(at, from), Gap(at, hero.Landing))); var now = Camera.main.transform.position; swing = Mathf.Max(swing, (now - view).magnitude); view = now;
                    if (way == "far" && shot < 3 && u >= when[shot]) ScreenCapture.CaptureScreenshot($"{folder}/leap{shot++}.png");
                }
                if (!hero) { said = "not tried, the round began again under her"; continue; }          /* the fight restarted: she is gone */
                if (Hero.Slams == before) { said = hero.Alive ? "WRONG, she never landed" : "not tried, she fell"; continue; }
                float took = Time.time - start; var land = hero.transform.position; var mid = land + hero.Aim * .5f; /* the slam reaches 2.4 m from here, told once more on purpose */ int hit = 0, near = 0, missed = 0; foreach (var f in Fighter.All) if (f is Foe x && (x.Alive || Gap(x.transform.position, mid) < 3.6f)) { bool there = Gap(x.transform.position, mid) < 2.2f; if (there) near++; if (x.Alive && x.Dizzy && x.Burning) hit++; else if (there && x.Alive && !x.Safe) missed++; }
                bool hole = false; for (int i = 0; i < 24; i++) { yield return null; hole |= Crater.At(mid); if (way == "far" && i == 7) ScreenCapture.CaptureScreenshot($"{folder}/leap{shot++}.png"); } if (!hero) { said = "not tried, the round began again after her leap"; continue; } float slid = Gap(hero.transform.position, land), body = 9; foreach (var f in Fighter.All) if (f != hero && f.Alive && !f.Carried && !f.Safe) body = Mathf.Min(body, Gap(f.transform.position, hero.transform.position));
                float leapt = Gap(land, from); bool right = way == "far" ? leapt > 3 : way == "near" ? leapt < 7.1f : leapt > 4;          // the enemies may come towards her while she is in the air
                said = $"nearest enemy {least:0.0} m away, leapt {leapt:0.0} m {Say(right && leapt < 7.6f)}, arc {over:0.0} m {Say(over > .3f)}, {Gap(land, aim):0.00} m from the aim {Say(aimed && Gap(land, aim) < .05f)}, aim fixed in the fall {Say(!moved)}, {took:0.00} s {Say(took is > .9f and < 1.9f)}; {near} enemies stood within 2.2 m, {hit} stunned and burning, {missed} of those untouched, the others fell {Say(missed == 0 && (near > 0 || hit > 0 || way == "out of reach"))}; on the floor {floor:0.00} m {Say(floor < .05f)}, after landing {slid:0.00} m {Say(slid < .05f)}, at most {fast:0.0} m/s {Say(fast < 26)}, turns {turned:0} degrees a picture {Say(turned < 12)}, {angle:0} in all; inside the court {Say(!outside)}, nobody closer than {body:0.00} m {Say(body > .2f)}, crater {(hole ? "at the place, ok" : "NOT THERE, WRONG")}, camera at most {swing:0.00} m a picture {Say(swing < .5f)}, banner over her {hidden * 100:0} % {Say(hidden < .35f)}";
                for (int i = 0; i < 60; i++) yield return null;
            }
            log.WriteLine($"leap, {way}: {said}");
        }
        Hero.Plain = plain; Hero.Auto = auto; Weather.Set(sky);
    }

    /// <summary>The numbers and words of Texts.cs: each kind once for its cause, their sum against the health lost, never too many, nothing with the switch off, still in the menu. Pictures: usual beside critical, burn, words, the menu. About 25 s.</summary>
    IEnumerator Prints(StringWriter log, Func<string, IEnumerator> shot)
    {
        static string Say(bool ok) => ok ? "ok" : "WRONG"; bool auto = Hero.Auto, numbers = Texts.Numbers, words = Texts.Words; int sky = Weather.Kind; Hero.Auto = false; Texts.Numbers = Texts.Words = true; Weather.Set(0);
        var seen = new System.Collections.Generic.List<(Fighter who, Texts.Kind kind, int much, string word)>(); Action<Fighter, Texts.Kind, int, string> note = (w, k, n, s) => seen.Add((w, k, n, s)); Texts.Printed += note;
        Foe foe = null, second = null; Hero hero = null;
        IEnumerator Find()
        {
            yield return Busy(); foe = second = null; hero = null;
            for (int i = 0; i < 300 && (!foe || !second || !hero); i++)
            {
                foe = second = null; hero = null; foreach (var h in Hero.Team) { if (h.job == Job.Warrior && h.Alive && !h.Safe && !h.Casting && !h.Guarding && InPicture(h)) hero = h; }
                foreach (var f in Fighter.All) if (f is Foe { Alive: true, Safe: false, Dizzy: false, Burning: false, Giant: false } x && x.Health > 70 && InPicture(x)) { if (!foe) foe = x; else second = x; } if (!foe || !second || !hero) yield return null;
            }
        }
        IEnumerator Pass(float time) { for (float t = 0; t < time; t += Time.deltaTime) yield return null; }
        (int count, int sum) Got(Fighter who, Texts.Kind kind, string word = null) { int c = 0, m = 0; foreach (var s in seen) if (s.who == who && s.kind == kind && s.word == word) { c++; m += s.much; } return (c, m); }
        // Every kind for its cause. Others strike the same body meanwhile, so the exact number is looked for, not the only one.
        yield return Find(); if (!foe || !second || !hero) { log.WriteLine("texts: nobody was free for it"); goto end; }
        {
            bool One(Fighter who, Texts.Kind kind, int much) { int c = 0; foreach (var s in seen) if (s.who == who && s.kind == kind && s.much == much) c++; return c == 1; }
            Vector3 At(Fighter f) => f.transform.position + Vector3.up * .7f; Fighter.Strike Of(float d, bool lucky = false, Texts.Kind kind = Texts.Kind.Plain) => new() { damage = d, push = 1, critical = lucky, kind = kind };
            seen.Clear(); hero.Leave(.6f); foe.Take(hero, Of(23 / foe.Open / hero.Dealt), At(foe)); second.Take(hero, Of(37 / second.Open / hero.Dealt, true), At(second)); foe.Cleanse(); hero.Take(foe, Of(11 / hero.Open), At(hero)); log.WriteLine($"texts, usual {Say(One(foe, Texts.Kind.Plain, 23))}, critical {Say(One(second, Texts.Kind.Critical, 37))}, damage to a hero {Say(One(hero, Texts.Kind.Hurt, 11))}");
            bool plain = Hero.Plain; Hero.Plain = true; yield return Pass(.2f); yield return shot("text0"); yield return Pass(.4f); seen.Clear(); if (hero.Alive)          // Plain: no Third Light of Celeste in between
                { hero.Leave(.5f); hero.Heal(17); } if (foe) foe.Take(hero, Of(13 / foe.Open / hero.Dealt, false, Texts.Kind.Holy), At(foe)); bool holy = One(foe, Texts.Kind.Holy, 13); if (foe) Texts.Number(foe, 19, Texts.Kind.Holy, true); holy &= One(foe, Texts.Kind.Critical, 19); yield return Pass(.7f); Hero.Plain = plain; var got = Got(hero, Texts.Kind.Heal); log.WriteLine($"texts, holy {Say(holy)}, healing {got.sum} in {got.count} numbers {(hero.Alive ? Say(got.count == 1 && got.sum >= 17) : "not judged, the hero fell")}");
        }
        // Burn: one word, one number a second, all of the damage.
        for (int n = 0; n < 4; n++)
        {
            yield return Find(); if (!foe || !second || !hero) { log.WriteLine("texts: nobody was free for burn"); goto end; }
            seen.Clear(); foe.Ignite(hero, 3, 6); foe.Ignite(hero, 3, 6); bool again = false; float left = 9; IEnumerator Watch(float time) { for (float t = 0; t < time; t += Time.deltaTime) { yield return null; if (!foe || !foe.Alive) { again = true; continue; } again |= foe.BurnTime > left; left = foe.BurnTime; } } left = foe.BurnTime; yield return Watch(1.25f); yield return shot("text1"); yield return Watch(3.2f); if (again && n < 3) continue;          // it fell, or another hero set it on fire once more
            var sum = Got(foe, Texts.Kind.Burn); var word = Got(foe, Texts.Kind.Word, Texts.Burn); bool whole = !again; log.WriteLine($"texts, burn: word {word.count} time {Say(word.count == 1 || again)}, {sum.sum} of 18 damage in {sum.count} numbers {(whole ? Say(Mathf.Abs(sum.sum - 18) <= 1 && sum.count <= 4) : "not judged, it fell or burnt anew")}"); break;
        }
        // Words: once when it begins, not again while it lasts.
        yield return Find(); if (!foe || !second || !hero) { log.WriteLine("texts: nobody was free for the words"); goto end; }
        {
            seen.Clear(); foe.Fresh().Stagger(Vector3.zero, 1.6f); second.Fresh().Stagger(Vector3.zero, 1.6f); second.Ignite(hero, 1, 1); yield return Pass(.25f); if (foe) foe.Fresh().Stagger(Vector3.zero, 1.6f); yield return Pass(.35f); yield return shot("text2"); yield return Pass(.5f); if (foe) foe.Fresh().Stagger(Vector3.zero, 1); int stuns = Got(foe, Texts.Kind.Word, Texts.Stun).count;
            hero.Heal(999); Hero fallen = Hero.Team.Find(h => h != Hero.One && h.job != Job.Healer && h.Alive && !h.Safe && !h.Casting && !h.Guarding); string rose = "not judged, nobody was free"; if (fallen) { fallen.Take(fallen, new Fighter.Strike { damage = 9999, push = 1 }, fallen.transform.position); yield return Pass(.8f); fallen.Rise(1); rose = Say(Got(fallen, Texts.Kind.Word, Texts.Revive).count == 1); }
            string unhurt = "not judged"; for (int i = 0; i < 200 && unhurt[0] == 'n'; i++) { yield return null; var h = Hero.Team.Find(x => x.Alive && !x.Casting && !x.Safe && !x.Stunned && !x.Guarding); if (!h) continue; Foe by = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) by = x; if (!by) continue; h.Show(5); yield return null; if (!h.Casting || !by) continue; h.Hurt(by, new Fighter.Strike { damage = 5 }, h.transform.position); h.Hurt(by, new Fighter.Strike { damage = 5 }, h.transform.position); unhurt = Say(Got(h, Texts.Kind.Word, Texts.Invulnerable).count == 1); }
            log.WriteLine($"texts, stunned three times in one go: word {stuns} time {Say(stuns == 1)}, risen {rose}, struck in the ultimate {unhurt}");
        }
        // A piece of the fight: what is printed against what the enemies lose.
        {
            Hero.Auto = true; yield return Busy(); seen.Clear(); Texts.Clear(); float lost = 0; int printed = 0, most = 0, draws = 0; var was = new System.Collections.Generic.Dictionary<Fighter, float>(); var kinds = new int[(int)Texts.Kind.Bleed + 1]; int Kinds(Texts.Kind k) => kinds[(int)k]; foreach (var f in Fighter.All) was[f] = f.Health;
            for (float t = 0; t < 6; t += Time.deltaTime) { yield return null; foreach (var f in Fighter.All) { if (f is not Foe) continue; if (was.TryGetValue(f, out float h)) lost += Mathf.Max(0, h - f.Health); else lost += f.maxHealth - f.Health; was[f] = f.Health; } most = Mathf.Max(most, Texts.Live); draws = Mathf.Max(draws, Draws); }
            Hero.Auto = false; int all = 0; foreach (var s in seen) { kinds[(int)s.kind]++; if (s.who is Foe && s.kind != Texts.Kind.Word) { printed += s.much; all++; } } int block = 0, dodge = 0, broken = 0; foreach (var s in seen) { if (s.word == Texts.Block) block++; if (s.word == Texts.Evaded) dodge++; if (s.word == Texts.Interrupted) broken++; }
            log.WriteLine($"texts, 6 s of the fight: enemies lost {lost:0}, printed {printed} in {all} numbers {Say(Mathf.Abs(lost - printed) <= all * .5f + 12 + lost * .02f)}; usual {Kinds(Texts.Kind.Plain)}, critical {Kinds(Texts.Kind.Critical)}, burn {Kinds(Texts.Kind.Burn)}, bleed {Kinds(Texts.Kind.Bleed)}, to heroes {Kinds(Texts.Kind.Hurt)}, healing {Kinds(Texts.Kind.Heal)}, words {Kinds(Texts.Kind.Word)}, of these block {block}, dodge {dodge}, interrupted {broken}; at most {most} at once {Say(most <= Texts.Most)}, draws at most {draws}");
        }
        // One ring of stars over a head, also when it is stunned again, in the middle and right at the end. Two beside each other, and beside fire. No word over the buttons.
        yield return Find(); if (foe && second && hero)
        {
            foe.Leave(1); second.Leave(1); second.Put(foe.transform.position + new Vector3(foe.transform.position.x > 0 ? -1.3f : 1.3f, 0, .2f)); int stars = 0, rings = 0, again = 0; IEnumerator Count(float time) { for (float t = 0; t < time; t += Time.deltaTime) { yield return null; foreach (var f in Fighter.All) { int n = Fx.StarsOver(f); stars = Mathf.Max(stars, n); if (n > 0 && f == foe) rings++; } } }
            foe.Fresh().Stagger(Vector3.zero, 1.2f); second.Fresh().Stagger(Vector3.zero, 1.2f); yield return Count(.5f); yield return shot("stars0"); if (foe) foe.Fresh().Stagger(Vector3.zero, 1.6f); yield return Count(.3f); for (int i = 0; i < 300 && foe && foe.Dizzy; i++) yield return Count(.001f); yield return Count(.05f); if (foe && foe.Alive) { foe.Fresh().Stagger(Vector3.zero, 1.2f); again = 1; } yield return Count(.3f); bool one = !foe || !foe.Alive || Fx.StarsOver(foe) == 3; if (foe && foe.Alive) { foe.Fresh().Stagger(Vector3.zero, 1.2f); foe.Ignite(hero, 2, 1); if (hero.Alive && !hero.Safe) { hero.Put(foe.transform.position + Vector3.left * 1.1f); Fx.Shield(hero, 1); } } yield return Count(.5f); yield return shot("stars1"); yield return Count(1.9f); int rest = foe && !foe.Dizzy ? Fx.StarsOver(foe) : 0;
            log.WriteLine($"stars: at most {stars} over one head {Say(stars == 3 && rings > 0)}, stunned again right after the end {(again == 1 ? Say(one) : "not judged, it fell")}, left after the last stun {rest} {Say(rest == 0)}");
        }
        yield return Find(); if (foe)
        {
            var cam = Camera.main; float goal = Hud.Where("auto").x, best = 1e9f; var spot = foe.transform.position; for (float x = -Fighter.Edge; x < Fighter.Edge; x += .2f) { var p = new Vector3(x, 0, Fighter.Back - .1f); float off = Mathf.Abs(cam.WorldToScreenPoint(p + Vector3.up * 2).x - goal); if (off < best) { best = off; spot = p; } }
            foe.Put(spot); foe.Leave(1); foe.Fresh().Stagger(Vector3.zero, 1.2f); Texts.Say(foe, Texts.Burn, Texts.Fire, 0); Texts.Number(foe, 88, Texts.Kind.Critical, true); Print.Covered = 0; Print.Watch = true; yield return Pass(.6f); yield return shot("text4"); yield return Pass(.8f); Print.Watch = false; log.WriteLine($"texts under the buttons at the top: {Print.Covered} lay over a button {Say(Print.Covered == 0)}");
        }
        // Far too much at once.
        yield return Find(); if (foe)
        {
            int before = Draws; for (int i = 0; i < 90; i++) { int j = 0; foreach (var f in Fighter.All) if (f.Alive) { Texts.Number(f, 5 + i % 90, (Texts.Kind)((i + j++) % (int)Texts.Kind.Heal), i % 5 == 0); if (i % 9 == j % 9) Texts.Say(f, i % 2 == 0 ? Texts.Block : Texts.Evaded, Texts.Event, 0); } } yield return null; yield return null; int live = Texts.Live, drawn = Draws; log.WriteLine($"texts, hundreds at once: {live} in the air {Say(live <= Texts.Most && live > 6)}, draws {before} before, {drawn} with them, {Print.Corners} corners");
            var first = System.Array.Find(Texts.All, n => n.on); Fx.Paused = true; for (int i = 0; i < 3; i++) yield return null; float age = first.age; for (int i = 0; i < 6; i++) yield return null; bool still = first.age == age; Fx.Paused = false; log.WriteLine($"texts, in the menu they stand still {Say(still)}");
            Texts.Numbers = false; yield return null; int left = 0; foreach (var n in Texts.All) if (n.on && n.kind != Texts.Kind.Word) left++; seen.Clear(); foreach (var f in Fighter.All) { Texts.Number(f, 9); Texts.Number(f, 9, Texts.Kind.Burn); } yield return Pass(1.3f); int more = 0; foreach (var s in seen) if (s.kind != Texts.Kind.Word) more++;
            Texts.Words = false; yield return null; int alive = Texts.Live; seen.Clear(); foreach (var f in Fighter.All) Texts.Say(f, Texts.Block, Texts.Event, 0); yield return Pass(.3f); log.WriteLine($"texts, switched off: numbers left {left}, new {more} {Say(left == 0 && more == 0)}, words left {alive}, new {seen.Count} {Say(alive == 0 && seen.Count == 0)}"); Texts.Numbers = Texts.Words = true;
        }
        Hud.Open("pause"); yield return null; yield return shot("text3"); Hud.Open(""); yield return null;
        end: Texts.Printed -= note; Texts.Numbers = numbers; Texts.Words = words; Hero.Auto = auto; Weather.Set(sky);
    }

    /// <summary>The places of the team out of the pause menu, the same round once more with them, the way back, and the two switches. What was saved is put back.</summary>
    IEnumerator Teams(StringWriter log, Func<string, string> touch)
    {
        static string Say(bool ok) => ok ? "ok" : "WRONG"; var saved = Formation.Saved(); bool auto = Hero.Auto, numbers = Texts.Numbers, words = Texts.Words; float speed = Fx.Speed; int sky = Weather.Kind; Hero.Auto = false; Fx.Speed = 1; Weather.Set(0); Formation.Restore(new int[5]); Arena.Restart(); for (int i = 0; i < 6; i++) yield return null;
        for (float from = Time.time; !Arena.Fighting && Time.time - from < 12;) yield return null; for (int i = 0; i < 90; i++) yield return null; var hero = Hero.Team[1]; hero.Leave(.4f); int round = Arena.Round;
        string a = touch("pause"); yield return null; string b = touch("heroes"); yield return null; yield return null; string page = Hud.Page; bool early = Hud.Where("redo").x > 0 && touch("redo") == "redo: ok"; string c = touch("card1"), d = touch("column2"); yield return null; bool stays = hero.Column == 1;
        log.WriteLine($"team out of the menu: {a}, {b}, page {page} {Say(page == "heroes")}, nothing to restart before a change {Say(!early)}, {c}, {d}, chosen column {Formation.Of(1, hero.job)} {Say(Formation.Of(1, hero.job) == 2)}, still in column 1 until then {Say(stays)}");
        string e = touch("back"); yield return null; string back = Hud.Page; touch("heroes"); yield return null; yield return null; while (Hud.Fading) yield return null; touch("heroWarrior"); yield return null; string one = Hud.Page; touch("back"); yield return null; string other = Hud.Page; touch("back"); yield return null; log.WriteLine($"team, way back: {e}, from the menu to {back} {Say(back == "pause")}, a tap on a hero of the list opens {one} {Say(one == "hero")} and leads back to {other} {Say(other == "heroes")}");
        touch("heroes"); yield return null; yield return null; while (Hud.Fading) yield return null; string f = ""; yield return BookCheck.Watch(log, "team page to the same round once more", Mean, 45, () => f = touch("redo")); hero = Hero.Team[1]; for (float from = Time.time; !Arena.Fighting && Time.time - from < 12;) yield return null; float x = hero.transform.position.x; log.WriteLine($"team, {f}: round {Arena.Round} of {round} {Say(Arena.Round == round)}, hero 2 in column {hero.Column} {Say(hero.Column == 2)}, stands at {x:0.0} {Say(x < -Formation.Front - Formation.Step * .5f)}, health {hero.Health / hero.maxHealth * 100:0} % as at its beginning {Say(hero.Health > hero.maxHealth * .8f)}, paused {Fx.Paused} {Say(!Fx.Paused)}");
        // Saved teams: the second board takes a copy of the team, a change there leaves the first one as it was.
        string Now() => string.Join(" ", Progress.Team); string first = Now(); touch("pause"); yield return null; touch("heroes"); yield return null; yield return null; while (Hud.Fading) yield return null;
        string t1 = touch("teamset1"); yield return null; bool copy = Progress.TeamAt == 1 && Now() == first; Progress.Seat(4, null); yield return null; string second = Now();
        string t0 = touch("teamset0"); yield return null; bool gone = Progress.TeamAt == 0 && Now() == first; touch("teamset1"); yield return null; bool kept = Now() == second; touch("teamset0"); yield return null;
        log.WriteLine($"saved teams: {t1}, a copy {Say(copy)}, {t0}, the first as it was {Say(gone && second != first)}, the second kept its change {Say(kept)}"); touch("back"); yield return null; touch("resume"); yield return null;
        touch("pause"); yield return null; bool n0 = Texts.Numbers, w0 = Texts.Words; touch("settings"); yield return null; while (Hud.Fading) yield return null; touch("setgroup1"); yield return null; string g = touch("numbers"), h = touch("words"); yield return null; bool turned = Texts.Numbers != n0 && Texts.Words != w0 && PlayerPrefs.GetInt("numbers", 1) == (Texts.Numbers ? 1 : 0) && PlayerPrefs.GetInt("words", 1) == (Texts.Words ? 1 : 0); touch("setback"); yield return null; while (Hud.Fading) yield return null; touch("resume"); yield return null; log.WriteLine($"switches of the texts: {g}, {h}, turned and kept {Say(turned)}, page closed {Say(Hud.Page == "")}");
        Formation.Restore(saved); Texts.Numbers = numbers; Texts.Words = words; Hero.Auto = auto; Fx.Speed = speed; Weather.Set(sky);
    }

    /// <summary>The three columns: the rule, the page, the places at the start of a round, and with a mixed team what every class does. The fight of the mixed team lasts less than 10 s; what was saved before is put back at the end.</summary>
    IEnumerator Columns(Diary log, Func<string, string> touch, Func<string, IEnumerator> shot, int best)
    {
        static string Say(bool ok) => ok ? "ok" : "WRONG"; static float Gap(Fighter a, Fighter b) { var d = a.transform.position - b.transform.position; d.y = 0; return d.magnitude; }
        // The rule, written down once more by hand.
        (Job job, string may, int usual)[] rule = { (Job.Warrior, "12", 1), (Job.Knight, "12", 1), (Job.Assassin, "12", 2), (Job.Mage, "23", 3), (Job.Ranger, "23", 3), (Job.Healer, "23", 3), (Job.Supporter, "12", 2) };          // of Evamor this is Eva; Mor comes after the list
        foreach (var (job, may, usual) in rule) { if (!Judged.Class(job)) continue; string got = ""; for (int c = 0; c < 5; c++) if (Formation.Allowed(job, c)) got += c; log.WriteLine($"columns {job}: may stand in {got}, usually {Formation.Usual(job)} {Say(got == may && Formation.Usual(job) == usual)}"); }
        { string got = ""; for (int c = 0; c < 5; c++) if (Formation.Allowed(Job.Supporter, c, Formation.Mor)) got += c; int usual = Formation.Usual(Job.Supporter, Formation.Mor); log.WriteLine($"columns Mor: may stand in {got}, usually {usual} {Say(got == "23" && usual == 3)}"); }
        var saved = Formation.Saved(); bool auto = Hero.Auto; float speed = Fx.Speed; int sky = Weather.Kind; Hero.Auto = false; Fx.Speed = 1; Time.captureFramerate = 60; Formation.Restore(new int[5]); Arena.Mixed = true; Arena.Restart(); for (int i = 0; i < 6; i++) yield return null;
        Weather.Set(0); int Stands(int i) => Arena.Stands(i);

        if (Wanted("columns"))
        {
        // Team: knight, warrior, assassin, mage, healer. The page itself shows the team of the player and is checked in BookCheck; here the places are chosen by hand, one of them closed to her.
        void Lay(string what, int[] chosen, string want) { Formation.Restore(chosen); string got = ""; for (int i = 0; i < 5; i++) got += (i > 0 ? " " : "") + Stands(i); log.WriteLine($"columns, {what}: {got} {Say(got == want)}"); }
        Lay("a knight and a healer where they may not stand", new[] { 3, 0, 0, 0, 1 }, "1 1 2 3 3"); Lay("four want the middle, three find room", new[] { 2, 2, 2, 2, 3 }, "2 2 2 3 3"); Lay("chosen by hand", new[] { 2, 2, 1, 2, 3 }, "2 2 1 2 3");
        // A new start keeps them; taking them back counts at once, because nobody fights yet.
        Arena.Restart(); for (int i = 0; i < 6; i++) yield return null; string Now() => string.Join(" ", Hero.Team.ConvertAll(h => h.Column.ToString())); string kept = Now(); Formation.Restore(new int[5]); yield return null; yield return null; string reset = Now();
        log.WriteLine($"columns after a new start: {kept} {Say(kept == "2 2 1 2 3")}, changed while nobody fights: {reset} {Say(reset == "1 1 2 3 3")}");

        // The start of a round: everybody stands where the rule says.
        Weather.Set(0); Arena.Jump(3); float wait = Time.time; while (!Arena.Fighting && Time.time - wait < 6) { foreach (var h in Hero.Team) if (h.job == Job.Mage) h.Wait = 1; yield return null; } if (!Arena.Fighting) log.WriteLine("columns: WRONG, the round does not begin");          // the mage's dark star would draw them away from their places
        float began = Time.time, worst = 0; bool right = true, sides = true; int seen = 0, all = 0; var text = ""; var cam = Camera.main;
        foreach (var f in Fighter.All)
        {
            if (f is not Ranked r || !r.Alive || r is Foe && r.transform.position.x > Fighter.Edge + .1f) continue; var spot = r is Hero h ? h.Spot : ((Foe)r).Spot; var p = r.transform.position; float side = r is Hero ? -1 : 1; all++; var v = cam.WorldToViewportPoint(p + Vector3.up * .7f); if (v.x > 0 && v.x < 1 && v.y > 0 && v.y < 1) seen++; text += $" {(r is Hero ? "hero" : "enemy")} {r.Class} {r.Column} ({p.x:0.0} {p.z:0.0})"; if (!Judged.It(r)) continue; worst = Mathf.Max(worst, new Vector2(p.x - spot.x, p.z - spot.z).magnitude); right &= Formation.Allowed(r.Class, r.Column) && (spot.x * side - (Formation.Front + Formation.Step * (r.Column - 1))) is > -.01f and var past && (past < .01f || r is Foe);          // enemies have further ranks behind the first one of a column
            sides &= p.x * side > 0;
        }
        log.WriteLine($"columns at the start of round {Arena.Round}: right column {Say(right)}, heroes left and enemies right {Say(sides)}, farthest from the place {worst:0.00} m {Say(worst < 1)}, in the picture {seen} of {all} {Say(seen == all)}:{text}");

        // No enemy warrior is on guard, so the assassin of the heroes gets through; the warrior of the heroes stops the one of the enemies.
        foreach (var f in Fighter.All) if (f is Foe x) x.Drilled = false;
        string dash = null, stop = null; Ranked stopped = null; Ranked.Ended = (who, by) => { if (who is Hero) dash ??= by ? "WRONG, stopped by " + by.name : $"ok after {Time.time - began:0.00} s, {Who(who)}"; else { stop ??= by ? $"ok after {Time.time - began:0.00} s by {by.name}, stunned {who.Stunned}, both fight each other {(who.Rivals(by) ? "ok" : "WRONG")}" : "WRONG, it got through"; if (by) stopped = who; } };
        // Whom the dash went for, not who stands nearest when it ends: somebody may have walked up in the meantime.
        string Who(Ranked who) { var to = who.Goal; return to ? $"reaches {to.Class} of column {to.Column}, {Gap(to, who):0.0} m from it {(to.Column == 3 && Gap(to, who) < 1.6f ? "ok" : "WRONG")}" : "no goal, WRONG"; }
        yield return shot("team1");
        // How far those who fight from afar stay away.
        float[] sum = new float[2], close = { 99, 99 }; int[] n = new int[2]; bool pictured = false;
        while (Time.time - began < 7 && !Hero.Beaten && (Foe.Left > 0 || Arena.Coming > 0))
        {
            foreach (var f in Fighter.All)
            {
                if (f is not Ranked r || !r.Alive || !r.Far || !Judged.It(r)) continue; int side = r is Hero ? 0 : 1; float near = 99; foreach (var y in Fighter.All) if (y is Ranked { Alive: true } o && o.Class != Job.Assassin && y is Hero != f is Hero) near = Mathf.Min(near, Gap(f, y)); if (near < 90) { sum[side] += near; close[side] = Mathf.Min(close[side], near); n[side]++; }
            }
            if (stopped && !pictured) { pictured = true; for (int i = 0; i < 5; i++) yield return null; yield return shot("team2"); }
            yield return null;
        }
        Ranked.Ended = null; log.WriteLine($"dash of the hero, no warrior near: {dash ?? "WRONG, none seen"}"); log.WriteLine($"dash of the enemy, a warrior near: {stop ?? "WRONG, none seen"}");
        for (int i = 0; i < 2; i++) { if (n[i] == 0) continue; float far = sum[i] / Mathf.Max(1, n[i]); log.WriteLine($"ranged {(i == 0 ? "heroes" : "enemies")} stay {far:0.0} m from the nearest opponent (assassins do not count, they come on purpose), at least {close[i]:0.0} m, in these few seconds (judged below, over a longer time)"); }
        }
        else { log.WriteLine("mixed team: only for the parts asked for, the column checks did not run"); Arena.Jump(3); for (float from = Time.time; !Arena.Fighting && Time.time - from < 8;) yield return null; }
        IEnumerator Part(string name, IEnumerator body, float seconds = 300) => Wanted(name) ? CheckPart.Run(this, log, name, body, seconds) : Enumerable.Empty<object>().GetEnumerator();
        yield return Part("afar", Afar(log)); yield return Part("firm", Firm(log)); yield return Part("dome", DomeCheck.Run(log)); yield return Part("ball", BallCheck.Run(log, folder, Mean)); yield return Part("daze", DazeCheck.Run(log, folder)); yield return Part("reactions", ReactCheck.Run(log)); yield return Part("areas", AreaCheck.Run(log, folder, Mean, () => Draws), 420); yield return Part("run", RunCheck.Run(log)); yield return Part("lin", LinCheck.Run(log)); yield return Part("cyclone", CycloneCheck.Run(log, n => ScreenCapture.CaptureScreenshot(folder + "/" + n + ".png"))); if (asked.Length == 0) Watchers(log);
        // Everything as it was: four times Lin, Celeste and the places of the player.
        Arena.Mixed = false; Formation.Restore(saved); Arena.Forget(best); Hud.SetAuto(auto); Fx.Speed = speed; Weather.Set(sky); Arena.Restart(); for (int i = 0; i < 6; i++) yield return null; log.WriteLine($"columns, back to the normal team: {string.Join(" ", Hero.Team.ConvertAll(h => h.job + " " + h.Column))} {Say(Hero.Team.ConvertAll(h => h.job).SequenceEqual(Amounts.Team))}"); Time.captureFramerate = 0;
    }

    /// <summary>Those who fight from afar and everybody's rules about them, with the mixed team: first by hand with one enemy put beside the healer, then half a minute of fight in which nobody may fall for good, then dashes. About a minute of play.</summary>
    IEnumerator Afar(StringWriter log)
    {
        static string Say(bool ok) => ok ? "ok" : "WRONG"; static float Gap(Fighter a, Fighter b) { var d = a.transform.position - b.transform.position; d.y = 0; return d.magnitude; }
        Arena.Restart(); for (int i = 0; i < 6; i++) yield return null; Time.captureFramerate = 30; Arena.Jump(3); Hero.Auto = false; for (float from = Time.time; !Arena.Fighting && Time.time - from < 8;) yield return null;
        var healer = Hero.Team.Find(h => h.job == Job.Healer); var warrior = Hero.Team.Find(h => h.job == Job.Warrior); if (!healer || !warrior || !Arena.Fighting) { log.WriteLine("afar: WRONG, no mixed team in a fight"); yield break; }
        void Nurse(bool foes) { foreach (var f in Fighter.All) if (f is Hero h ? h.job != Job.Healer : foes) f.Leave(1); if (healer.Alive && healer.Health < 40) healer.Leave(.6f); }

        // The rule by hand: an enemy who fights hand to hand stands beside her, first after somebody else, then after her, then it is gone.
        string crowd = "not tried", caught = "not tried", let = "not tried", no = "not tried"; Foe one = null; bool plain = Hero.Plain, free = false; Hero.Plain = true;
        for (int n = 0; n < 10 && (crowd, caught, let) is var all && (all.Item1 == "not tried" || all.Item2 == "not tried" || all.Item3 == "not tried"); n++)
        {
            for (int i = 0; i < 60; i++) { Nurse(true); one = null; free = false; foreach (var f in Fighter.All) if (f is Foe { Alive: true, Stunned: false, Giant: false, Dashing: false } x && !x.Far && (!one || Gap(x, healer) < Gap(one, healer))) one = x; foreach (var f in Fighter.All) if (f is Foe { Alive: true } y && y != one) y.After(warrior); if (free = one && healer.Alive && !healer.Close && !healer.Stunned && !one.Rivals(healer)) break; yield return null; }          // everybody else is kept away from her
            if (!free) continue; bool disturbed = false, close = false; var side = healer.transform.position.x > 0 ? Vector3.left : Vector3.right;
            IEnumerator Beside(Hero after, float far, int frames, bool until) { close = false; for (int i = 0; i < frames && !disturbed; i++) { Nurse(true); if (!one || !one.Alive || one.Stunned || !healer.Alive || healer.Safe) { disturbed = true; break; } one.Put(healer.transform.position + side * far); one.After(after); yield return null; if (healer.Holder && healer.Holder != one) disturbed = true; close |= healer.Close; if (until && healer.Close) break; } }
            yield return Beside(warrior, .9f, 24, false); if (disturbed) continue; crowd = $"forced {close} {Say(!close)}";
            yield return Beside(healer, .9f, 20, true); if (disturbed) continue; caught = $"forced {close} {Say(close)}"; if (!close) continue;
            bool can = healer.Can(healer.Kit.Ultimate); healer.Kit.Ultimate.afar = true; bool may = healer.Can(healer.Kit.Ultimate); healer.Kit.Ultimate.afar = false; no = $"allowed as usual {can} {Say(can)}, with the flag {may} {Say(!may)}";
            one.After(warrior); one.Put(healer.transform.position + side * 5); float gone = Time.time; for (int i = 0; i < 60 && healer.Close; i++) { Nurse(true); if (healer.Holder != one) disturbed = true; one.After(warrior); one.Put(healer.transform.position + side * 5); yield return null; } if (!disturbed) let = $"free after {Time.time - gone:0.00} s {Say(!healer.Close && Time.time - gone < .9f)}";
        }
        Hero.Plain = plain; log.WriteLine($"close combat, an enemy beside the healer who fights somebody else: {crowd}"); log.WriteLine($"close combat, the same enemy after her: {caught}; gone again: {let}"); log.WriteLine($"close combat, ultimate: {no}");

        // Mini stun: how many normal blows until one stops them.
        int Blows(Fighter x) { Fighter by = null; foreach (var y in Fighter.All) if (y.Alive && y is Hero != x is Hero) by = y; if (!by) return -1; var last = Fighter.Impact.Flinch; var was = Fighter.Met; Fighter.Met = (w, what, _, _) => { if (w == x) last = what; }; int n = 0; while (n < 12 && last == Fighter.Impact.Flinch) { n++; x.Take(by, new Fighter.Strike { damage = .1f, force = 1 / Mathf.Max(.05f, x.Open), push = 0 }, x.transform.position + Vector3.up * .8f); } Fighter.Met = was; return last == Fighter.Impact.Mini ? n : -1; }
        for (int side = 0; side < 2; side++)
        {
            int[] need = { -1, -1 }; for (int i = 0; i < 240 && (need[0] < 0 || need[1] < 0); i++) { Nurse(true); foreach (var f in Fighter.All.ToArray()) if (f is Ranked r && Judged.It(r) && r.Alive && r is Hero == (side == 0) && r.Unworn && !r.Stunned && !r.Carried && !r.Safe && r is not Foe { Giant: true } && need[r.Far ? 0 : 1] < 0) need[r.Far ? 0 : 1] = Blows(r); yield return null; }
            log.WriteLine(need[0] < 0 && side == 1 ? $"mini stun, enemies: after {need[1]} normal blows hand to hand; none of the judged ones fights from afar" : $"mini stun, {(side == 0 ? "heroes" : "enemies")}: after {need[0]} normal blows from afar, after {need[1]} hand to hand {(need[0] < 0 || need[1] < 0 ? "not seen" : Say(need[0] < need[1]))}");
        }

        // The fight itself.
        var watch = new System.Collections.Generic.Dictionary<Ranked, Eye>(); var sums = new Eye[] { new(), new() }; int through = 0, broken = 0, freed = 0, left = 0, chances = 0, taken = 0, hands = 0; float weak = 0, mended = 0, due = 0, wrong = 0, next = 0;
        Ranked.Ended = (who, by) => { if (who is Foe) if (by) broken++; else through++; }; Ranked.Freed = (_, _) => freed++;
        Fighter.Met = (x, _, _, s) => { if (x is not Foe || s.name != "hit3" || s.basic || s.critical) return; foreach (var h in Hero.Team) if (Judged.It(h) && h.ByHand && h.Striking | h.Close && Gap(h, x) < 2.4f) { hands++; weak = Mathf.Max(weak, s.damage / (h.Kit.shot * h.Grown)); break; } };
        bool hurt = false; void Mended(float much) { if (much < .5f && hurt) mended += much; } void Other(float much) { if (much < .5f) wrong += much; } var mage = Hero.Team.Find(h => h.job == Job.Mage); healer.Got += Mended; mage.Got += Other;
        float start = Time.time, real = Time.realtimeSinceStartup; int fight = Arena.Round;
        const float Calm = 28, All = 50;          // seconds: an ordinary fight in which everything is measured, then only dashes
        while (Time.time - start < All && Time.realtimeSinceStartup - real < 66 && !Hero.Beaten)
        {
            Nurse(false); float had = healer.Health; bool stood = healer.Alive && !healer.Stunned; hurt = stood && had < healer.maxHealth - 1; yield return null; float dt = Time.deltaTime; if (!Arena.Fighting) { watch.Clear(); next = Time.time + 3; continue; } if (hurt && healer.Alive && !healer.Stunned) due += healer.maxHealth * healer.Kit.mend * healer.Kit.healing * dt;
            bool dashes = Time.time - start > Calm;
            // Afterwards the assassin of the enemies dashes once more, from its own side, when the warrior has nobody to fight.
            if (dashes && Time.time > next && warrior.Alive && !warrior.Stunned && !warrior.Duel) foreach (var f in Fighter.All) if (f is Foe { Alive: true, Stunned: false, Dashing: false, Striking: false, job: Job.Assassin } a) { next = Time.time + 1.2f; float front = -99; foreach (var h in Hero.Team) if (h.Alive && !h.Far) front = Mathf.Max(front, h.transform.position.x); a.Leave(1); a.Put(new Vector3(Mathf.Min(front + 2.6f, Fighter.Edge), 0, .3f)); a.Eager = true; break; }
            foreach (var f in Fighter.All)
            {
                if (dashes || f is not Ranked r || !Judged.It(r)) continue; if (!r.Alive) { watch.Remove(r); continue; } if (!watch.TryGetValue(r, out var e)) watch[r] = e = new Eye { changed = -9, struck = Time.time, against = r.Against };
                if (!r.Far)
                {
                    // Who leaves a running duel for somebody who fights from afar? Not the knights: they do not follow far beyond the middle. Not who was just driven off from the old one (Sanctuary). And how many who choose anew near one take that one?
                    if (r.Class != Job.Assassin && r.Against != e.against && r.Against is { } now) { if (now is Ranked { Far: true }) { if (e.duel && r.Class != Job.Knight && e.against is Ranked { Alive: true } old && old.Against == r && Gap(old, r) < 2.8f && !r.Avoids(old)) left++; } if (!e.duel) { Ranked near_ = null; foreach (var y in Fighter.All) if (y is Ranked { Alive: true, Far: true } o && o is Hero != r is Hero && Gap(o, r) < 2.8f) near_ = o; if (near_) { chances++; if (((Ranked)now).Far) taken++; } } }
                    e.against = r.Against; e.duel = r.Duel; continue;
                }
                var s = sums[r is Hero ? 0 : 1]; s.alive += dt; float gap = 99, hand = 99; bool on = false, beside = false;
                foreach (var y in Fighter.All) { if (y is not Ranked { Alive: true } o || o is Hero == r is Hero) continue; float d = Gap(o, r); if (o.Class != Job.Assassin) gap = Mathf.Min(gap, d); if (o.Far || o.Dashing) continue; if (o.Class != Job.Assassin) hand = Mathf.Min(hand, d); if (o.Against == r && !o.Stunned) on |= d < 2.6f; else if (d < 1.6f) beside = true; }
                if (gap < 90) { s.far += gap * dt; s.seen += dt; } if (hand < 90) { s.hand += hand * dt; s.met += dt; } if (on) e.on = Time.time; if (r.Close) s.held += dt;
                if (beside && !on && Time.time - e.on > .8f) { s.beside++; if (r.Close) s.forced++; }
                if (r.Close != e.close) { if (e.changed > 0) { if (!r.Close && Time.time - r.Loosened < .1f) s.driven++; else s.shortest = Mathf.Min(s.shortest, Time.time - e.changed); } e.close = r.Close; e.changed = Time.time; s.changes++; }
                bool swings = r.Striking && r is not Hero { Casting: true } and not Hero { Rushing: true }; if (swings && !e.swings) { s.blows++; if (r.ByHand) s.hands++; } if (swings && r.Close && !r.ByHand && e.swings && r is not Hero { Sheltered: true }) s.shots++; e.swings = swings;
                if (swings || r.Stunned || gap > 90 || r is Hero { Casting: true } or Hero { Guarding: true }) e.struck = Time.time; s.longest = Mathf.Max(s.longest, Time.time - e.struck);
            }
        }
        healer.Got -= Mended; mage.Got -= Other; Ranked.Ended = null; Ranked.Freed = null; Fighter.Met = null;
        for (int i = 0; i < 2; i++)
        {
            var s = sums[i]; string who = i == 0 ? "heroes" : "enemies"; if (s.alive == 0) continue; if (s.alive < 5) { log.WriteLine($"afar, {who}: hardly seen, not judged"); continue; } float minutes = s.alive / 60, far = s.far / Mathf.Max(.01f, s.seen), often = s.blows / minutes;
            log.WriteLine($"afar, {who}: {far:0.0} m from the nearest opponent, {s.hand / Mathf.Max(.01f, s.met):0.0} m from the nearest who fights hand to hand, the assassins left out {(i == 0 ? Say(far > 2.7f) + " (over many fights 4.5, limit 2.7)" : "")}; {often:0} attacks a minute, {s.hands} of {s.blows} by hand, longest time without one {s.longest:0.0} s {Say(often > (i == 0 ? 25 : 8) && s.longest < (i == 0 ? 7 : 16))}");
            log.WriteLine($"afar, {who}: {s.held / s.alive * 100:0} % of the time in close combat, changes {s.changes / minutes:0.0} times a minute, shortest time between two changes {(s.shortest > 90 ? "-" : $"{s.shortest:0.00} s")}, {s.driven} times ended at once because somebody was driven off, {Say(s.changes / minutes < 60 && s.shortest > .4f)}; shots in close combat {s.shots} {Say(s.shots == 0)}; an enemy of somebody else beside them in {s.beside} pictures, forced by it in {s.forced} {Say(s.forced == 0)}");
        }
        log.WriteLine($"blows by hand of heroes: {hands} landed, at most {weak * 100:0} % of a shot {(hands == 0 ? "not seen" : Say(weak < .35f))}"); log.WriteLine($"dashes of enemies in {Arena.Round - fight + 1} rounds: {broken} of {broken + through} broken up {(broken + through < 6 ? "too few to judge" : Say(broken > 0))}; allies freed by the warriors of both sides: {freed}");
        log.WriteLine($"hand to hand: {left} left a duel for somebody from afar {Say(left == 0)}; {taken} of {chances} who chose anew near one took that one"); log.WriteLine($"Gentle Flame: healer got {mended:0.0} of {due:0.0} health {(due < 2 ? "too little to judge" : Say(mended > due * .85f && mended < due * 1.3f))}, the mage from it {wrong:0.0} {Say(wrong == 0)}");
        Time.captureFramerate = 60;
    }
    /// <summary>Whoever stands in a dome does not move and the others give way, also at the edge of the court and between two; then mini stun and stun: how long, with or without bar and stars. With the mixed team in a fight, about 25 s.</summary>
    IEnumerator Firm(StringWriter log)
    {
        static string Say(bool ok) => ok ? "ok" : "WRONG"; static float Gap(Vector3 a, Vector3 b) { a -= b; a.y = 0; return a.magnitude; }
        Arena.Jump(3); for (float from = Time.time; !Arena.Fighting && Time.time - from < 8;) yield return null; if (!Arena.Fighting) { log.WriteLine("dome: WRONG, no fight"); yield break; }
        bool auto = Hero.Auto; Hero.Auto = false; void Nurse() { foreach (var f in Fighter.All) f.Leave(1); }
        foreach (bool edge in new[] { false, true })
        {
            const Job job = Job.Warrior; var h = Hero.Team.Find(x => x.job == job); string name = $"dome of the warrior{(edge ? " at the edge" : "")}"; if (!h) { log.WriteLine($"{name}: not in the team"); continue; }
            while (h.Guarding) { Nurse(); yield return null; }          // one that is up already would end too soon
            for (float from = Time.time; !h.Guarding && Time.time - from < 20;) { Nurse(); if (h.Wait <= 0 && !h.Casting && !h.Safe) foreach (var f in Fighter.All) if (f is Foe { Alive: true }) { h.Hurt(f, new Fighter.Strike { damage = .1f, force = .01f, push = 0 }, h.transform.position + Vector3.up * .8f); break; } if (!h.Guarding) yield return null; }
            if (!h.Guarding) { log.WriteLine($"{name}: did not rise, not tried"); continue; }
            // Friends and enemies right against her; the second time it rises at the edge of the court, with one between him and the edge.
            if (edge) h.Put(new Vector3(Mathf.Clamp(h.transform.position.x, -8, 8), 0, Fighter.Back - .25f)); var at = h.transform.position; var close = new System.Collections.Generic.List<Ranked>(); int foes = 0, friends = 0;
            foreach (var f in Fighter.All) if (f is Ranked r && r != h && r.Alive && !r.Safe && !r.Carried && !(r is Hero { Guarding: true }) && (r is Hero ? friends++ < 2 : foes++ < 3)) { float a = close.Count * 1.9f + Mathf.PI / 2; r.Put(at + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * .2f); close.Add(r); }
            var was = close.ConvertAll(r => r.transform.position); float slid = 0, dome = 0, jump = 0, seconds = 0; int inside = 0; var left = close.ConvertAll(_ => 0f); var struck = close.ConvertAll(r => r.Striking);
            while (h.Guarding)
            {
                Nurse(); yield return null; if (!h.Guarding) break; seconds += Time.deltaTime; slid = Mathf.Max(slid, Gap(h.transform.position, at)); if (Fx.DomeAt(h, out var d)) dome = Mathf.Max(dome, Gap(d, at)); else dome = 9;
                for (int i = 0; i < close.Count; i++) { if (!close[i] || !close[i].Alive) continue; var now = close[i].transform.position; if (!close[i].Dashing && !close[i].Safe && !close[i].Striking && !struck[i]) jump = Mathf.Max(jump, Gap(now, was[i]) / Mathf.Max(.001f, Time.deltaTime)); was[i] = now; struck[i] = close[i].Striking; if (Gap(now, at) < .45f) left[i] += Time.deltaTime; }
            }
            foreach (var r in close) if (r && r.Alive && !r.Safe && !r.Carried && !r.Firm && !r.Showing.StartsWith("hit") && Gap(r.transform.position, at) < .45f) inside++; float longest = 0; foreach (float t in left) longest = Mathf.Max(longest, t);
            bool still = true; var end = h.transform.position; float jerk = 0; for (int i = 0; i < 8 && still; i++) { yield return null; still = !h.Safe && !h.Striking && !h.Stunned; if (still) jerk = Mathf.Max(jerk, Gap(h.transform.position, end) / Mathf.Max(.001f, Time.deltaTime)); end = h.transform.position; }
            log.WriteLine($"{name}, {friends} friends and {foes} enemies looked at, {close.Count} pressed against: in {seconds:0.00} s hero slid {slid:0.000} m, dome {dome:0.000} m {Say(slid < .02f && dome < .02f && seconds > .5f)}; {inside} inside at the end, longest {longest:0.00} s {Say(inside == 0)}; others moved at most {jump:0.0} m/s {Say(jump < 12)}; afterwards at most {jerk:0.0} m/s {Say(jerk < 9)}");
        }
        // Stunned means unable to act: skill 2 is ready, a blow and a star come, and it does not save the hero. Right after the stun it does.
        foreach (var h in Hero.Team.ToArray())
        {
            if (h.Kit.second is not Kit.Second.Dome) continue; string said = "not tried"; Foe Near_() { foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) return x; return null; }
            void Blow(Foe by) => h.Hurt(by, new Fighter.Strike { damage = .1f, force = .01f, push = 0 }, h.transform.position + Vector3.up * .8f);
            for (float from = Time.time; said == "not tried" && Time.time - from < 25;)
            {
                Nurse(); yield return null; var by = Near_(); if (!by || !h.Alive || h.Wait > 0 || h.Guarding || h.Casting || h.Safe || h.Stunned || h.Carried || h.Sheltered) continue;
                h.Fresh().Stagger(Vector3.zero, 1); float life = h.Health; Blow(by); bool saved = h.Guarding || h.Wait > 0; if (saved) { said = "CAME with the blow, WRONG"; break; } if (h.Health >= life) continue; h.Shot(by); bool held = h.Stunned && !h.Guarding && h.Wait <= 0; while (h.Alive && h.Stunned && !h.Safe) { Nurse(); held &= !h.Guarding && h.Wait <= 0; yield return null; }
                bool after = false; for (float t = 0; t < 2 && !after; t += Time.deltaTime) { Nurse(); by = Near_(); if (by && !h.Stunned && !h.Safe && !h.Guarding) Blow(by); after = h.Wait > 0; if (!after) yield return null; }
                if (held && !after) continue; said = $"{(held ? "did not come" : "CAME")} {Say(held)}, came with a blow after the stun {Say(after)}";
            }
            log.WriteLine($"skill 2 of the {h.job.ToString().ToLower()} while stunned: {said}");
        }
        // One body between two who stand firm.
        {
            var a = Hero.Team.Find(x => x.job == Job.Warrior); var b = Hero.Team.Find(x => x.job == Job.Knight); string said = "not tried";
            for (int n = 0; n < 8 && said == "not tried"; n++)
            {
                Foe mid = null; for (int i = 0; i < 240 && !mid; i++) { Nurse(); if (a.Alive && b.Alive && !a.Safe && !b.Safe && !a.Carried && !b.Carried) foreach (var f in Fighter.All) if (f is Foe { Alive: true, Safe: false, Striking: false, Dashing: false, Carried: false, Stunned: false } x && Judged.It(x)) { mid = x; break; } if (!mid) yield return null; } if (!mid) break;
                var spot = new Vector3(0, 0, .3f); a.Put(spot); b.Put(spot + Vector3.right * .9f); mid.Put(spot + Vector3.right * .45f); a.Stand(1.2f); b.Stand(1.2f); float slid = 0; bool off = false;
                for (float t = 0; t < 1.1f && !off; t += Time.deltaTime) { Nurse(); yield return null; off = !mid || !mid.Alive || mid.Dashing || mid.Downed; slid = Mathf.Max(slid, Mathf.Max(Gap(a.transform.position, spot), Gap(b.transform.position, spot + Vector3.right * .9f))); }
                a.Stand(0); b.Stand(0); if (off) continue; float near = Mathf.Min(Gap(mid.transform.position, a.transform.position), Gap(mid.transform.position, b.transform.position)); said = $"got out to {near:0.00} m {Say(near > .5f)}, the two slid {slid:0.000} m {Say(slid < .02f)}";
            }
            log.WriteLine($"one between two who stand firm: {said}");
        }
        for (int side = 0; side < 2; side++)
        {
            string who = side == 0 ? "hero" : "enemy", mini = "not tried", real = "not tried", both = "not tried", held = "not tried"; Ranked x = null; bool heavier = false; Fighter.Met = (f, what, _, _) => { if (f == x && what > Fighter.Impact.Mini) heavier = true; };
            IEnumerator Find() { x = null; for (int i = 0; i < 400 && !x; i++) { Nurse(); foreach (var f in Fighter.All) if (f is Ranked r && Judged.It(r) && r is Hero == (side == 0) && r.Alive && r.Unworn && !r.Stunned && !r.Carried && !r.Safe && !r.Firm && r is not Foe { Giant: true } && r is not Hero { Casting: true } && r.Showing != "dodge") { x = r; break; } if (!x) yield return null; } heavier = false; }
            void Blow(float force, float stop = .1f) { Fighter by = null; foreach (var y in Fighter.All) if (y.Alive && y is Hero != x is Hero) by = y; if (by) x.Take(by, new Fighter.Strike { damage = .1f, force = force / Mathf.Max(.05f, x.Open), push = 2, freeze = stop }, x.transform.position + Vector3.up * .8f); }
            for (int n = 0; n < 8 && mini == "not tried"; n++)
            {
                yield return Find(); if (!x) break; Blow(x.Toughness.single * 1.05f); float t = 0; bool stars = false, bar = false; while (x && x.Alive && x.Stunned && t < 3) { stars |= x.Dizzy; bar |= Hud.Drawn(x).stun >= 0; Nurse(); yield return null; t += Time.deltaTime; } if (stars || heavier || !x || !x.Alive || x.Safe || x.Firm) continue;
                mini = $"{t:0.00} s {Say(t > .25f && t < .45f)}, stars and bar {(bar ? "SHOWN, WRONG" : "hidden, ok")}";
            }
            // The stun is the dizziness. Whoever takes the last blow of a chain just before it ends keeps the short mini stun of that blow after it; whoever lies gets up after it.
            for (int n = 0; n < 8 && real == "not tried"; n++)
            {
                yield return Find(); if (!x) break; if (!InPicture(x)) { x.Put(Hero.One.transform.position + Vector3.right * (side == 0 ? -2 : 2)); yield return null; if (!x || !x.Alive || x.Safe || x.Firm) continue; }          // a bar is drawn only in the picture; mage and healer often stand further back
                x.Fresh().Stagger(Vector3.zero, .3f); float t = 0, air = 0, dizzy = -1; bool stars = true, bar = false, freed = false, lay = false; Fighter.Cleaned = f => freed |= f == x; float cut = x.StunLeft; Blow(x.Toughness.single * 1.2f, 0); both = $"after a hard blow {x.StunLeft:0.00} of {cut:0.00} s left {Say(x.StunLeft == cut)}";
                while (x && x.Alive && x.Stunned && t < 4) { stars &= x.Dizzy || t > Defence.Held - .05f; bar |= Hud.Drawn(x).stun >= 0; Nurse(); yield return null; t += Time.deltaTime; if (x && (x.transform.position.y > .01f || x.Aloft > .01f)) air += Time.deltaTime; if (x && !x.Dizzy && dizzy < 0) { dizzy = t - air; lay = x.Downed; } } Fighter.Cleaned = null; float floor = t - air; if (dizzy < 0) dizzy = floor; if (heavier || freed || floor > Defence.Held + .5f || !x || !x.Alive || x.Safe || x.Firm) continue; real = $"asked for .3 s: {floor:0.00} s on the floor and {air:0.00} s in the air, dizzy {dizzy:0.00} s {Say(Mathf.Abs(dizzy - Defence.Held) < .1f && (lay || floor - dizzy < Defence.Mini + .05f))}, stars {(stars ? "ok" : "MISSING, WRONG")}, bar {(bar ? "shown, ok" : $"MISSING, WRONG, in the picture {InPicture(x)}")}";
            }
            // Normal blows without end: how long is the body held by mini stuns alone?
            for (int n = 0; n < 5 && held == "not tried"; n++)
            {
                yield return Find(); if (!x) break; float longest = 0, now = 0, sum = 0, t = 0, next = 0; bool real_ = false; while (x && x.Alive && t < 5) { if ((next -= Time.deltaTime) < 0 && !x.Safe) { next = .2f; Blow(1); } Nurse(); yield return null; t += Time.deltaTime; if (x.Dizzy || heavier) { real_ = true; break; } if (x.Stunned) { now += Time.deltaTime; sum += Time.deltaTime; } else now = 0; longest = Mathf.Max(longest, now); }
                if (real_ && t < 2.5f) continue; held = $"longest {longest:0.00} s {Say(longest < .72f)}, {sum / Mathf.Max(.01f, t) * 100:0} % of {t:0.0} s {Say(sum < t * .4f)}";
            }
            log.WriteLine($"mini stun, {who}: {mini}"); log.WriteLine($"stun, {who}: {real}; {both}"); log.WriteLine($"five normal blows a second, {who}: held by mini stuns {held}");
        }
        Fighter.Met = null; Hero.Auto = auto;
    }

    /// <summary>What Afar notes about one fighter, or adds up for a side.</summary>
    class Eye { public bool close, swings, duel; public Fighter against; public float changed, struck, on = -9, alive, far, seen, hand, met, held, longest, shortest = 99; public int driven, changes, blows, hands, shots, beside, forced; }

    /// <summary>Light blows on heroes and enemies: what they do goes on. Enough of them, or a hard one, stop it. Others fight on meanwhile, so whoever is hit by somebody else in between is tried again.</summary>
    IEnumerator Flinches(StringWriter log, Func<string, IEnumerator> shot)
    {
        Fighter who = null; bool own = false, other = false; Fighter.Impact last = default; string[] names = { "hero", "enemy" }; bool auto = Hero.Auto; Hero.Auto = false;
        Fighter.Met = (x, what, _, _) => { if (x != who) return; if (own) last = what; else other = true; };
        void Hit(Fighter x, float force, bool heavy = false)
        {
            Fighter by = null; foreach (var y in Fighter.All) if (y.Alive && y is Hero != x is Hero && (!by || (y.transform.position - x.transform.position).sqrMagnitude < (by.transform.position - x.transform.position).sqrMagnitude)) by = y; if (!by) by = x is Foe ? Hero.One : x;
            own = true; x.Take(by, new Fighter.Strike { damage = 1, force = force / Mathf.Max(.05f, x.Open), push = 3, freeze = .1f, heavy = heavy, weight = heavy ? 1 : 0 }, x.transform.position + Vector3.up * .8f); own = false;
        }
        bool Ready(Fighter x, int side) => x.Alive && Judged.It(x) && x is Hero == (side == 0) && x is not Foe { Giant: true } && x.Unworn && !x.Stunned && !x.Carried && !x.Safe && x is not Hero { Guarding: true } and not Hero { Casting: true } && x.Health > 20;
        // A dodge, a guard or a stopped blow ends what somebody does as well; that is not the flinch.
        bool Disturbed() => other |= !who || !who.Alive || who.Safe || who.Dizzy || who is Hero { Guarding: true } || who.Showing is "block" or "dodge";
        IEnumerator Find(int side, Func<Fighter, bool> fits, int frames)
        {
            who = null; for (int i = 0; i < frames && !who; i++) { foreach (var x in Fighter.All) if (Ready(x, side) && fits(x)) { who = x; break; } if (!who) yield return null; }
            other = false;
        }
        for (int side = 0; side < 2; side++)
        {
            if (side == 0) foreach (var h in Hero.Team) h.Heal(999);
            // The action goes on: a blow lands, running and circling are not broken off.
            foreach (string what in new[] { "striking", "running", "circling" })
            {
                string said = "not tried, nobody was free for it";
                for (int n = 0; n < 8; n++)
                {
                    yield return Find(side, x => what == "striking" ? x.Striking : x.Showing == (what == "running" ? "run" : "idle") && Footwork.Target(x), 240); if (!who) break;
                    string was = who.Showing; Hit(who, who.Toughness.single * .3f); bool ok = last == Fighter.Impact.Flinch, landed = false;
                    if (what == "striking") { for (int i = 0; i < 180 && !Disturbed(); i++) { if (who.Stunned || !who.Striking) { landed = !who.Stunned && who.Showing == was; break; } yield return null; } ok &= landed; }
                    else for (int i = 0; i < 6 && !other; i++) { yield return null; if (!Disturbed()) ok &= !who.Stunned && !who.Carried && (who.Showing is "run" or "idle" || who.Striking); }
                    if (other || !who || !who.Alive) continue; said = ok ? "ok" : $"WRONG ({last}, {was} to {who.Showing}, stunned {who.Stunned})"; break;
                }
                log.WriteLine($"flinch {names[side]} while {what}: {said}");
            }
            // Many light ones break through.
            string many = "not tried";
            for (int n = 0; n < 8; n++)
            {
                yield return Find(side, x => true, 240); if (!who) break; int hits = 0; float part = who.Toughness.poise * .28f;
                for (; hits < 6 && !Disturbed() && who.Alive;) { Hit(who, part); hits++; if (last != Fighter.Impact.Flinch) break; for (int i = 0; i < 12 && !Disturbed(); i++) yield return null; }
                if (other || last == Fighter.Impact.Fall) continue; many = $"{(last == Fighter.Impact.Mini && hits == 4 && who.Stunned ? "ok" : "WRONG")}, through with number {hits} of 28 % each"; break;
            }
            log.WriteLine($"flinch {names[side]}, light blows in a row: {many}");
            // One above the threshold, and a heavy one.
            foreach (bool heavy in new[] { false, true })
            {
                string said = "not tried";
                for (int n = 0; n < 8; n++)
                {
                    yield return Find(side, x => x.Striking && !x.Unmovable && !x.Breathes, 240); if (!who) break; Hit(who, heavy ? 1 : who.Toughness.single * 1.05f, heavy); var want = heavy ? Fighter.Impact.Heavy : Fighter.Impact.Mini; bool ok = last == want && who.Stunned && !who.Striking; yield return null;
                    if (other) continue; said = ok && who.Stunned ? "ok" : $"WRONG ({last}, {who.Showing}, stunned {who.Stunned})"; break;
                }
                log.WriteLine($"flinch {names[side]}, {(heavy ? "heavy blow" : "one blow above the threshold")} during an own blow: {said}");
            }
        }
        foreach (var h in Hero.Team) h.Heal(999);
        for (int k = 0; k < 2; k++)
        {
            bool Seen(Fighter x) { var v = Camera.main.WorldToViewportPoint(x.transform.position + Vector3.up * .7f); return v.z > 0 && v.x > .15f && v.x < .85f; }
            yield return Find(0, x => x.Showing == "idle" && Seen(x), 400); if (!who) { log.WriteLine($"flinch{k}: no picture, nobody was free"); continue; }
            Hit(who, who.Toughness.single * (k == 0 ? .5f : 1.05f)); for (int i = 0; i < (k == 0 ? 1 : 8); i++) yield return null; var at = Camera.main.WorldToViewportPoint(who.transform.position + Vector3.up * .7f); log.WriteLine($"flinch{k}: {who.name}, {last}, {at.x * 100:0} % from the left, {at.y * 100:0} % from below"); yield return shot("flinch" + k);
        }
        Fighter.Met = null; Hero.Auto = auto;
    }

    /// <summary>Counts in the rounds what blows do to heroes and to enemies.</summary>
    class Blows
    {
        class Sum { public float alive, longest; public int hits, flinches, stuns, heavies, falls, blows, cut; }
        readonly System.Collections.Generic.SortedDictionary<int, int[]> rounds = new(); readonly System.Collections.Generic.SortedDictionary<string, int[]> kinds = new();          // hits by what they did: in every round, heroes first, then enemies; by the name of the blow
        readonly Sum[] sums = { new(), new() }; readonly System.Collections.Generic.Dictionary<Fighter, float> held = new(); readonly System.Collections.Generic.HashSet<Fighter> swinging = new();
        static int Side(Fighter x) => x is Hero ? 0 : 1;
        static string Name(Fighter.Strike s) => s.Last ? "last of the chain" : s.name switch { null => "lightning, shots, last of a burn", "hit7" when s.weight > 0 => "flying knee", _ => s.name };
        static string Shares(int[] n, int from = 0) { float all = Mathf.Max(1, n[from] + n[from + 1] + n[from + 2] + n[from + 3]) / 100f; return $"{n[from] + n[from + 1] + n[from + 2] + n[from + 3]} hits, {n[from] / all:0} % flinch, {n[from + 1] / all:0} % mini stun, {n[from + 2] / all:0} % heavy, {n[from + 3] / all:0} % deadly"; }
        public Blows() => Fighter.Met = (x, what, striking, blow) =>
        {
            if (!rounds.TryGetValue(Arena.Round, out var r)) rounds[Arena.Round] = r = new int[8]; r[Side(x) * 4 + (int)what]++;
            string name = $"on {(x is Hero ? "heroes" : "enemies")}, {Name(blow)}"; if (!kinds.TryGetValue(name, out var k)) kinds[name] = k = new int[4]; k[(int)what]++;
            var s = sums[Side(x)]; s.hits++; if (what == Fighter.Impact.Flinch) { s.flinches++; return; } if (striking) { s.cut++; if (swinging.Add(x)) s.blows++; }
            if (what == Fighter.Impact.Mini) { s.stuns++; if (!x.Dizzy) held.TryAdd(x, 0); } else { if (what == Fighter.Impact.Heavy) s.heavies++; else s.falls++; held.Remove(x); }
        };
        public void Look()
        {
            foreach (var x in Fighter.All)
            {
                if (!x.Alive) continue; var s = sums[Side(x)]; s.alive += Time.deltaTime; if (!x.Striking) swinging.Remove(x); else if (swinging.Add(x)) s.blows++;
                if (!held.TryGetValue(x, out var t)) continue; if (!x.Stunned || x.Dizzy) held.Remove(x); else { held[x] = t += Time.deltaTime; s.longest = Mathf.Max(s.longest, t); }
            }
        }
        public void Tell(StringWriter log)
        {
            Fighter.Met = null;
            for (int i = 0; i < 2; i++) { var s = sums[i]; log.WriteLine($"blows on {(i == 0 ? "heroes" : "enemies")}: {s.hits} hits, {100f * s.flinches / Mathf.Max(1, s.hits):0} % only flinched, {s.stuns} mini stuns ({s.stuns / Mathf.Max(.01f, s.alive) * 60:0.0} a minute each), {s.heavies} heavy, {s.falls} deadly, longest mini stun without a break {s.longest:0.00} s; own blows {s.blows}, interrupted {100f * s.cut / Mathf.Max(1, s.blows):0} %"); }
            foreach (var r in rounds) for (int i = 0; i < 2; i++) log.WriteLine($"blows in round {r.Key} on {(i == 0 ? "heroes" : "enemies")}: {Shares(r.Value, i * 4)}");
            foreach (var k in kinds) log.WriteLine($"blows {k.Key}: {Shares(k.Value)}");
        }
    }

    /// <summary>Measures how the fighters move while they are free to: do they slide, run on the spot, stand about, jump between running and circling?</summary>
    class Footwork
    {
        class One { public Vector3 at; public bool seen, ran, free, waits; public float still, changed = -9, fell, loose; public Fighter target; }
        class Sum { public float alive, free, slide, pushed, spot, still, longest, near = 99, far, begun, wait, worst, loose; public int stills, changes, quick, begins, waits, lost; public readonly float[] why = new float[5]; public readonly int[] pictures = new int[5]; }
        // Why somebody ran on the spot: the picture in which the run begins (after a blow or a stun, or out of circling), the edge of the court, neighbours who hold the runner back, a run that was meant to be slow, none of these.
        static readonly string[] causes = { "first picture of a run", "edge of the court", "held back by neighbours", "meant to be slow", "unknown" };
        static int Cause(Fighter x, bool begins)
        {
            if (begins) return 0; var p = x.transform.position; if (Mathf.Abs(p.x) > Fighter.Edge - .1f || p.z > Fighter.Back - .1f || p.z < Fighter.Front_ + .1f) return 1; if (x.Going.magnitude >= 1.2f) return 4;
            foreach (var y in Fighter.All) if (y != x && !y.Lying && Gap(x, y) < .8f) return 2; return 3;
        }
        readonly System.Collections.Generic.Dictionary<Fighter, One> all = new(); readonly Sum[] sums = { new(), new(), new() }; static readonly string[] names = { "heroes", "enemies", "throwers" }; readonly Blows blows = new();

        public static Fighter Target(Fighter x) => x is Hero h ? h.Chosen : x is Foe f ? f.Prey : null;
        public static string Name(Fighter x) => x ? x.name + (x is Foe { Thrower: true } ? " (thrower)" : "") : "nobody";
        static float Gap(Fighter a, Fighter b) { var d = a.transform.position - b.transform.position; d.y = 0; return d.magnitude; }

        /// <summary>After a pause the last places are too old to tell a speed.</summary>
        public void Skip() { foreach (var o in all.Values) o.seen = false; }

        public void Look(StringWriter log)
        {
            float dt = Time.deltaTime; if (dt <= 0) return; blows.Look();
            foreach (var x in Fighter.All)
            {
                if (!all.TryGetValue(x, out var o)) all[x] = o = new One(); if (!x.Alive) { o.waits = o.seen = false; o.target = null; continue; }
                var s = sums[x is Hero ? 0 : x is Foe { Thrower: true } ? 2 : 1]; var target = Target(x); if (target && !target.Alive) target = null; s.alive += dt;
                var gone = x.transform.position - o.at; gone.y = 0; float speed = gone.magnitude / dt; bool known = o.seen; o.at = x.transform.position; o.seen = true;
                // The own opponent has fallen: how long until this one goes for the next?
                if (!o.waits && o.target is { Alive: false }) { o.waits = true; o.fell = Time.time; o.loose = 0; }
                bool runs = x.Showing == "run", free = (runs || x.Showing == "idle") && !x.Stunned && !x.Carried && x is not Hero { Guarding: true } and not Hero { Casting: true } and not Hero { Rushing: true };
                if (o.waits)
                {
                    if (free) o.loose += dt;
                    if (target && (runs || x.Striking || Gap(x, target) < 2.9f && x.Going.magnitude > .25f)) { float t = Time.time - o.fell; s.wait += t; s.worst = Mathf.Max(s.worst, t); s.loose += o.loose; s.waits++; o.waits = false; }
                    else if (!target && Foe.Left == 0) { s.lost++; o.waits = false; }          // the round is over
                }
                o.target = target;
                if (!free || !target || !known) { o.free = false; o.still = 0; continue; }
                s.free += dt; float gap = Gap(x, target), own = x.Going.magnitude;
                if (!runs && own > Fighter.Stride + .1f) s.slide += dt; if (!runs && (x.Going - x.Steps).magnitude > .4f) s.pushed += dt; if (runs && speed < 1) { s.spot += dt; int why = Cause(x, !(o.free && o.ran)); s.why[why] += dt; s.pictures[why]++; }
                float near = 99; foreach (var y in Fighter.All) if (y.Alive && y is Hero != x is Hero) near = Mathf.Min(near, Gap(x, y));
                if (!runs && speed < .2f && near < 2.9f) { float was = o.still; o.still += dt; if (o.still > 1) { s.still += was > 1 ? dt : o.still; if (was <= 1) s.stills++; s.longest = Mathf.Max(s.longest, o.still); } } else o.still = 0;
                if (o.free && runs != o.ran)
                {
                    s.changes++; if (Time.time - o.changed < .5f) s.quick++; o.changed = Time.time;
                    if (!runs) { s.begins++; s.begun += gap; s.near = Mathf.Min(s.near, gap); s.far = Mathf.Max(s.far, gap); }
                }
                o.free = true; o.ran = runs;
            }
        }

        public void Tell(StringWriter log)
        {
            blows.Tell(log); for (int i = 0; i < 3; i++)
            {
                var s = sums[i]; float free = Mathf.Max(.01f, s.free) / 100; if (s.alive <= 0) { log.WriteLine($"footwork {names[i]}: none seen"); continue; }
                log.WriteLine($"footwork {names[i]}: {s.alive:0} s alive, {s.free:0} s of it free to move; of that sliding {s.slide / free:0.0} %, pushed without steps {s.pushed / free:0.0} %, running on the spot {s.spot / free:0.0} %, standing over 1 s in reach {s.still / free:0.0} % ({s.stills} times, longest {s.longest:0.0} s)");
                if (s.spot > 0) log.WriteLine($"footwork {names[i]}: on the spot because of: " + string.Join(", ", causes.Select((c, k) => $"{c} {s.why[k] / s.spot * 100:0} % ({s.pictures[k]} pictures)")));
                log.WriteLine($"footwork {names[i]}: run and circle change {s.changes / s.alive * 60:0.0} times a minute, {s.quick} of {s.changes} within half a second; circling begins at {(s.begins > 0 ? $"{s.begun / s.begins:0.00} m ({s.near:0.00} to {s.far:0.00})" : "-")}");
                log.WriteLine($"footwork {names[i]}: next opponent after {(s.waits > 0 ? $"{s.wait / s.waits:0.00} s, free to move {s.loose / s.waits:0.00} s of it, longest {s.worst:0.00} s" : "-")} ({s.waits} times, {s.lost} times nobody was left)");
            }
        }
    }

    /// <summary>Burn and a stun on a hero and on an enemy: are the segments and the remaining times on the screen right?</summary>
    IEnumerator Status(StringWriter log, Func<string, IEnumerator> shot)
    {
        bool plain = Hero.Plain; Hero.Plain = true; Hero hero = null; Foe foe = null; var cam = Camera.main;          // plain: no dome and no dodge that would end the stun
        bool Seen(Fighter f) { var v = cam.WorldToViewportPoint(f.transform.position + Vector3.up); return v.z > 0 && v.x > .1f && v.x < .9f; }
        for (int i = 0; i < 1500; i++)
        {
            hero = Hero.Team.Find(h => h.Alive && !h.Casting && !h.Guarding && !h.Safe && Seen(h)); foe = null; foreach (var f in Fighter.All) if (f is Foe x && x.Alive && !x.Dizzy && Hud.Drawn(x).stun < 0 && x.Health > 60 && Seen(x) && (!foe || x.Health > foe.Health)) foe = x;
            if (hero && foe) break; yield return null;
        }
        if (!hero || !foe) { log.WriteLine("status: nobody to try it on"); Hero.Plain = plain; yield break; }
        hero.Heal(999); foe.Hurt(hero, new Fighter.Strike { damage = 1, push = 1, weight = 1 }, foe.transform.position + Vector3.up * .7f); for (int i = 0; i < 6; i++) yield return null;
        if (foe && foe.Alive) log.WriteLine(foe.Dizzy ? "status flinch: somebody else stunned it meanwhile, not judged" : $"status flinch: stunned {foe.Stunned}, control bar {(Hud.Drawn(foe).stun < 0 ? "hidden, ok" : "SHOWN, WRONG")}");
        Fighter[] both = { hero, foe }; string[] names = { "hero", "enemy" };
        // First everything at once.
        for (int k = 0; k < 2; k++) if (both[k] && both[k].Alive) { var f = both[k]; var by = both[1 - k]; f.Ignite(by, 0, 0); f.Ignite(by, 8, k == 0 ? 4 : 3); f.Fresh().Stagger(Vector3.zero, 2.4f); }
        yield return Wait(.3f); yield return Even(); Look("start"); yield return shot("status0");
        // Every stun lasts Defence.Held, whatever is asked for; a second one while it runs does not make it longer (Design/REACTIONS.md).
        for (int k = 0; k < 2; k++)
            if (both[k] && both[k].Alive && both[k].Dizzy)
            {
                var f = both[k]; float runs = f.StunLeft; f.Fresh().Stagger(Vector3.zero, .2f); bool least = f.StunLeft == runs && f.StunFull == Defence.Held; f.Fresh().Stagger(Vector3.zero, 3); bool most = f.StunLeft == runs && f.StunFull == Defence.Held;
                log.WriteLine($"status {names[k]}: a second stun while one of {Defence.Held} s runs, asked for .2 s: not changed {(least ? "ok" : "WRONG")}, asked for 3 s: not longer {(most ? "ok" : "WRONG")}");
            }
            else log.WriteLine($"status {names[k]}: stun over too early, second stun not tried");
        // A weaker and shorter one changes nothing, a stronger one makes it stronger but not shorter.
        for (int k = 0; k < 2; k++)
            if (both[k] && both[k].Alive && both[k].Burning)
            {
                var f = both[k]; var by = both[1 - k]; float time = f.BurnTime, left = f.BurnLeft; f.Ignite(by, .5f, .5f); bool kept = f.BurnTime == time && f.BurnLeft == left;
                f.Ignite(by, .5f, left / time + 1); bool strong = f.BurnTime == time && Mathf.Abs(f.BurnLeft - left - time) < .01f; log.WriteLine($"status {names[k]}: weaker burn {(kept ? "ok" : "WRONG")}, stronger burn {(strong ? "ok" : "WRONG")}");
            }
        var stun = new float[2]; var burn = new float[2]; var had = new float[2]; for (int k = 0; k < 2; k++) if (both[k]) { had[k] = both[k].Health; stun[k] = both[k].StunLeft; burn[k] = both[k].BurnTime; }
        float went = 0; for (float real = 0; went < 1 || real < .3f && went < 2; real += Time.unscaledDeltaTime) { went += Time.deltaTime; yield return null; }
        for (int k = 0; k < 2; k++)
        {
            if (!both[k] || !both[k].Alive) { log.WriteLine($"status {names[k]}: fell before the end"); continue; }
            var f = both[k]; bool Ran(float was, float now, float fresh) => now > was - went - .02f && now < Mathf.Max(was - went, fresh) + .02f; bool dots = Ran(burn[k], f.BurnTime, Hero.BurnLasts);          // fresh: the longest one of a hero, who may hit in between; it may lengthen the time, never shorten it
            float ran = stun[k] - f.StunLeft;          // while a blow freezes the body the stun stands still too, so it may run less than the clock
            log.WriteLine($"status {names[k]} after {went:0.00} s: burn {burn[k]:0.00} to {f.BurnTime:0.00} {(dots ? "ok" : "WRONG")}, stun {stun[k]:0.00} to {f.StunLeft:0.00} {(ran > 0 && ran < went + .02f ? "ok" : ran <= 0 && f.Health < had[k] - 20 ? "begun anew by an ultimate, not judged" : "WRONG")}");
        }
        yield return Even(); Look("later"); yield return shot("status1");
        for (int i = 0; i < 240 && (hero.Dizzy || foe && foe.Dizzy); i++) yield return null; yield return Wait(.35f); yield return Even(); Look("after the stun"); yield return shot("status2");
        // One that begins anew lasts as long as every stun.
        for (int k = 0; k < 2; k++) if (both[k] && both[k].Alive && !both[k].Dizzy) { both[k].Fresh().Stagger(Vector3.zero, .2f); log.WriteLine($"status {names[k]}: a new stun, asked for .2 s: {both[k].StunLeft:0.00} s {(both[k].StunLeft == Defence.Held ? "ok" : "WRONG")}"); }
        // More burn than health: the segment ends where the health ends.
        if (hero.Alive)
        {
            for (int tries = 0; tries < 5 && (tries == 0 || hero.BurnTime <= 0) && hero.Alive; tries++) { hero.Ignite(foe, 100, hero.maxHealth * .02f); yield return Wait(1.3f); }          // Celestia may take it off: once more
            foreach (bool below in new[] { false, true }) { var d = Hud.Drawn(hero, below); if (d.life < 0) log.WriteLine("status too much burn: bar not drawn"); else log.WriteLine($"status too much burn, {(below ? "block" : "bar")}: segment {d.burn:0.000} of life {d.life:0.000} {(Mathf.Abs(d.burn - d.life) < .01f ? "ok" : "WRONG")}"); }
            hero.Ignite(foe, 0, 0); if (hero.Alive) log.WriteLine($"status taken away: {(hero.BurnTime == 0 ? "ok" : "WRONG")}");
        }
        // Burn kills, and is over then.
        Foe last = null; for (int i = 0; i < 900 && !last; i++) { foreach (var f in Fighter.All) if (f is Foe x && x.Alive) last = x; if (!last) yield return null; }
        if (last) { last.Ignite(hero, 5, 9999); for (int i = 0; i < 4; i++) yield return null; log.WriteLine($"status deadly burn: {(!last.Alive && last.BurnTime == 0 && last.StunLeft == 0 ? "ok" : "WRONG")}"); }
        Hero.Plain = plain;

        // How wide the burn must be, as the bar cuts it (Toll in HudRow.cs): at most the health that is left.
        float Due(Fighter f) => Mathf.Min(f.Health, f.BurnLeft) / f.maxHealth;
        // A fresh burn in between makes the segment grow for a moment, and the bar of a stun that has just ended fades out. Usually nothing is waited for; a second at most, then Look tells what is wrong.
        IEnumerator Even() { for (float t = 0; t < 1 && (Grows(both[0]) || Grows(both[1])); t += Time.unscaledDeltaTime) yield return null; }
        bool Grows(Fighter f)
        {
            if (!f || !f.Alive) return false; var d = Hud.Drawn(f); if (d.life < 0) return false; var due = Due(f); return Mathf.Abs(d.burn - due) > .008f || !f.Dizzy && d.stun >= 0;
        }
        // The bars move by the real clock, which runs differently from the clock of the test.
        IEnumerator Wait(float seconds) { for (float t = 0; t < seconds; t += Time.unscaledDeltaTime) yield return null; }
        void Look(string when)
        {
            for (int k = 0; k < 2; k++)
            {
                var f = both[k]; if (!f || !f.Alive) { log.WriteLine($"status {when}, {names[k]}: fell"); continue; }
                foreach (bool below in new[] { false, true })
                {
                    if (below && k == 1) continue; var d = Hud.Drawn(f, below); if (d.life < 0) { log.WriteLine($"status {when}, {names[k]}: bar not drawn"); continue; }
                    float fire = Due(f); float part = f.StunFull > 0 ? f.StunLeft / f.StunFull : -1; bool same = Mathf.Abs(d.burn - fire) < .012f && (below || part < 0 && d.stun < 0 || Mathf.Abs(d.stun - part) < .03f);
                    log.WriteLine($"status {when}, {names[k]} {(below ? "block" : "bar")}: life {d.life:0.000}, burn {d.burn:0.000} of {fire:0.000}, stun {d.stun:0.00} of {part:0.00} {(same ? "ok" : "WRONG")}");
                }
            }
        }
    }

    /// <summary>Last Ember: one blow given and one taken at full, middle and low health, against the numbers in Kit, and the health she steals. Each pair happens within one picture, so nothing else of the fight counts in.</summary>
    IEnumerator Embers(StringWriter log, Func<string, IEnumerator> shot)
    {
        bool plain = Hero.Plain; Hero.Plain = true; Hero hero = null; Foe foe = null;
        for (int i = 0; i < 1500; i++) { hero = Hero.Team.Find(h => h.job == Job.Warrior && h.Alive && !h.Casting && !h.Guarding && !h.Safe); foe = null; foreach (var f in Fighter.All) if (f is Foe x && x.Alive && (!foe || x.Health > foe.Health)) foe = x; if (hero && foe && foe.Health > 40) break; yield return null; }          // Last Ember is the warrior's
        if (!hero || !foe || foe.Health <= 40) { log.WriteLine("ember: nobody to try it on"); Hero.Plain = plain; yield break; }
        bool gives = Formation.Gives; Formation.Gives = false; yield return null;          // the numbers below are hers alone, without what her column gives
        float had = hero.Health / hero.maxHealth; var k = hero.Kit;
        foreach (float life in new[] { 1, .6f, .2f })
        {
            if (!hero.Alive || !foe || !foe.Alive) { log.WriteLine($"ember at {life * 100:0} %: somebody fell, not tried"); continue; }
            float awake = Mathf.Clamp01((1 - life) / (1 - Kit.EmberFull)), give = 4 * k.might * hero.Grown * (1 + Hero.Step(Kit.EmberAttack, awake) * Fighter.StackWorth / 100f) * foe.Open, take = 10 * k.soak * (1 - Hero.Step(Kit.EmberDefense, awake) * Fighter.StackWorth / 100f), due; hero.Leave(life);
            float a = foe.Health, own = hero.Health; foe.Take(hero, hero.Strong(new Fighter.Strike { damage = 4, push = 1 }), foe.transform.position + Vector3.up * .7f); float gave = a - foe.Health, drunk = hero.Health - own; due = gave * Kit.EmberLeech * awake;
            hero.Leave(life); own = hero.Health; foe.Cleanse(); hero.Take(foe, new Fighter.Strike { damage = 10, push = 1 }, hero.transform.position + Vector3.up * .7f); float took = own - hero.Health; hero.Leave(life);
            log.WriteLine($"ember at {life * 100:0} % health, {hero.Stacks} stacks after the blow: dealt {gave:0.00} of {give:0.00} {(Mathf.Abs(gave - give) < .02f ? "ok" : "WRONG")}, taken {took:0.00} of {take:0.00} {(Mathf.Abs(took - take) < .02f ? "ok" : "WRONG")}, life steal {drunk:0.000} of {due:0.000}, {(gave > 0 ? drunk / gave * 100 : 0):0} % of the damage {(Mathf.Abs(drunk - due) < .01f && (life < 1 || drunk == 0) ? "ok" : "WRONG")}"); for (int i = 0; i < 30; i++) yield return null;
        }
        // The glow around her grows in its own time.
        for (float t = 0; t < 1.9f; t += Time.unscaledDeltaTime) { hero.Leave(.2f); yield return null; }
        if (hero.Alive) { int up = Hud.Count(hero, Fighter.Mark.AttackUp), guard = Hud.Count(hero, Fighter.Mark.DefenseUp); log.WriteLine($"ember in the block: attack {up} of {hero.AttackStacks}, defense {guard} of {hero.DefenseStacks} {(up > 0 && guard > 0 && up == hero.AttackStacks && guard == hero.DefenseStacks ? "ok" : "WRONG")}"); log.WriteLine($"ember glow around her {Kindle.Shown(hero):0.00} of {hero.Ember:0.00} {(Mathf.Abs(Kindle.Shown(hero) - hero.Ember) < .12f ? "ok" : "WRONG")}"); if (foe && foe.Alive) { foe.Take(hero, hero.Strong(new Fighter.Strike { damage = 6, push = 1 }), foe.transform.position + Vector3.up * .7f); for (int i = 0; i < 18; i++) yield return null; log.WriteLine($"ember sparks on their way back {Kindle.Flying} {(Kindle.Flying > 0 ? "ok" : "WRONG")}"); } yield return shot("ember"); hero.Leave(had); } else { log.WriteLine("ember: she fell before the picture"); hero.Rise(had); } Formation.Gives = gives;
        Hero.Plain = plain;
    }

    /// <summary>Takes the pictures of the four skills out of the real effects: Assets/UI/skills.png, two by two fields.</summary>
    IEnumerator Skills()
    {
        FindAnyObjectByType<Arena>().StopAllCoroutines(); Time.captureFramerate = 60; Hero.Plain = true; for (int i = 1; i < Hero.Team.Count; i++) Destroy(Hero.Team[i].gameObject); const int Size = 512; yield return null;
        var at = new Vector3(400, 0, 0); var eye = new GameObject("Eye").AddComponent<Camera>(); eye.clearFlags = CameraClearFlags.SolidColor; eye.backgroundColor = new Color(.085f, .008f, .016f); eye.fieldOfView = 14; eye.farClipPlane = 60; eye.enabled = false; var rt = new RenderTexture(Size * 2, Size * 2, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 4 }; eye.targetTexture = rt; eye.enabled = true;
        var sheet = new Texture2D(Size * 2, Size * 2, TextureFormat.RGB24, false); var end = new WaitForEndOfFrame(); var P = Blaze.P; var skin = new MaterialPropertyBlock(); var burst = Shader.PropertyToID("_Burst"); var fist = Forge.Fist(); var plates = Forge.Plates(); var far = new Material(Fx.Plates) { renderQueue = 2990 }; var near = new Material(Fx.Plates) { renderQueue = 3012 }; far.SetFloat("_Side", 1); near.SetFloat("_Side", 2); var dragon = new Dragon();
        for (int n = 0; n < 4; n++)
        {
            for (int f = 0; f < 60; f++)
            {
                var view = FollowCam.View; Vector3 u = view * Vector3.right, w = view * Vector3.up, back = FollowCam.Near; float t = f / 60f; float wide = 3; var mid = at + Vector3.up * .5f;
                if (n == 0)
                {
                    wide = 2.75f; mid = at + Vector3.up * .48f; skin.SetVector(burst, new Vector4(1, 7, 0, .25f)); skin.SetVector("_HitAt", at + new Vector3(.7f, .9f, -.8f)); var m = Matrix4x4.TRS(at, Quaternion.Euler(0, 20, 0), new Vector3(1.05f, 1.35f, 1.05f)); Graphics.DrawMesh(plates, m, far, 0, null, 0, skin, false, false); Graphics.DrawMesh(plates, m, near, 0, null, 0, skin, false, false);
                    for (int i = 0; i < 19; i++) { float a = Mathf.PI * i / 18, c = Mathf.Cos(a), s = Mathf.Sin(a); var foot = mid + u * c * 1.06f + w * (s * 1.02f - .26f) - back * .2f; var up = (u * c * .5f + w * (.4f + s)).normalized; for (int k = 0; k < 6; k++) P[k] = foot + up * (.46f * (k / 5f - .2f)) + u * (.1f * Mathf.Sin(t * 9 + i * 2) * k * k / 25f); Blaze.Strip(6, .13f, .02f, 1, .95f, i * 3); }
                }
                else if (n == 1)
                {
                    // It comes winding out of the depth and turns its head to us.
                    float a = -5.6f + 7.4f * t, bend = Mathf.Lerp(.86f, .10f, Mathf.SmoothStep(0, 1, (t - .55f) / .45f)), out_ = Mathf.Max(0, t - .55f) / .45f; wide = 2.3f; mid = at + w * .04f; dragon.Go(at + u * (Mathf.Cos(a) * bend - .16f * out_) + w * (Mathf.Sin(a) * bend * .92f + .02f * out_) + back * (t * .5f + 1.5f * out_ * out_)); dragon.Draw(Fx.Molten, .20f, 5.4f, 0);
                    for (int i = 0; i < 12; i++) { float q = i * .5236f + 1, r = .55f + .25f * Mathf.Sin(i * 2.4f); for (int k = 0; k < 9; k++) { float s = k / 8f; P[k] = at - back * .8f + u * (Mathf.Cos(q + s * .8f) * r * (.8f + s)) + w * (Mathf.Sin(q + s * .8f) * r * (.8f + s)); } Blaze.Strip(9, .16f, .25f, 1, .35f, i * 4); }
                }
                else
                {
                    // 2: the fist raised in a flame. 3: it flies past with a long tail.
                    var way = n == 2 ? w : (u * .92f + w * .28f + back * .45f).normalized; mid = at + (n == 2 ? -w * .02f : -way * .32f); wide = n == 2 ? 2.35f : 2.3f; float big = n == 2 ? .98f : 1.0f; skin.SetVector(burst, new Vector4(0, 0, 3 + n, 0)); Graphics.DrawMesh(fist, Matrix4x4.TRS(at, Quaternion.LookRotation(way, n == 2 ? back : back * .8f + w * .5f), Vector3.one * big), Fx.Molten, 0, null, 0, skin, false, false); Vector3 x = Vector3.Cross(way, back).normalized, y = Vector3.Cross(way, x);
                    for (int i = 0; i < 16; i++) { float a = i * .3927f, r = n == 2 ? .62f : .50f; var rim = x * Mathf.Cos(a) + y * Mathf.Sin(a); for (int k = 0; k < 11; k++) { float s = k / 10f, sway = 1 + .22f * Mathf.Sin(s * 8 - t * 20 + i); P[k] = n == 2 ? at - way * (.85f - 1.95f * s) - back * 1.1f + rim * (r * 1.25f * sway * (1.05f - .75f * s * s)) : at + way * (.25f - 2.1f * s) + rim * (r * sway * (1 - .7f * s)); } Blaze.Strip(11, .22f, .04f, 1, .85f, i * 4); }
                }
                Vector4 none = Vector4.zero; Shader.SetGlobalFloat("_Impact", 0); eye.transform.SetPositionAndRotation(mid + back * (wide / 2 / Mathf.Tan(7 * Mathf.Deg2Rad)), view); if (f < 59) yield return null;          // the last one is read in the same picture it is drawn in
            }
            yield return end; var was = RenderTexture.active; RenderTexture.active = rt; var one = new Texture2D(Size * 2, Size * 2, TextureFormat.RGB24, false); one.ReadPixels(new Rect(0, 0, Size * 2, Size * 2), 0, 0); RenderTexture.active = was; var px = one.GetPixels(); var small = new Color[Size * Size];
            for (int y = 0; y < Size; y++) for (int x = 0; x < Size; x++) { int q = y * 2 * Size * 2 + x * 2; var c = (px[q] + px[q + 1] + px[q + Size * 2] + px[q + Size * 2 + 1]) / 4; float dx = x / (Size - 1f) - .5f, dy = y / (Size - 1f) - .5f, r = dx * dx + dy * dy; small[y * Size + x] = c + new Color(.34f, .05f, .03f) * (Mathf.Max(0, 1 - r * 4.5f) * Mathf.Clamp01(1 - c.maxColorComponent * 2)); }
            sheet.SetPixels(n % 2 * Size, (1 - n / 2) * Size, Size, Size, small);
        }
        File.WriteAllBytes("Assets/UI/skills.png", sheet.EncodeToPNG()); File.WriteAllText(folder + "/log.txt", "skills ok"); Time.captureFramerate = 0;
    }

    IEnumerator Run()
    {
        Directory.CreateDirectory(folder);
        Time.captureFramerate = 60;                   // every picture is exactly 1/60 s of play
        var log = new StringWriter(); int before = Arena.Best, sky = Weather.Kind; bool saved = false; float calm = 0, slow = 0; int slowAt = 0;          // saving a picture takes about 65 ms: time is told apart for pictures that were saved and those that were not
        for (int f = 0; f < (combo ? 660 : 1420); f++)
        {
            var hero = Hero.One; float took = Time.unscaledDeltaTime * 1000; if (!saved && f > 0) { calm = took; if (took > slow) { slow = took; slowAt = f; } }
            if (hero)
            {
                sunk.TryGetValue(hero.Showing, out var was); sunk[hero.Showing] = Mathf.Max(was, hero.Sunk);
                Fighter near = null; float best = 99;
                foreach (var x in Fighter.All) if (x is Foe && x.Alive && (x.transform.position - hero.transform.position).magnitude is var d && d < best) { best = d; near = x; }
                if (!combo && f % 210 == 0) Weather.Set(new[] { 4, 1, 2, 3, 0 }[f / 210 % 5]); if (!combo && f == 480) Weather.Thunder();          // every weather is seen once
                TouchPad.Demo = Vector2.zero;                                      // she fights by herself; here only the moments that must be seen are called
                if (f == 1) { Hero.Plain = combo; Hero.Auto = !combo; Fx.Speed = 1; if (combo) foreach (var h in Hero.Team) if (h != hero) Destroy(h.gameObject); }
                if (!combo && f == 60) hero.Fill(); if (!combo && f == 1080) Hud.Open("pause"); if (!combo && f == 1100) Hud.Open("heroes"); if (!combo && f == 1120) Hud.Open("");
                foreach (var h in Hero.Team) if (h.Showing is "idle" or "run" && f % 60 == 0 && f < 1080) log.WriteLine($"  {f} {h.job} {h.Health:0}/{h.maxHealth:0} power {h.Power:0.00} at {h.transform.position.x:0.0} {h.transform.position.z:0.0}");
                if (Hero.Blocks + Hero.Dodges + Hero.Slams is var done && done != turn) { turn = done; until = f + 50; }
                if (f % 170 == 120 && !combo && near is Foe thrower) thrower.Shoot();
                if (f > 1140 && !combo && f % 8 == 0 && hero.Alive && FindAnyObjectByType<Foe>() is { } last) { Hero.Plain = true; hero.Hurt(last, new Fighter.Strike { damage = 9999, push = 4, freeze = .1f, heavy = true }, hero.transform.position + Vector3.up); }     // at the end her defeat is seen
                if (combo && hero.Showing != said) log.WriteLine($"{f} {said = hero.Showing} at {hero.transform.position.x:0.0}");
                if (f % 30 == 0) log.WriteLine($"{f}: hero {hero.Health:0} power {hero.Power:0.00} foes {Foe.Left} near {best:0.0} blocks {Hero.Blocks} dodges {Hero.Dodges} counters {Hero.Counters} fires {Hero.Fires} flights {Hero.Flights} foe blocks {Foe.Guards} deflects {Hero.Deflects} slams {Hero.Slams} calls {Hero.Calls} round {Arena.Round} coming {Arena.Coming} ms {calm:0}{(saved ? $" (now {took:0}, a picture was saved)" : "")} slowest {slow:0} at {slowAt} tris {Triangles / 1000}k draws {Draws} stacks {hero.Stacks}"); if (f % 30 == 0) slow = 0;
                if (Foe.Left > 0) foreach (var x in Fighter.All) if (x is Foe && x.Health < x.maxHealth && f % 10 == 0) log.WriteLine($"  {f} {hero.Showing}: enemy {x.Health:0} at {x.transform.position.x - hero.transform.position.x:0.0}");
            }
            saved = false; if (f < until && single++ < 130) { saved = true; ScreenCapture.CaptureScreenshot($"{folder}/f{f}.png"); }      // one stretch without gaps, to judge single frames
            else if (f > 60 && f % 5 == 0 && shots < 280) { saved = true; ScreenCapture.CaptureScreenshot($"{folder}/{shots++:000}.png"); }
            yield return null;
        }
        foreach (var s in sunk) log.WriteLine($"soles below the floor before lifting: {s.Key} {s.Value * 100:0.0} cm");
        Weather.Set(sky); Arena.Forget(before); ScreenCapture.CaptureScreenshot(folder + "/end.png"); yield return null; yield return null;
        File.WriteAllText(folder + "/log.txt", log.ToString());
        Time.captureFramerate = 0;
        TouchPad.Demo = Vector2.zero;
        if (!Application.isEditor) Application.Quit();
    }
}
