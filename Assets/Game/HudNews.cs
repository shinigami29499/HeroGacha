using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The patch notes (Notes.cs), arranged as in the ShinigaCim app: a page with every version as a ticket in one row to push, the chosen one in its colour and a little tilted, below it its changes, first two, then all of them;
/// and once after an update a sheet over the pause menu. Everything comes from the data inside the game; without any the ways to it are hidden.</summary>
public partial class Hud
{
    const int Few_ = 2; const float NoteWide = 1180, NoteTop = 290, TicketHigh = 68;
    class Ticket { public Notes.Note note; public RectTransform at; public Slab plate; public Text name; public float x, wide; }
    readonly List<Ticket> tickets = new(); RectTransform news, noteAt, strip, sheet, newsWay; Slab notePlate; CanvasGroup noteFade, sheetFade; Notes.Note told_; bool whole, sheetGoes; float glide = -1; string newsTitle = "What's new";
    IReadOnlyList<Notes.Note> shelf; static IReadOnlyList<Notes.Note> played;          // played: only for checks, instead of the notes of the game

    static IReadOnlyList<Notes.Note> Past => played ?? Notes.All;

    /// <summary>Opens the page with these versions, the newest first.</summary>
    static void Tell(IReadOnlyList<Notes.Note> notes, string title) { if (!one || notes.Count == 0) return; one.shelf = notes; one.newsTitle = title; Open("news"); }

    /// <summary>The way to the page, in the upper right corner of the pause menu. Only there if there is something to read.</summary>
    void NewsWay(Transform p, float w)
    {
        const float wide = 220, high = 54; newsWay = At(p, w - 50 - wide, 26, wide, high); places["whatsnew"] = newsWay; Flat(newsWay, Color.white).Capsule(high / 2); Flat(At(newsWay, 0, 0, wide, high), Hair).Capsule(high / 2).Line(1.5f); Word(At(newsWay, 0, 0, wide, high), "What's new", 25, Ink, TextAnchor.MiddleCenter, dark: false);
        OnTap(Flat(At(newsWay, -10, -14, wide + 20, high + 24), Clear), () => Tell(Past, "What's new"));
    }

    // ---------------------------------------------------------------- the page

    void News()
    {
        shelf ??= Past; Forget("news", ref news); tickets.Clear(); var all = Hall("News", out news); Header(all, "newsback", newsTitle, () => Open("pause")); float half = ((RectTransform)pages).rect.width / all.localScale.x / 2, left = half - NoteWide / 2;
        // The row reaches over the whole glass, so that nothing has to be cut off. The bites in the tickets have the colour of the band.
        var view = At(all, 960 - half, 124, half * 2, 128); Flat(view, Paper).raycastTarget = true; Flat(At(all, 960 - half, 124, half * 2, 1.5f), A(Hair, .6f)); Flat(At(all, 960 - half, 252, half * 2, 1.5f), A(Hair, .6f));
        strip = At(view, 0, 0, half * 2, 128); float x = left;
        foreach (var n in shelf)
        {
            float w = Mathf.Max(124, Wide(n.name, 28) + 60); var r = Box(strip, new Vector2(0, .5f), x + w / 2, 0, w, TicketHigh); var t = new Ticket { note = n, at = r, x = x, wide = w, plate = Flat(At(r, 0, 0, w, TicketHigh), Color.white).Round(14) }; places["ticket" + n.build] = r;
            foreach (float side in new[] { 0, w }) Flat(At(r, side - 8, TicketHigh / 2 - 8, 16, 16), Paper).Round(8); t.name = Word(At(r, 0, 0, w, TicketHigh), n.name, 28, Ink, TextAnchor.MiddleCenter, true, false);
            var tap = Flat(At(r, -7, -20, w + 14, TicketHigh + 40), Clear); OnTap(tap, () => { if (told_ != t.note) Pick_(t, false); }); tap.GetComponent<Tap>().late = true; tickets.Add(t); x += w + 16;
        }
        strip.sizeDelta = new Vector2(Mathf.Max(half * 2, x - 16 + left), 128); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = strip; push.viewport = view; push.vertical = false; push.scrollSensitivity = 40;
        var card = At(all, 960 - NoteWide / 2, NoteTop, NoteWide, 100); noteAt = card; notePlate = Flat(At(card, 0, 0, NoteWide, 100), Color.white).Round(20); whole = false; Pick_(tickets[0], true);
    }

    void Pick_(Ticket t, bool now)
    {
        told_ = t.note; whole = false; glide = Mathf.Clamp(t.x + t.wide / 2 - ((RectTransform)strip.parent).rect.width / 2, 0, strip.sizeDelta.x - ((RectTransform)strip.parent).rect.width); if (now) glide = -1;
        foreach (var o in tickets) { bool on = o == t; o.plate.color = on ? o.note.tone : Color.Lerp(Paper, o.note.tone, .2f); o.name.color = on ? Color.white : Ink; if (now) Tilt(o, 1); } Note_();
    }
    void Tilt(Ticket t, float part) { bool on = t.note == told_; float s = Mathf.Lerp(t.at.localScale.x, on ? 1.08f : 1, part); t.at.localScale = new Vector3(s, s, 1); t.at.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(0, 4, (s - 1) / .08f)); }

    /// <summary>The changes of the chosen version, numbered.</summary>
    void Note_()
    {
        if (noteFade) Destroy(noteFade.gameObject); var r = At(noteAt, 0, 0, NoteWide, 100); noteFade = r.gameObject.AddComponent<CanvasGroup>(); noteFade.alpha = 0; int all = told_.lines.Count, seen = whole ? all : Mathf.Min(Few_, all), more = all - Few_; const float foot = 88;
        float y = 30, size = Lines(told_.lines, NoteWide - 140, 30, 1040 - NoteTop - 60 - (more > 0 ? foot : 0), out var rows);          // measured with all of them, so that the letters keep their size when the rest is shown
        for (int i = 0; i < seen; i++)
        {
            var n = Flat(Box(r, Corner, 56, -y - 22, 46, 46), told_.tone).Round(13); n.transform.localRotation = Quaternion.Euler(0, 0, i % 2 == 0 ? 8 : -7); Word(At(n.transform, 0, 0, 46, 46), (i + 1).ToString(), 25, Color.white, TextAnchor.MiddleCenter, true, false);
            float h = Tall(rows[i], size); Word(At(r, 104, y + 22 - size * .64f, NoteWide - 140, h), rows[i], (int)size, Ink, TextAnchor.UpperLeft, dark: false); y += Mathf.Max(46, h) + Apart_;
        }
        y += 30 - Apart_; places.Remove("newsmore");
        if (more > 0)
        {
            string text = whole ? "Show less" : more == 1 ? "1 more change" : more + " more changes"; float w = Wide(text, 26) + 96; var b = At(r, 104, y - 8, w, 62); places["newsmore"] = b; Flat(b, Color.white).Round(31); Word(At(b, 30, 0, w, 62), text, 26, Ink, dark: false);
            // The arrow: two short lines.
            var arrow = Box(b, Corner, w - 38, -31, 20, 20); if (whole) arrow.localRotation = Quaternion.Euler(0, 0, 180); foreach (int s in new[] { -1, 1 }) Flat(Box(arrow, Mid, s * 4.6f, 0, 14, 3.4f), Lead).Round(1.7f).transform.localRotation = Quaternion.Euler(0, 0, s * 45);
            OnTap(Flat(At(b, -8, -10, w + 16, 82), Clear), () => { whole = !whole; Note_(); }); y += foot - 8;
        }
        noteAt.sizeDelta = r.sizeDelta = notePlate.rectTransform.sizeDelta = new Vector2(NoteWide, y); notePlate.color = Color.Lerp(Color.white, told_.tone, .11f); notePlate.SetAllDirty();
    }
    const float Apart_ = 16;
    static float Tall(string text, float size) { int n = 1; foreach (char c in text) if (c == '\n') n++; return n * size * 1.27f; }

    /// <summary>Breaks all lines at this width, in the largest letters with which they fit into this height.</summary>
    float Lines(List<string> lines, float wide, float size, float high, out List<string> rows)
    {
        for (; ; size -= 2) { rows = new(); float y = 0; foreach (string l in lines) { string s = Break(l, wide, size); rows.Add(s); y += Mathf.Max(46, Tall(s, size)) + Apart_; } if (y <= high || size <= 18) return size; }
    }
    /// <summary>Breaks a text at its spaces; a word longer than a row is broken inside. most: no more rows than this, the last one then ends with dots.</summary>
    string Break(string text, float wide, float size, int most = 99)
    {
        var done = new StringBuilder(); string row = ""; int n = 1;
        foreach (string word in text.Split(' '))
        {
            string w = word; if (row != "" && Wide(row + " " + w, size) <= wide) { row += " " + w; continue; }
            if (row != "") { if (n == most) return done + Dots(row, wide, size); done.Append(row).Append('\n'); n++; row = ""; }
            while (w.Length > 1 && Wide(w, size) > wide) { int k = w.Length - 1; while (k > 1 && Wide(w.Substring(0, k), size) > wide) k--; if (n == most) return done + Dots(w.Substring(0, k), wide, size); done.Append(w, 0, k).Append('\n'); n++; w = w.Substring(k); } row = w;
        }
        return done + row;
    }
    string Dots(string row, float wide, float size) { while (row.Length > 1 && Wide(row + "...", size) > wide) row = row.Substring(0, row.Length - 1); return row.TrimEnd(' ', ',', '.') + "..."; }

    // ---------------------------------------------------------------- once after an update

    /// <summary>The pause menu was opened: is there something new to tell? Never while a check runs, it would lie over the buttons.</summary>
    void Fresh_() { newsWay.gameObject.SetActive(Past.Count > 0); if (!sheet && Notes.New is { } n && !FindAnyObjectByType<Autopilot>()) Sheet_(n); }

    void Sheet_(Notes.Note note)
    {
        const float w = 1000; float size = Lines(note.lines, w - 170, 28, 640, out var rows), text = 0; foreach (string s in rows) text += Tall(s, size) + Apart_; float h = 186 + text + 136;
        sheet = Whole(menu, "Sheet"); sheetFade = sheet.gameObject.AddComponent<CanvasGroup>(); sheetFade.alpha = 0; sheetGoes = false; Flat(sheet, new Color(.05f, .06f, .10f, .45f)).raycastTarget = true; var p = Box(sheet, Mid, 0, 0, w, h);
        Flat(At(p, 0, 0, w, h), new Color(0, 0, .04f, .5f)).Round(14).Soft(46); Flat(At(p, 0, 0, w, h), Paper).Round(14).Foot(new Color(.86f, .87f, .89f)); Flat(At(p, 12, 12, w - 24, h - 24), A(Hair, .55f)).Round(9).Line(1.5f); Word(At(p, 0, 30, w, 48), "What's new", 38, Ink, TextAnchor.MiddleCenter, true, false); Divider(p, 92, w - 72);
        string name = "Version " + note.name; float bw = Wide(name, 23) + 44; Flat(At(p, 60, 122, bw, 42), note.tone).Round(21); Word(At(p, 60, 122, bw, 42), name, 23, Color.white, TextAnchor.MiddleCenter, true, false); float y = 186;
        foreach (string s in rows) { Flat(At(p, 66, y + size * .64f - 6, 12, 12), note.tone).Round(6); Word(At(p, 98, y, w - 170, Tall(s, size)), s, (int)size, Ink, TextAnchor.UpperLeft, dark: false); y += Tall(s, size) + Apart_; }
        var b = At(p, w / 2 - 200, h - 112, 400, 78); places["gotit"] = b; Flat(At(b, 2, 5, 396, 78), new Color(.1f, .1f, .16f, .30f)).Capsule(39).Soft(14); Flat(At(b, 0, 0, 400, 78), new Color(.96f, .49f, .14f)).Capsule(39).Foot(new Color(.90f, .38f, .09f)); Word(At(b, 0, 0, 400, 78), "Got it", 31, Color.white, TextAnchor.MiddleCenter, true, false); OnTap(Flat(At(b, 0, 0, 400, 78), Clear), Got);
    }
    /// <summary>The sheet was read.</summary>
    void Got() { if (!sheet || sheetGoes) return; sheetGoes = true; sheetFade.blocksRaycasts = false; if (played == null) Notes.Seen(); }

    /// <summary>Every picture: the row runs to the chosen ticket, the changes come softly, the sheet comes and goes.</summary>
    void Newsy()
    {
        float dt = Tick; if (sheet) { sheetShare = Mathf.MoveTowards(sheetShare, sheetGoes ? 0 : 1, dt / Soft); sheetFade.alpha = Seen(sheetShare); if (sheetGoes && sheetShare <= 0) { Destroy(sheet.gameObject); sheet = null; } } else sheetShare = 0;
        if (!news || !news.gameObject.activeSelf) return; float part = 1 - Mathf.Exp(-14 * dt); foreach (var t in tickets) if (Mathf.Abs(t.at.localScale.x - (t.note == told_ ? 1.08f : 1)) > .0005f) Tilt(t, part);
        if (glide >= 0) { float x = Mathf.Lerp(-strip.anchoredPosition.x, glide, part); if (Mathf.Abs(x - glide) < .5f) { x = glide; glide = -1; } var push = strip.parent.GetComponent<ScrollRect>(); push.velocity = Vector2.zero; strip.anchoredPosition = new Vector2(-x, strip.anchoredPosition.y); }
        if (noteFade && noteFade.alpha < 1) { noteFade.alpha = Mathf.MoveTowards(noteFade.alpha, 1, dt * 5); float a = 1 - noteFade.alpha; ((RectTransform)noteFade.transform).anchoredPosition = new Vector2(0, -14 * a * a); }
    }
    float sheetShare;

    /// <summary>Only for checks: plays these notes instead of those of the game; null: the real ones again.</summary>
    public static void Play(IReadOnlyList<Notes.Note> notes) { played = notes; one.shelf = null; if (one.newsWay) one.newsWay.gameObject.SetActive(Past.Count > 0); }
    /// <summary>Only for checks: shows the sheet for this version, over the pause menu.</summary>
    public static void Sheeted(Notes.Note n) => one.Sheet_(n);
    /// <summary>Only for checks: chooses a ticket as a finger would.</summary>
    public static void Choose(int build) { var t = one.tickets.Find(x => x.note.build == build); if (t != null) one.Pick_(t, false); }
    /// <summary>Only for checks. way: is there a way to the page; build: the chosen version; lines: how many of its changes are read; low: where they end, of 1080; sheet: is the sheet there; fits: do sheet and changes lie on the glass.</summary>
    public static (bool way, int tickets, int build, int lines, float low, bool sheet, bool fits) Newest
    {
        get
        {
            var h = one; float low = h.noteAt ? NoteTop + h.noteAt.sizeDelta.y : 0; bool fits = low <= 1060; if (h.sheet) fits &= ((RectTransform)h.sheet.GetChild(0)).sizeDelta.y <= 1060;
            return (h.newsWay && h.newsWay.gameObject.activeSelf, h.tickets.Count, h.told_?.build ?? 0, h.told_ == null ? 0 : h.whole ? h.told_.lines.Count : Mathf.Min(Few_, h.told_.lines.Count), low, h.sheet, fits);
        }
    }
}
