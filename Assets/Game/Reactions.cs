using UnityEngine;

/// <summary>What a blow or a skill can do to a body, in two systems that know nothing of each other (Design/REACTIONS.md): Move relocates it, Stun takes its actions away. Every skill that does more than hurt goes through React; the heavy blows of Fighter.Take are a Throw, its light ones that break the poise a Push with a mini stun.</summary>
public partial class Fighter
{
    /// <summary>The reactions of the system Move. The later one is the stronger one: it replaces a weaker one that still runs, never the other way round.</summary>
    public enum Reaction { None, Push, Pull, Throw, Launch, Slam }

    /// <summary>Seconds after a stun or after getting up in which nobody can be stunned and no plain blow throws. Skills still move the body, and an ultimate goes through.</summary>
    public const float Breath = 1;
    /// <summary>Metres a second that carry a body one metre over the floor; for Launch: up to about 0.4 m; seconds until somebody who is slammed lies flat.</summary>
    public const float Carry_ = 7; const float Upwards = 3.9f, Flatten = .12f;

    float breath, noMove, noStun;          // seconds left: of the breath; in which this one is immune to Move, to Stun
    /// <summary>Immune to one of the systems, or both, for so many seconds. A running stun goes on.</summary>
    public void Resist(bool move, bool stun, float seconds) { if (move) noMove = seconds; if (stun) noStun = seconds; }
    /// <summary>Immune to Stun: during the breath or by a skill.</summary>
    public virtual bool Clearheaded => Alive && (breath > 0 || noStun > 0);
    /// <summary>Immune to Move: stands firm, under Sanctuary, or by a skill.</summary>
    public bool Unmovable => Firm || Unmoved;
    /// <summary>Immune to every crowd control, also to blows and pushes that ask for no reaction: the two sisters in their own dashes and ultimates. Lin under her Fire Dome was too until 30 December 2026 (owner: "remove immune to abc").</summary>
    protected virtual bool Sealed => false;
    /// <summary>Has just been stunned or got up.</summary>
    public bool Breathes => breath > 0 && Alive;
    /// <summary>Off the floor by a blow or a skill. The time of a stun only begins to run when the body has come down.</summary>
    bool Airborne => flying || tossed > 0 || tumble != null && tumble.Now == Tumble.Part.Flies;
    /// <summary>The Move that runs, as far as a new one has to know.</summary>
    Reaction Moving => tossed > 0 && !throwing ? Reaction.Slam : flying && bounced ? Reaction.Launch : Airborne ? Reaction.Throw : Reaction.None;
    bool throwing;                         // the flight of Toss goes somewhere; false: it is a Slam

    /// <summary>Only for checks: without the breath of an earlier stun.</summary>
    public Fighter Fresh() { breath = 0; return this; }
    /// <summary>Only for checks: every reaction that was asked for, and what of it happened.</summary>
    public static System.Action<Fighter, Reaction, bool, Reaction, bool> Reacted;

    /// <summary>One reaction, or one of each system at once. The part this one is immune to does not happen, the other one does. what: the Move; way: direction and metres over the floor; stun: also stunned, for Defence.Held; great: an ultimate, goes through the breath and begins a running stun anew.
    /// Every reaction stops what the body is doing. Whoever lies is not moved, giants are only pushed or pulled. No damage: that is Hurt. True: something happened.</summary>
    public bool React(Reaction what, Vector3 way, bool stun = false, bool great = false)
    {
        if (!Alive || Safe) return false; var asked = what; bool wanted = stun; if (stun && Clearheaded && !(great && noStun <= 0 && !Firm)) stun = false;
        if (Unmovable || Downed || Borne) what = Reaction.None; else if (this is Foe { Heavyset: true } && what > Reaction.Pull) { what = Reaction.Push; way = Vector3.ClampMagnitude(way, .6f); }
        if (what != Reaction.None && (what < Moving || what == Reaction.Launch && Airborne)) what = Reaction.None;
        Reacted?.Invoke(this, asked, wanted, what, stun); if (what == Reaction.None && !stun) return false;
        var speed = push; if (stun) Daze_(great); else { Cancel(); worn = 0; this.stun = Mathf.Max(this.stun, what >= Reaction.Throw ? .5f : Defence.Mini); freeze = Mathf.Max(freeze, .06f); if (!Dizzy) { current = null; Play("react", .03f, .0001f); hurting = 0; pose = Poses.Reel; } }
        push = speed; if (what == Reaction.None) return true; push = Flat(way) * Carry_;
        switch (what)
        {
            case Reaction.Pull: Face(way); if (!Dizzy) pose = Poses.Towed; break;
            case Reaction.Throw: knocked = true; Face(-way); break;
            case Reaction.Launch: launch = Upwards; flying = bounced = true; break;          // comes down on the feet
            case Reaction.Slam: push = Vector3.zero; throwing = false; high_ = 0; tossUp = 0; tossed = tossTime = Flatten; tossFrom = tossTo = Flat(transform.position); Fx.Dust(transform.position, Vector3.zero, 8); break;
        }
        return true;
    }

    /// <summary>The stun itself. A second one does not make a running one longer, only an ultimate does.</summary>
    void Daze_(bool great)
    {
        if (!Dizzy) { Texts.Say(this, Texts.Stun, Texts.Dazed); dizzy = dazed = Defence.Held; } else if (great && dizzy < Defence.Held) dizzy = dazed = Defence.Held;
        breath = 0; Cancel(); worn = 0; steady = Toughness.steady; stun = Mathf.Max(stun, dizzy); freeze = .1f; current = null; Play("react", .03f, .0001f); hurting = 0; pose = Poses.Reel; Fx.Stars(this);
    }

    /// <summary>Every picture: the clocks of stun, breath and immunity. Nobody spends a stun in the air.</summary>
    void Clocks(float dt)
    {
        noMove -= dt; noStun -= dt; bool had = dizzy > 0; if (had && !Airborne) dizzy -= dt; if (had && dizzy <= 0) breath = Breath; else if (!Downed) breath -= dt;          // whoever lies gets the breath when upright
    }
}
