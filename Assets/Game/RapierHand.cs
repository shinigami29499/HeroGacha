using UnityEngine;

/// <summary>A blade in the closed right hand: the rapier of Lielle or the katana of Amarante. The model brings the blade on a bone of that hand, across the open palm; here the fingers close round the grip, the blade turns in the fist and the wrist bends the rest, so that it points where the pose asks.
/// It stays in the right hand whichever way she faces. Poser calls Lay after every pose, Fighter calls Keep when the whole body is done. A pose that says nothing about the blade (aim 0) lets it follow the forearm.
/// The katana can do more: the left fist takes the end of the grip (both), the left hand rests on the scabbard (hold), and the blade slides into the scabbard (sheath).</summary>
public class RapierHand
{
    /// <summary>Seconds this picture takes for a body that is shown outside the fight (Exhibit.cs); below 0: the time of the game.</summary>
    public float Step = -1; float Dt => Step < 0 ? Time.deltaTime : Step;
    /// <summary>Metres from the middle of the fist to the point, on the body in the fight.</summary>
    public float Blade => hers ? 1.02f : long_; readonly float long_; bool hers => fighter is Hero { job: Job.Wanderer };          // hers: Suyin's longer, curved blade
    /// <summary>It is the katana of Amarante.</summary>
    public readonly bool Katana;
    /// <summary>Her long two-handed sword: no scabbard, and the grip goes on Pommel metres behind her right fist.</summary>
    public readonly bool Long; const float Pommel = .46f;
    /// <summary>It is the greatsword of Reinhart (ReinhartMoves.cs).</summary>
    public readonly bool Great;
    const float Fist = 35, Back = -20;          // degrees the blade turns in the fist: from across the palm towards the fingers, and the other way
    const float Down = 45, Up = 35;             // degrees the wrist bends sideways: towards the little finger, towards the thumb
    const float Carried = 28;                   // a blade that is only carried lies so far from across the palm towards the fingers
    const float Shares = .55f;                  // how much of a turn of the hand about the forearm the forearm makes too, so the wrist is not wrung
    float Clear => hers ? .055f : .03f;                   // metres from the point to the floor; a curved blade hangs lower in its middle than its point
    readonly Transform root, upper, lower, hand, blade; readonly Quaternion handRest, bladeRest; readonly float size0;
    readonly Transform[] finger = new Transform[15]; readonly Quaternion[] fingerRest = new Quaternion[15];
    readonly Transform hips, chest, neck, head; readonly Transform[,] leg = new Transform[2, 2]; int laid = -9; Vector3 way; bool whole;
    readonly Transform upperL, lowerL, handL; readonly Quaternion handRestL, headRest; readonly Vector3 knuckleL; readonly Transform shoulderL; readonly Transform[] fingerL = new Transform[15]; readonly Quaternion[] fingerRestL = new Quaternion[15]; float hush;          // the free hand; hush: how far its finger is at her lips
    readonly Fighter fighter; readonly Vector3 gripRest; Vector3 spot, falls, let; float dropped;          // the fallen lets go of the blade: where it lies and points, and where she let go of it, in the axes of her body; seconds since
    float lies; int sunkAt = -9;          // how far she lies, 0 to 1, and the picture that was worked out in
    Vector3 held; int heldAt = -9; Vector3 now_, side, sideNow; int nowAt = -9;          // the way the blade had at the end of the picture before, and of this one, in the axes of her body; side: to which side of the forearm it stood
    /// <summary>The picture in which she last struck: a blow may swing the blade faster.</summary>
    public int Struck = -9;
    const float Calm = 1700, Swift = 3600, Heavy = 3300;          // degrees a second the blade turns at most, carried, in a blow, and the long sword in a blow

    /// <summary>The bone of the blade; null: this body has none.</summary>
    public static Transform Find(Animator body) { foreach (var t in body.GetComponentsInChildren<Transform>()) if (t.name is "Rapier" or "Katana" or "Greatsword") return t; return null; }

    // The long sword only: her trunk as she is modelled, a flat round shape round hips, spine, chest and upper chest, so that the left hand stays outside it.
    readonly Transform[] trunk = new Transform[5]; readonly Quaternion[] trunkRest = new Quaternion[5];

    /// <summary>To be made while the body still stands in its rest pose.</summary>
    public RapierHand(Animator body, Transform blade)
    {
        Katana = blade.name == "Katana"; Great = blade.name == "Greatsword"; Long = Katana && blade.Find("Charm_left_0"); long_ = Great ? 1.227f : Long ? 1.154f : Katana ? .865f : .92f; this.blade = blade; fighter = body.GetComponent<Fighter>(); gripRest = blade.localPosition; root = body.transform; Transform B(HumanBodyBones b) => body.GetBoneTransform(b); var back = Quaternion.Inverse(root.rotation);
        upper = B(HumanBodyBones.RightUpperArm); lower = B(HumanBodyBones.RightLowerArm); hand = B(HumanBodyBones.RightHand); handRest = back * hand.rotation; bladeRest = back * blade.rotation; gripAt = back * (blade.position - hand.position); if (Katana) { bladeRest = Quaternion.AngleAxis(90, Vector3.forward) * bladeRest; foreach (var t in body.GetComponentsInChildren<Transform>()) if (t.name == "Scabbard") { scabbard = t; sheathRest = Quaternion.Inverse(t.rotation) * root.rotation; } } size0 = hand.lossyScale.x;
        for (int k = 0; k < 15; k++) if (B(HumanBodyBones.RightThumbProximal + k) is { } t && t) { finger[k] = t; fingerRest[k] = back * t.rotation; }
        shoulderL = B(HumanBodyBones.LeftShoulder); upperL = B(HumanBodyBones.LeftUpperArm); lowerL = B(HumanBodyBones.LeftLowerArm); handL = B(HumanBodyBones.LeftHand); handRestL = back * handL.rotation; for (int k = 0; k < 15; k++) if (B(HumanBodyBones.LeftThumbProximal + k) is { } t && t) { fingerL[k] = t; fingerRestL[k] = back * t.rotation; }
        hips = B(HumanBodyBones.Hips); chest = B(HumanBodyBones.UpperChest); neck = B(HumanBodyBones.Neck); head = B(HumanBodyBones.Head); headRest = back * head.rotation;
        for (int i = 0; i < 2; i++) { leg[i, 0] = B(i == 0 ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg); leg[i, 1] = B(i == 0 ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot); }
        if (fingerL[6]) knuckleL = back * (fingerL[6].position - handL.position);
        if (Long || hers) { trunk[0] = hips; trunk[1] = B(HumanBodyBones.Spine); trunk[2] = B(HumanBodyBones.Chest); trunk[3] = chest; trunk[4] = neck; for (int i = 0; i < 4; i++) trunkRest[i] = Quaternion.Inverse(back * trunk[i].rotation); }
    }

    // How the right hand closes round the grip (model lead, the end of Tools/make_lielle.py; SpiritHand.cs uses it too): for each joint, on top of the one before, the turn against the open hand, in the axes of her body as she stands.
    internal static Quaternion Curl(float degrees) => Quaternion.AngleAxis(-degrees, Vector3.forward); internal static Quaternion Thumb(float across, float roll) => Quaternion.AngleAxis(across, Vector3.up) * Quaternion.AngleAxis(roll, Vector3.right);
    internal static readonly Quaternion[] Closed = { Thumb(26, 24), Thumb(30, 0), Thumb(26, 0), Curl(72), Curl(72), Curl(50) };

    /// <summary>For the checks: where the blade points; where its point is; how far it runs through her own body, metres; how far the wrist is bent sideways and how far the blade is turned in the fist, degrees.</summary>
    public Vector3 Way => blade.rotation * Quaternion.Inverse(bladeRest) * Vector3.forward; public Vector3 Grip => blade.position; public Vector3 Point => blade.position + Way * (Blade * Size); public float Pierced => Within(blade.position, Way, .14f, Blade); public float Wrist { get; private set; }
    /// <summary>For the checks: the same for the long grip behind her fist, which ends in the ring of the pommel; 0: a short grip.</summary>
    public float Poked => Long ? Within(blade.position, -Way, .05f, Pommel) : 0;
    /// <summary>For the checks: how far the lower end of the long sword, point or pommel, is under the floor, metres.</summary>
    public float Under => root.position.y - blade.position.y - Mathf.Min(Way.y * Blade, Long ? -Way.y * Pommel : 0);
    /// <summary>For the checks: how far the blade points from where the pose asks for it, degrees; -1: no pose asks in this picture.</summary>
    public float Astray => laid == Time.frameCount && told.sqrMagnitude > .5f ? Vector3.Angle(Way, told) : -1; Vector3 told;
    public float Turned { get; private set; } public string Asked => (Quaternion.Inverse(root.rotation) * way).ToString();
    float Size => 1;

    /// <summary>The hand after the arm has been posed. ahead, near: how the pose counts (x, z).</summary>
    public void Lay(Pose p, Vector3 ahead, Vector3 near, float share)
    {
        if (share <= 0) return; if (Katana && dropped <= 0) blade.localPosition = gripRest; laid = Time.frameCount; if (Katana) { both = p.both * share; rests = p.hold * share; sheath = p.sheath * share; } else if (!Great) hush = p.hold * share; var carried = Sunk(Carry()); var asked = ahead * p.staff.x + Vector3.up * p.staff.y + near * p.staff.z;
        told = p.aim >= .99f && share >= 1 ? asked : Vector3.zero;
        // The long sword, carried: halfway between two poses that point opposite ways it goes round outside her, level; the plain mixture would send it straight down into the floor.
        if (Long && Struck < Time.frameCount - 1 && p.aim >= 1) { float little = 1 - asked.magnitude / .7f; if (little > 0) { asked.y *= 1 - little; asked += root.right * little; } }
        way = p.aim <= 0 || asked.sqrMagnitude < 1e-6f ? carried : Between(carried, asked.normalized, p.aim); if (Struck < Time.frameCount - 1) way = OffBody(way); way = Eased(way); Turn(way, share); Close(share); whole = share >= 1;
    }

    /// <summary>The blade never leaps: from one picture to the next it turns only so far. A long way round goes low and past her outside, never over her head or through her.</summary>
    Vector3 Eased(Vector3 to)
    {
        if (nowAt != Time.frameCount) { held = now_; side = sideNow; heldAt = nowAt; nowAt = Time.frameCount; } if (Long || hers) to = Above(to); var goal = Quaternion.Inverse(root.rotation) * to;
        if (heldAt == Time.frameCount - 1 && Dt > 0)
        {
            float far = Vector3.Angle(held, goal), most = Most;
            if (far > most) { goal = Swung(held, goal, most); if (Long) { var past = Quaternion.Inverse(root.rotation) * OffBody(root.rotation * goal); goal = Vector3.Slerp(held, past, most * 1.15f / Mathf.Max(1, Vector3.Angle(held, past))); } } if (Long || hers) goal = Quaternion.Inverse(root.rotation) * Above(root.rotation * goal);          // the long one is turned only where the floor lets it, or it would be lifted to quite another side afterwards
        }
        now_ = goal; return root.rotation * goal;
    }

    float Most => (Struck >= Time.frameCount - 1 ? Long ? Heavy : Swift : Calm) * Dt;

    /// <summary>From a so many degrees towards b, both in the axes of her body; a long way round goes low and outside (the long sword level and outside, or it would meet the floor), or above her when she lies.</summary>
    Vector3 Swung(Vector3 a, Vector3 b, float degrees, bool whole = false)
    {
        if (Long && Vector3.Angle(a, b) > 90)          // in two legs, first to her side and then on, so that the whole way ends exactly at b
        {
            var beside = new Vector3(.75f, lies > 0 ? .8f : -.2f, 0).normalized; float first = Vector3.Angle(a, beside), then = Vector3.Angle(beside, b); if (whole) degrees *= (first + then) / Mathf.Max(1, Vector3.Angle(a, b));
            return degrees < first ? Vector3.Slerp(a, beside, degrees / first) : Vector3.Slerp(beside, b, (degrees - first) / Mathf.Max(then, .01f));
        }
        var axis = Vector3.Cross(a, b); if (Vector3.Angle(a, b) > 90) { var by = new Vector3(.75f, lies > 0 ? .8f : hers ? -.25f : -.8f, 0); axis = Vector3.Cross(a, by).normalized * Vector3.Angle(a, by) + Vector3.Cross(by, b).normalized * Vector3.Angle(by, b); }
        return axis.sqrMagnitude < 1e-9f ? b : Quaternion.AngleAxis(degrees, axis.normalized) * a;
    }
    Vector3 Between(Vector3 a, Vector3 b, float t) { if (t <= 0) return a; if (t >= 1) return b; var back = Quaternion.Inverse(root.rotation); a = back * a; b = back * b; return root.rotation * Swung(a, b, Vector3.Angle(a, b) * t, true); }

    /// <summary>After everything else that moves the body in a picture: the hand is closed also when a recording has moved it, and the point stays above the floor.</summary>
    public void Keep()
    {
        if (Katana && dropped <= 0) blade.localPosition = gripRest;          // out of the scabbard it is where the hand has it
        if (laid != Time.frameCount) { way = Eased(OffBody(Sunk(Carry()))); if (Katana && Within(blade.position, way) > .03f) { way = OffBody(way); now_ = Quaternion.Inverse(root.rotation) * way; } Turn(way, 1); Close(1); hush = 0; both = Fades(both); rests = Fades(rests); sheath = Fades(sheath); }
        else if (!whole) { Turn(way, 1); Close(1); }          // half a pose over a recording is still a whole grip
        var now = Way; if (blade.position.y + now.y * Blade < root.position.y + Clear) Turn(now, 1);
        if (hush > 0) { if (hers) Brim(Mathf.SmoothStep(0, 1, hush)); else Lips(Mathf.SmoothStep(0, 1, hush)); } if (Katana && !(fighter && !fighter.Alive)) { if (sheath > 0) Sheathe(sheath); if (Long) Gives(); Second(); } if (hers && dropped <= 0) { Spares(); Frees(Struck < Time.frameCount - 1 ? .001f : Blown); } Drop();
    }

    // ---- the katana: scabbard and second hand

    readonly Transform scabbard; readonly Quaternion sheathRest; readonly Vector3 gripAt; float both, rests, sheath;          // sheathRest: from the axes of the standing body to those of the scabbard; gripAt: from the wrist to the middle of the grip, in the open hand
    float Fades(float x) => Mathf.MoveTowards(x, 0, Dt * 9);          // a blow that breaks a pose off does not tear the hand away in one picture
    // Measured on her model, in the axes of the standing body: the line from the mouth of the scabbard to its end, the side its curve bulges to, and the way the blade points in it.
    static readonly Vector3 Runs = new Vector3(-.181f, -.356f, -.917f).normalized, Bulges = new Vector3(.113f, -.935f, .337f).normalized, Points = Quaternion.AngleAxis(5, Vector3.Cross(Runs, Bulges)) * Runs;
    const float Guard = .085f, Slides = .30f, Aligned = .30f, Behind = .10f, Apart = .18f, Rests = .05f;          // metres: from the middle of the fist to the guard; how far the grip goes on the way in; up to this share the blade only finds the mouth; the second fist behind the first, and the same on the long grip; the free hand behind the mouth
    float Big => root.lossyScale.x;

    /// <summary>How deep the blade is in the scabbard, for the checks: 0 not at all, 1 to the guard; metres between the grip and where it then belongs.</summary>
    public float Sheathed => sheath; public Vector3 Mouth => scabbard ? scabbard.position : root.position; public Vector3 Lies => scabbard ? scabbard.rotation * (sheathRest * Runs) : Vector3.down;
    /// <summary>For the checks: metres between the middle of the left palm and the place it should hold; below 0: it holds nothing.</summary>
    public float Slips { get; private set; } = -1;

    /// <summary>Up to a third the point finds the mouth, then the blade goes in along it. The hand goes with the grip.</summary>
    void Sheathe(float much)
    {
        if (!scabbard) return; float near = Mathf.SmoothStep(0, 1, much / Aligned), rest = 1 - Mathf.Clamp01((much - Aligned) / (1 - Aligned)); var turn = scabbard.rotation * sheathRest; Vector3 along = turn * Points, line = turn * Runs, edge = turn * Bulges; float size = hand.lossyScale.x / size0;
        var goal = scabbard.position - line * ((Guard * size + rest * Slides) * Big); var into = Vector3.Slerp(Way, along, near); var from = blade.position; var place = Vector3.Lerp(from, goal, near); float arm = (lower.position - upper.position).magnitude + (hand.position - lower.position).magnitude; var grip = blade.position - hand.position; place = Vector3.Lerp(upper.position + Vector3.ClampMagnitude(place - grip - upper.position, arm * .97f) + grip, place, Mathf.Clamp01((much - Aligned) / .1f)); var aims = Quaternion.Inverse(root.rotation) * into; float left = 0;
        if (heldAt == Time.frameCount - 1 && Dt > 0) { float far = Vector3.Angle(held, aims), most = Most * .85f; if (far > most) { left = far - most; into = root.rotation * Swung(held, aims, most); } }          // here too the blade is turned and does not leap
        for (int k = 0; k < 3; k++) { Reach(upper, lower, hand, hand.position + (place - blade.position), Vector3.down * .7f - Chest * .5f + Right_ * .6f); Turn(into, 1); }
        Close(1); var fits = Quaternion.LookRotation(along, edge) * Quaternion.Inverse(Quaternion.LookRotation(Vector3.forward, Vector3.right)) * bladeRest;
        near *= 1 - Mathf.Clamp01(left / 15); blade.SetPositionAndRotation(Vector3.Lerp(blade.position, place, near), Quaternion.Slerp(blade.rotation, fits, near)); way = Way; now_ = Quaternion.Inverse(root.rotation) * way;
    }
    Vector3 Chest => Vector3.Cross(upper.position - upperL.position, Vector3.up).normalized; Vector3 Right_ => (upper.position - upperL.position).normalized;

    // For each part of the trunk, metres on the body in the fight: half its breadth and half its depth at its lower and upper end, and how far its middle is ahead of the bone there.
    static readonly float[,] Round_ = { { .136f, .106f, .132f, .110f, .004f, .006f }, { .114f, .096f, .102f, .088f, -.002f, .014f }, { .102f, .090f, .094f, .084f, .014f, .020f }, { .096f, .084f, .100f, .096f, .028f, .026f } };
    /// <summary>How deep a ball of this thickness, a piece of the left hand or its forearm, is in her trunk, head or legs, metres, and which way is out. On her right side there is no way behind or through her for a left arm: there it stays ahead of her.</summary>
    float Flesh(Vector3 p, float thick, out Vector3 out_)
    {
        float deep = 0; var away = Vector3.zero;
        for (int k = 0; k < 4; k++)
        {
            var turn = trunk[k].rotation * trunkRest[k]; var o = Quaternion.Inverse(turn) * (p - trunk[k].position); float t = o.y / Mathf.Max(.02f, (trunk[k + 1].position - trunk[k].position).magnitude); if (t < (k == 0 ? -1.8f : -.08f) || t > (k == 3 ? 1.12f : 1.08f)) continue; t = Mathf.Clamp01(t);
            float a = Mathf.Lerp(Round_[k, 0], Round_[k, 2], t), b = Mathf.Lerp(Round_[k, 1], Round_[k, 3], t); o.y = 0; o.z -= Mathf.Lerp(Round_[k, 4], Round_[k, 5], t); float far = o.magnitude, size = far < 1e-4f ? b : far / Mathf.Sqrt(o.x * o.x / (a * a) + o.z * o.z / (b * b)), d = size + thick - far;
            if (o.x > 0) { if (o.x > a + .22f) continue; d = b - .5f * Mathf.Max(0, o.x - .6f * a) + thick - o.z; if (d > deep) { deep = d; away = turn * Vector3.forward; } }
            else if (d > deep) { deep = d; away = turn * (o + new Vector3(0, 0, .6f * Mathf.Max(0, size - far))).normalized; }
        }
        void Part(Vector3 a, Vector3 b, float r) { var ab = b - a; var from = p - (a + ab * Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-9f))); float d = r + thick - from.magnitude; if (d > deep) { deep = d; away = from.normalized; } }
        Part(neck.position, head.position + (head.position - neck.position).normalized * .12f, .10f); for (int i = 0; i < 2; i++) { Part(hips.position, leg[i, 0].position, .07f); Part(leg[i, 0].position, leg[i, 1].position, .05f); }
        out_ = away; return deep;
    }

    /// <summary>The long grip behind her fist never runs through her, nor does the left fist on it: where a turn would bring them into trunk, head or leg, the hands give way with it, straight out of her.</summary>
    void Gives()
    {
        if (both > 0) Slides_();
        for (int k = 0; k < 4; k++)
        {
            float deep = Within(blade.position, -Way, .05f, Pommel, Cloth, out var out_); if (both > 0) { float fist = Flesh(blade.position - Way * slot, Knuckles, out var off) * Mathf.SmoothStep(0, 1, both); if (fist > deep) { deep = fist; out_ = off; } } if (deep <= .001f) break; var to = Way; var elbow = lower.position - (upper.position + hand.position) / 2;
            Reach(upper, lower, hand, hand.position + out_ * deep, elbow.sqrMagnitude > 1e-5f ? elbow : Vector3.down); Turn(to, 1);
        }
        // Neither the point nor the ring at the other end goes under the floor: what the wrist cannot do the arm does.
        for (int k = 0; k < 4; k++)
        {
            var at = Way; float under = root.position.y + Clear * .5f - blade.position.y - Mathf.Min(at.y * Blade, -at.y * Pommel); if (under <= .001f) break; var bend = lower.position - (upper.position + hand.position) / 2;
            Reach(upper, lower, hand, hand.position + Vector3.up * under, bend.sqrMagnitude > 1e-5f ? bend : Vector3.up); Turn(at, 1);
        }
    }
    /// <summary>The same for Suyin's sword, whose grip goes on a hand's breadth behind her fist: the arm gives way where its end would be in her. Not in a blow, whose line is its own.</summary>
    void Spares()
    {
        if (Struck < Time.frameCount - 1) for (int k = 0; k < 4; k++) { float deep = Within(blade.position, -Way, .05f, .19f, .03f, out var out_); if (deep <= .002f) break; var to = Way; var elbow = lower.position - (upper.position + hand.position) / 2; Reach(upper, lower, hand, hand.position + out_ * deep, elbow.sqrMagnitude > 1e-5f ? elbow : Vector3.down); Turn(Within(blade.position, to) > .01f ? OffBody(to) : to, 1); }
        // And where the wrist cannot lift the blade off the floor, the arm does.
        for (int k = 0; k < 3; k++) { var at = Way; float under = root.position.y + Clear * .8f - blade.position.y - Mathf.Min(at.y * Blade, -at.y * .19f); if (under <= .001f) break; var bend = lower.position - (upper.position + hand.position) / 2; Reach(upper, lower, hand, hand.position + Vector3.up * under, bend.sqrMagnitude > 1e-5f ? bend : Vector3.up); Turn(at, 1); }
    }
    const float Cloth = .02f, Knuckles = .035f, Sleeve = .03f, Cuff = .06f;          // metres her clothes and the thickness of the grip add to the body; half the thickness of a fist, of a forearm and of the guard at the wrist

    float slot = Apart; int slotAt = -9; float elbowOut; int elbowAt = -9;          // how far behind the right fist the left one holds the long grip now; how many degrees its elbow is lifted away from her, and in which picture
    /// <summary>The left fist slides along the long grip to where the arm reaches it and it is outside her.</summary>
    void Slides_()
    {
        float arm = (lowerL.position - upperL.position).magnitude + (handL.position - lowerL.position).magnitude, best = Apart, least = 99;
        for (int k = 0; k <= 14; k++) { float s = .11f + k * .02f; var at = blade.position - Way * s; float cost = Mathf.Abs(s - Apart) * .12f + Mathf.Max(0, (at - upperL.position).magnitude - arm - .01f) * 3 + Flesh(at, Knuckles, out _); if (cost < least) { least = cost; best = s; } }
        slot = slotAt < Time.frameCount - 1 ? best : slotAt == Time.frameCount ? slot : Mathf.MoveTowards(slot, best, Dt * 1.5f); slotAt = Time.frameCount;
    }

    /// <summary>The left arm of the long sword brings its wrist here: outside her, and with the elbow lifted so far that the forearm is outside her too.</summary>
    void ReachOut(Vector3 goal, float held = 0)
    {
        if (held < 1) for (int k = 0; k < 3; k++) { float deep = Flesh(goal, Sleeve, out var off); if (deep <= .001f) break; goal += off * (deep * (1 - held)); }
        if (held <= 0) goal.y = Mathf.Max(goal.y, root.position.y + .04f); var hint = Vector3.down - Right_ * .55f + Chest * .1f; var axis = (goal - upperL.position).normalized; float best = 0, least = 99; bool first = elbowAt < Time.frameCount - 1;
        for (int k = -3; k <= 12; k++) { float lift = k * 10, cost = Mathf.Abs(lift) * .0002f; Reach(upperL, lowerL, handL, goal, Quaternion.AngleAxis(lift, axis) * hint); for (int i = 0; i <= 7; i++) cost += Flesh(Vector3.Lerp(lowerL.position, handL.position, i / 8f), Sleeve, out _) * (i < 2 ? .15f : 1); if (cost < least) { least = cost; best = lift; } }
        if (elbowAt != Time.frameCount) { elbowOut = first ? best : Mathf.MoveTowards(elbowOut, best, Dt * 700); elbowAt = Time.frameCount; }
        Reach(upperL, lowerL, handL, goal, Quaternion.AngleAxis(elbowOut, axis) * hint);
    }

    Vector3 wristAt, faced; int wristSeen = -9; const float Hurries = 9;          // where the left wrist was at the end of the picture before, in the axes of her body; metres a second it moves at most on its way to the grip or from it
    /// <summary>The left hand of the long sword does not leap when it takes the grip or leaves it.</summary>
    void Calms(float much)
    {
        var at = Quaternion.Inverse(root.rotation) * (handL.position - root.position);
        if (wristSeen == Time.frameCount - 1 && Vector3.Angle(faced, root.forward) < 30 && much < 1 && (at - wristAt).magnitude > Hurries * Dt && Dt > 0) { var turn = handL.rotation; ReachOut(root.position + root.rotation * Vector3.MoveTowards(wristAt, at, Hurries * Dt)); handL.rotation = turn; for (int k = 0; k < 4; k++) { float deep = Palm(out var off); if (deep <= .002f) break; ReachOut(handL.position + off * deep); handL.rotation = turn; } at = Quaternion.Inverse(root.rotation) * (handL.position - root.position); }
        wristAt = at; faced = root.forward; wristSeen = Time.frameCount;
    }

    /// <summary>The left hand: on the end of the grip, or on the scabbard just behind its mouth.</summary>
    void Second()
    {
        Slips = -1; Loose = 0; if (Long && both <= 0) { Frees(); Calms(0); return; } if (both <= 0 && rests <= 0) return; float size = hand.lossyScale.x / size0; if (rests > 0 && scabbard) Grasp(scabbard.position + Lies * (Rests * Big), -Lies, Mathf.SmoothStep(0, 1, rests));
        // Where the arm does not reach the grip at the end of a wide cut, the left hand lets go of it for a moment.
        if (both > 0)
        {
            var end = blade.position - Way * (Long ? slot : Behind * size * Big); float arm = (lowerL.position - upperL.position).magnitude + (handL.position - lowerL.position).magnitude, over = (end - upperL.position).magnitude - arm - .04f;
            // With the long sword it is the right arm that bends then, so that both fists stay on the grip.
            if (Long) for (int k = 0; k < 2 && over > -.02f; k++) { var to = Way; var elbow = lower.position - (upper.position + hand.position) / 2; Reach(upper, lower, hand, hand.position + (upperL.position - end).normalized * (Mathf.Min(over + .02f, .12f) * Mathf.SmoothStep(0, 1, both)), elbow.sqrMagnitude > 1e-5f ? elbow : Vector3.down); Turn(to, 1); end = blade.position - Way * slot; over = (end - upperL.position).magnitude - arm - .04f; }
            float holds = 1 - Mathf.SmoothStep(0, 1, over / .07f); if (both >= 1) Loose = 1 - holds; float much = Mathf.SmoothStep(0, 1, both) * holds; Grasp(end, Way, much);
            // Where her fist or the long grip would be in her, both hands give way with the sword; an end that would be under the floor is lifted.
            if (Long) for (int k = 0; k < 6; k++)
            {
                float deep = Palm(out var off) * much; off = (off + Chest * .7f).normalized; float poked = Within(blade.position, -Way, .05f, Pommel, Cloth, out var away); if (poked > deep) { deep = poked; off = away; } float low = root.position.y + Clear * .5f - blade.position.y - Mathf.Min(Way.y * Blade, -Way.y * Pommel); if (low > deep) { deep = low; off = Vector3.up; } if (deep <= .002f) break; var to = Way; var elbow = lower.position - (upper.position + hand.position) / 2; Reach(upper, lower, hand, hand.position + off * deep, elbow.sqrMagnitude > 1e-5f ? elbow : Vector3.down); Turn(to, 1); Grasp(blade.position - Way * slot, Way, much);
            }
            if (Long && much < 1) { var turn = handL.rotation; for (int k = 0; k < 5; k++) { float deep = Palm(out var off); if (deep <= .002f) break; ReachOut(handL.position + off * deep); handL.rotation = turn; } }
            if (Long) Calms(much);
        }
    }
    /// <summary>For the checks: how much the left hand lets go of a grip which the pose wants it to hold, 0 to 1.</summary>
    public float Loose { get; private set; }

    /// <summary>How deep the left hand, as it is now, is in her: forearm, wrist, knuckles, the tips of its fingers.</summary>
    float Palm(out Vector3 out_)
    {
        float deep = Flesh(Vector3.Lerp(lowerL.position, handL.position, .88f), Cuff, out out_); void Try(Vector3 p, float thick) { float d = Flesh(p, thick, out var off); if (d > deep) { deep = d; } else return; outest = off; }
        outest = out_; for (int i = 3; i <= 6; i++) Try(Vector3.Lerp(lowerL.position, handL.position, i / 8f), Sleeve); for (int f = 1; f < 5; f++) if (fingerL[f * 3] && fingerL[f * 3 + 2]) { var a = fingerL[f * 3].position; var c = fingerL[f * 3 + 2].position; Try(a, .03f); Try(c + (c - fingerL[f * 3 + 1].position) * .6f, .018f); } for (int j = 1; j < 3; j++) if (fingerL[j]) Try(fingerL[j].position, .03f); out_ = outest; return deep;
    }
    Vector3 outest; const float Blown = .04f;          // metres the free hand and its guard may be in her during a blow, before the arm gives way: its swing is the pose's

    /// <summary>The left hand when it holds nothing: where the pose or the recording has it, but never in her.</summary>
    void Frees(float least = .001f)
    {
        var turn = handL.rotation; float arm = 0; for (int i = 1; i <= 6; i++) arm = Mathf.Max(arm, Flesh(Vector3.Lerp(lowerL.position, handL.position, i / 8f), Sleeve, out _)); float deep = Palm(out var off); if (Mathf.Max(arm, deep) <= least && (least > .001f || elbowAt < Time.frameCount - 1)) return;
        ReachOut(handL.position); handL.rotation = turn; for (int k = 0; k < 4; k++) { deep = Palm(out off); if (deep <= .002f) break; ReachOut(handL.position + off * deep); handL.rotation = turn; }
    }

    /// <summary>The left fist round something at this place that runs this way, the thumb ahead. What the fist cannot turn the wrist bends.</summary>
    void Grasp(Vector3 at, Vector3 along, float much)
    {
        float size = handL.lossyScale.x / size0; var palm = new Vector3(-gripAt.x, gripAt.y, gripAt.z) * size; var from = handL.position; var free = handL.rotation; var turn = Quaternion.identity; var wrist = from; var back = Quaternion.Inverse(Quaternion.LookRotation(Vector3.forward, Vector3.left));
        for (int k = 0; k < 3; k++)
        {
            var fore = (k == 0 ? at - lowerL.position : handL.position - lowerL.position).normalized; var across = Vector3.ProjectOnPlane(along, fore); across = across.sqrMagnitude > 1e-4f ? across.normalized : Vector3.up; float off = Vector3.Angle(along, across);
            var thumb = off < .5f ? along : Vector3.Slerp(along, across, Mathf.Min(1, (Vector3.Dot(along, fore) > 0 ? Fist : -Back) / off)); var fingers = Vector3.ProjectOnPlane(fore, thumb).normalized;
            turn = Quaternion.LookRotation(thumb, fingers) * back; wrist = at - turn * palm; Reach(upperL, lowerL, handL, wrist, Vector3.down - Right_ * .55f + Chest * .1f);
        }
        if (Long) ReachOut(Vector3.Lerp(from, wrist, much), much); else Reach(upperL, lowerL, handL, Vector3.Lerp(from, wrist, much), Vector3.down - Right_ * .55f + Chest * .1f); var full = turn * handRestL; handL.rotation = Quaternion.Slerp(free, full, much); if (much >= 1) Slips = (handL.position + turn * palm - at).magnitude;
        var stands = handL.rotation * Quaternion.Inverse(handRestL); var bent = Quaternion.identity;
        for (int k = 0; k < 15; k++) { var c = Closed[k < 3 ? k : 3 + k % 3]; c = new Quaternion(c.x, -c.y, -c.z, c.w); bent = k % 3 == 0 ? c : bent * c; if (fingerL[k]) fingerL[k].rotation = Quaternion.Slerp(fingerL[k].rotation, stands * bent * fingerRestL[k], much); }
    }

    /// <summary>Somebody who has fallen lets go: the blade drops out of the opening hand and lies flat on the floor beside her, pointing past her head: along her body it is seen to lie, across it our slanted view would show it standing. Suyin's long blade does not swing round: it stays pointing to her feet if it did so in her hand. Whoever is only knocked down keeps it.</summary>
    void Drop()
    {
        if (!fighter || fighter.Alive || lies < (hers ? .3f : 1)) { if (dropped > 0) { dropped = 0; blade.localPosition = gripRest; } return; }
        var back = Quaternion.Inverse(root.rotation);
        if (dropped <= 0)
        {
            blade.localPosition = gripRest; var spine = Vector3.ProjectOnPlane(neck.position - hips.position, Vector3.up).normalized; var from = Vector3.ProjectOnPlane(blade.position - hips.position, Vector3.up); var out_ = Vector3.ProjectOnPlane(from, spine);
            out_ = out_.sqrMagnitude > .0025f ? out_.normalized : Vector3.Cross(Vector3.up, spine); var to = hips.position + spine * Mathf.Clamp(Vector3.Dot(from, spine), 0, .45f) + out_ * Mathf.Max(Aside, Vector3.Dot(from, out_)); to.y = root.position.y + Clear + (hers ? .012f : 0);
            spot = back * (to - root.position); falls = back * ((hers && Vector3.Dot(Way, spine) < 0 ? -spine : spine) + out_ * .3f).normalized; let = back * (blade.position - root.position);
        }
        dropped += Dt; float t = Mathf.Clamp01(dropped / Falls), down = t * t, turn = Mathf.SmoothStep(0, 1, t); var held = hers ? root.position + root.rotation * let : blade.position; var place = root.position + root.rotation * spot;
        var at = Vector3.Lerp(held, place, turn); at.y = Mathf.Lerp(held.y, place.y, down); blade.position = at; blade.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Way, root.rotation * falls), turn) * blade.rotation;
        if (hers) { float under = root.position.y + Clear * .8f - at.y - Mathf.Min(Way.y * Blade, -Way.y * .19f); if (under > 0) blade.position = at + Vector3.up * under; }          // the long blade turns over the floor, not through it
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
        var full = Quaternion.LookRotation(palm, points) * Quaternion.Inverse(Quaternion.LookRotation(Vector3.down, Vector3.left)); var goal = mouth - points * Finger; Reach(upperL, lowerL, handL, Vector3.Lerp(handL.position, goal, much), Vector3.down + root.forward * .25f); handL.rotation = Quaternion.Slerp(free, full * handRestL, much);
        var stands = handL.rotation * Quaternion.Inverse(handRestL); var turn = Quaternion.identity;
        for (int k = 0; k < 15; k++) { var c = k is >= 3 and < 6 ? Quaternion.identity : Closed[k < 3 ? k : 3 + k % 3]; c = new Quaternion(c.x, -c.y, -c.z, c.w); turn = k % 3 == 0 ? c : turn * c; if (fingerL[k]) fingerL[k].rotation = Quaternion.Slerp(fingerL[k].rotation, stands * turn * fingerRestL[k], much); }
    }
    const float MouthUp = .008f, MouthOut = .115f, Finger = .125f;          // metres on a head and hand of size 1: from the head bone up and ahead to just before her lips; from the wrist to the last joint of the first finger
    /// <summary>The gesture of Suyin's card: the left hand at the front left edge of her straw hat, the fingers over the rim and the thumb under it. Set against the hat as it stands at the end of the picture, tipped back as it is (Dangle.cs), so the hand never goes through the straw, whatever the head does.</summary>
    public float Lifts => hers ? Mathf.SmoothStep(0, 1, hush) : 0;          // how far her hand is at the hat
    void Brim(float much)
    {
        var face = head.rotation * Quaternion.Inverse(root.rotation * headRest) * root.rotation; float size = head.lossyScale.y; var out_ = Quaternion.AngleAxis(-RimAside, Vector3.up) * Vector3.forward; var tip = Quaternion.AngleAxis(-Dangle.Tip, Vector3.right);
        var at = new Vector3(0, RimUp + RimTip * Mathf.Cos(RimAside * Mathf.Deg2Rad), RimAhead) + out_ * RimFar; at = head.position + face * (HatAt + tip * (at - HatAt)) * size;
        // The hand comes from outside: its fingers point in over the straw, up its slope, the palm is on it and the thumb goes under it. All in the axes of the standing body, where the open left hand points to her left with the palm down.
        var hat = face * tip; Vector3 In(float d) => hat * (Vector3.up * Mathf.Sin(d * Mathf.Deg2Rad) - out_ * Mathf.Cos(d * Mathf.Deg2Rad)); Vector3 Off(float d) => hat * (Vector3.up * Mathf.Cos(d * Mathf.Deg2Rad) + out_ * Mathf.Sin(d * Mathf.Deg2Rad)); Vector3 points = In(RimSlope + RimTilt), up = Off(RimSlope + RimTilt); var turn = Quaternion.LookRotation(Vector3.Cross(points, -up), up);
        float hand_ = handL.lossyScale.x / size0; var wrist = at + (Off(RimSlope) * RimOver - In(RimSlope) * RimOutside) * size - turn * knuckleL * hand_; var free = handL.rotation; var from = handL.position;
        // So high up the shoulder rises with the arm.
        if (shoulderL) { Vector3 is_ = upperL.position - shoulderL.position, to = wrist - shoulderL.position; shoulderL.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(is_, to), Mathf.Min(1, Shrugs / Mathf.Max(1, Vector3.Angle(is_, to))) * much) * shoulderL.rotation; }
        Reach(upperL, lowerL, handL, Vector3.Lerp(from, wrist, much) + hat * out_ * (RimRound * Mathf.Sin(much * Mathf.PI)), Vector3.down * .55f - Right_ * .8f);
        // The forearm takes its part of the turn of the hand, so the wrist is not wrung.
        var fore = (handL.position - lowerL.position).normalized; var full = turn * handRestL; var has = Vector3.ProjectOnPlane(handL.rotation * Quaternion.Inverse(handRestL) * Vector3.up, fore); var wants = Vector3.ProjectOnPlane(up, fore);
        if (has.sqrMagnitude > .01f && wants.sqrMagnitude > .01f) lowerL.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(has, wants, fore) * Shares * much, fore) * lowerL.rotation;
        handL.rotation = Quaternion.Slerp(free, full, much); var stands = handL.rotation * Quaternion.Inverse(handRestL); var bent = Quaternion.identity;
        for (int k = 0; k < 15; k++) { var c = k < 3 ? Below[k] : Quaternion.AngleAxis(Over[k % 3] + (k / 3 - 1) * 3, Vector3.forward); bent = k % 3 == 0 ? c : bent * c; if (fingerL[k]) fingerL[k].rotation = Quaternion.Slerp(fingerL[k].rotation, stands * bent * fingerRestL[k], much); }
    }
    static readonly float[] Over = { 36, 10, 8 }; static readonly Quaternion[] Below = { Quaternion.AngleAxis(50, Vector3.right) * Quaternion.AngleAxis(-15, Vector3.up), Quaternion.AngleAxis(-12, Vector3.up), Quaternion.AngleAxis(-10, Vector3.up) };          // degrees each joint of the fingers bends over the straw, the little finger a little more; the thumb goes down and beside them
    const float RimSlope = 24, RimTilt = 42, Shrugs = 24, RimRound = .13f, RimOver = .014f, RimOutside = .010f;          // degrees the straw rises towards the crown, the back of the hand rises above it, and the shoulder gives; metres the hand goes round the edge on its way up or down; metres from the edge of the rim to the knuckles: above it, and outside
    static readonly Vector3 HatAt = new(0, .165f, -.082f); const float RimUp = .110f, RimTip = .044f, RimAhead = -.011f, RimFar = .214f, RimAside = 66;          // metres on a head of size 1, from the head bone, the hat not tipped: where its own bone stands; the height of the middle of the rim, how much higher it is in front, where its middle is, and from there to the edge; degrees from straight ahead to her left
    /// <summary>The arm brings its wrist here; aside: where the elbow points.</summary>
    static void Reach(Transform a, Transform b, Transform c, Vector3 goal, Vector3 aside) => Bend(a, b, c, goal, aside, false);
    /// <summary>An arm of upper arm a, forearm b and hand c brings the wrist to goal, its elbow towards a direction. spare: where that direction lies along the arm, the elbow goes down.</summary>
    internal static void Bend(Transform a, Transform b, Transform c, Vector3 goal, Vector3 towards, bool spare)
    {
        float x = Vector3.Distance(a.position, b.position), y = Vector3.Distance(b.position, c.position); var to = goal - a.position; float d = Mathf.Clamp(to.magnitude, Mathf.Abs(x - y) + .02f, (x + y) * .998f); to.Normalize();
        var hint = Vector3.ProjectOnPlane(towards, to); hint = !spare || hint.sqrMagnitude > 1e-6f ? hint.normalized : Vector3.ProjectOnPlane(Vector3.down, to).normalized; float k = Mathf.Clamp((x * x + d * d - y * y) / (2 * x * d), -1, 1); var joint = to * (k * x) + hint * (Mathf.Sqrt(1 - k * k) * x);
        a.rotation = Quaternion.FromToRotation(b.position - a.position, joint) * a.rotation; b.rotation = Quaternion.FromToRotation(c.position - b.position, a.position + to * d - b.position) * b.rotation;
    }

    /// <summary>When she lies the blade lies too: it sinks to the floor beside her, away from her head. The long sword stays down until her hips are off the floor, whatever her trunk does.</summary>
    Vector3 Sunk(Vector3 to)
    {
        var spine = (neck.position - hips.position).normalized; bool down = (spine.y < .45f || Long && lies > 0) && hips.position.y - root.position.y < .42f; if (sunkAt < Time.frameCount - 1) lies = 0; if (sunkAt != Time.frameCount) lies = Mathf.MoveTowards(lies, down ? 1 : 0, Dt * 6); sunkAt = Time.frameCount; if (lies <= 0) return to;
        var feet = Vector3.ProjectOnPlane(-spine, Vector3.up).normalized; var out_ = Vector3.ProjectOnPlane(upper.position - upperL.position, Vector3.up); out_ = Vector3.ProjectOnPlane(out_, feet); out_ = out_.sqrMagnitude > 1e-4f ? out_.normalized : Vector3.Cross(Vector3.up, feet);
        float y = Mathf.Clamp((root.position.y + Clear + .01f - blade.position.y) / Blade, -.3f, .3f); var flat = (out_ + feet * .5f).normalized * Mathf.Sqrt(1 - y * y) + Vector3.up * y; return Between(to, flat, Mathf.SmoothStep(0, 1, lies));
    }

    /// <summary>Where the blade points when nobody asks: over the thumb, a little towards the knuckles.</summary>
    Vector3 Carry() { var turn = hand.rotation * Quaternion.Inverse(root.rotation * handRest) * root.rotation; return turn * (Quaternion.AngleAxis(Carried, Vector3.up) * Vector3.forward); }

    /// <summary>The same way, but so that the point stays off the floor.</summary>
    float Least => (root.position.y + Clear - blade.position.y) / Blade;
    Vector3 Above(Vector3 to)
    {
        float least = Least; if (to.y >= least) return to; var level = new Vector3(to.x, 0, to.z); level = level.sqrMagnitude > 1e-6f ? level.normalized : root.forward; float y = Mathf.Clamp(least, -1, .95f); return level * Mathf.Sqrt(1 - y * y) + Vector3.up * y;
    }

    void Turn(Vector3 to, float share)
    {
        float least = Least; to = Above(to);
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
        if (!Great) return;          // his other fist is closed round the handle of the shield
        stands = handL.rotation * Quaternion.Inverse(handRestL); for (int k = 0; k < 15; k++) { var c = Closed[k < 3 ? k : 3 + k % 3]; c = new Quaternion(c.x, -c.y, -c.z, c.w); turn = k % 3 == 0 ? c : turn * c; if (fingerL[k]) fingerL[k].rotation = Quaternion.Slerp(fingerL[k].rotation, stands * turn * fingerRestL[k], share); }
    }

    /// <summary>How deep a blade at q that points w is in her own trunk, head or legs, metres. The guard and what is next to the fist do not count.</summary>
    float Within(Vector3 q, Vector3 w) => Within(q, w, .14f, Blade);
    float Within(Vector3 q, Vector3 w, float near, float far) => Within(q, w, near, far, 0, out _);
    float Within(Vector3 q, Vector3 w, float near, float far, float more, out Vector3 out_)
    {
        float deep = 0; var away = Vector3.zero; void Part(Vector3 a, Vector3 b, float thick)
        {
            var ab = b - a; float long_ = Mathf.Max(ab.sqrMagnitude, 1e-9f); for (int i = 0; i < 12; i++) { var p = q + w * Mathf.Lerp(near, far, i / 11f); var from = p - (a + ab * Mathf.Clamp01(Vector3.Dot(p - a, ab) / long_)); float d = thick + more - from.magnitude; if (d > deep) { deep = d; away = from; } }
        }
        Part(hips.position, chest.position, .10f); Part(neck.position, head.position + (head.position - neck.position).normalized * .12f, .10f); for (int i = 0; i < 2; i++) { Part(hips.position, leg[i, 0].position, .07f); Part(leg[i, 0].position, leg[i, 1].position, .05f); }
        out_ = away.normalized; return deep;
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
