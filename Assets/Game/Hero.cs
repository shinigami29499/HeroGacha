using UnityEngine;

/// <summary>The player: run, dodge, block, counter, four-hit combo, finisher (a rush of punches).</summary>
public class Hero : Fighter
{
    public static Hero One;
    public float Power { get; private set; }          // 0..1, full = finisher ready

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

    static readonly Strike[] Rush =
    {
        new() { name = "hit1", windup = .07f, recover = .2f, damage = 5, freeze = .04f, push = .6f, weight = 1 },
        new() { name = "hit2", windup = .07f, recover = .2f, damage = 5, freeze = .04f, push = .6f, weight = 1 },
        new() { name = "hit7", windup = .16f, recover = .2f, damage = 6, freeze = .05f, push = 1, weight = 1, flow = true, low = true, hop = .08f },
        new() { name = "hit8", windup = .14f, recover = .2f, damage = 6, freeze = .05f, push = 1, weight = 1, flow = true },
        new() { name = "hit2", windup = .40f, hold = .34f, recover = .6f, damage = 25, freeze = .34f, push = 7.5f, step = .8f, heavy = true, weight = 3, art = Art.Phoenix },
    };

    // After a block or a dodge at the last moment. A counter move of its own (hit5) is used as soon as there is one.
    static readonly Strike Counter = new() { name = "hit3", windup = .26f, hold = .20f, recover = .5f, damage = 28, freeze = .30f, push = 7, heavy = true, weight = 2 };

    // Moves of fire. Hit during a dodge: a crescent flies ahead. Hit while blocking: the floor breaks open in front of her.
    static readonly Strike WaveKick = new() { name = "hit6", windup = .2f, hold = .18f, recover = .4f, damage = 9, freeze = .05f, push = 4, heavy = true, stay = true, weight = 1, art = Art.Wave };
    static readonly Strike LavaKick = new() { name = "hit5", windup = .3f, hold = .3f, recover = .5f, damage = 10, freeze = .06f, push = 3, heavy = true, stay = true, weight = 2, art = Art.Lava };
    static readonly Strike Flame = new() { damage = 14, freeze = .08f, push = 4.5f, heavy = true, weight = 1 }, Magma = new() { damage = 16, freeze = .1f, push = 2, heavy = true, weight = 1 };
    float rest;                                       // seconds until the next move of fire
    public bool CanWave => roll > 0 && rest <= 0;
    public bool CanLava => Guarding && rest <= 0;
    public static int Flights;
    public static int Fires;                          // for the checks

    int chain, rush = -1;                             // rush: which punch of the finisher is under way
    float wish = -1, idle, roll;                      // wish: seconds an early tap stays remembered
    Vector3 rollDir;
    bool won;
    float cheer;                                      // seconds of the victory move left; later its raised arms hide her face
    float guard = -1, open;                           // guard: seconds since the arms went up, -1 = down; open: seconds left to counter
    Fighter prey;                                     // whom the counter goes to
    bool answering;                                   // the counter is under way
    const float Perfect = .2f;                        // blocked within this time after raising the guard: no damage, enemy off balance

    public bool CanCounter => open > 0 && prey && prey.Alive;
    public bool Guarding => guard >= 0 && Alive;
    protected override Pose Shelter => Poses.Dome;
    public static int Blocks, Dodges, Counters, Deflects;       // for the checks

    protected override bool Parry(Fighter by, Strike s, Vector3 point)
    {
        if (guard < 0) return false;
        Face(by.transform.position - transform.position);        // a blow from behind is blocked too
        bool perfect = guard < Perfect;
        var away = -Aim;
        if (!perfect) Spend(s.damage * .15f);
        Shove(away * (perfect ? .8f : 3), perfect ? .1f : .06f);
        Fx.Block(point, away, perfect); Fx.Dust(transform.position, away, 5);
        FollowCam.Kick(perfect ? .2f : .1f);
        if (perfect) Fx.Slow(.35f, .3f);
        by.Stagger(-away * (perfect ? 5 : 3.6f), perfect ? 1.5f : .8f);        // whoever is blocked is stunned, longer after a perfect block
        prey = by; open = perfect ? 1.4f : .75f; Blocks++;
        Power = Mathf.Min(1, Power + (perfect ? .2f : .08f));
        return true;
    }

    /// <summary>A shot meets the dome: it goes back to whoever threw it.</summary>
    public void Deflect(Fighter by, Vector3 point)
    {
        bool perfect = guard < Perfect * 1.5f; var away = Flat(transform.position - point).normalized;
        Shove(away * 1.2f, .07f); Fx.Block(point, away, perfect); Fx.Slow(.4f, .16f); FollowCam.Kick(.16f);
        prey = by; Deflects++; Power = Mathf.Min(1, Power + .15f);
    }

    protected override void Struck(Strike s)
    {
        if (s.art == Art.Wave) StartCoroutine(FlyWave(Aim));
        if (s.art == Art.Lava) StartCoroutine(OpenFloor(Aim));
        if (s.art == Art.Phoenix)
        {
            var at = transform.position + Aim * 1.1f + Vector3.up * .9f;
            Fx.PhoenixHit(at, Aim, Tone);
            foreach (var f in All.ToArray()) if (f != target && f is Foe && f.Alive && Flat(f.transform.position - at).magnitude < 2.6f) f.Hurt(this, Flame, f.transform.position + Vector3.up * .8f);        // the wings reach everybody near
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
                if (f is Foe && f.Alive && !met.Contains(f) && Flat(f.transform.position - at).magnitude < .9f) { met.Add(f); f.Hurt(this, Flame, f.transform.position + Vector3.up * .8f); }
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
                if (f is Foe && f.Alive && !met.Contains(f) && Flat(f.transform.position - at).magnitude < 1.05f) { met.Add(f); f.Hurt(this, Magma, f.transform.position + Vector3.up * .5f); }
            yield return new WaitForSeconds(.085f);
        }
    }

    void Answer()
    {
        wish = -1; open = 0; guard = -1; chain = 0; answering = true; Counters++;
        var s = Counter; if (Has("hit5")) s.name = "hit5";
        Attack(s, prey);
        Fx.Slow(.45f, .25f);
    }

    protected override void Awake() { base.Awake(); One = this; }
    public float Down { get; private set; }           // seconds since she was beaten
    protected override void OnHurt() { if (!Alive) Fx.Slow(.3f, .6f); }

    void Update()
    {
        var stick = TouchPad.Stick;
        var dir = stick.magnitude > .25f ? new Vector3(stick.x, 0, stick.y).normalized * Mathf.Max(.6f, stick.magnitude) : Vector3.zero;
        if (TouchPad.Take(TouchPad.Key.Hit)) wish = .28f;
        wish -= Time.deltaTime; open -= Time.deltaTime; rest -= Time.deltaTime;
        if (wish > 0) won = false;

        if (roll > 0)
        {
            roll -= Time.deltaTime;
            Safe = roll > .12f;
            Tick(rollDir * Mathf.Lerp(2.5f, 9.5f, roll / .42f));
            body.speed = 2.1f;                        // the recorded dodge is slower than ours
            if (roll < .2f && CanCounter && wish > 0) { roll = 0; Answer(); }
            else if (roll < .22f && wish > 0 && rest <= 0) { wish = -1; roll = 0; rest = 1.6f; Safe = false; chain = 0; Attack(WaveKick); }
            return;
        }
        if (move == null) answering = false;
        Safe = rush >= 0 || answering;
        if (guard >= 0)
        {
            guard += Time.deltaTime; dir = Vector3.zero;
            if (guard > .3f && !TouchPad.Held(TouchPad.Key.Block)) guard = -1;
        }

        if (!Alive) Down += Time.deltaTime;
        bool free = Tick(dir * 5.6f);
        if (!Alive || Stunned) { chain = 0; rush = -1; guard = -1; answering = false; return; }
        if (!free && !CanChain) return;

        if (rush >= 0)
        {
            if (++rush < Rush.Length && Nearest(4)) { Attack(Rush[rush]); if (rush == Rush.Length - 1) Call(); return; }
            rush = -1; chain = 0;
            if (!free) return;
        }
        if (TouchPad.Take(TouchPad.Key.Dodge))
        {
            Cancel();
            chain = 0; guard = -1; answering = false;
            // At the last moment before a blow: time slows and she may strike back.
            foreach (var f in All)
                if (f is Foe && f.Striking && Flat(f.transform.position - transform.position).magnitude < 2.6f) { prey = f; open = 1.2f; Dodges++; Fx.Slow(.35f, .35f); break; }
            rollDir = dir.sqrMagnitude > .04f ? dir.normalized : -Aim;
            Face(rollDir);
            roll = .42f;
            Play("dodge", .05f, .0001f);
            Fx.Shade(this, Tone, .42f, .27f, true, .7f, .3f, 0, .045f); Fx.Echo(this, Tone, 1); Fx.Dust(transform.position, -rollDir * 1.8f, 8);
            return;
        }
        if (CanCounter && wish > 0) { Answer(); return; }
        if (TouchPad.Take(TouchPad.Key.Block))
        {
            Cancel(); chain = 0; guard = 0; free = true; current = null;
            var foe = Nearest(4); if (foe) Face(foe.transform.position - transform.position);
            Fx.Shield(this);
            foreach (var f in All) if (f is Foe && Flat(f.transform.position - transform.position).magnitude < 1.35f) f.Nudge(Flat(f.transform.position - transform.position).normalized * 4);       // the growing dome pushes them off
        }
        if (guard >= 0 && wish > 0 && rest <= 0) { wish = -1; guard = -1; rest = 1.6f; chain = 0; Attack(LavaKick); return; }
        if (guard >= 0)
        {
            idle = 0;
            var m = set.Find("block");
            if (m == null) { Play("idle", .05f); return; }                       // the fighting stance is a guard too
            const float raise = .1f;                                             // only the last bit of raising the arms, then the pose is held
            if (current != "block") Play("block", .04f, Mathf.Max(.0001f, m.impact - raise));
            body.speed = guard < raise ? 1 : .05f;
            return;
        }
        if (Power >= 1 && TouchPad.Take(TouchPad.Key.Power)) { Power = 0; rush = 0; Attack(Rush[0]); return; }
        if (wish > 0)
        {
            wish = -1;
            if (!free) chain = (chain + 1) % Combo.Length; else if (idle > .35f) chain = 0; else chain = (chain + 1) % Combo.Length;
            var front = free && running > .16f ? Nearest(5.2f, Aim) : null;
            if (free && running > .16f && (!front || Flat(front.transform.position - transform.position).magnitude > 1.5f)) { chain = 0; Flights++; Attack(Flying, front); }
            else Attack(chain >= 2 && dir != Vector3.zero ? Kicks[chain - 2] : Combo[chain]);
            running = 0;
            Power = Mathf.Min(1, Power + .09f);
            return;
        }
        if (!free) return;

        idle += Time.deltaTime;
        if (dir.sqrMagnitude <= .02f) running = 0;
        if (dir.sqrMagnitude > .02f) { Face(dir); Play("run", .14f); running += Time.deltaTime; }
        else if (!won && Foe.Left == 0 && Foe.Seen) { won = true; cheer = 1.2f; Play("win", .2f); }
        else if (won && current == "win" && (cheer -= Time.deltaTime) > 0) { }
        else Play(Foe.Left == 0 && Has("rest") ? "rest" : "idle", .26f);         // relaxed as long as nobody is there to fight
        if (dir.sqrMagnitude > .02f) won = false;
    }

    /// <summary>Before the last punch of the finisher: a close-up of her complete body, the phoenix rises behind her, then back to the fight and the blow.</summary>
    void Call() => StartCoroutine(Scene());

    System.Collections.IEnumerator Scene()
    {
        const float seconds = .95f; float side = Right ? 1 : -1;
        Fine(true); Fx.Slow(.12f, seconds); FollowCam.Close(this, seconds);
        Fx.Phoenix(transform.position - Aim * .35f, side * 2f, seconds + .30f, Tone);
        for (float t = 0; t < seconds + .15f && Alive; t += Time.unscaledDeltaTime) yield return null;
        Fine(false);
    }

    Flames flames;

    /// <summary>Her element: fists always burn a little in a fight, the striking limb blazes, quick steps leave fire.</summary>
    protected override void Burn()
    {
        if (!flames) { flames = gameObject.AddComponent<Flames>(); flames.Wake(GetComponent<Animator>()); }
        bool calm = move == null && (Foe.Left == 0 || !Alive), quick = move != null || current == "dodge", run = current == "run" && move == null;
        flames.Show(move != null && clock < move.impact + .22f ? Limb(move) : null, calm ? 0 : move != null || Guarding ? .30f : .22f, quick ? .22f : run ? .20f : 0, quick || run && !calm, Tone);
    }

    /// <summary>Only for checks: the finisher is ready.</summary>
    public void Fill() => Power = 1;

    /// <summary>Only for checks: plays one attack into the air.</summary>
    public void Show(int n)
    {
        var s = n < Combo.Length ? Combo[n] : n switch { 6 => WaveKick, 7 => LavaKick, 8 => Flying, 9 => Kicks[0], 10 => Kicks[1], _ => Rush[^1] };
        Cancel(); Attack(s); if (s.art == Art.Phoenix) Call();
    }

    /// <summary>A chance to strike back makes her smile.</summary>
    public override Mind Feels => CanCounter && move == null && !Stunned ? Mind.Sly : base.Feels;

    void Attack(Strike s, Fighter at = null)
    {
        if (!Has(s.name)) s.name = "hit3";
        idle = 0;
        // First the enemy on the side the stick points to, then the one in front, then any.
        var stick = new Vector3(TouchPad.Stick.x, 0, TouchPad.Stick.y);
        var foe = at ? at : (stick.magnitude > .25f ? Nearest(3.6f, stick) : null) ?? Nearest(3.2f, Aim) ?? Nearest(3.6f);
        target = s.stay ? null : foe;
        if (foe) { var to = Flat(foe.transform.position - transform.position); Face(to); if (!s.stay) s.step = Mathf.Clamp(to.magnitude - Reach(s.name) - .22f, -.55f, at ? 4.5f : 2.6f); }        // too near: slide back a little
        Begin(s);
    }
}
