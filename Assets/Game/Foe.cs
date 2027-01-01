using UnityEngine;

/// <summary>A simple enemy: walk up, circle, warn, strike. Some have a class (job) and do what it does in the team.</summary>
public partial class Foe : Ranked
{
    public static int Left;
    public static bool Seen;

    // They step in with the blow, so distance alone does not keep her safe.
    static readonly Strike[] Blows =
    {
        new() { name = "hit3", windup = .5f, hold = .1f, recover = .7f, damage = 7.2f, freeze = .08f, push = 4 },
        new() { name = "hit9", windup = .56f, hold = .1f, recover = .6f, damage = 7.2f, freeze = .08f, push = 4.5f, flow = true },
        new() { name = "hit8", windup = .54f, hold = .12f, recover = .65f, damage = 8, freeze = .09f, push = 4.5f, flow = true },
        new() { name = "hit7", windup = .6f, hold = .12f, recover = .7f, damage = 8.8f, freeze = .1f, push = 5, flow = true, low = true, hop = .1f },
    };
    // A thrower held in close combat: a weak blow by hand, a third of a star.
    static readonly Strike Hand = new() { name = "hit3", windup = .5f, hold = .1f, recover = .5f, freeze = .06f, push = 2 };
    // From further away they throw a turning star.
    static readonly Strike Throw = new() { name = "hit3", windup = .6f, hold = .12f, recover = .6f, damage = 0, stay = true, art = Art.Wave };
    static readonly Strike Star = new() { shot = true, damage = 6.4f, freeze = .1f, push = 3.6f }, Returned = new() { name = "star sent back", damage = 18, freeze = .16f, push = 5.5f, heavy = true, weight = 1 };
    float shoot = 4; static float quiet;              // seconds until the next throw; no two at once. For whoever fights by hand the star is the one move besides its blows, so silence stops it; for a thrower it is the basic attack
    int blow = -1; float guard;                       // next blow; seconds the arms stay up
    public static int Guards;                         // for the checks

    protected override Color Tone => Soldier ? Silver : Boss == Mini.Brute ? Ember_ : new(.05f, .75f, .68f);
    public const float Blow = 2.1f;          // the damage of the first round; 2.5 until 1.25, lower since Lin evades less and her dome rests longer; 2.2 until 1.29, lower since the court is narrow and her stacks come one by one
    public static float Hard = 1, Fury = 1; public bool Giant { get; set; }       // how much health and how much damage this round brings

    Hero prey;                                        // whom it is after
    public Hero Prey => prey;
    Follower pal;                                     // or the golden soldier of a captain whom it fights in the place of a hero (Assail_); then prey is null
    public Follower Pal => pal;
    protected override void Forget() { prey = null; pal = null; order = Order.None; locked = outer = false; look_ = 0; }
    public Job job = Job.Warrior;
    /// <summary>A real warrior, who breaks up dashes. The plain ones only fight like him.</summary>
    public bool Drilled;
    /// <summary>Has a class that the player should see.</summary>
    public bool Marked => job != Job.Warrior || Drilled;
    public override Job Class => job; public override Fighter Against => pal ? pal : prey ? prey : null; protected override float Flank => 1; protected override bool Watchful => Drilled;
    /// <summary>Fights from afar: keeps away and throws stars.</summary>
    public bool Thrower => job == Job.Ranger;
    /// <summary>Its place in the team while the round has not begun yet.</summary>
    public Vector3 Spot;
    public const float March = 4.2f;                  // metres a second it goes there
    public bool Settled => !Alive || Flat(Spot - transform.position).magnitude < .5f;
    /// <summary>Whom it fights: the rules in Targets.cs.</summary>
    Hero Pick() { var c = Choose(pal ? pal : prey); pal = c is Follower p ? p : null; return c is Hero h ? h : pal ? null : prey && prey.Alive ? prey : Hero.One; }
    /// <summary>Only the plain ones fight the golden soldiers of a captain (Assail_); giants, mini bosses, throwers, the squads of the line and dummies keep to the heroes, and do not see the soldiers in their choice.</summary>
    protected override bool Picks_(Ranked r) => r is not Follower || !Giant && !Dummy && Boss == Mini.None && post == Watch.None && !Thrower;

    /// <summary>Only for checks: it is after this hero, for the next seconds.</summary>
    public void After(Hero h) { prey = h; pal = null; look_ = 9; }
    protected override void Look(Ranked at) { prey = at as Hero; pal = at as Follower; }

    float wait = 1.5f, down;
    bool outer; float change, ring = 2.05f;           // outer: waits in the second ring; change: seconds until it may take the other ring, or change between running and steps; ring: how far away it wants to be now
    float turn = 1, sway, kept;                       // turn: which way it goes around, 1 or -1; sway: the same, smoothed, with the push of its neighbours; kept: seconds it stays with a turn made at the edge

    /// <summary>Which way and how fast it goes around its opponent: never quite still, not to and fro, and not into the edge of the court. to: the way to the opponent, length 1.</summary>
    float Around(Vector3 to, float spin)
    {
        float dt = Time.deltaTime; var side = Vector3.Cross(Vector3.up, to) * turn; sway = Mathf.Lerp(sway, spin, 1 - Mathf.Exp(-5 * dt)); kept -= dt;
        if (kept <= 0) { if (Outward(side)) { turn = sway = -turn; kept = 1.2f; } else if (sway * turn < -.35f && !Outward(-side)) turn = -turn; }
        return turn * Mathf.Max(.6f, sway * turn);
    }

    protected override void Awake() { base.Awake(); Light(2); Left++; Seen = true; wait = Random.Range(.5f, 1.8f); shoot = Random.Range(3f, 7f); quiet = 0; }
    protected override void OnDestroy() { base.OnDestroy(); if (Crusher == this) Crusher = null; if (Alive) Left--; }

    protected override (float often, float times) Lucky => Giant ? (0, 1) : base.Lucky;          // a giant hits hard enough
    public override Defence Toughness => Giant ? Defence.Giant : Boss != Mini.None ? Defence.Mini_ : Thrower ? Defence.FoeAfar : Defence.Foe;
    public override float Normal => 7.8f * Fury;                // the middle of Blows
    /// <summary>The big and the armoured ones, giants and knights, have medium defense; the others none.</summary>
    protected override float Armor => Giant || job == Job.Knight || Boss == Mini.Captain ? Stats.MedDefense : 0;

    protected override void OnHurt()
    {
        wait = Mathf.Min(wait, Random.Range(.3f, 1.1f));          // a hit never makes them wait longer
        if (!Alive) { Sound.Play(Heavyset ? Cue.GiantFalls : Soldier ? Cue.SteelFalls : Cue.FoeFalls); Left--; LetGo_(); Leaderless(); if (Left == 0 && Arena.Coming == 0) Fx.Slow(.3f, .45f); }       // the last one falls in slow motion
    }

    /// <summary>A block by chance: with the chance of the class, only inside its front angle.</summary>
    public bool Guards_(Fighter by, in Strike s, float luck) => !Hero.Veiled(this) && luck < Stats.Of(job).block && Inside(by, s, Stats.Of(job).angle);

    /// <summary>Warriors and knights have a default block, with the chance of their class (Stats); plain enemies count as warriors, nobody else has one (owner, 28 December 2026). Against light blows only: heavy ones and fire go through. Then it strikes back at once.</summary>
    protected override bool Parry(Fighter by, Strike s, Vector3 point)
    {
        if (Heavyset || Dummy && Playground.Still) return false;
        if (guard > 0 && !s.heavy) { if (!Inside(by, s, Stats.Of(job).angle)) return false; }
        else if (s.heavy || s.weight > 0 || Stunned || move != null || !Has("block") || !Guards_(by, s, Random.value)) return false;
        guard = .34f; wait = .1f; Guards++; Texts.Say(this, Texts.Block, Texts.Event);
        Face(by.transform.position - transform.position);
        var away = -Aim;
        Shove(away * 3, .06f); Fx.Block(point, away, false, null, Soldier); if (Soldier) Sound.Play(Cue.SteelBlock); Fx.Dust(transform.position, away, 4); FollowCam.Kick(.03f);
        current = null; Play("block", .03f, Mathf.Max(.0001f, set.Find("block").impact - .05f));
        return true;
    }

    /// <summary>Throws a star at her.</summary>
    public void Shoot() { shoot = Thrower ? Random.Range(2.2f, 3.4f) : Random.Range(6f, 10f); quiet = Time.time + (Thrower ? .8f : 2); if (!Alive || Stunned) return; Fx.Warn(Drawn + Vector3.up * 1.5f); Cancel(); target = null; ByHand = false; since = 0; Begin(Throw); }
    protected override void Caught() => wait = Mathf.Min(wait, .4f);

    protected override void Struck(Strike s) { if (s.art == Art.Own) Landed_(s); if (s.art == Art.Crush) Crash(); if (s.art == Art.Wave && Afar_) Looses_(); else if (s.art == Art.Wave && prey && !Close) { Sound.Play(Cue.FoeShot); var star = Star; star.damage *= Hurts; prey.StartCoroutine(Fly(this, Aim, star, 7.5f, 1.6f, Fx.Shaft.Star)); } }

    static System.Collections.IEnumerator Fly(Foe by, Vector3 way, Strike star, float pace, float air, Fx.Shaft look)
    {
        Hero hero = by.prey; bool back = false; var warned = new System.Collections.Generic.HashSet<Hero>(); var again = Returned; again.damage *= Fury; var tone = by.Tone; var met = new System.Collections.Generic.HashSet<Fighter>();
        var at = by.transform.position + way * .6f + Vector3.up * .74f; var ride = by.Shift;
        float t = 0;
        for (; t < air && by; t += Time.deltaTime)
        {
            at += way * ((back ? 13 : pace) * Time.deltaTime); ride = Vector3.Lerp(ride, Crater.Shift(at), 1 - Mathf.Exp(-12 * Time.deltaTime)); var seen = new Vector3(at.x, Mathf.Lerp(at.y, .10f, Mathf.InverseLerp(air - .25f, air, t)), at.z) + ride; if (look == Fx.Shaft.Star) Fx.Dart(seen, way, tone); else Fx.Missile(look, seen, way);          // at the end it comes down
            // Whoever stands in the way is hit.
            foreach (var h in Hero.Team.ToArray())
            {
                if (back || !h.Alive) continue; float far = Flat(h.transform.position - at).magnitude;
                if (Vector3.Dot(Flat(h.transform.position - at), way) > 0 && Vector3.Cross(Flat(h.transform.position - at), way).magnitude < .6f) h.Aimed(.1f, -way);          // the star is on its way to her
                if (far < Mathf.Max(1.3f, pace * .12f) && warned.Add(h)) h.Shot(by);                                                   // she may step aside or raise the dome in time
                if (far >= (h.Guarding ? 1.2f : Mathf.Max(.42f, pace * .03f))) continue;
                if (h.Guarding) { h.Deflect(by, at, ride, star.damage); hero = h; back = true; way = Flat(by.transform.position - at).normalized; tone = Color.red; t = 0; }
                else if (!h.Safe) { star.way = way; if (by && by.Afar_) ShotHits++; h.Hurt(by, star, at + ride); yield break; }
            }
            if (!back) foreach (var p in Follower.Standing()) if (!p.Safe && Flat(p.transform.position - at).magnitude < Mathf.Max(.42f, pace * .03f)) { star.way = way; p.Hurt(by, star, at + ride); yield break; }          // a soldier of a captain who stands in the way
            if (back) foreach (var f in All.ToArray()) if (f is Foe && f.Alive && !met.Contains(f) && Flat(f.transform.position - at).magnitude < .55f) { met.Add(f); again.way = way; f.Hurt(hero, again, at + ride); if (f == by) yield break; }
            yield return null;
        }
        if (t >= air && Mathf.Abs(at.x) < Edge) Fx.Land(at, tone, .10f);
    }

    /// <summary>It fights a golden soldier of a captain by hand: walks up and strikes with the blows of its row, as it does a hero, without the play of rings and dashes.</summary>
    void Assail_()
    {
        var to = Flat(pal.transform.position - transform.position); float far = to.magnitude; var walk = Vector3.zero; bool runs = false;
        if (pal.Alive && !Stunned && move == null)
        {
            runs = !Lock(far, 2.3f, 3.1f); walk = runs ? Past(to, pal) * (Gait_ > 0 && !Giant ? Gait_ : 3.6f) : Kerb(Circle(to, 0, 1.55f, 1.15f));
            if (Firm) { walk = Vector3.zero; runs = false; } if (runs) Head(walk); else Face(to);
        }
        if (Hero.Veiled(this)) walk *= 1 - Hero.VeilSlow; walk *= Chilly; if (!Tick(walk)) return;
        wait -= Time.deltaTime; if (pal.Alive && far < 2.3f && wait <= 0) { wait = Random.Range(.8f, 1.7f); Swing(pal, far, false); return; }
        Play(runs ? "run" : "idle", .15f);
    }

    /// <summary>Strikes this hero or soldier with the next blow of its row, stepping in as far as needed. hard: as a giant does it.</summary>
    void Swing(Fighter hero, float far, bool hard)
    {
        Fx.Warn(Drawn + Vector3.up * 1.4f); target = hero;
        if (blow < 0) blow = Random.Range(0, Blows.Length);
        for (int i = 0; i < Blows.Length && Lacks(Blows[blow % Blows.Length].name, hero.transform.position.x > transform.position.x); i++) blow++;
        if (Boss != Mini.None) { Basic_(hero as Hero, far); return; }
        var s = Blows[blow++ % Blows.Length]; if (!Has(s.name)) s.name = "hit3"; s.damage *= Hurts * (Giant ? 1.4f : Hits(post)); if (Giant || hard) { s.heavy = true; s.windup *= 1.25f; }
        s.step = Mathf.Clamp(far - Arm(s.name) - .22f, 0, 1.7f);
        Begin(s);
    }

    /// <summary>Takes shape in half a second: the player may have the picture so wide that the place is seen. Looks only.</summary>
    public void Appear() => gone = coming = 1; float coming;
    /// <summary>It begins where it stands, also beside the court, and walks in from there.</summary>
    public void Enter() => outside = Mathf.Abs(transform.position.x);
    static readonly System.Collections.Generic.List<MeshRenderer> shades = new();

    void Update()
    {
        shoot -= Time.deltaTime; Grapple();
        guard -= Time.deltaTime; Arm_(); Afield_();
        if (!Alive) 
        {
            if (Flee_()) return;
            Lower(false); Tick(Vector3.zero);         // the fallen still fly, bounce and slide
            // The whole recorded fall is seen, then the body falls apart.
            float was = gone; down += Time.deltaTime; gone = Mathf.Clamp01((down - set.Find("fall").length - .3f) / .8f); Fx.Fade(this, was, gone);
            if (gone > .3f) { GetComponentsInChildren(shades); foreach (var r in shades) r.enabled = false; }          // the painted shadow
            if (gone >= 1) Destroy(gameObject);
            return;
        }
        if (coming > 0) gone = coming = Mathf.Max(0, coming - Time.deltaTime / .5f);
        if (Stunned) guard = 0;
        if (guard > 0) { Halt(); Safe = false; if (Tick(Vector3.zero)) body.speed = .05f; return; }
        if (Dummy) { if (Health < maxHealth * .4f || Time.time > struckAt + 3) Health = maxHealth; if (Playground.Still) { Serve(); return; } }
        if (!Arena.Fighting)
        {
            // The team comes in and takes its places; the fight begins when they stand.
            prey = null; locked = outer = false; look_ = 0; Calm();
            if (Arena.Over < 0 && Has("win")) { if (Tick(Vector3.zero)) Play("win", .2f); return; }          // they have won, over the party or at the light: each kind has its victory
            var gap = Flat(Spot - transform.position); bool go = gap.magnitude > (current == "run" ? .12f : .5f);
            if (!Tick(go ? gap.normalized * Mathf.Clamp(gap.magnitude * 6, 2, March) : Vector3.zero)) return;
            if (go) { Head(gap); Play("run", .15f); } else { Face(Vector3.left); Play("idle", .15f); } return;
        }
        if (Outside_ && !Stunned && !Dashing && move == null) { prey = null; locked = outer = false; var way = Vector3.left * Mathf.Sign(transform.position.x); Head(way); if (Tick(way * March)) Play("run", .15f); return; }          // first onto the court
        Safe = false; if (Eager) { Eager = false; if (!Stunned) Charge(); }
        Hero.Ring(this); if (!Dashing && Crushes_(Time.deltaTime)) return; if (Mini_()) return; if (Drill_()) return;
        if (Dashing) { if (Rush()) { Safe = job == Job.Assassin; return; } wait = job == Job.Assassin ? 0 : .1f; }
        else if (!Stunned && (move == null || landed || Needed) && StepIn()) { wait = .1f; return; }
        Relieve(); if ((look_ -= Time.deltaTime) < 0 || (pal ? !pal.Alive : !prey || !prey.Alive)) { look_ = Random.Range(.45f, .65f); var old = prey; var was = pal; prey = Pick(); if ((prey != old || pal != was) && !Thrower) locked = outer = false; }          // a new opponent: run there first
        if (pal) { Assail_(); return; }
        var hero = prey; if (!hero) return;
        var to = Flat(hero.transform.position - transform.position);
        float far = to.magnitude;
        if (!Stunned && !Giant && !Dummy && Boss == Mini.None && move == null && Springs(far)) { Charge(hero); if (Rush()) { Safe = job == Job.Assassin; return; } }
        var walk = Vector3.zero; bool runs = false;
        if (hero.Alive && !Stunned && move == null)
        {
            // A step away while waiting, close only to strike. Several around one hero spread out; the third and later ones wait in a second ring.
            float spin = hero.Spin; int ahead = 0; var way = far > .01f ? to / far : Aim;
            foreach (var f in All)
            {
                if (f == this || f is not Foe o || !o.Alive || o.prey != hero) continue; var d = Flat(o.transform.position - hero.transform.position); if (d.magnitude < far + (outer && !o.outer ? .3f : -.25f)) ahead++;          // whoever waits outside only comes in when there is really room
                float angle = Vector3.SignedAngle(-to, d, Vector3.up); if (Mathf.Abs(angle) < 75) spin -= Mathf.Sign(angle) * (1 - Mathf.Abs(angle) / 75) * 1.7f;
            }
            spin = Around(way, spin);
            if (Thrower)
            {
                // Keeps away; where the place is good it goes slowly to the side instead of standing there. Caught, it strikes by hand, then breaks away.
                away_ -= Time.deltaTime; if (Close && away_ <= 0) walk = Kerb(Circle(to, turn, 1.35f, 1)); else if (runs = Retreat(hero, Final ? 3.2f : 5.8f, out var go)) walk = Past(go * 2, null) * 3.6f; else walk = Kerb(Vector3.ClampMagnitude(go + Vector3.Cross(Vector3.up, way) * (turn * .7f), Stride)); locked = !runs;
            }
            else
            {
                bool back = !Final && ahead > 1 && hero.Chosen != this; if (back == outer) change = .35f; else if ((change -= Time.deltaTime) < 0) { outer = back; change = .35f; }          // the one she fights never draws back into the second ring
                float keep = outer ? 3.15f : wait > .35f ? 2.05f : 1.55f; runs = !Lock(far, outer ? 3.4f : 2.3f, outer ? 4.2f : 3.1f);
                ring = runs ? keep : Mathf.MoveTowards(ring, keep, 1.6f * Time.deltaTime); walk = runs ? Past(to, hero) * (Gait_ > 0 && !Giant ? Gait_ : 3.6f) : Kerb(Circle(to, spin, ring, 1.15f));
            }
            if (Firm) { walk = Vector3.zero; runs = false; } if (runs) Head(walk); else Face(Reloading ? -to : to);
        }
        if (Hero.Veiled(this)) walk *= 1 - Hero.VeilSlow; walk *= Chilly; if (!Tick(walk)) return;
        wait -= Time.deltaTime; if (Afar_ && !Close && Shoots_()) return;
        if (Thrower && Close)
        {
            if (hero.Alive && far < 2.2f && wait <= 0 && away_ <= 0) { wait = Random.Range(.8f, 1.7f); away_ = Escape; Fx.Warn(Drawn + Vector3.up * 1.4f); target = hero; var s = Hand; s.damage = Star.damage * Weak * Hurts; s.step = Mathf.Clamp(far - Arm(s.name) - .22f, 0, 1.2f); ByHand = true; since = 0; Begin(s); return; }
        }
        else if (hero.Alive && far < 2.3f && wait <= 0 && !Thrower)
        {
            wait = Random.Range(.8f, 1.7f); Swing(hero, far, false); return;
        }
        if (hero.Alive && !Close && (Thrower || far > 2.2f) && far < (Thrower ? 7 : 5.5f) && shoot <= 0 && post == Watch.None && Boss == Mini.None && (Thrower || !Silenced) && Time.time > quiet && (shoot < -2 || !Pressed)) { Shoot(); return; }
        Play(runs ? "run" : !hero.Alive && Has("win") ? "win" : "idle", .15f);
    }
}
