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

    /// <summary>Standing: low and wide behind the shield, the greatsword held out beside him with the point up and ahead, so that both are seen.</summary>
    public static readonly LielleMoves.Two
        Stance = new(
            W(H(-.03f, .82f), 3, -6, 6, -10, P(.22f, -.50f, -.46f), P(-.6f, -.5f, -.6f), P(.55f, .80f, -.24f), P(.56f, -.06f, .10f), P(.1f, -.7f, .8f)),
            E(H(-.03f, .82f), 3, 34, 6, 30, P(.14f, -.50f, .46f), P(-.6f, -.5f, .6f), P(.55f, .80f, .20f), P(.64f, -.22f, -.08f), P(.1f, -.7f, -.8f))),
        Guard = new(
            W(H(-.05f, .79f), 4, -16, 10, -26, P(-.20f, -.52f, -.42f), P(-1, -.2f, -.4f), P(.92f, .36f, -.14f), P(.60f, .14f, .04f), P(.1f, -.7f, .8f), .42f, -.42f, 18),
            E(H(-.05f, .79f), 4, 24, 10, 32, P(-.22f, -.56f, .40f), P(-1, -.2f, .4f), P(.92f, .36f, .14f), P(.64f, -.04f, -.04f), P(.1f, -.7f, -.8f), .42f, -.42f, 18)),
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
}
