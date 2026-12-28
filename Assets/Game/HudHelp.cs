using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The help book. What it says comes from Resources/help.txt:
/// "# classes Classes" starts a chapter (id, title), "## Warrior | warrior" a card (title and a sign of Hud.Names, the sign may be missing),
/// "- One fact." is a line of the card and may hold the marks of the skill texts ([stun:Stuns], @domestun); every other line is passed over.
/// A chapter without a card is left out, so a chapter that is not written yet does not show.</summary>
public partial class Hud
{
    class HelpChapter { public string id, title; public readonly List<HelpCard> cards = new(); }
    class HelpCard { public string title, sign; public readonly List<string> lines = new(); }

    List<HelpChapter> helpBook; int helpAt;

    /// <summary>All chapters, read once. None: there is no help book, and no way to it is to be shown.</summary>
    List<HelpChapter> HelpBook => helpBook ??= ReadHelp(Resources.Load<TextAsset>("help") is { } file ? file.text : "");

    /// <summary>The chapter that is open; a number out of range means the first or the last one. Null without a book.</summary>
    HelpChapter Chapter(int at) { if (HelpBook.Count == 0) return null; helpAt = Math.Clamp(at, 0, HelpBook.Count - 1); return HelpBook[helpAt]; }

    // ---------------------------------------------------------------- the page

    // The chapters stand at the left, the cards in one column beside them (owner, 27 December 2026: "A but only 1 col"). What can be dragged reaches to the lower edge.
    static readonly Rect HelpRoom = new(476, 128, 1420, 952);
    const float HelpWide = 1040;
    bool HelpWay => HelpBook.Count > 0;

    RectTransform help, helpBack, helpCards; CanvasGroup helpFade; (Vector2, float) helpBuilt; string helpFrom = "pause";
    readonly List<(Slab plate, Slab edge, Text word)> helpTabs = new();

    /// <summary>Only for checks: how many chapters, which one is open, its title and how many cards it has.</summary>
    public static (int chapters, int at, string title, int cards) Helped => one.HelpBook.Count == 0 ? default : (one.HelpBook.Count, one.helpAt, one.HelpBook[one.helpAt].title, one.HelpBook[one.helpAt].cards.Count);

    /// <summary>The way from the page of a hero: a round button left of the team positions.</summary>
    void HelpButton(RectTransform all) { var r = At(all, 1386, 28, 64, 64); places["helphero"] = r; Flat(r, Color.white).Capsule(32); Flat(At(r, 0, 0, 64, 64), Hair).Capsule(32).Line(1.5f); Word(At(r, 0, 0, 64, 64), "?", 34, Fire, TextAnchor.MiddleCenter, true, false); OnTap(Flat(At(r, -8, -20, 80, 104), Clear), () => Open("help")); }

    void Help()
    {
        var size = (((RectTransform)pages).rect.size, pages.GetComponent<Canvas>().scaleFactor); if (help && helpBuilt == size || !HelpWay) return; Forget("help", ref help); helpBuilt = size; ruler = Prose.Ruler(plain, heavy, size.scaleFactor);
        var all = Hall("Help", out help); helpBack = Header(all, "helpback", "Help", () => Open(helpFrom)); helpTabs.Clear();
        for (int i = 0; i < HelpBook.Count; i++)
        {
            int k = i; var at = new Rect(70, 160 + i * 104, 380, 84); var r = At(all, at.x, at.y, at.width, at.height); places["chapter" + i] = r; var plate = Flat(At(r, 0, 0, at.width, at.height), Color.white).Capsule(at.height / 2); var edge = Flat(At(r, 0, 0, at.width, at.height), Hair).Capsule(at.height / 2).Line(1.5f);
            helpTabs.Add((plate, edge, Word(At(r, 0, 0, at.width, at.height), HelpBook[i].title, 30, Ink, TextAnchor.MiddleCenter, true, false))); OnTap(Flat(At(r, 0, 0, at.width, at.height), Clear), () => { if (k != helpAt) HelpPick(k, false); });
        }
        helpCards = At(all, HelpRoom.x, HelpRoom.y, HelpRoom.width, HelpRoom.height); HelpPick(helpAt, true);
    }

    /// <summary>Another chapter: its tab turns orange and its cards come softly (now: at once, with the page).</summary>
    void HelpPick(int at, bool now)
    {
        var chapter = Chapter(at); for (int i = 0; i < helpTabs.Count; i++) { bool on = i == helpAt; var (plate, edge, word) = helpTabs[i]; plate.color = on ? Fire : Color.white; edge.enabled = !on; word.color = on ? Color.white : Ink; }
        foreach (Transform old in helpCards) Destroy(old.gameObject); var area = HelpRoom; var view = At(helpCards, 0, 0, area.width, area.height); helpFade = view.gameObject.AddComponent<CanvasGroup>(); helpFade.alpha = now ? 1 : 0; Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); places["helpview"] = view;
        // A list made anew: every chapter starts at the top.
        var long_ = At(view, 0, 0, area.width, area.height); float low = 16; foreach (var card in chapter.cards) low += HelpDraw(long_, card, (area.width - HelpWide) / 2, low, HelpWide) + 20;
        long_.sizeDelta = new Vector2(area.width, Mathf.Max(area.height, low + 20));
        var push = view.gameObject.AddComponent<ScrollRect>(); push.content = long_; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped;
    }

    /// <summary>One card: the title with its sign, below it the lines with the colours of their words. Returns its height.</summary>
    float HelpDraw(RectTransform on, HelpCard card, float x, float y, float w)
    {
        const float head = 84, left = 34, size = 28, between = 10; var kit = Kit.Of(shown); var laid = new List<Passage>(); float high = head + 14;
        foreach (string line in card.lines) { var p = Passage.Lay(line, kit, w - left - 26, size, ruler, flat: true); for (int i = 0; i < p.runs.Count; i++) { var run = p.runs[i]; run.color = OnPaper(run.color); p.runs[i] = run; } laid.Add(p); high += p.high + between; }
        var r = At(on, x, y, w, high); Flat(At(r, 0, 5, w, high), new Color(.1f, .1f, .18f, .16f)).Round(14).Soft(22); Flat(At(r, 0, 0, w, high), Color.white).Round(14); Flat(At(r, 0, 18, 7, 48), Fire);
        Word(At(r, left, 18, w - left - 80, 48), card.title, 32, Ink, thick: true, dark: false); if (card.sign != "") Sign(At(r, w - 66, 22, 40, 40), card.sign, Lead);
        float top = head; foreach (var p in laid) { foreach (bool thick in new[] { false, true }) { var t = At(r, left, top, p.wide, p.high); var prose = t.gameObject.AddComponent<Prose>(); prose.Say(p, thick ? heavy : plain, thick); prose.raycastTarget = false; } top += p.high + between; }
        return high;
    }

    /// <summary>The colours of the words are made for dark cards. On white: the plain ones dark, the others deeper.</summary>
    static Color OnPaper(Color c)
    {
        float most = Mathf.Max(c.r, Mathf.Max(c.g, c.b)), least = Mathf.Min(c.r, Mathf.Min(c.g, c.b)); if (most - least < .15f) return Ink;
        var d = new Color(c.r - least * .7f, c.g - least * .7f, c.b - least * .7f); float k = Mathf.Min(1, .34f / (.3f * d.r + .59f * d.g + .11f * d.b)); return new Color(d.r * k, d.g * k, d.b * k);
    }

    /// <summary>Every picture: the cards of a newly chosen chapter come in.</summary>
    void Helping() { if (helpFade && helpFade.alpha < 1) helpFade.alpha = Mathf.MoveTowards(helpFade.alpha, 1, Tick * 5); }

    // ---------------------------------------------------------------- the file

    static List<HelpChapter> ReadHelp(string text)
    {
        var book = new List<HelpChapter>(); HelpChapter chapter = null; HelpCard card = null;
        foreach (string raw in text.Split('\n'))
        {
            string line = raw.Trim();
            if (line.StartsWith("## "))
            {
                if (chapter == null) continue; int bar = line.IndexOf('|');
                card = new HelpCard { title = line.Substring(3, (bar < 0 ? line.Length : bar) - 3).Trim(), sign = bar < 0 ? "" : line.Substring(bar + 1).Trim() }; chapter.cards.Add(card);
            }
            else if (line.StartsWith("# "))
            {
                string head = line.Substring(2).Trim(); int gap = head.IndexOf(' ');
                chapter = new HelpChapter { id = gap < 0 ? head : head.Substring(0, gap), title = gap < 0 ? head : head.Substring(gap + 1).Trim() }; card = null; book.Add(chapter);
            }
            else if (line.StartsWith("- ")) card?.lines.Add(line.Substring(2).Trim());
        }
        book.RemoveAll(c => c.cards.Count == 0); return book;
    }
}
