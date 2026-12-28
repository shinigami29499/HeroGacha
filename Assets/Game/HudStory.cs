using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The story of a hero, on a tab of the hero page beside the skills (owner, 28 December 2026): the card stays, the right side shows one line in the hero's words and three short parts.
/// The text comes from Resources/story.txt. A hero with no story there has no tabs, so nothing unfinished reaches the player.</summary>
public partial class Hud
{
    class Story { public string quote = ""; public readonly List<(string head, string text)> parts = new(); }
    Dictionary<string, Story> stories; bool inStory, storyTabs; float storyOver;          // inStory: the story tab is the chosen one; storyOver: how far the text runs past its panel

    Dictionary<string, Story> Stories => stories ??= ReadStories(Resources.Load<TextAsset>("story") is { } file ? file.text : "");

    static Dictionary<string, Story> ReadStories(string all)
    {
        var read = new Dictionary<string, Story>(); Story s = null;
        foreach (var raw in all.Split('\n'))
        {
            var line = raw.Trim(); if (line == "" || line.StartsWith("//")) continue;
            if (line.StartsWith("# ")) read[line[2..]] = s = new Story();
            else if (s == null) continue;
            else if (line.StartsWith("## ")) s.parts.Add((line[3..], ""));
            else if (line.StartsWith("> ")) s.quote = line[2..];
            else if (s.parts.Count > 0) { var (head, text) = s.parts[^1]; s.parts[^1] = (head, text == "" ? line : text + " " + line); }
        }
        return read;
    }

    /// <summary>"Skills" and "Story", above the right side of the page.</summary>
    void StoryTabs(RectTransform all, float x, float w)
    {
        for (int i = 0; i < 2; i++)
        {
            bool story = i == 1, on = inStory == story; var r = At(all, x + i * (w + 8), 24, w, 80); places["herotab" + i] = r;
            Flat(r, on ? Ink : Color.white).Cut(14); if (on) Flat(At(r, 30, 68, w - 60, 6), Fire);
            Word(At(r, 0, 0, w, 80), story ? "Story" : "Skills", 34, on ? Color.white : Ink, TextAnchor.MiddleCenter, true, false);
            var tap = At(r, 0, -24, w, 144); places["herotabarea" + i] = tap; OnTap(Flat(tap, Clear), () => { if (inStory == story) return; inStory = story; Open("hero"); });
        }
    }

    void StoryPanel(RectTransform all, Story s)
    {
        const float wide = 1230, high = 866, pad = 54, inner = wide - 2 * pad;
        var r = At(all, 620, 146, wide, high); Flat(At(r, 0, 6, wide, high), new Color(.1f, .1f, .18f, .3f)).Round(16).Soft(32); Flat(At(r, 0, 0, wide, high), Color.white).Round(16);
        float at = 40;
        if (s.quote != "") { Line("\u201C" + s.quote + "\u201D", 44, Ink, true, 16); Flat(At(r, pad, at, 70, 6), Fire); at += 40; }
        foreach (var (head, text) in s.parts) { Line(head, 30, new Color(.76f, .34f, .10f), true, 8); Line(text, 36, Ink, false, 34); }
        storyOver = at - 34 - (high - 24);

        void Line(string text, int size, Color color, bool thick, float after)
        {
            var t = Word(At(r, pad, at, inner, size), text, size, color, TextAnchor.UpperLeft, thick, false, true); t.lineSpacing = 1.15f;
            float tall = t.preferredHeight; t.rectTransform.sizeDelta = new Vector2(inner, tall); at += tall + after;
        }
    }

    // ---------------------------------------------------------------- only for checks

    /// <summary>Only for checks: these stories instead of those of the file; null: the file again. Call it away from the hero page.</summary>
    public static void TryStories(string text) { one.stories = text == null ? null : ReadStories(text); one.inStory = false; one.Forget("hero", ref one.book); }
    /// <summary>Only for checks: has the hero page its tabs, is the story shown, and how far does its text run past the panel.</summary>
    public static (bool tabs, bool shown, float over) StoryState => (one.storyTabs, one.storyTabs && one.inStory, one.storyOver);
}
