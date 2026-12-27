using System;
using UnityEngine;

/// <summary>A recorded run in the terms of the key poses: lengths in legs and arms of whoever ran, so it fits every body. The setup reads it out of the recording (Assets/Editor/Stride.cs) into the generated move list; the numbers never go into git.
/// Everything is told for the left (0) and the right side (1) of the body: x ahead, y up, z to the right.</summary>
[Serializable]
public class Gait
{
    [Serializable] public struct Side { public Vector3 foot, hand, elbow; public float heel; }          // foot: from under the hips, as if it stood flat over its toes; hand and elbow: from the shoulder; heel: degrees it is up
    [Serializable] public struct Moment { public Side left, right; public float hip, pelvis, chest, turn, twist, roll; }          // hip: height against its middle; the others in degrees: leaning ahead, turned to the right, tilted to the right, against their middles
    public Moment[] moments = Array.Empty<Moment>();
    public float length, pace, leg;                   // seconds of the double step; legs a second the floor goes back under a standing foot; metres of that leg
    public float[] land = new float[2], stand = new float[2];          // when each foot comes down and how long it stands, shares of the double step
    public float lean, bend;                          // how far pelvis and chest really leaned in the recording: only told, never used, she runs upright

    public bool Any => moments != null && moments.Length > 8;

    /// <summary>The recording at this share of the double step.</summary>
    public Moment At(float t)
    {
        t = Mathf.Repeat(t, 1) * moments.Length; int i = (int)t % moments.Length; float u = t - (int)t; ref var a = ref moments[i]; ref var b = ref moments[(i + 1) % moments.Length];
        return new Moment { left = Mix(a.left, b.left, u), right = Mix(a.right, b.right, u), hip = Mathf.Lerp(a.hip, b.hip, u), pelvis = Mathf.Lerp(a.pelvis, b.pelvis, u), chest = Mathf.Lerp(a.chest, b.chest, u), turn = Mathf.Lerp(a.turn, b.turn, u), twist = Mathf.Lerp(a.twist, b.twist, u), roll = Mathf.Lerp(a.roll, b.roll, u) };
    }
    /// <summary>One foot: standing, 0 to 1 from coming down to leaving the floor; or in the air, 0 to 1 until it comes down again.</summary>
    public Side Foot(int i, bool stands, float t) { var m = At(stands ? land[i] + stand[i] * t : land[i] + stand[i] + (1 - stand[i]) * t); return i == 0 ? m.left : m.right; }
    /// <summary>The share of the recorded double step that belongs to this phase of a run whose feet stand for "hold": the middles of the steps fall together.</summary>
    public float When(float phase, float hold) => phase - hold / 2 + land[0] + stand[0] / 2;
    static Side Mix(in Side a, in Side b, float u) => new() { foot = Vector3.Lerp(a.foot, b.foot, u), hand = Vector3.Lerp(a.hand, b.hand, u), elbow = Vector3.Lerp(a.elbow, b.elbow, u), heel = Mathf.Lerp(a.heel, b.heel, u) };

    /// <summary>Reads a recording. show: puts the body into this share of the loop; at: where a bone is; turned: how far a bone is turned against the rest pose. The body looks along z. It may stay on the spot or travel: only places against the hips count. Null: this is no run we can use.</summary>
    public static Gait Read(float length, Action<float> show, Func<HumanBodyBones, Vector3> at, Func<HumanBodyBones, Quaternion> turned)
    {
        const int n = 64; var g = new Gait { length = length, moments = new Moment[n] }; float[,] high = new float[2, n]; float[] low = { 99, 99 };
        HumanBodyBones B(HumanBodyBones left, int side) => side == 0 ? left : left switch
        {
            HumanBodyBones.LeftUpperLeg => HumanBodyBones.RightUpperLeg, HumanBodyBones.LeftLowerLeg => HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftFoot => HumanBodyBones.RightFoot, HumanBodyBones.LeftToes => HumanBodyBones.RightToes,
            HumanBodyBones.LeftUpperArm => HumanBodyBones.RightUpperArm, HumanBodyBones.LeftLowerArm => HumanBodyBones.RightLowerArm, _ => HumanBodyBones.RightHand,
        };
        float Far(HumanBodyBones a, HumanBodyBones b) => Vector3.Distance(at(a), at(b)); static float Angle(float a, float b) => Mathf.Atan2(a, b) * Mathf.Rad2Deg;
        for (int i = 0; i < n; i++)
        {
            show(i / (float)n); ref var m = ref g.moments[i]; var hip = (at(HumanBodyBones.LeftUpperLeg) + at(HumanBodyBones.RightUpperLeg)) / 2;
            if (i == 0) g.leg = Far(HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg) + Far(HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot);
            for (int s = 0; s < 2; s++)
            {
                Vector3 ankle = at(B(HumanBodyBones.LeftFoot, s)), toes = at(B(HumanBodyBones.LeftToes, s)), shoulder = at(B(HumanBodyBones.LeftUpperArm, s)), elbow = at(B(HumanBodyBones.LeftLowerArm, s)), hand = at(B(HumanBodyBones.LeftHand, s));
                float arm = Vector3.Distance(shoulder, elbow) + Vector3.Distance(elbow, hand); var front = turned(B(HumanBodyBones.LeftFoot, s)) * Vector3.forward; static Vector3 Ours(Vector3 v) => new(v.z, v.y, v.x);
                var side = new Side { foot = Ours(new Vector3(toes.x - hip.x, toes.y, toes.z - hip.z)) / g.leg, hand = Ours(hand - shoulder) / arm, elbow = Ours((elbow - shoulder).normalized), heel = Angle(-front.y, new Vector2(front.x, front.z).magnitude) };
                if (front.z < 0) side.heel = 180 - side.heel;          // the sole looks up behind her
                high[s, i] = side.foot.y; low[s] = Mathf.Min(low[s], side.foot.y); if (s == 0) m.left = side; else m.right = side;
            }
            Vector3 up = turned(HumanBodyBones.Hips) * Vector3.up, top = turned(HumanBodyBones.UpperChest) * Vector3.up, belly = turned(HumanBodyBones.Hips) * Vector3.forward, breast = turned(HumanBodyBones.UpperChest) * Vector3.forward;
            m.hip = hip.y / g.leg; m.pelvis = Angle(up.z, up.y); m.chest = Angle(top.z, top.y); m.turn = Angle(belly.x, belly.z); m.twist = Angle(breast.x, breast.z); m.roll = Angle(up.x, up.y);
        }

        // A foot stands while its toes are down: the longest stretch of the loop.
        for (int s = 0; s < 2; s++)
        {
            int best = 0, from = 0; for (int i = 0; i < n; i++) { int k = 0; while (k < n && high[s, (i + k) % n] < low[s] + .02f) k++; if (k > best) { best = k; from = i; } }
            if (best < n * .12f || best > n * .5f) return null; g.land[s] = from / (float)n; g.stand[s] = (best - 1) / (float)n;
            Side Of(int i) => s == 0 ? g.moments[i % n].left : g.moments[i % n].right; float flat = Of(from + best / 3).heel, way = Of(from).foot.x - Of(from + best - 1).foot.x; if (way < .3f) return null; g.pace += way / (g.stand[s] * length) / 2;
            for (int i = 0; i < n; i++) { var m = g.moments[i]; ref var f = ref s == 0 ? ref m.left : ref m.right; f.foot.y = Mathf.Max(0, f.foot.y - low[s]); f.heel -= flat; g.moments[i] = m; }
        }
        // The length of the flat foot is taken away: another body has another foot.
        show(g.land[0] + g.stand[0] / 3); var toe = at(HumanBodyBones.LeftToes) - at(HumanBodyBones.LeftFoot); toe.y = 0;
        var mean = new Moment(); foreach (var m in g.moments) { mean.hip += m.hip / n; mean.pelvis += m.pelvis / n; mean.chest += m.chest / n; mean.turn += m.turn / n; mean.twist += m.twist / n; mean.roll += m.roll / n; } g.lean = mean.pelvis; g.bend = mean.chest;
        for (int i = 0; i < n; i++) { ref var m = ref g.moments[i]; m.left.foot.x -= toe.magnitude / g.leg; m.right.foot.x -= toe.magnitude / g.leg; m.hip -= mean.hip; m.pelvis -= mean.pelvis; m.chest -= mean.chest; m.turn -= mean.turn; m.twist -= mean.twist; m.roll -= mean.roll; }
        return g;
    }

    public override string ToString() => $"recorded run: {length:0.00} s, feet down at {land[0]:0.00} and {land[1]:0.00} for {stand[0]:0.00} and {stand[1]:0.00}, floor {pace:0.0} legs a second, first place {Foot(0, true, 0).foot.x:0.00} and {Foot(1, true, 0).foot.x:0.00}, last {Foot(0, true, 1).foot.x:0.00} and {Foot(1, true, 1).foot.x:0.00} legs, recorded lean {lean:0} pelvis, {bend:0} chest";
}
