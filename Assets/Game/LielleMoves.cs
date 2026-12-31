using UnityEngine;

/// <summary>Lielle's own key poses: light and upright, a fencer with a thin rapier, one long line from the back heel to the point when she thrusts; between the blows calm and soft.
/// The blade stays in her right hand. Facing left (west) that hand leads, like a fencer's; facing right (east) it is the one nearer to us and thrusts past her front shoulder. So every pose stands here twice.
/// Counted as in Poses.cs: x to the enemy, y up, z to the viewer; "staff" is where the blade points.</summary>
public static class LielleMoves
{
    /// <summary>The one switch for Lielle: her own body with the rapier, and with it her page, her pictures, the draws and her place in the team (Amounts.Lielle). On since 29 December 2026, accepted by the design lead from the films in Unity. Off: she wears Lin's body, and nothing of her is built into the game.</summary>
    public static bool OwnBody = true;

    static Vector2 H(float x, float y) => new(x, y);
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);

    /// <summary>The same pose for both sides.</summary>
    public readonly struct Two { public readonly Pose west, east; public Two(Pose west, Pose east) { this.west = west; this.east = east; } public Pose At(bool right) => right ? east : west; }
    public readonly struct Hit { public readonly Blow west, east; public Hit(Blow west, Blow east) { this.west = west; this.east = east; west.part = Blow.Part.LeadHand; east.part = Blow.Part.RearHand; } public Blow At(bool right) => right ? east : west; }

    /// <summary>Facing left: the blade leads.</summary>
    internal static Pose W(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 blade, Vector3 bladeElbow, Vector3 point, Vector3 free, Vector3 freeElbow, float front, float back, float heel = 8, float roll = 0) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, roll = roll, lead = blade, leadElbow = bladeElbow, rear = free, rearElbow = freeElbow, staff = point.normalized, aim = 1, open = .7f,
        leadFoot = P(front, 0, -.05f), rearFoot = P(back, 0, .07f), rearHeel = heel, leadKnee = P(1, 0, .12f), rearKnee = P(.45f, 0, 1),
    };
    /// <summary>Facing right: the blade is in the rear hand, the one nearer to us.</summary>
    internal static Pose E(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 blade, Vector3 bladeElbow, Vector3 point, Vector3 free, Vector3 freeElbow, float front, float back, float heel = 8, float roll = 0) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, roll = roll, rear = blade, rearElbow = bladeElbow, lead = free, leadElbow = freeElbow, staff = point.normalized, aim = 1, open = .7f,
        leadFoot = P(front, 0, -.05f), rearFoot = P(back, 0, .07f), rearHeel = heel, leadKnee = P(1, 0, .12f), rearKnee = P(.45f, 0, 1),
    };
    internal static Pose But(Pose p, System.Action<Pose> more) { var q = Pose.Mix(p, p, 0); more(q); return q; }

    // ---------------------------------------------------------------- standing

    /// <summary>The stance, a fencer's guard (owner, 30 December 2026: "Dueling weapon posture is very bad"): low over wide feet, the sword arm well out with the elbow soft, the point at the enemy's throat, the free hand raised behind her for balance.</summary>
    public static readonly Two
        Stance = new(
            W(H(-.03f, .85f), 3, 66, 3, 64, P(.94f, -.18f, .08f), P(-.1f, -1, -.35f), P(1, .20f, .03f), P(-.48f, .22f, .24f), P(-.4f, -1, .5f), .36f, -.36f, 16),
            E(H(-.03f, .85f), 3, 34, 3, 24, P(.96f, -.22f, .08f), P(-.2f, -1, .45f), P(1, .20f, -.05f), P(-.62f, .14f, -.24f), P(-.4f, -1, -.5f), .36f, -.36f, 16)),
        Low = new(
            But(Stance.west, p => { p.hip = H(-.02f, .825f); p.chest = 4; p.lead += P(.01f, -.03f); p.rear += P(0, -.03f); p.staff = P(1, .13f, .03f); p.rearHeel = 20; }),
            But(Stance.east, p => { p.hip = H(-.02f, .825f); p.chest = 4; p.rear += P(.01f, -.03f); p.lead += P(0, -.03f); p.staff = P(1, .13f, -.05f); p.rearHeel = 20; })),
        /// <summary>Struck: the chest is thrown back, the point flies up, the blade stays in her hand and in front of her. Folded: a blow into the belly. Totters: she catches herself on the back foot, the point low.</summary>
        Struck = new(
            But(Stance.west, p => { p.hip = H(-.16f, .85f); p.pelvis = -8; p.chest = -26; p.lead = P(.52f, .02f, .10f); p.staff = P(.80f, .60f, .06f); p.rear = P(-.62f, -.12f, .34f); p.leadFoot.x = .32f; p.rearFoot.x = -.38f; p.leadHeel = -14; p.rearHeel = 8; }),
            But(Stance.east, p => { p.hip = H(-.16f, .85f); p.pelvis = -8; p.chest = -26; p.rear = P(.52f, .02f, .10f); p.staff = P(.80f, .60f, .02f); p.lead = P(-.48f, -.52f, -.20f); p.leadFoot.x = .32f; p.rearFoot.x = -.38f; p.leadHeel = -14; p.rearHeel = 8; })),
        Folded = new(
            But(Stance.west, p => { p.hip = H(-.18f, .78f); p.pelvis = 14; p.chest = 34; p.lead = P(.50f, -.46f, .12f); p.staff = P(.92f, -.30f, .04f); p.rear = P(.10f, -.40f, .40f); p.rearElbow = P(-.6f, -.6f, .5f); p.leadFoot.x = .32f; p.rearFoot.x = -.38f; p.rearHeel = 24; }),
            But(Stance.east, p => { p.hip = H(-.18f, .78f); p.pelvis = 14; p.chest = 34; p.rear = P(.50f, -.46f, .16f); p.staff = P(.92f, -.30f, 0); p.lead = P(.14f, -.50f, .22f); p.leadElbow = P(-.6f, -.6f, -.4f); p.leadFoot.x = .32f; p.rearFoot.x = -.38f; p.rearHeel = 24; })),
        Totters = new(
            But(Stance.west, p => { p.hip = H(-.12f, .84f); p.pelvis = 3; p.chest = 13; p.lead = P(.50f, -.48f, .12f); p.staff = P(.90f, -.36f, .05f); p.rearFoot.x = -.42f; p.rearHeel = 26; }),
            But(Stance.east, p => { p.hip = H(-.12f, .84f); p.pelvis = 3; p.chest = 13; p.rear = P(.52f, -.50f, .14f); p.staff = P(.90f, -.36f, 0); p.rearFoot.x = -.42f; p.rearHeel = 26; })),
        /// <summary>Before her ultimate: the blade raised upright before her face, a duellist's salute (owner, 31 December 2026: "some of her skill is using hand spell"). Nothing is cast with the empty hand.</summary>
        Salute = new(
            W(H(-.03f, .90f), -1, 66, -3, 66, P(.56f, .02f, -.22f), P(-.1f, -1, -.6f), P(.40f, .92f, .02f), P(-.56f, -.34f, .30f), P(-.6f, -.4f, .6f), .22f, -.22f, 14),
            E(H(-.03f, .90f), -1, 46, -3, 40, P(.56f, .02f, .22f), P(-.1f, -1, .6f), P(.40f, .92f, -.02f), P(-.56f, -.34f, -.30f), P(-.6f, -.4f, -.6f), .22f, -.22f, 14)),
        Won = new(
            But(W(H(-.02f, .97f), -1, 66, -2, 66, P(.22f, -.82f, -.10f), P(-.6f, -.5f, -.5f), P(.66f, -.60f, .16f), P(.42f, .10f, .20f), P(-.1f, -1, .5f), .15f, -.13f, 4, 2), p => p.hold = 1),
            But(E(H(-.02f, .97f), -1, 58, -2, 56, P(.02f, -.82f, .34f), P(-.6f, -.5f, .6f), P(.66f, -.60f, .16f), P(.28f, .10f, .32f), P(.2f, -1, -.3f), .15f, -.13f, 4, 2), p => p.hold = 1));

    // ---------------------------------------------------------------- blows

    public static readonly Hit
        /// <summary>First thrust: short and quick, out of the wrist and the shoulder.</summary>
        Thrust = new(
            new() { coil = W(H(-.10f, .86f), 0, 54, 3, 40, P(.26f, -.26f, -.06f), P(-1, -.35f, -.3f), P(1, .05f, 0), P(.16f, -.40f, .42f), P(-.4f, -.8f, .5f), .30f, -.34f, 10),
                    hit = W(H(.16f, .80f), 7, 72, 12, 82, P(1, .05f, 0), P(0, -1, -.2f), P(1, .01f, 0), P(-.78f, -.30f, .20f), P(-.5f, .3f, .6f), .56f, -.48f, 30) },
            new() { coil = E(H(-.10f, .86f), 0, 52, 3, 60, P(-.06f, -.34f, .26f), P(-1, -.2f, .35f), P(1, .06f, -.04f), P(-.50f, -.20f, -.28f), P(-.6f, -.4f, -.6f), .30f, -.34f, 10),
                    hit = E(H(.16f, .80f), 5, 44, 7, 16, P(1, .05f, -.06f), P(-.1f, -1, .3f), P(1, .01f, -.02f), P(-.50f, -.68f, -.22f), P(-.7f, -.1f, -.6f), .56f, -.48f, 30) }),
        /// <summary>Second thrust: the long lunge, the free arm thrown back as its counterweight. Facing right the back foot steps through.</summary>
        Lunge = new(
            new() { coil = W(H(-.20f, .76f), -3, 46, -2, 28, P(.16f, -.06f, -.10f), P(-1, .15f, -.3f), P(1, .02f, 0), P(-.52f, .10f, .30f), P(-.4f, -1, .5f), .34f, -.46f, 12),
                    hit = W(H(.30f, .64f), 12, 78, 17, 92, P(1, .04f, 0), P(0, -1, -.2f), P(1, 0, 0), P(-.88f, .10f, .16f), P(-.3f, .8f, .5f), .84f, -.70f, 46) },
            new() { coil = E(H(-.20f, .76f), -3, 60, -2, 74, P(-.24f, -.12f, .22f), P(-1, .2f, .35f), P(1, .04f, -.05f), P(-.60f, .08f, -.24f), P(-.4f, -1, -.5f), .34f, -.46f, 12),
                    way = But(E(H(.10f, .74f), 6, 40, 8, 32, P(.46f, -.10f, .16f), P(-.6f, -.7f, .4f), P(1, .02f, -.03f), P(-.10f, -.30f, -.40f), P(-.5f, -.5f, -.6f), .20f, .12f, 30), p => p.rearFoot.y = .10f),
                    hit = But(E(H(.30f, .64f), 8, 18, 10, -4, P(1, .04f, -.06f), P(-.1f, -1, .3f), P(1, 0, 0), P(-.66f, -.48f, -.18f), P(-.6f, .1f, -.6f), -.68f, .80f, 0), p => { p.leadHeel = 46; p.leadKnee = P(.5f, 0, -.8f); p.rearKnee = P(1, 0, .1f); }) }),
        /// <summary>The cut: from low on our side up across the enemy.</summary>
        Slash = new(
            new() { swing = 48, coil = W(H(-.08f, .80f), 5, 40, 9, 22, P(.02f, -.46f, .46f), P(.3f, -.5f, .8f), P(-.70f, -.34f, .62f), P(-.30f, -.40f, .36f), P(-.7f, -.4f, .6f), .34f, -.36f, 14, 4),
                    way = W(H(.08f, .80f), 5, 58, 8, 52, P(.66f, -.46f, .42f), P(.1f, -.9f, .4f), P(.55f, -.32f, .78f), P(-.52f, -.40f, .30f), P(-.7f, -.2f, .6f), .46f, -.40f, 22),
                    hit = W(H(.15f, .83f), 4, 74, 6, 92, P(.90f, .16f, -.20f), P(0, -1, -.4f), P(.90f, .32f, -.36f), P(-.74f, -.32f, .22f), P(-.6f, .2f, .6f), .52f, -.44f, 30, -3) },
            new() { swing = 62, coil = E(H(-.08f, .80f), 5, 58, 9, 76, P(-.46f, -.48f, .40f), P(-.8f, -.1f, .5f), P(-.66f, -.28f, .70f), P(-.56f, -.20f, -.28f), P(-.6f, -.4f, -.6f), .34f, -.36f, 14, 4),
                    way = E(H(.08f, .80f), 5, 38, 8, 26, P(.50f, -.50f, .58f), P(-.4f, -.8f, .5f), P(.50f, -.32f, .80f), P(.05f, -.45f, -.30f), P(-.4f, -.7f, -.5f), .46f, -.40f, 22),
                    hit = E(H(.15f, .83f), 4, 20, 6, -20, P(.90f, .14f, -.16f), P(0, -1, .5f), P(.86f, .32f, -.42f), P(-.60f, -.42f, -.30f), P(-.6f, .2f, -.6f), .52f, -.44f, 30, -3) }),
        /// <summary>Out of the dash, at the weak point: the hand up beside her cheek, then down the line of the blade.</summary>
        Stab = new(
            new() { coil = W(H(-.16f, .82f), -4, 48, -4, 34, P(.22f, .36f, .06f), P(-.8f, .5f, -.4f), P(1, -.12f, 0), P(-.56f, .06f, .24f), P(-.4f, -1, .5f), .30f, -.42f, 16),
                    hit = W(H(.30f, .66f), 14, 76, 22, 90, P(1, -.06f, 0), P(0, -.8f, -.5f), P(1, -.10f, 0), P(-.84f, .22f, .20f), P(-.3f, .8f, .5f), .80f, -.68f, 48) },
            new() { coil = E(H(-.16f, .82f), -4, 58, -4, 70, P(-.02f, .40f, .20f), P(-.8f, .5f, .4f), P(1, -.12f, -.05f), P(-.60f, .06f, -.24f), P(-.4f, -1, -.5f), .30f, -.42f, 16),
                    way = But(E(H(.10f, .76f), 6, 26, 8, 14, P(.52f, .16f, .14f), P(-.5f, .1f, .8f), P(1, -.11f, -.03f), P(.05f, -.20f, -.40f), P(-.5f, -.5f, -.6f), .20f, .12f, 30), p => p.rearFoot.y = .10f),
                    hit = But(E(H(.30f, .66f), 10, 18, 14, -4, P(1, -.06f, -.06f), P(0, -.8f, .5f), P(1, -.10f, 0), P(-.72f, -.34f, -.20f), P(-.6f, .2f, -.6f), -.66f, .76f, 0), p => { p.leadHeel = 46; p.leadKnee = P(.5f, 0, -.8f); p.rearKnee = P(1, 0, .1f); }) }),
        /// <summary>The ultimate: from the lowered blade, one thrust from below up to the heart.</summary>
        Fall = new(
            new() { coil = W(H(-.22f, .66f), 6, 40, 12, 16, P(.04f, -.50f, .16f), P(-1, -.1f, .1f), P(.94f, -.20f, .10f), P(-.60f, -.14f, .24f), P(-.4f, -1, .5f), .36f, -.50f, 20),
                    hit = W(H(.34f, .62f), 8, 80, 8, 96, P(.98f, .20f, 0), P(0, -1, -.3f), P(1, .16f, 0), P(-.90f, -.20f, .16f), P(-.3f, .7f, .6f), .88f, -.76f, 52) },
            new() { coil = E(H(-.22f, .66f), 6, 64, 12, 82, P(-.44f, -.46f, .40f), P(-1, .1f, .5f), P(.94f, -.16f, .05f), P(-.62f, -.14f, -.24f), P(-.4f, -1, -.5f), .36f, -.50f, 20),
                    way = But(E(H(.10f, .68f), 8, 26, 10, 14, P(.40f, -.30f, .20f), P(-.7f, -.6f, .4f), P(1, .02f, 0), P(-.05f, -.25f, -.40f), P(-.5f, -.5f, -.6f), .20f, .12f, 30), p => p.rearFoot.y = .10f),
                    hit = But(E(H(.34f, .62f), 6, 14, 6, -10, P(.98f, .20f, -.06f), P(0, -1, .4f), P(1, .16f, 0), P(-.70f, -.46f, -.18f), P(-.6f, .1f, -.6f), -.74f, .84f, 0), p => { p.leadHeel = 52; p.leadKnee = P(.5f, 0, -.8f); p.rearKnee = P(1, 0, .1f); }) });

    /// <summary>Her own wind-up and follow-through (owner, 30 December 2026: "fighting gsme like tekken"): a fencer draws back long and narrow, and after the touch she sinks on and flicks the point up, or lets the cut fly high past. The hit itself is as before.</summary>
    static LielleMoves()
    {
        foreach (var right in new[] { false, true })
        {
            float z = right ? -1 : 1;
            // Three wind-ups told apart at a glance: the hilt high beside her cheek; down in a crouch with the free arm high behind; low with the free arm thrown forward.
            Wind(Thrust.At(right), right, H(-.14f, .92f), -12, right ? P(-.04f, .38f, .22f) : P(.14f, .40f, .06f), P(1, -.10f, 0), P(-.62f, .06f, .24f * z));
            Wind(Lunge.At(right), right, H(-.24f, .64f), 10, right ? P(-.20f, -.30f, .26f) : P(.18f, -.28f, -.08f), P(1, .24f, 0), P(-.40f, .66f, .20f * z));
            Wind(Slash.At(right), right, H(-.14f, .66f), 22, right ? P(-.46f, -.50f, .42f) : P(.02f, -.48f, .48f), P(-.66f, -.34f, .68f), P(-.64f, .14f, .26f * z));
            Follow(Thrust.At(right), right, H(.20f, .77f), 4, P(.90f, .24f, .06f * z), P(.72f, .70f, -.04f * z), P(-.80f, -.02f, .24f * z));
            Follow(Lunge.At(right), right, H(.34f, .58f), 22, P(.92f, .26f, .08f * z), P(.80f, .60f, -.04f * z), P(-.90f, .34f, .14f * z));
            Follow(Slash.At(right), right, H(.12f, .90f), -10, P(.50f, .62f, -.36f * z), P(.14f, .84f, -.52f * z), P(-.78f, -.48f, .30f * z));
        }
    }
    static void Wind(Blow b, bool right, Vector2 hip, float chest, Vector3 hand, Vector3 point, Vector3 free) { var p = b.coil; p.hip = hip; p.chest = chest; p.staff = point.normalized; if (right) { p.rear = hand; p.lead = free; } else { p.lead = hand; p.rear = free; } }
    static void Follow(Blow b, bool right, Vector2 hip, float chest, Vector3 hand, Vector3 point, Vector3 free) => b.wide = But(b.hit, p => { p.hip = hip; p.chest = chest; p.staff = point.normalized; if (right) { p.rear = hand; p.lead = free; } else { p.lead = hand; p.rear = free; } });

    /// <summary>Which of them a blow is.</summary>
    public static Hit For(in Fighter.Strike s) => s.great ? Fall : s.single ? Stab : s.name == "hit9" ? Slash : s.name == "hit1" ? Thrust : Lunge;

    // ---------------------------------------------------------------- on the way

    /// <summary>The dash and the way of her skill: crouched with the blade already out in front, then flat over the floor behind its point, the free arm thrown back. The sword hand leads both ways, so the empty hand never looks like the one that attacks (owner, 31 December 2026: "Lielle still attack from wrong hand when swaping direction").</summary>
    public static readonly Two
        Crouch = new(
            W(H(-.08f, .66f), 18, 56, 32, 50, P(.52f, -.40f, .06f), P(-.2f, -1, -.35f), P(1, .06f, 0), P(-.46f, -.34f, .34f), P(-.6f, -.3f, .6f), .32f, -.42f, 40),
            E(H(-.08f, .66f), 18, 34, 32, 24, P(.66f, -.40f, .12f), P(-.3f, -1, .45f), P(1, .06f, -.04f), P(-.52f, -.32f, -.26f), P(-.6f, -.3f, -.6f), .32f, -.42f, 40)),
        Dash = new(
            But(W(H(.10f, .70f), 32, 66, 46, 78, P(.92f, -.14f, .06f), P(0, -1, -.3f), P(1, .02f, 0), P(-.66f, -.28f, .28f), P(-.5f, .3f, .6f), .46f, -.62f, 52), p => { p.leadFoot.y = .14f; p.rearFoot.y = .22f; p.leadHeel = -10; }),
            But(E(H(.10f, .70f), 32, 34, 46, 16, P(.96f, -.12f, -.04f), P(-.1f, -1, .35f), P(1, .02f, -.04f), P(-.60f, -.34f, -.24f), P(-.5f, .3f, -.5f), .46f, -.62f, 52), p => { p.leadFoot.y = .14f; p.rearFoot.y = .22f; p.leadHeel = -10; }));
    /// <summary>The front heel stops her; she is drawn back for the next blow already.</summary>
    public static Pose Halts(Pose coil) => But(coil, p => { p.hip = H(-.06f, .86f); p.leadFoot = P(.30f, 0, -.05f); p.leadHeel = -6; });

    /// <summary>Over the common dodge: no guard before her face; the blade stays low and on the enemy, the free arm trails.</summary>
    public static Pose Slips(Pose dodge, bool right)
    {
        var p = Pose.Mix(dodge, dodge, 0); float side = right ? 1 : -1; Vector3 blade = P(.52f, -.42f, .22f * side), bladeElbow = P(-.4f, -1, .5f * side), free = P(-.52f, -.40f, -.26f * side), freeElbow = P(-.7f, -.2f, -.6f * side);
        if (right) { p.rear = blade; p.rearElbow = bladeElbow; p.lead = free; p.leadElbow = freeElbow; } else { p.lead = blade; p.leadElbow = bladeElbow; p.rear = free; p.rearElbow = freeElbow; }
        p.staff = P(1, .04f, .06f).normalized; p.aim = 1; p.open = .7f; return p;
    }

    /// <summary>Over the common walk or run: the blade arm does not swing it about. Running it trails low behind her, walking it is lowered beside her; the free arm swings as it did.</summary>
    public static Pose Carried(Pose run, bool right, float walks)
    {
        var p = Pose.Mix(run, run, 0); ref var hand = ref right ? ref p.rear : ref p.lead; ref var elbow = ref right ? ref p.rearElbow : ref p.leadElbow; float side = right ? 1 : -1, swing = hand.x;
        var trail = P(-.42f, -.66f, .26f * side) + P(.16f, .04f) * swing; var beside = P(.10f, -.84f, .22f * side) + P(.16f, .02f) * swing; hand = Vector3.Lerp(trail, beside, walks); elbow = Vector3.Lerp(P(-.8f, .1f, .5f * side), P(-.8f, -.2f, .5f * side), walks);
        p.staff = Vector3.Slerp(P(-.84f, -.30f, .46f * side).normalized, P(.86f, -.46f, .16f * side).normalized, walks); p.staff.y += .05f * swing; p.aim = 1; return p;
    }
}
