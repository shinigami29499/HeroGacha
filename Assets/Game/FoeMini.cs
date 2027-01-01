using System.Collections.Generic;
using UnityEngine;

/// <summary>The two mini bosses (Design/CAPTAIN-AND-DEMON.md): the captain of the silver kingdom with his halberd and the demon, the Kiln Brute. Stronger than any soldier, weaker than a hero who has a class, and each with two skills of its own. One of them comes with a round (Trial.Rule.captain and brute); both stand in the playground.</summary>
public partial class Foe
{
    public enum Mini { None, Captain, Brute }
    public static Mini MiniOf(string kind) => kind switch { "highcaptain" => Mini.Captain, "kilnbrute" => Mini.Brute, _ => Mini.None };
    public Mini Boss => MiniOf(kind);
    /// <summary>Too heavy to throw, launch or pin: a giant, or the demon.</summary>
    public bool Heavyset => Giant || Boss == Mini.Brute;
    /// <summary>Plain enemies one is worth in health.</summary>
    public static float Worth(Mini m) => m == Mini.Captain ? 5 : 7;
    /// <summary>Times the damage of a plain enemy.</summary>
    static float Hits(Mini m) => m == Mini.Captain ? 1.6f : 1.8f;
    /// <summary>The kind whose body is worn while its own is not built.</summary>
    public static string Stand(Mini m) => m == Mini.Captain ? "captain" : "giant";

    public const float SweepEvery = 9, SweepDraws = 1.5f, SweepWide = 2.5f, SweepHurts = 2.5f;          // seconds, seconds, metres, times the damage of a plain enemy
    public const float OrderEvery = 14, OrderTime = 6, OrderWide = 6; public const int OrderAttack = 2;
    public const float ChargeEvery = 10, ChargeWaits = 1.5f, ChargeRuns = 5, ChargePace = 10, ChargeWide = .65f, ChargeHurts = 2.5f;          // seconds, seconds, metres, metres a second, half the width of its path
    public const int HeatAttack = 4, HeatDefense = -3; const float HeatAt = .5f;
    public const float ArcFar = 2.2f, ThrustFar = 2.8f, FistWide = .9f, FistAhead = 1.15f, BackFar = 2.15f;          // metres of the basic blows; the great fist ends 1.28 m from the shoulder since 30 December 2026

    static readonly Strike
        Arc = new() { name = "hit9", windup = .62f, hold = .12f, recover = .7f, freeze = .1f, push = 4, far = ArcFar, art = Art.Own },
        Thrust = new() { name = "hit3", windup = .6f, hold = .12f, recover = .65f, freeze = .1f, push = 4, far = ThrustFar - .1f, single = true, art = Art.Own },
        Fist_ = new() { name = "hit3", windup = .7f, hold = .14f, recover = .75f, freeze = .12f, push = 4.5f, far = FistAhead + .3f, art = Art.Own },
        Back = new() { name = "hit8", windup = .6f, hold = .12f, recover = .7f, freeze = .12f, push = 8, far = BackFar - .2f, single = true, art = Art.Own },
        Moon = new() { name = "hit9", windup = SweepDraws, hold = .35f, recover = .8f, freeze = .14f, push = 7, far = SweepWide, heavy = true, weight = 2, stay = true, art = Art.Own },
        Order_ = new() { name = "hit3", windup = .8f, hold = .3f, recover = .5f, far = 1, stay = true, art = Art.Own },
        Charge_ = new() { name = "hit3", windup = ChargeWaits, hold = ChargeRuns / ChargePace, recover = .7f, freeze = 0, far = 1, stay = true, art = Art.Own };

    enum Skill { None, Basic, Sweep, Order, Charge }
    Skill doing; float skill_ = 4, order_ = 2, running; int mark_, basics; bool heated; Vector3 charge; readonly HashSet<Fighter> run_ = new();
    /// <summary>For the checks.</summary>
    public static int Sweeps, SweepHits, Orders_, Charges, ChargeHits, Heats, MiniStopped;

    /// <summary>One picture of a mini boss. True: a skill takes it. Its two basic blows come from Swing.</summary>
    bool Mini_()
    {
        var m = Boss; if (m == Mini.None) return false; float dt = Time.deltaTime; skill_ -= dt; order_ -= dt;
        if (m == Mini.Brute && !heated && Health < maxHealth * HeatAt) Heat();
        if (running > 0) { Run_(dt); Tick(Vector3.zero); return true; }
        if (doing is Skill.Sweep or Skill.Order or Skill.Charge)
        {
            if (move != null && !Stunned) { Tick(Vector3.zero); return true; }
            Stopped_(); return false;
        }
        if (Stunned || Dashing || move != null || guard > 0 || !prey || !prey.Alive) return false;
        var to = Flat(prey.transform.position - transform.position); float far = to.magnitude;
        if (m == Mini.Captain)
        {
            if (order_ <= 0) { order_ = OrderEvery; Sound.Play(Cue.SteelSign); return Use(Skill.Order, Order_, to); }
            if (skill_ <= 0 && far < SweepWide - .4f) { skill_ = SweepEvery; Use(Skill.Sweep, Moon, to); mark_ = Areas.Show(Areas.Kind.Danger, Areas.Sign.None, Flat(transform.position), SweepWide, SweepDraws); return true; }
        }
        else if (skill_ <= 0 && far > 1.2f && far < ChargeRuns - .5f)
        {
            skill_ = ChargeEvery; charge = to / far; Use(Skill.Charge, Charge_, to); mark_ = Areas.Line(Areas.Kind.Danger, Areas.Sign.Fire, Flat(transform.position), charge, ChargeRuns, ChargeWide, ChargeWaits); return true;
        }
        return false;
    }

    bool Use(Skill what, Strike s, Vector3 way) { Halt(); Face(way); Fx.Warn(Drawn + Vector3.up * 1.6f); target = null; ByHand = false; since = 0; s.damage = 0; Begin(s); doing = what; return true; }

    /// <summary>Dazed, pushed off or met by an ultimate before it was out: the skill is lost.</summary>
    void Stopped_() { if (doing is Skill.Sweep or Skill.Charge && !landed) MiniStopped++; doing = Skill.None; if (mark_ != 0) Areas.Drop(mark_); mark_ = 0; }
    /// <summary>An ultimate has hit a mini boss that draws back.</summary>
    void Broken_() { if (Boss == Mini.None || doing is not (Skill.Sweep or Skill.Charge) || landed) return; Cancel(); Stopped_(); }

    /// <summary>The next of the two basic blows.</summary>
    void Basic_(Hero hero, float far)
    {
        bool second = basics++ % 2 == 1; var s = Boss == Mini.Captain ? second ? Thrust : Arc : second ? Back : Fist_; s.damage = Normal * Hits(Boss); s.force = s.damage / Normal; s.step = Mathf.Clamp(far - Reach(s) - .22f, 0, 1.4f); doing = Skill.Basic; Begin(s);
    }

    /// <summary>The blow of a mini boss is out: whom it meets depends on its shape, not on the hand.</summary>
    void Landed_(Strike s)
    {
        var what = doing; if (what != Skill.Charge) doing = Skill.None; var at = Flat(transform.position);
        switch (what)
        {
            case Skill.Order:
                Orders_++; Fx.Dust(transform.position, Vector3.zero, 12);
                foreach (var f in All) if (f is Foe { Alive: true } o && (o == this || o.post != Watch.None) && Flat(o.transform.position - at).magnitude < OrderWide) o.Grant(Source.Order, this, Trait.Attack, OrderAttack, OrderTime);
                break;
            case Skill.Sweep:
                Sweeps++; Areas.Hit(mark_); mark_ = 0; FollowCam.Kick(.12f); Fx.Dust(transform.position, Vector3.zero, 14);
                foreach (var h in Hero.Team.ToArray()) if (h.Alive && Flat(h.transform.position - at).magnitude < SweepWide) { SweepHits++; Meet(h, s, Normal * SweepHurts); }
                foreach (var p in Follower.Standing()) if (Flat(p.transform.position - at).magnitude < SweepWide) Meet(p, s, Normal * SweepHurts);
                break;
            case Skill.Charge: Charges++; Areas.Hit(mark_); mark_ = 0; running = ChargeRuns / ChargePace; run_.Clear(); Play("run", .08f); break;
            case Skill.Basic:
                if (s.single) { if (target is Hero h && h.Alive && Flat(h.transform.position - at).magnitude < s.far + .7f) Meet(h, s, s.damage); break; }
                bool fist = Boss == Mini.Brute; var spot = at + Aim * FistAhead; if (fist) { Fx.Dust(spot, Vector3.zero, 8); Fx.Land(spot, Ember_, .5f); FollowCam.Kick(.08f); }
                foreach (var o in Hero.Team.ToArray()) { var to = Flat(o.transform.position - at); if (o.Alive && (fist ? Flat(o.transform.position - spot).magnitude < FistWide : to.magnitude < ArcFar + .3f && (to.magnitude < .6f || Vector3.Angle(Aim, to) < 90))) Meet(o, s, s.damage); }
                foreach (var o in Follower.Standing()) { var to = Flat(o.transform.position - at); if (fist ? Flat(o.transform.position - spot).magnitude < FistWide : to.magnitude < ArcFar + .3f && (to.magnitude < .6f || Vector3.Angle(Aim, to) < 90)) Meet(o, s, s.damage); }
                break;
        }
    }
    void Meet(Fighter h, Strike s, float damage) { s.damage = damage; s.force = damage / Normal; s.hand = true; var way = Flat(h.transform.position - transform.position); s.way = way.sqrMagnitude > .01f ? way.normalized : Aim; h.Hurt(this, s, h.Drawn + Vector3.up * .7f); }

    /// <summary>The charge itself: whoever stands in the path is hurt once and thrown to the side.</summary>
    void Run_(float dt)
    {
        running -= dt; var at = transform.position + charge * (ChargePace * dt); at.x = Mathf.Clamp(at.x, -Edge + .5f, Edge - .5f); transform.position = at; Head(charge);
        foreach (var h in Hero.Team.ToArray())
        {
            var to = Flat(h.transform.position - at); if (!h.Alive || to.magnitude > ChargeWide + .3f || !run_.Add(h)) continue; ChargeHits++; var s = Charge_; s.damage = Normal * ChargeHurts; s.heavy = true; s.push = 6; float health = h.Health;
            Meet(h, s, s.damage); if (h.Alive && h.Health < health) { var side = Vector3.Cross(Vector3.up, charge); h.React(Reaction.Push, side * (Vector3.Dot(side, to) < 0 ? -1.5f : 1.5f)); }
        }
        foreach (var p in Follower.Standing()) { var to = Flat(p.transform.position - at); if (to.magnitude > ChargeWide + .3f || !run_.Add(p)) continue; ChargeHits++; var s = Charge_; s.damage = Normal * ChargeHurts; s.heavy = true; s.push = 6; Meet(p, s, s.damage); }          // the soldiers of a captain in the way
        if (Stunned || running <= 0) { running = 0; doing = Skill.None; Cancel(); }
    }

    static readonly Color Ember_ = new(1, .45f, .12f);
    /// <summary>Under half health the demon burns hotter, once: it strikes harder and guards itself less to the end.</summary>
    void Heat()
    {
        heated = true; Heats++; Grant(Source.Heat, this, Trait.Attack, HeatAttack, 9999); Grant(Source.Heat, this, Trait.Defense, HeatDefense, 9999); Sound.Play(Cue.GiantFalls); FollowCam.Kick(.2f); Fx.Burst(Drawn + Vector3.up * 1.4f, 1.2f);
    }
}
