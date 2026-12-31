using UnityEngine;

/// <summary>Reinhart's own poses: the greatsword in the right hand, the small round shield on the left arm (owner, 31 December 2026: "fix reihart model which is currently not use shield nor sword", "upscale sword size to greatsword").
/// Facing left the sword is the leading arm and the shield the rear one; facing right the other way round. Hero.TurnsHeld turns the face of the shield to the front.</summary>
public static class ReinhartMoves
{
    static Vector2 H(float x, float y) => new(x, y);
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);
    static Pose But(Pose p, System.Action<Pose> more) { var q = Pose.Mix(p, p, 0); more(q); return q; }

    /// <summary>Facing left: sword, sword elbow, where the point goes, shield hand, shield elbow; feet ahead and behind.</summary>
    static Pose W(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 sword, Vector3 swordElbow, Vector3 point, Vector3 shield, Vector3 shieldElbow, float front = .40f, float back = -.38f, float heel = 16) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, lead = sword, leadElbow = swordElbow, rear = shield, rearElbow = shieldElbow, staff = point.normalized, aim = 1,
        leadFoot = P(front, 0, -.12f), rearFoot = P(back, 0, .12f), rearHeel = heel, leadKnee = P(1, 0, -.22f), rearKnee = P(.18f, 0, -1),
    };
    /// <summary>Facing right: the sword is in the rear hand, the one nearer to us.</summary>
    static Pose E(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 sword, Vector3 swordElbow, Vector3 point, Vector3 shield, Vector3 shieldElbow, float front = .40f, float back = -.38f, float heel = 16) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, rear = sword, rearElbow = swordElbow, lead = shield, leadElbow = shieldElbow, staff = point.normalized, aim = 1,
        leadFoot = P(front, 0, -.12f), rearFoot = P(back, 0, .12f), rearHeel = heel, leadKnee = P(1, 0, .22f), rearKnee = P(.18f, 0, 1),
    };

    /// <summary>Standing: wide behind the shield, the sword arm hanging at his side and the heavy blade low ahead of him, out beside the leg; facing left, where that side is the far one, it points up and away past the shield. Held up before him it crossed the shield and hid his hand (owner, 1 January 2027: "fix weird hand and sword carrying").</summary>
    public static readonly LielleMoves.Two
        Stance = new(
            W(H(-.03f, .82f), 3, -6, 6, -10, P(.20f, -.50f, -.46f), P(-.7f, -.5f, -.5f), P(.60f, .35f, -.72f), P(.54f, -.10f, .12f), P(.1f, -.7f, .8f)),
            E(H(-.03f, .82f), 3, 34, 6, 30, P(.10f, -.58f, .42f), P(-.7f, -.3f, .6f), P(.86f, -.22f, .46f), P(.60f, -.14f, -.10f), P(.1f, -.7f, -.8f))),
        Guard = new(
            W(H(-.05f, .79f), 4, -16, 10, -26, P(.06f, -.54f, -.46f), P(-1, -.3f, -.4f), P(.70f, .25f, -.66f), P(.60f, .14f, .04f), P(.1f, -.7f, .8f), .42f, -.42f, 18),
            E(H(-.05f, .79f), 4, 24, 10, 32, P(-.14f, -.58f, .42f), P(-1, -.2f, .4f), P(.90f, -.14f, .42f), P(.64f, -.04f, -.04f), P(.1f, -.7f, -.8f), .42f, -.42f, 18)),
        Low = new(
            But(Stance.west, p => { p.hip = H(-.02f, .795f); p.chest = 9; p.lead += P(.01f, -.03f); p.rear += P(0, -.03f); p.rearHeel = 20; }),
            But(Stance.east, p => { p.hip = H(-.02f, .795f); p.chest = 9; p.rear += P(.01f, -.03f); p.lead += P(0, -.03f); p.rearHeel = 20; })),
        Struck = new(
            But(Stance.west, p => { p.hip = H(-.16f, .83f); p.pelvis = -8; p.chest = -22; p.staff = P(.34f, .94f, -.20f).normalized; p.rear = P(.40f, .02f, .26f); p.leadFoot.x = .32f; p.rearFoot.x = -.40f; p.leadHeel = -14; }),
            But(Stance.east, p => { p.hip = H(-.16f, .83f); p.pelvis = -8; p.chest = -22; p.staff = P(.34f, .94f, .16f).normalized; p.lead = P(.40f, 0, -.26f); p.leadFoot.x = .32f; p.rearFoot.x = -.40f; p.leadHeel = -14; })),
        Folded = new(
            But(Stance.west, p => { p.hip = H(-.18f, .76f); p.pelvis = 14; p.chest = 34; p.lead = P(.36f, -.62f, -.30f); p.staff = P(.90f, -.40f, -.16f).normalized; p.rear = P(.30f, -.40f, .30f); p.rearHeel = 24; }),
            But(Stance.east, p => { p.hip = H(-.18f, .76f); p.pelvis = 14; p.chest = 34; p.rear = P(.36f, -.62f, .34f); p.staff = P(.90f, -.40f, .16f).normalized; p.lead = P(.32f, -.40f, -.20f); p.rearHeel = 24; })),
        Totters = new(
            But(Stance.west, p => { p.hip = H(-.12f, .82f); p.chest = 14; p.lead = P(.30f, -.62f, -.34f); p.staff = P(.90f, -.36f, -.20f).normalized; p.rearFoot.x = -.44f; p.rearHeel = 26; }),
            But(Stance.east, p => { p.hip = H(-.12f, .82f); p.chest = 14; p.rear = P(.30f, -.62f, .36f); p.staff = P(.90f, -.36f, .20f).normalized; p.rearFoot.x = -.44f; p.rearHeel = 26; })),
        /// <summary>Won: the greatsword raised high over him, the shield at his side.</summary>
        Won = new(
            But(W(H(-.02f, .96f), -1, 30, -6, 30, P(.22f, .80f, -.30f), P(.4f, -.2f, -1), P(.10f, 1, -.06f), P(.20f, -.56f, .34f), P(-.4f, -.6f, .7f), .18f, -.16f, 4), p => p.hold = 1),
            But(E(H(-.02f, .96f), -1, 46, -6, 40, P(.22f, .80f, .30f), P(.4f, -.2f, 1), P(.10f, 1, .06f), P(.20f, -.56f, -.34f), P(-.4f, -.6f, -.7f), .18f, -.16f, 4), p => p.hold = 1));

    /// <summary>Over the walk: the greatsword rests back over the shoulder of the sword arm, the shield is carried before the body; both swing a little with the step.</summary>
    public static Pose Carried(Pose run, bool right)
    {
        var p = Pose.Mix(run, run, 0); float side = right ? 1 : -1, step = right ? p.rear.x : p.lead.x;
        ref var sword = ref right ? ref p.rear : ref p.lead; ref var swordElbow = ref right ? ref p.rearElbow : ref p.leadElbow; ref var shield = ref right ? ref p.lead : ref p.rear; ref var shieldElbow = ref right ? ref p.leadElbow : ref p.rearElbow;
        sword = P(.26f + .03f * step, -.30f, .34f * side); swordElbow = P(.3f, -1, .6f * side); shield = P(.40f - .03f * step, -.34f, -.24f * side); shieldElbow = P(-.3f, -.8f, -.8f * side);
        p.staff = P(-.70f, .70f + .03f * step, .14f * side).normalized; p.aim = 1; p.open = 0; return p;
    }

    // ---------------------------------------------------------------- blows: the greatsword swings wide while the shield stays before him. Times and reach are those of the strikes (Hero.Sword1, Sword2).

    /// <summary>One key pose of a blow, for either side. sword: its hand, its z towards the side of the sword arm; point: where the blade goes, z the same way; in: how far he is stepped in, 0 to 1; wound: how far the sword shoulder is drawn back, 1, or thrown forward, -1.</summary>
    static Pose K(bool right, float wound, float in_, Vector3 sword, Vector3 elbow, Vector3 point, float chest = 8)
    {
        float side = right ? 1 : -1; Vector3 S(Vector3 v) => new(v.x, v.y, v.z * side);
        // Facing right the sword shoulder is the rear one: drawn back means a larger turn; facing left it leads, so the other way round.
        float twist = right ? 26 + 34 * wound : -4 - 36 * wound;
        var hip = H(Mathf.Lerp(-.10f, .16f, in_), Mathf.Lerp(.80f, .74f, in_)); float front = Mathf.Lerp(.36f, .56f, in_), back = Mathf.Lerp(-.40f, -.46f, in_), heel = Mathf.Lerp(12, 30, in_);
        var shield = right ? P(.62f, -.20f, -.10f) : P(.58f, -.02f, .10f); var bent = P(.1f, -.7f, -.8f * side);
        return right ? E(hip, 5, twist, chest, twist, S(sword), S(elbow), S(point), shield, bent, front, back, heel) : W(hip, 5, twist * .7f, chest, twist, S(sword), S(elbow), S(point), shield, bent, front, back, heel);
    }
    static LielleMoves.Hit Both(float swing, System.Func<bool, Blow> of) { var w = of(false); var e = of(true); w.swing = e.swing = swing; return new(w, e); }

    static readonly LielleMoves.Hit
        /// <summary>Overhead chop: the blade up behind his head, down through the enemy.</summary>
        Chop = Both(160, r => new() { coil = K(r, .8f, 0, P(-.10f, .66f, .30f), P(.2f, .2f, 1), P(-.80f, .60f, .10f), -8),
                                      way = K(r, .2f, .5f, P(.46f, .52f, .22f), P(0, -.4f, 1), P(.25f, .96f, .06f), 2),
                                      hit = K(r, -.5f, 1, P(.80f, -.30f, .08f), P(0, -1, .5f), P(.90f, -.43f, 0), 26) }),
        /// <summary>The wide sweep: drawn far back on the side of the sword, flat round through everything in front.</summary>
        Sweep = Both(90, r => new() { coil = K(r, 1, 0, P(-.40f, .02f, .48f), P(-1, -.4f, .5f), P(-.86f, .10f, .50f), -2),
                                      way = K(r, .2f, .6f, P(.24f, -.08f, .70f), P(0, -1, .4f), P(.36f, .04f, .93f), 8),
                                      hit = K(r, -.8f, 1, P(.80f, -.06f, -.10f), P(0, -1, .2f), P(.70f, .06f, -.71f), 14) }),
        /// <summary>The rising cut: from low behind him up past the shield.</summary>
        Rise = Both(48, r => new() { coil = K(r, .8f, 0, P(-.28f, -.62f, .40f), P(-1, 0, .6f), P(-.76f, -.44f, .48f), 16),
                                     way = K(r, .2f, .5f, P(.32f, -.56f, .46f), P(-.3f, -.7f, .8f), P(.72f, -.40f, .56f), 14),
                                     hit = K(r, -.6f, 1, P(.72f, .34f, .02f), P(0, -1, .4f), P(.56f, .83f, -.06f), -4) }),
        /// <summary>The thrust past the shield: the hilt drawn to his hip, then the whole body behind the point.</summary>
        Pierce = Both(0, r => new() { coil = K(r, 1, 0, P(-.18f, -.26f, .34f), P(-1, -.2f, .5f), P(1, .06f, -.04f), 4),
                                      hit = K(r, -.7f, 1, P(.94f, -.06f, .06f), P(-.1f, -1, .4f), P(1, .02f, -.04f), 20) });
    /// <summary>A key pose of the bash: the sword shoulder thrown back so that the shield shoulder leads, the shield held tight before it, the greatsword trailing low behind.</summary>
    static Pose B(bool right, float in_, float chest, float reach)
    {
        float side = right ? 1 : -1; var p = K(right, 1, in_, P(-.34f, -.52f, .36f * side), P(-1, -.1f, .6f * side), P(-.92f, -.28f, .28f * side), chest);
        ref var shield = ref right ? ref p.lead : ref p.rear; ref var elbow = ref right ? ref p.leadElbow : ref p.rearElbow;
        shield = P(reach, -.06f, -.02f * side); elbow = P(.1f, -.9f, -.7f * side); return p;
    }
    /// <summary>The shoulder bash, his way to a far enemy (owner, 31 December 2026: "fix dash -> should bash instead of current"): he sinks behind the shield, drives in low and hits with the shield and the shoulder behind it.</summary>
    static readonly LielleMoves.Hit Bash = Both(0, r => new() { coil = B(r, 0, 26, .44f), way = B(r, .6f, 42, .42f), hit = B(r, 1, 34, .66f) });

    /// <summary>His answer to a blocked blow (Fight): a punch with the face of the shield, held for a moment. t: seconds since it.</summary>
    public static Pose Counters(Pose from, bool right, float t)
    {
        var punch = B(right, .7f, 22, .80f);
        return t < .07f ? Pose.Mix(from, punch, Mathf.SmoothStep(0, 1, t / .07f)) : t < .22f ? punch : Pose.Mix(punch, Stance.At(right), Mathf.SmoothStep(0, 1, (t - .22f) / .23f));
    }
    /// <summary>Raises the shield on the way to Stand Fast, and sets it down before him; raises the sword on the way to Unbroken Wall, and drives it into the ground beside him.</summary>
    static readonly LielleMoves.Two
        Lifts = Skill(r => K(r, .7f, 0, P(-.24f, -.40f, .40f), P(-1, -.1f, .6f), P(.60f, .60f, .52f), -8), P(.46f, .46f, 0), .90f),
        Plants = Skill(r => K(r, .2f, .8f, P(-.10f, -.44f, .52f), P(-.9f, -.2f, .7f), P(.80f, .10f, .60f), 16), P(.72f, -.30f, 0), .70f),
        Raises = Skill(r => K(r, .5f, 0, P(.06f, .78f, .24f), P(.3f, -.1f, 1), P(-.10f, 1, .10f), -12), P(.50f, .06f, 0), .92f),
        Drives = Skill(r => K(r, -.3f, .9f, P(.44f, .20f, .32f), P(-.2f, .3f, 1), P(.10f, -.99f, .08f), 14), P(.56f, .02f, 0), .72f);
    static LielleMoves.Two Skill(System.Func<bool, Pose> of, Vector3 shield, float high)
    {
        Pose One(bool right) { var p = of(right); p.hip.y = high; (right ? ref p.lead : ref p.rear) = P(shield.x, shield.y, (right ? -.06f : .06f)); return p; }
        return new(One(false), One(true));
    }
    /// <summary>His two skills (HeroOath.cs), t seconds after their start; lands: when they take effect. Up in two thirds of that time, down hard in the last, held a moment, then back to his stance.</summary>
    public static Pose Casts(Pose from, bool right, float t, float lands, bool wall)
    {
        var up = (wall ? Raises : Lifts).At(right); var down = (wall ? Drives : Plants).At(right); float top = lands * .55f, fall = lands * .80f, still = lands + (wall ? .45f : .22f);
        if (t < top) return Pose.Mix(from, up, Mathf.SmoothStep(0, 1, t / top));
        if (t < fall) return up;
        if (t < lands) { float u = (t - fall) / (lands - fall); return Pose.Mix(up, down, u * u); }
        return t < still ? down : Pose.Mix(down, Stance.At(right), Mathf.SmoothStep(0, 1, (t - still) / Rises));
    }
    /// <summary>Seconds from the end of the hold back to the stance.</summary>
    public const float Rises = .32f;
    public static LielleMoves.Hit For(in Fighter.Strike s) => s.pose == "shoulder" ? Bash : s.great || s.single || s.name == "hit9" ? Chop : s.name == "hit1" ? Pierce : s.name == "hit3" ? Rise : Sweep;
}
