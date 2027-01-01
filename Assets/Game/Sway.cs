using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

/// <summary>
/// Hair as strands with weight: each piece hangs on the one before it, keeps its length, falls, trails behind fast moves, swings out and settles.
/// Near the head it holds its cut, the tips are almost free. It stays outside head, back and floor.
/// </summary>
[DefaultExecutionOrder(200)]
public partial class Sway : MonoBehaviour
{
    /// <summary>Seconds this picture takes, given by whoever shows the body outside the fight (Exhibit.cs); below 0: the time of the game.</summary>
    public float Own = -1;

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
        public bool rope, fore, calm; public Vector3 top; public bool seen; public float stir;          // stir: of the braid, 0 her head is still .. 1 she moves          // fore: cut to hang over her shoulder down her front          // a thick braid: heavy, it goes mostly with its root; top: where that was in the last picture
        public int depth, first;                      // how many strands it hangs from; where its pieces lie in the lists of the job
    }

    readonly List<Strand> strands = new();
    Transform hips, chest, head; Fighter fighter; Vector3 flown;
    Matrix4x4 before; float down;                      // down: 0 she is up .. 1 she lies, then the long hair only falls
    Cloth robe;                                       // set when she wears a cape: the long hair stays behind it
    Cloth cloak;                                      // the same for the cloak of Cloth.cs; all other rules for her hair are the common ones

    bool silk;                                         // Lielle: long loose hair of many strands, which must move as one head of hair
    bool loosened; float rises;                        // Solenne, and only she: her hair falls calmly while she gets up; rises: 1 while she lies, back to 0 within the second after it
    bool cropped;                                     // short hair (Reinhart)
    bool fine;                                        // her hair has nearly twice the pieces for the same length (Lin with 390 bones)
    const float Finer = 1.75f;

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
        foreach (var t in GetComponentsInChildren<Transform>()) { if (t.name == "Hair_tail_12") fine = true; if (t.name is "Rapier" or "Charm_left_0") silk = true; if (t.name == "Hair_knot0_0") loosened = true; if (t.name == "Greatsword") cropped = true; }
        Collect(hips);
        Gather();
        var cloth = GetComponent<Cloth>(); foreach (var t in GetComponentsInChildren<Transform>()) if (t.name.StartsWith("Cloth_Cape_")) { robe = cloth; break; } else if (t.name.StartsWith("Cloth_Cloak_")) { cloak = cloth; break; }
        before = transform.localToWorldMatrix;
    }

    // What the job works on: the pieces of all strands in one row. The strands that hang on other strands come last, each rank is worked out after the one it hangs from.
    NativeArray<Piece> pieces; NativeArray<Lock> locks; NativeArray<float3> now, last; NativeArray<quaternion> local;
    NativeArray<float3> cape;          // points of the cape, for the long hair that lies on it
    NativeArray<float> seen;          // only for the proof (SwayCheck), which gives it its size: the angle between want and next - root, four steps a piece

    void Gather()
    {
        var of = new Dictionary<Transform, Strand>(); foreach (var s in strands) foreach (var b in s.bone) of[b] = s;
        foreach (var s in strands) s.depth = of.TryGetValue(s.bone[0].parent, out var up) ? up.depth + 1 : 0;          // a strand is made after the one it hangs from
        var ranked = new List<Strand>(); for (int d = 0; ranked.Count < strands.Count; d++) foreach (var s in strands) if (s.depth == d) ranked.Add(s);
        strands.Clear(); strands.AddRange(ranked);
        int all = 0; foreach (var s in strands) { s.first = all; all += s.bone.Length; }
        pieces = new(all, Allocator.Persistent); locks = new(strands.Count, Allocator.Persistent); now = new(all, Allocator.Persistent); last = new(all, Allocator.Persistent); local = new(all, Allocator.Persistent); seen = new(1, Allocator.Persistent);
        for (int k = 0; k < strands.Count; k++)
        {
            var s = strands[k]; locks[k] = new Lock { first = s.first, count = s.bone.Length, bend = s.bend, drag = s.drag, beat = s.beat, tail = s.tail ? 1 : 0, calm = s.calm ? 1 : 0 };
            for (int i = 0; i < s.bone.Length; i++) pieces[s.first + i] = new Piece { rest = s.rest[i], axis = s.axis[i], length = s.length[i], hold = s.hold[i], round = s.round[i] };
        }
    }

    /// <summary>Hands the points of the cape to the job; back comes how many.</summary>
    int Lay(Vector3[] all)
    {
        if (!cape.IsCreated || cape.Length != all.Length) { if (cape.IsCreated) cape.Dispose(); cape = new(all.Length, Allocator.Persistent); }
        for (int i = 0; i < all.Length; i++) cape[i] = all[i];
        return all.Length;
    }

    void OnDestroy() { if (cape.IsCreated) cape.Dispose(); if (pieces.IsCreated) { pieces.Dispose(); locks.Dispose(); now.Dispose(); last.Dispose(); local.Dispose(); seen.Dispose(); } }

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
        // Reinhart's short hair stands by itself: on the springs of a loose lock single tufts stood up like horns in his blows.
        if (cropped) { s.bend = .05f; for (int i = 0; i < n; i++) s.hold[i] = 26; }
        if (loosened && first.name.StartsWith("Hair_lock_long")) { s.bend = .05f; for (int i = 0; i < n; i++) s.hold[i] = 26; }          // Solenne: the breath of wind swung her broad side locks 3 cm forward, past her face
        // Lin's braid: one long thick rope. Loose hair ends in several strands of seven pieces at most.
        s.rope = (first.name == "Hair_tail_0" || first.name.StartsWith("Hair_braid")) && n >= 8;          // Lin's one braid, or the healer's two
        // Down her back it whipped about by itself, even over her head (owner, 30 December 2026): it is damped and held enough to hang while she stands. So damped it stood stiff while she moved (owner, 31 December 2026: "braid not moving with move"),
        // so while her head moves it lets go (Step: stir), only no longer in its hold. It then swung too much (owner, 31 December 2026: "braid swing too much"): now it stays damped
        // and held while it trails, weighs more, bends less and cannot be flung. Capped and damped too hard it streamed out as a straight rod in the run, so it keeps some swing and goes with most of her head (31 December 2026).
        if (s.rope) { s.bend = .32f; s.drag = 16; for (int i = 0; i < n; i++) s.hold[i] = Mathf.Max(s.hold[i], 6); }
        if (s.rope) s.fore = Vector3.Dot(s.now[n - 1] - chest.position, transform.forward) > .03f;
        if (s.fore) { s.bend = .18f; for (int i = 0; i < n; i++) s.hold[i] *= 2.5f; }          // what lies on her chest keeps its place more than what hangs free behind
        // Lielle's long strands each swung by themselves and flew out like ropes in her attacks: damped more, held more and all with one breath, they stay together.
        if (silk && s.tail && !s.rope) { s.calm = true; s.drag = 9; s.bend = .34f; s.beat = 0; for (int i = 0; i < n; i++) s.hold[i] = Mathf.Max(s.hold[i], 5); }
        // What a strand may bend as a whole stays the same: each of more pieces gives less, and holds its place a little more.
        if (fine) { s.bend /= Finer; for (int i = 0; i < n; i++) s.hold[i] *= 1.3f; }
        strands.Add(s);
        foreach (var b in beside) Grow(b);
    }

    Vector3 Skull => head.position + head.up * .15f;

    void LateUpdate()
    {
        if (Proving && !robe && !cloak && down <= 0 && !(fighter && fighter.Lying)) Prove(); else Step();          // the old code never knew a cape, nor hair that lies on the floor
    }

    /// <summary>One picture of all strands: what the engine must tell (head, trunk, where each strand hangs) is read here, the sums run in a job that Burst compiles, the turns of the pieces are written back here.</summary>
    void Step()
    {
        float dt = Mathf.Min(Own < 0 ? Time.deltaTime : Own, 1 / 30f);
        if (dt <= 0 || strands.Count == 0) return;
        var carry = transform.localToWorldMatrix * before.inverse;
        // Most of a dash is left behind, so the hair streams. When she flips to the other side it goes along, or it would end up in front of the face.
        float along = Vector3.Dot(before.GetColumn(2), transform.forward) < 0 ? 1 : .62f;
        // Running, the air pulls it back.
        float rush = Mathf.Min(Mathf.Abs(transform.position.x - before.m03) / dt, 7) * (robe ? 1.6f : 4.5f);          // a walk does not make hair stream
        before = transform.localToWorldMatrix;
        int steps = Mathf.CeilToInt(dt * 120 - .01f); var up = fighter ? fighter.Raised : Vector3.zero; if (up != flown) { Unity.Mathematics.float3 by = (up - flown) * Fighter.Flies; flown = up; for (int j = 0; j < now.Length; j++) { now[j] += by; last[j] += by; } }          // the angel in the air: as in Cloth.cs
        Vector3 low = hips.position, crown = head.position, above = head.up, ahead = transform.forward, front = fighter ? fighter.Front : ahead, spine = chest.position - low;
        // The healer: by the way her chest faces, not by the enemy (she turns her back to him when she hurries), and nothing of that once she lies.
        float lies = 0; int panes = 0;
        if (robe)
        {
            lies = Mathf.InverseLerp(.75f, .35f, spine.normalized.y); var flat = Vector3.ProjectOnPlane(front, Vector3.up); if (flat.sqrMagnitude > .04f && lies <= 0) ahead = flat.normalized;
            if (robe.Cape is { } all) panes = Lay(all);
        }
        else { down = Mathf.MoveTowards(down, fighter && fighter.Lying ? Mathf.InverseLerp(.75f, .35f, spine.normalized.y) : 0, dt * 5); lies = down; if (cloak && lies <= 0 && cloak.Cape is { } all) panes = Lay(all); }
        if (!cape.IsCreated) cape = new(1, Allocator.Persistent);
        var job = new Mane
        {
            pieces = pieces, locks = locks, now = now, last = last, local = local, seen = seen, noting = Proving ? 1 : 0, carry = carry, along = along, rush = rush, steps = steps, h = dt / steps, time = Own < 0 ? Time.time : Time.unscaledTime,
            low = low, spine = spine, crown = crown, skull = crown + above * .09f, middle = crown + above * .15f, ahead = ahead, front = front, cape = cape, panes = panes, robed = loosened && rises <= 0 && !(fighter && fighter.RobeTumbling) ? 2 : robe ? 1 : 0, still = 1 - lies, flat = robe ? 0 : lies,          // middle: Skull
        };
        rises = loosened && fighter && fighter.Lying ? 1 : Mathf.MoveTowards(rises, 0, dt);
        for (int k = 0, end; k < strands.Count; k = end)          // one rank at a time: a strand hangs where the one above it has just been turned to
        {
            for (end = k; end < strands.Count && strands[end].depth == strands[k].depth; end++)
            {
                var s = strands[end]; var l = locks[end]; if (s.rope) { float speed = s.seen ? (s.bone[0].position - s.top).magnitude / dt : 0; s.stir = Mathf.Max(Mathf.MoveTowards(s.stir, 0, dt * 1.2f), Mathf.InverseLerp(.25f, 1.4f, speed)); l.drag = Mathf.Lerp(s.drag, 18, s.stir); l.stir = s.stir; } if (loosened && s.tail && !s.rope) { l.calm = rises > 0 ? 1 : 0; l.drag = Mathf.Lerp(s.drag, 6, rises * 3); l.bend = Mathf.Lerp(s.bend, .3f, rises * 3); } l.top = s.bone[0].position; l.rope = s.rope ? 1 : 0; l.fore = s.fore ? 1 : 0; l.gone = s.seen ? l.top - (float3)s.top : float3.zero; s.top = s.bone[0].position; s.seen = true; l.holder = s.bone[0].parent.rotation; locks[end] = l;
                for (int i = 0; i < s.bone.Length; i++) { now[s.first + i] = s.now[i]; last[s.first + i] = s.last[i]; }
            }
            job.from = k; job.to = end; job.Run();
            for (; k < end; k++)
            {
                var s = strands[k];
                for (int i = 0; i < s.bone.Length; i++) { s.now[i] = now[s.first + i]; s.last[i] = last[s.first + i]; if (steps > 0) s.bone[i].localRotation = local[s.first + i]; }          // too short a picture for a step: they stand as they are
            }
        }
    }

    struct Piece { public quaternion rest; public float3 axis; public float length, hold, round; }
    struct Lock { public int first, count, tail, rope, fore, calm; public float bend, drag, beat, stir; public float3 top, gone; public quaternion holder; }

    [BurstCompile(CompileSynchronously = true)]
    struct Mane : IJob
    {
        [ReadOnly] public NativeArray<Piece> pieces; [ReadOnly] public NativeArray<Lock> locks; public NativeArray<float3> now, last; public NativeArray<quaternion> local; public NativeArray<float> seen;
        public int noting, panes, robed; public float still, flat; [ReadOnly] public NativeArray<float3> cape;          // robed: she wears a wide robe, 2: Solenne, whose curls came through her skirt when they swung back to her after a blow; panes: so many points of her cape; still: 0 when she lies; flat: 1 when she lies without a cape
        public float4x4 carry; public float along, rush, h, time; public int steps, from, to;
        public float3 low, spine, crown, skull, middle, ahead, front;

        public void Execute()
        {
            float long_ = math.lengthsq(spine), offBack = 1 - math.exp((robed == 2 ? -120 : -30) * h), offFace = (1 - math.exp(-60 * h)) * still, offCape = 1 - math.exp(-40 * h);
            for (int l = from; l < to; l++)
            {
                var s = locks[l]; bool tail = s.tail != 0; int end = s.first + s.count;
                float with = math.saturate(s.calm != 0 ? math.max(along, .9f) : tail ? along : math.max(along, .84f));
                for (int j = s.first; j < end; j++)
                {
                    // The braid goes with most of every move of her head, down as well as along, or it is left standing over it. In a turn it goes with her, as all hair does.
                    if (s.rope != 0 && along < 1) { var goes = s.gone * .9f; now[j] += goes; last[j] += goes; continue; }
                    now[j] = math.lerp(now[j], math.transform(carry, now[j]), with);
                    last[j] = math.lerp(last[j], math.transform(carry, last[j]), with);
                }
                float keep = math.exp(-s.drag * h), loose = tail ? flat : 0;          // loose: lying, the long hair forgets its cut and its place behind her, it drops to the floor and stays there
                for (int step = 0; step < steps; step++)
                {
                    var root = s.top; var turn = s.holder; var over = s.holder;          // over: how the piece above stands, at the end
                    for (int j = s.first, i = 0; j < end; j++, i++)
                    {
                        var piece = pieces[j];
                        turn = math.mul(turn, piece.rest);
                        var want = math.mul(turn, piece.axis);
                        var p = now[j];
                        // A breath of wind that runs down the strand.
                        float wind = math.sin(time * 2.1f - i * .55f + s.beat) * .9f;
                        var air = s.rope != 0 ? new float3(0, -22f, 0) - ahead * (((s.fore != 0 ? 0 : .3f) + wind * .12f + rush * (s.fore != 0 ? .2f : 1f)) * still) : tail ? new float3(0, -9.5f, 0) - ahead * ((1.2f + wind + rush * (s.calm != 0 ? .35f : 1)) * still) : ahead * (-.25f * rush - wind * 1.6f) + new float3(0, .12f * rush, 0);        // the cut already hangs
                        var next = p + Clamped(p - last[j], s.rope != 0 ? .009f : s.calm != 0 ? .05f : .12f) * keep + air * (h * h);
                        // What the cut, the body and the bend limit move must not become speed, or the hair never comes to rest.
                        var free = next;
                        next = math.lerp(next, root + want * piece.length, math.saturate(1 - math.exp(-piece.hold * (1 - .95f * loose) * h)));
                        if (!tail)
                        {
                            free = math.lerp(free, next, .16f);                     // part of the pull back to the cut becomes speed: it swings past and settles
                            var off = next - middle; float least = piece.round * .97f;
                            if (math.lengthsq(off) < least * least) next = middle + Unit(off) * least;
                        }
                        else if (i > 0)
                        {
                            var off = next - skull;
                            if (math.lengthsq(off) < .0144f) next = skull + Unit(off) * .12f;
                            // Back and shoulders: outside the trunk, and not in front of it.
                            float up = math.saturate(math.dot(next - low, spine) / long_);
                            off = next - (low + spine * up);
                            if (s.fore != 0)
                            {
                                // Down her front: its lower part stays outside the chest and belly.
                                float out_ = math.dot(off, front) - .115f; if (i * 4 >= s.count && up < 1 && out_ < 0) { var push = front * (-out_ * offFace); next += push; free += push; }
                            }
                            else if (up < 1) { float in_ = math.dot(off, front) + (robed != 0 ? math.lerp(.21f, .12f, up) : .04f); if (in_ > 0) next -= front * (in_ * offBack * (1 - flat)); }
                            if (panes > 0) next = Behind(next, offCape);
                            // Never across the face, and never standing up over the head: such a swing is stopped, its speed too.
                            off = next - crown;
                            var stop = float3.zero;
                            if (off.y > -.45f && (s.fore == 0 || i < 3)) stop -= ahead * math.max(0, math.dot(off, ahead) + .06f);
                            stop.y -= math.max(0, off.y - (s.rope != 0 ? .05f : .1f));
                            stop *= offFace; next += stop; free += stop;
                            off = next - (low + spine * up);
                            if (math.lengthsq(off) < .0169f) next += (s.fore != 0 && i * 4 >= s.count ? front : Unit(off)) * (.13f - math.length(off));          // a braid on her chest is never put out at her back
                        }
                        if (next.y < .03f) { next.y = .03f; if (loose > 0) { var stays = (p - next) * (loose * .5f); stays.y = 0; next += stays; } }          // the floor holds it
                        var towards = Unit(next - root);
                        var way = Towards(want, towards, s.bend + .9f * loose);
                        if (noting != 0) seen[j * 4 + step] = math.atan2(math.length(math.cross(Unit(want), towards)), math.dot(Unit(want), towards));          // written for the proof only
                        last[j] = p + (next - free) + (way - towards) * piece.length;
                        now[j] = root + way * piece.length;
                        turn = math.mul(Between(want, way), turn);
                        root = now[j];
                        // Set against the piece above, which it hangs on: setting it in the world makes the engine work that out again for every piece.
                        if (step == steps - 1) { local[j] = math.normalize(math.mul(math.conjugate(over), turn)); over = turn; }
                    }
                }
            }
        }

        /// <summary>Behind the cape, wherever that hangs now.</summary>
        float3 Behind(float3 p, float offCape)
        {
            float back = float.PositiveInfinity;
            for (int k = 0; k < panes; k++) { var rel = cape[k] - p; float deep = math.dot(rel, front); if (math.lengthsq(rel - front * deep) < .0144f && deep < back) back = deep; }
            float over = .045f - back; return over > 0 && over < .22f ? p - front * (over * offCape) : p;
        }

        // The engine's own functions of the same name, as far as they are used here.
        static float3 Unit(float3 v) { float m = math.length(v); return m > 1e-5f ? v / m : float3.zero; }
        static float3 Clamped(float3 v, float most) { float m = math.lengthsq(v); return m > most * most ? v / math.sqrt(m) * most : v; }
        /// <summary>want, turned towards the way to (length 1) by at most so many radians; its length stays. Like the engine's, it leaves want as it is when the two are nearly the same way,
        /// under about 4.5 thousandths of a radian, and takes the side to turn to from want alone when they are nearly opposite: another side there put a strand up to 13.6 mm off.</summary>
        internal static float3 Towards(float3 want, float3 to, float most)
        {
            float length = math.length(want); if (length <= 1e-5f || math.lengthsq(to) <= 1e-10f) return want;
            float3 a = want / length; float same = math.dot(a, to); if (same > 1 - 1e-5f) return want;
            if (same < -1 + 1e-5f) return math.mul(quaternion.AxisAngle(Aside(a), math.min(most, math.PI)), a) * length;          // nearly opposite: the engine takes the side from want alone
            float3 side = math.cross(a, to); float sine = math.length(side), angle = math.atan2(sine, same);
            if (angle <= most) return to * length;
            side = sine > 1e-6f ? side / sine : Unit(math.cross(a, math.abs(a.y) < .9f ? new float3(0, 1, 0) : new float3(1, 0, 0)));
            return math.mul(quaternion.AxisAngle(side, most), a) * length;
        }
        /// <summary>A way at right angles to n (length 1), the one the engine picks.</summary>
        static float3 Aside(float3 n) => math.abs(n.z) > .70710678f ? new float3(0, -n.z, n.y) / math.sqrt(n.y * n.y + n.z * n.z) : new float3(-n.y, n.x, 0) / math.sqrt(n.x * n.x + n.y * n.y);
        /// <summary>The shortest turn that brings the way a onto the way b.</summary>
        internal static quaternion Between(float3 a, float3 b)
        {
            a = Unit(a); b = Unit(b); float w = 1 + math.dot(a, b); float3 side = math.cross(a, b);
            if (w < 1e-6f) return quaternion.AxisAngle(Unit(math.cross(a, math.abs(a.y) < .9f ? new float3(0, 1, 0) : new float3(1, 0, 0))), math.PI);
            return math.normalize(new quaternion(side.x, side.y, side.z, w));
        }
    }
}
