using System.Collections.Generic;
using UnityEngine;

/// <summary>Shared body of hero and enemy: moves, hit freeze, push, health.</summary>
[RequireComponent(typeof(Animator), typeof(CharacterController))]
public class Fighter : MonoBehaviour
{
    public static readonly List<Fighter> All = new();

    public MoveSet set;
    public float maxHealth = 100;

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
    string current;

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

    protected void Begin(Strike s)
    {
        var m = set.Find(s.name);
        if (m == null) return;
        strike = s;
        move = m;
        landed = false;
        // Only the last part of the recorded wind-up is used, so the hit comes fast.
        clock = Mathf.Max(0, m.impact - Mathf.Max(s.windup * 1.6f, .18f));
        current = null;
        Play(s.name, .06f, Mathf.Max(clock, .0001f));
    }

    protected void Cancel() { move = null; body.speed = 1; }

    /// <summary>True once the hit is out and the next attack or dodge may cut in.</summary>
    protected bool CanChain => move != null && landed && freeze <= 0;

    public void Hurt(Fighter by, Strike s, Vector3 point)
    {
        if (!Alive || Safe) return;
        Health = Mathf.Max(0, Health - s.damage);
        Cancel();
        var away = transform.position - by.transform.position; away.y = 0; away.Normalize();
        transform.rotation = Quaternion.LookRotation(-away);
        push = away * s.push;
        freeze = s.freeze;                            // the body reacts only after the freeze
        stun = Alive ? (s.heavy ? .95f : .38f) : 99;
        current = null;
        Play(!Alive || s.heavy && !Has("react") ? "fall" : "react", .03f, .0001f);
        Fx.Hit(point, away, s.heavy);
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
            float from = Mathf.Max(0, move.impact - Mathf.Max(strike.windup * 1.6f, .18f));
            float speed = landed ? Mathf.Max(.01f, Mathf.Min(move.length - move.impact, .6f)) / strike.recover
                                 : (move.impact - from) / strike.windup;
            body.speed = speed;
            clock += dt * speed;
            if (!landed)
            {
                walk = transform.forward * (strike.step / strike.windup);
                if (clock >= move.impact) Land();
            }
            else if (clock >= move.impact + Mathf.Min(move.length - move.impact, .6f)) { Cancel(); free = true; }
        }
        else body.speed = 1;

        fall = walker.isGrounded ? -1 : fall - 20 * dt;
        walker.Move((walk + push + Vector3.up * fall) * dt);
        return free;
    }

    void Land()
    {
        landed = true;
        var bone = body.GetBoneTransform(move.limb);
        var point = bone ? bone.position : transform.position + Vector3.up + transform.forward * move.reach;
        foreach (var other in All.ToArray())
        {
            if (other == this || !other.Alive || other.GetType() == GetType()) continue;
            var to = other.transform.position - transform.position; to.y = 0;
            if (to.magnitude > move.reach + .75f || Vector3.Angle(transform.forward, to) > (strike.heavy ? 100 : 65)) continue;
            bool safe = other.Safe;
            other.Hurt(this, strike, point);
            if (!safe) freeze = strike.freeze;
        }
    }

    /// <summary>Nearest living opponent, or null.</summary>
    protected Fighter Nearest(float range)
    {
        Fighter best = null;
        foreach (var f in All)
        {
            if (!f.Alive || f.GetType() == GetType()) continue;
            float d = Vector3.Distance(f.transform.position, transform.position);
            if (d < range) { range = d; best = f; }
        }
        return best;
    }

    protected void Face(Vector3 dir, float rate)
    {
        dir.y = 0;
        if (dir.sqrMagnitude > .001f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 1 - Mathf.Exp(-rate * Time.deltaTime));
    }
}
