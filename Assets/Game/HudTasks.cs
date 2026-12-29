using System.Collections.Generic;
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
        var all = Ledger("missions", Said("missions"), () => Open(Back_("missions")), Drawing ? new[] { Reward.Of.Coins, Reward.Of.Tickets, Reward.Of.Books } : new[] { Reward.Of.Coins, Reward.Of.Books }); Deck(screens["missions"], Court);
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

    int letter, shownLetter;          // the one that is chosen, and the one shown last

    void MailPage()
    {
        bool fresh = open != "mail";
        var all = Ledger("mail", Said("mail"), () => Open(Back_("mail"))); var list = Progress.Mail; Deck(screens["mail"], Court);
        if (list.Count == 0) { MenuSign(At(all, Broad / 2 - 110, 270, 220, 220), "mail", A(White, .35f)); Word(At(all, 0, 520, Broad, 80), Said("mail.empty"), 48, White, TextAnchor.MiddleCenter, true); return; }
        letter = Mathf.Clamp(letter, 0, list.Count - 1); bool turned = fresh || letter != shownLetter; shownLetter = letter;
        const int Slots = 5; const float Step = 207, High = 193;
        for (int i = 0; i < Slots; i++)
        {
            var r = At(all, 40, 40 + i * Step, 640, High);
            if (i >= list.Count) { Flat(At(r, 0, 0, 640, High), A(Color.white, .05f)).Round(20); Flat(At(r, 0, 0, 640, High), A(Color.white, .16f)).Round(20).Line(2); MenuSign(At(r, 292, (High - 56) / 2, 56, 56), "mail", A(White, .16f)); continue; }          // room for the next letter
            int n = i; var l = list[i]; bool on = i == letter; places["letter" + i] = r; if (fresh) Come(r, new Vector2(0, -Rise), .05f * i);
            Framed(r, 640, High, on ? .98f : .84f); if (on) Flat(At(r, 0, 30, 9, High - 60), Fire);          // each letter on its own plate
            // The chosen one: in a warm light and larger.
            if (on) Flat(At(r, 34, 58, 76, 76), A(Fire, .4f)).Capsule(38).Soft(44);
            float s = on ? 76 : 56; MenuSign(At(r, 72 - s / 2, High / 2 - s / 2, s, s), l.taken ? "check" : "mail", l.taken ? Lead : Fire);
            string title = Said($"mail.{l.id}.title"); float big = on ? 42 : 36; Word(At(r, 136, 46, 470, 56), title, (int)Mathf.Min(big, big * 470 / Wide(title, big)), l.taken ? Lead : Ink, thick: true, dark: false); Word(At(r, 136, 108, 470, 40), Said($"mail.{l.id}.from"), 28, Lead, dark: false);
            if (!l.taken) Waits_(r, -10, -8);
            OnTap(Flat(At(r, 0, 0, 640, High), Clear), () => { letter = n; Open("mail"); });
        }
        // The open letter: a painted head with its name, the words, and what it brings.
        var m = list[letter]; float W = Broad - 770, H = 1024; var p = At(all, 720, 40, W, H); if (turned) Slide(p, 50); Framed(p, W, H, .97f);
        View(At(p, 14, 14, W - 28, 330), "Places/village", new Color(.66f, .64f, .70f)).Round(18); Flat(At(p, 14, 124, W - 28, 220), A(Pit, 0)).Foot(A(Pit, .92f)).Ramp(0, .8f).Round(18).free = true;
        string head = Said($"mail.{m.id}.title"); Word(At(p, 56, 196, W - 112, 76), head, (int)Mathf.Min(60, 60 * (W - 120) / Wide(head, 60)), White, thick: true); Word(At(p, 56, 278, 1040, 40), Said($"mail.{m.id}.from"), 30, Pale);
        Word(At(p, 56, 378, Mathf.Min(1300, W - 112), 210), Said($"mail.{m.id}.text"), 36, Ink, TextAnchor.UpperLeft, false, false, true); Flat(At(p, 40, 606, W - 80, 1.5f), A(Hair, .7f));
        List<Reward> gifts = Given(m.reward); for (int i = 0; i < gifts.Count; i++)
        {
            var got = gifts[i]; var cell = At(p, 40 + i * 260, 636, 240, 280); Flat(At(cell, 0, 0, 240, 280), A(Ink, .07f)).Round(18); Marks(cell, 240, 280, A(RareTone(Worths[(int)got.what]), .9f));
            var it = Item_(cell, 10, 30, 220, got.what, got.amount); if (m.taken) Faded(it); else if (fresh || turned) Come(it, new Vector2(0, -Rise), .1f + .06f * i);
        }
        if (m.taken) { MenuSign(At(p, W - 390, H - 108, 52, 52), "check", Lead); Word(At(p, W - 322, H - 114, 280, 64), Said("claimed"), 38, Lead, dark: false); }
        else Orange(p, W - 40 - MainW, H - 40 - MainH, true, "mailclaim", Said("claim"), () => { if (Progress.Take(m)) { Sound.Play(Cue.Reward); Open("mail"); } });
    }
}
