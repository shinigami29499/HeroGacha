#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>Only for checks: the log of a check, and every line at once in a file of its own, so that anybody can see where a check waits that does not end.</summary>
public class Diary : StringWriter
{
    readonly string path;
    public Diary(string path) { this.path = path; try { File.WriteAllText(path, ""); } catch (IOException) { } }
    public override void WriteLine(string line) { base.WriteLine(line); Note(line); }
    /// <summary>Only into the file, not into the log at the end.</summary>
    public void Note(string line) { try { File.AppendAllText(path, line + "\n"); } catch (IOException) { } }          // somebody may be reading it
}

/// <summary>Only for checks: one part of a long check with a longest time. A part that hangs or breaks says so with WRONG, everything is put back, and the next part goes on.</summary>
public static class CheckPart
{
    const float Still = 20;          // seconds without any step. The editor sends no WaitForEndOfFrame while the Game window is not drawn: then a part would wait forever

    class Drive { public readonly Stack<IEnumerator> open = new(); public object waits; public int steps; public bool done; public Exception broke; }

    /// <summary>seconds: of real time in which the editor really ran. A long stop between two pictures counts as half a second.</summary>
    public static IEnumerator Run(MonoBehaviour on, Diary log, string name, IEnumerator body, float seconds = 300)
    {
        var kept = new Kept(); var d = new Drive(); d.open.Push(body); log.Note($"--- {name}, {DateTime.Now:HH:mm:ss}"); var going = on.StartCoroutine(Go(d));
        float clock = 0, still = 0, last = Time.realtimeSinceStartup; int steps = -1; bool gaveUp = false;
        try
        {
            while (!d.done)
            {
                yield return null; float now = Time.realtimeSinceStartup, dt = Mathf.Min(now - last, .5f); last = now; clock += dt; still = d.steps == steps ? still + dt : 0; steps = d.steps;
                if (d.done || clock < seconds && still < Still) continue; gaveUp = true; break;
            }
            string where = d.open.Count > 0 ? $" in {Name(d.open.Peek())}" : "", state = $"round {Arena.Round}, enemies {Foe.Left}, lost {Hero.Beaten}, paused {Fx.Paused}, page \"{Hud.Page}\"";
            if (gaveUp) log.WriteLine($"{name}: gave up after {clock:0} s WRONG, waited{where} for {(d.waits == null ? "the next picture" : d.waits.GetType().Name)}{(still >= Still ? ", which did not come: is the Game window drawn?" : "")}; {state}");
            else if (d.broke != null) { log.WriteLine($"{name}: broke off after {clock:0} s WRONG,{where} {d.broke.GetType().Name}: {d.broke.Message}; {state}"); Debug.LogException(d.broke); }
            else log.Note($"--- {name} took {clock:0} s");
        }
        finally { if (!d.done) on.StopCoroutine(going); while (d.open.Count > 0) (d.open.Pop() as IDisposable)?.Dispose(); }          // also when a part around this one gives up
        if (gaveUp || d.broke != null) { kept.Back(); for (int i = 0; i < 10; i++) yield return null; }
    }

    static string Name(IEnumerator e) { var m = Regex.Match(e.GetType().Name, @"g__(\w+)|<(\w+)>"); return m.Success ? m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value : e.GetType().Name; }

    /// <summary>Runs the parts within parts by itself, so that stopping one coroutine stops all of them and an exception is seen.</summary>
    static IEnumerator Go(Drive d)
    {
        while (d.open.Count > 0)
        {
            var top = d.open.Peek(); bool more; d.steps++;
            try { more = top.MoveNext(); } catch (Exception e) { d.broke = e; break; }
            if (!more) { d.open.Pop(); continue; }
            d.waits = top.Current; if (d.waits is IEnumerator inner) { d.open.Push(inner); continue; }
            yield return d.waits;
        }
        d.done = true;
    }

    /// <summary>What the checks change and put back at their end, which a part that gives up never reaches.</summary>
    class Kept
    {
        readonly bool plain = Hero.Plain, auto = Hero.Auto, words = Texts.Words, numbers = Texts.Numbers; readonly int sky = Weather.Kind, rate = Time.captureFramerate; readonly float speed = Fx.Speed; readonly Hero one = Hero.One;
        readonly Action<Fighter, Fighter.Impact, bool, Fighter.Strike> met = Fighter.Met; readonly Action<Ranked, Ranked> ended = Ranked.Ended;
        public void Back()
        {
            Hero.Plain = plain; Hero.Auto = auto; Texts.Words = words; Texts.Numbers = numbers; Weather.Set(sky); Time.captureFramerate = rate; Fx.Speed = speed; if (one) Hero.One = one; Fighter.Met = met; Ranked.Ended = ended;
            Hero.Held = null; Hits.Hand = Areas.Hand = -1; FollowCam.Wide = 0; TouchPad.Demo = Vector2.zero; if (Hud.Page is not ("" or "end")) Hud.Open(""); Fx.Paused = false;
        }
    }
}
#endif
