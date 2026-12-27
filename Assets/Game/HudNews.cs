using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The patch notes (Notes.cs) and the look for a newer version (Updates.cs): a page with the installed version and its button at the left, every version below it, and at the right all changes of the chosen one at once, in their groups (owner, 27 December 2026);
/// and once after an update a sheet over the pause menu. Everything comes from the data inside the game and from the server; without any the ways to it are hidden.</summary>
public partial class Hud
{
    const float RowHigh = 84, RowStep = 96, ListY = 444, PaneX = 540, PaneW = 1310, PaneY = 124, PaneH = 906, ColumnW = 570;
    class Ticket { public Notes.Note note; public RectTransform at; public Slab plate, edge; }
    class Desk { public Text first, second, third; public Slab plate, edge, rail, load, mark; public RectTransform button; public Text label; }
    readonly List<Ticket> tickets = new(); RectTransform news, sheet, newsWay, rows, pane; Desk desk; Slab wayMark, fightMark; CanvasGroup paneFade, sheetFade; Notes.Note told_; bool sheetGoes; int listed, wanted; float bottom;
    static IReadOnlyList<Notes.Note> played;          // played: only for checks, instead of the notes of the game

    static IReadOnlyList<Notes.Note> Past => played ?? Notes.All;

    /// <summary>Every version there is to read, the newest first: those this phone has missed, and those inside the game.</summary>
    static List<Notes.Note> Known()
    {
        var list = new List<Notes.Note>(Past); if (played == null) foreach (var n in Updates.Missed) if (!list.Exists(x => x.name == n.name)) list.Add(n);
        list.Sort((a, b) => b.build.CompareTo(a.build)); return list;
    }
    static bool Installed(Notes.Note n) => "Version " + n.name == Updates.Installed;
    static bool Ahead(Notes.Note n) { if (played != null) return false; foreach (var m in Updates.Missed) if (m.name == n.name) return true; return false; }

    /// <summary>Opens the page at the newest version of these.</summary>
    static void Tell(IReadOnlyList<Notes.Note> notes) { if (!one || Known().Count == 0) return; one.wanted = notes.Count > 0 ? notes[0].build : 0; Open("news"); }

    /// <summary>The way to the page, in the upper right corner of the pause menu. Only there if there is something to read. The small orange diamond stays until a newer version was looked at.</summary>
    void NewsWay(Transform p, float w)
    {
        const float wide = 220, high = 54; newsWay = At(p, w - 50 - wide, 26, wide, high); places["whatsnew"] = newsWay; Flat(newsWay, Color.white).Capsule(high / 2); Flat(At(newsWay, 0, 0, wide, high), Hair).Capsule(high / 2).Line(1.5f); Word(At(newsWay, 0, 0, wide, high), "What's new", 25, Ink, TextAnchor.MiddleCenter, dark: false);
        wayMark = Flat(At(newsWay, wide - 20, -6, 22, 22), Fire).Cut(11); wayMark.gameObject.SetActive(false);
        OnTap(Flat(At(newsWay, -10, -14, wide + 20, high + 24), Clear), () => Tell(Updates.Missed));
    }
    static bool Unseen => Updates.HasNew && PlayerPrefs.GetString("news seen", "") != Updates.Title;

    // ---------------------------------------------------------------- the page

    void News()
    {
        Forget("news", ref news); tickets.Clear(); var all = Hall("News", out news); Header(all, "newsback", "What's new", () => Open("pause"));
        NewDesk(all); rows = At(all, 70, ListY, 440, 1030 - ListY); Flat(rows, Clear).raycastTarget = true;
        var frame = At(all, PaneX, PaneY, PaneW, PaneH); Flat(At(frame, 0, 6, PaneW, PaneH), new Color(.1f, .1f, .18f, .3f)).Round(14).Soft(30); Flat(At(frame, 0, 0, PaneW, PaneH), Paper).Round(14).Foot(new Color(.86f, .87f, .89f)); Flat(At(frame, 12, 12, PaneW - 24, PaneH - 24), A(Hair, .55f)).Round(9).Line(1.5f);
        pane = At(frame, 0, 0, PaneW, PaneH); List_(); if (Updates.HasNew) { PlayerPrefs.SetString("news seen", Updates.Title); PlayerPrefs.Save(); }
    }

    /// <summary>The versions, pushed up and down if there are many; the chosen one white with an orange edge.</summary>
    void List_()
    {
        var known = Known(); listed = Updates.Missed.Count; foreach (Transform old in rows) Destroy(old.gameObject); tickets.Clear(); if (rows.GetComponent<RectMask2D>() == null) rows.gameObject.AddComponent<RectMask2D>();
        var long_ = At(rows, 0, 0, 440, Mathf.Max(1030 - ListY, known.Count * RowStep)); if (!rows.TryGetComponent(out ScrollRect push)) push = rows.gameObject.AddComponent<ScrollRect>(); push.content = long_; push.viewport = rows; push.horizontal = false; push.scrollSensitivity = 40;
        float y = 0; Notes.Note pick = null;
        foreach (var n in known)
        {
            var r = At(long_, 0, y, 440, RowHigh); places["ticket" + n.build] = r; var t = new Ticket { note = n, at = r, plate = Flat(At(r, 0, 0, 440, RowHigh), Color.white).Round(10), edge = Flat(At(r, 0, 8, 7, RowHigh - 16), Fire) }; tickets.Add(t); y += RowStep;
            Word(At(r, 28, n.date == "" ? 20 : 8, 220, 44), n.name, 34, Ink, thick: true, dark: false); if (n.date != "") Word(At(r, 28, 50, 220, 28), n.date, 20, Lead, dark: false);
            string tag = Installed(n) ? "Installed" : Ahead(n) ? "New" : ""; if (tag != "") { float wide = Wide(tag, 20) + 34; Flat(At(r, 440 - 20 - wide, 25, wide, 34), tag == "New" ? Fire : Ink).Round(6); Word(At(r, 440 - 20 - wide, 25, wide, 34), tag, 20, Color.white, TextAnchor.MiddleCenter, true, false); }
            var tap = Flat(At(r, 0, -5, 440, RowStep), Clear); OnTap(tap, () => { if (told_ != t.note) Pick_(t.note, false); }); tap.GetComponent<Tap>().late = true;
            if (n.build == wanted) pick = n;
        }
        if (pick == null && told_ != null) pick = known.Find(n => n.build == told_.build); pick ??= Updates.HasNew ? known[0] : known.Find(Installed) ?? (known.Count > 0 ? known[0] : null); wanted = 0; told_ = null; if (pick != null) Pick_(pick, true);
    }

    void Pick_(Notes.Note note, bool now)
    {
        told_ = note; foreach (var t in tickets) { bool on = t.note == note; t.plate.color = on ? Color.white : A(Color.white, .5f); t.edge.enabled = on; } Note_(now);
    }

    /// <summary>All changes of the chosen version: every group under its name, in two columns, the next one always into the shorter column.</summary>
    void Note_(bool now = false)
    {
        foreach (Transform old in pane) Destroy(old.gameObject); var r = At(pane, 0, 0, PaneW, PaneH); paneFade = r.gameObject.AddComponent<CanvasGroup>(); paneFade.alpha = now ? 1 : 0;
        string name = "Version " + told_.name; Word(At(r, 50, 26, 500, 56), name, 44, Ink, thick: true, dark: false); if (told_.date != "") Word(At(r, 50 + Wide(name, 44) + 36, 36, 300, 44), told_.date, 24, Lead, dark: false); Divider(r, 108, PaneW - 100);
        var view = At(r, 30, 140, PaneW - 60, PaneH - 164); Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); var long_ = At(view, 0, 0, PaneW - 60, PaneH - 164);
        var blocks = new List<(string name, int from, int to)>(); var g = told_.groups; int first = g.Count > 0 ? g[0].from : told_.lines.Count;
        if (first > 0) blocks.Add((g.Count > 0 ? "In short" : "Changes", 0, first)); for (int i = 0; i < g.Count; i++) { int to = i + 1 < g.Count ? g[i + 1].from : told_.lines.Count; if (to > g[i].from) blocks.Add((g[i].name, g[i].from, to)); }
        var low = new float[2]; float wide = blocks.Count > 1 ? ColumnW : PaneW - 100;
        foreach (var (title, from, to) in blocks)
        {
            int c = low[1] < low[0] ? 1 : 0; float x = 20 + c * (ColumnW + 70), y = low[c];
            Flat(At(long_, x + 2, y + 14, 14, 14), Fire).Cut(7); Word(At(long_, x + 30, y, wide - 30, 42), title, 30, Ink, thick: true, dark: false); Flat(At(long_, x, y + 52, wide, 1.5f), Hair); y += 68;
            for (int i = from; i < to; i++) { string text = Break(told_.lines[i], wide - 30, 27); float high = Tall(text, 27); Flat(At(long_, x + 4, y + 13, 9, 9), Lead).Cut(4.5f); Word(At(long_, x + 28, y, wide - 28, high), text, 27, Ink, TextAnchor.UpperLeft, dark: false); y += high + 16; }
            low[c] = y + 24;
        }
        bottom = Mathf.Max(low[0], low[1]); long_.sizeDelta = new Vector2(PaneW - 60, Mathf.Max(PaneH - 164, bottom));
        var push = view.gameObject.AddComponent<ScrollRect>(); push.content = long_; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped;
    }
    static float Tall(string text, float size) { int n = 1; foreach (char c in text) if (c == '\n') n++; return n * size * 1.27f; }
    const float Apart_ = 16;

    // ---------------------------------------------------------------- the box of the installed version

    void NewDesk(RectTransform all)
    {
        const float w = 440, h = 296, bw = w - 56; var r = At(all, 70, PaneY, w, h); var d = desk = new Desk();
        Flat(At(r, 0, 6, w, h), new Color(.1f, .1f, .18f, .3f)).Round(14).Soft(30); Flat(At(r, 0, 0, w, h), Color.white).Round(14); Flat(At(r, 0, 20, 7, h - 40), Fire);
        Word(At(r, 28, 18, bw, 30), "INSTALLED", 20, Lead, thick: true, dark: false); Word(At(r, 28, 46, bw, 50), Updates.Installed, 38, Ink, thick: true, dark: false);
        d.mark = Flat(At(r, 30, 121, 14, 14), Fire).Cut(7); d.first = Word(At(r, 28, 112, bw, 34), "", 26, Ink, thick: true, dark: false); d.second = Word(At(r, 28, 148, bw, 30), "", 21, Lead, dark: false);
        d.rail = Flat(At(r, 28, 188, bw, 8), Hair); d.load = Flat(At(r, 28, 188, bw, 8), Fire);
        d.button = At(r, 28, 200, bw, 76); places["newsupdate"] = d.button; d.plate = Flat(At(d.button, 0, 0, bw, 76), Color.white).Capsule(38); d.edge = Flat(At(d.button, 0, 0, bw, 76), Hair).Capsule(38).Line(1.5f); d.label = Word(At(d.button, 0, 0, bw, 76), "", 28, Ink, TextAnchor.MiddleCenter, true, false);
        OnTap(Flat(At(d.button, 0, 0, bw, 76), Clear), () => { if (Updates.Now == Updates.Step.None) Updates.Check(); else Updates.Go(); });
        d.third = Word(At(r, 28, 222, bw, 34), "You can go back to the fight.", 21, Lead, dark: false); Desk_();
    }

    /// <summary>What the box says now: it follows Updates.</summary>
    void Desk_()
    {
        var d = desk; var step = Updates.Now; var said = Updates.Checked; string first, second = "", label; bool main = false, button = true, mark = false; Color tone = Fire;
        if (step == Updates.Step.None)
        {
            label = said == Updates.Answer.Offline ? "Try again" : said == Updates.Answer.Checking ? "Checking..." : "Check for updates";
            if (said == Updates.Answer.Offline) { first = "No connection"; second = "Check your internet and try again."; mark = true; tone = new Color(.71f, .20f, .17f); }
            else if (said == Updates.Answer.UpToDate) { first = "You have the newest version"; mark = true; tone = new Color(.25f, .56f, .37f); second = Updates.LastCheckLine; }
            else { first = said == Updates.Answer.Checking ? "Looking for a new version..." : ""; second = said == Updates.Answer.Checking ? "" : Updates.LastCheckLine; }
        }
        else
        {
            first = Updates.Title; second = Updates.Line; mark = true; label = Updates.Button; main = true; button = step != Updates.Step.Loading;
            if (step == Updates.Step.Failed) tone = new Color(.71f, .20f, .17f);
        }
        void Put(Text t, string s) { if (t.text != s) t.text = s; }
        Put(d.first, first); Put(d.second, second); Put(d.label, label); d.mark.enabled = mark; d.mark.color = tone; d.first.rectTransform.anchoredPosition = new Vector2(mark ? 54 : 28, -112);
        if (d.button.gameObject.activeSelf != button) d.button.gameObject.SetActive(button); d.plate.color = main ? Fire : Color.white; d.edge.enabled = !main; d.label.color = main ? Color.white : Ink;
        bool loads = step == Updates.Step.Loading; d.rail.enabled = d.load.enabled = loads; d.load.Fill = Updates.Share; d.third.enabled = loads;
    }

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
    void Fresh_() { newsWay.gameObject.SetActive(Known().Count > 0); if (!sheet && Notes.New is { } n && !FindAnyObjectByType<Autopilot>()) Sheet_(n); }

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

    /// <summary>Every picture: the box follows Updates, the changes come softly, the sheet comes and goes, the marks are there while something is unseen.</summary>
    void Newsy()
    {
        float dt = Tick; if (sheet) { sheetShare = Mathf.MoveTowards(sheetShare, sheetGoes ? 0 : 1, dt / Soft); sheetFade.alpha = Seen(sheetShare); if (sheetGoes && sheetShare <= 0) { Destroy(sheet.gameObject); sheet = null; } } else sheetShare = 0;
        // The notification of the phone was tapped: show what is new.
        if (Updates.TakeNews()) Tell(Updates.Missed);
        bool unseen = Unseen; if (wayMark && wayMark.gameObject.activeSelf != unseen) wayMark.gameObject.SetActive(unseen); if (fightMark && fightMark.gameObject.activeSelf != unseen) fightMark.gameObject.SetActive(unseen);
        if (!news || !news.gameObject.activeSelf) return; if (listed != Updates.Missed.Count && played == null) List_(); Desk_();
        if (paneFade && paneFade.alpha < 1) { paneFade.alpha = Mathf.MoveTowards(paneFade.alpha, 1, dt * 5); float a = 1 - paneFade.alpha; ((RectTransform)paneFade.transform).anchoredPosition = new Vector2(0, -14 * a * a); }
    }
    float sheetShare;

    /// <summary>Only for checks: plays these notes instead of those of the game; null: the real ones again.</summary>
    public static void Play(IReadOnlyList<Notes.Note> notes) { played = notes; one.told_ = null; if (one.newsWay) one.newsWay.gameObject.SetActive(Known().Count > 0); }
    /// <summary>Only for checks: shows the sheet for this version, over the pause menu.</summary>
    public static void Sheeted(Notes.Note n) => one.Sheet_(n);
    /// <summary>Only for checks: chooses a version as a finger would.</summary>
    public static void Choose(int build) { var t = one.tickets.Find(x => x.note.build == build); if (t != null) one.Pick_(t.note, false); }
    /// <summary>Only for checks. way: is there a way to the page; build: the chosen version; lines: how many of its changes there are; low: where they end, of 1080 (lower ones are pushed up); sheet: is the sheet there; fits: do sheet and box lie on the glass.</summary>
    public static (bool way, int tickets, int build, int lines, float low, bool sheet, bool fits) Newest
    {
        get
        {
            var h = one; float low = h.told_ == null ? 0 : PaneY + 140 + h.bottom; bool fits = !h.sheet || ((RectTransform)h.sheet.GetChild(0)).sizeDelta.y <= 1060;
            return (h.newsWay && h.newsWay.gameObject.activeSelf, h.tickets.Count, h.told_?.build ?? 0, h.told_?.lines.Count ?? 0, low, h.sheet, fits);
        }
    }
}
