using System.Collections;
using UnityEngine;

/// <summary>What Lielle, the assassin, does besides the common rules (Teams/confirmed/lielle.md has the owner's words; Design/LIELLE.md says how they are built). Her skill: a dash that comes out behind the target, then one blow at the weak point. Her ultimate: she leaves her lock, stands behind the enemy with the smallest share of health and strikes once. Her passives: a hit on somebody with enough bleed uses the bleed up; an evade makes her faster; every second basic attack that lands adds a stack; misses of luck make her next critical hit stronger; an enemy brought down gives back time of her skill and a little health.
/// Until she has a body of her own she borrows the common one, so no blade is seen yet.</summary>
public partial class Hero
{
    public const float DodgePlus = .25f, FleetTime = 6, FleetHaste = 1.2f, FleetPace = 1.2f;          // chance to evade on top of the class; after an evade: seconds, times the attack speed, times the speed on foot
    public const int BleedEvery = 2, BleedHit = 1, BleedUses = 3;          // so many basic hits for that many stacks; from so many stacks on the next hit uses all of them up
    public const float EdgeOften = .10f, EdgeGain = .025f;          // the passive of the class: more critical chance; what every hit that is not critical adds to the critical damage until one is
    public const float PierceFar = 6, PierceSilence = SilenceLasts; public const int PierceBleed = 1, FallBleed = 1;          // the skill: metres to the target at most, seconds, stacks; stacks of the ultimate
    public const float PreyRest = 3, PreyMend = .10f;          // for every enemy she brings down, also by bleed: seconds less until her skill is ready, health back as a part of all
    const float PierceCoil = .12f, PierceSpeed = 16, PierceRound = .14f;          // seconds she crouches; metres a second of the way there; seconds of the way round to the back
    const float FallCoil = .22f;          // seconds she crouches before she is gone

    // Two blows for each attack, together as strong for each blow and each second as every class (Stats.MiddleBlow): the second one is the heavy one.
    static readonly Strike[] LielleBeats =
    {
        new() { basic = true, windup = .17f, hold = .06f, recover = .20f, damage = 10,    freeze = .09f, push = 2.6f, follow = 1.4f, far = 1.20f, flow = true },
        new() { basic = true, windup = .22f, hold = .14f, recover = .30f, damage = 12.8f, freeze = .16f, push = 4.2f, far = 1.20f, flow = true, heavy = true, mild = true, weight = 2 },
    };
    static readonly Strike[]
        Rapier1 = Blade("hit1", "hit2"),          // thrust, thrust
        Rapier2 = Blade("hit9", "hit2");          // slash, thrust
    static Strike[] Blade(string first, string second) { var a = LielleBeats[0]; var b = LielleBeats[1]; a.name = first; b.name = second; return new[] { a, b }; }
    static readonly Strike
        Stab = new() { name = "hit2", windup = .20f, hold = .18f, recover = .26f, damage = 50, freeze = .18f, push = 2.5f, heavy = true, mild = true, single = true, weight = 2, sure = true, silence = PierceSilence, bleed = PierceBleed },
        Execute = new() { name = "hit2", great = true, windup = .30f, hold = .24f, recover = .34f, damage = 150, freeze = .22f, push = 4, heavy = true, mild = true, single = true, weight = 3, bleed = FallBleed };

    bool Assassin => job == Job.Assassin;
    int thrusts; float edge, fleet; bool aimed;          // thrusts: basic hits that landed; edge: critical damage gathered; fleet: seconds she is still faster; aimed: her blow goes at a weak point
    float pierce = -1, pierceRun, pierceTurn, pierceFrom, pierceWide; Fighter pierced;          // pierce: seconds since the skill began, -1: no; Run: seconds of the way; From, Turn: the direction she comes from and how far round she goes, radians; Wide: metres away at the start

    /// <summary>On the way of her skill.</summary>
    public bool Piercing => pierce >= 0 && Alive; public bool Fleet => fleet > 0 && Alive; public float Edge_ => edge;
    /// <summary>For the checks: how often the skill, the ultimate and the passive that uses up bleed have come.</summary>
    public static int Pierces, Executes, Drinks;

    protected override float Gash => BleedHurts * Might;
    protected override int Cuts(Fighter foe, in Strike s) => Form == Form.Wolf ? s.basic ? TrailBleed : 0 : Assassin && s.basic && ++thrusts % BleedEvery == 0 ? BleedHit : 0;
    protected override Strike Whet(Strike s, Fighter at)
    {
        if (Class == Job.Ranger && Form != Form.Sister && s.damage > 0 && Flat(at.transform.position - transform.position).magnitude > AimFar) { if (s.force <= 0) s.force = s.damage / Normal; s.damage *= 1 + AimMore; }          // the passive of the ranger
        if (Icy) return Brittle(s, at); if (!Assassin || at.BleedStacks < BleedUses) return s; at.Drain(); Drinks++; if (s.force <= 0) s.force = s.damage / Normal;
        s.damage = Mathf.Max(s.damage, LielleBeats[1].damage * Kit.blow * Grown); s.sure = true; s.rend = BreakLasts; return s;          // the top of her attack: at least her strongest basic attack
    }
    protected override bool Due(Fighter at, in Strike s) => Assassin && at.BleedStacks >= BleedUses || base.Due(at, s);
    protected override void Lucked(bool critical) { if (Assassin || Form == Form.Wolf) edge = critical ? 0 : edge + EdgeGain; }

    // ---------------------------------------------------------------- the skill

    /// <summary>For the playground: the skill, at this one.</summary>
    public void AskPierce(Fighter foe) { if (Assassin && foe && foe.Alive && !Stunned) Pierce_(foe); }

    void Pierce_(Fighter foe)
    {
        Cancel(); Unrush(); Halt(); chain = Over; roll = 0; evade = ward = -1; Wait = Kit.rest; pierced = foe; pierce = 0; Safe = true; Pierces++;
        var off = Flat(transform.position - foe.transform.position); if (off.magnitude < .05f) off = -Aim * .05f; pierceWide = Mathf.Max(off.magnitude, Back_); pierceFrom = Mathf.Atan2(off.z, off.x); pierceRun = Mathf.Clamp(pierceWide / PierceSpeed, .10f, .40f);
        pierceTurn = Round(foe, off); Face(-off); current = null; Play("idle", .04f); Fx.Dust(transform.position, off.normalized * 1.8f, 8);
    }
    /// <summary>How far round the target her back place lies, radians. No room behind it: the nearest place beside its back.</summary>
    float Round(Fighter foe, Vector3 off)
    {
        for (int i = 0; i < 7; i++)
        {
            float turn = (i + 1) / 2 * (i % 2 == 0 ? 1 : -1) * 30; var back = Quaternion.AngleAxis(turn, Vector3.up) * -foe.Aim; if (!OnCourt(Flat(foe.transform.position) + back * Back_)) continue;
            return Mathf.DeltaAngle(Mathf.Atan2(off.z, off.x) * Mathf.Rad2Deg, Mathf.Atan2(back.z, back.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        }
        return 0;
    }

    /// <summary>One picture of the way. False: there is none.</summary>
    bool Pierces_(float dt)
    {
        if (pierce < 0) return false; if (Stunned) { pierce = -1; Safe = false; return false; } if (!pierced || !pierced.Alive) { Again(); if (pierce < 0) return false; }
        if (dt <= 0) return true; float was = pierce; pierce += dt; Safe = true; var mid = Flat(pierced.transform.position);
        if (was < PierceCoil) { Face(mid - Flat(transform.position)); if (pierce >= PierceCoil) { Sound.Play(Cue.LielleDash); Ghosts.Leave(this, 5, pierceWide, pierceRun + PierceRound); } Tick(Vector3.zero); return true; }
        float t = pierce - PierceCoil, there = Mathf.Clamp01(t / pierceRun), round = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(pierceRun * .7f, pierceRun + PierceRound, t)), a = pierceFrom + pierceTurn * round;
        var to = mid + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * Mathf.Lerp(pierceWide, Back_, there); to.x = Mathf.Clamp(to.x, -Edge + .1f, Edge - .1f); to.z = Mathf.Clamp(to.z, Front_ + .05f, Back - .05f); var go = Flat(to - transform.position) / dt;
        if (round < .5f) Head(go); else Face(mid - to); Play("run", .04f); Tick(go); if (t < pierceRun + PierceRound) return true;
        pierce = -1; Safe = false; aimed = true; Attack(Stab, pierced); return true;
    }
    /// <summary>One of her two great thrusts winds up. A dodge or a block of her own would break it off, and the skill would be spent for nothing.</summary>
    public bool Thrusting => Assassin && move != null && !landed && strike.single;
    const float Lunges = 6;          // metres a second
    /// <summary>While one of her two great thrusts winds up she stays at whoever it is meant for, so that nobody walks out of it by chance.</summary>
    void Lunge(float dt)
    {
        if (Thrusting && !strike.great && (!pierced || !pierced.Alive)) { Again(); if (pierce < 0) Cancel(); return; }
        if (!Thrusting || !target || !target.Alive) return; var to = Flat(target.transform.position - transform.position); float left = to.magnitude - Reach(strike) - .3f; if (to.magnitude > .2f) Face(to); if (left > 0) Drift(to.normalized * Mathf.Min(Lunges, left / Mathf.Max(dt, .001f)), dt);
    }
    /// <summary>Whoever her skill was meant for has fallen before it landed: it goes on to the next one in reach. Nobody there: it is ready again.</summary>
    void Again()
    {
        pierce = -1; Safe = aimed = false; Foe next = null; float least = PierceFar; foreach (var f in All) if (f is Foe { Alive: true, Safe: false } x) { float d = Flat(x.transform.position - transform.position).magnitude; if (d < least) { least = d; next = x; } }
        if (!next) { Wait = 0; return; } Pierce_(next); Pierces--;
    }
    Pose PiercePose { get { if (Fences) return Darts(pierce / PierceCoil, (pierce - PierceCoil) / .06f); var p = pierce < PierceCoil ? Pose.Mix(Posed, Coil_, Mathf.SmoothStep(0, 1, pierce / PierceCoil)) : Pose.Mix(Coil_, Running, Mathf.SmoothStep(0, 1, (pierce - PierceCoil) / .06f)); return Right ? p : p.Flipped(); } }

    // ---------------------------------------------------------------- the ultimate

    /// <summary>The enemy with the smallest share of health; of nearly equal ones whoever fights from afar, then the nearest.</summary>
    Ranked Frailest()
    {
        Ranked best = null; float least = 0;
        foreach (var f in All) if (f is Foe { Alive: true } r && !r.Safe && Mathf.Abs(r.transform.position.x) <= Edge) { float v = r.Health / r.maxHealth - (r.Far ? .02f : 0) + .001f * Flat(r.transform.position - transform.position).magnitude; if (!best || v < least) { best = r; least = v; } }
        return best;
    }

    IEnumerator Executes_()
    {
        Stand(FallCoil); DelugeDraw.Gather(transform.position); for (float t = 0; t < FallCoil && Alive; t += Time.deltaTime) yield return null;
        for (bool first = true; ; first = false)          // whoever she stands behind may fall to somebody else before she strikes: then she goes to the next one
        {
            var foe = !Alive ? null : Prize ? Prize : told && Foe.Crusher ? Foe.Crusher : Frailest(); if (!foe) { if (Alive && casting) Power = 1; casting = false; yield break; }          // nobody left: the mana comes back
            if (first) Executes++; var off = Flat(transform.position - foe.transform.position); if (off.magnitude < .05f) off = -Aim; float a = Mathf.Atan2(off.z, off.x) + Round(foe, off); var at = Flat(foe.transform.position) + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * Back_;
            Fx.Shade(this, Tone, .22f, .30f, true, .55f, .4f, 0, .05f); Fx.Dust(transform.position, Vector3.zero, 8); Breakaway(); Place_(at + Vector3.up * .02f); chosen = foe; look_ = 1; locked = false; Face(foe.transform.position - at); Fx.Dust(at, Vector3.zero, 6);
            var s = Execute; s.sure = foe.Far; aimed = foe.Far; Attack(s, foe);
            var spot = foe.transform.position; var way = spot - at; int snare = DelugeDraw.Snare(spot, way); bool splashed = false;          // looks only: rings shut behind the target, the splash at the blow
            while (Alive && casting && move != null && (landed || foe.Alive)) { if (foe) spot = foe.transform.position; if (!landed) DelugeDraw.Hold(snare, spot); else if (!splashed) { splashed = true; DelugeDraw.Burst(spot, way); } yield return null; }
            if (landed && move != null && !splashed) DelugeDraw.Burst(spot, way);
            if (!Alive || !casting || move == null || landed) break; Cancel();
        }
        casting = false;
    }
}
