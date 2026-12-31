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
            Flat(At(r, 0, 0, w, h), A(Color.white, m.taken ? .82f : .97f)).Round(18);
            // What it is about, as a sign on a dark tile.
            Flat(At(r, 8, 8, tile, h - 16), Ink).Round(14); MenuSign(At(r, 8 + (tile - 76) / 2, (h - 76) / 2, 76, 76), SignOf(m.id), m.taken ? Lead : Due(m) ? Fire : White);
            string name = Said("mission." + m.id, m.need); float room = got_ - 210; Word(At(r, 186, 28, room, 60), name, (int)Mathf.Min(40, 40 * room / Wide(name, 40)), m.taken ? Lead : Ink, thick: true, dark: false);
            // How far it is: a bar and the count beside it.
            Flat(At(r, 186, 112, long_, 14), A(Hair, .35f)).Capsule(7); if (m.have > 0) Flat(At(r, 186, 112, Mathf.Max(14, long_ * Mathf.Min(1, (float)m.have / m.need)), 14), m.taken ? Lead : Fire).Capsule(7);
            var count = Word(At(r, 186 + long_ + 18, 98, 160, 42), "", 30, Lead, dark: false); Climb(count, Before("mission" + m.id, m.have), m.have, v => $"{Mathf.RoundToInt(v)} / {m.need}");
            Flat(At(r, got_ - 10, 8, 150 * m.reward.Count + 10, h - 16), A(Ink, .06f)).Round(14);
            for (int i = 0; i < m.reward.Count; i++) { var got = m.reward[i]; var it = Item_(r, got_ + i * 150, (h - 140) / 2, 140, got.what, got.amount); if (m.taken) Faded(it); }
            string way = Toward(m.id);
            if (m.taken) { MenuSign(At(r, w - 300, (h - 48) / 2, 48, 48), "check", Lead); Word(At(r, w - 236, 0, 220, h), Said("claimed"), 34, Lead, dark: false); }
            else if (Due(m)) Orange(r, w - 30 - SmallW, (h - SmallH) / 2, false, "claim" + m.id, Said("claim"), () => { if (Progress.Take(m)) { Sound.Play(Cue.Reward); Open("missions"); } });
            else if (way != null) Press(r, w - 30 - SmallW, (h - SmallH) / 2, SmallW, SmallH, "go" + m.id, Said("go"), Kind_.Ink, () => Go(way), size: 31);
            if (Due(m)) { Flat(At(r, 0, 0, w, h), Fire).Round(18).Line(4); Waits_(r, -10, -8); }
        }

        void Heading(string name, string note)
        {
            Flat(At(all, 44, y + 6, 8, 30), Fire); Word(At(all, 64, y, 500, 42), name, 34, White, thick: true); if (note != "") Word(At(all, Broad - 644, y, 596, 42), note, 28, Dim, TextAnchor.MiddleRight); y += 46;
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

    /// <summary>The list of letters at the left, the open one at the right (the owner's sample, 30 December 2026).</summary>
    void MailPage()
    {
        bool fresh = open != "mail"; if (fresh) { letter = null; mailPushed = 0; } else if (places.TryGetValue("maillist", out var was) && was && was.TryGetComponent(out ScrollRect before)) mailPushed = before.content.anchoredPosition.y;
        var all = Ledger("mail", Said("mail"), () => Open(Back_("mail"))); Deck(screens["mail"], Court);
        var list = new List<Letter>(Progress.Mail);
        // How many there are, beside the way home.
        string many = Said("mail.count", list.Count); var frame = (RectTransform)all.parent; float cw = Wide(many, 34) + 116;
        var pill = At(frame, PageW - 168 - 24 - cw, EdgeT, cw, 72); Flat(At(pill, 0, 0, cw, 72), Color.white).Capsule(36); MenuSign(At(pill, 28, 14, 44, 44), "mail", Ink); Word(At(pill, 86, 0, cw - 86, 72), many, 34, Ink, thick: true, dark: false);
        if (list.Count == 0) { MenuSign(At(all, Broad / 2 - 110, 270, 220, 220), "mail", A(White, .35f)); Word(At(all, 0, 520, Broad, 80), Said("mail.empty"), 48, White, TextAnchor.MiddleCenter, true); return; }
        var m = list.Find(x => x.id == letter) ?? list[0]; letter = m.id; bool turned = fresh || letter != shownLetter; shownLetter = letter; Progress.Open_(m);

        // The list: what it brings in a frame, the title, the sender, the time left.
        const float ListW = 700, High = 186, Step = 200, Seen = 850; float whole = list.Count * Step;
        var view = At(all, 30, 40, ListW + 20, Seen); Flat(view, Clear).raycastTarget = true; places["maillist"] = view; view.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 24);
        var rows = At(view, 0, 0, ListW + 20, Mathf.Max(whole, Seen));
        if (whole > Seen) { var push = view.gameObject.AddComponent<ScrollRect>(); push.content = rows; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped; rows.anchoredPosition = new Vector2(0, Mathf.Clamp(mailPushed, 0, whole - Seen)); }
        for (int i = 0; i < list.Count; i++)
        {
            var l = list[i]; bool on = l.id == letter; var r = At(rows, 10, 6 + i * Step, ListW, High); places["letter" + i] = r; if (fresh && i < 6) Come(r, new Vector2(0, -Rise), .05f * i);
            Flat(At(r, 0, 0, ListW, High), A(Color.white, l.taken ? .8f : .97f)).Round(18); if (on) Flat(At(r, 0, 0, ListW, High), Fire).Round(18).Line(6);
            var icon = At(r, 18, 18, 150, 150); Flat(icon, A(Ink, .9f)).Round(16); var gifts_ = Given(l.reward); if (gifts_.Count > 0) Worth(icon, 33, 33, 84, gifts_[0].what); else MenuSign(At(icon, 33, 33, 84, 84), "mail", White);
            if (l.taken) { Flat(At(icon, 0, 0, 150, 150), A(Night, .6f)).Round(16); MenuSign(At(icon, 45, 45, 60, 60), "check", White); }
            string title = Said($"mail.{l.kind}.title"); Word(At(r, 188, 22, ListW - 208, 56), title, (int)Mathf.Min(40, 40 * (ListW - 208) / Wide(title, 40)), l.taken ? Lead : Ink, thick: true, dark: false);
            Flat(At(r, 188, 94, ListW - 208, 2), A(Hair, .7f)); string time = l.day == 0 ? "" : Left(l); float tw = time == "" ? 0 : Wide(time, 30) + 8;
            string from = Said($"mail.{l.kind}.from"); float room = ListW - 220 - tw; Word(At(r, 188, 112, room, 44), from, (int)Mathf.Min(30, 30 * room / Wide(from, 30)), Lead, dark: false); if (time != "") Word(At(r, ListW - 20 - tw, 112, tw, 44), time, 30, Lead, TextAnchor.MiddleRight, dark: false);
            if (!l.read) Waits_(r, -8, -6);
            OnTap(Flat(At(r, 0, 0, ListW, High), Clear), () => { letter = l.id; Open("mail"); });
        }
        bool due = list.Exists(x => !x.taken), old = list.Exists(x => x.taken);
        Orange(all, 40, 940, false, "mailall", Said("mail.claimall"), () => { if (Progress.TakeAll()) { Sound.Play(Cue.Reward); Open("mail"); } }, "check", can: due);
        Press(all, 40 + SmallW + 24, 940, ListW - SmallW - 24, SmallH, "maildelete", Said("mail.delete"), Kind_.White, () => { if (Progress.DeleteRead()) { letter = null; Open("mail"); } }, old, 32);

        // The open letter: a painted head with its name, the words, and what it brings.
        float W = Broad - 810, H = 1024; var p = At(all, 770, 40, W, H); if (turned) Slide(p, 50); Framed(p, W, H, .97f);
        View(At(p, 14, 14, W - 28, 330), "Places/village", new Color(.66f, .64f, .70f)).Round(18); Flat(At(p, 14, 124, W - 28, 220), A(Pit, 0)).Foot(A(Pit, .92f)).Ramp(0, .8f).Round(18).free = true;
        string name = Said($"mail.{m.kind}.title"); Word(At(p, 56, 196, W - 112, 76), name, (int)Mathf.Min(60, 60 * (W - 120) / Wide(name, 60)), White, thick: true); Word(At(p, 56, 278, W - 480, 40), Said($"mail.{m.kind}.from"), 30, Pale);
        if (m.day != 0) Word(At(p, W - 456, 278, 400, 40), m.Sent.ToString("d MMM yyyy", CultureInfo.InvariantCulture), 30, Pale, TextAnchor.MiddleRight);
        Word(At(p, 56, 378, Mathf.Min(1300, W - 112), 210), Said($"mail.{m.kind}.text"), 36, Ink, TextAnchor.UpperLeft, false, false, true); Flat(At(p, 40, 606, W - 80, 1.5f), A(Hair, .7f));
        List<Reward> gifts = Given(m.reward); for (int i = 0; i < gifts.Count; i++)
        {
            var got = gifts[i]; var cell = At(p, 40 + i * 260, 636, 240, 280); Flat(At(cell, 0, 0, 240, 280), A(Ink, .07f)).Round(18); Marks(cell, 240, 280, A(RareTone(Worths[(int)got.what]), .9f));
            var it = Item_(cell, 10, 30, 220, got.what, got.amount); if (m.taken) Faded(it); else if (turned) Come(it, new Vector2(0, -Rise), .1f + .06f * i);
        }
        if (m.taken) { MenuSign(At(p, W - 390, H - 108, 52, 52), "check", Lead); Word(At(p, W - 322, H - 114, 280, 64), Said("claimed"), 38, Lead, dark: false); }
        else Orange(p, W - 40 - MainW, H - 40 - MainH, true, "mailclaim", Said("claim"), () => { if (Progress.Take(m)) { Sound.Play(Cue.Reward); Open("mail"); } });
    }
}
