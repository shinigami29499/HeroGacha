using UnityEngine;

/// <summary>The steps of speed (owner, 27 December 2026; Design/MOVEMENT.md), metres a second. Up to WalkFast it is a walk: one foot is always on the floor (Runner.cs).</summary>
public static class Pace { public const float WalkLow = 1.1f, WalkMedium = 1.7f, WalkFast = 2.2f, RunLow = 3.6f, RunMedium = 5, RunFast = 6.6f, Dash = 10, Teleport = 40; }

/// <summary>How warrior, assassin and support move and whom they fight (Design/MOVEMENT.md, the same for heroes and enemies): who fights hand to hand locks its opponent, whoever is locked chooses only among those it is locked with, speed follows from being in combat or not, and warrior and assassin dash to whom they are about to lock.</summary>
public abstract partial class Ranked
{
    public const float Binds = 2.4f, Loses = 3.2f;                          // metres: so near a lock begins, so far away it ends
    public const float Leap = 4.2f, LeapRest = 4, HuntRest = 5;             // warrior: longest dash to a new target, metres, and seconds between two; assassin: seconds between two
    public const float Guards = 4.5f, Nearer = 3;                           // warrior: an assassin so near comes first; so many metres nearer it seems to one who is free
    public const float Sure = 2; const float Round_ = .16f, Turned = .14f, Back_ = 1.05f, Kept = .8f, Stays = 15, Gains = 14;          // seconds in which the first hit behind somebody is critical; seconds the way round the target takes at least, and more for half a turn; metres it then stands behind; how much nearer, or how much weaker, another one must be to be taken instead; metres a second a speed changes in a second

    /// <summary>Whom this one holds in a lock: its opponent, once it is near. Only who fights hand to hand does that.</summary>
    public Ranked Locking { get; private set; }
    /// <summary>Somebody holds this one in a lock, or it has been forced into close combat.</summary>
    public bool Locked { get { if (Close) return true; foreach (var f in All) if (Foe_(f, out var r) && r.Locking == this) return true; return false; } }
    /// <summary>These two are locked with each other, whoever began it.</summary>
    public bool Bound(Ranked other) => other && (Locking == other || other.Locking == this);
    /// <summary>In combat: hand to hand as long as a lock holds; from afar as long as an enemy is within reach.</summary>
    public bool InCombat { get; private set; }

    static bool Moves(Job job) => job is Job.Warrior or Job.Assassin || Kit.Of(job).role == Role.Support;
    float gait_ = -1, rest_, sure; bool fresh_; Ranked last_;          // gait_: metres a second now; rest_: until when no new dash; sure: until when the first hit is critical; fresh_: last_ is a new target, nobody has dashed to it yet

    /// <summary>Metres a second on the way, for the classes with the new rules.</summary>
    protected float Gait_ => gait_;
    /// <summary>Whoever only walks is not pushed into a run either.</summary>
    protected override float Fastest => Kit.Of(Class).role == Role.Support ? Pace.WalkFast + .01f : 99;
    float Wanted => Kit.Of(Class).role == Role.Support ? InCombat ? Pace.WalkMedium : Pace.WalkFast : Class == Job.Assassin ? InCombat ? Pace.RunMedium : Pace.RunFast : InCombat ? Pace.RunLow : Pace.RunMedium;

    /// <summary>Every picture: who is locked, who is in combat, how fast this one goes.</summary>
    void Bind()
    {
        var foe = Against as Ranked; if (!Alive || !Arena.Fighting) { Locking = null; InCombat = false; fresh_ = false; last_ = null; sure = 0; }
        else
        {
            if (Far || Dashing || !foe || !foe.Alive || foe.Dashing) Locking = null; else Locking = Flat(foe.transform.position - transform.position).magnitude < (Locking == foe ? Loses : Binds) ? foe : null;
            if (foe != last_) { last_ = foe; fresh_ = true; } if (Locking) fresh_ = false;
            InCombat = Locking || Locked || Far && Reached_(Kit.Of(Class).reach);
        }
        if (!Far && InCombat && !Locking && look_ is > .2f and < 1) look_ = .2f;          // locked by somebody it does not fight: it looks round soon (above 1 a check holds its choice)
        if (!Moves(Class)) return; float want = Wanted; gait_ = gait_ < 0 ? want : Mathf.MoveTowards(gait_, want, Gains * Time.deltaTime);
    }
    bool Reached_(float reach) { foreach (var f in All) if (Foe_(f, out _) && Flat(f.transform.position - transform.position).magnitude < reach) return true; return false; }

    /// <summary>For the checks: a duel or a friend in need comes before the lock.</summary>
    public bool Called_ => Rival || ward || Close;
    /// <summary>For the checks: this warrior is on his way into a dash.</summary>
    public bool Catching => quarry;
    /// <summary>For the checks: it was just driven off from that one and does not choose it.</summary>
    public bool Avoids(Ranked other) => Shuns_(other);
    /// <summary>For the checks: a dash has begun, to whom.</summary>
    public static System.Action<Ranked, Ranked> Set_;
    /// <summary>For the checks: a warrior has broken up a dash.</summary>
    public static System.Action<Ranked, Ranked> Stopped;
    /// <summary>For the checks: nobody who fights from afar and could be chosen comes before this one: at a longer range, or at the same one with clearly less health.</summary>
    public bool Fits(Ranked goal) { bool any = false; foreach (var f in All) if (Foe_(f, out var r) && r.Far && !Shuns_(r)) { any = true; if (goal.Far && (Later(r) < Later(goal) || Later(r) == Later(goal) && r.Health + Stays < goal.Health - .1f)) return false; } return goal.Far || !any; }

    // ---------------------------------------------------------------- one target

    /// <summary>The order in which an assassin takes them: long range, then med range, then whoever fights hand to hand (owner, 28 December 2026). Among equals the weakest.</summary>
    static int Later(Ranked r) => Kit.Of(r.Class).Stat.band switch { Band.Long => 0, Band.Med => 1, _ => 2 };
    const float Order = 1e5f;          // more than any health, so the range counts first

    /// <summary>Whom a warrior or an assassin fights by the new rules, or null: then as before. Locked: one of those it is locked with, for the warrior an assassin first and then the nearest, for the assassin long range before med range before hand to hand, then the weakest. A free assassin: the weakest of those at long range, if there is none at med range.</summary>
    protected Ranked First()
    {
        bool hunts = Class == Job.Assassin; if (!hunts && Class != Job.Warrior) return null; Ranked best = null; float least = 1e9f;
        foreach (var f in All)
        {
            if (!Foe_(f, out var r) || !Bound(r) || Shuns_(r)) continue;
            float v = hunts ? Later(r) * Order + r.Health - (r == Against ? Stays : 0) : (r.Class == Job.Assassin ? 0 : 1000) + Flat(r.transform.position - transform.position).magnitude - (r == Against ? Kept : 0); if (v < least) { least = v; best = r; }
        }
        return best || !hunts ? best : Weakest();
    }
    /// <summary>The enemy from afar with the least health, long range before med range, not one this assassin was just driven off from. Null: there is none.</summary>
    Ranked Weakest() { Ranked best = null; float least = 1e9f; foreach (var f in All) if (Foe_(f, out var r) && r.Far && !Shuns_(r)) { float v = Later(r) * Order + r.Health - (r == Against ? Stays : 0); if (v < least) { least = v; best = r; } } return best; }

    // ---------------------------------------------------------------- the dash to it

    /// <summary>Now is the moment to dash to the opponent. far: metres to it.</summary>
    protected bool Springs(float far) => !InCombat && Time.time > rest_ && far > Binds && Against is Ranked { Alive: true, Dashing: false } && (Class == Job.Assassin || Class == Job.Warrior && Watchful && fresh_ && far < Leap);
    /// <summary>The warrior has begun his.</summary>
    protected void Sprung() { Set_?.Invoke(this, Against as Ranked); fresh_ = false; rest_ = Time.time + LeapRest; Sprints++; }
    /// <summary>For the checks: how often this one has dashed to a target.</summary>
    public int Sprints { get; private set; }

    float round = -1, from_, over, wide_;             // round: seconds since it began to go round its target, -1: it does not; from_, over: the direction it began in and how far it turns, radians; wide_: how far away it was
    /// <summary>On the short way round a target to its back.</summary>
    public bool Rounding => round >= 0 && Dashing;
    /// <summary>For the checks: an assassin has reached this one who fights from afar; true if it was stunned for a moment. And: the critical hit from behind has landed.</summary>
    public static System.Action<Ranked, Ranked, bool> Pounced; public static System.Action<Ranked, Ranked> Backstab;

    /// <summary>The assassin has arrived: whoever fights from afar is stunned for a moment, and it slips round to the back.</summary>
    bool Pounce()
    {
        if (Class != Job.Assassin || !mark.Far) return false; bool open = !mark.Safe && !mark.Firm; if (open) mark.Startle(Vector3.zero); Pounced?.Invoke(this, mark, open); sure = Time.time + Sure; if (mark.Rim > 0) return false;
        var off = Flat(transform.position - mark.transform.position); var back = -mark.Aim; from_ = Mathf.Atan2(off.z, off.x); over = Mathf.DeltaAngle(from_ * Mathf.Rad2Deg, Mathf.Atan2(back.z, back.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad; if (Mathf.Abs(over) < .45f) return false;
        wide_ = off.magnitude; round = 0; dash = 1; return true;
    }

    /// <summary>One picture of the way round. False: it stands behind the target.</summary>
    bool Slips_()
    {
        float dt = Time.deltaTime, all = Round_ + Turned * Mathf.Abs(over) / Mathf.PI; if (dt <= 0) return true; round += dt; float u = Mathf.Min(1, round / all), a = from_ + over * u;
        var to = mark.transform.position + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * Mathf.Lerp(wide_, Back_, u); to.x = Mathf.Clamp(to.x, -Edge + .1f, Edge - .1f); to.z = Mathf.Clamp(to.z, Front_ + .05f, Back - .05f);
        var go = Vector3.ClampMagnitude(Flat(to - transform.position) / dt, Pace.Dash * 1.3f); Head(go); Play("run", .05f); Tick(go); return u < 1;
    }

    /// <summary>The first hit of an assassin that has just got behind somebody is critical.</summary>
    protected override bool Certain(Fighter at) { if (Time.time > sure) return false; sure = 0; if (at is Ranked r) Backstab?.Invoke(this, r); return true; }
}
