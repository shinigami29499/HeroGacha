using UnityEngine;

/// <summary>The staff of Celestia in her right hand. It hangs on that hand as a bone of its own, "Staff", stands upright wherever no pose turns it (PoleHand.cs), and slides up through her fist as far as its foot would otherwise stand in the floor. The fingers close round the shaft after every pose.
/// Poser makes it for a body that brings such a bone and calls Lay after every pose; Fighter calls Keep when the whole body is done.</summary>
public class StaffHand
{
    // From the fist to the top of the star and to the foot of the staff, and how far it may slide up, metres on her body in the fight; where it points while no pose speaks of it: nearly upright, its head a little ahead and away from her.
    const float Ahead = .80f, Behind = .86f, Slides = .26f, Clear = .015f; static readonly Vector3 Carried = new(.16f, 1, .10f); const float Made = .86f;          // the measure PoleHand counts in

    /// <summary>A body that brings the bone of a staff is hers.</summary>
    public static bool Fits(Component body) { foreach (var t in body.GetComponentsInChildren<Transform>(true)) if (t.name == "Staff") return true; return false; }

    readonly Transform root, hand, staff; readonly Quaternion handRest; readonly Vector3 at, along; readonly Transform[] finger = new Transform[15]; readonly Quaternion[] rest = new Quaternion[15]; readonly PoleHand pole;
    /// <summary>For the poser: the same weapon as the soldiers hold, its lower end counted as far up as it can slide.</summary>
    public PoleHand Pole => pole;

    /// <summary>To be made while the body still stands in its rest pose.</summary>
    public StaffHand(Animator body)
    {
        root = body.transform; var back = Quaternion.Inverse(root.rotation); hand = body.GetBoneTransform(HumanBodyBones.RightHand); handRest = back * hand.rotation; foreach (var t in hand.GetComponentsInChildren<Transform>(true)) if (t.name == "Staff") staff = t;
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
    public void Lay(float share)
    {
        if (share <= 0) return; var stands = hand.rotation * Quaternion.Inverse(handRest); var turn = Quaternion.identity;
        for (int k = 0; k < 15; k++) { turn = k % 3 == 0 ? Closed[k] : turn * Closed[k]; if (finger[k]) finger[k].rotation = Quaternion.Slerp(finger[k].rotation, stands * turn * rest[k], share); }
    }

    /// <summary>At the end of the picture, after the pole: the staff slides in the fist until its foot stands on the floor.</summary>
    public void Keep()
    {
        float size = root.lossyScale.y, high = (hand.position.y - root.position.y) / size - Clear, steep = pole.Way.y, over = steep > .05f ? Behind - high / steep : steep < -.05f ? high / -steep - Ahead : 0; var off = along * (Mathf.Clamp(over, steep < 0 ? -Slides : 0, steep < 0 ? 0 : Slides) * size);
        staff.position = hand.TransformPoint(at) + hand.rotation * off;
    }
}
