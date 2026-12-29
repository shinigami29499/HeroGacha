using UnityEngine;

/// <summary>Evamor's own key poses. Eva, the elder, stands in front: the ring of light held out before her with an open hand, the long blade low behind her; her blows are wide and plain. Mor, the younger, stands upright and light behind her and draws a bow of smoke; nothing in her hurries.
/// Shield and bow are always in the hand nearer to the enemy (SpiritHand.cs), so every pose stands here once. Counted as in Poses.cs: x to the enemy, y up, z to the viewer. No wide splits and nothing that lifts a skirt.</summary>
public static class EvamorMoves
{
    static Vector2 H(float x, float y) => new(x, y);
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);

    /// <summary>Eva: ring: where the open hand is, palm: where it looks; blade: the fist, point: where the blade points.</summary>
    static Pose E(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 ring, Vector3 ringElbow, Vector3 palm, Vector3 blade, Vector3 bladeElbow, Vector3 point, float front, float back, float heel = 8, float ward = 1) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, lead = ring, leadElbow = ringElbow, palm = palm.normalized, ward = ward, rear = blade, rearElbow = bladeElbow, staff = point.normalized, aim = 1,
        leadFoot = P(front, 0, -.05f), rearFoot = P(back, 0, .07f), rearHeel = heel, leadKnee = P(1, 0, .14f), rearKnee = P(.45f, 0, 1),
    };
    /// <summary>Mor: bow: the hand that holds it, limb: where its upper end points; free: the other hand; drawn: metres the string is drawn back, less than 0: the hand is not at the string.</summary>
    static Pose M(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 bow, Vector3 bowElbow, Vector3 limb, Vector3 free, Vector3 freeElbow, float drawn, float front, float back, float heel = 6) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, lead = bow, leadElbow = bowElbow, staff = limb.normalized, aim = 1, rear = free, rearElbow = freeElbow, both = drawn < 0 ? 0 : 1, above = Mathf.Max(0, drawn),
        leadFoot = P(front, 0, -.04f), rearFoot = P(back, 0, .06f), rearHeel = heel, leadKnee = P(1, 0, .2f), rearKnee = P(.4f, 0, 1),
    };
    static Blow Sword(float swing, Pose coil, Pose way, Pose hit) => new() { part = Blow.Part.RearHand, swing = swing, coil = coil, way = way, hit = hit };

    // ---------------------------------------------------------------- Eva

    public static readonly Pose
        EvaStands = E(H(-.02f, .92f), 1, 48, 2, 46, P(.80f, .10f, .10f), P(0, -1, .1f), P(1, .05f, .22f), P(-.34f, -.70f, .36f), P(-1, -.2f, .5f), P(-.86f, -.16f, .48f), .28f, -.26f),
        EvaSinks = E(H(-.01f, .895f), 1, 48, 3, 47, P(.79f, .06f, .10f), P(0, -1, .1f), P(1, .05f, .22f), P(-.34f, -.73f, .36f), P(-1, -.2f, .5f), P(-.86f, -.20f, .48f), .28f, -.26f, 11),
        /// <summary>Behind the ring: closer to her, the weight on both feet.</summary>
        EvaBlocks = E(H(-.05f, .84f), 5, 50, 9, 48, P(.66f, .16f, .10f), P(-.1f, -1, -.1f), P(1, .02f, .08f), P(-.40f, -.60f, .36f), P(-1, -.2f, .5f), P(-.88f, .02f, .46f), .32f, -.34f, 16),
        /// <summary>After the last enemy: a hand held out low for her sister, the other on her heart.</summary>
        EvaWon = new() { hip = H(-.01f, .97f), pelvis = 0, turn = 60, chest = -1, twist = 60, lead = P(.40f, -.74f, .22f), leadElbow = P(-.3f, -.6f, -.5f), rear = P(.30f, -.24f, .22f), rearElbow = P(-.6f, -.8f, .4f), leadFoot = P(.12f, 0, -.03f), rearFoot = P(-.12f, 0, .05f), leadKnee = P(.9f, 0, .4f), rearKnee = P(.5f, 0, .9f), open = 1 };

    public static readonly Blow
        /// <summary>From high behind her down across the enemy.</summary>
        Cut = Sword(150,
            E(H(-.12f, .85f), -4, 62, -6, 86, P(.70f, .02f, .02f), P(0, -1, .1f), P(1, .05f, .2f), P(-.30f, .66f, .36f), P(-1, .3f, .6f), P(-.58f, .74f, .28f), .30f, -.34f, 12),
            E(H(.04f, .84f), 3, 46, 4, 44, P(.40f, -.10f, -.10f), P(-.4f, -.9f, -.2f), P(1, 0, .2f), P(.50f, .60f, .34f), P(-.2f, .1f, 1), P(.52f, .82f, .20f), .42f, -.38f, 22, .6f),
            E(H(.13f, .80f), 8, 28, 13, 8, P(.05f, -.34f, -.30f), P(-.7f, -.6f, -.3f), P(1, 0, .2f), P(.86f, -.20f, .12f), P(0, -.8f, .6f), P(.88f, -.34f, .26f), .46f, -.42f, 30, .3f)),
        /// <summary>The way back: from the far side low across to ours.</summary>
        Sweep = Sword(-70,
            E(H(-.04f, .80f), 6, 30, 12, 0, P(.30f, .02f, -.20f), P(-.6f, -.8f, -.2f), P(1, 0, .2f), P(.52f, -.40f, -.26f), P(.2f, -.6f, .8f), P(.30f, -.24f, -.92f), .40f, -.38f, 18, .5f),
            E(H(.06f, .82f), 5, 46, 8, 34, P(.20f, -.02f, -.24f), P(-.7f, -.7f, -.2f), P(1, 0, .2f), P(.86f, -.16f, -.02f), P(.1f, -.8f, .6f), P(.94f, -.06f, -.34f), .42f, -.40f, 20, .4f),
            E(H(.10f, .84f), 3, 66, 4, 78, P(.26f, -.08f, -.16f), P(-.6f, -.8f, -.2f), P(1, 0, .2f), P(.62f, .10f, .72f), P(-.1f, -.7f, .7f), P(.62f, .16f, .76f), .42f, -.40f, 22, .5f)),
        /// <summary>The ring driven into the enemy with the whole body behind it.</summary>
        Bash = new()
        {
            part = Blow.Part.LeadHand,
            coil = E(H(-.14f, .80f), 4, 40, 8, 26, P(.36f, .06f, .14f), P(-.7f, -.8f, .1f), P(1, .02f, .05f), P(-.46f, -.50f, .36f), P(-1, -.1f, .5f), P(-.88f, .06f, .46f), .30f, -.38f, 14),
            hit = E(H(.18f, .80f), 9, 70, 14, 80, P(1, .08f, 0), P(0, -1, -.1f), P(1, .02f, .05f), P(-.66f, -.34f, .30f), P(-.8f, .2f, .5f), P(-.90f, .14f, .40f), .50f, -.46f, 34),
        },
        /// <summary>From low behind her up through the enemy.</summary>
        Rise = Sword(20,
            E(H(-.10f, .76f), 10, 60, 18, 78, P(.66f, .06f, .04f), P(0, -1, .1f), P(1, .05f, .2f), P(-.52f, -.62f, .38f), P(-1, 0, .5f), P(-.80f, -.30f, .52f), .34f, -.36f, 18),
            E(H(.04f, .80f), 6, 42, 10, 40, P(.34f, -.10f, -.10f), P(-.5f, -.9f, -.2f), P(1, 0, .2f), P(.36f, -.72f, .46f), P(-.7f, -.3f, .7f), P(.70f, -.40f, .58f), .42f, -.38f, 24, .5f),
            E(H(.12f, .92f), -2, 30, -6, 14, P(.04f, -.32f, -.26f), P(-.7f, -.6f, -.3f), P(1, 0, .2f), P(.72f, .56f, .16f), P(.2f, -.7f, .7f), P(.62f, .76f, .14f), .40f, -.38f, 34, .3f)),
        /// <summary>The last and heaviest: high over her head, then straight down.</summary>
        Fell = Sword(172,
            E(H(-.10f, .93f), -8, 56, -13, 64, P(.46f, .66f, .02f), P(.2f, -.6f, -.6f), P(.8f, .6f, .1f), P(-.12f, .92f, .26f), P(-.9f, .2f, .6f), P(-.70f, .66f, .16f), .26f, -.32f, 20),
            E(H(.06f, .86f), 4, 44, 6, 40, P(.36f, .10f, -.14f), P(-.4f, -.8f, -.3f), P(1, 0, .2f), P(.46f, .80f, .26f), P(-.1f, .3f, 1), P(.52f, .84f, .10f), .46f, -.40f, 28, .5f),
            E(H(.18f, .70f), 14, 32, 25, 18, P(.02f, -.30f, -.28f), P(-.7f, -.6f, -.3f), P(1, 0, .2f), P(.82f, -.34f, .10f), P(-.1f, -.7f, .7f), P(.92f, -.34f, .10f), .54f, -.46f, 38, .3f)),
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
    public static Blow Eva(in Fighter.Strike s, bool joined) => s.art == Fighter.Art.Call ? joined ? EvaCloses : Shelters : (s.name, s.pose) switch
    {
        ("hit1", _) or ("hit4", "snap") => Cut, ("hit2", _) or ("hit6", "low") => Sweep, ("hit9", _) or ("hit4", _) => Bash, ("hit3", _) or ("hit6", _) => Rise, _ => Fell,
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
        EvaDips = E(H(-.10f, .78f), 8, 54, 14, 54, P(.62f, .08f, .08f), P(-.1f, -1, 0), P(1, .02f, .12f), P(-.46f, -.56f, .36f), P(-1, 0, .5f), P(-.92f, .04f, .40f), .28f, -.32f, 24),
        EvaDarts = Off(E(H(.10f, .80f), 16, 50, 26, 52, P(.86f, .10f, .06f), P(0, -1, 0), P(1, .02f, .10f), P(-.58f, -.40f, .34f), P(-.9f, .3f, .5f), P(-.97f, .08f, .24f), .34f, -.46f, 48)),
        MorDips = M(H(-.08f, .80f), 8, 58, 14, 60, P(.44f, -.46f, .08f), P(-.4f, -.9f, 0), P(.78f, .58f, .20f), P(-.36f, -.50f, .30f), P(-1, 0, .4f), -1, .24f, -.30f, 22),
        MorDarts = Off(M(H(.08f, .82f), 14, 54, 24, 56, P(.40f, -.50f, .06f), P(-.5f, -.8f, -.1f), P(.86f, .46f, .20f), P(-.60f, -.44f, .26f), P(-.9f, .3f, .4f), -1, .32f, -.44f, 46));
    /// <summary>Both feet leave the floor a little, the stride stays small under the skirt.</summary>
    static Pose Off(Pose p) { p.leadFoot.y = .10f; p.rearFoot.y = .16f; p.leadHeel = -8; return p; }
    /// <summary>The way to a blow: down behind the ring (0 to 1), off along the floor (0 to 1), then drawn up for the blow already (0 to 1).</summary>
    public static Pose Darts(Pose from, bool eva, float down, float off, float halt, Pose coil)
    {
        static float S(float t) => Mathf.SmoothStep(0, 1, t); Pose dips = eva ? EvaDips : MorDips, darts = eva ? EvaDarts : MorDarts; if (down < 1) return Pose.Mix(from, dips, S(down)); if (halt <= 0 || coil == null) return Pose.Mix(dips, darts, S(off));
        var stop = Pose.Mix(coil, coil, 0); stop.hip = H(-.06f, .87f); stop.leadFoot = P(.30f, 0, -.05f); stop.leadHeel = -6; return Pose.Mix(darts, stop, S(halt));
    }

    /// <summary>Over the common walk or run: Eva keeps the ring before her and the blade trails behind, Mor carries the bow low beside her. The free arm swings as it did.</summary>
    public static Pose Carried(Pose run, bool eva)
    {
        var p = Pose.Mix(run, run, 0); float swing = run.rear.x; p.aim = 1;
        if (eva) { p.lead = P(.66f, -.04f, .12f) + P(.08f, .03f) * run.lead.x; p.leadElbow = P(-.2f, -1, .1f); p.palm = P(1, .05f, .25f).normalized; p.ward = .9f; p.rear = P(-.50f, -.60f, .34f) + P(.10f, .03f) * swing; p.rearElbow = P(-1, .1f, .5f); p.staff = P(-.90f, .02f + .05f * swing, .42f).normalized; p.open = 0; }
        else { p.lead = P(.34f, -.62f, .02f) + P(.10f, .03f) * run.lead.x; p.leadElbow = P(-.6f, -.7f, -.3f); p.staff = P(.80f, .56f, .20f).normalized; p.both = 0; }
        return p;
    }
    /// <summary>Over the common dodge: the weapons stay with her and the blade on the outside.</summary>
    public static Pose Slips(Pose dodge, bool eva) => eva ? dodge.Armed(EvaBlocks) : dodge.Armed(MorBlocks);
}
