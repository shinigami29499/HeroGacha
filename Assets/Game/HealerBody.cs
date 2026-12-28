using UnityEngine;

/// <summary>What the healer adds after Poser.Apply, the same sums as Body.pose and hold_staff in Tools/play_moves.py: her head level, the staff in her fist, neither it nor a hand before her face, both hands round the shaft, the free hand at her robe.
/// The staff goes with the leading hand, like every move of the game it is mirrored when she faces the other side. Use: Wake once while she stands in her rest pose, Lay after every Poser.Apply.</summary>
public class HealerBody
{
    const float Foot = .80f;          // the staff in the fight, metres below the fist
    // Metres on the screen between the middle of her face and: the shaft, the middle of the head of the staff (a ring), a fist. The same numbers as in Tools/play_moves.py.
    const float OffShaft = .17f, OffHead = .301f, OffFist = .235f, HeadAt = .539f, Slide = .18f, SlideBoth = .04f;
    const float Fists = .07f;          // so near do the two hands come on the shaft, unless a pose asks for less
    // The staff changes sides of her face: seconds it takes, degrees its head is tipped from upright on the screen towards the camera, metres past the middle before it starts, how much further from her it goes meanwhile.
    const float SwingTime = .4f, Tip = 45, HoldSide = .03f, Out = .23f;
    const float Step = .175f, Spin = 13;          // however fast she turns, the fist and the staff travel no further than this in 1/30 s
    const float LegRoom = .12f;          // metres between the shaft and the middle of her shin or foot
    const float CouchDown = .2f, CouchTurn = -40;          // a staff sent level to the enemy passes beside her: the fist this much lower, the staff turned about the upright
    // The staff stays on its side while the second hand is this far on it; so much too near her face is let pass (the measure is generous).
    const float Held = .6f, Slack = .03f;
    readonly Transform hips; readonly Transform[,] leg = new Transform[2, 3];          // lower leg, foot, toes
    // What is kept from moment to moment: which side of her face the staff is on and goes to, where fist and staff were, when, and where she was then.
    bool kept, keptEast; float side, goes, keptAt; Vector3 keptHips, keptFist, keptWay;
    readonly Transform root, staff, neck, head, chest; readonly Poser poser; readonly Cloth cloth;
    readonly Transform[] upper = new Transform[2], lower = new Transform[2], hand = new Transform[2];          // 0 left, 1 right
    readonly Quaternion[] handRest = new Quaternion[2]; readonly Quaternion neckRest, headRest, chestRest, staffRest;
    Vector3 offset; bool fitted; readonly float handScale;          // from the left wrist to the middle of the fist, seen from her root
    // How far the fist has given way, where the second hand is along the shaft and how it is turned round it: these follow softly, else both hands twitch whenever the best place changes.
    const float Soft = 14; Vector3 gave; float along_, round_; bool second_; float soft;
    float lies;          // how far she is down: then the staff lies flat, through her fist
    // Her staff hangs on the bone of her left hand: whatever moves that hand after the staff was put into its place takes it along. So it is put there last, and once more when the whole body is done (Keep).
    int holds; Vector3 inHand; Quaternion turnHand; bool put;
    /// <summary>For the checks, measured on the staff as it is drawn: metres between the shaft and the palm that holds it, and the second one while both hold it; how far it is tipped from upright, degrees; how far she is down, 0 to 1; how deep an end of it is in the floor, metres; how deep the shaft is in her trunk, head or legs; how much too near her face it stands for the one who looks.</summary>
    public float Grasp { get { if (!staff || !put) return 0; return Off_(holds); } }
    public float Gap => staff && put && both_ > .99f ? Off_(1 - holds) : 0;
    public float Tipped => staff ? Vector3.Angle(Way, Vector3.up) : 0; public float Lies => lies;
    public float Sunk => staff && put ? Mathf.Max(0, root.position.y - Mathf.Min((staff.position - Way * (Foot * Size)).y, (staff.position + Way * (Top * Size)).y)) : 0;
    public float Pierced => staff && put ? Within(staff.position, Way, Size) : 0;
    public float Brush => staff && put && lies < .5f && Camera.main ? Short(Palm(holds), Way, Size) : 0;
    public Vector3 Shaft => staff ? Way : Vector3.up;
    float Size => hand[0].lossyScale.x / handScale;
    /// <summary>Only while a check looks: the worst of the hand that carries it and of the second one since Watch, how many pictures there were with the second one on it, how many of them over 2 cm, and when the worst was.</summary>
    public static float Worst, Second, When; public static int Pictures, Loose; public static bool Watched;
    public static void Watch() { Worst = Second = When = 0; Pictures = Loose = 0; Watched = true; }
    float both_; Vector3 Way => staff.rotation * Quaternion.Inverse(staffRest) * Vector3.forward;
    float Off_(int i) { var d = Palm(i) - staff.position; return (d - Way * Vector3.Dot(d, Way)).magnitude; }
    /// <summary>After everything else that moves the body in a picture: the staff is where her hand is now.</summary>
    public void Keep()
    {
        if (!staff || !put) return; var hold = hand[holds];
        void Set() => staff.SetPositionAndRotation(hold.TransformPoint(inHand), hold.rotation * turnHand);
        Set();
        // The limits of her joints may have drawn the second hand off the shaft: it goes back, by its arm alone.
        float bring = Mathf.SmoothStep(0, 1, (both_ - .7f) / .3f); int other = 1 - holds;
        for (int k = 0; k < 3 && bring > 0; k++)
        {
            var way = Way; var miss = Palm(other) - staff.position; miss -= way * Vector3.Dot(miss, way); if (miss.magnitude < .003f) break;
            var turned = hand[other].rotation; Reach(other, hand[other].position - miss * bring); hand[other].rotation = turned; Set();          // facing left the staff hangs on this other hand and would go along
        }
        if (!Watched) return;
        Worst = Mathf.Max(Worst, Grasp); if (both_ <= .99f) return;
        float g = Gap; Pictures++; if (g > .02f) Loose++; if (g > Second) { Second = g; When = Time.time; }
    }

    public HealerBody(Animator body, Poser poser)
    {
        this.poser = poser; root = body.transform; cloth = body.GetComponent<Cloth>();
        foreach (var t in body.GetComponentsInChildren<Transform>()) if (t.name == "Staff") staff = t;
        Transform B(HumanBodyBones b) => body.GetBoneTransform(b); var back = Quaternion.Inverse(root.rotation);
        for (int i = 0; i < 2; i++)
        {
            upper[i] = B(i == 0 ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm); lower[i] = B(i == 0 ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm); hand[i] = B(i == 0 ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
            handRest[i] = back * hand[i].rotation;
        }
        neck = B(HumanBodyBones.Neck); head = B(HumanBodyBones.Head); chest = B(HumanBodyBones.UpperChest); hips = B(HumanBodyBones.Hips);
        for (int i = 0; i < 2; i++)
        {
            leg[i, 0] = B(i == 0 ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg); leg[i, 1] = B(i == 0 ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot); leg[i, 2] = B(i == 0 ? HumanBodyBones.LeftToes : HumanBodyBones.RightToes);
        }
        neckRest = back * neck.rotation; headRest = back * head.rotation; chestRest = back * chest.rotation;
        if (staff) { staffRest = back * staff.rotation; offset = back * (staff.position - hand[0].position); }
        handScale = hand[0].lossyScale.x;
    }

    /// <summary>level: her head is held by this pose; false: whoever posed the body has already turned it, as in a fall.</summary>
    public void Lay(Pose p, bool level = true)
    {
        Vector3 ahead = root.forward, up = Vector3.up, near = poser.East ? Vector3.Cross(up, ahead) : Vector3.Cross(ahead, up);
        // She looks at the enemy, her head level; turned away from him it goes with her body.
        var top = chest.rotation * Quaternion.Inverse(root.rotation * chestRest);
        if (level) neck.rotation = Quaternion.Slerp(Quaternion.identity, top, .45f) * root.rotation * neckRest;
        float t = Mathf.Repeat(p.twist + 180, 360) - 180, yaw = Mathf.Clamp(Mathf.Clamp(t * .4f, -25, 28), t - 45, t + 45);
        if (level) head.rotation = Quaternion.Slerp(Quaternion.AngleAxis(poser.East ? yaw : -yaw, up), top, p.lying) * root.rotation * headRest;
        if (!staff) return;

        int first = poser.East ? 0 : 1, second = 1 - first; if (!fitted && level && p.lying <= 0) Fit(first); var way = (ahead * p.staff.x + up * p.staff.y + near * p.staff.z).normalized;
        float holding = 1 - p.lying, scale = hand[0].lossyScale.x / handScale;
        void Turn(int i, Vector3 along, float much) { var full = Grip(i, along) * root.rotation * handRest[i]; hand[i].rotation = Quaternion.Slerp(hand[i].rotation, full, much); }

        float on = 1 - Mathf.Pow(1 - p.both * holding, 4);          // how far the second hand is on the staff: there long before the reach ends
        lies = Mathf.SmoothStep(0, 1, p.lying);
        // A staff that is sent level to the enemy goes lower and turns past her, so that its foot clears her arm and chest.
        var flat = p.staff.normalized; float couch = Mathf.SmoothStep(0, 1, (flat.x - .12f) / .33f) * holding;
        if (couch > 0)
        {
            float a = CouchTurn * couch * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a); way = (ahead * (flat.x * c - flat.z * s) + up * flat.y + near * (flat.z * c + flat.x * s)).normalized;
            var turnBefore = hand[first].rotation; Reach(first, hand[first].position - up * (CouchDown * couch * scale)); hand[first].rotation = turnBefore;
        }
        // Neither the staff nor the fist that holds it stands before her face: the fist gives way, then the staff leans. The turn of the fist moves the staff a little, so both are settled in a few rounds.
        Vector3 goal = hand[first].position; var was = hand[first].rotation; Quaternion top0 = upper[first].localRotation, low0 = lower[first].localRotation, end0 = hand[first].localRotation;
        way = OffLegs(Palm(first), way, scale, p.lying); var asked = way;
        void Stand(Vector3 to) { Reach(first, to); hand[first].rotation = was; Turn(first, way, 1); }
        (Vector3, Vector3) Give(float toSide)
        {
            upper[first].localRotation = top0; lower[first].localRotation = low0; hand[first].localRotation = end0; var aim = goal; way = asked;
            for (int i = 0; i < 4; i++)
            {
                var go = ClearFace(Palm(first), asked, scale, on, out way, false, toSide);
                if (go.sqrMagnitude > 1e-6f) { aim += go; Reach(first, aim); }
                hand[first].rotation = was; Turn(first, way, 1);
            }
            ClearFace(Palm(first), asked, scale, on, out way, true, toSide); hand[first].rotation = was; Turn(first, way, 1);          // an arm may not get as far as was asked
            return (hand[first].position, way);
        }
        var here = hips.position - root.position;
        if (kept && (Time.time - keptAt >= .2f || Vector3.Distance(here, keptHips) > .3f || keptEast != poser.East)) kept = false;          // no moment before this one, or she was put somewhere else
        float over = OverTo(Palm(first), p.both * holding); bool onWay = Mathf.Abs(over) < 1;
        if (!onWay) Give(over);
        else
        {
            // On the way over: the hand brings the staff down a little and tips its head towards the one who looks, so that it passes under her chin, and up on the other side.
            var (aim0, way0) = Give(-1); var (aim1, way1) = Give(1); float walked = (over + 1) / 2;
            Seen(Palm(first), out _, out var view); var upright = Vector3.ProjectOnPlane(up, view).normalized; var low = upright * Mathf.Cos(Tip * Mathf.Deg2Rad) + view * Mathf.Sin(Tip * Mathf.Deg2Rad);
            way = low; Stand(goal); var off = Seen(Palm(first), out var close, out _);
            float drop = Mathf.Max(0, Vector3.Dot(off, upright) + (HeadAt * Mathf.Cos(Tip * Mathf.Deg2Rad) + OffHead) * scale) * Mathf.Clamp01((close + .08f) / .05f);
            var under = goal - upright * drop + Vector3.ProjectOnPlane(hand[first].position - hips.position, up).normalized * (Out * scale);
            float apart = Mathf.Max(Vector3.Angle(way0, way1) / 40, Vector3.Distance(aim0, aim1) / .15f), much = Mathf.Min(1, apart) * Mathf.SmoothStep(0, 1, Mathf.Min(walked, 1 - walked) / .3f), go = Mathf.SmoothStep(0, 1, (walked - .2f) / .6f);
            way = Vector3.Slerp(Vector3.Slerp(way0, way1, go), low, much).normalized; Stand(Vector3.Lerp(Vector3.Lerp(aim0, aim1, go), under, much));
        }
        // Thrown or down, the staff stays in her fist: it goes over with her, stays above the floor and lies flat beside her body.
        if (!level)
        {
            var now = hand[first].position; float high = Palm(first).y - root.position.y, up_ = Mathf.Max(0, Thick - high) * lies; var there = Vector3.Lerp(now, goal + up * up_, lies);
            if (lies > 0) { Stand(there); way = Vector3.Slerp(way, Flat_(first, way, scale), lies).normalized; } else laid = Vector3.zero;
            // Neither end goes into the floor; a staff that still stands slides up in her fist instead (raise, below).
            float air = Mathf.Max(0, Palm(first).y + up_ * (1 - lies) - root.position.y - Thick * .5f), lowest = -Mathf.Min(1, air / (Top * scale)), highest = lies > 0 && way.y < .5f ? Mathf.Min(1, air / (Foot * scale)) : 1, held_ = Mathf.Clamp(way.y, lowest, highest);
            if (held_ != way.y) { var level_ = new Vector3(way.x, 0, way.z); way = (level_.sqrMagnitude > 1e-6f ? level_.normalized : ahead) * Mathf.Sqrt(1 - held_ * held_) + up * held_; }
            Stand(there);
        }
        soft = kept ? 1 - Mathf.Exp(-Soft * (Time.time - keptAt)) : 1;
        // However fast she turns, fist and staff travel to where they go.
        float held = p.both * holding;
        if (kept)
        {
            float much = 30 * (Time.time - keptAt) * (1 - .4f * Mathf.Min(1, 4 * p.lying)) * (held > Held ? .65f : 1); var from = Palm(first) - root.position; var wished = from; bool moved = false;
            if (Vector3.Angle(keptWay, way) > Spin * much) { way = Vector3.Slerp(keptWay, way, Spin * much / Vector3.Angle(keptWay, way)).normalized; moved = true; }
            if (Vector3.Distance(from, keptFist) > Step * much) { wished = Vector3.MoveTowards(keptFist, from, Step * much); moved = true; }
            if (moved) for (int k = 0; k < 3; k++) Stand(hand[first].position + (root.position + wished - Palm(first)));
        }
        if (Camera.main && lies < .5f)          // on the way, or on the side it is held on, it can brush her face: then tipped to the one who looks and taken a little down and out
        {
            Seen(Palm(first), out _, out var view); var upright = Vector3.ProjectOnPlane(up, view).normalized;
            for (int k = 0; k < 20; k++)
            {
                float much = Short(Palm(first), way, scale); if (much <= Slack * scale) break;
                var outward = Vector3.ProjectOnPlane(hand[first].position - hips.position, up).normalized; float down = k < 3 && held > Held ? 0 : k < 10 ? .015f : .05f;          // held with both hands it is tipped first and only then moved
                way = Vector3.Slerp(way, view, .2f).normalized; Stand(hand[first].position - (upright - outward * 1.6f) * (Mathf.Min(down, much + .01f) * scale));
            }
        }
        if (soft < 1) { var asks = hand[first].position - goal; gave = Vector3.Lerp(gave, asks, soft); if ((asks - gave).sqrMagnitude > 1e-6f) Stand(goal + gave); float near_ = Camera.main && lies < .5f ? Short(Palm(first), way, scale) - Slack * scale : 0; if (near_ > 0) { gave = Vector3.Lerp(gave, asks, near_ / (.03f * scale)); Stand(goal + gave); } }          // softly while her face is free, at once when the staff would stand before it
        else gave = hand[first].position - goal;
        for (int k = 0; k < 2 && lies > .5f; k++)          // turning over in her fist it can take the fist down with it: then the hand lifts it
        {
            float deep = root.position.y + .02f - Palm(first).y + Mathf.Max(-way.y * Top, way.y * Foot) * scale; if (deep <= 0) break; Stand(hand[first].position + up * deep);
        }
        kept = true; keptEast = poser.East; keptAt = Time.time; keptHips = here; keptFist = Palm(first) - root.position; keptWay = way;
        var fist = Palm(first); float raise = Mathf.Max(0, root.position.y + .02f - (fist.y - way.y * Foot * scale)) / Mathf.Max(.3f, way.y); var at = fist + way * raise;          // a staff that would go into the floor slides up in her fist
        holds = first; var turned_ = Quaternion.LookRotation(way, near) * Quaternion.Inverse(Quaternion.LookRotation(root.forward, up)) * root.rotation * staffRest; inHand = hand[first].InverseTransformPoint(at); turnHand = Quaternion.Inverse(hand[first].rotation) * turned_; put = true;

        float grip = both_ = p.both * holding, gathers = p.hold * (1 - Mathf.Clamp01(grip * 4));          // the hand that is on the staff, or on its way there, lets go of the robe
        var to = Vector3.zero;
        if (grip > 0)
        {
            float place = ClearHand(second, at, way, p.above, scale); along_ = second_ ? Mathf.Lerp(along_, place, soft) : place; to = at + way * along_; var free = hand[second].rotation;
            var want = HoldAt(second, way, to, hand[second].position, on, out var turn);
            Reach(second, want); hand[second].rotation = Quaternion.Slerp(free, turn * root.rotation * handRest[second], on);
        }
        second_ = grip > 0;
        if (cloth)
        {
            cloth.HeldLeft = !poser.East; cloth.Held = gathers;
            if (gathers > 0) Reach(second, Vector3.Lerp(hand[second].position, cloth.Fold, gathers));
        }
        if (grip < 1) Away(second, 1 - on, scale);          // an open hand does not stand before her face either
        Keep();
        if (cloth && gathers > 0) cloth.Palm = Palm(second);
    }

    const float Top = .62f, Thick = .045f;          // metres from the fist to the upper end of the staff; the middle of the shaft is never nearer to the floor
    Vector3 laid;          // the way it lies on the floor, kept as long as she is down
    /// <summary>Flat through her fist, or a little tilted where her hand lies high: across her forearm, clear of trunk, head, legs and the other arm, as near as possible to where it points already.</summary>
    Vector3 Flat_(int first, Vector3 way, float scale)
    {
        var wrist = hand[first].position; Vector3 Fist(Vector3 d) => wrist + Grip(first, d) * Off(first);          // the wrist turns with the staff and takes the fist along
        var from = Vector3.ProjectOnPlane(laid != Vector3.zero ? laid : way, Vector3.up); from = from.sqrMagnitude > .01f ? from.normalized : root.forward;
        bool Free(Vector3 q, Vector3 d) => q.y - root.position.y - Mathf.Max(-d.y * Top, d.y * Foot) * scale > Thick - .015f;
        var fore = Vector3.ProjectOnPlane(hand[first].position - lower[first].position, Vector3.up); fore = fore.sqrMagnitude > 1e-5f ? fore.normalized : root.right; float least = 1e9f; var best = from;
        if (laid != Vector3.zero && Fist(laid) is var now && Within(now, laid, scale) < .004f && Free(now, laid)) return laid;          // it lies well: it stays
        for (int i = 0; i < 24 * 5; i++)
        {
            float tilt = (i / 24 - 2) * .14f;
            var level = Quaternion.AngleAxis(i % 24 * 15, Vector3.up) * from; var d = level * Mathf.Sqrt(1 - tilt * tilt) + Vector3.up * tilt; var fist = Fist(d); if (tilt != 0 && !Free(fist, d)) continue;          // one end would be in the floor
            float cost = Mathf.Abs(tilt) * .4f + Within(fist, d, scale, .01f) * 200 + Mathf.Max(0, Mathf.Abs(Vector3.Dot(d, fore)) - .6f) * 2 + (1 - Vector3.Dot(level, from)) * (laid != Vector3.zero ? 4 : .25f); if (cost < least) { least = cost; best = d; }
        }
        return laid = best;
    }
    /// <summary>How deep a staff held at q is in her trunk, head or legs, metres. Its first 12 cm on both sides of the fist do not count; room: so much air besides.</summary>
    float Within(Vector3 q, Vector3 w, float scale, float room = 0)
    {
        float deep = 0; void Part(Vector3 a, Vector3 b, float thick)
        {
            for (int i = 0; i < 16; i++)
            {
                float t = Mathf.Lerp(-Foot, Top, i / 15f) * scale; if (Mathf.Abs(t) < .12f * scale) continue; var p = q + w * t; var ab = b - a; deep = Mathf.Max(deep, (thick + room) * scale - Vector3.Distance(p, a + ab * Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-9f))));
            }
        }
        Part(hips.position, chest.position, .09f); Part(neck.position, head.position + head.rotation * Quaternion.Inverse(root.rotation * headRest) * Vector3.up * .1f, .08f);
        for (int i = 0; i < 2; i++) { Part(hips.position, leg[i, 0].position, .06f); Part(leg[i, 0].position, leg[i, 1].position, .045f); }
        return deep;
    }

    /// <summary>Which side of her face the staff stands on: -1 or 1, and in between while it travels over, which takes SwingTime however fast the fist goes under her chin.</summary>
    float OverTo(Vector3 fist, float grip)
    {
        if (!Camera.main) return 1;
        var off = Seen(fist, out _, out var view); float x = Vector3.Dot(off, Vector3.Cross(Vector3.up, view).normalized);
        if (!kept) return side = goes = x >= 0 ? 1 : -1;
        goes = grip > Held ? goes : x > HoldSide ? 1 : x < -HoldSide ? -1 : goes;          // while both hands hold it, it stays on its side: the other arm does not reach across
        return side = Mathf.MoveTowards(side, goes, 2 * (Time.time - keptAt) / SwingTime);
    }

    /// <summary>An upright staff stays off her legs: its lower end gives way outwards.</summary>
    Vector3 OffLegs(Vector3 fist, Vector3 way, float scale, float lying)
    {
        if (way.y < .7f || lying > 0) return way;
        float foot = -Foot * scale;
        for (int round = 0; round < 3; round++)
        {
            var push = Vector3.zero; float at = 1;
            for (int n = 0; n < 9; n++)
            {
                float along = Mathf.Lerp(.6f, 1, n / 8f) * foot; var q = fist + way * along;
                for (int i = 0; i < 2; i++)
                    for (int part = 0; part < 2; part++)
                    {
                        Vector3 a = leg[i, part].position, b = leg[i, part + 1] ? leg[i, part + 1].position : a, ab = b - a;
                        var d = q - a - ab * Mathf.Clamp01(Vector3.Dot(q - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-9f)); d.y = 0; float far = d.magnitude, deep = LegRoom * scale - far;
                        if (far > 1e-4f && deep > push.magnitude) { push = d / far * deep; at = along; }
                    }
            }
            if (push == Vector3.zero) break;
            way = (way + push / at).normalized;          // turned about the fist, so that the end there goes that much further out
        }
        return way;
    }

    /// <summary>The model carries the staff in an open hand. Once her fingers are closed the shaft goes into the hollow they make, so that they are round it and not beside it.</summary>
    void Fit(int i)
    {
        var a = root.GetComponent<Animator>(); var sum = Vector3.zero; int n = 0, from = (int)(i == 0 ? HumanBodyBones.LeftIndexProximal : HumanBodyBones.RightIndexProximal);
        for (int k = 0; k < 9; k++) if (a.GetBoneTransform((HumanBodyBones)(from + k)) is { } t && t) { sum += t.position; n++; }
        fitted = true; if (n < 9) return;
        var o = Quaternion.Inverse(root.rotation) * (root.rotation * handRest[i]) * Quaternion.Inverse(hand[i].rotation) * (sum / n - hand[i].position) / (hand[0].lossyScale.x / handScale); if (i == 1) o.x = -o.x;
        Debug.Log($"Celestia's fist: the shaft goes from {offset * 100} to {o * 100} cm from her wrist"); o.z = offset.z; offset = o;          // along the shaft it stays where it was
    }

    /// <summary>The turn of a hand that holds the staff: the shaft runs across the palm, the thumb towards its head.</summary>
    Quaternion Grip(int i, Vector3 along)
    {
        var fingers = hand[i].position - lower[i].position; var rest = i == 0 ? -root.right : root.right;
        return Quaternion.LookRotation(along, Vector3.ProjectOnPlane(fingers, along)) * Quaternion.Inverse(Quaternion.LookRotation(root.forward, rest));
    }

    Vector3 Off(int i) { var o = i == 0 ? offset : Vector3.Scale(offset, new Vector3(-1, 1, 1)); return root.rotation * o * (hand[i].lossyScale.x / handScale); }          // in the standing hand
    Vector3 Palm(int i) => hand[i].position + hand[i].rotation * Quaternion.Inverse(root.rotation * handRest[i]) * Off(i);

    /// <summary>The point q against the middle of her face as the camera sees it: on the screen (the vector), and by how much it is nearer than the face.</summary>
    Vector3 Seen(Vector3 q, out float near, out Vector3 view)
    {
        var middle = head.position + head.rotation * Quaternion.Inverse(root.rotation * headRest) * (Vector3.up * .11f + root.forward * .02f);
        view = (Camera.main.transform.position - middle).normalized; var d = q - middle; near = Vector3.Dot(d, view); return d - view * near;
    }

    /// <summary>How far the staff is too close to her face, the fist at q and the staff pointing w; below 0: clear.</summary>
    float Short(Vector3 q, Vector3 w, float scale)
    {
        float raise = Mathf.Max(0, root.position.y + .02f - (q.y - w.y * Foot * scale)) / Mathf.Max(.3f, w.y), worst = -1;
        for (int i = 0; i < 27; i++)
        {
            float t = i < 24 ? Mathf.Lerp(-Foot, .38f, i / 23f) : HeadAt + .08f * (i - 25), need = i < 24 ? OffShaft : i == 25 ? OffHead : OffHead - .025f;
            var off = Seen(q + w * (raise + t * scale), out var near, out _);
            if (near > -.08f) worst = Mathf.Max(worst, (need * scale - off.magnitude) * Mathf.Clamp01((near + .08f) / .05f));
        }
        return worst;
    }

    /// <summary>Returns how far the fist gives way; lean: the new direction of the staff. stay: the fist stays where it is.</summary>
    Vector3 ClearFace(Vector3 fist, Vector3 way, float scale, float on, out Vector3 lean, bool stay, float toSide)
    {
        lean = way; if (!Camera.main) return Vector3.zero;
        var off = Seen(fist, out var near, out var view); var right = Vector3.Cross(Vector3.up, view).normalized; float side = toSide;
        var go = Vector3.zero; float far = off.magnitude;
        if (near > -.08f && far < OffFist * scale)
        {
            var to = Vector3.Dot(off, right) * side >= 0 ? off : off - right * Vector3.Dot(off, right);          // a fist that has to stay on the other side gives way downwards, not across her face
            go = (to.sqrMagnitude > 1e-8f ? to.normalized : right * side) * (OffFist * scale) - off;
        }
        float more = Short(fist + go, way, scale); if (more > 0) go += right * (side * Mathf.Min(Mathf.Lerp(Slide, SlideBoth, on) * scale, more));          // held with both hands it leans more and slides less, or the second arm does not reach
        if (stay) go = Vector3.zero;
        if (Short(fist + go, way, scale) <= 0) return go;
        // The staff turns about the line of sight until it is clear, first to the side the fist is on.
        var top = Vector3.ProjectOnPlane(Vector3.up, view); float turn = Vector3.Dot(Quaternion.AngleAxis(90, view) * top, right) >= 0 ? 1 : -1;
        for (int k = 0; k < 2; k++)
        {
            float w = k == 0 ? side : -side, last = 0;
            for (int a = 4; a <= 160; a += 4)
            {
                if (Short(fist + go, Quaternion.AngleAxis(turn * w * a, view) * way, scale) <= 0)
                {
                    float lo = last, hi = a;
                    for (int i = 0; i < 6; i++) { float m = (lo + hi) / 2; if (Short(fist + go, Quaternion.AngleAxis(turn * w * m, view) * way, scale) <= 0) hi = m; else lo = m; }
                    lean = Quaternion.AngleAxis(turn * w * hi, view) * way; return go;
                }
                last = a;
            }
        }
        return go;
    }

    /// <summary>Where on the shaft the second hand takes hold: as near to what was asked as the arm reaches, not before her face and not in the other fist. In this order: within reach, face free, beside the other fist.</summary>
    float ClearHand(int i, Vector3 fist, Vector3 way, float above, float scale)
    {
        var shoulder = upper[i].position; float arm = (Vector3.Distance(shoulder, lower[i].position) + Vector3.Distance(lower[i].position, hand[i].position)) * .995f;
        var off = Grip(i, way) * Off(i); var along = way * Vector3.Dot(off, way); float ring = (off - along).magnitude;          // the wrist can be anywhere on a ring round the shaft
        float low = -Foot * scale + .08f, high = .34f * scale, asked = Mathf.Clamp(above, low, high), best = asked;
        (float, float, int, float) Cost(float a)
        {
            var d = shoulder - (fist + way * a - along); float t = Vector3.Dot(d, way), across = (d - way * t).magnitude - ring, over = Mathf.Max(0, Mathf.Sqrt(t * t + across * across) - arm), face = 0;
            if (Camera.main) { var seen = Seen(fist + way * a, out var near, out _); if (near > -.08f) face = Mathf.Max(0, OffFist * scale - seen.magnitude); }
            return (Mathf.Round(over * 100), Mathf.Round(face * 100), Mathf.Abs(a) < Fists && Mathf.Abs(a) < Mathf.Abs(above) ? 1 : 0, Mathf.Abs(a - above));
        }
        var least = Cost(asked);
        for (int k = 1; k <= 60; k++)
            for (int sign = -1; sign <= 1; sign += 2)
            {
                float a = Mathf.Clamp(asked + sign * .01f * k, low, high); var cost = Cost(a);
                if (cost.CompareTo(least) < 0) { least = cost; best = a; }
            }
        return best;
    }

    /// <summary>Where the wrist goes so that the palm lies on to, and turn: the turn of the hand there. The hand may sit anywhere round the shaft: taken is where it goes on most nearly from the forearm
    /// that reaches it. (Turning hand and arm one after the other does not settle: the forearm then flips from try to try and the hand ends beside the staff.)</summary>
    Vector3 HoldAt(int i, Vector3 way, Vector3 to, Vector3 goal, float grip, out Quaternion turn)
    {
        Vector3 a = upper[i].position, bent = lower[i].position - a; float x = bent.magnitude, y = Vector3.Distance(lower[i].position, hand[i].position);
        var first = Grip(i, way); var off = first * Off(i); var along = way * Vector3.Dot(off, way); var ring = off - along; var now = Vector3.ProjectOnPlane(hand[i].position - lower[i].position, way).normalized;
        float best = 0, least = float.MaxValue; var found = goal;
        void Try(float angle)
        {
            var r = Quaternion.AngleAxis(angle, way); var want = Vector3.Lerp(goal, to - along - r * ring, grip);
            var line = want - a; float far = line.magnitude, d = Mathf.Clamp(far, Mathf.Abs(x - y) + .02f, (x + y) * .998f); var dir = line / Mathf.Max(far, 1e-6f);
            float k = Mathf.Clamp((x * x + d * d - y * y) / (2 * x * d), -1, 1); var elbow = dir * (k * x) + Vector3.ProjectOnPlane(bent, dir).normalized * (Mathf.Sqrt(1 - k * k) * x);
            var fore = Vector3.ProjectOnPlane(dir * d - elbow, way).normalized; float cost = 20 * Mathf.Max(0, far - (x + y) * .998f) + 1 - Vector3.Dot(fore, r * now);
            if (cost < least) { least = cost; best = angle; found = want; }
        }
        for (int k = -36; k < 36; k++) Try(k * 5);
        float middle = best; for (int k = -10; k <= 10; k++) Try(middle + k * .5f);
        if (second_) { float next = Mathf.LerpAngle(round_, best, soft); least = float.MaxValue; Try(next); }
        round_ = best;
        turn = Quaternion.AngleAxis(best, way) * first; return found;
    }

    /// <summary>Takes a hand that is not on the staff away from before her face. much: 0..1.</summary>
    void Away(int i, float much, float scale)
    {
        if (!Camera.main) return;
        var aim = hand[i].position;
        for (int k = 0; k < 3; k++)
        {
            var off = Seen(Palm(i), out var near, out _); float far = off.magnitude;
            if (near <= -.08f || far >= OffFist * scale) return;
            var turned = hand[i].rotation; aim += off / Mathf.Max(far, 1e-4f) * ((OffFist * scale - far) * much * Mathf.Clamp01((near + .08f) / .05f)); Reach(i, aim); hand[i].rotation = turned;
        }
    }

    /// <summary>Bends the arm so that the wrist comes to the goal; the elbow keeps to the side it points to now.</summary>
    void Reach(int i, Vector3 goal)
    {
        Transform a = upper[i], b = lower[i], c = hand[i]; float x = Vector3.Distance(a.position, b.position), y = Vector3.Distance(b.position, c.position);
        var way = goal - a.position; float d = Mathf.Clamp(way.magnitude, Mathf.Abs(x - y) + .02f, (x + y) * .998f); way.Normalize();
        var hint = Vector3.ProjectOnPlane(b.position - a.position, way).normalized;
        float k = Mathf.Clamp((x * x + d * d - y * y) / (2 * x * d), -1, 1); var joint = way * (k * x) + hint * (Mathf.Sqrt(1 - k * k) * x);
        a.rotation = Quaternion.FromToRotation(b.position - a.position, joint) * a.rotation;
        b.rotation = Quaternion.FromToRotation(c.position - b.position, a.position + way * d - b.position) * b.rotation;
    }
}
