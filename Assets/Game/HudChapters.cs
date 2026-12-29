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

    void TopBack(RectTransform all, string place, string title, System.Action act, bool dusk = false) { var r = Header(all, place, title, act, dusk); var way = r.GetComponentInChildren<Tap>(); Reach(way, 26, 28, 170, Finger); places[place + "area"] = (RectTransform)way.transform; }

    /// <summary>The chapter to go on with: the first open one whose fight is not won, or the last one when all are won.</summary>
    int Next_ { get { int at = 0; for (int i = 0; i < Chapters.Count; i++) if (StoryRun.Open(i)) { at = i; if (!StoryRun.Won(i)) break; } return at; } }

    /// <summary>The folder with the drawings of the hero whose chapter it is, null for a chapter without one. A hero who cannot fight yet has drawings all the same.</summary>
    static string Art(Chapter c) { if (c.hero == null) return null; var all = Everybody(); int job = all.FindIndex(j => Kit.Of(j).hero == c.hero); return job >= 0 ? Kit.Of(all[job]).art : c.hero.ToLowerInvariant(); }

    /// <summary>The left side of both pages: the hero whose chapter it is, or its number on leaning blocks.</summary>
    void Front(RectTransform all, string page, int i)
    {
        var c = Chapters[i]; if (Art(c) is { } art) { Staged(all, page, c.hero, "Cards/" + art + "/stand", -280 / Size); return; }
        var (tone, deep) = Blocks_[c.part == Chapters[0].part ? 2 : 1]; var r = Painted(all, 0, 680); Flat(At(r, -110, 60, 860, 860), A(tone, .5f)).Round(430).Line(12);
        void Lean(float x, float y, float w, float h) => Flat(At(r, x, y, w, h), tone).Foot(deep).lean = h * .25f;
        Lean(20, 150, 560, 190); Lean(90, 365, 480, 230); Lean(-60, 620, 420, 200); Number(At(r, 40, 215, 620, 340), (i + 1).ToString(), Color.white, .5f); Slide(r, -70);
    }

    void ChapterList()
    {
        Forget("chapters", ref chapterList); var all = Hall("Chapters", out chapterList); if (Chapters.Count == 0) { TopBack(all, "chaptersback", "Story", () => Open(Back_("chapters"))); return; }
        int next = Next_; var now = Chapters[next]; Front(all, "chapters", next); TopBack(all, "chaptersback", "Story", () => Open(Back_("chapters")));

        // The chapter to go on with: its name on a panel, and the one button of the page.
        const float PlateW = 620, PlateH = 226, PlateX = 350 / Size - PlateW / 2, ButtonY = PageH - MainH - 40, PlateY = ButtonY - PlateH - 40; OnTap(Flat(At(all, PlateX, Finger, PlateW, PlateY + PlateH - Finger), Clear), () => Read(next)); var plate = At(all, PlateX, PlateY, PlateW, PlateH);
        Flat(At(plate, -10, -10, PlateW + 20, PlateH + 20), A(Color.white, .5f)).Cut(14); Flat(At(plate, 0, 0, PlateW, PlateH), A(Color.white, .96f)).Cut(8); Flat(At(plate, 0, 0, PlateW, 64), Ink).Cut(8);
        Word(At(plate, 0, 0, PlateW, 62), Said("fight.first", next + 1), 36, Color.white, TextAnchor.MiddleCenter, true, false);
        Word(At(plate, 24, 72, PlateW - 48, 60), now.title, (int)Mathf.Min(44, 44 * (PlateW - 60) / Wide(now.title, 44)), Ink, TextAnchor.MiddleCenter, true, false);
        var line = Word(At(plate, 30, 134, PlateW - 60, 84), now.line, 30, Ink, TextAnchor.UpperCenter, false, false, true); while (line.preferredHeight > 84 && line.fontSize > 26) line.fontSize -= 1;
        Orange(all, PlateX + (PlateW - MainW) / 2, ButtonY, true, "chapternext", Said("go"), () => Read(next));

        // All chapters, a column for each part.
        const float From = 710 / Size, Gap = 20, High = 300; var parts = new List<string>(); foreach (var c in Chapters) if (!parts.Contains(c.part)) parts.Add(c.part);
        float wide = (PageW - 40 - From - (parts.Count - 1) * Gap) / parts.Count; var full = new int[parts.Count]; int most = 0; foreach (var part in parts) most = Mathf.Max(most, Chapters.FindAll(c => c.part == part).Count); float top = Mathf.Max(118, (PageH - most * (High + Gap)) / 2 + 30);
        for (int n = 0; n < parts.Count; n++) { float x = From + n * (wide + Gap); Word(At(all, x, top - 82, wide, 60), parts[n], 36, Ink, TextAnchor.MiddleLeft, true, false); Flat(At(all, x, top - 20, wide, 4), Hair); }
        for (int i = 0; i < Chapters.Count; i++) { int column = parts.IndexOf(Chapters[i].part); Card(i, Chapters[i], From + column * (wide + Gap), top + full[column]++ * (High + Gap), wide, High); }

        void Card(int i, Chapter c, float x, float y, float w, float h)
        {
            var r = At(all, x, y, w, h); places["chapter" + i] = r; Slide(r, 50); bool shut = !StoryRun.Open(i); if (!shut) Flat(At(r, 0, 6, w, h), new Color(.1f, .1f, .18f, .22f)).Cut(12).Soft(24); var plate = Flat(At(r, 0, 0, w, h), shut ? Plate : A(Color.white, .96f)).Cut(12);
            if (shut)
            {
                Number(At(r, 24, 24, 80, 40), (i + 1).ToString(), Lead); Sign(At(r, w / 2 - 32, 84, 64, 64), "lock", Lead); Word(At(r, 24, 168, w - 48, 90), Said("story.after", i), 28, Lead, TextAnchor.UpperCenter, false, false, true); return;
            }
            OnTap(plate, () => Read(i)); if (StoryRun.Won(i)) MenuSign(At(r, w - 68, 22, 44, 44), "check", Fire); else Waits_(r, w - 20, -10);
            Number(At(r, 24, 24, 80, 40), (i + 1).ToString(), Fire); var title = Word(At(r, 24, 84, w - 48, 90), c.title, 36, Ink, TextAnchor.UpperLeft, true, false, true); while (title.preferredHeight > 90 && title.fontSize > 28) title.fontSize -= 1;
            if (Art(c) is { } art)
            {
                // The face of the hero whose chapter it is, a small square.
                const float Face = 130; var s = Draw(At(r, w - Face - 20, h - Face - 20, Face, Face), null, new Rect(0, 0, 1, 1), Color.white).Cut(8);
                larges.Add(new Large { page = "chapters", on = s, file = "Cards/" + art + "/portrait", part = s.part, window = 1, old = () => OldFace(0, 1) }); Flat(At(r, w - Face - 20, h - Face - 20, Face, Face), Ink).Cut(8).Line(3);
            }
            if (i == next) Flat(At(r, 0, 0, w, h), Fire).Cut(12).Line(6);
        }
    }

    void Read(int i) { chosen = i; Open("chapter"); }

    void ChapterPage()
    {
        Forget("chapter", ref chapterPage); if (chosen < 0 || chosen >= Chapters.Count || !StoryRun.Open(chosen)) return; var c = Chapters[chosen];
        var all = Hall("Chapter", out chapterPage); Front(all, "chapter", chosen); if (Art(c) is { } art) { OnTap(Flat(At(all, 40, 180, 630 / Size, 700 / Size), Clear), () => ShowCard(c.hero, art)); CardWay(all, 79, PageH - 169, "chaptercard", c.hero, art); } TopBack(all, "chapterback", Said("fight.first", chosen + 1), () => Open("chapters"));
        // The text on a white panel, its name on the dark bar.
        const float wide = 1240, from = PageW - 40 - wide, high = PageH - MainH - 150, bar = 70, left = 56, column = wide - 2 * left, top = bar + 34, room = high - top - 34;
        var r = At(all, from, 40, wide, high); Slide(r, 50); var rim = Flat(At(r, -10, -10, wide + 20, high + 20), A(Color.white, .5f)).Cut(14); var paper = Flat(At(r, 0, 0, wide, high), A(Color.white, .96f)).Cut(8); Flat(At(r, 0, 0, wide, bar), Ink).Cut(8);
        Word(At(r, 0, 0, wide, bar - 2), c.title, 40, Color.white, TextAnchor.MiddleCenter, true, false);
        var told = new List<Text>();
        Text Line(string words, Color color, bool thick) { var t = Word(At(r, left, 0, column, 40), words, 34, color, TextAnchor.UpperLeft, thick, false, true); t.lineSpacing = 1.1f; told.Add(t); return t; }
        Line(c.line, new Color(.76f, .34f, .10f), true); foreach (var p in c.text) Line(p, Ink, false);
        // The largest letters with which the whole chapter fits.
        var tall = new float[told.Count]; float sum = 0;
        for (int size = 34; ; size -= 2)
        {
            sum = 0; for (int i = 0; i < told.Count; i++) { told[i].fontSize = size; tall[i] = told[i].preferredHeight; sum += tall[i] + (i < told.Count - 1 ? size * .8f : 0); }
            if (sum <= room || size <= 26) break;
        }
        float need = Mathf.Min(high, top + sum + 34), y = top; r.anchoredPosition = new Vector2(r.anchoredPosition.x, -40 - (high - need) / 2); rim.rectTransform.sizeDelta = new Vector2(wide + 20, need + 20); paper.rectTransform.sizeDelta = new Vector2(wide, need);          // the panel is as high as its text, the rest is air
        for (int i = 0; i < told.Count; i++) { var at = told[i].rectTransform; at.anchoredPosition = new Vector2(left, -y); at.sizeDelta = new Vector2(column, tall[i]); y += tall[i] + told[i].fontSize * .8f; }
        chapterOver = sum - room;
        StoryRun.MarkRead(chosen);          // the whole chapter stands on this one page

        // On into the fight.
        int fight = chosen; Orange(all, PageW - 40 - MainW, PageH - MainH - 40, true, "chapterfight", "Fight", () => ToFight(fight));
        string rule = Rule_(chosen), says = Has(rule) ? Said(rule) : ""; const float room_ = PageW - 40 - MainW - 30 - from; var fresh = Word(At(all, from, PageH - 176, room_, 96), says, 32, Ink, TextAnchor.MiddleLeft, true, false, true); while (fresh.preferredHeight > 96 && fresh.fontSize > 28) fresh.fontSize -= 1;          // what is new in this fight
        Word(At(all, from, PageH - 78, room_, 44), Said("story.rounds", StoryRun.Rounds(chosen)), 28, Lead, TextAnchor.MiddleLeft, true, false);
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
