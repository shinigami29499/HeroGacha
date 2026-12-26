using UnityEngine;

/// <summary>The player: run, dodge, block, counter, four-hit combo, finisher (a rush of punches).</summary>
public class Hero : Fighter
{
    public static Hero One;
    public float Power { get; private set; }          // 0..1, full = finisher ready

    static readonly Strike[] Combo =
    {
        new() { name = "hit1", windup = .10f, recover = .30f, damage = 7,  freeze = .06f, push = 2.5f, step = .45f },
        new() { name = "hit2", windup = .11f, recover = .32f, damage = 8,  freeze = .07f, push = 2.5f, step = .5f },
        new() { name = "hit3", windup = .14f, recover = .36f, damage = 11, freeze = .09f, push = 4,    step = .55f },
        new() { name = "hit4", windup = .20f, recover = .50f, damage = 20, freeze = .16f, push = 5.5f,   step = .8f, heavy = true, weight = 1 },
    };
    static readonly Strike[] Rush =
    {
        new() { name = "hit1", windup = .07f, recover = .2f, damage = 5, freeze = .04f, push = .6f, weight = 1 },
        new() { name = "hit2", windup = .07f, recover = .2f, damage = 5, freeze = .04f, push = .6f, weight = 1 },
        new() { name = "hit1", windup = .06f, recover = .2f, damage = 5, freeze = .03f, push = .6f, weight = 1 },
        new() { name = "hit2", windup = .06f, recover = .2f, damage = 5, freeze = .03f, push = .6f, weight = 1 },
        new() { name = "hit3", windup = .24f, recover = .6f, damage = 25, freeze = .24f, push = 7.5f, heavy = true, weight = 3 },
    };

    // After a block or a dodge at the last moment. A counter move of its own (hit5) is used as soon as there is one.
    static readonly Strike Counter = new() { name = "hit3", windup = .16f, recover = .5f, damage = 28, freeze = .22f, push = 7, heavy = true, weight = 2 };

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
    public static int Blocks, Dodges, Counters;       // for the checks

    protected override bool Parry(Fighter by, Strike s, Vector3 point)
    {
        if (guard < 0) return false;
        Face(Vector3.right * (by.transform.position.x < transform.position.x ? -1 : 1));        // a blow from behind is blocked too
        bool perfect = guard < Perfect;
        var away = -transform.forward;
        if (!perfect) Spend(s.damage * .15f);
        Shove(away * (perfect ? .8f : 3), perfect ? .1f : .06f);
        Fx.Block(point, by.transform.position.z, away, perfect); Fx.Dust(transform.position, away, 5);
        FollowCam.Kick(perfect ? .2f : .1f);
        if (perfect) Fx.Slow(.35f, .3f);
        by.Stagger(-away * (perfect ? 2.5f : 1.2f), perfect ? 1.5f : .8f);        // whoever is blocked is stunned, longer after a perfect block
        prey = by; open = perfect ? 1.4f : .75f; Blocks++;
        Power = Mathf.Min(1, Power + (perfect ? .2f : .08f));
        return true;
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
        var dir = Vector3.right * (Mathf.Abs(stick.x) > .25f ? Mathf.Sign(stick.x) * Mathf.Max(.6f, Mathf.Abs(stick.x)) : 0);
        if (TouchPad.Take(TouchPad.Key.Hit)) wish = .28f;
        wish -= Time.deltaTime; open -= Time.deltaTime;
        if (wish > 0) won = false;

        if (roll > 0)
        {
            roll -= Time.deltaTime;
            Safe = roll > .12f;
            Tick(rollDir * Mathf.Lerp(2.5f, 9.5f, roll / .42f));
            body.speed = 2.1f;                        // the recorded dodge is slower than ours
            if (roll < .2f && CanCounter && wish > 0) { roll = 0; Answer(); }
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
            if (++rush < Rush.Length && Nearest(4)) { Attack(Rush[rush]); if (rush == Rush.Length - 1) Fx.Slow(.4f, .3f); return; }
            rush = -1; chain = 0;
            if (!free) return;
        }
        if (TouchPad.Take(TouchPad.Key.Dodge))
        {
            Cancel();
            chain = 0; guard = -1; answering = false;
            // At the last moment before a blow: time slows and she may strike back.
            foreach (var f in All)
                if (f is Foe && f.Striking && Mathf.Abs(f.transform.position.x - transform.position.x) < 2.6f) { prey = f; open = 1.2f; Dodges++; Fx.Slow(.35f, .35f); break; }
            rollDir = dir.sqrMagnitude > .04f ? dir.normalized : -transform.forward;
            transform.rotation = Quaternion.LookRotation(rollDir);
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
        }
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
            Attack(Combo[chain]);
            Power = Mathf.Min(1, Power + .09f);
            return;
        }
        if (!free) return;

        idle += Time.deltaTime;
        if (idle > .5f) row = home;
        if (dir.sqrMagnitude > .02f) { Face(dir); Play("run", .14f); }
        else if (!won && Foe.Left == 0 && Foe.Seen) { won = true; cheer = 1.2f; Play("win", .2f); }
        else if (won && current == "win" && (cheer -= Time.deltaTime) > 0) { }
        else Play(Foe.Left == 0 && Has("rest") ? "rest" : "idle", .26f);         // relaxed as long as nobody is there to fight
        if (dir.sqrMagnitude > .02f) won = false;
    }

    void Attack(Strike s, Fighter at = null)
    {
        idle = 0;
        // First the enemy on the side the stick points to, then the one in front, then any.
        float stick = TouchPad.Stick.x;
        var foe = at ? at : (Mathf.Abs(stick) > .25f ? Nearest(3.6f, Mathf.Sign(stick)) : null) ?? Nearest(3.2f, Mathf.Sign(transform.forward.x)) ?? Nearest(3.6f);
        target = foe;
        if (foe) { var to = foe.transform.position - transform.position; to.y = to.z = 0; if (to.x == 0) to.x = .01f; transform.rotation = Quaternion.LookRotation(to); s.step = Mathf.Clamp(to.magnitude - set.Find(s.name).reach - .22f, -.55f, at ? 4.5f : 2.6f); } // too near: slide back a little
        Begin(s);
    }
}
