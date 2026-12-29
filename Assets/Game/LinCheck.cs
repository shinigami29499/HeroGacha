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
                stands[h] = h.Alive && h.Showing == "block" && !h.Guarding && !h.Warding ? stands.GetValueOrDefault(h) + dt : 0; longest = Mathf.Max(longest, stands[h]);
            }
        }
    }
    public static void Tell(StringWriter log) => log.WriteLine($"guard, all over the check: longest {longest:0.00} s in the stance after the dome was gone {Say(longest < .25f)}");

    /// <summary>The barrier of the dome: caught damage goes to it and not to her, all of it used up ends the dome early, and when its time is over nothing follows: no punch, no damage, and she fights on at once. When it breaks there is a blast around her, even if she is stunned. Nothing, half, everything, and everything with a stun at the end.</summary>
    static IEnumerator Barrier(StringWriter log)
    {
        yield return Rests(log); yield return Reach(log); yield return Chains(log); Hero.Plain = false;
        for (int kind = 0; kind < 4; kind++)
        {
            string name = kind switch { 0 => "nothing caught", 1 => "half caught", 2 => "broken", _ => "broken, then stunned" }, said = "not judged";
            for (int tries = 0; tries < 12 && said == "not judged"; tries++)
            {
                yield return Ready_(3); Hero hero = null; for (int i = 0; i < 400 && !hero; i++) { hero = Hero.Team.Find(h => h.job == Job.Warrior && Free(h)); Nurse(); if (!hero) yield return null; } if (!hero) continue;
                Foe one = null, two = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true, Dizzy: false, Safe: false, Giant: false, Dashing: false } x) if (!one) one = x; else two = x; if (!two) { for (int i = 0; i < 40; i++) { Nurse(); yield return null; } continue; }
                hero.Put(new Vector3(Mathf.Clamp(hero.transform.position.x, -5, 5), 0, .3f)); var at = Flat(hero.transform.position); float used = -1, ended = -1, free = -1, harm = 0, lost = 0, off = 0, moved = 0, start = Time.time, last = -9; bool broke = false, blocked = false, still = false, covered = false; int punches = 0, hit = 0, blasted = 0, answers = hero.Answers; float blast = 0, wants = 0; bool aside = false; var burnt = new HashSet<Fighter>(); var side = at.x > 0 ? Vector3.left : Vector3.right;
                void Ended(Hero h, float share, bool b) { if (h != hero) return; used = share; broke = b; ended = Time.time; }
                void Blow(Fighter of, Fighter by, Fighter.Strike s) { if (by == hero && s.name == "dome blast") { blasted++; burnt.Add(of); blast = s.damage / (s.critical ? hero.Kit.times : 1); wants = hero.Strong(new Fighter.Strike { damage = Hero.DomeBlast }).damage; } if (by != hero || s.name != "giant fist" || blocked) return; hit++; if (Time.time > last) punches++; last = Time.time; harm += s.damage; }
                Hero.DomeEnded += Ended; Fighter.Landed += Blow; Nurse(); hero.Rear(one); float full = hero.BarrierFull; int blows = kind == 1 ? 2 : 3, given = 0; float each = full * (kind == 1 ? .25f : .4f) / hero.Open;
                for (; Time.time - start < 3;)
                {
                    blocked |= hero.Warding; covered |= kind > 0 && hero.Guarding && hero.Sheltered;          // a block by chance has a punch of its own
                    // Until the dome is gone the enemies stand far off on the side she will strike to, so that only the blows of this check count; then two stand in front of her, where the old punch would reach them.
                    foreach (var f in Fighter.All) if (f != hero && f is Ranked { Alive: true } r) { if (ended < 0) r.Put(new Vector3(at.x + side.x * (r is Foe ? 8.5f : -4), 0, r.transform.position.z)); else if (kind < 2 && Time.time - ended < .5f && r == one) r.Put(at + side * 1.6f); else if (kind < 2 && Time.time - ended < .5f && r == two) r.Put(at + side * 1.9f + Vector3.forward); }
                    if (kind > 0 && given < blows && Time.time - start > .2f + .2f * given && hero.Guarding)
                    {
                        Nurse(); float life = hero.Health, had = hero.Barrier; one.Cleanse(); hero.Hurt(one, new Fighter.Strike { damage = each, push = 4 }, hero.Middle); given++; lost = Mathf.Max(lost, life - hero.Health); off = Mathf.Max(off, Mathf.Abs(had - hero.Barrier - Mathf.Min(had, each * hero.Open)));
                        if (!hero.Guarding) { one.Put(at + side * 1.25f); two.Put(at - side * 1.25f); one.Ignite(hero, 0, 0); two.Ignite(hero, 0, 0); if (kind == 3) hero.Fresh().Stagger(Vector3.zero, 1.2f); bool a = one.Safe, b = two.Safe; yield return null; aside = (a || one.Safe) && !burnt.Contains(one) || (b || two.Safe) && !burnt.Contains(two); }          // one before and one behind her, the others are far away
                    }
                    if (hero.Guarding) { Nurse(); moved = Mathf.Max(moved, Flat(hero.transform.position - at).magnitude); } yield return null; if (ended >= 0 && free < 0 && (hero.Striking || hero.Rushing || hero.Casting)) free = Time.time; still |= ended >= 0 && Time.time - ended > .1f && hero.Safe && !hero.Evades && !hero.Warding && !hero.Casting; if (ended >= 0 && Time.time - ended > 1) break;
                }
                Hero.DomeEnded -= Ended; Fighter.Landed -= Blow; float wanted = kind == 0 ? 0 : kind == 1 ? .5f : 1; if (ended < 0 || covered || !hero.Alive || Mathf.Abs(used - wanted) > .02f || given < (kind == 0 ? 0 : blows) || kind != 3 && hero.Dizzy) { for (int i = 0; i < 30; i++) { Nurse(); yield return null; } continue; }          // somebody else's shot came in between, or Sanctuary, under which only half comes through
                string caught = kind == 0 ? "" : $"barrier falls by what is caught, {off:0.00} off {Say(off < .01f)}, health lost {lost:0.0} {Say(lost == 0)}, "; float up = ended - start; string time = $"{(broke ? "broke" : "ended")} after {up:0.00} s {Say(kind < 2 ? !broke && up > 1.4f : broke && up < 1)}, she moved {moved * 100:0.0} cm {Say(moved < .001f)}";
                if (kind > 1) { int Lit(Foe f) { var b = f.BurnOf(hero); return b.level * Hero.BurnStep + b.stacks; } if (!one.Alive || !two.Alive || aside) continue; said = $"{caught}{time}, blast hits {blasted} {Say(blasted == 2)}, damage {blast:0.0} of {wants:0.0} {Say(blasted > 0 && Mathf.Abs(blast - wants) < .05f * wants)}, stacks {Lit(one)} and {Lit(two)} {Say(Lit(one) >= Hero.DomeBurn && Lit(two) >= Hero.DomeBurn)}, {punches} punches {Say(punches == 0)}"; break; }
                if (blocked || hero.Answers != answers) continue;          // a counter of its own came in between
                said = $"{caught}{time}, {punches} punches {Say(punches == 0)}, {hit} hit {Say(hit == 0)}, damage {harm:0.0} {Say(harm == 0)}, blasts {blasted} {Say(blasted == 0)}, strikes again {(free < 0 ? "never WRONG" : $"after {free - ended:0.00} s {Say(free - ended < .8f)}")}, can be hurt again {Say(!still)}";
            }
            log.WriteLine($"barrier of the dome, {name}: {said}");
        }
    }

    /// <summary>The passive counter rests after a block and after an evade, each for itself; what the dome stops never calls it.</summary>
    static IEnumerator Rests(StringWriter log)
    {
        Hero.Plain = false; string said = "not judged";
        for (int tries = 0; tries < 12 && said == "not judged"; tries++)
        {
            yield return Ready_(2); Hero hero = null; for (int i = 0; i < 400 && !hero; i++) { hero = Hero.Team.Find(h => h.job == Job.Warrior && Free(h)); Nurse(); if (!hero) yield return null; } if (!hero) continue;
            Foe foe = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true, Dizzy: false, Safe: false, Giant: false, Dashing: false } x) foe = x; if (!foe) { yield return null; continue; }
            var at = new Vector3(Mathf.Clamp(hero.transform.position.x, -5, 5), 0, .3f); hero.Put(at); bool whole = true; var came = new int[4]; float rest = -1, first = -1; bool measure = false;
            for (int k = 0; k < 4 && whole; k++)          // a block, a second one at once, an evade in the rest of the block, a block after the rest
            {
                for (float from = Time.time; (!Free(hero) || k == 3 && hero.BlockRest > 0) && Time.time - from < 4;) { Room(); yield return null; }
                if (k == 3 && hero.BlockRest > 0) { whole = false; break; }          // she has blocked somebody by chance in the meantime
                if (!Free(hero) || k is 1 or 2 && hero.BlockRest < .12f) { whole = k == 2 && Free(hero); if (!whole) break; }
                Room(); foe.Put(hero.transform.position + Vector3.right * 1.3f); int was = hero.Answers; bool block = k != 2; measure = true; if (block) hero.Fend(foe, k == 0); else hero.Elude(foe);
                while (hero.Warding || hero.Evades) { Room(); yield return null; } came[k] = hero.Answers - was; whole &= !hero.Stunned && hero.Alive && foe.Alive && came[k] is 0 or 1;
            }
            if (!whole) { yield return null; continue; }
            // A counter at somebody who is gone costs no rest: the next block is answered at once.
            for (float from = Time.time; (!Free(hero) || hero.BlockRest > 0) && Time.time - from < 4;) { Room(); yield return null; }
            if (!Free(hero) || hero.BlockRest > 0 || !foe.Alive) { yield return null; continue; }
            Room(); foe.Put(hero.transform.position + Vector3.right * 1.3f); hero.Fend(foe, false); while (hero.Warding) { Room(); yield return null; }
            void Away() { Nurse(); float x = hero.transform.position.x; foreach (var f in Fighter.All) if (f != hero && f is Ranked { Alive: true } r) r.Put(new Vector3(x + (x > 0 ? -9 : 9), 0, r.transform.position.z)); }
            Away(); for (float from = Time.time; !Free(hero) && Time.time - from < 4;) { Away(); yield return null; }
            bool free_ = hero.BlockRest <= 0;
            said = $"a counter that reaches nobody costs no rest {Say(free_)}, a block is answered {Say(came[0] == 1)}, the next one within the rest is not {Say(came[1] == 0)}, an evade has its own rest {Say(came[2] == 1)}, the rest takes {rest:0.00} s {Say(Mathf.Abs(rest - Hero.CounterRest) < .1f)}, then a block is answered again {Say(came[3] == 1)}";
            void Room() { Nurse(); if (measure && first < 0 && hero.BlockRest > 0) first = Time.time; if (first >= 0 && rest < 0 && hero.BlockRest <= 0) rest = Time.time - first; foreach (var f in Fighter.All) if (f != hero && f != foe && f is Ranked { Alive: true } r) r.Put(new Vector3(at.x + (at.x > 0 ? -8 : 8), 0, r.transform.position.z)); }
        }
        log.WriteLine("counter, its rest: " + said);
    }

    /// <summary>Attack 1 and attack 2: what is written down for each blow, and then every blow struck at somebody who stands before her: seconds until it lands and until she is free again, damage, what it does. Whatever differs is an advantage for one of them.</summary>
    static IEnumerator Chains(StringWriter log)
    {
        var fists = Hero.Blows(false); var feet = Hero.Blows(true); string odd = fists.Count == feet.Count ? "" : " length"; float harm = 0, whole = 0;
        for (int i = 0; i < Mathf.Min(fists.Count, feet.Count); i++)
        {
            var a = fists[i]; var b = feet[i]; harm += a.damage; whole += a.windup + a.hold + a.recover; if (a.name == b.name && a.pose == b.pose) odd += $" {i + 1} looks the same"; b.name = a.name; b.pose = a.pose; b.low = a.low; if (!a.Equals(b)) odd += $" {i + 1}";
        }
        log.WriteLine($"chains, as written: {fists.Count} blows each, {whole:0.00} s, {harm:0} damage; different in blow:{(odd == "" ? " none" : odd)} {Say(odd == "")}");
        bool plain = Hero.Plain; Hero.Plain = true; var got = new (float hit, float end, float harm, Fighter.Impact what, bool ok)[2, 3]; var landed = Fighter.Landed; var met = Fighter.Met; var why = new Dictionary<string, int>();
        for (int k = 0; k < 2; k++) for (int n = 0; n < 3; n++) for (int tries = 0; tries < 16 && !got[k, n].ok; tries++)
        {
            yield return Ready_(1); Hero hero = null; for (int i = 0; i < 400 && !hero; i++) { hero = Hero.Team.Find(h => h.job == Job.Warrior && Free(h)); Nurse(); if (!hero) yield return null; } if (!hero) continue;
            Foe foe = null; for (int i = 0; i < 400 && !foe; i++) { foreach (var f in Fighter.All) if (f is Foe { Alive: true, Dizzy: false, Safe: false, Giant: false, Dashing: false, Carried: false, Striking: false } x && x.Unworn) foe = x; if (!foe) { Nurse(); yield return null; } } if (!foe || !Free(hero)) { string e = foe ? "she was busy again" : "no enemy was free"; why[e] = why.GetValueOrDefault(e) + 1; continue; }
            float might = hero.Strong(new Fighter.Strike { damage = 1 }).damage ; var at = new Vector3(Fighter.Edge - 2.5f, 0, .3f);          // everybody else waits at the other edge, further off than anybody shoots
            hero.Put(at); foe.Put(at + Vector3.right * .95f); Room(); float from = Time.time, hit = -1, hurt = 0; var what = Fighter.Impact.Flinch; bool other = false; string by_whom = "";
            Fighter.Landed = (who, by, s) => { landed?.Invoke(who, by, s); if (who == foe && by == hero && s.basic && hit < 0) { hit = Time.time - from; hurt = s.critical ? s.damage / hero.Kit.times : s.damage; } else if (who == foe || who == hero) { other = true; by_whom = $"{by.name}{(by is Ranked r ? " " + r.Showing : "")} at {Mathf.Abs(by.transform.position.x):0} m struck {(who == foe ? "the enemy" : "her")}"; } }; Fighter.Met = (who, how, striking, s) => { met?.Invoke(who, how, striking, s); if (who == foe && by_(s)) what = how; };
            bool by_(Fighter.Strike s) => s.basic; hero.Try(k == 1, n, foe); while (hero.Engrossed && Time.time - from < 3) { Room(); yield return null; } float end = Time.time - from; for (float t = 0; t < .25f; t += Time.deltaTime) { Room(); yield return null; }
            if (hit < 0 || other || hero.Stunned || !hero.Alive || !foe.Alive || k == 1 && got[0, n].ok && what != got[0, n].what) { string e = hit < 0 ? "missed" : other ? by_whom : !foe.Alive ? "the enemy fell" : !hero.Alive || hero.Stunned ? "she was stopped" : $"{got[0, n].what} against {what}"; why[e] = why.GetValueOrDefault(e) + 1; }
            Fighter.Landed = landed; Fighter.Met = met; got[k, n] = (hit, end, hurt / might, what, hit > 0 && !other && hero.Alive && foe.Alive && !hero.Stunned && (k == 0 || !got[0, n].ok || what == got[0, n].what));          // who only flinches holds her blow for a shorter time than who is stopped by it: compared only where both did the same
            void Room() { Nurse(); foreach (var f in Fighter.All) if (f != hero && f != foe && f is Ranked { Alive: true } r) r.Put(new Vector3(-Fighter.Edge, 0, r.transform.position.z)); }
        }
        Hero.Plain = plain; Fighter.Landed = landed; Fighter.Met = met; string said = ""; float late = 0, more = 0; int judged = 0; bool same = true;
        for (int n = 0; n < 3; n++) { var a = got[0, n]; var b = got[1, n]; said += $"; {n + 1}: "; if (!a.ok || !b.ok) { said += "not judged"; continue; } judged++; late = Mathf.Max(late, Mathf.Abs(a.hit - b.hit), Mathf.Abs(a.end - b.end)); more = Mathf.Max(more, Mathf.Abs(a.harm - b.harm)); said += $"lands {a.hit:0.00} {b.hit:0.00} s, free {a.end:0.00} {b.end:0.00} s, damage {a.harm:0.0} {b.harm:0.0}, {a.what} {b.what}"; }
        log.WriteLine($"chains, attack 1 and 2 struck one by one{said}: {judged} of 3 judged {Say(judged > 1)}{(judged > 1 ? "" : " (" + string.Join(", ", System.Linq.Enumerable.Select(why, w => $"{w.Value} x {w.Key}")) + ")")}, times differ by {late * 1000:0} ms {Say(late < .05f)}, damage by {more:0.0} {Say(more < .1f)}");
    }

    /// <summary>A shot is answered only if whoever shot stands within reach of the counter; a blow by hand always.</summary>
    static IEnumerator Reach(StringWriter log)
    {
        Hero.Plain = false; const int Cases = 6; var came = new int[Cases]; var ran = new int[Cases]; for (int k = 0; k < Cases; k++) came[k] = -1;
        for (int tries = 0; tries < 40 && System.Array.IndexOf(came, -1) >= 0; tries++)
        {
            int k = System.Array.IndexOf(came, -1); bool block = k < 3, shot = k % 3 != 0; float far = k % 3 == 0 ? 1.3f : k % 3 == 1 ? 2 : 5;          // by hand; a shot from close by; a shot from far off
            yield return Ready_(2); Hero hero = null; for (int i = 0; i < 400 && !hero; i++) { hero = Hero.Team.Find(h => h.job == Job.Warrior && Free(h) && h.BlockRest <= 0 && h.EvadeRest <= 0); Nurse(); if (!hero) yield return null; } if (!hero) continue;
            Foe foe = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true, Dizzy: false, Safe: false, Giant: false, Dashing: false } x) foe = x; if (!foe) { yield return null; continue; }
            var at = new Vector3(0, 0, .3f); hero.Put(at); Room(); foe.Put(at + Vector3.right * far); int was = hero.Answers, runs = hero.Rushes; if (block) hero.Fend(foe, true, shot); else hero.Elude(foe, true, shot);
            bool whole = true; while (hero.Warding || hero.Evades) { Room(); if (hero.Alive && foe.Alive) foe.Put(at + Vector3.right * far); whole &= !hero.Stunned; yield return null; }
            if (!whole || !hero.Alive || !foe.Alive) continue; came[k] = hero.Answers - was; ran[k] = hero.Rushes - runs;
            void Room() { Nurse(); foreach (var f in Fighter.All) if (f != hero && f != foe && f is Ranked { Alive: true } r) r.Put(new Vector3(-Fighter.Edge, 0, r.transform.position.z)); }
        }
        string Tell(int k, int want) => $"{(k % 3 == 0 ? "by hand" : k % 3 == 1 ? "shot from 2 m" : "shot from 5 m")} {(came[k] < 0 ? "not judged" : came[k] == want && (want > 0 || ran[k] == 0) ? (want > 0 ? "answered" : "not answered") + " ok" : $"{came[k]} answers, {ran[k]} runs WRONG")}";
        log.WriteLine($"counter, its reach: after a block {Tell(0, 1)}, {Tell(1, 1)}, {Tell(2, 0)}; after an evade {Tell(3, 1)}, {Tell(4, 1)}, {Tell(5, 0)}");
    }

    /// <summary>A blow from far off: she runs to it and it is seen on the way; then it lands.</summary>
    static IEnumerator Dash(StringWriter log)
    {
        Hero.Plain = false; string said = "not judged"; int off = 0;
        for (int tries = 0; tries < 12 && said == "not judged"; tries++)
        {
            yield return Ready_(1); Hero hero = null; for (int i = 0; i < 400 && !hero; i++) { hero = Hero.Team.Find(h => h.job == Job.Warrior && Free(h)); Nurse(); if (!hero) yield return null; } if (!hero) continue;
            Foe foe = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true, Safe: false, Giant: false, Dashing: false } x) foe = x; if (!foe) { yield return null; continue; }
            var at = new Vector3(Mathf.Clamp(hero.transform.position.x, -5, 2), 0, .3f); hero.Put(at); foe.Put(at + Vector3.right * 3.2f); int was = hero.Rushes;
            float fast = 0, took = 0; bool other = false; var last = Flat(hero.transform.position); void Room() { Nurse(); foreach (var f in Fighter.All) if (f != hero && f is Ranked { Alive: true } r) r.Put(f == foe ? at + Vector3.right * 3.2f : new Vector3(at.x - 8, 0, r.transform.position.z)); }
            Room(); hero.Show(0); while (hero.Rushing && took < 2) { Room(); yield return End; other |= hero.Evades; took += Time.deltaTime; var now = Flat(hero.transform.position); fast = Mathf.Max(fast, (now - last).magnitude / Mathf.Max(.0001f, Time.deltaTime)); last = now; }
            float gap = Flat(foe.transform.position - hero.transform.position).magnitude;
            if (hero.Rushes == was || hero.Stunned || !hero.Alive || hero.Guarding || hero.Warding || hero.Evades || other) continue;          // something else came in between
            if (!hero.Striking && !hero.Rushing && took < .4f) { off++; continue; }          // broken off on the way, no blow came of it: another run is measured
            said = $"a blow from 3.2 m is run to: {took:0.00} s {Say(took is > .4f and < .7f)}, at most {fast:0.0} m/s {Say(fast < Hero.RushSpeed + 1)}, arrives {gap:0.00} m before it {Say(gap < 1.7f && gap > .5f)}";
        }
        log.WriteLine($"dash to a blow: {said}, {off} runs broken off before {Say(off < 4)}");
    }

    static bool Free(Hero h) => h && h.Alive && !h.Casting && !h.Safe && !h.Guarding && !h.Warding && !h.Rushing && !h.Stunned && !h.Carried && !h.Striking;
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
                foe.Ignite(lin, 0, 0); foe.Leave(1); foe.Sear(lin, 0, 2); power = lin.Flame * 2; float lost = 0, time = 0, was = foe.Health, else_ = 0; string whose = ""; void Took(Fighter of, Fighter by, float much, Texts.Kind kind) { if (of != foe) return; if (by == lin && kind == Texts.Kind.Burn) lost += much; else { else_ += much; whose = $"{(by as Ranked)?.Class} {kind}"; } } Fighter.Withered += Took; void Blow(Fighter of, Fighter by, Fighter.Strike s) { if (of == foe) time = -99; } Fighter.Landed += Blow;
                for (int i = 0; i < 90 && foe.Alive; i++) { foe.Put(new Vector3(lin.transform.position.x > 0 ? -Fighter.Edge : Fighter.Edge, 0, 0)); yield return null; time += Time.deltaTime; } Fighter.Landed -= Blow; Fighter.Withered -= Took; float all = was - foe.Health;
                if (time > 0 && foe.Alive) took = $"{lost / time:0.0} a second, wanted {power:0.0} {Say(Mathf.Abs(lost / time - power) < power * .1f)}, health lost in all {all:0.0} in {time:0.00} s{(else_ > 0 ? $", {else_:0.0} of it by {whose}" : "")}";
            }
            log.WriteLine("burn, damage of two levels: " + took);

            // A level and 3 stacks; a second later one stack more and a level more: the stacks begin again, the first level does not (owner, 28 December 2026). All within one picture, so nobody strikes in between.
            if (foe.Alive)
            {
                const float step = .05f; foe.Ignite(lin, 0, 0); foe.Leave(1); foe.Sear(lin, 3, 1); for (int i = 0; i < 20; i++) { foe.Smoulder(step); foe.Leave(1); }
                float was = foe.BurnTime; foe.Sear(lin, 1); bool kept = foe.BurnTime == was && foe.BurnOf(lin) == (1, 4); foe.Sear(lin, 0, 1); kept &= foe.BurnTime == Hero.BurnLasts && foe.BurnOf(lin) == (2, 4);
                float stacks = -1, first = -1, second = -1; bool shows = true; var signs = new Fighter.State[Fighter.MostStates];
                for (float time = step; second < 0 && time < Hero.BurnLasts + 3; time += step)
                {
                    foe.Smoulder(step); foe.Leave(1); var b = foe.BurnOf(lin); if (stacks < 0 && b.stacks == 0) stacks = time; if (first < 0 && b.level < 2) first = time + 1; if (b.level == 0) second = time;
                    int n = foe.States(signs); for (int i = 0; i < n; i++) if (signs[i].what == Fighter.Mark.Burn) shows &= signs[i].level == b.level && signs[i].left == foe.BurnTime && signs[i].full == Hero.BurnLasts;
                }
                static bool About(float is_, float wanted) => Mathf.Abs(is_ - wanted) < .11f;
                log.WriteLine($"burn, own times: a new stack leaves the level alone {Say(kept)}, the stacks end {stacks:0.0} s after the last one {Say(About(stacks, Hero.StacksLast))}, the first level {first:0.0} s after it was made {Say(About(first, Hero.BurnLasts))}, the second {second:0.0} s {Say(About(second, Hero.BurnLasts))}, the sign shows the longest time {Say(shows)}");
            }
        }

        // Every second usual hit gives a stack.
        int hits = 0, lit = 0; void Hit(Fighter of, Fighter by, Fighter.Strike s) { if (by == lin && s.basic && s.damage < of.Health) hits++; if (by == lin && s.basic) { hit_ = of; stacks_ = of.BurnOf(lin).level * Hero.BurnStep + of.BurnOf(lin).stacks; } }
        void Met(Fighter of, Fighter.Impact what, bool striking, Fighter.Strike s) { if (of == hit_ && of.Alive && of.BurnOf(lin) is var b && b.level * Hero.BurnStep + b.stacks > stacks_) lit += b.level * Hero.BurnStep + b.stacks - stacks_; hit_ = null; }
        Hero.Plain = false; Fighter.Landed += Hit; Fighter.Met += Met; int only = 0; foreach (var h in Hero.Team) if (h.job == Job.Warrior) only++;
        for (float from = Time.time; hits < 12 && Time.time - from < 20;) { Nurse(); if (!Arena.Fighting) yield return Ready_(2); yield return null; } Fighter.Landed -= Hit; Fighter.Met -= Met;
        log.WriteLine(hits < 6 || only > 1 ? $"burn, usual hits: {hits} of one warrior, not judged" : $"burn, usual hits: {hits} landed, {lit} stacks {Say(Mathf.Abs(lit * Hero.BurnEvery - hits) <= Hero.BurnEvery)}");

        yield return Barrier(log);

        yield return Dash(log);

        // The answers. 0: a block by chance; 2: an evade.
        for (int kind = 0; kind < 3; kind += 2)
        {
            string name = kind == 0 ? "a block by chance" : "an evade", said = "not judged";
            for (int tries = 0; tries < 24 && said == "not judged"; tries++)
            {
                yield return Ready_(4); Hero hero = null; for (int i = 0; i < 300 && !hero; i++) { hero = Hero.Team.Find(h => h.job == Job.Warrior && Free(h)); Nurse(); if (!hero) yield return null; } if (!hero) continue;
                var all = new List<Foe>(); foreach (var f in Fighter.All) if (f is Foe { Alive: true, Dizzy: false, Safe: false, Giant: false, Dashing: false } x) all.Add(x); if (all.Count < 3) { for (int i = 0; i < 40; i++) { Nurse(); yield return null; } continue; }
                hero.Put(new Vector3(Mathf.Clamp(hero.transform.position.x, 5 - Fighter.Edge, Fighter.Edge - 2), 0, .3f)); var at = Flat(hero.transform.position); foreach (var f in Fighter.All) if (f != hero && f is Ranked { Alive: true } r) r.Put(at + new Vector3(-5, 0, r.transform.position.z - at.z));          // everybody out of the way
                all[0].Put(at + Vector3.right * 1.5f); all[1].Put(at + new Vector3(1.9f, 0, 1)); all[2].Put(at + Vector3.left * 2.2f); foreach (var f in all) f.Ignite(hero, 0, 0);
                var struck = new Dictionary<Fighter, int>(); bool critical = true; float first = -1; int wrong = 0, points = hero.Answers; void Blow(Fighter of, Fighter by, Fighter.Strike s) { if (by != hero || s.name != "giant fist" && s.burn != Hero.PointBurn) return; if (first < 0) first = Time.time; struck[of] = struck.GetValueOrDefault(of) + 1; critical &= s.critical; }
                Fighter.Landed += Blow; float start = Time.time; if (kind == 0) hero.Fend(all[0]); else hero.Elude(all[0]);
                bool aside = false; for (; Time.time - start < 1.1f;) { Nurse(); if (first < 0 && kind == 0) all[1].Put(at + new Vector3(1.9f, 0, 1)); bool Gone(Foe f) => f.Safe || Flat(f.transform.position - hero.transform.position).magnitude > Hero.FistWide - .1f; bool a = Gone(all[0]), b = Gone(all[1]); yield return null; aside = (a || Gone(all[0])) && !struck.ContainsKey(all[0]) || (b || Gone(all[1])) && !struck.ContainsKey(all[1]); if (first >= 0) break; }
                Fighter.Landed -= Blow; if (hero.Stunned || !hero.Alive || first < 0 && tries < 23 || kind == 0 && aside) continue;          // one of the two stepped aside or was thrown out of reach by somebody else just then
                int Lit(int i) { var b = all[i].BurnOf(hero); return b.level * Hero.BurnStep + b.stacks; }
                if (first < 0) { said = "no answer came, WRONG"; break; } foreach (var (f, n) in struck) if (f == all[2]) wrong++; string soon = $"after {first - start:0.00} s {Say(first - start < 1)}";
                said = kind switch
                {
                    0 => $"the punch lands {soon}, {struck.Count} hit {Say(struck.Count >= 2 && struck.ContainsKey(all[0]))}, nobody behind her {Say(wrong == 0)}, stacks {Lit(0)} and {Lit(1)} {Say(Lit(0) == Hero.FistBurn && Lit(1) == Hero.FistBurn)}",
                    _ => $"the blow lands {soon}, {struck.Count} hit {Say(struck.Count == 1 && struck.ContainsKey(all[0]))}, critical {Say(critical)}, stacks {Lit(0)} {Say(Lit(0) == Hero.PointBurn)}, one blow {Say(hero.Answers == points + 1)}",
                };
            }
            log.WriteLine($"answer to {name}: {said}");
        }
        end: Hero.Auto = auto; Hero.Plain = plain; Weather.Set(sky);
    }
    static int stacks_; static Fighter hit_;
}
