using UnityEngine;

/// <summary>A sword or spear that is part of the hand itself (the soldiers, Soldiers.cs): it lies across the fist, so the whole hand turns until the weapon points where the pose asks (Pose.staff, as far as Pose.aim counts). Poser calls Lay after every pose, Fighter calls Keep when the whole body is done.</summary>
public class PoleHand
{
    const float Calm = 1100, Swift = 3600, Clear = .03f;          // degrees a second the weapon turns at most, carried and in a blow; metres its ends stay above the floor
    readonly Transform root, hand; readonly Quaternion rest; readonly Vector3 axis; readonly float ahead, behind; readonly Vector3? carried;
    Vector3 now, held; int nowAt = -9, heldAt = -9;
    /// <summary>The picture in which it last struck: a blow may swing it faster.</summary>
    public int Struck = -9;
    /// <summary>He has let go of it: the hand is free again.</summary>
    public bool Gone; public Vector3 Axis => Quaternion.Inverse(rest) * axis; public Transform Hand => hand;

    /// <summary>rest: the hand in the rest pose, in the axes of the body; axis: where the weapon points there; ahead, behind: metres from the fist to its point and to its other end, on a body of size 1; carried: where it points while no pose speaks of it (x towards the enemy, y up, z towards the viewer), null: it follows the hand.</summary>
    public PoleHand(Transform root, Transform hand, Quaternion rest, Vector3 axis, float ahead, float behind, Vector3? carried) { this.root = root; this.hand = hand; this.rest = rest; this.axis = axis.normalized; this.ahead = ahead; this.behind = behind; this.carried = carried; }

    /// <summary>For effects and checks: the fist, where the weapon points, its point.</summary>
    public Vector3 Grip => hand.position; public Vector3 Way => hand.rotation * Quaternion.Inverse(rest) * axis; public Vector3 Point => Grip + Way * (ahead * Size);
    /// <summary>A place of the weapon, given from the bone of the hand in the rest pose and the axes of the body, where it is now; on: the hand, or the bone of a weapon that was dropped.</summary>
    public Vector3 From(Transform on, Vector3 v) => on.position + on.rotation * Quaternion.Inverse(rest) * v * Size;
    const float Made = .86f;          // the model is made this much smaller for the game (Chibi.SizesForBorrowed), its measures are given as modelled
    float Size => root.lossyScale.y * Made;

    /// <summary>The hand after the arm has been posed. front, near: how the pose counts (x, z).</summary>
    public void Lay(Pose p, Vector3 front, Vector3 near, float share)
    {
        if (share <= 0 || Gone) return; Vector3 World(Vector3 v) => (front * v.x + Vector3.up * v.y + near * v.z).normalized;
        var free = Way; var to = carried is { } c ? World(c) : free; if (p.aim > 0 && p.staff.sqrMagnitude > 1e-6f) to = Vector3.Slerp(to, World(p.staff), p.aim);
        to = Vector3.Slerp(free, to, share);
        // It never leaps, not even when the pose is mirrored.
        if (nowAt != Time.frameCount) { held = now; heldAt = nowAt; nowAt = Time.frameCount; } var goal = Quaternion.Inverse(root.rotation) * to;
        if (heldAt == Time.frameCount - 1 && Time.deltaTime > 0) { float far = Vector3.Angle(held, goal), most = (Struck >= Time.frameCount - 1 ? Swift : Calm) * Time.deltaTime; if (far > most) goal = Vector3.Slerp(held, goal, most / far); }
        now = goal; Turn(Above(root.rotation * goal));
    }

    /// <summary>At the end of the picture: neither end goes through the floor, also while a recording moves the body.</summary>
    public void Keep() { if (Gone) return; Rise(); if (Struck >= Time.frameCount - 1) Steel.Cut(this, Point, Way, (ahead > .9f ? .34f : ahead) * Size); }          // of a spear only the blade cuts, not the pole

    /// <summary>Only the floor: for a hand that turned the weapon once more after Keep.</summary>
    public void Rise() { var way = Way; var to = Above(way); if (to != way) Turn(to); }

    Vector3 Above(Vector3 to)
    {
        float high = hand.position.y - root.position.y - Clear, least = -high / (ahead * Size), most = behind > 0 ? high / (behind * Size) : 1; float y = Mathf.Clamp(to.y, Mathf.Min(least, .95f), Mathf.Max(most, Mathf.Min(least, .95f))); y = Mathf.Clamp(y, -1, 1); if (Mathf.Abs(y - to.y) < 1e-4f) return to;
        var level = new Vector3(to.x, 0, to.z); level = level.sqrMagnitude > 1e-6f ? level.normalized : root.forward; return level * Mathf.Sqrt(Mathf.Max(0, 1 - y * y)) + Vector3.up * y;
    }
    void Turn(Vector3 to) => hand.rotation = Quaternion.FromToRotation(Way, to) * hand.rotation;
}
