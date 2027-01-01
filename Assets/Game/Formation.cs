using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Where a team stands (owner, 26 December 2026): three columns side by side in the direction of the fight. Column 1 is nearest to the opponent, column 3 farthest back. A column takes three at most (Most). There are no rows: whoever shares a column is spread evenly over its depth.
/// Nobody is placed by hand, nothing about it is saved, and no column gives anything (owner, 1 January 2027: "remove drag drop. remove stat boos per position. hello picked now auto take best position"): who is in the team decides alone where everybody stands. Heroes stand on the left, enemies on the right.</summary>
public static partial class Formation
{
    public const int Columns = 3;
    /// <summary>A column takes no more than this (owner, 29 December 2026: "Sllow max 3 per col only").</summary>
    public const int Most = 3;
    public const float Front = 1.4f, Step = 1.15f;                        // metres from the middle of the court to column 1, and from column to column
    const float Middle = .3f, Deep = 4, Room = 1.3f;                      // middle of the depth, depth of a column, widest gap between two who share it

    /// <summary>The place of number index out of count in this column. side: -1 heroes, 1 enemies. Number 0 stands farthest from us.</summary>
    public static Vector3 Spot(int column, int index, int count, float side) => new(side * (Front + Step * (column - 1)), 0, Middle + ((count - 1) / 2f - index) * Mathf.Min(Room, Deep / Mathf.Max(1, count - 1)));
    /// <summary>The column in which an enemy of this class comes in.</summary>
    public static int Usual(Job job) => Kit.Of(job).Far ? 3 : Kit.Of(job).Class == Job.Assassin ? 2 : 1;

    /// <summary>One body of a team. place: its number in the team; half: which of the two sisters of Evamor, who have a body and a place each; column: 1 is the front; index out of count: who stands where in the column, 0 farthest from us.</summary>
    public readonly struct Body
    {
        public readonly int place, column, index, count; public readonly Job job; public readonly Hero.Half half;
        public Body(int place, Job job, Hero.Half half, int column, int index, int count) { this.place = place; this.job = job; this.half = half; this.column = column; this.index = index; this.count = count; }
        public Kit Kit => Whose(job, half);
    }
    static Kit Whose(Job job, Hero.Half half) => half switch { Hero.Half.Eva => Kit.EvaPair, Hero.Half.Mor => Kit.MorPair, _ => Kit.Of(job) };
    /// <summary>How well a hero who fights by hand holds the front: knights before warriors before those who come from behind.</summary>
    static int Holds(Kit k) => k.Class switch { Job.Knight => 2, Job.Warrior => 1, _ => 0 };

    /// <summary>Every body of this team and the best place for it, in the order of the team, Mor right after Eva.
    /// By hand: knights and warriors stand in front, assassins and Mor behind them. Nobody from afar ever stands in front, so if there is neither knight nor warrior, one of the others does. From afar: at the back; if more than three want to, whoever has the shortest reach steps forward to the middle. Where a column is full, the next best goes to the next one.</summary>
    public static List<Body> Stand(IReadOnlyList<Job?> team)
    {
        var all = new List<(int place, Job job, Hero.Half half)>(); for (int i = 0; i < team.Count; i++) if (team[i] is { } job) { bool two = job == Job.Supporter; all.Add((i, job, two ? Hero.Half.Eva : Hero.Half.None)); if (two) all.Add((i, job, Hero.Half.Mor)); }
        var kits = all.ConvertAll(b => Whose(b.job, b.half)); var at = new int[all.Count];
        var near = Enumerable.Range(0, at.Length).Where(i => !kits[i].Far).OrderByDescending(i => Holds(kits[i])).ToList(); var far = Enumerable.Range(0, at.Length).Where(i => kits[i].Far).OrderByDescending(i => kits[i].reach).ToList();
        int forward = Mathf.Max(0, far.Count - Most), front = Mathf.Clamp(Mathf.Max(near.Count(i => Holds(kits[i]) > 0), near.Count - (Most - forward)), Mathf.Min(1, near.Count), Most);          // so many from afar find no room at the back; so many stand in front
        for (int i = 0; i < near.Count; i++) at[near[i]] = i < front ? 1 : i < front + Most ? 2 : 3; for (int i = 0; i < far.Count; i++) at[far[i]] = i < Most ? 3 : 2;
        var count = new int[Columns + 1]; var next = new int[Columns + 1]; foreach (int c in at) count[c]++;
        var bodies = new List<Body>(); for (int i = 0; i < at.Length; i++) bodies.Add(new Body(all[i].place, all[i].job, all[i].half, at[i], next[at[i]]++, count[at[i]])); return bodies;
    }
}
