using UnityEngine;

/// <summary>A simple enemy: walk up, circle, warn, strike.</summary>
public class Foe : Fighter
{
    public static int Left;
    public static bool Seen;

    // They step in with the blow, so distance alone does not keep her safe.
    static readonly Strike[] Blows =
    {
        new() { name = "hit3", windup = .5f, hold = .1f, recover = .7f, damage = 9, freeze = .08f, push = 4 },
        new() { name = "hit9", windup = .56f, hold = .1f, recover = .6f, damage = 9, freeze = .08f, push = 4.5f, flow = true },
        new() { name = "hit8", windup = .54f, hold = .12f, recover = .65f, damage = 10, freeze = .09f, push = 4.5f, flow = true },
        new() { name = "hit7", windup = .6f, hold = .12f, recover = .7f, damage = 11, freeze = .1f, push = 5, flow = true, low = true, hop = .1f },
    };
    int blow = -1; float guard, tired;                // next blow; seconds the arms stay up; seconds until the next block
    public static int Guards;                         // for the checks

    protected override Color Tone => new(.05f, .75f, .68f);

    float wait = 1.5f, down;

    protected override void Awake() { base.Awake(); Left++; Seen = true; wait = Random.Range(1f, 3f); }
    void OnDestroy() { if (Alive) Left--; }

    protected override void OnHurt()
    {
        wait = Random.Range(.5f, 1.4f);
        if (!Alive) { Left--; if (Left == 0) Fx.Slow(.3f, .45f); }       // the last one falls in slow motion
    }

    /// <summary>Now and then one gets the arms up against a light blow, and strikes back at once. Heavy blows and fire go through.</summary>
    protected override bool Parry(Fighter by, Strike s, Vector3 point)
    {
        if (guard > 0 && !s.heavy) { }
        else if (s.heavy || s.weight > 0 || Stunned || move != null || tired > 0 || !Has("block") || Random.value > .4f) return false;
        guard = .34f; tired = 4; wait = .1f; Guards++;
        Face(by.transform.position - transform.position);
        var away = -transform.forward;
        Shove(away * 3, .06f); Fx.Block(point, by.transform.position.z, away, false); Fx.Dust(transform.position, away, 4); FollowCam.Kick(.08f);
        current = null; Play("block", .03f, Mathf.Max(.0001f, set.Find("block").impact - .05f));
        return true;
    }

    void Update()
    {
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
        var hero = Hero.One;
        var to = hero.transform.position - transform.position; to.y = to.z = 0;
        float far = to.magnitude;
        var walk = Vector3.zero;
        if (Stunned) guard = 0;
        if (guard > 0) { if (Tick(Vector3.zero)) body.speed = .05f; return; }
        if (hero.Alive && !Stunned && move == null)
        {
            // Wait a step away, come close only to strike; those behind another enemy stay further back.
            float keep = wait > .35f ? 2.5f : 1.9f;
            foreach (var f in All)
                if (f != this && f is Foe && f.Alive && Mathf.Abs(((Foe)f).home - home) < .5f && Mathf.Sign(f.transform.position.x - transform.position.x) == Mathf.Sign(to.x) && Mathf.Abs(f.transform.position.x - hero.transform.position.x) < far) keep += .95f;
            if (far > keep + .1f) walk = to.normalized * (far > keep + 1 ? 3.4f : 2.2f);
            Face(to);
        }
        if (!Tick(walk)) return;
        wait -= Time.deltaTime;
        if (hero.Alive && far < 2.3f && wait <= 0)
        {
            wait = Random.Range(1.2f, 2.6f); Fx.Warn(transform.position + Vector3.up * 1.5f); target = hero;
            if (blow < 0) blow = Random.Range(0, Blows.Length);
            var s = Blows[blow++ % Blows.Length]; if (!Has(s.name)) s.name = "hit3";
            s.step = Mathf.Clamp(far - set.Find(s.name).reach - .22f, 0, 1.7f);
            Begin(s); return;
        }
        row = home;
        Play(walk.sqrMagnitude > 2 ? "run" : !hero.Alive && Has("win") ? "win" : "idle", .15f);
    }
}
