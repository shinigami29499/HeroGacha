using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The story of a hero, on a tab of the hero page beside the skills (owner, 28 December 2026): the figure stays, the right side shows three short parts, each with a heading.
/// The text comes from Resources/story.txt. A hero with no story there has no tabs, so nothing unfinished reaches the player.
/// In that file "# " starts a hero, "## " one of the parts, "### " a side story of her, any number, after the parts; its lines are its paragraphs. With side stories the panel is pushed up and down.</summary>
public partial class Hud
{
    class Story { public readonly List<(string head, string text)> parts = new(); public readonly List<(string title, List<string> lines)> sides = new(); }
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
            else if (line.StartsWith("### ")) s.sides.Add((line[4..], new()));
            else if (line.StartsWith("## ")) s.parts.Add((line[3..], ""));
            else if (s.sides.Count > 0) s.sides[^1].lines.Add(line);
            else if (s.parts.Count > 0) { var (head, text) = s.parts[^1]; s.parts[^1] = (head, text == "" ? line : text + " " + line); }
        }
        return read;
    }

    /// <summary>"Skills" and "Story", the list of what the page can show, under each other beside the faces; the chosen one on a dark pill.</summary>
    void StoryTabs(RectTransform all, float x, float y, float w)
    {
        for (int i = 0; i < 2; i++)
        {
            bool story = i == 1, on = inStory == story; var r = At(all, x, y + i * Finger, w, Finger); places["herotab" + i] = r; places["herotabarea" + i] = r;
            if (on) Flat(At(r, 0, (Finger - MainH) / 2, w, MainH), Ink).Capsule(MainH / 2);
            Word(At(r, Gap4, 0, w - Gap4, Finger), story ? "Story" : "Skills", TextHead, on ? White : Ink, TextAnchor.MiddleLeft, true, false);
            OnTap(Flat(At(r, 0, 0, w, Finger), Clear), () => { if (inStory == story) return; inStory = story; Open("hero"); });
        }
    }

    void StoryPanel(RectTransform all, Story s, float wide)
    {
        const float high = SideH, pad = 2; float inner = wide - 2 * pad;
        var view = At(all, 0, 0, wide, high); var r = At(view, 0, 0, wide, high);
        // The largest letters with which all the parts fit; with side stories a little room stays below them, where the first of those is seen cut off.
        var told = new List<(Text text, bool head)>(); foreach (var (head, text) in s.parts) { Line(head, Gold, true); Line(text, White, false); }
        float low = high - 24 - (s.sides.Count > 0 ? 70 : 0), end = 0; int size = TextBody;
        for (; ; size -= 2)
        {
            end = Set(0, 40); storyOver = end - size - low; if (storyOver <= 0 || size <= 26) break;
        }
        int main = told.Count; foreach (var (title, lines) in s.sides) { Line(title, Gold, true); foreach (var line in lines) Line(line, White, false); }
        if (main < told.Count) end = Set(main, end);
        if (end - size > high - 24) { Pushed(view, r, end + 24); storyOver = 0; }          // what is pushed is not lost

        float Set(int from, float at)
        {
            for (int i = from; i < told.Count; i++) { var (t, head) = told[i]; t.fontSize = head ? size - 4 : size; float tall = t.preferredHeight; var on = t.rectTransform; on.anchoredPosition = new Vector2(pad, -at); on.sizeDelta = new Vector2(inner, tall); at += tall + (head ? 8 : size); }
            return at;
        }
        void Line(string text, Color color, bool head) { var t = Word(At(r, pad, 0, inner, 40), text, TextRow, color, TextAnchor.UpperLeft, head, false, true); t.lineSpacing = 1.1f; told.Add((t, head)); }
    }

    // ---------------------------------------------------------------- the story of the world

    class Tale { public string title = "", line = ""; public int after; public readonly List<string> parts = new(); public RectTransform page; public float over; }          // after: the chapter to win before the page is there; over: how far the text runs past its panel
    RectTransform legend; readonly List<Tale> tales = new(); int taleOpen, taleCount; System.Action legendShow;

    /// <summary>The pages of Resources/world.txt that the player may see: "# " title, "## " its one line, "? 29" there only once chapter 29 is won, then a paragraph a line.</summary>
    List<Tale> Told()
    {
        var all = new List<Tale>();
        foreach (var raw in (Resources.Load<TextAsset>("world") is { } file ? file.text : "").Split('\n'))
        {
            var line = raw.Trim(); if (line == "" || line.StartsWith("//")) continue;
            if (line.StartsWith("# ")) all.Add(new Tale { title = line[2..] }); else if (all.Count == 0) continue; else if (line.StartsWith("## ")) all[^1].line = line[3..]; else if (line.StartsWith("? ")) int.TryParse(line[2..], out all[^1].after); else all[^1].parts.Add(line);
        }
        all.RemoveAll(t => t.after > 0 && !StoryRun.Won(Chapters.FindIndex(c => c.place == t.after))); return all;
    }

    /// <summary>Only for checks: whether the part that waits for this chapter ("? 29" in the file) may be seen.</summary>
    public static bool TaleTold(int place) => StoryRun.Won(one.Chapters.FindIndex(c => c.place == place));

    /// <summary>The page "legend", out of the pause menu and the home screen: the story of the world from Resources/world.txt, in the look of a hero's story, over two columns like an open book. Each part has a page of its own and a tab in the row above the book, which holds any number of them (HudStrip.cs). It opens on the part that was read last.</summary>
    void Legend()
    {
        if (legend && Told().Count == taleCount) { legendShow(); return; }
        Forget("legend", ref legend);
        var all = Hall("Legend", out legend); Header(all, "legendback", Said("world"), () => Open(hub)); all = Middle(all);
        const float top = 218, high = 868; float wide = Broad - 80; tales.Clear(); tales.AddRange(Told()); taleCount = tales.Count;
        taleOpen = Mathf.Max(0, tales.FindIndex(t => t.title == PlayerPrefs.GetString("legend page", "")));
        var r = At(all, 40, top, wide, high); Flat(At(r, 0, 6, wide, high), Shade).Round(CornerM).Soft(32); Flat(At(r, 0, 0, wide, high), Color.white).Round(CornerM); Flat(At(r, wide / 2 - 1, 48, 2, high - 96), A(Hair, .5f));
        foreach (var tale in tales) Spread(r, tale, wide, high);
        System.Action<int> tabs = null;
        tabs = Strip(all, 40, top - 24 - StripTab, wide, tales.ConvertAll(t => t.title), "legendtab", i => { if (taleOpen == i) return; taleOpen = i; legendShow(); });
        legendShow = () => { for (int i = 0; i < tales.Count; i++) tales[i].page.gameObject.SetActive(i == taleOpen); tabs(taleOpen); if (taleOpen < tales.Count) PlayerPrefs.SetString("legend page", tales[taleOpen].title); }; legendShow();
    }

    /// <summary>One part of the world's story on the open book: its title and its one line at the left, the paragraphs over both columns.</summary>
    void Spread(RectTransform book, Tale tale, float wide, float high)
    {
        const float pad = 80, gap = 120, top = 48; float column = (wide - 2 * pad - gap) / 2, room = high - 2 * top, head = 74; var view = tale.page = At(book, 0, 0, wide, high); var r = At(view, 0, 0, wide, high); var told = new List<Text>();
        Word(At(r, pad, top, column, 56), tale.title, TextHead, new Color(.76f, .34f, .10f), TextAnchor.UpperLeft, true, false);
        if (tale.line != "") { var t = Word(At(r, pad, top + 66, column, 40), tale.line, TextNote, Lead, TextAnchor.UpperLeft, false, false, true); float own = t.preferredHeight; t.rectTransform.sizeDelta = new Vector2(column, own); head = 66 + own + 26; }
        foreach (var line in tale.parts) { var t = Word(At(r, pad, 0, column, 40), line, TextNote, Ink, TextAnchor.UpperLeft, false, false, true); t.lineSpacing = 1.1f; told.Add(t); }
        // Every part has the same letters, a little smaller only where it would not fit; the paragraphs stay in their order, the columns as even as that allows.
        var tall = new float[told.Count]; int cut = 0; float longest = 0;
        for (int size = TextNote; ; size -= 1)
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
        if (tale.over > 0) { Pushed(view, r, longest + 2 * top); tale.over = 0; }          // a page too long for the book is pushed up and down, nothing is lost
    }

    /// <summary>Only for checks: how many parts the world's story has, the words on the open one, and how far they run past the panel.</summary>
    public static (int parts, string words, float over) LegendState { get { if (one.tales.Count == 0) return (0, "", 0); var t = one.tales[one.taleOpen]; return (one.tales.Count, t.title + "\n" + t.line + "\n" + string.Join("\n", t.parts), t.over); } }

    // ---------------------------------------------------------------- only for checks

    /// <summary>Only for checks: these stories instead of those of the file; null: the file again. Call it away from the hero page.</summary>
    public static void TryStories(string text) { one.stories = text == null ? null : ReadStories(text); one.inStory = false; one.Forget("hero", ref one.book); }
    /// <summary>Only for checks: has the hero page its tabs, is the story shown, and how far does its text run past the panel.</summary>
    public static (bool tabs, bool shown, float over) StoryState => (one.storyTabs, one.storyTabs && one.inStory, one.storyOver);
}
