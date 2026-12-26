using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch): the burn (stacks, levels, an entry for each attacker, its damage and its end) and what Lin does out of her defence: the wide punch after a block, with and without the dome, the one blow at the weak point after an evade, a stack for every second usual hit. Watch looks all over the check whether anybody stands in the guard without a reason.</summary>
public static class LinCheck
{
    static string Say(bool ok) => ok ? "ok" : "WRONG"; static Vector3 Flat(Vector3 v) { v.y = 0; return v; } static readonly WaitForEndOfFrame End = new();
    static void Nurse() { foreach (var f in Fighter.All) f.Leave(1); }
    static readonly Dictionary<Hero, float> stands = new(); static float longest, still;          // seconds: in the guard without dome or block; in the dome without a punch although somebody is near

    /// <summary>Runs beside all other checks.</summary>
    public static IEnumerator Watch()
    {
        stands.Clear(); longest = still = 0; var idle = new Dictionary<Hero, float>();
        while (true)
        {
            yield return End; float dt = Time.deltaTime; if (dt <= 0) continue;
            foreach (var h in Hero.Team)
            {
                stands[h] = h.Alive && h.Showing == "block" && !h.Guarding && !h.Warding ? stands.GetValueOrDefault(h) + dt : 0; longest = Mathf.Max(longest, stands[h]); bool near = false; foreach (var f in Fighter.All) near |= f is Foe { Alive: true } && Flat(f.transform.position - h.transform.position).magnitude < 4;
                idle[h] = h.job == Job.Warrior && h.Guarding && near && h.Showing == "block" ? idle.GetValueOrDefault(h) + dt : 0; still = Mathf.Max(still, idle[h]);
            }
        }
    }
    public static void Tell(StringWriter log) => log.WriteLine($"guard, all over the check: longest {longest:0.00} s in the stance after the dome was gone {Say(longest < .25f)}, longest {still:0.00} s in the dome without a punch while an enemy was near {Say(still < .75f)}");

    static bool Free(Hero h) => h && h.Alive && !h.Casting && !h.Safe && !h.Guarding && !h.Warding && !h.Stunned && !h.Carried && !h.Striking;
    static IEnumerator Ready_(int foes) { int Many() { int n = 0; foreach (var f in Fighter.All) if (f is Foe { Alive: true }) n++; return n; } if (!Arena.Fighting || Many() < foes) { Arena.Jump(5); for (float from = Time.time; (!Arena.Fighting || Many() < foes) && Time.time - from < 8;) { Nurse(); yield return null; } } }

    public static IEnumerator Run(StringWriter log)
    {
        bool auto = Hero.Auto, plain = Hero.Plain; int sky = Weather.Kind; Hero.Auto = false; Weather.Set(0);

        // The burn alone: everybody else stands still in the meantime, so nobody adds to it.
        yield return Ready_(3); Hero lin = Hero.Team.Find(h => h.job == Job.Warrior), other = Hero.Team.Find(h => h.job != Job.Warrior); if (!lin) { log.WriteLine("burn: no warrior in the team, not judged"); goto end; } if (!other) other = Hero.Team.Find(h => h != lin);
        Foe foe = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x && x.BurnSum == default) foe = x;
        if (foe && other)
        {
            bool said_ = Texts.Words; Texts.Words = true; Texts.Clear();          // the word is said at most once a second for one body, and not at all while many others are to be read
            Nurse(); foe.Ignite(lin, 0, 0); int words = 0; void Word(Fighter who, Texts.Kind kind, int much, string word) { if (who == foe && word == Texts.Burn) words++; } Texts.Printed += Word;
            foe.Sear(lin, 4); bool quiet_ = foe.BurnOf(lin) == (0, 4) && !foe.Burning && foe.BurnLeft == 0 && words == 0; foe.Sear(lin, 3); bool up = foe.BurnOf(lin) == (1, 2) && foe.Burning && words == 1; foe.Sear(other, 3); bool own = foe.BurnOf(lin) == (1, 2) && foe.BurnOf(other) == (0, 3) && foe.BurnSum == (1, 5) && foe.BurnTop == (1, 2);
            foe.Sear(lin, 0, 20); bool high = foe.BurnOf(lin) == (21, 2) && foe.BurnTop == (21, 2); float power = lin.Flame, left = foe.BurnLeft; bool follows = Mathf.Abs(left - 21 * power * Hero.BurnLasts) < .5f; Texts.Printed -= Word; Texts.Words = said_;
            log.WriteLine($"burn: 4 stacks only wait {Say(quiet_)}, 7 are 1 level and 2 stacks with one word ({words}) {Say(up)}, an entry for each attacker {Say(own)}, no upper limit {Say(high)}, one level takes {power:0.0} a second {Say(follows)}");
            string took = "somebody struck in between, not judged";
            for (int tries = 0; tries < 8 && took.EndsWith("judged") && foe.Alive; tries++)
            {
                foe.Ignite(lin, 0, 0); foe.Leave(1); foe.Sear(lin, 0, 2); power = lin.Flame * 2; float lost = 0, time = 0, was = foe.Health; void Blow(Fighter of, Fighter by, Fighter.Strike s) { if (of == foe) time = -99; } Fighter.Landed += Blow;
                for (int i = 0; i < 90 && foe.Alive; i++) { foe.Put(new Vector3(lin.transform.position.x > 0 ? -Fighter.Edge : Fighter.Edge, 0, 0)); yield return null; time += Time.deltaTime; } lost = was - foe.Health; Fighter.Landed -= Blow;
                if (time > 0 && foe.Alive) took = $"{lost / time:0.0} a second, wanted {power:0.0} {Say(Mathf.Abs(lost / time - power) < power * .1f)}";
            }
            log.WriteLine("burn, damage of two levels: " + took);
        }

        // Every second usual hit gives a stack.
        int hits = 0, lit = 0; void Hit(Fighter of, Fighter by, Fighter.Strike s) { if (by == lin && s.basic && s.damage < of.Health) hits++; if (by == lin && s.basic) { hit_ = of; stacks_ = of.BurnOf(lin).level * Hero.BurnStep + of.BurnOf(lin).stacks; } }
        void Met(Fighter of, Fighter.Impact what, bool striking, Fighter.Strike s) { if (of == hit_ && of.Alive && of.BurnOf(lin) is var b && b.level * Hero.BurnStep + b.stacks > stacks_) lit += b.level * Hero.BurnStep + b.stacks - stacks_; hit_ = null; }
        Hero.Plain = false; Fighter.Landed += Hit; Fighter.Met += Met; int only = 0; foreach (var h in Hero.Team) if (h.job == Job.Warrior) only++;
        for (float from = Time.time; hits < 12 && Time.time - from < 20;) { Nurse(); if (!Arena.Fighting) yield return Ready_(2); yield return null; } Fighter.Landed -= Hit; Fighter.Met -= Met;
        log.WriteLine(hits < 6 || only > 1 ? $"burn, usual hits: {hits} of one warrior, not judged" : $"burn, usual hits: {hits} landed, {lit} stacks {Say(Mathf.Abs(lit * Hero.BurnEvery - hits) <= Hero.BurnEvery)}");

        // The answers. 0: a block by chance; 1: a blow at the open dome; 2: an evade.
        for (int kind = 0; kind < 3; kind++)
        {
            string name = kind switch { 0 => "a block by chance", 1 => "the dome", _ => "an evade" }, said = "not judged";
            for (int tries = 0; tries < 12 && said == "not judged"; tries++)
            {
                yield return Ready_(4); Hero hero = null; for (int i = 0; i < 300 && !hero; i++) { hero = Hero.Team.Find(h => h.job == Job.Warrior && Free(h) && (kind != 1 || h.Wait <= 0)); Nurse(); if (!hero) yield return null; } if (!hero) continue;
                var all = new List<Foe>(); foreach (var f in Fighter.All) if (f is Foe { Alive: true, Dizzy: false, Safe: false, Giant: false, Dashing: false } x) all.Add(x); if (all.Count < 3) { for (int i = 0; i < 40; i++) { Nurse(); yield return null; } continue; }
                hero.Put(new Vector3(Mathf.Clamp(hero.transform.position.x, -6, 6), 0, .3f)); var at = Flat(hero.transform.position); foreach (var f in Fighter.All) if (f != hero && f is Ranked { Alive: true } r) r.Put(at + new Vector3(-5, 0, r.transform.position.z - at.z));          // everybody out of the way
                all[0].Put(at + Vector3.right * 1.5f); all[1].Put(at + new Vector3(1.9f, 0, 1)); all[2].Put(at + Vector3.left * 2.2f); foreach (var f in all) f.Ignite(hero, 0, 0);
                var struck = new Dictionary<Fighter, int>(); bool critical = true; float first = -1, last = -9, gap = 9, moved = 0; int blows = 0, wrong = 0, points = Hero.Points; void Blow(Fighter of, Fighter by, Fighter.Strike s) { if (by != hero || s.name != "giant fist" && s.burn != Hero.PointBurn) return; if (first < 0) first = Time.time; struck[of] = struck.GetValueOrDefault(of) + 1; critical &= s.critical; if (Time.time > last) { if (last > 0) gap = Mathf.Min(gap, Time.time - last); blows++; } last = Time.time; }
                Fighter.Landed += Blow; float start = Time.time; if (kind == 0) hero.Fend(all[0]); else if (kind == 1) hero.Rear(all[0]); else hero.Elude(all[0]);
                for (; Time.time - start < (kind == 1 ? 1.5f : 1.1f);) { Nurse(); if (first < 0 && kind == 0) all[1].Put(at + new Vector3(1.9f, 0, 1)); yield return null; if (kind == 1 && hero.Guarding) { moved = Mathf.Max(moved, Flat(hero.transform.position - at).magnitude); if (blows == 0 && all[0].Alive) hero.Hurt(all[0], new Fighter.Strike { damage = 9 }, at); } if (kind != 1 && first >= 0) break; }
                Fighter.Landed -= Blow; if (hero.Stunned || !hero.Alive || first < 0 && tries < 11) continue; int Lit(int i) { var b = all[i].BurnOf(hero); return b.level * Hero.BurnStep + b.stacks; }
                if (first < 0) { said = "no answer came, WRONG"; break; } foreach (var (f, n) in struck) if (f == all[2]) wrong++; string soon = $"after {first - start:0.00} s {Say(first - start < 1)}";
                said = kind switch
                {
                    0 => $"the punch lands {soon}, {struck.Count} hit {Say(struck.Count >= 2 && struck.ContainsKey(all[0]))}, nobody behind her {Say(wrong == 0)}, stacks {Lit(0)} and {Lit(1)} {Say(Lit(0) == Hero.FistBurn && Lit(1) == Hero.FistBurn)}",
                    1 => $"the first punch lands {soon}, {blows} in one dome {Say(blows >= 2)}, at least {gap:0.00} s between them {Say(gap > .45f)}, she moved {moved * 100:0.0} cm {Say(moved < .001f)}",
                    _ => $"the blow lands {soon}, {struck.Count} hit {Say(struck.Count == 1 && struck.ContainsKey(all[0]))}, critical {Say(critical)}, stacks {Lit(0)} {Say(Lit(0) == Hero.PointBurn)}, one blow {Say(Hero.Points == points + 1)}",
                };
            }
            log.WriteLine($"answer to {name}: {said}");
        }
        end: Hero.Auto = auto; Hero.Plain = plain; Weather.Set(sky);
    }
    static int stacks_; static Fighter hit_;
}
