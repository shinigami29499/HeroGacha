using UnityEngine;

/// <summary>A simple enemy: walk up, circle, warn, strike.</summary>
public class Foe : Fighter
{
    public static int Left;
    public static bool Seen;

    static readonly Strike Punch = new() { name = "hit3", windup = .5f, hold = .1f, recover = .7f, damage = 9, freeze = .08f, push = 4, step = .6f };

    protected override Color Tone => new(.05f, .75f, .68f);

    float wait = 1.5f, down;

    protected override void Awake() { base.Awake(); Left++; Seen = true; wait = Random.Range(1f, 3f); }
    void OnDestroy() { if (Alive) Left--; }

    protected override void OnHurt()
    {
        wait = Random.Range(.5f, 1.4f);
        if (!Alive) { Left--; if (Left == 0) Fx.Slow(.3f, .45f); }       // the last one falls in slow motion
    }

    void Update()
    {
        if (!Alive) 
        {
            Tick(Vector3.zero);                       // the fallen still fly, bounce and slide
            // The whole recorded fall is seen, then the body falls apart.
            down += Time.deltaTime; gone = Mathf.Clamp01((down - set.Find("fall").length - .3f) / .8f);
            if (gone > .3f) foreach (var r in GetComponentsInChildren<MeshRenderer>()) r.enabled = false;       // the painted shadow
            if (gone >= 1) Destroy(gameObject);
            return;
        }
        var hero = Hero.One;
        var to = hero.transform.position - transform.position; to.y = to.z = 0;
        float far = to.magnitude;
        var walk = Vector3.zero;
        if (hero.Alive && !Stunned && move == null)
        {
            // Wait a step away, come close only to strike; those behind another enemy stay further back.
            float keep = wait > .35f ? 2.1f : 1.25f;
            foreach (var f in All)
                if (f != this && f is Foe && f.Alive && Mathf.Abs(((Foe)f).home - home) < .5f && Mathf.Sign(f.transform.position.x - transform.position.x) == Mathf.Sign(to.x) && Mathf.Abs(f.transform.position.x - hero.transform.position.x) < far) keep += .95f;
            if (far > keep + .1f) walk = to.normalized * (far > keep + 1 ? 3.4f : 2.2f);
            Face(to);
        }
        if (!Tick(walk)) return;
        wait -= Time.deltaTime;
        if (hero.Alive && far < 1.9f && wait <= 0) { wait = Random.Range(1.2f, 2.6f); Fx.Warn(transform.position + Vector3.up * 1.5f); target = hero; Begin(Punch); return; }
        row = home;
        Play(walk.sqrMagnitude > 2 ? "run" : !hero.Alive && Has("win") ? "win" : "idle", .15f);
    }
}
