using UnityEngine;

/// <summary>An axe in each closed fist (Isveig). The model brings each axe on a bone of its hand (Axe_L, Axe_R: the origin in the fist, the shaft ahead, the edge down while she stands in her rest pose); here the wrist bends and the shaft turns in the fist, so that each head points where the pose asks (Pose.leadAxe, Pose.rearAxe).
/// The edge goes ahead of a swing. An axe may also leave the hand on its chain (Fly): then only its place counts, and the hand stays closed round the chain.
/// Poser calls Lay after every pose, Fighter calls Keep when the whole body is done.</summary>
public class AxeHands
{
    /// <summary>Seconds this picture takes for a body that is shown outside the fight (Exhibit.cs); below 0: the time of the game.</summary>
    public float Step = -1; float Dt => Step < 0 ? Time.deltaTime : Step;
    /// <summary>On the grown body, metres from the middle of the fist: to the point of the head, to the middle of the edge along the shaft and out from it, to the ring behind.</summary>
    public const float Point = .70f, Head = .41f, Edge = .27f, Ring = .23f;
    const float Fist = 40, Back = -25, Down = 45, Up = 38;          // degrees the shaft turns in the fist and the wrist bends sideways, as for a rapier (RapierHand.cs)
    const float Shares = .55f, Clear = .03f;          // how much of a turn of the hand the forearm makes too; metres an axe stays above the floor
    const float Calm = 1500, Swift = 4200;          // degrees a second an axe turns at most, carried and in a blow

    class Side
    {
        public bool left; public Transform upper, lower, hand, axe; public Quaternion handRest, axeRest; public Vector3 gripRest; public float out_;          // out_: which way the fingers point in the rest pose, 1 her right
        public Vector3 way, held, now, edge, was; public bool known; public float speed;          // way: asked for; now, held: where it points in this picture and the one before, in the axes of her body; edge: in the world; was: where the head was
        public bool flies; public Vector3 spot, line, face; public int flownAt = -9; public float loose;          // away from the hand: its place, the way of its shaft and edge; loose: 1 far from the hand .. 0 in it
    }
    readonly Side[] sides = new Side[2]; readonly Transform root, hips, chest, neck, head; readonly Transform[,] leg = new Transform[2, 2]; readonly Fist fist; int laid = -9, nowAt = -9, heldAt = -9; bool whole, east = true; float lies; int sunkAt = -9;
    /// <summary>The picture in which she last struck: a blow may swing an axe faster.</summary>
    public int Struck = -9;

    /// <summary>The bone of an axe; null: this body has none.</summary>
    public static Transform Find(Animator body, bool left) { string name = left ? "Axe_L" : "Axe_R"; foreach (var t in body.GetComponentsInChildren<Transform>()) if (t.name == name) return t; return null; }

    /// <summary>To be made while the body still stands in its rest pose.</summary>
    public AxeHands(Animator body, Transform left, Transform right, Fist fist)
    {
        this.fist = fist; root = body.transform; Transform B(HumanBodyBones b) => body.GetBoneTransform(b); var back = Quaternion.Inverse(root.rotation);
        for (int i = 0; i < 2; i++)
        {
            bool l = i == 0; var s = sides[i] = new Side { left = l, out_ = l ? -1 : 1, axe = l ? left : right, upper = B(l ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm), lower = B(l ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm), hand = B(l ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand) };
            s.handRest = back * s.hand.rotation; s.axeRest = back * s.axe.rotation; s.gripRest = s.axe.localPosition;
            leg[i, 0] = B(l ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg); leg[i, 1] = B(l ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot);
        }
        hips = B(HumanBodyBones.Hips); chest = B(HumanBodyBones.UpperChest); neck = B(HumanBodyBones.Neck); head = B(HumanBodyBones.Head);
    }

    static float Size(Side s) => s.hand.lossyScale.x;
    Vector3 Way_(Side s) => s.axe.rotation * Quaternion.Inverse(s.axeRest) * Vector3.forward; Vector3 Edge_(Side s) => s.axe.rotation * Quaternion.Inverse(s.axeRest) * Vector3.down;

    /// <summary>Where an axe is drawn now: the fist, the way of the shaft, the middle of the head, the ring behind; and how far it is from the hand on its chain (0: held).</summary>
    public Vector3 Grip(bool left) => sides[left ? 0 : 1].axe.position; public Vector3 Way(bool left) => Way_(sides[left ? 0 : 1]); public Vector3 Edged(bool left) => Edge_(sides[left ? 0 : 1]);
    public Vector3 Top(bool left) { var s = sides[left ? 0 : 1]; return s.axe.position + (Way_(s) * Head + Edge_(s) * Edge * .6f) * Size(s); } public Vector3 Tail(bool left) { var s = sides[left ? 0 : 1]; return s.axe.position - Way_(s) * (Ring * Size(s)); }
    public Vector3 Palm(bool left) { var s = sides[left ? 0 : 1]; return s.hand.TransformPoint(s.gripRest); } public bool Away(bool left) => sides[left ? 0 : 1].flies;
    /// <summary>For the checks: how deep an axe runs through her own body, and how far it is under the floor, metres; degrees the wrist bends.</summary>
    public float Pierced(bool left) { var s = sides[left ? 0 : 1]; return s.flies ? 0 : Within(s, Way_(s), Edge_(s)); } public float Sunken(bool left) { var s = sides[left ? 0 : 1]; return root.position.y - Lowest(s, Way_(s), Edge_(s)); } public float Wrist { get; private set; }

    /// <summary>The axe is on its chain, away from the hand: at, the way of its shaft and of its edge, in the world. To be said in every picture before Keep; away: 0 it comes out of or into the hand .. 1.</summary>
    public void Fly(bool left, Vector3 at, Vector3 way, Vector3 edge, float away) { var s = sides[left ? 0 : 1]; s.flownAt = Time.frameCount; s.spot = at; s.line = way.normalized; s.face = edge; s.loose = Mathf.Clamp01(away); }

    /// <summary>The hands after the arms have been posed. ahead, near: how the pose counts (x, z).</summary>
    public void Lay(Pose p, bool east, Vector3 ahead, Vector3 near, float share)
    {
        if (share <= 0) return; if (this.east != east) { this.east = east; foreach (var s in sides) s.known = false; }          // the body itself is mirrored in one picture; an axe that swung round after it would go through her
        laid = Time.frameCount; whole = share >= 1; Lies(); Note();
        for (int i = 0; i < 2; i++)
        {
            var s = sides[i]; bool lead = s.left == east; var asked = lead ? p.leadAxe : p.rearAxe; float much = Mathf.Clamp01(asked.magnitude); var free = Sunk(s, Carry(s)); var to = ahead * asked.x + Vector3.up * asked.y + near * asked.z;
            s.way = much <= 0 || to.sqrMagnitude < 1e-6f ? OffBody(s, free) : Between(free, to.normalized, much); Turn(s, Eased(s, s.way), share); fist.Close(s.left, share);
        }
    }

    /// <summary>After everything else that moves the body in a picture.</summary>
    public void Keep()
    {
        bool posed = laid == Time.frameCount; if (!posed) { Lies(); Note(); }
        foreach (var s in sides)
        {
            if (!posed) Turn(s, Eased(s, OffBody(s, Sunk(s, Carry(s)))), 1); else if (Above(s) | !whole || Lowest(s, Way_(s), Edge_(s)) < root.position.y || Within(s, Way_(s), Edge_(s)) > .035f) Turn(s, Eased(s, s.way), 1); fist.Close(s.left, 1); s.axe.localPosition = s.gripRest;
            s.flies = s.flownAt == Time.frameCount; if (s.flies) { var held = s.axe.position; s.axe.position = Vector3.Lerp(held, s.spot, s.loose <= 0 ? 0 : 1); Set(s, s.line, s.face); }
            s.was = s.axe.position + Way_(s) * (Head * Size(s)); s.speed = 0; s.known = true;
        }
    }

    /// <summary>In a fall the body is let down onto the floor after the arms have been posed: a fist that has gone into the floor comes up onto it, the arm turns in the shoulder.</summary>
    bool Above(Side s)
    {
        float most = root.position.y + .05f, y = s.hand.TransformPoint(s.gripRest).y; if (y >= most) return false; var from = s.hand.position - s.upper.position; float long_ = from.magnitude, up = Mathf.Clamp((from.y + most - y) / Mathf.Max(long_, 1e-4f), -.98f, .98f);
        var level = new Vector3(from.x, 0, from.z); if (level.sqrMagnitude < 1e-6f) level = root.right * s.out_; var to = (level.normalized * Mathf.Sqrt(1 - up * up) + Vector3.up * up) * long_; s.upper.rotation = Quaternion.FromToRotation(from, to) * s.upper.rotation; return true;
    }

    void Note() { if (nowAt == Time.frameCount) return; heldAt = nowAt; nowAt = Time.frameCount; foreach (var s in sides) s.held = s.now; }

    /// <summary>An axe never leaps: from one picture to the next it turns only so far.</summary>
    Vector3 Eased(Side s, Vector3 to)
    {
        var goal = Quaternion.Inverse(root.rotation) * to; if (s.known && heldAt == Time.frameCount - 1 && Dt > 0) { float most = Most; if (Vector3.Angle(s.held, goal) > most) goal = Swung(s.held, goal, most); }
        var way = root.rotation * goal; if (Within(s, way, s.edge) > .02f) { way = OffBody(s, way); goal = Quaternion.Inverse(root.rotation) * way; if (s.known && heldAt == Time.frameCount - 1 && Dt > 0 && Vector3.Angle(s.held, goal) > Most * 1.5f) { var full = goal; goal = Swung(s.held, full, Most * 1.5f); if (Within(s, root.rotation * goal, s.edge) > .05f) goal = Swung(s.held, full, Mathf.Min(Vector3.Angle(s.held, full), Most * 2.4f)); way = root.rotation * goal; } }          // on the way from one to the other it does not cut through her either
        s.now = goal; return way;
    }
    float Most => (Struck >= Time.frameCount - 1 ? Swift : Calm) * Dt;

    /// <summary>From a so many degrees towards b, both in the axes of her body; a long way round goes outside, away from her.</summary>
    static Vector3 Swung(Vector3 a, Vector3 b, float degrees) { var axis = Vector3.Cross(a, b); if (Vector3.Angle(a, b) > 150) { var by = new Vector3(0, .2f, 1); axis = Vector3.Cross(a, by) + Vector3.Cross(by, b); } return axis.sqrMagnitude < 1e-9f ? b : Quaternion.AngleAxis(degrees, axis.normalized) * a; }
    Vector3 Between(Vector3 a, Vector3 b, float t) { if (t <= 0) return a; if (t >= 1) return b; var back = Quaternion.Inverse(root.rotation); a = back * a; b = back * b; return root.rotation * Swung(a, b, Vector3.Angle(a, b) * t); }

    /// <summary>Where an axe points when nobody asks: across the palm over the thumb, and its head is heavy.</summary>
    Vector3 Carry(Side s) { var turn = s.hand.rotation * Quaternion.Inverse(root.rotation * s.handRest) * root.rotation; var to = turn * Vector3.forward + Vector3.down * .55f; return to.sqrMagnitude > 1e-4f ? to.normalized : root.forward; }

    void Lies() { if (sunkAt == Time.frameCount) return; var spine = (neck.position - hips.position).normalized; bool down = spine.y < .45f && hips.position.y - root.position.y < .42f; if (sunkAt < Time.frameCount - 1) lies = down ? 1 : 0; lies = Mathf.MoveTowards(lies, down ? 1 : 0, Dt * 6); sunkAt = Time.frameCount; }

    /// <summary>When she lies the axes lie too, flat on the floor and away from her.</summary>
    Vector3 Sunk(Side s, Vector3 to)
    {
        if (lies <= 0) return to; var spine = Vector3.ProjectOnPlane(neck.position - hips.position, Vector3.up).normalized; var out_ = Vector3.ProjectOnPlane(s.hand.position - (hips.position + chest.position) / 2, Vector3.up); out_ = Vector3.ProjectOnPlane(out_, spine); out_ = out_.sqrMagnitude > 1e-4f ? out_.normalized : Vector3.Cross(Vector3.up, spine) * s.out_;
        return Between(to, (out_ + spine * .45f).normalized, Mathf.SmoothStep(0, 1, lies));
    }

    float Lowest(Side s, Vector3 way, Vector3 edge) { float size = Size(s), y = s.axe.position.y; return Mathf.Min(y + way.y * Point * size, y + (way.y * (Head + .16f) + edge.y * Edge) * size, y + (way.y * (Head - .30f) + edge.y * Edge * .68f) * size, y - way.y * Ring * size); }

    void Set(Side s, Vector3 way, Vector3 edge) { edge = Vector3.ProjectOnPlane(edge, way); if (edge.sqrMagnitude < 1e-5f) edge = Vector3.ProjectOnPlane(Vector3.down + root.forward * .1f, way); s.edge = edge.normalized; s.axe.rotation = Quaternion.LookRotation(way, -s.edge) * s.axeRest; }

    void Turn(Side s, Vector3 to, float share)
    {
        var hand = s.hand; float reach = Point * Size(s); var before = hand.rotation; var fore = (hand.position - s.lower.position).normalized; var palm = hand.TransformPoint(s.gripRest);
        float least = (root.position.y + Clear - palm.y) / reach; if (to.y < least) { var level = new Vector3(to.x, 0, to.z); level = level.sqrMagnitude > 1e-6f ? level.normalized : root.forward; float y = Mathf.Clamp(least, -1, .95f); to = level * Mathf.Sqrt(1 - y * y) + Vector3.up * y; }
        var across = Vector3.ProjectOnPlane(to, fore); if (across.sqrMagnitude < 1e-4f) across = Vector3.ProjectOnPlane(Carry(s), fore); across = across.normalized;
        // In the plane of forearm and shaft, counted from the forearm: 90 is straight across. The fist gives first, then the wrist.
        float angle = Mathf.Atan2(Vector3.Dot(to, across), Vector3.Dot(to, fore)) * Mathf.Rad2Deg, turned = Mathf.Clamp(90 - angle, Back - 60 * lies, Fist + 40 * lies), wrist = Mathf.Clamp(90 - turned - angle, -Up, Down); angle = 90 - turned - wrist; Wrist = wrist;
        Vector3 At(float a) => fore * Mathf.Cos(a * Mathf.Deg2Rad) + across * Mathf.Sin(a * Mathf.Deg2Rad); var toBody = Quaternion.Inverse(Quaternion.LookRotation(root.forward, root.right * s.out_)) * root.rotation;
        var full = Quaternion.LookRotation(At(90 - wrist), At(-wrist)) * toBody; var had = before * Quaternion.Inverse(root.rotation * s.handRest) * root.forward;
        float roll = Vector3.SignedAngle(Vector3.ProjectOnPlane(had, fore), across, fore); s.lower.rotation = Quaternion.AngleAxis(roll * Shares * share, fore) * s.lower.rotation; hand.rotation = Quaternion.Slerp(before, full * s.handRest, share);
        // The edge looks along the knuckles, and in a swing the way the head goes.
        s.axe.localPosition = s.gripRest; var way = At(angle); if (way.y < least) { var level = new Vector3(way.x, 0, way.z); level = level.sqrMagnitude > 1e-6f ? level.normalized : root.forward; float y = Mathf.Clamp(least, -1, .95f); way = level * Mathf.Sqrt(1 - y * y) + Vector3.up * y; }          // the floor comes before the wrist
        var edge = At(angle - 90); var top = s.axe.position + way * (Head * Size(s));
        if (s.known && Dt > 0 && heldAt == Time.frameCount - 1) { var go = Vector3.ProjectOnPlane((top - s.was) / Dt, way); s.speed = Mathf.Max(s.speed, go.magnitude); float swing = Mathf.InverseLerp(3, 8, s.speed); if (swing > 0 && go.sqrMagnitude > .01f) edge = Vector3.Slerp(edge, go.normalized, swing); }
        edge = Vector3.ProjectOnPlane(edge, way).normalized; if (lies > 0) { var flat = Vector3.Cross(way, Vector3.up); if (flat.sqrMagnitude > .01f) { if (Vector3.Dot(flat, edge) < 0) flat = -flat; edge = Vector3.Slerp(edge, flat.normalized, lies); } }          // on the floor it lies on its side
        if (s.known && heldAt == Time.frameCount - 1 && Vector3.ProjectOnPlane(s.edge, way) is { sqrMagnitude: > .01f } old) { float by = Vector3.SignedAngle(old, edge, way), most = Most * 1.4f; if (Mathf.Abs(by) > most) edge = Quaternion.AngleAxis(Mathf.Sign(by) * most, way) * old.normalized; }          // the shaft rolls in the fist, it does not flicker
        if (share >= 1 && Within(s, way, edge) is > .02f and var cuts) { var first = edge; float most = Mathf.Min(Most * 1.4f, 60); for (int i = -4; i <= 4; i++) { var e = Quaternion.AngleAxis(most * i / 4, way) * first; float cost = Within(s, way, e) + Mathf.Abs(i) * .002f; if (cost < cuts) { cuts = cost; edge = e; } } }          // the shaft is past her, the edge must be too
        if (Lowest(s, way, edge) < root.position.y + .005f)          // nor does a corner of the edge go in: first the axe rolls on its side, then the shaft rises
        {
            var side = Vector3.ProjectOnPlane(edge, Vector3.up); side = Vector3.ProjectOnPlane(side.sqrMagnitude > .01f ? side : Vector3.Cross(way, Vector3.up), way).normalized; if (side.sqrMagnitude < .5f) side = edge; var stood = edge; for (int i = 1; i <= 5 && Lowest(s, way, edge) < root.position.y + .005f; i++) edge = Vector3.Slerp(stood, side, i / 5f).normalized;
            for (int i = 0; i < 12 && Lowest(s, way, edge) < root.position.y + .005f; i++) { bool ring = way.y > .1f && palm.y - way.y * Ring * Size(s) < root.position.y; way = (way + Vector3.up * (ring ? -.10f : .10f)).normalized; edge = Vector3.ProjectOnPlane(edge, way).normalized; }
        }
        if (share >= 1 || laid != Time.frameCount) Set(s, way, edge); else { var kept = s.edge; Set(s, way, edge); s.edge = kept; }
    }

    /// <summary>How deep an axe with its shaft along w and its edge along e is in her own trunk, head or legs, metres. The grip and the shaft next to it do not count.</summary>
    float Within(Side s, Vector3 w, Vector3 e)
    {
        float deep = 0, size = Size(s); var q = s.hand.TransformPoint(s.gripRest); void Part(Vector3 a, Vector3 b, float thick)
        {
            var ab = b - a; float long_ = Mathf.Max(ab.sqrMagnitude, 1e-9f); void Dot(Vector3 p) { deep = Mathf.Max(deep, thick - Vector3.Distance(p, a + ab * Mathf.Clamp01(Vector3.Dot(p - a, ab) / long_))); }
            for (int i = 0; i < 7; i++) Dot(q + w * (Mathf.Lerp(.16f, Point, i / 6f) * size)); for (int i = 0; i < 5; i++) Dot(q + (w * Mathf.Lerp(.08f, .58f, i / 4f) + e * (Edge * (i is 0 or 4 ? .7f : 1))) * size); Dot(q + (w * Head + e * (Edge * .5f)) * size);
        }
        Part(hips.position, chest.position, .10f); Part(neck.position, head.position + (head.position - neck.position).normalized * .12f, .11f); for (int i = 0; i < 2; i++) { Part(hips.position, leg[i, 0].position, .07f); Part(leg[i, 0].position, leg[i, 1].position, .055f); }
        return deep;
    }

    /// <summary>An axe that is only carried gives way to her own body: it turns to the nearest way past it.</summary>
    Vector3 OffBody(Side s, Vector3 to)
    {
        float least = Within(s, to, s.edge); if (least < .01f) return to; bool follows = s.known && heldAt == Time.frameCount - 1; var held = root.rotation * s.held; float Far(Vector3 w) => follows ? Vector3.Angle(held, w) * .0004f : 0;          // of two ways past her the nearer to where it was: it does not jump from one side to the other
        least += Far(to); var best = to; var side = Vector3.Cross(to, Mathf.Abs(to.y) < .9f ? Vector3.up : root.forward).normalized;
        for (int ring = 1; ring <= 5 && least > .004f * ring; ring++) for (int k = 0; k < 8; k++) { var w = Quaternion.AngleAxis(ring * 11, Quaternion.AngleAxis(k * 45, to) * side) * to; float cost = Within(s, w, s.edge) + ring * .004f + Far(w); if (cost < least) { least = cost; best = w; } }
        return best;
    }
}
