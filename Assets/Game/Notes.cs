using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

/// <summary>The patch notes, as in the ShinigaCim app: every version with its lines, and once after an update what is new. Only data; the Hud draws it.
/// The texts are in Resources/notes.txt, which Tools/release.py writes: "# 12 1.12", then one line per change with "- ", the newest version first.</summary>
public static class Notes
{
    public class Note { public int build; public string name; /// <summary>One accent per version, for its badge.</summary>
        public Color tone; public readonly List<string> lines = new(); /// <summary>"## Fight" in the file: from which line on a group of this name begins.</summary>
        public readonly List<(int from, string name)> groups = new(); /// <summary>The day of the version, "" if the file names none.</summary>
        public string date = ""; }

    // Dark enough for white letters on them.
    static readonly Color32[] Tones = { new(200, 72, 14, 255), new(29, 111, 216, 255), new(14, 138, 107, 255), new(180, 83, 9, 255), new(79, 70, 229, 255), new(214, 51, 108, 255), new(15, 124, 140, 255), new(140, 60, 170, 255) };
    static List<Note> all;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() => all = null;          // the editor keeps it from the last run

    /// <summary>The whole history, the newest first. Empty before the first release.</summary>
    public static IReadOnlyList<Note> All => all ??= Read(Resources.Load<TextAsset>("notes") is { } t && t ? t.text : "");

    /// <summary>What to show once after an update: the notes of this version, or null. Whoever has just installed the game is not bothered with changes. Call Seen when it is closed.</summary>
    public static Note New
    {
        get
        {
            if (All.Count == 0) return null; int now = All[0].build, seen = PlayerPrefs.GetInt("notes seen", 0);
            if (seen == 0) { Seen(); return null; }
            return now > seen && All[0].lines.Count > 0 ? All[0] : null;
        }
    }
    public static void Seen() { if (All.Count == 0) return; PlayerPrefs.SetInt("notes seen", All[0].build); PlayerPrefs.Save(); }

    public static List<Note> Read(string text)
    {
        var list = new List<Note>();
        foreach (var raw in (text ?? "").Split('\n'))
        {
            string l = Updates.Plain(raw.Trim());
            if (l.StartsWith("# ")) { var w = l.Split(' '); if (w.Length > 2 && int.TryParse(w[1], out int build)) list.Add(new Note { build = build, name = w[2], tone = Tones[build % Tones.Length], date = w.Length > 3 && DateTime.TryParseExact(w[3], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d.ToString("d MMM yyyy", CultureInfo.InvariantCulture) : "" }); }
            else if (l.StartsWith("## ") && list.Count > 0) list[^1].groups.Add((list[^1].lines.Count, l.Substring(3).Trim()));
            else if (l.StartsWith("- ") && l.Length > 2 && list.Count > 0) list[^1].lines.Add(l.Substring(2));
        }
        return list;
    }
}
