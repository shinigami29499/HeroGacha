using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>A golden soldier whom Anselm calls with Spear in the Ground (HeroCaptain.cs). He fights for the heroes but is no hero: he stands on the heroes' flank, so no hero chooses him as an enemy and no blow of a hero hits him (Fighter.Mates_), yet he is not in the team (Hero.Team): no bar on the screen, no place, nothing saved, no limit of seven.
/// He wears the body of the golden enemy of the same rank (owner, 1 January 2027: "Golden soldier can take golden armies bodies for now"): sword goldguard, spear goldspear, mage goldmage, captain goldcaptain. Only the body: the mind is his own, a plain one. He goes to the nearest enemy that the rules of Targets.cs give him, strikes with the blows of an enemy's row, and the mage shoots from afar. When he falls he stays down until the captain calls him back (Hero.Rise_); when the fight is over he is gone.
/// Enemies fight him too: the plain ones choose him like a hero (Foe.Assail_), the rest only meet him in the way of a shot or an area (the list in Teams/log/fight-155b-soldiers.md).</summary>
public class Follower : Ranked
{
    public Hero owner; public int slot; public Hero.Rank_ rank; public string kind;
    /// <summary>Damage of one of his blows, or of one shot: a knight's plain blow times his share of the knight's attack (Hero.Soldier_), times the level of the captain.</summary>
    public float hit;
    /// <summary>For the checks: blows and shots begun, soldiers who fell, soldiers who came back.</summary>
    public static int Blows, Shots, Falls, Returns;

    public override Job Class => rank == Hero.Rank_.Mage ? Job.Ranger : rank == Hero.Rank_.Sword ? Job.Knight : Job.Warrior;          // the classes that the same bodies have as enemies (Foe.Trade); swords stand in front as the shields do
    Ranked foe;
    public override Fighter Against => foe && foe.Alive ? foe : null;
    protected override float Flank => -1;
    protected override bool Watchful => false;
    protected override void Forget() { foe = null; look_ = 0; }
    protected override void Look(Ranked at) => foe = at;
    public override Defence Toughness => Far ? Defence.FoeAfar : Defence.Foe;
    protected override Color Tone => Gold;
    static readonly Color Gold = new(1, .82f, .36f);
    protected override bool Shines(Transform limb) => true;          // steel, no fire, as the bodies of the enemies
    /// <summary>The floor in front of the captain where soldier number slot stands until there is somebody to fight: five to a rank, the ranks one behind the other towards the enemy, the captain of the company a step behind the captain of the heroes.</summary>
    public Vector3 Home
    {
        get
        {
            var at = owner ? owner.transform.position : transform.position; bool chief = rank == Hero.Rank_.Captain; int row = slot % 5, col = slot / 5;
            var p = chief ? at + Vector3.left * 1.3f : at + new Vector3(1.3f + col * .85f, 0, (row - 2) * .62f);
            p.x = Mathf.Clamp(p.x, -Edge + .5f, Edge - .5f); p.z = Mathf.Clamp(p.z, Front_ + .3f, Back - .3f); p.y = 0; return p;
        }
    }

    // ---------------------------------------------------------------- the blows: the row of an enemy, with our own damage
    static readonly Strike[] Cuts =
    {
        new() { name = "hit3", windup = .5f, hold = .1f, recover = .7f, freeze = .08f, push = 4 },
        new() { name = "hit9", windup = .56f, hold = .1f, recover = .6f, freeze = .08f, push = 4.5f, flow = true },
        new() { name = "hit8", windup = .54f, hold = .12f, recover = .65f, freeze = .09f, push = 4.5f, flow = true },
        new() { name = "hit7", windup = .6f, hold = .12f, recover = .7f, freeze = .1f, push = 5, flow = true, low = true, hop = .1f },
    };
    static readonly Strike Hand = new() { name = "hit3", windup = .5f, hold = .1f, recover = .5f, freeze = .06f, push = 2 };
    static readonly Strike Throw = new() { name = "hit3", windup = .6f, hold = .12f, recover = .6f, damage = 0, stay = true, art = Art.Wave };
    static readonly Strike Bolt = new() { shot = true, freeze = .1f, push = 3.6f };
    /// <summary>How far a spear strikes past the reach of a sword (ours): the spear is the soldier with the long reach.</summary>
    public const float SpearLong = 2.7f, SwordNear = 2.2f, ShotFar = 7, ShotLeast = 1.6f, ShotReach = 5.5f, ShotPace = 7.5f, ShotAir = 1.6f;          // metres a spear and a sword strike from; the mage shoots from so far and no nearer, and keeps away from enemies so far; metres a second and seconds in the air
    public const float Lies = 2.6f, Appears = .5f;          // seconds a fallen soldier lies before the body is gone; seconds he takes to take shape
    int blow; float wait = .4f, shoot = 1.2f, down, coming; float turn = 1; bool armed;
    static readonly List<MeshRenderer> shades = new();

    // ---------------------------------------------------------------- calling him

    /// <summary>The body of a soldier of this rank on the court, or null while there is no body to take (no field, as in a film). Asleep until set up here.</summary>
    public static Follower Call(Hero owner, int slot, Hero.Rank_ rank)
    {
        var post = rank switch { Hero.Rank_.Sword => Foe.Watch.Guard, Hero.Rank_.Spear => Foe.Watch.Spear, Hero.Rank_.Mage => Foe.Watch.Mage, _ => Foe.Watch.Captain };
        var proto = Arena.Guise(post); if (!proto) return null;
        var clone = Instantiate(proto, owner.transform.position, Quaternion.LookRotation(Vector3.right)); var go = clone.gameObject; var moves = clone.set;
        DestroyImmediate(clone);          // the mind of the enemy goes: the body is all that is wanted
        var f = go.AddComponent<Follower>(); f.set = moves; f.owner = owner; f.slot = slot; f.rank = rank; f.kind = Foe.Dress(post, true); f.name = "Soldier " + f.kind; f.home = slot * 1.7f + 20;
        var (share, attack, _) = Hero.Soldier_[(int)rank]; float grown = owner.Grown; var knight = Kit.Of(Job.Knight);
        f.maxHealth = share * knight.health * grown; f.hit = Stats.MiddleBlow * knight.blow * attack * grown;
        f.transform.position = f.Home; f.coming = Appears; f.gone = 1; f.look_ = 0; go.SetActive(true); Areas.Show(Areas.Kind.Help, Areas.Sign.None, f.transform.position, .9f, Appears + .2f); return f;
    }

    /// <summary>Those who stand on the court now, alive. For whoever hurts everybody in an area.</summary>
    public static Follower[] Standing()
    {
        int n = 0; foreach (var f in All) if (f is Follower { Alive: true }) n++; if (n == 0) return System.Array.Empty<Follower>();
        var all = new Follower[n]; n = 0; foreach (var f in All) if (f is Follower { Alive: true } p) all[n++] = p; return all;
    }

    /// <summary>For the checks: he falls now, as if he had taken a blow that killed him.</summary>
    public void Down_() { if (!Alive) return; Safe = false; Take(this, new Strike { damage = 1e6f, push = 1, weight = 1 }, Drawn + Vector3.up * .6f); }

    protected override void Awake() { base.Awake(); Light(2); }
    protected override void OnHurt()
    {
        if (Alive) return; Falls++; Sound.Play(Cue.SteelFalls); if (owner) owner.Fell_(slot, this);
    }

    // ---------------------------------------------------------------- what he holds (the same as the enemy of his body; the shield is strapped to the arm)
    void Arm_()
    {
        if (armed) return; armed = true; Vector3 Out(float lean) => new(-Mathf.Sin(lean), 0, Mathf.Cos(lean)); var up = new Vector3(.30f, .95f, .05f);
        if (rank == Hero.Rank_.Mage) { poser.Hold(HumanBodyBones.LeftHand, Out(.30f), 1.00f, .52f, up); return; }
        bool spear = rank == Hero.Rank_.Spear; float lean = spear ? .30f : 1;
        poser.Hold(HumanBodyBones.LeftHand, Out(lean), spear ? 1.32f : rank == Hero.Rank_.Captain ? .62f : .50f, spear ? .52f : .1f, spear ? up : null);          // a spear is carried upright, a sword follows the hand
    }

    // ---------------------------------------------------------------- his mind
    void Update()
    {
        float dt = Time.deltaTime; shoot -= dt; Grapple(); Arm_();
        if (!Alive)
        {
            Tick(Vector3.zero); down += dt; gone = Mathf.Clamp01((down - set.Find("fall").length - .3f) / .8f);
            if (gone > .3f) { GetComponentsInChildren(shades); foreach (var r in shades) r.enabled = false; }          // the painted shadow
            if (down > Lies + set.Find("fall").length * .5f) Destroy(gameObject);
            return;
        }
        if (coming > 0) { coming -= dt; gone = Mathf.Max(0, coming / Appears); }
        if (Arena.Over != 0) { down += dt; if (down > 2.2f) { Health = 0; Destroy(gameObject); } }          // the fight is decided: a moment with the winners, then they are gone
        if (!Arena.Fighting) { foe = null; look_ = 0; Calm(); if (Arena.Over > 0 && Has("win")) { if (Tick(Vector3.zero)) Play("win", .2f); return; } GoHome(); return; }
        wait -= dt;
        if ((look_ -= dt) < 0 || !foe || !foe.Alive) { look_ = Random.Range(.45f, .65f); var old = foe; foe = Choose(foe); if (foe != old && !Far) locked = false; }
        if (!foe) { GoHome(); return; }
        var to = Flat(foe.transform.position - transform.position); float far = to.magnitude; var walk = Vector3.zero; bool runs = false;
        if (Far) Mage(to, far, ref walk, ref runs);
        else if (!Stunned && move == null)
        {
            float near = rank == Hero.Rank_.Spear ? SpearLong : SwordNear; runs = !Lock(far, near + .1f, near + .9f);
            walk = runs ? Past(to, foe) * (Gait_ > 0 ? Gait_ : 3.6f) : Kerb(Circle(to, 0, near - .7f, 1.15f)); if (Firm) { walk = Vector3.zero; runs = false; }
            if (runs) Head(walk); else Face(to);
        }
        if (!Tick(walk)) return;
        if (Far) { Fire(far); Play(runs ? "run" : "idle", .15f); return; }
        if (far < (rank == Hero.Rank_.Spear ? SpearLong : SwordNear) && wait <= 0) { wait = Pause; Swing(far); return; }
        Play(runs ? "run" : "idle", .15f);
    }

    float Pause => Random.Range(.8f, 1.2f) * Kit.Of(Job.Knight).interval;          // ours: the pace of a knight's plain attack

    /// <summary>Goes to his place beside the captain and waits there, facing the enemies.</summary>
    void GoHome()
    {
        var gap = Flat(Home - transform.position); bool go = gap.magnitude > (current == "run" ? .12f : .6f);
        if (!Tick(go ? gap.normalized * Mathf.Clamp(gap.magnitude * 6, 2, 4.2f) : Vector3.zero)) return;
        if (go) { Head(gap); Play("run", .15f); } else { Face(Vector3.right); Play("idle", .15f); }
    }

    /// <summary>The mage keeps away from the enemies as far as his shot reaches, like an enemy who throws; caught, he strikes by hand and then breaks away.</summary>
    void Mage(Vector3 to, float far, ref Vector3 walk, ref bool runs)
    {
        away_ -= Time.deltaTime; if (Stunned || move != null) return; var way = far > .01f ? to / far : Aim;
        if (Close && away_ <= 0) walk = Kerb(Circle(to, turn, 1.35f, 1)); else if (runs = Retreat(foe, ShotReach, out var go)) walk = Past(go * 2, null) * 3.6f; else walk = Kerb(Vector3.ClampMagnitude(go + Vector3.Cross(Vector3.up, way) * (turn * .7f), Stride));
        locked = !runs; if (runs) Head(walk); else Face(to);
    }

    void Fire(float far)
    {
        if (!foe.Alive) return; var to = Flat(foe.transform.position - transform.position);
        if (Close) { if (far < 2.2f && wait <= 0 && away_ <= 0) { wait = Pause; away_ = Escape; target = foe; var s = Hand; s.damage = hit * Weak; s.step = Mathf.Clamp(far - Reach(s.name) - .22f, 0, 1.2f); ByHand = true; since = 0; Blows++; Begin(s); } return; }
        if (far > ShotLeast && far < ShotFar && shoot <= 0) { shoot = Pause; wait = .3f; Cancel(); target = null; ByHand = false; since = 0; Shots++; Begin(Throw); }
    }

    /// <summary>The next blow of his row, stepping in as far as needed.</summary>
    void Swing(float far)
    {
        target = foe; var s = Cuts[blow++ % Cuts.Length]; if (!Has(s.name)) s.name = "hit3"; s.damage = hit; s.step = Mathf.Clamp(far - Reach(s.name) - .22f, 0, 1.7f); if (rank == Hero.Rank_.Spear) s.far = Mathf.Max(Reach(s.name), SpearLong - .2f);
        Blows++; Begin(s);
    }

    protected override void Struck(Strike s)
    {
        if (s.art != Art.Wave || Close || !foe || !foe.Alive) return;
        Sound.Play(Cue.FoeShot); var bolt = Bolt; bolt.damage = hit; foe.StartCoroutine(Fly(this, Aim, bolt));
    }
    protected override void Caught() => wait = Mathf.Min(wait, .4f);

    /// <summary>The shot of the mage: flies along the way it was sent and hurts the first enemy it meets.</summary>
    static IEnumerator Fly(Follower by, Vector3 way, Strike bolt)
    {
        var at = by.transform.position + way * .6f + Vector3.up * .74f; var tone = by.Tone; var ride = by.Shift;
        for (float t = 0; t < ShotAir && by; t += Time.deltaTime)
        {
            at += way * (ShotPace * Time.deltaTime); ride = Vector3.Lerp(ride, Crater.Shift(at), 1 - Mathf.Exp(-12 * Time.deltaTime)); Fx.Dart(at + ride, way, tone);
            foreach (var f in All.ToArray()) if (f is Ranked { Alive: true } r && r.Camp > 0 && Mathf.Abs(r.transform.position.x) <= Edge + .1f && Flat(r.transform.position - at).magnitude < .55f) { bolt.way = way; r.Hurt(by, bolt, at + ride); yield break; }
            yield return null;
        }
        if (Mathf.Abs(at.x) < Edge) Fx.Land(at, tone, .10f);
    }
}
