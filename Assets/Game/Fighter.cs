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
    }

    protected virtual void Awake()
    {
        body = GetComponent<Animator>();
        walker = GetComponent<CharacterController>();
        body.applyRootMotion = false;
        Health = maxHealth;
        row = home; skins = GetComponentsInChildren<SkinnedMeshRenderer>(); place = new MaterialPropertyBlock();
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
        body.SetBool("Mirror", transform.forward.x < 0);
        place.SetFloat("_Row", transform.position.z);
        foreach (var s in skins) s.SetPropertyBlock(place);
        if (!smear) return;
        smear = false;                                // the new pose stands since this frame
        Fx.Smear(smearFrom, Limb(move ?? smearMove), body.GetBoneTransform(HumanBodyBones.Spine), transform.forward, strike.heavy, Tone);
    }

    /// <summary>Colour of smear and afterimage.</summary>
    protected virtual Color Tone => new(.95f, .1f, .16f);

    bool skipped, smear;
    float raised;                                     // seconds since the attack began
    Vector3 smearFrom;
    MoveSet.Move smearMove;
    const float Hold = .55f, Ahead = .03f;            // share of the wind-up spent in the raised pose; seconds of the clip left after the skip

    /// <summary>The way from the raised pose to the hit is left out, as in drawn fights. Afterimage and smear cover the gap.</summary>
    void Skip()
    {
        skipped = true; smear = true; smearMove = move;
        smearFrom = Limb(move).position;
        Fx.Ghost(this, Tone);
        clock = Mathf.Max(clock, move.impact - Ahead);
        if (target) row = target.transform.position.z - .1f;                // a little nearer to us, so the attacker is in front
        cross = Mathf.Abs(row - transform.position.z) / (strike.windup * (1 - Hold) * .7f);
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
        calm = Mathf.MoveTowards(calm, move == null && stun <= 0 && current is "idle" or "win" ? 1 : 0, Time.deltaTime * 4);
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

    public void Hurt(Fighter by, Strike s, Vector3 point)
    {
        if (!Alive || Safe) return;
        Health = Mathf.Max(0, Health - s.damage);
        Cancel();
        var away = Vector3.right * (transform.position.x < by.transform.position.x ? -1 : 1);
        transform.rotation = Quaternion.LookRotation(-away);
        push = away * s.push;
        freeze = s.freeze;                            // the body reacts only after the freeze
        stun = Alive ? (s.heavy ? .95f : .38f) : 99;
        current = null;
        Play(!Alive || s.heavy && !Has("react") ? "fall" : "react", .03f, .0001f);
        Fx.Hit(point, by.transform.position.z, away, s.heavy);
        FollowCam.Kick(s.heavy ? .32f : .12f);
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

        push = Vector3.Lerp(push, Vector3.zero, 1 - Mathf.Exp(-7 * dt));
        bool free = true;
        if (stun > 0)
        {
            stun -= dt; free = false; body.speed = 1; walk = Vector3.zero;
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
                if (clock >= move.impact) Land();
            }
            else if (clock >= move.impact + Mathf.Min(move.length - move.impact, .6f)) { Cancel(); free = true; }
        }
        // Running legs move as fast as the body travels, so the feet do not slide.
        else body.speed = current == "run" && set.Find("run").pace > .5f ? Mathf.Clamp(walk.magnitude / set.Find("run").pace, .5f, 1.6f) : 1;

        fall = walker.isGrounded ? -1 : fall - 20 * dt;
        var go = walk + push; go.z = 0;
        if (!Safe) go.x += Apart();
        walker.Move((go + Vector3.up * fall) * dt);
        // Left and right is the fight; between the rows they only step over.
        var at = transform.position;
        transform.position = new Vector3(Mathf.Clamp(at.x, -Edge, Edge), at.y, Mathf.MoveTowards(at.z, row, (move != null && skipped && !landed ? cross : 2.2f) * dt));
        return free;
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
            bool safe = other.Safe;
            other.Hurt(this, strike, point);
            if (!safe) freeze = strike.freeze;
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

    protected void Face(Vector3 dir, float rate)
    {
        dir.y = 0;
        // To the side it flips at once, like a drawn figure; turning round slowly would show that the body is 3D.
        if (Mathf.Abs(dir.x) > Mathf.Abs(dir.z)) transform.rotation = Quaternion.LookRotation(Vector3.right * Mathf.Sign(dir.x));
        else if (dir.sqrMagnitude > .001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 1 - Mathf.Exp(-rate * Time.deltaTime));
    }
}
