using System;
using UnityEngine;

/// <summary>When a hero calls something out in the fight. The words and how they are shown belong to the screens (Resources/voices.txt, the interface); here is only who speaks and why, so that never two speak at once and nobody chatters.</summary>
public static class Voice
{
    /// <summary>Enter: the fight begins. Ultimate: she begins it; Ultimate2: the second one of a true form of Evamor. Veil, Call: Black Veil and Call Her Down begin; Angel: the blow of Call Her Down is over and Eva is herself again. Low: her health has become low. Win: the fight is won. Lose: she falls. Back: one of Evamor's two stands again beside the other. When one of them falls, nobody says Lose: the other one says her own Enter.</summary>
    public enum Kind { Enter, Ultimate, Ultimate2, Veil, Call, Angel, Low, Back, Win, Lose }
    public static event Action<Hero, Kind> Spoken;
    /// <summary>Low is below this share of full health.</summary>
    public const float Low = .3f;
    const float Quiet = 4, Ultimates = 12;          // seconds after a call in which only somebody who falls, and the end, are heard; seconds between two calls of an ultimate
    static float last, lastUltimate; static int lowRound; static ulong lowSaid;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clean() => Spoken = null;
    /// <summary>A field is built.</summary>
    internal static void Begin() { last = lastUltimate = -99; lowRound = -1; lowSaid = 0; }

    /// <summary>first: heard even so soon after another call, as a fall is.</summary>
    internal static void Call(Hero h, Kind kind, bool first = false)
    {
        if (!h || Playground.On || Spoken == null) return; if (h.half != Hero.Half.None && h.Twin && h.Twin.Alive) { if (kind == Kind.Lose) return; if (h.half == Hero.Half.Mor && h.Joined) h = h.Twin; } float now = Time.time;          // together the two are one speaker
        if (kind == Kind.Low) { if (lowRound != Arena.Round) { lowRound = Arena.Round; lowSaid = 0; } if ((lowSaid & 1ul << h.Place) != 0) return; lowSaid |= 1ul << h.Place; }          // each of them once a round
        if (kind < Kind.Win && !first && now < last + Quiet || kind is Kind.Ultimate or Kind.Ultimate2 or Kind.Veil or Kind.Call && now < lastUltimate + Ultimates) return;
        last = now; if (kind is Kind.Ultimate or Kind.Ultimate2 or Kind.Veil or Kind.Call) lastUltimate = now; foreach (Action<Hero, Kind> one in Spoken.GetInvocationList()) try { one(h, kind); } catch (Exception e) { Debug.LogError(e); }
    }
    /// <summary>One of those who stand, for the beginning and the end; by turns, so it is not always the same one.</summary>
    internal static void Any(Kind kind, int turn) { int n = 0; foreach (var h in Hero.Team) if (h && h.Alive) n++; if (n == 0) return; int at = turn % n; foreach (var h in Hero.Team) if (h && h.Alive && at-- == 0) { Call(h, kind); return; } }
}
