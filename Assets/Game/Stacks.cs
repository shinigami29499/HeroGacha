using System.Collections.Generic;
using UnityEngine;

/// <summary>Attack and defense in stacks (owner, 29 December 2026: "10% per layer . max 10 stack"; Teams/confirmed/stacks.md, Design/STACKS.md). The one place for everything that makes a fighter deal or take more or less damage for a while. One stack of attack: 10 % more damage dealt; one of defense: 10 % less damage taken; a hit always does and keeps at least a tenth, so nobody is made useless or invulnerable; below zero the other way round.
/// Portions of different skills add up. The same skill of the same giver renews its own portion and never piles up. Each portion ends as a whole. Up and down cancel out, and the limits hold for what is left. It counts for hits only: burn, bleed, barriers, speed and critical chance are not touched, nor how hard a blow shakes somebody. The defense of the class is counted first.</summary>
public partial class Fighter
{
    public enum Trait { Attack, Defense, Speed }
    /// <summary>The skills that give stacks.</summary>
    public enum Source { LastEmber, GentleFlame, DefenseBreak, HeavyBroken, Sanctuary, Riposte, DragonBlessing, FollowMyArrow, SlipAway, UnseenStep, TurnedBlade, Howl, FarLight, SteadyShield, Rally, NightStar, OutOfReach, Captain, ShieldWall, Brittle, Sweep, Blind, Order, Heat, StandFast, UnbrokenWall, IronRim, MeasuredCut, HerbScreen, Rampart, Tonic }
    /// <summary>At most so many are left on somebody: attack up and down, defense up and down.</summary>
    public const int AttackMost = 10, AttackLeast = -10, DefenseMost = 10, DefenseLeast = -10, SpeedMost = 10;
    /// <summary>What one stack is worth, percent.</summary>
    public const int StackWorth = 10;
    const float Least = .1f;          // the part of a hit that is left whatever the stacks say

    struct Portion { public Source from; public Fighter by; public Trait of; public int count; public float until, full; }
    readonly List<Portion> portions = new();

    /// <summary>Gives stacks, below zero for less attack or defense. The same skill of the same giver renews what it gave: the new number and the new time count. No stacks: they are taken away. seconds: infinity for what stays as long as its reason does; full: how long it lasted when it began, if that was longer.</summary>
    public void Grant(Source from, Fighter by, Trait of, int count, float seconds, float full = 0)
    {
        int at = -1; for (int i = 0; i < portions.Count; i++) { var p = portions[i]; if (p.from == from && p.of == of && p.by == by) { at = i; break; } }
        if (count == 0 || seconds <= 0 || !Alive) { if (at >= 0) portions.RemoveAt(at); return; }
        var made = new Portion { from = from, by = by, of = of, count = count, until = Time.time + seconds, full = full > 0 ? full : seconds }; if (at >= 0) portions[at] = made; else portions.Add(made);
    }
    /// <summary>One stack more, with a time of its own (Tansy's Spare Tonic; as Rejuvenation): it never renews the stacks of the same kind before it. At most most of them from this giver at once: a new one then replaces the one that would run out first.</summary>
    public void Stack(Source from, Fighter by, Trait of, float seconds, int most)
    {
        if (seconds <= 0 || !Alive) return; int have = 0, first = -1; for (int i = portions.Count - 1; i >= 0; i--) { var p = portions[i]; if (p.until <= Time.time) { portions.RemoveAt(i); continue; } if (p.from == from && p.by == by && p.of == of) { have++; if (first < 0 || p.until < portions[first].until) first = i; } }
        if (have >= most && first >= 0) portions.RemoveAt(first); portions.Add(new Portion { from = from, by = by, of = of, count = 1, until = Time.time + seconds, full = seconds });
    }
    /// <summary>The stacks a skill of this giver has on this one now, below zero for less; 0: none.</summary>
    public int Given(Source from, Fighter by, Trait of) { foreach (var p in portions) if (p.from == from && p.by == by && p.of == of && p.until > Time.time) return p.count; return 0; }
    /// <summary>What follows from the state of this fighter at this moment (Last Ember from the health, Rising Flame from its hits) is written anew before anybody reads the stacks.</summary>
    protected virtual void Standing() { }
    /// <summary>All stacks of this kind together, up less down, inside the limits.</summary>
    int Sum(Trait of)
    {
        if (!Alive) return 0; Standing(); int n = 0; for (int i = portions.Count - 1; i >= 0; i--) { var p = portions[i]; if (p.until <= Time.time) portions.RemoveAt(i); else if (p.of == of) n += p.count; }
        return of == Trait.Attack ? Mathf.Clamp(n, AttackLeast, AttackMost) : of == Trait.Speed ? Mathf.Clamp(n, 0, SpeedMost) : Mathf.Clamp(n, DefenseLeast, DefenseMost);
    }
    public int AttackStacks => Sum(Trait.Attack); public int DefenseStacks => Sum(Trait.Defense); public int SpeedStacks => Sum(Trait.Speed);
    /// <summary>The part of its damage that this one deals now, 1 = all. It counts for the health taken, not for how hard a blow strikes against the defence.</summary>
    public float Dealt => Mathf.Max(Least, 1 + AttackStacks * StackWorth / 100f);
    /// <summary>The passive of the mages (Deep Study): so much more damage with every hit, burn and bleed.</summary>
    public const float StudyEdge = .05f;
    /// <summary>What that passive does to the damage of this attacker; anybody else, or nobody: 1.</summary>
    public static float Study(Fighter by) => by is Hero { Class: Job.Mage } ? 1 + StudyEdge : 1;
    /// <summary>The part of the damage of a hit that the stacks let through.</summary>
    float Taken => Mathf.Max(Least, 1 - DefenseStacks * StackWorth / 100f);

    /// <summary>Seconds that a skill's stacks still last on this one, whoever gave them; 0: none.</summary>
    public float Left(Source from) { float left = 0; if (Alive) foreach (var p in portions) if (p.from == from) left = Mathf.Max(left, p.until - Time.time); return left; }
    /// <summary>The time of what counts now: the portion that lasts longest among those of this sign. Without an end: 0 and 0.</summary>
    (float left, float full) Longest(Trait of, bool up) { float left = 0, full = 0; foreach (var p in portions) if (p.of == of && p.count > 0 == up) { if (float.IsInfinity(p.until)) return (0, 0); if (p.until - Time.time > left) { left = p.until - Time.time; full = p.full; } } return (left, full); }

    /// <summary>Takes off everything below zero. True: there was something.</summary>
    bool Purge() { bool had = false; for (int i = portions.Count - 1; i >= 0; i--) if (portions[i].count < 0) { had |= portions[i].until > Time.time; portions.RemoveAt(i); } return had; }
    /// <summary>Takes off all of them: whoever comes back begins without any.</summary>
    protected void Wipe() => portions.Clear();
}

public partial class Hero
{
    /// <summary>The stacks of Last Ember that this part of the most she can get is worth, in whole stacks.</summary>
    public static int Step(int most, float awake) => Mathf.RoundToInt(most * awake);
    protected override void Standing()
    {
        if (half != Half.None) { Grant(Source.SlipAway, this, Trait.Attack, Form == Form.Sister && Bows && slip <= 0 ? SlipStacks : 0, float.PositiveInfinity); Grant(Source.FarLight, this, Trait.Attack, Form == Form.Bow ? FarStacks : 0, float.PositiveInfinity); }
        if (Starry) Grant(Source.OutOfReach, this, Trait.Attack, Peaceful ? PeaceStacks : 0, float.PositiveInfinity);
        if (Class != Job.Warrior) return; float awake = Ember;
        Grant(Source.LastEmber, this, Trait.Attack, Step(Kit.EmberAttack, awake), float.PositiveInfinity); Grant(Source.LastEmber, this, Trait.Defense, Step(Kit.EmberDefense, awake), float.PositiveInfinity);
    }
}
