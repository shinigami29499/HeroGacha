using UnityEngine;

/// <summary>What the healer adds after Poser.Apply, the same sums as Body.pose and hold_staff in Tools/play_moves.py: her head level, the staff in her fist and never before her face, both hands round the shaft, the free hand at her robe.
/// The staff goes with the leading hand, like every move of the game it is mirrored when she faces the other side. Use: Wake once while she stands in her rest pose, Lay after every Poser.Apply.</summary>
public class HealerBody
{
    const float Top = .62f, Foot = .80f, Clear = .26f;          // the staff in the fight, metres above and below the fist; the room between the middle of her face and the staff
    readonly Transform root, staff, neck, head, chest; readonly Poser poser; readonly Cloth cloth;
    readonly Transform[] upper = new Transform[2], lower = new Transform[2], hand = new Transform[2];          // 0 left, 1 right
    readonly Quaternion[] handRest = new Quaternion[2]; readonly Quaternion neckRest, headRest, chestRest, staffRest;
    readonly Vector3 offset; readonly float handScale;          // from the left wrist to the middle of the fist, seen from her root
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
        Vector3 Off(int i) { var o = i == 0 ? offset : Vector3.Scale(offset, new Vector3(-1, 1, 1)); return root.rotation * o * scale; }          // in the standing hand
        Quaternion Grip(int i, Vector3 along)
        {
            var fingers = hand[i].position - lower[i].position; var rest = i == 0 ? -root.right : root.right;
            return Quaternion.LookRotation(along, Vector3.ProjectOnPlane(fingers, along)) * Quaternion.Inverse(Quaternion.LookRotation(root.forward, rest));
        }
        void Turn(int i, Vector3 along, float much) { var full = Grip(i, along) * root.rotation * handRest[i]; hand[i].rotation = Quaternion.Slerp(hand[i].rotation, full, much); }
        Vector3 Palm(int i) => hand[i].position + hand[i].rotation * Quaternion.Inverse(root.rotation * handRest[i]) * Off(i);

        way = OffFace(Palm(first), way, p.lying, scale);
        Turn(first, way, holding);
        var fist = Palm(first); float raise = Mathf.Max(0, root.position.y + .02f - (fist.y - way.y * Foot)) / Mathf.Max(.3f, way.y); var at = fist + way * raise;          // a staff that would go into the floor slides up in her fist
        var lay = head.position;
        var lain = new Vector3(root.position.x, root.position.y + .035f, root.position.z) + ahead * .40f + near * (Vector3.Dot(lay - root.position, near) + .22f);
        staff.SetPositionAndRotation(Vector3.Lerp(at, lain, Mathf.SmoothStep(0, 1, p.lying)), Quaternion.LookRotation(way, near) * Quaternion.Inverse(Quaternion.LookRotation(root.forward, up)) * root.rotation * staffRest);

        float grip = p.both * holding; Gap = 0;
        if (grip > 0)
        {
            var to = at + way * p.above; var goal = hand[second].position; var free = hand[second].rotation;
            for (int i = 0; i < 3; i++)
            {
                var want = to - Grip(second, way) * Off(second);
                Reach(second, Vector3.Lerp(goal, want, grip)); hand[second].rotation = free; Turn(second, way, grip);
            }
            Gap = Vector3.Distance(Palm(second), to) * grip;
        }
        if (cloth)
        {
            cloth.HeldLeft = !poser.East; cloth.Held = p.hold;
            if (p.hold > 0) { Reach(second, Vector3.Lerp(hand[second].position, cloth.Fold, p.hold)); cloth.Palm = Palm(second); }
        }
    }

    /// <summary>The head of the staff never stands before her face as the camera sees it: it leans aside as far as that needs.</summary>
    Vector3 OffFace(Vector3 fist, Vector3 way, float lying, float scale)
    {
        var cam = Camera.main; if (!cam || lying > 0) return way;
        var see = -cam.transform.forward; var middle = head.position + head.rotation * Quaternion.Inverse(root.rotation * headRest) * Vector3.up * .11f;
        Vector3 Flat(Vector3 v) => Vector3.ProjectOnPlane(v, see);
        for (int pass = 0; pass < 4; pass++)
        {
            float raise = Mathf.Max(0, root.position.y + .02f - (fist.y - way.y * Foot)) / Mathf.Max(.3f, way.y);
            for (int i = 0; i < 3; i++)
            {
                float k = 1 - .2f * i, far = Top * k + raise; var q = fist + way * far; var off = Flat(q - middle); float need = Clear * (i == 0 ? 1 : .75f) - off.magnitude;
                if (need > 0 && Vector3.Dot(q - middle, see) > -.05f) way = (way + (off + Flat(root.forward * .09f)).normalized * (need / (Top * k))).normalized;
            }
        }
        return way;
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
