using System.Collections.Generic;

/// <summary>Saved teams (owner, 30 December 2026: "should add saved team selection"). "team" stays the team that fights and keeps its old meaning; "teams" holds up to TeamsMost of them, each five heroes and the six column choices of
/// Formation, and "teamat" says which one is chosen. The chosen one is the team that fights: what the player changes belongs to it and is written into its entry when another one is chosen. A hero this build does not know, or one
/// the player does not have, leaves her place empty and keeps her key until the player puts somebody there. What a later version added to an entry stays.</summary>
public static partial class Progress
{
    public const int TeamsMost = 3;

    public static int TeamAt { get { Load(); return Within(doc, "teamat", 0, 99); } }

    static Dictionary<string, object> Entry(int slot) => doc.TryGetValue("teams", out var t) && t is List<object> list && slot >= 0 && slot < list.Count ? list[slot] as Dictionary<string, object> : null;
    static List<object> Names_(int slot) => Entry(slot) is { } e && e.TryGetValue("heroes", out var h) ? h as List<object> : null;

    /// <summary>Who stands in this saved team, the chosen one as it is now; null: nothing is saved there yet.</summary>
    public static Job?[] SavedTeam(int slot)
    {
        Load(); if (slot == TeamAt) return Team; if (Names_(slot) is not { } names) return null; var team = new Job?[Amounts.Team.Length]; bool any = false;
        for (int i = 0; i < team.Length && i < names.Count; i++) any |= (team[i] = Named(names[i]) is { } j && !Twice(team, i, j) ? j : null) != null;
        return any ? team : null;
    }

    /// <summary>Another saved team becomes the one that fights. One with nothing saved begins as a copy of the team that was chosen. False: it is chosen already, or there is no such entry.</summary>
    public static bool ChooseTeam(int slot)
    {
        Load(); int from = TeamAt; if (slot == from || slot < 0 || slot >= TeamsMost || locked || doc.TryGetValue("teams", out var t) && t is not List<object>) return false;          // nothing is saved: the columns would be kept without their team
        var next = SavedTeam(slot); var columns = Entry(slot) is { } e && e.TryGetValue("columns", out var c) ? c as List<object> : null;
        Store(from);
        if (next != null)
        {
            var list = new List<object>(); foreach (var j in next) list.Add(j is { } hero ? keys[(int)hero] : null); doc["team"] = list;
            var chosen = new int[Formation.Saved().Length]; for (int i = 0; columns != null && i < chosen.Length && i < columns.Count; i++) if (columns[i] is long n && n >= 1 && n <= Formation.Columns) chosen[i] = (int)n;
            Formation.Restore(chosen);
        }
        doc["teamat"] = (long)slot; Keep(); return true;
    }

    /// <summary>Writes the team that fights into its entry.</summary>
    static void Store(int slot)
    {
        if (!doc.TryGetValue("teams", out var t) || t is not List<object> all) doc["teams"] = all = new List<object>(); while (all.Count <= slot) all.Add(null);
        if (all[slot] is not Dictionary<string, object> entry) all[slot] = entry = new Dictionary<string, object>();
        var before = entry.TryGetValue("heroes", out var h) ? h as List<object> : null; var held = entry.TryGetValue("columns", out var c) ? c as List<object> : null;
        if (doc.TryGetValue("team", out var raw) && raw is List<object> names && names.Exists(x => x is string) && !names.Exists(x => Named(x) != null)) return;          // nobody of the team that fights can be shown: what was saved stays
        var team = Team; var columns = Formation.Saved(); var heroes = new List<object>(); var places = new List<object>();
        for (int i = 0; i < columns.Length; i++) places.Add((long)columns[i]);
        for (int i = 0; i < team.Length; i++)
        {
            object name = team[i] is { } j ? keys[(int)j] : null;
            if (name == null && before != null && i < before.Count && before[i] is string old && Named(old) == null) { name = old; if (held != null && i < held.Count && i < places.Count) places[i] = held[i]; }
            heroes.Add(name);
        }
        entry["heroes"] = heroes; entry["columns"] = places;
    }

    /// <summary>The player changed these places of the team: a key kept for a hero who could not be shown there is given up.</summary>
    static void Touched(Job?[] before, Job?[] after)
    {
        if (Names_(TeamAt) is not { } names) return;
        for (int i = 0; i < after.Length && i < names.Count; i++) if (before[i] != after[i] && names[i] is string old && Named(old) == null) names[i] = null;
    }
}
