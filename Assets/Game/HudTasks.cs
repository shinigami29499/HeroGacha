using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Missions and mail (Design/UI.md, drawings 17 and 18, in the shapes of "Shapes and motion"): the daily missions and the one that is done once, and the letters with what they bring.
/// Rows and letters stand on the ground itself, parted by thin lines and room; no boxes.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- missions

    /// <summary>Where "Go" of a mission leads; null: nowhere, it follows from the others.</summary>
    static string Toward(string id) => id switch { "daily_rounds" or "daily_giant" or "once_first_chapter" => "chapters", "daily_raise" => "heroes", _ => null };
    static bool Due(Mission m) => !m.taken && m.have >= m.need;

    void MissionsPage()
    {
        bool fresh = open != "missions";
        var all = Ledger("missions", Said("missions"), () => Open(Back_("missions")), Drawing ? new[] { Reward.Of.Coins, Reward.Of.Tickets, Reward.Of.Books } : new[] { Reward.Of.Coins, Reward.Of.Books });
        float y = 34; bool daily = false, once = false; int row = 0;
        foreach (var mission in Progress.Missions)
        {
            var m = mission;
            if (m.daily && !daily) { daily = true; Heading(Said("missions.daily"), Said("missions.new", Amounts.DayStarts)); }
            if (!m.daily && !once) { once = true; y += 6; Heading(Said("missions.once"), ""); }
            const float h = Finger; float w = Broad - 80; var r = At(all, 40, y, w, h); places["mission" + m.id] = r; y += h + 10; if (fresh) Come(r, new Vector2(0, -Rise), .05f * row); row++;
            Flat(At(r, 0, 0, w, 1.5f), A(Hair, .6f));
            string name = Said("mission." + m.id, m.need); Word(At(r, 50, 28, 780, 60), name, (int)Mathf.Min(40, 40 * 780 / Wide(name, 40)), m.taken ? Lead : Ink, thick: true, dark: false);
            // How far it is: a thin line and the count beside it.
            Flat(At(r, 50, 114, 600, 5), A(Hair, .35f)).Capsule(2.5f); if (m.have > 0) Flat(At(r, 50, 114, 600 * Mathf.Min(1, (float)m.have / m.need), 5), m.taken ? Lead : Fire).Capsule(2.5f);
            var count = Word(At(r, 670, 96, 160, 40), "", 30, Lead, dark: false); Climb(count, Before("mission" + m.id, m.have), m.have, v => $"{Mathf.RoundToInt(v)} / {m.need}");
            for (int i = 0; i < m.reward.Count; i++) { var got = m.reward[i]; var it = Item_(r, w - 960 + i * 150, (h - 140) / 2 + 2, 140, got.what, got.amount); if (m.taken) Faded(it); }
            string way = Toward(m.id);
            if (m.taken) { MenuSign(At(r, w - 300, (h - 48) / 2, 48, 48), "check", Lead); Word(At(r, w - 236, 0, 220, h), Said("claimed"), 34, Lead, dark: false); }
            else if (Due(m)) Orange(r, w - 30 - SmallW, (h - SmallH) / 2, false, "claim" + m.id, Said("claim"), () => { if (Progress.Take(m)) { Sound.Play(Cue.Reward); Open("missions"); } });
            else if (way != null) Press(r, w - 30 - SmallW, (h - SmallH) / 2, SmallW, SmallH, "go" + m.id, Said("go"), Kind_.White, () => Go(way), size: 31);
            if (Due(m)) Waits_(r, 4, 43);
        }

        void Heading(string name, string note)
        {
            Word(At(all, 44, y, 500, 40), name, 32, Ink, thick: true, dark: false); if (note != "") Word(At(all, Broad - 640, y, 596, 40), note, 26, Lead, TextAnchor.MiddleRight, false, false); y += 46;
        }
    }

    // ---------------------------------------------------------------- mail

    int letter, shownLetter;          // the one that is chosen, and the one shown last

    void MailPage()
    {
        bool fresh = open != "mail";
        var all = Ledger("mail", Said("mail"), () => Open(Back_("mail"))); var list = Progress.Mail;
        if (list.Count == 0) { Word(At(all, 0, 480, Broad, 80), Said("mail.empty"), 44, Lead, TextAnchor.MiddleCenter, true, false); return; }
        letter = Mathf.Clamp(letter, 0, list.Count - 1); bool turned = fresh || letter != shownLetter; shownLetter = letter;
        for (int i = 0; i < list.Count && i < 5; i++)
        {
            int n = i; var l = list[i]; bool on = i == letter; var r = At(all, 40, 110 + i * 184, 640, 168); places["letter" + i] = r; if (fresh) Come(r, new Vector2(0, -Rise), .05f * i);
            Framed(r, 640, 168, on ? .95f : .55f); if (on) Flat(At(r, 0, 24, 7, 120), Fire);          // each letter on its own plate
            // The chosen one: in a warm light and larger.
            if (on) Flat(At(r, 34, 46, 76, 76), A(Fire, .4f)).Capsule(38).Soft(44);
            float s = on ? 76 : 56; MenuSign(At(r, 72 - s / 2, 84 - s / 2, s, s), l.taken ? "check" : "mail", l.taken ? Lead : Fire);
            string title = Said($"mail.{l.id}.title"); float big = on ? 42 : 36; Word(At(r, 136, 34, 470, 56), title, (int)Mathf.Min(big, big * 470 / Wide(title, big)), l.taken ? Lead : Ink, thick: true, dark: false); Word(At(r, 136, 96, 470, 40), Said($"mail.{l.id}.from"), 28, Lead, dark: false);
            if (!l.taken) Waits_(r, 0, 10);
            OnTap(Flat(At(r, 0, 0, 640, 168), Clear), () => { letter = n; Open("mail"); });
        }
        // The open letter: words on the ground itself.
        var m = list[letter]; float room = Broad - 760; Framed(At(all, 720, 110, room - 10, 940), room - 10, 940, .8f); var p = At(all, 720, 110, room, 904); if (turned) Slide(p, 50);
        string head = Said($"mail.{m.id}.title"); Word(At(p, 56, 40, room - 120, 70), head, (int)Mathf.Min(56, 56 * (room - 120) / Wide(head, 56)), Ink, thick: true, dark: false); Word(At(p, 56, 116, 1040, 40), Said($"mail.{m.id}.from"), 30, Lead, dark: false); Flat(At(p, 56, 172, room - 112, 1.5f), A(Hair, .6f));
        Word(At(p, 56, 200, Mathf.Min(1300, room - 112), 340), Said($"mail.{m.id}.text"), 36, Ink, TextAnchor.UpperLeft, false, false, true);
        List<Reward> gifts = Given(m.reward); for (int i = 0; i < gifts.Count; i++)
        {
            var got = gifts[i]; var it = Item_(p, 56 + i * 220, 550, 200, got.what, got.amount); if (m.taken) Faded(it); else if (fresh || turned) Come(it, new Vector2(0, -Rise), .1f + .06f * i);
        }
        if (m.taken) { MenuSign(At(p, room - 400, 788, 48, 48), "check", Lead); Word(At(p, room - 336, 780, 300, 64), Said("claimed"), 36, Lead, dark: false); }
        else Orange(p, room - 56 - SmallW, 768, false, "mailclaim", Said("claim"), () => { if (Progress.Take(m)) { Sound.Play(Cue.Reward); Open("mail"); } });
    }
}
