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
            Lifts(W(H(-.05f, .91f), 1, 56, 0, 58, W_(58, .62f, -.58f, .06f), W_(58, .6f, -.5f, -.8f), P(.88f, -.38f, -.22f), W_(58, -.30f, .34f, .52f), W_(58, -.8f, -1, .1f), .20f, -.20f, 3)),
            Lifts(E(H(-.05f, .91f), 1, 40, 0, 24, E_(24, .26f, -.60f, .50f), E_(24, .5f, -.8f, -.6f), P(.86f, -.40f, .14f), E_(24, -.30f, .34f, .52f), E_(24, -.8f, -1, .1f), .20f, -.20f, 3))),
        Low = new(
            But(Stance.west, p => { p.hip.y = .885f; p.lead.y -= .01f; p.staff = P(.90f, -.35f, -.22f).normalized; }),
            But(Stance.east, p => { p.hip.y = .885f; p.rear.y -= .01f; p.staff = P(.88f, -.37f, .14f).normalized; })),
        /// <summary>Won: she stands tall, one hip out, and looks up from under the rim.</summary>
        Won = new(
            Lifts(W(H(-.02f, .96f), -1, 62, -3, 66, W_(66, .42f, -.84f, .10f), W_(66, .6f, -.3f, -.8f), P(.62f, -.72f, -.10f), W_(66, -.30f, .34f, .52f), W_(66, -.8f, -1, .1f), .15f, -.13f, 3, 2)),
            Lifts(E(H(-.02f, .96f), -1, 56, -3, 52, E_(52, .42f, -.84f, .10f), E_(52, .6f, -.3f, -.8f), P(.62f, -.72f, .30f), E_(52, -.30f, .34f, .52f), E_(52, -.8f, -1, .1f), .15f, -.13f, 3, 2)));

    /// <summary>Between two blows: the same stance, lower, the left hand at the scabbard. The hand goes up to the hat only when she has come to rest.</summary>
    static readonly Two Guard = new(
        But(Stance.west, p => { p.hold = 0; p.hip.y = .84f; p.rear = W_(58, -.42f, -.66f, .10f); p.rearElbow = W_(58, -.9f, -.1f, -.6f); }),
        But(Stance.east, p => { p.hold = 0; p.hip.y = .84f; p.lead = E_(24, -.42f, -.66f, .10f); p.leadElbow = E_(24, -.9f, -.1f, -.6f); }));
    /// <summary>How she stands. low: the lower end of her breathing; since: seconds since her last blow.</summary>
    public static Pose Ready(bool right, bool low, float since) { var calm = (low ? Low : Stance).At(right); return since > .95f ? calm : Pose.Mix(Guard.At(right), calm, S(.45f, .95f, since)); }

    /// <summary>The dash: Lielle's flat one behind the point, but the left hand keeps the hat on, and the sword runs outside her shoulder, so that it comes up past the rim.</summary>
    public static readonly Two
        Crouch = new(
            But(LielleMoves.Crouch.west, p => { p.hold = 1; p.lead = P(.50f, -.40f, -.22f); p.rear = W_(50, -.30f, .34f, .52f); p.rearElbow = W_(50, -.8f, -1, .1f); }),
            But(LielleMoves.Crouch.east, p => { p.hold = 1; p.rear = P(.56f, -.40f, .26f); p.lead = E_(24, -.30f, .34f, .52f); p.leadElbow = E_(24, -.8f, -1, .1f); })),
        Dash = new(
            But(LielleMoves.Dash.west, p => { p.hold = 1; p.lead = P(.88f, -.14f, -.22f); p.staff = P(1, .02f, .08f).normalized; p.rear = W_(78, -.30f, .34f, .52f); p.rearElbow = W_(78, -.8f, -1, .1f); }),
            But(LielleMoves.Dash.east, p => { p.hold = 1; p.rear = P(.80f, -.12f, .46f); p.staff = P(1, .02f, -.16f).normalized; p.lead = E_(16, -.30f, .34f, .52f); p.leadElbow = E_(16, -.8f, -1, .1f); }));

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
                    way = W(H(.06f, .82f), 2, 56, 4, 50, P(.58f, .40f, -.30f), P(.1f, -.8f, -.7f), P(.74f, .62f, -.14f), P(-.20f, -.62f, .48f), P(-.5f, .2f, 1), .44f, -.38f, 18),
                    hit = W(H(.20f, .70f), 10, 70, 16, 84, P(.94f, -.06f, .04f), P(0, -1, -.3f), P(.97f, -.16f, 0), P(-.62f, .04f, .34f), P(-.6f, -.2f, .7f), .62f, -.52f, 30),
                    wide = W(H(.23f, .62f), 12, 76, 26, 96, P(.66f, -.52f, .26f), P(-.1f, -.9f, -.5f), P(.68f, -.66f, .30f), P(-.70f, .16f, .34f), P(-.6f, 0, .7f), .62f, -.52f, 34) },
            new() { swing = 140, coil = E(H(-.16f, .86f), -4, 54, -8, 50, E_(50, .76f, .22f, -.14f), E_(50, .5f, -1, -.4f), E_(50, .78f, .48f, -.46f), P(.06f, -.64f, -.60f), P(-1, .2f, -.3f), .34f, -.36f, 10),
                    way = E(H(.06f, .82f), 2, 44, 4, 36, P(.58f, .30f, .44f), P(.1f, -.8f, .7f), P(.74f, .62f, .14f), P(-.16f, -.56f, -.60f), P(-1, .1f, -.3f), .44f, -.38f, 18),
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
