using UnityEngine;
using UnityEngine.UI;

/// <summary>Missions and mail (Design/UI.md, drawings 17 and 18): the daily missions and the one that is done once, and the letters with what they bring.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- missions

    /// <summary>Where "Go" of a mission leads; null: nowhere, it follows from the others.</summary>
    static string Toward(string id) => id switch { "daily_rounds" or "daily_giant" or "once_first_chapter" => "chapters", "daily_raise" => "heroes", _ => null };
    static bool Due(Mission m) => !m.taken && m.have >= m.need;

    void MissionsPage()
    {
        var all = Ledger("missions", Said("missions"), () => Open(Back_("missions")), Drawing ? new[] { Reward.Of.Coins, Reward.Of.Tickets, Reward.Of.Books } : new[] { Reward.Of.Coins, Reward.Of.Books });
        float y = -20; bool daily = false, once = false;
        foreach (var mission in Progress.Missions)
        {
            var m = mission;
            if (m.daily && !daily) { daily = true; Head(Said("missions.daily"), Said("missions.new", Amounts.DayStarts)); }
            if (!m.daily && !once) { once = true; y += 6; Head(Said("missions.once"), ""); }
            const float w = 1840, h = Finger; var r = Sheet_(all, 40, y, w, h, m.taken ? A(Color.white, .6f) : Color.white); places["mission" + m.id] = r; y += h + 10;
            string name = Said("mission." + m.id, m.need); Word(At(r, 50, 28, 780, 60), name, (int)Mathf.Min(40, 40 * 780 / Wide(name, 40)), m.taken ? Lead : Ink, thick: true, dark: false);
            Flat(At(r, 50, 108, 600, 14), Plate).Round(8); if (m.have > 0) Flat(At(r, 50, 108, 600 * Mathf.Min(1, (float)m.have / m.need), 14), Fire).Round(8);
            Word(At(r, 670, 95, 160, 40), $"{m.have} / {m.need}", 30, Lead, dark: false);
            Prizes(r, 900, (h - 44) / 2, m.reward, 44, m.taken ? Lead : Ink);
            string way = Toward(m.id);
            if (m.taken) { MenuSign(At(r, w - 300, (h - 48) / 2, 48, 48), "check", Lead); Word(At(r, w - 236, 0, 220, h), Said("claimed"), 34, Lead, dark: false); }
            else if (Due(m)) Orange(r, w - 30 - SmallW, (h - SmallH) / 2, false, "claim" + m.id, Said("claim"), () => { if (Progress.Take(m)) { Sound.Play(Cue.Reward); Open("missions"); } });
            else if (way != null) Press(r, w - 30 - SmallW, (h - SmallH) / 2, SmallW, SmallH, "go" + m.id, Said("go"), Kind_.White, () => Go(way), size: 31);
            if (Due(m)) Waits_(r, -10, -10);
        }

        void Head(string name, string note)
        {
            Word(At(all, 44, y, 500, 40), name, 32, Ink, thick: true, dark: false); if (note != "") Word(At(all, 1280, y, 596, 40), note, 26, Lead, TextAnchor.MiddleRight, false, false); y += 46;
        }
    }

    // ---------------------------------------------------------------- mail

    int letter;

    void MailPage()
    {
        var all = Ledger("mail", Said("mail"), () => Open(Back_("mail"))); var list = Progress.Mail;
        if (list.Count == 0) { Word(At(all, 0, 480, 1920, 80), Said("mail.empty"), 44, Lead, TextAnchor.MiddleCenter, true, false); return; }
        letter = Mathf.Clamp(letter, 0, list.Count - 1);
        for (int i = 0; i < list.Count && i < 5; i++)
        {
            int n = i; var l = list[i]; var r = Sheet_(all, 40, 110 + i * 184, 640, 168, l.taken ? A(Color.white, .65f) : Color.white); places["letter" + i] = r;
            MenuSign(At(r, 40, 52, 64, 64), l.taken ? "check" : "mail", l.taken ? Lead : Fire);
            string title = Said($"mail.{l.id}.title"); Word(At(r, 136, 34, 470, 56), title, (int)Mathf.Min(38, 38 * 470 / Wide(title, 38)), l.taken ? Lead : Ink, thick: true, dark: false); Word(At(r, 136, 96, 470, 40), Said($"mail.{l.id}.from"), 28, Lead, dark: false);
            if (i == letter) Flat(At(r, 0, 0, 640, 168), Fire).Cut(28).Line(6);
            if (!l.taken) Waits_(r, -10, -10);
            OnTap(Flat(At(r, 0, 0, 640, 168), Clear), () => { letter = n; Open("mail"); });
        }
        var m = list[letter]; var p = Sheet_(all, 720, 110, 1160, 904, Color.white);
        string head = Said($"mail.{m.id}.title"); Word(At(p, 56, 40, 1040, 70), head, (int)Mathf.Min(52, 52 * 1040 / Wide(head, 52)), Ink, thick: true, dark: false); Word(At(p, 56, 116, 1040, 40), Said($"mail.{m.id}.from"), 30, Lead, dark: false); Flat(At(p, 56, 172, 1048, 2), Hair);
        Word(At(p, 56, 200, 1048, 340), Said($"mail.{m.id}.text"), 36, Ink, TextAnchor.UpperLeft, false, false, true);
        var gifts = Given(m.reward); for (int i = 0; i < gifts.Count; i++)
        {
            var got = gifts[i]; var t = At(p, 56 + i * 220, 560, 200, 190); Flat(t, A(Plate, .7f)).Cut(24); Worth(t, 55, 26, 90, got.what); Word(At(t, 0, 128, 200, 50), Amount(got.amount), 40, Ink, TextAnchor.MiddleCenter, true, false);
        }
        if (m.taken) { MenuSign(At(p, 760, 788, 48, 48), "check", Lead); Word(At(p, 824, 780, 300, 64), Said("claimed"), 36, Lead, dark: false); }
        else Orange(p, 1104 - SmallW, 768, false, "mailclaim", Said("claim"), () => { if (Progress.Take(m)) { Sound.Play(Cue.Reward); Open("mail"); } });
    }
}
