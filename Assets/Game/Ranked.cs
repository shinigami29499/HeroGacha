using UnityEngine;

/// <summary>What every class does because of its place in the team, the same for heroes and enemies: the assassin dashes to the weakest of those who fight from afar, the warrior breaks that up and frees those behind him, the knight holds the front, whoever fights from afar stays behind it, has to shoot at a knight nobody fights, and can only strike by hand while somebody holds it in close combat.</summary>
public abstract partial class Ranked : Fighter
{
    const float Speed = Pace.Dash, Near = 1.5f;              // dash: metres a second; so near to the goal it is over
    public const float Catch = 1.3f; const float Sees = 2.8f, Lunge = 8, Thrown = 5.3f, Together = 4;          // for a warrior: a dash that passes so near is broken up, from how far off he does so without a step into its way; metres a second he steps in; how hard the assassin is pushed back, about .75 m; seconds both then fight only each other
    const float Across = 3.2f;          // how far he crosses into the way of a dash
    const float Limit = Formation.Front + .9f, Melee = 2.5f;          // so far beyond the middle a knight still goes; so near somebody fights a knight

    public abstract Job Class { get; }
    protected override float Softly => Kit.Of(Class).role == Role.Support ? 1 : 0;          // support only walks
    /// <summary>For the checks: it moves in a walk, not in a run.</summary>
    public bool Walks => Softly > .5f;
    /// <summary>Whom this one fights. Never somebody who was taken away while alive (fewer enemies in the playground): null then, because "is" and "?." do not see that.</summary>
    public abstract Fighter Against { get; }
    /// <summary>-1: the side of the heroes, 1: the side of the enemies.</summary>
    protected abstract float Flank { get; }
    /// <summary>Breaks up dashes.</summary>
    protected abstract bool Watchful { get; }
    public int Column { get; set; } = 1;
    /// <summary>Only for checks: stands there at once.</summary>
    public void Put(Vector3 at) { Placed = Time.time; Place_(at); }
    /// <summary>For the checks: when one of them last set somebody down by hand, often right into others.</summary>
    public static float Placed = -9;
    /// <summary>The round begins now: an assassin dashes, if it is free to.</summary>
    public bool Eager;
    public bool Far => Kit.Of(Class).Far;
    /// <summary>Metres its attack reaches.</summary>
    protected virtual float Span => Stats.Of(Class).Range;

    protected float look_;                            // seconds until it chooses its opponent again
    float dash, until; Ranked mark, quarry, hunter, rival;          // dash: seconds left; mark: where it leads; quarry: whose dash this one is breaking up, hunter: who does that to this one; rival: the opponent of a duel, until this time
    public bool Dashing => dash > 0 && Alive;
    /// <summary>Only for checks: a dash is over. By whom it was stopped, or null if it arrived.</summary>
    public static System.Action<Ranked, Ranked> Ended;

    bool Foe_(Fighter f, out Ranked r) { r = f as Ranked; return r && r.Alive && r.Flank != Flank; }

    // ---------------------------------------------------------------- whom to fight

    /// <summary>The opponent of a duel. It comes before everything else.</summary>
    protected Ranked Rival => rival && rival.Alive && Time.time < until ? rival : null;
    /// <summary>Only for checks: these two are in a duel.</summary>
    public bool Rivals(Ranked other) => Rival == other && other.Rival == this;
    /// <summary>For the checks: its own side of a duel, also when the other one has turned to somebody else.</summary>
    public bool Rivals_(Ranked other) => other && Rival == other;
    void Meet(Ranked other, float seconds) { rival = other; until = Time.time + seconds; look_ = 0; }
    /// <summary>Somebody calls it out: for so many seconds it fights only that one.</summary>
    public void Drawn_(Ranked by, float seconds) { Meet(by, seconds); }
    const float Shuns = 3;                            // seconds somebody driven off does not go back to the one it was driven off from
    Ranked shunned, shunned2; float shuns, shuns2;    // who that is, and until when; two, because Sanctuary covers two and may throw the same one off both
    bool Shuns_(Ranked r) => r && (r == shunned && Time.time < shuns || r == shunned2 && Time.time < shuns2);
    /// <summary>Driven off: it loses its opponent, whoever had chosen it looks for a new one, and a duel, a dash and close combat between them are over. avoid: whom it does not choose again for some seconds as long as somebody else is there.</summary>
    public void Unlock(Ranked avoid = null)
    {
        if (shunned != avoid) { shunned2 = shunned; shuns2 = shuns; } shunned = avoid; shuns = Time.time + Shuns; dash = 0; mark = null; if (quarry) { quarry.hunter = null; quarry = null; } Loosen(); Forget(); rival = null;
        foreach (var f in All) if (Foe_(f, out var r)) { if (r.Against == this) r.Forget(); if (r.rival == this) r.rival = null; if (r.Holder == this) r.Loosen(); if (r.quarry == this) r.quarry = null; if (r.mark == this) { r.dash = 0; r.mark = null; } }
    }
    /// <summary>Leaves its lock, its dash and its duel. Nobody is driven off by it, but whoever fought it looks round at once.</summary>
    protected void Breakaway() { dash = 0; round = -1; mark = null; rival = null; Loosen(); foreach (var f in All) if (Foe_(f, out var r)) { if (r.rival == this) r.rival = null; if (r.Against == this) r.look_ = Mathf.Min(r.look_, 0); } }
    /// <summary>Has nobody to fight until it chooses again.</summary>
    protected abstract void Forget();
    /// <summary>Only for checks: it really faces this way from now on.</summary>
    public void Look_(Vector3 way) => Face(way);
    /// <summary>Only for checks: it fights this one from now on.</summary>
    protected abstract void Look(Ranked at);
    /// <summary>For the checks: whose dash this warrior is breaking up.</summary>
    public Ranked Quarry => quarry;
    /// <summary>For the checks: when it was last driven off or its attacker was, which ends close combat at once.</summary>
    public float Loosened { get; private set; } = -9;
    void Loosen() { if (!Close) return; Loosened = Time.time; Close = false; Holder = null; clinch = Cling; }

    /// <summary>The fight is over.</summary>
    protected void Calm() { dash = 0; round = -1; shunned = shunned2 = null; rival = quarry = ward = keeper = null; if (this is not Foe { Dummy: true }) raises.Clear(); }          // a dummy of the playground waits in this state all the time

    /// <summary>In a duel: the own opponent is near and has chosen this one too.</summary>
    public bool Duel => Against is Ranked r && r && r.Alive && r.Against == this && Flat(r.transform.position - transform.position).magnitude < 3.1f;

    float Beyond(Fighter f) => -Flank * f.transform.position.x - Limit;
    bool Company() { foreach (var f in All) if (f is Ranked r && r.Alive && r.Flank == Flank && r.Class != Job.Knight) return true; return false; }

    // ---------------------------------------------------------------- the knight holds the front

    /// <summary>The opponent stands too deep in the enemy team: a knight does not follow, unless nobody else is left to do it.</summary>
    protected bool Holds(Fighter foe) => Class == Job.Knight && Beyond(foe) > 0 && Company();
    float pacing = 1;
    /// <summary>Walks up and down along the own front. Never faster than the footwork.</summary>
    protected Vector3 Patrol() { var at = transform.position; if (at.z > Back - .6f) pacing = -1; else if (at.z < Front_ + .6f) pacing = 1; return new Vector3(Mathf.Clamp(Flank * Formation.Front - at.x, -1, 1) * 1.2f, 0, pacing * .9f); }

    // ---------------------------------------------------------------- close combat for those who fight from afar

    const float Grip = 1.7f, Slip = 2.5f, Cling = .5f;          // so near it begins; so far away it ends, once that has lasted for so many seconds
    /// <summary>Forced into close combat: an enemy who fights hand to hand has chosen exactly this one and stands near. No shots then, only weak blows by hand; skills still work unless they say no (Skill.afar). Whoever fights somebody else in the crowd does not count, however near.</summary>
    public bool Close { get; private set; }
    /// <summary>Who holds this one in close combat.</summary>
    public Ranked Holder { get => holder ? holder : null; private set => holder = value; } Ranked holder;
    /// <summary>The blow that is playing is the weak one by hand.</summary>
    public bool ByHand { get; protected set; }
    /// <summary>A blow by hand does this part of the damage of a shot.</summary>
    public const float Weak = 1 / 3f;
    float clinch; protected float since;             // seconds it still lasts, or in which it cannot begin again; seconds since the last plain attack
    protected float away_;                            // seconds left to break away; at 0 this one stands and strikes by hand
    protected const float Escape = 1.7f;              // so long after a blow by hand

    /// <summary>Every picture, first of all: begins and ends the close combat.</summary>
    protected void Grapple()
    {
        Bind(); if (!Far) return; since += Time.deltaTime; if (!Close && (clinch -= Time.deltaTime) > 0) return; Ranked by = null; float least = Close ? Slip : Grip;          // free again, she cannot be caught at once
        if (Alive && Arena.Fighting) foreach (var f in All) if (Foe_(f, out var r) && !r.Far && r.Against == this && !r.Dashing && !r.Stunned && !r.Lying && !Shuns_(r)) { float d = Flat(r.transform.position - transform.position).magnitude; if (d >= (Close ? Slip : Grip)) continue; if (r == Holder) d -= .5f; if (d < least) { least = d; by = r; } }
        if (by) { clinch = Cling; if (Holder != by) { Holder = by; look_ = 0; } if (Close) return; Close = true; away_ = 0; Caught(); if (move != null && !landed && strike.art is Art.Bolt or Art.Wave) Cancel(); }
        else if (Close && (!Alive || !Arena.Fighting || (clinch -= Time.deltaTime) <= 0)) { Close = false; Holder = null; look_ = 0; clinch = Cling; }
    }
    /// <summary>The close combat has just begun.</summary>
    protected virtual void Caught() { }

    // ---------------------------------------------------------------- and how they stay out of it

    const float Ahead_ = 1.5f; const int Ways = 12;  // metres they look ahead, in so many directions
    static readonly Vector3[] ways = Circle_(); static Vector3[] Circle_() { var all = new Vector3[Ways]; for (int i = 0; i < Ways; i++) { float a = i * Mathf.PI * 2 / Ways; all[i] = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); } return all; }
    bool leaving; float think, kept_; Vector3 heading;          // leaving: runs; think: seconds until it looks for a better place again; kept_: seconds since it began or stopped running

    /// <summary>How bad a place is: opponents near it, above all those after this one; the target out of reach; the edge of the court; not behind the own melee (front: where that stands).</summary>
    float Bad(Vector3 p, Fighter foe, float reach, float front, bool cover)
    {
        float sum = 0, room = this is Hero h ? h.Room : 0, rear = this is Hero g ? g.Lag : 1.8f;
        foreach (var f in All)
        {
            if (!Foe_(f, out var r)) continue; float want = room + (r.Far ? 5 : r.Against == this ? reach + 1.5f : reach + 1), d = Flat(r.transform.position - p).magnitude; if (d >= want) continue;
            float u = 1 - d / want; sum += u * u * (r.Far ? 1.2f : r.Against == this ? 6 : 3.8f) * (r.Stunned ? .5f : 1);
        }
        if (foe) sum += Mathf.Max(0, Flat(foe.transform.position - p).magnitude - reach) * (1.1f + Mathf.Clamp(since - 2.5f, 0, 5));          // who has not struck for long goes nearer
        float side = Mathf.InverseLerp(Edge - 1.5f, Edge, Mathf.Abs(p.x)), deep = Mathf.InverseLerp(1.5f, 2.6f, Mathf.Abs(p.z - (Front_ + Back) / 2)); sum += side * side * 1.4f + deep * deep * .22f;
        if (cover) sum += Mathf.Clamp(rear - (p.x - front) * Flank, 0, 3) * .30f;
        return sum;
    }

    /// <summary>Where somebody who fights from afar goes: as far away as the reach allows, behind the own melee, away early from whoever comes, and out of a corner along the depth of the court. True: it runs, go is the direction. False: go is a slow way in steps, or zero where the place is good.</summary>
    protected bool Retreat(Fighter foe, float reach, out Vector3 go)
    {
        float dt = Time.deltaTime; kept_ += dt;
        if ((think -= dt) < 0)
        {
            think = .12f; float front = 0; int n = 0; foreach (var f in All) if (f is Ranked r && r.Alive && r.Flank == Flank && !r.Far && r.Class != Job.Assassin) { front += r.transform.position.x; n++; } if (n > 0) front /= n;
            var at = transform.position; float here = Bad(at, foe, reach, front, n > 0), best = here; var to = Vector3.zero;
            foreach (var w in ways)
            {
                var p = at + w * Ahead_; p.x = Mathf.Clamp(p.x, -Edge + .2f, Edge - .2f); p.z = Mathf.Clamp(p.z, Front_ + .1f, Back - .1f); if (Flat(p - at).magnitude < .5f) continue;          // that way is the edge
                float bad = Bad(p, foe, reach, front, n > 0) * .7f + Bad((p + at) / 2, foe, reach, front, n > 0) * .3f - Vector3.Dot(w, heading) * .05f; if (bad < best) { best = bad; to = Flat(p - at).normalized; }
            }
            float gain = here - best; if (kept_ > .5f && leaving != gain > (leaving ? .03f : .12f)) { leaving = !leaving; kept_ = 0; }
            heading = gain > .03f || leaving && to != Vector3.zero ? to : leaving ? heading : Vector3.zero;
        }
        go = heading; if (leaving) return heading != Vector3.zero; go = Kerb(heading * 1.3f);
        if (foe) { var to = Flat(foe.transform.position - transform.position); if (to.magnitude > Span && !Threatened(transform.position + to.normalized * Ahead_)) go = Kerb(to.normalized * Mathf.Max(Gait_, Pace.WalkMedium)); }          // its target is out of its attack range: it walks there
        return false;
    }
    /// <summary>Somebody who fights hand to hand is near that place.</summary>
    bool Threatened(Vector3 p) { foreach (var f in All) if (Foe_(f, out var r) && !r.Far && !r.Stunned && Flat(r.transform.position - p).magnitude < 3.5f) return true; return false; }
    /// <summary>Somebody who fights hand to hand and is after this one comes so near that a shot now would be the last one.</summary>
    protected bool Pressed { get { foreach (var f in All) if (Foe_(f, out var r) && !r.Far && !r.Stunned && r.Against == this && Flat(r.transform.position - transform.position).magnitude < 2.7f) return true; return false; } }

    // ---------------------------------------------------------------- the warrior frees those behind him

    Ranked ward, keeper;                              // ward: whom this warrior is going to help; keeper: who is coming to help this one
    /// <summary>Only for checks: this warrior has freed this one.</summary>
    public static System.Action<Ranked, Ranked> Freed;

    /// <summary>Who is on this one: the one who holds it in close combat, or an assassin on its way.</summary>
    Ranked Attacker { get { if (!Far || !Alive) return null; if (Close) return Holder; foreach (var f in All) if (Foe_(f, out var r) && r.Dashing && r.mark == this) return r; return null; } }

    /// <summary>The enemy a warrior goes for to help somebody who fights from afar, or null. He does not leave a duel for it, and only the nearest free one goes.</summary>
    protected Ranked Help()
    {
        if (!Watchful || !Arena.Fighting) return null; if (ward && !ward.Attacker) { if (ward.keeper == this) ward.keeper = null; ward = null; } if (ward) return ward.Attacker; if (Duel) return null;
        foreach (var f in All)
        {
            if (f is not Ranked a || !a || a.Flank != Flank || !a.Attacker || a.keeper && a.keeper.Alive && a.keeper.ward == a) continue; float mine = Flat(a.transform.position - transform.position).magnitude; if (mine > 9) continue; bool nearest = true;
            foreach (var g in All) if (g is Ranked o && o != this && o.Alive && o.Flank == Flank && o.Watchful && !o.ward && !o.Duel && !o.Stunned && Flat(a.transform.position - o.transform.position).magnitude < mine - .3f) { nearest = false; break; }
            if (nearest) { ward = a; a.keeper = this; return a.Attacker; }
        }
        return null;
    }

    /// <summary>He is there: from now on the enemy has to fight him.</summary>
    protected void Relieve()
    {
        if (!ward || !Alive || Stunned || ward.Attacker is not { Dashing: false } other || Flat(other.transform.position - transform.position).magnitude > 1.8f) return;
        Meet(other, Together); other.Meet(this, Together); Freed?.Invoke(this, ward); ward.keeper = null; ward = null;
    }

    // ---------------------------------------------------------------- the dash and who stops it

    /// <summary>For the checks: whom the last dash went for.</summary>
    public Ranked Goal => mark;
    /// <summary>The dash starts. It goes to the target of the rules (Targets.cs); at: to this one.</summary>
    protected void Charge(Ranked at = null)
    {
        if (!at) { if (Class != Job.Assassin) return; at = Choose(null); } if (!at) return; mark = at; fought = at; fought_at = Time.time; if (Class == Job.Warrior) Sprints++; Set_?.Invoke(this, at); round = -1; Cancel(); hunter = null; dashed = 0; dash = Flat(mark.transform.position - transform.position).magnitude / Speed + .4f;
        Fx.Shade(this, Tone, dash, .27f, true, .7f, .3f, 0, .045f); Fx.Dust(transform.position, Flat(transform.position - mark.transform.position).normalized * 1.8f, 8);
    }

    /// <summary>The low run of a dash, the same for everybody (owner, 27 December 2026: one movement animation of each type, own ones only where named; Lin's is her flying knee).</summary>
    protected static readonly Pose Low_ = new() { hip = new(.10f, .68f), pelvis = 30, turn = 66, chest = 44, twist = 70, lead = new(.30f, -.48f, .26f), rear = new(-.62f, -.26f, .30f), leadElbow = new(-.6f, -.8f, .3f), rearElbow = new(-.6f, -.4f, .6f), leadFoot = new(.46f, .14f, -.08f), rearFoot = new(-.62f, .22f, .10f), leadHeel = -10, rearHeel = 52, leadKnee = new(1, 0, .2f), rearKnee = new(1, 0, .3f) };
    /// <summary>The low run of this one.</summary>
    protected virtual Pose Running => Low_;
    protected float dashed;          // seconds of the dash so far: the way into its pose
    /// <summary>Not on the way round to the back: there the feet run.</summary>
    protected override Pose Evading { get { if (!Dashing || round >= 0) return null; var p = Pose.Mix(Posed, Running, Mathf.SmoothStep(0, 1, dashed / .08f)); return Right ? p : p.Flipped(); } }

    /// <summary>One picture of the dash, through everybody. False: it is over.</summary>
    protected bool Rush()
    {
        dash -= Time.deltaTime; dashed += Time.deltaTime; if (!mark || !mark.Alive || Stunned || dash <= 0) { dash = 0; round = -1; return false; } if (round >= 0) { if (Slips_()) return true; round = -1; dash = 0; Face(mark.transform.position - transform.position); return false; }
        var to = Flat(mark.transform.position - transform.position);
        if (to.magnitude < Ends) { dash = 0; Fx.Dust(transform.position, Aim, 6); if (Class != Job.Assassin) return false; Meet(mark, 2.5f); Ended?.Invoke(this, null); return Pounce(); }
        Head(to); Play("run", .08f); Tick(to.normalized * Speed); return true;
    }
    protected const float KneeFrom = 3;          // metres: from here the dash of a hero warrior into a lock becomes her flying knee
    /// <summary>So near to its goal the dash is over.</summary>
    protected virtual float Ends => Near;
    protected void Halt() { dash = 0; round = -1; }

    /// <summary>A warrior keeps his hands free for a moment: an assassin dashes in his search range and nobody is in its way yet.</summary>
    protected bool Alert { get { if (Watchful) foreach (var f in All) if (Foe_(f, out var r) && r.Class == Job.Assassin && (r.Eager || r.Dashing && !r.Rounding) && !r.Unseen && !r.hunter && Away(r) < Search) return true; return false; } }

    /// <summary>Kept from a dash by something that nothing calls one away from: a counter or an ultimate.</summary>
    protected virtual bool Tied => false;

    /// <summary>Can this warrior still be in the way of that dash: inside his search range and in time. off: metres he has to go for it.</summary>
    bool Reaches(Ranked r, out float off)
    {
        var d = Flat(r.transform.position - transform.position); float left = -Vector3.Dot(d, r.Aim); off = (d + r.Aim * left).magnitude;          // left: metres until the assassin is nearest; off: how near that is
        return d.magnitude < Search && left > 0 && off <= Mathf.Max(d.magnitude < Sees ? Catch : 0, Mathf.Min(Across, .8f + (left - .4f) / Speed * Lunge));
    }

    /// <summary>A dash this warrior can still break up. It comes before everything, also before his lock and his duel. Of several warriors only the one who is in its way first goes; of equal ones one who is not locked.</summary>
    Ranked Breakable()
    {
        foreach (var f in All)
        {
            if (!Foe_(f, out var r) || r.Class != Job.Assassin || !r.Dashing || r.Unseen || r.Rounding || r.hunter || !Reaches(r, out float mine)) continue; bool first = true, before = true;
            foreach (var g in All)
            {
                if (g == this) { before = false; continue; }
                if (g is Ranked { Alive: true, Stunned: false } o && o.Flank == Flank && o.Watchful && !o.quarry && !o.Tied && o.Reaches(r, out float theirs))
                {
                    bool locked = Locked, held = o.Locked; if (theirs < mine - .1f || theirs <= mine + .1f && (locked && !held || locked == held && before)) { first = false; break; }
                }
            }
            if (first) return r;
        }
        return null;
    }
    /// <summary>He would leave a blow or a run for it.</summary>
    protected bool Needed => Watchful && (quarry || Breakable());

    protected override bool OwnWay => Dashing || quarry;
    /// <summary>The warrior steps into the way of a dash. True as long as he is on his way.</summary>
    protected bool StepIn()
    {
        if (!Watchful) return false; if (!quarry && Breakable() is { } dasher) { quarry = dasher; dasher.hunter = this; Cancel(); }
        if (!quarry) return false; if (!quarry.Dashing) { quarry = null; return false; }
        var gap = Flat(quarry.transform.position - transform.position); float rest = -Vector3.Dot(gap, quarry.Aim); if (gap.magnitude < 1 || rest <= 0 && gap.magnitude < Catch) { Block(gap); return false; } if (rest <= 0) { quarry = null; return false; }          // too late, it is past him
        var way = gap + quarry.Aim * Mathf.Max(0, rest - .6f); if (way.magnitude > .15f) { Head(way); Play("run", .06f); Tick(Vector3.ClampMagnitude(way * 12, Lunge)); } else { Face(gap); Play("idle", .06f); Tick(Vector3.zero); }          // to the point where it will pass
        return true;
    }

    void Block(Vector3 gap)
    {
        var other = quarry; quarry = null; other.Halt(); other.Safe = false; if (gap.sqrMagnitude < .01f) gap = -other.Aim; Face(gap); other.Face(-gap);
        other.Startle(gap.normalized * Thrown); Hits.Guard(other.Middle - gap.normalized * Hits.Skin, -gap.normalized, this is Foe); Fx.Graze(other.Drawn + Vector3.up * .8f, gap.normalized, Tone); Fx.Dust(other.transform.position, gap.normalized, 6);
        Meet(other, Together); other.Meet(this, Together); Ended?.Invoke(other, this); Stopped?.Invoke(other, this);
    }
}
