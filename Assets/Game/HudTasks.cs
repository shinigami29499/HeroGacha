using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Missions and mail (Design/UI.md, drawings 17 and 18, in the shapes of "Shapes and motion"): the daily missions and the one that is done once, and the letters with what they bring.
/// Rows and letters are cards on the dark panel of the page (HudDeck.cs).</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- missions

    /// <summary>Where "Go" of a mission leads; null: nowhere, it follows from the others.</summary>
    static string Toward(string id) => id switch { "daily_rounds" or "daily_giant" or "once_first_chapter" => "chapters", "daily_raise" => "heroes", _ => null };
    static bool Due(Mission m) => !m.taken && m.have >= m.need;

    /// <summary>The sign on the tile at the left of a mission.</summary>
    static string SignOf(string id) => id switch { "daily_rounds" => "flag", "daily_giant" => "star", "daily_raise" => "raise", "daily_all" => "check", _ => "book" };

    void MissionsPage()
    {
        bool fresh = open != "missions";
        var all = Ledger("missions", Said("missions"), () => Open(Back_("missions")), Drawing ? new[] { Reward.Of.Coins, Reward.Of.Gems, Reward.Of.Tickets, Reward.Of.Books } : new[] { Reward.Of.Coins, Reward.Of.Books }); Deck(screens["missions"], Court);
        float y = 40; bool daily = false, once = false; int row = 0;
        foreach (var mission in Progress.Missions)
        {
            var m = mission;
            if (m.daily && !daily) { daily = true; Heading(Said("missions.daily"), Said("missions.new", Amounts.DayStarts)); }
            if (!m.daily && !once) { once = true; y += 8; Heading(Said("missions.once"), ""); }
            const float h = Finger, tile = 150; float w = Broad - 80, got_ = w - 370 - 150 * m.reward.Count, long_ = got_ - 385; var r = At(all, 40, y, w, h); places["mission" + m.id] = r; y += h + 14; if (fresh) Come(r, new Vector2(0, -Rise), .05f * row); row++;
            Flat(At(r, 0, 0, w, h), A(Color.white, m.taken ? .82f : .97f)).Round(CornerM);
            // What it is about, as a sign on a dark tile.
            Flat(At(r, 8, 8, tile, h - 16), Ink).Round(CornerS); MenuSign(At(r, 8 + (tile - IconXL) / 2, (h - IconXL) / 2, IconXL, IconXL), SignOf(m.id), m.taken ? Lead : Due(m) ? Fire : White);
            string name = Said("mission." + m.id, m.need); float room = got_ - 210; Word(At(r, 186, 28, room, 60), name, Into(name, TextRow, room), m.taken ? Lead : Ink, thick: true, dark: false);
            // How far it is: a bar and the count beside it.
            Flat(At(r, 186, 112, long_, 14), A(Hair, .35f)).Capsule(7); if (m.have > 0) Flat(At(r, 186, 112, Mathf.Max(14, long_ * Mathf.Min(1, (float)m.have / m.need)), 14), m.taken ? Lead : Fire).Capsule(7);
            var count = Word(At(r, 186 + long_ + 18, 98, 160, 42), "", TextNote, Lead, dark: false); Climb(count, Before("mission" + m.id, m.have), m.have, v => $"{Mathf.RoundToInt(v)} / {m.need}");
            Flat(At(r, got_ - 10, 8, 150 * m.reward.Count + 10, h - 16), A(Ink, .06f)).Round(CornerS);
            for (int i = 0; i < m.reward.Count; i++) { var got = m.reward[i]; var it = Item_(r, got_ + i * 150, (h - 140) / 2, 140, got.what, got.amount); if (m.taken) Faded(it); }
            string way = Toward(m.id);
            if (m.taken) { MenuSign(At(r, w - 300, (h - IconM) / 2, IconM, IconM), "check", Lead); Word(At(r, w - 236, 0, 220, h), Said("claimed"), TextBody, Lead, dark: false); }
            else if (Due(m)) Orange(r, w - 30 - SmallW, (h - SmallH) / 2, false, "claim" + m.id, Said("claim"), () => { if (Progress.Take(m)) { Sound.Play(Cue.Reward); Open("missions"); } });
            else if (way != null) Press(r, w - 30 - SmallW, (h - SmallH) / 2, SmallW, SmallH, "go" + m.id, Said("go"), Kind_.Ink, () => Go(way), size: TextBody);
            if (Due(m)) { Flat(At(r, 0, 0, w, h), Fire).Round(CornerM).Line(4); Waits_(r, -10, -8); }
        }

        void Heading(string name, string note)
        {
            Flat(At(all, 44, y + 6, 8, 30), Fire); Word(At(all, 64, y, 500, 42), name, TextBody, White, thick: true); if (note != "") Word(At(all, Broad - 644, y, 596, 42), note, TextNote, Dim, TextAnchor.MiddleRight); y += 46;
        }
    }

    // ---------------------------------------------------------------- mail

    string letter, shownLetter; float mailPushed;          // the chosen one and the one shown last, and how far the list is pushed

    /// <summary>What is left of the time of a letter, as words.</summary>
    static string Left(Letter l)
    {
        var left = l.Ends - (Progress.Clock?.Invoke() ?? DateTime.Now); if (left.TotalDays > Amounts.GiftStays) left = TimeSpan.FromDays(Amounts.GiftStays);          // the clock was set back
        return left.TotalDays >= 1 ? Said("mail.left.days", left.Days, left.Hours) : left.TotalHours >= 1 ? Said("mail.left.hours", left.Hours) : Said("mail.left.soon");
    }

    static readonly Color MailShell = new(.925f, .93f, .937f), MailHead = new(.875f, .882f, .893f), MailRead = new(.67f, .675f, .69f), MailInk = new(.26f, .28f, .32f), MailRose = new(.76f, .17f, .30f), MailGold = new(.93f, .68f, .28f);

    /// <summary>The letters as one framed window (the owner's sample, 31 December 2026): a head with the name, the count and the way out; the list at the left with its two buttons under it; the open letter on one white sheet.
    /// All in units of the board, twice the measures of the sample, which is 677 high against the 1350 here.</summary>
    void MailPage()
    {
        bool fresh = open != "mail"; if (fresh) { letter = null; mailPushed = 0; } else if (places.TryGetValue("maillist", out var was) && was && was.TryGetComponent(out ScrollRect before)) mailPushed = before.content.anchoredPosition.y;
        if (screens.TryGetValue("mail", out var gone)) { screens.Remove("mail"); Forget("mail", ref gone); }
        var all = Hall("mail", out var root); screens["mail"] = root; if (all.Find("Frame") is { } bare) { bare.gameObject.SetActive(false); Destroy(bare.gameObject); }
        var veil = Whole(root, "Veil"); Flat(veil, new Color(.09f, .09f, .115f, .93f)); veil.SetSiblingIndex(all.GetSiblingIndex());
        var list = new List<Letter>(Progress.Mail);

        float top = Mathf.Max(40, EdgeT), W = PageW - 80, H = PageH - top - Mathf.Max(40, EdgeB); var win = At(all, 40, top, W, H); if (fresh) Come(win, new Vector2(0, -Rise), 0);
        Flat(At(win, -12, -12, W + 24, H + 24), new Color(.24f, .24f, .27f)).Round(CornerL); Flat(At(win, 0, 0, W, H), MailShell).Round(CornerM); Flat(At(win, 8, 8, W - 16, H - 16), A(Hair, .55f)).Round(CornerM).Line(2); Marks(win, W, H, A(Fire, .75f));
        // The head: the envelope and the name; how many there are and the way out.
        Flat(At(win, 32, 28, W - 64, 88), MailHead).Round(CornerS); MenuSign(At(win, 56, 40, IconXL, IconXL), "mail", MailInk); Word(At(win, 148, 28, 600, 88), Said("mail"), TextHead, MailInk, thick: true, dark: false);
        string many = Said("mail.count", list.Count); float cw = Mathf.Max(260, Wide(many, 30) + 80); Flat(At(win, W - 188 - cw, 40, cw, 64), Color.white).Capsule(32); Word(At(win, W - 188 - cw, 40, cw, 64), many, TextNote, Lead, TextAnchor.MiddleCenter, dark: false);
        var cross = At(win, W - 132, 32, 80, 80); places["mailback"] = cross; Stick(cross, 40, 40, 58, 8, 45, MailInk); Stick(cross, 40, 40, 58, 8, -45, MailInk);
        float reach = Finger / Fitting; var out_ = places["mailbackarea"] = At(cross, 40 - reach / 2, 40 - reach / 2, reach, reach); OnTap(Flat(out_, Clear), () => Open(Back_("mail")));          // the whole board is smaller on narrow glass, the finger is not

        if (list.Count == 0) { MenuSign(At(win, W / 2 - 110, H / 2 - 200, 220, 220), "mail", A(MailInk, .3f)); Word(At(win, 0, H / 2 + 50, W, 80), Said("mail.empty"), TextHead, MailInk, TextAnchor.MiddleCenter, true, false); return; }
        var m = list.Find(x => x.id == letter) ?? list[0]; letter = m.id; bool turned = fresh || letter != shownLetter; shownLetter = letter; Progress.Open_(m);

        // The list: what it brings in a frame, the title, a rule, the sender and the time left.
        const float ListW = 1012, High = 188, Step = 204, ListY = 142; float Seen_ = H - 154 - ListY, whole = list.Count * Step - (Step - High) + 8;
        var view = At(win, 24, ListY - 4, ListW + 16, Seen_ + 4); Flat(view, Clear).raycastTarget = true; places["maillist"] = view; view.gameObject.AddComponent<RectMask2D>();
        var rows = At(view, 0, 0, ListW + 16, Mathf.Max(whole, Seen_));
        if (whole > Seen_)
        {
            var push = view.gameObject.AddComponent<ScrollRect>(); push.content = rows; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped; rows.anchoredPosition = new Vector2(0, Mathf.Clamp(mailPushed, 0, whole - Seen_));
            // How far down the list stands.
            Flat(At(win, ListW + 54, ListY, 8, Seen_), A(Hair, .3f)).Capsule(4); float part = Seen_ * Seen_ / whole; var knob = At(win, ListW + 54, ListY, 8, part); Flat(knob, A(Lead, .75f)).Capsule(4);
            void Knob() => knob.anchoredPosition = new Vector2(ListW + 54, -ListY - (Seen_ - part) * Mathf.Clamp01(rows.anchoredPosition.y / (whole - Seen_)));
            push.onValueChanged.AddListener(_ => Knob()); Knob();
        }
        for (int i = 0; i < list.Count; i++)
        {
            var l = list[i]; bool on = l.id == letter; var r = At(rows, 8, 4 + i * Step, ListW, High); places["letter" + i] = r; if (fresh && i < 6) Come(r, new Vector2(0, -Rise), .05f * i);
            Flat(At(r, 0, 0, ListW, High), l.taken ? MailRead : Color.white).Round(CornerS); if (on) { Flat(At(r, -3, -3, ListW + 6, High + 6), MailGold).Round(17).Line(4); Flat(At(r, 3, 3, ListW - 6, High - 6), Fire).Round(CornerS).Line(4); }
            var gifts_ = Given(l.reward); Tile(r, 30, 18, 152, gifts_.Count > 0 ? gifts_[0].what : null, "", l.taken);
            string title = Said($"mail.{l.kind}.title"); float fit = ListW - 234; Word(At(r, 208, 28, fit, 56), title, Into(title, TextHead, fit), MailInk, thick: true, dark: false);
            Flat(At(r, 208, 101, ListW - 236, 2), A(MailInk, .35f)); string time = l.day == 0 ? "" : Left(l); float tw = time == "" ? 0 : Wide(time, 31) + 4;
            string from = Said($"mail.{l.kind}.from"); float room = ListW - 300 - tw; Word(At(r, 208, 118, room, 46), from, Into(from, TextBody, room), l.taken ? MailInk : Lead, dark: false);
            if (time != "") { var ink = l.taken ? MailInk : Lead; Word(At(r, ListW - 28 - tw, 118, tw, 46), time, TextBody, ink, TextAnchor.MiddleRight, dark: false); Flat(At(r, ListW - 74 - tw, 125, 32, 32), ink).Capsule(16).Line(3.5f); Stick(r, ListW - 58 - tw, 136, 11, 3.5f, 90, ink); Stick(r, ListW - 54 - tw, 141, 10, 3.5f, 0, ink); }
            if (!l.read) Waits_(r, -6, -4);
            OnTap(Flat(At(r, 0, 0, ListW, High), Clear), () => { letter = l.id; Open("mail"); });
        }
        bool due = list.Exists(x => !x.taken), old = list.Exists(x => x.taken); const float Half = 494;
        Pill(win, 32, H - 126, Half, "mailall", Said("mail.claimall"), "check", due ? Amber : Plate, due ? Color.white : Lead, due, () => { if (Progress.TakeAll()) { Sound.Play(Cue.Reward); Open("mail"); } });
        Pill(win, 32 + ListW - Half, H - 126, Half, "maildelete", Said("mail.delete"), "bin", old ? Color.white : Plate, old ? MailInk : Lead, old, () => { if (Progress.DeleteRead()) { letter = null; Open("mail"); } });

        // The open letter.
        float x = ListW + 122, w = W - 36 - x, h = H - 28 - ListY; var p = At(win, x, ListY, w, h); if (turned) Slide(p, 40);
        Flat(At(p, 0, 0, w, h), Color.white).Round(CornerM); Flat(At(p, 12, 12, w - 24, h - 24), A(Hair, .45f)).Round(CornerS).Line(1.5f); MenuSign(At(p, w - 560, h / 2 - 250, 460, 460), "mail", A(Hair, .07f));
        for (int i = 0; i < 3; i++) Flat(At(p, 62 + i * 18, 40, 11, 11), A(Hair, i == 2 ? .4f : .9f)).Cut(5.5f);
        string name = Said($"mail.{m.kind}.title"); Word(At(p, 64, 66, w - 128, 64), name, Into(name, TextHead, (w - 128)), MailInk, thick: true, dark: false); Word(At(p, 64, 138, w - 500, 42), Said($"mail.{m.kind}.from"), TextBody, Lead, dark: false);
        if (m.day != 0) Word(At(p, w - 464, 138, 400, 42), m.Sent.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), TextBody, Lead, TextAnchor.MiddleRight, dark: false);
        Flat(At(p, 56, 195, w - 120, 2), A(Hair, .8f)); Flat(At(p, w - 76, 192, 8, 8), Lead).Cut(4); Flat(At(p, w - 60, 192, 8, 8), Lead).Cut(4);
        // Whom it is for. The words are the UI writer's: until "mail.to" is written, an envelope stands there.
        Flat(At(p, 14, 222, 570, 60), MailHead).Capsule(30); Flat(At(p, 14, 222, 40, 60), MailHead); Flat(At(p, 36, 246, 12, 12), Hair).Cut(6);
        if (Has("mail.to")) Word(At(p, 70, 222, 480, 60), Said("mail.to"), TextBody, MailInk, dark: false); else MenuSign(At(p, 70, 232, IconM, IconM), "mail", Lead);
        Word(At(p, 76, 312, Mathf.Min(1300, w - 152), 380), Said($"mail.{m.kind}.text"), TextBody, MailInk, TextAnchor.UpperLeft, false, false, true); Flat(At(p, 48, h - 362, w - 104, 2), A(Hair, .8f));
        List<Reward> gifts = Given(m.reward); for (int i = 0; i < gifts.Count; i++)
        {
            var it = Tile(p, 96 + i * 172, h - 326, 148, gifts[i].what, Amount(gifts[i].amount), m.taken); if (turned) Come(it, new Vector2(0, -Rise), .1f + .06f * i);
        }
        const float Wider = 424;
        if (m.taken) Pill(p, w - 56 - Wider, h - 152, Wider, "mailremove", Has("mail.remove") ? Said("mail.remove") : "", "bin", MailRose, Color.white, true, () => { if (Progress.Delete(m)) { letter = null; Open("mail"); } });
        else Pill(p, w - 56 - Wider, h - 152, Wider, "mailclaim", Said("claim"), "check", Amber, Color.white, true, () => { if (Progress.Take(m)) { Sound.Play(Cue.Reward); Open("mail"); } });
    }

    /// <summary>A thin bar with round ends, its middle at x, y, turned by this many degrees.</summary>
    void Stick(Transform on, float x, float y, float along, float thick, float turn, Color c) { var r = Box(on, new Vector2(0, 1), x, -y, along, thick); r.localEulerAngles = new Vector3(0, 0, turn); Flat(r, c).Round(thick / 2); }

    /// <summary>A gift as a small framed square: its painted picture on a dark ground, the amount in the corner, a tick over it once it is claimed. what: null for a letter that brings nothing.</summary>
    RectTransform Tile(Transform on, float x, float y, float s, Reward.Of? what, string amount, bool taken)
    {
        var r = At(on, x, y, s, s); string kind = what is { } k ? Worths[(int)k] : null;
        Flat(At(r, 0, 0, s, s), MailGold).Round(CornerM); Flat(At(r, 5, 5, s - 10, s - 10), new Color(.13f, .12f, .19f)).Round(CornerS);
        if (kind != null) Flat(At(r, s * .22f, s * .2f, s * .56f, s * .56f), A(RareTone(kind), .45f)).Capsule(s * .28f).Soft(s * .2f);
        float d = s * .7f, from = (s - d) / 2;
        if (kind != null && Resources.Load<Texture>("Items/" + kind) is { } painted) Draw(At(r, from, from, d, d), painted, new Rect(0, 0, 1, 1), Color.white);
        else MenuSign(At(r, s * .24f, s * .24f, s * .52f, s * .52f), kind ?? "mail", what is { } w ? WorthTones[(int)w] : White);
        if (taken) { Flat(At(r, 5, 5, s - 10, s - 10), A(Night, .55f)).Round(CornerS); MenuSign(At(r, s * .26f, s * .26f, s * .48f, s * .48f), "check", new Color(1, .76f, .3f)); }
        if (amount != "") Word(At(r, 8, s - 48, s - 18, 40), amount, Into(amount, TextBody, (s - 24)), Color.white, TextAnchor.MiddleRight, true);
        return r;
    }

    /// <summary>A flat button with round ends: a sign in a disc at the left, the words in the middle of what is left (without words the sign stands in the middle). The finger gets Finger even where the pill is lower.</summary>
    void Pill(Transform on, float x, float y, float w, string place, string text, string sign, Color fill, Color ink, bool can, Action act)
    {
        const float h = 100; float more = (Finger - h) / 2; var r = At(on, x, y - more, w, Finger); places[place] = r; if (can) { OnTap(Flat(r, Clear), act); r.GetComponent<Tap>().firm = true; }
        Flat(At(r, 0, more + 4, w, h), A(Night, .14f)).Capsule(h / 2); Flat(At(r, 0, more, w, h), fill).Capsule(h / 2); Flat(At(r, 0, more, w, h), A(Hair, .5f)).Capsule(h / 2).Line(2);
        float at = text == "" ? (w - 64) / 2 : 24; var disc = At(r, at, more + 18, 64, 64); var mark = fill == Color.white || fill == Plate ? ink : fill;
        if (sign == "bin") { Bin(disc, ink); } else { Flat(disc, ink).Capsule(32); MenuSign(At(disc, 12, 12, 40, 40), sign, can ? mark : Color.white); }
        if (text != "") Word(At(r, 96, more, w - 124, h), text, Into(text, TextRow, (w - 130)), ink, TextAnchor.MiddleCenter, true, false);
    }
    void Bin(RectTransform r, Color c)
    {
        Flat(At(r, 22, 7, 20, 10), c).Round(3).Line(4); Flat(At(r, 10, 15, 44, 6), c).Round(3); Flat(At(r, 15, 22, 34, 36), c).Round(6).Line(4.5f); Flat(At(r, 26, 30, 4, 20), c).Round(2); Flat(At(r, 35, 30, 4, 20), c).Round(2);
    }
}
