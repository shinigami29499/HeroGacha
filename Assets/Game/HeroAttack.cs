using UnityEngine;

/// <summary>What the basic attack of a hero does besides its damage (owner, 30 December 2026: "Rewrk 1 passive of all hero. Make it a normal attack desc which add some effect"). One skill of each hero is tagged "Attack" and tells it; Design/ATTACKS.md has the list.
/// Most of it is asked here, once for every basic hit that lands. Elsewhere: the third bite of the wolf (HeroLielle.cs, Cutter), Third Light (HolyHero.cs), the arrow of light of the angel (HeroForms.cs) and the stars of the mage (HeroNight.cs).</summary>
public partial class Hero
{
    public const int BlazeStacks = 2; public const float BlazeWide = Sizes.Small;          // Lin: burn stacks of the last blow of her chain, and metres around the one it lands on
    public const float FrostWide = Sizes.Small; public const int FrostSpread = 1;          // Isveig: the same for chill
    public const float GuardShell = .05f, GuardShellTime = 3;          // Amarante: the barrier of the last blow of her chain, part of her full health, and seconds
    public const int OpenMost = 3; public const float OpenTime = 4;          // Eva as a sister: defense stacks down, one for each hit, at most; seconds
    public const int QuellMost = 3; public const float QuellTime = 4;          // Mor as a sister: the same for attack
    public const int SweepStacks = 2; public const float SweepTime = 4;          // the angel with the spear: attack stacks down of the wide blow

    static readonly Strike Wave_ = new() { name = "hit2", damage = 6, freeze = .04f, push = 1, weight = 1 };
    /// <summary>For the checks: how often the last blow of a chain did more.</summary>
    public static int Blazes, Frosts, Waves, Bulwarks;

    internal void Attacked(Fighter foe, in Strike s)
    {
        if (Cutter && Form == Form.Sister) Lower_(foe, Source.UnseenStep, Trait.Defense, OpenMost, OpenTime);
        else if (Bows && Form == Form.Sister) Lower_(foe, Source.FollowMyArrow, Trait.Attack, QuellMost, QuellTime);
        else if (s.pose == "cone" && Form == Form.Spear) foe.Grant(Source.Sweep, this, Trait.Attack, -SweepStacks, SweepTime);
        if (Wandering && foe.Given(Source.MeasuredCut, this, Trait.Defense) is < 0 and var held) foe.Grant(Source.MeasuredCut, this, Trait.Defense, held, MeasureTime);          // every hit of hers renews them
        if (s.pose == "shoulder" && foe.Alive) foe.Startle(Flat(foe.transform.position - transform.position).normalized * s.push);
        if (half != Half.None || !s.Last) return;
        var at = Flat(foe.transform.position);
        if (job == Job.Warrior) { Blazes++; Fx.Boom(foe.Drawn + Vector3.up * .5f, .6f); foreach (var f in All.ToArray()) if (f is Foe { Alive: true, Safe: false } && Flat(f.transform.position - at).magnitude < BlazeWide) f.Sear(this, BlazeStacks); }
        else if (Icy) { Frosts++; foreach (var f in All.ToArray()) if (f is Foe { Alive: true, Safe: false } && Flat(f.transform.position - at).magnitude < FrostWide) f.Chill(this, FrostSpread); }
        else if (Assassin && foe.Alive)          // the one she strikes and nobody else; no water, no broken ground (owner, 31 December: "fix normal attack cause splash + cradle")
        {
            Waves++; var wave = Wave_; wave.damage *= Kit.blow * Grown; wave.force = Wave_.damage / 9; foe.Hurt(this, wave, foe.Drawn + Vector3.up * .7f);
        }
        else if (Captain) Rampart_(foe);
        else if (Sworn) { Rims++; foe.Grant(Source.IronRim, this, Trait.Attack, -RimStacks, RimTime); if (foe.Alive) foe.Startle(Vector3.zero); }
        else if (Wandering) { Measures++; Lower_(foe, Source.MeasuredCut, Trait.Defense, MeasureMost, MeasureTime); }
        else if (Bladed) { Bulwarks++; Shell(maxHealth * GuardShell, GuardShellTime); Holy.Barrier(this, GuardShellTime, false, from: this); }
    }
    /// <summary>One stack less on this enemy for every hit, up to so many; each hit renews them all.</summary>
    void Lower_(Fighter foe, Source from, Trait of, int most, float seconds) => foe.Grant(from, this, of, -Mathf.Min(most, 1 - foe.Given(from, this, of)), seconds);
}
