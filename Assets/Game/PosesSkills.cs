using UnityEngine;
using System.Collections.Generic;

/// <summary>Key poses of the skills and of the second shots, one for each (owner, 27 December 2026: "each other skill should have 1 animation"). Written by the design team; how a Blow is built stands in Poses.cs. The fight team names them on the strikes: pose = "...". Asked before Poses.blows.</summary>
public static partial class Poses
{
    /// <summary>Lin under her Fire Dome: down from standing into a deep crouch block, and held while the dome stands (owner, 28 December 2026: "refer this motion. like from standing then like that. dom should be smaller"). The lead forearm lies across before the chest, the rear arm trails low behind, no sword or shield.
    /// DomeBreath is the same crouch a breath higher, to mix softly to and fro. Read off the owner's recording of a crouch block; the recording itself is not used.</summary>
    public static readonly Pose
        DomeCrouch = new() { hip = H(.06f, .40f), pelvis = 13, turn = 40, chest = 34, twist = 68, roll = 14, lead = P(.51f, -.10f, .40f), leadElbow = P(.61f, -.06f, -.79f), rear = P(-.74f, -.60f, .16f), rearElbow = P(-.56f, .58f, -.59f), leadFoot = P(.36f, 0, -.23f), rearFoot = P(-.36f, 0, .23f), rearHeel = 32, leadKnee = P(1, 0, .05f), rearKnee = P(.26f, 0, .96f) },
        DomeBreath = new() { hip = H(.06f, .425f), pelvis = 12, turn = 40, chest = 31, twist = 68, roll = 13, lead = P(.51f, -.08f, .40f), leadElbow = P(.61f, -.06f, -.79f), rear = P(-.74f, -.62f, .16f), rearElbow = P(-.56f, .58f, -.59f), leadFoot = P(.36f, 0, -.23f), rearFoot = P(-.36f, 0, .23f), rearHeel = 32, leadKnee = P(1, 0, .05f), rearKnee = P(.26f, 0, .96f) };

    /// <summary>Lin blocks by chance: she raises both forearms out of her guard into the way of the blow (owner, 28 December 2026: "She should raise hand to block the attack if it is triggered as default block"). Upright forearms close together before chin and face, elbows in, fists no higher than the brow: hands above the head were taken out the same day ("hand raise too high look weird"). Against a low blow the arms close before chest and belly and she sinks deeper. Only Lin; the others stand in Cover.</summary>
    public static readonly Pose
        Raised = new() { hip = H(-.06f, .84f), pelvis = 3, turn = 50, chest = 6, twist = 44, lead = P(.50f, .44f, .10f), leadElbow = P(.30f, -1, -.20f), rear = P(.46f, .36f, .04f), rearElbow = P(.30f, -1, .25f), leadFoot = P(.33f, 0, -.10f), rearFoot = P(-.36f, 0, .10f), rearHeel = 30, leadKnee = P(1, 0, .22f), rearKnee = P(.35f, 0, 1) },
        RaisedLow = new() { hip = H(-.06f, .74f), pelvis = 5, turn = 50, chest = 14, twist = 44, lead = P(.54f, -.12f, .10f), leadElbow = P(.30f, -1, -.20f), rear = P(.50f, -.20f, .04f), rearElbow = P(.30f, -1, .25f), leadFoot = P(.34f, 0, -.09f), rearFoot = P(-.40f, 0, .10f), rearHeel = 34, leadKnee = P(1, 0, .22f), rearKnee = P(.35f, 0, 1) },
        RaisedJolt = Shaken(Raised), RaisedLowJolt = Shaken(RaisedLow);
    /// <summary>The blow lands on the raised arms and jolts her back: hips and chest give, the arms are pressed towards her, the front toes lift.</summary>
    static Pose Shaken(Pose p) { var q = Pose.Mix(p, p, 0); q.hip += new Vector2(-.11f, -.03f); q.pelvis -= 9; q.chest -= 14; q.turn += 6; q.twist += 6; q.lead.x -= .10f; q.rear.x -= .08f; q.leadHeel = -12; q.rearHeel -= 12; return q; }

    // Lin's boxing stance, after Ali (owner, 29 December 2026: "i would pick ally"; Design/BOXING.md): tall, light on the balls of her feet, both fists up in front of the chin, the front one a little ahead with its elbow bent (owner, the same day, of the long front arm and wide feet: "this look weird"), so that her face is free. Hips over the middle of a stance a good shoulder wide, the back knee turned out and the chest open to us: from the high camera of the fight a narrow stance with both knees ahead looked as if she sat (30 December 2026). Hips and chest stand straight (owner, the same day: "stand straight don't till left or right"): half turned, every degree she bends forward shows as a lean to the side from her front.
    // BoxerLow is the bottom of her bounce, on soft knees.
    public static readonly Pose
        Boxer = new() { hip = H(.01f, .87f), pelvis = 1, turn = 58, chest = 1.5f, twist = 62, lead = P(.60f, .08f, .14f), leadElbow = P(.10f, -1, .10f), rear = P(.34f, .03f, .42f), rearElbow = P(-.30f, -1, .50f), leadFoot = P(.35f, 0, -.06f), rearFoot = P(-.33f, 0, .10f), rearHeel = 24, leadKnee = P(1, 0, .25f), rearKnee = P(.15f, 0, 1) },
        BoxerLow = new() { hip = H(.01f, .77f), pelvis = 1, turn = 60, chest = 1.8f, twist = 65, lead = P(.50f, -.04f, .14f), leadElbow = P(.10f, -1, .10f), rear = P(.34f, .01f, .42f), rearElbow = P(-.30f, -1, .50f), leadFoot = P(.35f, 0, -.06f), rearFoot = P(-.33f, 0, .10f), rearHeel = 18, leadKnee = P(1, 0, .25f), rearKnee = P(.15f, 0, 1) };

    /// <summary>Lin stands and waits: a light, springy bounce from foot to foot, down on the loaded foot and up between the two, the heel of the other one off the floor; the hands ride it and hold the guard, without pawing at the air. Hips and chest stay over the feet. Written into a pose the caller owns. t: seconds.</summary>
    public static Pose Bounce(float t, Pose into)
    {
        float over = Mathf.Sin(t * 7.2f), low = over * over; Pose.Mix(Boxer, BoxerLow, low, into);
        into.hip.x += .035f * over; into.leadHeel += 26 * Mathf.Max(0, -over); into.rearHeel += 24 * Mathf.Max(0, over); into.twist += 4 * Mathf.Sin(t * 3);
        into.lead.x += .02f * Mathf.Sin(t * 3.6f); into.lead.y += .03f * Mathf.Sin(t * 5.3f + 1); into.rear.x += .03f * Mathf.Sin(t * 3 + 1); into.rear.y += .03f * Mathf.Sin(t * 6 + 2); return into;
    }

    // The block stance (owner, 28 December 2026: "Mele char that csn block should have block stance"). The fight team lays arms, chest and head over whatever the legs do.
    // Only the knight: shield arm in front at chin height, weapon hand back. Warriors block from their ordinary guard (owner, the same day: "remove curreny block posture as it hand raise too high look weird").
    public static readonly Pose
        ShieldBlock = new() { hip = H(-.03f, .84f), pelvis = 2, turn = 44, chest = 3, twist = 40, lead = P(.67f, .23f, .25f), leadElbow = P(-.1f, -.45f, -1), rear = P(-.24f, -.64f, .34f), rearElbow = P(-1, -.35f, .5f), leadFoot = P(.38f, 0, -.12f), rearFoot = P(-.36f, 0, .10f), rearHeel = 16, leadKnee = P(1, 0, .22f), rearKnee = P(.18f, 0, 1) };

    /// <summary>ShieldBlock over a walk or a run.</summary>
    public static Pose ShieldBlocked(Pose run)
    {
        var p = Pose.Mix(run, run, 0); p.chest = run.chest + 8;
        p.lead = P(.80f, .19f, .29f); p.rear = P(-.38f, -.60f, .27f); p.leadElbow = P(-.1f, -.45f, -1); p.rearElbow = P(-1, -.35f, .5f);
        return p;
    }

    // Reinhart wears his round shield on the left arm and has no blade code, so facing left that is his rear arm: a guard for each way. The shield before chin and chest, the sword low and back, ready to thrust.
    public static readonly Pose
        RoundRight = new() { hip = H(-.03f, .82f), pelvis = 3, turn = 20, chest = 6, twist = 30, lead = P(.60f, .12f, -.02f), leadElbow = P(.1f, -.7f, -.8f), rear = P(-.22f, -.66f, .36f), rearElbow = P(-1, -.2f, .4f), leadFoot = P(.40f, 0, -.12f), rearFoot = P(-.38f, 0, .12f), rearHeel = 18, leadKnee = P(1, 0, .22f), rearKnee = P(.18f, 0, 1) },
        RoundLeft = new() { hip = H(-.03f, .82f), pelvis = 3, turn = -20, chest = 6, twist = -30, lead = P(-.22f, -.66f, -.36f), leadElbow = P(-1, -.2f, -.4f), rear = P(.60f, .12f, .02f), rearElbow = P(.1f, -.7f, .8f), leadFoot = P(.40f, 0, -.12f), rearFoot = P(-.38f, 0, .12f), rearHeel = 18, leadKnee = P(1, 0, -.22f), rearKnee = P(.18f, 0, -1) };

    static readonly Dictionary<string, Blow> skills = new()
    {
        // Celestia's second shot (her first is the lead straight): the rear palm is gathered at the hip and pushed out from the heart, the lead arm held back and low.
        ["shoot2"] = new()
        {
            part = Blow.Part.RearHand,
            coil = new() { hip = H(-.14f, .80f), pelvis = -4, turn = 78, chest = -8, twist = 96, lead = P(.56f, .06f, .18f), rear = P(-.22f, -.34f, .36f), leadElbow = P(0, -1, .3f), rearElbow = P(-1, .1f, .4f), leadFoot = P(.34f, 0, -.08f), rearFoot = P(-.44f, 0, .10f), rearHeel = 10, leadKnee = P(1, 0, .3f), rearKnee = P(0, 0, 1), open = 1 },
            hit = new() { hip = H(.10f, .80f), pelvis = 8, turn = 36, chest = 16, twist = 18, lead = P(-.34f, -.42f, -.20f), rear = P(.96f, .12f, .02f), leadElbow = P(-.6f, -.6f, -.4f), rearElbow = P(0, -1, .4f), leadFoot = P(.48f, 0, -.08f), rearFoot = P(-.46f, 0, .10f), rearHeel = 36, open = 1 },
        },
        // Sanctuary: both hands folded before the heart, head over them, then both arms spread wide and low, palms out: a shelter opening to both sides.
        ["sanctuary"] = new()
        {
            part = Blow.Part.RearHand,
            coil = new() { hip = H(-.02f, .82f), pelvis = 8, turn = 74, chest = 22, twist = 74, lead = P(.20f, -.06f, .34f), rear = P(.14f, -.02f, .28f), leadElbow = P(.5f, -.8f, .4f), rearElbow = P(-.6f, -.8f, .4f), leadFoot = P(.30f, 0, -.04f), rearFoot = P(-.32f, 0, .08f), leadKnee = P(.9f, 0, .5f), rearKnee = P(0, 0, 1), open = .8f },
            hit = new() { hip = H(0, .94f), pelvis = -4, turn = 86, chest = -10, twist = 86, lead = P(.84f, -.06f, .24f), rear = P(-.82f, -.04f, .24f), leadElbow = P(.2f, -1, .1f), rearElbow = P(-.2f, -1, .1f), leadFoot = P(.38f, 0, -.04f), rearFoot = P(-.38f, 0, .06f), leadHeel = 8, rearHeel = 12, leadKnee = P(1, 0, .5f), rearKnee = P(-.3f, 0, 1), open = 1 },
        },
        // Return to Light, after the call: from both hands held high, the light is brought down and sent forward to the fallen with both palms.
        ["rebirth"] = new()
        {
            part = Blow.Part.RearHand,
            coil = new() { hip = H(-.04f, .96f), pelvis = -7, turn = 70, chest = -20, twist = 70, lead = P(.20f, .95f, .14f), rear = P(-.08f, .96f, .16f), leadElbow = P(.8f, 0, .5f), rearElbow = P(-.8f, 0, .5f), leadFoot = P(.24f, 0, -.04f), rearFoot = P(-.28f, 0, .06f), leadHeel = 20, rearHeel = 26, open = 1 },
            way = new() { hip = H(.02f, .90f), pelvis = 0, turn = 60, chest = -2, twist = 56, lead = P(.66f, .66f, .10f), rear = P(.44f, .72f, .08f), leadElbow = P(0, -.4f, 1), rearElbow = P(-.3f, -.4f, 1), leadFoot = P(.34f, 0, -.06f), rearFoot = P(-.34f, 0, .08f), rearHeel = 18, open = 1 },
            hit = new() { hip = H(.10f, .76f), pelvis = 12, turn = 50, chest = 28, twist = 44, lead = P(.92f, -.14f, .08f), rear = P(.84f, -.24f, -.16f), leadElbow = P(0, -1, .4f), rearElbow = P(-.3f, -1, -.2f), leadFoot = P(.50f, 0, -.08f), rearFoot = P(-.44f, 0, .10f), rearHeel = 30, open = 1 },
        },
        // Lin's punch out of her guard: a flat wide hook of the rear fist, round through everything in front.
        ["coverfist"] = new()
        {
            part = Blow.Part.RearHand, swing = 82,
            coil = new() { hip = H(-.22f, .64f), pelvis = 6, turn = 88, chest = 4, twist = 112, lead = P(.27f, .16f, -.18f), rear = P(-.56f, .06f, .44f), leadElbow = P(.1f, -1, .1f), rearElbow = P(-.9f, -.35f, .7f), leadFoot = P(.40f, 0, -.08f), rearFoot = P(-.56f, 0, .12f), rearHeel = 8, rearKnee = P(-.2f, 0, 1) },
            way = new() { hip = H(.04f, .62f), pelvis = 10, turn = 52, chest = 18, twist = 52, lead = P(.40f, .18f, .03f), rear = P(.40f, .10f, .90f), leadElbow = P(.2f, -1, -.1f), rearElbow = P(-.6f, .5f, 1), leadFoot = P(.58f, 0, -.08f), rearFoot = P(-.66f, 0, .12f), rearHeel = 34 },
            hit = new() { hip = H(.24f, .62f), pelvis = 10, turn = 4, chest = 20, twist = -30, lead = P(.65f, .08f, .08f), rear = P(.80f, .10f, -.44f), leadElbow = P(.3f, -1, -.2f), rearElbow = P(.1f, .5f, 1), leadFoot = P(.66f, 0, -.08f), rearFoot = P(-.66f, 0, .10f), rearHeel = 54, rearKnee = P(1, -.2f, .4f) },
        },
        // Lin's blow after an evade: still low from the step aside, the lead arm stays bent and drives up under the ribs, the other fist stays at the jaw.
        ["evadeblow"] = new()
        {
            part = Blow.Part.LeadHand, swing = 8,
            coil = new() { hip = H(-.04f, .72f), pelvis = 6, turn = 40, chest = 14, twist = 26, roll = 0, lead = P(.15f, -.31f, -.30f), rear = P(.27f, -.03f, .34f), leadElbow = P(-.6f, -1, -.2f), rearElbow = P(.2f, -1, .3f), leadFoot = P(.40f, 0, -.10f), rearFoot = P(-.46f, 0, .10f), rearHeel = 24 },
            way = new() { hip = H(.14f, .76f), pelvis = 5, turn = 62, chest = 10, twist = 62, lead = P(.45f, -.36f, -.05f), rear = P(.49f, 0, .24f), leadElbow = P(-.5f, -1, -.1f), rearElbow = P(.2f, -1, .3f), leadFoot = P(.52f, 0, -.08f), rearFoot = P(-.48f, 0, .10f), rearHeel = 36 },
            hit = new() { hip = H(.32f, .83f), pelvis = 3, turn = 84, chest = 6, twist = 106, lead = P(.68f, -.07f, -.01f), rear = P(.47f, .05f, .38f), leadElbow = P(-.2f, -1, -.4f), rearElbow = P(.2f, -1, .3f), leadFoot = P(.58f, 0, -.08f), rearFoot = P(-.46f, 0, .10f), rearHeel = 48, leadKnee = P(1, 0, .2f), rearKnee = P(.8f, 0, .8f) },
        },
        // Dragon Flame: in the air curled up with one fist raised far behind the head, landing in a wide deep stance, both fists driven into the floor in front.
        ["dragon"] = new()
        {
            part = Blow.Part.RearHand, swing = 172,
            coil = new() { hip = H(-.06f, .94f), pelvis = -14, turn = 86, chest = -30, twist = 108, roll = -6, lead = P(.66f, -.34f, .10f), rear = P(-.52f, .82f, .24f), leadElbow = P(0, -1, .4f), rearElbow = P(-.8f, .2f, .6f), leadFoot = P(.30f, -.46f, 0), leadFree = 1, leadHeel = 40, leadKnee = P(1, .7f, .2f), rearFoot = P(-.28f, -.50f, .14f), rearFree = 1, rearHeel = 60, rearKnee = P(.6f, -.4f, .7f) },
            hit = new() { hip = H(.04f, .36f), pelvis = 36, turn = 52, chest = 68, twist = 46, lead = P(.50f, -.90f, -.20f), rear = P(.40f, -.90f, .30f), leadElbow = P(.2f, .4f, -1), rearElbow = P(-.2f, .4f, 1), leadFoot = P(.60f, 0, -.16f), rearFoot = P(-.56f, 0, .20f), rearHeel = 40, leadKnee = P(1, 0, -.2f), rearKnee = P(.2f, -.2f, 1) },
        },
        // Lin's body hook with the back hand, to the liver: the weight drops onto the rear leg, then the hips turn in and the bent arm digs up under the ribs. The feet stay where they are.
        ["liver"] = new()
        {
            part = Blow.Part.RearHand, swing = 48,
            coil = new() { hip = H(-.14f, .63f), pelvis = 14, turn = 80, chest = 30, twist = 96, roll = 6, lead = P(.40f, .22f, -.09f), rear = P(.25f, -.26f, .43f), leadElbow = P(.1f, -1, 0), rearElbow = P(-.7f, -1, .3f), leadFoot = P(.42f, 0, -.10f), rearFoot = P(-.42f, 0, .10f), rearHeel = 10, leadKnee = P(1, 0, .25f), rearKnee = P(0, 0, 1) },
            hit = new() { hip = H(.34f, .66f), pelvis = 12, turn = 20, chest = 24, twist = -12, roll = -4, lead = P(.62f, .10f, .08f), rear = P(.72f, -.18f, -.12f), leadElbow = P(.2f, -1, -.2f), rearElbow = P(-.4f, -.7f, 1), leadFoot = P(.57f, 0, -.10f), rearFoot = P(-.44f, 0, .10f), rearHeel = 46, leadKnee = P(1, 0, .25f), rearKnee = P(1, -.2f, .4f) },
        },
        // Lin's own basics and knee (Design/BOXING.md): the free fist stays at the chin, the hooks stay bent, the head stays behind the front knee.
        // Front hook: the elbow comes up to shoulder height and the bent arm goes round with the hips.
        ["linhook"] = new()
        {
            part = Blow.Part.LeadHand, swing = -68,
            coil = new() { hip = H(-.06f, .80f), pelvis = 3, turn = 26, chest = 6, twist = 6, lead = P(.40f, .06f, -.18f), rear = P(.27f, -.03f, .34f), leadElbow = P(-.2f, -.6f, -1), rearElbow = P(.2f, -1, .3f), leadFoot = P(.33f, 0, -.13f), rearFoot = P(-.32f, 0, .11f), rearHeel = 24, leadKnee = P(1, 0, .22f), rearKnee = P(.35f, 0, 1) },
            way = new() { hip = H(.15f, .84f), pelvis = 2, turn = 60, chest = 5, twist = 62, lead = P(.52f, .12f, -.58f), rear = P(.26f, -.04f, .38f), leadElbow = P(-.6f, .05f, -1), rearElbow = P(.2f, -1, .3f), leadFoot = P(.44f, 0, -.12f), rearFoot = P(-.36f, 0, .10f), rearHeel = 34, leadHeel = 8, leadKnee = P(.9f, 0, .4f), rearKnee = P(.5f, 0, 1) },
            hit = new() { hip = H(.285f, .80f), pelvis = 3, turn = 94, chest = 5, twist = 120, lead = P(.77f, .17f, -.30f), rear = P(.26f, -.05f, .44f), leadElbow = P(-.2f, 0, -1), rearElbow = P(.1f, -1, .3f), leadFoot = P(.52f, 0, -.10f), rearFoot = P(-.36f, 0, .10f), rearHeel = 42, leadHeel = 12, leadKnee = P(.8f, 0, .6f), rearKnee = P(.8f, 0, .8f) },
        },
        // Back hand hook.
        ["backhook"] = new()
        {
            part = Blow.Part.RearHand, swing = 82,
            coil = new() { hip = H(-.14f, .80f), pelvis = 2, turn = 80, chest = 5, twist = 98, lead = P(.46f, .14f, -.02f), rear = P(.35f, .08f, .40f), leadElbow = P(.2f, -1, .1f), rearElbow = P(-.4f, -.5f, 1), leadFoot = P(.33f, 0, -.12f), rearFoot = P(-.35f, 0, .10f), rearHeel = 14, leadKnee = P(1, 0, .25f), rearKnee = P(.1f, 0, 1) },
            way = new() { hip = H(.08f, .83f), pelvis = 3, turn = 50, chest = 6, twist = 44, lead = P(.44f, .18f, .04f), rear = P(.61f, .12f, .49f), leadElbow = P(.2f, -1, -.1f), rearElbow = P(-.4f, .1f, 1), leadFoot = P(.44f, 0, -.10f), rearFoot = P(-.38f, 0, .10f), rearHeel = 34, leadKnee = P(1, 0, .2f), rearKnee = P(.6f, 0, .8f) },
            hit = new() { hip = H(.345f, .79f), pelvis = 4, turn = 12, chest = 6, twist = -30, lead = P(.52f, .16f, .10f), rear = P(.665f, .11f, -.22f), leadElbow = P(.3f, -1, -.2f), rearElbow = P(0, .15f, 1), leadFoot = P(.53f, 0, -.10f), rearFoot = P(-.38f, 0, .10f), rearHeel = 52, leadKnee = P(1, 0, .15f), rearKnee = P(1, -.1f, .4f) },
        },
        // Jab: straight out from the chin and back.
        ["leadjab"] = new()
        {
            part = Blow.Part.LeadHand,
            coil = new() { hip = H(-.12f, .84f), pelvis = 1, turn = 40, chest = 3, twist = 24, lead = P(.62f, -.02f, .08f), rear = P(.27f, -.03f, .34f), leadElbow = P(.1f, -1, 0), rearElbow = P(.3f, -1, .1f), leadFoot = P(.32f, 0, -.12f), rearFoot = P(-.32f, 0, .11f), rearHeel = 24, leadKnee = P(1, 0, .22f), rearKnee = P(.35f, 0, 1) },
            hit = new() { hip = H(.22f, .86f), pelvis = 3, turn = 76, chest = 5, twist = 98, lead = P(.97f, .19f, .02f), rear = P(.26f, -.04f, .40f), leadElbow = P(0, -1, .1f), rearElbow = P(.2f, -1, .2f), leadFoot = P(.52f, 0, -.08f), rearFoot = P(-.38f, 0, .09f), rearHeel = 40, leadKnee = P(1, 0, .2f), rearKnee = P(.7f, 0, .8f) },
        },
        // Karate roundhouse with the back leg, the end of attack 1 (owner, 28 December 2026: "more like karate round house kick"; Design/BOXING.md, "Kicks"). First the knee comes up at the side with the heel drawn to the seat, then the standing foot turns its heel to the enemy and the hips roll over until the shin lies level, and only then the foot snaps out. Home the same way.
        ["linkick"] = new()
        {
            part = Blow.Part.RearFoot, swing = 74,
            coil = new() { hip = H(.02f, .86f), pelvis = -5, turn = 34, chest = 4, twist = 46, lead = P(.36f, .18f, -.03f), rear = P(.48f, -.02f, .34f), leadElbow = P(.2f, -1, .1f), rearElbow = P(-.3f, -1, .5f), leadFoot = P(.12f, 0, -.05f), leadHeel = 12, leadKnee = P(.8f, 0, -.5f), rearFoot = P(-.02f, -.14f, .34f), rearFree = 1, rearHeel = 40, rearKnee = P(1, .55f, .50f) },
            way = new() { hip = H(.06f, .93f), pelvis = -17, turn = 4, chest = -16, twist = 30, lead = P(.32f, .13f, .06f), rear = P(.36f, -.40f, .48f), leadElbow = P(.3f, -1, 0), rearElbow = P(-.4f, -.8f, .7f), leadFoot = P(.05f, 0, -.02f), leadHeel = 24, leadKnee = P(-.1f, 0, -1), rearFoot = P(.20f, .08f, .36f), rearFree = 1, rearHeel = 52, rearKnee = P(1, .35f, -.10f) },
            hit = new() { hip = H(.16f, .97f), pelvis = -19, turn = -30, chest = -17, twist = 6, lead = P(.29f, .10f, .12f), rear = P(-.10f, -.60f, .32f), leadElbow = P(.3f, -1, -.1f), rearElbow = P(-.5f, -.5f, .8f), leadFoot = P(.02f, 0, 0), leadHeel = 30, leadKnee = P(-.30f, 0, -.95f), rearFoot = P(.91f, .14f, -.16f), rearFree = 1, rearHeel = 60, rearKnee = P(.1f, .75f, -.8f) },
            back = new() { hip = H(.02f, .90f), pelvis = -10, turn = 16, chest = -6, twist = 38, lead = P(.36f, .14f, 0), rear = P(.40f, -.24f, .42f), leadElbow = P(.2f, -1, 0), rearElbow = P(-.2f, -1, .6f), leadFoot = P(.10f, 0, -.04f), leadHeel = 12, leadKnee = P(.5f, 0, -.8f), rearFoot = P(.06f, -.08f, .36f), rearFree = 1, rearHeel = 44, rearKnee = P(1, .45f, .15f) },
        },
        // Low kick with the back leg, the second blow of attack 2: a small step out, the hips turn, the shin comes over and chops down into the thigh.
        ["linlow"] = new()
        {
            part = Blow.Part.RearFoot, swing = 112,
            coil = new() { hip = H(0, .87f), pelvis = 2, turn = 50, chest = 5, twist = 58, lead = P(.38f, .17f, -.04f), rear = P(.48f, .02f, .28f), leadElbow = P(.2f, -1, .1f), rearElbow = P(-.2f, -1, .4f), leadFoot = P(.24f, 0, -.18f), leadHeel = 6, leadKnee = P(1, 0, -.3f), rearFoot = P(-.12f, -.50f, .32f), rearFree = 1, rearHeel = 40, rearKnee = P(1, .3f, .6f) },
            way = new() { hip = H(.07f, .84f), pelvis = -4, turn = 24, chest = 2, twist = 40, lead = P(.35f, .15f, .02f), rear = P(.38f, -.38f, .46f), leadElbow = P(.3f, -1, 0), rearElbow = P(-.4f, -.8f, .7f), leadFoot = P(.20f, 0, -.17f), leadHeel = 14, leadKnee = P(.6f, 0, -.8f), rearFoot = P(.30f, .02f, .42f), rearFree = 1, rearHeel = 48, rearKnee = P(1, .4f, .1f) },
            hit = new() { hip = H(.15f, .74f), pelvis = -6, turn = -10, chest = 12, twist = 20, lead = P(.33f, .14f, .08f), rear = P(-.06f, -.64f, .34f), leadElbow = P(.3f, -1, -.1f), rearElbow = P(-.5f, -.5f, .8f), leadFoot = P(.17f, 0, -.16f), leadHeel = 18, leadKnee = P(1, 0, -.7f), rearFoot = P(.80f, -.09f, -.08f), rearFree = 1, rearHeel = 54, rearKnee = P(.4f, .7f, -.8f) },
            back = new() { hip = H(.02f, .88f), pelvis = 0, turn = 32, chest = 4, twist = 46, lead = P(.38f, .13f, 0), rear = P(.44f, -.20f, .38f), leadElbow = P(.2f, -1, 0), rearElbow = P(-.2f, -1, .6f), leadFoot = P(.22f, 0, -.17f), leadHeel = 8, leadKnee = P(.8f, 0, -.5f), rearFoot = P(.08f, -.42f, .34f), rearFree = 1, rearHeel = 44, rearKnee = P(1, .4f, .4f) },
        },
        // Side thrust kick with the front leg, the end of attack 2: side on, the knee drawn up across the belly, then the hips turn over and the heel is driven straight out while the body leans away. No spin: the owner took a spinning kick out (START.md).
        ["linside"] = new()
        {
            part = Blow.Part.LeadFoot,
            coil = new() { hip = H(-.08f, .86f), pelvis = -5, turn = 82, chest = 2, twist = 80, lead = P(.46f, .02f, .06f), rear = P(-.12f, -.03f, .42f), leadElbow = P(-.1f, -1, .2f), rearElbow = P(.2f, -1, .3f), leadFoot = P(.30f, -.02f, .12f), leadFree = 1, leadHeel = -6, leadKnee = P(.3f, 1, .55f), rearFoot = P(-.10f, 0, .05f), rearHeel = 6, rearKnee = P(.1f, 0, 1) },
            hit = new() { hip = H(.12f, .98f), pelvis = -34, turn = 114, chest = -40, twist = 102, lead = P(.46f, -.10f, .18f), rear = P(-.06f, .16f, .38f), leadElbow = P(-.2f, -1, .4f), rearElbow = P(.2f, -1, .3f), leadFoot = P(1, .12f, 0), leadFree = 1, leadHeel = -8, leadKnee = P(0, .45f, 1), rearFoot = P(0, 0, .04f), rearHeel = 14, rearKnee = P(-.30f, 0, .95f) },
            back = new() { hip = H(-.02f, .89f), pelvis = -14, turn = 90, chest = -10, twist = 84, lead = P(.44f, -.12f, .10f), rear = P(-.12f, -.03f, .42f), leadElbow = P(-.1f, -1, .3f), rearElbow = P(.2f, -1, .3f), leadFoot = P(.28f, -.12f, .22f), leadFree = 1, leadHeel = 0, leadKnee = P(.1f, .9f, 1), rearFoot = P(-.06f, 0, .05f), rearHeel = 8, rearKnee = P(-.1f, 0, 1) },
        },
        // Flying knee (owner, 28 December 2026: "need better flying knee"): a dip on both legs, off from the front foot with the leg long behind her, then the hips drive the bent knee forward and up while the other leg trails, the chest a little back, the lead hand at the head, the rear fist at the chin. She comes down on bent legs and sinks before the guard. The times stand in Fighter.Throw.
        ["linknee"] = new()
        {
            part = Blow.Part.RearKnee, swing = 20,
            coil = new() { hip = H(-.06f, .56f), pelvis = 24, turn = 50, chest = 42, twist = 46, lead = P(.52f, .02f, .06f), rear = P(.44f, -.18f, .24f), leadElbow = P(.1f, -1, 0), rearElbow = P(-.2f, -1, .4f), leadFoot = P(.28f, 0, -.04f), rearFoot = P(-.46f, 0, .1f), rearHeel = 40, leadKnee = P(1, 0, .15f), rearKnee = P(.7f, 0, .6f) },
            way = new() { hip = H(.24f, .92f), pelvis = 8, turn = 54, chest = 16, twist = 52, lead = P(.72f, .50f, .02f), rear = P(.44f, .08f, .22f), leadElbow = P(.2f, -1, 0), rearElbow = P(.2f, -1, .3f), leadFoot = P(-.30f, 0, 0), leadHeel = 44, leadKnee = P(1, 0, 0), rearFoot = P(-.10f, -.52f, .12f), rearFree = 1, rearHeel = 44, rearKnee = P(1, .25f, .3f) },
            hit = new() { hip = H(.37f, 1.02f), pelvis = -27, turn = 26, chest = -10, twist = 38, lead = P(.78f, .16f, .01f), rear = P(.36f, .12f, .20f), leadElbow = P(0, -1, -.3f), rearElbow = P(.2f, -1, .3f), rearFoot = P(.25f, -.23f, 0), rearFree = 1, rearHeel = 58, rearKnee = P(1, 1, .05f), leadFoot = P(-.62f, -.62f), leadFree = 1, leadHeel = 66, leadKnee = P(.8f, -.6f, .1f) },
            back = new() { hip = H(.05f, .72f), pelvis = 6, turn = 46, chest = 12, twist = 44, lead = P(.70f, -.02f, .08f), rear = P(.27f, -.03f, .34f), leadElbow = P(.10f, -1, -.3f), rearElbow = P(.1f, -1, .65f), leadFoot = P(.28f, 0, -.10f), rearFoot = P(-.30f, 0, .10f), rearHeel = 34, leadHeel = 4, leadKnee = P(1, 0, .22f), rearKnee = P(.5f, 0, 1) },
        },
    };
}
