using System.Reflection;
using UnityEngine;

/// <summary>The way of a body that Return to Light calls back: it hangs in the beam and rises into the sky, falls down feet first, lands on one knee and gets up. Only what is drawn moves; the fighter itself, its shadow and its place in the fight stay on the floor.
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
        Kneel = new() { hip = new(-.02f, .40f), pelvis = 24, turn = 48, chest = 44, twist = 34, roll = 3, lead = P(.44f, -.84f, .14f), leadElbow = P(.2f, .1f, 1), rear = P(-.70f, .22f, .25f), rearElbow = P(-.5f, .6f, .5f), leadFoot = P(.42f, 0, -.08f), rearFoot = P(-.55f, 0, .12f), rearHeel = 62, leadKnee = P(1, 0, .22f), rearKnee = P(.5f, -.9f, .5f), open = .9f };

    // Fighter keeps its Poser to itself, and a new one can only be made while a body still stands in its rest pose. If Fighter gets a public property for it, this line goes.
    static readonly FieldInfo Own = typeof(Fighter).GetField("poser", BindingFlags.NonPublic | BindingFlags.Instance);

    Poser poser; Transform hips; Joints joints; float t;

    /// <summary>To be started together with the beam (Holy.Return does it).</summary>
    public static void Begin(Fighter f)
    {
        var e = f.GetComponent<Entrance>(); if (!e) { e = f.gameObject.AddComponent<Entrance>(); e.poser = Own?.GetValue(f) as Poser; e.hips = f.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips); e.joints = f.GetComponent<Joints>(); if (e.poser == null) Debug.LogWarning("Entrance: Fighter has no field poser any more, the body keeps its lying pose"); }
        e.t = 0; e.enabled = true;
    }

    static float S(float a, float b, float x) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, x));

    void LateUpdate()
    {
        t += Time.deltaTime; if (t >= HolyArt.Done) { enabled = false; return; }
        const float up = HolyArt.Reach - .06f; if (t < up) return;
        float high = HolyArt.Height(t), share = S(up, up + .34f, t) * (1 - S(HolyArt.Stands, HolyArt.Done, t)); hips.position += Vector3.up * high;
        if (poser == null) { joints.Fit(); return; }
        Pose pose;
        if (t < HolyArt.Aloft + .05f) { pose = Pose.Mix(Float, Float, 0); float a = t * 3.1f; pose.chest += 4 * Mathf.Sin(a); pose.roll += 5 * Mathf.Sin(a * .7f); pose.leadFoot.x += .05f * Mathf.Sin(a + 1); pose.rearFoot.x += .05f * Mathf.Sin(a + 2.4f); }
        else if (t < HolyArt.Lands - .03f) pose = Drop;          // the change happens above the picture
        else if (t < HolyArt.Lands + .20f) pose = Pose.Mix(Drop, Kneel, Mathf.Clamp01((t - HolyArt.Lands + .03f) / .07f) + .07f * Mathf.Exp(-Mathf.Max(0, t - HolyArt.Lands - .04f) * 14) * S(HolyArt.Lands, HolyArt.Lands + .04f, t));
        else pose = Pose.Mix(Kneel, Poses.Guard, S(HolyArt.Lands + .20f, HolyArt.Stands + .16f, t));
        poser.Apply(pose, share, high); joints.Fit();
    }
}
