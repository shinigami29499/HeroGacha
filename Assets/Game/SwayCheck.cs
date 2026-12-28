using UnityEngine;

/// <summary>Only for checks (perf, word "sway"): every picture the hair is also moved the way it was moved before the work on its speed, from the same state, and the two are compared.
/// Old() is that code as it was; it is not to be changed. Can go once nobody asks for the proof.</summary>
public partial class Sway
{
    public static bool Proving;
    /// <summary>Largest distance so far between the two: of a drawn end of a piece, and of what a piece remembers. Pieces compared.</summary>
    public static float Apart, Remembered; public static long Compared;
    /// <summary>Pieces more than a millimetre apart, and the one that came furthest apart: which it was and how things stood.</summary>
    public static long Over; public static string Worst = "none";

    public static void Forget() { Apart = Remembered = 0; Compared = Over = 0; Worst = "none"; }

    /// <summary>The job's own forms of two functions of the engine against the engine's, over many pairs of ways from a hundred thousandth of a radian to one: the largest difference, millimetres at a metre.</summary>
    public static string Forms()
    {
        var dice = new System.Random(7); float R() => (float)dice.NextDouble(); Vector3 Any() => new(R() * 2 - 1, R() * 2 - 1, R() * 2 - 1);
        float turn = 0, arc = 0;
        for (int i = 0; i < 20000; i++)
        {
            var a = Any().normalized; var axis = Vector3.Cross(a, Any()).normalized; var side = Vector3.Cross(a, axis);
            var b = (Quaternion.AngleAxis(Mathf.Pow(10, -5 + 5 * R()) * Mathf.Rad2Deg, axis) * a).normalized; float most = .1f + .52f * R();
            var way = Vector3.RotateTowards(a, b, most, 0); turn = Mathf.Max(turn, (way - (Vector3)Mane.Towards(a, b, most)).magnitude);
            arc = Mathf.Max(arc, (Quaternion.FromToRotation(a, way) * side - (Vector3)Unity.Mathematics.math.mul(Mane.Between(a, way), side)).magnitude);
        }
        return $"RotateTowards {turn * 1000:0.0000} mm, FromToRotation {arc * 1000:0.0000} mm";
    }

    Vector3[][] now0, last0, tip, now1, last1; Matrix4x4 before0;

    void Prove()
    {
        if (tip == null || tip.Length != strands.Count) { now0 = Room(); last0 = Room(); tip = Room(); now1 = Room(); last1 = Room(); }
        before0 = before; for (int k = 0; k < strands.Count; k++) { strands[k].now.CopyTo(now0[k], 0); strands[k].last.CopyTo(last0[k], 0); }
        Old();
        for (int k = 0; k < strands.Count; k++) { var s = strands[k]; s.now.CopyTo(now1[k], 0); s.last.CopyTo(last1[k], 0); for (int i = 0; i < s.bone.Length; i++) tip[k][i] = Drawn(s, i); now0[k].CopyTo(s.now, 0); last0[k].CopyTo(s.last, 0); }
        before = before0; Step();
        for (int k = 0; k < strands.Count; k++)
        {
            var s = strands[k];
            for (int i = 0; i < s.bone.Length; i++)
            {
                float off = (Drawn(s, i) - tip[k][i]).magnitude; Remembered = Mathf.Max(Remembered, Mathf.Max((s.now[i] - now1[k][i]).magnitude, (s.last[i] - last1[k][i]).magnitude)); Compared++; if (off > .001f) Over++;
                if (off <= Apart) continue; Apart = off;
                Worst = $"{s.bone[i].name} of {name}, piece {i + 1} of {s.bone.Length}, {(s.tail ? "hanging" : "cut")}, rank {s.depth}, at {Time.time:0.00} s, picture of {Time.deltaTime * 1000:0.0} ms, showing \"{(fighter ? fighter.Showing : "")}\", piece moved {(now0[k][i] - last0[k][i]).magnitude * 1000:0.0} mm a step before, old end {tip[k][i]:0.000}, new end {Drawn(s, i):0.000}";
            }
        }
        Vector3[][] Room() { var all = new Vector3[strands.Count][]; for (int k = 0; k < all.Length; k++) all[k] = new Vector3[strands[k].bone.Length]; return all; }
    }
    static Vector3 Drawn(Strand s, int i) => s.bone[i].position + s.bone[i].rotation * s.axis[i] * s.length[i];

    void Old()
    {
        float dt = Mathf.Min(Time.deltaTime, 1 / 30f);
        if (dt <= 0) return;
        var carry = transform.localToWorldMatrix * before.inverse;
        // Most of a dash is left behind, so the hair streams. When she flips to the other side it goes along, or it would end up in front of the face.
        float along = Vector3.Dot(before.GetColumn(2), transform.forward) < 0 ? 1 : .62f;
        // Running, the air pulls it back.
        float rush = Mathf.Min(Mathf.Abs(transform.position.x - before.m03) / dt, 7) * 4.5f;
        before = transform.localToWorldMatrix;
        int steps = Mathf.CeilToInt(dt * 120 - .01f); float h = dt / steps;
        Vector3 low = hips.position, spine = chest.position - low, skull = head.position + head.up * .09f, ahead = transform.forward, front = fighter ? fighter.Front : ahead;
        foreach (var s in strands)
        {
            int n = s.bone.Length;
            for (int i = 0; i < n; i++)
            {
                float with = s.tail ? along : Mathf.Max(along, .84f);
                s.now[i] = Vector3.Lerp(s.now[i], carry.MultiplyPoint3x4(s.now[i]), with);
                s.last[i] = Vector3.Lerp(s.last[i], carry.MultiplyPoint3x4(s.last[i]), with);
            }
            var top = s.bone[0].position; var holder = s.bone[0].parent.rotation;
            float keep = Mathf.Exp(-s.drag * h);
            for (int step = 0; step < steps; step++)
            {
                var root = top; var turn = holder;
                for (int i = 0; i < n; i++)
                {
                    turn *= s.rest[i];
                    var want = turn * s.axis[i];
                    var p = s.now[i];
                    // A breath of wind that runs down the strand.
                    float wind = Mathf.Sin(Time.time * 2.1f - i * .55f + s.beat) * .9f;
                    var air = s.tail ? Vector3.down * 9.5f - ahead * (1.2f + wind + rush) : ahead * (-.25f * rush - wind * 1.6f) + Vector3.up * (.12f * rush);        // the cut already hangs
                    var next = p + Vector3.ClampMagnitude(p - s.last[i], .12f) * keep + air * (h * h);
                    // What the cut, the body and the bend limit move must not become speed, or the hair never comes to rest.
                    var free = next;
                    next = Vector3.Lerp(next, root + want * s.length[i], 1 - Mathf.Exp(-s.hold[i] * h));
                    if (!s.tail)
                    {
                        free = Vector3.Lerp(free, next, .16f);                     // part of the pull back to the cut becomes speed: it swings past and settles
                        var off = next - Skull; float least = s.round[i] * .97f;
                        if (off.sqrMagnitude < least * least) next = Skull + off.normalized * least;
                    }
                    else if (i > 0)
                    {
                        var off = next - skull;
                        if (off.sqrMagnitude < .0144f) next = skull + off.normalized * .12f;
                        // Back and shoulders: outside the trunk, and not in front of it.
                        float up = Mathf.Clamp01(Vector3.Dot(next - low, spine) / spine.sqrMagnitude);
                        off = next - (low + spine * up);
                        if (up < 1) { float over = Vector3.Dot(off, front) + .04f; if (over > 0) next -= front * (over * (1 - Mathf.Exp(-30 * h))); }
                        // Never across the face, and never standing up over the head: such a swing is stopped, its speed too.
                        off = next - head.position;
                        var stop = Vector3.zero;
                        if (off.y > -.45f) stop -= ahead * Mathf.Max(0, Vector3.Dot(off, ahead) + .06f);
                        stop.y -= Mathf.Max(0, off.y - .1f);
                        stop *= 1 - Mathf.Exp(-60 * h); next += stop; free += stop;
                        off = next - (low + spine * up);
                        if (off.sqrMagnitude < .0169f) next += off.normalized * (.13f - off.magnitude);
                    }
                    if (next.y < .03f) next.y = .03f;
                    var way = Vector3.RotateTowards(want, (next - root).normalized, s.bend, 0);
                    s.last[i] = p + (next - free) + (way - (next - root).normalized) * s.length[i];
                    s.now[i] = root + way * s.length[i];
                    turn = Quaternion.FromToRotation(want, way) * turn;
                    root = s.now[i];
                    if (step == steps - 1) s.bone[i].rotation = turn;
                }
            }
        }
    }
}
