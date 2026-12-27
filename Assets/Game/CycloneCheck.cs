using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch): the cyclone of Dragon Flame. Whom it catches, whether they are stunned and get to the middle without a jump, whether the slam throws all of them out of the crater, and how long and with how many words they are stunned. In the middle of the court, at its edge, and with a giant if there is one. Pictures cyclone0 to cyclone3 with the caster as the leader, cyclone4 to cyclone7 with a leader far away.</summary>
public static class CycloneCheck
{
    const float Core = 1.4f, Wide = 2.4f, Pull = 1.4f, Kicks = .11f, Full = 1.5f, Short = 1.5f;          // metres: the inner area, the whole slam, the small area of the pull, how high an enemy hops in a kick of its own; seconds: the stun, and that of somebody who is let go. Told once more on purpose: a changed rule has to be changed here too
    static readonly WaitForEndOfFrame End = new(); static string Say(bool ok) => ok ? "ok" : "WRONG"; static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    /// <summary>Share of the edge of the cyclone that is in the picture.</summary>
    static float InView(Vector3 mid) { int n = 0; var lens = Camera.main; if (!lens) return 1; for (int i = 0; i < 16; i++) { float a = i * Mathf.PI / 8; var p = lens.WorldToViewportPoint(mid + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * Wide); if (p.x is > 0 and < 1 && p.y is > 0 and < 1) n++; } return n / 16f; }
    class Seen { public Foe who; public Vector3 last; public float from, met = -1, harm; public bool caught, inside, fell; public int words; public bool over; public float rest = -1, let = -1; }

    /// <summary>She is stopped, or dies, while they hang in the air: all of them come down.</summary>
    static IEnumerator Stopped(StringWriter log)
    {
        void Nurse() { foreach (var f in Fighter.All) f.Leave(1); }
        foreach (bool dies in new[] { false, true })
        {
            string said = "not judged";
            for (int tries = 0; tries < 8 && said == "not judged"; tries++)
            {
                Arena.Jump(5); int Foes() { int n = 0; foreach (var f in Fighter.All) if (f is Foe { Alive: true }) n++; return n; } for (float from = Time.time; (!Arena.Fighting || Foes() < 4) && Time.time - from < 8;) { Nurse(); yield return End; }
                Hero hero = Hero.Team.Find(h => h.job == Job.Warrior && h.Alive && !h.Casting && !h.Stunned && !h.Carried); if (!hero) continue;
                hero.Put(new Vector3(0, 0, .3f)); int n2 = 0; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) { float a = n2++ * 2.4f; x.Put(new Vector3(Mathf.Cos(a), 0, .3f + Mathf.Sin(a)) * 1); }
                hero.Show(5); if (hero.Leapt < 0) continue; float high = 0; for (float from = Time.time; hero.Leapt >= 0 && hero.Leapt < .65f && Time.time - from < 4;) { Nurse(); yield return End; } foreach (var f in Fighter.All) if (f is Foe) high = Mathf.Max(high, f.Aloft); if (high < .5f) continue;
                if (dies) hero.Leave(0); else hero.Fresh().Stagger(Vector3.zero, 1.2f); if (dies ? hero.Alive : !hero.Stunned) continue;
                for (float from = Time.time; Time.time - from < 1;) { foreach (var f in Fighter.All) if (f != hero) f.Leave(1); yield return End; }
                float up = 0; bool held = false; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) { up = Mathf.Max(up, x.Aloft); held |= x.Swept; }
                said = $"they hang {high:0.00} m up, a second later {up:0.00} {Say(up < Kicks && !held)}";
            }
            log.WriteLine($"cyclone, she {(dies ? "dies" : "is stopped")} in the middle of it: {said}");
        }
    }

    public static IEnumerator Run(StringWriter log, Action<string> picture)
    {
        bool auto = Hero.Auto, plain = Hero.Plain; int sky = Weather.Kind; Hero.Auto = false; Hero.Plain = true; Weather.Set(0); bool words = Texts.Words; Texts.Words = true; var led = Hero.One; void Nurse() { foreach (var f in Fighter.All) f.Leave(1); }
        foreach (bool wall in new[] { false, true })
        {
            string said = "not judged", why = "";
            var top = new Dictionary<Foe, float>(); float giantTop = 0;
            for (int tries = 0; tries < 8 && said == "not judged"; tries++)
            {
                int Foes() { int n = 0; foreach (var f in Fighter.All) if (f is Foe { Alive: true }) n++; return n; }
                if (!Arena.Fighting || Foes() < 5) { Arena.Jump(5); for (float from = Time.time; (!Arena.Fighting || Foes() < 5) && Time.time - from < 8;) { Nurse(); yield return End; } }
                Hero hero = null; for (int i = 0; i < 240 && !hero; i++) { bool Free(Hero h) => h && h.job == Job.Warrior && h.Alive && !h.Casting && !h.Safe && !h.Stunned && !h.Carried && !h.Firm; hero = Free(Hero.One) ? Hero.One : Hero.Team.Find(Free); Nurse(); if (!hero) yield return End; } if (!hero) { why += " nobody free;"; break; }
                var all = new List<Seen>(); foreach (var f in Fighter.All) if (f is Foe { Alive: true, Dizzy: false } x) { if (x.Giant) all.Insert(0, new Seen { who = x }); else all.Add(new Seen { who = x }); } if (all.Count < 4) { why += $" only {all.Count} enemies;"; for (int i = 0; i < 60; i++) { Nurse(); yield return End; } continue; }

                // She leaps; before she is off the floor some enemies stand around her, who are pulled up, some around the place she has chosen, who are not, and one is out of reach of both.
                hero.Put(new Vector3(Mathf.Clamp(hero.transform.position.x, -6, 6), 0, .3f)); for (int i = 0; i < all.Count; i++) all[i].who.Put(new Vector3(hero.transform.position.x + 4, 0, wall ? Fighter.Back - .2f : .3f));
                Hero other = Hero.Team.Find(h => h != hero && h.Alive && h.job != Job.Warrior); if (wall && other) { Hero.One = other; other.Put(new Vector3(hero.transform.position.x > 0 ? hero.transform.position.x - 8 : hero.transform.position.x + 8, 0, .3f)); } else Hero.One = hero; for (int i = 0; i < 40; i++) { Nurse(); hero.Put(hero.transform.position); yield return End; }          // the camera comes after the leader
                for (int i = 0; i < all.Count; i++) all[i].who.Put(new Vector3(hero.transform.position.x + (hero.transform.position.x > 1 ? -5 : 5), 0, wall ? Fighter.Back - .2f : .3f));          // they have walked towards her meanwhile
                int before = Hero.Slams, shot = 0; hero.Show(5); if (hero.Leapt < 0) { why += " she did not leap;"; continue; } var mid = hero.Eye; var begin = Flat(hero.transform.position); if ((mid - begin).magnitude < 2.6f) { why += " leap too short;"; while (hero.Leapt >= 0) { Nurse(); yield return End; } continue; } int wrong = 0; Foe away = all.Count > 4 ? all[^1].who : null; float[] far = { .9f, 1.9f, 1.0f, .8f, 1.2f, 2.1f, 1.1f, .8f };          // even: around her; odd: around the landing, some in the inner area, some only in reach of the slam
                for (int i = 0; i < all.Count; i++)
                {
                    var round = i % 2 == 0 ? begin : mid; var at = round; for (int k = 0; k < 40; k++) { float a = i * 2.4f + k * .5f; at = round + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a) * .9f) * far[i % far.Length]; if (Mathf.Abs(at.x) < Fighter.Edge && at.z < Fighter.Back - .02f && at.z > Fighter.Front_ + .02f) break; }
                    if (all[i].who == away) at = new Vector3(mid.x + (mid.x > 0 ? -1 : 1) * 6, 0, mid.z * .5f); all[i].who.Put(at); all[i].last = Flat(at); all[i].from = (Flat(at) - begin).magnitude;
                }
                void Word(Fighter who, Texts.Kind kind, int much, string word) { if (word == Texts.Stun) foreach (var s in all) if (s.who == who && !s.over) s.words++; } Texts.Printed += Word;
                void Blow(Fighter of, Fighter by, Fighter.Strike b) { if (by == hero && b.name == "dragon") foreach (var s in all) if (s.who == of) s.harm = b.critical ? b.damage / hero.Kit.times : b.damage; } Fighter.Landed += Blow;
                int reach = 0; float far_ = 0, jump = 0, worst = 0, tight = 9, lone = 9, near = 9, shortest = 9, longest = 0; float deepest = 0; bool off = false, free = false, friend = false, giant = false, acted = false; float hit = -1, start = Time.time; float seen = 0; int most = 0, least = 9, inner = 0, area = 0, caught = 0, missing = 0, twice = 0; string who = "";
                for (float t = 0; Time.time - start < 7 && (hit < 0 || Time.time - hit < 3.2f);)
                {
                    yield return End; float dt = Time.deltaTime; if (dt <= 0) continue; Nurse(); if (!hero.Alive) break; float u = hero.Leapt; bool now = Hero.Slams > before; t = Time.time; var picked = shot switch { 0 => u > .30f, 1 => u > .62f, 2 => u > .90f, 3 => hit >= 0 && t - hit > .30f, _ => false }; if (picked) picture("cyclone" + (wall ? 4 + shot++ : shot++));
                    foreach (var h in Hero.Team) friend |= h.Swept || h.Tossed;
                    if (now && hit < 0)
                    {
                        hit = t; seen = InView(mid); foreach (var s in all) { float d = (s.last - mid).magnitude; s.met = d; if (s.caught && !s.who.Giant) { inner++; worst = Mathf.Max(worst, d - 1.2f); far_ = Mathf.Max(far_, s.from); foreach (var o in all) if (o != s && o.caught && !o.who.Giant) tight = Mathf.Min(tight, (o.last - s.last).magnitude); } s.inside = s.who && s.who.Alive && d < Wide - .05f; if (s.inside) area++; }
                    }
                    foreach (var s in all)
                    {
                        if (s.who && s.who.Swept) { if (s.who.Giant) giantTop = Mathf.Max(giantTop, s.who.Aloft); else top[s.who] = Mathf.Max(top.GetValueOrDefault(s.who), s.who.Aloft); }
                        if (!s.who || !s.who.Alive) continue; if (hit >= 0 && t - hit > .5f && !s.who.Dizzy) s.over = true; var at = Flat(s.who.transform.position); if ((u > .2f || now) && s.caught && !s.over) { jump = Mathf.Max(jump, (at - s.last).magnitude / Mathf.Max(1, dt * 60)); }
                        if (u is > .165f and < .3f && !s.caught && s.who.Swept) { s.caught = true; s.from = (s.last - begin).magnitude; if (s.from > Pull + .05f) wrong++; caught++; giant |= s.who.Giant; } if (u is > .18f and < .2f && (s.last - begin).magnitude < Pull - .2f && !s.who.Swept && who == "") { missing++; }
                        if (s.caught && !now) { free |= !s.who.Dizzy; acted |= s.who.Striking; } off |= Mathf.Abs(at.x) > Fighter.Edge + .01f || at.z > Fighter.Back + .01f || at.z < Fighter.Front_ - .01f; s.last = at;
                        if (hit >= 0 && s.inside && s.rest < 0 && !s.who.Tossed && t > hit) { s.rest = s.who.StunLeft; shortest = Mathf.Min(shortest, s.rest); longest = Mathf.Max(longest, s.rest); } if (hit >= 0 && s.caught && !s.inside && s.let < 0 && t - hit > .15f) s.let = s.who.StunLeft;
                        if (hit >= 0 && t - hit is > .1f and < .9f && s.who.Downed) s.fell = true; if (hit >= 0 && t - hit is > .6f and < .64f && s.inside && !s.who.Giant) { float off_ = (at - mid).magnitude; if (s.met < Core - .03f) deepest = Mathf.Max(deepest, off_); else if (s.met > Core + .03f) { bool rim = Mathf.Abs(at.x) > Fighter.Edge - .1f || at.z > Fighter.Back - .1f || at.z < Fighter.Front_ + .1f; lone = Mathf.Min(lone, off_ - s.met + (rim ? .6f : 0)); } free |= !s.who.Dizzy; foreach (var o in all) if (o != s && o.inside && o.who && o.who.Alive) near = Mathf.Min(near, Flat(o.who.transform.position - at).magnitude); }
                    }
                    if (hit >= 0 && t - hit < .6f && reach == 0) reach = caught;
                }
                Texts.Printed -= Word; Fighter.Landed -= Blow; if (hit < 0 || caught < 2) { why += hit < 0 ? " no slam;" : $" only {caught} caught;"; continue; } foreach (var s in all) if ((s.caught || s.inside) && true) { if (s.words != 1) twice++; most = Mathf.Max(most, s.words); least = Mathf.Min(least, s.words); } float let = -1; foreach (var s in all) if (s.let >= 0) let = Mathf.Max(let, s.let);
                string Areas_()
                {
                    int deep = 0, wide_ = 0, down = 0; float a = 0, b = 0; foreach (var s in all) { if (!s.inside || s.harm <= 0) continue; if (s.met < Core - .03f) { deep++; a = Mathf.Max(a, s.harm); } else if (s.met > Core + .03f) { wide_++; b = Mathf.Max(b, s.harm); } else continue; if (s.fell || s.who && s.who.Giant) down++; }
                    return $"{deep} in the inner area {a:0} damage, {wide_} in the outer one {b:0} {Say(deep == 0 || wide_ == 0 || a > b * 1.5f)}, on the floor {down} {Say(down == deep + wide_)}, 0.6 s later the inner ones lie at most {deepest:0.00} m from the middle {Say(deepest < Core + .1f)}, the outer ones were thrown at least {(lone > 8 ? 0 : lone):0.00} m farther out {Say(lone > .5f)}";
                }
                said = $"{caught} of {all.Count} caught{(giant ? " with a giant" : "")}, in reach but not caught {missing} {Say(missing == 0)}, stunned all the way {Say(!free)}, nobody strikes {Say(!acted)}, friends stay {Say(!friend)}; pulled up from at most {far_:0.00} m around her start {Say(far_ < Pull + .05f)}, from the landing {(mid - begin).magnitude:0.0} m away {wrong} {Say(wrong == 0)}; at the impact {inner} without giants, all in the inner area {Say(worst <= 0)}, {tight:0.00} m between them {Say(tight > .35f)}, at most {jump * 100:0} cm in 1/60 s {Say(jump < .20f)}, on the court {Say(!off)}; slam hits {Hero.Hit} {Say(Hero.Hit >= area)}, {Areas_()}, {near:0.00} m between them {Say(near > .4f)}, at rest stunned for {shortest:0.00} to {longest:0.00} s {Say(shortest > Full - .1f && longest < Full + .15f)}, words {least} to {most} each {Say(twice == 0)}, {seen * 100:0} % of the cyclone in the picture{(wall && other ? ", the leader 8 m away" : "")} {Say(seen > .8f)}{(let >= 0 ? $", let go: {let:0.00} s {Say(let < Short + .05f)}" : "")}";
            }
            log.WriteLine($"cyclone{(wall ? " at the edge of the court" : "")}: {said}{(said == "not judged" ? $" ({why})" : "")}"); for (int i = 0; i < 40; i++) yield return End;
            if (said != "not judged")
            {
                float low = 9, high = 0, up = 0; foreach (var h in top.Values) { low = Mathf.Min(low, h); high = Mathf.Max(high, h); } foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) up = Mathf.Max(up, x.Aloft);
                log.WriteLine($"cyclone, the lift: {low:0.00} to {high:0.00} m off the floor {Say(low > .7f && high < 1.65f && high - low > .15f)}{(giantTop > 0 ? $", a giant {giantTop:0.00} m {Say(giantTop < .6f)}" : "")}, everybody down again {up:0.00} {Say(up < Kicks)}");
            }
        }
        yield return Stopped(log);
        Hero.One = led; Texts.Words = words; Hero.Auto = auto; Hero.Plain = plain; Weather.Set(sky);
    }
}
