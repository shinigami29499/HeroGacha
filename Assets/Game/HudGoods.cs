using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Recruit (Design/UI.md, drawings 13 and 14), with what the rules have: one ticket a draw and every hero with the same chance. Items and shop stand in HudItems.cs.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- recruit

    (Job hero, bool fresh, int shards)? pulled;          // what the last draw gave, while it is shown

    void RecruitPage()
    {
        var all = Ledger("recruit", Said("recruit"), () => Open(Back_("recruit")), Reward.Of.Tickets); var list = Amounts.Built;
        // Every hero that can come, each with its chance.
        float w = Mathf.Min(400, (900 - (list.Length - 1) * 30) / list.Length), x = 60, y = 150;
        foreach (var job in list)
        {
            var card = HeroCard(all, "recruit", job, x, y, w); string chance = Said("recruit.chance", Mathf.RoundToInt(100f / list.Length));
            Word(At(all, x, y + card.sizeDelta.y + 14, w, 40), chance, 32, Ink, TextAnchor.MiddleCenter, true, false); x += w + 30;
        }
        var board = Sheet_(all, 1020, 150, 860, 440, Color.white); Worth(board, 50, 50, 96, Reward.Of.Tickets);
        Word(At(board, 180, 50, 600, 96), Said("recruit.title"), 56, Ink, thick: true, dark: false);
        Word(At(board, 50, 190, 760, 220), Said("recruit.rule", Amounts.Shards), 34, Lead, TextAnchor.UpperLeft, false, false, true);
        bool can = Progress.Tickets > 0;
        Orange(all, 1880 - MainW, 850, true, "recruitdraw", Said("recruit.draw"), Draw_, can: can); Worth(all, 1880 - MainW / 2 - 50, 782, 48, Reward.Of.Tickets); Word(At(all, 1880 - MainW / 2 + 10, 782, 80, 48), "1", 42, can ? Ink : Lead, thick: true, dark: false);          // what it costs stands over it
        if (!can)
        {
            Word(At(all, 1020, 620, 860, 50), Said("recruit.none"), 36, Ink, thick: true, dark: false);
            Press(all, 1020, 850, 300, MainH, "recruitget", Said("missions"), Kind_.White, () => Go("missions"));
        }
        if (pulled is { } got) Drawn(got, can);
    }

    void Draw_() { var got = Progress.Recruit(); if (got == null) return; pulled = got; Sound.Play(got.Value.fresh ? Cue.Joined : Cue.Reward); Open("recruit"); }

    /// <summary>What the draw gave, over the page.</summary>
    void Drawn((Job hero, bool fresh, int shards) got, bool again)
    {
        var over = Whole(screens["recruit"], "Drawn"); Flat(over, A(Night, .9f)).raycastTarget = true; var all = Box(over, Mid, 0, 0, 1920, 1080);
        Word(At(all, 0, 60, 1920, 90), got.fresh ? Said("recruit.new") : Said("recruit.shards", got.shards), 70, got.fresh ? Gold : White, TextAnchor.MiddleCenter, true);
        HeroCard(all, "recruit", got.hero, 960 - 190, 180, 380); TitleOf(all, Kit.Of(got.hero).hero, 460, 732, 1000, 38, TextAnchor.MiddleCenter);
        Press(all, again ? 480 : 730, 880, MainW, MainH, "recruitdone", Said("done"), Kind_.White, () => { pulled = null; Open("recruit"); });
        if (again) Orange(all, 980, 880, true, "recruitagain", Said("recruit.again"), Draw_);
    }
}
