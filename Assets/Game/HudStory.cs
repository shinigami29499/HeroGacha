using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The story of a hero, on a tab of the hero page beside the skills (owner, 28 December 2026): the figure stays, the right side shows three short parts, each with a heading.
/// The text comes from Resources/story.txt. A hero with no story there has no tabs, so nothing unfinished reaches the player.</summary>
public partial class Hud
{
    class Story { public readonly List<(string head, string text)> parts = new(); }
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
            else if (s.parts.Count > 0) { var (head, text) = s.parts[^1]; s.parts[^1] = (head, text == "" ? line : text + " " + line); }
        }
        return read;
    }

    /// <summary>"Skills" and "Story", above the right side of the page.</summary>
    void StoryTabs(RectTransform all, float x, float y, float w)
    {
        for (int i = 0; i < 2; i++)
        {
            bool story = i == 1, on = inStory == story; var r = At(all, x + i * (w + 8), y, w, 80); places["herotab" + i] = r;
            Flat(r, on ? Ink : Color.white).Cut(14); if (on) Flat(At(r, 30, 68, w - 60, 6), Fire);
            Word(At(r, 0, 0, w, 80), story ? "Story" : "Skills", 34, on ? Color.white : Ink, TextAnchor.MiddleCenter, true, false);
            var tap = At(r, 0, (80 - Finger) / 2, w, Finger); places["herotabarea" + i] = tap; OnTap(Flat(tap, Clear), () => { if (inStory == story) return; inStory = story; Open("hero"); });
        }
    }

    void StoryPanel(RectTransform all, Story s)
    {
        const float wide = SideW, high = SideH - 100, pad = 48, inner = wide - 2 * pad;
        var r = At(all, 0, 100, wide, high); Flat(At(r, 0, 6, wide, high), new Color(.1f, .1f, .18f, .3f)).Round(16).Soft(32); Flat(At(r, 0, 0, wide, high), Color.white).Round(16);
        // The largest letters with which all of it fits.
        var told = new List<(Text text, bool head)>(); foreach (var (head, text) in s.parts) { Line(head, new Color(.76f, .34f, .10f), true); Line(text, Ink, false); }
        for (int size = 38; ; size -= 2)
        {
            float at = 40; foreach (var (t, head) in told) { t.fontSize = head ? size - 4 : size; float tall = t.preferredHeight; var on = t.rectTransform; on.anchoredPosition = new Vector2(pad, -at); on.sizeDelta = new Vector2(inner, tall); at += tall + (head ? 8 : size); }
            storyOver = at - size - (high - 24); if (storyOver <= 0 || size <= 28) break;
        }

        void Line(string text, Color color, bool head) { var t = Word(At(r, pad, 0, inner, 40), text, 38, color, TextAnchor.UpperLeft, head, false, true); t.lineSpacing = 1.1f; told.Add((t, head)); }
    }

    // ---------------------------------------------------------------- the story of the world

    RectTransform legend; float legendOver; string legendWords;          // legendOver: how far the text runs past its panel

    /// <summary>The page "legend", out of the pause menu: the story of the world from Resources/world.txt ("# " heading, a paragraph a line), in the look of a hero's story, over two columns like an open book.</summary>
    void Legend()
    {
        if (legend) return;
        var all = Hall("Legend", out legend); var back = Header(all, "legendback", Said("world"), () => Open(hub)); var way = back.GetComponentInChildren<Tap>(); Reach(way, 26, 28, 170, Finger); places["legendbackarea"] = (RectTransform)way.transform; all = Middle(all);
        const float wide = 1840, high = 896, pad = 80, gap = 120, column = (wide - 2 * pad - gap) / 2, top = 48, room = high - 2 * top, head = 74;
        var r = At(all, 40, 100, wide, high); Flat(At(r, 0, 6, wide, high), new Color(.1f, .1f, .18f, .3f)).Round(16).Soft(32); Flat(At(r, 0, 0, wide, high), Color.white).Round(16); Flat(At(r, wide / 2 - 1, top, 2, room), A(Hair, .5f));
        var told = new List<Text>(); string title = "";
        foreach (var raw in (Resources.Load<TextAsset>("world") is { } file ? file.text : "").Split('\n'))
        {
            var line = raw.Trim(); if (line == "" || line.StartsWith("//")) continue; if (line.StartsWith("# ")) { title = line[2..]; continue; }
            var t = Word(At(r, pad, 0, column, 40), line, 38, Ink, TextAnchor.UpperLeft, false, false, true); t.lineSpacing = 1.1f; told.Add(t);
        }
        Word(At(r, pad, top, column, 56), title, 44, new Color(.76f, .34f, .10f), TextAnchor.UpperLeft, true, false);
        // The largest letters with which all of it fits; the paragraphs stay in their order, the columns as even as that allows.
        var tall = new float[told.Count]; int cut = 0; float longest = 0;
        for (int size = 38; ; size -= 2)
        {
            for (int i = 0; i < told.Count; i++) { told[i].fontSize = size; tall[i] = told[i].preferredHeight; }
            longest = float.MaxValue;
            for (int k = 1; k <= told.Count; k++) { float left = head, right = 0; for (int i = 0; i < told.Count; i++) { if (i < k) left += tall[i] + (i < k - 1 ? size * .8f : 0); else right += tall[i] + (i < told.Count - 1 ? size * .8f : 0); } float most = Mathf.Max(left, right); if (most < longest) { longest = most; cut = k; } }
            if (longest <= room || size <= 28) break;
        }
        float y = top + head;
        for (int i = 0; i < told.Count; i++)
        {
            if (i == cut) y = top; var at = told[i].rectTransform; at.anchoredPosition = new Vector2(i < cut ? pad : pad + column + gap, -y); at.sizeDelta = new Vector2(column, tall[i]); y += tall[i] + told[i].fontSize * .8f;
        }
        legendOver = longest - room; legendWords = title + "\n" + string.Join("\n", told.ConvertAll(t => t.text));
    }

    /// <summary>Only for checks: the words on the page of the world's story, and how far they run past the panel.</summary>
    public static (string words, float over) LegendState => (one.legendWords, one.legendOver);

    // ---------------------------------------------------------------- only for checks

    /// <summary>Only for checks: these stories instead of those of the file; null: the file again. Call it away from the hero page.</summary>
    public static void TryStories(string text) { one.stories = text == null ? null : ReadStories(text); one.inStory = false; one.Forget("hero", ref one.book); }
    /// <summary>Only for checks: has the hero page its tabs, is the story shown, and how far does its text run past the panel.</summary>
    public static (bool tabs, bool shown, float over) StoryState => (one.storyTabs, one.storyTabs && one.inStory, one.storyOver);
}
