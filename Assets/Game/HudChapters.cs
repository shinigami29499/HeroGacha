using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Story mode (owner, 28 December 2026: "the chapters are read, with today's fights between them"): all chapters on one page, a column for each part, and the page on which one chapter is read, with the way on into the fight.
/// The words are the story lead's and stand in Resources/chapters.txt. A chapter opens when the fight before it is won (StoryRun); a locked one shows neither its name nor its words. A place with the mark "~ pending" waits for its text: it is seen with its number, cannot be opened and holds nothing back.
/// Two ways to count: everything inside (fights, saves, rules, scenes) counts the chapters with a fight from 0; the player reads the place in the file (Shown).</summary>
public partial class Hud
{
    class Chapter { public string part, title, hero, line; public int place; public bool pending; public readonly List<string> text = new(); }
    List<Chapter> chapters, tale; RectTransform chapterList, chapterPage; int chosen; float chapterOver;          // chapterOver: how far the text of the open chapter runs past its panel

    /// <summary>The chapters with a fight, in the order of the fights.</summary>
    List<Chapter> Chapters => chapters ??= Tale.FindAll(c => !c.pending);
    /// <summary>The number the player reads for the chapter of this fight.</summary>
    public static int Shown(int fight) => one && fight >= 0 && fight < one.Chapters.Count ? one.Chapters[fight].place : fight + 1;

    /// <summary>All places of the story in the order of time, those that still wait for their text too.</summary>
    List<Chapter> Tale
    {
        get
        {
            if (tale != null) return tale; tale = new(); string part = ""; Chapter c = null;
            foreach (var raw in (Resources.Load<TextAsset>("chapters") is { } file ? file.text : "").Split('\n'))
            {
                var line = raw.Trim(); if (line == "" || line.StartsWith("//")) continue;
                if (line.StartsWith("## ")) tale.Add(c = new Chapter { part = part, title = line[3..], place = tale.Count + 1 });
                else if (line.StartsWith("# ")) part = line[2..];
                else if (c == null) continue;
                else if (line.StartsWith("~")) c.pending = true;
                else if (line.StartsWith("= ")) c.hero = line[2..];
                else if (line.StartsWith("> ")) c.line = line[2..];
                else c.text.Add(line);
            }
            return tale;
        }
    }

    void TopBack(RectTransform all, string place, string title, System.Action act, bool dusk = false) { var r = Header(all, place, title, act, dusk); var way = r.GetComponentInChildren<Tap>(); Reach(way, 26, 28, 170, Finger); places[place + "area"] = (RectTransform)way.transform; }

    /// <summary>The chapter to go on with: the first open one whose fight is not won, or the last one when all are won.</summary>
    int Next_ { get { int at = 0; for (int i = 0; i < Chapters.Count; i++) if (StoryRun.Open(i)) { at = i; if (!StoryRun.Won(i)) break; } return at; } }

    /// <summary>The folder with the drawings of the hero whose chapter it is, null for a chapter without one. A hero who cannot fight yet has drawings all the same.</summary>
    static string Art(Chapter c) { if (c.hero == null) return null; var all = Everybody(); int job = all.FindIndex(j => Kit.Of(j).hero == c.hero); return job >= 0 ? Kit.Of(all[job]).art : c.hero.ToLowerInvariant(); }

    /// <summary>The left side of both pages: the hero whose chapter it is, or its number.</summary>
    void Front(RectTransform all, string page, int i)
    {
        var c = Chapters[i]; if (Art(c) is { } art) { Staged(all, page, c.hero, "Cards/" + art + "/stand", 330); return; }
        var r = Painted(all, 0, 680); Number(At(r, 40, 215, 620, 340), Shown(i).ToString(), Blocks_[c.part == Chapters[0].part ? 2 : 1].Item2, .5f); Slide(r, -70);
    }

    void ChapterList()
    {
        Forget("chapters", ref chapterList); var all = Hall("Chapters", out chapterList); if (Chapters.Count == 0) { TopBack(all, "chaptersback", "Story", () => Open(Back_("chapters"))); return; }
        int next = Next_; var now = Chapters[next]; Front(all, "chapters", next); TopBack(all, "chaptersback", "Story", () => Open(Back_("chapters")), !Standing && Art(now) != null);

        // The chapter to go on with: its name on a panel, and the one button of the page.
        const float PlateW = 620, PlateH = 226, PlateX = 350 / Size - PlateW / 2, ButtonY = PageH - MainH - 40, PlateY = ButtonY - PlateH - 40; OnTap(Flat(At(all, PlateX, Finger, PlateW, PlateY + PlateH - Finger), Clear), () => Read(next)); var plate = At(all, PlateX, PlateY, PlateW, PlateH);
        Flat(At(plate, 0, 0, PlateW, PlateH), A(Color.white, .9f)).Round(28);
        Word(At(plate, 0, 14, PlateW, 52), Said("fight.first", Shown(next)), 30, Fire, TextAnchor.MiddleCenter, true, false);
        Word(At(plate, 24, 72, PlateW - 48, 60), now.title, (int)Mathf.Min(44, 44 * (PlateW - 60) / Wide(now.title, 44)), Ink, TextAnchor.MiddleCenter, true, false);
        var line = Word(At(plate, 30, 134, PlateW - 60, 84), now.line, 30, Ink, TextAnchor.UpperCenter, false, false, true); while (line.preferredHeight > 84 && line.fontSize > 26) line.fontSize -= 1;
        Orange(all, PlateX + (PlateW - MainW) / 2, ButtonY, true, "chapternext", Said("go"), () => Read(next));

        // All chapters, a column for each part.
        const float From = 710 / Size, Gap = 20, Top = 190; var parts = new List<string>(); foreach (var c in Tale) if (!parts.Contains(c.part)) parts.Add(c.part);
        float wide = (PageW - 40 - From - (parts.Count - 1) * Gap) / parts.Count; var full = new int[parts.Count]; int most = 0; foreach (var part in parts) most = Mathf.Max(most, Tale.FindAll(c => c.part == part).Count); float high = Mathf.Min(300, (PageH - Top - 24) / Mathf.Max(1, most) - Gap), top = Mathf.Max(Top, (PageH - most * (high + Gap)) / 2 + 30);          // four in a column fit
        for (int n = 0; n < parts.Count; n++) { float x = From + n * (wide + Gap); Word(At(all, x, top - 82, wide, 60), parts[n], (int)Mathf.Min(36, 36 * wide / Wide(parts[n], 36)), Ink, TextAnchor.MiddleLeft, true, false); Flat(At(all, x, top - 20, wide, 4), Hair); }
        foreach (var c in Tale) { int column = parts.IndexOf(c.part); float x = From + column * (wide + Gap), y = top + full[column]++ * (high + Gap); if (c.pending) Waits(c, x, y, wide, high); else Card(Chapters.IndexOf(c), c, x, y, wide, high); }

        // A place that still waits for its text: quiet, and nothing to touch.
        void Waits(Chapter c, float x, float y, float w, float h)
        {
            var r = At(all, x, y, w, h); places["waits" + c.place] = r; Slide(r, 50); Flat(At(r, 0, 0, w, h), A(Plate, .38f)).Round(24); Number(At(r, 24, 20, 80, 36), c.place.ToString(), A(Lead, .7f));
            Word(At(r, 24, 66, w - 48, 46), c.title, 30, Lead, TextAnchor.UpperLeft, true, false); Word(At(r, 24, 114, w - 48, h - 130), c.line, 25, Lead, TextAnchor.UpperLeft, false, false, true);
        }

        void Card(int i, Chapter c, float x, float y, float w, float h)
        {
            var r = At(all, x, y, w, h); places["chapter" + i] = r; Slide(r, 50); bool shut = !StoryRun.Open(i); if (!shut) Flat(At(r, 0, 6, w, h), new Color(.1f, .1f, .18f, .22f)).Round(24).Soft(24); var plate = Flat(At(r, 0, 0, w, h), shut ? A(Plate, .7f) : A(Color.white, .96f)).Round(24);
            if (shut)
            {
                Number(At(r, 24, 20, 80, 36), c.place.ToString(), Lead); Sign(At(r, w / 2 - 28, 62, 56, 56), "lock", Lead); Word(At(r, 24, 134, w - 48, 90), Said("story.after", Shown(i - 1)), 27, Lead, TextAnchor.UpperCenter, false, false, true); return;
            }
            OnTap(plate, () => Read(i)); if (StoryRun.Won(i)) MenuSign(At(r, w - 68, 22, 44, 44), "check", Fire); else Waits_(r, w - 20, -10);
            Number(At(r, 24, 20, 80, 36), c.place.ToString(), Fire); var title = Word(At(r, 24, 64, w - 48, 90), c.title, 34, Ink, TextAnchor.UpperLeft, true, false, true); while (title.preferredHeight > 90 && title.fontSize > 28) title.fontSize -= 1;
            if (Art(c) is { } art)
            {
                // The face of the hero whose chapter it is, a small circle.
                const float Face = 100; var s = Draw(At(r, w - Face - 20, h - Face - 20, Face, Face), null, new Rect(0, 0, 1, 1), Color.white).Capsule(Face / 2);
                larges.Add(new Large { page = "chapters", on = s, file = "Cards/" + art + "/portrait", part = s.part, window = 1, old = () => OldFace(0, 1) });
            }
            if (i == next) Flat(At(r, 24, h - 26, 96, 6), Fire).Capsule(3);          // the chapter to go on with
        }
    }

    void Read(int i) { chosen = i; Open("chapter"); }

    void ChapterPage()
    {
        Forget("chapter", ref chapterPage); if (chosen < 0 || chosen >= Chapters.Count || !StoryRun.Open(chosen)) return; var c = Chapters[chosen];
        var all = Hall("Chapter", out chapterPage); Front(all, "chapter", chosen); if (Art(c) is { } art) { OnTap(Flat(At(all, 40, 180, 630 / Size, 700 / Size), Clear), () => ShowCard(c.hero, art)); CardWay(all, 79, PageH - 169, "chaptercard", c.hero, art); } TopBack(all, "chapterback", Said("fight.first", Shown(chosen)), () => Open("chapters"), !Standing && Art(c) != null);
        // The text on one soft panel, its name above it.
        const float wide = 1240, from = PageW - 40 - wide, high = PageH - MainH - 150, bar = 70, left = 56, column = wide - 2 * left, top = bar + 34, room = high - top - 34;
        var r = At(all, from, 40, wide, high); Slide(r, 50); var paper = Flat(At(r, 0, 0, wide, high), A(Color.white, .92f)).Round(28);
        Word(At(r, left, 22, column, bar - 6), c.title, 44, Ink, TextAnchor.MiddleLeft, true, false); Flat(At(r, left, bar + 18, 64, 5), Fire).Capsule(2.5f);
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
        float need = Mathf.Min(high, top + sum + 34), y = top; r.anchoredPosition = new Vector2(r.anchoredPosition.x, -40 - (high - need) / 2); paper.rectTransform.sizeDelta = new Vector2(wide, need);          // the panel is as high as its text, the rest is air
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
    /// <summary>Only for checks: how many places wait for their text, and the number shown for the first and the last fight.</summary>
    public static (int waiting, int first, int last) TaleState => (one.Tale.Count - one.Chapters.Count, Shown(0), Shown(one.Chapters.Count - 1));
}
