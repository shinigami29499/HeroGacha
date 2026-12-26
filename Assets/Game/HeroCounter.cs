using UnityEngine;

/// <summary>What the warrior does out of her defence. Her passive lets her evade or block by chance. Every block, that one as well as the one of the Fire Dome, is answered with a punch that sends a crescent of fire over everybody in front of her; an evade with one blow at the weak point.</summary>
public partial class Hero
{
    public const int BurnStep = 5, HitBurn = 1, BurnEvery = 2, FistBurn = 1, PointBurn = 2, SlamLevel = 1, BallStacks = 2, RainStacks = 3;          // stacks that make a level; stacks of a usual hit, and every so many hits; of the counter punch; of the blow at the weak point; levels of Dragon Flame; stacks of the mage's fireball and of a ball of her rain
    public const float BurnLasts = 6;                 // seconds a burn lasts without anything new
    const float BlockChance = .15f, FistWide = 3, FistHalf = 55, FistRest = .62f;          // chance to block; the punch: metres, half of its opening angle in degrees, seconds from one to the next at least
    const float Seen_ = 4.5f, Braced = .15f;          // out of the dome she strikes as long as somebody is so near; seconds the guard is seen before she strikes back

    // Two quick blows: the wide punch, thrown from where she stands, and the straight at the weak point.
    static readonly Strike Punch = new() { name = "hit2", windup = .26f, hold = .12f, recover = .22f, freeze = .05f, heavy = true, stay = true, weight = 1, art = Art.Fist };
    static readonly Strike Crescent = new() { name = "giant fist", damage = 10, freeze = .08f, push = 5, heavy = true, weight = 1, burn = FistBurn };
    static readonly Strike Point = new() { name = "hit1", windup = .20f, hold = .16f, recover = .24f, damage = 18, freeze = .16f, push = 3, weight = 2, burn = PointBurn, single = true };

    float ward = -1, rest; int hits;          // ward: seconds since she blocked by chance, -1: no; rest: seconds until the next punch; hits: usual hits that landed
    /// <summary>For the checks: she holds her arms up after a block by chance.</summary>
    public bool Warding => ward >= 0; public static int Wards, Points;
    protected override Pose Shelter => Guarding ? Poses.Dome : base.Shelter;
    public override float Flame => Kit.flame * Might;

    /// <summary>A blow is stopped with the arms, without a dome.</summary>
    void Brace(Fighter by, Vector3 point)
    {
        Recover(); chain = 0; roll = 0; evade = -1; ward = 0; Safe = true; Face(by.transform.position - transform.position); var away = -Aim; current = null; Play("block", .03f, Mathf.Max(.0001f, set.Find("block") is { } m ? m.impact - .05f : 0));
        Shove(away * 2, .05f); Fx.Block(point, away, false, this); Fx.Dust(transform.position, away, 4); Shake(.1f); prey = by; open = 1.4f; Blocks++; Wards++; Texts.Say(this, Texts.Block, Texts.Event);
    }
    /// <summary>For the checks: she blocks a blow of this one by chance; she raises the dome against it.</summary>
    public void Fend(Fighter by) => Brace(by, Drawn + Vector3.up * .8f); public void Rear(Fighter by) => Raise(by);
    /// <summary>One picture of the guard. False: it is over.</summary>
    bool Braces(float dt)
    {
        if (ward < 0) return false; if (Stunned) { ward = -1; return false; } ward += dt; Safe = true; Tick(Vector3.zero); if (ward < Braced) return true;
        ward = -1; Safe = false; if (CanCounter) Answer(); else Play("idle", .1f); return true;
    }

    /// <summary>In the dome she stands fast but does not stand still: she strikes out of it at whoever is near, first at the one she has blocked.</summary>
    bool Lashes()
    {
        if (job != Job.Warrior || move != null || rest > 0 || guard < Braced) return false; if (!(prey && prey.Alive && Flat(prey.transform.position - transform.position).magnitude < FistWide - .5f)) prey = Nearest(Seen_); if (!prey) return false; Answer(); return true;
    }

    /// <summary>Strikes back: after a block the wide punch, after an evade the blow at the weak point, if the attacker is within reach. The other classes have their giant fist.</summary>
    void Answer(bool weak = false)
    {
        if (weak && job == Job.Warrior && Flat(prey.transform.position - transform.position).magnitude > 2.4f) { open = 0; return; }
        open = 0; if (job != Job.Warrior) guard = -1; chain = 0; roll = 0; answering = true; Counters++; Texts.Say(this, Texts.Counter, Texts.Event);
        if (job != Job.Warrior) { Attack(FistBlow, prey); return; } if (!weak) { rest = FistRest; Attack(Punch, prey); Ahead(FistWide, FistHalf); return; }
        var s = Point; s.force = s.damage * Might / Normal; s.damage *= Kit.times; s.critical = true; Points++; Attack(s, prey);          // no harder a push than a usual blow of this strength
    }

    /// <summary>The punch lands: everybody in the crescent is hit once.</summary>
    void Blast()
    {
        var from = Flat(transform.position); var dir = Aim; Fires++; Fx.Fan(from + Shift, dir, FistWide, FistHalf, .22f); Shake(.22f);
        for (int i = All.Count - 1; i >= 0; i--)
        {
            if (i >= All.Count || All[i] is not Foe { Alive: true } f) continue; var d = Flat(f.transform.position - from); if (d.magnitude > FistWide || d.magnitude > .3f && Vector3.Angle(dir, d) > FistHalf) continue;
            var s = Strong(Crescent); s.mild = f != prey; f.Hurt(this, s, f.Drawn + Vector3.up * .8f);
        }
    }

    protected override void Pinned(Fighter foe, Vector3 point) => Fx.Weak(foe, point, Aim);          // its mark sits on the sign of the blow, so it comes after it
    protected override int Sparks(Fighter foe, in Strike s, Vector3 point)
    {
        return job == Job.Warrior && s.basic && ++hits % BurnEvery == 0 ? HitBurn : 0;
    }
}
