using UnityEngine;

/// <summary>A simple enemy: walk up, circle, warn, strike. Some have a class (job) and do what it does in the team.</summary>
public class Foe : Ranked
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
    // From further away they throw a turning star.
    static readonly Strike Throw = new() { name = "hit3", windup = .6f, hold = .12f, recover = .6f, damage = 0, stay = true, art = Art.Wave };
    static readonly Strike Star = new() { damage = 6.4f, freeze = .1f, push = 3.6f }, Returned = new() { name = "star sent back", damage = 18, freeze = .16f, push = 5.5f, heavy = true, weight = 1 };
    float shoot = 4; static float quiet;              // seconds until the next throw; no two at once
    int blow = -1; float guard, tired;                // next blow; seconds the arms stay up; seconds until the next block
    public static int Guards;                         // for the checks

    protected override Color Tone => new(.05f, .75f, .68f);
    public static float Hard = 1, Fury = 1; public bool Giant { get; set; }       // how much health and how much damage this round brings

    Hero prey;                                        // whom it is after
    public Hero Prey => prey;
    public Job job = Job.Warrior;
    /// <summary>A real warrior, who breaks up dashes. The plain ones only fight like him.</summary>
    public bool Drilled;
    /// <summary>Has a class that the player should see.</summary>
    public bool Marked => job != Job.Warrior || Drilled;
    public override Job Class => job; public override Fighter Against => prey; protected override float Flank => 1; protected override bool Watchful => Drilled;
    /// <summary>Fights from afar: keeps away and throws stars.</summary>
    public bool Thrower => job == Job.Ranger;
    /// <summary>Its place in the team while the round has not begun yet.</summary>
    public Vector3 Spot;
    public const float March = 4.2f;                  // metres a second it goes there
    public bool Settled => !Alive || Flat(Spot - transform.position).magnitude < .5f;
    /// <summary>Everybody looks for an own opponent: near, not yet taken by others, best the one who is after this one too. A knight draws them on. A duel and, for throwers, a knight whom nobody fights come first.</summary>
    Hero Pick()
    {
        if (Rival is Hero rival) return rival; if (Must is Hero knight) return knight; Hero best = null; float least = 1e9f;
        foreach (var h in Hero.Team) if (h.Alive) { float v = Flat(h.transform.position - transform.position).magnitude - (h.job == Job.Knight ? 2.4f : 0) - (h == prey ? 1.5f : 0) - (h.Chosen == this ? 1.2f : 0); foreach (var f in All) if (f != this && f is Foe o && o.Alive && o.prey == h) v += 1.1f; v += Taste(h); if (v < least) { least = v; best = h; } }
        return best ? best : prey ? prey : Hero.One;
    }

    float wait = 1.5f, down;
    bool outer; float change, ring = 2.05f;           // outer: waits in the second ring; change: seconds until it may take the other ring, or change between running and steps; ring: how far away it wants to be now
    Vector3 flee = Vector3.right;                     // which way a thrower runs
    float turn = 1, sway, kept;                       // turn: which way it goes around, 1 or -1; sway: the same, smoothed, with the push of its neighbours; kept: seconds it stays with a turn made at the edge

    /// <summary>Which way and how fast it goes around its opponent: never quite still, not to and fro, and not into the edge of the court. to: the way to the opponent, length 1.</summary>
    float Around(Vector3 to, float spin)
    {
        float dt = Time.deltaTime; var side = Vector3.Cross(Vector3.up, to) * turn; sway = Mathf.Lerp(sway, spin, 1 - Mathf.Exp(-5 * dt)); kept -= dt;
        if (kept <= 0) { if (Outward(side)) { turn = sway = -turn; kept = 1.2f; } else if (sway * turn < -.35f && !Outward(-side)) turn = -turn; }
        return turn * Mathf.Max(.6f, sway * turn);
    }

    protected override void Awake() { base.Awake(); Light(2); Left++; Seen = true; wait = Random.Range(.5f, 1.8f); shoot = Random.Range(3f, 7f); quiet = 0; }
    void OnDestroy() { if (Alive) Left--; }

    public override Defence Toughness => Giant ? Defence.Giant : Defence.Foe;
    public override float Normal => 7.8f * Fury;                // the middle of Blows

    protected override void OnHurt()
    {
        wait = Mathf.Min(wait, Random.Range(.3f, 1.1f));          // a hit never makes them wait longer
        if (!Alive) { Left--; if (Left == 0 && Arena.Coming == 0) Fx.Slow(.3f, .45f); }       // the last one falls in slow motion
    }

    /// <summary>Now and then one gets the arms up against a light blow, and strikes back at once. Heavy blows and fire go through.</summary>
    protected override bool Parry(Fighter by, Strike s, Vector3 point)
    {
        if (Giant) return false;
        if (guard > 0 && !s.heavy) { }
        else if (s.heavy || s.weight > 0 || Stunned || move != null || tired > 0 || !Has("block") || Random.value > .4f) return false;
        guard = .34f; tired = 4; wait = .1f; Guards++;
        Face(by.transform.position - transform.position);
        var away = -Aim;
        Shove(away * 3, .06f); Fx.Block(point, away, false); Fx.Dust(transform.position, away, 4); FollowCam.Kick(.03f);
        current = null; Play("block", .03f, Mathf.Max(.0001f, set.Find("block").impact - .05f));
        return true;
    }

    /// <summary>Throws a star at her.</summary>
    public void Shoot() { shoot = Thrower ? Random.Range(2.2f, 3.4f) : Random.Range(6f, 10f); quiet = Time.time + (Thrower ? .8f : 2); if (!Alive || Stunned) return; Fx.Warn(transform.position + Vector3.up * 1.5f); Cancel(); target = null; Begin(Throw); }

    protected override void Struck(Strike s) { if (s.art == Art.Wave && prey) prey.StartCoroutine(Fly(this)); }

    static System.Collections.IEnumerator Fly(Foe by)
    {
        Hero hero = by.prey; var way = by.Aim; bool back = false; var warned = new System.Collections.Generic.HashSet<Hero>(); var star = Star; star.damage *= Fury; var again = Returned; again.damage *= Fury; var tone = by.Tone; var met = new System.Collections.Generic.HashSet<Fighter>();
        var at = by.transform.position + way * .6f + Vector3.up * .74f;
        const float air = 1.6f; float t = 0;
        for (; t < air && by; t += Time.deltaTime)
        {
            at += way * ((back ? 13 : 7.5f) * Time.deltaTime); Fx.Dart(new Vector3(at.x, Mathf.Lerp(at.y, .10f, Mathf.InverseLerp(air - .25f, air, t)), at.z), way, tone);          // at the end it comes down
            // Whoever stands in the way is hit.
            foreach (var h in Hero.Team.ToArray())
            {
                if (back || !h.Alive) continue; float far = Flat(h.transform.position - at).magnitude;
                if (far < 1.3f && warned.Add(h)) h.Shot(by);                                                   // she may step aside or raise the dome in time
                if (far >= (h.Guarding ? 1.2f : .42f)) continue;
                if (h.Guarding) { h.Deflect(by, at); hero = h; back = true; way = Flat(by.transform.position - at).normalized; tone = Color.red; t = 0; }
                else if (!h.Safe) { h.Hurt(by, star, at); yield break; }
            }
            if (back) foreach (var f in All.ToArray()) if (f is Foe && f.Alive && !met.Contains(f) && Flat(f.transform.position - at).magnitude < .55f) { met.Add(f); f.Hurt(hero, again, at); if (f == by) yield break; }
            yield return null;
        }
        if (t >= air && Mathf.Abs(at.x) < Edge) Fx.Land(at, tone, .10f);
    }

    void Update()
    {
        shoot -= Time.deltaTime;
        guard -= Time.deltaTime; tired -= Time.deltaTime;
        if (!Alive) 
        {
            Tick(Vector3.zero);                       // the fallen still fly, bounce and slide
            // The whole recorded fall is seen, then the body falls apart.
            down += Time.deltaTime; gone = Mathf.Clamp01((down - set.Find("fall").length - .3f) / .8f);
            if (gone > .3f) foreach (var r in GetComponentsInChildren<MeshRenderer>()) r.enabled = false;       // the painted shadow
            if (gone >= 1) Destroy(gameObject);
            return;
        }
        if (Stunned) guard = 0;
        if (guard > 0) { Halt(); Safe = false; if (Tick(Vector3.zero)) body.speed = .05f; return; }
        if (!Arena.Fighting)
        {
            // The team comes in and takes its places; the fight begins when they stand.
            prey = null; locked = outer = false; look_ = 0; Calm(); var gap = Flat(Spot - transform.position); bool go = gap.magnitude > (current == "run" ? .12f : .5f);
            if (!Tick(go ? gap.normalized * Mathf.Clamp(gap.magnitude * 6, 2, March) : Vector3.zero)) return;
            if (go) { Head(gap); Play("run", .15f); } else { Face(Vector3.left); Play("idle", .15f); } return;
        }
        Safe = false; if (Eager) { Eager = false; if (!Stunned) Charge(); }
        if (Dashing) { if (Rush()) { Safe = true; return; } wait = .1f; }
        else if (!Stunned && move == null && StepIn()) { wait = .1f; return; }
        if ((look_ -= Time.deltaTime) < 0 || !prey || !prey.Alive) { look_ = Random.Range(.5f, .9f); var old = prey; prey = Pick(); if (prey != old && !Thrower) locked = outer = false; }          // a new opponent: run there first
        var hero = prey; if (!hero) return;
        var to = Flat(hero.transform.position - transform.position);
        float far = to.magnitude;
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
                // Keeps away; far enough off it goes slowly to the side instead of standing there. Runs only as fast as running legs can show, or steps.
                // Whichever it does, it keeps to it for a moment.
                walk = Kerb(Aloof(hero, 5.4f) * 3.1f); float fast = walk.magnitude; var aside = Vector3.Cross(Vector3.up, way) * turn;
                if ((change -= Time.deltaTime) < 0 && locked != fast < (locked ? 2 : 1.3f)) { locked = !locked; change = locked ? .7f : .5f; }
                if (runs = !locked) { if (fast > .3f) flee = walk / fast; flee = Kerb(flee); flee = flee.magnitude > .1f ? flee.normalized : aside; walk = Past(flee * 2, null) * Mathf.Max(2.2f, fast); }
                else walk = fast > .3f ? Vector3.ClampMagnitude(walk, Stride) : Kerb(Vector3.ClampMagnitude(aside * .9f + Behind(hero, 5.4f), Stride));
            }
            else if (Holds(hero)) { locked = false; walk = Kerb(Patrol()); }
            else
            {
                bool back = ahead > 1 && hero.Chosen != this; if (back == outer) change = .35f; else if ((change -= Time.deltaTime) < 0) { outer = back; change = .35f; }          // the one she fights never draws back into the second ring
                float keep = outer ? 3.15f : wait > .35f ? 2.05f : 1.55f; runs = !Lock(far, outer ? 3.4f : 2.3f, outer ? 4.2f : 3.1f);
                ring = runs ? keep : Mathf.MoveTowards(ring, keep, 1.6f * Time.deltaTime); walk = runs ? Past(to, hero) * (job == Job.Assassin ? 4.6f : 3.6f) : Kerb(Circle(to, spin, ring, 1.15f));
            }
            if (runs) Head(walk); else Face(to);
        }
        if (!Tick(walk)) return;
        wait -= Time.deltaTime;
        if (hero.Alive && far < 2.3f && wait <= 0 && (!Thrower || far < 1.4f))
        {
            wait = Random.Range(.8f, 1.7f); Fx.Warn(transform.position + Vector3.up * 1.4f); target = hero;
            if (blow < 0) blow = Random.Range(0, Blows.Length);
            var s = Blows[blow++ % Blows.Length]; if (!Has(s.name)) s.name = "hit3"; s.damage *= Fury * (Giant ? 1.4f : 1); if (Giant) { s.heavy = true; s.windup *= 1.25f; }
            s.step = Mathf.Clamp(far - Reach(s.name) - .22f, 0, 1.7f);
            Begin(s); return;
        }
        if (hero.Alive && far > 2.2f && far < (Thrower ? 7 : 5.5f) && shoot <= 0 && Time.time > quiet) { Shoot(); return; }
        Play(runs ? "run" : !hero.Alive && Has("win") ? "win" : "idle", .15f);
    }
}
