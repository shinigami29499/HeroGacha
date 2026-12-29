using UnityEngine;

/// <summary>Where a team stands (owner, 26 December 2026): three columns side by side in the direction of the fight. Column 1 is nearest to the opponent, column 3 farthest back. There are no rows: whoever shares a column is spread evenly over its depth.
/// Heroes stand on the left, enemies on the right, both by the same rule. The places the player chose are kept in PlayerPrefs.</summary>
public static class Formation
{
    public const int Columns = 3;
    public const float Front = 1.4f, Step = 1.15f;                        // metres from the middle of the court to column 1, and from column to column
    const float Middle = .3f, Deep = 4, Room = 1.3f;                      // middle of the depth, depth of a column, widest gap between two who share it

    /// <summary>What a column gives (review of 28 December 2026, change 7: where a hero stands has to matter). The first: stacks of defense, shared by all who stand there, so a small front is strong and a crowded one is not. The second: stacks of attack. The third: so much more mana, as a part of the usual. The second and the third only while a hero still stands in a column before them, so a team without a front has nothing from its places.</summary>
    public static int FrontStacks = 40, MiddleStacks = 30; public static float BackMana = .25f;
    /// <summary>Only for checks that count a single rule: false, and no column gives anything.</summary>
    public static bool Gives = true;

    /// <summary>Melee stands in 1 or 2, ranged and support in 2 or 3.</summary>
    public static bool Allowed(Job job, int column) => Kit.Of(job).Far ? column is 2 or 3 : column is 1 or 2;
    /// <summary>Where a class stands as long as the player has not chosen.</summary>
    public static int Usual(Job job) => Kit.Of(job).Far ? 3 : job == Job.Assassin ? 2 : 1;

    /// <summary>The place of number index out of count in this column. side: -1 heroes, 1 enemies. Number 0 stands farthest from us.</summary>
    public static Vector3 Spot(int column, int index, int count, float side) => new(side * (Front + Step * (column - 1)), 0, Middle + ((count - 1) / 2f - index) * Mathf.Min(Room, Deep / Mathf.Max(1, count - 1)));

    static readonly string[] keys = { "column0", "column1", "column2", "column3", "column4" }; static readonly int[] chosen = new int[5];          // 0: not chosen
    /// <summary>Reads what was saved. At the start of every game.</summary>
    public static void Load() { for (int i = 0; i < keys.Length; i++) chosen[i] = PlayerPrefs.GetInt(keys[i], 0); }
    /// <summary>The column of the hero at this place of the team. A saved one that the class may not take does not count.</summary>
    public static int Of(int place, Job job) => Allowed(job, chosen[place]) ? chosen[place] : Usual(job);
    /// <summary>The player puts a hero into a column. False if the class may not stand there.</summary>
    public static bool Put(int place, Job job, int column)
    {
        if (!Allowed(job, column)) return false; if (chosen[place] == column) return true; chosen[place] = column; PlayerPrefs.SetInt(keys[place], column); PlayerPrefs.Save(); return true;
    }

    /// <summary>Only for checks: what is saved, and putting it back.</summary>
    public static int[] Saved() { var all = new int[keys.Length]; for (int i = 0; i < all.Length; i++) all[i] = PlayerPrefs.GetInt(keys[i], 0); return all; }
    public static void Restore(int[] all) { for (int i = 0; i < all.Length; i++) if (all[i] == 0) PlayerPrefs.DeleteKey(keys[i]); else PlayerPrefs.SetInt(keys[i], all[i]); PlayerPrefs.Save(); Load(); }
}
