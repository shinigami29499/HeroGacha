using System.Collections.Generic;
using UnityEngine;

/// <summary>Fire that lives on her fists and feet, as much as her stacks of Rising Flame give (Lit): nothing without them, from the first one on clear flames on fists and feet, with a third of them the full old size and burning steps, with all of them larger and livelier still. Every limb remembers where it was a moment ago; the old places rise like hot air. So a still fist carries a small flame, a fast one draws a tongue of fire behind it, and quick steps leave burning spots on the floor.</summary>
public class Flames : MonoBehaviour
{
    class Limb { public Transform bone, joint; public float heat, reach, size = 1, free = 1; public readonly List<(Vector3 at, float age)> way = new(); public Mesh mesh; public float own, pull; }          // pull: 0..1 drawn long by a dive or a dash; size: of the limb against the first build; free: 0 it strikes, then its fire is that of the blow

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
    readonly List<Limb> limbs = new(); Vector3 step, before; bool left;
    readonly List<Vector3> v = new(), way = new(); readonly List<Vector2> uv = new(), more = new(); readonly List<int> tri = new(); readonly List<float> old = new();

    public void Wake(Animator body)
    {
        void Add(HumanBodyBones b, HumanBodyBones from, float reach) { var m = new Mesh(); m.MarkDynamic(); limbs.Add(new Limb { bone = body.GetBoneTransform(b), joint = body.GetBoneTransform(from), reach = reach, mesh = m, own = limbs.Count * 13.7f }); }
        Add(HumanBodyBones.LeftHand, HumanBodyBones.LeftLowerArm, .05f); Add(HumanBodyBones.RightHand, HumanBodyBones.RightLowerArm, .05f); Add(HumanBodyBones.LeftFoot, HumanBodyBones.LeftLowerLeg, .03f); Add(HumanBodyBones.RightFoot, HumanBodyBones.RightLowerLeg, .03f);
        step = before = transform.position;
    }

    /// <summary>After the pose of this picture is final. striking: the limb that hits, or null; fists: how strongly the fists burn; feet: the same for the feet; steps: quick steps burn the floor.</summary>
    public void Show(Transform striking, float fists, float feet, bool steps, Color tone)
    {
        float hands = Mathf.Pow(Lit, .75f); if (Ruled) { float g = Grown(Lit) * Part; fists = fists > 0 ? g : 0; feet = feet > 0 ? g * Mathf.Lerp(1.2f, .9f, Lit / Third) : 0; more_ = 1 + .18f * Mathf.InverseLerp(Third, 1, Lit); } else more_ = 1; Tread = feet; steps &= Lit >= Paces;
        float dt = Time.deltaTime, near = 1 - FollowCam.Closeup; var drag = (transform.position - before) * Drag;
        for (int i = 0; i < limbs.Count; i++)
        {
            var l = limbs[i]; float want = l.bone == striking || l.joint == striking ? Full ? 1 : Mathf.Max(hands, i < 2 ? fists : feet) : i < 2 ? fists : feet; l.heat = Mathf.MoveTowards(l.heat, want * near, dt * (want > l.heat ? 9 : 3.5f)); l.free = Mathf.MoveTowards(l.free, l.bone == striking || l.joint == striking ? 0 : 1, dt * 7); l.size = (l.bone.position - l.joint.position).magnitude / (i < 2 ? Arm : Shin); float life = Lasts(l);
            var at = l.bone.position + (l.bone.position - l.joint.position).normalized * l.reach;
            float burn = Mathf.Lerp(dt, Mathf.Max(dt, Blaze.Real) * 1.6f, l.pull);          // a long one burns out quickly, also in slow motion
            for (int k = l.way.Count - 1; k >= 0; k--) { var (p, age) = l.way[k]; age += burn; if (age > life) l.way.RemoveAt(k); else l.way[k] = (p + drag + Vector3.up * burn * (.55f + 1.1f * age / Life), age); }
            if (dt > 0) l.way.Insert(0, (at, 0));
            if (l.heat > .03f && l.way.Count > 2) Draw(l, tone); else l.pull = 0;
        }
        before = transform.position; var far = transform.position - step; far.y = 0;
        if (far.magnitude > (steps ? .42f : .9f))
        {
            left = !left; if (steps && near > .9f) { Steps++; Fx.Track(transform.position - far * .25f + Vector3.Cross(far.normalized, Vector3.up) * (left ? .09f : -.09f), (feet > .5f ? 1 : .7f) * Mathf.Lerp(.75f, 1, Mathf.InverseLerp(Paces, .6f, Lit)), tone); }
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

    void OnDestroy() { foreach (var l in limbs) Destroy(l.mesh); }
}
