using UnityEngine;

/// <summary>Keeps shoulders, elbows, hips and knees full. The skin around a joint hangs on helper bones (made by Tools/make_red.py) that turn only half as far as the limb,
/// and the twist of the upper arm runs out along the arm, so nothing is wrung or pinched. Also holds the two builds on one skeleton: grown-up in close-ups, chibi in the fight.</summary>
public class Joints : MonoBehaviour
{
    class Half
    {
        public Transform bone, limb; public Quaternion rest, limbRest; public Vector3 axis; public float swing, twist; public bool child, follow; float last;

        /// <summary>How far the limb is twisted around its own line since the rest pose, and the turn without that.</summary>
        public void Fit()
        {
            var d = Quaternion.Inverse(limbRest) * limb.localRotation; if (d.w < 0) d = new Quaternion(-d.x, -d.y, -d.z, -d.w);
            float angle = 2 * Mathf.Atan2(d.x * axis.x + d.y * axis.y + d.z * axis.z, d.w) * Mathf.Rad2Deg; var bend = d * Quaternion.AngleAxis(-angle, axis);
            angle = last + Mathf.DeltaAngle(last, angle); if (Mathf.Abs(angle) > 220) angle -= 360 * Mathf.Sign(angle); last = angle;       // no jump when it passes half a turn
            if (follow) { bone.localRotation = rest * Quaternion.AngleAxis(angle * twist, axis); return; }                                  // a bone along the limb before: takes a share of the twist of the hand or foot
            if (child) { bone.localRotation = Quaternion.AngleAxis(-angle * (1 - twist), axis); return; }                                    // hangs on the limb itself: only takes twist away
            bone.localRotation = rest * Quaternion.Slerp(Quaternion.identity, bend, swing) * Quaternion.AngleAxis(angle * twist, axis);
            bone.localScale = Vector3.Lerp(Vector3.one, limb.localScale, .5f);
        }
    }

    readonly System.Collections.Generic.List<Half> all = new(); (Transform bone, float size)[] build;
    /// <summary>Which build this body is made for (Builds.cs). It stands in the prefab.</summary>
    public int number = 1;

    /// <summary>To be called while the body stands in its rest pose.</summary>
    public void Wake()
    {
        all.Clear(); var body = GetComponent<Animator>(); var bones = new System.Collections.Generic.Dictionary<string, Transform>(); foreach (var t in GetComponentsInChildren<Transform>(true)) bones[t.name] = t;
        foreach (var k in "LR")
        {
            void Add(string name, string limb, string next, float swing, float twist, bool child = false)
            {
                if (!bones.TryGetValue($"Fix_{k}_{name}", out var b)) return;
                var l = bones[$"J_Bip_{k}_{limb}"]; all.Add(new Half { bone = b, limb = l, rest = b.localRotation, limbRest = l.localRotation, axis = l.InverseTransformPoint(bones[$"J_Bip_{k}_{next}"].position).normalized, swing = swing, twist = twist, child = child });
            }
            Add("Deltoid", "UpperArm", "LowerArm", .5f, .12f); Add("ArmTop", "UpperArm", "LowerArm", 1, .45f, true); Add("Elbow", "LowerArm", "Hand", .5f, .5f); Add("Hip", "UpperLeg", "LowerLeg", .5f, .4f); Add("Knee", "LowerLeg", "Foot", .5f, .5f);
            // The finer helpers and the twist bones of Tools/hero_rig.py.
            Add("ElbowIn", "LowerArm", "Hand", .5f, .3f); Add("KneeFront", "LowerLeg", "Foot", .65f, .5f); Add("Butt", "UpperLeg", "LowerLeg", .25f, .2f); Add("HipFront", "UpperLeg", "LowerLeg", .65f, .3f);
            Add("Armpit", "UpperArm", "LowerArm", .35f, .1f); Add("Scapula", "UpperArm", "LowerArm", .3f, 0); Add("Pec", "UpperArm", "LowerArm", .3f, 0);
            if (bones.TryGetValue($"Fix_{k}_Wrist", out var wrist)) { var h = bones[$"J_Bip_{k}_Hand"]; all.Add(new Half { bone = wrist, limb = h, rest = wrist.localRotation, limbRest = h.localRotation, axis = h.InverseTransformDirection(h.position - h.parent.position).normalized, swing = .5f, twist = .5f }); }
            void Along(string limb, int i, float share)          // the limb's own twist: this much of it stays here
            {
                if (!bones.TryGetValue($"Twist_{k}_{limb}_{i}", out var b)) return;
                var l = bones[$"J_Bip_{k}_{limb}"]; var next = bones[$"J_Bip_{k}_{(limb == "UpperArm" ? "LowerArm" : "LowerLeg")}"]; all.Add(new Half { bone = b, limb = l, rest = b.localRotation, limbRest = l.localRotation, axis = l.InverseTransformPoint(next.position).normalized, twist = share, child = true });
            }
            void Toward(string limb, string end, int i, float share)          // the twist of the hand or foot, spread along the limb before it
            {
                if (!bones.TryGetValue($"Twist_{k}_{limb}_{i}", out var b)) return;
                var l = bones[$"J_Bip_{k}_{end}"]; all.Add(new Half { bone = b, limb = l, rest = b.localRotation, limbRest = l.localRotation, axis = l.InverseTransformDirection(l.position - l.parent.position).normalized, twist = share, follow = true });
            }
            Along("UpperArm", 0, .2f); Along("UpperArm", 1, .6f); Along("UpperLeg", 0, .2f); Along("UpperLeg", 1, .6f);
            Toward("LowerArm", "Hand", 0, .25f); Toward("LowerArm", "Hand", 1, .5f); Toward("LowerArm", "Hand", 2, .8f); Toward("LowerLeg", "Foot", 0, .4f);
        }
        Transform B(HumanBodyBones b) => body.GetBoneTransform(b);
        // Sizes against the grown body (Builds.cs); every bone is set against the one above it.
        var s = Builds.Of(this);
        var made = new System.Collections.Generic.List<(Transform, float)>(); var size = new System.Collections.Generic.Dictionary<Transform, float>();
        void Part(Transform t, float own) { if (!t) return; float up = 1; for (var p = t.parent; p; p = p.parent) if (size.TryGetValue(p, out up)) break; else up = 1; size[t] = own; made.Add((t, own / up)); }
        Part(B(HumanBodyBones.Hips), s.hips); Part(B(HumanBodyBones.Spine), s.spine); Part(B(HumanBodyBones.Chest), s.chest); Part(B(HumanBodyBones.UpperChest), s.upperChest); Part(B(HumanBodyBones.Neck), s.neck); Part(B(HumanBodyBones.Head), s.head);
        foreach (var l in new[] { true, false })
        {
            Part(B(l ? HumanBodyBones.LeftShoulder : HumanBodyBones.RightShoulder), s.shoulder); Part(B(l ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm), s.upperArm); Part(B(l ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm), s.lowerArm); Part(B(l ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand), s.hand);
            Part(B(l ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg), s.upperLeg); Part(B(l ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg), s.lowerLeg); Part(B(l ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot), s.foot);
        }
        if (bones.TryGetValue("Hair_tail_0", out var braid)) Part(braid, s.braid);
        // Celestia: her hanging cloth, long hair, halo and staff.
        void Named(string name, float size) { if (bones.TryGetValue(name, out var b)) Part(b, size); }
        for (int c = 0; c < 6; c++) { Named($"Cloth_Front_{c}_0", s.robe); Named($"Cloth_Back_{c}_0", s.robe); Named($"Cloth_Cape_{c}_0", s.cape); }
        if (bones.ContainsKey("Cloth_Cape_0_0")) for (int c = 0; c < 14; c++) Named($"Cloth_Skirt_{c}_0", s.robe);          // her closed robe; the skirts of the others keep the size of their hips
        foreach (var k in "LMR") Named($"Hair_tail_{k}_0", s.hair); foreach (var k in "LR") Named($"Tassel_tail_{k}_0", s.tassel); Named("Halo", s.halo); Named("Staff", s.staff);
        build = made.ToArray();
        foreach (var skin in GetComponentsInChildren<SkinnedMeshRenderer>(true)) skin.quality = SkinQuality.Bone4;
    }

    /// <summary>Sets the chibi or the grown build. Before the pose is made, every picture.</summary>
    public void Build(bool small) { foreach (var (b, size) in build) b.localScale = Vector3.one * (small ? size : 1); }

    /// <summary>The body small, as it fights, in its rest pose with the soles on the floor.</summary>
    public void Settle(Animator body)
    {
        Transform foot = body.GetBoneTransform(HumanBodyBones.LeftFoot), hips = body.GetBoneTransform(HumanBodyBones.Hips); float ankle = (foot.position.y - transform.position.y) * Builds.Of(this).foot;
        Build(true); hips.position -= Vector3.up * (foot.position.y - transform.position.y - ankle);
    }

    /// <summary>After the pose is made.</summary>
    public void Fit() { foreach (var h in all) h.Fit(); }
}
