using UnityEngine;

/// <summary>Evamor's own key poses. Eva, the elder, fights with two swords like an assassin: one blade before her, one low behind her, and every blow lets the other blade follow. Mor, the younger, stands upright and light behind her and draws a bow of smoke; nothing in her hurries.
/// The bow is always in the hand nearer to the enemy and each of the two swords stays in its own hand (SpiritHand.cs), so every pose stands here once. Counted as in Poses.cs: x to the enemy, y up, z to the viewer. No wide splits and nothing that lifts a skirt.</summary>
public static class EvamorMoves
{
    static Vector2 H(float x, float y) => new(x, y);
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);

    /// <summary>Eva: front: the fist nearer to the enemy, ahead: where its blade points; blade and point: the same of the hand behind.</summary>
    static Pose E(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 front, Vector3 frontElbow, Vector3 ahead, Vector3 blade, Vector3 bladeElbow, Vector3 point, float foot, float back, float heel = 8, float ward = 1) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, lead = front, leadElbow = frontElbow, palm = ahead.normalized, ward = ward, rear = blade, rearElbow = bladeElbow, staff = point.normalized, aim = 1,
        leadFoot = P(foot, 0, -.05f), rearFoot = P(back, 0, .07f), rearHeel = heel, leadKnee = P(1, 0, .14f), rearKnee = P(.45f, 0, 1),
    };
    /// <summary>Mor: bow: the hand that holds it, limb: where its upper end points; free: the other hand; drawn: metres the string is drawn back, less than 0: the hand is not at the string.</summary>
    static Pose M(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 bow, Vector3 bowElbow, Vector3 limb, Vector3 free, Vector3 freeElbow, float drawn, float front, float back, float heel = 6) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, lead = bow, leadElbow = bowElbow, staff = limb.normalized, aim = 1, rear = free, rearElbow = freeElbow, both = drawn < 0 ? 0 : 1, above = Mathf.Max(0, drawn),
        leadFoot = P(front, 0, -.04f), rearFoot = P(back, 0, .06f), rearHeel = heel, leadKnee = P(1, 0, .2f), rearKnee = P(.4f, 0, 1),
    };
    static Blow Sword(float swing, Pose coil, Pose way, Pose hit, Blow.Part part = Blow.Part.RearHand) => new() { part = part, swing = swing, coil = coil, way = way, hit = hit };

    // ---------------------------------------------------------------- Eva

    public static readonly Pose
        EvaStands = E(H(-.02f, .895f), 4, 52, 8, 46, P(.58f, -.30f, .02f), P(-.3f, -1, -.1f), P(.90f, .40f, .14f), P(-.34f, -.52f, .40f), P(-1, .1f, .5f), P(-.84f, .06f, .54f), .28f, -.28f, 12),
        EvaSinks = E(H(-.01f, .868f), 5, 52, 10, 47, P(.57f, -.33f, .02f), P(-.3f, -1, -.1f), P(.91f, .36f, .14f), P(-.35f, -.55f, .40f), P(-1, .1f, .5f), P(-.85f, .02f, .54f), .28f, -.28f, 15),
        /// <summary>Both blades crossed before her.</summary>
        EvaBlocks = E(H(-.06f, .84f), 3, 44, 6, 34, P(.56f, .00f, -.10f), P(-.3f, -1, -.4f), P(.62f, .72f, .32f), P(.52f, -.06f, .18f), P(-.3f, -1, .6f), P(.66f, .68f, -.30f), .30f, -.34f, 16),
        /// <summary>After the last enemy: a hand held out low for her sister, the other on her heart.</summary>
        EvaWon = new() { hip = H(-.01f, .97f), pelvis = 0, turn = 60, chest = -1, twist = 60, lead = P(.40f, -.74f, .22f), leadElbow = P(-.3f, -.6f, -.5f), rear = P(.30f, -.24f, .22f), rearElbow = P(-.6f, -.8f, .4f), leadFoot = P(.12f, 0, -.03f), rearFoot = P(-.12f, 0, .05f), leadKnee = P(.9f, 0, .4f), rearKnee = P(.5f, 0, .9f), open = 1 };

    public static readonly Blow
        /// <summary>The blade behind her comes from high down across the enemy, the other one makes room.</summary>
        Cut = Sword(150,
            E(H(-.12f, .85f), -4, 62, -6, 86, P(.64f, -.12f, -.02f), P(-.1f, -1, -.1f), P(.92f, .34f, .10f), P(-.30f, .66f, .36f), P(-1, .3f, .6f), P(-.58f, .74f, .28f), .30f, -.32f, 12),
            E(H(.04f, .84f), 3, 46, 4, 44, P(.34f, -.24f, -.22f), P(-.6f, -.8f, -.4f), P(.70f, .10f, -.60f), P(.50f, .60f, .34f), P(-.2f, .1f, 1), P(.52f, .82f, .20f), .40f, -.36f, 22),
            E(H(.13f, .80f), 8, 28, 13, 8, P(-.12f, -.46f, -.34f), P(-.9f, -.2f, -.5f), P(-.70f, -.06f, -.70f), P(.86f, -.20f, .12f), P(0, -.8f, .6f), P(.88f, -.34f, .26f), .44f, -.40f, 30)),
        /// <summary>The front blade, flat from our side out through the enemy.</summary>
        Sweep = Sword(-15,
            E(H(-.05f, .82f), 5, 34, 10, 12, P(.16f, -.10f, .30f), P(.3f, -.7f, .6f), P(-.50f, .16f, .85f), P(.30f, -.44f, .22f), P(-.6f, -.7f, .6f), P(.60f, -.40f, .68f), .36f, -.36f, 16),
            E(H(.06f, .82f), 5, 48, 8, 46, P(.78f, -.04f, .16f), P(.1f, -1, .1f), P(.80f, .06f, .60f), P(-.10f, -.50f, .42f), P(-.9f, -.3f, .5f), P(-.10f, -.20f, .97f), .42f, -.38f, 22),
            E(H(.11f, .83f), 4, 66, 5, 82, P(.90f, .02f, -.20f), P(0, -.9f, -.4f), P(.76f, .14f, -.64f), P(-.40f, -.50f, .42f), P(-1, 0, .5f), P(-.40f, -.24f, .88f), .44f, -.40f, 26), Blow.Part.LeadHand),
        /// <summary>Like scissors: the arms crossed before her chest, then both blades out through the enemy at once.</summary>
        Shears = Sword(10,
            E(H(-.12f, .80f), 5, 46, 12, 40, P(.36f, -.02f, .20f), P(-.2f, -.9f, .3f), P(.24f, .44f, .86f), P(.34f, -.12f, -.06f), P(-.4f, -.8f, .6f), P(.24f, .44f, -.86f), .32f, -.36f, 16),
            null,
            E(H(.16f, .80f), 9, 46, 15, 42, P(.82f, -.06f, -.36f), P(0, -.8f, -.6f), P(.78f, .06f, -.62f), P(.80f, -.10f, .42f), P(0, -.8f, .7f), P(.78f, .06f, .62f), .48f, -.44f, 32)),
        /// <summary>From low behind her up through the enemy, while the front blade drops out of the way.</summary>
        Rise = Sword(20,
            E(H(-.10f, .76f), 10, 60, 18, 78, P(.62f, -.02f, .00f), P(-.1f, -1, -.1f), P(.90f, .40f, .10f), P(-.52f, -.62f, .38f), P(-1, 0, .5f), P(-.80f, -.30f, .52f), .34f, -.36f, 18),
            E(H(.04f, .80f), 6, 42, 10, 40, P(.28f, -.30f, -.20f), P(-.7f, -.7f, -.4f), P(.60f, -.20f, -.70f), P(.36f, -.72f, .46f), P(-.7f, -.3f, .7f), P(.70f, -.40f, .58f), .42f, -.38f, 24),
            E(H(.12f, .92f), -2, 30, -6, 14, P(-.14f, -.50f, -.32f), P(-.9f, -.2f, -.5f), P(-.74f, -.24f, -.62f), P(.72f, .56f, .16f), P(.2f, -.7f, .7f), P(.62f, .76f, .14f), .40f, -.38f, 34)),
        /// <summary>The last and heaviest: both blades high over her head, then down together.</summary>
        Fell = Sword(172,
            E(H(-.10f, .94f), -8, 50, -13, 52, P(.12f, .84f, -.16f), P(.2f, .1f, -1), P(-.56f, .80f, -.10f), P(-.10f, .90f, .24f), P(-.8f, .2f, .8f), P(-.64f, .74f, .10f), .26f, -.32f, 20),
            E(H(.06f, .87f), 4, 44, 6, 40, P(.52f, .74f, -.18f), P(.1f, .1f, -1), P(.60f, .78f, -.06f), P(.48f, .78f, .24f), P(-.1f, .3f, 1), P(.56f, .80f, .08f), .44f, -.40f, 28),
            E(H(.18f, .71f), 14, 40, 25, 34, P(.82f, -.28f, -.16f), P(0, -.7f, -.7f), P(.92f, -.32f, -.12f), P(.80f, -.34f, .18f), P(-.1f, -.7f, .7f), P(.92f, -.34f, .12f), .50f, -.44f, 38)),
        /// <summary>The parry: out of the crossed blades she throws the weapon of the enemy up and aside.</summary>
        Parries = Sword(-20, EvaBlocks, null,
            E(H(.05f, .88f), -2, 46, -5, 40, P(.66f, .38f, -.34f), P(.1f, -.7f, -.7f), P(.46f, .70f, -.55f), P(.62f, .32f, .42f), P(0, -.7f, .8f), P(.46f, .66f, .60f), .38f, -.36f, 22)),
        /// <summary>From behind into the weak point: both blades straight ahead, the whole body in it.</summary>
        Pierces = Sword(0,
            E(H(-.10f, .76f), 10, 48, 20, 46, P(.04f, -.32f, -.26f), P(-1, -.1f, -.5f), P(.97f, .20f, .12f), P(-.26f, -.30f, .36f), P(-1, .1f, .5f), P(.97f, .16f, -.10f), .32f, -.38f, 24),
            null,
            E(H(.18f, .77f), 13, 48, 20, 44, P(.96f, -.04f, -.10f), P(-.1f, -.9f, -.4f), P(.99f, .02f, .08f), P(.90f, -.10f, .16f), P(-.2f, -.8f, .6f), P(.99f, .02f, -.08f), .50f, -.44f, 36)),
        /// <summary>Among them she drives both blades into the floor: nobody leaves this place.</summary>
        Dooms = Sword(172,
            E(H(-.03f, .95f), -4, 50, -9, 48, P(.30f, .72f, -.24f), P(.2f, -.3f, -1), P(.10f, .96f, -.24f), P(.10f, .78f, .34f), P(-.5f, -.1f, 1), P(-.10f, .96f, .24f), .22f, -.24f, 12),
            null,
            E(H(.04f, .66f), 12, 50, 22, 46, P(.56f, -.50f, -.20f), P(-.1f, -.5f, -.9f), P(.20f, -.97f, -.14f), P(.46f, -.56f, .26f), P(-.4f, -.3f, .9f), P(.20f, -.97f, .14f), .36f, -.36f, 34)),
        /// <summary>Full Circle: she bows over sword and ring, then lifts both to the sky.</summary>
        EvaCloses = Sword(172,
            E(H(-.04f, .84f), 6, 62, 14, 60, P(.60f, -.30f, .08f), P(-.1f, -1, -.2f), P(.7f, .7f, .1f), P(.18f, -.60f, .46f), P(-.8f, -.4f, .5f), P(.60f, -.46f, .60f), .26f, -.26f),
            null,
            E(H(0, .97f), -3, 64, -9, 62, P(.62f, .66f, .02f), P(.3f, -.8f, -.3f), P(.35f, .94f, .1f), P(-.16f, .92f, .26f), P(-.8f, -.1f, .6f), P(-.26f, .96f, .10f), .20f, -.20f, 12)),
        /// <summary>Sheltering Night: the blade goes up, then its point is set on the floor before her and the ring stands over it like a roof.</summary>
        Shelters = Sword(172,
            E(H(-.05f, .96f), -4, 58, -10, 60, P(.44f, .52f, .02f), P(.1f, -.8f, -.4f), P(.6f, .8f, .1f), P(-.02f, .96f, .20f), P(-.8f, .1f, .6f), P(.10f, .99f, .05f), .24f, -.28f, 14),
            null,
            E(H(.05f, .78f), 8, 52, 12, 46, P(.60f, .60f, -.06f), P(.4f, -.6f, -.6f), P(.25f, .97f, .05f), P(.62f, -.04f, .20f), P(-.4f, -.4f, .9f), P(.12f, -.99f, .06f), .36f, -.36f, 22));

    /// <summary>Which of Eva's blows this is. Her chain has five, as every knight's (Hero.Combo and Kicks, both look the same with a sword).</summary>
    public static Blow Eva(in Fighter.Strike s, bool joined) => s.art == Fighter.Art.Call ? joined ? EvaCloses : Shelters : s.pose switch { "parry" => Parries, "behind" => Pierces, "doom" => Dooms, _ => null } ?? (s.name, s.pose) switch
    {
        ("hit1", _) or ("hit4", "snap") => Cut, ("hit2", _) or ("hit6", "low") => Sweep, ("hit9", _) or ("hit4", _) => Shears, ("hit3", _) or ("hit6", _) => Rise, _ => Fell,
    };

    // ---------------------------------------------------------------- Mor

    public static readonly Pose
        MorStands = M(H(-.01f, .945f), 0, 60, 0, 64, P(.78f, -.20f, .04f), P(0, -1, .1f), P(.22f, 1, .20f), P(.40f, -.1f, .2f), P(-.8f, -.5f, .5f), .02f, .18f, -.18f),
        MorSinks = M(H(-.01f, .925f), 0, 60, 1, 65, P(.77f, -.24f, .04f), P(0, -1, .1f), P(.25f, 1, .20f), P(.40f, -.1f, .2f), P(-.8f, -.5f, .5f), .02f, .18f, -.18f, 9),
        /// <summary>The bow across before her.</summary>
        MorBlocks = M(H(-.08f, .86f), 0, 56, 2, 54, P(.66f, .04f, .08f), P(-.1f, -1, .1f), P(-.30f, 1, .55f), P(.44f, .10f, .20f), P(-.4f, -1, .4f), -1, .26f, -.32f, 14),
        /// <summary>After the last enemy: both hands behind her back.</summary>
        MorWon = new() { hip = H(0, .975f), pelvis = -1, turn = 66, chest = -2, twist = 66, lead = P(-.30f, -.76f, -.20f), leadElbow = P(-.2f, -.4f, -1), rear = P(-.44f, -.70f, .04f), rearElbow = P(-.5f, -.3f, 1), leadFoot = P(.08f, 0, -.03f), rearFoot = P(-.10f, 0, .05f), leadKnee = P(.9f, 0, .4f), rearKnee = P(.5f, 0, .9f), leadHeel = 6, open = .6f };

    public static readonly Blow
        /// <summary>One calm shot: the arm out, the string to her cheek, the hand springs open.</summary>
        Shot = new()
        {
            part = Blow.Part.LeadHand,
            coil = M(H(-.05f, .92f), -1, 74, -3, 86, P(1, .06f, 0), P(0, -1, .2f), P(.02f, 1, .12f), P(-.1f, .1f, .2f), P(-1, .15f, .3f), SpiritHand.Full, .24f, -.24f),
            hit = M(H(-.03f, .92f), 1, 76, 0, 92, P(1, .06f, 0), P(0, -1, .2f), P(.22f, 1, .10f), P(-.62f, .14f, .26f), P(-1, .3f, .3f), -1, .24f, -.24f, 10),
        },
        /// <summary>Somebody is too close: she pushes him off with the bow.</summary>
        Shove = new()
        {
            part = Blow.Part.LeadHand,
            coil = M(H(-.12f, .88f), 0, 44, 2, 32, P(.34f, -.04f, .14f), P(-.7f, -.7f, .1f), P(-.10f, 1, .30f), P(.36f, -.1f, .20f), P(-.7f, -.7f, .4f), -1, .24f, -.32f, 12),
            hit = M(H(.10f, .88f), 6, 70, 9, 78, P(1, .02f, 0), P(0, -1, .1f), P(.10f, 1, .16f), P(-.36f, -.40f, .30f), P(-1, -.1f, .4f), -1, .38f, -.36f, 26),
        },
        /// <summary>Full Circle: she lowers the bow, then holds it up, the other hand open to the sky.</summary>
        MorCloses = new()
        {
            part = Blow.Part.LeadHand,
            coil = M(H(-.03f, .89f), 5, 66, 12, 66, P(.52f, -.58f, .10f), P(-.1f, -.8f, -.4f), P(.88f, .30f, .36f), P(.36f, -.46f, .28f), P(-.7f, -.6f, .4f), -1, .18f, -.20f),
            hit = M(H(0, .98f), -3, 68, -9, 68, P(.52f, .80f, .02f), P(.4f, -.7f, -.4f), P(-.72f, .66f, .10f), P(-.30f, .84f, .24f), P(-.8f, .1f, .5f), -1, .14f, -.16f, 14),
        },
        /// <summary>Last Snow: one arrow, far up; it comes down again as the circle.</summary>
        Skyward = new()
        {
            part = Blow.Part.LeadHand,
            coil = M(H(-.07f, .90f), -7, 74, -15, 84, P(.66f, .74f, 0), P(.5f, -.8f, .2f), P(-.72f, .68f, .10f), P(-.3f, 0, .2f), P(-1, -.3f, .4f), SpiritHand.Full, .24f, -.26f, 10),
            hit = M(H(-.05f, .92f), -6, 76, -13, 88, P(.66f, .74f, 0), P(.5f, -.8f, .2f), P(-.52f, .84f, .10f), P(-.60f, -.34f, .30f), P(-1, .1f, .4f), -1, .24f, -.26f, 14),
        };

    /// <summary>Which of Mor's blows this is.</summary>
    public static Blow Mor(in Fighter.Strike s, bool joined) => s.art == Fighter.Art.Call ? joined ? MorCloses : Skyward : s.art == Fighter.Art.Bolt ? Shot : Shove;

    /// <summary>Standing there outside a fight: 0 to 1 is one breath.</summary>
    public static Pose Stands(bool eva, float breath, Pose into) => eva ? Pose.Mix(EvaStands, EvaSinks, breath, into) : Pose.Mix(MorStands, MorSinks, breath, into);

    // ---------------------------------------------------------------- calls: a skill that is no blow. Only arms and chest are taken from these, so they also fit over a walk.

    public static readonly Blow
        /// <summary>Tipping Scale: the two are the pans of a scale, Eva's hand goes up with the ring, Mor's with nothing in it, the weapons go down.</summary>
        EvaWeighs = new() { coil = E(H(-.02f, .90f), 2, 56, 5, 56, P(.60f, -.36f, .10f), P(-.1f, -1, -.1f), P(.2f, .97f, .1f), P(-.34f, -.70f, .36f), P(-1, -.2f, .5f), P(-.86f, -.16f, .48f), .26f, -.24f), hit = E(H(-.02f, .95f), 0, 58, -5, 58, P(.62f, .70f, .06f), P(.3f, -.9f, -.3f), P(.1f, 1, .05f), P(-.40f, -.78f, .36f), P(-1, -.2f, .5f), P(-.66f, -.52f, .54f), .22f, -.22f) },
        MorWeighs = new() { coil = M(H(-.01f, .93f), 1, 62, 4, 64, P(.70f, -.30f, .06f), P(0, -1, 0), P(.40f, .9f, .2f), P(.30f, -.50f, .40f), P(-.6f, -.7f, .5f), -1, .16f, -.18f), hit = M(H(-.01f, .96f), 0, 64, -4, 66, P(.62f, -.64f, .08f), P(-.1f, -.8f, -.4f), P(.74f, .60f, .28f), P(-.42f, .56f, .40f), P(-.7f, -.7f, .4f), -1, .14f, -.16f) },
        /// <summary>Come and Try: the ring drawn in, then both arms open, the blade raised for all to see and the chin up.</summary>
        Dares = new() { coil = E(H(-.06f, .87f), 4, 50, 9, 46, P(.44f, .02f, .12f), P(-.5f, -1, .1f), P(1, 0, .1f), P(-.30f, -.46f, .44f), P(-.9f, -.2f, .6f), P(-.50f, .50f, .50f), .30f, -.30f), hit = E(H(.03f, .93f), -2, 62, -9, 66, P(.84f, .04f, -.34f), P(-.1f, -1, -.2f), P(.96f, .10f, .20f), P(-.40f, .74f, .36f), P(-.9f, .1f, .5f), P(-.42f, .90f, .06f), .30f, -.28f) },
        /// <summary>Numbered Days: a hand from her lips out towards them, as if she blew something off it.</summary>
        Counts = new() { coil = M(H(-.02f, .94f), 1, 62, 4, 64, P(.62f, -.50f, .06f), P(0, -1, -.1f), P(.55f, .80f, .2f), P(.44f, .20f, .10f), P(-.1f, -1, .5f), -1, .16f, -.18f), hit = M(H(.01f, .95f), 2, 56, 4, 48, P(.40f, -.70f, .02f), P(-.3f, -.8f, -.3f), P(.80f, .50f, .2f), P(.92f, .14f, .20f), P(0, -1, .5f), -1, .20f, -.18f) };

    // ---------------------------------------------------------------- on the way

    public static readonly Pose
        EvaDips = E(H(-.10f, .76f), 10, 54, 18, 54, P(.18f, -.50f, -.22f), P(-.9f, -.3f, -.4f), P(-.62f, -.10f, -.78f), P(-.46f, -.56f, .36f), P(-1, 0, .5f), P(-.92f, .04f, .40f), .28f, -.32f, 26),
        EvaDarts = Off(E(H(.10f, .76f), 20, 50, 32, 50, P(-.24f, -.46f, -.34f), P(-.9f, .3f, -.5f), P(-.95f, .14f, -.28f), P(-.58f, -.40f, .34f), P(-.9f, .3f, .5f), P(-.96f, .16f, .24f), .34f, -.44f, 48)),
        MorDips = M(H(-.08f, .80f), 8, 58, 14, 60, P(.44f, -.46f, .08f), P(-.4f, -.9f, 0), P(.78f, .58f, .20f), P(-.36f, -.50f, .30f), P(-1, 0, .4f), -1, .24f, -.30f, 22),
        MorDarts = Off(M(H(.08f, .82f), 14, 54, 24, 56, P(.40f, -.50f, .06f), P(-.5f, -.8f, -.1f), P(.86f, .46f, .20f), P(-.60f, -.44f, .26f), P(-.9f, .3f, .4f), -1, .32f, -.44f, 46));
    /// <summary>Both feet leave the floor a little, the stride stays small under the skirt.</summary>
    static Pose Off(Pose p) { p.leadFoot.y = .10f; p.rearFoot.y = .16f; p.leadHeel = -8; return p; }
    /// <summary>The way to a blow: down (0 to 1), off along the floor (0 to 1), then drawn up for the blow already (0 to 1).</summary>
    public static Pose Darts(Pose from, bool eva, float down, float off, float halt, Pose coil)
    {
        static float S(float t) => Mathf.SmoothStep(0, 1, t); Pose dips = eva ? EvaDips : MorDips, darts = eva ? EvaDarts : MorDarts; if (down < 1) return Pose.Mix(from, dips, S(down)); if (halt <= 0 || coil == null) return Pose.Mix(dips, darts, S(off));
        var stop = Pose.Mix(coil, coil, 0); stop.hip = H(-.06f, .87f); stop.leadFoot = P(.30f, 0, -.05f); stop.leadHeel = -6; return Pose.Mix(darts, stop, S(halt));
    }

    /// <summary>Over the common walk or run: Eva lets both blades trail behind her, Mor carries the bow low beside her. The free arm swings as it did.</summary>
    public static Pose Carried(Pose run, bool eva)
    {
        var p = Pose.Mix(run, run, 0); float swing = run.rear.x; p.aim = 1;
        if (eva) { p.lead = P(-.10f, -.52f, -.28f) + P(.14f, .04f) * run.lead.x; p.leadElbow = P(-1, 0, -.5f); p.palm = P(-.88f, .04f + .05f * run.lead.x, -.42f).normalized; p.ward = 1; p.rear = P(-.50f, -.60f, .34f) + P(.10f, .03f) * swing; p.rearElbow = P(-1, .1f, .5f); p.staff = P(-.90f, .02f + .05f * swing, .42f).normalized; p.open = 0; }
        else { p.lead = P(.34f, -.62f, .02f) + P(.10f, .03f) * run.lead.x; p.leadElbow = P(-.6f, -.7f, -.3f); p.staff = P(.80f, .56f, .20f).normalized; p.both = 0; }
        return p;
    }
    /// <summary>Over the common dodge: the weapons stay with her and the blade on the outside.</summary>
    public static Pose Slips(Pose dodge, bool eva) => eva ? dodge.Armed(EvaBlocks) : dodge.Armed(MorBlocks);
}
