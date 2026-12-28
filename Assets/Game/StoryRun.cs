using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Story mode: the chapters are read, with a fight between them, in the order of Teams/story.md; the texts are not here. A chapter opens when the fight before it is won. A lost fight takes nothing and can be fought again.
/// The fight itself is Arena's: it asks here how many rounds there are and says what happened.</summary>
public static class StoryRun
{
    /// <summary>The chapters are 0 to Chapters - 1. The fight of a chapter is the one after it.</summary>
    public const int Chapters = Amounts.Chapters;
    public static bool Open(int chapter) => chapter >= 0 && chapter < Chapters && (chapter == 0 || Won(chapter - 1));
    public static bool Read(int chapter) => Progress.Listed("read", chapter);
    /// <summary>The screen calls it when the last page was seen.</summary>
    public static void MarkRead(int chapter) { if (Open(chapter)) Progress.Mark("read", chapter); }
    public static bool Won(int chapter) => Progress.Listed("won", chapter);
    public static int Rounds(int chapter) => chapter == 0 ? Amounts.FirstFight : Amounts.StoryFight;

    /// <summary>A story fight is running.</summary>
    public static bool On { get; private set; }
    /// <summary>The chapter of the fight that runs or ran last.</summary>
    public static int Chapter { get; private set; }
    /// <summary>For the result screen: chapter, won, what it gave.</summary>
    public static event Action<int, bool, IReadOnlyList<Reward>> Ended;
    static readonly int[] got = new int[4];          // in the order of Reward.Of
    /// <summary>Counts the runs: Fight begins a new one. Arena keeps the number of its own, so a field that is being replaced says nothing to the next run.</summary>
    internal static int Number { get; private set; }
    static int paid;          // the last round this run has been paid for

    /// <summary>Starts the fight with Progress.Team. False: the chapter is not open or not read yet, or the playground is on.</summary>
    public static bool Fight(int chapter)
    {
        if (Playground.On || !Open(chapter) || !Read(chapter)) return false;
        On = true; Chapter = chapter; Number++; paid = 0; Array.Clear(got, 0, got.Length); Arena.Return(0); return true;
    }

    /// <summary>The player leaves the fight: what the cleared rounds gave stays.</summary>
    public static void Quit() => On = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget() { On = false; Ended = null; }

    /// <summary>A round is cleared and both teams stand still. A round this run was already paid for, begun again from the pause menu, gives and counts nothing.</summary>
    internal static void Cleared(int round)
    {
        if (!On || round <= paid) return; paid = round; bool last = round >= Rounds(Chapter);
        foreach (var r in Progress.RoundCleared(Chapter, round, last)) got[(int)r.what] += r.amount;
        if (last) End(true);
    }

    /// <summary>The whole team is down.</summary>
    internal static void Lost() { if (On) End(false); }

    static void End(bool won)
    {
        Sound.Play(won ? Tones.Kind.Win : Tones.Kind.Lose); On = false; var all = new List<Reward>(); for (int i = 0; i < got.Length; i++) if (got[i] > 0) all.Add(new((Reward.Of)i, got[i]));
        int chapter = Chapter; if (Ended != null) foreach (Action<int, bool, IReadOnlyList<Reward>> one in Ended.GetInvocationList()) try { one(chapter, won, all); } catch (Exception e) { Debug.LogError(e); }
    }
}
