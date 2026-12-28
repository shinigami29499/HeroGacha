using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Recruit, items and shop (Design/UI.md, drawings 13, 14, 16 and 19), with what the rules have: one ticket a draw and every hero with the same chance, four kinds of things and the shards of each hero, two goods and the free daily gift.</summary>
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
        var draw = Press(all, 1360, 800, 520, 200, "recruitdraw", "", Kind_.Orange, Draw_, can);
        Word(At(draw, 0, 26, 520, 90), Said("recruit.draw"), 70, can ? Color.white : Lead, TextAnchor.MiddleCenter, true, false); MenuSign(At(draw, 208, 130, 48, 48), "ticket", can ? Color.white : Lead); Word(At(draw, 266, 130, 80, 48), "1", 42, can ? Color.white : Lead, thick: true, dark: false);
        if (!can)
        {
            Word(At(all, 1020, 620, 860, 50), Said("recruit.none"), 36, Ink, thick: true, dark: false);
            Press(all, 1020, 820, 300, 160, "recruitget", Said("missions"), Kind_.White, () => Go("missions"));
        }
        if (pulled is { } got) Drawn(got, can);
    }

    void Draw_() { var got = Progress.Recruit(); if (got == null) return; pulled = got; Open("recruit"); }

    /// <summary>What the draw gave, over the page.</summary>
    void Drawn((Job hero, bool fresh, int shards) got, bool again)
    {
        var over = Whole(screens["recruit"], "Drawn"); Flat(over, A(Night, .9f)).raycastTarget = true; var all = Box(over, Mid, 0, 0, 1920, 1080);
        Word(At(all, 0, 60, 1920, 90), got.fresh ? Said("recruit.new") : Said("recruit.shards", got.shards), 70, got.fresh ? Gold : White, TextAnchor.MiddleCenter, true);
        HeroCard(all, "recruit", got.hero, 960 - 190, 180, 380);
        Press(all, again ? 500 : 750, 880, 420, 150, "recruitdone", Said("done"), Kind_.White, () => { pulled = null; Open("recruit"); });
        if (again) Press(all, 1000, 880, 420, 150, "recruitagain", Said("recruit.again"), Kind_.Orange, Draw_);
        Hold("recruit");
    }

    // ---------------------------------------------------------------- items

    int thing;          // the tile that is chosen: 0 to 3 as Reward.Of, then one for the shards of each hero the player has

    void ItemsPage()
    {
        var all = Ledger("items", Said("items"), () => Open(Back_("items")));
        var shards = new List<Job>(); foreach (var j in Amounts.Built) if (Progress.Owns(j)) shards.Add(j);
        thing = Mathf.Clamp(thing, 0, 3 + shards.Count);
        const float side = 250, gap = 20;
        for (int i = 0; i < 4 + shards.Count; i++)
        {
            int n = i; var r = Sheet_(all, 40 + i % 4 * (side + gap), 160 + i / 4 * (side + gap), side, side, Color.white); places["item" + i] = r;
            string count = Amount(i < 4 ? Owned((Reward.Of)i) : Progress.Shards(shards[i - 4]));
            if (i < 4) Worth(r, 65, 34, 120, (Reward.Of)i);
            else { var k = Kit.Of(shards[i - 4]); Draw(At(r, 55, 24, 140, 140), Portrait(k, 0, 1, .8f), Color.white).Cut(24); Flat(At(r, 55, 154, 140, 10), Element(k).strip); }
            Word(At(r, 20, 176, side - 40, 56), count, 46, Ink, TextAnchor.MiddleRight, true, false);
            if (i == thing) Flat(At(r, 0, 0, side, side), Fire).Cut(28).Line(7);
            OnTap(Flat(At(r, 0, 0, side, side), Clear), () => { thing = n; Open("items"); });
        }
        // The chosen one: what it is and where it comes from.
        var p = Sheet_(all, 1150, 150, 730, 890, Color.white); bool shard = thing >= 4; string name = shard ? Said("item.shards", Kit.Of(shards[thing - 4]).hero) : Said(WorthKeys[thing]);
        Word(At(p, 40, 30, 650, 66), name, (int)Mathf.Min(50, 50 * 650 / Wide(name, 50)), Ink, thick: true, dark: false); Flat(At(p, 40, 106, 90, 6), Fire);
        Word(At(p, 40, 130, 650, 130), Said(shard ? "item.shards.text" : WorthKeys[thing] + ".text"), 30, Lead, TextAnchor.UpperLeft, false, false, true);
        Word(At(p, 40, 268, 650, 40), Said("where"), 28, Ink, thick: true, dark: false);
        // Where it comes from, as Amounts has it.
        string[] from = thing switch { 0 => new[] { "story", "missions", "mail", "gift" }, 1 => new[] { "story" }, 2 => new[] { "missions", "mail", "shop" }, 3 => new[] { "story", "missions", "shop", "gift" }, _ => new[] { "recruit" } };
        for (int i = 0; i < from.Length; i++)
        {
            string way = from[i], page = way == "story" ? "chapters" : way == "gift" ? "shop" : way; float y = 316 + i * 140;
            Flat(At(p, 40, y + 4, 650, 128), A(Plate, .6f)).Cut(20); Word(At(p, 70, y, 400, 136), Said("where." + way), 34, Ink, thick: true, dark: false);
            Press(p, 470, y - 4, 220, 144, "itemgo" + i, Said("go"), Kind_.White, () => Go(page), size: 36);
        }
    }

    // ---------------------------------------------------------------- shop

    void ShopPage()
    {
        var all = Ledger("shop", Said("shop"), () => Open(Back_("shop")), Reward.Of.Coins, Reward.Of.Gems);
        const float w = 520, h = 700, gap = 60; var goods = Progress.Shop; float x = 960 - ((goods.Count + 1) * w + goods.Count * gap) / 2;
        // The free daily gift first.
        bool ready = Progress.GiftReady; var gift = Card(x, "shop.gift"); for (int i = 0; i < Progress.Gift.Count; i++) { var g = Progress.Gift[i]; float cx = w / 2 - Progress.Gift.Count * 110 + i * 220; Worth(gift, cx + 40, 170, 140, g.what); Word(At(gift, cx, 330, 220, 60), "+" + Amount(g.amount), 48, Ink, TextAnchor.MiddleCenter, true, false); }
        Press(gift, 40, 500, w - 80, 160, "shopgift", Said(ready ? "shop.free" : "shop.taken"), Kind_.Orange, () => { if (Progress.TakeGift()) Open("shop"); }, ready);
        if (ready) Waits_(gift, w - 20, -12);
        foreach (var good in goods)
        {
            x += w + gap; var one_ = Card(x, "shop." + good.id); var g = good.gives[0]; Worth(one_, w / 2 - 80, 160, 160, g.what); Word(At(one_, 0, 340, w, 60), "x" + Amount(g.amount), 48, Ink, TextAnchor.MiddleCenter, true, false);
            bool can = Owned(good.price.what) >= good.price.amount; var buy = Press(one_, 40, 500, w - 80, 160, "shop" + good.id, "", Kind_.Ink, () => { if (Progress.Buy(good)) Open("shop"); }, can);
            string price = Amount(good.price.amount); float wide = 64 + 18 + Wide(price, 52), left = (w - 80 - wide) / 2; MenuSign(At(buy, left, 48, 64, 64), Worths[(int)good.price.what], can ? Color.white : Lead); Word(At(buy, left + 82, 0, wide, 160), price, 52, can ? Color.white : Lead, thick: true, dark: false);
        }
        Word(At(all, 0, 940, 1920, 50), Said("shop.note"), 30, Lead, TextAnchor.MiddleCenter, false, false);

        RectTransform Card(float at, string key) { var r = Sheet_(all, at, 180, w, h, Color.white); Word(At(r, 20, 40, w - 40, 70), Said(key), 44, Ink, TextAnchor.MiddleCenter, true, false); Flat(At(r, w / 2 - 40, 120, 80, 6), Fire); return r; }
    }
}
