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
    int shots;

    IEnumerator Run()
    {
        Directory.CreateDirectory(folder);
        Time.captureFramerate = 60;                   // every picture is exactly 1/60 s of play
        var log = new StringWriter();
        for (int f = 0; f < 900; f++)
        {
            var hero = Hero.One;
            if (hero)
            {
                Fighter near = null; float best = 99;
                foreach (var x in Fighter.All) if (x != hero && x.Alive && Vector3.Distance(x.transform.position, hero.transform.position) is var d && d < best) { best = d; near = x; }
                TouchPad.Demo = near && best > 2.2f ? Flat(near.transform.position - hero.transform.position) : Vector2.zero;
                if (near && best < 2.4f && f % 9 == 0) TouchPad.Press(TouchPad.Key.Hit);
                if (hero.Power >= 1) TouchPad.Press(TouchPad.Key.Power);
                if (f % 210 == 200) TouchPad.Press(TouchPad.Key.Dodge);
                if (f % 30 == 0) log.WriteLine($"{f}: hero {hero.Health:0} power {hero.Power:0.00} foes {Foe.Left} near {best:0.0} y {hero.transform.position.y:0.00}");
            }
            if (f is >= 200 and < 290) ScreenCapture.CaptureScreenshot($"{folder}/f{f}.png");      // one stretch without gaps, to judge single frames
            else if (f > 60 && f % 5 == 0 && shots < 170) { ScreenCapture.CaptureScreenshot($"{folder}/{shots++:000}.png"); }
            yield return null;
        }
        File.WriteAllText(folder + "/log.txt", log.ToString());
        Time.captureFramerate = 0;
        TouchPad.Demo = Vector2.zero;
        if (!Application.isEditor) Application.Quit();
    }

    static Vector2 Flat(Vector3 to)
    {
        var cam = Camera.main.transform;
        var r = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized; var u = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        return new Vector2(Vector3.Dot(to, r), Vector3.Dot(to, u)).normalized;
    }
}
