using UnityEngine;

/// <summary>Amarante's own key poses: upright and sparing, a swordswoman who never winds up wide. The blade takes the shortest way, stops dead, and every move begins and ends in the same low guard.
/// The katana stays in her right hand whichever way she faces, so every pose stands here twice. Facing left (west) that hand leads; facing right (east) it is the one nearer to us. Counted as in Poses.cs: x to the enemy, y up, z to the viewer; "staff" is where the blade points.
/// both: the left fist holds the end of the grip; hold: the left hand rests on the scabbard; sheath: the blade is in it.</summary>
public static class AmaranteMoves
{
    static Vector2 H(float x, float y) => new(x, y);
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);

    /// <summary>The same pose for both sides.</summary>
    public readonly struct Two { public readonly Pose west, east; public Two(Pose west, Pose east) { this.west = west; this.east = east; } public Pose At(bool right) => right ? east : west; }
    public readonly struct Hit { public readonly Blow west, east; public Hit(Blow west, Blow east) { this.west = west; this.east = east; west.part = Blow.Part.LeadHand; east.part = Blow.Part.RearHand; } public Blow At(bool right) => right ? east : west; }

    /// <summary>What the left hand holds.</summary>
    enum Left { Grip, Scabbard }

    static Pose W(Left left, Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 blade, Vector3 elbow, Vector3 point, float front, float back, float heel = 6) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, lead = blade, leadElbow = elbow, rear = P(-.10f, -.80f, .20f), rearElbow = P(-.6f, -.6f, .5f), staff = point.normalized, aim = 1, both = left == Left.Grip ? 1 : 0, hold = left == Left.Scabbard ? 1 : 0,
        leadFoot = P(front, 0, -.05f), rearFoot = P(back, 0, .07f), rearHeel = heel, leadKnee = P(1, 0, .12f), rearKnee = P(.5f, 0, 1),
    };
    static Pose E(Left left, Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 blade, Vector3 elbow, Vector3 point, float front, float back, float heel = 6) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, rear = blade, rearElbow = elbow, lead = P(.10f, -.80f, -.10f), leadElbow = P(-.4f, -.8f, -.4f), staff = point.normalized, aim = 1, both = left == Left.Grip ? 1 : 0, hold = left == Left.Scabbard ? 1 : 0,
        leadFoot = P(front, 0, -.05f), rearFoot = P(back, 0, .07f), rearHeel = heel, leadKnee = P(1, 0, .12f), rearKnee = P(.5f, 0, 1),
    };
    static Pose But(Pose p, System.Action<Pose> more) { var q = Pose.Mix(p, p, 0); more(q); return q; }
    static float S(float a, float b, float t) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, t));

    // ---------------------------------------------------------------- standing

    public static readonly Two
        /// <summary>The guard: both hands on the grip before her, the point low towards the enemy's knee, the feet close.</summary>
        Stance = new(
            W(Left.Grip, H(-.01f, .94f), 1, 58, 1, 52, P(.36f, -.62f, .20f), P(-.3f, -1, -.4f), P(.90f, -.36f, .06f), .23f, -.20f),
            E(Left.Grip, H(-.01f, .94f), 1, 38, 1, 32, P(.56f, -.56f, -.24f), P(-.3f, -1, .5f), P(.90f, -.36f, -.04f), .23f, -.20f)),
        Low = new(
            But(Stance.west, p => { p.hip.y = .925f; p.chest = 3; p.lead.y -= .02f; p.rearHeel = 8; }),
            But(Stance.east, p => { p.hip.y = .925f; p.chest = 3; p.rear.y -= .02f; p.rearHeel = 8; })),
        /// <summary>Her skill: the point set down before her, then the blade level at the height of her shoulder as long as it lasts.</summary>
        Sets = new(
            W(Left.Grip, H(-.01f, .95f), -1, 66, -2, 62, P(.40f, -.36f, .26f), P(-.2f, -.7f, -.7f), P(.10f, -1, .04f), .17f, -.15f, 3),
            E(Left.Grip, H(-.01f, .95f), -1, 46, -2, 44, P(.56f, -.32f, -.12f), P(-.2f, -.7f, .7f), P(.10f, -1, .02f), .17f, -.15f, 3)),
        Level = new(
            W(Left.Grip, H(-.04f, .86f), 0, 72, 0, 78, P(.16f, .10f, .34f), P(-.2f, -.7f, -.7f), P(1, -.02f, .02f), .34f, -.30f, 8),
            E(Left.Grip, H(-.04f, .86f), 0, 56, 0, 62, P(-.02f, .06f, .30f), P(-.5f, -.6f, .7f), P(1, -.02f, -.06f), .34f, -.30f, 8)),
        /// <summary>The blade upright across her: whatever comes slides off it.</summary>
        Parries = new(
            W(Left.Grip, H(-.08f, .88f), -3, 56, -4, 50, P(.50f, -.20f, .22f), P(-.1f, -1, -.5f), P(.10f, .96f, .24f), .30f, -.34f, 12),
            E(Left.Grip, H(-.08f, .88f), -3, 40, -4, 36, P(.66f, -.16f, -.20f), P(-.2f, -1, .5f), P(.10f, .96f, -.16f), .30f, -.34f, 12)),
        /// <summary>Struck: the shoulders give, the blade stays between her and the enemy. Folded: a blow into the belly. Totters: she leans on the blade.</summary>
        Struck = new(
            W(Left.Grip, H(-.14f, .87f), -7, 60, -22, 62, P(.42f, -.18f, .16f), P(-.2f, -1, -.4f), P(.74f, .64f, .08f), .32f, -.36f, 8),
            E(Left.Grip, H(-.14f, .87f), -7, 42, -22, 44, P(.54f, -.16f, -.12f), P(-.2f, -1, .5f), P(.74f, .64f, 0), .32f, -.36f, 8)),
        Folded = new(
            W(Left.Grip, H(-.17f, .79f), 14, 54, 34, 50, P(.44f, -.52f, .16f), P(-.3f, -.7f, -.6f), P(.90f, -.28f, .10f), .30f, -.38f, 24),
            E(Left.Grip, H(-.17f, .79f), 14, 40, 34, 36, P(.56f, -.50f, -.14f), P(-.3f, -.7f, .6f), P(.90f, -.28f, -.04f), .30f, -.38f, 24)),
        Totters = new(
            W(Left.Grip, H(-.06f, .82f), 6, 60, 18, 58, P(.52f, -.46f, .18f), P(-.1f, -.8f, -.6f), P(.24f, -1, .06f), .30f, -.34f, 20),
            E(Left.Grip, H(-.06f, .82f), 6, 44, 18, 42, P(.66f, -.44f, -.12f), P(-.1f, -.8f, .6f), P(.24f, -1, 0), .30f, -.34f, 20)),
        /// <summary>No cheer: the blade is home, both hands are still, one look to us.</summary>
        Won = new(
            But(W(Left.Scabbard, H(-.01f, .965f), -1, 70, -2, 72, P(.10f, -.74f, .36f), P(-.3f, -.8f, -.6f), P(-.6f, -.3f, .6f), .14f, -.13f, 3), p => p.sheath = 1),
            But(E(Left.Scabbard, H(-.01f, .965f), -1, 62, -2, 60, P(.44f, -.70f, .06f), P(-.2f, -.8f, .7f), P(-.6f, -.3f, -.4f), .14f, -.13f, 3), p => p.sheath = 1));

    // ---------------------------------------------------------------- blows

    public static readonly Hit
        /// <summary>From her right, flat and short: the wrist turns, the hips follow.</summary>
        Right_ = new(
            new() { swing = -100, coil = W(Left.Grip, H(-.07f, .88f), 0, 66, -1, 76, P(-.06f, -.06f, -.30f), P(-.8f, -.5f, -.5f), P(-.36f, .62f, -.70f), .28f, -.32f, 8),
                    way = W(Left.Grip, H(.06f, .85f), 3, 54, 4, 50, P(.66f, -.10f, -.22f), P(-.1f, -.9f, -.6f), P(.62f, .16f, -.78f), .42f, -.38f, 18),
                    hit = W(Left.Grip, H(.14f, .83f), 5, 44, 7, 28, P(.64f, -.30f, .28f), P(.1f, -1, -.2f), P(.84f, -.16f, .52f), .50f, -.44f, 26) },
            new() { swing = 100, coil = E(Left.Grip, H(-.07f, .88f), 0, 56, -1, 74, P(-.16f, -.04f, .38f), P(-.8f, -.4f, .5f), P(-.42f, .62f, .66f), .28f, -.32f, 8),
                    way = E(Left.Grip, H(.06f, .85f), 3, 34, 4, 28, P(.52f, -.10f, .34f), P(-.4f, -.8f, .6f), P(.62f, .14f, .78f), .42f, -.38f, 18),
                    hit = E(Left.Grip, H(.14f, .83f), 5, 20, 7, 2, P(.86f, -.28f, -.26f), P(-.1f, -1, .5f), P(.84f, -.16f, -.52f), .50f, -.44f, 26) }),
        /// <summary>Back from her left, a hand higher.</summary>
        Left_ = new(
            new() { swing = 80, coil = W(Left.Grip, H(-.03f, .86f), 4, 44, 6, 30, P(.16f, -.30f, .56f), P(.2f, -.9f, .1f), P(-.34f, .10f, .92f), .32f, -.34f, 14),
                    way = W(Left.Grip, H(.08f, .85f), 3, 56, 4, 54, P(.70f, -.18f, .40f), P(.1f, -1, -.2f), P(.66f, .10f, .74f), .44f, -.38f, 20),
                    hit = W(Left.Grip, H(.15f, .84f), 3, 54, 3, 46, P(.68f, -.06f, .08f), P(0, -1, -.4f), P(.88f, .08f, -.46f), .52f, -.44f, 28) },
            new() { swing = -80, coil = E(Left.Grip, H(-.03f, .86f), 4, 26, 6, 6, P(.44f, -.34f, -.56f), P(0, -.9f, .6f), P(-.20f, .10f, -.96f), .32f, -.34f, 14),
                    way = E(Left.Grip, H(.08f, .85f), 3, 36, 4, 32, P(.74f, -.20f, -.30f), P(-.1f, -1, .5f), P(.70f, .10f, -.70f), .44f, -.38f, 20),
                    hit = E(Left.Grip, H(.15f, .84f), 3, 48, 3, 56, P(.84f, .02f, .26f), P(-.2f, -1, .5f), P(.88f, .08f, .46f), .52f, -.44f, 28) }),
        /// <summary>From above with both hands, straight down the middle, and it stops at the height of the belt.</summary>
        Down = new(
            new() { swing = 178, coil = W(Left.Grip, H(-.06f, .93f), -4, 60, -8, 58, P(.22f, .86f, .10f), P(.5f, .1f, -.8f), P(-.52f, .82f, .06f), .24f, -.32f, 14),
                    way = W(Left.Grip, H(.06f, .87f), 3, 58, 4, 56, P(.66f, .56f, .10f), P(.4f, -.5f, -.8f), P(.54f, .84f, .04f), .44f, -.42f, 26),
                    hit = W(Left.Grip, H(.15f, .75f), 12, 56, 18, 54, P(.76f, -.34f, .14f), P(.1f, -.9f, -.5f), P(.96f, -.20f, .04f), .54f, -.52f, 38) },
            new() { swing = 178, coil = E(Left.Grip, H(-.06f, .93f), -4, 42, -8, 40, P(.12f, .90f, .02f), P(.1f, .1f, .9f), P(-.52f, .82f, -.02f), .24f, -.32f, 14),
                    way = E(Left.Grip, H(.06f, .87f), 3, 38, 4, 36, P(.68f, .58f, -.12f), P(.2f, -.5f, .8f), P(.54f, .84f, -.02f), .44f, -.42f, 26),
                    hit = E(Left.Grip, H(.15f, .75f), 12, 36, 18, 32, P(.84f, -.34f, -.20f), P(-.1f, -.9f, .6f), P(.96f, -.20f, -.03f), .54f, -.52f, 38) }),
        /// <summary>The thrust: one line from the back heel to the point, the left hand stays at the scabbard.</summary>
        Thrusts = new(
            new() { coil = W(Left.Scabbard, H(-.13f, .83f), 0, 60, 1, 50, P(.10f, -.16f, .10f), P(-1, -.2f, -.3f), P(1, .02f, .02f), .30f, -.40f, 12),
                    hit = W(Left.Scabbard, H(.22f, .74f), 9, 76, 13, 90, P(1, .06f, .02f), P(0, -1, -.3f), P(1, 0, 0), .66f, -.60f, 40) },
            new() { coil = E(Left.Scabbard, H(-.13f, .83f), 0, 56, 1, 64, P(-.26f, -.20f, .26f), P(-1, .0f, .4f), P(1, .04f, -.05f), .30f, -.40f, 12),
                    way = But(E(Left.Scabbard, H(.08f, .80f), 5, 38, 7, 34, P(.42f, -.12f, .14f), P(-.6f, -.7f, .5f), P(1, .03f, -.03f), .20f, .10f, 26), p => p.rearFoot.y = .08f),
                    hit = But(E(Left.Scabbard, H(.22f, .74f), 7, 24, 10, 6, P(1, .06f, -.06f), P(-.1f, -1, .4f), P(1, 0, 0), -.54f, .66f, 0), p => { p.leadHeel = 38; p.leadKnee = P(.5f, 0, -.8f); p.rearKnee = P(1, 0, .1f); }) }),
        /// <summary>The drawn cut: out of the scabbard, one long flat line.</summary>
        Drawn = new(
            new() { swing = 90, coil = But(W(Left.Scabbard, H(-.08f, .72f), 10, 46, 20, 34, P(.10f, -.62f, .44f), P(.1f, -.6f, -.4f), P(-.8f, -.3f, .5f), .36f, -.42f, 24), p => p.sheath = 1),
                    way = W(Left.Scabbard, H(.08f, .74f), 8, 58, 14, 56, P(.70f, -.24f, .34f), P(.1f, -.9f, -.2f), P(.52f, -.02f, .86f), .52f, -.50f, 34),
                    hit = W(Left.Scabbard, H(.20f, .74f), 5, 74, 7, 92, P(.94f, .02f, -.22f), P(0, -1, -.5f), P(.90f, .08f, -.42f), .66f, -.60f, 42) },
            new() { swing = -90, coil = But(E(Left.Scabbard, H(-.08f, .72f), 10, 34, 20, 16, P(.44f, -.60f, -.30f), P(-.1f, -.6f, .8f), P(-.8f, -.3f, -.5f), .36f, -.42f, 24), p => p.sheath = 1),
                    way = E(Left.Scabbard, H(.08f, .74f), 8, 38, 14, 32, P(.76f, -.24f, -.26f), P(-.1f, -.9f, .5f), P(.56f, -.02f, -.82f), .52f, -.50f, 34),
                    hit = E(Left.Scabbard, H(.20f, .74f), 5, 52, 7, 62, P(.90f, .02f, .34f), P(-.1f, -1, .5f), P(.88f, .08f, .46f), .66f, -.60f, 42) }),
        /// <summary>Into a new target: low, the blade back beside the scabbard, one cut in passing.</summary>
        Passes = new(
            new() { swing = 70, coil = W(Left.Grip, H(-.06f, .64f), 16, 48, 28, 36, P(-.04f, -.62f, .52f), P(-.2f, -.7f, .3f), P(-.86f, -.10f, .50f), .32f, -.42f, 34),
                    way = Airs(W(Left.Grip, H(.06f, .92f), 4, 52, 8, 44, P(.40f, -.36f, .52f), P(.1f, -.9f, 0), P(-.10f, -.06f, 1), 0, 0), P(.24f, -.56f, -.05f), P(-.52f, -.50f, .10f), 40),
                    hit = Airs(W(Left.Scabbard, H(.12f, .86f), 6, 72, 8, 86, P(.92f, .02f, -.20f), P(0, -1, -.4f), P(.90f, .02f, -.44f), 0, 0), P(.40f, -.64f, -.05f), P(-.44f, -.62f, .10f), 26),
                    back = W(Left.Scabbard, H(.10f, .70f), 8, 70, 12, 80, P(.80f, -.20f, -.40f), P(-.1f, -1, -.4f), P(.74f, -.06f, -.66f), .48f, -.46f, 34) },
            new() { swing = -70, coil = E(Left.Grip, H(-.06f, .64f), 16, 34, 28, 16, P(.26f, -.66f, -.44f), P(-.3f, -.7f, .7f), P(-.86f, -.10f, -.50f), .32f, -.42f, 34),
                    way = Airs(E(Left.Grip, H(.06f, .92f), 4, 32, 8, 18, P(.56f, -.38f, -.44f), P(-.1f, -.9f, .5f), P(0, -.06f, -1), 0, 0), P(.24f, -.56f, -.05f), P(-.52f, -.50f, .10f), 40),
                    hit = Airs(E(Left.Scabbard, H(.12f, .86f), 6, 50, 8, 60, P(.88f, .02f, .36f), P(-.1f, -1, .5f), P(.88f, .02f, .48f), 0, 0), P(.40f, -.64f, -.05f), P(-.44f, -.62f, .10f), 26),
                    back = E(Left.Scabbard, H(.10f, .70f), 8, 52, 12, 62, P(.66f, -.20f, .54f), P(-.3f, -1, .5f), P(.70f, -.06f, .70f), .48f, -.46f, 34) }),
        /// <summary>Out of the parry: down and across, a hand's breadth of way.</summary>
        Answer = new(
            new() { swing = 160, coil = Parries.west, hit = W(Left.Grip, H(.10f, .84f), 7, 50, 11, 42, P(.78f, -.38f, .28f), P(.1f, -1, -.3f), P(.88f, -.30f, .36f), .44f, -.42f, 24) },
            new() { swing = 160, coil = Parries.east, hit = E(Left.Grip, H(.10f, .84f), 7, 28, 11, 16, P(.86f, -.36f, -.26f), P(-.1f, -1, .5f), P(.88f, -.30f, -.36f), .44f, -.42f, 24) });
    static Pose Airs(Pose p, Vector3 lead, Vector3 rear, float heel) { p.leadFoot = lead; p.rearFoot = rear; p.leadFree = p.rearFree = 1; p.leadHeel = heel; p.rearHeel = heel + 14; p.leadKnee = P(1, .3f, .2f); p.rearKnee = P(1, -.1f, .4f); return p; }

    /// <summary>Her own wind-up and follow-through (owner, 30 December 2026): she sinks into a long still draw, and after the cut the blade runs on to its end and stays there, low and straight-backed, before it comes home. The hit itself is as before.</summary>
    static AmaranteMoves()
    {
        foreach (var right in new[] { false, true })
        {
            float z = right ? -1 : 1;
            // Sword stances of their own: beside her ear, low behind her, high over her head, level at her eye.
            Wind(Right_.At(right), right, H(-.10f, .92f), -10, right ? P(-.14f, .34f, .34f) : P(-.04f, .34f, -.28f), P(-.30f, .95f, .10f * z));
            Wind(Left_.At(right), right, H(-.12f, .74f), 18, right ? P(.10f, -.50f, -.52f) : P(-.02f, -.50f, .54f), P(-.84f, -.30f, -.46f * z));
            Wind(Down.At(right), right, H(-.08f, .99f), -20, right ? P(.04f, .94f, .04f) : P(.14f, .90f, .10f), P(-.86f, .50f, 0));
            Wind(Thrusts.At(right), right, H(-.22f, .72f), 6, right ? P(-.22f, .28f, .28f) : P(.06f, .28f, .12f), P(1, -.06f, -.04f * z));
            Follow(Right_.At(right), right, H(.18f, .72f), 16, P(.34f, -.42f, .62f * z), P(.10f, -.22f, .97f * z));
            Follow(Left_.At(right), right, H(.17f, .90f), -8, P(.38f, .40f, -.46f * z), P(.04f, .62f, -.78f * z));
            Follow(Down.At(right), right, H(.20f, .56f), 30, P(.62f, -.68f, .14f * z), P(.66f, -.75f, .04f * z));
            Follow(Thrusts.At(right), right, H(.30f, .62f), 18, P(.72f, -.24f, .48f * z), P(.74f, -.28f, .60f * z));
        }
    }
    static void Wind(Blow b, bool right, Vector2 hip, float chest, Vector3 hand, Vector3 point) { var p = b.coil; p.hip = hip; p.chest = chest; p.staff = point.normalized; if (right) p.rear = hand; else p.lead = hand; }
    static void Follow(Blow b, bool right, Vector2 hip, float chest, Vector3 hand, Vector3 point) => b.wide = But(b.hit, p => { p.hip = hip; p.chest = chest; p.pelvis += chest * .3f; p.staff = point.normalized; if (right) p.rear = hand; else p.lead = hand; });

    /// <summary>Which of them a blow is. Attack 1 and attack 2 use the same names for different cuts (Cuts1 and Cuts2, Hero.cs).</summary>
    public static Hit For(in Fighter.Strike s, bool second) => s.name switch { "hit9" => s.far == Hero.DrawnFar ? Drawn : second ? Down : Right_, "hit2" => Left_, "hit8" => Down, "hit1" => Thrusts, "hit3" => Passes, _ => Right_ };

    // ---------------------------------------------------------------- on the way

    /// <summary>The dash: low and flat, the blade straight behind her, the left hand at the scabbard.</summary>
    static readonly Two Crouch = new(
        W(Left.Scabbard, H(-.06f, .66f), 16, 56, 28, 54, P(-.30f, -.62f, -.24f), P(-.7f, -.1f, -.6f), P(-.92f, .02f, -.24f), .32f, -.42f, 34),
        E(Left.Scabbard, H(-.06f, .66f), 16, 46, 28, 44, P(-.36f, -.62f, .34f), P(-.7f, -.1f, .6f), P(-.92f, .02f, .26f), .32f, -.42f, 34));
    public static readonly Two Dash = new(
        But(W(Left.Scabbard, H(.10f, .70f), 28, 60, 40, 60, P(-.52f, -.52f, -.16f), P(-.6f, .3f, -.6f), P(-.94f, .02f, -.10f), .46f, -.62f, 52), p => { p.leadFoot.y = .14f; p.rearFoot.y = .22f; p.leadHeel = -10; }),
        But(E(Left.Scabbard, H(.10f, .70f), 28, 46, 40, 44, P(-.56f, -.50f, .30f), P(-.6f, .3f, .6f), P(-.94f, .02f, .20f), .46f, -.62f, 52), p => { p.leadFoot.y = .14f; p.rearFoot.y = .22f; p.leadHeel = -10; }));

    /// <summary>The way to a blow, each share 0 to 1 and more: down, off, and into the coil of the blow.</summary>
    public static Pose Darts(Pose from, bool right, float down, float off, float brakes, Pose coil)
    {
        var low = Crouch.At(right); var flat = Dash.At(right); return down < 1 ? Pose.Mix(from, low, S(0, 1, down)) : brakes <= 0 ? Pose.Mix(low, flat, S(0, 1, off)) : Pose.Mix(flat, But(coil, p => { p.hip.x = -.06f; p.leadFoot = P(.30f, 0, -.05f); p.leadHeel = -6; }), S(0, 1, brakes));
    }

    /// <summary>In a step aside: the blade low and on the enemy, the left hand at the scabbard.</summary>
    public static Pose Slips(Pose dodge, bool right)
    {
        var p = Pose.Mix(dodge, dodge, 0); float side = right ? 1 : -1; var hand = P(.50f, -.46f, .20f * side); var elbow = P(-.4f, -1, .5f * side); if (right) { p.rear = hand; p.rearElbow = elbow; } else { p.lead = hand; p.leadElbow = elbow; }
        p.staff = P(1, -.10f, .06f * side).normalized; p.aim = p.hold = 1; p.both = p.sheath = 0; return p;
    }

    /// <summary>Over a walk or a run: the blade low behind her, walking lowered beside her; the left hand rests on the scabbard.</summary>
    public static Pose Carried(Pose run, bool right, float walks)
    {
        var p = Pose.Mix(run, run, 0); ref var hand = ref right ? ref p.rear : ref p.lead; ref var elbow = ref right ? ref p.rearElbow : ref p.leadElbow; float side = right ? 1 : -1, swing = hand.x;
        var trail = P(-.44f, -.66f, .28f * side) + P(.10f, .03f) * swing; var beside = P(.06f, -.86f, .24f * side) + P(.10f, .02f) * swing; hand = Vector3.Lerp(trail, beside, walks); elbow = Vector3.Lerp(P(-.8f, .1f, .5f * side), P(-.8f, -.2f, .5f * side), walks);
        p.staff = Vector3.Slerp(P(-.90f, -.12f, .36f * side).normalized, P(.84f, -.50f, .20f * side).normalized, walks); p.aim = p.hold = 1; p.both = p.sheath = 0; return p;
    }

    // ---------------------------------------------------------------- her moments (HeroBlade.cs)

    static readonly Two
        /// <summary>The ultimate: the point finds the mouth, the blade goes home, she sinks and is still.</summary>
        Finds = new(
            But(W(Left.Scabbard, H(-.03f, .90f), 2, 54, 4, 44, P(.52f, -.28f, .50f), P(.1f, -.9f, -.4f), P(-.8f, -.4f, .4f), .24f, -.26f, 8), p => p.sheath = .30f),
            But(E(Left.Scabbard, H(-.03f, .90f), 2, 40, 4, 26, P(.80f, -.24f, -.14f), P(0, -.9f, .6f), P(-.8f, -.4f, -.4f), .24f, -.26f, 8), p => p.sheath = .30f)),
        Home = new(
            But(W(Left.Scabbard, H(-.10f, .66f), 14, 46, 28, 34, P(.12f, -.60f, .44f), P(.1f, -.6f, -.4f), P(-.8f, -.3f, .5f), .38f, -.46f, 28), p => p.sheath = 1),
            But(E(Left.Scabbard, H(-.10f, .66f), 14, 34, 28, 14, P(.46f, -.58f, -.30f), P(-.1f, -.6f, .8f), P(-.8f, -.3f, -.5f), .38f, -.46f, 28), p => p.sheath = 1)),
        /// <summary>Through the whole line: the arm stretched, the back straight.</summary>
        Through = new(
            W(Left.Scabbard, H(.22f, .68f), 5, 78, 6, 98, P(.94f, .10f, -.24f), P(0, -1, -.5f), P(.86f, .16f, -.48f), .72f, -.66f, 46),
            E(Left.Scabbard, H(.22f, .68f), 5, 56, 6, 72, P(.86f, .10f, .44f), P(-.1f, -1, .5f), P(.82f, .16f, .56f), .72f, -.66f, 46));

    /// <summary>The parry, t seconds after the blow was turned aside.</summary>
    public static Pose Turns(Pose from, bool right, float t) => t < .20f ? Pose.Mix(from, Parries.At(right), S(-.01f, .045f, t)) : Pose.Mix(Parries.At(right), Stance.At(right), S(.20f, .42f, t));
    /// <summary>The cut back; it lands at once.</summary>
    public static Pose Answers(Pose from, bool right, float t) { var hit = Answer.At(right).hit; return t < .18f ? Pose.Mix(from, hit, 1 - Mathf.Pow(1 - Mathf.Clamp01((t + .03f) / .06f), 2)) : Pose.Mix(hit, Stance.At(right), S(.18f, .40f, t)); }
    /// <summary>The skill: the point down, then up to her shoulder.</summary>
    public static Pose Calls(Pose from, bool right, float t) => t < .22f ? Pose.Mix(from, Sets.At(right), S(0, .15f, t)) : Pose.Mix(Sets.At(right), Level.At(right), S(.22f, .40f, t));
    /// <summary>The blade goes home, over so many seconds in all.</summary>
    public static Pose Sheathes(Pose from, bool right, float t, float lasts) { float u = t / lasts; return u < .38f ? Pose.Mix(from, Finds.At(right), S(0, .36f, u)) : Pose.Mix(Finds.At(right), Home.At(right), S(.38f, .76f, u)); }
    /// <summary>The cut through the line, then up into the guard.</summary>
    public static Pose Severs(Pose from, bool right, float t, float stands) { var cut = Through.At(right); return t < .26f ? Pose.Mix(from, cut, 1 - Mathf.Pow(1 - Mathf.Clamp01(t / .09f), 2.2f)) : Pose.Mix(cut, Stance.At(right), S(.26f, stands, t)); }
}
