using UnityEngine;

/// <summary>The staff of Celestia in her right hand. It hangs on that hand as a bone of its own, "Staff", stands upright wherever no pose turns it (PoleHand.cs), and slides up through her fist as far as its foot would otherwise stand in the floor. The fingers close round the shaft after every pose.
/// Poser makes it for a body that brings such a bone and calls Lay after every pose; Fighter calls Keep when the whole body is done.</summary>
public class StaffHand
{
    // From the fist to the top of the star and to the foot of the staff, and how far it may slide up, metres on her body in the fight; where it points while no pose speaks of it: nearly upright, its head a little ahead and away from her.
    const float Ahead = .80f, Behind = .86f, Slides = .26f, Clear = .015f; static readonly Vector3 Carried = new(.16f, 1, .10f); const float Made = .86f, Free = .27f, Turns = 3.2f;          // the measure PoleHand counts in; so far beside the middle of her head the staff passes, seen from the side; how fast it gives way, metres a second

    /// <summary>A body that brings the bone of a staff in its right hand is hers.</summary>
    public static bool Fits(Animator body) => Find(body);
    static Transform Find(Animator body) { var hand = body.GetBoneTransform(HumanBodyBones.RightHand); foreach (var t in body.GetComponentsInChildren<Transform>(true)) if (t.name == "Staff" && t.parent == hand) return t; return null; }

    readonly Transform root, hand, staff, head; float aside, side; int kept = -9; bool posed; readonly Quaternion handRest; readonly Vector3 at, along; readonly Transform[] finger = new Transform[15]; readonly Quaternion[] rest = new Quaternion[15]; readonly PoleHand pole;
    /// <summary>For the poser: the same weapon as the soldiers hold, its lower end counted as far up as it can slide.</summary>
    public PoleHand Pole => pole;

    /// <summary>To be made while the body still stands in its rest pose.</summary>
    public StaffHand(Animator body)
    {
        root = body.transform; var back = Quaternion.Inverse(root.rotation); hand = body.GetBoneTransform(HumanBodyBones.RightHand); head = body.GetBoneTransform(HumanBodyBones.Head); handRest = back * hand.rotation; staff = Find(body);
        at = staff.localPosition; along = Quaternion.Inverse(hand.rotation) * root.forward; pole = new PoleHand(root, hand, handRest, Vector3.forward, Ahead / Made, (Behind - Slides) / Made, Carried);
        for (int k = 0; k < 15; k++) { var t = body.GetBoneTransform(HumanBodyBones.RightThumbProximal + k); if (t) { finger[k] = t; rest[k] = back * t.rotation; } }
    }

    // How the right hand closes round the shaft: for each joint, on top of the one before, the turn against her open hand, in the axes of her body as she stands.
    static Quaternion Curl(float degrees) => Quaternion.AngleAxis(-degrees, Vector3.forward);
    static readonly Quaternion[] Closed =
    {
        new(-.2891f, .4039f, -.2693f, .8251f), new(-.3682f, -.0805f, -.2622f, .8884f), new(-.3675f, -.1748f, -.2999f, .8628f),          // thumb, over the fingers
        Curl(37), Curl(61), Curl(53), Curl(28), Curl(98), Curl(15), Curl(26), Curl(105), Curl(15), Curl(24), Curl(74), Curl(15),
    };

    /// <summary>The fingers, after the pose has opened or closed the hand.</summary>
    public void Lay(Pose p, float share)
    {
        posed = p.aim > .5f; if (share <= 0) return; var stands = hand.rotation * Quaternion.Inverse(handRest); var turn = Quaternion.identity;
        for (int k = 0; k < 15; k++) { turn = k % 3 == 0 ? Closed[k] : turn * Closed[k]; if (finger[k]) finger[k].rotation = Quaternion.Slerp(finger[k].rotation, stands * turn * rest[k], share); }
    }

    /// <summary>The wings at the head of the staff are as high as her own head and wider: where no pose turns the staff, it leans ahead or back, mostly ahead and only with the hand far behind her back, until they pass her face.</summary>
    void PastHead()
    {
        float size = root.lossyScale.y, up = (head.position.y - hand.position.y) / size + .12f, dt = Time.deltaTime; var ahead = root.forward; var way = pole.Way; float goal = 0, grip = Vector3.Dot(hand.position - head.position, ahead) / size; bool first = kept < Time.frameCount - 1; kept = Time.frameCount;
        if (side == 0 || first) side = grip >= -.15f ? 1 : -1; else if (side > 0 ? grip < -.26f : grip > -.06f) side = -side;
        if (!posed && up > .1f && way.y > .3f) { float passes = grip + Vector3.Dot(way, ahead) / way.y * up; if (passes * side < Free) goal = (side * Free - passes) / up * Mathf.InverseLerp(.1f, .3f, up); }
        goal = Mathf.Clamp(goal, -.9f, .9f); aside = first ? goal : Mathf.MoveTowards(aside, goal, Turns * dt); if (Mathf.Abs(aside) < 1e-3f) return;
        hand.rotation = Quaternion.FromToRotation(way, (way / Mathf.Max(.3f, way.y) + ahead * aside).normalized) * hand.rotation;
    }

    /// <summary>At the end of the picture, after the pole: the staff slides in the fist until its foot stands on the floor.</summary>
    public void Keep()
    {
        PastHead(); float size = root.lossyScale.y, high = (hand.position.y - root.position.y) / size - Clear, steep = pole.Way.y, over = steep > .05f ? Behind - high / steep : steep < -.05f ? high / -steep - Ahead : 0; var off = along * (Mathf.Clamp(over, steep < 0 ? -Slides : 0, steep < 0 ? 0 : Slides) * size);
        staff.position = hand.TransformPoint(at) + hand.rotation * off;
    }
}
