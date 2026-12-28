using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The skills of a hero one by one (Design/UI.md, "The skill page"): opened by a tap on a card of the page of the hero. At the left all skills with their pictures, at the right the chosen one: the large picture, name, kind and cost, the whole text in large letters, and beside it every marked word explained, so that nothing has to be held.
/// The orange button plays the skill in the playground; the way back from there leads here again. All words come from Kit.cs and Glossary.cs.</summary>
public partial class Hud
{
    int skillAt; string skillFault = ""; static Job? skillBack;          // skillBack: the playground was entered from this page of this hero, out of the home screen
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void NoSkill() => skillBack = null;

    /// <summary>In the order of the page of the hero: the skill, the ultimate, the two passives, the passive of the class.</summary>
    static List<Skill> Told(Kit k) { var all = new List<Skill> { k.Active, k.Ultimate, k.First, k.Other }; if (k.Own != null) all.Add(k.Own); return all; }
    static string Kind(Kit k, Skill s) => s == k.Ultimate ? "ULTIMATE" : s == k.Active ? s.auto ? "AUTO SKILL" : "SKILL" : s.tag.ToUpperInvariant();
    static bool Plays(Job job, string name) => Playground.Actions(job).Exists(a => a.name == name);

    /// <summary>Only for checks: what does not fit or is not known on the skill page, "" if all is well; and how many skills it has.</summary>
    public static (string fault, int count) SkillState => (one.skillFault, Told(Kit.Of(one.shown)).Count);

    void ShowSkill(int i) { skillAt = i; Open("skill"); }

    void SkillPage()
    {
        var k = Kit.Of(shown); var told = Told(k); skillAt = Mathf.Clamp(skillAt, 0, told.Count - 1); skillFault = ""; ruler = Prose.Ruler(plain, heavy, pages.GetComponent<Canvas>().scaleFactor);
        var all = Ledger("skill", k.hero, () => Open("hero"));
        const float Top = 150, Step = 172, High = 156, RowW = 440;
        for (int i = 0; i < told.Count; i++)
        {
            int n = i; var s = told[i]; bool on = i == skillAt; var r = At(all, 60, Top + i * Step, RowW, High); places["skill" + i] = r;
            Flat(At(r, 0, 5, RowW, High), new Color(.1f, .1f, .18f, .22f)).Cut(18).Soft(16); Flat(At(r, 0, 0, RowW, High), on ? Ink : Color.white).Cut(18); if (on) Flat(At(r, 0, 24, 8, High - 48), Fire);
            SkillTile(r, 22, 18, 120, k, s);
            var (rows, size) = Named(s.name, 31, RowW - 182); float y = (High - rows.Count * size * 1.14f - 30) / 2; foreach (string part in rows) { Word(At(r, 162, y, RowW - 182, size * 1.14f), part, (int)size, on ? Color.white : Ink, thick: true, dark: false); y += size * 1.14f; }
            string kind = Kind(k, s); Word(At(r, 162, y + 4, RowW - 182, 26), kind, (int)Mathf.Min(21, 21 * (RowW - 182) / Wide(kind, 21)), on ? Pale : Lead, thick: true, dark: false);
            OnTap(Flat(At(r, 0, 0, RowW, High), Clear), () => { if (n != skillAt) ShowSkill(n); });
        }

        // The chosen one on the dark card its colours are made for.
        const float W = 1348, H = 4 * Step + High, Side = 36, Pic = 360, Left = 684, Words = 790; var card = At(all, 532, Top, W, H); var it = told[skillAt]; bool great = it == k.Ultimate;
        Flat(At(card, 0, 8, W, H), new Color(.1f, .1f, .18f, .4f)).Cut(24).Soft(34); Flat(At(card, 0, 0, W, H), Deep).Cut(24); Flat(At(card, 0, 0, W, H), great ? Gold : it.auto ? Sky : A(White, .5f)).Cut(24).Line(3);
        SkillTile(card, Side, Side, Pic, k, it); Flat(At(card, Side, Side, Pic, Pic), A(White, .9f)).Cut(10).Line(3);
        const float Beside = Side + Pic + 24, Narrow = SmallW; var spots = new List<string>();
        var (name, big) = Named(it.name, 52, Narrow); float down = Side - 6; foreach (string part in name) { Word(At(card, Beside, down, Narrow, big * 1.14f), part, (int)big, great ? new Color(1, .784f, .31f) : White, thick: true, dark: false); down += big * 1.14f; }
        string sort = Kind(k, it); Word(At(card, Beside, down + 8, Narrow, 32), sort, (int)Mathf.Min(25, 25 * Narrow / Wide(sort, 25)), great ? Glossary.Burn : Glossary.Event, thick: true, dark: false); down += 56;
        if (great || it == k.Active)
        {
            string number = great ? "100" : k.rest.ToString("0.#"); var unit = Passage.Lay(great ? "[mana:mana]" : "[wait:sec]", k, 200, 25, ruler); float wide = Measure(number, 38); var c = At(card, Beside, down, 18 + wide + 10 + unit.wide + 18, 60); Flat(c, new Color(.15f, .14f, .21f)).Cut(10);
            Word(At(c, 18, 0, wide, 60), number, 38, Color.white, thick: true, dark: false); Say(c, 18 + wide + 10, 18, unit); foreach (var x in unit.spots) spots.Add(x.id);
        }
        if (Plays(shown, it.name)) { var job = shown; string play_ = it.name; Orange(card, Beside, Side + Pic - SmallH, false, "skilltry", "Playground", () => TrySkill(job, play_), "play"); }

        float from = Side + Pic + 30, room = H - from - 28; Passage text; float letters = 31; do text = Passage.Lay(it.text, k, Left, letters, ruler); while ((text.high > room || text.torn) && --letters >= Smallest);
        Say(card, Side, from, text); if (text.high > room || text.torn) skillFault += $" {it.name}: needs {text.high:0} of {room:0};"; foreach (string bad in text.wrong) skillFault += $" {it.name}: {bad};";
        foreach (var x in text.spots) spots.Add(x.id);

        // The marked words, each once, in the order of the text; what it costs comes last.
        if (great || it == k.Active) { string cost = spots[0]; spots.RemoveAt(0); spots.Add(cost); }
        Flat(At(card, Words - 34, Side, 2, H - 2 * Side), A(White, .22f)); const float wordsW = W - Words - Side, wordsH = H - 2 * Side, In = 64;
        var view = At(card, Words, Side, wordsW, wordsH); places["skillwords"] = view; Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); var list = At(view, 0, 0, wordsW, wordsH); var seen = new HashSet<string>(); float at = 0;
        foreach (string id in spots)
        {
            var g = Glossary.Of(id); if (g == null || !seen.Add(g.name + g.text)) continue; if (at > 0) { Flat(At(list, 0, at + 13, wordsW, 1.5f), A(White, .16f)); at += 28; }
            var p = Passage.Lay(g.text, k, wordsW - In - 14, 24, ruler, flat: true); foreach (string bad in p.wrong) skillFault += $" {g.name}: {bad};";
            Flat(At(list, 0, at + 2, 46, 46), g.color).Cut(23); var sign = Sign(At(list, 9, at + 11, 28, 28), g.sign == "star" ? "supporter" : g.sign, new Color(.085f, .08f, .12f)); if (g.sign == "star") sign.part = Star;
            Word(At(list, In, at, wordsW - In, 36), g.name, (int)Mathf.Min(29, 29 * (wordsW - In) / Wide(g.name, 29)), g.color, thick: true, dark: false); Say(list, In, at + 40, p); at += Mathf.Max(50, 40 + p.high);
        }
        if (at > wordsH) { list.sizeDelta = new Vector2(wordsW, at); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = list; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped; Thumb(push, wordsW - 5, 0, Dim); }

        void Say(RectTransform on, float x, float y, Passage p) { foreach (bool thick in new[] { false, true }) { var r = At(on, x, y, p.wide, p.high); var letters_ = r.gameObject.AddComponent<Prose>(); letters_.Say(p, thick ? heavy : plain, thick); letters_.raycastTarget = false; } }
    }

    /// <summary>The picture of a skill as a square; the passive of a class has a sign instead.</summary>
    void SkillTile(RectTransform on, float x, float y, float s, Kit k, Skill skill)
    {
        var r = At(on, x, y, s, s); int i = Array.IndexOf(k.skills, skill);
        if (i >= 0) { Late("skill", Draw(r, null, new Rect(0, 0, 1, 1), Color.white).Cut(10), k, "skill" + i, () => OldSkill(skill, 1)); return; }
        bool light = Element(k).sign == "light"; Flat(r, light ? new Color(.97f, .82f, .47f) : new Color(.94f, .478f, .11f)).Cut(10); Sign(At(r, s * .2f, s * .2f, s * .6f, s * .6f), skill.icon, light ? Ink : Color.white);
    }

    /// <summary>A name in one row or more, broken between words, as large as the longest word allows.</summary>
    (List<string> rows, float size) Named(string text, float size, float width)
    {
        var parts = text.Split(' '); foreach (string part in parts) size = Mathf.Floor(Mathf.Min(size, size * width / Mathf.Max(1, Measure(part, size)))); var rows = new List<string>();
        foreach (string part in parts) if (rows.Count > 0 && Measure(rows[^1] + " " + part, size) <= width) rows[^1] += " " + part; else rows.Add(part); return (rows, size);
    }

    /// <summary>Into the playground, where this skill is played as soon as the hero stands there. Out of the home screen the way back leads to this page again; out of a fight that was interrupted it leads to the fight, as always.</summary>
    static void TrySkill(Job job, string name) { bool home = one.hub == "home"; toHome = home; skillBack = home ? job : null; Try(job); playNext = name; }
    void SkillAgain() { if (skillBack is not { } job) return; skillBack = null; shown = job; Open("heroes"); Open("hero"); Open("skill"); }

    /// <summary>A small plus in the corner of a picture: a tap shows more.</summary>
    void More(RectTransform on, float s) { var r = At(on, on.sizeDelta.x - s - 6, on.sizeDelta.x - s - 6, s, s); Flat(r, A(Night, .82f)).Cut(8); Sign(At(r, s * .2f, s * .2f, s * .6f, s * .6f), "support", White); }
}
