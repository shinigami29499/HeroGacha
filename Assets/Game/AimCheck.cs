#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Only for checks: whom each class chooses in set scenes (Design/TARGETS.md). A scene is set, judged and taken back within one picture: one chooser, a few opponents at given places, everybody else counts as fallen.</summary>
public abstract partial class Ranked
{
    /// <summary>Only for checks: there are enough fighters for the scenes.</summary>
    public static bool Scenes => Arena.Fighting && All.Count(f => f is Hero { Alive: true }) >= 2 && All.Count(f => f is Foe { Alive: true, Giant: false, Dummy: false }) >= 5;

    /// <summary>Only for checks: a line for each rule, ok or WRONG.</summary>
    public static List<string> Aimed()
    {
        var heroes = All.OfType<Hero>().Where(h => h.Alive).ToList(); var foes = All.OfType<Foe>().Where(f => f.Alive && !f.Giant && !f.Dummy).Take(5).ToList(); var lines = new List<string>(); int fine = 0;
        var everybody = All.OfType<Ranked>().ToList(); var kept = everybody.Select(r => (r, r.Health, r.transform.position, r.transform.rotation, r.Locking, r.rival, r.shunned, r.shunned2, r.Close, r.Holder, r.ward, r.keeper, r.quarry, r.hunter, r.dash, r.mark, r.fought, raises: r.raises.ToList())).ToList(); var jobs = (heroes[0].job, heroes[1].job, foes.Select(f => f.job).ToList());
        Hero me = heroes[0], second = heroes[1]; const float West = -6;

        // The scene: the chooser at the west, the others so many metres east of it. Each: class, metres, health, and whether it holds the chooser in a lock.
        Foe[] Set(Job job, params (Job job, float far, float health, bool locks)[] these)
        {
            foreach (var r in everybody) { r.Health = 0; r.Locking = null; r.rival = null; r.shunned = r.shunned2 = null; r.Close = false; r.Holder = null; r.ward = r.keeper = r.quarry = r.hunter = null; r.dash = 0; r.mark = null; r.fought = null; r.raises.Clear(); }
            me.job = job; me.Health = me.maxHealth; me.Put(new Vector3(West, 0, 0)); me.Forget();
            var set = new Foe[these.Length]; for (int i = 0; i < these.Length; i++) { var f = set[i] = foes[i]; f.job = these[i].job; f.Forget(); f.Health = these[i].health; f.Put(new Vector3(West + these[i].far, 0, i * .02f)); f.Locking = these[i].locks ? me : null; }
            return set;
        }
        void Judge(string what, Ranked got, Ranked want) { if (got == want) fine++; else lines.Add($"aims: {what}: chose {(got ? got.Class.ToString() : "nobody")}, should be {(want ? want.Class.ToString() : "nobody")} WRONG"); }
        void Must(string what, bool ok) { if (ok) fine++; else lines.Add($"aims: {what} WRONG"); }

        var all = new[] { Job.Warrior, Job.Knight, Job.Assassin, Job.Mage, Job.Ranger, Job.Healer, Job.Supporter };
        foreach (var job in all)
        {
            // Free, no knight: the warrior is nearest, the assassin near, the mage has the longest range, the ranger the least health.
            var s = Set(job, (Job.Warrior, 3, 100, false), (Job.Mage, 5, 60, false), (Job.Assassin, 4, 80, false), (Job.Ranger, 4.5f, 40, false));
            Judge($"free {job}", me.Choose(null), job switch { Job.Ranger => s[2], Job.Assassin => s[1], Job.Warrior => s[2], _ => s[0] });
            s = Set(job, (Job.Warrior, 3, 100, false), (Job.Mage, 5, 60, false), (Job.Assassin, 4, 80, false), (Job.Ranger, 4.5f, 40, false), (Job.Knight, 5.5f, 200, false));
            Judge($"free {job} with a knight in the search range", me.Choose(null), job == Job.Assassin ? s[1] : s[4]);
            // Locked: the highest threat of the group, and nothing from outside, also no knight.
            s = Set(job, (Job.Mage, 1.5f, 20, true), (Job.Warrior, 2, 100, true), (Job.Knight, 4, 200, false));
            Judge($"locked {job}", me.Choose(null), s[1]);
            s = Set(job, (Job.Mage, 1.5f, 20, true), (Job.Knight, 2, 200, true));
            Judge($"locked {job}, a knight holds it too", me.Choose(null), s[1]);
        }
        { var s = Set(Job.Assassin, (Job.Knight, 2.5f, 200, false), (Job.Mage, 9, 60, false)); Judge("free assassin beside a knight", me.Choose(null), s[1]); s = Set(Job.Assassin, (Job.Knight, 5, 200, false)); Judge("assassin with only a knight left", me.Choose(null), s[0]); s = Set(Job.Assassin, (Job.Warrior, 3, 100, false), (Job.Mage, 20, 60, false)); Judge("assassin, a mage at the other end", me.Choose(null), s[1]); }
        // Raised threat: before others of the same class, never before a higher class.
        foreach (var job in new[] { Job.Warrior, Job.Knight, Job.Healer })
        {
            var s = Set(job, (Job.Warrior, 3, 100, false), (Job.Warrior, 5, 100, false)); Judge($"{job}, two warriors", me.Choose(null), s[0]); s[1].Raise(300, 5); Judge($"{job}, the farther warrior has raised its threat", me.Choose(null), s[1]);
            s = Set(job, (Job.Warrior, 3, 100, false), (Job.Mage, 5, 100, false)); s[1].Raise(900, 5); Judge($"{job}, a farther mage with raised threat", me.Choose(null), s[0]);
        }
        { var s = Set(Job.Warrior, (Job.Warrior, 2, 100, true), (Job.Warrior, 1.2f, 100, true)); s[0].Raise(100, 5); Judge("locked, one of two has raised its threat", me.Choose(s[1]), s[0]); s = Set(Job.Warrior, (Job.Warrior, 2, 100, true), (Job.Mage, 1.5f, 100, true)); s[1].Raise(900, 5); Judge("locked, a mage with raised threat against a warrior", me.Choose(null), s[0]); s[1].Raise(900, 5); Must($"raised threat ends at {MostRaised}", s[1].Raised == MostRaised); }
        { var s = Set(Job.Warrior, (Job.Warrior, 7.5f, 100, false), (Job.Mage, 9, 60, false)); Judge("nobody in the search range", me.Choose(null), s[0]); }
        { var s = Set(Job.Mage, (Job.Mage, 6, 100, false), (Job.Knight, 7, 200, false)); Judge("mage in combat keeps its target when a knight is there", me.Choose(s[0]), s[0]); Judge("mage that searches takes the knight", me.Choose(null), s[1]); }
        // The dash: warrior and assassin, out of combat, beyond the lock; the warrior inside its search range.
        foreach (var job in all)
            foreach (float far in new[] { 2f, 5.5f, 7f })
            {
                var s = Set(job, (Job.Mage, far, 100, false)); me.Look(s[0]); me.InCombat = false; bool want = far > 2.4f && (job == Job.Assassin || job == Job.Warrior && far < 6);
                Must($"{job} at {far:0.0} m {(want ? "should dash" : "should not dash")}", me.Springs(far) == want);
                if (want) { me.fought = s[0]; me.fought_at = Time.time; Must($"{job} dashes again to the one it was just locked with", !me.Springs(far)); }
            }
        { var s = Set(Job.Warrior, (Job.Warrior, 3, 100, false), (Job.Knight, 5.5f, 200, false), (Job.Assassin, 2.8f, 80, false)); var got = me.Choose(null); Judge("free warrior, a knight and others in the search range", got, s[1]); me.Look(got); me.InCombat = false; Must("free warrior dashes to the knight", me.Springs(5.5f)); }
        // Two warriors and one assassin who dashes past both: exactly one goes.
        {
            var s = Set(Job.Warrior, (Job.Assassin, 6, 80, false)); second.job = Job.Warrior; second.Health = second.maxHealth; second.Put(new Vector3(West + 1, 0, .6f)); var a = s[0]; a.dash = 1; a.Face(Vector3.left);
            int go = (me.Breakable() ? 1 : 0) + (second.Breakable() ? 1 : 0); Must($"two warriors, one dashing assassin: {go} of them go", go == 1);
            a.Put(new Vector3(West + 9, 0, 0)); second.Health = 0; Must("warrior goes for a dash from beyond its search range", !me.Breakable());
        }

        foreach (var k in kept) { var r = k.r; r.Forget(); r.Health = k.Health; r.Put(k.position); r.transform.rotation = k.rotation; r.Locking = k.Locking; r.rival = k.rival; r.shunned = k.shunned; r.shunned2 = k.shunned2; r.Close = k.Close; r.Holder = k.Holder; r.ward = k.ward; r.keeper = k.keeper; r.quarry = k.quarry; r.hunter = k.hunter; r.dash = k.dash; r.mark = k.mark; r.fought = k.fought; r.raises.Clear(); r.raises.AddRange(k.raises); }
        me.job = jobs.Item1; second.job = jobs.Item2; for (int i = 0; i < foes.Count; i++) foes[i].job = jobs.Item3[i];
        lines.Insert(0, $"aims: {fine} set scenes chosen right, {lines.Count} not {(lines.Count == 0 ? "ok" : "WRONG")}");
        return lines;
    }
}
#endif
