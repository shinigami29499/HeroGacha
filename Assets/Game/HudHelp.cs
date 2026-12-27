using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The help book. What it says comes from Resources/help.txt:
/// "# Classes" starts a chapter, "## Warrior | melee" a card (title and a short tag, the tag may be missing),
/// "Label: text" is a line of the card, a line without ": " a plain note; blank lines stand between the cards.
/// A chapter without a card is left out, so a chapter that is not written yet does not show.</summary>
public partial class Hud
{
    class HelpChapter { public string title; public readonly List<HelpCard> cards = new(); }
    class HelpCard { public string title, tag; public readonly List<(string label, string text)> lines = new(); }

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
            string line = raw.Trim(); if (line == "") continue;
            if (line.StartsWith("## "))
            {
                if (chapter == null) continue; int bar = line.IndexOf('|');
                card = new HelpCard { title = line.Substring(3, (bar < 0 ? line.Length : bar) - 3).Trim(), tag = bar < 0 ? "" : line.Substring(bar + 1).Trim() }; chapter.cards.Add(card);
            }
            else if (line.StartsWith("# ")) { chapter = new HelpChapter { title = line.Substring(2).Trim() }; card = null; book.Add(chapter); }
            else if (card != null) { int cut = LabelEnd(line); card.lines.Add(cut < 0 ? ("", line) : (line.Substring(0, cut), line.Substring(cut + 2).Trim())); }
        }
        book.RemoveAll(c => c.cards.Count == 0); return book;
    }

    /// <summary>Where the first ": " stands that is not inside a mark like [stun:Stuns], or -1.</summary>
    static int LabelEnd(string line)
    {
        int open = 0;
        for (int i = 0; i + 1 < line.Length; i++)
        {
            if (line[i] == '[') open++; else if (line[i] == ']') open--;
            else if (open == 0 && line[i] == ':' && line[i + 1] == ' ') return i;
        }
        return -1;
    }
}
