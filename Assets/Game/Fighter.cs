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
    float calm;                                       // 0..1, standing: the head comes up, or the fringe hides the face
    float low;                                        // 0..1, how deep she is in the running posture
    const float Drop = .19f, Lean = 33;               // share of the leg length the hips sink, degrees the body leans forward
    protected string current;                         // name of the move that is shown

    /// <summary>How one attack is played: seconds before the hit, seconds after it, strength.</summary>
    public struct Strike
    {
        public string name;
        public float windup, recover, damage, freeze, push, step;
        public bool heavy;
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
        row = home; skins = GetComponentsInChildren<SkinnedMeshRenderer>(); place = new MaterialPropertyBlock();
        // Heel and ball of both shoes, taken from the standing rest pose, where the soles lie on the floor.
        foreach (var b in new[] { HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot, HumanBodyBones.LeftToes, HumanBodyBones.RightToes })
        {
            var t = body.GetBoneTransform(b); if (!t) continue;
            var p = t.position; p.y = transform.position.y; soles.Add((t, t.InverseTransformPoint(p)));
        }
    }

    readonly List<(Transform bone, Vector3 at)> soles = new();
    public float Sunk { get; private set; }           // how far the recorded pose had a sole below the floor, metres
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
    protected Transform Limb(MoveSet.Move m) => body.GetBoneTransform(transform.forward.x >= 0 ? m.limb : m.limb switch
    {
        HumanBodyBones.LeftHand => HumanBodyBones.RightHand,
        HumanBodyBones.RightHand => HumanBodyBones.LeftHand,
        HumanBodyBones.LeftFoot => HumanBodyBones.RightFoot,
        _ => HumanBodyBones.LeftFoot,
    });

    void LateUpdate()
    {
        Stand();
        Flip();
        stretch = Mathf.Lerp(stretch, 0, 1 - Mathf.Exp(-11 * Time.deltaTime));
        // While the picture is frozen on a hit, only the one who was hit trembles.
        float shake = freeze > 0 && stun > 0 ? (Time.frameCount / 2 % 2 * 2 - 1) * .035f : 0;
        place.SetVector("_Stand", new Vector4(transform.position.x, transform.position.z, shake, stretch));
        place.SetFloat("_Gone", gone);
        foreach (var s in skins) s.SetPropertyBlock(place);
        if (echo) { echo = false; Fx.Echo(this, Tone, strike.weight); }
        if (!smear) return;
        smear = false;                                // the new pose stands since this frame
        Fx.Trail(this, Tone, strike.weight);
        Fx.Smear(smearFrom, Limb(move ?? smearMove), body.GetBoneTransform(HumanBodyBones.Spine), transform.forward, strike.heavy, Tone);
    }

    /// <summary>Colour of smear and afterimage.</summary>
    protected virtual Color Tone => new(.95f, .1f, .16f);

    bool skipped, smear, echo;
    float raised;                                     // seconds since the attack began
    Vector3 smearFrom;
    MoveSet.Move smearMove;
    const float Hold = .55f, Ahead = .03f;            // share of the wind-up spent in the raised pose; seconds of the clip left after the skip

    /// <summary>The way from the raised pose to the hit is left out, as in drawn fights. Afterimage and smear cover the gap.</summary>
    void Skip()
    {
        skipped = true; smear = true; smearMove = move;
        smearFrom = Limb(move).position;
        Fx.Shade(this, Tone, 0, 1, false, .42f + .1f * strike.weight, .14f + .1f * strike.weight);
        stretch = -.13f;                              // long and low, like a drawn dash
        if (Mathf.Abs(strike.step) > .5f) Fx.Dust(transform.position, transform.forward * -1.6f, 6);
        clock = Mathf.Max(clock, move.impact - Ahead);
        if (target) row = target.transform.position.z - .1f;                // a little nearer to us, so the attacker is in front
        cross = Mathf.Abs(row - transform.position.z) / (strike.windup * (1 - Hold) * .7f);
        started = Time.frameCount;
        body.Play(strike.name, 0, clock / move.length);
    }

    protected void Begin(Strike s)
    {
        var m = set.Find(s.name);
        if (m == null) return;
        strike = s; raised = 0;
        move = m;
        landed = skipped = false;
        // Only the last part of the recorded wind-up is used, so the hit comes fast.
        clock = Mathf.Max(0, m.impact - Mathf.Max(s.windup * 1.6f, .18f));
        current = null;
        Play(s.name, .03f, Mathf.Max(clock, .0001f));
    }

    /// <summary>The recorded run is upright. The hips sink and the body leans forward; the feet stay where the recording has them, so the knees bend more.</summary>
    void OnAnimatorIK(int layer)
    {
        low = Mathf.MoveTowards(low, current == "run" && move == null && stun <= 0 ? 1 : 0, Time.deltaTime * 7);
        calm = Mathf.MoveTowards(calm, move == null && stun <= 0 && current is "idle" or "rest" or "win" ? 1 : 0, Time.deltaTime * 4);
        float w = Mathf.SmoothStep(0, 1, low);
        var feet = new[] { AvatarIKGoal.LeftFoot, AvatarIKGoal.RightFoot };
        foreach (var f in feet)
        {
            body.SetIKPosition(f, body.GetIKPosition(f)); body.SetIKRotation(f, body.GetIKRotation(f));
            body.SetIKPositionWeight(f, w); body.SetIKRotationWeight(f, w);
        }
        body.SetLookAtWeight(Mathf.Max(w * .75f, calm * .7f), 0, 1);
        Vector3 ahead = transform.forward;
        body.SetLookAtPosition(body.bodyPosition + ahead * 6 + Vector3.back + Vector3.up * .5f);        // eyes on the enemy, face a little to us
        if (w <= 0) return;
        float leg = body.GetBoneTransform(HumanBodyBones.LeftUpperLeg).position.y - transform.position.y;
        body.bodyPosition += (Vector3.down * Drop + ahead * .05f) * (leg * w);
        body.bodyRotation = Quaternion.AngleAxis(Lean * w, Vector3.Cross(Vector3.up, ahead)) * body.bodyRotation;
    }

    protected void Cancel() { move = null; body.speed = 1; }

    /// <summary>True once the hit is out and the next attack or dodge may cut in.</summary>
    protected bool CanChain => move != null && landed && freeze <= 0;

    /// <summary>An attack is on its way but has not hit yet.</summary>
    public bool Striking => Alive && move != null && !landed;

    /// <summary>True when the blow is stopped or avoided.</summary>
    protected virtual bool Parry(Fighter by, Strike s, Vector3 point) => false;

    protected void Spend(float damage) => Health = Mathf.Max(1, Health - damage);        // a blocked blow never kills

    /// <summary>A stopped blow: both stand still for a blink, then the defender slides back.</summary>
    protected void Shove(Vector3 speed, float hold) { push = speed; freeze = hold; stretch = -.06f; }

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
        Play(!Alive || s.heavy && !Has("react") ? "fall" : "react", .03f, .0001f);
        Fx.Hit(point, by.transform.position.z, away, s.heavy);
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
            float speed = landed ? Mathf.Max(.01f, Mathf.Min(move.length - move.impact, .6f)) / strike.recover
                                 : skipped ? Ahead / (strike.windup * (1 - Hold)) : .35f;     // the raised pose only creeps on
            body.speed = speed;
            clock += dt * speed;
            if (!landed)
            {
                raised += dt;
                if (!skipped && raised >= strike.windup * Hold) Skip();
                if (skipped) walk = transform.forward * (strike.step / (strike.windup * (1 - Hold)));      // the whole step happens inside the skip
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
        transform.position = new Vector3(Mathf.Clamp(at.x, -Edge, Edge), at.y, Mathf.MoveTowards(at.z, row, (move != null && skipped && !landed ? cross : 2.2f) * dt));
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

    void Land()
    {
        landed = true;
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
            if (other.Health < health) { freeze = strike.freeze; echo = strike.weight > 0; }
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
        left = now; flipped = Time.frameCount; body.SetBool("Mirror", now);
        if (started == Time.frameCount) return;       // a move that begins in this frame takes the new side by itself
        var s = body.IsInTransition(0) ? body.GetNextAnimatorStateInfo(0) : body.GetCurrentAnimatorStateInfo(0);
        body.Play(s.fullPathHash, 0, s.normalizedTime);
    }
}
