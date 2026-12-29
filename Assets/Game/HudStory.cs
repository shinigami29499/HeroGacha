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
            bool story = i == 1, on = inStory == story; var r = At(all, x + i * (w + 8), y, w, 64); places["herotab" + i] = r;
            Flat(r, on ? Ink : Color.white).Cut(12); if (on) Flat(At(r, 30, 55, w - 60, 5), Fire);
            Word(At(r, 0, 0, w, 64), story ? "Story" : "Skills", 28, on ? Color.white : Ink, TextAnchor.MiddleCenter, true, false);
            var tap = At(r, 0, (64 - Finger) / 2, w, Finger); places["herotabarea" + i] = tap; OnTap(Flat(tap, Clear), () => { if (inStory == story) return; inStory = story; Open("hero"); });
        }
    }

    void StoryPanel(RectTransform all, Story s)
    {
        const float wide = SideW, high = SideH - 84, pad = 48, inner = wide - 2 * pad;
        var r = At(all, 0, 84, wide, high); Flat(At(r, 0, 6, wide, high), new Color(.1f, .1f, .18f, .3f)).Round(16).Soft(32); Flat(At(r, 0, 0, wide, high), Color.white).Round(16);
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

    class Tale { public string title = "", line = ""; public readonly List<string> parts = new(); public RectTransform page; public float over; }          // over: how far the text runs past its panel
    RectTransform legend; readonly List<Tale> tales = new(); int taleOpen; System.Action legendShow;

    /// <summary>The page "legend", out of the pause menu and the home screen: the story of the world from Resources/world.txt, in the look of a hero's story, over two columns like an open book. Each part ("# " title, "## " its one line, then a paragraph a line) has a page of its own and a tab above the book. A tab is as wide as its name, and the names share what is left of the row, so five have room.</summary>
    void Legend()
    {
        if (legend) { legendShow(); return; }
        var all = Hall("Legend", out legend); var back = Header(all, "legendback", Said("world"), () => Open(hub)); var way = back.GetComponentInChildren<Tap>(); Reach(way, 26, 28, 170, Finger); places["legendbackarea"] = (RectTransform)way.transform; all = Middle(all);
        const float wide = 1840, top = 172, high = 880, tabHigh = 64, between = 24; var signs = new List<(Slab plate, Slab line, Text name)>(); var areas = new List<RectTransform>(); float names = 0; tales.Clear();
        foreach (var raw in (Resources.Load<TextAsset>("world") is { } file ? file.text : "").Split('\n'))
        {
            var line = raw.Trim(); if (line == "" || line.StartsWith("//")) continue;
            if (line.StartsWith("# ")) tales.Add(new Tale { title = line[2..] }); else if (tales.Count == 0) continue; else if (line.StartsWith("## ")) tales[^1].line = line[3..]; else tales[^1].parts.Add(line);
        }
        var r = At(all, 40, top, wide, high); Flat(At(r, 0, 6, wide, high), new Color(.1f, .1f, .18f, .3f)).Round(16).Soft(32); Flat(At(r, 0, 0, wide, high), Color.white).Round(16); Flat(At(r, wide / 2 - 1, 48, 2, high - 96), A(Hair, .5f));
        for (int i = 0; i < tales.Count; i++)
        {
            int me = i; Spread(r, tales[i], wide, high); var t = At(all, 0, top - 24 - tabHigh, 0, tabHigh); var plate = Flat(t, Color.white).Cut(12); var under = Flat(At(t, 30, 55, 0, 5), Fire); var name = Word(At(t, 0, 0, 0, tabHigh), tales[i].title, 28, Ink, TextAnchor.MiddleCenter, true, false); signs.Add((plate, under, name)); names += name.preferredWidth;
            var area = At(t, 0, (tabHigh - Finger) / 2, 0, Finger); areas.Add(area); places["legendtab" + i] = area; OnTap(Flat(area, Clear), () => { if (taleOpen == me) return; taleOpen = me; legendShow(); });
        }
        float room = Mathf.Min(120, (wide - (tales.Count - 1) * between - names) / Mathf.Max(1, tales.Count)), x = 40;          // round each name; a short row does not stretch over the page
        for (int i = 0; i < tales.Count; i++)
        {
            float w = Mathf.Max(Finger, signs[i].name.preferredWidth + room); var t = signs[i].plate.rectTransform; t.anchoredPosition = new Vector2(x, t.anchoredPosition.y); foreach (var (it, own) in new[] { (t, w), (signs[i].line.rectTransform, w - 60), (signs[i].name.rectTransform, w), (areas[i], w) }) it.sizeDelta = new Vector2(own, it.sizeDelta.y); x += w + between;
        }
        legendShow = () => { for (int i = 0; i < tales.Count; i++) { bool on = i == taleOpen; tales[i].page.gameObject.SetActive(on); signs[i].plate.color = on ? Ink : Color.white; signs[i].line.enabled = on; signs[i].name.color = on ? Color.white : Ink; } }; legendShow();
    }

    /// <summary>One part of the world's story on the open book: its title and its one line at the left, the paragraphs over both columns.</summary>
    void Spread(RectTransform book, Tale tale, float wide, float high)
    {
        const float pad = 80, gap = 120, top = 48; float column = (wide - 2 * pad - gap) / 2, room = high - 2 * top, head = 74; var r = tale.page = At(book, 0, 0, wide, high); var told = new List<Text>();
        Word(At(r, pad, top, column, 56), tale.title, 44, new Color(.76f, .34f, .10f), TextAnchor.UpperLeft, true, false);
        if (tale.line != "") { var t = Word(At(r, pad, top + 66, column, 40), tale.line, 30, Lead, TextAnchor.UpperLeft, false, false, true); float own = t.preferredHeight; t.rectTransform.sizeDelta = new Vector2(column, own); head = 66 + own + 26; }
        foreach (var line in tale.parts) { var t = Word(At(r, pad, 0, column, 40), line, 30, Ink, TextAnchor.UpperLeft, false, false, true); t.lineSpacing = 1.1f; told.Add(t); }
        // Every part has the same letters, a little smaller only where it would not fit; the paragraphs stay in their order, the columns as even as that allows.
        var tall = new float[told.Count]; int cut = 0; float longest = 0;
        for (int size = 30; ; size -= 1)
        {
            for (int i = 0; i < told.Count; i++) { told[i].fontSize = size; tall[i] = told[i].preferredHeight; }
            longest = float.MaxValue;
            for (int k = 1; k <= told.Count; k++) { float left = head, right = 0; for (int i = 0; i < told.Count; i++) { if (i < k) left += tall[i] + (i < k - 1 ? size * .8f : 0); else right += tall[i] + (i < told.Count - 1 ? size * .8f : 0); } float most = Mathf.Max(left, right); if (most < longest) { longest = most; cut = k; } }
            if (longest <= room || size <= 27) break;
        }
        float y = top + head;
        for (int i = 0; i < told.Count; i++)
        {
            if (i == cut) y = top; var at = told[i].rectTransform; at.anchoredPosition = new Vector2(i < cut ? pad : pad + column + gap, -y); at.sizeDelta = new Vector2(column, tall[i]); y += tall[i] + told[i].fontSize * .8f;
        }
        tale.over = longest - room;
    }

    /// <summary>Only for checks: how many parts the world's story has, the words on the open one, and how far they run past the panel.</summary>
    public static (int parts, string words, float over) LegendState { get { if (one.tales.Count == 0) return (0, "", 0); var t = one.tales[one.taleOpen]; return (one.tales.Count, t.title + "\n" + t.line + "\n" + string.Join("\n", t.parts), t.over); } }

    // ---------------------------------------------------------------- only for checks

    /// <summary>Only for checks: these stories instead of those of the file; null: the file again. Call it away from the hero page.</summary>
    public static void TryStories(string text) { one.stories = text == null ? null : ReadStories(text); one.inStory = false; one.Forget("hero", ref one.book); }
    /// <summary>Only for checks: has the hero page its tabs, is the story shown, and how far does its text run past the panel.</summary>
    public static (bool tabs, bool shown, float over) StoryState => (one.storyTabs, one.storyTabs && one.inStory, one.storyOver);
}
