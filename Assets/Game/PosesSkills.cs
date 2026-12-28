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

    /// <summary>The blow lands on Lin's guard and jolts her back, between the snap into Cover and what follows it (decided by the design lead, 28 December 2026). Only Lin.</summary>
    public static readonly Pose CoverJolt = new() { hip = H(-.24f, .70f), pelvis = 2, turn = 58, chest = 6, twist = 50, lead = P(.20f, .30f, .14f), rear = P(.32f, .24f, -.26f), leadFoot = P(.34f, 0), rearFoot = P(-.54f, 0, .08f), leadHeel = -12, rearHeel = 20 };

    // Lin's boxing posture (owner, 28 December 2026: "good posture for boxing ... also apply to her running motion"): knees bent, back rounded, head low behind both fists.
    public static readonly Pose Boxer = new() { hip = H(-.07f, .76f), pelvis = 10, turn = 46, chest = 32, twist = 46, lead = P(.48f, .18f, .05f), leadElbow = P(.25f, -1, .15f), rear = P(.48f, -.01f, .19f), rearElbow = P(.30f, -1, .02f), leadFoot = P(.38f, 0, -.12f), rearFoot = P(-.36f, 0, .10f), rearHeel = 24, leadHeel = 4, leadKnee = P(1, 0, .22f), rearKnee = P(.35f, 0, 1) };

    /// <summary>A run with her upper body in the guard: the legs, the hips and the turning stay those of the run, the fists stay up and swing only a little.</summary>
    public static Pose Boxed(Pose run)
    {
        var p = Pose.Mix(run, run, 0);
        p.pelvis = run.pelvis + 5; p.chest = run.chest + 22; p.hip.y = run.hip.y - .05f;
        p.lead = Boxer.lead + new Vector3((run.lead.x - .4f) * .10f, (run.lead.y + .3f) * .05f, 0); p.rear = Boxer.rear + new Vector3((run.rear.x - .4f) * .10f, (run.rear.y + .3f) * .05f, 0);
        p.leadElbow = Boxer.leadElbow; p.rearElbow = Boxer.rearElbow;
        return p;
    }

    // The block stance (owner, 28 December 2026: "Mele char that csn block should have block stance"). The fight team lays arms, chest and head over whatever the legs do.
    // Lin and the warriors: both fists closed before the brow, forearms upright; it goes into Cover when the blow lands. The knight: shield arm in front at chin height, weapon hand back.
    public static readonly Pose
        LinBlock = new() { hip = H(-.07f, .76f), pelvis = 10, turn = 46, chest = 36, twist = 46, lead = P(.34f, .53f, .09f), leadElbow = P(.35f, -1, .05f), rear = P(.49f, .31f, -.01f), rearElbow = P(.40f, -1, -.10f), leadFoot = P(.38f, 0, -.12f), rearFoot = P(-.36f, 0, .10f), rearHeel = 24, leadHeel = 4, leadKnee = P(1, 0, .22f), rearKnee = P(.35f, 0, 1) },
        ShieldBlock = new() { hip = H(-.05f, .84f), pelvis = 6, turn = 44, chest = 14, twist = 40, lead = P(.67f, .23f, .25f), leadElbow = P(-.1f, -.45f, -1), rear = P(-.24f, -.64f, .34f), rearElbow = P(-1, -.35f, .5f), leadFoot = P(.38f, 0, -.12f), rearFoot = P(-.36f, 0, .10f), rearHeel = 16, leadKnee = P(1, 0, .22f), rearKnee = P(.18f, 0, 1) };

    /// <summary>LinBlock over a walk or a run. Hips and legs are those of her guarded run, so that mixing with it moves only the arms and the chest. The hands differ from the standing ones because the shoulders of a run are square to the enemy.</summary>
    public static Pose LinBlocked(Pose run)
    {
        var p = Boxed(run); p.chest = run.chest + 28;
        p.lead = P(.49f, .42f, .14f); p.rear = P(.33f, .43f, -.10f); p.leadElbow = P(.35f, -1, .1f); p.rearElbow = P(.35f, -1, -.1f);
        return p;
    }

    /// <summary>ShieldBlock over a walk or a run.</summary>
    public static Pose ShieldBlocked(Pose run)
    {
        var p = Pose.Mix(run, run, 0); p.chest = run.chest + 8;
        p.lead = P(.80f, .19f, .29f); p.rear = P(-.38f, -.60f, .27f); p.leadElbow = P(-.1f, -.45f, -1); p.rearElbow = P(-1, -.35f, .5f);
        return p;
    }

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
            coil = new() { hip = H(-.22f, .64f), pelvis = 6, turn = 88, chest = 4, twist = 112, lead = P(.27f, .16f, -.18f), rear = P(-.56f, .06f, .44f), leadElbow = P(.1f, -1, .1f), rearElbow = P(-.8f, .5f, .6f), leadFoot = P(.40f, 0, -.08f), rearFoot = P(-.56f, 0, .12f), rearHeel = 8, rearKnee = P(-.2f, 0, 1) },
            way = new() { hip = H(.04f, .62f), pelvis = 10, turn = 52, chest = 18, twist = 52, lead = P(.40f, .18f, .03f), rear = P(.40f, .10f, .90f), leadElbow = P(.2f, -1, -.1f), rearElbow = P(-.6f, .5f, 1), leadFoot = P(.58f, 0, -.08f), rearFoot = P(-.66f, 0, .12f), rearHeel = 34 },
            hit = new() { hip = H(.24f, .62f), pelvis = 10, turn = 4, chest = 20, twist = -30, lead = P(.65f, .08f, .08f), rear = P(.80f, .10f, -.44f), leadElbow = P(.3f, -1, -.2f), rearElbow = P(.1f, .5f, 1), leadFoot = P(.66f, 0, -.08f), rearFoot = P(-.66f, 0, .10f), rearHeel = 54, rearKnee = P(1, -.2f, .4f) },
        },
        // Lin's blow after an evade: still low from the step aside, the lead arm stays bent and drives up under the ribs, the other fist stays at the jaw.
        ["evadeblow"] = new()
        {
            part = Blow.Part.LeadHand, swing = 8,
            coil = new() { hip = H(-.06f, .60f), pelvis = 18, turn = 40, chest = 38, twist = 26, roll = 8, lead = P(.15f, -.31f, -.30f), rear = P(.46f, .01f, .19f), leadElbow = P(-.6f, -1, -.2f), rearElbow = P(.2f, -1, .3f), leadFoot = P(.40f, 0, -.10f), rearFoot = P(-.46f, 0, .10f), rearHeel = 24 },
            way = new() { hip = H(.14f, .64f), pelvis = 12, turn = 62, chest = 26, twist = 62, lead = P(.45f, -.36f, -.05f), rear = P(.49f, 0, .24f), leadElbow = P(-.5f, -1, -.1f), rearElbow = P(.2f, -1, .3f), leadFoot = P(.52f, 0, -.08f), rearFoot = P(-.48f, 0, .10f), rearHeel = 36 },
            hit = new() { hip = H(.34f, .72f), pelvis = 6, turn = 84, chest = 12, twist = 106, lead = P(.68f, -.07f, -.01f), rear = P(.47f, .05f, .38f), leadElbow = P(-.2f, -1, -.4f), rearElbow = P(.2f, -1, .3f), leadFoot = P(.58f, 0, -.08f), rearFoot = P(-.46f, 0, .10f), rearHeel = 48, leadKnee = P(1, 0, .2f), rearKnee = P(.8f, 0, .8f) },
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
            coil = new() { hip = H(.02f, .73f), pelvis = 10, turn = 34, chest = 24, twist = 22, lead = P(.23f, .12f, -.20f), rear = P(.40f, .06f, .14f), leadElbow = P(-.2f, -.6f, -1), rearElbow = P(.2f, -1, .3f), leadFoot = P(.42f, 0, -.12f), rearFoot = P(-.40f, 0, .10f), rearHeel = 24, leadKnee = P(1, 0, .22f), rearKnee = P(.35f, 0, 1) },
            way = new() { hip = H(.18f, .72f), pelvis = 8, turn = 60, chest = 18, twist = 62, lead = P(.59f, .24f, -.44f), rear = P(.47f, .04f, .24f), leadElbow = P(-.3f, 0, -1), rearElbow = P(.2f, -1, .3f), leadFoot = P(.50f, 0, -.12f), rearFoot = P(-.44f, 0, .10f), rearHeel = 34, leadHeel = 8, leadKnee = P(.9f, 0, .4f), rearKnee = P(.5f, 0, 1) },
            hit = new() { hip = H(.38f, .72f), pelvis = 8, turn = 84, chest = 16, twist = 108, lead = P(.57f, .27f, .18f), rear = P(.48f, .03f, .38f), leadElbow = P(0, .1f, -1), rearElbow = P(.1f, -1, .3f), leadFoot = P(.56f, 0, -.10f), rearFoot = P(-.44f, 0, .10f), rearHeel = 42, leadHeel = 12, leadKnee = P(.8f, 0, .6f), rearKnee = P(.8f, 0, .8f) },
        },
        // Back hand hook.
        ["backhook"] = new()
        {
            part = Blow.Part.RearHand, swing = 82,
            coil = new() { hip = H(-.12f, .72f), pelvis = 8, turn = 72, chest = 20, twist = 82, lead = P(.36f, .20f, -.06f), rear = P(.35f, .03f, .41f), leadElbow = P(.2f, -1, .1f), rearElbow = P(-.4f, -.5f, 1), leadFoot = P(.40f, 0, -.10f), rearFoot = P(-.44f, 0, .10f), rearHeel = 14, leadKnee = P(1, 0, .25f), rearKnee = P(.1f, 0, 1) },
            way = new() { hip = H(.08f, .71f), pelvis = 10, turn = 50, chest = 20, twist = 44, lead = P(.43f, .17f, .05f), rear = P(.61f, .12f, .49f), leadElbow = P(.2f, -1, -.1f), rearElbow = P(-.4f, .1f, 1), leadFoot = P(.48f, 0, -.10f), rearFoot = P(-.46f, 0, .10f), rearHeel = 34, leadKnee = P(1, 0, .2f), rearKnee = P(.6f, 0, .8f) },
            hit = new() { hip = H(.37f, .71f), pelvis = 10, turn = 18, chest = 20, twist = -22, lead = P(.63f, .09f, .09f), rear = P(.67f, .19f, -.36f), leadElbow = P(.3f, -1, -.2f), rearElbow = P(0, .15f, 1), leadFoot = P(.57f, 0, -.10f), rearFoot = P(-.46f, 0, .10f), rearHeel = 52, leadKnee = P(1, 0, .15f), rearKnee = P(1, -.1f, .4f) },
        },
        // Jab: straight out from the chin and back.
        ["leadjab"] = new()
        {
            part = Blow.Part.LeadHand,
            coil = new() { hip = H(-.08f, .75f), pelvis = 8, turn = 48, chest = 26, twist = 40, lead = P(.37f, .15f, .04f), rear = P(.45f, .02f, .18f), leadElbow = P(.1f, -1, 0), rearElbow = P(.3f, -1, .1f), leadFoot = P(.40f, 0, -.10f), rearFoot = P(-.42f, 0, .10f), rearHeel = 24, leadKnee = P(1, 0, .22f), rearKnee = P(.35f, 0, 1) },
            hit = new() { hip = H(.26f, .73f), pelvis = 12, turn = 76, chest = 20, twist = 98, lead = P(.95f, .28f, .02f), rear = P(.50f, .01f, .35f), leadElbow = P(0, -1, .1f), rearElbow = P(.2f, -1, .2f), leadFoot = P(.60f, 0, -.06f), rearFoot = P(-.48f, 0, .08f), rearHeel = 40, leadKnee = P(1, 0, .2f), rearKnee = P(.7f, 0, .8f) },
        },
        // Middle kick with the back leg: the standing foot turns out, the hips roll over, the arm of that side swings down.
        ["linkick"] = new()
        {
            part = Blow.Part.RearFoot, swing = 62,
            coil = new() { hip = H(-.04f, .78f), pelvis = 6, turn = 70, chest = 18, twist = 78, lead = P(.35f, .20f, -.05f), rear = P(.49f, .03f, .29f), leadElbow = P(.2f, -1, .1f), rearElbow = P(-.3f, -1, .5f), leadFoot = P(.28f, 0, -.08f), rearFoot = P(-.50f, 0, .12f), rearHeel = 36, leadKnee = P(1, 0, .1f), rearKnee = P(.3f, 0, 1) },
            way = new() { hip = H(.02f, .92f), pelvis = -8, turn = 40, chest = -4, twist = 46, lead = P(.31f, .14f, .05f), rear = P(.58f, -.28f, .45f), leadElbow = P(.2f, -1, .1f), rearElbow = P(-.4f, -.8f, .6f), leadFoot = P(.06f, 0, 0), leadHeel = 22, leadKnee = P(.3f, 0, -1), rearFoot = P(.14f, -.34f, .42f), rearFree = 1, rearHeel = 40, rearKnee = P(1, .4f, .6f) },
            hit = new() { hip = H(.10f, .95f), pelvis = -20, turn = 6, chest = -28, twist = 20, lead = P(.29f, .09f, .10f), rear = P(-.03f, -.54f, .36f), leadElbow = P(.3f, -1, -.1f), rearElbow = P(-.4f, -.6f, .8f), leadFoot = P(.02f, 0, 0), leadHeel = 32, leadKnee = P(-.2f, 0, -1), rearFoot = P(.98f, .18f, -.08f), rearFree = 1, rearHeel = 58, rearKnee = P(0, 1, .4f) },
        },
        // Middle kick with the front leg, in place of the recorded roundhouse.
        ["linround"] = new()
        {
            part = Blow.Part.LeadFoot, swing = -70,
            coil = new() { hip = H(-.14f, .80f), turn = 60, chest = 16, twist = 60, lead = P(.37f, .18f, .01f), rear = P(.46f, .05f, .23f), leadElbow = P(.2f, -1, .1f), rearElbow = P(.2f, -1, .2f), leadFoot = P(.30f, 0, -.12f), leadHeel = 26, rearFoot = P(-.30f, 0, .10f), leadKnee = P(1, 0, .1f), rearKnee = P(.2f, 0, 1) },
            way = new() { hip = H(-.02f, .92f), pelvis = -10, turn = 82, chest = -4, twist = 78, lead = P(.29f, -.31f, -.44f), rear = P(.40f, .14f, .29f), leadElbow = P(-.2f, -1, -.3f), rearElbow = P(.2f, -1, .2f), leadFoot = P(.18f, -.36f, -.30f), leadFree = 1, leadHeel = 40, leadKnee = P(1, .5f, -.5f), rearFoot = P(-.04f, 0, .06f), rearHeel = 22, rearKnee = P(0, 0, 1) },
            hit = new() { hip = H(.10f, .95f), pelvis = -24, turn = 112, chest = -28, twist = 96, lead = P(-.30f, -.69f, -.44f), rear = P(.27f, .20f, .36f), leadElbow = P(-.4f, -.6f, -.8f), rearElbow = P(.3f, -1, .1f), leadFoot = P(.98f, .16f, .04f), leadFree = 1, leadHeel = 56, leadKnee = P(0, 1, -.4f), rearFoot = P(0, 0, .04f), rearHeel = 32, rearKnee = P(-.3f, 0, 1) },
        },
        // Flying knee: the knee goes up and in, the lead hand reaches for the head, the other fist stays at the chin.
        ["linknee"] = new()
        {
            part = Blow.Part.RearKnee, swing = 20,
            coil = new() { hip = H(-.14f, .56f), pelvis = 18, turn = 50, chest = 38, twist = 44, lead = P(.61f, .26f, .05f), rear = P(.49f, -.04f, .19f), leadElbow = P(.2f, -1, 0), rearElbow = P(.2f, -1, .2f), leadFoot = P(.34f, 0), rearFoot = P(-.56f, 0, .1f), rearHeel = 44 },
            hit = new() { hip = H(.22f, 1.02f), pelvis = -20, turn = 34, chest = 2, twist = 44, lead = P(.88f, .39f, .01f), rear = P(.37f, .12f, .19f), leadElbow = P(0, -1, -.3f), rearElbow = P(.2f, -1, .3f), rearFoot = P(.10f, -.40f, 0), rearFree = 1, rearHeel = 46, rearKnee = P(1, .7f, .1f), leadFoot = P(-.50f, -.80f), leadFree = 1, leadHeel = 62, leadKnee = P(1, -.2f, .1f) },
        },
    };
}
