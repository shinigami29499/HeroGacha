using System.Collections.Generic;
using UnityEngine;

/// <summary>Fire that lives on fists and feet, as much as her stacks of Rising Flame give (Lit). Lin's (Ruled) is drawn: a ball of fire with a trail on each of them, and quick steps leave burning prints on the floor. All others draw tongues behind the limbs: every limb remembers where it was a moment ago, and the old places rise like hot air.</summary>
public class Flames : MonoBehaviour
{
    readonly int lamps = Glows.New(4); static readonly Color Glowing_ = new(1, .40f, .10f);          // its light on ground and bodies
    class Limb { public Transform bone, joint, end; public float length = 1, scale = 1;  public float heat, reach, size = 1, free = 1; public readonly List<(Vector3 at, float age)> way = new(); public Mesh mesh; public float own, pull, big, gone; public float calm; public Vector3 last, vel; }          // pull: 0..1 drawn long by a dive or a dash; size: of the limb against the first build; free: 0 it strikes, then its fire is that of the blow; end: the knuckles or the toes; length, scale: of the lower arm or leg and of the hand or foot when it was built, against the whole body; big, last, vel, gone: of the live fire on it, gone is the way since its last smoke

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
        float dt = Time.deltaTime, near = 1 - FollowCam.Closeup; var drag = Ruled ? Vector3.zero : (transform.position - before) * Drag;          // Lin's trail stays where the limb was: along with the body nothing would be left of it in a run
        for (int i = 0; i < limbs.Count; i++)
        {
            var l = limbs[i]; float want = l.bone == striking || l.joint == striking ? Full ? 1 : Mathf.Max(hands, i < 2 ? fists : feet) : i < 2 ? fists : feet; l.heat = Mathf.MoveTowards(l.heat, want * near, dt * (want > l.heat ? 9 : 3.5f)); l.free = Mathf.MoveTowards(l.free, l.bone == striking || l.joint == striking ? 0 : 1, dt * 7); l.size = (l.bone.position - l.joint.position).magnitude / (i < 2 ? Arm : Shin); float life = Ruled ? Mathf.Lerp(.24f, .38f, Lit) * (l.free < .5f && i > 1 ? 1.7f : l.free < .5f ? 1 : .85f) : Lasts(l);
            var at = Ruled ? Middle(l, i < 2, out _) : l.bone.position + (l.bone.position - l.joint.position).normalized * l.reach;
            float burn = Mathf.Lerp(dt, Mathf.Max(dt, Blaze.Real) * 1.6f, l.pull);          // a long one burns out quickly, also in slow motion
            for (int k = l.way.Count - 1; k >= 0; k--) { var (p, age) = l.way[k]; age += burn; if (age > life) l.way.RemoveAt(k); else l.way[k] = (p + drag + Vector3.up * burn * (Ruled ? .12f : .55f + 1.1f * age / Life), age); }
            if (dt > 0) { if (Ruled && l.way.Count > 1 && (at - l.way[1].at).sqrMagnitude < .0009f) l.way[0] = (at, 0); else l.way.Insert(0, (at, 0)); }          // Lin's: a limb that only trembles leaves its trail in the air until it has burnt out
            if (Ruled) continue;
            if (l.heat > .03f && l.way.Count > 2) using (Shaping.Auto()) Draw(l, tone); else l.pull = 0;
        }
        if (Ruled) Hands(dt);
        before = transform.position; var far = transform.position - step; far.y = 0;
        if (far.magnitude > (steps ? .42f : .9f))
        {
            left = !left; if (steps && near > .9f) { Steps++; Fx.Track(transform.position - far * .25f + Vector3.Cross(far.normalized, Vector3.up) * (left ? .09f : -.09f), Ruled ? Lit < .5f ? Mathf.Lerp(1, 1.12f, Mathf.InverseLerp(.083f, .5f, Lit)) : Mathf.Lerp(1.12f, 1.38f, Lit * 2 - 1) : feet > .5f ? 1 : .7f, tone, -far); }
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
    readonly Vector3[] hang = new Vector3[14];

    /// <summary>Lin's fire. A closed round ball of fire sits on each fist and each foot, the same on all four, and nothing of the hand or foot is seen (owner, 29 December 2026: "like if I have this burning effect, i woulnd't be able to see the hand nor foot"; "a circle flame following the motion"). Behind it one thick round trail bends along the way of the limb: a short comet in a punch, an arc in a kick; it is the whole fire of her plain blows. Smoke rolls off it ("her vfx need smoke to feel better").
    /// More stacks: a larger ball, a longer trail, more smoke. No tongues, points, sparks or drops ("pointy flame is bad / lil dot flame on foot is also bad"). Its light falls on her and on the floor.
    /// Nothing burns before her face, trail and smoke lie behind her, so that one sees a fighter.
    /// All of it is drawn live (Pyre.cs, Blaze.shader): nothing repeats. Tools/look/run.sh fight shows it outside Unity.</summary>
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
            float across = Vector3.Dot(l.vel, right), rise = Vector3.Dot(l.vel, up); bool strikes = l.bone == striker || l.joint == striker;
            var floor = new Vector3(at.x, ground, at.z); float own = l.own * .37f;
            // before: metres the ball is drawn in front of the limb, the wrist and the ankle too, so that they go into the fire and do not stand before it.
            float cover = Cover(l, hand), least = cover / Pyre.Solid * 1.15f, before = cover * 1.4f + Mathf.Max(0, Vector3.Dot(at - l.bone.position, into)), swell = strikes ? 1.15f : 1; var lean_ = (right * across + up * rise) * -.12f;
            float ball = swell * (hand ? Mathf.Max(least, R / Mathf.Max(l.big, .1f) * (.80f + 1.05f * l.big)) : least * Mathf.Lerp(1.02f, 1.16f, Mathf.InverseLerp(.5f, 1.2f, l.big))), flick = 1 + .06f * Mathf.Sin(Time.time * 13 + own);
            // Beside her face it is only as large as the fist needs it, so that the face stays free and the ball stays round.
            var off = at - mind; if (head) ball = Mathf.Min(ball, Mathf.Max(least, new Vector2(Vector3.Dot(off, right), Vector3.Dot(off, up)).magnitude - .10f * tall));
            before += ball * Mathf.Max(0, Vector3.Dot(dir, into));          // the forearm and the shin go into it too
            // How far behind the limb the trail burns: behind the forearm as well. The smoke stands even behind her head.
            float deep = hand ? Mathf.Clamp(Vector3.Dot(l.joint.position - l.bone.position, into) + .05f * tall, .7f * R, .18f * tall) : .6f * R, past = Mathf.Clamp(Vector3.Dot(mind - at, into) + .30f * tall, .30f * tall, .8f * tall);
            Glows.Put(lamps + i, at, .55f + 1.6f * ball, Glowing_, .55f * on * flick); Pyre.Floor(floor, 8 * R, 5.5f * R, .16f * on); Pyre.Glow(at, 2.8f * ball * flick, .20f * on, past);
            float full = Mathf.InverseLerp(Third, 1, Lit);          // few stacks: the fire sits on the limb; all of them: long trails behind arms and legs
            Trail(l, ball * (strikes && !hand ? 1.32f : 1.12f), strikes ? Mathf.Lerp(8.5f, 14, full) : Mathf.Lerp(4, 9, full), own, on, hand && new Vector2(Vector3.Dot(off, right), Vector3.Dot(off, up)).magnitude < .34f * tall ? past : deep); Smokes(l, ball, strikes, past, dt);
            if (hand) { var sphere = new Vector4(at.x, at.y, at.z, 1.35f * Fist * tall * Mathf.Clamp(l.size, .8f, 1.4f) * on); if (i == 0) first = sphere; else second = sphere; }
            // A limb that hangs still has no trail: there flames rise from the back of the ball instead, higher with more stacks, so that it is a fire and no glove or shoe of fire (coordinator, 29 December 2026). They go down as soon as it moves, and before her face they are left out.
            l.calm = Mathf.MoveTowards(l.calm, strikes ? 0 : 1 - Mathf.InverseLerp(.35f, 1.3f, l.vel.magnitude), dt * (strikes ? 9 : 4)); float stand = Mathf.SmoothStep(0, 1, l.calm) * on;
            if (stand > .05f) for (int k = 0; k < (full > .3f ? 2 : 1); k++)
            {
                float side = (k == 0 ? -1 : 1) * (i % 2 == 0 ? 1 : -1), high = ball * (hand ? 1 : 1.3f) * (k == 0 ? Mathf.Lerp(2.4f, 3.6f, full) : 2.3f) * (.45f + .55f * stand) * (1 + .10f * Mathf.Sin(Time.time * (5.1f + k) + own * 3)); var root = at + right * (ball * side * (k == 0 ? .16f : .42f)) - up * (.10f * ball);
                Pyre.Lick(root, root + up * high + right * (ball * side * .16f * Mathf.Sin(Time.time * 2.3f + own + k * 2)), ball * (hand ? 1 : 1.2f) * (k == 0 ? 1.12f : .85f), own + 5.3f + k * 3.1f, deep, stand, .9f);
            }
            // The ball: closed at the first stack already, more stacks make it larger. For a foot it lies along the sole from the heel to the toes.
            Pyre.Orb(at, ball, lean_, own + (hand ? 3.7f : 0), -before - (hand ? 0 : Mathf.Abs(Vector3.Dot(sole, into))), on, hand ? default : sole);
        }
        Pyre.Face(); if (body_ && (first.w > 0 || second.w > 0 || glowing)) { body_.Fists(first, second); glowing = first.w > 0 || second.w > 0; }
    }

    /// <summary>Smoke that rolls off behind the ball: a puff for each bit of way a fast limb goes, closer together with more stacks, and now and then one from the fists that only burn; the smoke of a run rises from her prints. It always rises behind the whole figure.</summary>
    void Smokes(Limb l, float ball, bool strikes, float past, float dt)
    {
        if (dt <= 0) return; float fast = l.vel.magnitude, many = Mathf.InverseLerp(.05f, 1, Lit); l.gone += fast > 1.2f ? fast * dt * (strikes ? .75f : .16f) : l == limbs[0] && fast < .8f ? dt * .22f : 0;
        if (l.gone < Mathf.Lerp(.26f, .15f, many) || l.way.Count < 2) return; l.gone = 0;
        var at = l.way[Mathf.Min(l.way.Count - 1, l.way.Count * 2 / 3)].at; Pyre.Smoke(at + Vector3.up * (.3f * ball), l.vel * .10f + Vector3.up * Random.Range(.45f, .70f), Mathf.Max(.52f * transform.lossyScale.y, ball * (strikes ? 5.2f : 4.2f)) * Random.Range(.85f, 1.15f), Mathf.Lerp(.60f, .95f, many), past);
    }

    /// <summary>The trail: a smooth line through the places where the limb was, the newest first, evenly along its way. most: how long, in halves of its width: a limb that does not strike has a short thick one, a long one would look like a thread.</summary>
    void Trail(Limb l, float half, float most, float own, float on, float deep)
    {
        int n = l.way.Count; if (n < 3) return; var eye = FollowCam.Near; float all = 0, gone = 0; int k = 0; for (int i = 1; i < n; i++) all += (l.way[i].at - l.way[i - 1].at).magnitude; if (all < .5f * half) return; all = Mathf.Min(all, most * half);
        float part = (l.way[1].at - l.way[0].at).magnitude;
        for (int i = 0; i < hang.Length; i++)
        {
            float run = all * i / (hang.Length - 1f); while (k < n - 2 && gone + part < run) { gone += part; k++; part = (l.way[k + 1].at - l.way[k].at).magnitude; }
            float t = Mathf.Clamp01((run - gone) / Mathf.Max(part, 1e-5f)); Vector3 a = l.way[Mathf.Max(0, k - 1)].at, b = l.way[k].at, c = l.way[k + 1].at, d = l.way[Mathf.Min(n - 1, k + 2)].at;
            hang[i] = .5f * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t * t * t);
        }
        // Sharp turns of the limb become round ones: fire swings wide.
        for (int r = 0; r < 5; r++) for (int i = 1; i < hang.Length - 1; i++) hang[i] = .5f * hang[i] + .25f * (hang[i - 1] + hang[i + 1]);
        // Where the limb has turned back, tighter than the trail is wide, it ends: folded over itself it would break into sharp pieces. Turns inside the ball do not count, nobody sees them.
        int far = 2; for (all = (hang[1] - hang[0]).magnitude; far < hang.Length; far++)
        {
            Vector3 a = hang[far - 1] - hang[far - 2], b = hang[far] - hang[far - 1]; a -= eye * Vector3.Dot(a, eye); b -= eye * Vector3.Dot(b, eye); float x = a.magnitude, y = b.magnitude;
            if (all > half && x > .002f && y > .002f && Vector3.Dot(a, b) < x * y * Mathf.Cos(Mathf.Min(.60f, .5f * (x + y) / (.75f * half)))) break; all += (hang[far] - hang[far - 1]).magnitude;
        }
        Pyre.Tail(hang, far, half, own + 2.2f, deep, on * Mathf.Clamp01((all - .8f * half) / half));
    }

    void OnDestroy() { foreach (var l in limbs) Destroy(l.mesh); }
}
