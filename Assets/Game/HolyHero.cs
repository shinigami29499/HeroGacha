using System.Collections;
using System.Linq;
using UnityEngine;

/// <summary>What Celeste does in the fight, and what her light does for every hero: the barrier, the white light, the moment in which nobody can hurt her. The rules and numbers stand in Celeste, the pictures in Holy; Hero only calls in here.</summary>
public partial class Hero
{
    Celeste holy; bool Healer => job is Job.Healer or Job.Priest; Celeste Rules => holy ??= new Celeste();
    float haven, unhurt, blest, veil, veiled, beat_; bool vowed; float unused, touched;        // seconds left: behind the petals of Sanctuary, nobody can hurt her, white light; beat_: seconds to the next bit of health from it; vowed: the blow that lands now was stopped by the vow; unused: seconds Sanctuary has been ready and not used; touched: seconds a touch of the player still waits
    /// <summary>Behind the petals of Sanctuary: takes less damage, and no blow pushes this one back or throws it down.</summary>
    public bool Sheltered => haven > 0 && Alive; protected override bool Unmoved => Sheltered || base.Unmoved;
    /// <summary>Third Remedy works in this one: seconds left, and seconds to the next bit of health from it.</summary>
    float steeped, sip; public bool Steeped => steeped > 0 && Alive;
    /// <summary>The end time of each Rejuvenation stack on this hero (Celeste.Rejuv).</summary>
    readonly System.Collections.Generic.List<float> rejuv = new(); public int Rejuvenated => Alive ? rejuv.Count(t => t > Time.time) : 0;
    /// <summary>She has the skills of Tansy, health by the second and Herb Screen, not Third Light and Sanctuary.</summary>
    bool Herbal => Kit.second == Kit.Second.Herbs;
    /// <summary>The white light of Return to Light is on this one.</summary>
    public bool Hallowed => blest > 0 && Alive;
    /// <summary>The barrier of Return to Light: how much damage it still takes, how much it took when it was new, the seconds it still stands, and the part that is left (0..1).</summary>
    public float LightBarrier => Alive && veiled > 0 ? veil : 0; public float LightBarrierFull => Celeste.LightBarrier * maxHealth; public float LightBarrierLeft => LightBarrier > 0 ? veiled : 0; public float LightShare => LightBarrier / LightBarrierFull;
    /// <summary>For the checks: how often each of her skills was used, and what it did.</summary>
    public static int Bolts, BoltsMet, BoltsSpent, BoltsTurned, Thirds, Havens, Vows, Returns, Graces, Brews;
    /// <summary>For the screen: seconds until the vow holds again at line 1 or 2.</summary>
    public float VowWait(int line) => Healer ? Rules.Wait(line, Time.time) : 0;

    static readonly Color Leaf = new(.45f, .82f, .34f), Water = new(.24f, .56f, .95f), Glassy = new(.74f, .88f, 1), Smoke = new(.40f, .36f, .52f); protected override Color Tone => job == Job.Frost ? new Color(.55f, .80f, 1) : job == Job.Mage ? new Color(.62f, .38f, 1) : job == Job.Knight && half == Half.None ? new Color(.62f, .66f, .80f) : Healer ? Leaf : Assassin ? Water : Armed ? Darkly ? Smoke : Glassy : base.Tone;          // Glassy and Smoke: what the weapons of the two sisters are made of (Spirits.cs)
    // Return to Light: hands together, then both open to the sky.
    static readonly Strike Calls_ = new() { name = "hit1", pose = "rebirth", windup = Celeste.Calling, hold = .45f, recover = .4f, stay = true, art = Art.Call };

    /// <summary>Every picture, for every hero, before anything else.</summary>
    void Hallow(float dt)
    {
        Twins_(); Smoulder(dt); Chart(); haven -= dt; unhurt -= dt; blest -= dt; veiled -= dt; holding -= dt; vowed = false; if (!Alive) { haven = blest = steeped = veil = veiled = 0; rejuv.Clear(); fled = -1; return; } Flee_(dt);
        if (blest > 0 && (beat_ -= dt) <= 0) { beat_ += Celeste.Beat; Heal(maxHealth * Celeste.BlessMend * Celeste.Beat * Kit.Of(Job.Healer).healing); }
        if (rejuv.Count > 0) { rejuv.RemoveAll(t => t <= Time.time); steeped = rejuv.Count > 0 ? rejuv.Max() - Time.time : 0; if (rejuv.Count > 0 && (sip -= dt) <= 0) { sip += Celeste.Beat; Heal(Celeste.Rejuv * rejuv.Count * Celeste.Beat * Kit.Of(Job.Healer).healing); } } else steeped = 0;
        if (!Healer) return; unused = Wait <= 0 && Foe.Left > 0 && Arena.Fighting ? unused + dt : 0; Shelter_(); touched -= dt;
    }

    /// <summary>A blow, a shot or lightning comes (then by is the hero itself). A blow by hand at her calls Sanctuary up at once, if it is ready, so that it covers her already. The petals on that side give way and shine, but they stop nothing.</summary>
    public bool Warded(Fighter by)
    {
        if (!Sheltered && !Plain && !Waits && Healer && by is Foe { Far: false } && Calling && Arena.Fighting) Cover(Celeste.Why.Struck, Celeste.Endangered(this));
        if (Sheltered) Holy.Met(this, by.transform.position); return false;
    }

    /// <summary>What a blow, burn or bleed really takes. The barrier of light takes it first; Unbroken Vow stops the rest at its line.</summary>
    protected override float Bear(float loss)
    {
        if (unhurt > 0) { struckBy = null; return 0; }
        loss *= Hardened_;
        if (LightBarrier > 0) { float took = Mathf.Min(veil, loss); veil -= took; loss -= took; if (loss <= 0) { struckBy = null; return 0; } }
        loss = Shared_(loss); if (loss <= 0) { struckBy = null; return 0; }
        Pass_(loss); if (!Healer || !Alive) return loss;
        float left = Rules.Hold(Health, Health - loss, maxHealth, Time.time, out int line); if (line == 0) return loss;
        vowed = true; if (Cleanse()) Holy.Cleansed(this); Holy.Barrier(this, Celeste.VowSafe, true, true); unhurt = Celeste.VowSafe; Safe = true; Stand(Celeste.VowSafe); Vows++; Holy.Vow(this, line); Vowed_(); Texts.Say(this, Texts.Invulnerable, Texts.Event, 3); Celeste.Repel(this, Celeste.VowWide, Celeste.VowPush, Celeste.VowStun); fled = 0; pulsed = 0; Shake(.3f); return Health - left;
    }
    /// <summary>The blow has landed. True if the vow stopped it: then she stands, whatever hit her.</summary>
    // ---- After the vow: away from the enemies, then the pulses.
    float fled = -1, gap; int pulsed;          // seconds since a line held, -1: over; seconds since the last push, or since she is there; how many pushes came
    /// <summary>For the checks: how often she went to a safe place, how many pulses came and how many enemies they pushed.</summary>
    public static int Escapes, Pulses, Pulsed; public bool Flees => fled >= 0;
    void Flee_(float dt)
    {
        if (fled < 0 || casting) return; float before = fled; fled += dt;
        if (before < Celeste.FleeAfter && fled >= Celeste.FleeAfter)
        {
            gap = 0;
            var to = Celeste.Refuge(this); Ghosts.Jump(this, 4, to); Holy.Blink(this, transform.position, to); Place_(new Vector3(to.x, transform.position.y, to.z)); Escapes++;
            Ranked near = null; float least = 99; foreach (var f in All) if (f is Foe { Alive: true } x && Flat(x.transform.position - transform.position).magnitude is var d && d < least) { least = d; near = x; } if (near) Face(near.transform.position - transform.position);
        }
        if (fled < Celeste.FleeAfter) return; gap += dt; if (gap >= Celeste.PulseLate || gap >= Celeste.PulseSoon && Celeste.Pressed(this)) { gap = 0; pulsed++; Pulses++; Pulsed += Celeste.Pulse(this); Holy.Pulse(this, pulsed, Celeste.PulseWide); }
        if (pulsed >= Celeste.Pulses) fled = -1;
    }
    protected override void Spared() => Unbroken();          // the vow makes her firm, so the blow is only a flinch; a stun she already had ends all the same
    bool Unbroken() { if (!vowed) return false; vowed = false; Recover(); return true; }

    // ---------------------------------------------------------------- her walk and her shots (Hero and Ranked ask here)

    // Her blows are slower than the usual ones: she is no fighter.
    static readonly Strike Lob = new() { name = "hit1", windup = .38f, hold = .10f, recover = .37f, stay = true, art = Art.Bolt };
    static readonly Strike Shove = new() { name = "hit3", windup = .34f, hold = .08f, recover = .40f, freeze = .06f, push = 2 };
    // Herb Screen: an arm goes up and sinks slowly.
    static readonly Strike Lift = new() { name = "hit1", pose = "sanctuary", windup = .45f, hold = .30f, recover = .75f, stay = true, art = Art.Call };

    /// <summary>The shot of a plain attack. Hers come in two looks in turn, with the same times (owner: two basic attacks that share their key frame times). The third one is no shot: she raises her hands and calls the light down on an ally.</summary>
    Strike NextShot() { var s = Walking ? Lob : Shoot_; if (Lights) s.pose = "sanctuary"; else if (Healer && (other = !other)) s.pose = "shoot2"; return s; }
    bool other = true;          // so that the first one is the lead straight
    /// <summary>She walks only.</summary>
    public bool Walking => Healer;
    /// <summary>Metres a second on her way.</summary>
    public float Stroll => stride > 0 ? stride : (Gait_ > 0 ? Gait_ : Kit.pace);
    /// <summary>For finding a good place: more room to every enemy, and how far behind the own warriors she likes to be (the usual: 0 and 1.8).</summary>
    public float Room => Walking ? Celeste.Early : 0; public float Lag => Walking ? Celeste.Behind : 1.8f;

    // ---------------------------------------------------------------- her attack

    /// <summary>Every attack of hers that lands lays Weaken on the enemy.</summary>
    protected override void Weakens(Fighter other)
    {
        if (!Healer || Herbal || other is not Foe || !other.Alive) return; if (!other.Weakened) Holy.Weakened(other); other.Weaken(this, Celeste.WeakenTime);
    }

    void Shine(Fighter foe)
    {
        Bolts++; Sound.Play(Cue.CelestiaShot); var s = Missile(1); Counts();
        float flies = Holy.Shoot(Holy.Lantern(this), foe, f => { if (!this || !f || !f.Alive) { BoltsSpent++; return; } BoltsMet++; float was = f.Health; f.Hurt(this, s, f.Drawn + Vector3.up * .72f); if (f.Alive && f.Health >= was) BoltsTurned++; });          // BoltsSpent: the enemy fell while it flew; BoltsTurned: he blocked, stepped aside or could not be hurt
        if (foe is Ranked aim) aim.Aimed(flies, transform.position - aim.transform.position);
    }
    /// <summary>To be called with every plain attack that strikes or shoots, from afar or by hand.</summary>
    void Counts() { if (Healer && !Plain) Rules.Attack(); }
    /// <summary>Her next plain attack is the third. Owner, 28 December 2026: "Third light only heal the ally. Not attack ênmy celstia".</summary>
    bool Lights => Healer && !Plain && Rules.Due;
    /// <summary>The third attack: only a holy beam that comes down on the ally with the least health. It strikes nobody, so it also comes with somebody at her heels.</summary>
    void Gleam()
    {
        Rules.Attack(); Thirds++; if (Herbal) Tonic(); Holy.Glint(this, Holy.Head(this, GetComponent<Animator>().GetBoneTransform(Right ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand)));          // a light on the head of her staff: it is she who calls it
        var first = Celeste.Weakest(this); var second = Herbal ? null : Celeste.Weakest(this, first); if (second == first) second = null;
        foreach (var ally in new[] { first, second }) if (ally) Holy.Third(ally, f => { if (f && f.Alive) { Sound.Play(Cue.CelestiaHeal); var h = (Hero)f; if (Herbal) { h.Rejuvenate(1); return; } h.Heal(f.maxHealth * Celeste.Third * Kit.healing); h.Shell(h.maxHealth * Celeste.ThirdShell, Celeste.ThirdShellTime); Holy.Barrier(h, Celeste.ThirdShellTime, false, true); } });
    }

    /// <summary>Spare Tonic of Tansy (with every third attack): all allies who stand get one stack of the same chance kind, attack, attack speed or defense, with a time of its own. Kinds counts them, for the checks.</summary>
    public readonly int[] Tonics = new int[3];
    void Tonic() { int kind = Random.Range(0, 3); Tonics[kind]++; var of = kind == 0 ? Trait.Attack : kind == 1 ? Trait.Speed : Trait.Defense; foreach (var a in Team.ToArray()) if (a && a.Alive) a.Stack(Source.Tonic, this, of, Celeste.TonicTime, Celeste.TonicMost); }

    /// <summary>Rejuvenation: so many stacks more, each with a time of its own. At the most there are RejuvMost; a new one then replaces the one that would run out first.</summary>
    public void Rejuvenate(int stacks) { if (!Alive) return; rejuv.RemoveAll(t => t <= Time.time); if (rejuv.Count == 0) sip = Celeste.Beat; for (int i = 0; i < stacks; i++) { if (rejuv.Count >= Celeste.RejuvMost) rejuv.Remove(rejuv.Min()); rejuv.Add(Time.time + Celeste.RejuvTime + .01f); } steeped = rejuv.Max() - Time.time; Holy.Bless(this, Celeste.RejuvTime, false); }

    // ---------------------------------------------------------------- Herb Screen, and Sanctuary

    /// <summary>The player touches a skill that does not trigger by itself: it comes at once, or as soon as she can within half a second.</summary>
    public void AskSkill() { if (half != Half.None) { Ask(CallOwn); return; } if (Healer && Alive && Wait <= 0) touched = .5f; }
    /// <summary>She can use it: also while she walks or shoots, not while she is stunned, thrown down or casts her ultimate.</summary>
    bool Calling => Healer && Alive && Wait <= 0 && !Stunned && !Lying && !casting && Can(Kit.Active);
    /// <summary>For the checks: how often it was used for each reason.</summary>
    public static readonly int[] Reasons = new int[5];

    void Shelter_()
    {
        if (!Calling) return; if (touched > 0) { Cover(Celeste.Why.Asked, Celeste.Endangered(this)); return; }
        if (!Plain && !Waits && Foe.Left > 0 && Arena.Fighting && Celeste.Shelter(this, unused, out var ally) is not Celeste.Why.None and var why) Cover(why, ally);
    }
    void Cover(Celeste.Why why, Hero ally)
    {
        Wait = Kit.rest; unused = touched = 0; Havens++; Reasons[(int)why]++; Sound.Play(Cue.CelestiaSanctuary); if (Herbal) foreach (var h in Team) Screen(h, this); else { Guard(this, this); if (ally) Guard(ally, this); if (ally && Celeste.Endangered(this, false, ally) is { } more && Celeste.SanctuaryAllies > 1) Guard(more, this); } if (move == null && !Stunned && roll <= 0 && evade < 0) Attack(Lift);
        static void Screen(Hero h, Hero by) { if (!h || !h.Alive) return; if (h.Cleanse()) Holy.Cleansed(h); h.Grant(Source.HerbScreen, by, Trait.Defense, Celeste.ScreenStacks, Celeste.ScreenTime); h.Rejuvenate(Celeste.ScreenRejuv); Holy.Screen(h); }
        static void Guard(Hero h, Hero by) { if (h.Cleanse()) Holy.Cleansed(h); h.haven = Celeste.SanctuaryTime; h.Grant(Source.Sanctuary, by, Trait.Defense, Celeste.SanctuaryStacks, Celeste.SanctuaryTime); Holy.Sanctuary(h, Celeste.SanctuaryTime); Celeste.Repel(h, Celeste.SanctuaryWide, Celeste.SanctuaryPush, Celeste.SanctuaryStun, true); }
    }

    // ---------------------------------------------------------------- Return to Light

    IEnumerator Beckon()
    {
        if (Herbal) { Brews++; Sound.Play(Cue.CelestiaHeal); foreach (var a in Team.ToArray()) if (a && a.Alive) { if (a.Cleanse()) Holy.Cleansed(a); a.Grant(Source.HerbScreen, this, Trait.Defense, Celeste.ScreenStacks, Celeste.BrewTime); a.Rejuvenate(Celeste.BrewRejuv); a.Shell(a.maxHealth * Celeste.LightBarrier, Celeste.LightBarrierTime); Holy.Barrier(a, Celeste.LightBarrierTime, false, true); Holy.Screen(a); } yield break; }
        if (Celeste.TeamMend > 0) { bool any = false; foreach (var a in Team.ToArray()) { if (!a) continue; if (a.Alive) { any = true; Graces++; if (a.Cleanse()) Holy.Cleansed(a); Holy.Grace(a, Celeste.BlessTime); if (a != this) a.Heal(a.maxHealth * Celeste.TeamMend * Kit.healing); a.Hallowed_(); } else if (a.Standing_ == a && !Holy.Returning(a)) { any = true; Returns++; Holy.Return(a, Celeste.BlessTime, f => { if (f is Hero { Alive: false } x) { x.Rise(Celeste.Back, false); x.unhurt = HolyArt.Done - HolyArt.Stands; x.Safe = true; x.Stand(x.unhurt); x.next = x.unhurt; x.Hallowed_(); } }); } } Sound.Play(Cue.CelestiaReturn); if (!any) Power = 1; yield break; }
        var h = Celeste.Called(this); if (!h) { Power = 1; yield break; }          // nobody is left to cast it on: the mana stays
        if (h.Alive) { Graces++; Sound.Play(Cue.CelestiaHeal); if (h.Cleanse()) Holy.Cleansed(h); Holy.Grace(h, Celeste.BlessTime); h.Heal(h.maxHealth * Celeste.Grace(h.Health / h.maxHealth) * Kit.healing); h.Hallowed_(); yield break; }
        // Until she stands she lies for the game: nobody can hit her, and she does nothing.
        Returns++; Sound.Play(Cue.CelestiaReturn); Holy.Return(h, Celeste.BlessTime, f => { if (f is Hero { Alive: false } x) { x.Rise(Celeste.Back, false); x.unhurt = HolyArt.Done - HolyArt.Stands; x.Safe = true; x.Stand(x.unhurt); x.next = x.unhurt; x.Hallowed_(); } });
    }
    /// <summary>A shield that takes so much damage, for so many seconds. A stronger one that still stands stays.</summary>
    /// <summary>Only for checks: no barrier, so that a blow is measured on the health.</summary>
    public void Unshell() => veil = veiled = 0;
    void Shell(float much, float seconds) { if (LightBarrier > much) return; veil = much; veiled = seconds; }
    void Hallowed_() { blest = Celeste.BlessTime; beat_ = Celeste.Beat; veil = LightBarrierFull; veiled = Celeste.LightBarrierTime; Holy.Barrier(this, Celeste.LightBarrierTime, false, true); }

    /// <summary>Only for checks: both lines of the vow are ready again.</summary>
    public void Renew() { holy = null; fled = -1; }
    /// <summary>Only for checks: casts one of her skills now, whatever the rules for using it say.</summary>
    public void Pray(bool ultimate) { if (ultimate) StartCoroutine(Beckon()); else Cover(Celeste.Why.None, Celeste.Endangered(this)); }
    /// <summary>Only for checks: Sanctuary is ready, and has been for so many seconds.</summary>
    public void Refresh(float since = 0) { Wait = 0; unused = since; touched = 0; }
}
