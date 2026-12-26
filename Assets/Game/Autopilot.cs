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
        bool show = false, combo = false; Hero.Plain = false; Hero.Blocks = Hero.Dodges = Hero.Counters = Hero.Deflects = Hero.Slams = Hero.Fires = Hero.Flights = 0;      // the editor keeps them from the last run
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-demo");
        string folder = i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        if (Application.isEditor && File.Exists("Logs/demo.txt")) { string word = File.ReadAllText("Logs/demo.txt").Trim(); show = word == "show"; combo = word == "combo"; File.Delete("Logs/demo.txt"); folder = show ? "Logs/show" : "Logs/demo"; }
        if (folder == null) return;
        var a = new GameObject("Autopilot").AddComponent<Autopilot>();
        a.folder = folder; a.combo = combo;
        DontDestroyOnLoad(a.gameObject);
        a.StartCoroutine(show ? a.Show() : a.Run());
    }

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
        FindAnyObjectByType<Arena>().enabled = false;
        foreach (var f in FindObjectsByType<Foe>(FindObjectsSortMode.None)) f.gameObject.SetActive(false);
        var hero = Hero.One;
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

    IEnumerator Run()
    {
        Directory.CreateDirectory(folder);
        Time.captureFramerate = 60;                   // every picture is exactly 1/60 s of play
        var log = new StringWriter();
        for (int f = 0; f < (combo ? 660 : 1080); f++)
        {
            var hero = Hero.One;
            if (hero)
            {
                sunk.TryGetValue(hero.Showing, out var was); sunk[hero.Showing] = Mathf.Max(was, hero.Sunk);
                Fighter near = null; float best = 99;
                foreach (var x in Fighter.All) if (x != hero && x.Alive && (x.transform.position - hero.transform.position).magnitude is var d && d < best) { best = d; near = x; }
                TouchPad.Demo = Vector2.zero;                                      // she fights by herself; here only the moments that must be seen are called
                if (f == 1) { Hero.Plain = combo; Hero.Auto = true; if (!combo) hero.Fill(); }
                if (Hero.Blocks + Hero.Dodges + Hero.Slams is var done && done != turn) { turn = done; until = f + 50; }
                if (f % 170 == 120 && !combo && near is Foe thrower) thrower.Shoot();
                if (f > 960 && !combo && near && hero.Alive) hero.Hurt(near, new Fighter.Strike { damage = 999, push = 4, freeze = .1f, heavy = true }, hero.transform.position + Vector3.up);     // at the end her defeat is seen
                if (combo && hero.Showing != said) log.WriteLine($"{f} {said = hero.Showing} at {hero.transform.position.x:0.0}");
                if (f % 30 == 0) log.WriteLine($"{f}: hero {hero.Health:0} power {hero.Power:0.00} foes {Foe.Left} near {best:0.0} blocks {Hero.Blocks} dodges {Hero.Dodges} counters {Hero.Counters} fires {Hero.Fires} flights {Hero.Flights} foe blocks {Foe.Guards} deflects {Hero.Deflects} slams {Hero.Slams} stacks {hero.Stacks}");
                if (Foe.Left > 0) foreach (var x in Fighter.All) if (x is Foe && x.Health < x.maxHealth && f % 10 == 0) log.WriteLine($"  {f} {hero.Showing}: enemy {x.Health:0} at {x.transform.position.x - hero.transform.position.x:0.0}");
            }
            if (f < until && single++ < 230) ScreenCapture.CaptureScreenshot($"{folder}/f{f}.png");      // one stretch without gaps, to judge single frames
            else if (f > 60 && f % 5 == 0 && shots < 230) { ScreenCapture.CaptureScreenshot($"{folder}/{shots++:000}.png"); }
            yield return null;
        }
        foreach (var s in sunk) log.WriteLine($"soles below the floor before lifting: {s.Key} {s.Value * 100:0.0} cm");
        File.WriteAllText(folder + "/log.txt", log.ToString());
        Time.captureFramerate = 0;
        TouchPad.Demo = Vector2.zero;
        if (!Application.isEditor) Application.Quit();
    }
}
