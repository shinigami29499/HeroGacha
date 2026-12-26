using UnityEngine;

/// <summary>What every class does because of its place in the team, the same for heroes and enemies: the assassin dashes to the last column, the warrior breaks that up, the knight holds the front, whoever fights from afar stays behind it and has to shoot at a knight nobody fights.</summary>
public abstract class Ranked : Fighter
{
    const float Speed = 10, Near = 1.5f;              // dash: metres a second; so near to the goal it is over
    public const float Catch = 1.3f; const float Sees = 2.8f, Lunge = 8, Stop = .7f, Together = 4;          // a dash that passes so near is broken up; from how far off the warrior reacts; metres a second he steps in; seconds the assassin is stunned; seconds both then fight only each other
    const float Limit = Formation.Front + .9f, Melee = 2.5f;          // so far beyond the middle a knight still goes; so near somebody fights a knight

    public abstract Job Class { get; }
    /// <summary>Whom this one fights.</summary>
    public abstract Fighter Against { get; }
    /// <summary>-1: the side of the heroes, 1: the side of the enemies.</summary>
    protected abstract float Flank { get; }
    /// <summary>Breaks up dashes.</summary>
    protected abstract bool Watchful { get; }
    public int Column { get; set; } = 1;
    /// <summary>The round begins now: an assassin dashes, if it is free to.</summary>
    public bool Eager;
    public bool Far => Kit.Of(Class).Far;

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
    void Meet(Ranked other, float seconds) { rival = other; until = Time.time + seconds; look_ = 0; }
    /// <summary>The fight is over.</summary>
    protected void Calm() { dash = 0; rival = quarry = null; }

    /// <summary>Somebody fights this one from close by.</summary>
    public bool Engaged { get { foreach (var f in All) if (Foe_(f, out var r) && !r.Far && r.Against == this && Flat(r.transform.position - transform.position).magnitude < Melee) return true; return false; } }

    /// <summary>Whoever fights from afar has to shoot at the nearest enemy knight that nobody engages. Null: a free choice.</summary>
    public Ranked Must
    {
        get
        {
            if (!Far) return null; Ranked best = null; float least = 1e9f;
            foreach (var f in All) if (Foe_(f, out var r) && r.Class == Job.Knight && !r.Engaged) { float d = Flat(r.transform.position - transform.position).magnitude - (r == Against ? 1.5f : 0); if (d < least) { least = d; best = r; } }
            return best;
        }
    }

    /// <summary>What the class adds to the distance when it chooses: the assassin wants the last column first, the knight nobody far behind the enemy's front.</summary>
    protected float Taste(Ranked of) => Class == Job.Assassin ? -100 * of.Column : Class == Job.Knight && Beyond(of) is > 0 and var d && Company() ? 3 + 3 * d : 0;

    float Beyond(Fighter f) => -Flank * f.transform.position.x - Limit;
    bool Company() { foreach (var f in All) if (f is Ranked r && r.Alive && r.Flank == Flank && r.Class != Job.Knight) return true; return false; }

    // ---------------------------------------------------------------- the knight holds the front

    /// <summary>The opponent stands too deep in the enemy team: a knight does not follow, unless nobody else is left to do it.</summary>
    protected bool Holds(Fighter foe) => Class == Job.Knight && Beyond(foe) > 0 && Company();
    float pacing = 1;
    /// <summary>Walks up and down along the own front. Never faster than the footwork.</summary>
    protected Vector3 Patrol() { var at = transform.position; if (at.z > Back - .6f) pacing = -1; else if (at.z < Front_ + .6f) pacing = 1; return new Vector3(Mathf.Clamp(Flank * Formation.Front - at.x, -1, 1) * 1.2f, 0, pacing * .9f); }

    // ---------------------------------------------------------------- those who fight from afar stay behind it

    bool backing;
    /// <summary>A step back behind the own melee, as long as the target stays in reach. Zero if the place is good.</summary>
    protected Vector3 Behind(Fighter foe, float reach)
    {
        float sum = 0; int n = 0; foreach (var f in All) if (f is Ranked r && r.Alive && r.Flank == Flank && !r.Far && r.Class != Job.Assassin) { sum += r.transform.position.x; n++; }
        if (n == 0) return Vector3.zero; float deep = (transform.position.x - sum / n) * Flank, gap = Flat(foe.transform.position - transform.position).magnitude;
        backing = deep < (backing ? 1.3f : .7f) && gap < reach - (backing ? .2f : .8f); return backing ? Vector3.right * (Flank * 1.3f) : Vector3.zero;
    }

    // ---------------------------------------------------------------- the dash and who stops it

    /// <summary>The nearest one in the last column of the other team; if that is empty, in the second. Nobody there: null.</summary>
    Ranked Deepest()
    {
        Ranked best = null; float least = 0;
        foreach (var f in All) if (Foe_(f, out var r) && r.Column > 1) { float d = Flat(r.transform.position - transform.position).magnitude - 100 * r.Column; if (!best || d < least) { best = r; least = d; } }
        return best;
    }

    /// <summary>The assassin starts its dash.</summary>
    protected void Charge()
    {
        if (Class != Job.Assassin || !(mark = Deepest())) return; Cancel(); hunter = null; dash = Flat(mark.transform.position - transform.position).magnitude / Speed + .4f;
        Fx.Shade(this, Tone, dash, .27f, true, .7f, .3f, 0, .045f); Fx.Dust(transform.position, Flat(transform.position - mark.transform.position).normalized * 1.8f, 8);
    }

    /// <summary>One picture of the dash, through everybody. False: it is over.</summary>
    protected bool Rush()
    {
        dash -= Time.deltaTime; if (!mark || !mark.Alive || Stunned || dash <= 0) { dash = 0; return false; }
        var to = Flat(mark.transform.position - transform.position);
        if (to.magnitude < Near) { dash = 0; Meet(mark, 2.5f); Fx.Dust(transform.position, Aim, 6); Ended?.Invoke(this, null); return false; }
        Head(to); Play("run", .08f); Tick(to.normalized * Speed); return true;
    }
    protected void Halt() => dash = 0;

    /// <summary>The warrior steps into the way of a dash. True as long as he is on his way.</summary>
    protected bool StepIn()
    {
        if (!Watchful) return false;
        if (!quarry)
            foreach (var f in All)
            {
                if (!Foe_(f, out var r) || !r.Dashing || r.hunter && r.hunter.Alive && r.hunter.quarry == r) continue; var d = Flat(r.transform.position - transform.position); float left = -Vector3.Dot(d, r.Aim);          // left: metres until it is nearest
                if (d.magnitude < Sees && left > 0 && (d + r.Aim * left).magnitude < Catch) { quarry = r; r.hunter = this; break; }
            }
        if (!quarry) return false; if (!quarry.Dashing) { quarry = null; return false; }
        var gap = Flat(quarry.transform.position - transform.position); float rest = -Vector3.Dot(gap, quarry.Aim); if (gap.magnitude < .95f || rest <= 0) { Block(gap); return false; }
        var way = gap + quarry.Aim * Mathf.Max(0, rest - .6f); if (way.magnitude > .15f) { Head(way); Play("run", .06f); Tick(Vector3.ClampMagnitude(way * 12, Lunge)); } else { Face(gap); Play("idle", .06f); Tick(Vector3.zero); }          // to the point where it will pass
        return true;
    }

    void Block(Vector3 gap)
    {
        var other = quarry; quarry = null; other.dash = 0; other.Safe = false; if (gap.sqrMagnitude < .01f) gap = -other.Aim; Face(gap); other.Face(-gap);
        other.Stagger(gap.normalized * 2.2f, Stop); Fx.Graze(other.transform.position + Vector3.up * .8f, gap.normalized, Tone); Fx.Dust(other.transform.position, gap.normalized, 6);
        Meet(other, Together); other.Meet(this, Together); Ended?.Invoke(other, this);
    }
}
