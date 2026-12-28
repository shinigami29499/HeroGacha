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
    public static readonly Pose Boxer = new() { hip = H(-.07f, .79f), pelvis = 9, turn = 46, chest = 30, twist = 46, lead = P(.50f, .22f, .16f), leadElbow = P(.25f, -1, .15f), rear = P(.46f, .20f, .26f), rearElbow = P(.30f, -1, .02f), leadFoot = P(.38f, 0, -.12f), rearFoot = P(-.36f, 0, .10f), rearHeel = 22, leadHeel = 4, leadKnee = P(1, 0, .22f), rearKnee = P(.35f, 0, 1) };

    /// <summary>A run with her upper body in the guard: the legs, the hips and the turning stay those of the run, the fists stay up and swing only a little.</summary>
    public static Pose Boxed(Pose run)
    {
        var p = Pose.Mix(run, run, 0);
        p.pelvis = run.pelvis + 5; p.chest = run.chest + 22; p.hip.y = run.hip.y - .05f;
        p.lead = Boxer.lead + new Vector3((run.lead.x - .4f) * .10f, (run.lead.y + .3f) * .05f, 0); p.rear = Boxer.rear + new Vector3((run.rear.x - .4f) * .10f, (run.rear.y + .3f) * .05f, 0);
        p.leadElbow = Boxer.leadElbow; p.rearElbow = Boxer.rearElbow;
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
            coil = new() { hip = H(-.22f, .64f), pelvis = 6, turn = 88, chest = 4, twist = 112, lead = P(.50f, .22f, .06f), rear = P(-.56f, .06f, .44f), leadElbow = P(0, -1, .2f), rearElbow = P(-.8f, .5f, .6f), leadFoot = P(.40f, 0, -.08f), rearFoot = P(-.56f, 0, .12f), rearHeel = 8, rearKnee = P(-.2f, 0, 1) },
            way = new() { hip = H(.04f, .62f), pelvis = 10, turn = 52, chest = 18, twist = 52, lead = P(.20f, .04f, -.10f), rear = P(.40f, .10f, .90f), leadElbow = P(-.6f, -.6f, -.3f), rearElbow = P(-.6f, .5f, 1), leadFoot = P(.58f, 0, -.08f), rearFoot = P(-.66f, 0, .12f), rearHeel = 34 },
            hit = new() { hip = H(.24f, .62f), pelvis = 10, turn = 4, chest = 20, twist = -30, lead = P(-.46f, -.10f, -.34f), rear = P(.80f, .10f, -.44f), leadElbow = P(-.8f, -.2f, -.4f), rearElbow = P(.1f, .5f, 1), leadFoot = P(.66f, 0, -.08f), rearFoot = P(-.66f, 0, .10f), rearHeel = 54, rearKnee = P(1, -.2f, .4f) },
        },
        // Lin's blow after an evade: still low from the step aside, the lead fist is driven up into the weak spot under the ribs, the other fist stays at the chin.
        ["evadeblow"] = new()
        {
            part = Blow.Part.LeadHand, swing = 8,
            coil = new() { hip = H(-.06f, .56f), pelvis = 18, turn = 44, chest = 36, twist = 26, roll = 8, lead = P(.14f, -.66f, -.14f), rear = P(.34f, .24f, .14f), leadElbow = P(-1, -.2f, -.2f), rearElbow = P(-.3f, -1, .4f), leadFoot = P(.40f, 0, -.10f), rearFoot = P(-.46f, 0, .10f), rearHeel = 24 },
            way = new() { hip = H(.12f, .64f), pelvis = 12, turn = 64, chest = 20, twist = 64, lead = P(.56f, -.44f, -.06f), rear = P(.32f, .26f, .14f), leadElbow = P(-.6f, -.8f, 0), rearElbow = P(-.3f, -1, .4f), leadFoot = P(.56f, 0, -.08f), rearFoot = P(-.54f, 0, .10f), rearHeel = 36 },
            hit = new() { hip = H(.26f, .80f), pelvis = 2, turn = 86, chest = -4, twist = 108, lead = P(.86f, .26f, 0), rear = P(.14f, .22f, .22f), leadElbow = P(0, -1, .1f), rearElbow = P(-.6f, -.8f, .4f), leadFoot = P(.64f, 0, -.08f), rearFoot = P(-.56f, 0, .10f), rearHeel = 52 },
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
            coil = new() { hip = H(-.16f, .70f), pelvis = 10, turn = 84, chest = 26, twist = 106, roll = 7, lead = P(.52f, .24f, .10f), rear = P(-.14f, -.66f, .34f), leadElbow = P(0, -1, .2f), rearElbow = P(-1, -.1f, .4f), leadFoot = P(.40f, 0, -.10f), rearFoot = P(-.44f, 0, .10f), rearHeel = 8, leadKnee = P(1, 0, .25f), rearKnee = P(0, 0, 1) },
            hit = new() { hip = H(.24f, .70f), pelvis = 10, turn = 24, chest = 22, twist = -14, roll = -4, lead = P(.16f, .30f, .12f), rear = P(.90f, -.30f, -.10f), leadElbow = P(.2f, -1, -.2f), rearElbow = P(-.3f, -.7f, .9f), leadFoot = P(.44f, 0, -.10f), rearFoot = P(-.44f, 0, .10f), rearHeel = 46, leadKnee = P(1, 0, .25f), rearKnee = P(1, -.2f, .4f) },
        },
    };
}
