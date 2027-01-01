using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>What the body of Evamor is now. None: every other hero. Sister: both stand. Wolf: Mor alone. Spear, Bow: Eva alone, the angel in one of her two roles.</summary>
public enum Form { None, Sister, Wolf, Spear, Bow }

/// <summary>Evamor, one hero with two bodies (Design/EVAMOR.md has the owner's words and how they are built). While both stand: Mor, the white one, fights by hand like an assassin, Eva, the black one, shoots the bow like a ranger (owner's new art, 1 January 2027; before that it was the other way round). The first two skills belong to the weapon, the ultimates and the true forms to the sister. They share damage and healing, and each has mana and an ultimate of her own. When one falls, the other takes her true form with full health (HeroForms.cs); when the fallen one is raised, both are sisters again. The hero is down only when both are.
/// All numbers of the two sisters stand here, those of the true forms in HeroForms.cs. What is no blow is told to pictures and sounds by Acts.</summary>
public partial class Hero
{
    public enum Half { None, Eva, Mor }
    /// <summary>The one switch for Evamor: her two bodies (Resources/Eva and Mor, made by Setup.Sisters), and with them her page, the draws and her place in the team (Amounts.Evamor).</summary>
    public static bool OwnBodies = true;
    /// <summary>Which of the two this is. Set before she wakes (Arena).</summary>
    public Half half; public Hero Twin { get; private set; }
    public Form Form { get; private set; }
    /// <summary>Both sisters stand.</summary>
    public bool Joined => Form == Form.Sister && Alive && Twin && Twin.Alive;
    /// <summary>The one of the two who still stands: whom the card of the hero shows. Everybody else is herself.</summary>
    public Hero Standing_ => half != Half.None && !Alive && Twin && Twin.Alive ? Twin : this;

    /// <summary>Which of the two fights by hand, and which one shoots. Everything that belongs to a weapon asks this and never the name.</summary>
    public bool Cutter => half == Half.Mor; public bool Bows => half == Half.Eva;
    /// <summary>She is black and made of smoke now: Eva as a sister, Mor as the wolf. White and light: Mor as a sister, Eva as the angel.</summary>
    public bool Darkly => half == Half.Eva ? !Angelic : Form == Form.Wolf;

    // ---- the numbers. Seconds, metres, parts of 1; stacks are percent.
    public const float BondPart = .20f, BondLeech = .08f, BondShare = .30f;          // Shared Breath: the part of the damage the other one takes as well; life steal of both; the part of healing the other one gets as well
    public const int MarkEvery = 4, MarkStacks = 2; public const float MarkTime = 5;          // Follow My Arrow: so many shots, then one that marks; less defense
    public const float SlipRest = 8, SlipFar = 4, SlipHaste = .30f, SlipTime = 3; public const int SlipStacks = 2;          // Slip Away: once in so many seconds; the way at most; attack speed after it; more attack while it is ready
    public const float CallFar = 8, CallWide = Sizes.Medium, CallStun = Defence.Held, CallStays = .75f;          // Call Her Down; so long the angel stands there after the blow, before Eva is herself again
    
    public const float ParryChance = .20f, ParryStun = Defence.Held, ParryTime = 4; public const int ParryStacks = 2;          // Turned Blade
    public const float VeilHold = 3, VeilWide = Sizes.Large, VeilTime = 5, VeilSlow = .40f; public const int VeilVolleys = 3;          // Black Veil: the enemy is held; the smoke
    const float HopSpeed = 16, Beside = .95f, Pressed_ = 2.2f, ArrowFlies = .40f, VolleyDraw = .20f, VolleyFlies = .35f, CallDraw = .35f, VolleyEach = .55f, Rises = .55f, Slams_ = .25f;          // metres a second of her own dashes; so far from an enemy they end; so near somebody is on the one who shoots; seconds of the flights, between two volleys, of the way up and of the way down
    static readonly Strike
        Behind_ = new() { name = "hit2", pose = "behind", windup = .18f, hold = .16f, recover = .24f, damage = 12, freeze = .16f, push = 3, heavy = true, single = true, sure = true, weight = 2, far = 2.2f },
        Volley_ = new() { name = "black veil", great = true, damage = 16, freeze = .06f, push = 1, weight = 1 },
        CallBlow = new() { name = "call her down", great = true, damage = 30, freeze = .14f, push = 5, heavy = true, weight = 3 };
    // Calls that only look: nothing of them strikes by itself.
    void Signs__(string pose, float windup, float hold, float recover, Vector3 at) { var s = Points_; s.pose = pose; s.windup = windup; s.hold = hold; s.recover = recover; Attack(s); if (Flat(at - transform.position).magnitude > .1f) Face(at - transform.position); }
    static readonly Strike Points_ = new() { name = "hit1", windup = .35f, hold = .12f, recover = .25f, stay = true, art = Art.Call };

    /// <summary>For the checks: how often who was left alone, how often they came together again, and each skill.</summary>
    public static int EvaLeft, MorLeft, Joins, Marks_, Slips, Vanishes, Turns, Veils, Falls_; public static float Passes_, Shares_;
    /// <summary>A sister has changed her form: who, from, to.</summary>
    public static event Action<Hero, Form, Form> Formed;
    /// <summary>One sister was hurt or healed, and so much of it went to the other one: from, to, health.</summary>
    public static event Action<Hero, Hero, float> Passed, Shared;
    /// <summary>One of the two begins a move that pictures and sounds want to know: read Act and what stands beside it.</summary>
    public static event Action<Hero> Acted;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Deaf_() { Formed = null; Passed = Shared = null; Acted = null; }

    /// <summary>The move (Design/EVAMOR.md, "Names of the moves"); seconds from its beginning until the blow falls or the dash arrives; when it began; the place and the enemy it is about.</summary>
    public string Act { get; private set; } public float ActFor { get; private set; } public float ActedAt { get; private set; } = -9; public Vector3 ActAt { get; private set; } public Fighter ActOn { get; private set; }
    void Acts(string name, float seconds, Vector3 at, Fighter on = null) { Act = name; ActFor = seconds; ActedAt = Time.time; ActAt = Flat(at); ActOn = on; Acted?.Invoke(this); }
    /// <summary>For so long Eva is the angel only for one blow, called by Mor: the form of the rules stays Sister.</summary>
    public bool Borrowed { get; private set; }

    /// <summary>These two are one hero.</summary>
    public static void Pair(Hero eva, Hero mor) { eva.Twin = mor; mor.Twin = eva; eva.Form = mor.Form = Form.Sister; }

    // ---------------------------------------------------------------- one falls, one comes back

    float Share => Health / maxHealth; float resumed = -1;          // resumed: the round began again and one of them was down already: so much health she had then
    void Wear_(Form form, Kit kit, float share)
    {
        var old = Form; Form = form; Kit = kit; maxHealth = kit.health * Grown; Health = maxHealth * Mathf.Clamp01(share); chosen = null; look_ = 0; Borrowed = false; if (old == form) return; asked = sent = false; Formed?.Invoke(this, old, form);          // what the player asked of the old form is over
    }
    /// <summary>Everything she was about to do is over; what comes now is a scene of its own, and nothing can hurt her in it. The coroutine of an older scene sees the new number and ends.</summary>
    int Scene_() { Recover(); Unrush(); Halt(); hop = -1; hopped = null; evade = ward = guard = pierce = -1; roll = 0; chain = Over; answering = asked = false; casting = Safe = true; return ++scene; }
    int scene; bool On_(int number) => number == scene && Alive && casting;
    void Over_(int number) { if (number == scene) casting = false; }

    /// <summary>Every picture, first of all: has the other one fallen, or come back?</summary>
    void Twins_()
    {
        if (half == Half.None || !Twin) return; if (!Alive) { hop = -1; Borrowed = wasDash = false; gone = 0; return; }
        if (Form == Form.Sister && !Twin.Alive)
        {
            bool again = resumed >= 0; float life = again ? resumed : 1; Power = Mathf.Max(Power, Twin.Power); if (half == Half.Eva) EvaLeft++; else MorLeft++;
            Scene_(); Wear_(half == Half.Eva ? Form.Spear : Form.Wolf, half == Half.Eva ? Kit.Spear : Kit.Wolf, life); if (!again) { Texts.Say(this, Texts.Invulnerable, Texts.Event, 3); Voice.Call(this, Voice.Kind.Enter, true); } Changes_(again);
        }
        else if (Form != Form.Sister && Twin.Alive)
        {
            // Both have the share of the one who has more: what one of them had left to give is parted between two bodies.
            float share = Mathf.Max(Share, Twin.Share); Together_(share); Twin.Together_(share); Joins++; Voice.Call(this, Voice.Kind.Back);
        }
        resumed = -1; float dt = Time.deltaTime; if (wasDash && !Dashing) Stepped_(); if (Dashing && !wasDash && Form == Form.Sister && Goal) Acts("dash", Flat(Goal.transform.position - transform.position).magnitude / Pace.Dash, Goal.transform.position, Goal); wasDash = Dashing;
        gone = Mathf.MoveTowards(gone, Unseen ? .8f : 0, dt * 8); if (Form != Form.Sister) Alone_(dt); else if (Bows) { slip -= dt; if (slip <= 0 && !Plain && !Waits && !casting && !Stunned && !Hopping && Arena.Fighting && Cornered_()) Slip_(); }
    }
    bool wasDash;
    void Together_(float share) { scene++; casting = false; Wait = 0; Wear_(Form.Sister, half == Half.Eva ? Kit.EvaPair : Kit.MorPair, share); }
    /// <summary>Both were down: whoever raises one of them raises both.</summary>
    void Both_(float share) { if (half != Half.None && Twin && !Twin.Alive) { Together_(share); Twin.Together_(0); Twin.Rise(share, false); } }

    // ---------------------------------------------------------------- Shared Breath

    Fighter struckBy;          // who strikes this one at this moment
    /// <summary>A blow has taken this much from one sister: the other one loses a part of it as well. It never brings her down and is not passed back.</summary>
    void Pass_(float loss)
    {
        var by = struckBy; struckBy = null; if (loss <= 0 || !by || by == this || !Joined || Twin.Untouched) return; float part = Mathf.Min(loss, Health) * BondPart; Twin.Spend(part); Passes_ += part; Passed?.Invoke(this, Twin, part);
    }
    /// <summary>So much healing or stolen life has come to one sister: the other one gets a part of it as well, also when the first one is whole.</summary>
    void Share_(float much) { if (!Joined || much <= 0) return; float had = Twin.Health; Twin.Mend_(much * BondShare); if (Twin.Health - had is > 0 and var got) { Shares_ += got; Shared?.Invoke(this, Twin, got); } }

    // ---------------------------------------------------------------- her own dashes

    float hop = -1, hopFor; Vector3 hopFrom; Func<Vector3> hopTo; bool hopHid; Action hopped;          // hop: seconds since it began, -1: none; hid: nobody sees her and nothing can hurt her; hopped: what comes when she is there
    public bool Hopping => hop >= 0 && Alive;
    /// <summary>To this place, wherever it is when she arrives.</summary>
    void Hop_(Func<Vector3> to, float seconds, bool hid, Action then) { Recover(); Unrush(); Halt(); evade = ward = pierce = -1; roll = 0; chain = Over; hop = 0; hopFor = seconds; hopFrom = Flat(transform.position); hopTo = to; hopHid = hid; hopped = then; Safe = hid || casting; Head(to() - hopFrom); Fx.Dust(transform.position, (hopFrom - to()).normalized * 1.8f, 8); }
    static float HopTime(float far) => Mathf.Clamp(far / HopSpeed, .12f, .5f);
    /// <summary>Beside this enemy, on the side she comes from; or behind it.</summary>
    Vector3 At_(Fighter foe, bool behind)
    {
        var mid = Flat(foe.transform.position); if (behind) { var off = Flat(transform.position) - mid; if (off.magnitude < .05f) off = -Aim; float a = Mathf.Atan2(off.z, off.x) + Round(foe, off); return Court_(mid + new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * Beside); }
        var way = Flat(hop >= 0 ? hopFrom : transform.position) - mid; return Court_(mid + (way.magnitude > .05f ? way.normalized : -Aim) * Beside);
    }
    static Vector3 Court_(Vector3 p) => new(Mathf.Clamp(p.x, -Edge + .3f, Edge - .3f), 0, Mathf.Clamp(p.z, Front_ + .2f, Back - .2f));
    /// <summary>One picture of it. False: there is none.</summary>
    bool Hops_(float dt)
    {
        if (hop < 0) return false; if (Stunned && !hopHid) { hop = -1; hopped = null; return false; } if (dt <= 0) return true;
        hop += dt; float u = Mathf.Clamp01(hop / hopFor); Safe = hopHid || casting; var go = Flat(Vector3.Lerp(hopFrom, hopTo(), Mathf.SmoothStep(0, 1, u)) - transform.position) / dt; if (go.sqrMagnitude > .01f) Head(go); Play("run", .04f); Tick(go); if (u < 1) return true;
        hop = -1; Safe = casting; bool hid = hopHid; var then = hopped; hopped = null; if (hid) Stepped_(); then?.Invoke(); return true;
    }

    /// <summary>Nobody sees her: in every dash of the one who fights by hand, on the way out of the one who shoots, in the smoke of the wolf, and while the angel changes to the bow.</summary>
    public override bool Unseen => half != Half.None && Alive && (Form == Form.Sister && Cutter && Dashing || Hopping && hopHid || misty);
    /// <summary>Nobody can choose her as a target: unseen, or the angel with the bow while another hero of the team stands.</summary>
    public override bool Untargeted => Unseen || Form == Form.Bow && Team.Exists(h => h && h != this && h.Alive);

    // ---------------------------------------------------------------- Mor, by hand

    float hurry, hurryEnd = -9; float Hurry => Time.time < hurryEnd ? 1 + hurry : 1;          // faster blows for some seconds, after Slip Away
    /// <summary>A dash of hers is over; the checks count them.</summary>
    void Stepped_() { if (Form != Form.Sister || !Cutter || !Alive) return; Vanishes++; }

    bool Turns_ => Form == Form.Sister && Cutter;
    /// <summary>Turned Blade: the blow is turned aside, she comes out behind whoever struck.</summary>
    void Turn_(Fighter by)
    {
        Turns++; Texts.Say(this, Texts.Parry, Texts.Event); Acts("parry", 0, by.transform.position, by); Frame.Spirit?.Meet(by.Drawn + Vector3.up * .8f); by.Grant(Source.TurnedBlade, this, Trait.Defense, -ParryStacks, ParryTime); by.Stagger(Vector3.zero, ParryStun);
        var to = At_(by, true); var off = to - Flat(by.transform.position); Hop_(() => by ? Court_(Flat(by.transform.position) + off) : to, .22f, true, () => { if (!by || !by.Alive) return; chosen = by; look_ = 1; answering = aimed = true; Safe = true; Attack(Behind_, by); });
    }
    /// <summary>Eva has marked this enemy: Mor shakes off everything that holds her and dashes there.</summary>
    void Follow_(Ranked foe)
    {
        if (!Alive || casting || Hopping || answering || !foe || !foe.Alive) return; Cleanse(); Recover(); evade = ward = -1; answering = false; Unrush(); if (Waits) drill = 0; float far = Flat(foe.transform.position - transform.position).magnitude; if (far < Pressed_) { chosen = foe; look_ = 1; return; }
        Acts("dash", HopTime(far), At_(foe, false), foe); Hop_(() => foe ? At_(foe, false) : Flat(transform.position), HopTime(far), true, () => { if (!foe || !foe.Alive) return; chosen = foe; look_ = 1; next = 0; });
    }

    /// <summary>The enemy with the most others around it, and how many stand there with it.</summary>
    static Foe Thickest_(Vector3 from, float reach, float wide, out int many)
    {
        Foe best = null; many = 0; float least = 0; foreach (var c in All) if (c is Foe { Alive: true, Safe: false } x && Mathf.Abs(x.transform.position.x) <= Edge && Flat(x.transform.position - from).magnitude is var far && far < reach) { int n = 0; foreach (var f in All) if (f is Foe { Alive: true } && Flat(f.transform.position - x.transform.position).magnitude < wide) n++; if (n > many || n == many && far < least) { best = x; many = n; least = far; } }
        return best;
    }

    static readonly List<(Vector3 at, float until)> smokes = new();
    /// <summary>In the black smoke of Black Veil: slower, and neither evade nor block.</summary>
    public static bool Veiled(Fighter f) { for (int i = smokes.Count - 1; i >= 0; i--) if (Time.time >= smokes[i].until) smokes.RemoveAt(i); else if (Flat(f.transform.position - smokes[i].at).magnitude < VeilWide) return true; return false; }

    /// <summary>Black Veil, Eva's: Mor dashes in and holds the enemy, and Eva shoots the volleys there.</summary>
    IEnumerator Veils_()
    {
        int me = Scene_(); var mor = Twin; var from = mor.transform.position; Ranked foe = Prize ? Prize : told && Foe.Crusher ? Foe.Crusher : Thickest_(from, 99, VeilWide, out _); if (!foe) { Power = 1; Over_(me); yield break; }
        Veils++; int hers = mor.Scene_(); float run = HopTime(Flat(foe.transform.position - from).magnitude); mor.Acts("doom", run, foe.transform.position, foe); bool there = false; mor.Hop_(() => foe ? mor.At_(foe, false) : Flat(mor.transform.position), run, true, () => there = true); while (On_(me) && mor.On_(hers) && !there) yield return null;
        if (!there || !foe || !foe.Alive) { if (!foe || !foe.Alive) foe = mor.Alive ? Thickest_(mor.transform.position, 6, VeilWide, out _) : null; if (!foe || !On_(me) || !mor.On_(hers)) { mor.Over_(hers); Over_(me); yield break; } }
        foe.Stand(VeilHold); mor.chosen = foe; mor.look_ = 1; mor.Over_(hers); mor.Sign(EvamorMoves.Dooms, .7f, true); StartCoroutine(Volleys_(me, Flat(foe.transform.position)));
    }
    IEnumerator Volleys_(int me, Vector3 at)
    {
        for (int i = 1; i <= VeilVolleys && On_(me); i++)
        {
            Signs__("volley" + i, VolleyDraw, .06f, .14f, at); Acts("volley" + i, VolleyDraw + VolleyFlies, at); StartCoroutine(Lands_(i, at, VolleyDraw + VolleyFlies)); yield return new WaitForSeconds(VolleyEach);
        }
        Over_(me);
    }
    /// <summary>A volley that was shot lands, whatever has become of her since.</summary>
    IEnumerator Lands_(int number, Vector3 at, float after)
    {
        yield return new WaitForSeconds(after); if (number == 1) { smokes.Add((at, Time.time + VeilTime)); Own_(Areas.Last(Areas.Kind.Attack, Areas.Sign.Smoke, at, VeilWide, VeilTime)); yield break; }
        FollowCam.Kick(.12f); Sweeps_(at, VeilWide, Volley_, 0);
    }
    /// <summary>Everybody on this place is hit; throws: metres a second they are thrown off with, stunned.</summary>
    int Sweeps_(Vector3 at, float wide, Strike blow, float throws)
    {
        int n = 0; var s = Strong(blow); foreach (var f in All.ToArray()) if (f is Foe { Alive: true } && Flat(f.transform.position - at) is var off && off.magnitude < wide) { n++; f.Hurt(this, s, f.Drawn + Vector3.up * .6f); if (throws > 0 && f.Alive) f.Stagger((off.magnitude > .05f ? off.normalized : Aim) * throws, Defence.Held); }
        return n;
    }

    // ---------------------------------------------------------------- Eva, with the bow

    int arrows; float slip;          // arrows: shots since the last one that marked; slip: seconds until she can dash away again
    /// <summary>Seconds until Slip Away is ready.</summary>
    public float SlipWait => Bows && Form == Form.Sister ? Mathf.Max(0, slip) : 0;
    /// <summary>How many seconds that takes; 0: she has no such dash.</summary>
    public float SlipRests => Bows && Form == Form.Sister ? SlipRest : 0;
    /// <summary>Somebody who fights by hand is on her.</summary>
    bool Cornered_() { if (Close) return true; foreach (var f in All) if (f is Foe { Alive: true, Far: false, Stunned: false } r && r.Against == this && Flat(r.transform.position - transform.position).magnitude < Pressed_) return true; return false; }
    void Slip_()
    {
        slip = SlipRest; Slips++; var to = Celeste.Refuge(this, 1.5f, SlipFar); float t = HopTime(Flat(to - transform.position).magnitude) + .06f; Acts("away", t, to); Breakaway(); Hop_(() => to, t, true, () => { hurry = SlipHaste; hurryEnd = Time.time + SlipTime; next = Mathf.Min(next, .1f); });
    }
    /// <summary>For the playground: the way out now.</summary>
    public void AskSlip() { if (Form == Form.Sister && Bows && Alive && !casting) Slip_(); }

    /// <summary>True: this shot of hers marks.</summary>
    bool Marking_() { if (Form != Form.Sister || !Bows || ++arrows <= MarkEvery) return false; arrows = 0; return true; }
    void Mark_(Fighter foe) { Marks_++; foe.Grant(Source.FollowMyArrow, this, Trait.Defense, -MarkStacks, MarkTime); if (Joined && foe is Ranked r) Twin.Follow_(r); }

    /// <summary>Call Her Down, Mor's: she points at a place, Eva's dark arrow marks it, and Eva comes down there as the angel.</summary>
    IEnumerator CallsDown_()
    {
        int me = Scene_(); Falls_++; var eva = Twin; int hers = eva.Scene_(); Vector3 at = sending ? goal : told && Foe.Crusher is { } c && Flat(c.transform.position - transform.position).magnitude < CallFar + CallWide - .5f ? transform.position + Vector3.ClampMagnitude(Flat(c.transform.position - transform.position), CallFar) : Thickest_(transform.position, CallFar, CallWide, out _) is { } t ? t.transform.position : transform.position + Aim * 3; at = Flat(at);
        if (Flat(at - transform.position).magnitude > .1f) Face(at - transform.position); Sign(EvamorMoves.Pierces, SignTime, true); eva.StartCoroutine(eva.Marks__(hers, at)); yield return new WaitForSeconds(CallDraw + .3f); Over_(me);
    }
    /// <summary>The dark arrow of the call, and she flies after it.</summary>
    IEnumerator Marks__(int me, Vector3 at)
    {
        Signs__("dark", CallDraw, .12f, .25f, at); Acts("dark", CallDraw + ArrowFlies, at); Own_(Areas.Show(Areas.Kind.Attack, Areas.Sign.Smoke, at, CallWide, CallDraw + ArrowFlies + Slams_)); yield return new WaitForSeconds(CallDraw); if (!On_(me)) yield break;
        Recover(); Borrowed = true; StartCoroutine(Descends_(me, at, CallBlow, CallWide, 5, ArrowFlies));
    }
    /// <summary>The angel rises, and comes down on that place.</summary>
    IEnumerator Descends_(int me, Vector3 at, Strike blow, float wide, float throws, float rises)
    {
        Acts("leap", rises, at); for (float t = 0; t < rises && On_(me); t += Time.deltaTime) yield return null; if (!On_(me)) yield break;
        var to = Court_(at); Ghosts.Jump(this, 4, to); Place_(to + Vector3.up * .02f); Signs__("slam", Slams_, .20f, .30f, to); Acts("slam", Slams_, to); for (float t = 0; t < Slams_ && On_(me); t += Time.deltaTime) yield return null; if (!On_(me)) yield break;
        Crater.Dig(to, .85f, 0); FollowCam.Kick(.3f); Sweeps_(to, wide, blow, throws); yield return new WaitForSeconds(Borrowed ? CallStays : .3f); if (number_(me) && Borrowed) { Borrowed = false; Voice.Call(this, Voice.Kind.Angel, true); } Over_(me);
        bool number_(int n) => n == scene;
    }

    // ---------------------------------------------------------------- the ultimates of every form

    /// <summary>What the player can call, as a number: her ultimate, 0, or the skill with a waiting time of a true form of Evamor, which costs no mana. Nothing: none of them.</summary>
    public const int CallGreat = 0, CallOwn = -1; const int Nothing = -2;
    public Skill GreatOf(int n) => n == CallOwn ? Kit.Active : Kit.Ultimate;
    int asks;          // which one the player wants
    /// <summary>The ultimate: full mana. The skill of a true form: its waiting time is over. And there is somebody it can be used on.</summary>
    public bool ReadyFor(int n) => n == CallOwn ? Form > Form.Sister && Alive && Wait <= 0 && Foe.Left > 0 && Can(Kit.Active) : n == CallGreat && Ready && (Form switch { Form.Sister => !casting && Twin && !Twin.casting && Foe.Left > 0, Form.Wolf => Bleeds_(), _ => true });
    /// <summary>The player wants this one now.</summary>
    public void Ask(int n) { if (!ReadyFor(n)) return; asks = n; asked = true; sent = false; }

    IEnumerator Great_() => Form switch { Form.Sister => half == Half.Eva ? Veils_() : CallsDown_(), Form.Wolf => Hunts_(), _ => Shelters_() };
    Voice.Kind Says_ => Form == Form.Sister ? half == Half.Eva ? Voice.Kind.Veil : Voice.Kind.Call : Voice.Kind.Ultimate;
    /// <summary>The skill of a true form begins. No mana, no picture of an ultimate over the whole screen, no line of hers.</summary>
    void Uses_() { told = asked; sending = asked && sent; asked = sent = false; Wait = Kit.rest; StartCoroutine(Form switch { Form.Wolf => Howls_(), Form.Spear => Rallies_(), _ => Stars_() }); }
    /// <summary>Is the skill of a true form worth it now? It comes by itself like the skill of every hero, so two enemies are enough, or the last one.</summary>
    bool Helps_()
    {
        static bool Some(int many) => many > 0 && many >= Mathf.Min(2, Foe.Left);
        switch (Form)
        {
            case Form.Wolf: return Some(Celeste.Near(this, HowlWide));
            case Form.Spear: var h = Neediest_(); return h.InCombat && (h.Share < RallyHurt || Celeste.Near(h, RallyWide) >= Crowded);
            default: var on = Thickest_(transform.position, StarFar, StarWide, out int many); return on && (on.Giant || Some(many));
        }
    }
    /// <summary>AUTO: is the ultimate worth it now?</summary>
    bool Pays_()
    {
        if (!Arena.Fighting) return false; if (Saved.AtOnce) return true; static bool Many(Foe f, int many) => f && (many >= Crowded || f.Giant);
        return Form switch
        {
            Form.Sister => Many(half == Half.Eva ? Thickest_(transform.position, 99, VeilWide, out int a) : Thickest_(transform.position, CallFar, CallWide, out a), a),
            Form.Wolf => Strikes_() >= HuntWell,
            _ => Endangered_()
        };
    }
}
