using UnityEngine;

/// <summary>The fire boxer. She fights by herself with four skills; the stick leads her, skill 4 can be called by hand.</summary>
public class Hero : Fighter
{
    public static Hero One;

    // Every blow travels: it drives the enemy back and she presses after. Ends in the MMA kick.
    static readonly Strike[] Combo =
    {
        new() { name = "hit1", windup = .16f, hold = .06f, recover = .24f, damage = 7,  freeze = .10f, push = 4.2f, step = .7f, follow = 1.6f },
        new() { name = "hit9", windup = .25f, hold = .07f, recover = .28f, damage = 8,  freeze = .12f, push = 4.6f, step = 1,   follow = 1.8f, flow = true },
        new() { name = "hit7", windup = .27f, hold = .08f, recover = .28f, damage = 10, freeze = .15f, push = 4.6f, step = 1.1f, follow = 1.2f, flow = true, low = true, hop = .14f },
        new() { name = "hit8", windup = .27f, hold = .08f, recover = .3f,  damage = 10, freeze = .15f, push = 4.4f, step = .9f, follow = 1.6f, flow = true },
        new() { name = "hit5", windup = .32f, hold = .20f, recover = .46f, damage = 20, freeze = .25f, push = 6.5f, step = .9f, heavy = true, weight = 2 },
    };
    // The same, from the third blow on, while the stick points at the enemy: kicks.
    static readonly Strike[] Kicks =
    {
        new() { name = "hit6", windup = .24f, hold = .10f, recover = .36f, damage = 11, freeze = .14f, push = 5, step = .9f, follow = 1.4f },
        new() { name = "hit4", windup = .28f, hold = .14f, recover = .4f, damage = 13, freeze = .19f, push = 6, step = 1, follow = 2 },
        Combo[4],
    };
    // Hit while running: she flies in with the knee.
    static readonly Strike Flying = new() { name = "hit7", windup = .36f, hold = .2f, recover = .34f, damage = 14, freeze = .13f, push = 5, step = 2.4f, follow = 1.5f, flow = true, low = true, hop = .34f, weight = 1 };
    float running;                                    // seconds she has been running

    // Skill 4: from high in the air both fists into the floor.
    static readonly Strike Slam = new() { name = "hit2", pose = "slam", windup = 1.08f, hold = .62f, recover = .5f, freeze = .14f, hop = 1.75f, heavy = true, stay = true, weight = 3, art = Art.Phoenix };
    static readonly Strike Quake = new() { damage = 34, freeze = .16f, push = 3, weight = 3 };

    // Counter attacks. After stepping aside: a crescent flies at the enemy. Out of the dome: the floor breaks open in front of her.
    static readonly Strike WaveKick = new() { name = "hit6", windup = .2f, hold = .18f, recover = .4f, damage = 9, freeze = .05f, push = 4, heavy = true, stay = true, weight = 1, art = Art.Wave };
    static readonly Strike LavaKick = new() { name = "hit5", windup = .3f, hold = .3f, recover = .5f, damage = 10, freeze = .06f, push = 3, heavy = true, stay = true, weight = 2, art = Art.Lava };
    static readonly Strike Flame = new() { damage = 14, freeze = .08f, push = 4.5f, heavy = true, weight = 1 }, Magma = new() { damage = 16, freeze = .1f, push = 2, heavy = true, weight = 1 };

    // --- The four skills, designed by the owner on 26 December 2026.
    // 1 Flame Fists: attacks by herself; every hit that lands makes her faster and stronger for a while.
    const float Interval = .85f, Faster = .05f, Stronger = .04f, Fresh = 4; public const int Most = 12;
    public int Stacks { get; private set; } float fresh, next;       // fresh: seconds until the stacks are lost; next: seconds until the next blow
    float Haste => 1 + Faster * Stacks; float Might => 1 + Stronger * Stacks;
    // 2 Fire Dome: rises by itself when a blow or shot would hit; stops it, stuns, throws shots back; then she heals.
    public const float DomeRest = 9; const float DomeTime = 1.5f, HealTime = 4, HealRate = 5;
    public float DomeWait { get; private set; } float healing, spark;
    // 3 Ember Step (always on): steps aside very often. After a step or a block she strikes back.
    public const float Evade = .40f;
    // 4 Dragon Flame: calls the phoenix and slams the floor: stuns and burns everybody around.
    const float SlamRest = 14, SlamWide = 3.4f, SlamStun = 2.4f, BurnTime = 4, BurnRate = 6;
    public float Power { get; private set; } = .45f;                 // 0..1, full = skill 4 is ready
    /// <summary>Skill 4 is used by itself as soon as it is worth it.</summary>
    public static bool Auto = true;
    /// <summary>Only for checks: nothing but skill 1.</summary>
    public static bool Plain;

    public static int Flights, Fires, Blocks, Dodges, Counters, Deflects, Slams;          // for the checks

    int chain; bool kicks;                            // where she is in the chain; every other chain has kicks
    float idle, roll; Vector3 rollDir;
    bool won;
    float cheer;                                      // seconds of the victory move left; later its raised arms hide her face
    float guard = -1, open;                           // guard: seconds since the dome went up, -1 = down; open: seconds left to strike back
    Fighter prey;                                     // whom the counter goes to
    bool answering, slamming;

    bool CanCounter => open > 0 && prey && prey.Alive;
    public bool Guarding => guard >= 0 && Alive;
    protected override Pose Shelter => Poses.Dome;

    protected override void Scored(Fighter other) { Stacks = Mathf.Min(Most, Stacks + 1); fresh = Fresh; }

    /// <summary>Every blow against her comes here first: an open dome stops it, else she may step aside, else a ready dome rises.</summary>
    protected override bool Parry(Fighter by, Strike s, Vector3 point)
    {
        if (guard < 0 && !Plain)
        {
            if (!Stunned && Random.value < Evade) { Slip(by); return true; }
            if (DomeWait <= 0) Raise(by);
        }
        if (guard < 0) return false;
        Face(by.transform.position - transform.position); var away = -Aim;
        Shove(away * 1.2f, .08f); Fx.Block(point, away, true); Fx.Dust(transform.position, away, 5); FollowCam.Kick(.2f); Fx.Slow(.35f, .28f);
        by.Stagger(-away * 4.5f, 1.6f); prey = by; open = 1.4f; Blocks++;
        return true;
    }

    /// <summary>A thrown star is about to hit her.</summary>
    public void Shot(Fighter by)
    {
        if (!Alive || Safe || Guarding || Plain) return;
        if (!Stunned && Random.value < Evade) Slip(by); else if (DomeWait <= 0) Raise(by);
    }

    void Raise(Fighter by)
    {
        Recover(); chain = 0; roll = 0; guard = 0; DomeWait = DomeRest; healing = HealTime; current = null; Face(by.transform.position - transform.position); Fx.Shield(this);
        foreach (var f in All) if (f is Foe && f != by && Flat(f.transform.position - transform.position).magnitude < 1.35f) f.Nudge(Flat(f.transform.position - transform.position).normalized * 4);       // the growing dome pushes them off
    }

    /// <summary>Slips past the enemy to its other side.</summary>
    void Slip(Fighter by)
    {
        Recover(); chain = 0; Safe = true; prey = by; open = 1.2f; Dodges++; Fx.Slow(.4f, .28f);
        var to = Flat(by.transform.position - transform.position).normalized; var side = Vector3.Cross(Vector3.up, to) * (transform.position.z > .5f == to.x > 0 ? 1 : -1);
        rollDir = (to * .55f + side).normalized; Face(rollDir); roll = .40f; current = null; Play("dodge", .05f, .0001f);
        Fx.Shade(this, Tone, .42f, .27f, true, .7f, .3f, 0, .045f); Fx.Echo(this, Tone, 1); Fx.Dust(transform.position, -rollDir * 1.8f, 8);
    }

    /// <summary>A shot meets the dome: it goes back to whoever threw it.</summary>
    public void Deflect(Fighter by, Vector3 point)
    {
        var away = Flat(transform.position - point).normalized;
        Shove(away * 1.2f, .07f); Fx.Block(point, away, true); Fx.Slow(.4f, .16f); FollowCam.Kick(.16f); prey = by; open = 1.4f; Deflects++;
    }

    protected override void Struck(Strike s)
    {
        if (s.art == Art.Wave) StartCoroutine(FlyWave(Aim));
        if (s.art == Art.Lava) StartCoroutine(OpenFloor(Aim));
        if (s.art == Art.Phoenix)
        {
            var at = transform.position + Aim * .5f + Vector3.up * .55f;
            Fx.Quake(at, Right ? 1 : -1, Tone); Fx.Slow(.30f, .32f);
            Slams++; FollowCam.Kick(.75f); Fx.Dust(transform.position, Aim, 14); var hard = Quake; hard.damage *= Might;
            foreach (var f in All.ToArray())
                if (f is Foe && f.Alive && Flat(f.transform.position - at).magnitude < SlamWide)
                {
                    f.Hurt(this, hard, f.transform.position + Vector3.up * .6f); if (!f.Alive) continue;
                    f.Stagger(Flat(f.transform.position - at).normalized * 3.5f, SlamStun); f.Ignite(this, BurnTime, BurnRate);
                }
        }
    }

    System.Collections.IEnumerator FlyWave(Vector3 dir)
    {
        Fires++;
        const float way = 5.5f, seconds = .42f; var from = transform.position; var met = new System.Collections.Generic.HashSet<Fighter>();
        Fx.Wave(from + dir * .7f + Vector3.up * .75f, dir * way, seconds, Tone);
        for (float t = 0; t < seconds; t += Time.deltaTime)
        {
            var at = from + dir * (.7f + way * t / seconds);
            foreach (var f in All.ToArray())
                if (f is Foe && f.Alive && !met.Contains(f) && Flat(f.transform.position - at).magnitude < .9f) { met.Add(f); f.Hurt(this, Strong(Flame), f.transform.position + Vector3.up * .8f); }
            yield return null;
        }
    }

    System.Collections.IEnumerator OpenFloor(Vector3 dir)
    {
        Fires++;
        var from = transform.position; var met = new System.Collections.Generic.HashSet<Fighter>(); var across = Vector3.Cross(Vector3.up, dir);
        for (int i = 0; i < 4; i++)
        {
            var at = from + dir * (.95f + 1.05f * i);
            Fx.Erupt(at + across * (i % 2 == 0 ? -.25f : .25f), Tone, 1 + .14f * i); FollowCam.Kick(.14f + .03f * i);
            foreach (var f in All.ToArray())
                if (f is Foe && f.Alive && !met.Contains(f) && Flat(f.transform.position - at).magnitude < 1.05f) { met.Add(f); f.Hurt(this, Strong(Magma), f.transform.position + Vector3.up * .5f); }
            yield return new WaitForSeconds(.085f);
        }
    }

    Strike Strong(Strike s) { s.damage *= Might; return s; }

    /// <summary>Strikes back: with the crescent after a step, with the breaking floor out of the dome.</summary>
    void Answer(Strike s) { open = 0; guard = -1; chain = 0; roll = 0; answering = true; Counters++; Attack(s, prey); }

    protected override void Awake() { base.Awake(); One = this; }
    public float Down { get; private set; }           // seconds since she was beaten
    protected override void OnHurt() { if (!Alive) Fx.Slow(.3f, .6f); }

    void Update()
    {
        float dt = Time.deltaTime; if (TouchPad.Take(TouchPad.Key.Auto)) Auto = !Auto;
        open -= dt; next -= dt; DomeWait = Mathf.Max(0, DomeWait - dt); if (!slamming) Power = Mathf.Min(1, Power + dt / SlamRest);
        if ((fresh -= dt) < 0) Stacks = 0;
        if (healing > 0 && Alive) { healing -= dt; Health = Mathf.Min(maxHealth, Health + HealRate * dt); if ((spark -= dt) < 0) { spark = .07f; Fx.Mend(transform.position); } }
        if (!Alive) Down += dt;

        if (roll > 0)
        {
            roll -= dt; Safe = true; Tick(rollDir * Mathf.Lerp(2.5f, 9f, roll / .40f));
            body.speed = 2.1f;                        // the recorded dodge is slower than ours
            if (roll <= .08f) { roll = 0; if (CanCounter) Answer(WaveKick); }
            return;
        }
        if (move == null) answering = slamming = false;
        Safe = answering || slamming;
        if (guard >= 0) { guard += dt; if (guard > DomeTime) guard = -1; }

        // The stick leads her; without it she goes to the nearest enemy by herself.
        var stick = TouchPad.Stick; bool led = stick.magnitude > .25f; var foe = Nearest(99); var to = foe ? Flat(foe.transform.position - transform.position) : Vector3.zero;
        var dir = led ? new Vector3(stick.x, 0, stick.y).normalized * Mathf.Max(.6f, stick.magnitude) : foe && to.magnitude > 2.1f ? to.normalized : Vector3.zero; if (guard >= 0) dir = Vector3.zero;
        bool free = Tick(dir * 5.6f);
        if (!Alive || Stunned) { chain = 0; answering = slamming = false; if (!Alive) guard = -1; return; }

        if (guard >= 0)
        {
            idle = 0;
            if (guard > .55f && CanCounter) { Answer(LavaKick); return; }
            var m = set.Find("block"); if (m == null) { Play("idle", .05f); return; }                       // the fighting stance is a guard too
            const float raise = .1f;                                             // only the last bit of raising the arms, then the pose is held
            if (current != "block") Play("block", .04f, Mathf.Max(.0001f, m.impact - raise));
            body.speed = guard < raise ? 1 : .05f;
            return;
        }
        if (!free && !CanChain) return;
        if (Power >= 1 && !Plain && foe && to.magnitude < SlamWide - .4f && !answering && (TouchPad.Take(TouchPad.Key.Power) || Auto)) { Cast(); return; }
        if (foe && !answering && next <= 0 && (!led || free && to.magnitude < 1.6f))
        {
            // A long run ends in a flying knee, otherwise the next blow of the chain.
            if (free && running > .30f && to.magnitude < 3.1f && to.magnitude > 1.5f) { chain = 0; Flights++; running = 0; next = Interval / Haste; Attack(Flying, foe); return; }
            if (to.magnitude < 2.35f)
            {
                if (idle > 1.2f) chain = 0; else if (++chain >= Combo.Length) { chain = 0; kicks = !kicks; }
                running = 0; next = Interval / Haste; Attack(kicks && chain >= 2 ? Kicks[chain - 2] : Combo[chain], foe); return;
            }
        }
        if (!free) return;

        idle += dt;
        if (dir.sqrMagnitude <= .02f) running = 0;
        if (dir.sqrMagnitude > .02f) { Head(dir); Play("run", .14f); running += dt; }
        else if (!won && Foe.Left == 0 && Foe.Seen) { won = true; cheer = 1.2f; Play("win", .2f); }
        else if (won && current == "win" && (cheer -= dt) > 0) { }
        else { Face(foe ? to : Aim); Play(Foe.Left == 0 && Has("rest") ? "rest" : "idle", .26f); }         // relaxed as long as nobody is there to fight
        if (dir.sqrMagnitude > .02f || Foe.Left > 0) won = false;
    }

    /// <summary>Skill 4.</summary>
    void Cast() { Cancel(); Power = 0; chain = 0; slamming = Safe = true; Attack(Slam); Call(); }

    /// <summary>Skill 4 begins with a close-up of her complete body, the phoenix rises behind her, then back to the fight and the slam.</summary>
    void Call() => StartCoroutine(Scene());

    System.Collections.IEnumerator Scene()
    {
        // 1 night falls, flames climb around her; 2 wings of fire burst from her back; 3 the phoenix raises its head behind her; then the cut.
        const float seconds = 2.2f; float side = Right ? 1 : -1, own = Random.Range(0, 50f); bool open = false; float Ease(float a, float b, float t) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, t));
        var chest = GetComponent<Animator>().GetBoneTransform(HumanBodyBones.UpperChest); if (!chest) chest = GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Chest);
        Fine(true); Fx.Slow(.09f, seconds); FollowCam.Zoom = 1; FollowCam.Close(this, seconds); Fx.Night = 1;
        for (float t = 0; t < seconds && Alive; t += Blaze.Real)
        {
            FollowCam.Zoom = 1 + 1.30f * Ease(.50f, 1.25f, t) - .12f * Ease(1.6f, 2.2f, t); var back = -FollowCam.Near;
            for (int i = 0; i < 5; i++) Blaze.Spiral(transform.position, 2.0f, .62f, .30f, .12f, i * 1.257f + t * 6.5f, 1.15f, .075f, 1, 1, own + i * 6, Ease(1.0f, 1.5f, t), false, .92f * Ease(.30f, 1.3f, t), Mathf.Max(.02f, Ease(0, .60f, t)));
            if (t > .50f)
            {
                if (!open) { open = true; FollowCam.Kick(.35f); Blaze.Wall(transform.position, .3f, 2.6f, .7f, 26, .09f * .9f, false); }
                float spread = Mathf.Clamp01((t - .50f) / .28f) - 1; spread = 1 + 2.6f * spread * spread * spread + 1.6f * spread * spread;
                var f = Blaze.Flap.Mix(Blaze.Flap.Shut, Blaze.Flap.Beat((t - .62f) * 4.6f, 20, 16), spread); float shown = Ease(1.0f, 1.5f, t);
                Blaze.Bird(chest.position + back * (.55f + .1f * shown) + Vector3.up * (-.12f + .26f * shown), FollowCam.View, .80f + .22f * Ease(.5f, 1.5f, t), side, f, shown, 1, own + 40);
            }
            yield return null;
        }
        Fine(false); FollowCam.Zoom = 1; FollowCam.Wide = 3.4f;
        // In the air she is the heart of the phoenix; it folds its wings and dives with her.
        while (Alive && slamming && move != null && !landed)
        {
            float r = raised / strike.windup, dive = Ease(.80f, .90f, r); var f = Blaze.Flap.Mix(Blaze.Flap.Beat(r * 13, 26, 14), Blaze.Flap.Dive, dive);
            Blaze.Bird(chest.position - FollowCam.Near * .25f, FollowCam.View * Quaternion.Euler(0, 0, -side * 62 * dive), .95f, side, f, 1, 1, own + 40); yield return null;
        }
        for (float t = 0; t < 1.5f; t += Time.deltaTime) yield return null;
        Fx.Night = 0;
    }

    float wings; Transform spine;                     // 0..1: at full strength of skill 1 she carries small wings of fire

    Flames flames;

    /// <summary>Her element: fists always burn a little in a fight, the striking limb blazes, quick steps leave fire.</summary>
    protected override void Burn()
    {
        if (!flames) { flames = gameObject.AddComponent<Flames>(); flames.Wake(GetComponent<Animator>()); }
        bool calm = move == null && (Foe.Left == 0 || !Alive), quick = move != null || current == "dodge", run = current == "run" && move == null;
        flames.Show(move != null && clock < move.impact + .22f ? Limb(move) : null, calm ? 0 : move != null || Guarding ? .30f : .22f, quick ? .22f : run ? .20f : 0, quick || run && !calm, Tone);
        wings = Mathf.MoveTowards(wings, Stacks == Most && Alive && !slamming && !calm && FollowCam.Closeup < .02f ? 1 : 0, Time.deltaTime * 4); if (wings <= 0) return;
        if (!spine) spine = GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Chest);
        var f = Blaze.Flap.Mix(Blaze.Flap.Shut, Blaze.Flap.Beat(Time.time * 6, 15, 20), wings); for (int s = -1; s < 2; s += 2) Blaze.Wing(spine.position - FollowCam.Near * .16f + Vector3.up * .05f, FollowCam.View, .44f * wings, s, f, .9f, 5 + s);
    }

    /// <summary>Only for checks: skill 4 is ready.</summary>
    public void Fill() => Power = 1;

    /// <summary>Only for checks: plays one attack into the air.</summary>
    public void Show(int n)
    {
        var s = n < Combo.Length ? Combo[n] : n switch { 6 => WaveKick, 7 => LavaKick, 8 => Flying, 9 => Kicks[0], 10 => Kicks[1], _ => Slam };
        Cancel(); if (s.art == Art.Phoenix) Cast(); else Attack(s);
    }

    /// <summary>A chance to strike back makes her smile.</summary>
    public override Mind Feels => CanCounter && move == null && !Stunned ? Mind.Sly : base.Feels;

    void Attack(Strike s, Fighter at = null)
    {
        if (!Has(s.name)) s.name = "hit3";
        idle = 0;
        var foe = at ? at : Nearest(3.6f);
        target = s.stay ? null : foe;
        if (foe) { var to = Flat(foe.transform.position - transform.position); Face(to); if (!s.stay) s.step = Mathf.Clamp(to.magnitude - Reach(s.name) - .22f, -.55f, at ? 4.5f : 2.6f); }        // too near: slide back a little
        s.damage *= Might; if (s.art != Art.Phoenix) { s.windup /= Haste; s.hold /= Haste; s.recover /= Haste; s.freeze /= Haste; }
        Begin(s);
    }
}
