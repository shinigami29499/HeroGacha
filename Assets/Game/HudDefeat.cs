using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>A lost fight, of the story (HudResult) or the endless one (HudPages): the whole glass, the cards of the team that fell, and the way to level up the weakest of them (gamer review, 30 December 2026: "a small grey box with no hero, no reason and no advice").</summary>
public partial class Hud
{
    /// <summary>Calls act in the first picture after its page is shown again. Not at once: nothing may be built or torn down while a page is being switched on.</summary>
    class Anew : MonoBehaviour { public Action act; bool due; void OnEnable() => due = true; void LateUpdate() { if (!due || act == null) return; due = false; act(); } }

    /// <summary>Under the words and above the row of buttons (on a nearly square glass the level button has no room in that row and stands above it, over "Fight again"): a card for every hero who took the field, large, and at the foot the button that levels up the weakest of them. page: whose pictures these are.</summary>
    void Fallen(RectTransform all, string page)
    {
        var team = new List<Job>(); var slots = new HashSet<int>(); foreach (var h in Hero.Team) if (h && slots.Add(h.Slot)) team.Add(h.half != Hero.Half.None ? Job.Supporter : h.job);          // the two sisters are one place
        if (team.Count == 0) team.AddRange(Progress.Fielded()); if (team.Count == 0) return;
        int weak = -1; for (int i = 0; i < team.Count; i++) { var j = team[i]; if (!Progress.Owns(j) || Progress.Level(j) >= Amounts.Top) continue; if (weak < 0 || Progress.Level(j) < Progress.Level(team[weak]) || Progress.Level(j) == Progress.Level(team[weak]) && Progress.Stars(j) < Progress.Stars(team[weak])) weak = i; }
        const float Gap = 24; float wide = ((RectTransform)pages).rect.width, room = wide - EdgeL - EdgeR; bool narrow = room < 690 + 30 + 480 + 30 + MainW;          // 690: Home and Heroes at the left
        float tall = narrow ? 600 : 720, w = Mathf.Min(440, tall * 5 / 7, (room - (team.Count - 1) * Gap) / team.Count), h_ = Mathf.Round(w * 7 / 5), x = EdgeL + (room - team.Count * w - (team.Count - 1) * Gap) / 2, y = 440 + (tall - h_) / 2;
        for (int i = 0; i < team.Count; i++)
        {
            var card = HeroCard(all, page, team[i], x + i * (w + Gap), y, w);
            // The fallen are dimmed; the weakest stands out by light, a golden edge and the mark of something that waits.
            if (i != weak) { Flat(At(card, 0, 0, w, h_), A(Night, .38f)).Round(CornerL); continue; }
            Flat(At(card, -6, -6, w + 12, h_ + 12), Gold).Round(CornerL).Line(8); Waits_(card, w - 46, 16);
        }
        if (weak < 0) return; var who = team[weak];
        Press(all, wide - EdgeR - (narrow ? 480 : MainW + 30 + 480), PageH - EdgeB - MainH + 8 - (narrow ? 124 : 0), 480, 104, page + "raise", Said("raise") + "  ·  " + Kit.Of(who).hero, Kind_.White, () => { came.Clear(); hub = "home"; if (shown != who) form = 0; shown = who; Open("raise"); });
    }

    /// <summary>A lost story fight: why, what the cleared rounds gave, who fell and where to go on.</summary>
    void LostPage(RectTransform all, int chapter, List<Reward> got)
    {
        float wide = ((RectTransform)pages).rect.width, left = EdgeL, right = wide - EdgeR, y = PageH - EdgeB - MainH;
        Flat(Whole(all, "Dark"), A(Night, .45f));
        Word(At(all, left, EdgeT + 90, 1200, 110), Said("result.lost"), TextHuge, Color.white, thick: true);
        if (chapter >= 0 && chapter < Chapters.Count) Word(At(all, left, 244, 1400, 56), Chapters[chapter].title, TextHead, White, thick: true);
        Word(At(all, left, 308, 1400, 48), Said("hint.lost"), TextBody, White);
        if (got.Count > 0)
        {
            Word(At(all, right - 700, 150, 700, 44), Said("result.gained"), TextBody, Dim, TextAnchor.MiddleRight); float x = right;
            for (int i = got.Count - 1; i >= 0; i--) { string n = "+" + Amount(got[i].amount); float said = Wide(n, 48); Word(At(all, x - said, 204, said, 64), n, TextHead, Color.white, TextAnchor.MiddleLeft, true); Worth(all, x - said - 72, 204, IconXL, got[i].what); x -= said + 116; }
        }
        Fallen(all, "result");
        bool young = Newcomer; if (!young) Press(all, left, y + 8, 330, 104, "resulthome", Said("result.home"), Kind_.White, ToHome);
        Press(all, young ? left : left + 360, y + 8, 330, 104, "resultheroes", Said("result.heroes"), Kind_.White, () => { came.Clear(); Open("heroes"); });
        Orange(all, right - MainW, y, true, "resultagain", Said("result.retry"), () => Again_(chapter)); Header(all, "resultback", "", () => Open("chapters"));
    }
}
