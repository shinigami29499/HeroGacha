using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>One hero of the team. All seven share the body of the fire boxer for now; the class (Kit) decides how they fight. Everybody fights alone.</summary>
public partial class Hero : Ranked
{
    public static readonly List<Hero> Team = new(); static Hero leader;
    /// <summary>The team in the order of the blocks along the lower edge: the second sister stands directly after the first one.</summary>
    public static List<Hero> Row { get { var row = new List<Hero>(Team); if (row.Find(h => h && h.half == Half.Mor && h.Twin) is { } mor) { row.Remove(mor); row.Insert(row.IndexOf(mor.Twin) + 1, mor); } return row; } }
    /// <summary>The first of the team who still stands. A tapped portrait changes nothing here, so it changes nothing in the fight.</summary>
    public static Hero First { get { foreach (var h in Team) if (h && h.Alive) return h; return null; } }
    /// <summary>The leader: chosen by the player, or the first one who still stands. Only the camera and the looks follow her.</summary>
    public static Hero One { get { if (leader && leader.Alive) return leader; foreach (var h in Team) if (h && h.Alive) return h; return leader ? leader : Team.Count > 0 ? Team[0] : null; } set => leader = value; }
    /// <summary>A hero who is not the one the player looks at: what he does is drawn smaller.</summary>
    public static bool Unwatched(Fighter f) => f is Hero h && Team.Count > 1 && h != One;
    public static bool Beaten { get { if (Playground.On) return false; foreach (var h in Team) if (h && (h.Alive || Holy.Returning(h))) return false; return Team.Count > 0; } }

    public Job job; public int level = 1, stars; public Kit Kit { get; private set; } public int Place { get; private set; } public int Slot;          // Place: her number among those on the field; Slot: her place in the team, where empty ones count
   
    public override Job Class => half != Half.None && Kit != null ? Kit.Class : Kit.Of(job).Class; protected override float Span => half != Half.None ? Kit.reach : base.Span; public override float Search => Form == Form.Bow ? Kit.reach + 3 : base.Search; public override Fighter Against => chosen ? chosen : null; protected override float Flank => -1; protected override bool Watchful => job == Job.Warrior; protected override float Ends => job == Job.Warrior && !sprint ? KneeFrom : base.Ends; protected override bool Tied => casting || answering || guard >= 0 || Rushing && rushBlow.rest != 0;

    // Rising Flame is a chain of five blows, all with the fists or all with the feet, by chance (owner, 27 December 2026: "same total time to finish animation, same damage"). Everything the rules know of a blow stands here once for both; the two lists below only say what it looks like. So neither chain can be better than the other, whether it lands, is hit or is broken off. Every blow travels: it drives the enemy back and she presses after.
    static readonly Strike[] Beats =
    {
        new() { basic = true, windup = .17f, hold = .07f, recover = .24f, damage = 7,  freeze = .10f, push = 4.2f, follow = 1.6f, far = .64f },
        new() { basic = true, windup = .25f, hold = .07f, recover = .28f, damage = 8,  freeze = .12f, push = 4.6f, follow = 1.8f, far = .64f, flow = true },
        new() { basic = true, windup = .27f, hold = .09f, recover = .32f, damage = 10, freeze = .15f, push = 4.8f, follow = 1.4f, far = .64f, flow = true, low = true },
        new() { basic = true, windup = .28f, hold = .11f, recover = .34f, damage = 12, freeze = .17f, push = 5.2f, follow = 1.8f, far = .64f, flow = true },
        new() { basic = true, windup = .32f, hold = .20f, recover = .46f, damage = 20, freeze = .25f, push = 6.5f, far = .64f, heavy = true, mild = true, weight = 2 },
    };
    static readonly Strike[]
        Combo = Chain(("hit1", null), ("hit2", null), ("hit9", null), ("hit3", null), ("hit8", null)),          // jab, straight, hook, overhand, uppercut
        Kicks = Chain(("hit4", "snap"), ("hit6", "low"), ("hit4", null), ("hit6", null), ("hit5", null));       // snap kick, low kick, side kick, roundhouse, high kick
    static Strike[] Chain(params (string name, string pose)[] looks) => looks.Select((x, i) => { var s = Beats[i]; s.name = x.name; s.pose = x.pose; return s; }).ToArray();
    // Lin's own plain attack is attack 1 or attack 2, three blows each, by chance (owner, 28 December 2026). The chains above stay for the knight; Lielle has her own (HeroLielle.cs).
    // Both share these beats: the damage for each blow and the time for each blow are as in the five blows, so the hits a second and Rising Flame build as before. The third blow, the kick, is the heavy one.
    static readonly Strike[] LinBeats =
    {
        new() { basic = true, windup = .20f, hold = .07f, recover = .24f, damage = 8,     freeze = .10f, push = 4.4f, follow = 1.6f, far = .64f, flow = true },
        new() { basic = true, windup = .25f, hold = .07f, recover = .28f, damage = 10,    freeze = .13f, push = 4.8f, follow = 1.8f, far = .64f, flow = true },
        new() { basic = true, windup = .30f, hold = .20f, recover = .47f, damage = 16.2f, freeze = .25f, push = 6.5f, far = .64f, flow = true, heavy = true, mild = true, weight = 2 },
    };
    // name: the move; pose: the key pose over it, her own where the common one did not fit her guard (Design/BOXING.md). low: into the body.
    static readonly Strike[]
        Attack1 = Lin(("hit9", "linhook", false), ("hit2", "backhook", false), ("hit6", "linkick", true)),          // front hand hook, back hand hook, karate roundhouse
        Attack2 = Lin(("hit1", "leadjab", false), ("hit6", "linlow", true), ("hit6", "linside", true));          // front hand jab, low kick with the back leg, side thrust kick with the front leg (owner, 28 December 2026: "2 kick 1 punch chain")
    static Strike[] Lin(params (string name, string pose, bool low)[] looks) => looks.Select((x, i) => { var s = LinBeats[i]; s.name = x.name; s.pose = x.pose; s.low = x.low; return s; }).ToArray();
    // The second warrior (HeroFrost.cs). Her blows stand here because they are made from LinBeats, and only inside one file is it certain what is made first. Both attacks share these beats: damage and time for each blow are the same as Lin's. An axe reaches farther than a fist; in the last blow of attack 2 one axe flies out on its chain.
    static readonly Strike[]
        Axes1 = Axe(("hit9", .90f), ("hit2", .90f), ("hit8", .90f)),          // right axe, left axe, both down
        Axes2 = Axe(("hit2", .90f), ("hit9", .90f), ("hit6", 2.2f));          // left axe, right axe, one axe round on its chain
    // Amarante (HeroBlade.cs), with the same beats; the class makes them slower and weaker (Kit.blow). In the last blow of attack 2 she thrusts.
    static readonly Strike[]
        Cuts1 = Axe(("hit9", 1.1f), ("hit2", 1.1f), ("hit8", 1.1f)),
        Cuts2 = Axe(("hit2", 1.1f), ("hit9", 1.1f), ("hit1", 1.6f));
    // Reinhart (HeroOath.cs), with the same beats: cut, cut and the shield; in attack 2 he thrusts past the shield.
    static readonly Strike[]
        Sword1 = Axe(("hit9", 1.0f), ("hit2", 1.0f), ("hit3", .9f)),
        Sword2 = Axe(("hit2", 1.0f), ("hit9", 1.0f), ("hit1", 1.4f));
    // Suyin (HeroGourd.cs), with the same beats: cut, cut, thrust; in attack 2 she thrusts first and ends on a cut.
    static readonly Strike[]
        Jian1 = Axe(("hit9", 1.1f), ("hit2", 1.1f), ("hit1", 1.5f)),
        Jian2 = Axe(("hit1", 1.5f), ("hit2", 1.1f), ("hit9", 1.1f));
    static Strike[] Axe(params (string name, float far)[] looks) => looks.Select((x, i) => { var s = LinBeats[i]; s.name = x.name; s.far = x.far; return s; }).ToArray();
    Strike[] Plainly(bool second) => Form == Form.Wolf ? Bites : job == Job.Warrior ? second ? Attack2 : Attack1 : Icy ? second ? Axes2 : Axes1 : Bladed ? second ? Cuts2 : Cuts1 : Sworn ? second ? Sword2 : Sword1 : Wandering ? second ? Jian2 : Jian1 : Assassin ? second ? Rapier2 : Rapier1 : second ? Kicks : Combo;          // the usual attack of those who strike by hand
    /// <summary>Before the first blow of a chain. The attacks of Lin and Lielle begin with their first blow after anything that broke them off; the others go on as they always have.</summary>
    int Over => job is Job.Warrior or Job.Assassin or Job.Frost || Bladed || Sworn || Wandering ? -1 : 0;
    /// <summary>For the checks: the blows of Lin's attack 1 (false) or attack 2 (true).</summary>
    public static System.Collections.Generic.IReadOnlyList<Strike> Blows(bool second) => second ? Attack2 : Attack1;
    public bool Kicking => kicks;
    // The end of a longer run, and her short dash to a new target: she flies in with the knee.
    static readonly Strike Flying = new() { basic = true, name = "hit7", pose = "linknee", far = .375f, windup = .36f, hold = .2f, recover = .34f, damage = 14, freeze = .13f, push = 5, step = 2.4f, follow = 1.5f, flow = true, low = true, hop = .34f, weight = 1 };
    // Shots: the straight throws fire.
    static readonly Strike Shoot_ = new() { name = "hit1", windup = .24f, hold = .08f, recover = .26f, stay = true, art = Art.Bolt };
    // Those who fight from afar, held in close combat: a weak blow by hand, a third of a shot.
    static readonly Strike Hand = new() { name = "hit3", windup = .30f, hold = .08f, recover = .30f, freeze = .06f, push = 2 };
    // Leaps up, hangs in the air for a moment, dives.
    static readonly Strike Slam = new() { name = "hit2", pose = "dragon", windup = 1.22f, hold = .62f, recover = .5f, freeze = .14f, hop = 1.75f, heavy = true, stay = true, weight = 3, art = Art.Slam };
    // Dragon Flame has two areas: in the middle it hurts more and knocks down, around that less and it knocks away (owner, 27 December 2026).
    static readonly Strike Core = new() { name = "dragon", great = true, damage = 50, freeze = .16f, push = 3, weight = 3 }, Brim = new() { name = "dragon", great = true, damage = 28, freeze = .12f, push = 3, weight = 2 };
    static readonly Strike Quake = new() { name = "dragon", damage = 34, freeze = .16f, push = 3, weight = 3 };
    // Arms up: ultimates that are called, not struck.
    static readonly Strike Raise_ = new() { name = "hit1", pose = "cast", windup = .55f, hold = .45f, recover = .4f, stay = true, art = Art.Call };
    // Counter attack after a step or a block: a giant fist of fire.
    static readonly Strike FistBlow = new() { name = "hit2", windup = .42f, hold = .26f, recover = .42f, damage = 10, freeze = .06f, push = 4, heavy = true, stay = true, weight = 2, art = Art.Fist };
    static readonly Strike Great = new() { name = "giant fist", damage = 22, freeze = .12f, push = 7, heavy = true, weight = 1 };

    const float Faster = .20f, Fresh = 4; public const int Most = 5;          // Rising Flame, for every hit: attack speed; stacks at most. No attack any more (owner, 30 December 2026: "u can drop lin add attack on hit"). Each stack has its own time, a new hit renews none (owner, 29 December 2026)
    readonly float[] ends = new float[Most]; float next;       // ends: when each stack of Rising Flame runs out; next: seconds until the next blow
    public int Stacks { get { int n = 0; foreach (var e in ends) if (e > Time.time) n++; return n; } }
    float Freshest { get { float left = 0; foreach (var e in ends) left = Mathf.Max(left, e - Time.time); return left; } }          // seconds until the last stack is gone
    void Kindled() { for (int i = 0; i < Most; i++) if (ends[i] <= Time.time) { ends[i] = Time.time + Fresh; return; } }          // a free place takes it; with all taken nothing changes
    // What supporters give to everybody: until when it lasts.
    static float songEnd, blessEnd;
    public static bool Sung => Time.time < songEnd; public static bool Blessed => Time.time < blessEnd;
    float Haste => (1 + Faster * Stacks) * (1 + SpeedStacks * StackWorth / 100f) * (Sung ? SongHaste : 1) * (Blessed ? BlessHaste : 1) * Hurry; float Might => Kit.might * Grown;          // Might: of a skill. What makes her stronger for a while are stacks (Stacks.cs) and count when the blow lands
    /// <summary>What her level adds to attack and health. Level 1: nothing. Set before she wakes (Arena).</summary>
    public float Grown => Amounts.Grown(level, stars);
    public override float Normal => 9 * Might;                      // the measure for skills: how hard their damage counts against a defence (the plain attack says so itself, Basic and Missile)
    public override Defence Toughness => Kit.Far ? Defence.HeroAfar : Defence.Hero;
    protected override float Armor => Kit.defense; protected override float Pierce => Kit.pierce;
    /// <summary>How far her Last Ember is awake: 0 at full health, 1 at a fifth of it and below. It gives stacks of attack and of defense (Stacks.cs).</summary>
    public float Ember => Blank ? 0 : Kit.Ember(Health / maxHealth);

    const float DomeTime = 1.5f, HealTime = 4, HealRate = 5, SlamWide = Sizes.Large, SlamStun = Defence.Held, FistStun = Defence.Held;
    // Numbers the skill texts name as well (Glossary.Fact reads them by their names).
    const float DomeStun = Defence.Held;          // stun of whoever strikes the dome; Lin's only pushes back (owner, 28 December 2026: "Lin dom now pushed back attacker only instead of stun")
    const float DomePush = 4.5f;          // metres a second: how hard a dome throws back whoever strikes it
    const int Sharp = 3, Fans = 3, Fan = 7;          // every so many arrows one is stronger; fans of the storm, arrows of each
    const float SharpTimes = 2;          // the stronger arrow: times the damage
    const float SongTime = 5, SongHaste = 1.25f, BlessTime = 8, BlessHaste = 1.4f; const int BlessStacks = 3;          // supporter: seconds, times the speed, stacks of attack
    public float Wait { get; internal set; } float healing, spark;    // Wait: seconds until skill 2 works again
    public float Power { get; private set; }                         // 0..1, full = the ultimate is ready
    /// <summary>Ultimates are used by themselves as soon as they are worth it.</summary>
    public static bool Auto = true; static float called = -9;        // when somebody last called one by itself
    /// <summary>For the screen: who has just called an ultimate.</summary>
    public static Hero Caller; public static float CalledAt = -9;
    bool told;                                                       // this ultimate was tapped by the player, not chosen by AUTO: it goes to whoever prepares a crushing blow, if that one is in reach
    bool asked;                                                      // the player tapped the ultimate
    /// <summary>Only for checks: this one stands in the stance, does nothing, and no blow and no shot touches her. Her stacks do not run out. Has to be set to null afterwards.</summary>
    public static Hero Held;
    /// <summary>Only for checks: nothing but skill 1.</summary>
    public static bool Plain;
    public static int Flights, Fires, Blocks, Dodges, Counters, Deflects, Slams, Calls;          // for the checks

    int chain, shots; bool kicks;                     // where she is in the chain; whether this one is of kicks, for Lin attack 2
    float running, idle, roll; Vector3 rollDir;
    bool won; float cheer;                            // seconds of the victory move left; later its raised arms hide her face
    float guard = -1, open;                           // guard: seconds since the dome went up, -1 = down; open: seconds left to strike back
    Fighter prey, chosen;                             // prey: whom the counter goes to; chosen: whom she fights
    bool answering, casting;
    public float Down { get; private set; }           // seconds since she was beaten

    /// <summary>A shot starts a counter only if whoever shot stands within reach of the counter blow (owner, 27 December 2026); from farther away nothing answers it. within: that reach in metres, 99 for a blow by hand, which is answered as always.</summary>
    float within = 99;
    bool CanCounter => half == Half.None && open > 0 && prey && prey.Alive && !Kit.Far && !Assassin && !Wandering && !Icy && !Bladed && Flat(prey.transform.position - transform.position).magnitude <= within;
    public bool Guarding => guard >= 0 && Alive;
    /// <summary>The dome does not slide, so whoever is in it does not either.</summary>
    public override bool Firm => Guarding || base.Firm; public override bool Clearheaded => half != Half.None && (casting || Hopping) || base.Clearheaded;
    protected override bool Sealed => half != Half.None && (casting || Unseen);
    /// <summary>Size of her dome against the common one (ball 1.2 m, mark on the floor 1.10 m: Fx.BallWide, Fx.BallMark). Lin's is smaller, she crouches under it (owner, 28 December 2026: "dom should be smaller").</summary>
    public float DomeFit => job == Job.Warrior ? LinDome : 1;
    const float LinDome = .95f / 1.2f;
    /// <summary>The mark of the dome on the floor; the rest is half a body.</summary>
    public override float Rim => Guarding ? 1.10f * DomeFit + .24f : 0;
    public bool Ready => Power >= 1 && Alive && (warm || Playground.On || Arena.Fought >= Early); bool warm;          // warm: only for checks and the playground, which fill it by hand
    public bool Casting => casting;

    protected override void Awake() { if (half != Half.None) Form = Form.Sister; Kit = half switch { Half.Eva => Kit.EvaPair, Half.Mor => Kit.MorPair, _ => Kit.Of(job) }; maxHealth = Kit.health * Grown; base.Awake(); Frame.Bare = half == Half.None && job == Job.Warrior; if (half != Half.None) shapes = FormBody.Make(this, Joins_); Place = Team.Count; Team.Add(this);  Power = .25f + .06f * (Place * 3 % 7); }
    protected override void OnDestroy() { base.OnDestroy(); Team.Remove(this); }
    /// <summary>A new game begins.</summary>
    public static void Clear() { Team.Clear(); Holy.Clear(); leader = null; songEnd = blessEnd = 0; howlEnd = -9; smokes.Clear(); Dries(); called = CalledAt = -9; Caller = null; }

    protected override bool Untouched => casting || unhurt > 0; protected override (float often, float times) Lucky => (Kit.often, Kit.times + edge);

    protected override void Scored(Fighter other, float loss)
    {
        if (job == Job.Warrior) Kindled();
        if (Class == Job.Warrior && loss * Kit.EmberLeech * Ember is > 0 and var drunk) { bool hurt = Health < maxHealth - .5f; Heal(drunk); if (hurt && job == Job.Warrior) Kindle.Back(this, other.Drawn + Vector3.up * .7f, drunk); }          // Last Ember: life steal
        if (Assassin && !other.Alive) { Wait = Mathf.Max(0, Wait - PreyRest); Heal(maxHealth * PreyMend); }
        if (Icy && !other.Alive && (other.Cold > 0 || other.Frozen_)) StartCoroutine(Breaks_(Flat(other.transform.position)));
        if (!casting) Power = Mathf.Min(1, Power + PerBlow);
        if (Form == Form.Sister) Heal(loss * BondLeech); else if (Form == Form.Wolf && other.BleedStacks > 0) Heal(loss * TrailLeech); if (Time.time < howlEnd) Heal(loss * HowlLeech);          // life steal
        if (Form >= Form.Spear && landedAt != Time.frameCount) { landedAt = Time.frameCount; if (!casting) landed_++; }
    }

    public void Heal(float much) { if (!Alive) return; Share_(much); Mend_(much); }
    void Mend_(float much) { much = Mathf.Min(much / Arena.Pressing, maxHealth - Health); Health += much; Texts.Number(this, much, Texts.Kind.Heal); Got?.Invoke(much); }
    /// <summary>For the checks: she got health back.</summary>
    public event System.Action<float> Got;
    /// <summary>Back on her feet.</summary>
    /// <param name="bless">False: without the light of the old effect, whoever calls shows an own one.</param>
    public void Rise(float share, bool bless = true) { if (Alive) return; Wipe(); Health = maxHealth * share; Both_(share); Texts.Say(this, Texts.Revive, Texts.Event); Recover(); Down = 0; current = null; guard = evade = ward = -1; due = false; roll = 0; casting = answering = false; Play("idle", .3f); if (!bless) return; if (Armed) SpiritArt.Coil(transform, Elder, !Elder, 1.1f); else if (!CraftsDraw.Rise(this)) Fx.Bless(transform, 1.1f, 1, Assassin); }

    /// <summary>A round begins again: she is as she was at its beginning. No life: she had already fallen and lies there.</summary>
    public void Resume(float life, float power) { Power = power; if (life > 0) { Leave(life); resumed = half != Half.None ? life : -1; return; } Lie(); }

    /// <summary>One roll for all: 1 she evades, 2 she blocks, 3 the sister who fights by hand turns the blow aside, 0 nothing. From outside her front angle only the block falls away.</summary>
    int Rolled(Fighter by, in Strike s, float luck) => luck < Evasion ? 1 : luck < Evasion + Blocking && Inside(by, s, Kit.angle) ? 2 : Turns_ && !s.shot && by is Foe && luck > 1 - ParryChance ? 3 : 0;

    /// <summary>Every blow against her comes here first: an open dome stops it, else she may step aside, else skill 2 may save her. Whoever is stunned can do neither; a dome that already stands still stops it.</summary>
    protected override bool Parry(Fighter by, Strike s, Vector3 point)
    {
        struckBy = by; if (Warded(by)) return true;
        if (Waits) { if (Meet_(by, point, s.shot)) return true; }
        else if (guard < 0 && !Plain && !casting && !Stunned && !Thrusting)
        {
            int roll_ = Rolled(by, s, Random.value); if (roll_ == 1) { Slip(by, s.shot); return true; }
            if (roll_ == 2) { if (Stats.Blocked > 0) Spend(s.damage * by.Dealt * Open * Stats.Blocked * Hardened_); Brace(by, point, s.shot, s.low); return true; }
            if (roll_ == 3) { Turn_(by); return true; }
            if (!Can(Kit.Active)) { }
            else if (Wait <= 0 && Kit.second == Kit.Second.Dome) Raise(by);
        }
        if (guard < 0) return false;
        if (move == null) Face(by.transform.position - transform.position); var away = Flat(transform.position - by.transform.position) is { sqrMagnitude: > .01f } back ? back.normalized : -Aim;
        if (move == null) Shove(Vector3.zero, .08f); Fx.Block(point, away, true, this); Fx.Dust(transform.position, away, 5); Shake(.2f, .35f, .28f);
        var off = Flat(by.transform.position - transform.position) is { sqrMagnitude: > .01f } to ? to.normalized : -away; if (job != Job.Warrior) by.Stagger(off * DomePush, DomeStun); else if (!s.shot) by.React(Reaction.Push, off * (DomePush / Carry_)); if (move == null) prey = by; if (job != Job.Warrior) { open = 1.4f; if (move == null) within = s.shot ? FistFar : 99; } Blocks++; Texts.Say(this, Texts.Block, Texts.Event); Absorb(s.damage * by.Dealt);
        return true;
    }

    /// <summary>Only what the leader does shakes the camera and slows the time; with seven fighting it would never stop.</summary>
    void Shake(float kick, float slow = 0, float seconds = 0) { if (this != One) { FollowCam.Kick(kick * .3f); return; } FollowCam.Kick(kick); if (seconds > 0) Fx.Slow(slow, seconds); }

    /// <summary>A thrown star is about to hit her.</summary>
    public void Shot(Fighter by)
    {
        if (!Alive || Safe || Guarding || Plain || casting || Stunned) return;
        if (Waits) { if (fate != Fate.Block) Meet_(by, by.Drawn, true); } else if (!Thrusting && Random.value < Evasion) Slip(by, true); else if (Wait <= 0 && Kit.second == Kit.Second.Dome && Can(Kit.Active)) Raise(by);
    }

    /// <summary>In close combat every skill can be used, unless it says no. Silenced, none can: neither skill nor ultimate.</summary>
    public bool Can(Skill s) => s != null && !Silenced && (!Close || !s.afar);

    void Raise(Fighter by)
    {
        Recover(); Unrush(); chain = Over; roll = 0; evade = -1; ward = -1; guard = 0; due = false; Wait = Kit.rest; if (job == Job.Warrior) { Sound.Play(Cue.DomeRise); healing = HealTime; open = 0; Barrier = BarrierFull = DomeStrength; } current = null; if (by) Face(by.transform.position - transform.position); Fx.Shield(this);          // enemies inside are pushed out: Fighter.Ousted
    }

    void Roll(Vector3 way)
    {
        Recover(); chain = Over; evade = -1; Safe = true; rollDir = way; Face(way); roll = .40f; current = null; Play("dodge", .05f, .0001f);
        Ghosts.Leave(this, 5, 1.9f, .32f); Fx.Dust(transform.position, -way * 1.8f, 8);
    }

    /// <summary>A shot meets the dome: it goes back to whoever threw it. damage: what it would have done; seen: how far from its place on the flat floor it is drawn.</summary>
    public void Deflect(Fighter by, Vector3 point, Vector3 seen, float damage)
    {
        var away = Flat(transform.position - point).normalized;
        if (move == null) Shove(Vector3.zero, .07f); Fx.Block(point + seen, away, true, this); Shake(.16f, .4f, .16f); if (move == null) prey = by; if (job != Job.Warrior) { open = 1.4f; if (move == null) within = FistFar; } Deflects++; Texts.Say(this, Texts.Deflect, Texts.Event); Absorb(damage * by.Dealt);
    }

    protected override void Struck(Strike s)
    {
        if (s.art == Art.Fist) { if (job == Job.Warrior) Blast(); else StartCoroutine(FlyFist(Aim)); }
        if (s.art == Art.Bolt) Loose();
        if (s.art == Art.Call && half != Half.None) return; if (s.art == Art.Call && casting) StartCoroutine(job switch { Job.Ranger => Storm(), Job.Healer or Job.Priest => Beckon(), _ => Bless() });
        if (s.art != Art.Slam) return;
        if (leap) { Place_(new Vector3(land.x, transform.position.y, land.z)); Stand(.6f); }          // exactly on the place; whoever stands there gives way
        var at = transform.position + Aim * .5f + Vector3.up * .55f; Slams++; bool lead = this == One; Fx.Dust(transform.position, Aim, 6);
        Fx.Slam(at, Right ? 1 : -1, Tone, dragon, leap ? .75f : 1, lead); Sound.Play(Cue.LinSlam);
        dragon = null;          // from here on the effect leads it
        if (leap) { Burst(at); return; }
        var hard = Quake; hard.great = true; hard.damage *= Might;
        foreach (var f in All.ToArray())
            if (f is Foe && f.Alive && Flat(f.transform.position - at).magnitude < SlamWide)
            {
                f.Hurt(this, hard, f.Drawn + Vector3.up * .6f); if (!f.Alive) continue;
                var off = Flat(f.transform.position - at); f.Stagger(off.normalized * Mathf.Lerp(5, 2.2f, off.magnitude / SlamWide), SlamStun);          // whoever stood close is thrown further
            }
    }

    /// <summary>The blow with everything that makes her stronger now.</summary>
    public Strike Strong(Strike s) { s.damage *= Might; return s; }

    // ---------------------------------------------------------------- counter: the giant fist

    const float FistWay = 4.6f, FistFar = FistWay + 1.8f;          // metres: how far the giant fist flies; how far away it still hits somebody
    IEnumerator FlyFist(Vector3 dir)
    {
        Fires++; var main = prey; const float way = FistWay, seconds = .40f; var from = transform.position; var met = new HashSet<Fighter>(); Fx.Fist(from + Shift + dir * .75f + Vector3.up * .78f, dir * way, seconds); Shake(.22f);
        for (float t = 0; t < seconds; t += Time.deltaTime)
        {
            var at = from + dir * (.8f + way * t / seconds);
            foreach (var f in All.ToArray()) if (f is Foe && f.Alive && !met.Contains(f) && Flat(f.transform.position - at).magnitude < 1.0f) { met.Add(f); var s = Strong(Great); s.mild = f != main; bool open_ = !f.Safe; f.Hurt(this, s, f.Drawn + Vector3.up * .8f); if (f == main && f.Alive && open_) f.Stagger(dir * s.push, FistStun); }          // the one it was meant for is stunned
            yield return null;
        }
        Shake(.3f);
    }

    // ---------------------------------------------------------------- shots

    void Loose()
    {
        if (Lights) { Gleam(); return; } if (Close) return; var foe = target && target.Alive ? target : Pick(); if (!foe) return; shots++; if (Beaming_()) { StartCoroutine(Beam_(foe)); return; } bool marks = Marking_(); if (marks) Acts("marked", Mathf.Min(1.6f, Flat(foe.transform.position - transform.position).magnitude / 9.5f), foe.transform.position, foe);
        var from = Bows && Form == Form.Sister && Armed ? Frame.Spirit.Bow - Shift : transform.position + Aim * .55f + Vector3.up * .85f;          // her arrow leaves the bow
        if (half != Half.None && !marks) Sound.Play(Form == Form.Bow ? Cue.AngelShot : Cue.MorShot);
        switch (job)
        {
            case Job.Mage: StartCoroutine(Stars_(foe)); break;
            case Job.Ranger when half == Half.None: StartCoroutine(Bolt(foe, from, 15, shots % Sharp == 0 ? .19f : .13f, shots % Sharp == 0 ? SharpTimes : 1, 0, 0)); break;
            case Job.Healer or Job.Priest: Shine(foe); break;
            default: StartCoroutine(Bolt(foe, from, 9.5f, .16f, 1, 0, 0, marks)); break;
        }
    }

    /// <summary>A plain shot, so many times as strong as a usual one. Its damage follows the attack of the class, not the strength of its skills.</summary>
    Strike Missile(float times) => new() { basic = true, damage = Kit.shot * times * Grown, force = Kit.impact * times / 9, freeze = .05f, push = 1.6f };

    /// <summary>A ball of fire flies after its target. wide: it bursts and hits everybody so near; burn: stacks of burn for the target.</summary>
    IEnumerator Bolt(Fighter foe, Vector3 at, float speed, float size, float times, float wide, int burn, bool marks = false)
    {
        var way = Aim; var s = Missile(times); if (wide > 0) s.push = 3; float own = Random.Range(0, 50f); var ride = Shift;          // ride: the flight begins and ends where the two are seen
        for (float t = 0; t < 1.6f; t += Time.deltaTime)
        {
            if (foe && foe.Alive) way = (foe.transform.position + Vector3.up * .7f - at).normalized; else { way = (way + Vector3.down * (2.5f * Time.deltaTime)).normalized; if (at.y < .08f) { Fx.Land(at, Tone, size); yield break; } }          // its target has fallen: it comes down
            at += way * (speed * Time.deltaTime); float left = foe && foe.Alive ? (foe.transform.position + Vector3.up * .7f - at).magnitude : 1; ride = Vector3.Lerp(ride, foe && foe.Alive ? foe.Shift : Crater.Shift(at), speed * Time.deltaTime / Mathf.Max(left, speed * Time.deltaTime)); if (Bows && Form == Form.Sister && Armed) Spirits.Fly(at + ride, way, size / .16f, own); else Fx.Comet(at + ride, way, size, own); if (foe && foe is Ranked { Alive: true } aim) aim.Aimed(.1f, -way);
            if (foe && foe.Alive && (foe.transform.position + Vector3.up * .7f - at).magnitude < .30f + speed * Time.deltaTime)
            {
                if (wide > 0) { Fx.Boom(at + ride, wide * .75f); foreach (var f in All.ToArray()) if (f is Foe && f != foe && f.Alive && Flat(f.transform.position - at).magnitude < wide) f.Hurt(this, s, f.Drawn + Vector3.up * .7f); }
                foe.Hurt(this, s, at + ride); foe.Sear(this, burn); if (marks && foe.Alive) Mark_(foe); yield break;
            }
            yield return null;
        }
    }

    // ---------------------------------------------------------------- ultimates

    Dragon dragon;

    /// <summary>The dragon winds itself around her while she rises, circles over her as long as she hangs in the air, then dives ahead of her onto the place where she will land.</summary>
    IEnumerator Coil()
    {
        var d = dragon = new Dragon(); float side = Right ? 1 : -1, a0 = Random.Range(0, 6.28f), gone = 0; var last = Vector3.zero; bool slowed = false; FollowCam.Wide = 2.4f; Fx.Burst(Drawn + Vector3.up * .5f, .8f);
        while (dragon == d)
        {
            float r = raised / strike.windup; bool alive = Alive && casting && move != null; if (!alive) gone += Time.deltaTime * 4; if (gone >= 1) { dragon = null; break; }
            if (alive)
            {
                const float dive = Fall; var foot = Drawn; float u = Mathf.Min(r / dive, 1), a = a0 + side * u * 13.5f, wide = Mathf.Lerp(.95f, .62f, u);
                var p = foot + new Vector3(Mathf.Cos(a) * wide, .08f + (Mathf.SmoothStep(0, 1, u * 1.15f)) * 2.75f, Mathf.Sin(a) * wide);
                if (r < dive) last = p; else { float q = Mathf.Pow(Mathf.InverseLerp(dive, .97f, r), 1.6f); p = Vector3.Lerp(last, land + Aim * .5f + Vector3.up * .1f, q) + new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)) * (side * .55f * Mathf.Sin(Mathf.PI * q)); }          // it leaves the circle in a bow
                if (!slowed && r > .50f) { slowed = true; if (this == One) Fx.Slow(.5f, .30f); }
                d.Go(p);
            }
            d.Draw(Fx.Molten, .155f, 6, gone); yield return null;
        }
        if (gone >= 1) d.Free();
    }

    // The leap of Dragon Flame: crouch, up and forwards in an arc, a short hold in the air, then down at a slant. transform goes over the floor, the height comes from the blow (Fighter.lift).
    const float Reach_ = 7, Dive = 2.4f;              // metres she leaps at most; metres of it that are left for the dive
    bool leap, off, falls; Vector3 leapt, first, peak, land, drop; Fighter wish; // off: has left the floor; leapt: from where; first: the way at the start; peak: above which place she hangs; land: where she will come down; drop: where the dive began
    protected override bool Leaps => leap && strike.art == Art.Slam;
    /// <summary>Share of the wind-up of a leap that has passed, -1 without one; where she comes down.</summary>
    public float Leapt => Leaps && Striking ? raised / strike.windup : -1;
    public Vector3 Landing => land;
    public bool Aimed => falls;

    Vector3 mid_;
    void Spring(Fighter foe)
    {
        leap = true; off = falls = false; Stand(strike.windup * Crouch);          // nobody pushes her about while she crouches
        leapt = transform.position; if (sending) mid_ = Flat(leapt) + Vector3.ClampMagnitude(goal - Flat(leapt), Reach_); else if (told && Foe.Crusher is { } c && Flat(c.transform.position - leapt).magnitude <= Reach_ + CoreWide) { mid_ = Flat(leapt) + Vector3.ClampMagnitude(Flat(c.transform.position - leapt), Reach_); foe = c; } else if (!Pays(leapt, Reach_, foe, out mid_)) mid_ = leapt + Aim * 1.5f; var mid = mid_; wish = foe;
        Settle(leapt, mid); first = Aim; float far = Flat(land - leapt).magnitude; peak = Inside(land - Aim * Mathf.Clamp(far * .36f, .9f, Dive));          // never straight up and down: from close by she leaps back a little first
        FollowCam.Include(land, 2.4f);
        if (Flat(land - peak).magnitude < .6f) peak = Inside(land + new Vector3(0, 0, land.z > .3f ? -1 : 1));          // no room behind her at the edge
    }
    static Vector3 Inside(Vector3 v) => new(Mathf.Clamp(v.x, -Edge + .6f, Edge - .6f), 0, Mathf.Clamp(v.z, Front_ + .4f, Back - .2f));
    /// <summary>She comes down half a metre before the middle of the blow and faces it.</summary>
    void Settle(Vector3 from, Vector3 mid) { var way = Flat(mid - from); if (way.magnitude > .3f) Face(way); land = Inside(mid - Aim * .5f); }

    /// <summary>The middle of the blow that pays most: where the slam reaches the most enemies, otherwise the chosen one, otherwise the nearest, as far as she can get. False: nobody is there.</summary>
    bool Pays(Vector3 from, float most, Fighter wish, out Vector3 mid)
    {
        mid = default; Fighter near = null; float least = 1e9f, best = 0; foreach (var f in All) if (f is Foe && f.Alive) { float d = Flat(f.transform.position - from).magnitude; if (d < least) { least = d; near = f; } } if (!near) return false;
        for (int i = 0; i < All.Count; i++)
            for (int k = i; k < All.Count; k++)
            {
                if (All[i] is not Foe { Alive: true } a || All[k] is not Foe { Alive: true } b) continue; var c = Flat(a.transform.position + b.transform.position) / 2; float way = (c - Flat(from)).magnitude, sum = 0; int n = 0; if (way > most) continue;
                foreach (var f in All) if (f is Foe && f.Alive) { float d = Flat(f.transform.position - c).magnitude; if (d > CycloneWide - .2f) continue; n++; sum += (d < CoreWide - .1f ? 1 : .6f) - .1f * d / CycloneWide + (f == wish ? .3f : 0); }
                sum -= way * .02f; if (n > 1 && sum > best) { best = sum; mid = c; }
            }
        if (best > 0) return true; if (wish && wish.Alive && Flat(wish.transform.position - from).magnitude <= most) near = wish;
        mid = Flat(from) + Vector3.ClampMagnitude(Flat(near.transform.position - from), most); return true;
    }

    protected override Vector3 Glide(float u, float dt)
    {
        if (u < Crouch) return Vector3.zero; var at = transform.position; if (!off) { off = true; Fx.Dust(at, -Aim * 1.4f, 9); }
        if (u < Fall)
        {
            float rise = Mathf.InverseLerp(Crouch, Top, u); drop = Vector3.Lerp(leapt, peak, .93f * Mathf.Sin(rise * Mathf.PI / 2) + .07f * Mathf.InverseLerp(Crouch, Fall, u)); return Flat(drop - at) / dt;
        }
        falls = true; return Flat(Vector3.Lerp(drop, land, Mathf.Pow(Mathf.InverseLerp(Fall, 1, u), 1.5f)) - at) / dt;
    }

    IEnumerator Storm()
    {
        for (int round = 0; round < Fans; round++)
        {
            var foe = Pick(); var dir = foe ? Flat(foe.transform.position - transform.position).normalized : Aim; Face(dir);
            for (int i = -(Fan / 2); i <= Fan / 2; i++) StartCoroutine(Arrow(Quaternion.AngleAxis(i * 9 + (round - 1) * 4, Vector3.up) * dir, i % 3 == 0)); FollowCam.Kick(.08f); yield return new WaitForSeconds(.22f);
        }
        IEnumerator Arrow(Vector3 dir, bool trace)          // trace: only some leave a mark, 21 would be too many
        {
            var at = transform.position + dir * .5f + Vector3.up * .75f; var met = new HashSet<Fighter>(); float own = Random.Range(0, 50f); var s = Strong(new Strike { great = true, damage = 9, freeze = .04f, push = 2.6f, weight = 0 }); var ride = Shift;
            for (float t = 0; t < .62f; t += Time.deltaTime)
            {
                at += dir * (14 * Time.deltaTime); ride = Vector3.Lerp(ride, Crater.Shift(at), 1 - Mathf.Exp(-12 * Time.deltaTime)); Fx.Comet(new Vector3(at.x, Mathf.Lerp(at.y, .08f, Mathf.InverseLerp(.40f, .62f, t)), at.z) + ride, dir, .13f, own);
                foreach (var f in All.ToArray()) if (f is Foe && f.Alive && !met.Contains(f) && Flat(f.transform.position - at).magnitude < .55f) { met.Add(f); f.Hurt(this, s, at + ride); }
                yield return null;
            }
            if (met.Count == 0 && trace) Fx.Land(at, Tone, .10f);
        }
    }

    /// <summary>Supporter: fire winds up around every hero.</summary>
    IEnumerator Bless()
    {
        blessEnd = Time.time + BlessTime; foreach (var h in Team) h.Grant(Source.DragonBlessing, this, Trait.Attack, BlessStacks, BlessTime); foreach (var h in Team.ToArray()) { if (h.Alive) Fx.Bless(h.transform, 1.2f); yield return new WaitForSeconds(.05f); }
    }

    /// <summary>The player wants the ultimate now.</summary>
    public void Ask() => Ask(0);

    void Cast(Fighter foe)
    {
        Cancel(); Power = 0; warm = false; chain = Over; guard = evade = ward = -1; due = false; roll = 0; told = asked; sending = asked && sent; asked = sent = false; casting = Safe = true; Caller = this; CalledAt = Time.unscaledTime; called = Time.time; Calls++; Voice.Call(this, half == Half.None ? Voice.Kind.Ultimate : Says_); if (half == Half.None) Sound.Ultimate(job);
        float far = foe ? Flat(foe.transform.position - transform.position).magnitude : 0; if (half != Half.None) { StartCoroutine(Great_()); return; }
        switch (job)
        {
            case Job.Warrior: { var s = Slam; Attack(s, foe); Spring(foe); StartCoroutine(Coil()); break; }
            case Job.Knight: StartCoroutine(Severs_()); break;
            case Job.Assassin: StartCoroutine(Executes_()); break;
            case Job.Frost: StartCoroutine(Rings_()); break;
            case Job.Guard: StartCoroutine(Walls_()); break;
            case Job.Captain: StartCoroutine(Plants_Spear()); break;
            case Job.Wanderer: StartCoroutine(Crosses_()); break;
            case Job.Mage: StartCoroutine(Nights_()); break;
            case Job.Healer or Job.Priest: Attack(Calls_, foe); Holy.Call(this, Calls_.windup); break;
            default: Attack(Raise_, foe); break;
        }
    }

    /// <summary>Is it worth calling the ultimate by herself?</summary>
    bool Worth(Fighter foe, float far) => job switch
    {
        Job.Healer or Job.Priest => Celeste.Worth(this),
        Job.Warrior => foe && far < Reach_ && Pays(foe, Reach_), Job.Knight => foe && far < SeverFar && (Saved.AtOnce || foe is Foe { Giant: true } || Lined_(Lane_()).Length >= Crowded || Team.Exists(h => h.Alive && h.Health < h.maxHealth * Dying && h.InCombat)), Job.Assassin => Frailest(), Job.Frost => foe && far < RingWide && Pays(foe, RingWide), Job.Mage => foe && far < NightFar && Worthy_(foe), Job.Captain => Foe.Left > 0 && (Celeste.Near(this, LineWide) >= Crowded || Team.Exists(h => h.Alive && h != this && h.Health < h.maxHealth * Dying && h.InCombat)), Job.Guard => foe && far < UnbrokenWide && (Pays(foe, UnbrokenWide) || Team.Exists(h => h.Alive && h.Health < h.maxHealth * Dying && h.InCombat)), Job.Wanderer => foe && far < 7 && Thickest_() is { } thick && Pays(thick, far + CrossWide), _ => foe && far < 7 && Pays(foe, 7),
    };
    const float Early = 5, PerBlow = .006f, Dying = .4f; const int Crowded = 3;          // seconds of fighting before the first ultimate; mana for each blow that lands, 0..1; so little health an enemy has left; so many enemies
    /// <summary>AUTO keeps the ultimate for three enemies in reach, a giant, or an enemy who is badly hurt. An enemy who prepares a crushing blow is no reason: that is for the player to see.</summary>
    bool Pays(Fighter foe, float reach)
    {
        if (Saved.AtOnce || foe is Foe { Giant: true } || foe.Health < foe.maxHealth * Dying) return true; int n = 0;
        foreach (var f in All) if (f is Foe { Alive: true } && Flat(f.transform.position - transform.position).magnitude < reach && ++n >= Crowded) return true; return false;
    }

    // ---------------------------------------------------------------- every picture

    public Fighter Chosen => chosen;
    protected override void Look(Ranked at) => chosen = at;
    protected override void Forget() { chosen = null; locked = false; look_ = 0; }
    /// <summary>Which way she and her opponents circle now: 1 or -1. Changes every few seconds and at the edge of the court.</summary>
    public float Spin { get; private set; } = 1; float swap, settled, wide = 1.75f; float breath;          // settled: seconds until she may turn at the edge again; wide: how far from the opponent she circles now; breath: seconds of footwork before the next chain
    void Turn(Vector3 to, bool circling)
    {
        var side = Vector3.Cross(Vector3.up, to.normalized) * Spin; swap -= Time.deltaTime; settled -= Time.deltaTime; bool edge = circling && settled <= 0 && Outward(side); if (swap > 0 && !edge) return;
        swap = Random.Range(2.2f, 4.5f); if (!edge && circling && Outward(-side)) return; Spin = -Spin; settled = .9f;
    }

    /// <summary>Whom she fights: the rules in Targets.cs.</summary>
    Fighter Pick() => Choose(chosen as Ranked);

    protected override void OnHurt() { if (Unbroken()) return; if (!Alive) Voice.Call(this, Voice.Kind.Lose); else if (Health < maxHealth * Voice.Low) Voice.Call(this, Voice.Kind.Low); if (!Alive) { FollowCam.Kick(.2f); Sound.Play(Cue.HeroFalls); if (Beaten) { Fx.Slow(.3f, .6f); if (!StoryRun.On) Sound.Play(Cue.Defeat); } } }

    /// <summary>Her place in the team. The fallen leave no gap.</summary>
    public Vector3 Spot { get { int k = 0, n = 0; foreach (var h in Team) if ((h.Alive || h == this) && h.Column == Column) { n++; if (h.Place < Place) k++; } return Formation.Spot(Column, k, n, Flank); } }
    /// <summary>In her place, or led by a check.</summary>
    public bool Settled => !Alive || this == One && TouchPad.Stick.magnitude > .25f || Flat(Spot - transform.position).magnitude < .8f;

    // Only for checks (Plain): where the others stand around the leader.
    static readonly Vector2[] Spots = { new(0, 0), new(1.3f, -.5f), new(-1.2f, .7f), new(-2.3f, -.5f), new(2.3f, .8f), new(-3.2f, .6f), new(.5f, 1.3f) };

    void Update()
    {
        float dt = Time.deltaTime; bool leads = this == One; Light(leads ? 1 : 2); Grapple(); Hallow(dt); Listens_(dt);
        if (this == Held) { Safe = true; if (evade >= 0) evade = -1; Tick(Vector3.zero); if (move == null && !Stunned) Play("idle", .2f); return; }
        open -= dt; next -= dt; Wait = Mathf.Max(0, Wait - dt);
        if (!casting && Foe.Left > 0) Power = Mathf.Min(1, Power + dt / Kit.charge);
        if (Kit.mend > 0) Heal(maxHealth * Kit.mend * Kit.healing * dt);
        if (healing > 0 && Alive && guard < 0) { bool hurt = Health < maxHealth - 1; if (healing >= HealTime && hurt) Fx.Cure(transform); healing -= dt; Heal(HealRate * dt); if (hurt && (spark -= dt) < 0) { spark = .22f; Fx.Mend(Drawn, .8f); } }          // it begins when the dome falls, or nobody would see it
        Steels_();
        if (!Alive)
        {
            // She lies there: thrown to the end, then nothing moves her, neither a step that was begun nor the way back to her place.
            Down += dt; roll = idle = running = 0; chain = Over; Unrush(); guard = evade = ward = pierce = -1; edge = 0; due = false; answering = casting = asked = sent = Eager = locked = Safe = false; chosen = prey = null; Calm();
            Tick(Vector3.zero); return;
        }

        if (evade >= 0) { if (!Stunned) { Elude(); return; } evade = -1; }          // lightning may still stop her
        if (rush >= 0 && (guard >= 0 || evade >= 0 || ward >= 0 || roll > 0 || casting || Stunned || this == Held)) Unrush();
        if (Braces(dt)) return; if (Pierces_(dt)) return; if (Hops_(dt)) return; Lunge(dt);
        if (roll > 0)
        {
            roll -= dt; Safe = true; Tick(rollDir * Mathf.Lerp(2.5f, 9f, roll / .40f));
            body.speed = 2.1f;                        // the recorded dodge is slower than ours
            if (roll <= .08f) { roll = 0; if (CanCounter && Passive(evadeAt)) Answer(2); }
            return;
        }
        if (move == null) { answering = false; if (!Scripted) casting = false; }
        Safe = answering && guard < 0 || casting || unhurt > 0;
        if (guard >= 0) { guard += dt; if (guard > DomeTime) Falls(); }
        if (due) { due = false; Bursts(); }
        bool answers = answering || Rushing && rushBlow.rest != 0;          // nothing calls her away from a counter
        if (Rushing && !answers && !Plain && !Waits && Arena.Fighting && Needed) Unrush();
        if (Rushing_(dt)) { Safe = answering; idle = 0; return; }

        // Everybody goes where the class wants to be. Only checks lead the leader by hand (TouchPad.Demo); the player cannot.
        var stick = leads ? TouchPad.Stick : Vector2.zero; bool led = stick.magnitude > .25f, able = !led && !Plain && !Waits && guard < 0 && !casting && !Stunned && Alive;
        if (!Arena.Fighting) { chosen = null; locked = false; look_ = 0; Calm(); }          // before the round everybody has a place in the team
        if (Eager && Arena.Fighting) { Eager = false; if (able) Charge(); }
        if (!Dashing) sprint = false;
        if (Dashing)
        {
            if (!able && !sprint) Halt(); else if (Rush()) { Safe = Class == Job.Assassin || sprint; idle = 0; return; }
            running = .5f; next = breath = 0;
        }
        else if (able && !answers && (move == null || landed || Needed) && StepIn()) { next = breath = 0; return; }

        if (able) Relieve(); if (!Arena.Fighting) { }
        else if ((look_ -= dt) < 0 || !chosen || !chosen.Alive) { look_ = .5f; var old = chosen; chosen = Pick(); if (chosen != old) { locked = false; if (!old || !old.Alive) breath = 0; } }          // a new opponent: run there first, and at once if the last one fell
        var foe = chosen; var to = foe ? Flat(foe.transform.position - transform.position) : Vector3.zero; float far = to.magnitude;
        if (able && move == null && Bashes_(foe, far)) return;
        if (able && Class == Job.Assassin && move == null && foe && Springs(far)) { Charge((Ranked)foe); if (Rush()) { Safe = true; idle = 0; return; } }
        float keep = Kit.Far ? Kit.reach - .2f : 2.1f; var dir = Vector3.zero; var step = Vector3.zero;
        bool thrower = foe is Foe { Thrower: true };
        if (led) { dir = TouchPad.World(stick) * Mathf.Max(.6f, stick.magnitude); if (Kit.role == Role.Support) dir = Vector3.ClampMagnitude(dir, 1); locked = false; Post = Flat(transform.position); }
        else if (Waits && drill <= 0) { var gap = Flat(Post - transform.position); if (!asked && gap.magnitude > (current == "run" ? .15f : .7f)) dir = gap.normalized * Mathf.Clamp(gap.magnitude * 1.5f, .4f, 1); }          // back to where she was
        else if (backing > 0 && foe) { backing -= dt; locked = false; dir = -to.normalized; if (far > 4.6f || Mathf.Abs(transform.position.x) > Edge - 1) backing = 0; }          // room for the run-up
        else if (foe && !Plain | leads)
        {
            if (Kit.Far && !Plain) { if (move == null) away_ -= dt; if (Close && away_ <= 0) step = Kerb(Circle(to, Spin, 1.35f, 1)); else if (Retreat(foe, keep, out var go)) dir = Past(go * 2, null); else step = go; }          // caught: she strikes by hand, then breaks away
            else if (Plain) { if (far > keep) dir = to.normalized; }
            else if (!Lock(far, thrower ? 1.6f : keep, 2.9f)) dir = Past(to, foe);          // throwers draw back, so she goes closer before she stops running
            else { wide = Mathf.MoveTowards(wide, breath > 0 || next > .3f ? 1.75f : 1.5f, 1.6f * dt); step = Kerb(Circle(to, Spin, wide, 1.35f)); }
        }
        else if (Arena.Over > 0) { }          // the fight is won: she stays and cheers where she is
        else if (!Plain || !leads && One && One.Alive) { var spot = Plain ? One.transform.position + new Vector3(Spots[Place % 7].x, 0, Spots[Place % 7].y) : Spot; spot.z = Mathf.Clamp(spot.z, Front_ + .2f, Back - .2f); var gap = Flat(spot - transform.position); if (gap.magnitude > (current == "run" ? .15f : .7f)) dir = gap.normalized * Mathf.Clamp(gap.magnitude * 1.5f, .4f, 1); }          // never slower than the running legs can show
        if (Firm) dir = step = Vector3.zero;
        if (!Guarding) Turn(to, step != Vector3.zero); if (move == null) breath -= dt; bool free = Tick(dir * Stroll + step);
        if (Stunned) { chain = Over; answering = false; if (!Scripted) casting = false; return; }
        if (Scripted && casting) return;

        if (guard >= 0)
        {
            idle = 0;
            if (move != null) return; if (job != Job.Warrior && guard > .55f && CanCounter) { Answer(); return; }
            var m = set.Find("block"); if (m == null) { Play("idle", .05f); return; }                       // the fighting stance is a guard too
            const float raise = .1f;                                             // only the last bit of raising the arms, then the pose is held
            if (current != "block") Play("block", .04f, Mathf.Max(.0001f, m.impact - raise));
            body.speed = guard < raise ? 1 : .05f;
            return;
        }
        if (!free && !CanChain) return; bool alert = able && Alert;
        if (!Plain && !answering && Wants_(foe, far, alert) is var which and > Nothing) { if (which == CallOwn) Uses_(); else Cast(foe); return; }
        if (Waits) { if (drill <= 0 || backing > 0) next = .05f; } else if (!Plain && Wait <= 0) Second(foe, far);
        Watches_();
        if (roll > 0 || pierce >= 0 || free && move != null) return;          // the skill has begun a move of its own
        if (Kit.Far && Close)
        {
            if (foe && next <= 0 && far < 2.2f && (led ? free : away_ <= 0)) { next = Pause(); since = 0; away_ = Escape; if (Lights) { Attack(NextShot(), foe); return; } var blow = Walking ? Shove : Hand; blow.damage = Kit.shot * Weak; blow.force = Kit.impact * Weak / 9; Attack(blow, foe, Grown); ByHand = true; Counts(); return; }
        }
        else if (foe && !answering && next <= 0 && Kit.Far && far < Kit.reach && !led && (since > 2.2f || Walking || !Pressed)) { next = Pause(); since = 0; Attack(NextShot(), foe); return; }          // with somebody at her heels she runs first, but not for ever
        bool springs = able && free && Class == Job.Warrior && foe && Springs(far);          // a dash into the lock does not wait for the next blow
        if (foe && !alert && !answering && (next <= 0 && breath <= 0 || springs) && !Kit.Far && (!led || free && far < 1.6f))
        {
            if (springs && far > Leap) { Charge((Ranked)foe); return; }          // too far for the knee: she runs in low first
            bool leaps = springs; if (leaps) Sprung();          // the dash into the lock
            // This dash and the end of a long run are a flying knee, otherwise the next blow of the chain follows.
            if (!Assassin && !Wandering && Form != Form.Wolf && (leaps && far > 1.5f || (!Waits || knee) && free && running > .30f && far < 3.1f && far > 1.5f)) { chain = Over; Either(); Flights++; running = 0; next = Pause(); Basic(Sworn ? Shoulder_ : Icy || Bladed ? Vault : Flying, foe); return; }
            if (far < 2.35f || leaps)
            {
                var blows = Plainly(kicks); if (idle > 1.2f) chain = 0; else if (++chain >= blows.Length) { chain = 0; if (drill > 0) kicks = !kicks; } if (chain == 0) Either();
                running = 0; next = Pause(); Basic(Broad_() ? Cone_ : Draws_() ? Drawn_Cut : Plainly(kicks)[Mathf.Max(0, chain)], foe);
                // After a chain, now and then in the middle of it, both step around each other before it goes on.
                if (!Plain && !Waits && Foe.Left > 0 && !thrower) breath = Class == Job.Assassin ? chain == blows.Length - 1 ? Random.Range(.20f, .45f) : 0 : Class == Job.Warrior ? chain == blows.Length - 1 ? Random.Range(.45f, .75f) : 0 : chain == blows.Length - 1 ? Random.Range(.7f, 1.15f) : chain == 1 && Random.value < .4f ? Random.Range(.35f, .6f) : 0; return;
            }
        }
        if (!free) return;

        idle += dt;
        if (dir.sqrMagnitude <= .02f) running = 0;
        if (dir.sqrMagnitude > .02f) { Head(dir); Play("run", .14f); running += dt; }
        else if (Cheering()) Play("win", .2f);          // asked for in the playground
        else if (!won && Foe.Left == 0 && Foe.Seen) { won = true; cheer = Cheers; Play("win", .2f); }
        else if (won && current == "win" && (cheer -= dt) > 0) { }
        else { Face(foe ? to : Plain ? Aim : Vector3.right); Play(Foe.Left == 0 && Has("rest") ? "rest" : "idle", .26f); }         // relaxed as long as nobody is there to fight
        if (dir.sqrMagnitude > .02f || Foe.Left > 0) won = false;
    }

    /// <summary>What comes now: what the player asked for, else the skill of a true form as soon as it helps, else the ultimate if AUTO finds it worth it; or Nothing.</summary>
    int Wants_(Fighter foe, float far, bool alert)
    {
        bool great = Ready && Can(Kit.Ultimate); if (asked) return (asks == CallOwn || great) && ReadyFor(asks) ? asks : Nothing; if (Waits || Foe.Left == 0 || alert) return Nothing;
        if (Arena.Fighting && ReadyFor(CallOwn) && Helps_()) return CallOwn; if (!great || !Auto || Time.time - called <= 1.1f) return Nothing;
        return half == Half.None ? Worth(foe, far) ? CallGreat : Nothing : ReadyFor(CallGreat) && Pays_() ? CallGreat : Nothing;
    }
    /// <summary>Her skills run as a scene of their own and say themselves when it is over.</summary>
    bool Scripted => job is Job.Assassin or Job.Frost or Job.Knight or Job.Mage or Job.Guard or Job.Wanderer or Job.Captain || half != Half.None;

    /// <summary>A new chain: fists or feet, for Lin attack 1 or 2, by chance. In the playground the button says it.</summary>
    void Either() { if (drill <= 0) kicks = Random.value < .5f; }

    /// <summary>Second skills that are not a guard.</summary>
    void Second(Fighter foe, float far)
    {
        if (half != Half.None || !Can(Kit.Active)) return;
        if (Kit.second == Kit.Second.Pierce && foe && foe.Alive && !foe.Safe && far < PierceFar) { Pierce_(foe); return; }
        if (Kit.second == Kit.Second.Chains && Fetches_()) { StartCoroutine(Hauls_()); return; }
        if (Kit.second == Kit.Second.Star && Gathers_()) { StartCoroutine(Opens_()); return; }
        if (Kit.second == Kit.Second.Stance && Foe.Left > 0 && Celeste.Near(this, StanceWide) >= Mathf.Min(2, Foe.Left)) { StartCoroutine(Stances_()); return; }
        if (Kit.second == Kit.Second.Rampart && Needed_()) { StartCoroutine(Stands_Fast()); return; }
        if (Kit.second == Kit.Second.Banner && Needed_()) { StartCoroutine(Draws_Fire()); return; }
        if (Kit.second == Kit.Second.Gourd && Close_()) { StartCoroutine(Draws_Sword()); return; }
        if (Kit.second == Kit.Second.Leap && foe && far < 1.7f) { Wait = Kit.rest; var away = Flat(transform.position - foe.transform.position).normalized; if (Mathf.Abs(transform.position.x + away.x * 3) > Edge) away.x = -away.x; Roll((away + Vector3.back * (transform.position.z * .3f)).normalized); }
        if (Kit.second == Kit.Second.Song && foe && far < 8) { Wait = Kit.rest; songEnd = Time.time + SongTime; foreach (var h in Team) if (h.Alive) Fx.Bless(h.transform, .7f, .6f); }
    }

    Flames flames;

    /// <summary>Lin's plain blows, the flying knee and her counters. Her skills keep their own fire.</summary>
    protected override bool Carries(in Strike s) => job == Job.Warrior && (s.basic || s.pose is "coverfist" or "evadeblow");

    /// <summary>Fists always burn a little in a fight, the striking limb blazes, quick steps leave fire. The others burn less than the leader, so the picture stays readable.</summary>
    protected override void Burn()
    {
        if (job != Job.Warrior) return;              // fire is Lin's alone: Celestia has her light, Lielle water
        if (Blank) return;                           // the plain model: no fire, so no burning steps either, and nothing that glows
        if (!flames) { flames = gameObject.AddComponent<Flames>(); flames.Wake(GetComponent<Animator>()); }
        bool leads = this == One, calm = move == null && (Foe.Left == 0 || !Alive), quick = move != null || current == "dodge" || Rushing, run = current == "run" && move == null;
        float full = Stacks / (float)Most + (Blessed ? .4f : 0), part = leads ? 1 : .45f;             // the fire on her limbs grows with every blow that lands
        bool air = Leapt > Crouch; flames.Drag = Leapt >= Fall ? .15f : .72f; if (job == Job.Warrior) Kindle.Wake(); flames.Show(move != null && clock < move.impact + .22f ? Limb(move) : null, calm ? 0 : part * ((move != null || Guarding ? .30f : .22f) + .38f * full), calm ? 0 : part * ((quick ? .22f : run ? .20f : 0) + .26f * full), leads && !air && (quick || run && !calm), Tone);
    }

    /// <summary>Only for checks: the ultimate is ready.</summary>
    public void Fill() { Power = 1; warm = true; }
    /// <summary>The first chapter: the ultimate is full from the start and can be used as soon as any other.</summary>
    public void Begin_() => Power = 1;

    /// <summary>Only for checks: plays one attack into the air.</summary>
    public void Show(int n)
    {
        var s = job == Job.Warrior && n is < 5 or 9 or 10 ? n switch { < 3 => Attack1[n], 3 => Attack2[0], 4 => Attack2[2], _ => Attack2[1] } : n < Combo.Length ? Combo[n] : n switch { 6 or 7 => FistBlow, 8 => Flying, 9 => Kicks[3], 10 => Kicks[2], _ => Slam };
        Cancel(); if (s.art == Art.Slam) Cast(null); else if (s.basic) Basic(s); else Attack(s);
    }

    /// <summary>Only for checks: one blow of attack 1 or attack 2, without stacks, and no other blow of hers for a moment.</summary>
    public void Try(bool kicks, int n, Fighter at) { System.Array.Clear(ends, 0, Most); Cancel(); Basic(Blows(kicks)[n], at); next = 1.4f; }

    /// <summary>A chance to strike back makes her smile.</summary>
    public override Mind Feels => CanCounter && move == null && !Stunned ? Mind.Sly : base.Feels;

    protected override void Caught() => next = Mathf.Min(next, .2f);

    /// <summary>A blow of the plain attack: its damage follows the attack of the class (Kit.blow), not the strength of its skills. Against a defence it counts by the damage it was made with, so a class that hits harder or softer does not stun more or less.</summary>
    void Basic(Strike s, Fighter at = null) { s.force = s.damage / 9; Attack(s, at, Kit.blow * Grown); }

    /// <summary>strength: what the damage is multiplied with; 0: as a skill (Might).</summary>
    void Attack(Strike s, Fighter at = null, float strength = 0)
    {
        if (!Has(s.name)) s.name = "hit3";
        idle = 0; ByHand = false;
        var foe = at ? at : Nearest(3.6f);
        target = s.stay && s.art != Art.Bolt ? null : foe;
        if (foe) { var to = Flat(foe.transform.position - transform.position); Face(to); if (!s.stay) s.step = Mathf.Clamp(to.magnitude - Reach(s) - .22f, -.55f, at ? 4.5f : 2.6f); }        // too near: slide back a little
        s.damage *= strength > 0 ? strength : Might;
        if (s.hop > .3f && s.art == Art.None && foe && !s.stay) s.windup = Mathf.Clamp(.36f + .07f * s.step, .45f, .6f);          // the flying knee is seen on its way
        if (s.art is not (Art.Slam or Art.Call)) { s.windup /= Haste; s.hold /= Haste; s.recover /= Haste; s.freeze /= Haste; }
        if (half != Half.None && s.art == Art.None && s.pose is "bite" or "claw" or "maul" or "cone" or "behind") Acts(s.pose, s.windup, foe ? foe.transform.position : transform.position, foe);
        Unrush(); if (!Rush_(s, foe)) Begin(s);
    }
}
