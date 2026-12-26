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
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, "-demo");
        string folder = i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        if (Application.isEditor && File.Exists("Logs/demo.txt")) { File.Delete("Logs/demo.txt"); folder = "Logs/demo"; }
        if (folder == null) return;
        var a = new GameObject("Autopilot").AddComponent<Autopilot>();
        a.folder = folder;
        DontDestroyOnLoad(a.gameObject);
        a.StartCoroutine(a.Run());
    }

    string folder;
    int shots, since, turn, ago, until, single;
    bool blown;
    readonly System.Collections.Generic.Dictionary<string, float> sunk = new();

    IEnumerator Run()
    {
        Directory.CreateDirectory(folder);
        Time.captureFramerate = 60;                   // every picture is exactly 1/60 s of play
        var log = new StringWriter();
        for (int f = 0; f < 1080; f++)
        {
            var hero = Hero.One;
            if (hero)
            {
                sunk.TryGetValue(hero.Showing, out var was); sunk[hero.Showing] = Mathf.Max(was, hero.Sunk);
                Fighter near = null; float best = 99;
                foreach (var x in Fighter.All) if (x != hero && x.Alive && Mathf.Abs(x.transform.position.x - hero.transform.position.x) is var d && d < best) { best = d; near = x; }
                TouchPad.Demo = near && best > 2.2f ? Vector2.right * Mathf.Sign(near.transform.position.x - hero.transform.position.x) : Vector2.zero;
                // From the second second on she waits for blows and answers them: block at the last moment, late block, dodge, in turn.
                bool wait = f is > 90 and < 620;
                if (near && best < 2.4f && f % 9 == 0 && !wait) TouchPad.Press(TouchPad.Key.Hit);
                if (wait) TouchPad.Demo = Vector2.zero;
                if (wait && hero.CanCounter && ++since > 14) { TouchPad.Press(TouchPad.Key.Hit); since = 0; }
                bool blow = false;
                foreach (var x in Fighter.All) blow |= x is Foe && x.Striking;
                if (wait && blow && !blown) { turn++; ago = 0; until = f + 75; if (turn % 3 == 2) { TouchPad.Press(TouchPad.Key.Block); TouchPad.DemoBlock = Time.time + .6f; } }
                if (wait && blow && ++ago == 16 && turn % 3 != 2) { if (turn % 3 == 1) TouchPad.Press(TouchPad.Key.Block); else TouchPad.Press(TouchPad.Key.Dodge); }
                blown = blow;
                if (f > 880 && near && hero.Alive) hero.Hurt(near, new Fighter.Strike { damage = 999, push = 4, freeze = .1f, heavy = true }, hero.transform.position + Vector3.up);     // at the end her defeat is seen
                if (hero.Power >= 1) TouchPad.Press(TouchPad.Key.Power);
                if (!wait && f % 210 == 200) TouchPad.Press(TouchPad.Key.Dodge);
                if (f % 30 == 0) log.WriteLine($"{f}: hero {hero.Health:0} power {hero.Power:0.00} foes {Foe.Left} near {best:0.0} blocks {Hero.Blocks} dodges {Hero.Dodges} counters {Hero.Counters}");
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
