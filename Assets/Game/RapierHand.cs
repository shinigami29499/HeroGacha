using UnityEngine;

/// <summary>A rapier in the closed right hand (Lielle). The model brings the blade on a bone of that hand, across the open palm; here the fingers close round the grip, the blade turns in the fist and the wrist bends the rest, so that it points where the pose asks.
/// It stays in the right hand whichever way she faces. Poser calls Lay after every pose, Fighter calls Keep when the whole body is done. A pose that says nothing about the blade (aim 0) lets it follow the forearm.</summary>
public class RapierHand
{
    /// <summary>Metres from the middle of the fist to the point, on the body in the fight.</summary>
    public const float Blade = .92f;
    const float Fist = 35, Back = -20;          // degrees the blade turns in the fist: from across the palm towards the fingers, and the other way
    const float Down = 45, Up = 35;             // degrees the wrist bends sideways: towards the little finger, towards the thumb
    const float Carried = 28;                   // a blade that is only carried lies so far from across the palm towards the fingers
    const float Shares = .55f;                  // how much of a turn of the hand about the forearm the forearm makes too, so the wrist is not wrung
    const float Clear = .03f;                   // metres from the point to the floor
    readonly Transform root, upper, lower, hand, blade; readonly Quaternion handRest, bladeRest; readonly float size0; readonly Animator body;
    readonly Transform[] finger = new Transform[15]; readonly Quaternion[] fingerRest = new Quaternion[15];
    readonly Transform hips, chest, neck, head; readonly Transform[,] leg = new Transform[2, 2]; int laid = -9; Vector3 way;

    /// <summary>The bone of the blade; null: this body has none.</summary>
    public static Transform Find(Animator body) { foreach (var t in body.GetComponentsInChildren<Transform>()) if (t.name == "Rapier") return t; return null; }

    /// <summary>To be made while the body still stands in its rest pose.</summary>
    public RapierHand(Animator body, Transform blade)
    {
        this.body = body; this.blade = blade; root = body.transform; Transform B(HumanBodyBones b) => body.GetBoneTransform(b); var back = Quaternion.Inverse(root.rotation);
        upper = B(HumanBodyBones.RightUpperArm); lower = B(HumanBodyBones.RightLowerArm); hand = B(HumanBodyBones.RightHand); handRest = back * hand.rotation; bladeRest = back * blade.rotation; size0 = hand.lossyScale.x;
        for (int k = 0; k < 15; k++) if (B(HumanBodyBones.RightThumbProximal + k) is { } t && t) { finger[k] = t; fingerRest[k] = back * t.rotation; }
        hips = B(HumanBodyBones.Hips); chest = B(HumanBodyBones.UpperChest); neck = B(HumanBodyBones.Neck); head = B(HumanBodyBones.Head);
        for (int i = 0; i < 2; i++) { leg[i, 0] = B(i == 0 ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg); leg[i, 1] = B(i == 0 ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot); }
    }

    // How the right hand closes round the grip (model lead, the end of Tools/make_lielle.py): for each joint, on top of the one before, the turn against the open hand, in the axes of her body as she stands.
    static Quaternion Curl(float degrees) => Quaternion.AngleAxis(-degrees, Vector3.forward); static Quaternion Thumb(float across, float roll) => Quaternion.AngleAxis(across, Vector3.up) * Quaternion.AngleAxis(roll, Vector3.right);
    static readonly Quaternion[] Closed = { Thumb(26, 24), Thumb(30, 0), Thumb(26, 0), Curl(72), Curl(72), Curl(50) };

    /// <summary>For the checks: where the blade points; where its point is; how far it runs through her own body, metres; how far the wrist is bent sideways and how far the blade is turned in the fist, degrees.</summary>
    public Vector3 Way => blade.rotation * Quaternion.Inverse(bladeRest) * Vector3.forward; public Vector3 Grip => blade.position; public Vector3 Point => blade.position + Way * (Blade * Size); public float Pierced => Within(blade.position, Way); public float Wrist { get; private set; }
    public float Turned { get; private set; }
    float Size => 1;

    /// <summary>The hand after the arm has been posed. ahead, near: how the pose counts (x, z).</summary>
    public void Lay(Pose p, Vector3 ahead, Vector3 near, float share)
    {
        if (share <= 0) return; laid = Time.frameCount; var carried = Carry(); var asked = ahead * p.staff.x + Vector3.up * p.staff.y + near * p.staff.z;
        way = p.aim <= 0 || asked.sqrMagnitude < 1e-6f ? carried : Vector3.Slerp(carried, asked.normalized, p.aim); if (p.aim < 1) way = Vector3.Slerp(OffBody(way), way, p.aim); Turn(way, share); Close(share);
    }

    /// <summary>After everything else that moves the body in a picture: the hand is closed also when a recording has moved it, and the point stays above the floor.</summary>
    public void Keep()
    {
        if (laid != Time.frameCount) { way = OffBody(Carry()); Turn(way, 1); Close(1); }
        var now = Way; if (blade.position.y + now.y * Blade < root.position.y + Clear) Turn(now, 1);
    }

    /// <summary>Where the blade points when nobody asks: over the thumb, a little towards the knuckles.</summary>
    Vector3 Carry() { var turn = hand.rotation * Quaternion.Inverse(root.rotation * handRest) * root.rotation; return turn * (Quaternion.AngleAxis(Carried, Vector3.up) * Vector3.forward); }

    void Turn(Vector3 to, float share)
    {
        // The point stays off the floor.
        float least = (root.position.y + Clear - blade.position.y) / Blade; if (to.y < least) { var level = new Vector3(to.x, 0, to.z); level = level.sqrMagnitude > 1e-6f ? level.normalized : root.forward; float y = Mathf.Clamp(least, -1, .95f); to = level * Mathf.Sqrt(1 - y * y) + Vector3.up * y; }
        var before = hand.rotation; var fore = (hand.position - lower.position).normalized; var across = Vector3.ProjectOnPlane(to, fore);
        if (across.sqrMagnitude < 1e-4f) across = Vector3.ProjectOnPlane(Carry(), fore); across = across.normalized;
        // In the plane of forearm and blade: angle is counted from the forearm, 90 is straight across.
        float angle = Mathf.Atan2(Vector3.Dot(to, across), Vector3.Dot(to, fore)) * Mathf.Rad2Deg, fist = Mathf.Clamp(90 - angle, Back, Fist), wrist = Mathf.Clamp(90 - fist - angle, -Up, Down); angle = 90 - fist - wrist; Wrist = wrist; Turned = fist;
        Vector3 At(float a) => fore * Mathf.Cos(a * Mathf.Deg2Rad) + across * Mathf.Sin(a * Mathf.Deg2Rad); var toBody = Quaternion.Inverse(Quaternion.LookRotation(root.forward, root.right)) * root.rotation;
        var full = Quaternion.LookRotation(At(90 - wrist), At(-wrist)) * toBody; var had = before * Quaternion.Inverse(root.rotation * handRest) * root.forward;
        float roll = Vector3.SignedAngle(Vector3.ProjectOnPlane(had, fore), across, fore); lower.rotation = Quaternion.AngleAxis(roll * Shares * share, fore) * lower.rotation;
        hand.rotation = Quaternion.Slerp(before, full * handRest, share); blade.rotation = hand.rotation * Quaternion.Inverse(full * handRest) * Quaternion.LookRotation(At(angle), At(angle - 90)) * toBody * bladeRest;
    }

    void Close(float share)
    {
        var stands = hand.rotation * Quaternion.Inverse(handRest); var turn = Quaternion.identity;
        for (int k = 0; k < 15; k++) { var c = Closed[k < 3 ? k : 3 + k % 3]; turn = k % 3 == 0 ? c : turn * c; if (finger[k]) finger[k].rotation = Quaternion.Slerp(finger[k].rotation, stands * turn * fingerRest[k], share); }
    }

    /// <summary>How deep a blade at q that points w is in her own trunk, head or legs, metres. The guard and what is next to the fist do not count.</summary>
    float Within(Vector3 q, Vector3 w)
    {
        float deep = 0; void Part(Vector3 a, Vector3 b, float thick)
        {
            var ab = b - a; float long_ = Mathf.Max(ab.sqrMagnitude, 1e-9f); for (int i = 0; i < 12; i++) { var p = q + w * Mathf.Lerp(.14f, Blade, i / 11f); deep = Mathf.Max(deep, thick - Vector3.Distance(p, a + ab * Mathf.Clamp01(Vector3.Dot(p - a, ab) / long_))); }
        }
        Part(hips.position, chest.position, .10f); Part(neck.position, head.position + (head.position - neck.position).normalized * .12f, .10f); for (int i = 0; i < 2; i++) { Part(hips.position, leg[i, 0].position, .07f); Part(leg[i, 0].position, leg[i, 1].position, .05f); }
        return deep;
    }

    /// <summary>A blade that is only carried gives way to her own body: it turns to the nearest way past it.</summary>
    Vector3 OffBody(Vector3 to)
    {
        float least = Within(blade.position, to); if (least < .01f) return to; var best = to; var side = Vector3.Cross(to, Mathf.Abs(to.y) < .9f ? Vector3.up : root.forward).normalized;
        for (int ring = 1; ring <= 5 && least > .004f * ring; ring++) for (int k = 0; k < 8; k++)
        {
            var w = Quaternion.AngleAxis(ring * 10, Quaternion.AngleAxis(k * 45, to) * side) * to; float cost = Within(blade.position, w) + ring * .004f; if (cost < least) { least = cost; best = w; }
        }
        return best;
    }
}
