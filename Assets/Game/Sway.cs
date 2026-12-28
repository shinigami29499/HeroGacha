using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Hair as strands with weight: each piece hangs on the one before it, keeps its length, falls, trails behind fast moves, swings out and settles.
/// Near the head it holds its cut, the tips are almost free. It stays outside head, back and floor.
/// </summary>
[DefaultExecutionOrder(200)]
public partial class Sway : MonoBehaviour
{
    class Strand
    {
        public Transform[] bone;
        public Quaternion[] rest;
        public Vector3[] axis;                        // rest direction to the next piece, in bone space
        public float[] length, hold;                  // hold: how strongly a piece returns to the cut, per second
        public Vector3[] now, last;                   // end of each piece
        public float bend, drag, beat;                // bend: most a piece may turn away, radians
        public bool tail;                             // a long one that hangs; the others are cut in shape and only swing
        public float[] round;                         // short ones: distance from the middle of the head in the cut, they never sink into it
        public Vector3[] air; public float[] pull;    // of this picture, the same in each of its steps
    }

    readonly List<Strand> strands = new();
    Transform hips, chest, head; Fighter fighter;
    Matrix4x4 before;

    static bool Hair(Transform t)
    {
        string n = t.name.ToLowerInvariant();
        return (n.Contains("hair") || n.Contains("tail") || n.Contains("ribbon")) && !n.Contains("_end");
    }

    void Start()
    {
        var body = GetComponent<Animator>(); fighter = GetComponent<Fighter>();
        hips = body.GetBoneTransform(HumanBodyBones.Hips); head = body.GetBoneTransform(HumanBodyBones.Head);
        chest = body.GetBoneTransform(HumanBodyBones.Neck); if (!chest) chest = head;
        Collect(hips);
        before = transform.localToWorldMatrix;
    }

    void Collect(Transform t)
    {
        foreach (Transform c in t) if (Hair(c)) Grow(c); else Collect(c);
    }

    void Grow(Transform first)
    {
        var bones = new List<Transform>(); var beside = new List<Transform>();
        for (var t = first; t;)
        {
            bones.Add(t); Transform next = null;
            foreach (Transform c in t) if (Hair(c)) { if (next) beside.Add(c); else next = c; }
            t = next;
        }
        int n = bones.Count; float all = 0;
        var s = new Strand { bone = bones.ToArray(), rest = new Quaternion[n], axis = new Vector3[n], length = new float[n], hold = new float[n], now = new Vector3[n], last = new Vector3[n], air = new Vector3[n], pull = new float[n] };
        for (int i = 0; i < n; i++)
        {
            var tip = bones[i].childCount > 0 ? bones[i].GetChild(0).localPosition : bones[i].localPosition;
            if (tip.sqrMagnitude < 1e-8f) tip = Vector3.down * .02f;
            s.rest[i] = bones[i].localRotation; s.axis[i] = tip.normalized; s.length[i] = bones[i].TransformVector(tip).magnitude;
            s.now[i] = s.last[i] = bones[i].TransformPoint(tip); all += s.length[i];
        }
        s.tail = n > 3 && !first.name.Contains("lock");
        s.round = new float[n]; for (int i = 0; i < n; i++) s.round[i] = (s.now[i] - Skull).magnitude;
        // A fringe is short and keeps its shape, a long tail swings.
        float loose = Mathf.InverseLerp(.12f, .5f, all);
        for (int i = 0; i < n; i++) s.hold[i] = Mathf.Lerp(26, Mathf.Lerp(9, .5f, Mathf.Sqrt((i + .5f) / n)), loose);
        s.bend = Mathf.Lerp(.35f, .62f, loose); s.drag = 3 + strands.Count % 3 * .5f; s.beat = strands.Count * 1.9f;
        if (!s.tail)
        {
            bool bun = first.name.Contains("bun");
            for (int i = 0; i < n; i++) s.hold[i] = bun ? 20 : Mathf.Lerp(17, 6, (i + .5f) / n);
            s.bend = bun ? .17f : first.name.Contains("front") ? .10f : first.name.Contains("long") || first.name.Contains("under") ? .15f : .3f; s.drag = 6.5f;
        }
        strands.Add(s);
        foreach (var b in beside) Grow(b);
    }

    Vector3 Skull => head.position + head.up * .15f;

    void LateUpdate()
    {
        if (Proving) Prove(); else Step();
    }

    /// <summary>One picture of all strands. What the steps of a picture share (the head, the wind, the pulls) is read and worked out once: asking the engine for it at every piece was most of the time.</summary>
    void Step()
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
        Vector3 low = hips.position, spine = chest.position - low, crown = head.position, up_ = head.up, skull = crown + up_ * .09f, middle = crown + up_ * .15f, ahead = transform.forward, front = fighter ? fighter.Front : ahead;          // middle: Skull
        float time = Time.time, long_ = spine.sqrMagnitude, offBack = 1 - Mathf.Exp(-30 * h), offFace = 1 - Mathf.Exp(-60 * h);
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
            for (int i = 0; i < n; i++)
            {
                // A breath of wind that runs down the strand.
                float wind = Mathf.Sin(time * 2.1f - i * .55f + s.beat) * .9f;
                s.air[i] = (s.tail ? Vector3.down * 9.5f - ahead * (1.2f + wind + rush) : ahead * (-.25f * rush - wind * 1.6f) + Vector3.up * (.12f * rush)) * (h * h);        // the cut already hangs
                s.pull[i] = 1 - Mathf.Exp(-s.hold[i] * h);
            }
            for (int step = 0; step < steps; step++)
            {
                var root = top; var turn = holder; var over = holder;          // over: how the piece above stands, at the end
                for (int i = 0; i < n; i++)
                {
                    turn *= s.rest[i];
                    var want = turn * s.axis[i];
                    var p = s.now[i];
                    var next = p + Vector3.ClampMagnitude(p - s.last[i], .12f) * keep + s.air[i];
                    // What the cut, the body and the bend limit move must not become speed, or the hair never comes to rest.
                    var free = next;
                    next = Vector3.Lerp(next, root + want * s.length[i], s.pull[i]);
                    if (!s.tail)
                    {
                        free = Vector3.Lerp(free, next, .16f);                     // part of the pull back to the cut becomes speed: it swings past and settles
                        var off = next - middle; float least = s.round[i] * .97f;
                        if (off.sqrMagnitude < least * least) next = middle + off.normalized * least;
                    }
                    else if (i > 0)
                    {
                        var off = next - skull;
                        if (off.sqrMagnitude < .0144f) next = skull + off.normalized * .12f;
                        // Back and shoulders: outside the trunk, and not in front of it.
                        float up = Mathf.Clamp01(Vector3.Dot(next - low, spine) / long_);
                        off = next - (low + spine * up);
                        if (up < 1) { float in_ = Vector3.Dot(off, front) + .04f; if (in_ > 0) next -= front * (in_ * offBack); }
                        // Never across the face, and never standing up over the head: such a swing is stopped, its speed too.
                        off = next - crown;
                        var stop = Vector3.zero;
                        if (off.y > -.45f) stop -= ahead * Mathf.Max(0, Vector3.Dot(off, ahead) + .06f);
                        stop.y -= Mathf.Max(0, off.y - .1f);
                        stop *= offFace; next += stop; free += stop;
                        off = next - (low + spine * up);
                        if (off.sqrMagnitude < .0169f) next += off.normalized * (.13f - off.magnitude);
                    }
                    if (next.y < .03f) next.y = .03f;
                    var way = Vector3.RotateTowards(want, (next - root).normalized, s.bend, 0);
                    s.last[i] = p + (next - free) + (way - (next - root).normalized) * s.length[i];
                    s.now[i] = root + way * s.length[i];
                    turn = Quaternion.FromToRotation(want, way) * turn;
                    root = s.now[i];
                    // Set against the piece above, which it hangs on: setting it in the world makes the engine work that out again for every piece.
                    if (step == steps - 1) { s.bone[i].localRotation = Quaternion.Inverse(over) * turn; over = turn; }
                }
            }
        }
    }
}
