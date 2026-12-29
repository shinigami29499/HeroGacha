using UnityEngine;

/// <summary>Where a team stands (owner, 26 December 2026): three columns side by side in the direction of the fight. Column 1 is nearest to the opponent, column 3 farthest back. A column takes three at most (Most). There are no rows: whoever shares a column is spread evenly over its depth.
/// Heroes stand on the left, enemies on the right, both by the same rule. The places the player chose are kept in PlayerPrefs.</summary>
public static class Formation
{
    public const int Columns = 3;
    public const float Front = 1.4f, Step = 1.15f;                        // metres from the middle of the court to column 1, and from column to column
    const float Middle = .3f, Deep = 4, Room = 1.3f;                      // middle of the depth, depth of a column, widest gap between two who share it

    /// <summary>What a column gives (review of 28 December 2026, change 7: where a hero stands has to matter). The first: stacks of defense, shared by all who stand there, so a small front is strong and a crowded one is not. The second: stacks of attack. The third: so much more mana, as a part of the usual. The second and the third only while a hero still stands in a column before them, so a team without a front has nothing from its places.</summary>
    public static int FrontStacks = 4, MiddleStacks = 3; public static float BackMana = .25f;
    /// <summary>Only for checks that count a single rule: false, and no column gives anything.</summary>
    public static bool Gives = true;

    /// <summary>The two sisters of Evamor fill one place of the team, but each has a column of her own (owner, 29 December 2026: "2 sister can be put on diff position"). The number of the place means Eva; this number, wherever a place is asked for, means Mor. A team has her once at most, so one number is enough.</summary>
    public const int Mor = 5;
    static bool Far(Job job, int place) => job == Job.Supporter ? place == Mor : Kit.Of(job).Far;
    /// <summary>Melee stands in 1 or 2, ranged and support in 2 or 3; so does Eva with her swords and Mor with her bow.</summary>
    public static bool Allowed(Job job, int column, int place = 0) => Far(job, place) ? column is 2 or 3 : column is 1 or 2;
    /// <summary>Where a class stands as long as the player has not chosen.</summary>
    public static int Usual(Job job, int place = 0) => Far(job, place) ? 3 : job is Job.Assassin or Job.Supporter ? 2 : 1;

    /// <summary>The place of number index out of count in this column. side: -1 heroes, 1 enemies. Number 0 stands farthest from us.</summary>
    public static Vector3 Spot(int column, int index, int count, float side) => new(side * (Front + Step * (column - 1)), 0, Middle + ((count - 1) / 2f - index) * Mathf.Min(Room, Deep / Mathf.Max(1, count - 1)));

    static readonly string[] keys = { "column0", "column1", "column2", "column3", "column4", "column mor" }; static readonly int[] chosen = new int[Mor + 1];          // 0: not chosen; the last one is Mor's
    /// <summary>Reads what was saved. At the start of every game.</summary>
    public static void Load() { for (int i = 0; i < keys.Length; i++) chosen[i] = PlayerPrefs.GetInt(keys[i], 0); Stamp++; }
    /// <summary>A column takes no more than this (owner, 29 December 2026: "Sllow max 3 per col only").</summary>
    public const int Most = 3;
    /// <summary>Changes with everything that is chosen, so that whoever keeps a result knows when it is old.</summary>
    public static int Stamp { get; private set; }

    /// <summary>The column of every place of this team, 0 for an empty one, and at Mor that of the second sister. What the player has chosen comes first, then the usual columns, each in the order of the places, Mor last. Where a column is full or was saved for a class that may not take it, the hero stands in the nearest one that is open to her: with five heroes there always is one, also with both sisters among them.
    /// A team saved before the sisters could stand apart has one column for both: as long as Mor has none of her own, she takes that one if it is open to her.</summary>
    public static int[] Lay(Job?[] team)
    {
        int sisters = System.Array.IndexOf(team, Job.Supporter); var at = new int[Mor + 1]; var count = new int[Columns + 1];
        for (int pass = 0; pass < 2; pass++)
            for (int i = 0; i < at.Length; i++)
            {
                if ((i == Mor ? sisters >= 0 ? Job.Supporter : null : i < team.Length ? team[i] : null) is not { } job) continue;
                int saved = i == Mor && chosen[i] == 0 ? chosen[sisters] : chosen[i]; bool own = Allowed(job, saved, i); if (own != (pass == 0)) continue;
                int want = own ? saved : Usual(job, i), got = want; for (int off = 1; count[got] >= Most && off < Columns; off++) foreach (int c in new[] { want - off, want + off }) if (c >= 1 && c <= Columns && Allowed(job, c, i) && count[c] < Most) { got = c; break; }
                at[i] = got; count[got]++;
            }
        return at;
    }
    /// <summary>The chosen team, with this hero at this place.</summary>
    static Job?[] With(int place, Job job) { var team = Progress.Team; if (place != Mor) team[place] = job; return team; }
    /// <summary>The column of the hero at this place of the chosen team.</summary>
    public static int Of(int place, Job job) => Lay(With(place, job))[place];
    /// <summary>The class may stand there, and no three others of the chosen team do already.</summary>
    public static bool Fits(int place, Job job, int column)
    {
        if (!Allowed(job, column, place)) return false; var at = Lay(With(place, job)); int others = 0; for (int i = 0; i < at.Length; i++) if (i != place && at[i] == column) others++; return others < Most;
    }
    /// <summary>The player puts a hero into a column. False if the class may not stand there or the column is full. Everybody else stays where she stands.</summary>
    public static bool Put(int place, Job job, int column)
    {
        if (!Fits(place, job, column)) return false; var at = Lay(With(place, job)); if (at[place] == column && chosen[place] == column) return true; at[place] = column; Keep(at); return true;
    }
    /// <summary>Two of the chosen team exchange their columns; two in the same column exchange their places in it, which counts from the next fight on. Mor always stands last in hers. False, and nothing changes, if one of the two may not stand where the other one does.</summary>
    public static bool Swap(int a, int b)
    {
        var team = Progress.Team; Job? Who(int i) => i != Mor ? team[i] : System.Array.IndexOf(team, Job.Supporter) >= 0 ? Job.Supporter : null; if (a == b || Who(a) is not { } one || Who(b) is not { } two) return false; var at = Lay(team);
        if (at[a] == at[b]) { if (a == Mor || b == Mor) return false; Keep(at); (team[a], team[b]) = (two, one); Progress.Team = team; return true; }
        if (!Allowed(one, at[b], a) || !Allowed(two, at[a], b)) return false; (at[a], at[b]) = (at[b], at[a]); Keep(at); return true;
    }
    static void Keep(int[] at) { for (int i = 0; i < keys.Length && i < at.Length; i++) if (at[i] > 0) { chosen[i] = at[i]; PlayerPrefs.SetInt(keys[i], at[i]); } Stamp++; PlayerPrefs.Save(); }

    /// <summary>Only for checks: what is saved, and putting it back; numbers left out at the end count as not chosen.</summary>
    public static int[] Saved() { var all = new int[keys.Length]; for (int i = 0; i < all.Length; i++) all[i] = PlayerPrefs.GetInt(keys[i], 0); return all; }
    public static void Restore(int[] all) { for (int i = 0; i < keys.Length; i++) if (i >= all.Length || all[i] == 0) PlayerPrefs.DeleteKey(keys[i]); else PlayerPrefs.SetInt(keys[i], all[i]); PlayerPrefs.Save(); Load(); }
}
