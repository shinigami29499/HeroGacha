using System.Collections.Generic;
using UnityEngine;

/// <summary>Fire that lives on fists and feet, as much as her stacks of Rising Flame give (Lit). Lin's (Ruled) is drawn: a ball of fire with a trail on each of them, and quick steps leave burning prints on the floor. All others draw tongues behind the limbs: every limb remembers where it was a moment ago, and the old places rise like hot air.</summary>
public class Flames : MonoBehaviour
{
    class Limb { public Transform bone, joint, end; public float length = 1, scale = 1;  public float heat, reach, size = 1, free = 1; public readonly List<(Vector3 at, float age)> way = new(); public Mesh mesh; public float own, pull, big; public Vector3 last, vel; }          // pull: 0..1 drawn long by a dive or a dash; size: of the limb against the first build; free: 0 it strikes, then its fire is that of the blow; end: the knuckles or the toes; length, scale: of the lower arm or leg and of the hand or foot when it was built, against the whole body; big, last, vel: of the live fire on it

    static readonly Unity.Profiling.ProfilerMarker Shaping = new("Flame shapes");          // for the "where" list of the performance check
    const float Life = .30f; const int Fine = 3;
    /// <summary>How much of the body's own way the flames go along with: a dash alone does not pull them long, a dive does.</summary>
    public float Drag = .72f;
    /// <summary>0 no stacks .. 1 all of them. Full: a skill is playing, the limb that strikes burns fully whatever the stacks are.</summary>
    public float Lit = 1; public bool Full; const float Third = 1 / 3f;
    /// <summary>The fire belongs to the stacks alone, whatever the body does. Part: of a hero who does not lead, so that the picture stays readable.</summary>
    public bool Ruled; public float Part = 1; float more_ = 1;          // more_: over the old size
    /// <summary>How hot a resting limb is with so many stacks: .68 was the most before the fire followed them.</summary>
    static float Grown(float lit) => Mathf.Min(1, lit * 24) * (lit < Third ? Mathf.Lerp(.27f, .68f, lit / Third) : Mathf.Lerp(.68f, .88f, (lit - Third) / (1 - Third)));
    /// <summary>For the checks: how hot the hotter limb of a pair is (0 fists, 2 feet); burning steps so far.</summary>
    public float Heat(int pair) => Mathf.Max(limbs[pair].heat, limbs[pair + 1].heat); public int Steps { get; private set; }
    /// <summary>For the checks: how strongly a foot burns that does not strike.</summary>
    public float Tread { get; private set; }
    readonly List<Limb> limbs = new(); Vector3 step, before; bool left; Transform striker, head; Fighter body_; bool glowing;          // striker: the limb that hits now, or null
    readonly List<Vector3> v = new(), way = new(); readonly List<Vector2> uv = new(), more = new(); readonly List<int> tri = new(); readonly List<float> old = new();

    public void Wake(Animator body)
    {
        void Add(HumanBodyBones b, HumanBodyBones from, HumanBodyBones to, float reach) { var m = new Mesh(); m.MarkDynamic(); Transform bone = body.GetBoneTransform(b), joint = body.GetBoneTransform(from); float tall = Mathf.Max(.01f, transform.lossyScale.y); limbs.Add(new Limb { bone = bone, joint = joint, end = body.GetBoneTransform(to), length = (bone.position - joint.position).magnitude / tall, scale = Mathf.Max(1e-4f, bone.lossyScale.y / tall), reach = reach, mesh = m, own = limbs.Count * 13.7f }); }
        Add(HumanBodyBones.LeftHand, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftMiddleProximal, .05f); Add(HumanBodyBones.RightHand, HumanBodyBones.RightLowerArm, HumanBodyBones.RightMiddleProximal, .05f); Add(HumanBodyBones.LeftFoot, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftToes, .03f); Add(HumanBodyBones.RightFoot, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightToes, .03f);
        head = body.GetBoneTransform(HumanBodyBones.Head); body_ = body.GetComponent<Fighter>(); step = before = transform.position;
    }

    /// <summary>After the pose of this picture is final. striking: the limb that hits, or null; fists: how strongly the fists burn; feet: the same for the feet; steps: quick steps burn the floor.</summary>
    public void Show(Transform striking, float fists, float feet, bool steps, Color tone)
    {
        float hands = Mathf.Pow(Lit, .75f); if (Ruled) { float g = Grown(Lit) * Part; fists = fists > 0 ? g : 0; feet = feet > 0 ? g * Mathf.Lerp(1.2f, .9f, Lit / Third) : 0; more_ = 1 + .18f * Mathf.InverseLerp(Third, 1, Lit); } else more_ = 1; Tread = feet; steps &= Lit > .02f; striker = striking;
        float dt = Time.deltaTime, near = 1 - FollowCam.Closeup; var drag = (transform.position - before) * Drag;
        for (int i = 0; i < limbs.Count; i++)
        {
            var l = limbs[i]; float want = l.bone == striking || l.joint == striking ? Full ? 1 : Mathf.Max(hands, i < 2 ? fists : feet) : i < 2 ? fists : feet; l.heat = Mathf.MoveTowards(l.heat, want * near, dt * (want > l.heat ? 9 : 3.5f)); l.free = Mathf.MoveTowards(l.free, l.bone == striking || l.joint == striking ? 0 : 1, dt * 7); l.size = (l.bone.position - l.joint.position).magnitude / (i < 2 ? Arm : Shin); float life = Ruled ? Mathf.Lerp(.17f, .27f, Lit) * (l.free < .5f ? 1 : i < 2 ? Mathf.Lerp(.72f, .48f, Mathf.InverseLerp(.2f, .5f, Lit)) : .72f) : Lasts(l);
            var at = Ruled ? Middle(l, i < 2, out _) : l.bone.position + (l.bone.position - l.joint.position).normalized * l.reach;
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
            left = !left; if (steps && near > .9f) { Steps++; Fx.Track(transform.position - far * .25f + Vector3.Cross(far.normalized, Vector3.up) * (left ? .09f : -.09f), Ruled ? Lit < .5f ? Mathf.Lerp(.58f, 1.02f, Mathf.InverseLerp(.083f, .5f, Lit)) : Mathf.Lerp(1.02f, 1.38f, Lit * 2 - 1) : feet > .5f ? 1 : .7f, tone, -far); }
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
    const float Fist = .058f, Foot = .043f;
    /// <summary>The middle of the whole fist, or of the whole shoe from the heel to the tip. half: for a foot half the line along its sole round which it lies. Measured on her model, as shares of the way from the wrist to the knuckles and from the ankle to the toes.</summary>
    static Vector3 Middle(Limb l, bool hand, out Vector3 half)
    {
        half = default; var shin = (l.bone.position - l.joint.position).normalized; if (!l.end) return l.bone.position + shin * l.reach; if (hand) return Vector3.Lerp(l.bone.position, l.end.position, .70f);
        // The toes lie 30 degrees lower than the ankle: turned back by that, their way is the way of the sole.
        var toes = l.end.position - l.bone.position; float far = toes.magnitude; toes /= Mathf.Max(far, .001f); var low = Vector3.ProjectOnPlane(shin, toes); if (low.sqrMagnitude < .01f) { half = toes * (.645f * far); return l.bone.position + toes * (.76f * far); } low.Normalize();
        var sole = toes * .865f - low * .50f; low = toes * .50f + low * .865f; half = sole * (.645f * far); return l.bone.position + sole * (.65f * far) + low * (.47f * far);
    }
    /// <summary>Metres from that middle within which the whole fist lies, and for the foot around that line: shares of the lower arm and lower leg. A fist or foot that grows in a blow takes its fire along.</summary>
    float Cover(Limb l, bool hand) => (hand ? .30f : .21f) * l.length * transform.lossyScale.y * Mathf.Max(1, l.bone.lossyScale.y / Mathf.Max(.01f, transform.lossyScale.y) / l.scale);
    readonly Vector3[] swirl = new Vector3[17], hang = new Vector3[14];

    /// <summary>Lin's fire. A ball of fire sits on each fist and each foot, closes round the whole of it, so that no part of the hand or foot is seen (owner, 29 December 2026: "like if I have this burning effect, i woulnd't be able to see the hand nor foot. make sense ? since it is covered in fire"), follows every move and draws a trail behind it that shows the way of the limb (owner, 29 December 2026: "make it like a ball of fire that follow the more with it on trail"); more stacks: a larger ball, a longer trail. Thin swirls wind up to near the elbow ("fire should wrap around hand both"), dark tips tear off, thin smoke and embers rise, its light falls on her and on the floor.
    /// Nothing burns before her face, and what is large burns behind her forearms, so that one sees a fighter.
    /// All of it is drawn live (Pyre.cs, Blaze.shader): nothing repeats. Tools/look/run.sh lin shows it outside Unity.</summary>
    void Hands(float dt)
    {
        // How large, of the fists' own width: from .5 at the first stack to .85 at a third and 1.2 with all of them.
        float stacks = Mathf.Min(1, Lit * 24) * (Lit < Third ? Mathf.Lerp(.5f, .85f, Lit / Third) : Mathf.Lerp(.85f, 1.2f, (Lit - Third) / (1 - Third)));
        var right = FollowCam.View * Vector3.right; var up = FollowCam.View * Vector3.up; float tall = transform.lossyScale.y, ground = transform.position.y + Crater.Shift(transform.position).y; Vector4 first = default, second = default;
        var into = -FollowCam.Near; var mind = head ? head.position + Vector3.up * (.08f * tall) : transform.position + Vector3.up * 9; if (head) Pyre.Face(mind, .135f * tall);
        for (int i = 0; i < limbs.Count; i++)
        {
            var l = limbs[i]; var dir = (l.bone.position - l.joint.position).normalized; var at = Middle(l, i < 2, out var sole);
            var move = dt > 0 ? (at - l.last) / dt : Vector3.zero; l.last = at; if (move.sqrMagnitude > 150) move = Vector3.zero;          // set somewhere else, not moved
            if (dt > 0) l.vel = Vector3.Lerp(l.vel, move, 1 - Mathf.Exp(-15 * dt));
            float want = Full && (l.bone == striker || l.joint == striker) ? Mathf.Max(1, stacks) : stacks; if (want > .01f) l.big = Mathf.MoveTowards(l.big, want, dt * 8);          // gone stacks: it goes out with its size
            float on = Mathf.SmoothStep(0, 1, l.heat * 6); if (on <= .02f) continue;
            bool hand = i < 2; float R = (hand ? Fist : Foot) * tall * Mathf.Clamp(l.size, .8f, 1.4f) * l.big * Part * on; if (R < .008f) continue;
            // It stands upwards and leans away from where the limb goes; fast, it is drawn longer.
            float across = Vector3.Dot(l.vel, right), rise = Vector3.Dot(l.vel, up), stretch = 1 + Mathf.Min(.55f, .21f * Mathf.Sqrt(across * across + rise * rise));
            var axis = (right * Mathf.Clamp(-.30f * across, -1.6f, 1.6f) + up * Mathf.Max(.35f, 1 - .11f * rise)).normalized;
            var floor = new Vector3(at.x, ground, at.z); float own = l.own * .37f;
            // The ball, larger than the limb it sits on, leans back against its way; standing still, its tongues point upwards.
            float ball = R / Mathf.Max(l.big, .1f) * (.72f + 1.45f * l.big) * (hand ? 1 : 1.3f); var lean_ = up * .22f - (right * across + up * rise) * .22f; float cover = Cover(l, hand), least = cover / Pyre.Solid * 1.05f, before = cover * 1.4f + Mathf.Max(0, Vector3.Dot(at - l.bone.position, into));          // before: metres it is drawn in front of the limb, the wrist and the ankle too, so that they go into the fire and do not stand before it
            if (!hand)
            {
                Pyre.Floor(floor, 7.5f * R, 5 * R, .24f * on);
                Trail(l, ball * (l.bone == striker || l.joint == striker ? .70f : .50f), own, .9f * on, .8f * R); 
                // Along the foot, from the heel to the toes: closed at the first stack already, more stacks make it larger. It lies before the whole foot, whichever way that points.
                ball = least * Mathf.Lerp(1, 1.45f, Mathf.InverseLerp(.5f, 1.2f, l.big));
                Pyre.Orb(at, ball, lean_, own, -before - Mathf.Abs(Vector3.Dot(sole, into)), on, sole);
                Pyre.Embers(at, R, own, 2, 2 * R, l.vel * (-.06f), -1.5f * R, on);
                continue;
            }
            var sphere = new Vector4(at.x, at.y, at.z, 1.35f * Fist * tall * Mathf.Clamp(l.size, .8f, 1.4f) * on); if (i == 0) first = sphere; else second = sphere;
            var side = Vector3.Cross(FollowCam.Near, axis).normalized;          // to the side of the flame, as the picture shows it
            // How far behind the fist the large flames burn: behind the forearm as well. The wide light even stands behind her head.
            float deep = Mathf.Clamp(Vector3.Dot(l.joint.position - l.bone.position, into) + .05f * tall, .7f * R, .18f * tall), past = Mathf.Clamp(Vector3.Dot(mind - at, into) + .17f * tall, 2.5f * R, .6f * tall);
            Pyre.Glow(at + axis * R, 8 * R, 7.5f * R, .42f * on, past); Pyre.Floor(floor, 9 * R, 6 * R, .20f * on);
            Trail(l, ball * (l.bone == striker || l.joint == striker ? .72f : Mathf.Lerp(.54f, .27f, Mathf.InverseLerp(.2f, .5f, Lit))), own, on, deep);
            float go = Time.time * .55f + own, f = go - Mathf.Floor(go);
            Pyre.Fume(at + axis * (R * (3.6f + 3.6f * f)) + side * (Mathf.Sin(go * 3) * R * 1.1f) - l.vel * (.03f * f), R * (3 + 3 * f), R * (4.2f + 3.8f * f), own + Mathf.Floor(go) % 53 * 3.1f, Mathf.Min(1, f * 5) * (1 - f) * 1.2f * on, deep);
            Swirls(l, R, on);
            // One narrow flame licks out of the top of the ball, deeper than her forearm; lower in the guard, full in a blow. The ball itself lies at the fist, which stands out of it, bright.
            float out_ = l.bone == striker || l.joint == striker ? 1 : Mathf.Clamp01((Mathf.Sqrt(across * across + rise * rise) - .8f) / 2), high = (.75f + .25f * out_) * stretch;
            Pyre.Lick(at + axis * (.35f * ball), at + axis * (ball + 2.6f * R * high), .62f * ball, own, deep, .85f * on);
            ball = Mathf.Max(ball, least); Pyre.Orb(at, ball, lean_, own + 3.7f, -before, on);          // before the whole fist, so nothing of it stands out
            float flick = 1 + .12f * Mathf.Sin(Time.time * 23 + own) + .08f * Mathf.Sin(Time.time * 37 + own * 3);
            Pyre.Glow(at, 3.4f * R * flick, .26f * on, -1.5f * R);
            Pyre.Embers(at, R, own, 7, 3 * R, l.vel * (-.10f), -.5f * R, on);
        }
        Pyre.Face(); if (body_ && (first.w > 0 || second.w > 0 || glowing)) { body_.Fists(first, second); glowing = first.w > 0 || second.w > 0; }
    }

    /// <summary>The trail: a smooth line through the places where the limb was, the newest first, evenly in time, so it looks the same at any frame rate.</summary>
    void Trail(Limb l, float half, float own, float on, float deep)
    {
        int n = l.way.Count; if (n < 3) return; float all = 0, last = l.way[n - 1].age, from = l.way[0].age; int k = 0;
        for (int i = 0; i < hang.Length; i++)
        {
            float age = Mathf.Lerp(from, last, i / (hang.Length - 1f)); while (k < n - 2 && l.way[k + 1].age < age) k++;
            float t = Mathf.InverseLerp(l.way[k].age, l.way[k + 1].age, age); Vector3 a = l.way[Mathf.Max(0, k - 1)].at, b = l.way[k].at, c = l.way[k + 1].at, d = l.way[Mathf.Min(n - 1, k + 2)].at;
            hang[i] = .5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t); if (i > 0) all += (hang[i] - hang[i - 1]).magnitude;
        }
        Pyre.Tail(hang, hang.Length, half, own + 2.2f, deep, on * Mathf.Clamp01((all - half) / half));
    }

    /// <summary>Two thin swirls of flame wind from the fist to near the elbow and turn slowly (owner, 28 December 2026: "have lil fire squirl around her arm up to near elbow"). Torn and with gaps, so the arm stays readable.</summary>
    void Swirls(Limb l, float R, float on)
    {
        var wrist = l.bone.position; var arm = l.joint.position - wrist; var along = arm.normalized;
        var u = Vector3.Cross(along, FollowCam.Near); if (u.sqrMagnitude < .01f) u = Vector3.Cross(along, Vector3.up); u.Normalize(); var w = Vector3.Cross(along, u);
        float time = Time.time, own = l.own * .37f;
        for (int k = 0; k < 2; k++)
        {
            // Each runs from the fist towards the elbow and begins again, one half a way behind the other.
            float go = time * .5f + own + k * .5f, f = go - Mathf.Floor(go), start = -.05f + .40f * f, swell = Mathf.Sin(Mathf.PI * (.12f + .76f * f));
            for (int j = 0; j < swirl.Length; j++)
            {
                float s = start + .55f * j / (swirl.Length - 1), a = s * 7.4f - time * 3.2f + k * Mathf.PI, r = R * (2.35f - .80f * s);
                swirl[j] = wrist + arm * s + (u * Mathf.Cos(a) + w * Mathf.Sin(a)) * r;
            }
            Pyre.Ribbon(swirl, swirl.Length, .80f * R * swell, own + k * 4.4f, 0, on);
        }
    }

    void OnDestroy() { foreach (var l in limbs) Destroy(l.mesh); }
}
