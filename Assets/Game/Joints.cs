using UnityEngine;

/// <summary>Keeps shoulders, elbows, hips and knees full. The skin around a joint hangs on helper bones (made by Tools/make_red.py) that turn only half as far as the limb,
/// and the twist of the upper arm runs out along the arm, so nothing is wrung or pinched. Also gives the build for the view from above: larger head, hands and boots.</summary>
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
        build = new[]
        {
            (B(HumanBodyBones.LeftUpperArm), .10f), (B(HumanBodyBones.RightUpperArm), .10f), (B(HumanBodyBones.LeftLowerArm), .08f), (B(HumanBodyBones.RightLowerArm), .08f),
            (B(HumanBodyBones.LeftHand), .22f), (B(HumanBodyBones.RightHand), .22f), (B(HumanBodyBones.LeftFoot), .12f), (B(HumanBodyBones.RightFoot), .12f), (B(HumanBodyBones.LeftLowerLeg), .05f), (B(HumanBodyBones.RightLowerLeg), .05f),
        };
        foreach (var s in GetComponentsInChildren<SkinnedMeshRenderer>(true)) s.quality = SkinQuality.Bone4;
    }

    /// <summary>Seen from above a body needs large hands and feet to be read; amount 0 gives her true build, for close-ups. Before the pose is made.</summary>
    public void Build(float amount) { foreach (var (b, size) in build) b.localScale = Vector3.one * (1 + size * amount); }

    /// <summary>After the pose is made.</summary>
    public void Fit() { foreach (var h in all) h.Fit(); }
}
