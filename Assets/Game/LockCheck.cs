using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Whose movement and numbers the checks judge (owner, 28 December 2026: "only keep ass, warrior, healer or their class I will defined as we go"): the others will be reworked.
/// Add a class here when the owner names it. Crashes, skills, menus and effects are still checked for everybody.</summary>
public static class Judged
{
    public static bool Class(Job job) => job is Job.Warrior or Job.Assassin or Job.Healer;
    public static bool It(Fighter f) => f is Ranked r && Class(r.Class);
}

/// <summary>Only for checks: do warrior, assassin and support move and choose as Design/MOVEMENT.md says? Watches the whole fight beside all other checks, or runs alone in the simulator (locks).</summary>
public static class LockCheck
{
    const float Settled = .6f, Look = 1.4f;          // seconds a state must hold before the speed is measured; seconds after which everybody has chosen anew, a guard in between included
    class Eye { public Vector3 at; public int frame = -9; public bool combat, dashed; public float since, wrong; }
    class Sum { public float way, time, top; }
    static readonly Dictionary<Ranked, Eye> eyes = new(); static readonly Dictionary<(Job job, bool combat), Sum> speeds = new(); static readonly List<(Ranked who, Ranked other, float at, Vector3 from, bool broken, bool seen)> later = new(); static readonly Dictionary<Ranked, float> hunts = new();
    static readonly Dictionary<Ranked, (bool up, float quiet, float without)> guards = new(); static int ups, lacking, lingering, others; static float guarded; static List<string> scenes; static readonly Dictionary<Ranked, (Ranked now, Ranked before, float at, float none)> aims = new(); static readonly Dictionary<Ranked, (Ranked to, float at)> sent = new(); static float watched; static int changes, returns, without, twice, strangers, crowds;
    static int locks, many, cut, bad, dashes, unfit, broken, through, stunned, bound, reached, open, behind, critical, leaps; static float back, fought; static string first, lost, again, wrongly, outside /* for each line that can be wrong, the first ones it happened to */; static bool on; public static bool Loud; public static System.Action<string> Told;

    public static void Begin() { eyes.Clear(); speeds.Clear(); later.Clear(); hunts.Clear(); scenes = null; guards.Clear(); ups = lacking = lingering = others = 0; guarded = 0; aims.Clear(); sent.Clear(); watched = 0; changes = returns = without = twice = strangers = crowds = 0; locks = many = cut = bad = dashes = unfit = broken = through = stunned = bound = reached = open = behind = critical = leaps = 0; back = fought = 0; first = ""; lost = again = wrongly = outside = ""; past.Clear(); }
    /// <summary>Own listeners, beside those of other checks.</summary>
    public static void Listen()
    {
        eyes.Clear(); later.Clear(); hunts.Clear(); aims.Clear(); sent.Clear();
        Ranked.Set_ = (who, at) => { if (who.Class is not (Job.Warrior or Job.Assassin)) strangers++; if (sent.TryGetValue(who, out var was) && was.to == at && Time.time - was.at < Ranked.Again) twice++; sent[who] = (at, Time.time); if (who.Class == Job.Warrior) { leaps++; return; } if (Disturbed) return; dashes++; if (!Fitted(who, at)) { unfit++; var what = $"{Who(who, aims.TryGetValue(who, out var a) ? a.now : null)} dashes to {at.name} ({at.Class}, health {at.Health:0}), not the first in order"; wrongly = Note(wrongly, what); Say_(what); } };
        Ranked.Stopped = (who, by) => { broken++; later.Add((who, by, Time.time, Flat(who.transform.position), true, false)); };
        Ranked.Pounced = (who, at, held) => { reached++; if (held) open++; hunts[who] = Time.time; later.Add((who, at, Time.time, Flat(who.transform.position), false, false)); };
        Ranked.Backstab = (who, at) => { if (hunts.Remove(who)) critical++; };
    }
    public static IEnumerator Watch() { Begin(); Listen(); on = true; var end = new WaitForEndOfFrame(); while (on) { yield return end; Step(); } Ranked.Set_ = null; Ranked.Stopped = null; Ranked.Pounced = null; Ranked.Backstab = null; }

    static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    /// <summary>A check has its hands on the fight: in the demo playground, or a moment ago it has put somebody somewhere or set somebody's health. Whom they fight then says nothing about the rules.</summary>
    static bool Disturbed => Playground.On || Time.time - Ranked.Placed < 2;
    // Whom to fight is chosen every half second or so, and health, room and duels change meanwhile: a dash is right when its goal was right in any picture of the last Back_ seconds.
    const float Back_ = .7f;
    static readonly Queue<(float at, HashSet<(Ranked, Ranked)> right)> past = new();
    static bool Right(Ranked who, Ranked goal) => who.Rivals_(goal) || who.Fits(goal);          // the opponent of a duel comes before the order of the classes
    static bool Fitted(Ranked who, Ranked goal) { if (Right(who, goal)) return true; foreach (var (_, right) in past) if (right.Contains((who, goal))) return true; return false; }
    static string Note(string had, string what) => had.Split('|').Length > 3 ? had : had == "" ? what : had + " | " + what;
    static string Name(Fighter f) => f ? f.name : "nobody";
    /// <summary>Who it was and how it stood, so that a run in Unity answers by itself.</summary>
    static string Who(Ranked r, Ranked had) => $"{r.name} ({r.Class}, at {Time.time:0.0} s, {(r.InCombat ? "in" : "out of")} combat{(r.Locked ? ", locked" : "")}{(r.Dashing ? ", dashing" : "")}{(r.Called_ ? ", called by a duel, a friend or close combat" : "")}{(had && r.Avoids(had) ? $", driven off from {had.name}" : "")}{(r.Planted ? ", held by a light blow" : "")}{(r.Stunned ? ", stunned" : "")}{(r.Carried ? ", carried" : "")}, had {Name(had)}, has {Name(r.Against)})";
    static void Say_(string what) { if (first == "") first = what; if (Loud) Told?.Invoke($"{Time.time:0.00} {what}"); }

    /// <summary>Once a picture, after everybody has moved.</summary>
    public static void Step()
    {
        float dt = Time.deltaTime; if (dt <= 0) return;
        for (int i = later.Count - 1; i >= 0; i--)
        {
            var (who, other, at, from, stop, seen) = later[i]; float t = Time.time - at; if (!who || !who.Alive || !other || !other.Alive) { later.RemoveAt(i); continue; }
            if (stop) { if (t < .15f) continue; if (!seen) { if (who.Stunned) stunned++; later[i] = (who, other, at, from, stop, true); } if (t < .9f) continue; float gone = (Flat(who.transform.position) - from).magnitude; if (gone > 3.5f) broken--; else { back += gone; if (who.Against == other || who.Bound(other)) bound++; } }          // farther than any throw: another check has put this one elsewhere meanwhile
            else { if (t < .05f || who.Rounding) continue; var d = Flat(who.transform.position - other.transform.position); if (Vector3.Angle(d, -other.Aim) < 65) behind++; else if (t < .16f) cut++; else Say_($"{who.name} stands {Vector3.Angle(d, -other.Aim):0} degrees from the back of {other.name}, {t:0.00} s after it came"); }
            later.RemoveAt(i);
        }
        if (!Arena.Fighting) { eyes.Clear(); aims.Clear(); return; }
        if (scenes == null && Ranked.Scenes) { scenes = Ranked.Aimed(); scenes.AddRange(Hero.Angles()); eyes.Clear(); aims.Clear(); return; }
        while (past.Count > 0 && (Time.time - past.Peek().at > Back_ || past.Peek().at > Time.time)) past.Dequeue();
        var right = new HashSet<(Ranked, Ranked)>(); foreach (var f in Fighter.All) if (f is Ranked { Alive: true, Class: Job.Assassin } a) foreach (var g in Fighter.All) if (g is Ranked { Alive: true } o && o is Hero != a is Hero && Right(a, o)) right.Add((a, o)); past.Enqueue((Time.time, right));
        Aims(dt); Stances(dt);
        foreach (var f in Fighter.All)
        {
            if (f is not Ranked { Alive: true } r || r is Foe { Giant: true } or Foe { Dummy: true }) continue; if (!eyes.TryGetValue(r, out var e)) eyes[r] = e = new Eye { since = Time.time, combat = r.InCombat }; var at = Flat(r.transform.position); float went = Time.frameCount - e.frame == 1 ? (at - e.at).magnitude / dt : -1; e.at = at; e.frame = Time.frameCount; if (r.InCombat != e.combat) { e.combat = r.InCombat; e.since = Time.time; }
            fought += dt; int held = 0; foreach (var g in Fighter.All) if (g is Ranked { Alive: true } o && o.Locking == r) held++; if (held > 0) locks++; if (held > 1) many++;
            bool support = Kit.Of(r.Class).role == Role.Support; if (!Judged.Class(r.Class)) continue;
            if (went >= 0 && !Playground.On && r is not Hero { Paced: true } && r.Runs && !r.Dashing && !e.dashed && r is not Hero { Fleet: true } and not Hero { Piercing: true } and not Hero { Casting: true } && !r.Catching && !r.Carried && !r.Expelled && !r.Lured_ && r is not Hero { Rushing: true } && Time.time - e.since > Settled) { var key = (support ? Job.Supporter : r.Class, r.InCombat); if (!speeds.TryGetValue(key, out var s)) speeds[key] = s = new Sum(); s.way += r.Going.magnitude * dt; s.time += dt; s.top = Mathf.Max(s.top, (r.Going - r.Nudged).magnitude); }
            e.dashed = r.Dashing; if (support) continue;
            bool astray = !Disturbed && r != Hero.Held && r.InCombat && !r.Called_ && !r.Stunned && !r.Carried && !r.Dashing && !r.Bound(r.Against as Ranked); if (astray) { bool group = false; foreach (var g in Fighter.All) if (g is Ranked { Alive: true } o && r.Bound(o) && !r.Avoids(o)) group = true; astray = group; } e.wrong = astray ? e.wrong + dt : 0; if (e.wrong > Look) { e.wrong = 0; bad++; var what = Who(r, aims.TryGetValue(r, out var a) ? a.now : null) + " fights somebody who is not in the lock"; outside = Note(outside, what); Say_(what); }
        }
    }

    /// <summary>Over the whole fight: how often targets change, nobody without one, one dash for each way in, one warrior for one dash.</summary>
    static void Aims(float dt)
    {
        if (Disturbed) { aims.Clear(); return; }
        foreach (var f in Fighter.All)
        {
            if (f is not Ranked { Alive: true } r || r is Foe { Dummy: true }) continue; watched += dt; var goal = r.Dashing && r.Goal ? r.Goal : (r is Hero h ? h.Chosen : ((Foe)r).Prey) as Ranked;          // who dashes has the goal of its dash, also before anything else is chosen for it (an opening dash)
            aims.TryGetValue(r, out var was);
            bool others = false; foreach (var g in Fighter.All) if (g is Ranked { Alive: true } o && o is Hero != r is Hero) others = true;
            was.none = goal && goal.Alive || !others || r.Stunned || r.Outside_ || r == Hero.Held ? 0 : was.none + dt; /* a check can have a hero stand still (Hero.Held) */ if (was.none > .8f) { without++; was.none = 0; var what = Who(r, was.now) + " has no target"; lost = Note(lost, what); Say_(what); }
            if (goal && goal.Alive && goal != was.now) { if (was.now && was.now.Alive) { changes++; if (was.before == goal && Time.time - was.at < 2) { returns++; again = Note(again, $"{Who(r, was.now)} goes back to {goal.name} after {Time.time - was.at:0.0} s"); } } was.before = was.now; was.now = goal; was.at = Time.time; }
            aims[r] = was; if (r.Quarry) foreach (var g in Fighter.All) if (g != r && g is Ranked { Alive: true, Stunned: false } o && o.Quarry == r.Quarry) crowds++;
        }
    }

    /// <summary>The block stance: who takes it, that it is there while there is a reason and gone soon after.</summary>
    static void Stances(float dt)
    {
        foreach (var f in Fighter.All)
        {
            if (f is not Ranked { Alive: true } r) continue; guards.TryGetValue(r, out var was);
            if (r.InStance && !r.Shields) { others++; Say_($"{r.name} ({r.Class}) takes the stance"); }
            if (r.Shields) { guarded += dt; if (r.InStance && !was.up) ups++; was.quiet = r.Provoked ? 0 : was.quiet + dt; was.without = r.Provoked && !r.InStance ? was.without + dt : 0; if (r.InStance && was.quiet > Ranked.Lingers + .1f) { lingering++; was.quiet = 0; Say_($"{r.name} keeps the stance"); } if (was.without > .1f) { lacking++; was.without = 0; Say_($"{r.name} has a reason and no stance"); } }
            was.up = r.InStance; guards[r] = was;
        }
    }

    static float Wants(Job job, bool combat) => job == Job.Supporter ? combat ? Pace.WalkMedium : Pace.WalkFast : job == Job.Assassin ? combat ? Pace.RunMedium : Pace.RunFast : combat ? Pace.RunLow : Pace.RunMedium;
    public static IEnumerable<string> Lines()
    {
        foreach (var job in new[] { Job.Supporter, Job.Warrior, Job.Assassin })
            foreach (bool combat in new[] { false, true })
            {
                string who = $"locks: speed of {(job == Job.Supporter ? "support" : job.ToString())} {(combat ? "in" : "out of")} combat"; float want = Wants(job, combat); if (!speeds.TryGetValue((job, combat), out var s) || s.time < 1.5f) { yield return $"{who}: hardly seen, not judged"; continue; }
                yield return $"{who}: {s.way / s.time:0.00} m a second on average, at most {s.top:0.00}, should be {want:0.0} {Say(s.way / s.time > want * .7f && s.top < want + .25f)} ({s.time:0} s)";
            }
        if (scenes == null) yield return "aims: never enough fighters for the set scenes, not judged"; else foreach (var l in scenes) yield return l;
        float minutes = Mathf.Max(.01f, watched / 60);          // disturbed moments are not in it
        yield return minutes < 1 ? $"aims: changes of a living target: watched only {watched:0} s without a check's hands on the fight, not judged" : $"aims: {changes / minutes:0.0} changes of a living target a minute of a fighter, {returns / minutes:0.00} of them back again within 2 s {Say(returns / minutes < 2)}{(returns / minutes < 2 ? "" : "; " + again)}";
        yield return $"aims: without a target while enemies live {without} times {Say(without == 0)}; dashes of others than warrior and assassin {strangers} {Say(strangers == 0)}; two dashes for one way in {twice} {Say(twice == 0)}; two warriors for one dash {crowds} {Say(crowds == 0)}{(without == 0 ? "" : "; " + lost)}";
        yield return $"blocks: stance up {ups / Mathf.Max(.01f, guarded / 60):0.0} times a minute of a knight; missing {lacking} {Say(lacking == 0)}, kept too long {lingering} {Say(lingering == 0)}, taken by another class {others} {Say(others == 0)}";
        yield return $"locks: {locks} pictures of somebody locked, {many} of them by several {Say(locks > 0)}; a locked warrior or assassin who fights somebody outside of the lock: {bad} {Say(bad == 0)}{(bad == 0 ? "" : "; " + outside)}";
        yield return $"locks: {dashes} dashes of assassins, {unfit} not to the weakest at the longest range {Say(unfit == 0)}; {reached} arrived there{(unfit == 0 ? "" : " (" + wrongly + ")")}, {open} stunned for a moment, behind the target {behind}, stopped on the way there {cut} {(reached - cut < 5 ? "too few to judge" : Say(behind >= (reached - cut) * .6f))}, first hit critical {critical} {(reached < 5 ? "too few to judge" : Say(critical > 0))}";
        yield return $"locks: {broken} dashes broken up by a warrior, short stun {stunned}, thrown back {back / Mathf.Max(1, broken):0.00} m on average, still at each other {bound} {(broken < 3 ? "too few to judge" : Say(stunned >= broken * .7f && bound >= broken * .7f))}; {leaps} short dashes of warriors to a new target {(leaps == 0 ? "not seen" : "ok")}{(first == "" ? "" : "; first: " + first)}";
    }
    public static void Tell(StringWriter log) { on = false; foreach (var l in Lines()) log.WriteLine(l); }
    static string Say(bool ok) => ok ? "ok" : "WRONG";
}
