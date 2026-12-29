using UnityEngine;

/// <summary>What a hero does in the demo playground (Playground.cs) when a button asks for it. She keeps her own rules and moves; only when she begins, and how she meets the next blow, is decided here instead of by luck.</summary>
public partial class Hero
{
    /// <summary>How she meets the next blow.</summary>
    public enum Fate { None, Block, Evade, Dome, Parry }
    static bool Waits => Playground.Waits; Fate fate; int drill; bool knee; float backing;          // drill: plain attacks still to do; knee: begin with the flying knee; backing: seconds she may still run back for it
    /// <summary>For the playground: attacks that were asked for are still to come; anything is under way; how many blows and shots have reached her or were stopped.</summary>
    public bool Drilling => drill > 0 && Alive; public bool Engrossed => drill > 0 || asked || move != null || casting || evade >= 0 || ward >= 0 || guard >= 0 || roll > 0 || Rushing || Piercing || Hopping || Stunned; public int Meets { get; private set; }

    /// <summary>Where she waits in the playground, and goes back to after every action: her place at the start, or where a check has led her.</summary>
    public Vector3 Post { get; private set; } public void Await(Vector3 at) { Put(at); Post = at; }
    /// <summary>The plain model of the playground: a warrior in the rules, with none of Lin's fire on hands, feet or steps and no glow of Last Ember.</summary>
    public bool Blank;

    /// <summary>For the moves of the playground (PlayMoves.cs). stride: metres a second on the way, 0: her own; soft: 1 a walk, 0 a run.</summary>
    float stride, soft, cheers; bool sprint, bare;
    public void Stride_(float pace, float walk) { stride = pace; soft = walk; }
    /// <summary>Her speed is set from outside: she says nothing about the speeds of the fight.</summary>
    public bool Paced => stride > 0;
    protected override float Softly => stride > 0 ? soft : base.Softly;
    /// <summary>A place to go to; it is her post until another one is given.</summary>
    public void Head_(Vector3 at) => Post = at;
    /// <summary>The dash of the fight, to this one.</summary>
    public void Sprint(Foe at) { sprint = true; Charge(at); }
    public bool Sprinting => sprint && Dashing;
    /// <summary>Her arms up for so many seconds, whoever still stands.</summary>
    public void Cheer(float seconds) => cheers = seconds;
    bool Cheering() => cheers > 0 && (cheers -= Time.deltaTime) > 0;
    /// <summary>The next block or evade is not answered with a counter.</summary>
    public void Bare() => bare = true;

    /// <summary>So many plain attacks at the nearest enemy, from the first of the chain on. 0: none any more.</summary>
    public void Drill(int blows, bool kicks = false, bool knee = false) { drill = blows; this.knee = knee; this.kicks = kicks; backing = knee ? 1.6f : 0; if (blows <= 0) return; idle = 9; running = next = breath = away_ = look_ = 0; }
    /// <summary>The next blow or shot is met like this, once. The rests of her counters are over.</summary>
    public void Expect(Fate f) { fate = f; if (f != Fate.None) blockAt = evadeAt = -9; }

    /// <summary>Time between two attacks; one of those that were asked for is done.</summary>
    float Pause() { if (drill > 0) drill--; return Kit.interval / Haste; }

    /// <summary>Meets a blow as it was asked for. True: it is stopped here; a dome that has just been raised stops it by the usual rule.</summary>
    bool Meet_(Fighter by, Vector3 point, bool shot = false)
    {
        Meets++; var f = fate; fate = Fate.None; if (guard >= 0 || casting || Stunned) return false;
        bool quiet = bare; bare = false; if (quiet) blockAt = evadeAt = Time.time + 9;          // a rest that has not run out: no counter
        if (f == Fate.Evade) { Slip(by, shot); return true; } if (f == Fate.Block) { Brace(by, point, shot); return true; } if (f == Fate.Parry && Turns_) { Turn_(by); return true; } if (f == Fate.Dome) Raise(by); return false;
    }
}

/// <summary>A dummy of the demo playground: stands in its place, never falls, and comes to strike when it is told to.</summary>
public partial class Foe
{
    public enum Order { None, Blow, Heavy, Star, Hold, Crush }
    /// <summary>It is one.</summary>
    public bool Dummy; Order order; Hero at; float patience, struckAt = -9;
    /// <summary>It has not begun yet to do what it was told. One that is stunned keeps the order until it can act.</summary>
    public bool Ordered => order != Order.None;
    /// <summary>Strike this hero, throw a star from its place, or stand right before her for some seconds.</summary>
    public void Do(Order what, Hero whom) { order = what; at = whom; patience = 5; }

    /// <summary>Before anything could take its last health it has all of it again.</summary>
    protected override float Bear(float loss) { if (!Dummy) return loss; struckAt = Time.time; loss = Mathf.Min(loss, maxHealth * .9f); if (loss >= Health) Health = maxHealth; return loss; }

    /// <summary>One picture of standing there.</summary>
    void Serve()
    {
        if (crushing && Crushes_(Time.deltaTime)) return;
        Safe = Eager = false; locked = outer = false; Halt(); Calm(); if (!Stunned && (patience -= Time.deltaTime) < 0 || !at || !at.Alive) order = Order.None;
        prey = at && (order != Order.None || move != null) ? at : null; var face = prey ? prey : Hero.One; var to = face ? Flat(face.transform.position - transform.position) : Vector3.left; float far = to.magnitude; bool run = current == "run", go; var walk = Vector3.zero;
        if (order is Order.Blow or Order.Heavy or Order.Hold or Order.Crush) { go = far > (order == Order.Hold ? 1.3f : 2.1f) + (run ? 0 : .15f); walk = Past(to, prey) * 3.6f; }
        else { var gap = Flat(Spot - transform.position); go = gap.magnitude > (run ? .12f : .5f); walk = gap.normalized * Mathf.Clamp(gap.magnitude * 6, 2, March); }
        if (Stunned || move != null) go = false; if (!Tick(go ? walk : Vector3.zero)) return;
        if (order == Order.Star && !go) { order = Order.None; if (far > .3f) Face(to); Shoot(); return; }
        if (go) { Head(walk); Play("run", .15f); return; } if (far > .3f) Face(to);
        if (order is Order.Blow or Order.Heavy) { bool hard = order == Order.Heavy; order = Order.None; Swing(prey, far, hard); return; }
        if (order == Order.Crush) { order = Order.None; AskCrush(); return; }
        Play("idle", .15f);
    }
}
