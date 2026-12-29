using UnityEngine;

/// <summary>The crushing blow (Design/CRUSH.md): the one attack that asks for the player. An enemy stands still and raises both fists for CrushWind seconds, a ring fills on the floor, then everybody inside loses a large share of full health and is knocked down, whatever evades, blocks or shields. Any ultimate that hits this enemy before that interrupts it.
/// Never two at once. AUTO does not wait for it. The looks are the VFX lead's (Areas.Kind.Break, Fx.Broken, Fx.Heavy).</summary>
public partial class Foe
{
    public const float CrushWind = 2.6f, CrushWide = 3, CrushEvery = 7;          // seconds, metres, seconds from the end of one to the next
    public const float CrushPart = .60f, CrushGiant = .85f;                      // share of full health: of a warrior, of a giant
    public const int CrushStacks = 5; public const float CrushOpen = 6, CrushMana = .60f;        // interrupted: stacks of less defense, for so many seconds; mana for the hero who did it
    const float CrushFirst = 4, EldestWide = 4, EldestEvery = 5, Hale = .55f, Patience = 2;          // seconds into a round; the Eldest's own; so much of its health whoever begins still has; seconds after which one hero inside is enough
    const float Swallow = .10f, SwallowSize = .05f; public const int SwallowMost = 6, SwallowStacks = 2;          // the Lantern Eater, for every light: health, size; how many count, stacks of attack for each
    const float CrushLeaps = 1.9f;          // seconds into the wind-up: the take-off of its jump
    static readonly Strike Crush = new() { name = "hit3", pose = "crush", windup = CrushWind, hold = .40f, recover = .70f, freeze = .12f, stay = true, weight = 3, art = Art.Crush };

    float crushed_; int ring_; bool crushing; static float next; static int for_;          // next: when the next one may begin; for_: the round that is counted for; crushed_: seconds since this one began
    /// <summary>Whoever is preparing a crushing blow now, or null.</summary>
    public static Foe Crusher { get; private set; }
    /// <summary>0..1 of the time until the crushing blow lands, -1 without one. For the bar over its head.</summary>
    public float Crushing => crushing && !landed_ ? Mathf.Clamp01(crushed_ / CrushWind) : -1; bool landed_;
    /// <summary>Interrupted a moment ago: it takes more damage.</summary>
    public bool Cracked => Left(Source.HeavyBroken) > 0;
    /// <summary>For the checks: begun, interrupted, landed, and how many heroes they hit.</summary>
    public static int Crushes, Interrupts, Crushed, CrushedHeroes;
    /// <summary>A crushing blow was stopped, by this hero.</summary>
    public static event System.Action<Hero, Foe> Stopped;
    float RingWide => Giant && Trial.Now.eldest ? EldestWide : CrushWide;

    protected override bool Sealed => crushing || base.Sealed;
    public override bool Firm => crushing && Alive || base.Firm;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clean() { Tame = false; Fresh_(); Stopped = null; }
    /// <summary>A new field: nobody is preparing anything.</summary>
    internal static void Fresh_() { Crusher = null; next = 0; for_ = -1; }

    /// <summary>Only for checks: nobody begins a crushing blow by himself. It would kill whoever a check holds at half health.</summary>
    public static bool Tame;
    /// <summary>For the playground and the checks: a crushing blow now.</summary>
    public void AskCrush() { if (Alive && !crushing) { Fresh(); Heave(); } }

    /// <summary>One picture. True: it stands in its crushing blow and does nothing else.</summary>
    bool Crushes_(float dt)
    {
        if (crushing)
        {
            if (move == null && crushed_ > .1f) { Lower(false); return false; }          // over, or taken away by a check
            crushed_ += dt; if (crushed_ >= CrushLeaps && crushed_ - dt < CrushLeaps && !landed_) { Fx.Rolled(transform.position); FollowCam.Kick(.06f); }          // it leaves the floor (the Motion lead's move): dust and a small shake
            if (ring_ != 0 && !landed_) { Areas.Move(ring_, transform.position); Areas.Grow(ring_, Mathf.Min(raised / CrushWind, .999f)); } Safe = false; Tick(Vector3.zero); return true;
        }
        if (Tame || Dummy || Passer || post != Watch.None || job != Job.Warrior || !Arena.Fighting || Arena.Round < Trial.Now.crushFrom) return false;
        // The fight has one clock for all: a steady beat the player can learn, however fast the enemies fall. A giant comes before everybody else.
        if (for_ != Arena.Round) { for_ = Arena.Round; next = Time.time + CrushFirst; }
        if (Time.time < next || Crusher || !Giant && (big_ || Health < maxHealth * Hale) || Stunned || Dashing || Downed || Needed || move != null || guard > 0 || Reaches() < (Time.time > next + Patience ? 1 : 2)) return false;
        Heave(); return true;
    }
    static bool big_ { get { foreach (var f in All) if (f is Foe { Giant: true, Alive: true }) return true; return false; } }
    /// <summary>So many heroes would be hit if they stayed where they are.</summary>
    int Reaches() { int n = 0; foreach (var h in Hero.Team) if (h && h.Alive && Flat(h.transform.position - transform.position).magnitude < RingWide - .6f) n++; return n; }

    /// <summary>The last one or two of a round: they no longer keep their distance, guard a front or wait in a second ring, but go for the heroes.</summary>
    bool Final => !Dummy && Arena.Fighting && Arena.Coming == 0 && Left <= 2;

    void Heave()
    {
        Cancel(); Halt(); Crusher = this; crushing = true; landed_ = false; crushed_ = 0; Crushes++; Resist(true, true, CrushWind + .2f); Sound.Play(Cue.CrushRise); if (prey) Face(prey.transform.position - transform.position); target = null; ByHand = false; since = 0; Begin(Crush);
        Areas.Drop(ring_); ring_ = Areas.Show(Areas.Kind.Break, Areas.Sign.None, Flat(transform.position), RingWide, 0);
    }
    /// <summary>It is over, in one way or the other. shattered: an ultimate stopped it.</summary>
    void Lower(bool shattered)
    {
        if (!crushing) return; crushing = false; Sound.Hush(Cue.CrushRise); if (Crusher == this) Crusher = null; Resist(true, true, 0); next = Time.time + (Giant && Trial.Now.eldest ? EldestEvery : CrushEvery);
        if (ring_ != 0 && !landed_) { if (shattered) Areas.Shatter(ring_); else Areas.Drop(ring_); } ring_ = 0;
    }

    /// <summary>An ultimate has hit this one.</summary>
    protected override void Shaken(Fighter by)
    {
        if (!crushing || landed_ || !Alive) return; Lower(true); Interrupts++; Cancel(); Grant(Source.HeavyBroken, by, Trait.Defense, -CrushStacks, CrushOpen); Fx.Broken(this, RingWide); Sound.Play(Cue.CrushStopped); Sound.Shiver(40, 130); Texts.Say(this, Texts.Interrupted, Texts.Event, 3); Fresh(); Stagger(Vector3.zero, Defence.Held);
        if (by is Hero h) { h.Gain(CrushMana); Stopped?.Invoke(h, this); }
    }

    /// <summary>Nobody has stopped it.</summary>
    void Crash()
    {
        landed_ = true; Crushed++; var at = Flat(transform.position); Areas.Hit(ring_); Fx.Heavy(at, RingWide, Giant); Sound.Play(Cue.CrushLands); Sound.Shiver(80, 200); bool took = false; float share = Giant ? CrushGiant : CrushPart;
        foreach (var h in Hero.Team.ToArray()) if (h.Alive && Flat(h.transform.position - at).magnitude < RingWide && h.Crushed_(this, share)) { took = true; CrushedHeroes++; }
        if (Trial.Now.eater) { Trial.Swallowed++; if (Trial.Swallowed <= SwallowMost) FollowCam.Include(Trial.Light, 1.2f); if (Giant) { if (Trial.Swallowed <= SwallowMost) Lanterns.Swallow(Lanterns.Flame(SwallowMost - Trial.Swallowed), transform); Feed(1); } }
    }
    /// <summary>The Lantern Eater grows with so many lights. Only the first SwallowMost count.</summary>
    public void Feed(int lights)
    {
        lights = Mathf.Min(lights, SwallowMost - eaten); if (lights <= 0) return; eaten += lights; Glow(); Grant(Source.Lights, this, Trait.Attack, SwallowStacks * eaten, float.PositiveInfinity); float more = maxHealth / (1 + Swallow * (eaten - lights)) * Swallow * lights; maxHealth += more; Health += more; transform.localScale = Vector3.one * (1.45f * (1 + SwallowSize * eaten));
    }
    int eaten; /// <summary>Lights inside the Lantern Eater.</summary>
    public int Lights_ => eaten;
}

public partial class Hero
{
    /// <summary>So much more mana, 0..1.</summary>
    public void Gain(float mana) { if (Alive) Power = Mathf.Min(1, Power + mana); }

    /// <summary>The crushing blow of an enemy reaches this one: a share of full health, and down. A step aside, raised arms, the dome and barriers of light do not help; Sanctuary halves it, and whoever is up in an ultimate or cannot be hurt is spared. False: spared.</summary>
    public bool Crushed_(Foe by, float share)
    {
        if (casting || unhurt > 0 || Piercing) return false; Unrush(); evade = ward = -1; roll = 0; veil = 0; Safe = false; if (Guarding) { guard = -1; Barrier = 0; }
        float loss = maxHealth * share * (Sheltered ? 1 - Celeste.SanctuaryStacks * StackWorth / 100f : 1); if (Trial.Now.gentle) loss = Mathf.Min(loss, Mathf.Max(0, Health - 1));
        Take(by, new Fighter.Strike { name = "crush", damage = loss / Mathf.Max(.01f, Open * Versus(by) * by.Dealt), force = 9, heavy = true, freeze = .16f, push = 5, weight = 3 }, Drawn + Vector3.up * .8f); return true;
    }
}
