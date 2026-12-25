using UnityEngine;

/// <summary>A simple enemy: walk up, circle, warn, strike.</summary>
public class Foe : Fighter
{
    public static int Left;
    public static bool Seen;

    static readonly Strike Punch = new() { name = "hit3", windup = .42f, recover = .7f, damage = 9, freeze = .08f, push = 4, step = .6f };

    float wait = 1.5f, side = 1;

    protected override void Awake() { base.Awake(); Left++; Seen = true; wait = Random.Range(1f, 3f); side = Random.value < .5f ? -1 : 1; }
    void OnDestroy() { if (Alive) Left--; }

    protected override void OnHurt()
    {
        wait = Random.Range(.5f, 1.4f);
        if (!Alive) { Left--; GetComponent<CharacterController>().enabled = false; Destroy(gameObject, 4); }
    }

    void Update()
    {
        if (!Alive) { body.speed = 1; return; }
        var hero = Hero.One;
        var to = hero.transform.position - transform.position; to.y = 0;
        float far = to.magnitude;
        var walk = Vector3.zero;
        if (hero.Alive && !Stunned && move == null)
        {
            if (far > 2.4f) walk = to.normalized * 3.1f;
            else if (far > 1.5f && wait > .3f) walk = Vector3.Cross(Vector3.up, to.normalized) * side;
            Face(to, 8);
        }
        if (!Tick(walk)) return;
        wait -= Time.deltaTime;
        if (hero.Alive && far < 1.9f && wait <= 0) { wait = Random.Range(1.2f, 2.6f); Fx.Warn(transform.position + Vector3.up * 2); Begin(Punch); return; }
        Play(walk.sqrMagnitude > 2 ? "run" : "idle", .15f);
    }
}
