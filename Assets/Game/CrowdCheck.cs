#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Only for checks: how far feet slide over the floor because a neighbour pushes the body. Runs beside all other checks, or alone in the simulator.
/// In the stance the legs step, so there the standing foot itself is measured. In every other pose (blow, guard, reeling) the feet hang on the body, so the whole way it is pushed is a slide.</summary>
public static class CrowdCheck
{
    /// <summary>Metres a body may slide in a minute of the fight, on average; metres it may slide in one go; seconds two living bodies may stand inside each other.</summary>
    public const float Most = .05f, Once = .20f, Inside = .30f;
    class Look { public Vector3[] foot = new Vector3[2]; public bool[] stood = new bool[2]; public Vector3 at; public float go; public string name = ""; public int frame = -9; }
    static readonly Dictionary<Fighter, Look> looks = new(); static readonly Dictionary<string, (float way, float time)> by = new(); static float seconds, close, worst; static string who; static bool on; public static bool Loud; public static System.Action<string> Told;

    public static void Begin() { looks.Clear(); by.Clear(); seconds = close = worst = 0; who = ""; Ranked.Placed = -9; }
    public static IEnumerator Watch() { Begin(); on = true; var end = new WaitForEndOfFrame(); while (on) { yield return end; Step(); } }

    static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    /// <summary>Once a picture, after everybody has moved and is posed.</summary>
    public static void Step()
    {
        float dt = Time.deltaTime; if (dt <= 0 || !Arena.Fighting) return;
        foreach (var f in Fighter.All)
        {
            if (!f.Alive || !Judged.It(f)) continue; seconds += dt; if (!looks.TryGetValue(f, out var l)) looks[f] = l = new Look(); bool next = Time.frameCount - l.frame == 1; l.frame = Time.frameCount; var at = Flat(f.transform.position); bool jumped = (at - l.at).magnitude > .3f; l.at = at;
            foreach (var g in Fighter.All) if (g != f && g.Alive && !g.Downed && !f.Downed && !g.Safe && !f.Safe && !f.Carried && !g.Carried && Flat(g.transform.position - at).magnitude < Inside) { close += dt * .5f; break; }
            float slid = 0; bool idle = f.Showing == "idle" && !f.Striking && !f.Stunned; float pushed = f.Nudged.magnitude;
            for (int i = 0; i < 2; i++) { bool stands = f.Frame.Foot(i, out var spot); int k = f.Frame.Then ? i : 1 - i; if (idle && next && !jumped && stands && l.stood[k] && pushed > .02f) slid = Mathf.Max(slid, Flat(spot - l.foot[k]).magnitude); l.foot[k] = spot; l.stood[k] = stands; }          // k: the left or the right one, whichever leads
            string name = idle ? "stance" : f.Stunned ? "reeling" : f.Striking || f.Busy_ ? "blow" : f.Showing; bool fresh = name != l.name; l.name = name; if (pushed <= .02f || f.Runs || jumped || fresh || Time.time - Ranked.Placed < 1.5f) { l.go = 0; continue; }          // nor right after a check has set somebody down: it may have set them into each other
            if (!idle) slid = pushed * dt; var (w, t) = by.GetValueOrDefault(name); by[name] = (w + slid, t + dt);
            l.go += slid; if (Loud && slid > .02f) Told?.Invoke($"{Time.time:0.00} {f.name} {name} {slid * 100:0.0} cm, {l.go * 100:0.0} at once, pushed {pushed:0.00}, goes {f.Going.magnitude:0.00}");
             if (l.go > worst) { worst = l.go; who = $"{f.name}, {name}, at {Time.time:0} s, pushed {pushed:0.0}, goes {f.Going.magnitude:0.0}"; }
        }
    }

    public static string Tell()
    {
        float all = 0, time = 0; string each = ""; foreach (var (name, (w, t)) in by) { all += w; time += t; each += $", {name} {w * 100:0} cm in {t:0.0} s"; } float mean = all / Mathf.Max(.01f, seconds / 60);
        return $"crowd: pushed for {time:0.0} s of {seconds:0} s, feet slid {mean * 100:0.0} cm a minute {Say(mean < Most)}, at most {worst * 100:0.0} cm at once ({who}) {Say(worst < Once)}, two inside each other {close / Mathf.Max(.01f, seconds) * 100:0.00} % of the time{each}";
    }
    public static void Tell(StringWriter log) { on = false; log.WriteLine(Tell()); }
    static string Say(bool ok) => ok ? "ok" : "WRONG";
}
#endif
