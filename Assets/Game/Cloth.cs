using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Skirt and sleeves as real cloth: rings of points that fall, swing, keep their distance to each other and stay outside legs and arms.
/// The bones "Cloth_name_chain_row" are made by the setup (ClothRig), or come with the model (Tools/make_celeste.py: Front, Back, Cape, SleeveL, SleeveR; her rules are in HealerCloth.cs).
/// </summary>
[DefaultExecutionOrder(210)]
public partial class Cloth : MonoBehaviour
{
    /// <summary>Seconds this picture takes, given by whoever shows the body outside the fight (Exhibit.cs); below 0: the time of the game.</summary>
    public float Own = -1;

    class Limb { public Transform a, b; public float radius, longer; }

    class Sheet
    {
        public Transform anchor;
        public Transform[] bone;                      // chain * rows + row
        public int chains, rows;
        public Vector3[] rest, now, last, aim;        // rest: seen from the anchor
        public Quaternion[] turn;
        public float[] down, side;                    // distance to the point above and to the next chain
        public Limb[] limbs;
        public float hold, weight, along;
    }

    readonly List<Sheet> sheets = new();
    Matrix4x4 before;

    void Start()
    {
        var body = GetComponent<Animator>();
        Limb L(HumanBodyBones a, HumanBodyBones b, float r, float longer = 0) => new() { a = body.GetBoneTransform(a), b = body.GetBoneTransform(b), radius = r, longer = longer };
        var legs = new[]
        {
            L(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, .085f), L(HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, .065f),
            L(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, .085f), L(HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, .065f),
        };
        var trunk = L(HumanBodyBones.Hips, HumanBodyBones.Neck, .1f);
        var groups = GetComponentsInChildren<Transform>().Where(t => t.name.StartsWith("Cloth_")).GroupBy(t => t.name.Split('_')[1]).ToArray();
        if (groups.Any(g => g.Key == "Cape")) { Sew(body, groups); before = transform.localToWorldMatrix; return; }          // a robe with a cape: the healer
        foreach (var g in groups)
        {
            var all = g.Select(t => (t, n: t.name.Split('_'))).OrderBy(x => int.Parse(x.n[2])).ThenBy(x => int.Parse(x.n[3])).Select(x => x.t).ToArray();
            bool skirt = g.Key == "Skirt", left = g.Key.EndsWith("L");
            var s = new Sheet { bone = all, rows = all.Max(t => int.Parse(t.name.Split('_')[3])) + 1, anchor = all[0].parent, hold = skirt ? 8 : 12, weight = skirt ? 13 : 10, along = skirt ? .84f : .9f };
            s.chains = all.Length / s.rows;
            s.rest = all.Select(t => s.anchor.InverseTransformPoint(t.position)).ToArray();
            s.turn = all.Select(t => Quaternion.Inverse(s.anchor.rotation) * t.rotation).ToArray();
            s.now = all.Select(t => t.position).ToArray(); s.last = (Vector3[])s.now.Clone(); s.aim = new Vector3[all.Length];
            s.down = all.Select((t, i) => i % s.rows == 0 ? 0 : Vector3.Distance(s.now[i], s.now[i - 1])).ToArray();
            s.side = all.Select((t, i) => Vector3.Distance(s.now[i], s.now[(i + s.rows) % all.Length])).ToArray();
            s.limbs = skirt ? legs : new[] { left ? L(HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, .036f, .08f) : L(HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, .036f, .08f), trunk };
            sheets.Add(s);
        }
        before = transform.localToWorldMatrix;
    }

    void LateUpdate()
    {
        float dt = Mathf.Min(Own < 0 ? Time.deltaTime : Own, 1 / 30f);
        if (dt <= 0) return;
        var carry = transform.localToWorldMatrix * before.inverse;
        bool flip = Vector3.Dot(before.GetColumn(2), transform.forward) < 0;
        before = transform.localToWorldMatrix;
        if (hers != null) { Drape(carry, flip, dt); return; }
        foreach (var s in sheets)
        {
            for (int i = 0; i < s.now.Length; i++)
            {
                s.aim[i] = s.anchor.TransformPoint(s.rest[i]);
                float along = flip ? 1 : s.along;
                s.now[i] = Vector3.Lerp(s.now[i], carry.MultiplyPoint3x4(s.now[i]), along); s.last[i] = Vector3.Lerp(s.last[i], carry.MultiplyPoint3x4(s.last[i]), along);
                if ((s.now[i] - s.aim[i]).sqrMagnitude > .6f) s.now[i] = s.last[i] = s.aim[i];
            }
            Step(s, dt / 2); Step(s, dt / 2);
            for (int i = 0; i < s.now.Length; i++)
            {
                bool tip = i % s.rows == s.rows - 1;
                int a = tip ? i - 1 : i;
                var way = s.now[a + 1] - s.now[a];
                s.bone[i].SetPositionAndRotation(s.now[i], Quaternion.FromToRotation(s.aim[a + 1] - s.aim[a], way) * s.anchor.rotation * s.turn[i]);
            }
        }
    }

    static void Step(Sheet s, float h)
    {
        float keep = Mathf.Exp(-5 * h);
        for (int i = 0; i < s.now.Length; i++)
        {
            int row = i % s.rows;
            if (row == 0) { s.now[i] = s.last[i] = s.aim[i]; continue; }
            var speed = (s.now[i] - s.last[i]) * keep;
            s.last[i] = s.now[i];
            // The hem is nearly free, the upper rows keep more of the cut of the dress.
            s.now[i] = Vector3.Lerp(s.now[i] + speed + Vector3.down * (s.weight * h * h), s.aim[i], 1 - Mathf.Exp(-s.hold / (row * row) * 2 * h));
        }
        for (int turn = 0; turn < 3; turn++)
        {
            for (int i = 0; i < s.now.Length; i++)
            {
                if (i % s.rows == 0) continue;
                int k = (i + s.rows) % s.now.Length;
                var d = s.now[k] - s.now[i]; float far = d.magnitude, want = Mathf.Clamp(far, s.side[i] * .82f, s.side[i] * 1.12f);
                if (far > 1e-5f && want != far) { d *= (far - want) / far * .5f; s.now[i] += d; s.now[k] -= d; }
            }
            for (int i = 0; i < s.now.Length; i++)
            {
                if (i % s.rows == 0) continue;
                foreach (var l in s.limbs) s.now[i] = Outside(s.now[i], l, s.aim[i]);
                if (s.now[i].y < .03f) s.now[i].y = .03f;
                // A quick jump may lift the cloth, but not crush or turn it inside out.
                s.now[i] = s.aim[i] + Vector3.ClampMagnitude(s.now[i] - s.aim[i], s.down[i] * (i % s.rows) * .7f);
                var d = s.now[i] - s.now[i - 1];
                s.now[i] = s.now[i - 1] + d.normalized * s.down[i];
            }
        }
    }

    static Vector3 Outside(Vector3 p, Limb l, Vector3 home)
    {
        Vector3 a = l.a.position, way = l.b.position - a;
        float far = way.magnitude; way /= far;
        var mid = a + way * Mathf.Clamp(Vector3.Dot(p - a, way), 0, far + l.longer);
        var off = p - mid;
        if (off.sqrMagnitude >= l.radius * l.radius) return p;
        off += (home - mid).normalized * .02f;        // leaves on the side where it belongs
        return mid + off.normalized * l.radius;
    }
}
