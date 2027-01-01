using UnityEngine;

/// <summary>What the warrior does out of her defence. Her class and her passive let her evade or block by chance (other classes may block by their class alone, and only block). A block of hers by chance is answered with a punch that sends a crescent of fire over everybody in front of her; an evade with one blow at the weak point. Her Fire Dome is a barrier with a strength of its own: whatever it catches is taken from that. When its time is over it only closes and she fights on (owner, 27 December 2026). When it breaks, fire bursts out of it over everybody around her. What the dome stops is its own affair and never calls the passive counter; that one rests a second after a block and a second after an evade, each for itself. The rest begins when the counter reaches somebody, who is hit, evades or blocks it; one that strikes at nobody costs no rest.</summary>
public partial class Hero
{
    public const int BurnStep = 5, HitBurn = 1, BurnEvery = 2, FistBurn = 1, PointBurn = 2, SlamLevel = 1;          // stacks that make a level; stacks of a usual hit, and every so many hits; of the counter punch; of the blow at the weak point; levels of Dragon Flame; stacks of the mage's fireball and of a ball of her rain
    public const float StacksLast = 6, BurnLasts = 8;                 // seconds the stacks wait for the next one; seconds one level burns, whatever comes after it: 8 give the damage of the old 6 that every hit started again (rounds of the simulator)
    public const float FistWide = 2.35f, FistHalf = 55, CounterRest = 1, DomeStrength = 36, DomeBlast = 30, DomeBlastWide = Fx.BlastWide;          // the punch: metres, half of its opening angle in degrees; seconds until a block, or an evade, is answered again; then the barrier of her dome: damage it catches before it breaks; damage of the blast when it breaks, and how far it reaches in metres
    public const float PointFar = 2.4f;          // metres: an attacker who is farther away after an evade gets no counter
    public const int DomeBurn = 2;          // stacks of burn of the blast
    const float Braced = .15f;          // seconds the guard is seen before she strikes back

    // Two quick blows: the wide punch, thrown from where she stands, and the straight at the weak point.
    static readonly Strike Punch = new() { name = "hit2", pose = "coverfist", windup = .26f, hold = .12f, recover = .22f, freeze = .05f, heavy = true, stay = true, weight = 1, art = Art.Fist };
    static readonly Strike Crescent = new() { name = "giant fist", damage = 10, freeze = .08f, push = 5, heavy = true, weight = 1, burn = FistBurn };
    static readonly Strike Fiery = new() { name = "dome blast", damage = DomeBlast, freeze = .08f, push = 4, heavy = true, mild = true, weight = 1, burn = DomeBurn };          // heavy: no raised arms stop it; mild: it throws nobody
    static readonly Strike Point = new() { name = "hit1", pose = "evadeblow", windup = .20f, hold = .16f, recover = .24f, damage = 18, freeze = .16f, push = 3, weight = 2, burn = PointBurn, single = true };

    float ward = -1; bool due; int hits;          // ward: seconds since she blocked by chance, -1: no; due: the dome is broken, its blast comes in the next picture; hits: usual hits that landed
    /// <summary>For the checks: she holds her arms up after a block by chance.</summary>
    public bool Warding => ward >= 0; public static int Wards;
    /// <summary>The barrier of the warrior's dome: the strength that is left, and the strength at the start (0: this one's dome has none, it only lasts its time). Both keep their last value after the dome.</summary>
    public float Barrier { get; private set; }
    public float BarrierFull { get; private set; }
    /// <summary>0..1: how much of the strength is used up.</summary>
    public float BarrierSpent => BarrierFull > 0 ? 1 - Barrier / BarrierFull : 0;
    /// <summary>Time.time at which the barrier broke the last time; -9: never.</summary>
    public float BarrierBroke { get; private set; } = -9;
    /// <summary>Seconds until a block, or an evade, is answered with a counter again.</summary>
    public float BlockRest => Mathf.Max(0, blockAt + CounterRest - Time.time); public float EvadeRest => Mathf.Max(0, evadeAt + CounterRest - Time.time); float blockAt = -9, evadeAt = -9;
    /// <summary>For the checks: how often this one has struck back.</summary>
    public int Answers { get; private set; }
    /// <summary>A warrior's dome has ended, and the blast comes if it broke: who, the part of the strength used up, whether it broke.</summary>
    public static event System.Action<Hero, float, bool> DomeEnded;

    /// <summary>The dome stops something: what it would have taken from her health is taken from the barrier. The blow that breaks it is swallowed whole.</summary>
    public void Absorb(float damage)
    {
        if (!Guarding || BarrierFull <= 0) return; Barrier = Mathf.Max(0, Barrier - damage * Open); if (Barrier > 0) { Sound.Play(Cue.DomeHit); return; } BarrierBroke = Time.time; Falls();
    }
    /// <summary>The dome is over. If its time ran out, that is all. If it broke, the blast comes with her next picture; until then nothing may hit her.</summary>
    void Falls() { guard = -1; if (job != Job.Warrior) return; bool broke = Barrier <= 0; if (broke) due = Safe = true; DomeEnded?.Invoke(this, BarrierSpent, broke); }

    /// <summary>Under her dome Lin goes down from standing into a crouch block and holds it, breathing slowly (owner, 28 December 2026). The others stand in the common pose.</summary>
    protected override Pose Shelter => Armed ? Guards_ : Hews && !Guarding ? IsveigMoves.Shields : Slices && !Guarding ? AmaranteMoves.Parries.At(Right) : Conjures && !Guarding ? NashiraMoves.Wards : !Guarding ? job == Job.Warrior ? Arms : base.Shelter : job != Job.Warrior ? Poses.Dome : Pose.Mix(Poses.DomeCrouch, Poses.DomeBreath, .5f - .5f * Mathf.Cos(guard * 2.6f));
    protected override float ShelterSpeed => job != Job.Warrior ? base.ShelterSpeed : Guarding ? 12 : ward >= 0 ? Snaps : base.ShelterSpeed;
    // Her block by chance, seconds: the arms are up; the blow jolts her until here. The counter comes at Braced, as before.
    const float Up_ = .05f, Snaps = 60; bool sparks;
    // No counter follows: the arms stay up for a moment longer, seconds; a look only, she may already act.
    const float Lowers = .18f; float dropped = -9; bool beneath;          // beneath: the blow comes low
    Pose Arms => ward >= Up_ && ward < Up_ + .07f ? beneath ? Poses.RaisedLowJolt : Poses.RaisedJolt : beneath ? Poses.RaisedLow : Poses.Raised;
    protected override Pose Still => job == Job.Warrior && Time.time - dropped < Lowers ? Arms : Fences && casting && move == null ? LielleMoves.Salute.At(Right) : Armed ? Signs_ : null;
    /// <summary>Where her forearms are.</summary>
    Vector3 Forearms { get { var a = GetComponent<Animator>(); Vector3 At(HumanBodyBones b) => a.GetBoneTransform(b).position; return (At(HumanBodyBones.LeftLowerArm) + At(HumanBodyBones.LeftHand) + At(HumanBodyBones.RightLowerArm) + At(HumanBodyBones.RightHand)) / 4; } }
    public override float Flame => Kit.flame * Might;

    /// <summary>A blow is stopped with the arms, without a dome.</summary>
    void Brace(Fighter by, Vector3 point, bool shot = false, bool low = false)
    {
        Recover(); chain = 0; roll = 0; evade = -1; ward = 0; if (Class == Job.Knight && !Knighted) Grant(Source.SteadyShield, this, Trait.Defense, SteadyStacks, SteadyTime); beneath = low; dropped = -9; Safe = true; Face(by.transform.position - transform.position); var away = -Aim; current = null; Play("block", .03f, Mathf.Max(.0001f, set.Find("block") is { } m ? m.impact - .05f : 0));
        Sound.Play(Cue.Block); Frame.Spirit?.Meet(point); Shove(away * 2, .05f); sparks = job == Job.Warrior; if (!sparks) Fx.Block(point, away, false, this); Fx.Dust(transform.position, away, 4); Shake(.1f); prey = by; open = job == Job.Warrior ? 1.4f : 0; within = shot ? FistWide : 99; Blocks++; Wards++; Texts.Say(this, Bladed ? Texts.Parry : Texts.Block, Texts.Event); if (Bladed) Parried_(by, shot); else if (Sworn && !shot) StartCoroutine(Answers_(by));          // only the warrior's block has a counter
    }
    /// <summary>For the checks: she blocks a blow of this one by chance; she raises the dome against it.</summary>
    public void Fend(Fighter by, bool rested = true, bool shot = false) { if (rested) blockAt = -9; Brace(by, Drawn + Vector3.up * .8f, shot); } public void Rear(Fighter by) => Raise(by);
    /// <summary>One picture of the guard. False: it is over.</summary>
    bool Braces(float dt)
    {
        if (ward < 0) return false; if (Stunned) { ward = -1; return false; } ward += dt; Safe = true; Tick(Vector3.zero); if (sparks && ward >= Up_) { sparks = false; Fx.Block(Forearms, -Aim, false, this); }
        if (ward < Braced) return true;
        ward = -1; Safe = false; if (CanCounter && Passive(blockAt)) Answer(rest: 1); else { dropped = Time.time; Play("idle", .1f); } return true;
    }

    /// <summary>May the warrior's passive counter come? The others have no rest.</summary>
    bool Passive(float last) { if (job != Job.Warrior || Time.time - last >= CounterRest) return true; open = 0; return false; }
    protected override void Reached(int rest) { if (rest == 1) blockAt = Time.time; else evadeAt = Time.time; }

    /// <summary>The dome is broken: fire runs out over every enemy around her.</summary>
    void Bursts()
    {
        var from = Flat(transform.position); Fires++; Shake(.3f); Sound.Play(Cue.DomeBurst);
        for (int i = All.Count - 1; i >= 0; i--) if (i < All.Count && All[i] is Foe { Alive: true } f && Flat(f.transform.position - from).magnitude <= DomeBlastWide) f.Hurt(this, Strong(Fiery), f.Drawn + Vector3.up * .6f);
    }
    int punchRest;          // of the punch that is on its way: see Strike.rest

    /// <summary>Strikes back: after a block the wide punch, after an evade the blow at the weak point, if the attacker is within reach. The other classes have their giant fist.</summary>
    void Answer(int rest = 0, bool weak = false)
    {
        if (weak && job == Job.Warrior && Flat(prey.transform.position - transform.position).magnitude > PointFar) { open = 0; return; }
        open = 0; if (job != Job.Warrior) guard = -1; chain = 0; roll = 0; answering = Safe = true; Counters++; Answers++;          // safe from this picture on: what arrives in the same one would make her dodge and lose the answer
        if (job != Job.Warrior) { Attack(FistBlow, prey); return; } if (!weak) { punchRest = rest; Attack(Punch, prey); Ahead(FistWide, FistHalf); return; }
        var s = Point; s.force = s.damage * Might / Normal; s.damage *= Kit.times; s.critical = true; s.rest = rest; Attack(s, prey);          // no harder a push than a usual blow of this strength
    }

    /// <summary>The punch lands: everybody in the crescent is hit once.</summary>
    void Blast()
    {
        var from = Flat(transform.position); var dir = Aim; Fires++; Fx.Fan(from + Shift, dir, FistWide, FistHalf, .22f); Shake(.22f); Sound.Play(Cue.LinCounter);
        for (int i = All.Count - 1; i >= 0; i--)
        {
            if (i >= All.Count || All[i] is not Foe { Alive: true } f) continue; var d = Flat(f.transform.position - from); if (d.magnitude > FistWide || d.magnitude > .3f && Vector3.Angle(dir, d) > FistHalf) continue;
            var s = Crescent; s.rest = punchRest; s = Strong(s); s.mild = f != prey; f.Hurt(this, s, f.Drawn + Vector3.up * .8f);
        }
    }

    protected override void Pinned(Fighter foe, Vector3 point) { if (!Assassin || aimed) Fx.Weak(foe, point, Aim); }          // its mark sits on the sign of the blow, so it comes after it
    protected override int Sparks(Fighter foe, in Strike s, Vector3 point)
    {
        return job == Job.Warrior && s.basic && ++hits % BurnEvery == 0 ? HitBurn : 0;
    }
}
