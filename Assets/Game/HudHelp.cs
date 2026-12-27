using System;
using System.Collections.Generic;
using UnityEngine;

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
