using UnityEngine;

/// <summary>Keeps shoulders, elbows, hips and knees full. The skin around a joint hangs on helper bones (made by Tools/make_red.py) that turn only half as far as the limb,
/// and the twist of the upper arm runs out along the arm, so nothing is wrung or pinched. Also holds the two builds on one skeleton: grown-up in close-ups, chibi in the fight.</summary>
public class Joints : MonoBehaviour
{
    class Half
    {
        public Transform bone, limb; public Quaternion rest, limbRest; public Vector3 axis; public float swing, twist; public bool child; float last;

        /// <summary>How far the limb is twisted around its own line since the rest pose, and the turn without that.</summary>
        public void Fit()
        {
            var d = Quaternion.Inverse(limbRest) * limb.localRotation; if (d.w < 0) d = new Quaternion(-d.x, -d.y, -d.z, -d.w);
            float angle = 2 * Mathf.Atan2(d.x * axis.x + d.y * axis.y + d.z * axis.z, d.w) * Mathf.Rad2Deg; var bend = d * Quaternion.AngleAxis(-angle, axis);
            angle = last + Mathf.DeltaAngle(last, angle); if (Mathf.Abs(angle) > 220) angle -= 360 * Mathf.Sign(angle); last = angle;       // no jump when it passes half a turn
            if (child) { bone.localRotation = Quaternion.AngleAxis(-angle * (1 - twist), axis); return; }                                    // hangs on the limb itself: only takes twist away
            bone.localRotation = rest * Quaternion.Slerp(Quaternion.identity, bend, swing) * Quaternion.AngleAxis(angle * twist, axis);
            bone.localScale = Vector3.Lerp(Vector3.one, limb.localScale, .5f);
        }
    }

    readonly System.Collections.Generic.List<Half> all = new(); (Transform bone, float size)[] build;
    /// <summary>The fight's build in parts of the grown one: length of the legs, feet, hips.</summary>
    public const float Legs = .68f, Feet = .90f, Hips = .92f;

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
        }
        Transform B(HumanBodyBones b) => body.GetBoneTransform(b);
        // Sizes against the grown body; every bone is set against the one above it. Small chest, short limbs, large head, fists and boots.
        var made = new System.Collections.Generic.List<(Transform, float)>(); var size = new System.Collections.Generic.Dictionary<Transform, float>();
        void Part(Transform t, float s) { if (!t) return; float up = 1; for (var p = t.parent; p; p = p.parent) if (size.TryGetValue(p, out up)) break; else up = 1; size[t] = s; made.Add((t, s / up)); }
        Part(B(HumanBodyBones.Hips), Hips); Part(B(HumanBodyBones.Spine), .74f); Part(B(HumanBodyBones.Chest), .82f); Part(B(HumanBodyBones.UpperChest), .87f); Part(B(HumanBodyBones.Neck), .72f); Part(B(HumanBodyBones.Head), 1.28f);          // the same numbers stand in Tools/make_red.py (SIZES): the fight body is drawn for them
        foreach (var l in new[] { true, false })
        {
            Part(B(l ? HumanBodyBones.LeftShoulder : HumanBodyBones.RightShoulder), .84f); Part(B(l ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm), .78f); Part(B(l ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm), .78f); Part(B(l ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand), 1.02f);
            Part(B(l ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg), Legs); Part(B(l ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg), Legs); Part(B(l ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot), Feet);
        }
        if (bones.TryGetValue("Hair_tail_0", out var braid)) Part(braid, .98f);
        for (int i = 0; i < 7; i++) if (bones.TryGetValue($"Hair_lock_front{i}_0", out var lock_)) Part(lock_, i < 3 ? 1.02f : 1.08f);          // a shorter fringe: from above it would hide her eyes
        build = made.ToArray();
        foreach (var s in GetComponentsInChildren<SkinnedMeshRenderer>(true)) s.quality = SkinQuality.Bone4;
    }

    /// <summary>Sets the chibi or the grown build. Before the pose is made, every picture.</summary>
    public void Build(bool small) { foreach (var (b, size) in build) b.localScale = Vector3.one * (small ? size : 1); }

    /// <summary>After the pose is made.</summary>
    public void Fit() { foreach (var h in all) h.Fit(); }
}
