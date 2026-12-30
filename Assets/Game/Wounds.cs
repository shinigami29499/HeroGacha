using UnityEngine;

/// <summary>Three effects for any fighter, hero or enemy, that came with Lielle (rules: Teams/confirmed/lielle.md). Bleed: health a second for each stack; a new stack starts the time of all of them again; never critical, no defense stops it. Silence: no skill and no ultimate; basic attacks and movement go on. Defense break: stacks of less defense (Stacks.cs). A cleanse takes off all three (Fighter.Cleanse).</summary>
public partial class Fighter
{
    public const int BleedMost = 5;          // stacks at most, whoever they are from
    public const float BleedHurts = 4, BleedLasts = 5, SilenceLasts = 2, BreakLasts = 4; public const int BreakStacks = 3;          // health a second of one stack, before anything makes the attacker stronger; seconds; stacks of less defense

    int cuts; float bleeding, wound; Fighter cutter; float silentUntil;          // cuts: stacks; bleeding: seconds left; wound: health a second of one stack; cutter: who made the last one

    public int BleedStacks => Alive && bleeding > 0 ? cuts : 0;
    public float BleedTime => BleedStacks > 0 ? bleeding : 0;
    public float SilenceLeft => Alive ? Mathf.Max(0, silentUntil - Time.time) : 0; public bool Silenced => SilenceLeft > 0;
    public bool Broken => Left(Source.DefenseBreak) > 0;

    /// <summary>Health a second that one stack of this one's bleed takes at this moment.</summary>
    protected virtual float Gash => BleedHurts;
    /// <summary>More stacks. The stronger wound counts for all of them.</summary>
    public void Bleed(Fighter by, int stacks)
    {
        if (!Alive || !by || stacks <= 0) return; if (BleedStacks == 0) { cuts = 0; wound = 0; }
        cuts = Mathf.Min(BleedMost, cuts + stacks); bleeding = BleedLasts; wound = Mathf.Max(wound, by.Gash); cutter = by;
    }
    /// <summary>Takes the bleed off. Gives back how many stacks it had.</summary>
    public int Drain() { int had = BleedStacks; cuts = 0; bleeding = 0; return had; }
    /// <summary>It starts again; it never adds up and never gets shorter.</summary>
    public void Silence(float seconds = SilenceLasts) { if (!Alive || seconds <= 0) return; if (!Silenced) Texts.Say(this, Texts.Silence, Texts.Event); silentUntil = Mathf.Max(silentUntil, Time.time + seconds); }
    /// <summary>The defense break: the same attacker renews it. No word over the head, the sign with its number tells it.</summary>
    public void Break(Fighter by, float seconds = BreakLasts) { if (!Alive || seconds <= 0) return; Grant(Source.DefenseBreak, by, Trait.Defense, -BreakStacks, seconds); }

    /// <summary>What a blow that landed leaves behind.</summary>
    void Wounded(Fighter by, in Strike s, Vector3 point) { if (!Alive) return; if (s.bleed + by.Cuts(this, s) is > 0 and var more) Bleed(by, more); if (by is Hero h) { Chill(h, h.Cools_(this, s)); if (s.basic) h.Attacked(this, s); } Silence(s.silence); Break(by, s.rend); }
    /// <summary>Stacks of bleed that this blow of the attacker gives besides its own (Strike.bleed).</summary>
    protected virtual int Cuts(Fighter foe, in Strike s) => 0;
    /// <summary>The same for stacks of chill.</summary>
    protected virtual int Cools_(Fighter foe, in Strike s) => 0;
    /// <summary>A blow is going to land on somebody: what the attacker makes of it before it is known whether it is critical.</summary>
    protected virtual Strike Whet(Strike s, Fighter at) => s;
    /// <summary>A blow of this one has landed, critical or not.</summary>
    protected virtual void Lucked(bool critical) { }

    void Drips()
    {
        if (!Alive) { cuts = 0; bleeding = 0; return; } if (BleedStacks == 0) return; float dt = Mathf.Min(bleeding, Time.deltaTime); bleeding -= dt; Wither(cutter, cuts * wound * dt, Texts.Kind.Bleed);
    }
}
