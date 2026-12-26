using System;
using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>Only for checks: started with "-demo folder" the game plays itself, saves pictures and quits.</summary>
public class Autopilot : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod]
    static void Begin()
    {
        bool show = false, combo = false, touch = false; Hero.Plain = false; Hero.Blocks = Hero.Dodges = Hero.Counters = Hero.Deflects = Hero.Slams = Hero.Fires = Hero.Flights = Hero.Calls = 0;      // the editor keeps them from the last run
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-demo");
        string folder = i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        if (Application.isEditor && File.Exists("Logs/demo.txt")) { string word = File.ReadAllText("Logs/demo.txt").Trim(); show = word == "show"; combo = word == "combo"; touch = word == "touch"; File.Delete("Logs/demo.txt"); folder = show ? "Logs/show" : "Logs/demo"; }
        if (folder == null) return;
        var a = new GameObject("Autopilot").AddComponent<Autopilot>();
        a.folder = folder; a.combo = combo;
        DontDestroyOnLoad(a.gameObject);
        a.StartCoroutine(touch ? a.Touch() : show ? a.Show() : a.Run());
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
        var hero = Hero.One; Hero.Plain = true; foreach (var h in Hero.Team) if (h != hero) h.gameObject.SetActive(false);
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

    /// <summary>Touches the buttons like a finger would, then lets the endless fight run quickly until the team falls.</summary>
    IEnumerator Touch()
    {
        Directory.CreateDirectory(folder); var log = new StringWriter(); int before = Arena.Best; bool auto = Hero.Auto; float speed = Fx.Speed; Time.captureFramerate = 60; for (int i = 0; i < 90; i++) yield return null;
        string At(float x, float y)           // x from the left, y from below, in parts of the screen; tells what was touched
        {
            var e = new UnityEngine.EventSystems.PointerEventData(UnityEngine.EventSystems.EventSystem.current) { position = new Vector2(x * Screen.width, y * Screen.height), pointerId = 1 }; var hits = new System.Collections.Generic.List<UnityEngine.EventSystems.RaycastResult>();
            UnityEngine.EventSystems.EventSystem.current.RaycastAll(e, hits); if (hits.Count == 0) return "nothing"; var on = UnityEngine.EventSystems.ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, e, UnityEngine.EventSystems.ExecuteEvents.pointerDownHandler); return on ? on.GetComponent<Tap>() ? "button" : on.name : "no handler";
        }
        float Card(int i) => .5f + (-212 + (i - 3) * 138) / 1080f / ((float)Screen.width / Screen.height); float Right(float x) => 1 - x / 1080f / ((float)Screen.width / Screen.height);
        Hero.Auto = false; Fx.Speed = 1; var mage = Hero.Team[3]; string s = At(Card(3), .1f); yield return null; log.WriteLine($"card 4 not ready: {s}, leader {Hero.One.job}, calls {Hero.Calls}");
        while (Foe.Left < 2) yield return null; mage.Fill(); At(Card(3), .1f); for (int i = 0; i < 70; i++) yield return null; log.WriteLine($"card 4 ready: caller {(Hero.Caller ? Hero.Caller.job.ToString() : "none")}, calls {Hero.Calls}, power {mage.Power:0.00}");
        At(Card(0), .1f); yield return null; Hero.One.Fill(); yield return null; At(Right(110), .1f); for (int i = 0; i < 40; i++) yield return null; log.WriteLine($"big button: caller {Hero.Caller.job}, calls {Hero.Calls}, power {Hero.Team[0].Power:0.00}");
        At(Right(310), .93f); yield return null; log.WriteLine($"speed {Fx.Speed}"); At(Right(200), .93f); yield return null; log.WriteLine($"auto {Hero.Auto}");
        At(Right(90), .93f); yield return null; yield return null; float held = Time.time; for (int i = 0; i < 10; i++) yield return null; ScreenCapture.CaptureScreenshot(folder + "/pause.png"); yield return null; yield return null; log.WriteLine($"paused {Fx.Paused}, time stands {Mathf.Approximately(held, Time.time)}");
        At(.5f, .51f); yield return null; At(.15f, .30f); yield return null; yield return null; ScreenCapture.CaptureScreenshot(folder + "/heroes.png"); yield return null; yield return null; At(.05f, .93f); yield return null; At(.5f, .63f); yield return null; yield return null; log.WriteLine($"resumed {!Fx.Paused}, time scale {Time.timeScale}");
        s = At(.2f, .4f); TouchPad.Glass = Vector2.right; yield return null; yield return null; log.WriteLine($"left side: {s}, stick {TouchPad.Stick}"); TouchPad.Glass = Vector2.zero;
        Hero.Auto = true; Fx.Speed = 2; Arena.Jump(16); int round = 0; float start = Time.realtimeSinceStartup; Time.captureFramerate = 45;
        while (!Hero.Beaten && Time.realtimeSinceStartup - start < 38)
        {
            if (Arena.Round != round) { round = Arena.Round; log.WriteLine($"round {round} at {Time.time:0} s: " + string.Join(" ", Hero.Team.ConvertAll(h => $"{h.job.ToString()[..3]} {h.Health:0}")) + $", calls {Hero.Calls} blocks {Hero.Blocks} dodges {Hero.Dodges} counters {Hero.Counters}"); }
            foreach (var f in Fighter.All) if (f is Foe { Giant: true, Alive: true } && Time.frameCount % 60 == 0) ScreenCapture.CaptureScreenshot(folder + "/giant.png");
            yield return null;
        }
        log.WriteLine($"end: round {Arena.Round}, beaten {Hero.Beaten}, {Time.time:0} s of play"); Arena.Forget(before); Hud.SetAuto(auto); Fx.Speed = speed; Time.captureFramerate = 0;
        if (Hero.Beaten) { for (float t = 0; t < 2.6f; t += Time.unscaledDeltaTime) yield return null; At(.5f, .42f); yield return null; yield return null; yield return null; log.WriteLine($"again: round {Arena.Round}, heroes {Hero.Team.Count}, alive {!Hero.Beaten}"); }
        File.WriteAllText(folder + "/log.txt", log.ToString());
    }

    IEnumerator Run()
    {
        Directory.CreateDirectory(folder);
        Time.captureFramerate = 60;                   // every picture is exactly 1/60 s of play
        var log = new StringWriter(); int before = Arena.Best;
        for (int f = 0; f < (combo ? 660 : 1420); f++)
        {
            var hero = Hero.One;
            if (hero)
            {
                sunk.TryGetValue(hero.Showing, out var was); sunk[hero.Showing] = Mathf.Max(was, hero.Sunk);
                Fighter near = null; float best = 99;
                foreach (var x in Fighter.All) if (x is Foe && x.Alive && (x.transform.position - hero.transform.position).magnitude is var d && d < best) { best = d; near = x; }
                TouchPad.Demo = Vector2.zero;                                      // she fights by herself; here only the moments that must be seen are called
                if (f == 1) { Hero.Plain = combo; Hero.Auto = !combo; Fx.Speed = 1; if (combo) foreach (var h in Hero.Team) if (h != hero) h.gameObject.SetActive(false); }
                if (!combo && f == 60) hero.Fill(); if (!combo && f == 1080) Hud.Open("pause"); if (!combo && f == 1100) Hud.Open("heroes"); if (!combo && f == 1120) Hud.Open("");
                foreach (var h in Hero.Team) if (h.Showing is "idle" or "run" && f % 60 == 0 && f < 1080) log.WriteLine($"  {f} {h.job} {h.Health:0}/{h.maxHealth:0} power {h.Power:0.00} at {h.transform.position.x:0.0} {h.transform.position.z:0.0}");
                if (Hero.Blocks + Hero.Dodges + Hero.Slams is var done && done != turn) { turn = done; until = f + 50; }
                if (f % 170 == 120 && !combo && near is Foe thrower) thrower.Shoot();
                if (f > 1140 && !combo && f % 8 == 0 && hero.Alive && FindAnyObjectByType<Foe>() is { } last) { Hero.Plain = true; hero.Hurt(last, new Fighter.Strike { damage = 9999, push = 4, freeze = .1f, heavy = true }, hero.transform.position + Vector3.up); }     // at the end her defeat is seen
                if (combo && hero.Showing != said) log.WriteLine($"{f} {said = hero.Showing} at {hero.transform.position.x:0.0}");
                if (f % 30 == 0) log.WriteLine($"{f}: hero {hero.Health:0} power {hero.Power:0.00} foes {Foe.Left} near {best:0.0} blocks {Hero.Blocks} dodges {Hero.Dodges} counters {Hero.Counters} fires {Hero.Fires} flights {Hero.Flights} foe blocks {Foe.Guards} deflects {Hero.Deflects} slams {Hero.Slams} calls {Hero.Calls} round {Arena.Round} coming {Arena.Coming} ms {Time.unscaledDeltaTime * 1000:0} tris {Triangles / 1000}k draws {Draws} stacks {hero.Stacks}");
                if (Foe.Left > 0) foreach (var x in Fighter.All) if (x is Foe && x.Health < x.maxHealth && f % 10 == 0) log.WriteLine($"  {f} {hero.Showing}: enemy {x.Health:0} at {x.transform.position.x - hero.transform.position.x:0.0}");
            }
            if (f < until && single++ < 130) ScreenCapture.CaptureScreenshot($"{folder}/f{f}.png");      // one stretch without gaps, to judge single frames
            else if (f > 60 && f % 5 == 0 && shots < 280) { ScreenCapture.CaptureScreenshot($"{folder}/{shots++:000}.png"); }
            yield return null;
        }
        foreach (var s in sunk) log.WriteLine($"soles below the floor before lifting: {s.Key} {s.Value * 100:0.0} cm");
        Arena.Forget(before); ScreenCapture.CaptureScreenshot(folder + "/end.png"); yield return null; yield return null;
        File.WriteAllText(folder + "/log.txt", log.ToString());
        Time.captureFramerate = 0;
        TouchPad.Demo = Vector2.zero;
        if (!Application.isEditor) Application.Quit();
    }
}
