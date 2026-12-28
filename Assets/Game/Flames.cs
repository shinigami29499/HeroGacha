using System.Collections.Generic;
using UnityEngine;

/// <summary>Fire that lives on fists and feet, as much as her stacks of Rising Flame give (Lit). Lin's (Ruled) is drawn: her fists are alight themselves, flames stand round them, and quick steps leave burning spots on the floor. All others draw tongues behind the limbs: every limb remembers where it was a moment ago, and the old places rise like hot air.</summary>
public class Flames : MonoBehaviour
{
    class Limb { public Transform bone, joint; public float heat, reach, size = 1, free = 1; public readonly List<(Vector3 at, float age)> way = new(); public Mesh mesh; public float own, pull, big, lean, smoke; public Vector3 last; }          // pull: 0..1 drawn long by a dive or a dash; size: of the limb against the first build; free: 0 it strikes, then its fire is that of the blow; big, lean, smoke, last: of the drawn fire on it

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
    readonly List<Limb> limbs = new(); Vector3 step, before; bool left; Transform striker; Fighter body_; bool glowing;          // striker: the limb that hits now, or null
    readonly List<Vector3> v = new(), way = new(); readonly List<Vector2> uv = new(), more = new(); readonly List<int> tri = new(); readonly List<float> old = new();

    public void Wake(Animator body)
    {
        void Add(HumanBodyBones b, HumanBodyBones from, float reach) { var m = new Mesh(); m.MarkDynamic(); limbs.Add(new Limb { bone = body.GetBoneTransform(b), joint = body.GetBoneTransform(from), reach = reach, mesh = m, own = limbs.Count * 13.7f }); }
        Add(HumanBodyBones.LeftHand, HumanBodyBones.LeftLowerArm, .05f); Add(HumanBodyBones.RightHand, HumanBodyBones.RightLowerArm, .05f); Add(HumanBodyBones.LeftFoot, HumanBodyBones.LeftLowerLeg, .03f); Add(HumanBodyBones.RightFoot, HumanBodyBones.RightLowerLeg, .03f);
        body_ = body.GetComponent<Fighter>(); step = before = transform.position;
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
            if (Ruled) continue;
            if (l.heat > .03f && l.way.Count > 2) using (Shaping.Auto()) Draw(l, tone); else l.pull = 0;
        }
        if (Ruled) Hands(dt);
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

    /// <summary>Half the width of a fist and of a foot of the first build, metres.</summary>
    const float Fist = .058f, Foot = .058f;
    readonly Vector3[] swirl = new Vector3[18];

    /// <summary>Lin's fire (owner, 28 December 2026: "fire should wrap around hand both"; "the fire cover the hand"): the fists themselves are alight (Toon.shader), a ball of flame stands behind each and small licks over the knuckles, with embers, a little glow and now and then a puff of smoke. The feet burn smaller. Never anything on the forearm or along a way through the air: the fire of a blow is drawn by Swing.cs.</summary>
    void Hands(float dt)
    {
        // How large, of the fists' own width: from .7 at the first stack to 1 at a third and 1.2 with all of them.
        float stacks = Mathf.Min(1, Lit * 24) * (Lit < Third ? Mathf.Lerp(.7f, 1, Lit / Third) : Mathf.Lerp(1, 1.2f, (Lit - Third) / (1 - Third)));
        var right = FollowCam.View * Vector3.right; var up = FollowCam.View * Vector3.up; float tall = transform.lossyScale.y; Vector4 first = default, second = default;
        for (int i = 0; i < limbs.Count; i++)
        {
            var l = limbs[i]; var dir = (l.bone.position - l.joint.position).normalized; var at = l.bone.position + dir * (i < 2 ? l.reach + .012f : l.reach);
            var move = dt > 0 ? (at - l.last) / dt : Vector3.zero; l.last = at;
            float want = Full && (l.bone == striker || l.joint == striker) ? Mathf.Max(1, stacks) : stacks; if (want > .01f) l.big = Mathf.MoveTowards(l.big, want, dt * 8);          // gone stacks: it goes out with its size
            float on = Mathf.SmoothStep(0, 1, l.heat * 6); if (on <= .02f) continue;
            bool hand = i < 2; float R = (hand ? Fist : Foot) * tall * Mathf.Clamp(l.size, .8f, 1.4f) * l.big * Part * on; if (R < .008f) continue;
            // It leans away from where the limb goes, up to 25 degrees, and stays on it.
            l.lean = Mathf.Lerp(l.lean, Mathf.Clamp(Vector3.Dot(move - transform.forward * Vector3.Dot(move, transform.forward) * .3f, right) / 2.2f, -1, 1) * 25, 1 - Mathf.Exp(-14 * dt));
            int draw = ((int)(Time.time * 10) + i) % 3;          // three drawings in turn, the two fists one apart
            var pivot = new Vector2(.5f, .3125f); float wide = 7.0f * R;
            Pyre.Stamp(draw, 0, at, wide, wide, pivot, l.lean, false, (hand ? .7f : .9f) * R);
            Pyre.Stamp(draw, 1, at, wide * 1.15f, wide * 1.15f, pivot, l.lean, false, -1.5f * R);
            if (!hand) continue;
            var sphere = new Vector4(at.x, at.y, at.z, 1.35f * Fist * tall * Mathf.Clamp(l.size, .8f, 1.4f) * on); if (i == 0) first = sphere; else second = sphere;
            Pyre.Glow(at + up * (.7f * R), 11 * R, .75f * on, 2.5f * R);          // wide and soft behind the hard flames
            Pyre.Glow(at, 4.5f * R, .30f * on, -2 * R);
            Swirls(l, R, on);
            for (int k = 0; k < 2; k++)
            {
                float go = Time.time * (1.1f + .25f * k) + l.own + k * .5f, f = go - Mathf.Floor(go), s = R * 1.3f * (1 - .6f * f);
                Pyre.Stamp(3, 0, at + right * (R * ((k == 0 ? -1.5f : 1.4f) + .35f * Mathf.Sin(f * 6 + k * 3))) + up * (R * (1.8f + 2.4f * f)), s, s, new Vector2(.5f, .5f), 0, false, -.5f * R);
            }
            if ((l.smoke -= dt) <= 0) { l.smoke = .34f; Pyre.Smoke(at + up * (3.0f * R), Vector3.up * .45f - transform.forward * .15f, 3.6f * R, .75f, 2 * R); }
        }
        if (body_ && (first.w > 0 || second.w > 0 || glowing)) { body_.Fists(first, second); glowing = first.w > 0 || second.w > 0; }
    }

    /// <summary>Two small thin swirls of flame wind round the forearm, from the fist to near the elbow, turning slowly (owner, 28 December 2026: "have lil fire squirl around her arm up to near elbow"). Thin, with gaps, so the arm stays readable.</summary>
    void Swirls(Limb l, float R, float on)
    {
        var wrist = l.bone.position; var arm = l.joint.position - wrist; var along = arm.normalized;
        var u = Vector3.Cross(along, FollowCam.Near); if (u.sqrMagnitude < .01f) u = Vector3.Cross(along, Vector3.up); u.Normalize(); var w = Vector3.Cross(along, u);
        float thick = R / Fist, time = Time.time;          // the size of the fire on this fist against the first build
        for (int k = 0; k < 2; k++)
        {
            // Each runs from the fist towards the elbow and begins again, one half a way behind the other.
            float go = time * .55f + l.own + k * .5f, f = go - Mathf.Floor(go), from = -.10f + .42f * f, to = from + .50f, swell = Mathf.Sin(Mathf.PI * (.12f + .76f * f));
            for (int j = 0; j < swirl.Length; j++)
            {
                float s = Mathf.Lerp(to, from, j / (swirl.Length - 1f)), a = s * 7.6f - time * 3.4f + k * Mathf.PI, r = R * (1.20f - .28f * s) * (1 + .12f * Mathf.Sin(s * 23 + time * 7));
                swirl[j] = wrist + arm * s + (u * Mathf.Cos(a) + w * Mathf.Sin(a)) * r;
            }
            Pyre.Ribbon(swirl, swirl.Length, .0125f * thick * swell * on);          // the head is near the fist
            if (k == 0) Pyre.Spark(swirl[0], swirl[0] + Vector3.up * (.9f * R * (1 + f)) + u * (R * .5f * Mathf.Sin(time * 5 + l.own)), .006f * thick * on);
        }
    }

    void OnDestroy() { foreach (var l in limbs) Destroy(l.mesh); }
}
