using UnityEngine;

/// <summary>Amarante's own key poses: the school of the long two-handed sword. The hips lead, the blade follows in a great arc, and its weight carries her past the hit before she brings it home into the low guard.
/// The sword stays in her right hand whichever way she faces, so every pose stands here twice. Facing left (west) that hand leads and is the far one; facing right (east) it is the rear one and nearer to us. Counted as in Poses.cs: x to the enemy, y up, z to the viewer; "staff" is where the blade points.
/// Turned to her right is a small turn and twist facing west and a large one facing east; a cut from her right unwinds from there. both: the left fist holds the long grip behind the right one; free: it does not, and the pose says where it is. The grip goes on 46 cm behind the right fist, so the hands stay off the middle of her body and the blade points a little past the side on which the pommel has room (RapierHand.Gives).</summary>
public static class AmaranteMoves
{
    static Vector2 H(float x, float y) => new(x, y);
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);

    /// <summary>The same pose for both sides.</summary>
    public readonly struct Two { public readonly Pose west, east; public Two(Pose west, Pose east) { this.west = west; this.east = east; } public Pose At(bool right) => right ? east : west; }
    public readonly struct Hit { public readonly Blow west, east; public Hit(Blow west, Blow east) { this.west = west; this.east = east; west.part = Blow.Part.LeadHand; east.part = Blow.Part.RearHand; west.own = east.own = west.wide != null; } public Blow At(bool right) => right ? east : west; }

    /// <summary>What the left hand does.</summary>
    enum Left { Grip, Free }

    static Pose W(Left left, Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 blade, Vector3 elbow, Vector3 point, float front, float back, float heel = 6) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, lead = blade, leadElbow = elbow, rear = P(-.10f, -.80f, .20f), rearElbow = P(-.6f, -.6f, .5f), staff = point.normalized, aim = 1, both = left == Left.Grip ? 1 : 0,
        leadFoot = P(front, 0, -.05f), rearFoot = P(back, 0, .07f), rearHeel = heel, leadKnee = P(1, 0, .12f), rearKnee = P(.5f, 0, 1),
    };
    static Pose E(Left left, Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 blade, Vector3 elbow, Vector3 point, float front, float back, float heel = 6) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, rear = blade, rearElbow = elbow, lead = P(.10f, -.80f, -.10f), leadElbow = P(-.4f, -.8f, -.4f), staff = point.normalized, aim = 1, both = left == Left.Grip ? 1 : 0,
        leadFoot = P(front, 0, -.05f), rearFoot = P(back, 0, .07f), rearHeel = heel, leadKnee = P(1, 0, .12f), rearKnee = P(.5f, 0, 1),
    };
    /// <summary>The left hand by itself, and where its elbow points.</summary>
    static Pose WithLeft(Pose p, bool right, Vector3 hand, Vector3 elbow) { if (right) { p.lead = hand; p.leadElbow = elbow; } else { p.rear = hand; p.rearElbow = elbow; } return p; }
    static Pose But(Pose p, System.Action<Pose> more) { var q = Pose.Mix(p, p, 0); more(q); return q; }
    static float S(float a, float b, float t) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, t));

    // ---------------------------------------------------------------- standing

    public static readonly Two
        /// <summary>The guard: both hands on the grip before her, the point low towards the enemy's knee, the long grip past her side, the feet close.</summary>
        Stance = new(
            W(Left.Grip, H(-.01f, .94f), 1, 58, 1, 54, P(.42f, -.54f, .48f), P(-.1f, -1, -.4f), P(.90f, -.34f, -.12f), .23f, -.20f),
            E(Left.Grip, H(-.01f, .94f), 1, 42, 1, 40, P(.54f, -.52f, .24f), P(-.4f, -1, .5f), P(.90f, -.34f, -.12f), .23f, -.20f)),
        Low = new(
            But(Stance.west, p => { p.hip.y = .925f; p.chest = 3; p.lead.y -= .02f; p.rearHeel = 8; }),
            But(Stance.east, p => { p.hip.y = .925f; p.chest = 3; p.rear.y -= .02f; p.rearHeel = 8; })),
        /// <summary>Her skill: the point set down before her, then the blade level at the height of her shoulder as long as it lasts.</summary>
        Sets = new(
            W(Left.Grip, H(-.01f, .95f), -1, 66, -2, 62, P(.52f, -.56f, .46f), P(-.2f, -.7f, -.7f), P(.80f, -.60f, -.08f), .17f, -.15f, 3),
            E(Left.Grip, H(-.01f, .95f), -1, 46, -2, 46, P(.62f, -.56f, .22f), P(-.2f, -.7f, .7f), P(.80f, -.60f, -.08f), .17f, -.15f, 3)),
        Level = new(
            W(Left.Grip, H(-.04f, .86f), 0, 72, 0, 78, P(.20f, .02f, .52f), P(-.2f, -.7f, -.7f), P(1, -.02f, -.06f), .34f, -.30f, 8),
            E(Left.Grip, H(-.04f, .86f), 0, 56, 0, 56, P(.20f, .02f, .44f), P(-.5f, -.6f, .7f), P(1, -.02f, -.08f), .34f, -.30f, 8)),
        /// <summary>The blade upright across her: whatever comes slides off it. Near an enemy she stands like this between her blows, so her back is straight: a bent one reads as a lean to the side.</summary>
        Parries = new(
            W(Left.Grip, H(-.02f, .89f), 0, 56, 0, 54, P(.56f, -.16f, .26f), P(-.1f, -1, -.5f), P(.10f, .96f, .24f), .30f, -.34f, 12),
            E(Left.Grip, H(-.02f, .89f), 0, 40, 0, 38, P(.72f, -.12f, -.12f), P(-.2f, -1, .5f), P(.10f, .96f, -.16f), .30f, -.34f, 12)),
        /// <summary>Struck: the shoulders give, the blade stays between her and the enemy. Folded: a blow into the belly. Totters: she leans on the blade.</summary>
        Struck = new(
            W(Left.Grip, H(-.14f, .87f), -7, 60, -22, 62, P(.44f, -.22f, .44f), P(-.2f, -1, -.4f), P(.74f, .64f, .08f), .32f, -.36f, 8),
            E(Left.Grip, H(-.14f, .87f), -7, 42, -22, 44, P(.58f, -.20f, .20f), P(-.2f, -1, .5f), P(.74f, .64f, -.08f), .32f, -.36f, 8)),
        Folded = new(
            W(Left.Grip, H(-.17f, .79f), 14, 54, 34, 50, P(.50f, -.46f, .52f), P(-.3f, -.7f, -.6f), P(.90f, -.28f, -.14f), .30f, -.38f, 24),
            E(Left.Grip, H(-.17f, .79f), 14, 40, 34, 36, P(.62f, -.46f, .30f), P(-.3f, -.7f, .6f), P(.90f, -.28f, -.14f), .30f, -.38f, 24)),
        Totters = new(
            W(Left.Grip, H(-.06f, .82f), 6, 60, 18, 58, P(.56f, -.40f, .48f), P(-.1f, -.8f, -.6f), P(.70f, -.70f, -.10f), .30f, -.34f, 20),
            E(Left.Grip, H(-.06f, .82f), 6, 44, 18, 42, P(.68f, -.40f, .22f), P(-.1f, -.8f, .6f), P(.70f, -.70f, -.10f), .30f, -.34f, 20)),
        /// <summary>No cheer: the blade rests upright at her right shoulder, the left hand hangs still, one look to us.</summary>
        Won = new(
            WithLeft(W(Left.Free, H(-.01f, .965f), -1, 66, -2, 64, P(.16f, -.52f, -.30f), P(-.5f, -.7f, -.6f), P(-.22f, .96f, -.16f), .14f, -.13f, 3), false, P(.06f, -.90f, .26f), P(-.5f, -.5f, .6f)),
            WithLeft(E(Left.Free, H(-.01f, .965f), -1, 58, -2, 56, P(-.10f, -.52f, .40f), P(-.8f, -.6f, .4f), P(-.30f, .95f, .10f), .14f, -.13f, 3), true, P(.14f, -.90f, -.12f), P(-.2f, -.5f, -.8f)));

    // ---------------------------------------------------------------- blows

    // Each from a deep, still wind-up (coil) over the middle of the arc (way) to the hit, and on to where the weight of the blade ends (wide).
    public static readonly Hit
        /// <summary>From behind her right shoulder down and across: the blade is laid back beside her head, the hips turn under it, it ends low on her left.</summary>
        Right_ = new(
            new() { swing = -125, coil = W(Left.Grip, H(-.12f, .88f), -2, 38, -10, 28, P(-.06f, .36f, -.26f), P(-.6f, -.2f, -.8f), P(-.64f, .74f, -.22f), .28f, -.34f, 8),
                    way = W(Left.Grip, H(.04f, .84f), 4, 62, 2, 48, P(.56f, .34f, -.06f), P(.1f, -.7f, -.7f), P(.44f, .84f, -.32f), .42f, -.38f, 20),
                    hit = W(Left.Grip, H(.15f, .79f), 7, 74, 10, 78, P(.78f, -.28f, .30f), P(.1f, -1, -.3f), P(.93f, -.28f, -.16f), .52f, -.46f, 30),
                    wide = W(Left.Grip, H(.18f, .69f), 12, 80, 20, 84, P(.56f, -.50f, .50f), P(.2f, -.9f, -.2f), P(.56f, -.46f, .69f), .52f, -.46f, 34) },
            new() { swing = 125, coil = E(Left.Grip, H(-.12f, .88f), -2, 62, -10, 82, P(-.02f, .08f, .40f), P(-.8f, -.2f, .6f), P(-.66f, .74f, -.04f), .28f, -.34f, 8),
                    way = E(Left.Grip, H(.04f, .84f), 4, 32, 2, 40, P(.56f, .34f, .26f), P(-.1f, -.7f, .7f), P(.50f, .86f, -.04f), .42f, -.38f, 20),
                    hit = E(Left.Grip, H(.15f, .79f), 7, 18, 10, 2, P(.82f, -.28f, .06f), P(-.1f, -1, .5f), P(.93f, -.28f, -.20f), .52f, -.46f, 30),
                    wide = E(Left.Grip, H(.18f, .69f), 12, 8, 20, -14, P(.50f, -.60f, -.36f), P(0, -.9f, .5f), P(.40f, -.46f, -.79f), .52f, -.46f, 34) }),
        /// <summary>Back from low behind her left hip: a wide rising arc that ends high on her right.</summary>
        Left_ = new(
            new() { swing = 60, coil = W(Left.Grip, H(-.12f, .74f), 6, 82, 14, 94, P(-.06f, -.60f, .52f), P(.3f, -.8f, .1f), P(-.60f, -.06f, .80f), .34f, -.38f, 18),
                    way = W(Left.Grip, H(.04f, .78f), 5, 58, 8, 64, P(.44f, -.48f, .56f), P(.2f, -1, 0), P(.38f, -.20f, .90f), .46f, -.40f, 24),
                    hit = W(Left.Grip, H(.15f, .83f), 3, 38, 2, 28, P(.76f, -.02f, .10f), P(0, -1, -.5f), P(.93f, .16f, .20f), .54f, -.46f, 30),
                    wide = W(Left.Grip, H(.17f, .90f), -2, 30, -8, 10, P(.40f, .46f, -.36f), P(0, -.6f, -.9f), P(.14f, .80f, -.58f), .54f, -.46f, 30) },
            new() { swing = -60, coil = E(Left.Grip, H(-.12f, .74f), 6, 14, 14, -4, P(.20f, -.60f, -.62f), P(.1f, -.8f, .4f), P(-.60f, -.06f, -.80f), .34f, -.38f, 18),
                    way = E(Left.Grip, H(.04f, .78f), 5, 36, 8, 28, P(.58f, -.48f, -.46f), P(0, -1, .4f), P(.42f, -.20f, -.88f), .46f, -.40f, 24),
                    hit = E(Left.Grip, H(.15f, .83f), 3, 56, 2, 66, P(.86f, -.02f, .14f), P(-.2f, -1, .5f), P(.93f, .16f, -.20f), .54f, -.46f, 30),
                    wide = E(Left.Grip, H(.17f, .90f), -2, 64, -8, 84, P(.62f, .30f, .44f), P(-.2f, -.6f, .9f), P(-.04f, .96f, .20f), .54f, -.46f, 30) }),
        /// <summary>From above with both hands, straight down the middle; the blade is laid back over her head, the fists before her brow so that her face stays free, and she sinks under its weight.</summary>
        Down = new(
            new() { swing = 178, coil = W(Left.Grip, H(-.08f, .99f), -6, 54, -18, 54, P(.40f, .78f, -.06f), P(.5f, .1f, -.8f), P(-.86f, .50f, -.12f), .24f, -.32f, 20),
                    way = W(Left.Grip, H(.06f, .89f), 3, 56, 2, 54, P(.62f, .62f, .22f), P(.4f, -.5f, -.8f), P(.36f, .93f, -.06f), .44f, -.42f, 28),
                    hit = W(Left.Grip, H(.15f, .74f), 12, 58, 18, 56, P(.76f, -.34f, .40f), P(.1f, -.9f, -.5f), P(.95f, -.28f, -.12f), .54f, -.52f, 38),
                    wide = W(Left.Grip, H(.20f, .56f), 18, 60, 28, 60, P(.64f, -.56f, .46f), P(.1f, -.9f, -.5f), P(.86f, -.50f, -.12f), .54f, -.52f, 42) },
            new() { swing = 178, coil = E(Left.Grip, H(-.08f, .99f), -6, 46, -18, 46, P(.44f, .80f, .12f), P(.1f, .1f, .9f), P(-.86f, .50f, .06f), .24f, -.32f, 20),
                    way = E(Left.Grip, H(.06f, .89f), 3, 40, 2, 40, P(.66f, .62f, .10f), P(.2f, -.5f, .8f), P(.36f, .93f, -.16f), .44f, -.42f, 28),
                    hit = E(Left.Grip, H(.15f, .74f), 12, 36, 18, 34, P(.84f, -.34f, .14f), P(-.1f, -.9f, .6f), P(.95f, -.28f, -.14f), .54f, -.52f, 38),
                    wide = E(Left.Grip, H(.20f, .56f), 18, 34, 28, 30, P(.72f, -.56f, .20f), P(-.1f, -.9f, .6f), P(.86f, -.50f, -.14f), .54f, -.52f, 42) }),
        /// <summary>The thrust: the sword drawn back level beside her hip, then one line from the back heel to the point. Facing right her left shoulder is the nearer one to the enemy: there the left hand aims ahead along the blade and is pulled back as the point goes in.</summary>
        Thrusts = new(
            new() { coil = W(Left.Grip, H(-.22f, .72f), 2, 66, 6, 72, P(-.34f, -.42f, .50f), P(-1, -.2f, .1f), P(1, -.02f, -.06f), .30f, -.44f, 14),
                    hit = W(Left.Grip, H(.22f, .74f), 9, 78, 13, 90, P(.94f, .02f, .24f), P(0, -1, -.3f), P(1, 0, -.10f), .66f, -.60f, 40),
                    wide = W(Left.Grip, H(.28f, .64f), 12, 82, 18, 98, P(.86f, -.14f, .30f), P(0, -1, -.3f), P(.97f, -.20f, -.12f), .66f, -.60f, 44) },
            new() { coil = WithLeft(E(Left.Free, H(-.22f, .72f), 2, 56, 6, 74, P(-.34f, -.40f, .42f), P(-1, .1f, .4f), P(1, -.02f, -.05f), .30f, -.44f, 14), true, P(.78f, -.12f, .10f), P(0, -1, -.4f)),
                    way = But(WithLeft(E(Left.Free, H(.08f, .80f), 5, 38, 7, 34, P(.42f, -.14f, .20f), P(-.6f, -.7f, .5f), P(1, .01f, -.06f), .20f, .10f, 26), true, P(.16f, -.56f, -.10f), P(-.5f, -.8f, -.4f)), p => p.rearFoot.y = .08f),
                    hit = But(WithLeft(E(Left.Free, H(.22f, .74f), 7, 24, 10, 6, P(1, .04f, .06f), P(-.1f, -1, .4f), P(1, 0, -.10f), -.54f, .66f, 0), true, P(-.52f, -.48f, -.36f), P(-.5f, -.6f, -.6f)), p => { p.leadHeel = 38; p.leadKnee = P(.5f, 0, -.8f); p.rearKnee = P(1, 0, .1f); }),
                    wide = But(WithLeft(E(Left.Free, H(.28f, .64f), 11, 18, 16, -4, P(.92f, -.14f, .06f), P(-.1f, -1, .4f), P(.97f, -.20f, -.12f), -.54f, .66f, 0), true, P(-.60f, -.34f, -.40f), P(-.5f, -.6f, -.6f)), p => { p.leadHeel = 42; p.leadKnee = P(.5f, 0, -.8f); p.rearKnee = P(1, 0, .1f); }) }),
        /// <summary>The cut her parries have gathered: crouched with the blade laid back over her right shoulder, then once flat round her with stretched arms, as far as it will go.</summary>
        Drawn = new(
            new() { swing = -90, coil = W(Left.Grip, H(-.16f, .68f), 8, 32, 14, 20, P(.24f, .10f, -.16f), P(.2f, -1, -.6f), P(-.86f, .46f, -.22f), .36f, -.44f, 26),
                    way = W(Left.Grip, H(.06f, .73f), 7, 56, 10, 44, P(.52f, -.02f, -.44f), P(.2f, -.8f, -.7f), P(.10f, .10f, -.99f), .52f, -.50f, 34),
                    hit = W(Left.Grip, H(.20f, .73f), 5, 72, 7, 66, P(.80f, -.06f, .34f), P(0, -1, -.5f), P(.96f, -.02f, -.24f), .66f, -.60f, 42),
                    wide = W(Left.Grip, H(.20f, .68f), 6, 88, 8, 98, P(.34f, -.20f, .76f), P(.4f, -1, 0), P(-.34f, .06f, .94f), .66f, -.60f, 44) },
            new() { swing = 90, coil = E(Left.Grip, H(-.16f, .68f), 8, 74, 14, 96, P(.06f, -.10f, .40f), P(-.3f, -1, .5f), P(-.86f, .48f, .02f), .36f, -.44f, 26),
                    way = E(Left.Grip, H(.06f, .73f), 7, 46, 10, 48, P(.74f, -.02f, .50f), P(0, -.9f, .6f), P(.12f, .10f, .98f), .52f, -.50f, 34),
                    hit = E(Left.Grip, H(.20f, .73f), 5, 20, 7, 4, P(.96f, -.04f, .02f), P(-.1f, -1, .5f), P(.96f, -.02f, -.24f), .66f, -.60f, 42),
                    wide = E(Left.Grip, H(.20f, .68f), 6, 6, 8, -22, P(.58f, -.24f, -.62f), P(.2f, -1, .3f), P(-.24f, .06f, -.97f), .66f, -.60f, 44) }),
        /// <summary>Into a new target: low, the blade back beside her left hip, one cut in passing.</summary>
        Passes = new(
            new() { swing = 70, coil = W(Left.Grip, H(-.06f, .64f), 16, 74, 28, 84, P(-.04f, -.58f, .58f), P(-.2f, -.7f, .3f), P(-.84f, -.10f, .54f), .32f, -.42f, 34),
                    way = Airs(W(Left.Grip, H(.06f, .92f), 4, 58, 8, 64, P(.44f, -.34f, .58f), P(.1f, -.9f, 0), P(.20f, -.06f, .98f), 0, 0), P(.24f, -.56f, -.05f), P(-.52f, -.50f, .10f), 40),
                    hit = Airs(W(Left.Grip, H(.12f, .86f), 6, 44, 8, 34, P(.82f, -.02f, .08f), P(0, -1, -.4f), P(.95f, .04f, .18f), 0, 0), P(.40f, -.64f, -.05f), P(-.44f, -.62f, .10f), 26),
                    back = W(Left.Grip, H(.10f, .70f), 8, 36, 12, 20, P(.70f, -.14f, -.34f), P(-.1f, -1, -.4f), P(.60f, .16f, -.78f), .48f, -.46f, 34) },
            new() { swing = -70, coil = E(Left.Grip, H(-.06f, .64f), 16, 20, 28, 4, P(.26f, -.58f, -.60f), P(-.1f, -.7f, .6f), P(-.84f, -.10f, -.50f), .32f, -.42f, 34),
                    way = Airs(E(Left.Grip, H(.06f, .92f), 4, 36, 8, 28, P(.58f, -.36f, -.48f), P(-.1f, -.9f, .5f), P(.24f, -.06f, -.97f), 0, 0), P(.24f, -.56f, -.05f), P(-.52f, -.50f, .10f), 40),
                    hit = Airs(E(Left.Grip, H(.12f, .86f), 6, 52, 8, 60, P(.90f, .0f, .16f), P(-.1f, -1, .5f), P(.95f, .04f, -.18f), 0, 0), P(.40f, -.64f, -.05f), P(-.44f, -.62f, .10f), 26),
                    back = E(Left.Grip, H(.10f, .70f), 8, 58, 12, 74, P(.62f, -.12f, .54f), P(-.3f, -1, .5f), P(.52f, .18f, .83f), .48f, -.46f, 34) }),
        /// <summary>Out of the parry: down and across, a short way with the whole weight behind it.</summary>
        Answer = new(
            new() { swing = 160, coil = Parries.west, hit = W(Left.Grip, H(.12f, .80f), 9, 66, 14, 68, P(.76f, -.34f, .38f), P(.1f, -1, -.3f), P(.92f, -.34f, -.16f), .46f, -.44f, 28) },
            new() { swing = 160, coil = Parries.east, hit = E(Left.Grip, H(.12f, .80f), 9, 24, 14, 12, P(.84f, -.34f, .08f), P(-.1f, -1, .5f), P(.92f, -.34f, -.18f), .46f, -.44f, 28) });
    static Pose Airs(Pose p, Vector3 lead, Vector3 rear, float heel) { p.leadFoot = lead; p.rearFoot = rear; p.leadFree = p.rearFree = 1; p.leadHeel = heel; p.rearHeel = heel + 14; p.leadKnee = P(1, .3f, .2f); p.rearKnee = P(1, -.1f, .4f); return p; }

    /// <summary>Which of them a blow is. Attack 1 and attack 2 use the same names for different cuts (Cuts1 and Cuts2, Hero.cs).</summary>
    public static Hit For(in Fighter.Strike s, bool second) => s.name switch { "hit9" => s.far == Hero.DrawnFar ? Drawn : second ? Down : Right_, "hit2" => Left_, "hit8" => Down, "hit1" => Thrusts, "hit3" => Passes, _ => Right_ };

    // ---------------------------------------------------------------- on the way

    /// <summary>The dash: low and flat, both hands at her right hip, the blade straight behind her.</summary>
    static readonly Two Crouch = new(
        W(Left.Grip, H(-.06f, .66f), 16, 44, 28, 38, P(-.22f, -.60f, -.34f), P(-.7f, -.3f, -.6f), P(-.94f, .02f, -.26f), .32f, -.42f, 34),
        E(Left.Grip, H(-.06f, .66f), 16, 52, 28, 56, P(-.24f, -.60f, .44f), P(-.8f, -.3f, .4f), P(-.96f, .02f, .12f), .32f, -.42f, 34));
    public static readonly Two Dash = new(
        But(W(Left.Grip, H(.10f, .70f), 28, 44, 40, 40, P(-.28f, -.56f, -.34f), P(-.6f, .1f, -.7f), P(-.95f, .08f, -.24f), .46f, -.62f, 52), p => { p.leadFoot.y = .14f; p.rearFoot.y = .22f; p.leadHeel = -10; }),
        But(E(Left.Grip, H(.10f, .70f), 28, 52, 40, 54, P(-.30f, -.56f, .44f), P(-.7f, .1f, .5f), P(-.96f, .08f, .12f), .46f, -.62f, 52), p => { p.leadFoot.y = .14f; p.rearFoot.y = .22f; p.leadHeel = -10; }));

    /// <summary>The way to a blow, each share 0 to 1 and more: down, off, and into the coil of the blow.</summary>
    public static Pose Darts(Pose from, bool right, float down, float off, float brakes, Pose coil)
    {
        var low = Crouch.At(right); var flat = Dash.At(right); return down < 1 ? Pose.Mix(from, low, S(0, 1, down)) : brakes <= 0 ? Pose.Mix(low, flat, S(0, 1, off)) : Pose.Mix(flat, But(coil, p => { p.hip.x = -.06f; p.leadFoot = P(.30f, 0, -.05f); p.leadHeel = -6; }), S(0, 1, brakes));
    }

    /// <summary>In a step aside: both hands on the grip, the blade low and on the enemy.</summary>
    public static Pose Slips(Pose dodge, bool right)
    {
        var p = Pose.Mix(dodge, dodge, 0); var guard = Stance.At(right); if (right) { p.rear = guard.rear; p.rearElbow = guard.rearElbow; } else { p.lead = guard.lead; p.leadElbow = guard.leadElbow; }
        p.staff = P(1, -.14f, -.12f).normalized; p.aim = p.both = 1; p.hold = p.sheath = 0; return p;
    }

    /// <summary>Over a run: both hands at her right hip and the blade trailing low behind her, clear of face and floor. Over a walk: the right hand alone lets it trail, the left arm swings.</summary>
    public static Pose Carried(Pose run, bool right, float walks)
    {
        var p = Pose.Mix(run, run, 0); ref var hand = ref right ? ref p.rear : ref p.lead; ref var elbow = ref right ? ref p.rearElbow : ref p.leadElbow; float side = right ? 1 : -1, swing = hand.x;
        var trail = P(-.20f, -.66f, right ? .46f : -.36f) + P(.04f, .02f) * swing; var beside = P(-.02f, -.80f, .40f * side) + P(.08f, .02f) * swing; hand = Vector3.Lerp(trail, beside, walks); elbow = Vector3.Lerp(P(-.9f, -.2f, .6f * side), P(-.8f, -.2f, .5f * side), walks);
        p.staff = Vector3.Slerp(P(-.94f, -.10f, .24f * side).normalized, P(-.84f, -.44f, .24f * side).normalized, walks); p.aim = 1; p.both = 1 - walks; p.hold = p.sheath = 0; return p;
    }

    // ---------------------------------------------------------------- her moments (HeroBlade.cs)

    static readonly Two
        /// <summary>The ultimate: she stands up tall and lifts the blade upright before her, then she sinks over her right hip, the blade goes back behind her, and she is still.</summary>
        Lifts = new(
            W(Left.Grip, H(-.03f, .97f), -3, 58, -6, 56, P(.54f, -.12f, .12f), P(0, -.9f, -.5f), P(-.06f, .97f, -.24f), .20f, -.22f, 6),
            E(Left.Grip, H(-.03f, .97f), -3, 46, -6, 44, P(.54f, -.10f, .14f), P(-.1f, -.9f, .6f), P(-.06f, 1, .04f), .20f, -.22f, 6)),
        Waits = new(
            W(Left.Grip, H(-.16f, .60f), 8, 24, 12, 12, P(.06f, -.40f, -.14f), P(-.7f, -.3f, -.6f), P(-.95f, .06f, -.26f), .40f, -.50f, 30),
            E(Left.Grip, H(-.16f, .60f), 12, 72, 22, 90, P(-.10f, -.56f, .44f), P(-.8f, -.3f, .4f), P(-.98f, .06f, .10f), .40f, -.50f, 30)),
        /// <summary>Half round, through the whole line with stretched arms, and on until the blade is behind her other side.</summary>
        Half_ = new(
            W(Left.Grip, H(.04f, .66f), 8, 56, 12, 46, P(.50f, -.22f, -.46f), P(.2f, -.8f, -.7f), P(.16f, .02f, -.98f), .58f, -.58f, 40),
            E(Left.Grip, H(.04f, .66f), 8, 46, 12, 48, P(.72f, -.22f, .50f), P(0, -.9f, .6f), P(.16f, .02f, .98f), .58f, -.58f, 40)),
        Through = new(
            W(Left.Grip, H(.22f, .68f), 5, 74, 6, 68, P(.80f, .02f, .34f), P(0, -1, -.5f), P(.96f, .08f, -.24f), .72f, -.66f, 46),
            E(Left.Grip, H(.22f, .68f), 5, 18, 6, 0, P(.96f, .06f, .02f), P(-.1f, -1, .5f), P(.96f, .08f, -.24f), .72f, -.66f, 46)),
        Beyond = new(
            W(Left.Grip, H(.22f, .62f), 6, 90, 6, 100, P(.34f, -.14f, .76f), P(.4f, -1, 0), P(-.48f, .22f, .85f), .72f, -.66f, 48),
            E(Left.Grip, H(.22f, .62f), 6, 4, 6, -26, P(.58f, -.18f, -.62f), P(.2f, -1, .3f), P(-.36f, .22f, -.90f), .72f, -.66f, 48));

    /// <summary>The parry, t seconds after the blow was turned aside.</summary>
    public static Pose Turns(Pose from, bool right, float t) => t < .20f ? Pose.Mix(from, Parries.At(right), S(-.01f, .045f, t)) : Pose.Mix(Parries.At(right), Stance.At(right), S(.20f, .42f, t));
    /// <summary>The cut back; it lands at once.</summary>
    public static Pose Answers(Pose from, bool right, float t) { var hit = Answer.At(right).hit; return t < .18f ? Pose.Mix(from, hit, 1 - Mathf.Pow(1 - Mathf.Clamp01((t + .03f) / .06f), 2)) : Pose.Mix(hit, Stance.At(right), S(.18f, .40f, t)); }
    /// <summary>The skill: the point down, then up to her shoulder.</summary>
    public static Pose Calls(Pose from, bool right, float t) => t < .22f ? Pose.Mix(from, Sets.At(right), S(0, .15f, t)) : Pose.Mix(Sets.At(right), Level.At(right), S(.22f, .40f, t));
    /// <summary>The blade goes up and then back behind her hip, over so many seconds in all; the last quarter of it she does not move.</summary>
    public static Pose Gathers(Pose from, bool right, float t, float lasts) { float u = t / lasts; return u < .36f ? Pose.Mix(from, Lifts.At(right), S(0, .34f, u)) : Pose.Mix(Lifts.At(right), Waits.At(right), S(.36f, .76f, u)); }
    /// <summary>The cut through the line, past it, then up into the guard.</summary>
    public static Pose Severs(Pose from, bool right, float t, float stands)
    {
        const float half = .045f, hit = .09f, on = .30f; var cut = Through.At(right); var far = Beyond.At(right);
        return t < half ? Pose.Mix(from, Half_.At(right), t / half) : t < hit ? Pose.Mix(Half_.At(right), cut, (t - half) / (hit - half)) : t < on ? Pose.Mix(cut, far, 1 - Mathf.Pow(1 - (t - hit) / (on - hit), 2)) : Pose.Mix(far, Stance.At(right), S(on, stands, t));
    }
}
