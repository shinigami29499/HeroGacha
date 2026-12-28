using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Story mode (owner, 28 December 2026: "the chapters are read, with today's fights between them"): all chapters on one page, a column for each part, and the page on which one chapter is read, with the way on into the fight.
/// The words are the story lead's and stand in Resources/chapters.txt. A chapter opens when the fight before it is won (StoryRun); a locked one shows neither its name nor its words.</summary>
public partial class Hud
{
    class Chapter { public string part, title, hero, line; public readonly List<string> text = new(); }
    List<Chapter> chapters; RectTransform chapterList, chapterPage; int chosen; float chapterOver;          // chapterOver: how far the text of the open chapter runs past its panel

    List<Chapter> Chapters
    {
        get
        {
            if (chapters != null) return chapters; chapters = new(); string part = ""; Chapter c = null;
            foreach (var raw in (Resources.Load<TextAsset>("chapters") is { } file ? file.text : "").Split('\n'))
            {
                var line = raw.Trim(); if (line == "" || line.StartsWith("//")) continue;
                if (line.StartsWith("## ")) chapters.Add(c = new Chapter { part = part, title = line[3..] });
                else if (line.StartsWith("# ")) part = line[2..];
                else if (c == null) continue;
                else if (line.StartsWith("= ")) c.hero = line[2..];
                else if (line.StartsWith("> ")) c.line = line[2..];
                else c.text.Add(line);
            }
            return chapters;
        }
    }

    void TopBack(RectTransform all, string place, string title, System.Action act) { var r = Header(all, place, title, act); var way = r.GetComponentInChildren<Tap>(); Reach(way, 26, 28, 170, 144); places[place + "area"] = (RectTransform)way.transform; }

    void ChapterList()
    {
        Forget("chapters", ref chapterList); var all = Hall("Chapters", out chapterList); TopBack(all, "chaptersback", "Story", () => Open(Back_("chapters")));
        const float wide = 596, gap = 26, high = 270, top = 212; var parts = new List<string>(); var full = new List<int>();
        for (int i = 0; i < Chapters.Count; i++)
        {
            var c = Chapters[i]; int column = parts.IndexOf(c.part);
            if (column < 0) { column = parts.Count; parts.Add(c.part); full.Add(0); Word(At(all, 40 + column * (wide + gap), 130, wide, 60), c.part, 40, Ink, TextAnchor.MiddleLeft, true, false); Flat(At(all, 40 + column * (wide + gap), 194, wide, 4), Hair); }
            Card(all, i, c, 40 + column * (wide + gap), top + full[column]++ * (high + 20), wide, high);
        }

        void Card(RectTransform on, int i, Chapter c, float x, float y, float w, float h)
        {
            var r = At(on, x, y, w, h); places["chapter" + i] = r; Flat(At(r, 0, 8, w, h), new Color(.1f, .1f, .18f, .26f)).Cut(24).Soft(26); bool shut = !StoryRun.Open(i); var plate = Flat(At(r, 0, 0, w, h), shut ? Plate : Color.white).Cut(24);
            if (shut)
            {
                Number(At(r, 28, 26, 80, 34), (i + 1).ToString(), Lead); Sign(At(r, w / 2 - 32, 82, 64, 64), "lock", Lead); Word(At(r, 28, 170, w - 56, 40), Said("story.after", i), 28, Lead, TextAnchor.MiddleCenter, false, false); return;
            }
            OnTap(plate, () => Read(i)); if (StoryRun.Won(i)) MenuSign(At(r, 96, 20, 44, 44), "check", Fire); else Waits_(r, -10, -10);
            float inner = w - 56; int job = Everybody().FindIndex(j => Kit.Of(j).hero == c.hero); string art = job >= 0 ? Kit.Of(Everybody()[job]).art : c.hero?.ToLowerInvariant();          // a hero who cannot fight yet has a card all the same
            if (art != null)
            {
                // The card of the hero whose chapter it is, cut to a strip at the right.
                const float strip = 190; inner -= strip - 16; var s = Draw(At(r, w - strip - 8, 8, strip, h - 16), null, new Rect(0, 0, 1, 1), Color.white).Cut(18);
                larges.Add(new Large { page = "chapters", on = s, file = "Cards/" + art + "/portrait", part = s.part, window = strip / (h - 16), old = () => OldFace(0, strip / (h - 16)) });
            }
            Number(At(r, 28, 26, 80, 34), (i + 1).ToString(), Fire);
            var title = Word(At(r, 28, 70, inner, 50), c.title, 40, Ink, TextAnchor.UpperLeft, true, false); while (title.preferredWidth > inner && title.fontSize > 30) title.fontSize -= 2;
            var said = Word(At(r, 28, 132, inner, h - 150), c.line, 30, Lead, TextAnchor.UpperLeft, false, false, true); while (said.preferredHeight > h - 150 && said.fontSize > 24) said.fontSize -= 2;
        }
    }

    void Read(int i) { chosen = i; Open("chapter"); }

    void ChapterPage()
    {
        Forget("chapter", ref chapterPage); if (chosen < 0 || chosen >= Chapters.Count || !StoryRun.Open(chosen)) return; var c = Chapters[chosen];
        var all = Hall("Chapter", out chapterPage); TopBack(all, "chapterback", c.title, () => Open("chapters"));
        const float wide = 1840, high = 752, column = 1420, left = (wide - column) / 2, top = 44, room = high - 2 * top;
        var r = At(all, 40, 130, wide, high); Flat(At(r, 0, 6, wide, high), new Color(.1f, .1f, .18f, .3f)).Round(16).Soft(32); Flat(At(r, 0, 0, wide, high), Color.white).Round(16);
        var told = new List<Text>();
        Text Line(string words, Color color, bool thick) { var t = Word(At(r, left, 0, column, 40), words, 38, color, TextAnchor.UpperLeft, thick, false, true); t.lineSpacing = 1.1f; told.Add(t); return t; }
        Line(c.line, new Color(.76f, .34f, .10f), true); foreach (var p in c.text) Line(p, Ink, false);
        // The largest letters with which the whole chapter fits.
        var tall = new float[told.Count]; float sum = 0;
        for (int size = 38; ; size -= 2)
        {
            sum = 0; for (int i = 0; i < told.Count; i++) { told[i].fontSize = size; tall[i] = told[i].preferredHeight; sum += tall[i] + (i < told.Count - 1 ? size * .8f : 0); }
            if (sum <= room || size <= 28) break;
        }
        float y = top + Mathf.Max(0, (room - sum) / 2);
        for (int i = 0; i < told.Count; i++) { var at = told[i].rectTransform; at.anchoredPosition = new Vector2(left, -y); at.sizeDelta = new Vector2(column, tall[i]); y += tall[i] + told[i].fontSize * .8f; }
        chapterOver = sum - room;
        StoryRun.MarkRead(chosen);          // the whole chapter stands on this one page

        // On into the fight.
        int fight = chosen; Orange(all, 1920 - 40 - MainW, 908, true, "chapterfight", "Fight", () => ToFight(fight));
        string rule = Rule_(chosen); if (Has(rule)) { string says = Said(rule); Word(At(all, 40, 902, 1920 - 80 - MainW - 30, 50), says, (int)Mathf.Min(34, 34 * 1330 / Wide(says, 34)), Ink, TextAnchor.MiddleRight, true, false); }          // what is new in this fight
        Word(At(all, 1920 - 40 - MainW - 420, 958, 390, 50), Said("story.rounds", StoryRun.Rounds(chosen)), 34, Lead, TextAnchor.MiddleRight, true, false);
    }

    /// <summary>The key of the line that says what is new in this fight. Where all enemies hunt one hero (chapter 7), "your healer" is only right if the healer is the one they hunt (Trial.Hunted).</summary>
    static string Rule_(int chapter)
    {
        string key = "rule." + (chapter + 1); if (!Trial.Of(chapter).hunted) return key; bool healer = false, first = false; foreach (var j in Progress.Fielded()) { healer |= j == Job.Healer; first |= j == Job.Assassin; }
        return healer && !first ? key : key + ".other";
    }

    /// <summary>Only for checks: how many chapters there are, and how far the text of the open one runs past its panel.</summary>
    public static (int all, float over) ChapterState => (one.Chapters.Count, one.chapterOver);
}
