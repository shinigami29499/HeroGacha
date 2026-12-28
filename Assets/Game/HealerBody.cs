using UnityEngine;

/// <summary>What the healer adds after Poser.Apply, the same sums as Body.pose and hold_staff in Tools/play_moves.py: her head level, the staff in her fist, neither it nor a hand before her face, both hands round the shaft, the free hand at her robe.
/// The staff goes with the leading hand, like every move of the game it is mirrored when she faces the other side. Use: Wake once while she stands in her rest pose, Lay after every Poser.Apply.</summary>
public class HealerBody
{
    const float Foot = .80f;          // the staff in the fight, metres below the fist
    // Metres on the screen between the middle of her face and: the shaft, the middle of the head of the staff (a ring), a fist. The same numbers as in Tools/play_moves.py.
    const float OffShaft = .17f, OffHead = .265f, OffFist = .235f, HeadAt = .51f, Slide = .18f, SlideBoth = .04f;
    const float Fists = .07f;          // so near do the two hands come on the shaft, unless a pose asks for less
    readonly Transform root, staff, neck, head, chest; readonly Poser poser; readonly Cloth cloth;
    readonly Transform[] upper = new Transform[2], lower = new Transform[2], hand = new Transform[2];          // 0 left, 1 right
    readonly Quaternion[] handRest = new Quaternion[2]; readonly Quaternion neckRest, headRest, chestRest, staffRest;
    readonly Vector3 offset; readonly float handScale;          // from the left wrist to the middle of the fist, seen from her root
    Vector3 lain; float lies;          // where the staff lies beside her, and how far it is drawn there
    /// <summary>For the checks: metres between the second hand and the shaft.</summary>
    public float Gap { get; private set; }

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
        neck = B(HumanBodyBones.Neck); head = B(HumanBodyBones.Head); chest = B(HumanBodyBones.UpperChest);
        neckRest = back * neck.rotation; headRest = back * head.rotation; chestRest = back * chest.rotation;
        if (staff) { staffRest = back * staff.rotation; offset = back * (staff.position - hand[0].position); }
        handScale = hand[0].lossyScale.x;
    }

    public void Lay(Pose p)
    {
        Vector3 ahead = root.forward, up = Vector3.up, near = poser.East ? Vector3.Cross(up, ahead) : Vector3.Cross(ahead, up);
        // She looks at the enemy, her head level; turned away from him it goes with her body.
        var top = chest.rotation * Quaternion.Inverse(root.rotation * chestRest);
        neck.rotation = Quaternion.Slerp(Quaternion.identity, top, .45f) * root.rotation * neckRest;
        float t = Mathf.Repeat(p.twist + 180, 360) - 180, yaw = Mathf.Clamp(Mathf.Clamp(t * .4f, -25, 28), t - 45, t + 45);
        head.rotation = Quaternion.Slerp(Quaternion.AngleAxis(poser.East ? yaw : -yaw, up), top, p.lying) * root.rotation * headRest;
        if (!staff) return;

        int first = poser.East ? 0 : 1, second = 1 - first; var way = (ahead * p.staff.x + up * p.staff.y + near * p.staff.z).normalized;
        float holding = 1 - p.lying, scale = hand[0].lossyScale.x / handScale;
        void Turn(int i, Vector3 along, float much) { var full = Grip(i, along) * root.rotation * handRest[i]; hand[i].rotation = Quaternion.Slerp(hand[i].rotation, full, much); }

        float on = 1 - Mathf.Pow(1 - p.both * holding, 4);          // how far the second hand is on the staff: there long before the reach ends
        lies = Mathf.SmoothStep(0, 1, p.lying); lain = new Vector3(root.position.x, root.position.y + .035f, root.position.z) + ahead * .40f + near * (Vector3.Dot(head.position - root.position, near) + .22f);
        // Neither the staff nor the fist that holds it stands before her face: the fist gives way, then the staff leans. The turn of the fist moves the staff a little, so both are settled in a few rounds.
        Vector3 asked = way, aim = hand[first].position; var was = hand[first].rotation;
        for (int i = 0; i < 4; i++)
        {
            var go = ClearFace(Palm(first), asked, scale, on, out way);
            if (go.sqrMagnitude > 1e-6f) { aim += go; Reach(first, aim); }
            hand[first].rotation = was; Turn(first, way, holding);
        }
        ClearFace(Palm(first), asked, scale, on, out way, true); hand[first].rotation = was; Turn(first, way, holding);          // an arm may not get as far as was asked
        var fist = Palm(first); float raise = Mathf.Max(0, root.position.y + .02f - (fist.y - way.y * Foot)) / Mathf.Max(.3f, way.y); var at = fist + way * raise;          // a staff that would go into the floor slides up in her fist
        staff.SetPositionAndRotation(Vector3.Lerp(at, lain, lies), Quaternion.LookRotation(way, near) * Quaternion.Inverse(Quaternion.LookRotation(root.forward, up)) * root.rotation * staffRest);

        float grip = p.both * holding; Gap = 0;
        var to = Vector3.zero;
        if (grip > 0)
        {
            to = at + way * ClearHand(second, at, way, p.above, scale); var free = hand[second].rotation;
            var want = HoldAt(second, way, to, hand[second].position, on, out var turn);
            Reach(second, want); hand[second].rotation = Quaternion.Slerp(free, turn * root.rotation * handRest[second], on);
        }
        if (cloth)
        {
            cloth.HeldLeft = !poser.East; cloth.Held = p.hold;
            if (p.hold > 0) Reach(second, Vector3.Lerp(hand[second].position, cloth.Fold, p.hold));
        }
        if (grip < 1) Away(second, 1 - on, scale);          // an open hand does not stand before her face either
        if (grip > 0) Gap = Vector3.Distance(Palm(second), to) * grip;
        if (cloth && p.hold > 0) cloth.Palm = Palm(second);
    }

    /// <summary>The turn of a hand that holds the staff: the shaft runs across the palm, the thumb towards its head.</summary>
    Quaternion Grip(int i, Vector3 along)
    {
        var fingers = hand[i].position - lower[i].position; var rest = i == 0 ? -root.right : root.right;
        return Quaternion.LookRotation(along, Vector3.ProjectOnPlane(fingers, along)) * Quaternion.Inverse(Quaternion.LookRotation(root.forward, rest));
    }

    Vector3 Off(int i) { var o = i == 0 ? offset : Vector3.Scale(offset, new Vector3(-1, 1, 1)); return root.rotation * o * (hand[0].lossyScale.x / handScale); }          // in the standing hand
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
            var off = Seen(Vector3.Lerp(q + w * raise, lain, lies) + w * (t * scale), out var near, out _);
            if (near > -.08f) worst = Mathf.Max(worst, (need * scale - off.magnitude) * Mathf.Clamp01((near + .08f) / .05f));
        }
        return worst;
    }

    /// <summary>Returns how far the fist gives way; lean: the new direction of the staff. stay: the fist stays where it is.</summary>
    Vector3 ClearFace(Vector3 fist, Vector3 way, float scale, float on, out Vector3 lean, bool stay = false)
    {
        lean = way; if (!Camera.main) return Vector3.zero;
        var off = Seen(fist, out var near, out var view); var right = Vector3.Cross(Vector3.up, view).normalized; float side = Vector3.Dot(off, right) >= 0 ? 1 : -1;
        var go = Vector3.zero; float far = off.magnitude;
        if (near > -.08f && far < OffFist * scale) go = (far > 1e-4f ? off / far : right * side) * (OffFist * scale - far);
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
