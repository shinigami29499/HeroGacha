using UnityEngine;

/// <summary>A rapier in the closed right hand (Lielle). The model brings the blade on a bone of that hand, across the open palm; here the fingers close round the grip, the blade turns in the fist and the wrist bends the rest, so that it points where the pose asks.
/// It stays in the right hand whichever way she faces. Poser calls Lay after every pose, Fighter calls Keep when the whole body is done. A pose that says nothing about the blade (aim 0) lets it follow the forearm.</summary>
public class RapierHand
{
    /// <summary>Seconds this picture takes for a body that is shown outside the fight (Exhibit.cs); below 0: the time of the game.</summary>
    public float Step = -1; float Dt => Step < 0 ? Time.deltaTime : Step;
    /// <summary>Metres from the middle of the fist to the point, on the body in the fight.</summary>
    public const float Blade = .92f;
    const float Fist = 35, Back = -20;          // degrees the blade turns in the fist: from across the palm towards the fingers, and the other way
    const float Down = 45, Up = 35;             // degrees the wrist bends sideways: towards the little finger, towards the thumb
    const float Carried = 28;                   // a blade that is only carried lies so far from across the palm towards the fingers
    const float Shares = .55f;                  // how much of a turn of the hand about the forearm the forearm makes too, so the wrist is not wrung
    const float Clear = .03f;                   // metres from the point to the floor
    readonly Transform root, upper, lower, hand, blade; readonly Quaternion handRest, bladeRest;
    readonly Transform[] finger = new Transform[15]; readonly Quaternion[] fingerRest = new Quaternion[15];
    readonly Transform hips, chest, neck, head; readonly Transform[,] leg = new Transform[2, 2]; int laid = -9; Vector3 way; bool whole;
    readonly Transform upperL, lowerL, handL; readonly Quaternion handRestL, headRest; readonly Transform[] fingerL = new Transform[15]; readonly Quaternion[] fingerRestL = new Quaternion[15]; float hush;          // the free hand; hush: how far its finger is at her lips
    readonly Fighter fighter; readonly Vector3 gripRest; Vector3 spot, falls; float dropped;          // the fallen lets go of the blade: where it lies and points, in the axes of her body; seconds since
    float lies; int sunkAt = -9;          // how far she lies, 0 to 1, and the picture that was worked out in
    Vector3 held; int heldAt = -9; Vector3 now_, side, sideNow; int nowAt = -9;          // the way the blade had at the end of the picture before, and of this one, in the axes of her body; side: to which side of the forearm it stood
    /// <summary>The picture in which she last struck: a blow may swing the blade faster.</summary>
    public int Struck = -9;
    const float Calm = 1700, Swift = 3600;          // degrees a second the blade turns at most, carried and in a blow

    /// <summary>The bone of the blade; null: this body has none.</summary>
    public static Transform Find(Animator body) { foreach (var t in body.GetComponentsInChildren<Transform>()) if (t.name == "Rapier") return t; return null; }

    /// <summary>To be made while the body still stands in its rest pose.</summary>
    public RapierHand(Animator body, Transform blade)
    {
        this.blade = blade; fighter = body.GetComponent<Fighter>(); gripRest = blade.localPosition; root = body.transform; Transform B(HumanBodyBones b) => body.GetBoneTransform(b); var back = Quaternion.Inverse(root.rotation);
        upper = B(HumanBodyBones.RightUpperArm); lower = B(HumanBodyBones.RightLowerArm); hand = B(HumanBodyBones.RightHand); handRest = back * hand.rotation; bladeRest = back * blade.rotation;
        for (int k = 0; k < 15; k++) if (B(HumanBodyBones.RightThumbProximal + k) is { } t && t) { finger[k] = t; fingerRest[k] = back * t.rotation; }
        upperL = B(HumanBodyBones.LeftUpperArm); lowerL = B(HumanBodyBones.LeftLowerArm); handL = B(HumanBodyBones.LeftHand); handRestL = back * handL.rotation; for (int k = 0; k < 15; k++) if (B(HumanBodyBones.LeftThumbProximal + k) is { } t && t) { fingerL[k] = t; fingerRestL[k] = back * t.rotation; }
        hips = B(HumanBodyBones.Hips); chest = B(HumanBodyBones.UpperChest); neck = B(HumanBodyBones.Neck); head = B(HumanBodyBones.Head); headRest = back * head.rotation;
        for (int i = 0; i < 2; i++) { leg[i, 0] = B(i == 0 ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg); leg[i, 1] = B(i == 0 ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot); }
    }

    // How the right hand closes round the grip (model lead, the end of Tools/make_lielle.py; SpiritHand.cs uses it too): for each joint, on top of the one before, the turn against the open hand, in the axes of her body as she stands.
    internal static Quaternion Curl(float degrees) => Quaternion.AngleAxis(-degrees, Vector3.forward); internal static Quaternion Thumb(float across, float roll) => Quaternion.AngleAxis(across, Vector3.up) * Quaternion.AngleAxis(roll, Vector3.right);
    internal static readonly Quaternion[] Closed = { Thumb(26, 24), Thumb(30, 0), Thumb(26, 0), Curl(72), Curl(72), Curl(50) };

    /// <summary>For the checks: where the blade points; where its point is; how far it runs through her own body, metres; how far the wrist is bent sideways and how far the blade is turned in the fist, degrees.</summary>
    public Vector3 Way => blade.rotation * Quaternion.Inverse(bladeRest) * Vector3.forward; public Vector3 Grip => blade.position; public Vector3 Point => blade.position + Way * (Blade * Size); public float Pierced => Within(blade.position, Way); public float Wrist { get; private set; }
    public float Turned { get; private set; } public string Asked => (Quaternion.Inverse(root.rotation) * way).ToString();
    float Size => 1;

    /// <summary>The hand after the arm has been posed. ahead, near: how the pose counts (x, z).</summary>
    public void Lay(Pose p, Vector3 ahead, Vector3 near, float share)
    {
        if (share <= 0) return; laid = Time.frameCount; hush = p.hold * share; var carried = Sunk(Carry()); var asked = ahead * p.staff.x + Vector3.up * p.staff.y + near * p.staff.z;
        way = p.aim <= 0 || asked.sqrMagnitude < 1e-6f ? carried : Between(carried, asked.normalized, p.aim); if (Struck < Time.frameCount - 1) way = OffBody(way); way = Eased(way); Turn(way, share); Close(share); whole = share >= 1;
    }

    /// <summary>The blade never leaps: from one picture to the next it turns only so far. A long way round goes low and past her outside, never over her head or through her.</summary>
    Vector3 Eased(Vector3 to)
    {
        if (nowAt != Time.frameCount) { held = now_; side = sideNow; heldAt = nowAt; nowAt = Time.frameCount; } var goal = Quaternion.Inverse(root.rotation) * to;
        if (heldAt == Time.frameCount - 1 && Dt > 0)
        {
            float far = Vector3.Angle(held, goal), most = Most;
            if (far > most) goal = Swung(held, goal, most);
        }
        now_ = goal; return root.rotation * goal;
    }

    float Most => (Struck >= Time.frameCount - 1 ? Swift : Calm) * Dt;

    /// <summary>From a so many degrees towards b, both in the axes of her body; a long way round goes low and outside, or above her when she lies.</summary>
    Vector3 Swung(Vector3 a, Vector3 b, float degrees)
    {
        var axis = Vector3.Cross(a, b); if (Vector3.Angle(a, b) > 90) { var by = new Vector3(.6f, lies > 0 ? .8f : -.8f, 0); axis = Vector3.Cross(a, by).normalized * Vector3.Angle(a, by) + Vector3.Cross(by, b).normalized * Vector3.Angle(by, b); }
        return axis.sqrMagnitude < 1e-9f ? b : Quaternion.AngleAxis(degrees, axis.normalized) * a;
    }
    Vector3 Between(Vector3 a, Vector3 b, float t) { if (t <= 0) return a; if (t >= 1) return b; var back = Quaternion.Inverse(root.rotation); a = back * a; b = back * b; return root.rotation * Swung(a, b, Vector3.Angle(a, b) * t); }

    /// <summary>After everything else that moves the body in a picture: the hand is closed also when a recording has moved it, and the point stays above the floor.</summary>
    public void Keep()
    {
        if (laid != Time.frameCount) { way = Eased(OffBody(Sunk(Carry()))); Turn(way, 1); Close(1); hush = 0; }
        else if (!whole) { Turn(way, 1); Close(1); }          // half a pose over a recording is still a whole grip
        var now = Way; if (blade.position.y + now.y * Blade < root.position.y + Clear) Turn(now, 1);
        if (hush > 0) Lips(Mathf.SmoothStep(0, 1, hush)); Drop();
    }

    /// <summary>Somebody who has fallen lets go: the blade drops out of the opening hand and lies flat on the floor beside her, pointing past her head: along her body it is seen to lie, across it our slanted view would show it standing. Whoever is only knocked down keeps it.</summary>
    void Drop()
    {
        if (!fighter || fighter.Alive || lies < 1) { if (dropped > 0) { dropped = 0; blade.localPosition = gripRest; } return; }
        var back = Quaternion.Inverse(root.rotation);
        if (dropped <= 0)
        {
            blade.localPosition = gripRest; var spine = Vector3.ProjectOnPlane(neck.position - hips.position, Vector3.up).normalized; var from = Vector3.ProjectOnPlane(blade.position - hips.position, Vector3.up); var out_ = Vector3.ProjectOnPlane(from, spine);
            out_ = out_.sqrMagnitude > .0025f ? out_.normalized : Vector3.Cross(Vector3.up, spine); var to = hips.position + spine * Mathf.Clamp(Vector3.Dot(from, spine), 0, .45f) + out_ * Mathf.Max(Aside, Vector3.Dot(from, out_)); to.y = root.position.y + Clear;
            spot = back * (to - root.position); falls = back * (spine + out_ * .3f).normalized;
        }
        dropped += Dt; float t = Mathf.Clamp01(dropped / Falls), down = t * t, turn = Mathf.SmoothStep(0, 1, t); var held = blade.position; var place = root.position + root.rotation * spot;
        var at = Vector3.Lerp(held, place, turn); at.y = Mathf.Lerp(held.y, place.y, down); blade.position = at; blade.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Way, root.rotation * falls), turn) * blade.rotation;
        Loosen(turn * .7f);
    }
    const float Aside = .30f, Falls = .28f;          // metres from the middle of her body to the grip on the floor; seconds until it lies there

    /// <summary>The fingers of an empty hand: half open.</summary>
    void Loosen(float much) { var stands = hand.rotation * Quaternion.Inverse(handRest); for (int k = 0; k < 15; k++) if (finger[k]) finger[k].rotation = Quaternion.Slerp(finger[k].rotation, stands * fingerRest[k], much); }

    /// <summary>The gesture of her card: the first finger of the free hand upright before her lips, the others closed. Set against the head as it stands at the end of the picture.</summary>
    void Lips(float much)
    {
        var face = head.rotation * Quaternion.Inverse(root.rotation * headRest) * root.rotation; Vector3 up = face * Vector3.up, ahead = face * Vector3.forward, left = face * Vector3.left; float size = head.lossyScale.y;
        var mouth = head.position + (up * MouthUp + ahead * MouthOut) * size; var free = handL.rotation; var points = (up * .92f + (-left) * .30f + ahead * .10f).normalized; var palm = Vector3.ProjectOnPlane(-ahead - left * .5f, points).normalized;          // slanting inwards, the palm to her
        var full = Quaternion.LookRotation(palm, points) * Quaternion.Inverse(Quaternion.LookRotation(Vector3.down, Vector3.left)); var goal = mouth - points * Finger; Reach(Vector3.Lerp(handL.position, goal, much)); handL.rotation = Quaternion.Slerp(free, full * handRestL, much);
        var stands = handL.rotation * Quaternion.Inverse(handRestL); var turn = Quaternion.identity;
        for (int k = 0; k < 15; k++) { var c = k is >= 3 and < 6 ? Quaternion.identity : Closed[k < 3 ? k : 3 + k % 3]; c = new Quaternion(c.x, -c.y, -c.z, c.w); turn = k % 3 == 0 ? c : turn * c; if (fingerL[k]) fingerL[k].rotation = Quaternion.Slerp(fingerL[k].rotation, stands * turn * fingerRestL[k], much); }
    }
    const float MouthUp = .008f, MouthOut = .115f, Finger = .125f;          // metres on a head and hand of size 1: from the head bone up and ahead to just before her lips; from the wrist to the last joint of the first finger
    void Reach(Vector3 goal) => Bend(upperL, lowerL, handL, goal, Vector3.down + root.forward * .25f, false);
    /// <summary>An arm of upper arm a, forearm b and hand c brings the wrist to goal, its elbow towards a direction. spare: where that direction lies along the arm, the elbow goes down.</summary>
    internal static void Bend(Transform a, Transform b, Transform c, Vector3 goal, Vector3 towards, bool spare)
    {
        float x = Vector3.Distance(a.position, b.position), y = Vector3.Distance(b.position, c.position); var to = goal - a.position; float d = Mathf.Clamp(to.magnitude, Mathf.Abs(x - y) + .02f, (x + y) * .998f); to.Normalize();
        var hint = Vector3.ProjectOnPlane(towards, to); hint = !spare || hint.sqrMagnitude > 1e-6f ? hint.normalized : Vector3.ProjectOnPlane(Vector3.down, to).normalized; float k = Mathf.Clamp((x * x + d * d - y * y) / (2 * x * d), -1, 1); var joint = to * (k * x) + hint * (Mathf.Sqrt(1 - k * k) * x);
        a.rotation = Quaternion.FromToRotation(b.position - a.position, joint) * a.rotation; b.rotation = Quaternion.FromToRotation(c.position - b.position, a.position + to * d - b.position) * b.rotation;
    }

    /// <summary>When she lies the blade lies too: it sinks to the floor beside her, away from her head.</summary>
    Vector3 Sunk(Vector3 to)
    {
        var spine = (neck.position - hips.position).normalized; bool down = spine.y < .45f && hips.position.y - root.position.y < .42f; if (sunkAt < Time.frameCount - 1) lies = 0; if (sunkAt != Time.frameCount) lies = Mathf.MoveTowards(lies, down ? 1 : 0, Dt * 6); sunkAt = Time.frameCount; if (lies <= 0) return to;
        var feet = Vector3.ProjectOnPlane(-spine, Vector3.up).normalized; var out_ = Vector3.ProjectOnPlane(upper.position - upperL.position, Vector3.up); out_ = Vector3.ProjectOnPlane(out_, feet); out_ = out_.sqrMagnitude > 1e-4f ? out_.normalized : Vector3.Cross(Vector3.up, feet);
        float y = Mathf.Clamp((root.position.y + Clear + .01f - blade.position.y) / Blade, -.3f, .3f); var flat = (out_ + feet * .5f).normalized * Mathf.Sqrt(1 - y * y) + Vector3.up * y; return Between(to, flat, Mathf.SmoothStep(0, 1, lies));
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
        float asked = Mathf.Atan2(Vector3.Dot(to, across), Vector3.Dot(to, fore)) * Mathf.Rad2Deg, angle = asked, fist = Mathf.Clamp(90 - angle, Back, Fist), wrist = Mathf.Clamp(90 - fist - angle, -Up, Down); angle = 90 - fist - wrist; Wrist = wrist; Turned = fist;
        // Where the wrist cannot bend that far the blade must not jump to the other side of the forearm: it goes round it.
        if (Mathf.Abs(asked - angle) > 3 && heldAt == Time.frameCount - 1 && Dt > 0 && Vector3.ProjectOnPlane(root.rotation * side, fore) is { sqrMagnitude: > .01f } old) { float round = Vector3.SignedAngle(old, across, fore), most = Most / Mathf.Max(.35f, Mathf.Sin(angle * Mathf.Deg2Rad)); if (Mathf.Abs(round) > most) { var near = (Quaternion.AngleAxis(Mathf.Clamp(round, -most, most), fore) * old).normalized; if (fore.y * Mathf.Cos(angle * Mathf.Deg2Rad) + near.y * Mathf.Sin(angle * Mathf.Deg2Rad) >= least) across = near; } }
        sideNow = Quaternion.Inverse(root.rotation) * across;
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
