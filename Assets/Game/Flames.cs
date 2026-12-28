using System.Collections.Generic;
using UnityEngine;

/// <summary>Fire that lives on her fists and feet, as much as her stacks of Rising Flame give (Lit): nothing without them, from the first one on clear flames on fists and feet, with a third of them the full old size and burning steps, with all of them larger and livelier still. Every limb remembers where it was a moment ago; the old places rise like hot air. So a still fist carries a small flame, a fast one draws a tongue of fire behind it, and quick steps leave burning spots on the floor.</summary>
public class Flames : MonoBehaviour
{
    class Limb { public Transform bone, joint; public float heat, reach, size = 1, free = 1; public readonly List<(Vector3 at, float age)> way = new(); public Mesh mesh; public float own, pull; }          // pull: 0..1 drawn long by a dive or a dash; size: of the limb against the first build; free: 0 it strikes, then its fire is that of the blow

    static readonly Unity.Profiling.ProfilerMarker Shaping = new("Flame shapes");          // for the "where" list of the performance check
    const float Life = .30f; const int Fine = 3;
    /// <summary>How much of the body's own way the flames go along with: a dash alone does not pull them long, a dive does.</summary>
    public float Drag = .72f;
    /// <summary>0 no stacks .. 1 all of them. Full: a skill is playing, the limb that strikes burns fully whatever the stacks are.</summary>
    public float Lit = 1; public bool Full; const float Third = 1 / 3f, Paces = .24f;          // Paces: from here on her steps burn
    /// <summary>The fire belongs to the stacks alone, whatever the body does. Part: of a hero who does not lead, so that the picture stays readable.</summary>
    public bool Ruled; public float Part = 1; float more_ = 1;          // more_: over the old size
    /// <summary>How hot a resting limb is with so many stacks: .68 was the most before the fire followed them.</summary>
    static float Grown(float lit) => Mathf.Min(1, lit * 24) * (lit < Third ? Mathf.Lerp(.27f, .68f, lit / Third) : Mathf.Lerp(.68f, .88f, (lit - Third) / (1 - Third)));
    /// <summary>For the checks: how hot the hotter limb of a pair is (0 fists, 2 feet); burning steps so far.</summary>
    public float Heat(int pair) => Mathf.Max(limbs[pair].heat, limbs[pair + 1].heat); public int Steps { get; private set; }
    /// <summary>For the checks: how strongly a foot burns that does not strike.</summary>
    public float Tread { get; private set; }
    readonly List<Limb> limbs = new(); Vector3 step, before; bool left; Transform head, striker;          // striker: the limb that hits now, or null
    readonly List<Vector3> v = new(), way = new(); readonly List<Vector2> uv = new(), more = new(); readonly List<int> tri = new(); readonly List<float> old = new();

    public void Wake(Animator body)
    {
        void Add(HumanBodyBones b, HumanBodyBones from, float reach) { var m = new Mesh(); m.MarkDynamic(); limbs.Add(new Limb { bone = body.GetBoneTransform(b), joint = body.GetBoneTransform(from), reach = reach, mesh = m, own = limbs.Count * 13.7f }); }
        Add(HumanBodyBones.LeftHand, HumanBodyBones.LeftLowerArm, .05f); Add(HumanBodyBones.RightHand, HumanBodyBones.RightLowerArm, .05f); Add(HumanBodyBones.LeftFoot, HumanBodyBones.LeftLowerLeg, .03f); Add(HumanBodyBones.RightFoot, HumanBodyBones.RightLowerLeg, .03f);
        head = body.GetBoneTransform(HumanBodyBones.Head); step = before = transform.position;
    }

    /// <summary>After the pose of this picture is final. striking: the limb that hits, or null; fists: how strongly the fists burn; feet: the same for the feet; steps: quick steps burn the floor.</summary>
    public void Show(Transform striking, float fists, float feet, bool steps, Color tone)
    {
        float hands = Mathf.Pow(Lit, .75f); if (Ruled) { float g = Grown(Lit) * Part; fists = fists > 0 ? g : 0; feet = feet > 0 ? g * Mathf.Lerp(1.2f, .9f, Lit / Third) : 0; more_ = 1 + .18f * Mathf.InverseLerp(Third, 1, Lit); } else more_ = 1; Tread = feet; steps &= Lit >= Paces; striker = striking;
        float dt = Time.deltaTime, near = 1 - FollowCam.Closeup; var drag = (transform.position - before) * Drag;
        for (int i = 0; i < limbs.Count; i++)
        {
            var l = limbs[i]; float want = l.bone == striking || l.joint == striking ? Full ? 1 : Mathf.Max(hands, i < 2 ? fists : feet) : i < 2 ? fists : feet; l.heat = Mathf.MoveTowards(l.heat, want * near, dt * (want > l.heat ? 9 : 3.5f)); l.free = Mathf.MoveTowards(l.free, l.bone == striking || l.joint == striking ? 0 : 1, dt * 7); l.size = (l.bone.position - l.joint.position).magnitude / (i < 2 ? Arm : Shin); float life = Lasts(l);
            var at = l.bone.position + (l.bone.position - l.joint.position).normalized * l.reach;
            float burn = Mathf.Lerp(dt, Mathf.Max(dt, Blaze.Real) * 1.6f, l.pull);          // a long one burns out quickly, also in slow motion
            for (int k = l.way.Count - 1; k >= 0; k--) { var (p, age) = l.way[k]; age += burn; if (age > life) l.way.RemoveAt(k); else l.way[k] = (p + drag + Vector3.up * burn * (.55f + 1.1f * age / Life), age); }
            if (dt > 0) l.way.Insert(0, (at, 0));
            if (l.heat > .03f && l.way.Count > 2) using (Shaping.Auto()) Draw(l, tone); else l.pull = 0;
        }
        before = transform.position; var far = transform.position - step; far.y = 0;
        if (far.magnitude > (steps ? .42f : .9f))
        {
            left = !left; if (steps && near > .9f) { Steps++; Fx.Track(transform.position - far * .25f + Vector3.Cross(far.normalized, Vector3.up) * (left ? .09f : -.09f), (feet > .5f ? 1 : .7f) * Mathf.Lerp(.75f, 1, Mathf.InverseLerp(Paces, .6f, Lit)), tone, -far); }
            step = transform.position;
        }
    }

    /// <summary>Lower arm and lower leg of the build for which the fire was drawn first, metres.</summary>
    const float Arm = .171f, Shin = .252f;
    float Over(Limb l) => Mathf.Lerp(1, more_ * Mathf.Clamp(l.size, .8f, 1.4f), l.free);
    /// <summary>Seconds a flame lives: a larger one also stands higher.</summary>
    float Lasts(Limb l) => Life * (.45f + .55f * l.heat) * Mathf.Sqrt(Over(l));

    void Draw(Limb l, Color tone)
    {
        // A smooth line through the old places.
        way.Clear(); old.Clear(); int n = l.way.Count; float life = Lasts(l);
        for (int i = 0; i < n - 1; i++)
        {
            Vector3 a = l.way[Mathf.Max(0, i - 1)].at, b = l.way[i].at, c = l.way[i + 1].at, d = l.way[Mathf.Min(n - 1, i + 2)].at;
            for (int k = 0; k < Fine; k++) { float t = k / (float)Fine; way.Add(.5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t)); old.Add(Mathf.Lerp(l.way[i].age, l.way[i + 1].age, t) / life); }
        }
        v.Clear(); uv.Clear(); more.Clear(); tri.Clear(); float gone = 0; var eye = FollowCam.Near; Vector3 side = Vector3.right; float wide = Mathf.Lerp(.045f, .105f, l.heat) * Mathf.Lerp(.55f, 1, l.heat * 5) * Over(l);
        // Drawn long, it is no log: it winds, gets thin and torn, counted by its length. Where the limb hung still before, many old places lie on one spot, and counted by them the end would be cut off.
        float all = 0; for (int i = 1; i < way.Count; i++) all += (way[i] - way[i - 1]).magnitude; float pull = l.pull = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.55f, 1.2f, all));
        if (pull > 0)
        {
            var off = Vector3.Cross(way[0] - way[^1], eye).normalized; float run = 0, time = Time.time * 8; var last = way[0];
            for (int i = 0; i < way.Count; i++) { run += (way[i] - last).magnitude; last = way[i]; float u = run / all; way[i] += off * (pull * Mathf.Min(all, 1.8f) * u * (.13f * Mathf.Sin(l.own + u * 5.5f - time) + .05f * Mathf.Sin(l.own * 2.3f + u * 12 - time * 1.7f))); }
            all = 0; for (int i = 1; i < way.Count; i++) all += (way[i] - way[i - 1]).magnitude;
        }
        // Over the old size it is livelier: the tongue bends to and fro, more towards its tip.
        float wild = (more_ - 1) * 2 * l.free * (1 - pull); if (wild > .01f) { var aside = Vector3.Cross(Vector3.up, eye).normalized; float time = Time.time * 7; for (int i = 1; i < way.Count; i++) { float u = i / (way.Count - 1f); way[i] += aside * (wild * u * (.10f * Mathf.Sin(l.own - time + u * 4) + .05f * Mathf.Sin(l.own * 1.7f - time * 1.9f + u * 7))); } }
        if (Ruled) { Lick(l); return; }          // Lin's are threads; all others as before
        // A round head in front of the limb.
        var first = way.Count > 1 ? way[0] - way[1] : Vector3.down; way.Insert(0, way[0] + (first.sqrMagnitude > 1e-6f ? first.normalized : Vector3.down) * wide * .7f); old.Insert(0, 0); all += wide * .7f;
        for (int i = 0; i < way.Count; i++)
        {
            var go = way[Mathf.Min(way.Count - 1, i + 1)] - way[Mathf.Max(0, i - 1)]; var s = Vector3.Cross(go, eye); if (s.sqrMagnitude > 1e-7f) { s = s.normalized; if (i > 0 && Vector3.Dot(s, side) < 0) s = -s; side = s; }
            if (i > 0) gone += (way[i] - way[i - 1]).magnitude;
            float t = i / (way.Count - 1f), u = Mathf.Clamp01(gone / Mathf.Max(all, .001f)), w = wide * (i == 0 ? .35f : 1) * (1 + .35f * Mathf.Sin(Mathf.Min(1, t * 1.6f) * Mathf.PI)); w = Mathf.Lerp(w, wide * (i == 0 ? .35f : .90f) * Mathf.Pow(1 - u, .7f), pull); t = Mathf.Lerp(t, Mathf.Pow(u, .75f), pull);
            for (int k = 0; k < 3; k++) { v.Add(way[i] + side * (w * (k - 1)) + eye * (k == 1 ? .05f : 0)); uv.Add(new Vector2(Mathf.Max(t, old[i]), k * .5f)); more.Add(new Vector2(gone, 0)); }
            if (i > 0) { int q = i * 3; tri.AddRange(new[] { q - 3, q, q - 2, q - 2, q, q + 1, q - 2, q + 1, q - 1, q - 1, q + 1, q + 2 }); }
        }
        l.mesh.Clear(); l.mesh.SetVertices(v); l.mesh.SetUVs(0, uv); l.mesh.SetUVs(1, more); l.mesh.SetTriangles(tri, 0); l.mesh.bounds = new Bounds(transform.position, Vector3.one * 8);
        Fx.Tongue(l.mesh, l.heat, l.own, tone);
    }

    const int Few = 8; static readonly float[] wide = new float[Few];

    /// <summary>Lin's fire on a fist or foot: a few full, soft tongues, made like the body of her dragon, that lean away from her head and, on the limb that strikes, back to her, and a soft band along the way the limb has just come. More, taller and hotter with her stacks. Never a patch, never over her face. All of it goes into the one mesh of Threads.</summary>
    void Lick(Limb l)
    {
        if (!Threads.Wake()) return;
        var near = FollowCam.Near; var at = l.bone.position + (l.bone.position - l.joint.position).normalized * l.reach; float h = l.heat, size = Over(l), time = Time.time;
        // Away from the head as it is seen; close to the face the tongues are lower, go up and back, and never cross it.
        float tallness = transform.lossyScale.y, keep = .17f * tallness; var face = head ? head.position + (Vector3.up * .08f + transform.forward * .04f) * tallness : at + Vector3.up * 9;
        var off = at - face; off -= near * Vector3.Dot(off, near); float close = Mathf.InverseLerp(.50f, .22f, off.magnitude);
        var lean = Vector3.up * (.9f - .4f * close) + off.normalized * (.55f + .6f * close); lean -= transform.forward * (l.bone == striker || l.joint == striker ? .7f : .6f * close); lean = lean.normalized;
        // A fist in front of the face: its fire starts at the edge of the face. Where up and back would lead over it, straight away from it.
        var out_ = off.sqrMagnitude > 1e-6f ? off.normalized : Vector3.up; var from = off.magnitude < keep ? at + out_ * (keep - off.magnitude) : at;
        if (Threads.Room(from, lean, face, keep) < .25f * size) lean = (out_ + Vector3.up * .8f).normalized;
        var aside = Vector3.Cross(lean, near).normalized;

        // Along the way it has come, short; drawn long in a dive it stays longer, but thin. It ends before the face: a fist that comes back to the guard leaves no line across it.
        float most = Mathf.Lerp((.11f + .20f * h) * size, .9f, l.pull), run = 0; int used = 1; for (; used < way.Count; used++) { var step_ = way[used] - way[used - 1]; float free = Threads.Room(way[used - 1], step_.normalized, face, keep); if (free < step_.magnitude) { run += free; most = Mathf.Min(most, run); break; } run += step_.magnitude; if (run >= most) break; }
        float all = Mathf.Min(run, most);
        if (all > .06f)
        {
            float gone_ = 0; int j = 1;
            for (int k = 0; k < Few; k++)
            {
                float want = all * k / (Few - 1f); while (j < way.Count - 1 && gone_ + (way[j] - way[j - 1]).magnitude < want) { gone_ += (way[j] - way[j - 1]).magnitude; j++; }
                float part = (way[j] - way[j - 1]).magnitude; Blaze.P[k] = Vector3.Lerp(way[j - 1], way[j], part > 1e-5f ? (want - gone_) / part : 0); float s_ = k / (Few - 1f); wide[k] = Mathf.Sqrt(Mathf.Clamp01(s_ * 5 + .10f)) * Mathf.Sqrt(1 - s_ * s_ * .96f) * (1 - .35f * s_);
            }
            Threads.Layer = 0; Threads.Lay(Few, (.092f + .050f * h) * size, wide, near, 0, .30f + .35f * h, l.own, .20f * (1 - h), speed: 1.2f);
        }

        // The round body of the flame, behind the limb, so that the fist itself stays seen.
        for (int k = 0; k < 6; k++) { float s = k / 5f; Blaze.P[k] = from - near * (.05f * size) + lean * ((-.045f + (.12f + .05f * h) * s) * size) + aside * (.012f * size * s * Mathf.Sin(time * 5 + l.own + s * 3)); wide[k] = Mathf.Sqrt(Mathf.Max(0, 1 - (s * 2 - 1) * (s * 2 - 1) * .98f)) * (1 - .30f * s); }
        Threads.Layer = 0; Threads.Lay(6, (.125f + .070f * h) * size, wide, near, 0, .22f + .30f * h, l.own + 5, .16f * (1 - h), speed: .5f);

        // Tongues, each in its own time: full at the root, they rise from the limb in a slow bow, curl at the round tip and melt away.
        int tongues = 2 + (h > .40f ? 1 : 0) + (h > .75f ? 1 : 0);
        for (int i = 0; i < tongues; i++)
        {
            float go = time * (1.55f + .22f * i) + l.own + i * .37f, f = go - Mathf.Floor(go), place = Mathf.Sin((Mathf.Floor(go) % 89) * 12.9898f + l.own + i * 4.1f), swell = Mathf.SmoothStep(0, 1, f * 3.2f) * (1 - .30f * f);
            float big = i == 0 ? 1.25f : .82f, tall = (.085f + .125f * h) * big * size * swell * (1 - .35f * close); var p = from + aside * (.045f * size * place) + lean * (.005f + .06f * f * f * size); tall = Mathf.Min(tall, Threads.Room(p, lean, face, keep)); if (tall < .02f) continue;
            for (int k = 0; k < Few; k++)
            {
                float s = k / (Few - 1f); Blaze.P[k] = p + lean * (tall * s * (1 - .12f * s)) + aside * (tall * (.42f * place * s * s + .12f * s * Mathf.Sin(s * 3.4f - time * 6 + i * 2 + l.own)));
                wide[k] = Mathf.Sqrt(Mathf.Clamp01(s * 5 + .10f)) * Mathf.Sqrt(1 - s * s * .96f) * (1 - .30f * s) * 1.18f;
            }
            Threads.Layer = 1 + i % 2; Threads.Lay(Few, (.108f + .052f * h) * big * size * Mathf.Sqrt(swell), wide, near, 0, .26f + .42f * h - .22f * f, l.own + i * 9.1f, .90f * f * f * f, speed: .7f);
        }
        Threads.Layer = 0;
    }

    void OnDestroy() { foreach (var l in limbs) Destroy(l.mesh); }
}
