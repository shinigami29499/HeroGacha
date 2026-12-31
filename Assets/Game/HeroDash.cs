using UnityEngine;

/// <summary>Each hero goes to a far blow in an own way (owner, 31 December 2026: "Dash animation in is diff per hero intead of same for all"): the crouch that starts it, the way itself and the step that stops it. Lin charges low behind the lead forearm, Reinhart goes shield first, Suyin skims with the sword trailing, Tansy bounds with a hand on the strap of the satchel. Lielle, Severine, Isveig and the sisters have theirs in their own *Moves.cs. Speed, way and timing are the same for all (HeroRush.cs).
/// A weapon stays in its hand on both sides: every pose says what the right hand does and what the left one does, and which of them leads follows from the side.</summary>
public partial class Hero
{
    /// <summary>One pose of the way. ahead: how far the chest is turned for the hand that reaches forward, as facing left; right and left hand with their elbows, z outward.</summary>
    Pose Way_(Vector2 hip, float pelvis, float chest, float turn, bool leftFirst, Vector3 rightHand, Vector3 rightElbow, Vector3 leftHand, Vector3 leftElbow, float front, float frontUp, float back, float backUp, float heel, float toes = 0)
    {
        float side = Right ? 1 : -1; bool leads = Right == leftFirst; float twist = leads ? turn : 90 - turn;          // the reaching hand on the side nearer to the enemy turns the chest away, the other one brings it round
        Vector3 Out(Vector3 v, float to) => new(v.x, v.y, v.z * to); Vector3 r = Out(rightHand, side), re = Out(rightElbow, side), l = Out(leftHand, -side), le = Out(leftElbow, -side);
        return new Pose { hip = hip, pelvis = pelvis, turn = leads ? 58 : 46, chest = chest, twist = twist, lead = Right ? l : r, leadElbow = Right ? le : re, rear = Right ? r : l, rearElbow = Right ? re : le, leadFoot = new(front, frontUp, -.08f), rearFoot = new(back, backUp, .10f), leadHeel = toes, rearHeel = heel, leadKnee = new(1, 0, .2f), rearKnee = new(1, 0, .35f) };
    }

    /// <summary>Crouch, way and stop of this hero; null: the common ones.</summary>
    (Pose coil, Pose low, Pose stop)? OwnDash => dash_[Right ? 1 : 0] ??= Makes_();
    readonly (Pose, Pose, Pose)?[] dash_ = new (Pose, Pose, Pose)?[2];
    (Pose, Pose, Pose)? Makes_() => job switch
    {
        // Lin: a low charge, the lead forearm up in front, the right fist drawn back at the hip for the blow.
        Job.Warrior => (
            Way_(new(-.10f, .60f), 20, 38, 56, true, new(-.26f, -.40f, .22f), new(-1, -.1f, .4f), new(.40f, .02f, .02f), new(.1f, -1, .3f), .32f, 0, -.44f, 0, 42),
            Way_(new(.16f, .60f), 36, 52, 66, true, new(-.34f, -.34f, .24f), new(-1, .1f, .4f), new(.46f, .06f, -.02f), new(.1f, -1, .35f), .50f, .12f, -.66f, .20f, 54, -10),
            Way_(new(-.16f, .68f), 2, 12, 60, true, new(-.14f, -.24f, .26f), new(-.8f, -.5f, .4f), new(.42f, .10f, .02f), new(.2f, -1, .2f), .62f, 0, -.36f, 0, 18, -16)),
        // Reinhart: the shield first, the body behind it, the sword held back beside the hip.
        Job.Guard => (
            Way_(new(-.12f, .70f), 12, 24, 60, true, new(-.30f, -.48f, .26f), new(-.8f, -.2f, .5f), new(.42f, -.12f, -.04f), new(-.1f, -1, .6f), .30f, 0, -.40f, 0, 34),
            Way_(new(.18f, .72f), 24, 32, 76, true, new(-.48f, -.52f, .26f), new(-.8f, -.1f, .5f), new(.62f, -.04f, -.08f), new(0, -1, .8f), .42f, .08f, -.54f, .18f, 46, -8),
            Way_(new(-.18f, .74f), -2, 6, 64, true, new(-.18f, -.34f, .30f), new(-.8f, -.3f, .5f), new(.52f, -.12f, -.04f), new(-.1f, -1, .6f), .62f, 0, -.34f, 0, 16, -16)),
        // Suyin: close over the floor, the straight sword trailing behind, the empty hand beside the hip.
        Job.Wanderer => (
            Way_(new(-.10f, .60f), 20, 42, 40, false, new(-.36f, -.52f, .28f), new(-.8f, -.1f, .5f), new(-.04f, -.54f, .18f), new(-.6f, -.4f, .4f), .34f, 0, -.44f, 0, 44),
            Way_(new(.18f, .56f), 40, 60, 30, false, new(-.70f, -.26f, .30f), new(-.6f, .4f, .5f), new(-.18f, -.56f, .20f), new(-.6f, -.2f, .4f), .56f, .10f, -.68f, .18f, 58, -10),
            Way_(new(-.14f, .68f), 4, 14, 44, false, new(-.16f, -.46f, .34f), new(-.8f, -.3f, .5f), new(-.02f, -.46f, .22f), new(-.6f, -.5f, .4f), .60f, 0, -.34f, 0, 18, -16)),
        // Tansy: light bounding steps, nearly upright, the left hand holding the strap of the satchel, the right one swept back.
        Job.Healer => (
            Way_(new(-.04f, .78f), 8, 16, 50, false, new(-.20f, -.62f, .28f), new(-.8f, -.3f, .5f), new(.14f, -.34f, -.12f), new(-.4f, -1, .5f), .24f, 0, -.30f, 0, 30),
            Way_(new(.08f, .88f), 14, 18, 40, false, new(-.54f, -.36f, .40f), new(-.6f, -.1f, .7f), new(.18f, -.30f, -.12f), new(-.4f, -1, .5f), .44f, .30f, -.42f, .10f, 36, -12),
            Way_(new(-.08f, .84f), -2, 4, 50, false, new(-.26f, -.50f, .42f), new(-.7f, -.4f, .6f), new(.16f, -.30f, -.12f), new(-.4f, -1, .5f), .40f, 0, -.24f, 0, 12, -10)),
        _ => null,
    };
}
