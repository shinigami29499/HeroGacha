using UnityEngine;

/// <summary>The player: run, dodge, four-hit combo, finisher (a rush of punches).</summary>
public class Hero : Fighter
{
    public static Hero One;
    public float Power { get; private set; }          // 0..1, full = finisher ready

    static readonly Strike[] Combo =
    {
        new() { name = "hit1", windup = .10f, recover = .30f, damage = 7,  freeze = .06f, push = 2.5f, step = .45f },
        new() { name = "hit2", windup = .11f, recover = .32f, damage = 8,  freeze = .07f, push = 2.5f, step = .5f },
        new() { name = "hit3", windup = .14f, recover = .36f, damage = 11, freeze = .09f, push = 4,    step = .55f },
        new() { name = "hit4", windup = .20f, recover = .50f, damage = 20, freeze = .16f, push = 11,   step = .8f, heavy = true },
    };
    static readonly Strike[] Rush =
    {
        new() { name = "hit1", windup = .07f, recover = .2f, damage = 5, freeze = .04f, push = .6f },
        new() { name = "hit2", windup = .07f, recover = .2f, damage = 5, freeze = .04f, push = .6f },
        new() { name = "hit1", windup = .06f, recover = .2f, damage = 5, freeze = .03f, push = .6f },
        new() { name = "hit2", windup = .06f, recover = .2f, damage = 5, freeze = .03f, push = .6f },
        new() { name = "hit3", windup = .24f, recover = .6f, damage = 25, freeze = .24f, push = 15, heavy = true },
    };

    int chain, rush = -1;                             // rush: which punch of the finisher is under way
    float wish = -1, idle, roll;                      // wish: seconds an early tap stays remembered
    Vector3 rollDir;
    bool won;

    protected override void Awake() { base.Awake(); One = this; }

    void Update()
    {
        var stick = TouchPad.Stick;
        var dir = Vector3.right * (Mathf.Abs(stick.x) > .25f ? Mathf.Sign(stick.x) * Mathf.Max(.6f, Mathf.Abs(stick.x)) : 0);
        if (TouchPad.Take(TouchPad.Key.Hit)) wish = .28f;
        wish -= Time.deltaTime;

        if (roll > 0)
        {
            roll -= Time.deltaTime;
            Safe = roll > .12f;
            Tick(rollDir * Mathf.Lerp(2.5f, 9.5f, roll / .42f));
            body.speed = 2.1f;                        // the recorded dodge is slower than ours
            return;
        }
        Safe = rush >= 0;

        bool free = Tick(dir * 5.6f);
        if (!Alive || Stunned) { chain = 0; rush = -1; return; }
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
            chain = 0;
            rollDir = dir.sqrMagnitude > .04f ? dir.normalized : -transform.forward;
            transform.rotation = Quaternion.LookRotation(rollDir);
            roll = .42f;
            Play("dodge", .05f, .0001f);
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
        if (dir.sqrMagnitude > .02f) { Face(dir, 16); Play("run", .14f); }
        else if (!won && Foe.Left == 0 && Foe.Seen) { won = true; Play("win", .2f); }
        else if (!won || current == "dodge") Play("idle", .26f);
        if (dir.sqrMagnitude > .02f) won = false;
    }

    void Attack(Strike s)
    {
        idle = 0;
        // First the enemy on the side the stick points to, then the one in front, then any.
        float stick = TouchPad.Stick.x;
        var foe = (Mathf.Abs(stick) > .25f ? Nearest(3.6f, Mathf.Sign(stick)) : null) ?? Nearest(3.2f, Mathf.Sign(transform.forward.x)) ?? Nearest(3.6f);
        target = foe;
        if (foe) { var to = foe.transform.position - transform.position; to.y = to.z = 0; if (to.x == 0) to.x = .01f; transform.rotation = Quaternion.LookRotation(to); s.step = Mathf.Clamp(to.magnitude - set.Find(s.name).reach - .22f, -.55f, 2.6f); } // too near: slide back a little
        Begin(s);
    }
}
