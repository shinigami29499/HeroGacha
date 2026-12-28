#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch, and the simulator's mode "light"): the light blow by hand that holds the feet, shown in the playground with Lin and the dummies, where the same thing can be done twice. Lines that begin with "light hit". About 30 s.</summary>
public static class LightCheck
{
    static string Say(bool ok) => ok ? "ok" : "WRONG"; static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    const float Holds = .19f, After = .8f;          // seconds after the blow in which nothing may step; seconds after that which are watched for a jump

    public static IEnumerator Run(StringWriter log)
    {
        bool entered = !Playground.On; int sky = Weather.Kind; Weather.Set(0); if (entered) Playground.Enter(Job.Warrior);
        for (int i = 0; i < 60; i++) yield return null;
        Hero star = Hero.Team.Count > 0 ? Hero.Team[0] : null; var dummy = Dummies();
        if (!star || !dummy) { log.WriteLine("light hit: no playground here, nothing judged WRONG"); if (entered) Playground.Leave(); Weather.Set(sky); yield break; }
        float path = 0, usual = 0, jump = 0, went = 0; bool stepped = false, spoiled = false;

        yield return Settle(); yield return Watch(star, dummy); Line("hero, standing");
        yield return Settle(); star.Await(new Vector3(6, 0, -1.6f)); TouchPad.Demo = new Vector2(-1, 0); yield return Wait(1); yield return Watch(star, dummy); TouchPad.Demo = Vector2.zero; Line("hero, running", true);
        yield return Settle(); yield return Watch(dummy, star); Line("enemy, standing");
        Press("Fight back");
        for (int k = 0; k < 2; k++)
        {
            bool runs = k == 1, seen = false;
            for (int tries = 0; tries < 8 && !seen; tries++)
            {
                yield return Settle(); star.Await(new Vector3(runs ? -6 : -.2f, 0, .3f)); star.Leave(1);
                float t = 0; for (; t < 6 && !(!dummy.Busy_ && !dummy.Stunned && (dummy.Showing == "run") == runs && dummy.Going.magnitude > (runs ? 1.5f : .4f)); t += Time.deltaTime) yield return null; if (t >= 6) continue;
                yield return Watch(dummy, star); seen = !spoiled;
            }
            if (seen) Line($"enemy, {(runs ? "running" : "walking")}", true); else log.WriteLine($"light hit, enemy, {(runs ? "running" : "walking")}: never seen, not judged WRONG");
        }
        Press("Stand still");

        // The own blow goes on and lands at the same moment: the same attack of each side, once without and once with a light blow into it.
        for (int side = 0; side < 2; side++)
        {
            var took = new float[2]; var landed = new int[2]; var names = new string[2];
            for (int k = 0; k < 2; k++) for (int tries = 0; tries < 12 && (tries == 0 || names[k] != names[0]); tries++)          // an enemy has more than one blow: again until it is the same one
            {
                yield return Settle(); Fighter who = side == 0 ? star : dummy, other = side == 0 ? dummy : star; float from = -1, at = -1; int count = 0; string name = null; var was = Fighter.Landed; Fighter.Landed = (of, by, blow) => { was?.Invoke(of, by, blow); if (by == who && of == other) { count++; if (at < 0) { at = Time.time; name = blow.name; } } };
                Random.InitState(7 + side + tries);
                if (side == 0) Press("Attack 1"); else { star.Expect(Hero.Fate.None); dummy.Do(Foe.Order.Blow, star); }
                for (float t = 0; t < 6 && !who.Busy_; t += Time.deltaTime) yield return null; from = Time.time; yield return null; yield return null; bool held = false; if (k == 1) { Hit(who, other); held = who.Busy_; }
                for (float t = 0; t < 3; t += Time.deltaTime) yield return null; Fighter.Landed = was; took[k] = at - from; landed[k] = k == 1 && !held ? -1 : count; names[k] = name;
            }
            log.WriteLine($"light hit, own blow of the {(side == 0 ? "hero" : "enemy")}: lands after {took[0]:0.00} s without and {took[1]:0.00} s with a light blow into it, {landed[0]} and {landed[1]} blows {Say(landed[0] > 0 && landed[0] == landed[1] && names[0] == names[1] && Mathf.Abs(took[0] - took[1]) < .035f)}");
        }

        // Three at once, each as often as it can be done at all: whoever is hit still gets away.
        Press("Three"); var gone = new float[2];
        for (int k = 0; k < 2; k++)
        {
            yield return Settle(); star.Await(new Vector3(5, 0, -1.8f)); TouchPad.Demo = new Vector2(-1, 0); yield return Wait(.4f); var from = Flat(star.transform.position); int n = 0; float next = 0;
            for (float t = 0; t < 1.5f; t += Time.deltaTime) { if (k == 1 && t >= next) { var by = Dummies(n++ % 3); if (by) Hit(star, by); next += .05f; } yield return null; }
            gone[k] = (Flat(star.transform.position) - from).magnitude; TouchPad.Demo = Vector2.zero;
        }
        Press("One"); log.WriteLine($"light hit, three attackers, a blow every 0.05 s while the hero runs: {gone[1]:0.0} m in 1.5 s instead of {gone[0]:0.0} m, {100 * (1 - gone[1] / Mathf.Max(.1f, gone[0])):0} % slower {Say(gone[1] > gone[0] * .4f && gone[1] < gone[0] * .85f)}");

        // Who is not held: a shot, a giant, somebody immune to Move. A real blow by hand of a dummy holds, or the others would say nothing.
        yield return Settle(); dummy = Dummies();
        for (int k = 0; k < 2; k++)
        {
            yield return Settle(); star.Leave(1); star.Expect(Hero.Fate.None); int met = star.Meets; dummy.Do(k == 0 ? Foe.Order.Blow : Foe.Order.Star, star);
            bool held = false; for (float t = 0; t < 6 && star.Meets == met; t += Time.deltaTime) yield return null; for (int i = 0; i < 3; i++) { yield return null; held |= star.Planted; }
            log.WriteLine($"light hit, a real {(k == 0 ? "blow by hand" : "shot")} of an enemy: {(held ? "holds" : "does not hold")} {Say(star.Meets != met && held == (k == 0))}");
        }
        yield return Settle(); dummy.Giant = true; Hit(dummy, star); log.WriteLine($"light hit, giant: {(dummy.Planted ? "holds" : "does not hold")}, only jerks {Say(!dummy.Planted && dummy.Jerked)}"); dummy.Giant = false;
        yield return Settle(); star.Resist(true, false, 4); Hit(star, dummy); log.WriteLine($"light hit, immune to Move: {(star.Planted ? "holds" : "does not hold")} {Say(!star.Planted)}"); star.Resist(true, true, 0);

        if (entered) Playground.Leave(); Weather.Set(sky);

        Foe Dummies(int which = 0) { foreach (var f in Fighter.All) if (f is Foe { Alive: true, Dummy: true } d && which-- == 0) return d; return null; }
        void Press(string name) { var act = Playground.Actions(Job.Warrior).Find(a => a.name == name); if (act == null || !act.can()) log.WriteLine($"light hit: button \"{name}\" does not work WRONG"); else act.run(); }
        // A light blow by hand, too weak ever to add up to a mini stun.
        void Hit(Fighter at, Fighter by) => at.Take(by, new Fighter.Strike { name = "hit3", hand = true, damage = by.Normal * .02f }, at.transform.position + Vector3.up);
        IEnumerator Wait(float seconds) { for (float t = 0; t < seconds; t += Time.deltaTime) yield return null; }
        IEnumerator Settle()          // everybody back to the same places, so that the same thing is the same twice
        {
            TouchPad.Demo = Vector2.zero; for (float t = 0; t < 8 && Playground.Busy; t += Time.deltaTime) yield return null; yield return Wait(.6f);
            star.Await(new Vector3(-2.4f, 0, .3f)); for (int i = 0; Dummies(i) is { } d; i++) d.Put(new Vector3(1.6f + i * 1.1f, 0, .3f + (i == 1 ? 1.1f : i == 2 ? -1.1f : 0))); yield return Wait(1);
        }
        // How the usual walk is, then the blow, then the body for as long as it is held, then until it has moved on.
        IEnumerator Watch(Fighter x, Fighter by)
        {
            usual = jump = path = went = 0; stepped = spoiled = false; var last = Flat(x.transform.position);
            for (float t = 0; t < .25f; t += Time.deltaTime) { yield return null; var now = Flat(x.transform.position); usual = Mathf.Max(usual, (now - last).magnitude / Mathf.Max(.001f, Time.deltaTime)); last = now; }
            var feet = Feet(x); Hit(x, by); bool ran = x.Showing == "run";
            for (float t = 0; t < Holds + After;)
            {
                yield return null; t += Time.deltaTime; var now = Flat(x.transform.position); float step = (now - last).magnitude; last = now;
                if (t <= Holds)
                {
                    path += step; var up = Feet(x); if (up.frame - feet.frame <= 1 && up.count > feet.count || x.Showing == "run" && !ran) stepped = true; feet = up; ran = x.Showing == "run";
                    spoiled |= x.Busy_ || x.Nudged.magnitude > .05f || x.Stunned;
                }
                else { float speed = Flat(x.Going - x.Nudged).magnitude; if (x.Busy_) speed = 0;          // the step of an own blow is no walking
                     jump = Mathf.Max(jump, speed); if (x is Hero h) usual = Mathf.Max(usual, Mathf.Min(speed, h.Stroll)); went += step; }          // a hero runs faster after a while (Stroll)
            }
        }
        // How many of the two feet are in the air, and in which picture the footwork said so last.
        (int count, int frame) Feet(Fighter f)
        {
            const BindingFlags hidden = BindingFlags.NonPublic | BindingFlags.Instance;
            var work = typeof(Fighter).GetField("footwork", hidden).GetValue(f); var feet = (System.Array)work.GetType().GetField("feet", hidden).GetValue(work); int count = 0; foreach (var foot in feet) if ((bool)foot.GetType().GetField("up").GetValue(foot)) count++;
            return (count, (int)work.GetType().GetField("frame", hidden).GetValue(work));
        }
        void Line(string what, bool moves = false)
        {
            float most = Mathf.Max(usual, Fighter.Stride);          // a walker is now faster, now slower round its opponent (Circle), never above the stride
            bool good = !stepped && path < .02f && (!moves || jump <= most * 1.02f + .1f && went > .02f);
            log.WriteLine($"light hit, {what}: in {Holds:0.00} s after the blow {path * 100:0.0} cm and {(stepped ? "a step" : "no step")}{(moves ? $", then goes on with at most {jump:0.0} m/s (before {usual:0.0}), {went:0.00} m in {After:0.0} s" : "")} {Say(good && !spoiled)}");
        }
    }
}
#endif
