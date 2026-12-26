using System.Collections.Generic;
using UnityEngine;

/// <summary>Shared body of hero and enemy: moves, hit freeze, push, health.</summary>
[RequireComponent(typeof(Animator), typeof(CharacterController))]
public class Fighter : MonoBehaviour
{
    public static readonly List<Fighter> All = new();
    public const float Edge = 14;                     // the fight runs along x, this far to each side

    public MoveSet set;
    public float maxHealth = 100;
    public float home;                                // the row (z) where this fighter belongs

    public float Health { get; private set; }
    public bool Alive => Health > 0;
    public bool Safe { get; protected set; }          // cannot be hit (dodging)
    public bool Stunned => stun > 0;

    protected Animator body;
    protected CharacterController walker;
    protected MoveSet.Move move;                      // attack that is playing
    protected float clock;                            // second inside that clip
    protected bool landed;

    Strike strike;
    float freeze, stun, fall;
    Vector3 push;
    protected Fighter target;                         // whom the attack is meant for: the skip also crosses to that row
    protected float row;                              // the row to go to now
    float stretch;                                    // drawn taller (+) or flatter (-), swings back to 0
    float launch;                                     // upward speed waiting to be used
    bool bounced = true, flying;
    float cross;                                      // speed between the rows during a skip
    Renderer[] skins; MaterialPropertyBlock place;
    float calm;                                       // 0..1, standing on guard: the rear fist sinks from the mouth to the chest
    float low;                                        // 0..1, how deep she is in the running posture
    const float Drop = .19f, Lean = 33;               // share of the leg length the hips sink, degrees the body leans forward
    protected string current;                         // name of the move that is shown

    /// <summary>What a special blow does besides hitting.</summary>
    public enum Art { None, Wave, Lava, Phoenix }

    /// <summary>How one attack is played: seconds before the hit, seconds after it, strength.</summary>
    public struct Strike
    {
        public string name;
        public float windup, hold, recover, damage, freeze, push, step;       // hold: the stretched pose stands still this long, so everybody sees the hit
        public bool heavy, stay;                      // stay: struck from where she stands, for blows that fly by themselves
        public Art art;
        public bool flow;                             // the recorded steps into the blow are seen, instead of a jump from the raised pose
        public bool low;                              // into the body: whoever is hit folds up
        public float hop, follow;                     // hop: metres she leaves the floor; follow: metres a second she presses after a hit
        public int weight;                            // 0 normal .. 3 finisher: how strong the afterimages are
    }

    float dizzy;                                      // seconds the stars still circle after a blocked blow
    public bool Dizzy => dizzy > 0 && Alive;
    protected float gone;                             // 0..1, dissolved

    protected virtual void Awake()
    {
        body = GetComponent<Animator>();
        walker = GetComponent<CharacterController>();
        body.applyRootMotion = false;
        Health = maxHealth;
        head = body.GetBoneTransform(HumanBodyBones.Head); neck = body.GetBoneTransform(HumanBodyBones.Neck);
        look = Quaternion.Inverse(Quaternion.Inverse(head.rotation) * transform.rotation);
        body.SetBool("Swap", true);
        row = home; skins = GetComponentsInChildren<SkinnedMeshRenderer>(true); place = new MaterialPropertyBlock();
        // Heel and ball of both shoes, taken from the standing rest pose, where the soles lie on the floor.
        foreach (var b in new[] { HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot, HumanBodyBones.LeftToes, HumanBodyBones.RightToes })
        {
            var t = body.GetBoneTransform(b); if (!t) continue;
            var p = t.position; p.y = transform.position.y; soles.Add((t, t.InverseTransformPoint(p)));
        }
    }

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

    HumanBodyBones Bone(MoveSet.Move m) => transform.forward.x >= 0 != m.swap ? m.limb : m.limb switch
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
    float extra;                                      // further degrees towards us, or her back would show
    float turned, facing, straight, held;             // degrees towards us; 0..1 face to us; 0..1 limb stretched; seconds the hit is held
    MoveSet.Move stretched;                           // the move whose limb is stretched
    const float FaceTurn = 52;                        // 0 = pure side view, 90 = straight into the camera
    Vector3 nod, nodding; float height, lift;         // head: degrees down, towards us, to the side, and their speed; last height of the hips; metres off the floor

    /// <summary>Where she holds her head. It gets there on a spring, so it arrives late and swings a little past, like a head on a neck.</summary>
    void Nod(float hipsHeight)
    {
        float dt = Mathf.Min(Time.deltaTime, 1 / 30f), t = Time.time + home * 3; if (dt <= 0) return;
        var goal = move != null ? !skipped ? new Vector3(8, 60, -7) : new Vector3(2, 46, 8)                      // coiled with the chin down, then whipped into the blow
            : current switch
            {
                "run" => new Vector3(6, 42, 0), "block" => new Vector3(8, 48, 5), "dodge" => new Vector3(8, 44, 8), "win" => new Vector3(-3, 66, 7),
                "rest" => new Vector3(3 + 2 * Mathf.Sin(t * .8f), 54 + 9 * Mathf.Sin(t * .47f), 3 * Mathf.Sin(t * .6f)),
                _ => new Vector3(2 + 1.6f * Mathf.Sin(t * 2.1f), 52 + 3 * Mathf.Sin(t * .9f), 2.5f * Mathf.Sin(t * 1.3f)),
            };
        // The neck gives with every step: the head dips when the body comes down.
        goal.x += Mathf.Clamp((height - hipsHeight) / dt * 9, -8, 8); height = hipsHeight;
        nodding += ((goal - nod) * 190 - nodding * 16) * dt; nod += nodding * dt;
    }

    /// <summary>Where the body really looks, for hair and cloth.</summary>
    public Vector3 Front => Quaternion.AngleAxis((turned + extra) * Side, Vector3.up) * transform.forward;
    float Side => transform.forward.x >= 0 ? 1 : -1;

    static float TurnOf(string state) => state switch { "idle" or "rest" => 12, "block" => 10, "run" => 14, "win" => 40, "react" or "body" => 12, _ => 0 };
    static float FaceOf(string state) => state switch { "react" or "body" => .35f, "fall" => 0, "dodge" => .6f, _ => 1 };

    void Present()
    {
        float dt = Time.deltaTime, want = move != null ? move.turn : TurnOf(current);
        turned = move != null && skipped ? want : Mathf.Lerp(turned, want, 1 - Mathf.Exp(-(move != null ? 30 : 11) * dt));
        facing = Mathf.Lerp(facing, move != null ? 1 : FaceOf(current), 1 - Mathf.Exp(-14 * dt));
        bool shown = move != null && skipped && (!landed || held < strike.hold);
        straight = Mathf.MoveTowards(straight, shown ? 1 : 0, dt * (shown ? 40 : 9));
        if (move != null) stretched = move;

        var hips = body.GetBoneTransform(HumanBodyBones.Hips);
        var q = Quaternion.AngleAxis(turned * Side, Vector3.up);
        hips.SetPositionAndRotation(transform.position + q * (hips.position - transform.position), q * hips.rotation);
        // Whatever the recording does with the trunk: we see her chest, never her back. The blow itself is stretched along the line afterwards.
        extra = 0;
        var wide = body.GetBoneTransform(HumanBodyBones.RightUpperArm).position - body.GetBoneTransform(HumanBodyBones.LeftUpperArm).position; wide.y = 0;
        float upright = current is "fall" or "dodge" || flying ? 0 : Mathf.InverseLerp(.3f, .7f, (body.GetBoneTransform(HumanBodyBones.LeftUpperArm).position - hips.position).normalized.y);
        if (upright > 0 && wide.sqrMagnitude > .002f)
        {
            float open = Vector3.SignedAngle(transform.forward, Vector3.Cross(wide, Vector3.up), Vector3.up) * Side;
            if (open < -140) open += 360;
            extra = Mathf.Clamp(28 - open, 0, 120) * upright;
            q = Quaternion.AngleAxis(extra * Side, Vector3.up);
            hips.SetPositionAndRotation(transform.position + q * (hips.position - transform.position), q * hips.rotation);
        }
        bool up = move != null && strike.hop > 0 && held < strike.hold;
        if (!up) lift = Mathf.Max(0, lift - dt * 3.2f); else if (!landed) lift = strike.hop * Mathf.Sin(Mathf.PI / 2 * Mathf.InverseLerp(.35f, 1, raised / strike.windup));
        Nod(hips.position.y - transform.position.y);
        Accent();
        hips.position += Vector3.up * lift;
        if (straight > 0 && stretched != null && stretched.limb is not (HumanBodyBones.LeftLowerLeg or HumanBodyBones.RightLowerLeg)) Stretch(Bone(stretched), straight);

        if (facing < .01f) return;
        var aim = Quaternion.LookRotation(Quaternion.AngleAxis(nod.y * Side, Vector3.up) * transform.forward) * Quaternion.Euler(nod.x, 0, nod.z * Side) * Quaternion.Inverse(look);
        aim = Quaternion.Slerp(head.rotation, Quaternion.RotateTowards(head.rotation, aim, 80), facing * (current == "run" ? .85f : .92f));          // a little of the recorded head stays
        if (neck) neck.rotation = Quaternion.Slerp(Quaternion.identity, aim * Quaternion.Inverse(head.rotation), .4f) * neck.rotation;
        head.rotation = aim;
    }

    /// <summary>Opens elbow or knee, so the recorded blow ends in one clear line that is not shortened by depth.</summary>
    void Stretch(HumanBodyBones end, float share)
    {
        bool foot = end is HumanBodyBones.LeftFoot or HumanBodyBones.RightFoot, l = end is HumanBodyBones.LeftFoot or HumanBodyBones.LeftHand;
        var a = body.GetBoneTransform(foot ? l ? HumanBodyBones.LeftUpperLeg : HumanBodyBones.RightUpperLeg : l ? HumanBodyBones.LeftUpperArm : HumanBodyBones.RightUpperArm);
        var b = body.GetBoneTransform(foot ? l ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg : l ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm);
        var c = body.GetBoneTransform(end);
        var way = c.position - a.position; way.z = 0;
        way = Vector3.Slerp(way.normalized, transform.forward, foot ? .1f : .6f).normalized;
        a.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(b.position - a.position, way), share) * a.rotation;
        b.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(c.position - b.position, way), share) * b.rotation;
    }

    // --- The accent: what drawn fights add to a recorded blow. Coiled before it, thrown into one long line with it, a little too far, then settling.
    float accent, accenting, bent, bending;           // -1 coiled .. 0 .. 1 thrown (over 1 for a blink); the same for a body that is hit
    static readonly HumanBodyBones[] Limbs = { HumanBodyBones.LeftLowerArm, HumanBodyBones.RightLowerArm, HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot };

    void Accent()
    {
        float dt = Mathf.Min(Time.deltaTime, 1 / 30f);
        foreach (var b in Limbs) body.GetBoneTransform(b).localScale = Vector3.one;
        bool hit = move != null && skipped && (!landed || held < strike.hold);
        if (hit && accent < 1 && accenting < 14) { accent = Mathf.Max(accent, .55f); accenting = 14; }        // no way in between
        float goal = hit ? 1 : move != null && !landed ? -1 : 0;
        accenting += ((goal - accent) * (hit ? 620 : 260) - accenting * (hit ? 26 : 30)) * dt; accent += accenting * dt;
        bending += ((0 - bent) * 70 - bending * 13) * dt; if (freeze <= 0) bent += bending * dt;
        Vector3 ahead = transform.forward, axis = Vector3.Cross(ahead, Vector3.up);                              // + turns the trunk backwards
        Transform spine = body.GetBoneTransform(HumanBodyBones.Spine), chest = body.GetBoneTransform(HumanBodyBones.Chest), hips = body.GetBoneTransform(HumanBodyBones.Hips);
        void Bow(float degrees) { var q = Quaternion.AngleAxis(degrees * .5f, axis); spine.rotation = q * spine.rotation; if (chest) chest.rotation = q * chest.rotation; }
        if (Mathf.Abs(bent) > .01f) { Bow(34 * bent); hips.position -= ahead * (.05f * bent); }
        if (stretched == null || Mathf.Abs(accent) < .01f) return;
        bool hand = stretched.limb is HumanBodyBones.LeftHand or HumanBodyBones.RightHand, foot = stretched.limb is HumanBodyBones.LeftFoot or HumanBodyBones.RightFoot;
        float force = strike.heavy ? 1 : .75f, a = accent * force;
        if (a < 0)
        {
            Bow(hand ? -a * 15 : a * 9); hips.position += (Vector3.down * .05f - ahead * .07f) * -a;                      // sinks and draws back before it goes off
            return;
        }
        var end = Bone(stretched); bool left = end is HumanBodyBones.LeftFoot or HumanBodyBones.LeftHand or HumanBodyBones.LeftLowerLeg;
        if (foot)
        {
            // The whole body falls away from the kick over the standing foot, the trunk still further, the free arm swings behind.
            var stand = body.GetBoneTransform(left ? HumanBodyBones.RightFoot : HumanBodyBones.LeftFoot).position;
            var q = Quaternion.AngleAxis(9 * a, axis); hips.SetPositionAndRotation(stand + q * (hips.position - stand), q * hips.rotation);
            Bow(27 * a);
        }
        else Bow(hand ? -13 * a : 17 * a);
        Fling(hand ? left : !left, hand, Mathf.Clamp01(a));
        // Hand or foot comes towards us and grows, the limb gets longer than it is.
        if (!foot && !hand) return;
        body.GetBoneTransform(foot ? left ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg : left ? HumanBodyBones.LeftLowerArm : HumanBodyBones.RightLowerArm).localScale = Vector3.one * (1 + (foot ? .13f : .17f) * a);
        body.GetBoneTransform(end).localScale = Vector3.one * (1 + (foot ? .16f : .30f) * a);
    }

    /// <summary>The free arm swings back as a counterweight, further than in the recording.</summary>
    void Fling(bool right, bool punch, float share)
    {
        var a = body.GetBoneTransform(right ? HumanBodyBones.RightUpperArm : HumanBodyBones.LeftUpperArm); var b = body.GetBoneTransform(right ? HumanBodyBones.RightLowerArm : HumanBodyBones.LeftLowerArm); var c = body.GetBoneTransform(right ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand);
        var way = (-transform.forward + Vector3.up * (punch ? -.45f : -.15f) + Vector3.back * .25f).normalized;
        a.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(b.position - a.position, way), share * .8f) * a.rotation;
        var fore = punch ? (transform.forward * .8f + Vector3.up * .5f + Vector3.back * .3f).normalized : (way + Vector3.up * .55f).normalized;        // a punch chambers the other fist at the ribs
        b.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(c.position - b.position, fore), share * .8f) * b.rotation;
    }

    void LateUpdate()
    {
        Flip();
        Present();
        Stand();
        stretch = Mathf.Lerp(stretch, 0, 1 - Mathf.Exp(-11 * Time.deltaTime));
        // While the picture is frozen on a hit, only the one who was hit trembles.
        float shake = freeze > 0 && stun > 0 ? (Time.frameCount / 2 % 2 * 2 - 1) * Mathf.Min(.06f, .02f + freeze * .22f) : 0;
        place.SetVector("_Stand", new Vector4(transform.position.x, transform.position.z, shake, stretch));
        place.SetFloat("_Gone", gone);
        foreach (var s in skins) s.SetPropertyBlock(place);
        if (echo) { echo = false; Fx.Echo(this, Tone, strike.weight); }
        if (!smear) return;
        smear = false;                                // the new pose stands since this frame
        Fx.Trail(this, Tone, strike.weight);
        if ((move ?? smearMove).limb is not (HumanBodyBones.LeftHand or HumanBodyBones.RightHand)) Fx.Sweep(this, Limb(move ?? smearMove), strike.weight, Tone);
        else Fx.Punch(Limb(move ?? smearMove), transform, strike.weight, strike.heavy, Tone);
    }

    /// <summary>Shows the complete body (close-ups) or the simple one (fights). Both hang on the same bones.</summary>
    protected void Fine(bool on)
    {
        bool two = false; foreach (var s in skins) two |= s.name == "Full"; if (!two) return;
        foreach (var s in skins) if (s.name is "Full" or "Body") s.gameObject.SetActive(s.name == "Full" == on);
    }

    /// <summary>Colour of smear and afterimage.</summary>
    protected virtual Color Tone => new(.95f, .1f, .16f);

    bool skipped, smear, echo;
    float raised;                                     // seconds since the attack began
    MoveSet.Move smearMove;
    const float Approach = .46f;                      // seconds of the recording that lead up to a flowing blow
    const float Hold = .82f, Ahead = .03f;            // share of the wind-up spent in the raised pose; seconds of the clip left after the skip

    /// <summary>The way from the raised pose to the hit is left out, as in drawn fights. Afterimage and smear cover the gap.</summary>
    void Skip()
    {
        skipped = true; smear = true; smearMove = move;
        Fx.Shade(this, Tone, 0, 1, false, .42f + .1f * strike.weight, .14f + .1f * strike.weight);
        stretch = -.13f;                              // long and low, like a drawn dash
        if (Mathf.Abs(strike.step) > .5f) Fx.Dust(transform.position, transform.forward * -1.6f, 6);
        if (!strike.flow) clock = Mathf.Max(clock, move.impact - Ahead);
        if (target) row = target.transform.position.z - .1f;                // a little nearer to us, so the attacker is in front
        cross = Mathf.Abs(row - transform.position.z) / (strike.windup * (1 - Hold) * .7f);
        if (strike.flow) return;
        started = Time.frameCount;
        body.Play(strike.name, 0, clock / move.length);
    }

    /// <summary>Way of a flowing blow over its wind-up: at once into the coiled pose, there almost at rest, then all of the rest in a few pictures.</summary>
    static float Dash(float u) => u < .3f ? .40f * Mathf.Sin(u / .3f * Mathf.PI / 2) : u < .68f ? .40f + .08f * (u - .3f) / .38f : .48f + .52f * Mathf.Pow((u - .68f) / .32f, 1.4f);

    protected void Begin(Strike s)
    {
        var m = set.Find(s.name);
        if (m == null) return;
        strike = s; raised = held = 0;
        move = m;
        landed = skipped = false;
        // From the raised pose: arm or knee drawn in, clearly seen before the hit.
        clock = s.flow ? Mathf.Max(0, m.impact - Approach) : Mathf.Clamp(m.raise, 0, m.impact - .1f);
        if (s.flow && target) { row = target.transform.position.z - .1f; cross = Mathf.Abs(row - transform.position.z) / s.windup; Fx.Dust(transform.position, transform.forward * -1.2f, 4); }
        current = null;
        Play(s.name, .05f, Mathf.Max(clock, .0001f));
    }

    /// <summary>The recorded run is upright. The hips sink and the body leans forward; the feet stay where the recording has them, so the knees bend more.</summary>
    void OnAnimatorIK(int layer)
    {
        low = Mathf.MoveTowards(low, current == "run" && move == null && stun <= 0 ? 1 : 0, Time.deltaTime * 7);
        calm = Mathf.MoveTowards(calm, move == null && stun <= 0 && current == "idle" ? 1 : 0, Time.deltaTime * 6);
        foreach (var h in new[] { AvatarIKGoal.LeftHand, AvatarIKGoal.RightHand })
        {
            // Boxing guard: the front fist at mouth height, the other one beside the chin, elbows down. The breathing of the recording stays.
            var at = body.GetIKPosition(h); float chin = head.position.y; var other = body.GetIKPosition(h == AvatarIKGoal.LeftHand ? AvatarIKGoal.RightHand : AvatarIKGoal.LeftHand);
            float far = Vector3.Dot(at - head.position, transform.forward); bool lead = far > Vector3.Dot(other - head.position, transform.forward);
            float reach = Mathf.Clamp(far, lead ? .30f : .15f, lead ? .36f : .19f), tall = chin + (lead ? -.015f : -.055f) + Mathf.Clamp((at.y - chin + .2f) * .25f, -.02f, .02f);
            at += transform.forward * (reach - far); at.y = tall;
            body.SetIKPosition(h, at); body.SetIKPositionWeight(h, calm);
            var elbow = h == AvatarIKGoal.LeftHand ? AvatarIKHint.LeftElbow : AvatarIKHint.RightElbow; body.SetIKHintPosition(elbow, at + Vector3.down * .4f - transform.forward * .1f); body.SetIKHintPositionWeight(elbow, calm * .8f);
        }
        float w = Mathf.SmoothStep(0, 1, low);
        float beat = Mathf.Sin(Time.time * 7.4f + home * 2);
        var feet = new[] { AvatarIKGoal.LeftFoot, AvatarIKGoal.RightFoot };
        foreach (var f in feet)
        {
            body.SetIKPosition(f, body.GetIKPosition(f)); body.SetIKRotation(f, body.GetIKRotation(f));
            body.SetIKPositionWeight(f, w); body.SetIKRotationWeight(f, w);
        }
        Vector3 ahead = transform.forward;
        float leg = body.GetBoneTransform(HumanBodyBones.LeftUpperLeg).position.y - transform.position.y;
        // A blow of the hand stands in a deep, wide stance.
        if (straight > 0 && stretched != null && stretched.limb is HumanBodyBones.LeftHand or HumanBodyBones.RightHand)
        {
            var line = Quaternion.AngleAxis(-(turned + extra) * Side, Vector3.up) * ahead;          // the body is turned after this
            Vector3 l = body.GetIKPosition(AvatarIKGoal.LeftFoot), r = body.GetIKPosition(AvatarIKGoal.RightFoot);
            bool first = Vector3.Dot(l - r, line) > 0;
            foreach (var f in feet)
            {
                body.SetIKPosition(f, (f == AvatarIKGoal.LeftFoot ? l : r) + line * (leg * (f == AvatarIKGoal.LeftFoot == first ? .16f : -.2f)));
                body.SetIKPositionWeight(f, straight); body.SetIKRotationWeight(f, straight);
            }
            body.bodyPosition += Vector3.down * (leg * .13f * straight);
        }
        else if (calm > 0 && w <= 0)
        {
            // On guard: feet wide apart, knees bent, the weight bounces.
            Vector3 l = body.GetIKPosition(AvatarIKGoal.LeftFoot), r = body.GetIKPosition(AvatarIKGoal.RightFoot); var line = Quaternion.AngleAxis(-(turned + extra) * Side, Vector3.up) * ahead; bool first = Vector3.Dot(l - r, line) > 0;
            foreach (var f in feet) { body.SetIKPosition(f, (f == AvatarIKGoal.LeftFoot ? l : r) + line * (leg * (f == AvatarIKGoal.LeftFoot == first ? .11f : -.13f))); body.SetIKPositionWeight(f, calm); body.SetIKRotationWeight(f, calm); }
            body.bodyPosition += (Vector3.down * (.10f + .022f * beat) + ahead * (.03f + .018f * Mathf.Sin(Time.time * 3.7f + home))) * (leg * calm);
        }
        if (w <= 0) return;
        body.bodyPosition += (Vector3.down * Drop + ahead * .05f) * (leg * w);
        body.bodyRotation = Quaternion.AngleAxis(Lean * w, Vector3.Cross(Vector3.up, ahead)) * body.bodyRotation;
    }

    protected void Cancel() { move = null; body.speed = 1; }

    /// <summary>True once the hit is out and the next attack or dodge may cut in.</summary>
    protected bool CanChain => move != null && landed && freeze <= 0 && held >= strike.hold;

    /// <summary>An attack is on its way but has not hit yet.</summary>
    public bool Striking => Alive && move != null && !landed;

    /// <summary>True when the blow is stopped or avoided.</summary>
    protected virtual bool Parry(Fighter by, Strike s, Vector3 point) => false;

    protected void Spend(float damage) => Health = Mathf.Max(1, Health - damage);        // a blocked blow never kills

    /// <summary>A stopped blow: both stand still for a blink, then the defender slides back.</summary>
    protected void Shove(Vector3 speed, float hold) { push = speed; freeze = hold; stretch = -.06f; }

    /// <summary>Pushed off without being hurt.</summary>
    public void Nudge(Vector3 speed) { if (Alive && move == null) push = speed; }

    /// <summary>The own blow was stopped: thrown off balance, open for a counter.</summary>
    public void Stagger(Vector3 speed, float seconds)
    {
        Cancel(); push = speed; stun = seconds; freeze = .1f; current = null; Play("react", .03f, .0001f);
        dizzy = seconds; Fx.Stars(this);
    }

    public void Hurt(Fighter by, Strike s, Vector3 point)
    {
        if (!Alive || Safe || Parry(by, s, point)) return;
        Health = Mathf.Max(0, Health - s.damage);
        Cancel();
        var away = Vector3.right * (transform.position.x < by.transform.position.x ? -1 : 1);
        transform.rotation = Quaternion.LookRotation(-away);
        push = away * s.push * (Alive ? 1 : .5f);      // the last fall stays in the picture
        // Heavy hits throw the body into the air; whoever is up already is kept up by every further hit.
        // The higher it already is, the less it is lifted.
        launch = (s.heavy ? Alive ? 3.9f : 4.4f : flying || !Alive ? 2.6f : 0) * Mathf.Clamp01(1.1f - transform.position.y * 1.4f);
        if (flying && launch < 1) launch = 1;
        if (launch > 0) { bounced = false; flying = true; stretch = .12f; Fx.Dust(transform.position, away * .8f, s.heavy ? 8 : 0); }
        if (s.heavy) Fx.Shade(this, Tone, .45f, .34f, true, .36f + .1f * s.weight);
        freeze = s.freeze;                            // the body reacts only after the freeze
        stun = Alive ? Mathf.Max(dizzy, s.heavy ? .95f : .38f) : 99;       // a stunned one stays stunned under blows
        current = null;
        // The hurt pose stands from the first picture on and trembles through the freeze; only then the body flies.
        string hurt = !Alive || s.heavy && !Has("react") ? "fall" : s.low && Has("body") ? "body" : "react"; current = hurt; started = Time.frameCount;
        body.Play(hurt, 0, (hurt == "fall" ? .05f : hurt == "body" ? .2f : .14f) / set.Find(hurt).length); body.speed = 0;
        bent = (s.low ? -.8f : 1) * (s.heavy ? 1.15f : .7f); bending = 0;
        nodding = new Vector3(s.low ? 420 : -420, -160, 260);          // the head is thrown by the blow
        Fx.Hit(point, by.transform.position.z, away, s.heavy ? 1 + s.weight : 0, by.Tone);
        FollowCam.Kick(s.heavy ? .26f + .06f * s.weight : .12f);
        OnHurt();
    }

    protected virtual void OnHurt() { }

    /// <summary>Runs the attack and the push. Returns false while the body is frozen, stunned or attacking.</summary>
    protected bool Tick(Vector3 walk)
    {
        float dt = Time.deltaTime;
        if (freeze > 0)
        {
            freeze -= dt;
            body.speed = 0;
            return false;
        }

        push = Vector3.Lerp(push, Vector3.zero, 1 - Mathf.Exp((flying ? -1.2f : -7) * dt));       // little drag in the air, much on the floor
        bool free = true;
        if (stun > 0)
        {
            stun -= dt; dizzy -= dt; free = false; body.speed = 1; walk = Vector3.zero;
        }
        else if (move != null)
        {
            free = false;
            walk = Vector3.zero;
            bool still = landed && held < strike.hold;
            if (still) held += dt;
            float speed = still ? .02f : landed ? Mathf.Max(.01f, Mathf.Min(move.length - move.impact, .6f)) / strike.recover
                                 : skipped ? Ahead / (strike.windup * (1 - Hold)) : .35f;     // the raised pose only creeps on
            body.speed = speed;
            // A flowing blow arrives exactly at the end of its wind-up.
            if (strike.flow && !landed) body.speed = speed = Mathf.Max(.02f, (Mathf.Lerp(Mathf.Max(0, move.impact - Approach), move.impact, Dash(Mathf.Clamp01((raised + dt) / strike.windup))) - clock) / dt);
            clock += dt * speed;
            if (!landed)
            {
                raised += dt;
                if (!skipped && raised >= strike.windup * Hold) Skip();
                if (strike.flow) walk = transform.forward * (strike.step * (Dash(Mathf.Clamp01(raised / strike.windup)) - Dash(Mathf.Clamp01((raised - dt) / strike.windup))) / dt);        // travels as the legs do
                else if (skipped) walk = transform.forward * (strike.step / (strike.windup * (1 - Hold)));      // the whole step happens inside the skip
                if (clock >= move.impact) { Land(); if (move == null) return false; }
            }
            else if (clock >= move.impact + Mathf.Min(move.length - move.impact, .6f)) { Cancel(); free = true; }
        }
        // Running legs move as fast as the body travels, so the feet do not slide.
        else body.speed = current == "run" && set.Find("run").pace > .5f ? Mathf.Clamp(walk.magnitude / set.Find("run").pace, .5f, 1.6f) : 1;

        if (launch > 0) { fall = launch; launch = 0; }
        else if (!walker.isGrounded || fall > 0) fall -= 19 * dt;
        else
        {
            if (flying)
            {
                // First touch: up again a little. Second: slide and lie or stand.
                Fx.Dust(transform.position, push * .35f, bounced ? 4 : 9);
                stretch = -.15f; FollowCam.Kick(.08f);
                if (bounced) flying = false; else { bounced = true; push *= .65f; fall = 1.9f; }
            }
            if (fall <= 0) fall = -1;
        }
        if (flying && push.magnitude > 3) Bowl();
        var go = walk + push; go.z = 0;
        if (!Safe) go.x += Apart();
        walker.Move((go + Vector3.up * fall) * dt);
        // Left and right is the fight; between the rows they only step over.
        var at = transform.position;
        transform.position = new Vector3(Mathf.Clamp(at.x, -Edge, Edge), at.y, Mathf.MoveTowards(at.z, row, (move != null && (skipped || strike.flow) && !landed ? cross : 2.2f) * dt));
        return free;
    }

    /// <summary>A flying body knocks over friends it meets and loses speed.</summary>
    void Bowl()
    {
        foreach (var f in All)
        {
            if (f == this || !f.Alive || f.Safe || f.flying || f.GetType() != GetType() || Mathf.Abs(f.transform.position.z - transform.position.z) > 1.05f) continue;
            float d = f.transform.position.x - transform.position.x;
            if (Mathf.Abs(d) > .55f || d * push.x < 0) continue;
            f.Cancel(); f.push = push * .7f; f.launch = 2.4f; f.flying = true; f.bounced = true; f.stun = Mathf.Max(f.stun, .7f);
            f.current = null; f.Play("react", .03f, .0001f);
            push *= .5f;
            Fx.Dust(f.transform.position, push * .3f, 5); FollowCam.Kick(.12f);
        }
    }

    /// <summary>Speed that keeps two bodies from standing inside each other. A dodge may pass through.</summary>
    float Apart()
    {
        float v = 0;
        foreach (var f in All)
        {
            if (f == this || !f.Alive || f.Safe || Mathf.Abs(f.transform.position.z - transform.position.z) > .45f) continue;
            float d = transform.position.x - f.transform.position.x;
            if (Mathf.Abs(d) < .62f) v += (d == 0 ? (All.IndexOf(this) > All.IndexOf(f) ? 1 : -1) : Mathf.Sign(d)) * (.62f - Mathf.Abs(d)) * 14;
        }
        return v;
    }

    /// <summary>The blow is at its end point, whether it met somebody or not.</summary>
    protected virtual void Struck(Strike s) { }

    void Land()
    {
        landed = true;
        Struck(strike);
        var bone = Limb(move);
        var point = bone ? bone.position : transform.position + Vector3.up + transform.forward * move.reach;
        foreach (var other in All.ToArray())
        {
            if (other == this || !other.Alive || other.GetType() == GetType()) continue;
            var to = other.transform.position - transform.position;
            if (Mathf.Abs(to.z) > .5f) continue;            // another row
            to.y = to.z = 0;
            if (to.magnitude > move.reach + .75f || Vector3.Angle(transform.forward, to) > (strike.heavy ? 100 : 65)) continue;
            float health = other.Health;
            other.Hurt(this, strike, point);
            if (other.Health < health) { freeze = strike.freeze; echo = strike.weight > 0; push = transform.forward * strike.follow; }
            if (move == null) return;                       // thrown off by a perfect block
        }
    }

    /// <summary>Nearest living opponent, or null. With a side (-1 or 1) only that direction counts.</summary>
    protected Fighter Nearest(float range, float side = 0)
    {
        Fighter best = null;
        foreach (var f in All)
        {
            if (!f.Alive || f.GetType() == GetType() || side * (f.transform.position.x - transform.position.x) < 0) continue;
            float d = Mathf.Abs(f.transform.position.x - transform.position.x) + .25f * Mathf.Abs(f.transform.position.z - transform.position.z);
            if (d < range) { range = d; best = f; }
        }
        return best;
    }

    protected void Face(Vector3 dir)
    {
        // Only ever left or right, and at once, like a drawn figure. Turning into the picture would show her back and that the body is 3D.
        if (Mathf.Abs(dir.x) > .05f) transform.rotation = Quaternion.LookRotation(Vector3.right * Mathf.Sign(dir.x));
        Flip();
    }

    bool left; int started = -1, flipped = -1;        // which way the pose looks; the frames of the last start of a move and of the last turn

    /// <summary>The pose is mirrored in the same moment as the body turns, or her back would show.
    /// A running move keeps the side it began with, so it is started again at the same point.</summary>
    void Flip()
    {
        bool now = transform.forward.x < 0;
        if (now == left) return;
        left = now; flipped = Time.frameCount; body.SetBool("Mirror", now); body.SetBool("Swap", !now);
        if (started == Time.frameCount) return;       // a move that begins in this frame takes the new side by itself
        var s = body.IsInTransition(0) ? body.GetNextAnimatorStateInfo(0) : body.GetCurrentAnimatorStateInfo(0);
        body.Play(s.fullPathHash, 0, s.normalizedTime);
    }
}
