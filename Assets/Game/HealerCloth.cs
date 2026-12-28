using System.Linq;
using UnityEngine;

/// <summary>The healer's cloth: two panels of a robe, a cape and two wide sleeves, soft and heavy. The same rules as Sheet in Tools/play_moves.py (change both together).
/// Robe and cape are open sheets, the sleeves closed rings. The robe stays outside the legs and the cape on top of the arms: every point keeps to its own side of a limb, however fast that comes.</summary>
public partial class Cloth
{
    class Panel
    {
        public Transform anchor; public Transform[,] bone; public int chains, rows; public bool sleeve, cape, front, back, left;
        public Vector3[,] rest, now, last, aim, raw; public Quaternion[,] turn; public float[,] down, side; public float hold, weight, along;
        public Vector3[] outward;                     // for every chain the side of the body on which it belongs, seen from the anchor
        public Vector3[] lift;                        // cape: for every chain the side of an arm it lies on, seen from the anchor: over a raised arm, before, beside or behind a lowered one
        public float[] half;                          // cape: -1 this chain hangs over her left arm, 1 over her right, 0 neither
        public float hipsStood;
        public Vector3 wasAt; public Quaternion wasTurned; public bool seen;          // where the anchor was in the picture before
        public Vector3 under; public float rolled;          // sleeve: the lower side of the arm in the cut, seen from the anchor; degrees it has slipped round the arm
        public Vector3 axis;
    }

    Panel[] hers;
    Transform hips, neck, rightHand; readonly Transform[] upperArm = new Transform[2], lowerArm = new Transform[2], hand = new Transform[2], upperLeg = new Transform[2], lowerLeg = new Transform[2], foot = new Transform[2], toes = new Transform[2];
    const float Thigh = .100f, Shin = .085f, Arm = .075f, Near = .015f, Wide = .75f;          // Wide: so far a piece of the cape swings out, in parts of its length; Near: so much closer to her trunk than cut the cape may come
    /// <summary>The points of the cape, for the hair that lies on it; null: no cape.</summary>
    public Vector3[] Cape { get; private set; }
    /// <summary>0..1: her free hand has the side of the front panel and lifts it (HealerBody sets it, with the place of the palm).</summary>
    [System.NonSerialized] public float Held; [System.NonSerialized] public Vector3 Palm; [System.NonSerialized] public bool HeldLeft;          // HeldLeft: she faces west, the free hand is the left one
    /// <summary>Where the free hand takes hold of the robe.</summary>
    public Vector3 Fold { get { if (hers != null) foreach (var s in hers) if (s.front) return s.anchor.TransformPoint(s.rest[HeldLeft ? s.chains - 1 : 0, 2]) + Vector3.up * .06f; return transform.position + Vector3.up * .5f; } }

    void Sew(Animator body, IGrouping<string, Transform>[] groups)
    {
        Transform B(HumanBodyBones b) => body.GetBoneTransform(b);
        hips = B(HumanBodyBones.Hips); neck = B(HumanBodyBones.Neck); rightHand = B(HumanBodyBones.RightHand);
        upperArm[0] = B(HumanBodyBones.LeftUpperArm); lowerArm[0] = B(HumanBodyBones.LeftLowerArm); hand[0] = B(HumanBodyBones.LeftHand); upperLeg[0] = B(HumanBodyBones.LeftUpperLeg); lowerLeg[0] = B(HumanBodyBones.LeftLowerLeg); foot[0] = B(HumanBodyBones.LeftFoot); toes[0] = B(HumanBodyBones.LeftToes);
        upperArm[1] = B(HumanBodyBones.RightUpperArm); lowerArm[1] = B(HumanBodyBones.RightLowerArm); hand[1] = rightHand; upperLeg[1] = B(HumanBodyBones.RightUpperLeg); lowerLeg[1] = B(HumanBodyBones.RightLowerLeg); foot[1] = B(HumanBodyBones.RightFoot); toes[1] = B(HumanBodyBones.RightToes);
        hers = groups.Select(g =>
        {
            var list = g.Select(t => (t, n: t.name.Split('_'))).ToArray(); int chains = list.Max(x => int.Parse(x.n[2])) + 1, rows = list.Max(x => int.Parse(x.n[3])) + 1;
            var s = new Panel { chains = chains, rows = rows, sleeve = g.Key.StartsWith("Sleeve"), left = g.Key.EndsWith("L"), cape = g.Key == "Cape", front = g.Key == "Front", back = g.Key == "Back" };
            s.bone = new Transform[chains, rows]; foreach (var (t, n) in list) s.bone[int.Parse(n[2]), int.Parse(n[3])] = t;
            s.anchor = s.bone[0, 0].parent; (s.hold, s.weight, s.along) = s.sleeve ? (7f, 14f, .9f) : s.cape ? (6f, 9f, .88f) : (5.5f, 15f, .84f);
            s.rest = new Vector3[chains, rows]; s.now = new Vector3[chains, rows]; s.last = new Vector3[chains, rows]; s.aim = new Vector3[chains, rows]; s.raw = new Vector3[chains, rows]; s.turn = new Quaternion[chains, rows];
            s.down = new float[chains, rows]; s.side = new float[chains, rows]; s.outward = new Vector3[chains]; s.lift = new Vector3[chains]; s.half = new float[chains];
            for (int c = 0; c < chains; c++)
            {
                var mid = Vector3.zero;
                for (int r = 0; r < rows; r++)
                {
                    var t = s.bone[c, r]; s.rest[c, r] = s.anchor.InverseTransformPoint(t.position); s.turn[c, r] = Quaternion.Inverse(s.anchor.rotation) * t.rotation; s.now[c, r] = s.last[c, r] = t.position;
                    if (r > 0) { s.down[c, r] = Vector3.Distance(t.position, s.bone[c, r - 1].position); mid += transform.InverseTransformPoint(t.position) - transform.InverseTransformPoint(s.anchor.position); }
                    s.side[c, r] = Vector3.Distance(t.position, s.bone[(c + 1) % chains, r].position);
                }
                mid.y = 0; s.outward[c] = s.anchor.InverseTransformDirection(transform.TransformDirection(mid.normalized)); s.lift[c] = s.anchor.InverseTransformDirection(transform.TransformDirection((mid.normalized + Vector3.up).normalized));
                float x = transform.InverseTransformPoint(s.bone[c, 1].position).x; s.half[c] = x < -.02f ? -1 : x > .02f ? 1 : 0;
            }
            s.under = s.anchor.InverseTransformDirection(transform.TransformDirection(Vector3.down)); s.hipsStood = transform.InverseTransformPoint(hips.position).y;
            return s;
        }).ToArray();
    }

    void Drape(Matrix4x4 carry, bool flip, float dt)
    {
        float round = hers[0].seen ? Yaw(hips.rotation, hipsWas) : 0; hipsWas = hips.rotation; bool leap = flip || Mathf.Abs(round) > Leap;
        foreach (var s in hers)
        {
            // Robe and cape go round with what they hang on, not with her as a whole: when her pose is mirrored she turns about, but her hips hardly do, and the robe was thrown up to her waist.
            // Where a limb leaps from one picture to the next, its cloth goes along as it is, without swing.
            float along = leap ? 1 : s.along; var turnedBy = s.anchor.rotation * Quaternion.Inverse(s.wasTurned);
            if (!leap) turnedBy = Quaternion.AngleAxis(Yaw(s.anchor.rotation, s.wasTurned), Vector3.up); bool own = s.seen && (leap || !s.sleeve); Vector3 was = s.wasAt, at = s.anchor.position; Vector3 Carry(Vector3 q) { var to = own ? at + turnedBy * (q - was) : carry.MultiplyPoint3x4(q); return to + Vector3.ClampMagnitude((q - to) * (1 - along), Trails * dt); }
            s.wasAt = at; s.wasTurned = s.anchor.rotation; s.seen = true; if (s.sleeve) Hang(s, leap, dt);
            for (int c = 0; c < s.chains; c++) for (int r = 0; r < s.rows; r++)
            {
                if (!s.sleeve) s.aim[c, r] = s.raw[c, r] = s.anchor.TransformPoint(s.rest[c, r]); if (r > 0) s.aim[c, r].y = Mathf.Max(s.aim[c, r].y, transform.position.y + .035f);          // never pulled under the floor
                s.now[c, r] = Carry(s.now[c, r]); s.last[c, r] = Carry(s.last[c, r]);
                if ((s.now[c, r] - s.aim[c, r]).sqrMagnitude > .6f) s.now[c, r] = s.last[c, r] = s.aim[c, r];
            }
            Settle(s, dt / 2); Settle(s, dt / 2);
            if (s.front && Held > 0)
            {
                int side = HeldLeft ? s.chains - 1 : 0; var d = Vector3.ClampMagnitude((Palm - s.now[side, 2]) * Held, .09f);          // the hand has the cloth: what hangs below goes along
                s.now[side, 2] += d; s.last[side, 2] += d;                                      // only the fold she has in her fingers, and without swing of its own
            }
            for (int c = 0; c < s.chains; c++) for (int r = 0; r < s.rows; r++)
            {
                int a = Mathf.Min(r, s.rows - 2);
                s.bone[c, r].SetPositionAndRotation(s.now[c, r], Quaternion.FromToRotation(s.raw[c, a + 1] - s.raw[c, a], s.now[c, a + 1] - s.now[c, a]) * (s.sleeve ? Quaternion.AngleAxis(s.rolled, s.axis) : Quaternion.identity) * s.anchor.rotation * s.turn[c, r]);
            }
            if (s.cape)
            {
                if (Cape == null || Cape.Length != s.chains * s.rows) Cape = new Vector3[s.chains * s.rows];
                for (int c = 0; c < s.chains; c++) for (int r = 0; r < s.rows; r++) Cape[c * s.rows + r] = s.now[c, r];
            }
        }
    }

    const float Leap = 40, Trails = 1.1f;          // degrees in one picture; so fast, metres per second, cloth is left behind at most: a quick turn does not fling it up
    Quaternion hipsWas;
    /// <summary>How far something turned about the upright, degrees.</summary>
    static float Yaw(Quaternion now, Quaternion was)
    {
        var d = now * Quaternion.Inverse(was); return Mathf.DeltaAngle(0, 2 * Mathf.Atan2(d.y, d.w) * Mathf.Rad2Deg);
    }

    /// <summary>A wide sleeve is not a cup that points where the arm points. Its heavy side slips round the arm until it is below, and the steeper the arm stands, the closer the wide end lies round it.</summary>
    void Hang(Panel s, bool leap, float dt)
    {
        int k = s.left ? 0 : 1; Vector3 elbow = lowerArm[k].position, axis = (hand[k].position - elbow).normalized, below = Vector3.ProjectOnPlane(Vector3.down, axis); s.axis = axis;
        float steep = below.magnitude, want = steep < .05f ? 0 : Mathf.Clamp(Vector3.SignedAngle(Vector3.ProjectOnPlane(s.anchor.TransformDirection(s.under), axis), below, axis), -Slip, Slip) * Mathf.SmoothStep(0, 1, (steep - .25f) / .45f);
        s.rolled = leap ? want : Mathf.MoveTowards(s.rolled, want, 400 * dt); var roll = Quaternion.AngleAxis(s.rolled, axis); float closes = axis.y > 0 ? Mathf.Max(.3f, Mathf.Pow(steep, 1.7f)) : Mathf.Max(.6f, steep);
        for (int c = 0; c < s.chains; c++)
            for (int r = 0; r < s.rows; r++)
            {
                var off = roll * (s.anchor.TransformPoint(s.rest[c, r]) - elbow); s.aim[c, r] = s.raw[c, r] = elbow + off; if (r == 0) continue;
                float reach = Vector3.Dot(off, axis); var out_ = off - axis * reach; float wide = out_.magnitude, low = steep < .05f ? 0 : Mathf.Clamp01(Vector3.Dot(out_, below) / (wide * steep));          // low: 1 on the lower side of the arm, 0 beside and above it
                if (low > 0) out_ = Vector3.Lerp(out_, below * (wide / steep), .55f * low); out_ *= closes;
                var from = s.raw[c, r - 1] - elbow; float along = Vector3.Dot(from, axis); float side = (out_ - (from - axis * along)).magnitude, far = s.down[c, r];          // the piece keeps its length
                s.aim[c, r] = elbow + axis * (along + Mathf.Sqrt(Mathf.Max(.04f * far * far, far * far - side * side))) + out_;
            }
    }
    const float Slip = 75;          // degrees it slips at most: beyond that the cloth would be wrung

    void Settle(Panel s, float h)
    {
        float keep = Mathf.Exp(-4 * h), floor = transform.position.y + .03f;
        // Kneeling, the panels of the robe fold instead of running out over the floor.
        float shorter = 1;
        if (s.front || s.back)
        {
            float low = 1 - transform.InverseTransformPoint(hips.position).y / s.hipsStood, lies = Mathf.InverseLerp(.75f, .35f, (neck.position - hips.position).normalized.y);
            shorter = 1 - (s.front ? .45f : .2f) * Mathf.Clamp01(low / .5f) * (1 - lies);
        }
        if (s.cape) for (int c = 0; c < s.chains; c++) for (int r = 0; r < s.rows; r++) s.aim[c, r] = OnArms(s, c, s.aim[c, r]);          // the cape rises with the arms, and swings about where it lies on them
        for (int c = 0; c < s.chains; c++)
        {
            var top = s.aim[c, 0];
            s.now[c, 0] = s.last[c, 0] = top;
            for (int r = 1; r < s.rows; r++)
            {
                var v = (s.now[c, r] - s.last[c, r]) * keep; s.last[c, r] = s.now[c, r];
                s.now[c, r] = Vector3.Lerp(s.now[c, r] + v + Vector3.down * (s.weight * h * h), s.aim[c, r], 1 - Mathf.Exp(-s.hold / (r * r) * 2 * h));
            }
        }
        for (int pass = 0; pass < 3; pass++)
            for (int r = 1; r < s.rows; r++)
            {
                for (int c = 0; c < (s.sleeve ? s.chains : s.chains - 1); c++)
                {
                    int k = (c + 1) % s.chains; var d = s.now[k, r] - s.now[c, r]; float far = d.magnitude, want = Mathf.Clamp(far, s.side[c, r] * (s.sleeve ? .35f : .82f), s.side[c, r] * 1.12f);
                    if (far > 1e-5f && want != far) { d *= (far - want) / far * .5f; s.now[c, r] += d; s.now[k, r] -= d; }
                }
                for (int c = 0; c < s.chains; c++)
                {
                    if (s.sleeve)
                    {
                        int k = s.left ? 0 : 1;
                        s.now[c, r] = Outside(s.now[c, r], lowerArm[k].position, hand[k].position, .036f, .08f, s.aim[c, r]);
                        s.now[c, r] = Outside(s.now[c, r], upperArm[k].position, lowerArm[k].position, .045f, 0, s.aim[c, r]);
                        s.now[c, r] = Outside(s.now[c, r], hips.position, neck.position, .072f, 0, s.aim[c, r]);
                    }
                    else if (s.cape) s.now[c, r] = OffTrunk(s, c, r, OnArms(s, c, s.now[c, r]));
                    else
                    {
                        var n = s.anchor.TransformDirection(s.outward[c]); float thin = s.front ? .72f : 1.18f;
                        for (int k = 0; k < 2; k++)
                        {
                            s.now[c, r] = Side(s.now[c, r], upperLeg[k].position, lowerLeg[k].position, n, Thigh * thin, 0);
                            s.now[c, r] = Side(s.now[c, r], lowerLeg[k].position, foot[k].position, n, Shin * thin, s.front ? .03f : .06f);
                            if (s.back && toes[k]) s.now[c, r] = Side(s.now[c, r], foot[k].position, toes[k].position, n, Shin * 1.12f, .09f);
                        }
                    }
                }
                if (s.front)                                      // a narrow strip with a stiff border: it bends lengthways, it does not twist
                {
                    Vector3 here = Vector3.zero, there = Vector3.zero; for (int c = 0; c < s.chains; c++) { here += s.now[c, r] / s.chains; there += s.aim[c, r] / s.chains; }
                    for (int c = 0; c < s.chains; c++) s.now[c, r] += (here + s.aim[c, r] - there - s.now[c, r]) * .7f;
                }
                for (int c = 0; c < s.chains; c++)
                {
                    float length = s.down[c, r] * shorter; var p = s.now[c, r]; p.y = Mathf.Max(p.y, floor);
                    p = s.aim[c, r] + Vector3.ClampMagnitude(p - s.aim[c, r], length * r * (s.cape ? Wide : .95f));
                    p = s.now[c, r - 1] + (p - s.now[c, r - 1]).normalized * length; if (s.cape) p = OffTrunk(s, c, r, p); p.y = Mathf.Max(p.y, floor); s.now[c, r] = p;
                }
            }
    }

    /// <summary>Outward the cape swings freely, towards her body hardly further than it is cut.</summary>
    static Vector3 OffTrunk(Panel s, int c, int r, Vector3 p) { var n = s.anchor.TransformDirection(s.outward[c]); float deep = -Vector3.Dot(p - s.aim[c, r], n) - Near; return deep > 0 ? p + n * deep : p; }
    /// <summary>The cape lies on the arms; an arm lifts only its own half.</summary>
    Vector3 OnArms(Panel s, int c, Vector3 p)
    {
        if (s.half[c] == 0) return p; int k = s.half[c] < 0 ? 0 : 1;
        return Side(p, upperArm[k].position, lowerArm[k].position, s.anchor.TransformDirection(s.lift[c]), Arm, .03f);
    }
    /// <summary>The point stays on its own side (n) of the limb from a to b.</summary>
    static Vector3 Side(Vector3 p, Vector3 a, Vector3 b, Vector3 n, float radius, float longer)
    {
        var way = b - a; float far = way.magnitude; way /= far;
        n = Vector3.ProjectOnPlane(n, way); if (n.sqrMagnitude < .0625f) return p; n.Normalize();
        float t = Vector3.Dot(p - a, way); if (t <= 0 || t >= far + longer) return p;
        var off = p - a - way * t; float h = Vector3.Dot(off, n), side = (off - n * h).magnitude, need = Mathf.Sqrt(Mathf.Max(0, radius * radius - side * side));
        return side < radius && h < need ? p + n * ((need - h) * .6f) : p;
    }
    static Vector3 Outside(Vector3 p, Vector3 a, Vector3 b, float radius, float longer, Vector3 home)
    {
        var way = b - a; float far = way.magnitude; way /= far;
        var mid = a + way * Mathf.Clamp(Vector3.Dot(p - a, way), 0, far + longer); var off = p - mid;
        if (off.sqrMagnitude >= radius * radius) return p;
        off += (home - mid).normalized * .02f; return mid + off.normalized * radius;
    }
}
