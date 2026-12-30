using UnityEngine;

/// <summary>The way of a body that Return to Light calls back: it rises a little way in the beam and hangs there, comes down feet first, lands in the way of its class and gets up. Only what is drawn moves; the fighter itself, its shadow and its place in the fight stay on the floor.
/// Works on top of the pose the fighter has already been given, so it needs nothing from Fighter but its Poser. The times stand in HolyArt.</summary>
[DefaultExecutionOrder(50)]           // after Fighter, before hair and cloth
public class Entrance : MonoBehaviour
{
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);
    static readonly Pose
        // Hanging in the light: chest up, head back, arms and legs loose.
        Float = new() { hip = new(0, .95f), pelvis = -12, turn = 74, chest = -28, twist = 78, lead = P(.46f, -.60f, .28f), rear = P(-.52f, -.52f, .28f), leadElbow = P(.2f, -.5f, .8f), rearElbow = P(-.5f, -.4f, .8f), leadFoot = P(.14f, -.80f, .06f), rearFoot = P(-.18f, -.90f, .02f), leadFree = 1, rearFree = 1, leadHeel = 46, rearHeel = 54, leadKnee = P(1, .2f, .4f), rearKnee = P(.8f, 0, .5f), open = 1 },
        // Falling: one knee drawn up, the arms spread and lifted by the wind.
        Drop = new() { hip = new(0, .92f), pelvis = 8, turn = 62, chest = 14, twist = 60, lead = P(.62f, .52f, .25f), rear = P(-.64f, .58f, .20f), leadElbow = P(.3f, -.6f, .5f), rearElbow = P(-.5f, -.5f, .5f), leadFoot = P(.30f, -.52f, .04f), rearFoot = P(-.14f, -.90f, .02f), leadFree = 1, rearFree = 1, leadHeel = 20, rearHeel = 44, leadKnee = P(1, .7f, .2f), rearKnee = P(.8f, 0, .5f), open = .8f },
        // Landed: on the rear knee, one hand on the floor, the other arm thrown back.
        Kneel = new() { hip = new(-.02f, .40f), pelvis = 24, turn = 48, chest = 44, twist = 34, roll = 3, lead = P(.44f, -.84f, .14f), leadElbow = P(.2f, .1f, 1), rear = P(-.70f, .22f, .25f), rearElbow = P(-.5f, .6f, .5f), leadFoot = P(.42f, 0, -.08f), rearFoot = P(-.55f, 0, .12f), rearHeel = 62, leadKnee = P(1, 0, .22f), rearKnee = P(.5f, -.9f, .5f), open = .9f },
        // Landed: broad and deep on both feet, the fists low.
        Broad = new() { hip = new(-.02f, .54f), pelvis = 14, turn = 60, chest = 24, twist = 58, lead = P(.42f, -.44f, .30f), rear = P(-.36f, -.48f, .30f), leadElbow = P(.6f, .2f, .8f), rearElbow = P(-.8f, .2f, .6f), leadFoot = P(.48f, 0, -.10f), rearFoot = P(-.48f, 0, .12f), leadKnee = P(.8f, 0, .6f), rearKnee = P(-.4f, 0, 1) },
        // Landed: low like a cat, a hand on the floor, one leg stretched back.
        Cat = new() { hip = new(.06f, .42f), pelvis = 40, turn = 50, chest = 52, twist = 20, lead = P(.40f, -.80f, .10f), leadElbow = P(.1f, .2f, 1), rear = P(-.72f, .46f, .20f), rearElbow = P(-.6f, .7f, .3f), leadFoot = P(.30f, 0, -.06f), rearFoot = P(-.86f, 0, .16f), rearHeel = 56, leadKnee = P(1, 0, .3f), rearKnee = P(.6f, -.5f, .5f), open = .9f },
        // Landed: on the toes, the knees soft, the arms still carried by the air.
        Soft = new() { hip = new(0, .82f), pelvis = 4, turn = 70, chest = -4, twist = 72, lead = P(.56f, -.12f, .30f), rear = P(-.56f, -.08f, .30f), leadElbow = P(.3f, -.7f, .6f), rearElbow = P(-.5f, -.6f, .6f), leadFoot = P(.16f, 0, -.04f), rearFoot = P(-.20f, 0, .06f), leadHeel = 30, rearHeel = 40, leadKnee = P(1, 0, .3f), rearKnee = P(.8f, 0, .6f), open = 1 };

    /// <summary>The landing of a class: the pose, and the seconds it sinks into it, stays there and gets up. Each adds up to HolyArt.Landing.</summary>
    static (Pose pose, float sink, float stay, float rise) Way(Job job) => job switch
    {
        Job.Warrior => (Kneel, .09f, .28f, .38f), Job.Knight or Job.Guard => (Broad, .11f, .36f, .28f), Job.Assassin or Job.Ranger or Job.Wanderer => (Cat, .08f, .24f, .43f), _ => (Soft, .22f, .13f, .40f)
    };
    /// <summary>For the checks: seconds from the touch of the floor until this class stands.</summary>
    public static float Takes(Job job) { var w = Way(job); return w.sink + w.stay + w.rise; }

    Poser poser; Transform hips; Joints joints; Job job; float t;

    /// <summary>To be started together with the beam (Holy.Return does it).</summary>
    public static void Begin(Fighter f)
    {
        var e = f.GetComponent<Entrance>(); if (!e) { e = f.gameObject.AddComponent<Entrance>(); e.poser = f.Frame; e.hips = f.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips); e.joints = f.GetComponent<Joints>(); }
        e.t = 0; e.enabled = true; e.job = f is Hero h ? h.job : Job.Warrior;
    }

    static float S(float a, float b, float x) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, x));

    void LateUpdate()
    {
        t += Time.deltaTime; if (t >= HolyArt.Done) { enabled = false; return; }
        const float up = HolyArt.Reach - .06f; if (t < up) return;
        float high = HolyArt.Height(t), share = S(up, up + .34f, t) * (1 - S(HolyArt.Stands, HolyArt.Done, t)); hips.position += Vector3.up * high;
        Pose pose;
        if (t < HolyArt.Aloft + .05f) { pose = Pose.Mix(Float, Float, 0); float a = t * 3.1f; pose.chest += 4 * Mathf.Sin(a); pose.roll += 5 * Mathf.Sin(a * .7f); pose.leadFoot.x += .05f * Mathf.Sin(a + 1); pose.rearFoot.x += .05f * Mathf.Sin(a + 2.4f); }
        else if (t < HolyArt.Lands) pose = Pose.Mix(Float, Drop, S(HolyArt.Aloft + .05f, HolyArt.Falls + .10f, t));
        else
        {
            var way = Way(job); float down = t - HolyArt.Lands, over = Mathf.Max(0, down - way.sink);          // over: a little too deep at first, then it settles
            pose = down < way.sink ? Pose.Mix(Drop, way.pose, 1.06f * Mathf.Sin(Mathf.PI / 2 * down / way.sink)) : Pose.Mix(Drop, way.pose, 1 + .06f * Mathf.Exp(-over * 12)); if (down > way.sink + way.stay) pose = Pose.Mix(pose, Poses.Guard, S(way.sink + way.stay, way.sink + way.stay + way.rise, down));
        }
        poser.Apply(pose, share, high); joints.Fit();
    }
}
