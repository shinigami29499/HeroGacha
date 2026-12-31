using UnityEngine;

/// <summary>The way to a blow that is too far to step: a short crouch, a low run with her fire behind her, a braking step, then the blow. Instead of the whole way in the skipped pictures, which looked like no time at all. She can be hit on the way as at any time.</summary>
public partial class Hero
{
    public const float RushFrom = .7f, RushCrouch = .12f, RushBrake = .1f, RushSpeed = 9.5f;          // metres a blow has to travel before she runs there; seconds of the crouch and of the braking step; metres a second at most
    public const float CounterRush = .3f;          // seconds of the whole way to a counter, which has to stay quick
    float rush = -1, rushRun, crouch, brake; Strike rushBlow; Fighter rushAt;          // rush: seconds since it began, -1: none
    /// <summary>On the way to a blow.</summary>
    public bool Rushing => rush >= 0 && Alive;
    protected override bool OwnWay => Rushing || Piercing || Hopping || base.OwnWay;          // the run-up of an own blow is not held
    /// <summary>For the checks: how often this one has run to a blow.</summary>
    public int Rushes { get; private set; }

    static readonly Pose
        Coil_ = new() { hip = new(-.08f, .66f), pelvis = 16, turn = 50, chest = 30, twist = 44, lead = new(.48f, .17f, .05f), rear = new(.47f, .00f, .19f), leadElbow = new(.25f, -1, .15f), rearElbow = new(.30f, -1, .02f), leadFoot = new(.30f, 0, -.08f), rearFoot = new(-.40f, 0, .10f), rearHeel = 40, leadKnee = new(1, 0, .2f), rearKnee = new(1, 0, .4f) },
        Stop_ = new() { hip = new(-.18f, .72f), pelvis = -4, turn = 54, chest = 4, twist = 50, lead = new(.33f, .16f, .04f), rear = new(.40f, .11f, .20f), leadElbow = new(.25f, -1, .15f), rearElbow = new(.30f, -1, .02f), leadFoot = new(.60f, 0, -.10f), rearFoot = new(-.34f, 0, .10f), leadHeel = -16, rearHeel = 18, leadKnee = new(1, 0, .22f), rearKnee = new(.4f, 0, 1) };

    Pose HopPose => Armed ? Hopped_ : Hews ? Pose.Mix(Posed, IsveigMoves.Dash, Mathf.SmoothStep(0, 1, hop / .08f)) : Slices ? Pose.Mix(Posed, SeverineMoves.Dash.At(Right), Mathf.SmoothStep(0, 1, hop / .08f)) : Conjures ? Pose.Mix(Posed, NashiraMoves.Dash, Mathf.SmoothStep(0, 1, hop / .08f)) : Pose.Mix(Posed, OwnDash is { } own ? own.low : Right ? Running : Running.Flipped(), Mathf.SmoothStep(0, 1, hop / .08f));
    Pose RushPose
    {
        get
        {
            if (Fences) return rush < crouch + rushRun ? Darts(rush / crouch, (rush - crouch) / .08f) : Pose.Mix(LielleMoves.Dash.At(Right), LielleMoves.Halts(LielleMoves.For(rushBlow).At(Right).coil), Mathf.SmoothStep(0, 1, (rush - crouch - rushRun) / brake));
            if (Armed) return EvamorMoves.Darts(Posed, Elder, Angelic && !Afar, rush / crouch, (rush - crouch) / .08f, (rush - crouch - rushRun) / brake, Struck_(rushBlow).coil);
            if (Hews) return IsveigMoves.Darts(Posed, rush / crouch, (rush - crouch) / .08f, (rush - crouch - rushRun) / brake, IsveigMoves.For(rushBlow.name).coil);
            if (Slices) return SeverineMoves.Darts(Posed, Right, rush / crouch, (rush - crouch) / .08f, (rush - crouch - rushRun) / brake, SeverineMoves.For(rushBlow, kicks).At(Right).coil);
            float t = rush; if (OwnDash is var (coil, low, stop)) return t < crouch ? Pose.Mix(Posed, coil, Mathf.SmoothStep(0, 1, t / crouch)) : t < crouch + rushRun ? Pose.Mix(coil, low, Mathf.SmoothStep(0, 1, (t - crouch) / .08f)) : Pose.Mix(low, stop, Mathf.SmoothStep(0, 1, (t - crouch - rushRun) / brake));
            Pose p = t < crouch ? Pose.Mix(Posed, Coil_, Mathf.SmoothStep(0, 1, t / crouch)) : t < crouch + rushRun ? Pose.Mix(Coil_, Running, Mathf.SmoothStep(0, 1, (t - crouch) / .08f)) : Pose.Mix(Running, Stop_, Mathf.SmoothStep(0, 1, (t - crouch - rushRun) / brake));
            return Right ? p : p.Flipped();
        }
    }

    /// <summary>Her low run: the common one with her hands up (Design/BOXING.md).</summary>
    static readonly Pose LinLow_ = new() { hip = new(.10f, .68f), pelvis = 30, turn = 66, chest = 44, twist = 70, lead = new(.50f, .20f, -.02f), rear = new(.53f, -.12f, .27f), leadElbow = new(.25f, -1, .15f), rearElbow = new(.30f, -1, .02f), leadFoot = new(.46f, .14f, -.08f), rearFoot = new(-.62f, .22f, .10f), leadHeel = -10, rearHeel = 52, leadKnee = new(1, 0, .2f), rearKnee = new(1, 0, .3f) };
    protected override Pose Running => job == Job.Warrior ? LinLow_ : Low_;

    /// <summary>Seconds the whole way takes for so many metres: longer for a longer way, never faster than the eye follows.</summary>
    public static float RushTime(float need) => Mathf.Max(Mathf.Clamp(.36f + .08f * need, .45f, .6f), RushCrouch + RushBrake + need / RushSpeed);

    /// <summary>Is this blow one she has to run to? Then the run begins and the blow comes after it.</summary>
    bool Rush_(Strike s, Fighter foe)
    {
        if (!foe || s.stay || s.art != Art.None || Kit.Far || Healer || s.step <= RushFrom) return false;
        if (s.hop > .3f) return false;          // the flying knee is a flight of its own
        Cancel(); rush = 0; rushBlow = s; rushAt = foe; bool quick = s.rest != 0; crouch = quick ? RushCrouch / 2 : RushCrouch; brake = quick ? RushBrake / 2 : RushBrake; rushRun = (quick ? Mathf.Max(CounterRush, crouch + brake + s.step / RushSpeed) : RushTime(s.step)) - crouch - brake; Rushes++; current = null; Play("idle", .05f); Face(Flat(foe.transform.position - transform.position));
        return true;
    }

    void Unrush() => rush = -1;

    /// <summary>One picture of the way. False: there is none.</summary>
    bool Rushing_(float dt)
    {
        if (rush < 0) return false;
        if (!rushAt || !rushAt.Alive) { Unrush(); return false; }
        var to = Flat(rushAt.transform.position - transform.position); float stop = Reach(rushBlow) + .22f, before = rush; rush += dt;
        if (rush >= crouch + rushRun + brake)
        {
            Unrush(); var s = rushBlow; Face(to); target = rushAt; s.step = Mathf.Clamp(to.magnitude - stop, -.55f, RushFrom); Begin(s); return false;
        }
        var walk = Vector3.zero; float left = crouch + rushRun - before;
        if (before >= crouch && left > 0 && to.magnitude > stop) walk = to.normalized * Mathf.Min(RushSpeed, (to.magnitude - stop) / Mathf.Max(left, dt));
        if (before < crouch && rush >= crouch) { Fx.Dust(transform.position, to.normalized * -1.8f, 8); Fx.Shade(this, Tone, rushRun, .27f, true, .42f, .2f, 0, .045f); }
        Face(to); Tick(walk); return true;
    }
}
