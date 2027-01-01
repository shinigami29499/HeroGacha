using UnityEngine;

/// <summary>The two empty hands of Nashira, who fights with nothing but a raised finger. A pose says where the fingers of a hand point (Pose.leadFingers, rearFingers), where its palm looks and whether only the first finger is stretched; a hand of which it says nothing goes on in the line of its forearm. Pose.open closes them all: 0 a fist, 1 a soft open hand.
/// Poser calls Lay after every pose, Fighter calls Keep when the whole body is done: only then is it known how she holds her head, and a hand can come to her brow or her mouth.</summary>
public class NightHands
{
    class Side { public bool left; public Transform upper, lower, hand; public Quaternion rest; public readonly Transform[] finger = new Transform[15]; public readonly Quaternion[] fingerRest = new Quaternion[15]; }
    const float Bends = 58, Turns = 88, Shares = .55f;          // degrees the wrist bends at most; degrees a forearm turns either way; how much of a turn of the hand about the forearm the forearm makes too, so that the wrist is not wrung
    readonly Side[] sides = new Side[2]; readonly Transform root, head; readonly Quaternion headRest; int laid = -9; float brow, yawn; bool east = true;

    /// <summary>Whether this body fights with empty hands: only Nashira wears a lily with ribbons in the hair, and only Solenne a strand that hangs from the knot of a crown braid.</summary>
    public static bool Fits(Component body) { foreach (var t in body.GetComponentsInChildren<Transform>(true)) if (t.name == "Ribbon_lily_0_0" || t.name == "Hair_knot0_0") return true; return false; }

    /// <summary>To be made while the body still stands in its rest pose.</summary>
    public NightHands(Animator body)
    {
        root = body.transform; Transform B(HumanBodyBones b) => body.GetBoneTransform(b); var back = Quaternion.Inverse(root.rotation); head = B(HumanBodyBones.Head); headRest = back * head.rotation;
        for (int i = 0; i < 2; i++)
        {
            bool l = i == 0; var s = sides[i] = new Side { left = l, upper = B(l ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm), lower = B(l ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm), hand = B(l ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand) }; s.rest = back * s.hand.rotation;
            var from = l ? HumanBodyBones.LeftThumbProximal : HumanBodyBones.RightThumbProximal; for (int k = 0; k < 15; k++) if (B(from + k) is { } t && t) { s.finger[k] = t; s.fingerRest[k] = back * t.rotation; }
        }
    }

    // How each joint of the right hand is turned against the open hand, on top of the one before, in the axes of her body as she stands: thumb, first, middle, ring and little finger. The left hand is the mirror image.
    static Quaternion Curl(float degrees) => Quaternion.AngleAxis(-degrees, Vector3.forward); static Quaternion Thumb(float across, float roll) => Quaternion.AngleAxis(across, Vector3.up) * Quaternion.AngleAxis(roll, Vector3.right);
    static readonly Quaternion[]
        Fist = { Thumb(26, 30), Thumb(34, 0), Thumb(40, 0), Curl(76), Curl(84), Curl(52), Curl(78), Curl(86), Curl(54), Curl(80), Curl(86), Curl(54), Curl(82), Curl(84), Curl(52) },
        One = { Thumb(30, 34), Thumb(38, 0), Thumb(44, 0), Curl(-2), Curl(3), Curl(2), Curl(80), Curl(88), Curl(54), Curl(82), Curl(88), Curl(54), Curl(84), Curl(86), Curl(52) },
        Soft = { Thumb(8, 8), Thumb(8, 0), Thumb(6, 0), Curl(4), Curl(8), Curl(5), Curl(10), Curl(14), Curl(8), Curl(16), Curl(20), Curl(10), Curl(20), Curl(24), Curl(12) };

    /// <summary>For the checks: where the first finger of a hand points, and where its tip is.</summary>
    public Vector3 Way(bool left) { var s = sides[left ? 0 : 1]; return (s.finger[5].position - s.finger[3].position).normalized; }
    public Vector3 Tip(bool left) { var s = sides[left ? 0 : 1]; return s.finger[5].position + (s.finger[5].position - s.finger[4].position); }
    public Vector3 Wrist(bool left) => sides[left ? 0 : 1].hand.position; public Vector3 Elbow(bool left) => sides[left ? 0 : 1].lower.position; public Vector3 Shoulder(bool left) => sides[left ? 0 : 1].upper.position;
    /// <summary>For the checks: degrees the wrist bends, and degrees the hand is turned about the forearm away from its middle, in which the palm looks along the axis of the elbow; a forearm gives about 90 either way. 0 with a straight arm: there the shoulder turns too.</summary>
    public float Bent(bool left) { var s = sides[left ? 0 : 1]; return Vector3.Angle(s.hand.position - s.lower.position, s.hand.rotation * Quaternion.Inverse(s.rest) * (left ? Vector3.left : Vector3.right)); }
    public float Wrung(bool left)
    {
        var s = sides[left ? 0 : 1]; Vector3 a = s.lower.position - s.upper.position, b = s.hand.position - s.lower.position; if (Vector3.Angle(a, b) < 25) return 0; var axis = Vector3.Cross(a, b).normalized * (left ? -1 : 1);
        var hand = s.hand.rotation * Quaternion.Inverse(s.rest); var palm = Quaternion.FromToRotation(hand * (left ? Vector3.left : Vector3.right), b.normalized) * hand * Vector3.down; return Vector3.SignedAngle(axis, Vector3.ProjectOnPlane(palm, b), b) * (left ? -1 : 1);
    }

    /// <summary>The way from the shoulder of the leading arm to a place in the world, as a pose counts it, 1 long.</summary>
    public Vector3 Toward(Vector3 place, bool right) { var way = place - Shoulder(right); var ahead = root.forward; var near = right ? Vector3.Cross(Vector3.up, ahead) : Vector3.Cross(ahead, Vector3.up); return new Vector3(Vector3.Dot(way, ahead), way.y, Vector3.Dot(way, near)).normalized; }

    /// <summary>The hands after the arms have been posed. ahead, near: how the pose counts (x, z).</summary>
    public void Lay(Pose p, bool east, Vector3 ahead, Vector3 near, float share)
    {
        if (share <= 0) return; laid = Time.frameCount; this.east = east; brow = p.brow * share; yawn = p.yawn * share; Vector3 World(Vector3 v) => ahead * v.x + Vector3.up * v.y + near * v.z;
        foreach (var s in sides)
        {
            bool lead = s.left == east; Vector3 to = lead ? p.leadFingers : p.rearFingers, palm = lead ? p.leadPalm : p.rearPalm; float much = Mathf.Clamp01(to.magnitude * 1.35f), one = lead ? p.leadOne : p.rearOne;          // half way from up to ahead both together are shorter, but the hand is no less sure of itself
            if (much > .01f) Turn(s, World(to).normalized, World(palm.sqrMagnitude < 1e-6f ? new Vector3(to.y, -to.x, 0) : palm), much * share);
            if (lead && aimed >= Time.frameCount - 1 && aim > 0)
            {
                var way = (goal - s.upper.position).normalized; float much_ = aim * share, all = Vector3.Distance(s.upper.position, s.lower.position) + Vector3.Distance(s.lower.position, s.hand.position); var turned = s.hand.rotation;
                Reach(s.upper, s.lower, s.hand, Vector3.Lerp(s.hand.position, s.upper.position + way * all * .985f, much_), Vector3.down - near * .35f); s.hand.rotation = turned; Turn(s, (goal - s.hand.position).normalized, World(new Vector3(-.2f, -1, .35f)), much_);
            }
            Shape(s, p.open, one, share);
        }
    }

    Vector3 goal; float aim; int aimed = -9;
    /// <summary>The leading arm and its finger onto this place in the world, whatever the body does meanwhile, for this picture. much: 0 to 1.</summary>
    public void Aim(Vector3 place, float much) { goal = place; aim = much; aimed = Time.frameCount; }

    /// <summary>After everything else that moves the body in a picture: a hand at her face, set against the head as it stands now, and in a recorded move the fingers of somebody who holds nothing.</summary>
    public void Keep()
    {
        if (laid != Time.frameCount) { brow = yawn = 0; foreach (var s in sides) Shape(s, .9f, 0, 1); return; }
        var lead = sides[east ? 0 : 1]; if (brow > 0) Face(lead, new Vector3(.30f, .90f, -.25f), new Vector3(.148f, .098f, .154f), .85f, Mathf.SmoothStep(0, 1, brow)); if (yawn > 0) Face(lead, new Vector3(.80f, .50f, -.06f), new Vector3(.010f, .012f, .150f), 0, Mathf.SmoothStep(0, 1, yawn));
    }

    /// <summary>One hand before her face. points: the way of the fingers, x across the face to the other side, y up, z ahead; at: the place of the middle of the fingers, x to the side of this hand; metres on a head of size 1. The palm looks at her; beside: how far it looks across her face instead, for a hand at her temple.</summary>
    void Face(Side s, Vector3 points, Vector3 at, float beside, float much)
    {
        var face = head.rotation * Quaternion.Inverse(headRest); Vector3 up = face * Vector3.up, ahead = face * Vector3.forward, out_ = face * (s.left ? Vector3.left : Vector3.right); float size = head.lossyScale.y;
        var way = (-out_ * points.x + up * points.y + ahead * points.z).normalized; var goal = head.position + (out_ * at.x + up * at.y + ahead * at.z) * size - way * (Middle * s.hand.lossyScale.x); var free = s.hand.rotation;
        Reach(s.upper, s.lower, s.hand, Vector3.Lerp(s.hand.position, goal, much), Vector3.down + out_ * .55f + ahead * .15f); s.hand.rotation = free; Turn(s, way, -ahead - out_ * beside * 1.6f, much); Shape(s, 1, 0, much);
    }
    const float Middle = .10f;          // metres from the wrist to the middle of the fingers on a hand of size 1

    /// <summary>The hand turns so that its fingers point there and its palm looks there, as far as a wrist goes; a part of the turn is made by the forearm.</summary>
    void Turn(Side s, Vector3 way, Vector3 palm, float much)
    {
        var before = s.hand.rotation; var fore = (s.hand.position - s.lower.position).normalized; float far = Vector3.Angle(fore, way); if (far > Bends) way = Vector3.Slerp(fore, way, Bends / far).normalized; palm = Vector3.ProjectOnPlane(palm, way); if (palm.sqrMagnitude < 1e-4f) palm = Vector3.ProjectOnPlane(Vector3.down, way);
        var full = Quaternion.LookRotation(palm, way) * Quaternion.Inverse(Quaternion.LookRotation(Vector3.down, s.left ? Vector3.left : Vector3.right)) * s.rest;
        // How far the hand is turned about the forearm: straightened into its line it differs from the hand as the arm brings it only by that.
        var straight = Quaternion.FromToRotation(way, fore) * full * Quaternion.Inverse(s.rest) * Vector3.down; var arm = s.lower.position - s.upper.position;
        if (Vector3.Angle(arm, fore) > 25) { float off = Vector3.SignedAngle(Vector3.Cross(arm, fore) * (s.left ? -1 : 1), Vector3.ProjectOnPlane(straight, fore), fore), over = off - Mathf.Clamp(off, -Turns, Turns); if (over != 0) { full = Quaternion.AngleAxis(-over, way) * full; straight = Quaternion.AngleAxis(-over, fore) * straight; } }          // no farther than a forearm turns
        var had = before * Quaternion.Inverse(s.rest) * Vector3.down; float roll = Vector3.SignedAngle(Vector3.ProjectOnPlane(had, fore), Vector3.ProjectOnPlane(straight, fore), fore);
        s.lower.rotation = Quaternion.AngleAxis(roll * Shares * much, fore) * s.lower.rotation; s.hand.rotation = Quaternion.Slerp(before, full, much);
    }

    void Shape(Side s, float open, float one, float much)
    {
        var stands = s.hand.rotation * Quaternion.Inverse(s.rest); var turn = Quaternion.identity;
        for (int k = 0; k < 15; k++) { var c = Quaternion.Slerp(Quaternion.Slerp(Fist[k], Soft[k], open), One[k], one); if (s.left) c = new Quaternion(c.x, -c.y, -c.z, c.w); turn = k % 3 == 0 ? c : turn * c; if (s.finger[k]) s.finger[k].rotation = Quaternion.Slerp(s.finger[k].rotation, stands * turn * s.fingerRest[k], much); }
    }

    /// <summary>The arm brings its wrist here; aside: where the elbow points.</summary>
    static void Reach(Transform a, Transform b, Transform c, Vector3 goal, Vector3 aside)
    {
        float x = Vector3.Distance(a.position, b.position), y = Vector3.Distance(b.position, c.position); var to = goal - a.position; float d = Mathf.Clamp(to.magnitude, Mathf.Abs(x - y) + .02f, (x + y) * .998f); to.Normalize();
        var hint = Vector3.ProjectOnPlane(aside, to).normalized; float k = Mathf.Clamp((x * x + d * d - y * y) / (2 * x * d), -1, 1); var joint = to * (k * x) + hint * (Mathf.Sqrt(1 - k * k) * x);
        a.rotation = Quaternion.FromToRotation(b.position - a.position, joint) * a.rotation; b.rotation = Quaternion.FromToRotation(c.position - b.position, a.position + to * d - b.position) * b.rotation;
    }
}
