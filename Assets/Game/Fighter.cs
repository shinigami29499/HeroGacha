using System.Collections.Generic;
using UnityEngine;

/// <summary>How much somebody takes before a blow stops what they do. Counted in normal blows of the one who strikes (Fighter.Normal), so stacks, passives and late rounds do not turn every blow into a hard one.
/// Four things can happen, and they never mix. Flinch: light blows use up the poise, the body is jerked, nothing is broken off. Mini stun: the blow that empties the poise, or a single one as hard as single; the own action is broken off for a short fixed time, without bar or stars, and for a while afterwards light blows are only flinches again.
/// Thrown: a heavy blow knocks the body off its feet; always goes through. Stun: only from skills that say so (Fighter.Stagger), always Held seconds for everybody, with stars and the white bar. All numbers of it stand here.</summary>
public struct Defence
{
    public float poise, single, steady, rest;         // normal blows in a row; one blow so many times as hard as a normal one; seconds after a stun in which light blows cannot stun again; seconds without a blow until the poise comes back
    public const float Refill = .8f, Mini = .35f, Held = 1.5f;     // seconds the poise needs to come back; length of every mini stun, the blow's own freeze included; length of every real stun

    /// <summary>Heroes are hit seldom, so the second blow soon after another goes through; the third, when Last Ember protects them.</summary>
    public static readonly Defence Hero = new() { poise = 1.5f, single = 2, steady = 1.2f, rest = 5 };
    /// <summary>A whole chain of one hero is about six normal blows: its last blow goes through if all the others landed.</summary>
    public static readonly Defence Foe = new() { poise = 6, single = 3, steady = 1.5f, rest = 1.5f }, Giant = new() { poise = 14, single = 5, steady = 3, rest = 1.5f };
    /// <summary>A mini boss: between an enemy and a giant, and it can be stunned out of its skills.</summary>
    public static readonly Defence Mini_ = new() { poise = 10, single = 4, steady = 2.2f, rest = 1.5f };
    /// <summary>Those who fight from afar give way earlier: a hero at the first full blow, an enemy after about half a chain.</summary>
    public static readonly Defence HeroAfar = new() { poise = .9f, single = .9f, steady = 1.2f, rest = 5 }, FoeAfar = new() { poise = 3.4f, single = 1.7f, steady = 1.5f, rest = 1.5f };
}

/// <summary>Shared body of hero and enemy: moves, hit freeze, push, health.</summary>
[RequireComponent(typeof(Animator), typeof(CharacterController))]
public partial class Fighter : MonoBehaviour
{
    public static readonly List<Fighter> All = new();
    public const float Edge = 6, Front_ = -2.3f, Back = 2.9f;            // the court: this far to each side, to us and away from us. Narrow, so that the whole of it is seen within 1.25 pictures (owner, 29 December 2026); CourtView.cs counts with it
    /// <summary>How far to each side this one may be right now: the edge of the court, or for an enemy who is still on the way in the place it has reached. Nobody goes out again.</summary>
    public float Bound => Mathf.Max(Edge, outside); protected float outside;
    /// <summary>On the way in, not on the court yet: nobody can choose it as a target, and it does nothing but come.</summary>
    public bool Outside_ => Mathf.Abs(transform.position.x) > Edge + .1f;
    Vector3 Kept(Vector3 at) { var on = new Vector3(Mathf.Clamp(at.x, -Bound, Bound), at.y, Mathf.Clamp(at.z, Front_, Back)); outside = Mathf.Min(outside, Mathf.Abs(on.x)); return on; }

    public MoveSet set;
    public float maxHealth = 100;
    public float home;                                // a number of its own, so that not all move in step

    public float Health { get; protected set; }
    public bool Alive => Health > 0;
    /// <summary>Nobody sees this one now. Untargeted: nobody can choose it as a target.</summary>
    public virtual bool Unseen => false; public virtual bool Untargeted => false;
    /// <summary>Dead, or knocked down and not up again yet.</summary>
    public bool Lying => !Alive || current == "fall" && stun > 0 || Downed;
    public bool Safe { get; protected set; }          // cannot be hit (dodging)
    public bool Stunned => stun > 0;
    float standing;                                   // seconds it still stands firm
    /// <summary>Stands firm: nothing moves this one along the floor, neither bodies nor blows; whoever would stand in it gives way. For everything that is bound to its place, like a dome or somebody who rises again.</summary>
    public virtual bool Firm => standing > 0 && Alive;
    /// <summary>Stands firm for so many seconds from now on. 0 ends it.</summary>
    public void Stand(float seconds) => standing = seconds > 0 ? Mathf.Max(standing, seconds) : 0;

    protected Animator body;
    protected CharacterController walker;
    protected MoveSet.Move move;                      // attack that is playing
    protected float clock;                            // second inside that clip
    protected bool landed;

    protected Strike strike;
    float freeze, stun, fall;
    Vector3 push;
    protected Fighter target;                         // whom the attack is meant for
    public Vector3 Aim { get; private set; } = Vector3.right;            // where it really goes; the body is turned less away from us
    public bool Right => !left;
    float stretch;                                    // drawn taller (+) or flatter (-), swings back to 0
    float launch;                                     // upward speed waiting to be used
    bool bounced = true, flying;
    Renderer[] skins;
    protected string current;                         // name of the move that is shown

    /// <summary>What a special blow does besides hitting.</summary>
    public enum Art { None, Wave, Slam, Fist, Bolt, Call, Crush, Own }

    /// <summary>How one attack is played: seconds before the hit, seconds after it, strength.</summary>
    public struct Strike
    {
        public string name;
        public float windup, hold, recover, damage, freeze, push, step;       // hold: the stretched pose stands still this long, so everybody sees the hit
        public bool mild;                             // looks heavy, but only stuns for a moment and knocks nobody down, and only if the defence gives way
        public float force;                           // how hard it counts against the defence, in normal blows; 0: from the damage
        public bool heavy, stay;                      // stay: struck from where she stands, for blows that fly by themselves
        public Art art;
        public string pose;                           // key poses of their own on top of the recorded move, e.g. the slam
        public bool flow;                             // the recorded steps into the blow are seen, instead of a jump from the raised pose
        public bool low;                              // into the body: whoever is hit folds up
        public float hop, follow;                     // hop: metres she leaves the floor; follow: metres a second she presses after a hit
        public int burn; public bool basic, single, shot;    // shot: it has flown; burn: stacks of burn it gives; basic: of the usual attack; single: meets nobody but the one it is meant for
        public bool critical; public Texts.Kind kind;  // a lucky blow; what its number looks like
        public Vector3 way;                           // of a shot: how it flies; nothing: from where the one stands who sent it
        public bool hand;                             // struck with hand or foot; set where the blow meets somebody (Land)
        public int weight;                            // 0 normal .. 3 finisher: how strong the afterimages are
        public float far;                             // metres in front of her at which it meets somebody, whatever the pose shows; 0: as far as the pose reaches
        public readonly bool Last => basic && weight == 2;          // the end of the chain
        public bool sure; public int bleed; public float silence, rend;          // sure: critical for certain; bleed: stacks it gives; silence, rend: seconds of silence and of defense break
        public bool great;                            // of an ultimate: it interrupts a crushing blow
        public int fate;                              // of a blow in close combat: 1 it will be critical, -1 it will not; settled when it begins, for the one it is aimed at; 0: settled where it lands
        public int rest;                              // a passive counter, after a block (1) or an evade (2): its rest begins when it reaches somebody
    }

    // --- The ground under the feet. The rules know only a flat floor: transform.position. Holes in it (Crater.cs) are only seen, so only what is drawn goes down and up with them.
    float under, late, lag, sinking, laid, yaw; Vector3 stood, slid;
    /// <summary>How far from its place on the flat floor the body is drawn, so that it stands on the drawn ground.</summary>
    public Vector3 Shift { get; private set; }
    /// <summary>Where the body is seen. For everything that is only drawn: bars, texts, rings, flames. Never for distances.</summary>
    public Vector3 Drawn => transform.position + Shift;
    /// <summary>The same for a body of which only the transform is known.</summary>
    public static Vector3 Spot_(Transform t) => t.TryGetComponent(out Fighter f) ? f.Drawn : t.position;
    /// <summary>Height of the ground the body stands on now, metres.</summary>
    public float Seat { get; private set; }

    /// <summary>The body follows the ground: when the floor gives way it falls after it, when it walks over a slope or a rim it goes down and up without a step.</summary>
    void Settle()
    {
        float dt = Time.deltaTime; var at = transform.position; bool rough = Crater.Any || Seat != 0; poser.Rough = rough;
        if (!rough) { stood = at; under = late = lag = sinking = 0; Shift = poser.Shift = Vector3.zero; poser.Seat = poser.Late = 0; return; }
        if (dt > 0)
        {
            float here = Crater.Level(stood), there = Crater.Level(at), way = Flat(at - stood).magnitude; late += here - under; lag += there - here; if (way > 1) late = lag = 0;          // late: the ground has moved; lag: the body has moved
            if (late < 0) { sinking += 30 * dt; late = Mathf.Min(0, late + sinking * dt); } else late = Mathf.Max(0, late - 3 * dt); if (late >= 0) sinking = 0;
            lag = Mathf.MoveTowards(lag, 0, Mathf.Min(Mathf.Max(1.15f, (way / dt - .6f) * .85f) * dt, Mathf.Abs(lag) * (1 - Mathf.Exp(-22 * dt)) + 1e-5f)); under = there; stood = at; Seat = there - late - lag; if (Mathf.Abs(Seat) < 1e-4f) Seat = 0;
        }
        Shift = poser.Shift = Crater.Shift(at, Seat); poser.Seat = Seat; poser.Late = late;
    }

    /// <summary>Whoever lies in a hole lies along its slope. Drawn on the flat floor a slope is a turn.</summary>
    void Lay()
    {
        laid = Mathf.MoveTowards(laid, Lying && poser.Rough ? 1 : 0, Time.deltaTime * 5); if (laid <= 0) { yaw = 0; slid = Vector3.zero; return; }
        var hips = body.GetBoneTransform(HumanBodyBones.Hips); var along = Flat(head.position - hips.position); if (along.magnitude < .15f) return; along = along.normalized; var mid = Flat(hips.position - Shift);
        Vector3 up = mid + along * .50f, down = mid - along * .45f, a = Crater.Shift(up), b = Crater.Shift(down), line = up + a - down - b; float soft = 1 - Mathf.Exp(-12 * Time.deltaTime);
        yaw = Mathf.Lerp(yaw, Mathf.Clamp(Vector3.SignedAngle(along, line, Vector3.up), -40, 40), soft); slid = Vector3.Lerp(slid, Vector3.ClampMagnitude((a + b) / 2 - Crater.Shift(transform.position, Crater.Level(transform.position)), .25f), soft);
        float much = Mathf.SmoothStep(0, 1, laid); hips.SetPositionAndRotation(hips.position + slid * much, Quaternion.AngleAxis(yaw * much, Vector3.up) * hips.rotation);
    }

    static readonly HumanBodyBones[] Arms_ = { HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, HumanBodyBones.LeftMiddleProximal, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, HumanBodyBones.RightMiddleProximal }; Transform[] arms; float rests;
    /// <summary>The recorded fall ends with a hand in the air. Whoever lies lets the arms sink, elbow, hand and fingers one after the other, onto the floor or onto the own body.</summary>
    void Sink()
    {
        rests = Mathf.MoveTowards(rests, Downed && tumble.Now == Tumble.Part.Lies ? 1 : 0, Time.deltaTime * 8);
        if (rests > 0)          // our own pose of lying: only the wrist of the hand on the belly gives in, the fingers never stand up
        {
            arms ??= System.Array.ConvertAll(Arms_, b => body.GetBoneTransform(b)); int h = poser.East ? 2 : 6; if (!arms[h] || !arms[h + 1]) return; var fingers = arms[h + 1].position - arms[h].position; var level = Flat(fingers); if (level.sqrMagnitude < 1e-6f || fingers.y < -.15f * level.magnitude) return;
            arms[h].rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(fingers, level.normalized - Vector3.up * .15f), rests) * arms[h].rotation; return;
        }
        if (current != "fall" || !Lying || Downed) return; var s = body.GetCurrentAnimatorStateInfo(0); float size = transform.lossyScale.y, floor = transform.position.y; if (!hips) hips = body.GetBoneTransform(HumanBodyBones.Hips);
        float high = (hips.position.y - floor) / size, much = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.50f, .85f, s.normalizedTime)) * Mathf.InverseLerp(.50f, .34f, high);          // not a body that is lifted up to rise again
        if (!Alive) Rests(floor, size, Skirted ? Mathf.Max(much, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.20f, .38f, s.normalizedTime)) * Mathf.InverseLerp(.80f, .55f, high)) : much); if (much <= 0) return;
        arms ??= System.Array.ConvertAll(Arms_, b => body.GetBoneTransform(b)); var line = Flat(head.position - hips.position);
        for (int i = 0; i < arms.Length; i++)
        {
            if (i % 4 == 3 || !arms[i] || !arms[i + 1]) continue; Vector3 from = arms[i].position, way = arms[i + 1].position - from; float far = way.magnitude; if (far < .001f) continue;
            var flat = Flat(way); if (flat.magnitude < far * .1f) { flat = Vector3.Cross(line, Vector3.up); if (Vector3.Dot(flat, from - hips.position) < 0) flat = -flat; } flat = flat.normalized;
            if (!Alive && flat.z > .5f) { var down = -line.normalized; flat = Quaternion.AngleAxis(Mathf.Clamp(Vector3.SignedAngle(down, flat, Vector3.up), -40, 40), Vector3.up) * down; }          // an arm that lies pointing away from us looks raised from the high camera: the fallen have it beside the body
            var end = Flat(from + flat * far - hips.position); float along = Mathf.Clamp01(Vector3.Dot(end, line) / Mathf.Max(.001f, line.sqrMagnitude)); bool over = i % 4 != 0 && (end - line * along).magnitude < .17f * size;
            float goal = over ? hips.position.y + .12f * size : floor + (i % 4 == 0 ? .06f : .04f) * size; if (way.y + from.y <= goal) continue;
            float up = Mathf.Clamp((goal - from.y) / far, -.95f, .95f); var to = flat * Mathf.Sqrt(1 - up * up) + Vector3.up * up; arms[i].rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(way, to), much) * arms[i].rotation;
        }
    }

    /// <summary>She wears a short, loose skirt: when she falls, her legs do not fly up but come down with her.</summary>
    protected virtual bool Skirted => false;
    static readonly HumanBodyBones[] Legs_ = { HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.LeftToes, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, HumanBodyBones.RightToes }; Transform[] legs;
    /// <summary>The recorded fall also ends with one leg in the air. The fallen let their legs sink as well, thigh and shin one after the other; a knee may stay a little bent. They come to lie close together: a leg that points away from us would still look raised from above.
    /// The toes stay up: under the floor they would lift the whole body (Stand).</summary>
    void Rests(float floor, float size, float much)
    {
        if (much <= 0) return;
        legs ??= System.Array.ConvertAll(Legs_, b => body.GetBoneTransform(b)); var feet = -Flat(head.position - hips.position).normalized;
        for (int i = 0; i < legs.Length; i++)
        {
            int part = i % 4; if (part == 3 || !legs[i] || !legs[i + 1]) continue; Vector3 from = legs[i].position, way = legs[i + 1].position - from; float far = way.magnitude; if (far < .001f) continue;
            float goal = part == 0 ? Mathf.Min(from.y + way.y, floor + .16f * size) : part == 1 ? floor + .09f * size : from.y + far * .45f; if (part == 2 && from.y + way.y >= goal) continue;          // the shin of a bent leg would go through the floor when its thigh sinks
            float wide = part == 0 ? 9 : 14; var flat = Flat(way); flat = flat.magnitude < far * .2f ? feet : Quaternion.AngleAxis(Mathf.Clamp(Vector3.SignedAngle(feet, flat, Vector3.up), -wide, wide), Vector3.up) * feet;
            float up = Mathf.Clamp((goal - from.y) / far, -.95f, .95f); var to = flat * Mathf.Sqrt(1 - up * up) + Vector3.up * up; legs[i].rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(way, to), much) * legs[i].rotation;
            if (part != 1) continue; way = legs[i + 1].position - from; float least = floor + .08f * size - from.y; if (way.y >= least) continue; flat = Flat(way).normalized; up = Mathf.Clamp(least / far, -.95f, .95f); legs[i].rotation = Quaternion.FromToRotation(way, flat * Mathf.Sqrt(1 - up * up) + Vector3.up * up) * legs[i].rotation;
        }
    }

    /// <summary>The middle of the body, also while it flies or lies.</summary>
    public Vector3 Middle { get { if (!hips) hips = body.GetBoneTransform(HumanBodyBones.Hips); return hips ? hips.position + Vector3.up * (.14f * transform.lossyScale.y) : Drawn + Vector3.up * .7f; } } Transform hips;
    /// <summary>The place nearest to p on the line from the thighs through hips and head, however the body stands, bends or lies.</summary>
    public Vector3 Trunk(Vector3 p) { var a = Middle; if (!hips || !head) return a; a = hips.position; var line = head.position - a; float along = line.sqrMagnitude; return along < .0001f ? a : a + line * Mathf.Clamp(Vector3.Dot(p - a, line) / along, -.35f, 1); }

    /// <summary>Is somewhere else at once, without a way.</summary>
    protected void Place_(Vector3 at) { walker.enabled = false; transform.position = at; walker.enabled = true; walker.detectCollisions = false; }          // switched on again it must not come back as a wall
    /// <summary>For the checks: others would run against this body.</summary>
    public bool Wall => walker.detectCollisions;

    float dizzy, dazed;                               // seconds the stars still circle after a blocked blow; how long that stun was when it began
    public bool Dizzy => dizzy > 0 && Alive;
    /// <summary>Seconds this one is still stunned, and the whole length of that stun. The short flinch after a blow does not count.</summary>
    public float StunLeft => Dizzy ? dizzy : 0;
    public float StunFull => Dizzy ? dazed : 0;
    protected float gone;                             // 0..1, dissolved

    protected virtual void Awake()
    {
        body = GetComponent<Animator>();
        walker = GetComponent<CharacterController>(); walker.detectCollisions = false;          // nobody is a wall for others, least of all the fallen; Apart keeps bodies apart softly
        body.applyRootMotion = false;
        Health = maxHealth;
        head = body.GetBoneTransform(HumanBodyBones.Head); neck = body.GetBoneTransform(HumanBodyBones.Neck);
        look = Quaternion.Inverse(Quaternion.Inverse(head.rotation) * transform.rotation);
        poser = new Poser(body); tumble = new Tumble(body, poser, home); runner = new Runner(poser, transform, set.gait); footwork = new Footwork(poser, transform); pose = Poses.Guard; joints = GetComponent<Joints>(); if (!joints) joints = gameObject.AddComponent<Joints>(); joints.Wake(); poser.Size(true);
        body.SetBool("Swap", true);
        skins = GetComponentsInChildren<SkinnedMeshRenderer>(true); Round(true);
        // Heel and ball of both shoes, taken from the standing rest pose, where the soles lie on the floor.
        foreach (var b in new[] { HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot, HumanBodyBones.LeftToes, HumanBodyBones.RightToes })
        {
            var t = body.GetBoneTransform(b); if (!t) continue;
            var p = t.position; p.y = transform.position.y; soles.Add((t, t.InverseTransformPoint(p)));
        }
        
    }

    const float Against = .95f, Most = .21f;          // how much of the slant is taken back, in parts; how far she leans for it at most: metres to a metre of height
    float against;
    /// <summary>How far she leans against the slant now, along her way, metres to a metre of height.</summary>
    public float Leans { get; private set; }
    /// <summary>The camera looks down from near by: towards the edges of the picture whatever is upright leans outwards, and in a long robe a body then looks as if it sat. She leans a few degrees against it, over feet that stay where they are.</summary>
    /// part: how much of it, 0 to 1; into: a pose the caller owns.
    Pose Upright(Pose p, float dt, float part = 1, Pose into = null)
    {
        var cam = Camera.main; float goal = 0;
        if (cam) { var eye = cam.transform; var to = transform.position - eye.position; float deep = Vector3.Dot(to, eye.forward); if (deep > 4) goal = Mathf.Clamp(Against * Vector3.Dot(to, eye.right) * eye.forward.y / deep, -Most, Most); }
        against = Mathf.Lerp(against, goal, 1 - Mathf.Exp(-6 * dt)); float by = cam ? part * against * Vector3.Dot(transform.forward, cam.transform.right) : 0; Leans = by; if (Mathf.Abs(by) < .002f) return p;
        var q = into == null ? Pose.Mix(p, p, 0) : Pose.Mix(p, p, 0, into); float tips = Mathf.Atan(by) * Mathf.Rad2Deg; q.hip.x += by; q.pelvis += tips; q.chest += tips; q.staff.x += by * q.staff.y; return q;
    }
    /// <summary>For the cloth of a long robe (HealerCloth.cs): off the ground or down.</summary>
    internal bool RobeTumbling => Airborne || Lying;
    readonly List<(Transform bone, Vector3 at)> soles = new();
    public float Sunk { get; private set; }           // how far the recorded pose had a sole below the floor, metres
    /// <summary>What her face shows.</summary>
    public enum Mind { Calm, Ready, Run, Aim, Shout, Clench, Pain, Dodge, Joy, Sly, Gone }
    public virtual Mind Feels => !Alive ? Mind.Gone : stun > 0 ? Mind.Pain : move != null ? skipped && (!landed || held < strike.hold + .12f) ? Mind.Shout : Mind.Aim
        : current switch { "run" => Mind.Run, "block" => Mind.Clench, "dodge" => Mind.Dodge, "win" => Mind.Joy, "rest" => Mind.Calm, _ => Mind.Ready };
    public bool Loud => strike.heavy;
    public string Showing => current ?? move?.name ?? "";

    /// <summary>The recorded moves were made by another body, so a sole can dip below the floor. The whole body is lifted by exactly that much.</summary>
    void Stand()
    {
        float low = 0;
        foreach (var (bone, at) in soles) low = Mathf.Min(low, bone.TransformPoint(at).y - transform.position.y);
        Sunk = -low;
        if (low < 0) body.GetBoneTransform(HumanBodyBones.Hips).position += Vector3.up * -low;
    }

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    protected bool Has(string state) => set.Find(state) != null;

    protected void Play(string state, float blend = .12f, float from = 0)
    {
        if (state == "run" && Planted && !OwnWay) state = "idle";          // held by a light blow it stands, and does not run on the spot
        if (current == state && from == 0) return;
        if (!Has(state)) return;
        current = state;
        // Offsets in seconds are scaled by the animator speed of that moment, so shares of the clip are used instead.
        float now = body.GetCurrentAnimatorStateInfo(0).length;
        started = Time.frameCount;
        // Just turned round: a cut, because a blend from the mirrored side would keep that side and show her back.
        if (flipped == Time.frameCount) { body.Play(state, 0, from / set.Find(state).length); return; }
        body.CrossFade(state, now > .05f && now < 30 ? blend / now : .05f, 0, from / set.Find(state).length);
    }

    /// <summary>The hand or foot that hits. Facing left the whole body is mirrored, so the chest always shows.</summary>
    protected Transform Limb(MoveSet.Move m) => body.GetBoneTransform(Bone(m));

    /// <summary>How far a blow reaches in front of her.</summary>
    protected float Reach(string name)
    {
        if (Poses.Find(name) is not { } b) return set.Find(name).reach;
        if (!reaches.TryGetValue(name, out var far)) reaches[name] = far = poser.Reach(b);
        return far;
    }
    protected float Reach(in Strike s) => s.far > 0 ? s.far : Reach(s.pose != null && Poses.Find(s.pose) != null ? s.pose : s.name);
    readonly Dictionary<string, float> reaches = new();

    /// <summary>The key poses of a blow that only this body has; null: the common ones.</summary>
    protected virtual Blow Own(in Strike s) => null;
    Blow Keys(MoveSet.Move m) => m == move && Own(strike) is { } own ? own : m.end > 0 ? null : (m == move && Poses.Find(strike.pose) is { } named ? named : Poses.Find(m.name));
    static float Ends(MoveSet.Move m) => m.end > 0 ? m.end : m.length; static float Before(MoveSet.Move m) => m.end > 0 ? m.impact - m.raise : Approach;          // where a move is over; seconds of the recording that lead up to a flowing blow
    HumanBodyBones Bone(MoveSet.Move m) => Keys(m) is { } b ? Poser.Bone(b.part, Right || poser.Spirit is { Archer: true }) : Right != m.swap ? m.limb : m.limb switch
    {
        HumanBodyBones.LeftHand => HumanBodyBones.RightHand,
        HumanBodyBones.RightHand => HumanBodyBones.LeftHand,
        HumanBodyBones.LeftFoot => HumanBodyBones.RightFoot,
        HumanBodyBones.LeftLowerLeg => HumanBodyBones.RightLowerLeg,
        HumanBodyBones.RightLowerLeg => HumanBodyBones.LeftLowerLeg,
        _ => HumanBodyBones.LeftFoot,
    };

    // --- Shown to the viewer: body and face are turned towards us, the blow is stretched along the fight line.
    Transform head, neck;
    Quaternion look;                                  // from "looks ahead, upright" to the rotation of the head bone
    float ran, glance;                                // 0..1 running; degrees chest and head may turn to us meanwhile
    float extra;                                      // further degrees towards us, or her back would show
    float turned, facing;                             // degrees towards us; 0..1 face to us
    protected float held;                             // seconds the hit is held
    const float FaceTurn = 52;                        // 0 = pure side view, 90 = straight into the camera
    Vector3 nod, nodding; float height, lift;         // head: degrees down, towards us, to the side, and their speed; last height of the hips; metres off the floor

    /// <summary>Where she holds her head. It gets there on a spring, so it arrives late and swings a little past, like a head on a neck.</summary>
    void Nod(float hipsHeight)
    {
        float dt = Mathf.Min(Time.deltaTime, 1 / 30f), t = Time.time + home * 3; if (dt <= 0) return;
        var goal = move != null ? !skipped ? new Vector3(8, 60, -7) : new Vector3(2, 46, 8)                      // coiled with the chin down, then whipped into the blow
            : current switch
            {
                "run" => new Vector3(0, 20, 0), "block" => new Vector3(8, 48, 5), "dodge" => new Vector3(8, 44, 8), "win" => Glad,
                "rest" => new Vector3(3 + 2 * Mathf.Sin(t * .8f), 54 + 9 * Mathf.Sin(t * .47f), 1.2f * Mathf.Sin(t * .6f)),
                _ => new Vector3(2 + 1.6f * Mathf.Sin(t * 2.1f), 52 + 3 * Mathf.Sin(t * .9f), 1.2f * Mathf.Sin(t * 1.3f)),
            };
        // The neck gives with every step: the head dips when the body comes down.
        goal.x += Mathf.Clamp((height - hipsHeight) / dt * 9, -8, 8); height = hipsHeight;
        nodding += ((goal - nod) * 190 - nodding * 16) * dt; nod += nodding * dt;
    }

    /// <summary>How the head is held in victory: degrees down, towards us, to the side.</summary>
    protected virtual Vector3 Glad => new(-3, 66, 2);
    /// <summary>On a way on which both feet are off the floor: the pose says where they are, no steps.</summary>
    protected virtual bool Skims => false;

    /// <summary>Where the body really looks, for hair and cloth.</summary>
    public Vector3 Front => Quaternion.AngleAxis(Mathf.Lerp(turned + extra, (pose ?? Poses.Guard).twist, posed) * Side + glance * .20f * ran * (1 - posed), Vector3.up) * transform.forward;
    float Side => Right ? 1 : -1;

    static float TurnOf(string state) => state switch { "idle" or "rest" => 12, "block" => 10, "win" => 40, "react" or "body" => 12, _ => 0 };
    static float FaceOf(string state) => state switch { "react" or "body" => .35f, "fall" => 0, "dodge" => .6f, _ => 1 };

    /// <summary>The chibi has a rounder face.</summary>
    void Round(bool on) => Round(skins, on);
    /// <summary>The rounder shapes a body has for the fight.</summary>
    public static void Round(Renderer[] skins, bool on) { foreach (var r in skins) if (r is SkinnedMeshRenderer s) for (int i = 0; i < s.sharedMesh.blendShapeCount; i++) if (s.sharedMesh.GetBlendShapeName(i).EndsWith("Round")) s.SetBlendShapeWeight(i, on ? 100 : 0); }

    /// <summary>How the chibi head is held: level, the eyes on the enemy, never up to the camera.</summary>
    public static Vector3 Gaze(Vector3 nod) => new(nod.x * .5f + 1, nod.y * .8f + 4, nod.z * .6f);

    bool small = true;                                // wears the chibi build of the fight

    void Present()
    {
        joints.Build(small);
        float dt = Time.deltaTime, want = move != null ? move.turn : current == "run" ? set.Find("run").turn : TurnOf(current);          // running: the small error of the recording, so the feet push exactly backwards
        turned = move != null && skipped ? want : Mathf.Lerp(turned, want, 1 - Mathf.Exp(-(move != null ? 30 : 11) * dt));
        facing = Mathf.Lerp(facing, move != null ? 1 : FaceOf(current), 1 - Mathf.Exp(-14 * dt));
        var hips = body.GetBoneTransform(HumanBodyBones.Hips);
        // The recordings are for long legs.
        hips.position = transform.position + (hips.position - transform.position) * poser.Height;
        var q = Quaternion.AngleAxis(turned * Side, Vector3.up);
        hips.SetPositionAndRotation(transform.position + q * (hips.position - transform.position), q * hips.rotation);
        // Whatever the recording does with the trunk: we see her chest, never her back. The blow itself is stretched along the line afterwards.
        extra = 0;
        var wide = body.GetBoneTransform(HumanBodyBones.RightUpperArm).position - body.GetBoneTransform(HumanBodyBones.LeftUpperArm).position; wide.y = 0;
        float upright = current is "fall" or "dodge" || flying ? 0 : Mathf.InverseLerp(.3f, .7f, (body.GetBoneTransform(HumanBodyBones.LeftUpperArm).position - hips.position).normalized.y);
        // Running, hips and legs stay in the line of the run; only chest and head turn a little to us.
        ran = Mathf.MoveTowards(ran, Runs ? 1 : 0, dt * 8);
        float away = Vector3.SignedAngle(transform.forward, Vector3.back, Vector3.up); glance = Mathf.Lerp(glance, Mathf.Clamp(away, -36, 36) * Mathf.InverseLerp(176, 125, Mathf.Abs(away)), 1 - Mathf.Exp(-14 * dt));
        upright *= 1 - ran;
        if (upright > 0 && wide.sqrMagnitude > .002f)
        {
            float open = Vector3.SignedAngle(transform.forward, Vector3.Cross(wide, Vector3.up), Vector3.up) * Side;
            if (open < -140) open += 360;
            extra = Mathf.Clamp(28 - open, 0, 120) * upright;
            q = Quaternion.AngleAxis(extra * Side, Vector3.up);
            hips.SetPositionAndRotation(transform.position + q * (hips.position - transform.position), q * hips.rotation);
        }
        bool up = move != null && strike.hop > 0 && held < strike.hold;
        if (landed && strike.art == Art.Slam) lift = 0; else if (!up) lift = Borne ? hover : Mathf.Max(hover, lift - dt * 3.2f); else if (landed && Vaults) { float down = Mathf.InverseLerp(.1f, .92f, held / strike.hold); lift = strike.hop * (1 - down * down); }          // the flying knee does not hang at the top: it falls while the blow stands
        else if (!landed) { float r = raised / strike.windup; lift = strike.hop * (strike.art == Art.Slam ? r < .82f ? Mathf.Sin(Mathf.PI / 2 * Mathf.InverseLerp(.16f, .44f, r)) + .05f * Mathf.InverseLerp(.44f, .82f, r) : 1.05f * (1 - Mathf.Pow(Mathf.InverseLerp(.82f, 1, r), 2.2f)) : Mathf.Sin(Mathf.PI / 2 * Mathf.InverseLerp(.35f, 1, r))); }          // a slam hangs in the air and falls at once          // the cyclone says the height itself, whoever it lets go falls
        Nod(hips.position.y - transform.position.y);
        if (Dazed()) return;          // Daze.cs
        Stage(hips);

        if (facing < .01f) return;
        var nod_ = nod;
        // The chibi head is large enough to be read: it stays level and never looks up at the sky.
        if (small) nod_ = Gaze(nod_);
        if (Eyes is { } eyes) nod_.y = eyes; nod_.x -= Chin;
        // Lin: chin level however far the back is bent, also through the blows of her usual attacks. Lowered, the slanted camera sees only hair from the side (owner, 28 December 2026: her head "looks weird" facing an enemy sideways); raised to the camera the owner turned it down twice. It comes and goes within a few pictures, so the head never snaps when a blow begins.
        tuck = Mathf.MoveTowards(tuck, (Boxes && (move == null || move != null && (strike.basic || strike.pose is "coverfist" or "evadeblow")) || move == null && Guarded > .5f) && stun <= 0 && Alive ? 1 : 0, Time.deltaTime * 8);
        nod_.x = Mathf.Lerp(nod_.x, Tucked, tuck);
        var aim = Quaternion.LookRotation(Quaternion.AngleAxis(Mathf.Lerp(nod_.y * Side, glance * .80f, ran), Vector3.up) * transform.forward) * Quaternion.Euler(nod_.x, 0, nod_.z * Side) * Quaternion.Inverse(look);
        aim = Quaternion.Slerp(head.rotation, Quaternion.RotateTowards(head.rotation, aim, Boxes ? 90 : 80), facing * .92f);          // a little of the recorded head stays
        if (neck) neck.rotation = Quaternion.Slerp(Quaternion.identity, aim * Quaternion.Inverse(head.rotation), .4f) * neck.rotation;
        head.rotation = aim;
    }

    // --- Key poses. The recordings stay for falling down, resting and the leap back; run (Runner.cs), dodge, stance, blows, guard and being hit are posed by us (Poses.cs).
    /// <summary>Lays key poses over the body, for effects that show it themselves.</summary>
    public Poser Frame => poser;
    protected Poser poser; Pose pose, start; float posed, hurting, beat;            // the pose shown now; the one the blow began in; 0..1 posed instead of recorded; seconds since the last hit taken
    Joints joints;

    /// <summary>A blow of hers that shows light at the limb instead of the fire. True: nothing else is drawn for it.</summary>
    protected virtual bool Shines(Transform limb) => false;

    /// <summary>What has left her hands on a chain says here where it is, in every picture, before it is drawn.</summary>
    protected virtual void Hurls() { }

    /// <summary>Fire on the limbs, for those who have it.</summary>
    protected virtual void Burn() { }

    /// <summary>How she guards herself.</summary>
    protected virtual Pose Shelter => Poses.Cover;
    /// <summary>A pose held for a moment while standing, instead of the stance; null: none.</summary>
    protected virtual Pose Still => null;
    /// <summary>How fast she gets into it, as in ShelterSpeed.</summary>
    protected virtual float StillSpeed => 12; Pose Held_(Pose still, ref float speed) { speed = StillSpeed; return still; }

    /// <summary>Lin holds herself like a boxer; everybody else as before.</summary>
    bool Boxes => this is Hero { job: Job.Warrior };
    bool lightly;          // the last blow that broke something off was not a heavy one
    // Lin after a light hit: her hands stay up (Design/BOXING.md). The face, and the belly.
    static readonly Pose
        LinReel = new() { hip = new(-.25f, .80f), pelvis = -17, turn = 74, chest = -40, twist = 100, lead = new(.62f, .02f, .14f), rear = new(.25f, -.04f, .36f), leadElbow = new(.10f, -1, -.10f), rearElbow = new(-.05f, -1, .35f), leadFoot = new(.35f, 0, -.06f), rearFoot = new(-.38f, 0, .11f), leadHeel = -14, rearHeel = 8, leadKnee = new(1, 0, .20f), rearKnee = new(.45f, 0, 1) },
        LinFold = new() { hip = new(-.29f, .70f), pelvis = 24, turn = 56, chest = 52, twist = 44, lead = new(.52f, -.10f, .14f), rear = new(.27f, -.16f, .34f), leadElbow = new(.10f, -1, -.10f), rearElbow = new(-.05f, -1, .35f), leadFoot = new(.35f, 0, -.06f), rearFoot = new(-.38f, 0, .11f), rearHeel = 26, leadKnee = new(1, 0, .20f), rearKnee = new(.45f, 0, 1) };
    const float Tucked = 0; float tuck;          // degrees her face is down in the guard; a little of the recording comes on top
    protected Pose Stance => Boxes ? Poses.Boxer : Resting;
    /// <summary>The pose of a blow that throws the body back, low: into the belly; and how it staggers after that.</summary>
    protected virtual Pose Reeling(bool low) => low ? Poses.Fold : Poses.Reel; protected virtual Pose Tottering => Poses.Totter;
    /// <summary>The first picture of a push, a throw or a stun; drawn towards somebody; flung down; off the floor, where the speed up or down says which of three poses it is.</summary>
    protected virtual Pose Jolted => Poses.Reel; protected virtual Pose Towed_ => Poses.Towed; protected virtual Pose Flung_ => Poses.Flung;
    protected virtual Pose Airs(float fall) => fall > 0 ? Pose.Mix(Poses.Floats, Poses.Lifted, Mathf.SmoothStep(0, 1, fall / 3)) : Pose.Mix(Poses.Floats, Poses.Falls, Mathf.SmoothStep(0, 1, -fall / 3));
    /// <summary>Whose feet show where she stands when she steps or lands: Lin stands a little wider and shorter than the rest.</summary>
    protected virtual Pose Feet => Boxes ? Poses.Boxer : Poses.Guard;
    /// <summary>The stance of this body, and the same one lower down; it breathes between the two.</summary>
    protected virtual Pose Resting => Poses.Guard; protected virtual Pose Sunken => Poses.Sink; protected virtual Pose Winning => Poses.Salute(beat, goal_);
    /// <summary>What this body does with its arms over a walk or a run.</summary>
    protected virtual Pose Carries(Pose run) => run;
    /// <summary>Metres her body is drawn away from her place, high in the air: the angel who rises and comes down. A look only.</summary>
    protected virtual Vector3 Raised_ => Vector3.zero; public Vector3 Raised => Raised_;
    /// <summary>So much of that way cloth and hair go along; with all of it left behind, the skirt of somebody who falls out of the sky would stand on end.</summary>
    public const float Flies = .97f;
    /// <summary>How fast the body gets into that pose: 24 takes about .12 s, 12 about .25 s.</summary>
    protected virtual float ShelterSpeed => 24;

    /// <summary>The pose of a dodge at this moment, its feet already where they stand; null: no dodge. Eyes: degrees the face is turned to us meanwhile.</summary>
    protected virtual Pose Evading => null; protected virtual float? Eyes => null;
    /// <summary>Degrees her chin is raised in a move of her own; below 0: lowered.</summary>
    protected virtual float Chin => 0;
    /// <summary>The blow that runs is a gesture of her own: Evading shows it from beginning to end, over feet that step as in the stance.</summary>
    protected virtual bool Freely => false; protected Pose Posed => pose ?? Poses.Guard;

    /// <summary>Runs, and nothing else moves the body.</summary>
    public bool Runs => current == "run" && move == null && !flying && (stun <= 0 && Alive || Flees);
    /// <summary>Beaten, and on the way off the court; the pose in which such a one gets up, null: not now.</summary>
    protected virtual bool Flees => false; protected virtual Pose Gathering => null; protected bool flying_ => flying;
    /// <summary>1: a soft run, smaller steps, calmer arms.</summary>
    protected virtual float Softly => 0;
    /// <summary>Metres a second on the own way that not even a push of a neighbour makes more of.</summary>
    protected virtual float Fastest => 99;
    Runner runner; public Runner Legs => runner;

    /// <summary>How far the shield is up, 0 to 1 (Stance.cs): knights only.</summary>
    protected virtual float Guarded => 0;
    /// <summary>The pose of the raised shield, over a body that stands.</summary>
    protected virtual Pose ShieldUp => Poses.ShieldBlock;
    /// <summary>After the pose: what is still to be set of the things held.</summary>
    protected virtual void TurnsHeld() { }
    /// <summary>The same over a walk or a run.</summary>
    protected virtual Pose ShieldRun(Pose run) => Poses.ShieldBlocked(run);
    System.Func<Pose, Pose> carry_;
    /// <summary>How the upper body is held over a walk or a run: everybody moves by the common walk and run, arms swinging (owner, 28 December 2026: "Walk and run motion of lin shouldnt have her hand raise guard"); only a knight keeps the shield before it as far as it is up.</summary>
    Pose Carry(Pose run) => RunStyle(Guarded <= 0 ? Boxes ? Softly > .5f ? run : Bent(run) : Carries(run) : Shielded_(run));
    /// <summary>The guard over a run. A guard that says where a blade points keeps that too.</summary>
    Pose Shielded_(Pose run) { var up = ShieldRun(run); var p = Overlay(run, up, Guarded, false); if (up.aim > 0) { p.staff = up.staff; p.aim = Mathf.Max(p.aim, up.aim * Guarded); } return p; }
    /// <summary>What is her own in the run, on top of that (Character.cs).</summary>
    protected virtual Pose RunStyle(Pose run) => run;
    /// <summary>Her own stride, see Runner.</summary>
    protected virtual (float every, float lift, float wide) Strides => (1, 1, 1);
    /// <summary>Her own walk, see Runner.</summary>
    protected virtual (float stride, float bob, float lift) Gown => (1, 1, 1);
    /// <summary>Lin runs with a rounded back, bent forward like a boxer on the way in; her arms swing (the line above). Walking she stands upright: with this her arms stayed in front of her.</summary>
    static Pose Bent(Pose run) { var p = Pose.Mix(run, run, 0); p.pelvis += 4; p.chest += 6; p.hip.x += .02f; p.lead.x = .1f + (p.lead.x - .1f) * 1.35f; p.rear.x = .1f + (p.rear.x - .1f) * 1.35f; p.hip.y = .84f + (p.hip.y - .84f) * 1.3f; return p; }
    /// <summary>Arms, chest and, standing, the turn of the shoulders of the stance over whatever the body does; legs and hips stay.</summary>
    static Pose Overlay(Pose under, Pose stance, float part, bool standing)
    {
        var p = Pose.Mix(under, under, 0); p.lead = Vector3.Lerp(under.lead, stance.lead, part); p.rear = Vector3.Lerp(under.rear, stance.rear, part); p.leadElbow = Vector3.Lerp(under.leadElbow, stance.leadElbow, part); p.rearElbow = Vector3.Lerp(under.rearElbow, stance.rearElbow, part);
        p.chest = Mathf.Lerp(under.chest, stance.chest, part); if (standing) p.twist = Mathf.Lerp(under.twist, stance.twist, part); p.open = Mathf.Lerp(under.open, 0, part); return p;
    }

    float righted; readonly Pose tall_ = new();
    readonly Pose goal_ = new();          // where a standing body is headed: made anew each picture, held by nobody after it

    void Stage(Transform hips)
    {
        float dt = Time.deltaTime; beat += dt; if (freeze <= 0) hurting += dt;
        var blow = move != null && !Freely ? Keys(move) : null; Pose goal = null; float speed = 12;
        var duck = blow == null && Alive && stun <= 0 ? Evading : null;
        if (blow != null) pose = Throw(blow, out _);
        else if (duck != null) pose = duck;
        else if (Runs) { runner.Tread = Strides; runner.Gown = Gown; pose = runner.Step(pose, Softly, glance, dt, carry_ ??= Carry); }
        else if (Alive && flying) { goal = Airs(fall); speed = 15; }          // thrown up, comes down on the feet
        else if (Alive && stun > 0)
        {
            bool guarded = lightly && Boxes && !Dizzy;          // a light hit: her hands stay up to the end of it
            var first = guarded ? current == "body" ? LinFold : LinReel : Reeling(current == "body"); if (harshly && hurting < .16f) first = Poses.Harsh(first, Stance, guarded ? 1.9f : 1.2f);
            goal = tossed > 0 ? Flung_ : Dizzy && hurting > .22f ? Sway() : hurting < .13f || guarded ? first : Tottering; speed = tossed > 0 ? 18 : hurting < .13f ? 60 : 9;
        }
        else if (Alive && current == "idle") goal = Still is { } still ? Held_(still, ref speed) : Boxes ? Poses.Bounce(beat + home, goal_) : Pose.Mix(Resting, Sunken, .5f + .5f * Mathf.Sin(beat * 7.2f + home * 2), goal_);
        else if (current == "block") { goal = Shelter; speed = ShelterSpeed; if (goal == Poses.Dome) goal = Circle(goal); }
        else if (Gathering is { } gathers) { goal = gathers; speed = 30; }
        else if (current == "win") { goal = poser.Holds ? Upright(Winning, dt) : Winning; speed = 9; }
        if (Guarded > 0 && goal != null && Alive && stun <= 0 && current == "idle") goal = Overlay(goal, ShieldUp, Guarded, true);
        if (Alive && !flying && gave < Settles && hurting >= .13f) speed *= Mathf.Lerp(.2f, 1, gave / Settles);          // down again: the arms are still high and sink with the knees
        if (goal != null && dt > 0) pose = Pose.Mix(pose, goal, 1 - Mathf.Exp(-speed * dt));          // paused, the step is nothing: no new pose for it
        bool own = blow != null || goal != null || duck != null || Runs;
        posed = freeze > 0 && own && posed > 0 && blow == null ? 1 : Mathf.MoveTowards(posed, own ? 1 : 0, dt * (own ? blow != null || duck != null ? 26 : Gathering != null ? 3.5f : 15 : 8));
        if (posed <= 0) { pose = Stance; hips.position += Vector3.up * lift + Shift + Raised_; return; }
        hips.position += Shift + Raised_;
        var shown = blow == null && (current == "idle" || Freely) && !Skims && Raised_ == Vector3.zero ? Stepping(pose) : pose; if (blow == null && Give is > .01f and var give) shown = Sagged(shown, give);
        // Standing, walking or running, everybody leans against the slant of the camera, as Celestia does: near the edge of the picture an upright body looked as if it fell over (owner, 29 December 2026, a critique of the walk).
        if (blow != null) shown = Armslength(shown);
        shown = Lively(shown, blow);
        righted = Mathf.MoveTowards(righted, blow == null && duck == null && Alive && !flying && stun <= 0 && (Runs || current == "idle") ? 1 : 0, dt * 6); Leans = 0; if (righted > 0) shown = Upright(shown, dt, Mathf.SmoothStep(0, 1, righted), tall_);
        poser.Apply(shown, Mathf.SmoothStep(0, 1, posed), lift, Raised_);
        if (blow == null || poser.Holds || poser.Pole != null) return;          // a blade is long enough, and it would grow with the hand
        // The hitting hand or foot comes towards us: it grows, and the limb gets longer than it is.
        Throw(blow, out float out_); out_ *= strike.heavy ? 1 : .75f; if (out_ <= .01f || blow.part is Blow.Part.LeadKnee or Blow.Part.RearKnee) return;
        bool foot = blow.part is Blow.Part.LeadFoot or Blow.Part.RearFoot; var end = body.GetBoneTransform(Bone(move));
        end.parent.localScale *= (1 + (foot ? .13f : .18f) * out_); end.localScale *= (1 + (foot ? .16f : .30f) * out_);
    }

    /// <summary>Diving at a slant, the rear fist first, the legs behind.</summary>
    static readonly Pose Plunge = new() { hip = new(.05f, .98f), pelvis = 48, turn = 40, chest = 66, twist = 20, lead = new(-.55f, .35f, .2f), leadElbow = new(-.6f, .8f, .3f), rear = new(.64f, -.72f, .05f), rearElbow = new(-.4f, .3f, 1), leadFoot = new(-.38f, -.55f, .05f), leadFree = 1, leadHeel = 60, leadKnee = new(1, .1f, .2f), rearFoot = new(-.85f, -.30f, .1f), rearFree = 1, rearHeel = 70, rearKnee = new(.6f, -.8f, .3f) };

    /// <summary>The flying knee: a real jump, with a dip, a push off and a landing.</summary>
    bool Vaults => move != null && strike.hop > .3f && strike.art == Art.None && Keys(move) is { back: not null, way: not null };
    const float Dip = .24f, Off = .40f;          // shares of the wind-up: until then she sinks on both legs; until then the front foot pushes off (the body leaves the floor at .35, Present)

    const float Settles = .16f;                       // seconds after the landing until the body moves at its usual speed again
    float gave = 9;                                   // seconds since the feet came down out of the air
    /// <summary>Down on the feet: they stand from this picture on.</summary>
    void Touch() { gave = 0; if (pose == null || Downed) return; pose = Pose.Mix(pose, pose, 0); pose.leadFree = pose.rearFree = 0; pose.leadFoot.y = pose.rearFoot.y = 0; }
    /// <summary>How far the knees give after a landing on the feet, 0 to 1: quickly down, slower up.</summary>
    float Give { get { const float all = .30f; if (gave >= all || !Alive || flying || Downed) return 0; gave += Time.deltaTime; float t = Mathf.Clamp01(gave / all); return Mathf.Sin(Mathf.PI * Mathf.Pow(t, .55f)); } }
    static Pose Sagged(Pose p, float much)
    {
        var q = Pose.Mix(p, p, 0); q.hip.y = Mathf.Max(.48f, q.hip.y - .26f * much); q.pelvis += 8 * much; q.chest += 16 * much; q.lead.y -= .22f * much; q.rear.y -= .22f * much; return q;
    }

    /// <summary>The blow at this moment: quickly drawn back, there almost at rest but still winding up, thrown within a few pictures and a little too far, held, let go.</summary>
    /// <summary>For the checks and films: every blow is shown as a critical one.</summary>
    public static bool Fateful;
    Pose Throw(Blow b, out float thrown)
    {
        if (Fated) b = Poses.Hard(b); float back = b.wide != null ? .52f : .40f, go = b.wide != null ? b.hit.aim > 0 ? .70f : .80f : .72f, u = raised / strike.windup; thrown = 0;          // a critical one is drawn back longer and thrown faster; it lands at the same moment
        if (strike.art == Art.Crush) return Poses.Slam(b, start, Stance, u, landed, held, held < strike.hold ? 0 : Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0, Mathf.Min(move.length - move.impact, .6f), clock - move.impact) * 1.15f), out thrown);
        if (b.run != null) return Captured(b, u, out thrown);
        if (!landed)
        {
            if (Leaps && u < Fall + .18f)
            {
                // Down on bent knees, off, bent like a bow; then head and fist first along the way of the dive, and only at the floor onto the knee.
                var squat = Poses.Find("hit5").coil; if (u < Crouch) return Pose.Mix(start, squat, Mathf.SmoothStep(0, 1, u / (Crouch * .85f)));
                var arch = Pose.Mix(squat, b.coil, 1 - Mathf.Pow(1 - Mathf.InverseLerp(Crouch, Top, u), 3)); if (u < Fall - .07f) return arch;
                thrown = Mathf.InverseLerp(.93f, 1, u); return Pose.Mix(Pose.Mix(arch, Plunge, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Fall - .07f, .90f, u))), b.hit, thrown);
            }
            if (Vaults)
            {
                if (u < Dip) return Pose.Mix(start, b.coil, Mathf.SmoothStep(0, 1, u / (Dip * .85f))); if (u < Off) return Pose.Mix(b.coil, b.way, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Dip, Off, u)));
                float f = Mathf.InverseLerp(Off, 1, u); thrown = f * f * f; return Pose.Mix(b.way, b.hit, f < .55f ? .58f * Mathf.Sin(f / .55f * Mathf.PI / 2) : .58f + .42f * Mathf.Pow((f - .55f) / .45f, 1.4f));          // up first, the knee is driven in at the top
            }
            if (u < back) return Pose.Mix(start, b.coil, b.back != null ? Mathf.SmoothStep(0, 1, u / back) : 1 - Mathf.Pow(1 - u / back, 3));
            float more = Mathf.InverseLerp(back, go, u); var tight = b.back != null ? Pose.Mix(b.coil, b.way ?? b.hit, (b.way != null ? .48f : .16f) * more) : Pose.Mix(Stance, b.coil, 1 + .10f * more); if (u < go) return tight;
            float t = Mathf.Pow(Mathf.InverseLerp(go, 1, u), 1.35f); thrown = t * t;
            if (b.way == null) return Pose.Mix(tight, b.hit, t);
            return t < .5f ? Pose.Mix(tight, b.way, t * 2) : Pose.Mix(b.way, b.hit, t * 2 - 1);
        }
        float over = 1 + .09f * Mathf.Exp(-held * 11) * Mathf.Cos(held * 30), rest = Mathf.InverseLerp(0, Mathf.Min(move.length - move.impact, .6f), clock - move.impact);
        var out_ = Pose.Mix(b.way ?? b.coil, b.hit, over); if (b.wide != null) out_ = Pose.Mix(out_, b.wide, Mathf.SmoothStep(0, 1, held / strike.hold * 2.5f));          // after the stop it goes on in the way of the turn
        else if (Boxes && b.back == null && b.part is Blow.Part.LeadHand or Blow.Part.RearHand && strike.art == Art.None && !Leaps) out_ = Pose.Mix(out_, Poses.Past(b), Mathf.SmoothStep(0, 1, held / strike.hold));
        float let = held < strike.hold ? 0 : Mathf.SmoothStep(0, 1, rest * 1.15f); thrown = 1 - Mathf.Clamp01(let * 3);
        // A kick is drawn back to the bent knee as soon as it has landed, then the foot goes down; the flying knee comes down on bent legs.
        if (b.back != null)
        {
            bool jump = Vaults; float draw = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(jump ? .25f : .45f, 1, held / strike.hold)) * (jump ? 1 : .45f), bent = jump ? .25f : .40f; thrown *= 1 - draw;
            out_ = Pose.Mix(out_, b.back, draw); return let < bent ? Pose.Mix(out_, b.back, Mathf.SmoothStep(0, 1, let / bent)) : Pose.Mix(b.back, Stance, Mathf.SmoothStep(0, 1, (let - bent) / (1 - bent)));
        }
        // Others over their chamber, not straight down.
        return b.way != null && b.part is Blow.Part.LeadFoot or Blow.Part.RearFoot ? let < .45f ? Pose.Mix(out_, b.way, let / .45f) : Pose.Mix(b.way, Stance, (let - .45f) / .55f) : Pose.Mix(out_, Stance, let);
    }

    /// <summary>A captured blow (LinCapture.cs): quickly into the chamber, a short hang there, thrown within the last pictures; after the hit held, then on along the capture and home.
    /// A critical one is the same run drawn a little further from the stance.</summary>
    Pose Captured(Blow b, float u, out float thrown)
    {
        float big = Fated ? 1.12f : 1;
        Pose At(float k) { int i = Mathf.Min((int)k, b.run.Length - 2); var p = Pose.Mix(b.run[i], b.run[i + 1], Mathf.Clamp01(k - i)); return big > 1 ? Pose.Mix(Stance, p, big) : p; }
        if (!landed)
        {
            float w = u < .35f ? .45f * u / .35f : u < .70f ? .45f + .15f * (u - .35f) / .35f : .60f + .40f * Mathf.Pow(Mathf.InverseLerp(.70f, 1, u), 1.3f);
            float t = Mathf.InverseLerp(.70f, 1, u); thrown = t * t;
            return Pose.Mix(start, At(b.at * w), Mathf.SmoothStep(0, 1, u / .25f));
        }
        float over = 1 + .09f * Mathf.Exp(-held * 11) * Mathf.Cos(held * 30), rest = Mathf.InverseLerp(0, Mathf.Min(move.length - move.impact, .6f), clock - move.impact);
        float let = held < strike.hold ? 0 : Mathf.SmoothStep(0, 1, rest * 1.15f); thrown = 1 - Mathf.Clamp01(let * 3);
        var hit = Pose.Mix(b.run[b.at - 1], b.run[b.at], over);
        return let <= 0 ? hit : let < .7f ? Pose.Mix(hit, At(b.at + (b.run.Length - 1 - b.at) * (let / .7f)), Mathf.SmoothStep(0, 1, let / .2f)) : Pose.Mix(At(b.run.Length - 1), Stance, (let - .7f) / .3f);
    }

    Footwork footwork;
    /// <summary>Footwork: in the stance the feet really step where the body goes, forwards, backwards and sideways. The foot on the floor stays where it is, the other one is lifted and set down ahead.</summary>
    Pose Stepping(Pose at) { footwork.Held = Planted; var p = footwork.Step(at, Feet, Time.deltaTime); pose.leadFoot = Down(p.leadFoot, at.leadFoot); pose.rearFoot = Down(p.rearFoot, at.rearFoot); return p; static Vector3 Down(Vector3 v, Vector3 was) { v.y = was.y; return v; } }          // what comes next begins where the feet really are
    Vector3 stroll;                                   // where the body goes by itself this picture
    /// <summary>The fastest the footwork goes, metres a second. Whoever is faster has to run.</summary>
    public const float Stride = 1.95f;
    /// <summary>For the checks: how fast the body goes without being hit, what of it the feet show, and whether a blow still carries it.</summary>
    public Vector3 Going { get; private set; }
    public Vector3 Steps => stroll;
    /// <summary>For the checks: how fast the neighbours push this body now, metres a second; a blow is under way, or its end.</summary>
    public Vector3 Nudged { get; private set; } public bool Busy_ => move != null;
    /// <summary>A dark star draws it now.</summary>
    public bool Lured_ { get; private set; }
    public bool Expelled { get; private set; }          // a dome is putting it out: no speed of its own
    public bool Carried => freeze > 0 || flying || Borne || push.magnitude > .5f;

    Pose Sway()
    {
        float a = beat * 2.7f + home; var p = Pose.Mix(Tumbles_?.swim ?? Poses.Daze, Poses.Guard, 0);
        p.hip.x += .07f * Mathf.Sin(a); p.chest += 9 * Mathf.Sin(a + .7f); p.pelvis += 5 * Mathf.Sin(a); p.roll = 9 * Mathf.Sin(a * .5f); p.lead.x += .14f * Mathf.Sin(a - .8f); p.rear.x += .14f * Mathf.Sin(a - 1.1f);
        return p;
    }

    /// <summary>Under the dome the palms draw slow circles.</summary>
    Pose Circle(Pose at)
    {
        float a = beat * 5; var p = Pose.Mix(at, at, 0);
        p.lead += new Vector3(-.10f + .10f * Mathf.Cos(a), .16f * Mathf.Sin(a), 0); p.rear += new Vector3(.10f * Mathf.Cos(a + 2.6f), .16f * Mathf.Sin(a + 2.6f), 0); p.twist += 7 * Mathf.Sin(a);
        return p;
    }

    Vector4 light_, drop_; bool shone;

    // The parts of a fighter's picture by name, for the "where" list of the performance check.
    static readonly Unity.Profiling.ProfilerMarker PosePart = new("Fighter pose"), GroundPart = new("Fighter ground and recoil"), JointPart = new("Fighter joints"), LightPart = new("Fighter light and materials"), BurnPart = new("Fighter fire and burns");

    // The values of this body alone (place, dissolving, light) lie in materials of its own. A block of values on each part did the same, but kept the body out of the
    // batcher, which then set a pass for every part and pass of every body.
    Material[] own; Material[][] first;          // own: the copies; first: what each part wore before
    static readonly int StandAt = Shader.PropertyToID("_Stand"), Gone = Shader.PropertyToID("_Gone"), KeyWay = Shader.PropertyToID("_Key"), KeyColour = Shader.PropertyToID("_KeyTone"), DropTo = Shader.PropertyToID("_Drop"), Line = Shader.PropertyToID("_Line");

    void Wear(Vector4 stand, Vector4 tone)
    {
        if (own == null) Copy();
        Dress(own, stand, gone, light_, tone, drop_);
    }
    /// <summary>Where a body stands and how it is lit, for the materials it wears.</summary>
    public static void Dress(Material[] own, Vector4 stand, float gone, Vector4 way, Vector4 tone, Vector4 drop) { foreach (var m in own) { m.SetVector(StandAt, stand); m.SetFloat(Gone, gone); m.SetVector(KeyWay, way); m.SetVector(KeyColour, tone); m.SetVector(DropTo, drop); } }

    /// <summary>At the first picture, when the body wears what it will wear (Arena.Of). One copy of each material for this body. The outline pass of a material without a line
    /// throws every pixel away (Toon.shader, clip): switched off it is one draw less for each, and the picture is the same. The eight parts of a face have none.</summary>
    /// <summary>Another body of the same fighter (FormBody.cs): it is lit, tinted and dissolved like the first one. To be called while she wakes.</summary>
    protected void Joins_(GameObject model) { var more = model.GetComponentsInChildren<SkinnedMeshRenderer>(true); var all = new Renderer[skins.Length + more.Length]; skins.CopyTo(all, 0); more.CopyTo(all, skins.Length); skins = all; }
    void Copy() => own = Copies(skins, out first);
    /// <summary>The same for any body. The caller destroys the copies; worn: what each part wore before.</summary>
    public static Material[] Copies(Renderer[] skins, out Material[][] worn_)
    {
        var made = new Dictionary<Material, Material>(); worn_ = new Material[skins.Length][];
        for (int i = 0; i < skins.Length; i++)
        {
            var worn = worn_[i] = skins[i].sharedMaterials; var mine = new Material[worn.Length];
            for (int k = 0; k < worn.Length; k++)
            {
                if (!worn[k]) continue;
                if (!made.TryGetValue(worn[k], out var m))
                {
                    made[worn[k]] = m = new Material(worn[k]) { name = worn[k].name, hideFlags = HideFlags.DontSave };
                    if (m.HasProperty(Line) && m.GetFloat(Line) < .01f) m.SetShaderPassEnabled("SRPDefaultUnlit", false);
                }
                mine[k] = m;
            }
            skins[i].sharedMaterials = mine;
        }
        var own = new Material[made.Count]; made.Values.CopyTo(own, 0); return own;
    }

    static readonly int Fist0 = Shader.PropertyToID("_Fist0"), Fist1 = Shader.PropertyToID("_Fist1");
    /// <summary>Fists that are alight themselves (Toon.shader): for each the middle of the fist and how far the fire reaches, metres; 0: not burning. Looks only.</summary>
    public void Fists(Vector4 one, Vector4 other) { if (own != null) foreach (var m in own) { m.SetVector(Fist0, one); m.SetVector(Fist1, other); } }

    /// <summary>What a part of this body wears without the values of this moment: the shades are drawn with that, in the plain light.</summary>
    public Material[] PlainOf(Renderer part) { int i = first == null ? -1 : System.Array.IndexOf(skins, part); return i < 0 ? part.sharedMaterials : first[i]; }

    /// <summary>So many lights burn in this body (the Lantern Eater, Toon.shader).</summary>
    protected void Burn_(float lights) { if (own == null) Copy(); foreach (var m in own) m.SetFloat(LampsAt, lights); } static readonly int LampsAt = Shader.PropertyToID("_Lamps");
    protected virtual void OnDestroy() { if (own != null) foreach (var m in own) Destroy(m); }

    void LateUpdate()
    {
        using (PosePart.Auto()) { Flip(); Settle(); Present(); }
        using (GroundPart.Auto()) { Sink(); Lay(); Recoil(); Stand(); }
        using (JointPart.Auto()) joints.Fit(); poser.Blade?.Keep(); poser.Spirit?.Keep(Right); poser.Pole?.Keep(); poser.Wand?.Keep(); if (poser.Axes != null) { Hurls(); poser.Axes.Keep(); } poser.Night?.Keep(); TurnsHeld();
        stretch = Mathf.Lerp(stretch, 0, 1 - Mathf.Exp(-11 * Time.deltaTime));
        // While the picture is frozen on a hit, only the one who was hit trembles.
        float shake = freeze > 0 && stun > 0 ? ((int)(Time.time * 30) % 2 * 2 - 1) * Mathf.Min(.06f, .02f + freeze * .22f) : (shudder -= Time.deltaTime) > 0 ? ((int)(Time.time * 30) % 2 * 2 - 1) * .1f * shudder : 0;
        // The light where they stand: sun or moon if there is a gap in the clouds, else the nearest fire, or a lightning.
        LightPart.Begin();
        Weather.Lit(transform.position, out var way, out var tone, out var drop); float soft = shone ? 1 - Mathf.Exp(-9 * Time.deltaTime) : 1; shone = true; light_ = Vector4.Lerp(light_, way, soft); drop_ = Vector4.Lerp(drop_, drop, soft);
        Wear(new Vector4(Drawn.x, Drawn.z, shake, stretch), tone);
        LightPart.End();
        using (BurnPart.Auto()) { Burn(); Smart(); Drips(); Chills_(); }
        if (echo) { echo = false; if (!SlashDraw.Bare(this)) Fx.Echo(this, Tone, strike.weight); }
        if (smear) { smear = false; if (!SlashDraw.Bare(this)) Fx.Trail(this, Tone, strike.weight); }
        if (!cut || move == null || (Keys(move) ?? (move.end > 0 ? Poses.Find(strike.pose) : null)) is not { } b) return;          // a cut recording takes the fire of the pose that stands in for it
        cut = false;                                  // the thrown pose stands since this picture
        if (Shines(Limb(move))) return;          // light of her own instead of fire (HolyHand.cs)
        var tip = Limb(move).position; var hips = body.GetBoneTransform(HumanBodyBones.Hips).position; var chest = (body.GetBoneTransform(HumanBodyBones.LeftUpperArm).position + body.GetBoneTransform(HumanBodyBones.RightUpperArm).position) / 2;
        bool hand = b.part is Blow.Part.LeadHand or Blow.Part.RearHand; var from = hand ? chest : hips;
        if (Carries(strike)) return;          // the ball of fire on the limb and its trail are the fire of this blow (Flames.cs)
        if (SlashDraw.Takes(this, strike, b.swing, from, Limb(move))) return;          // the rapier of Lielle: one large shape of water (Slashes.cs)
        if (b.swing is { } roll) Fx.Sweep(this, from, tip, roll, strike.weight, Tone); else Fx.Thrusts(this, from, tip, strike.weight, strike.heavy, Tone);
    }

    /// <summary>How light the body is drawn: 0 everything, more = fewer triangles. Faces and the small bodies of the Unquiet stop before they lose their shape.</summary>
    protected void Light(int step) { if (Quality.Now.whole) step = 0; if (step == drawn) return; drawn = step; foreach (var s in skins) if (s is SkinnedMeshRenderer { sharedMesh: { } m }) s.forceMeshLod = (short)Whole(m, Mathf.Min(step, m.lodCount - 1)); }
    static int Whole(Mesh m, int step)
    {
        for (; step > 0; step--) { long corners = 0; for (int i = 0; i < m.subMeshCount; i++) corners += m.GetIndexCount(i, step); if (corners >= 3000 * 3) break; }
        return step;
    }
    int drawn = -1;

    /// <summary>Two models for everybody: the complete grown one (close-ups) or the chibi one (fights). Both hang on the same bones.</summary>
    protected static void Fine(bool on)
    {
        foreach (var f in All)
        {
            bool two = false; foreach (var s in f.skins) two |= s.name == "Full"; if (!two) continue;
            foreach (var s in f.skins) if (s.name is "Full" or "Body") s.gameObject.SetActive(s.name == "Full" == on);
            f.small = !on; f.poser.Size(!on); f.Round(!on);
        }
    }

    /// <summary>The fire that the striking limb carries is the fire of this blow; nothing else is drawn for it.</summary>
    protected virtual bool Carries(in Strike s) => false;

    /// <summary>Colour of smear and afterimage.</summary>
    protected virtual Color Tone => new(.95f, .1f, .16f);

    bool skipped, smear, cut, echo;
    protected float raised;                                     // seconds since the attack began
    const float Approach = .46f;                      // seconds of the recording that lead up to a flowing blow
    const float Hold = .82f, Ahead = .03f;            // share of the wind-up spent in the raised pose; seconds of the clip left after the skip

    /// <summary>The way from the raised pose to the hit is left out, as in drawn fights. Afterimage and smear cover the gap.</summary>
    void Skip()
    {
        skipped = true; smear = true;
        Fx.Shade(this, Tone, 0, 1, false, .42f + .1f * strike.weight, .14f + .1f * strike.weight);
        stretch = strike.art == Art.Crush ? .10f : -.13f;          // long and low, like a drawn dash; the crushing blow grows tall as it rises
        if (Mathf.Abs(strike.step) > .5f) Fx.Dust(transform.position, Aim * -1.6f, 6);
        if (!strike.flow) clock = Mathf.Max(clock, move.impact - Ahead);
        if (strike.flow) return;
        started = Time.frameCount;
        body.Play(strike.name, 0, clock / move.length);
    }

    /// <summary>Way of a flowing blow over its wind-up: at once into the coiled pose, there almost at rest, then all of the rest in a few pictures.</summary>
    static float Dash(float u) => u < .3f ? .40f * Mathf.Sin(u / .3f * Mathf.PI / 2) : u < .68f ? .40f + .08f * (u - .3f) / .38f : .48f + .52f * Mathf.Pow((u - .68f) / .32f, 1.4f);

    /// <summary>The same for a blow that flies: a short crouch, then evenly through the air.</summary>
    static float Soar(float u) => u < .24f ? .06f * u * u / .0576f : .06f + .94f * (u - .24f) / .76f;

    protected void Begin(Strike s)
    {
        var m = set.Find(s.name);
        if (m == null) return;
        strike = s; raised = held = 0; start = pose; Settle_();
        move = m;
        landed = skipped = false;
        // From the raised pose: arm or knee drawn in, clearly seen before the hit.
        clock = s.flow ? Mathf.Max(0, m.impact - Before(m)) : Mathf.Clamp(m.raise, 0, m.impact - .1f);
        if (s.flow && target) Fx.Dust(transform.position, Aim * -1.2f, 4);
        current = null;
        Play(s.name, .05f, Mathf.Max(clock, .0001f));
        if (s.heavy && !Carries(s) && !SlashDraw.Bare(this)) Fx.Charge(Limb(m), m.impact - clock, s.weight, Tone);
    }

    /// <summary>This blow is a leap: crouch, away over the others, a dive onto the place. Glide says how fast the body travels over the floor then; u: share of the wind-up.</summary>
    protected virtual bool Leaps => false;
    protected virtual Vector3 Glide(float u, float dt) => Vector3.zero;
    /// <summary>The parts of a leap, as shares of the wind-up: until then she crouches, is at the top, hangs there and falls.</summary>
    protected const float Crouch = .16f, Top = .46f, Fall = .82f;

    protected void Cancel() { move = null; body.speed = 1; }

    /// <summary>True once the hit is out and the next attack or dodge may cut in.</summary>
    protected bool CanChain => move != null && landed && freeze <= 0 && held >= strike.hold;

    /// <summary>An attack is on its way but has not hit yet.</summary>
    public bool Striking => Alive && move != null && !landed;

    /// <summary>Does this hit come from inside a front angle of so many degrees? Seen from where the body really faces; a blow comes from where the one stands who strikes, a shot against the way it flies.</summary>
    public bool Inside(Fighter by, in Strike s, float angle)
    {
        var from = s.shot && s.way != Vector3.zero ? -s.way : by.transform.position - transform.position; from.y = 0;
        return from.sqrMagnitude < .01f || Vector3.Angle(Aim, from) <= angle / 2;
    }

    /// <summary>True when the blow is stopped or avoided.</summary>
    protected virtual bool Parry(Fighter by, Strike s, Vector3 point) => false;

    /// <summary>Only for checks: so much of the health is left.</summary>
    public void Leave(float share) { if (Alive) Health = maxHealth * share; Ranked.Placed = Time.time; }          // set by hand, like a body that is put somewhere: the checks of the targets look away

    protected void Spend(float damage) => Health = Mathf.Max(1, Health - damage);        // a blocked blow never kills

    /// <summary>A stopped blow: both stand still for a blink, then the defender slides back.</summary>
    protected void Shove(Vector3 speed, float hold) { push = speed; freeze = hold; if (speed != Vector3.zero) stretch = -.06f; }          // whoever does not give way, as in the dome, is not pressed down either

    /// <summary>Pushed off without being hurt.</summary>
    public void Nudge(Vector3 speed) { if (Alive && !Sealed && move == null) push = speed; }

    /// <summary>The real stun, with stars and bar, only for skills: dome, slam, giant fist, a broken dash, lightning. Every one lasts Defence.Held, whatever is asked for. With a push of its own, from Knock on a Throw. Skills use React, which also asks for the immunities of the Move; here are those callers that go by speed.</summary>
    public void Stagger(Vector3 speed, float seconds)
    {
        if (!Alive || Sealed) return; bool clear = Clearheaded; if (!clear) Daze_(false); else { if (speed == Vector3.zero) return; Cancel(); stun = Mathf.Max(stun, .05f); } push = Knocked(speed);
    }

    /// <summary>The mini stun without a blow, where a dash ends: no stars, no word, no damage. It never cuts a longer one.</summary>
    public void Startle(Vector3 speed)
    {
        if (!Alive || Firm) return; if (Clearheaded) { if (speed != Vector3.zero) { Cancel(); push = Knocked(speed); } return; } Cancel(); push = Knocked(speed); stun = Mathf.Max(stun, Defence.Mini); freeze = Mathf.Max(freeze, .06f); if (Dizzy) return; current = null; Play("react", .03f, .0001f); hurting = 0; lightly = true; harshly = false; pose = Boxes ? LinReel : Poses.Reel;
    }

    public void Hurt(Fighter by, Strike s, Vector3 point)
    {
        if (!Alive) return; if (s.rest != 0) by.Reached(s.rest);          // hit, evaded or blocked: it has reached somebody
        if (Safe) { if (Untouched) Texts.Say(this, Texts.Invulnerable, Texts.Event, 3); return; }
        if (!Parry(by, s, point)) Take(by, by.Chance(s, this), point);
    }

    /// <summary>An own passive counter has reached somebody; 1: the one after a block, 2: after an evade.</summary>
    protected virtual void Reached(int rest) { }
    /// <summary>Safe for a reason the player should read, not only because a step aside or a dash is under way.</summary>
    protected virtual bool Untouched => false;
    /// <summary>How often a blow of this one is critical, and how many times the damage it then does.</summary>
    protected virtual (float often, float times) Lucky => (Kit.Often, Kit.Times);
    /// <summary>This blow is critical for sure. It is asked once for every blow that lands.</summary>
    protected virtual bool Certain(Fighter at) => false;
    /// <summary>Whether that is already known when the blow begins; asks only and uses nothing up.</summary>
    protected virtual bool Due(Fighter at, in Strike s) => false;
    /// <summary>Known from the start of the blow: it will be critical for the one it is aimed at. The body shows it with a motion of its own.</summary>
    protected bool Fated => strike.critical || strike.sure || strike.fate > 0 || Fateful && strike.art == Art.None;
    Fighter fateOf;          // whom it is settled for; everybody else this blow meets has a luck of their own
    void Settle_()
    {
        strike.fate = 0; fateOf = target; if (!fateOf || strike.art != Art.None || strike.damage <= 0 || strike.critical || strike.sure) return;
        strike.fate = Due(fateOf, strike) || Random.value < Lucky.often ? 1 : -1;
    }
    /// <summary>Every blow that lands may be critical; burn and bleed never are. It pushes and stuns no harder than usual.</summary>
    Strike Chance(Strike s, Fighter at)
    {
        if (s.damage <= 0 || s.kind is Texts.Kind.Burn or Texts.Kind.Bleed) return s; if (at != fateOf) s.fate = 0; s = Whet(s, at); if (s.critical) { Lucked(true); return s; } var (often, times) = Lucky; if (!s.sure && !Certain(at) && (s.fate != 0 ? s.fate < 0 : Random.value >= often)) { Lucked(false); return s; }
        if (s.force <= 0) s.force = s.damage / Normal; s.damage *= times; s.critical = true; Lucked(true); return s;
    }

    /// <summary>The blow lands and cannot be parried. by is the one who struck, or the struck one itself if it was nobody, like lightning.</summary>
    public void Take(Fighter by, Strike s, Vector3 point)
    {
        Landed?.Invoke(this, by, s); Sound.Struck(this, by, s);
        float comes = Comes(by), force = (s.force > 0 ? s.force : s.damage / by.Normal) * comes, loss = Mathf.Min(Health, Bear(s.damage * comes * Study(by) * by.Dealt * Arena.Pressing)); bool striking = Striking; Health -= loss; Texts.Number(this, loss, s.kind, s.critical); if (by != this) { by.Scored(this, loss); by.Weakens(this); if (Alive && s.burn + by.Sparks(this, s, point) is > 0 and var lit) Sear(by, lit); Wounded(by, s, point); if (s.great) Shaken(by); }
        var away = Flat(transform.position - by.transform.position); away = away == Vector3.zero ? by.Aim : away.normalized;
        bool heavy = s.heavy && (!s.mild && !Firm && !Unmoved && !Breathes || !Alive), through = !(Sealed && Alive) && Breaks(heavy, force, s.Last && by is Hero && this is not Foe { Giant: true }); Met?.Invoke(this, !through ? Impact.Flinch : !Alive ? Impact.Fall : heavy ? Impact.Heavy : Impact.Mini, striking, s);
        bool hard = (s.critical || Fateful) && s.hand && Alive, giant = this is Foe { Giant: true }; if (hard && (giant || Unmovable)) shudder = .22f;
        if (!through) { Spared(); if (hard && !giant && !Sealed && !Unmovable && move == null) push = away * Backwards; if (s.Last && by is Hero && Alive && !Sealed && !Unmovable && this is not Foe { Giant: true }) push = away * s.push * Shoved; Flinch((s.low ? away * -.7f : away) * (hard && !giant ? 1.7f : 1), hard && !giant ? 2 : 1.3f); if (s.hand) Plant(); Fx.Graze(Hits.Land(this, by, s, Impact.Flinch, point, away, by.Tone), away, by.Tone, s.heavy ? 1.5f : 1); return; }
        if (Trodden(by, s, point, away)) return;
        Cancel();
        Face(-away);
        push = Alive && Unmoved ? Vector3.zero : away * s.push * (Alive ? 1 : .5f);      // the last fall stays in the picture
        // Heavy hits throw the body into the air; whoever is up already is kept up by every further hit.
        // The higher it already is, the less it is lifted.
        if (!Firm && !Unmoved || !Alive) launch = (heavy ? Alive ? 3.9f : 4.4f : flying || !Alive ? 2.6f : 0) * Mathf.Clamp01(1.1f - transform.position.y * 1.4f);
        if (flying && launch < 1 && (!Firm && !Unmoved || !Alive)) launch = 1;
        if (launch > 0) { bounced = false; flying = true; stretch = .12f; Fx.Dust(transform.position, away * .8f, s.heavy ? 8 : 0); }
        if (s.heavy) Fx.Shade(this, Tone, .45f, .34f, true, .36f + .1f * s.weight);
        freeze = s.freeze;                            // the body reacts only after the freeze
        stun = Alive ? Mathf.Max(dizzy, heavy ? .95f : flying ? Mathf.Max(stun, Defence.Mini) : Mathf.Max(.05f, Defence.Mini - s.freeze)) : 99;       // a stunned one stays stunned under blows
        current = null;
        // The hurt pose stands from the first picture on and trembles through the freeze; only then the body flies.
        string hurt = !Alive || heavy && !Has("react") ? "fall" : s.low && Has("body") ? "body" : "react"; current = hurt; started = Time.frameCount;
        body.Play(hurt, 0, (hurt == "fall" ? .05f : hurt == "body" ? .2f : .14f) / set.Find(hurt).length); body.speed = 0;
        hurting = 0; lightly = !heavy; harshly = hard; pose = lightly && Boxes ? hurt == "body" ? LinFold : LinReel : Reeling(hurt == "body"); if (hard) pose = Poses.Harsh(pose, Stance, lightly && Boxes ? 1.9f : 1.2f); posed = 1;
        nodding = new Vector3(s.low ? 420 : -420, -160, 260) * (hard ? 1.4f : 1);          // the head is thrown by the blow
        Fx.Hit(Hits.Land(this, by, s, !Alive ? Impact.Fall : heavy ? Impact.Heavy : Impact.Mini, point, away, by.Tone), away, !s.heavy ? 0 : Felt(this, by) < 1 ? 1 : 1 + s.weight, by.Tone);
        FollowCam.Kick((s.heavy ? .26f + .06f * s.weight : .12f) * Felt(this, by));
        OnHurt();
    }

    /// <summary>What a blow, burn or bleed really takes from the health. Somebody may hold it off.</summary>
    protected virtual float Bear(float loss) => loss;
    /// <summary>Takes a loss that was meant for somebody else (Anselm): his own defenses still count, nobody blocks or evades it, and the last of it may bring him down.</summary>
    internal void Bears_(Fighter by, float loss) => Wither(by, loss, Texts.Kind.Hurt);

    protected virtual void OnHurt() { }
    /// <summary>An ultimate has hit this one.</summary>
    protected virtual void Shaken(Fighter by) { }
    /// <summary>A blow has landed and did not stop this one.</summary>
    protected virtual void Spared() { }

    /// <summary>What a blow did to somebody.</summary>
    public enum Impact { Flinch, Mini, Heavy, Fall }
    /// <summary>Only for checks: who was hit, what it did, whether an own blow was on its way, and the blow.</summary>
    public static System.Action<Fighter, Impact, bool, Strike> Met;
    /// <summary>Only for checks: every blow that lands, before anything is shown: who is hit, by whom, the blow.</summary>
    public static System.Action<Fighter, Fighter, Strike> Landed;

    /// <summary>Only for checks: burn or bleed takes health: from whom, whose it is, how much, which.</summary>
    public static System.Action<Fighter, Fighter, float, Texts.Kind> Withered;

    /// <summary>Damage of a normal blow of this one at this moment.</summary>
    public virtual float Normal => 9;

    /// <summary>How much this one takes before a light blow stops it.</summary>
    public virtual Defence Toughness => Defence.Hero;
    const float Shoved = .6f;                         // so much of the push of a last blow is left for whoever cannot be stunned now
    int kept;                                         // blows that have kept it up in the air since it was thrown
    float worn, rested, steady;                       // poise used up; seconds since the last blow that used some; seconds light blows cannot stun
    /// <summary>For the checks: nothing of the poise is used up, and light blows count. Share of a blow that comes through.</summary>
    public bool Unworn => worn <= 0 && steady <= 0;
    public float Open => Comes(null);

    /// <summary>Does this blow stop what the one who is hit does? If not, it is only a flinch.</summary>
    /// <param name="end">The last blow of a hero's chain: it always goes through, however much poise is left. Whoever has just been stunned or is immune to stun keeps the head clear and is only shoved (Shoved).</param>
    bool Breaks(bool heavy, float force, bool end = false)
    {
        if (!Alive) return true; var d = Toughness; if (!heavy && Clearheaded && !flying) return false; if (end) { kept = 0; worn = 0; steady = d.steady; return true; }
        if (!flying || heavy) kept = 0;
        if (!heavy && !(flying && kept++ < 2))        // whoever flies is kept up by two more blows, not for ever
        {
            if (stun > 0 || steady > 0) return false;
            rested = 0; worn += force; if (worn < d.poise && force < d.single) return false;
        }
        worn = 0; steady = d.steady; return true;
    }

    Vector3 jolt, jolting;                            // flinch: degrees chest and head lean away, as a direction over the floor, and their speed
    const float Jolt = 14, Quick = 16;                // degrees of one blow, many at once a third more; how quickly it comes and goes: at its peak after 1 / Quick seconds

    /// <summary>For the checks: chest and head are still jerked by a light blow.</summary>
    public bool Jerked => jolt.magnitude + jolting.magnitude / Quick > .3f;
    /// <summary>A light blow: head and chest are jerked, everything else goes on.</summary>
    void Flinch(Vector3 way, float most = 1.3f) { limit = Mathf.Max(limit, most); jolting = Vector3.ClampMagnitude(jolting + way * (Jolt * Quick * 2.72f), Jolt * Quick * 2.72f * limit); }
    const float Backwards = 1.5f;                     // metres a second a critical blow by hand drives back whoever only flinches: a fifth of a metre in all
    float limit = 1.3f, shudder; bool harshly;        // limit: how many light blows' worth the jerk may be; shudder: seconds a giant still trembles after a critical blow; harshly: the last one that threw it was critical

    // A light blow by hand also holds the feet (owner, 28 December 2026: "Mele Hit that not ministun will not interrupt nor mini stun but should lock target movment for a brief moment to look more realisstic that they being hit").
    // Stays: seconds the body does not walk or run and takes no step, while everything else it does goes on. Between: seconds after that in which the next light blow does not hold it, or three could nail somebody down.
    const float Stays = .2f, Between = .3f;
    float planted, loose;                             // seconds the feet are still held; seconds until a blow may hold them again
    /// <summary>For the checks: a light blow holds the feet.</summary>
    public bool Planted => planted > 0;
    /// <summary>On a way that is a move of its own, a dash or a run-up: light blows do not hold it.</summary>
    protected virtual bool OwnWay => false;
    void Plant()
    {
        if (loose > 0 || !Alive || Safe || Downed || Airborne || Borne || Unmovable || OwnWay || this is Foe { Heavyset: true }) return;
        planted = Stays; loose = Stays + Between; if (current == "run" && move == null) Play("idle", .1f);
    }

    /// <summary>Lays the flinch over whatever the body shows, on a spring that never jumps, however many blows come. In an own blow the chest hardly moves, so the blow keeps its line.</summary>
    void Recoil()
    {
        float dt = Time.deltaTime; if (stun <= 0) steady -= dt; if ((rested += dt) > Toughness.rest) worn = Mathf.Max(0, worn - Toughness.poise / Defence.Refill * dt);
        var pull = jolting + jolt * Quick; float fade = Mathf.Exp(-Quick * dt); jolt = Vector3.ClampMagnitude((jolt + pull * dt) * fade, Jolt * limit); if (!Jerked) limit = 1.3f; jolting = (jolting - pull * (Quick * dt)) * fade;
        float much = jolt.magnitude; if (much < .05f || !Alive) return; var axis = Vector3.Cross(Vector3.up, jolt / much);
        var chest = body.GetBoneTransform(HumanBodyBones.Chest); if (chest) chest.rotation = Quaternion.AngleAxis(much * (move != null ? .3f : 1), axis) * chest.rotation;
        if (neck) neck.rotation = Quaternion.AngleAxis(much * .4f, axis) * neck.rotation; if (head) head.rotation = Quaternion.AngleAxis(much * .6f, axis) * head.rotation;
    }

    /// <summary>The defense number (Stats). Pierce: the part of the other one's number that this one's hits do not meet.</summary>
    protected virtual float Armor => 0; protected virtual float Pierce => 0;
    /// <summary>The part of a hit of this attacker that comes through: the defense, and of the rest what the stacks let through (Stacks.cs). Burn and bleed are not hits.</summary>
    float Comes(Fighter by) => Stats.Passes(Armor, by ? by.Pierce : 0) * Taken;

    /// <summary>In a fight of many only what touches the leader moves the camera.</summary>
    static float Felt(Fighter a, Fighter b) => a == Hero.One || b == Hero.One ? 1 : .25f;

    /// <summary>An own blow, fire or returned shot has hurt somebody; loss: health it cost.</summary>
    protected virtual void Scored(Fighter other, float loss) { }

    /// <summary>Has fallen some time ago and lies on the floor.</summary>
    protected void Lie() { Cancel(); Health = 0; stun = 99; Play("fall", 0, set.Find("fall").length - .05f); }

    /// <summary>On her feet again at once.</summary>
    protected void Recover() { Cancel(); stun = dizzy = freeze = 0; push = Vector3.zero; }

    /// <summary>Health that burn or bleed takes. The last of it falls as a blow of the one who caused it; if that one is gone from the field, as a blow of nobody. Nobody blocks, evades or answers it.</summary>
    void Wither(Fighter by, float loss, Texts.Kind kind)
    {
        loss = Bear(loss * Study(by)); Withered?.Invoke(this, by, Mathf.Min(loss, Health), kind); if (Health > loss) { Health -= loss; Texts.Number(this, loss, kind); return; }
        Safe = false; var last = new Strike { damage = 99, push = 1, weight = 1, kind = kind }; var at = Drawn + Vector3.up * .6f; Take(by ? by : this, last, at);
    }

    /// <summary>Runs the attack and the push. Returns false while the body is frozen, stunned or attacking.</summary>
    protected bool Tick(Vector3 walk)
    {
        float dt = Time.deltaTime; if (dt <= 0) return false;          // paused: a blow divides by this time and would never end
        standing -= dt; planted -= dt; loose -= dt; Clocks(dt); Nudged = Vector3.zero; bool firm = Firm, borne = Carry(dt, out var ride);
        if (freeze > 0)
        {
            freeze -= dt; if (dizzy > 0) stun = Mathf.Max(stun - dt, dizzy);          // the freeze of a blow never makes a stun longer
            body.speed = 0; if (Ousted(dt, out var off_)) Drift(off_, dt); else if (borne) Drift(Outside(ride, dt, true), dt);
            return false;
        }

        push = Vector3.Lerp(push, Vector3.zero, 1 - Mathf.Exp((flying ? -1.2f : -7) * dt));       // little drag in the air, much on the floor
        if (!Alive && !flying) push = Vector3.MoveTowards(push, Vector3.zero, 1.5f * dt);          // the last of it would creep on for a second
        bool free = true; var wish = walk;
        if (stun > 0 || !Alive)          // the fallen never walk, however long they lie
        {
            stun = Mathf.Max(stun - dt, Alive ? dizzy : 0); free = false; body.speed = 1; walk = Vector3.zero;
        }
        else if (move != null)
        {
            free = false;
            walk = Vector3.zero;
            bool still = landed && held < strike.hold;
            if (still) held += dt;
            float speed = still ? .02f : landed ? Mathf.Max(.01f, Mathf.Min(Ends(move) - move.impact, .6f)) / strike.recover
                                 : skipped ? Ahead / (strike.windup * (1 - Hold)) : .35f;     // the raised pose only creeps on
            body.speed = speed;
            // A flowing blow arrives exactly at the end of its wind-up.
            if (strike.flow && !landed) body.speed = speed = Mathf.Max(.02f, (Mathf.Lerp(Mathf.Max(0, move.impact - Before(move)), move.impact, Dash(Mathf.Clamp01((raised + dt) / strike.windup))) - clock) / dt);
            clock += dt * speed;
            if (!landed)
            {
                raised += dt;
                if (!skipped && raised >= strike.windup * Hold) Skip();
                if (strike.flow) { float to = Mathf.Clamp01(raised / strike.windup), from = Mathf.Clamp01((raised - dt) / strike.windup); walk = Aim * (strike.step * (strike.hop > .3f ? Soar(to) - Soar(from) : Dash(to) - Dash(from)) / dt); }        // travels as the legs do
                else if (skipped) walk = Aim * (strike.step / (strike.windup * (1 - Hold)));      // the whole step happens inside the skip
                // The step was measured when the blow began. If the other has come closer since, it ends in front of the body: nobody runs through it and strikes the air behind.
                if (target && !Leaps && Flat(target.transform.position - transform.position) is var gap && Vector3.Dot(gap, Aim) is > 0 and var ahead && gap.magnitude < 3 && Vector3.Dot(walk, Aim) * dt is > 0 and var go_) walk *= Mathf.Clamp01(Mathf.Max(0, ahead - (target.Rim > 0 ? target.Rim : target.Firm ? Stone : Skin)) / go_);
                bool flies = Leaps; if (flies) { walk = Glide(raised / strike.windup, dt); if (!skipped) clock = Mathf.Min(clock, move.impact - Ahead); }          // however short the recording is, she lands at the end of the leap
                if (!skipped && !strike.flow) clock = Mathf.Min(clock, move.impact - Ahead);          // a long wind-up never runs out of its recording
                if (clock >= move.impact) { Land(); if (move == null) return false; if (flies) walk = Vector3.zero; }
            }
            else if (clock >= move.impact + Mathf.Min(Ends(move) - move.impact, .6f)) { Cancel(); free = true; walk = wish; }          // the body goes on in the same picture in which the run or the steps begin
        }
        // Running legs move as fast as the body travels, so the feet do not slide.
        else body.speed = current == "run" && set.Find("run").pace > .5f ? Mathf.Clamp(walk.magnitude / set.Find("run").pace, .5f, 1.6f) : 1;

        if (Planted && move == null && !OwnWay && !Safe) walk = Vector3.zero;          // held by a light blow; Rooted: the neighbours give way instead
        if (launch > 0) { fall = launch; launch = 0; }
        else if (!walker.isGrounded || fall > 0) fall -= 19 * dt;
        else
        {
            if (flying)
            {
                // First touch: up again a little. Second: slide and lie or stand.
                Fx.Dust(transform.position, push * .35f, bounced ? 4 : 9);
                stretch = -.15f; FollowCam.Kick(.02f);
                if (bounced) { flying = false; Touch(); } else { bounced = true; push *= .65f; fall = 1.9f; }
            }
            if (fall <= 0) fall = -1;
        }
        if (flying && push.magnitude > 3) Bowl();
        if (move != null && !flying && !Leaps) walk = Beside(walk);
        var apart = !Safe && !Lying && !borne ? Apart(walk) : Vector3.zero;          // nobody pushes a fallen body along
        if (aside != 0 && !Safe && Vector3.Dot(walk, apart) < 0) walk -= apart * (Vector3.Dot(walk, apart) / apart.sqrMagnitude);          // caught between a dome and the edge: out first, nobody runs against the way out
        // In the stance the feet also step where a neighbour pushes, and both together are never faster than the steps.
        if (move == null && !flying && stun <= 0 && walk.magnitude <= Stride + .01f) { apart = Vector3.ClampMagnitude(walk + apart, Stride) - walk; stroll = walk + apart; } else { stroll = Vector3.zero; if (move == null && !flying && stun <= 0 && walk.magnitude <= Fastest) apart = Vector3.ClampMagnitude(walk + apart, Fastest) - walk; }
        var lure = borne ? Vector3.zero : Lured(dt, ref walk); apart += lure; Lured_ = lure != Vector3.zero;
        bool ousted = Expelled = Ousted(dt, out var off); if (ousted) firm = false;          // out of a dome goes everybody, also who stands firm
        var spot = transform.position; if (firm) walk = push = apart = stroll = Vector3.zero; var go = walk + push; go.y = 0; go += apart; if (ousted) { go = off; walk = stroll = Vector3.zero; if (move == null && stun <= 0) { free = false; body.speed = 1; } } else if (Alive) go = Outside(go, dt, move == null && walk.magnitude > Stride + .01f); if (borne && !ousted && Alive) { go = Outside(ride, dt, true); firm = false; stroll = Vector3.zero; } Going = ousted ? off : walk + apart; Nudged = Alive && !ousted && !borne && !firm ? apart - lure : Vector3.zero;          // what neighbours do to it, not what a dark star does
        walker.Move((go + Vector3.up * fall) * dt);
        var at = transform.position; transform.position = firm ? new Vector3(spot.x, at.y, spot.z) : Kept(at);
        return free;
    }

    // ---------------------------------------------------------------- the dome of an enemy

    /// <summary>Metres around the middle that no living enemy may enter: the edge of an open dome and half a body. 0: no dome.</summary>
    public virtual float Rim => 0;
    /// <summary>The pose of a blow as it fits how close the enemy stands (BladeFighter.cs): a weapon must not arrive as a fist.</summary>
    protected virtual Pose Armslength(Pose p) => p;
    const float Oust = 7;                             // metres a second at most, out of a dome
    Fighter ouster; Vector3 exit;                     // whose dome pushes this one out, and to which place, seen from its middle
    /// <summary>For the checks: a dome pushes this one out now.</summary>
    public bool Pushed => ouster;

    /// <summary>Inside the dome of an enemy: pushed quickly and smoothly to a free place just outside its edge. It hurts nobody, stuns nobody and breaks off no blow. way: metres a second.</summary>
    bool Ousted(float dt, out Vector3 way)
    {
        way = Vector3.zero; Fighter by = null; float deep = .01f;
        if (Alive) foreach (var f in All) if (f.Rim > 0 && !Mates_(f) && f.Rim - Flat(transform.position - f.transform.position).magnitude is var d && d > deep) { deep = d; by = f; }
        if (!by) { ouster = null; return false; }
        if (ouster != by)
        {
            ouster = by; exit = WayOut(by, deep < .15f); if (deep > .15f && Flat(by.transform.position + exit - transform.position) is { sqrMagnitude: > .0001f } off)
            {
                off = off.normalized; Flinch(off); Fx.Dust(transform.position, off * 1.6f, 6); if (move == null && stun <= 0 && Has("react")) { Face(-off); current = null; Play("react", .06f, .0001f); }
            }
        }
        var gap = Flat(by.transform.position + exit - transform.position); float left = gap.magnitude; if (left < .0001f) return false;
        way = gap / left * Mathf.Min(Mathf.Min(Oust, .8f + left * 16), left / dt); push *= Mathf.Exp(-14 * dt); return true;          // an older knock would carry it on into its neighbour
    }

    /// <summary>The nearest place on the edge of that dome which lies on the court and where nobody stands or is being pushed to. close: it is nearly there and only goes straight on.</summary>
    Vector3 WayOut(Fighter by, bool close)
    {
        var mid = Flat(by.transform.position); var from = Flat(transform.position) - mid; float own = from.magnitude < .02f ? Mathf.Atan2(-Aim.z, -Aim.x) : Mathf.Atan2(from.z, from.x), least = 1e9f; var best = from;
        for (int ring = 0; ring < 2; ring++)
            for (int i = 0; i < 24; i++)
            {
                float turn = (i + 1) / 2 * (i % 2 == 0 ? 1 : -1) * Mathf.PI / 12, cost = Mathf.Abs(turn) + ring * 2, a = own + turn; var spot = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * (by.Rim + .02f + ring * .6f); var at = mid + spot;
                if (Mathf.Abs(at.x) > Edge || at.z > Back || at.z < Front_) cost += 100;
                foreach (var f in All)
                {
                    if (f == this || f == by || !f.Alive || f.Lying && !f.Downed) continue; var there = Flat(f.ouster == by ? mid + f.exit : f.transform.position); float near = Flat(there - at).magnitude;
                    if (!close && near < Body + .06f) cost += 4 + 10 * (Body + .06f - near); if (f.Rim > 0 && !Mates_(f) && near < f.Rim) cost += 50;
                }
                if (cost < least) { least = cost; best = spot; }
            }
        return best;
    }

    float round_ = 1, rounded = -9;          // which way it goes round a dome, 1 or -1, and when it last did
    /// <summary>Nobody enters the dome of an enemy: what of the way leads in is taken away, and whoever runs goes round it.</summary>
    Vector3 Outside(Vector3 go, float dt, bool runs)
    {
        foreach (var f in All)
        {
            if (f.Rim <= 0 || Mates_(f)) continue; var off = Flat(transform.position - f.transform.position); float far = off.magnitude; if (far < .01f || Flat(off + go * dt).magnitude >= f.Rim) continue;
            off /= far; float into = Vector3.Dot(go, off), speed = go.magnitude; if (into >= 0) continue; float gap = Mathf.Max(0, far - f.Rim); go -= off * (into + gap / dt);
            if (move != null && -into > speed * .4f) { go = off * Vector3.Dot(go, off); continue; }          // the step of a blow ends there and does not slide along the edge
            if (!runs) continue; var along = Vector3.Cross(Vector3.up, off); float side = Vector3.Dot(go, along);
            if (Time.time - rounded > .25f || Outward(along * round_)) { if (Mathf.Abs(side) < speed * .1f) side = Vector3.Dot(along, new Vector3(-transform.position.x * .1f, 0, (Front_ + Back) / 2 - transform.position.z)); round_ = side < 0 ? -1 : 1; if (Outward(along * round_)) round_ = -round_; }          // chosen once: somebody standing in the way would make it turn round in every picture
            rounded = Time.time; go = Beside(go + along * (round_ * speed - Vector3.Dot(go, along)));
        }
        return go;
    }

    /// <summary>Moves over the floor and stays on the court.</summary>
    protected void Drift(Vector3 way, float dt) { walker.Move(way * dt); transform.position = Kept(transform.position); }

    /// <summary>A flying body knocks over friends it meets and loses speed.</summary>
    void Bowl()
    {
        foreach (var f in All)
        {
            if (f == this || f.Lying || f.Safe || f.Firm || f.Unmoved || f.flying || f.Borne || f.GetType() != GetType()) continue;
            var d = Flat(f.transform.position - transform.position);
            if (d.magnitude > .42f || Vector3.Dot(d, push) < 0 || f.steady > 0 && f.stun <= 0) continue;
            f.Cancel(); f.push = push * .7f; f.launch = 2.4f; f.flying = true; f.bounced = true; f.stun = Mathf.Max(f.stun, Defence.Mini); f.steady = f.Toughness.steady; f.kept = 2;
            f.current = null; f.Play("react", .03f, .0001f);
            Hits.Knock(f, push.normalized); push *= .5f;
            Fx.Dust(f.transform.position, push * .3f, 5); FollowCam.Kick(.12f);
        }
    }

    /// <summary>Its feet carry something else than steps: a blow, a guard, a spell, reeling. A neighbour does not move it then, or it would glide over the floor in that pose; whoever is free goes the whole way instead.</summary>
    public bool Rooted => Alive && !flying && (move != null || stun > 0 || Planted && !OwnWay || current is not ("idle" or "run"));

    /// <summary>The step of a blow does not end in a friend who stands in the way: what of it leads into the body is taken away.</summary>
    Vector3 Beside(Vector3 walk)
    {
        if (walk.sqrMagnitude < .01f) return walk;
        foreach (var f in All) { if (f == this || f == target || !f.Alive || f.Lying || f.flying || f.Safe || f.Borne) continue; var d = Flat(f.transform.position - transform.position); float far = d.magnitude; if (far >= Close_ || far < .01f) continue; d /= far; float into = Vector3.Dot(walk, d); if (into > 0) walk -= d * into; }
        return walk;
    }
    const float Close_ = .44f;                        // metres between two middles from which on a step goes no nearer

    float aside;                                      // 1 or -1: along which side it leaves a place it cannot leave straight
    const float Stone = .80f;                         // metres around somebody who stands firm that stay free
    const float Body = .52f, Elbow = .80f;            // metres between the middles of two bodies that just touch; the wider room enemies leave each other while they surround somebody
    /// <summary>Speed that keeps two bodies from standing inside each other. A dodge may pass through. Friends give way softly and never hold each other up: whoever runs, or walks to its place, is only led past them.</summary>
    Vector3 Apart(Vector3 walk)
    {
        bool calm = !Arena.Fighting, passes = walk.magnitude > Stride + .01f || calm && walk.sqrMagnitude > .01f; var ahead = passes ? walk.normalized : Vector3.zero;
        var v = Vector3.zero; if (flying || Rooted) { aside = 0; return v; } Vector3 out_ = v, open = v; int stones = 0;
        foreach (var f in All)
        {
            if (f == this || f.Lying || f.flying || f.Borne) continue;
            bool friend = Mates_(f); if (!friend && f.Rim > 0) continue;          // its dome keeps this one off, see Ousted
            if (f.Firm && !(friend && calm))
            {
                // It does not give way, so this one goes the whole way, on every side as far.
                var off = Flat(transform.position - f.transform.position); float near = off.magnitude; if (near >= Stone) continue; off = near < .01f ? new Vector3(-Aim.x, 0, -Aim.z) : off / near;
                stones++; out_ += off * ((Stone - near) * 8); open = Vector3.Cross(Vector3.up, off); continue;
            }
            if (f.Safe) continue; var d = Flat(transform.position - f.transform.position); float far = d.magnitude, room = friend && !calm && this is not Hero ? Elbow : Body;
            if (far >= room) continue; var give = (far < .01f ? Vector3.forward * (All.IndexOf(this) > All.IndexOf(f) ? 1 : -1) : d / far) * ((room - far) * (f.Rooted ? 12 : 6));
            if (friend && passes)
            {
                // Nothing of it against the way; straight behind each other they pass on opposite sides.
                float back = Vector3.Dot(give, ahead); if (back < 0) give -= ahead * back; var across = Vector3.Cross(Vector3.up, ahead); float side = Vector3.Dot(d, across);
                give += across * ((side > .02f ? 1 : side < -.02f ? -1 : All.IndexOf(this) > All.IndexOf(f) ? 1 : -1) * (room - far) * 1.5f);
            }
            else if (friend && calm) give *= .5f;
            v += give;
        }
        if (stones == 0) { aside = 0; return v; }
        // At the edge of the court, or between two who stand firm, the way out leads along the side.
        var free = Kerb(out_); if (stones > 1 || free.sqrMagnitude < out_.sqrMagnitude * .5f)
        {
            if (aside == 0 || Outward(open * aside)) aside = Vector3.Dot(open, new Vector3(-transform.position.x * .1f, 0, (Front_ + Back) / 2 - transform.position.z)) < 0 ? -1 : 1;          // chosen once, or it would waver
            free += open * (aside * 1.8f);
        }
        return Vector3.ClampMagnitude(v + free, 5);
    }

    /// <summary>Two who fight each other never stand still: they circle, come closer, draw back. to: the way to the other; wide: how far apart they want to be.</summary>
    protected Vector3 Circle(Vector3 to, float spin, float wide, float speed)
    {
        float t = Time.time + home * 3.7f, far = to.magnitude; if (far < .01f) return Vector3.zero; wide += .30f * Mathf.Sin(t * 1.9f) + .12f * Mathf.Sin(t * 4.3f); to /= far;
        return Vector3.ClampMagnitude(to * Mathf.Clamp((far - wide) * 2.6f, -1.7f, 2.2f) + Vector3.Cross(Vector3.up, to) * (spin * speed * (1 + .35f * Mathf.Sin(t * 1.3f))), Stride);
    }

    protected bool locked;                            // in range of the opponent: circles it instead of running
    /// <summary>Whoever goes for an opponent runs until it is really in range (enter) and only runs again once the other is clearly farther away (leave), so nobody jumps between both at the border.</summary>
    protected bool Lock(float far, float enter, float leave) => locked = far < (locked ? leave : enter);

    /// <summary>Would this way soon end at the edge of the court? way: length 1.</summary>
    protected bool Outward(Vector3 way) { var at = transform.position; return at.z > Back - .3f && way.z > .2f || at.z < Front_ + .3f && way.z < -.2f || at.x > Bound - .3f && way.x > .2f || at.x < -Bound + .3f && way.x < -.2f; }

    /// <summary>Nobody walks against the edge of the court: only the part along it is left.</summary>
    protected Vector3 Kerb(Vector3 v)
    {
        var at = transform.position; if (at.z > Back - .05f && v.z > 0 || at.z < Front_ + .05f && v.z < 0) v.z = 0; if (at.x > Bound - .05f && v.x > 0 || at.x < -Bound + .05f && v.x < 0) v.x = 0; return v;
    }

    /// <summary>The way to run to the goal, around whoever stands in between; otherwise the others would hold the runner back on the spot. to: the way to the goal.</summary>
    protected Vector3 Past(Vector3 to, Fighter goal)
    {
        float left = to.magnitude, bend = 0; if (left < .01f) return Vector3.zero; to /= left; var across = Vector3.Cross(Vector3.up, to);
        foreach (var f in All)
        {
            if (f == this || f == goal || f.Lying || f.Safe) continue; var d = Flat(f.transform.position - transform.position); float ahead = Vector3.Dot(d, to), side = Vector3.Dot(d, across);
            if (ahead > 0 && ahead < Mathf.Min(1.3f, left) && Mathf.Abs(side) < .8f) bend -= Mathf.Sign(side) * (1 - Mathf.Abs(side) / .8f) * 1.3f;
        }
        var way = Kerb(to + across * Mathf.Clamp(bend, -1.3f, 1.3f)); return way.magnitude < .1f ? to : way.normalized;
    }

    /// <summary>Along the floor.</summary>
    protected static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

    /// <summary>The blow is at its end point, whether it met somebody or not.</summary>
    protected virtual void Struck(Strike s) { }

    const float Skin = .36f;                          // metres between the middles of two bodies in close combat
    void Land()
    {
        landed = cut = true;
        if (strike.art == Art.Crush) stretch = -.17f;          // pressed flat by its own weight
        Struck(strike); if (strike.art is Art.Slam or Art.Bolt or Art.Call or Art.Fist or Art.Crush or Art.Own) { freeze = strike.freeze; return; }          // hits all around by itself
        if (move == null) return;                           // the own shot met a barrier at once and threw this one off
        var bone = Limb(move);
        var point = bone ? bone.position : Drawn + Vector3.up + Aim * Reach(strike);
        foreach (var other in All.ToArray())
        {
            if (other == this || !other.Alive || Mates_(other)) continue;
            var to = Flat(other.transform.position - transform.position);
            // Bodies that touch are hit from every side; the one the blow was meant for may have drawn back a little.
            bool meant = other == target; if (strike.single && !meant) continue; float away = to.magnitude - Mathf.Max(0, other.Rim - Stone);          // a blow at a dome ends at its edge
            if (away > Reach(strike) + (meant && this is Hero ? .75f : .6f) || to.magnitude > (meant ? .6f : .3f) && Vector3.Angle(Aim, to) > (strike.heavy ? 80 : 50)) continue;
            float health = other.Health;
            var blow = strike; blow.hand = strike.art != Art.Wave; other.Hurt(this, blow, point);
            if (strike.single && other.Health < health) Pinned(other, point);
            if (other.Health < health) { bool through = other.Stunned; freeze = strike.freeze * (through ? 1 : .6f); echo = strike.weight > 0; push = Aim * (strike.follow * (through ? 1 : .3f)); }          // who only flinches is not driven back, so she does not press after
            if (move == null) return;                       // thrown off by a perfect block
        }
    }

    /// <summary>On the same side: the same kind of body, or on the same flank (Ranked). The golden soldiers of the captain (Follower.cs) are no hero, yet no blow of a hero hits them and no dome of a hero pushes them.</summary>
    protected bool Mates_(Fighter f) => f.GetType() == GetType() || this is Ranked a && f is Ranked b && a.Camp == b.Camp;

    /// <summary>Nearest living opponent, or null. With a direction only those on that side count.</summary>
    protected Fighter Nearest(float range, Vector3 side = default)
    {
        Fighter best = null;
        foreach (var f in All)
        {
            if (!f.Alive || Mates_(f)) continue;
            var to = Flat(f.transform.position - transform.position); float d = to.magnitude;
            if (d < range && (side == Vector3.zero || Vector3.Dot(side.normalized, to) >= d * .35f)) { range = d; best = f; }
        }
        return best;
    }

    /// <summary>Runs in a direction: here the body turns all the way, so the legs always run where she goes.</summary>
    protected void Head(Vector3 dir)
    {
        dir.y = 0; if (dir.sqrMagnitude < .0025f) return;
        Aim = dir.normalized; transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(Aim), 900 * Time.deltaTime);
    }

    /// <summary>Goes for a direction. The body itself never turns quite away from us or straight to us, so the pose stays clear.</summary>
    protected void Face(Vector3 dir)
    {
        dir.y = 0; if (dir.sqrMagnitude < .0025f) return;
        Aim = dir.normalized; float x = Mathf.Abs(Aim.x) < .12f ? left ? -.12f : .12f : Aim.x;
        transform.rotation = Quaternion.LookRotation(new Vector3(Mathf.Sign(x) * Mathf.Max(.62f, Mathf.Abs(x)), 0, Aim.z * .75f));
        Flip();
    }

    bool left; int started = -1, flipped = -1;        // which way the pose looks; the frames of the last start of a move and of the last turn

    /// <summary>The pose is mirrored in the same moment as the body turns, or her back would show.
    /// A running move keeps the side it began with, so it is started again at the same point.</summary>
    void Flip()
    {
        bool now = transform.forward.x < (left ? .15f : -.15f);          // running straight up or down keeps its side
        if (now == left) return;
        left = now; poser.East = !now; if (Runs) { var was_ = pose; pose = pose?.Flipped(); if (poser.Spirit != null) pose = pose?.Armed(was_); runner.Flip(); } else if (poser.Blade != null) { pose = pose?.Crossed(); start = start?.Crossed(); } footwork.Flip(); flipped = Time.frameCount; body.SetBool("Mirror", now); body.SetBool("Swap", !now);
        if (started == Time.frameCount) return;       // a move that begins in this frame takes the new side by itself
        var s = body.IsInTransition(0) ? body.GetNextAnimatorStateInfo(0) : body.GetCurrentAnimatorStateInfo(0);
        body.Play(s.fullPathHash, 0, s.normalizedTime);
    }
}
