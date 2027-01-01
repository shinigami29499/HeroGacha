using UnityEngine;
using static LielleMoves;

/// <summary>Suyin's own key poses, a Chinese swordswoman and assassin with a long, slightly curved blade (owner, 31 December 2026: "fix animation be be more of chinese assassin swordmen style. allow pierce + slash").
/// The blows follow one another: the cut falls from over her right shoulder down to her left side, there the blade is as if still in its scabbard and is drawn out to her right, and from her right it goes back to her hip and is thrust out. The sword stays in her right hand both ways. The left hand lies before her breast or on the scabbard while she winds up and is thrown back as the blade goes out, so it never looks like the one that strikes.
/// Only the poses: when a blow lands, how far it reaches and what it does stand in Hero.cs. Counted as in LielleMoves.cs, every pose once for each side.</summary>
public static class SuyinMoves
{
    static Vector2 H(float x, float y) => new(x, y);
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);
    /// <summary>A place or a way told from her own breast, which is turned so many degrees from the enemy to us: to her right, up, ahead of her.</summary>
    static Vector3 W_(float twist, float right, float up, float ahead) { float s = Mathf.Sin(twist * Mathf.Deg2Rad), c = Mathf.Cos(twist * Mathf.Deg2Rad); return new(right * s + ahead * c, up, ahead * s - right * c); }
    static Vector3 E_(float twist, float right, float up, float ahead) { float s = Mathf.Sin(twist * Mathf.Deg2Rad), c = Mathf.Cos(twist * Mathf.Deg2Rad); return new(ahead * c - right * s, up, ahead * s + right * c); }

    static Pose Lifts(Pose p) { p.leadHeel = 30; p.hold = 1; return p; }          // hold: the left hand at the rim of the hat (RapierHand.Brim)

    /// <summary>The stance of her card: upright in an empty step, the weight on the back leg and the front foot light on its toe, the left hand at the front left edge of the straw hat, the blade low and ahead of her.</summary>
    public static readonly Two
        Stance = new(
            Lifts(W(H(-.05f, .91f), 1, 60, -2, 66, W_(66, .62f, -.58f, .0f), W_(66, .6f, -.5f, -.8f), P(.88f, -.38f, -.22f), W_(66, -.30f, .34f, .52f), W_(66, -.8f, -1, .1f), .20f, -.20f, 3)),
            Lifts(E(H(-.05f, .91f), 1, 46, -2, 42, E_(42, .24f, -.60f, .50f), E_(42, .5f, -.8f, -.6f), P(.86f, -.40f, .14f), E_(42, -.30f, .34f, .52f), E_(42, -.8f, -1, .1f), .20f, -.20f, 3))),
        Low = new(
            But(Stance.west, p => { p.hip.y = .885f; p.lead.y -= .01f; p.staff = P(.90f, -.35f, -.22f).normalized; }),
            But(Stance.east, p => { p.hip.y = .885f; p.rear.y -= .01f; p.staff = P(.88f, -.37f, .14f).normalized; })),
        /// <summary>Won: she stands tall, one hip out, and looks up from under the rim.</summary>
        Won = new(
            Lifts(W(H(-.02f, .96f), -1, 62, -3, 66, W_(66, .42f, -.84f, .10f), W_(66, .6f, -.3f, -.8f), P(.62f, -.72f, -.10f), W_(66, -.30f, .34f, .52f), W_(66, -.8f, -1, .1f), .15f, -.13f, 3, 2)),
            Lifts(E(H(-.02f, .96f), -1, 56, -3, 52, E_(52, .42f, -.84f, .10f), E_(52, .6f, -.3f, -.8f), P(.62f, -.72f, .30f), E_(52, -.30f, .34f, .52f), E_(52, -.8f, -1, .1f), .15f, -.13f, 3, 2)));

    /// <summary>Between two blows: the same stance, lower, the left hand at the scabbard. The hand goes up to the hat only when she has come to rest.</summary>
    static readonly Two Guard = new(
        But(Stance.west, p => { p.hold = 0; p.hip.y = .84f; p.rear = W_(66, -.42f, -.66f, .10f); p.rearElbow = W_(66, -.9f, -.1f, -.6f); }),
        But(Stance.east, p => { p.hold = 0; p.hip.y = .84f; p.lead = E_(42, -.42f, -.66f, .10f); p.leadElbow = E_(42, -.9f, -.1f, -.6f); }));
    /// <summary>How she stands. low: the lower end of her breathing; since: seconds since her last blow.</summary>
    public static Pose Ready(bool right, bool low, float since) { var calm = (low ? Low : Stance).At(right); return since > .95f ? calm : Pose.Mix(Guard.At(right), calm, S(.45f, .95f, since)); }

    // ---------------------------------------------------------------- what is done to her

    public static readonly Two
        /// <summary>A blow from the front: the breast gives way, the front foot slides, both hands go out to the sides, away from the hat, and the blade stays low between her and the enemy.</summary>
        Struck = new(
            But(Stance.west, p => { p.hold = 0; p.hip = H(-.17f, .84f); p.pelvis = -8; p.chest = -22; p.twist = 50; p.lead = W_(50, .66f, -.46f, .34f); p.leadElbow = W_(50, .6f, -.5f, -.8f); p.staff = P(.92f, -.10f, -.30f).normalized; p.rear = W_(50, -.74f, -.40f, .34f); p.rearElbow = W_(50, -.9f, -.5f, -.5f); p.leadFoot.x = .30f; p.rearFoot.x = -.40f; p.leadHeel = -12; p.rearHeel = 10; }),
            But(Stance.east, p => { p.hold = 0; p.hip = H(-.17f, .84f); p.pelvis = -8; p.chest = -22; p.twist = 34; p.rear = E_(34, .66f, -.46f, .34f); p.rearElbow = E_(34, .6f, -.5f, -.8f); p.staff = P(.92f, -.10f, .26f).normalized; p.lead = E_(34, -.74f, -.40f, .34f); p.leadElbow = E_(34, -.9f, -.5f, -.5f); p.leadFoot.x = .30f; p.rearFoot.x = -.40f; p.leadHeel = -12; p.rearHeel = 10; })),
        /// <summary>Into the belly: she folds over it, the left hand beside her knee.</summary>
        Folded = new(
            But(Stance.west, p => { p.hold = 0; p.hip = H(-.20f, .76f); p.pelvis = 14; p.chest = 32; p.twist = 52; p.lead = W_(52, .58f, -.62f, .36f); p.leadElbow = W_(52, .8f, -.2f, -.7f); p.staff = P(.96f, -.10f, -.20f).normalized; p.rear = W_(52, -.62f, -.62f, .30f); p.rearElbow = W_(52, -1, .1f, -.3f); p.leadFoot.x = .32f; p.rearFoot.x = -.38f; p.rearHeel = 22; }),
            But(Stance.east, p => { p.hold = 0; p.hip = H(-.20f, .76f); p.pelvis = 14; p.chest = 32; p.twist = 36; p.rear = E_(36, .58f, -.62f, .36f); p.rearElbow = E_(36, .8f, -.2f, -.7f); p.staff = P(.96f, -.10f, .20f).normalized; p.lead = E_(36, -.62f, -.62f, .30f); p.leadElbow = E_(36, -1, .1f, -.3f); p.leadFoot.x = .32f; p.rearFoot.x = -.38f; p.rearHeel = 22; })),
        /// <summary>She has caught herself: low on the back leg, already behind her blade again.</summary>
        Totters = new(
            But(Guard.west, p => { p.hip = H(-.12f, .74f); p.pelvis = 6; p.chest = 12; p.lead = W_(66, .62f, -.52f, .20f); p.staff = P(.98f, -.10f, -.14f).normalized; p.rear = W_(66, -.60f, -.58f, .22f); p.rearFoot.x = -.42f; p.rearHeel = 22; p.leadHeel = 8; }),
            But(Guard.east, p => { p.hip = H(-.12f, .74f); p.pelvis = 6; p.chest = 12; p.rear = E_(42, .44f, -.56f, .46f); p.staff = P(.98f, -.10f, .12f).normalized; p.lead = E_(42, -.60f, -.58f, .22f); p.rearFoot.x = -.42f; p.rearHeel = 22; p.leadHeel = 8; }));

    /// <summary>A pose off her feet, told once for both sides: z of the hands and of the blade counts to her right. sword: her right hand, free: her left one; near, far: the front and the back foot, from the hip joint or, with floor 1, from the spot on the floor.</summary>
    static Pose Off(bool right, float x, float y, float pelvis, float turn, float chest, float twist, Vector3 sword, Vector3 swordElbow, Vector3 blade, Vector3 free, Vector3 freeElbow, Vector3 near, Vector3 far, Vector3 nearKnee, Vector3 farKnee, float floor = 0)
    {
        float s = right ? 1 : -1; Vector3 N(Vector3 v) => new(v.x, v.y, v.z * s); var p = new Pose { hip = H(x, y), pelvis = pelvis, turn = turn, chest = chest, twist = twist, staff = N(blade).normalized, aim = 1, open = .7f, leadFoot = near, rearFoot = far, leadKnee = nearKnee, rearKnee = farKnee, leadFree = 1 - floor, rearFree = 1 - floor, leadHeel = floor > 0 ? 0 : 24, rearHeel = floor > 0 ? 0 : 30 };
        if (right) { p.rear = N(sword); p.rearElbow = N(swordElbow); p.lead = N(free); p.leadElbow = N(freeElbow); } else { p.lead = N(sword); p.leadElbow = N(swordElbow); p.rear = N(free); p.rearElbow = N(freeElbow); } return p;
    }

    /// <summary>Knocked off her feet she does not fly with arms and legs in the air: she draws herself together, comes down on her hip and her left forearm and does not lie with the back of her head on the floor, for the hat's sake. Her sword hand comes down beside her, the blade flat on the floor towards the enemy. From there the left hand pushes her up into a low crouch behind the point.</summary>
    static Tumble.Falling Fall_(bool right) => new()
    {
        lies = new(30, 30, 0), rests = new(18, 30, 16),
        swim = But(Totters.At(right), p => { p.hip = H(-.04f, .76f); p.chest = 18; p.leadFoot.x = .28f; p.rearFoot.x = -.30f; p.rearHeel = p.leadHeel = 0; p.staff = P(.86f, -.46f, right ? .22f : -.22f).normalized; }),
        hurled = Off(right, -.26f, .66f, -20, 40, -12, 32, P(.66f, -.30f, .52f), P(-.3f, -.6f, 1), P(.90f, .10f, .40f), P(.50f, -.20f, -.66f), P(-.3f, -.5f, -1), P(.62f, -.58f, .02f), P(.34f, -.78f, .14f), P(1, .6f, .1f), P(1, .5f, .4f)),
        arched = Off(right, -.22f, .42f, -50, 34, -46, 26, P(.56f, -.20f, .66f), P(-.3f, -.5f, 1), P(.88f, .20f, .44f), P(-.06f, -.66f, -.56f), P(-.8f, -.3f, -.8f), P(.66f, -.16f, .02f), P(.48f, -.46f, .16f), P(.6f, 1, .1f), P(.8f, .8f, .4f)),
        topples = Off(right, -.16f, .22f, -66, 30, -52, 22, P(.60f, -.50f, .50f), P(-.3f, -.3f, 1), P(.94f, .04f, .34f), P(-.02f, -.82f, -.36f), P(-.9f, -.5f, -.5f), P(.52f, .34f, .02f), P(.66f, .10f, .14f), P(.3f, 1, .1f), P(.3f, 1, .4f)),
        flat = Off(right, -.16f, .02f, -66, 30, -54, 22, P(.56f, -.62f, .48f), P(-.3f, .1f, 1), P(.96f, 0, .28f), P(.10f, -.66f, -.30f), P(-.9f, -.7f, -.4f), P(.58f, -.04f, .02f), P(.92f, -.06f, .16f), P(.2f, 1, .1f), P(.2f, 1, .5f)),
        prop = Off(right, -.18f, .12f, -28, 34, -10, 28, P(.60f, -.56f, .46f), P(-.3f, -.1f, 1), P(.98f, .02f, .18f), P(-.05f, -.72f, -.66f), P(-.6f, -.2f, -1), P(.42f, 0, -.04f), P(.10f, 0, .16f), P(.6f, 1, .1f), P(.7f, .5f, .7f), 1),
        push = But(Crouch.At(right), p => { p.hip = H(-.10f, .46f); p.pelvis = 20; p.chest = 30; p.leadFoot.x = .36f; p.rearFoot.x = -.40f; p.rearHeel = 44; }),
        dead = Off(right, -.16f, 0, -84, 78, -80, 82, P(-.10f, right ? .04f : -.50f, right ? .80f : -.60f), P(.2f, -.4f, right ? 1 : -1), P(.9f, 0, .4f), P(.20f, right ? -.46f : .04f, right ? .56f : -.74f), P(.3f, .2f, right ? 1 : -1), P(.70f, -.04f, .28f), P(.86f, -.04f, .02f), P(.3f, .2f, 1), P(.3f, .3f, 1))
    };
    static Tumble.Falling fallsWest, fallsEast;
    public static Tumble.Falling Falls(bool right) => right ? fallsEast ??= Fall_(true) : fallsWest ??= Fall_(false);

    /// <summary>Thrown up and down again on her feet: she rises with the legs together, draws the knees up at the top and comes down in a crouch. The arms stay below the hat, the blade to her right.</summary>
    static Pose Lift_(bool right) => Off(right, .02f, .94f, -10, 44, -18, 36, P(.34f, -.70f, .54f), P(-.5f, -.4f, 1), P(.84f, -.34f, .44f), P(.10f, -.70f, -.62f), P(-.5f, -.4f, -1), P(.02f, -.94f, .02f), P(-.26f, -.84f, .12f), P(1, 0, .2f), P(1, -.2f, .5f));
    static Pose Float_(bool right) => Off(right, -.06f, .92f, -18, 40, -4, 32, P(.44f, -.50f, .64f), P(-.4f, -.4f, 1), P(.88f, -.10f, .46f), P(.24f, -.50f, -.72f), P(-.4f, -.4f, -1), P(.50f, -.50f, .02f), P(.16f, -.62f, .18f), P(1, .6f, .1f), P(1, .4f, .5f));
    static Pose Land_(bool right) => Off(right, 0, .92f, 6, 44, 14, 36, P(.48f, -.48f, .56f), P(-.4f, -.4f, 1), P(.92f, -.08f, .36f), P(.20f, -.56f, -.66f), P(-.4f, -.4f, -1), P(.28f, -.88f, -.02f), P(-.26f, -.84f, .12f), P(1, .2f, .2f), P(1, .1f, .6f));
    static readonly Two Lifted = new(Lift_(false), Lift_(true)), Floats = new(Float_(false), Float_(true)), Lands = new(Land_(false), Land_(true));
    public static Pose Airs(bool right, float fall) => Pose.Mix(Floats.At(right), (fall > 0 ? Lifted : Lands).At(right), S(0, 3, Mathf.Abs(fall)));

    /// <summary>The dash: Lielle's flat one behind the point, but the left hand stays at the scabbard, and the sword runs outside her shoulder, so that it comes up past the rim.</summary>
    public static readonly Two
        Crouch = new(
            But(LielleMoves.Crouch.west, p => { p.lead = P(.50f, -.40f, -.22f); }),
            But(LielleMoves.Crouch.east, p => { p.rear = P(.56f, -.40f, .26f); p.lead = E_(24, -.42f, -.64f, .10f); p.leadElbow = E_(24, -.9f, -.1f, -.6f); })),
        Dash = new(
            But(LielleMoves.Dash.west, p => { p.lead = P(.88f, -.14f, -.22f); p.staff = P(1, .02f, .08f).normalized; }),
            But(LielleMoves.Dash.east, p => { p.rear = P(.80f, -.12f, .46f); p.staff = P(1, .02f, -.16f).normalized; p.lead = E_(16, -.46f, -.62f, -.06f); p.leadElbow = E_(16, -.9f, 0, -.7f); }));

    public static readonly Hit
        /// <summary>The thrust: deep on the back leg, the hilt at her right hip and the point already on the enemy; then the whole body in one line behind the point, the left arm flung back.</summary>
        Pierce = new(
            new() { coil = W(H(-.24f, .70f), 0, 50, 4, 32, W_(32, .46f, -.34f, -.16f), W_(32, .6f, -.1f, -1), P(1, .04f, 0), P(.02f, .30f, .52f), P(-.3f, -.8f, .6f), .30f, -.48f, 10),
                    hit = W(H(.30f, .64f), 10, 78, 14, 92, P(1, .02f, 0), P(0, -1, -.2f), P(1, 0, 0), P(-.72f, .28f, .24f), P(-.5f, .3f, .7f), .80f, -.68f, 42),
                    wide = W(H(.32f, .60f), 12, 80, 16, 96, P(.95f, .12f, 0), P(0, -1, -.3f), P(.93f, .34f, .04f), P(-.76f, .14f, .26f), P(-.5f, .2f, .7f), .80f, -.68f, 46) },
            new() { coil = E(H(-.24f, .70f), 0, 56, 4, 50, E_(50, .50f, -.32f, -.06f), E_(50, .5f, -.2f, -1), P(1, .04f, 0), P(.02f, .30f, -.52f), P(-.3f, -.8f, -.6f), .30f, -.48f, 10),
                    hit = E(H(.30f, .64f), 8, 24, 12, 0, P(1, .04f, -.06f), P(-.1f, -1, .3f), P(1, 0, -.02f), P(-.68f, .26f, -.26f), P(-.5f, .3f, -.7f), .80f, -.68f, 42),
                    wide = E(H(.32f, .60f), 10, 20, 14, -6, P(.95f, .12f, 0), P(-.1f, -1, .3f), P(.93f, .34f, -.04f), P(-.72f, .12f, -.28f), P(-.5f, .2f, -.7f), .80f, -.68f, 46) }),
        /// <summary>The cut: the blade laid back beside her right shoulder, outside the hat, then down across the enemy as she drops into the step, and on to her left side.</summary>
        Chop = new(
            new() { swing = -140, coil = W(H(-.16f, .86f), -4, 32, -8, 5, W_(5, .66f, .26f, -.18f), W_(5, .5f, -1, -.4f), W_(5, .70f, .50f, -.50f), P(.02f, -.72f, .42f), P(-.3f, .3f, 1), .34f, -.36f, 10),
                    way = W(H(.06f, .82f), 2, 56, 4, 50, P(.58f, .30f, -.42f), P(.1f, -.8f, -.7f), P(.76f, .58f, -.20f), P(-.20f, -.62f, .48f), P(-.5f, .2f, 1), .44f, -.38f, 18),
                    hit = W(H(.20f, .70f), 10, 70, 16, 84, P(.94f, -.06f, .04f), P(0, -1, -.3f), P(.97f, -.16f, 0), P(-.62f, .04f, .34f), P(-.6f, -.2f, .7f), .62f, -.52f, 30),
                    wide = W(H(.23f, .62f), 12, 76, 26, 96, P(.66f, -.52f, .26f), P(-.1f, -.9f, -.5f), P(.68f, -.66f, .30f), P(-.70f, .16f, .34f), P(-.6f, 0, .7f), .62f, -.52f, 34) },
            new() { swing = 140, coil = E(H(-.16f, .86f), -4, 54, -8, 50, E_(50, .76f, .22f, -.14f), E_(50, .5f, -1, -.4f), E_(50, .92f, .44f, -.34f), P(.06f, -.64f, -.60f), P(-1, .2f, -.3f), .34f, -.36f, 10),
                    way = E(H(.06f, .82f), 2, 44, 4, 36, P(.58f, .26f, .50f), P(.1f, -.8f, .7f), P(.76f, .54f, .30f), P(-.16f, -.56f, -.60f), P(-1, .1f, -.3f), .44f, -.38f, 18),
                    hit = E(H(.20f, .70f), 10, 26, 16, 6, P(.94f, -.06f, -.04f), P(0, -1, .4f), P(.97f, -.16f, 0), P(-.60f, .04f, -.34f), P(-.6f, -.2f, -.7f), .62f, -.52f, 30),
                    wide = E(H(.23f, .62f), 12, 20, 26, -6, P(.66f, -.52f, -.26f), P(-.1f, -.9f, .5f), P(.68f, -.66f, -.30f), P(-.68f, .16f, -.34f), P(-.6f, 0, -.7f), .62f, -.52f, 34) }),
        /// <summary>The draw: low, the blade laid back along her left hip where the scabbard hangs and the left hand on it; then level across the enemy to her right, and on.</summary>
        Sweep = new(
            new() { swing = 85, coil = W(H(-.12f, .74f), 6, 34, 12, 12, W_(12, -.62f, -.52f, .42f), W_(12, .3f, -.6f, .8f), W_(12, -.85f, -.05f, -.50f), W_(12, -.40f, -.68f, .05f), W_(12, -.6f, -.2f, -.8f), .32f, -.40f, 16),
                    way = W(H(.06f, .73f), 8, 52, 10, 50, P(.52f, -.20f, .52f), P(.1f, -.9f, .4f), P(.62f, 0, .78f), P(-.50f, -.56f, .36f), P(-1, 0, .3f), .48f, -.42f, 24),
                    hit = W(H(.18f, .71f), 6, 74, 6, 88, P(.94f, 0, .02f), P(0, -1, -.4f), P(1, .05f, .06f), P(-.64f, -.30f, .32f), P(-.6f, .1f, .7f), .58f, -.48f, 30),
                    wide = W(H(.16f, .74f), 4, 78, 2, 94, P(.66f, .08f, -.60f), P(-.2f, -1, -.4f), P(.46f, .14f, -.88f), P(-.70f, -.14f, .32f), P(-.6f, .1f, .7f), .58f, -.48f, 28) },
            new() { swing = -85, coil = E(H(-.12f, .74f), 6, 30, 12, -8, E_(-8, -.62f, -.52f, .42f), E_(-8, .3f, -.6f, .8f), E_(-8, -.85f, -.05f, -.50f), E_(-8, -.50f, -.64f, .05f), E_(-8, -.6f, -.2f, -.8f), .32f, -.40f, 16),
                    way = E(H(.06f, .73f), 8, 44, 10, 18, P(.52f, -.20f, -.50f), P(.1f, -.9f, .2f), P(.60f, 0, -.80f), P(-.34f, -.62f, -.46f), P(-1, 0, -.3f), .48f, -.42f, 24),
                    hit = E(H(.18f, .71f), 6, 56, 6, 42, P(.92f, 0, -.02f), P(-.1f, -1, .4f), P(1, .05f, -.06f), P(-.44f, -.50f, -.46f), P(-.6f, 0, -.8f), .58f, -.48f, 30),
                    wide = E(H(.16f, .74f), 4, 62, 2, 62, P(.62f, .08f, .66f), P(-.3f, -1, .3f), P(.46f, .14f, .88f), P(-.16f, -.52f, -.66f), P(-.8f, 0, -.6f), .58f, -.48f, 28) });

    /// <summary>A critical blow ends in her own follow-through too; the common one would tear the blade back.</summary>
    static SuyinMoves() { foreach (var h in new[] { Pierce, Chop, Sweep }) h.west.own = h.east.own = true; }

    // ---------------------------------------------------------------- her skill and her ultimate (HeroGourd.cs)

    /// <summary>At the end of the great draw: the blade has gone on past her right side and points behind her.</summary>
    static readonly Two Round = new(
        But(Sweep.west.wide, p => { p.hip = H(.08f, .74f); p.turn = 62; p.twist = 52; p.lead = P(.10f, -.10f, -.86f); p.leadElbow = P(-.5f, -1, -.2f); p.staff = P(-.52f, .06f, -.85f).normalized; }),
        But(Sweep.east.wide, p => { p.hip = H(.08f, .74f); p.turn = 76; p.twist = 88; p.rear = P(-.06f, -.06f, .86f); p.rearElbow = P(-.6f, -1, .2f); p.staff = P(-.56f, .06f, .83f).normalized; }));
    static float S(float a, float b, float t) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, t));
    /// <summary>From the wind-up into the hit, 0 to 1.</summary>
    static Pose Cuts(Blow b, float t) => t < .5f ? Pose.Mix(b.coil, b.way, t * 2) : Pose.Mix(b.way, b.hit, t * 2 - 1);

    /// <summary>Still Water Draw: down over the scabbard, still for a moment, and one level cut that goes on as far round her as the arm reaches. lands: seconds until it counts.</summary>
    public static Pose Draws(Pose from, bool right, float t, float lands)
    {
        var b = Sweep.At(right); var deep = But(b.coil, p => { p.hip += H(-.04f, -.08f); p.pelvis += 4; p.chest += 8; });
        if (t < lands * .72f) { float s = S(0, lands * .60f, t); return But(Pose.Mix(from, deep, s), p => { float over = Mathf.Sin(s * Mathf.PI); ref var hand = ref right ? ref p.rear : ref p.lead; hand += P(.16f, .26f) * over; p.staff.y += .5f * over; }); }          // over her knee, not through it
        if (t < lands) { float u = Mathf.InverseLerp(lands * .72f, lands, t); return u < .5f ? Pose.Mix(deep, b.way, u * 2) : Pose.Mix(b.way, b.hit, u * 2 - 1); }
        t -= lands; return t < .08f ? Pose.Mix(b.hit, b.wide, S(-.03f, .08f, t)) : Pose.Mix(b.wide, Round.At(right), S(.06f, .22f, t));
    }
    /// <summary>Three Crossings: a cut from her right, one back from her left, one from her right again, each where the one before has ended. cut: which one, below 0: not yet; since: seconds since she stands there; beat: seconds from there until it counts.</summary>
    public static Pose Crosses(Pose from, bool right, float t, float first, int cut, float since, float beat)
    {
        var b = (cut == 1 ? Sweep : Chop).At(right); if (cut < 0) return Pose.Mix(from, b.coil, S(0, first * .8f, t));
        float u = since / beat; if (u >= 1) return Pose.Mix(b.hit, b.wide, S(-.03f, .10f, since - beat)); if (u >= .38f) return Cuts(b, Mathf.InverseLerp(.38f, .97f, u)); if (cut == 0) return b.coil;
        var last = (cut == 1 ? Chop : Sweep).At(right); return u < .18f ? Pose.Mix(last.hit, last.wide, u / .18f) : Pose.Mix(last.wide, b.coil, Mathf.InverseLerp(.18f, .36f, u));
    }

    /// <summary>Which of them a blow is.</summary>
    public static Hit For(in Fighter.Strike s) => s.name == "hit9" ? Chop : s.name == "hit2" ? Sweep : Pierce;
}
