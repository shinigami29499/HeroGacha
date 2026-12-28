#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

/// <summary>Only for checks (perf, word "sway"): every picture the hair is also moved the way it was moved before the work on its speed, from the same state, and the two are compared.
/// Old() is that code as it was; only the note of one angle was added, and nothing it computes is to be changed. Can go once nobody asks for the proof.</summary>
public partial class Sway
{
    public static bool Proving;
    /// <summary>Largest distance so far between the two: of a drawn end of a piece, and of what a piece remembers. Pieces compared.</summary>
    public static float Apart, Remembered; public static long Compared;
    /// <summary>Pieces more than a millimetre apart, and the one that came furthest apart: which it was and how things stood.</summary>
    public static long Over; public static string Worst = "none";
    /// <summary>The old code against itself, its start (where the pieces are and were) moved by a millionth of a metre, one of six directions each picture:
    /// pieces that end more than a millimetre from where they end unmoved, and the furthest.</summary>
    public static long SelfOver; public static float SelfApart;
    static readonly List<string> cases = new();
    /// <summary>One line for each of the first pieces more than a millimetre apart, old against new.</summary>
    public static string Cases() => cases.Count == 0 ? "none" : string.Join("\n", cases);

    public static void Forget() { Apart = Remembered = SelfApart = 0; Compared = Over = SelfOver = 0; Worst = "none"; cases.Clear(); }

    /// <summary>The job's own forms of two functions of the engine against the engine's, over many pairs of ways: the largest difference, millimetres at a metre.
    /// Told apart by how near the two ways are to the same way and to opposite ways, because the engine treats both ends in a way of its own.</summary>
    public static string Forms()
    {
        var dice = new System.Random(7); float R() => (float)dice.NextDouble(); Vector3 Any() => new(R() * 2 - 1, R() * 2 - 1, R() * 2 - 1);
        float turn = 0, at = 0, arc = 0, one = 0, two = 0; var same = new float[3]; var against = new float[3]; var sides = new float[3];
        static int Band(float rad) => rad < .003f ? 0 : rad < .006f ? 1 : 2;
        static string Mm(params float[] m) => string.Join(" / ", System.Array.ConvertAll(m, x => (x * 1000).ToString("0.0000")));
        for (int i = 0; i < 20000; i++)
        {
            var a = Any().normalized; var axis = Vector3.Cross(a, Any()).normalized; var side = Vector3.Cross(a, axis);
            float angle = Mathf.Pow(10, -5 + 5 * R()), most = .1f + .52f * R();
            var b = (Quaternion.AngleAxis(angle * Mathf.Rad2Deg, axis) * a).normalized;
            var way = Vector3.RotateTowards(a, b, most, 0); float off = (way - (Vector3)Mane.Towards(a, b, most)).magnitude;
            if (off > turn) { turn = off; at = angle; }
            same[Band(angle)] = Mathf.Max(same[Band(angle)], off);
            arc = Mathf.Max(arc, (Quaternion.FromToRotation(a, way) * side - (Vector3)Unity.Mathematics.math.mul(Mane.Between(a, way), side)).magnitude);
            // Nearly opposite: so far short of it, to one side of the line and to the other.
            float short_ = Mathf.Pow(10, -7 + 6 * R()); int band = Band(short_);
            var far = (Quaternion.AngleAxis((Mathf.PI - short_) * Mathf.Rad2Deg, axis) * a).normalized; var other = (Quaternion.AngleAxis((short_ - Mathf.PI) * Mathf.Rad2Deg, axis) * a).normalized;
            var back = Vector3.RotateTowards(a, far, most, 0);
            against[band] = Mathf.Max(against[band], (back - (Vector3)Mane.Towards(a, far, most)).magnitude);
            sides[band] = Mathf.Max(sides[band], (back - Vector3.RotateTowards(a, other, most, 0)).magnitude);
            if (band > 0) continue;
            float k = Mathf.Abs(a.z) > .70710678f ? 1 / Mathf.Sqrt(a.y * a.y + a.z * a.z) : 1 / Mathf.Sqrt(a.x * a.x + a.y * a.y);
            var own = Mathf.Abs(a.z) > .70710678f ? new Vector3(0, -a.z * k, a.y * k) : new Vector3(-a.y * k, a.x * k, 0);
            one = Mathf.Max(one, (back - Quaternion.AngleAxis(most * Mathf.Rad2Deg, own) * a).magnitude);
            two = Mathf.Max(two, (back - Quaternion.AngleAxis(-most * Mathf.Rad2Deg, own) * a).magnitude);
        }
        return $"RotateTowards {turn * 1000:0.0000} mm (the two ways {at * 1000:0.00} mrad apart there), FromToRotation {arc * 1000:0.0000} mm\n"
            + $"  nearly the same way, under 3 / 3 to 6 / over 6 mrad apart: {Mm(same)} mm\n"
            + $"  nearly opposite, under 3 / 3 to 6 / over 6 mrad short of it: {Mm(against)} mm\n"
            + $"  nearly opposite, the engine against itself with the target on one side of the line or the other, same three: {Mm(sides)} mm\n"
            + $"  under 3 mrad short of opposite, the engine against a side taken from want alone (its rule as I remember it), turned one way / the other: {Mm(one, two)} mm";
    }

    Vector3[][] now0, last0, tip, now1, last1; Matrix4x4 before0; float[] angles; float[] self, six; bool noting;

    void Prove()
    {
        if (tip == null || tip.Length != strands.Count) { now0 = Room(); last0 = Room(); tip = Room(); now1 = Room(); last1 = Room(); }
        int all = 0; foreach (var s in strands) all += s.bone.Length;
        // Four places for each piece: a picture has four steps at most.
        if (angles == null || angles.Length != all * 4) { angles = new float[all * 4]; self = new float[all]; six = new float[all]; seen.Dispose(); seen = new(all * 4, Allocator.Persistent); }
        before0 = before; for (int k = 0; k < strands.Count; k++) { strands[k].now.CopyTo(now0[k], 0); strands[k].last.CopyTo(last0[k], 0); }
        noting = true; Old(); noting = false;
        for (int k = 0; k < strands.Count; k++) { var s = strands[k]; s.now.CopyTo(now1[k], 0); s.last.CopyTo(last1[k], 0); for (int i = 0; i < s.bone.Length; i++) tip[k][i] = Drawn(s, i); }
        System.Array.Clear(self, 0, all); Again(Time.frameCount % 6, self);
        foreach (float m in self) { if (m > .001f) SelfOver++; SelfApart = Mathf.Max(SelfApart, m); }
        Back(); Step();
        List<(int k, int i, float off)> bad = null;
        for (int k = 0; k < strands.Count; k++)
        {
            var s = strands[k];
            for (int i = 0; i < s.bone.Length; i++)
            {
                float off = (Drawn(s, i) - tip[k][i]).magnitude; Remembered = Mathf.Max(Remembered, Mathf.Max((s.now[i] - now1[k][i]).magnitude, (s.last[i] - last1[k][i]).magnitude)); Compared++;
                if (off > .001f) { Over++; if (cases.Count < 24) (bad ??= new()).Add((k, i, off)); }
                if (off <= Apart) continue; Apart = off;
                Worst = $"{s.bone[i].name} of {name}, piece {i + 1} of {s.bone.Length}, {(s.tail ? "hanging" : "cut")}, rank {s.depth}, at {Time.time:0.00} s, picture of {Time.deltaTime * 1000:0.0} ms, showing \"{(fighter ? fighter.Showing : "")}\", piece moved {(now0[k][i] - last0[k][i]).magnitude * 1000:0.0} mm a step before, old end {tip[k][i]:0.000}, new end {Drawn(s, i):0.000}";
            }
        }
        if (bad != null) Note(bad);
        Vector3[][] Room() { var rows = new Vector3[strands.Count][]; for (int k = 0; k < rows.Length; k++) rows[k] = new Vector3[strands[k].bone.Length]; return rows; }
    }

    /// <summary>For the pieces that came apart: the angles, and how far the old code moves the same piece by itself when its start is moved each of the six ways. Ends as after Step().</summary>
    void Note(List<(int k, int i, float off)> bad)
    {
        int steps = Mathf.CeilToInt(Mathf.Min(Time.deltaTime, 1 / 30f) * 120 - .01f);
        System.Array.Clear(six, 0, six.Length); for (int way = 0; way < 6; way++) Again(way, six);
        Back(); Step();
        static string Deg(float rad) => $"{rad * Mathf.Rad2Deg:0.000} deg ({(Mathf.PI - rad) * 1000:0.00} mrad short of opposite)";
        foreach (var (k, i, off) in bad)
        {
            if (cases.Count >= 24) return;
            var s = strands[k]; int j = s.first + i; float old = 0, new_ = 0;
            for (int m = s.first; m <= j; m++) for (int step = 0; step < steps; step++) { old = Mathf.Max(old, angles[m * 4 + step]); new_ = Mathf.Max(new_, seen[m * 4 + step]); }
            cases.Add($"  {s.bone[i].name} of {name}, piece {i + 1} of {s.bone.Length}, rank {s.depth}, at {Time.time:0.00} s: {off * 1000:0.0} mm apart. Last step, want against next - root: old {Deg(angles[j * 4 + Mathf.Max(steps - 1, 0)])}, new {Deg(seen[j * 4 + Mathf.Max(steps - 1, 0)])}. "
                + $"Nearest to opposite in any step of this piece or one above it: old {Deg(old)}, new {Deg(new_)}. The old code by itself, start moved: {six[j] * 1000:0.000} mm");
        }
    }

    /// <summary>The state from before this picture, as it was when Prove() was called.</summary>
    void Back() { before = before0; for (int k = 0; k < strands.Count; k++) { now0[k].CopyTo(strands[k].now, 0); last0[k].CopyTo(strands[k].last, 0); } }

    /// <summary>The old code once more, its start moved by a millionth of a metre one of six ways; far keeps for each piece the largest distance of its end from the unmoved one.</summary>
    void Again(int way, float[] far)
    {
        Back();
        var nudge = Vector3.zero; nudge[way / 2] = way % 2 == 0 ? 1e-6f : -1e-6f;
        foreach (var s in strands) for (int i = 0; i < s.bone.Length; i++) { s.now[i] += nudge; s.last[i] += nudge; }
        Old();
        for (int k = 0; k < strands.Count; k++) { var s = strands[k]; for (int i = 0; i < s.bone.Length; i++) far[s.first + i] = Mathf.Max(far[s.first + i], (Drawn(s, i) - tip[k][i]).magnitude); }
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
                    if (noting) { var w = want.normalized; var t = (next - root).normalized; angles[(s.first + i) * 4 + step] = Mathf.Atan2(Vector3.Cross(w, t).magnitude, Vector3.Dot(w, t)); }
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
#else
public partial class Sway { const bool Proving = false; void Prove() { } }
#endif
