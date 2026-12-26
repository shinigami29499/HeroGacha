using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch): counts for every kind of blow how many landed and how many signs were made for them, over the whole run, and shows some of them one by one with pictures hit0 to hit5.</summary>
public static class HitCheck
{
    class Kind { public int landed, shown; public float far, wide, life; }
    static readonly SortedDictionary<string, Kind> kinds = new();
    static int waiting, strange; static Hits.Mark newest; static Fighter newestBy, newestWho;
    static readonly HumanBodyBones[] Bones = { HumanBodyBones.Hips, HumanBodyBones.Chest, HumanBodyBones.Head, HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg, HumanBodyBones.LeftUpperArm, HumanBodyBones.RightUpperArm };

    public static void Begin() { kinds.Clear(); waiting = strange = 0; Hits.Gone = 0; Fighter.Landed = Landed; Hits.Made = Made; }

    static string Name(Fighter by, Fighter who, in Fighter.Strike s)
    {
        if (s.kind is Texts.Kind.Burn or Texts.Kind.Poison) return "burn or poison, the last of it"; if (by == who) return "lightning on a hero"; if (by is Foe { Giant: true }) return "enemy, giant"; string side = by is Hero ? "hero" : "enemy";
        string name = s.name switch { null or "" => by is Hero h ? "shot of " + h.job : "star", "dragon" => "slam", "giant fist" => s.mild ? "giant fist, bystander" : "giant fist, main one", "star sent back" => "star sent back", "hit5" => "chain, last blow", "hit7" when s.weight > 0 => "flying knee", _ => by is Ranked { ByHand: true } ? "weak blow by hand" : "chain, " + s.name };
        return side + ", " + name;
    }
    static Kind Of(Fighter by, Fighter who, in Fighter.Strike s) { string name = Name(by, who, s); if (!kinds.TryGetValue(name, out var k)) kinds[name] = k = new Kind(); return k; }

    static void Landed(Fighter who, Fighter by, Fighter.Strike s) { Of(by, who, s).landed++; if (s.critical) { if (!kinds.TryGetValue("(of all: critical)", out var c)) kinds["(of all: critical)"] = c = new Kind(); c.landed++; } waiting++; }
    static void Made(Fighter who, Fighter by, Fighter.Strike s, Hits.Mark m)
    {
        newest = m; newestBy = by; newestWho = who; if (waiting == 0) { strange++; return; } waiting = 0;
        var k = Of(by, who, s); k.shown++; if (s.critical && kinds.TryGetValue("(of all: critical)", out var c)) { c.shown++; c.wide = Mathf.Max(c.wide, m.wide); c.life = Mathf.Max(c.life, m.life); c.far = Mathf.Max(c.far, Far(who, m.at)); }
        k.wide = Mathf.Max(k.wide, m.wide); k.life = Mathf.Max(k.life, m.life); k.far = Mathf.Max(k.far, Far(who, m.at));
    }
    /// <summary>Metres from the nearest part of the body.</summary>
    static float Far(Fighter who, Vector3 at) { var body = who.GetComponent<Animator>(); float far = 99; foreach (var b in Bones) { var t = body.GetBoneTransform(b); if (t) far = Mathf.Min(far, (t.position - at).magnitude); } return far; }
    static string Say(bool ok) => ok ? "ok" : "WRONG";

    /// <summary>The counts of everything since Begin.</summary>
    public static void Tell(StringWriter log)
    {
        int landed = 0, shown = 0; foreach (var (name, k) in kinds)
        {
            if (name[0] != '(') { landed += k.landed; shown += k.shown; }
            log.WriteLine($"hits, {name}: landed {k.landed}, shown {k.shown} {Say(k.landed == k.shown)}, up to {k.wide:0.00} m wide for {k.life:0.00} s, at most {k.far:0.00} m from the body {Say(k.far < .55f)}");
        }
        log.WriteLine($"hits in all: landed {landed}, shown {shown} {Say(landed == shown && landed > 0)}, gave way early {Hits.Gone}, signs without a blow {strange} {Say(strange == 0)}"); Fighter.Landed = null; Hits.Made = null;
    }

    /// <summary>Six kinds one by one, each with a picture and the change of brightness, then far too many at once. About 15 s.</summary>
    public static IEnumerator Run(StringWriter log, string folder, Func<Texture2D, float> mean, Func<int> draws, Func<Fighter, bool> seen)
    {
        bool plain = Hero.Plain, auto = Hero.Auto; int sky = Weather.Kind; Hero.Plain = true; Hero.Auto = false; Weather.Set(0); var end = new WaitForEndOfFrame(); var photo = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        float last = -1, worst = 0; string worstAt = "-", part = ""; int before = draws(), most = 0, shots = 0; log.WriteLine($"hits: drawing {(Hitmarks.Ready ? "ok" : "WRONG, Hit.shader is missing")}");
        IEnumerator Step(string picture = null) { yield return null; most = Mathf.Max(most, draws()); yield return end; float now = mean(photo); if (last > 0 && Mathf.Abs(now / last - 1) > worst) { worst = Mathf.Abs(now / last - 1); worstAt = part; } last = now; if (picture != null) { shots++; File.WriteAllBytes($"{folder}/{picture}.png", photo.EncodeToPNG()); } }
        string[] names = { "usual blow", "last of the chain", "critical", "giant fist", "enemy's blow", "stopped blow" };
        for (int kind = 0; kind < names.Length; kind++)
        {
            string said = "WRONG, not shown"; bool tried = false; part = names[kind];
            for (int n = 0; n < 5 && said[0] == 'W'; n++)
            {
                Hero hero = null; Foe foe = null;
                for (int i = 0; i < 400 && (!hero || !foe); i++)
                {
                    hero = null; foe = null; foreach (var h in Hero.Team) if (h.Alive && h.job == Job.Warrior && !h.Safe && !h.Casting && !h.Guarding && !h.Stunned && !h.Carried && seen(h)) hero = h;
                    foreach (var f in Fighter.All) if (f is Foe { Alive: true, Safe: false, Giant: false, Carried: false } x && x.Health > 45 && seen(x)) foe = x; if (!hero || !foe) yield return Step();
                }
                if (!hero || !foe) break; tried = true; newest = null; Hits.Mark sign = null; var at = foe.transform.position; float side = at.x > Fighter.Edge - 2 ? 1 : at.x < 2 - Fighter.Edge ? -1 : hero.transform.position.x > at.x ? 1 : -1; hero.Put(at + new Vector3(side * .95f, 0, 0));
                bool Mine() => newest != null && newest.on && newestBy == hero && (kind == 0 || newest.size >= Hits.Size.Strong);
                if (kind is 0 or 1 or 3) { hero.Show(kind == 0 ? 0 : kind == 1 ? 4 : 6); for (int i = 0; i < 110 && sign == null && hero.Alive; i++) { yield return Step(); if (Mine()) sign = newest; } }
                else if (kind == 2) { foe.Take(hero, new Fighter.Strike { damage = 12, push = 2, freeze = .1f, critical = true }, at + Vector3.up * .8f); sign = newest; }
                else if (kind == 4) { hero.Take(foe, new Fighter.Strike { damage = 4, push = 2, freeze = .08f }, hero.transform.position + Vector3.up * .8f); sign = newest; }
                else { Fx.Block(foe.Middle + new Vector3(side * .3f, 0, 0), new Vector3(-side, 0, 0), false); foreach (var m in Hits.All) if (m.on && m.size == Hits.Size.Block && m.age == 0) sign = m; }
                if (sign == null) continue; float own = sign.own; string look = $"{sign.size}, {sign.look}, {sign.wide * 200:0} cm across, {sign.life:0.00} s"; bool right = sign.look == (kind >= 4 ? Hits.Look.Cold : Hits.Look.Fire);
                while (sign.on && sign.own == own && sign.age < sign.life * .22f) yield return Step(); bool there = sign.on && sign.own == own; yield return Step("hit" + kind); said = $"{look} {Say(there && right)}"; for (int i = 0; i < 30; i++) yield return Step();
            }
            log.WriteLine($"hits, {names[kind]}: {(tried ? said : "not tried, nobody was free for it")}");
        }
        log.WriteLine($"hits: greatest change of brightness between two pictures {worst * 100:0.0} % ({worstAt}) {Say(worst <= .08f)}, pictures {shots} of 6 {Say(shots == 6)}, draws {before} before, at most {most}");
        // Far too many at once: the great one must stay, the small ones give way.
        Fighter a = null, b = null; foreach (var f in Fighter.All) if (f.Alive) { if (f is Hero) a = f; else b = f; }
        if (a && b)
        {
            int gone = Hits.Gone, odd = strange; Hits.Land(b, a, new Fighter.Strike { weight = 3 }, Fighter.Impact.Heavy, b.Middle, Vector3.right, Color.red); var great = newest; float mark = great.own; for (int i = 0; i < 80; i++) Hits.Land(b, a, default, Fighter.Impact.Flinch, b.Middle, Vector3.right, Color.red);
            log.WriteLine($"hits, 81 in one picture: {Hits.Live} live {Say(Hits.Live == Hits.Most)}, {Hits.Gone - gone} gave way, the great one stays {Say(great.on && great.own == mark)}"); Hits.Clear(); Hits.Gone = gone; strange = odd; yield return Step();
        }
        UnityEngine.Object.Destroy(photo); Hero.Plain = plain; Hero.Auto = auto; Weather.Set(sky);
    }
}
