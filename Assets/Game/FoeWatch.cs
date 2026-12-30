using System.Collections.Generic;
using UnityEngine;

/// <summary>The Bright Guard of Argenmere (Design/ENEMIES.md; their story: Design/story/ENEMIES.md): Mirror Shield, Lake Spear and Silver Captain, people in armour, a squad that fights as one. Shields stand side by side in front, spears strike over them, the captain stands behind and makes all of them stronger. The line holds as long as he stands and two shields are left; then each one fights for itself like any other enemy. Which round brings a squad: Arena.</summary>
public partial class Foe
{
    public enum Watch { None, Guard, Spear, Captain, Bow, Mage, Extra }
    public Watch post;
    /// <summary>Squads come, in the endless fight and in the chapters that name a round for them. False: only for checks that compare with the fight without them.</summary>
    public static bool Watches = true;

    /// <summary>The soldiers of the golden kingdom (Design/ENEMIES.md) take turns with the silver ones. False: only checks bring them.</summary>
    public static bool Golds = true;
    /// <summary>Which squads of the endless fight are golden: 1 the second, fourth and so on; a check may put 0, then the first.</summary>
    public static int GoldTurn = 1;
    /// <summary>One of the golden kingdom. They fight by the same line, and with more discipline: all spears strike together on the captain's sign, a torn wall closes sooner, and when the captain falls they go on, harder and with less care for themselves.</summary>
    public bool Golden => kind != null && kind.StartsWith("gold");
    public const float VolleyEvery = 2.7f, VolleyAt = .5f, TornGold = 1;          // seconds from one sign to the next, from the sign to the spears; seconds a torn golden wall stays open
    public const int WallGold = 4, OrderDefense = 3;          // defense of a golden wall and of a golden captain's bonus
    public const int ZealAttack = 4, ZealDefense = -3;          // golden soldiers whose captain has fallen, for the rest of the fight
    static float Since => Time.time - marchedAt; static int beat;          // seconds since the line began to march; how many signs the spears have had
    /// <summary>In this picture the spears strike: the golden captain gave the sign, and nobody has dazed him or brought him down.</summary>
    static bool volley;

    /// <summary>First round with a squad, and one every so many rounds after it; how many come early and later on.</summary>
    public const int WatchFrom = 4, WatchEvery = 5, WatchFew = 8, WatchAll = 10;
    const float Beside = .95f, Behind = 1.05f, Last = 2.3f, Aside = 1.35f, Rear = .9f, Pace_ = 1.5f, Halt_ = 1.4f;          // metres from shield to shield, from the shields to the spears and to the captain, from the captain to those at his sides; metres a second the line walks; metres before the nearest hero where it stands
    public const float WallWide = 1.6f, Torn = 2, BonusWide = 6, SpearFar = 2.6f;          // so near two shields make a wall; seconds a torn wall stays open; metres the captain's bonus reaches and a spear strikes
    public const int WallStacks = 3, BonusAttack = 3, BonusDefense = 2, LostAttack = -3, LostDefense = -3;          // the last two: for the rest of the fight, once the captain has fallen
    public const float SpearNear = 1.2f, SpearWeak = .5f;          // so near a hero takes only this part of a spear's damage

    /// <summary>What number i of a squad of so many is: half of them shields, the last one the captain, the others spears; in a large one the three who fight from afar stand before the captain, for two shields and a spear less (FoeAfar.cs).</summary>
    public static Watch PostOf(int i, int many) => i >= many ? Watch.None : i == many - 1 ? Watch.Captain : Fars && many >= WatchAll ? i >= many - 4 ? i == many - 4 ? Watch.Bow : i == many - 3 ? Watch.Mage : Watch.Extra : i < many / 2 - 2 ? Watch.Guard : Watch.Spear : i < many / 2 ? Watch.Guard : Watch.Spear;
    /// <summary>The body that belongs to it.</summary>
    public static string Dress(Watch w, bool gold = false) => w switch { Watch.Guard => gold ? "goldguard" : "soldier", Watch.Spear => gold ? "goldspear" : "spearman", Watch.Bow => gold ? "goldbow" : "crossbow", Watch.Mage => gold ? "goldmage" : "alchemist", Watch.Extra => gold ? "goldcaster" : "silverbow", _ => gold ? "goldcaptain" : "captain" };
    /// <summary>What a body is by its kind.</summary>
    public static Watch RankOf(string kind) => kind switch { "soldier" or "goldguard" => Watch.Guard, "spearman" or "goldspear" => Watch.Spear, "captain" or "goldcaptain" => Watch.Captain, "crossbow" or "goldbow" => Watch.Bow, "alchemist" or "goldmage" => Watch.Mage, "silverbow" or "goldcaster" => Watch.Extra, _ => Watch.None };
    public static float Worth(Watch w) => w switch { Watch.Guard => .8f, Watch.Spear => .5f, Watch.Captain => 1.1f, Watch.Bow or Watch.Extra => .5f, Watch.Mage => .6f, _ => 1 };
    /// <summary>The class whose footwork and defence it has.</summary>
    public static Job Trade(Watch w) => w switch { Watch.Guard => Job.Knight, Watch.Bow or Watch.Mage or Watch.Extra => Job.Ranger, _ => Job.Warrior };
    /// <summary>Where number i of a squad of so many stands in the playground, before the fight moves the line.</summary>
    public static Vector3 Parade(int i, int many) { int half = Fars && many >= WatchAll ? many / 2 - 2 : many / 2, long_ = Fars && many >= WatchAll ? many - half - 4 : many - half - 1; return PostOf(i, many) switch { Watch.Guard => new(1.5f, 0, .3f + (i - (half - 1) / 2f) * Beside), Watch.Spear => new(1.5f + Behind, 0, .3f + (i - half - (long_ - 1) / 2f) * Beside * 1.1f), Watch.Bow => new(1.5f + Last, 0, .3f + Aside), Watch.Extra => new(1.5f + Last + Rear, 0, .3f), Watch.Mage => new(1.5f + Last, 0, .3f - Aside), _ => new(1.5f + Last, 0, .3f) }; }
    static float Hits(Watch w) => w switch { Watch.Guard => .6f, Watch.Spear => 1.3f, Watch.Captain => 1.2f, _ => 1 };

    // The line, worked out once a picture: its middle, the side the heroes are on, and who stands in it, in the order of their depth.
    static readonly List<Foe> shields = new(), spears = new(); static Foe captain; static float line; static bool marching; static int lineAt = -1;
    /// <summary>The squad fights as one now.</summary>
    public static bool Marching { get { March_(); return marching; } }
    /// <summary>Stands in the line of a squad that fights as one.</summary>
    public bool InLine => post != Watch.None && Marching;
    static void March_()
    {
        if (lineAt == Time.frameCount) return; lineAt = Time.frameCount; bool was = marching; shields.Clear(); spears.Clear(); captain = null;
        foreach (var f in All) if (f is Foe { Alive: true } o) { if (o.post == Watch.Guard) shields.Add(o); else if (o.post == Watch.Spear) spears.Add(o); else if (o.post == Watch.Captain) captain = o; }
        marching = captain && shields.Count > 1 && Arena.Fighting; if (!marching) return;
        shields.Sort(deep); spears.Sort(deep); float near = 1e9f, middle = 0; foreach (var o in shields) middle += o.transform.position.x / shields.Count; if (!was) { line = middle; marchedAt = Time.time; beat = -1; } int now = Mathf.FloorToInt((Since - VolleyAt) / VolleyEvery); volley = captain.Golden && now > beat && !captain.Stunned && !captain.Lying; beat = now;
        foreach (var h in Hero.Team) if (h.Alive && h.transform.position.x < line + .5f) near = Mathf.Min(near, line - h.transform.position.x);          // the line looks to the heroes' side; whoever has got behind it is for the captain and the spears
        if (near > 1e8f) near = 0; line = Mathf.Clamp(line - Mathf.Clamp(near - Halt_, -1, 1) * Pace_ * Time.deltaTime, -Edge + 3, Edge - 3);
    }
    static readonly System.Comparison<Foe> deep = (a, b) => a.transform.position.z.CompareTo(b.transform.position.z);

    float open_;          // seconds the wall stays torn at this shield
    Vector3 Slot()
    {
        float Row(List<Foe> of, float gap) => .3f + (of.IndexOf(this) - (of.Count - 1) / 2f) * gap;
        return post switch { Watch.Guard => new(line, 0, Row(shields, Beside)), Watch.Spear => new(line + Behind, 0, Row(spears, Beside * 1.1f)), Watch.Bow => new(line + Last, 0, .3f + Aside), Watch.Mage => new(line + Last, 0, .3f - Aside), Watch.Extra => new(line + Last + Rear, 0, .3f), _ => new(line + Last, 0, .3f) };
    }

    /// <summary>One picture of a soldier in the line. False: it fights like any other enemy.</summary>
    bool Drill_()
    {
        if (post == Watch.None) return false; float dt = Time.deltaTime; March_(); open_ -= dt;
        if (post == Watch.Captain) foreach (var f in All) if (f is Foe { Alive: true } o && o.post != Watch.None && Flat(o.transform.position - transform.position).magnitude < BonusWide) { o.Grant(Source.Captain, this, Trait.Attack, BonusAttack, .3f); o.Grant(Source.Captain, this, Trait.Defense, Golden ? OrderDefense : BonusDefense, .3f); }
        if (post == Watch.Guard) Wall_();
        if (!marching || Stunned) return false;
        var to = Slot() - Flat(transform.position); Hero hero = null; float far = 1e9f; foreach (var h in Hero.Team) if (h.Alive) { float d = Flat(h.transform.position - transform.position).magnitude; if (d < far) { far = d; hero = h; } } if (!hero) return false;
        prey = hero; locked = outer = false; var walk = move == null && !Firm ? Vector3.ClampMagnitude(to * 4, to.magnitude > 1.5f ? March : 2.2f) : Vector3.zero; bool runs = walk.magnitude > 2.4f; var way = Flat(hero.transform.position - transform.position);
        if (move == null) { if (runs) Head(walk); else Face(Reloading ? Vector3.right : far < SpearFar + 1 ? way : Vector3.left); } if (!Tick(walk)) return true; wait -= dt;
        if (Afar_) { if (to.magnitude < 1.2f && Shoots_()) return true; Play(runs ? "run" : "idle", .15f); return true; }
        if (Golden && post == Watch.Spear) { if (volley && move == null && to.magnitude < 1 && far < SpearFar + .3f) { Thrust_(hero, far); return true; } Play(runs ? "run" : "idle", .15f); return true; }          // together, on the sign
        if (wait <= 0 && move == null && to.magnitude < 1 && far < (post == Watch.Spear ? SpearFar + .3f : 2.1f)) { wait = Random.Range(.8f, 1.7f); Thrust_(hero, far); return true; }
        Play(runs ? "run" : "idle", .15f); return true;
    }

    /// <summary>Shield beside shield: each one is harder to hurt. Whoever is dazed or knocked off its feet tears the wall, for its neighbours too; a light stun or a push only takes itself out of it.</summary>
    void Wall_()
    {
        if (marching && (Stunned || Flat(Slot() - transform.position).magnitude > 1.2f)) { open_ = Mathf.Max(open_, .1f); if (Dizzy || Lying) foreach (var o in shields) if (o != this && Next(o)) o.open_ = Golden ? TornGold : Torn; }
        bool beside = false; if (marching && open_ <= 0) foreach (var o in shields) beside |= o != this && o.open_ <= 0 && Next(o);
        Grant(Source.ShieldWall, this, Trait.Defense, beside ? Golden ? WallGold : WallStacks : 0, .3f);
    }
    bool Next(Foe o) => Flat(o.transform.position - transform.position).magnitude < WallWide;

    /// <summary>A blow out of the line: hardly a step, and with the spear over the shield in front.</summary>
    void Thrust_(Hero hero, float far)
    {
        Fx.Warn(Drawn + Vector3.up * 1.4f); target = hero; var s = Blows[0]; s.damage = Normal * Hits(post); s.force = s.damage; bool spear = post == Watch.Spear;
        if (spear) { s.far = SpearFar - .1f; s.single = true; s.windup = .62f; if (far < SpearNear) s.damage *= SpearWeak; }
        s.step = Mathf.Clamp(far - Reach(s) - .22f, 0, .35f); Begin(s);
    }

    /// <summary>The captain has fallen. The golden ones fight on for what they believe in. The silver ones do not know what to do for a moment, and without him they strike weaker and stand less firm until the end.</summary>
    void Leaderless()
    {
        if (post != Watch.Captain) return;
        foreach (var f in All) if (f is Foe { Alive: true } o && o != this && o.post != Watch.None)
        {
            if (o.Golden) { o.Grant(Source.Captain, this, Trait.Attack, ZealAttack, 999); o.Grant(Source.Captain, this, Trait.Defense, ZealDefense, 999); continue; }
            o.Grant(Source.Captain, this, Trait.Attack, LostAttack, 999); o.Grant(Source.Captain, this, Trait.Defense, LostDefense, 999);
            if (Flat(o.transform.position - transform.position).magnitude < BonusWide) o.Stagger(Vector3.zero, Defence.Held);
        }
    }
}
