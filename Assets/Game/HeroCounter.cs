using UnityEngine;

/// <summary>What the warrior does out of her defence. Her passive lets her evade or block by chance. A block by chance is answered with a punch that sends a crescent of fire over everybody in front of her; an evade with one blow at the weak point. Her Fire Dome is a barrier with a strength of its own: whatever it catches is taken from that. When its time is over she answers all of it with one punch, the harder the more of the strength was used up. When it breaks, fire bursts out of it over everybody around her instead. What the dome stops is its own affair and never calls the passive counter; that one rests a second after a block and a second after an evade, each for itself. The rest begins when the counter reaches somebody, who is hit, evades or blocks it; one that strikes at nobody costs no rest.</summary>
public partial class Hero
{
    public const int BurnStep = 5, HitBurn = 1, BurnEvery = 2, FistBurn = 1, PointBurn = 2, SlamLevel = 1, BallStacks = 2, RainStacks = 3;          // stacks that make a level; stacks of a usual hit, and every so many hits; of the counter punch; of the blow at the weak point; levels of Dragon Flame; stacks of the mage's fireball and of a ball of her rain
    public const float BurnLasts = 6;                 // seconds a burn lasts without anything new
    public const float BlockChance = .15f, FistWide = 3, FistHalf = 55, CounterRest = 1, DomeStrength = 36, DomeLeast = 8, DomeMost = 40, DomeBlast = 30, DomeBlastWide = Fx.BlastWide;          // chance to block; the punch: metres, half of its opening angle in degrees; seconds until a block, or an evade, is answered again; then the barrier of her dome: damage it catches before it breaks, damage of the punch at its end if nothing was caught and if nearly all of it was used up; damage of the blast when it breaks, and how far it reaches in metres
    public const float PointFar = 2.4f;          // metres: an attacker who is farther away after an evade gets no counter
    public const int DomeBurn = 2;          // stacks of burn of the blast
    const float Braced = .15f;          // seconds the guard is seen before she strikes back

    // Two quick blows: the wide punch, thrown from where she stands, and the straight at the weak point.
    static readonly Strike Punch = new() { name = "hit2", windup = .26f, hold = .12f, recover = .22f, freeze = .05f, heavy = true, stay = true, weight = 1, art = Art.Fist };
    static readonly Strike Crescent = new() { name = "giant fist", damage = 10, freeze = .08f, push = 5, heavy = true, weight = 1, burn = FistBurn };
    static readonly Strike Fiery = new() { name = "dome blast", damage = DomeBlast, freeze = .08f, push = 4, heavy = true, mild = true, weight = 1, burn = DomeBurn };          // heavy: no raised arms stop it; mild: it throws nobody
    static readonly Strike Point = new() { name = "hit1", windup = .20f, hold = .16f, recover = .24f, damage = 18, freeze = .16f, push = 3, weight = 2, burn = PointBurn, single = true };

    float ward = -1; bool due; int hits;          // ward: seconds since she blocked by chance, -1: no; due: the dome has fallen, its punch or its blast comes in the next picture; hits: usual hits that landed
    /// <summary>For the checks: she holds her arms up after a block by chance.</summary>
    public bool Warding => ward >= 0; public static int Wards, Points;
    /// <summary>The barrier of the warrior's dome: the strength that is left, and the strength at the start (0: this one's dome has none, it only lasts its time). Both keep their last value after the dome.</summary>
    public float Barrier { get; private set; }
    public float BarrierFull { get; private set; }
    /// <summary>0..1: how much of the strength is used up. The punch at the end grows with it.</summary>
    public float BarrierSpent => BarrierFull > 0 ? 1 - Barrier / BarrierFull : 0;
    /// <summary>Time.time at which the barrier broke the last time; -9: never.</summary>
    public float BarrierBroke { get; private set; } = -9;
    /// <summary>Seconds until a block, or an evade, is answered with a counter again.</summary>
    public float BlockRest => Mathf.Max(0, blockAt + CounterRest - Time.time); public float EvadeRest => Mathf.Max(0, evadeAt + CounterRest - Time.time); float blockAt = -9, evadeAt = -9;
    /// <summary>For the checks: how often this one has struck back.</summary>
    public int Answers { get; private set; }
    /// <summary>A warrior's dome has ended, and her punch comes, or the blast if it broke: who, the part of the strength used up, whether it broke.</summary>
    public static event System.Action<Hero, float, bool> DomeEnded;

    /// <summary>The dome stops something: what it would have taken from her health is taken from the barrier. The blow that breaks it is swallowed whole.</summary>
    public void Absorb(float damage)
    {
        if (!Guarding || BarrierFull <= 0) return; Barrier = Mathf.Max(0, Barrier - damage * Soak); if (Barrier > 0) return; BarrierBroke = Time.time; Falls();
    }
    /// <summary>The dome of the warrior is over. Her punch, or the blast, comes with her next picture; until then nothing may hit her either.</summary>
    void Falls() { guard = -1; if (job != Job.Warrior) return; due = Safe = true; DomeEnded?.Invoke(this, BarrierSpent, Barrier <= 0); }

    protected override Pose Shelter => Guarding ? Poses.Dome : base.Shelter;
    public override float Flame => Kit.flame * Might;

    /// <summary>A blow is stopped with the arms, without a dome.</summary>
    void Brace(Fighter by, Vector3 point)
    {
        Recover(); chain = 0; roll = 0; evade = -1; ward = 0; Safe = true; Face(by.transform.position - transform.position); var away = -Aim; current = null; Play("block", .03f, Mathf.Max(.0001f, set.Find("block") is { } m ? m.impact - .05f : 0));
        Shove(away * 2, .05f); Fx.Block(point, away, false, this); Fx.Dust(transform.position, away, 4); Shake(.1f); prey = by; open = 1.4f; Blocks++; Wards++; Texts.Say(this, Texts.Block, Texts.Event);
    }
    /// <summary>For the checks: she blocks a blow of this one by chance; she raises the dome against it.</summary>
    public void Fend(Fighter by, bool rested = true) { if (rested) blockAt = -9; Brace(by, Drawn + Vector3.up * .8f); } public void Rear(Fighter by) => Raise(by);
    /// <summary>One picture of the guard. False: it is over.</summary>
    bool Braces(float dt)
    {
        if (ward < 0) return false; if (Stunned) { ward = -1; return false; } ward += dt; Safe = true; Tick(Vector3.zero); if (ward < Braced) return true;
        ward = -1; Safe = false; if (CanCounter && Passive(blockAt)) Answer(rest: 1); else Play("idle", .1f); return true;
    }

    /// <summary>May the warrior's passive counter come? The others have no rest.</summary>
    bool Passive(float last) { if (job != Job.Warrior || Time.time - last >= CounterRest) return true; open = 0; return false; }
    protected override void Reached(int rest) { if (rest == 1) blockAt = Time.time; else evadeAt = Time.time; }

    /// <summary>The time of the dome is over: the one answer to all that it has caught, at whoever is near, first at the one she blocked last. None if she is stunned or nobody is left to fight.</summary>
    bool Repays()
    {
        if (!due) return false; due = false; if (Barrier <= 0) { Bursts(); return false; } if (Stunned || casting || Foe.Left == 0) return false;
        if (!(prey && prey.Alive && Flat(prey.transform.position - transform.position).magnitude < FistWide - .5f)) prey = Nearest(99); if (!prey) return false; float used = BarrierSpent; Answer(); repay = Mathf.Lerp(DomeLeast, DomeMost, used); Safe = true; return true;
    }
    /// <summary>The dome is broken: fire runs out over every enemy around her.</summary>
    void Bursts()
    {
        var from = Flat(transform.position); Fires++; Shake(.3f);
        for (int i = All.Count - 1; i >= 0; i--) if (i < All.Count && All[i] is Foe { Alive: true } f && Flat(f.transform.position - from).magnitude <= DomeBlastWide) f.Hurt(this, Strong(Fiery), f.Drawn + Vector3.up * .6f);
    }
    float repay; int punchRest;          // damage of the punch that is on its way; 0: the usual one. punchRest: see Strike.rest

    /// <summary>Strikes back: after a block the wide punch, after an evade the blow at the weak point, if the attacker is within reach. The other classes have their giant fist.</summary>
    void Answer(int rest = 0, bool weak = false)
    {
        if (weak && job == Job.Warrior && Flat(prey.transform.position - transform.position).magnitude > PointFar) { open = 0; return; }
        open = 0; if (job != Job.Warrior) guard = -1; chain = 0; roll = 0; answering = true; Counters++; Answers++; Texts.Say(this, Texts.Counter, Texts.Event);
        if (job != Job.Warrior) { Attack(FistBlow, prey); return; } if (!weak) { repay = 0; punchRest = rest; Attack(Punch, prey); Ahead(FistWide, FistHalf); return; }
        var s = Point; s.force = s.damage * Might / Normal; s.damage *= Kit.times; s.critical = true; s.rest = rest; Points++; Attack(s, prey);          // no harder a push than a usual blow of this strength
    }

    /// <summary>The punch lands: everybody in the crescent is hit once.</summary>
    void Blast()
    {
        var from = Flat(transform.position); var dir = Aim; Fires++; Fx.Fan(from + Shift, dir, FistWide, FistHalf, .22f, repay > 0 ? BarrierSpent : 0); Shake(.22f);
        for (int i = All.Count - 1; i >= 0; i--)
        {
            if (i >= All.Count || All[i] is not Foe { Alive: true } f) continue; var d = Flat(f.transform.position - from); if (d.magnitude > FistWide || d.magnitude > .3f && Vector3.Angle(dir, d) > FistHalf) continue;
            var s = Crescent; s.rest = punchRest; if (repay > 0) s.damage = repay; s = Strong(s); s.mild = f != prey; f.Hurt(this, s, f.Drawn + Vector3.up * .8f);
        }
    }

    protected override void Pinned(Fighter foe, Vector3 point) => Fx.Weak(foe, point, Aim);          // its mark sits on the sign of the blow, so it comes after it
    protected override int Sparks(Fighter foe, in Strike s, Vector3 point)
    {
        return job == Job.Warrior && s.basic && ++hits % BurnEvery == 0 ? HitBurn : 0;
    }
}
