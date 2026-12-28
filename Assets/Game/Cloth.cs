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
    class Limb { public Transform a, b; public Vector3 from, to; public float radius, longer; public bool arm; }          // from, to: where it is in this picture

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
        public bool open;                             // a coat or a cloak: open in front, its last chain is not tied to the first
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
            bool skirt = g.Key == "Skirt", cloak = g.Key == "Cloak", left = g.Key.EndsWith("L");
            var s = new Sheet { bone = all, rows = all.Max(t => int.Parse(t.name.Split('_')[3])) + 1, anchor = all[0].parent, hold = skirt ? 8 : cloak ? 7 : 12, weight = skirt || cloak ? 13 : 10, along = skirt ? .84f : cloak ? .86f : .9f };
            s.chains = all.Length / s.rows;
            s.rest = all.Select(t => s.anchor.InverseTransformPoint(t.position)).ToArray();
            s.turn = all.Select(t => Quaternion.Inverse(s.anchor.rotation) * t.rotation).ToArray();
            s.now = all.Select(t => t.position).ToArray(); s.last = (Vector3[])s.now.Clone(); s.aim = new Vector3[all.Length];
            s.down = all.Select((t, i) => i % s.rows == 0 ? 0 : Vector3.Distance(s.now[i], s.now[i - 1])).ToArray();
            s.side = all.Select((t, i) => Vector3.Distance(s.now[i], s.now[(i + s.rows) % all.Length])).ToArray();
            s.limbs = skirt ? legs : new[] { left ? L(HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, .036f, .08f) : L(HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, .036f, .08f), trunk };
            float others = 0; for (int c = 1; c < s.chains; c++) others += s.side[c * s.rows - 1] / (s.chains - 1);
            s.open = cloak || skirt && s.side[^1] > others * 1.4f;          // a closed skirt has the same gap everywhere
            // Under a coat are thick trousers and armoured boots; a cloak hangs over the coat and behind the arms.
            if (cloak || s.open)
            {
                float more = cloak ? .03f : 0;
                s.limbs = new[] { L(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, .12f + more), L(HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, .115f + more), L(HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, .12f + more), L(HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, .115f + more) };
            }
            if (cloak)
            {
                Limb A(HumanBodyBones a, HumanBodyBones b, float r, float longer = 0) { var l = L(a, b, r, longer); l.arm = true; return l; }
                trunk.radius = .15f;
                s.limbs = s.limbs.Append(trunk).Concat(new[] { A(HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, .06f), A(HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, .07f, .08f), A(HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, .06f), A(HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, .07f, .08f) }).ToArray();
            }
            sheets.Add(s); if (cloak) Cape = s.now;
        }
        before = transform.localToWorldMatrix;
    }

    void LateUpdate()
    {
        float dt = Mathf.Min(Time.deltaTime, 1 / 30f);
        if (dt <= 0) return;
        var carry = transform.localToWorldMatrix * before.inverse;
        bool flip = Vector3.Dot(before.GetColumn(2), transform.forward) < 0;
        before = transform.localToWorldMatrix;
        if (hers != null) { Drape(carry, flip, dt); return; }
        foreach (var s in sheets)
        {
            foreach (var l in s.limbs) { l.from = l.a.position; l.to = l.b.position; }
            for (int i = 0; i < s.now.Length; i++)
            {
                s.aim[i] = s.anchor.TransformPoint(s.rest[i]);
                float along = flip ? 1 : s.along;
                s.now[i] = Vector3.Lerp(s.now[i], carry.MultiplyPoint3x4(s.now[i]), along); s.last[i] = Vector3.Lerp(s.last[i], carry.MultiplyPoint3x4(s.last[i]), along);
                if ((s.now[i] - s.aim[i]).sqrMagnitude > .6f) s.now[i] = s.last[i] = s.aim[i];
            }
            Step(s, dt / 2, -transform.forward); Step(s, dt / 2, -transform.forward);
            for (int i = 0; i < s.now.Length; i++)
            {
                bool tip = i % s.rows == s.rows - 1;
                int a = tip ? i - 1 : i;
                var way = s.now[a + 1] - s.now[a];
                s.bone[i].SetPositionAndRotation(s.now[i], Quaternion.FromToRotation(s.aim[a + 1] - s.aim[a], way) * s.anchor.rotation * s.turn[i]);
            }
        }
    }

    static void Step(Sheet s, float h, Vector3 behind)
    {
        float keep = Mathf.Exp(-5 * h);
        for (int i = 0; i < s.now.Length; i++)
        {
            int row = i % s.rows;
            if (row == 0) { s.now[i] = s.last[i] = s.aim[i]; continue; }
            var speed = (s.now[i] - s.last[i]) * keep;
            if (s.open) speed = Vector3.ClampMagnitude(speed, 2.5f * h);          // a leg that pushes the coat away does not fling it up
            s.last[i] = s.now[i];
            // The hem is nearly free, the upper rows keep more of the cut of the dress.
            s.now[i] = Vector3.Lerp(s.now[i] + speed + Vector3.down * (s.weight * h * h), s.aim[i], 1 - Mathf.Exp(-s.hold / (row * row) * 2 * h));
        }
        for (int turn = 0; turn < (s.open ? 5 : 3); turn++)
        {
            for (int i = 0; i < s.now.Length; i++)
            {
                if (i % s.rows == 0 || s.open && i + s.rows >= s.now.Length) continue;
                int k = (i + s.rows) % s.now.Length;
                var d = s.now[k] - s.now[i]; float far = d.magnitude, want = Mathf.Clamp(far, s.side[i] * .82f, s.side[i] * 1.12f);
                if (far > 1e-5f && want != far) { d *= (far - want) / far * .5f; s.now[i] += d; s.now[k] -= d; }
            }
            if (s.open) Between(s, behind);
            for (int i = 0; i < s.now.Length; i++)
            {
                if (i % s.rows == 0) continue;
                foreach (var l in s.limbs) s.now[i] = Outside(s.now[i], l, l.arm ? l.to + behind : s.aim[i]);          // a cloak leaves an arm to the back
                if (s.now[i].y < .03f) s.now[i].y = .03f;
                // A quick jump may lift the cloth, but not crush or turn it inside out.
                s.now[i] = s.aim[i] + Vector3.ClampMagnitude(s.now[i] - s.aim[i], s.down[i] * (i % s.rows) * (s.open ? 1.1f : .7f));
                var d = s.now[i] - s.now[i - 1];
                s.now[i] = s.now[i - 1] + d.normalized * s.down[i];
                // A long coat goes with every step: here the leg has the last word, and the cloth may give a little.
                if (s.open) foreach (var l in s.limbs) s.now[i] = Outside(s.now[i], l, l.arm ? l.to + behind : s.aim[i]);
            }
        }
    }

    /// <summary>The surface between the points: a knee may not come through the middle of a panel whose four corners are clear of it.</summary>
    static void Between(Sheet s, Vector3 behind)
    {
        for (int i = 0; i + s.rows < s.now.Length; i++)
        {
            int row = i % s.rows, k = i + s.rows; if (row == 0) continue;
            Clear(s, i, k, i, k, behind); Clear(s, i, k, i - 1, k - 1, behind);          // the middle between two chains, then the middle of the panel above it
        }
    }

    static void Clear(Sheet s, int a, int b, int c, int d, Vector3 behind)
    {
        foreach (var l in s.limbs)
        {
            var mid = (s.now[a] + s.now[b] + s.now[c] + s.now[d]) / 4; var push = Outside(mid, l, l.arm ? l.to + behind : (s.aim[a] + s.aim[b] + s.aim[c] + s.aim[d]) / 4) - mid;
            if (push == Vector3.zero) continue;
            s.now[a] += push; s.now[b] += push;
            if (c != a && c % s.rows > 0) { s.now[c] += push; s.now[d] += push; }          // the uppermost row is sewn on
        }
    }

    static Vector3 Outside(Vector3 p, Limb l, Vector3 home) => Outside(p, l.from, l.to, l.radius, l.longer, home);

}
