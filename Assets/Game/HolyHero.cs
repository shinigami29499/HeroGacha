using System.Collections;
using UnityEngine;

/// <summary>What Celeste does in the fight, and what her light does for every hero: the barrier, the white light, the moment in which nobody can hurt her. The rules and numbers stand in Celeste, the pictures in Holy; Hero only calls in here.</summary>
public partial class Hero
{
    Celeste holy; bool Healer => job == Job.Healer; Celeste Rules => holy ??= new Celeste();
    float haven, unhurt, blest, beat_; bool vowed; float unused, touched;        // seconds left: behind the petals of Sanctuary, nobody can hurt her, white light; beat_: seconds to the next bit of health from it; vowed: the blow that lands now was stopped by the vow; unused: seconds Sanctuary has been ready and not used; touched: seconds a touch of the player still waits
    /// <summary>Behind the petals of Sanctuary: no blow and no shot reaches this one.</summary>
    public bool Sheltered => haven > 0 && Alive;
    /// <summary>For the picture of the dome: seconds until its time is over.</summary>
    public float DomeLeft => Guarding ? DomeTime - guard : 0;
    /// <summary>The white light of Return to Light is on this one.</summary>
    public bool Hallowed => blest > 0 && Alive;
    /// <summary>For the checks: how often each of her skills was used, and what it did.</summary>
    public static int Bolts, Thirds, Havens, Vows, Returns, Graces;
    /// <summary>For the screen: seconds until the vow holds again at line 1 or 2.</summary>
    public float VowWait(int line) => Healer ? Rules.Wait(line, Time.time) : 0;

    static readonly Color Gold = new(1, .78f, .36f); protected override Color Tone => Healer ? Gold : base.Tone;
    // The arm that lifts the lantern for Sanctuary. Only a gesture: the petals stand already.
    static readonly Strike Lift = new() { name = "hit1", pose = "cast", windup = .20f, hold = .16f, recover = .22f, stay = true, art = Art.Call };

    /// <summary>Every picture, for every hero, before anything else.</summary>
    void Hallow(float dt)
    {
        Smoulder(dt); Chart(); haven -= dt; unhurt -= dt; blest -= dt; vowed = false; if (!Alive) { haven = blest = 0; return; }
        if (haven > 0) foreach (var f in All) if (f is Foe && f.Alive && !f.Stunned && !f.Safe && Flat(f.transform.position - transform.position) is var d && d.sqrMagnitude < Celeste.SanctuaryTouch * Celeste.SanctuaryTouch) Off(f, d);
        if (blest > 0 && (beat_ -= dt) <= 0) { beat_ += Celeste.Beat; Heal(maxHealth * Celeste.BlessMend * Celeste.Beat); }
        if (!Healer) return; unused = Wait <= 0 && Foe.Left > 0 && Arena.Fighting ? unused + dt : 0; Shelter_(); touched -= dt;
    }
    void Off(Fighter f, Vector3 d) { f.Stagger((d.sqrMagnitude > .0001f ? d.normalized : Aim) * Celeste.SanctuaryPush, Celeste.SanctuaryStun); if (f is Foe foe) foe.Unlock(this); Holy.Met(this, f.transform.position); }

    /// <summary>A blow, a shot or lightning comes (then by is the hero itself). The petals stop it; whoever struck by hand is thrown off. A blow by hand at her calls Sanctuary up at once, if it is ready.</summary>
    public bool Warded(Fighter by)
    {
        if (!Sheltered && !Plain && Healer && by is Foe { Far: false } && Calling && Arena.Fighting) Cover(Celeste.Why.Struck, Celeste.Endangered(this));
        if (!Sheltered) return false; Texts.Say(this, Texts.Block, Texts.Event); Holy.Met(this, by.transform.position); var d = Flat(by.transform.position - transform.position);
        if (by != this && !by.Safe && d.magnitude < Celeste.SanctuaryWide + .6f) Off(by, d); return true;
    }

    /// <summary>What a blow, burn or poison really takes. Unbroken Vow stops it at its line.</summary>
    protected override float Bear(float loss)
    {
        if (unhurt > 0) return 0; if (!Healer || !Alive) return loss;
        float left = Rules.Hold(Health, Health - loss, maxHealth, Time.time, out int line); if (line == 0) return loss;
        vowed = true; unhurt = Celeste.VowSafe; Safe = true; Stand(Celeste.VowSafe); Vows++; Holy.Vow(this, line); Vowed_(); Texts.Say(this, Texts.Invulnerable, Texts.Event, 3); Celeste.Repel(this, Celeste.VowWide, Celeste.VowPush, Celeste.VowStun); Shake(.3f); return Health - left;
    }
    /// <summary>The blow has landed. True if the vow stopped it: then she stands, whatever hit her.</summary>
    protected override void Spared() => Unbroken();          // the vow makes her firm, so the blow is only a flinch; a stun she already had ends all the same
    bool Unbroken() { if (!vowed) return false; vowed = false; Recover(); return true; }

    // ---------------------------------------------------------------- her attack

    void Shine(Fighter foe)
    {
        Bolts++; var s = Strong(new Strike { damage = Kit.shot, freeze = .05f, push = 1.6f, weight = 0, kind = Texts.Kind.Holy });
        Holy.Shoot(Holy.Lantern(this), foe, f => { if (this && f && f.Alive) f.Hurt(this, s, f.Drawn + Vector3.up * .72f); }); Gleam();
    }
    /// <summary>To be called with every plain attack, from afar or by hand: each third one sends a small light to the ally with the least health.</summary>
    void Gleam()
    {
        if (!Healer || Plain || !Rules.Attack()) return; Thirds++;
        Holy.Third(Holy.Lantern(this), Celeste.Weakest(this), f => { if (f && f.Alive) ((Hero)f).Heal(f.maxHealth * Celeste.Third); });
    }

    // ---------------------------------------------------------------- Sanctuary

    /// <summary>The player touches a skill that does not trigger by itself: it comes at once, or as soon as she can within half a second.</summary>
    public void AskSkill() { if (Healer && Alive && Wait <= 0) touched = .5f; }
    /// <summary>She can use it: also while she walks or shoots, not while she is stunned, thrown down or casts her ultimate.</summary>
    bool Calling => Healer && Alive && Wait <= 0 && !Stunned && !Lying && !casting && Can(Kit.Active);
    /// <summary>For the checks: why it was used last, and how often for each reason.</summary>
    public static Celeste.Why Whence; public static readonly int[] Reasons = new int[5];

    void Shelter_()
    {
        if (!Calling) return; if (touched > 0) { Cover(Celeste.Why.Asked, Celeste.Endangered(this)); return; }
        if (!Plain && Foe.Left > 0 && Arena.Fighting && Celeste.Shelter(this, unused, out var ally) is not Celeste.Why.None and var why) Cover(why, ally);
    }
    void Cover(Celeste.Why why, Hero ally)
    {
        Wait = Kit.rest; unused = touched = 0; Havens++; Whence = why; Reasons[(int)why]++; Guard(this); if (ally) Guard(ally); if (move == null && !Stunned && roll <= 0 && evade < 0) Attack(Lift);
        static void Guard(Hero h) { h.haven = Celeste.SanctuaryTime; Holy.Sanctuary(h, Celeste.SanctuaryTime); Celeste.Repel(h, Celeste.SanctuaryWide, Celeste.SanctuaryPush, Celeste.SanctuaryStun, true); }
    }

    // ---------------------------------------------------------------- Return to Light

    IEnumerator Beckon()
    {
        var h = Celeste.Called(this); if (!h) { Power = 1; yield break; }          // nobody is left to cast it on: the mana stays
        if (h.Alive) { Graces++; Holy.Grace(h, Celeste.BlessTime); h.Heal(h.maxHealth * Celeste.Mend); h.Hallowed_(); yield break; }
        // Until she stands she lies for the game: nobody can hit her, and she does nothing.
        Returns++; Holy.Return(h, Celeste.BlessTime, f => { if (f is Hero { Alive: false } x) { x.Rise(Celeste.Back, false); x.unhurt = HolyArt.Done - HolyArt.Stands; x.Safe = true; x.Stand(x.unhurt); x.next = x.unhurt; x.Hallowed_(); } });
    }
    void Hallowed_() { blest = Celeste.BlessTime; beat_ = Celeste.Beat; }

    /// <summary>Only for checks: both lines of the vow are ready again.</summary>
    public void Renew() => holy = null;
    /// <summary>Only for checks: casts one of her skills now, whatever the rules for using it say.</summary>
    public void Pray(bool ultimate) { if (ultimate) StartCoroutine(Beckon()); else Cover(Celeste.Why.None, Celeste.Endangered(this)); }
    /// <summary>Only for checks: Sanctuary is ready, and has been for so many seconds.</summary>
    public void Refresh(float since = 0) { Wait = 0; unused = since; touched = 0; }
}
