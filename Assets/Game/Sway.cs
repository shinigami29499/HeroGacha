using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Hair as strands with weight: each piece hangs on the one before it, keeps its length, falls, trails behind fast moves, swings out and settles.
/// Near the head it holds its cut, the tips are almost free. It stays outside head, back and floor.
/// </summary>
[DefaultExecutionOrder(200)]
public class Sway : MonoBehaviour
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
    }

    readonly List<Strand> strands = new();
    Transform hips, chest, head; Fighter fighter;
    Matrix4x4 before;
    Cloth robe;                                       // set when she wears a cape: the long hair stays behind it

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
        var cloth = GetComponent<Cloth>(); foreach (var t in GetComponentsInChildren<Transform>()) if (t.name.StartsWith("Cloth_Cape_")) { robe = cloth; break; }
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
        var s = new Strand { bone = bones.ToArray(), rest = new Quaternion[n], axis = new Vector3[n], length = new float[n], hold = new float[n], now = new Vector3[n], last = new Vector3[n] };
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

    /// <summary>Behind the cape, wherever that hangs now.</summary>
    static Vector3 Behind(Vector3 p, Vector3[] cape, Vector3 front, float h)
    {
        float back = float.PositiveInfinity;
        foreach (var c in cape) { var rel = c - p; float deep = Vector3.Dot(rel, front); if ((rel - front * deep).sqrMagnitude < .0144f && deep < back) back = deep; }
        float over = .045f - back;
        return over > 0 && over < .22f ? p - front * (over * (1 - Mathf.Exp(-40 * h))) : p;
    }

    void LateUpdate()
    {
        float dt = Mathf.Min(Time.deltaTime, 1 / 30f);
        if (dt <= 0) return;
        var carry = transform.localToWorldMatrix * before.inverse;
        // Most of a dash is left behind, so the hair streams. When she flips to the other side it goes along, or it would end up in front of the face.
        float along = Vector3.Dot(before.GetColumn(2), transform.forward) < 0 ? 1 : .62f;
        // Running, the air pulls it back.
        float rush = Mathf.Min(Mathf.Abs(transform.position.x - before.m03) / dt, 7) * (robe ? 1.6f : 4.5f);          // a walk does not make hair stream
        before = transform.localToWorldMatrix;
        int steps = Mathf.CeilToInt(dt * 120 - .01f); float h = dt / steps;
        Vector3 low = hips.position, spine = chest.position - low, skull = head.position + head.up * .09f, ahead = transform.forward, front = fighter ? fighter.Front : ahead;
        // The healer: by the way her chest faces, not by the enemy (she turns her back to him when she hurries), and nothing of that once she lies.
        float lies = 0; var cape = robe ? robe.Cape : null;
        if (robe)
        {
            lies = Mathf.InverseLerp(.75f, .35f, spine.normalized.y);
            var flat = Vector3.ProjectOnPlane(front, Vector3.up); if (flat.sqrMagnitude > .04f && lies <= 0) ahead = flat.normalized;
        }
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
                    var air = s.tail ? Vector3.down * 9.5f - ahead * ((1.2f + wind + rush) * (1 - lies)) : ahead * (-.25f * rush - wind * 1.6f) + Vector3.up * (.12f * rush);        // the cut already hangs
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
                        if (up < 1) { float over = Vector3.Dot(off, front) + (robe ? Mathf.Lerp(.21f, .12f, up) : .04f); if (over > 0) next -= front * (over * (1 - Mathf.Exp(-30 * h))); }
                        if (cape != null) next = Behind(next, cape, front, h);
                        // Never across the face, and never standing up over the head: such a swing is stopped, its speed too.
                        off = next - head.position;
                        var stop = Vector3.zero;
                        if (off.y > -.45f) stop -= ahead * Mathf.Max(0, Vector3.Dot(off, ahead) + .06f);
                        stop.y -= Mathf.Max(0, off.y - .1f);
                        stop *= (1 - Mathf.Exp(-60 * h)) * (1 - lies); next += stop; free += stop;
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
