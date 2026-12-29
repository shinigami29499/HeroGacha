using System.Collections.Generic;
using UnityEngine;

/// <summary>Blessings (Design/BLESSINGS.md): after each round of a story fight that is not the last, three are offered and one is taken; it holds until that fight ends. The fight waits for the choice, but never for long: then the suggested one is taken by itself.
/// Only the rules and numbers stand here; the three plates are drawn by HudBoons.cs.</summary>
public static class Boons
{
    public enum Kind { Might, Ward, Mend, Surge, Haste }
    public const int Kinds = 5, Offers = 3;
    public const float MendShare = .30f, RiseShare = .3f;                        // at once: health of the whole team; health of a fallen one who stands up
    public const float SurgeNow = .20f, SurgeCharge = .2f, HasteMore = .08f;     // ultimates: filled at once and faster from then on; speed of attacks
    const float Waits = 12, Sure = 4;                                            // seconds until the suggested one is taken: by hand, and under AUTO

    /// <summary>The enemies grow too: so much more health and damage for every blessing the team holds, so that a chapter stays about as hard as without them.</summary>
    public static float FoeMore = .06f;

    static readonly List<(int round, Kind kind)> taken = new();
    static int run = -1, after;

    /// <summary>What is offered now; empty when nothing is to be chosen.</summary>
    public static readonly List<Kind> Offer = new();
    /// <summary>The one of Offer that is taken if nobody taps.</summary>
    public static int Suggested { get; private set; }
    /// <summary>Seconds until then, and how long that was at the start.</summary>
    public static float Left { get; private set; }
    public static float Whole { get; private set; }
    /// <summary>Goes up with every offer, so that the screen knows when to draw anew.</summary>
    public static int Stamp { get; private set; }
    public static bool Waiting => Offer.Count > 0;
    /// <summary>How many of this kind the team holds in this fight.</summary>
    public static int Of(Kind kind) { if (Playground.On) return 0; int n = 0; foreach (var t in taken) if (t.kind == kind) n++; return n; }

    // Might and Ward are one stack of attack and of defense each (Stacks.cs, the owner's one rule for more and less damage): the signs show them and their limits hold.
    public static float Haste => taken.Count == 0 ? 1 : 1 + HasteMore * Of(Kind.Haste);
    public static float Charge => taken.Count == 0 ? 1 : 1 + SurgeCharge * Of(Kind.Surge);
    public static float Foes => 1 + FoeMore * taken.Count;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Fresh() { taken.Clear(); Offer.Clear(); run = -1; }

    /// <summary>A field is built. number: the story run it belongs to, -1 none. again: the round that begins anew from the pause menu, 0 none; what was taken after it is given back.</summary>
    public static void Begin(int number, int again)
    {
        Offer.Clear(); if (Playground.On) return;          // a look into the playground keeps what the story fight holds
        if (number != run || number < 0) taken.Clear(); else if (again > 0) taken.RemoveAll(t => t.round >= again); run = number;
    }

    /// <summary>A round is won and another one comes: three blessings are offered, unless the player has switched them off.</summary>
    public static void Ask(int round)
    {
        Offer.Clear(); if (!Saved.Blessings || Hero.Team.Count == 0 || Hero.Beaten) return;
        bool fallen = false; foreach (var h in Hero.Team) fallen |= h && !h.Alive;
        var pool = new List<Kind> { Kind.Might, Kind.Ward, Kind.Surge, Kind.Haste }; bool hurt = fallen || Arena.TeamHealth < .8f; if (hurt) pool.Add(Kind.Mend);
        while (Offer.Count < Offers) { var k = pool[Random.Range(0, pool.Count)]; pool.Remove(k); Offer.Add(k); }
        // A team in trouble is always offered the healing, and it is suggested.
        bool trouble = fallen || Arena.TeamHealth < .5f; if (trouble && !Offer.Contains(Kind.Mend)) Offer[Offers - 1] = Kind.Mend;
        Suggested = trouble ? Offer.IndexOf(Kind.Mend) : 0; after = round; Left = Whole = Hero.Auto ? Sure : Waits; Stamp++;
    }

    /// <summary>Nothing is to be chosen any more.</summary>
    public static void Drop() => Offer.Clear();

    /// <summary>Every picture while the fight waits. A menu over it stops the time.</summary>
    public static void Step(float dt)
    {
        if (!Waiting || Fx.Paused || Hero.Beaten) return; if (Hero.Auto) Left = Mathf.Min(Left, Sure); if ((Left -= dt) <= 0) Take(Suggested);
    }

    /// <summary>The player takes this one of the offer.</summary>
    public static void Take(int n)
    {
        if (n < 0 || n >= Offer.Count || Hero.Beaten) return; var kind = Offer[n]; taken.Add((after, kind)); Offer.Clear();
        if (kind == Kind.Surge) foreach (var h in Hero.Team) if (h) h.Empower(SurgeNow);
        if (kind == Kind.Mend) foreach (var h in Hero.Team) if (!h) continue; else if (h.Alive) { h.Heal(h.maxHealth * MendShare); Fx.Bless(h.transform, .8f, .7f); } else h.Rise(RiseShare);
    }
}
