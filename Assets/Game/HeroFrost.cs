using System.Collections;
using System.Linq;
using UnityEngine;

/// <summary>The second warrior (Teams/confirmed/frost-warrior.md, Design/FROST.md): two axes of ice, each on its own chain. She has the row, the walk, the targets and the class passive of every warrior. Her own: hits chill, enough chill freezes, frozen enemies break. Her skill drags the ones farthest away to her, her ultimate draws everybody around her in and freezes them.
/// Her blows still carry recorded moves made for fists, until Motion gives them poses of her own. Every moment that needs a pose or an effect is one named call of Acts.</summary>
public partial class Hero
{
    public const int FrostHit = 1; public const float BrittleMore = .30f, IceShell = .10f, IceShellTime = 4;          // stacks of chill of a basic hit; more damage against a frozen enemy; the barrier when an enemy freezes, part of her full health, and its seconds
    public const float ShardWide = 2.5f; public const int ShardChill = 2;          // an enemy that falls while it is chilled or frozen breaks: metres, stacks
    public const float HaulFar = 6, HaulNear = 1.3f, HaulRest = 10; public const int HaulMost = 2, HaulChill = 2;          // the skill: metres the axes fly; so far from her the hooked ones end; seconds; one enemy for each axe; stacks
    public const float RingWide = 4, RingDraws = .9f; public const int RingTurns = 4, RingChill = 1;          // the ultimate: metres; how far each turn draws everybody in; turns; stacks of each
    const float HaulFlies = .35f, HaulDrags = .45f, HaulPays = 2.6f, HaulPulls = 1.25f, RingBegins = .30f, RingEach = .34f, RingFalls = .50f, RingEnds = .45f, ShardAfter = .12f;          // seconds of the pictures; from so many metres on somebody is worth the skill; so much harder she pulls than the way asks for, because the blow before it and other bodies on the way take a part

    static readonly Strike
        Vault = new() { basic = true, name = "hit3", far = .90f, windup = .36f, hold = .2f, recover = .34f, damage = 14, freeze = .13f, push = 5, step = 2.4f, follow = 1.5f, flow = true, hop = .34f, weight = 1 },          // her dash into a lock and the end of a longer run: as strong as Lin's knee
        Hook_ = new() { name = "haul", damage = 18, freeze = .08f, push = 0, weight = 1 },
        Whirl_ = new() { name = "frost ring", great = true, damage = 9, freeze = .04f, push = 0, weight = 1 }, Crash_ = new() { name = "frost ring", great = true, damage = 40, freeze = .16f, push = 1, weight = 3 },
        Shard_ = new() { name = "ice shards", damage = 16, freeze = .06f, push = 1, weight = 1 };

    /// <summary>Isveig wears her own body with the two axes (Assets/Isveig, Setup.Frost). Off until the Model lead has built the one with the closed top; until then she borrows Lin's. Whether players get her is another switch: Amounts.Frost.</summary>
    public static bool FrostBody = false;
    /// <summary>The second warrior.</summary>
    bool Icy => job == Job.Frost;
    /// <summary>For the checks: skills, enemies they dragged, ultimates, enemies that broke.</summary>
    public static int Hauls, Hauled, FrostRings, Shards;

    protected override int Cools_(Fighter foe, in Strike s) => Icy && s.basic ? FrostHit : 0;
    /// <summary>Somebody froze because of her.</summary>
    internal void Iced() { if (Icy && Alive) { Shell(maxHealth * IceShell, IceShellTime); Holy.Barrier(this, IceShellTime, false); } }
    /// <summary>What a blow of hers does to somebody who stands in her ice.</summary>
    Strike Brittle(Strike s, Fighter at) { if (!at.Frozen) return s; if (s.force <= 0) s.force = s.damage / Normal; s.damage *= 1 + BrittleMore; return s; }
    /// <summary>One she hit has fallen. The shards come a moment later, so that a row of falling enemies is seen one after the other.</summary>
    IEnumerator Breaks_(Vector3 at)
    {
        Shards++; Acts("shards", ShardAfter, at); yield return new WaitForSeconds(ShardAfter);
        foreach (var f in All.ToArray()) if (f is Foe { Alive: true, Safe: false } && Flat(f.transform.position - at).magnitude < ShardWide) { f.Hurt(this, Strong(Shard_), f.Drawn + Vector3.up * .6f); f.Chill(this, ShardChill); }
    }

    // ---------------------------------------------------------------- the skill

    /// <summary>Whom the axes would hook: whoever fights from afar first, then the farthest.</summary>
    Foe[] Hooks_() => All.OfType<Foe>().Where(f => f.Alive && !f.Safe && !f.Firm && Mathf.Abs(f.transform.position.x) <= Edge && Flat(f.transform.position - transform.position).magnitude < HaulFar).OrderBy(f => f.Far ? 0 : 1).ThenByDescending(f => Flat(f.transform.position - transform.position).magnitude).Take(HaulMost).ToArray();
    /// <summary>It comes by itself, like the skill of every hero: when somebody stands away from her whom she can fetch.</summary>
    bool Fetches_() { foreach (var f in Hooks_()) if (Flat(f.transform.position - transform.position).magnitude > HaulPays) return true; return false; }
    /// <summary>For the playground: the skill now.</summary>
    public void AskHaul() { if (Icy && Alive && !casting && !Stunned) StartCoroutine(Hauls_()); }

    IEnumerator Hauls_()
    {
        int me = Scene_(); Wait = Kit.rest; Hauls++; var on = Hooks_(); if (on.Length > 0) Face(on[0].transform.position - transform.position); Acts("haul", HaulFlies, on.Length > 0 ? on[0].transform.position : transform.position, on.Length > 0 ? on[0] : null);
        yield return new WaitForSeconds(HaulFlies); if (!On_(me)) yield break; var here = Flat(transform.position);
        foreach (var f in on)
        {
            if (!f || !f.Alive || f.Safe) continue; f.Hurt(this, Strong(Hook_), f.Drawn + Vector3.up * .7f); if (!f || !f.Alive) continue;
            f.Chill(this, HaulChill); var way = here - Flat(f.transform.position); float far = way.magnitude - HaulNear; if (far > .1f && f.React(Reaction.Pull, way.normalized * (far * HaulPulls))) Hauled++;
        }
        Acts("hauled", HaulDrags, transform.position, on.Length > 0 ? on[0] : null); yield return new WaitForSeconds(HaulDrags); Over_(me);
    }

    // ---------------------------------------------------------------- the ultimate

    IEnumerator Rings_()
    {
        int me = Scene_(); FrostRings++; Acts("ring", RingBegins, transform.position); Areas.Show(Areas.Kind.Attack, Areas.Sign.None, transform.position, RingWide, RingBegins + RingTurns * RingEach + RingFalls); yield return new WaitForSeconds(RingBegins);
        for (int i = 0; i < RingTurns && On_(me); i++)
        {
            Acts("turn", RingEach, transform.position); var here = Flat(transform.position);
            foreach (var f in All.ToArray()) if (f is Foe { Alive: true, Safe: false } && here - Flat(f.transform.position) is var way && way.magnitude < RingWide) { f.Hurt(this, Strong(Whirl_), f.Drawn + Vector3.up * .6f); if (!f.Alive) continue; f.Chill(this, RingChill); if (way.magnitude > HaulNear) f.React(Reaction.Pull, way.normalized * Mathf.Min(RingDraws, way.magnitude - HaulNear)); }
            yield return new WaitForSeconds(RingEach);
        }
        if (!On_(me)) yield break; Acts("crash", RingFalls, transform.position); yield return new WaitForSeconds(RingFalls); if (!On_(me)) yield break;
        var mid = Flat(transform.position); FollowCam.Kick(.35f); Crater.Dig(mid, .6f, 0);
        foreach (var f in All.ToArray()) if (f is Foe { Alive: true, Safe: false } && Flat(f.transform.position - mid).magnitude < RingWide) { f.Hurt(this, Strong(Crash_), f.Drawn + Vector3.up * .6f); f.Freeze(this, true); }
        yield return new WaitForSeconds(RingEnds); Over_(me);
    }
}
