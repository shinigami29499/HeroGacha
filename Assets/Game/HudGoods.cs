using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Recruit, items and shop (Design/UI.md, drawings 13, 14, 16 and 19), with what the rules have: one ticket a draw and every hero with the same chance, four kinds of things and the shards of each hero, two goods and the free daily gift.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- recruit

    Drawn? pulled;          // what the last draw gave, while it is shown

    void RecruitPage()
    {
        var all = Ledger("recruit", Said("recruit"), () => Open(Back_("recruit")), Reward.Of.Tickets); var list = Amounts.Built;
        // Every hero that can come, each with its chance.
        float w = Mathf.Min(400, (900 - (list.Length - 1) * 30) / list.Length), x = 60, y = 150;
        foreach (var job in list)
        {
            var card = HeroCard(all, "recruit", job, x, y, w); float part = 0; foreach (var one in Progress.Chances) if (one.hero == job) part += one.share; string chance = Said("recruit.chance", Mathf.RoundToInt(100 * part));
            Word(At(all, x, y + card.sizeDelta.y + 14, w, 40), chance, 32, Ink, TextAnchor.MiddleCenter, true, false); x += w + 30;
        }
        var board = Sheet_(all, 1020, 150, 860, 440, Color.white); Worth(board, 50, 50, 96, Reward.Of.Tickets);
        Word(At(board, 180, 50, 600, 96), Said("recruit.title"), 56, Ink, thick: true, dark: false);
        Word(At(board, 50, 190, 760, 220), Said("recruit.rule", Amounts.GreatShards), 34, Lead, TextAnchor.UpperLeft, false, false, true);
        bool can = Progress.Tickets > 0 || Progress.FreeDraw;
        Orange(all, 1880 - MainW, 850, true, "recruitdraw", Said("recruit.draw"), Draw_, can: can); Worth(all, 1880 - MainW / 2 - 50, 782, 48, Reward.Of.Tickets); Word(At(all, 1880 - MainW / 2 + 10, 782, 80, 48), "1", 42, can ? Ink : Lead, thick: true, dark: false);          // what it costs stands over it
        if (!can)
        {
            Word(At(all, 1020, 620, 860, 50), Said("recruit.none"), 36, Ink, thick: true, dark: false);
            Press(all, 1020, 850, 300, MainH, "recruitget", Said("missions"), Kind_.White, () => Go("missions"));
        }
        if (pulled is { } got) Drawn(got, can);
    }

    void Draw_() { var got = Progress.Recruit(1, Progress.FreeDraw); if (got == null) return; pulled = got[0]; Sound.Play(got[0].fresh ? Cue.Joined : Cue.Reward); Open("recruit"); }

    /// <summary>What the draw gave, over the page.</summary>
    void Drawn(Drawn got, bool again)
    {
        var over = Whole(screens["recruit"], "Drawn"); Flat(over, A(Night, .9f)).raycastTarget = true; var all = Box(over, Mid, 0, 0, 1920, 1080);
        if (got.gives is { } goods) { Worth(all, 960 - 130, 380, 120, goods.what); Word(At(all, 980, 380, 400, 120), Amount(goods.amount), 80, White, thick: true); }
        else Word(At(all, 0, 60, 1920, 90), got.fresh ? Said("recruit.new") : Said("recruit.shards", got.shards), 70, got.fresh ? Gold : White, TextAnchor.MiddleCenter, true);
        if (got.hero is { } who) { HeroCard(all, "recruit", who, 960 - 190, 180, 380); TitleOf(all, Kit.Of(who).hero, 460, 732, 1000, 38, TextAnchor.MiddleCenter); }
        Press(all, again ? 480 : 730, 880, MainW, MainH, "recruitdone", Said("done"), Kind_.White, () => { pulled = null; Open("recruit"); });
        if (again) Orange(all, 980, 880, true, "recruitagain", Said("recruit.again"), Draw_);
    }

    // ---------------------------------------------------------------- items

    int thing;          // the tile that is chosen: first what is useful, then one for the shards of each hero the player has

    void ItemsPage()
    {
        var all = Ledger("items", Said("items"), () => Open(Back_("items")));
        var shards = new List<Job>(); if (Drawing) foreach (var j in Amounts.Built) if (Progress.Owns(j)) shards.Add(j); int goods = Useful.Length;
        thing = Mathf.Clamp(thing, 0, goods - 1 + shards.Count);
        const float side = 250, gap = 20;
        for (int i = 0; i < goods + shards.Count; i++)
        {
            int n = i; var r = Sheet_(all, 40 + i % 4 * (side + gap), 60 + i / 4 * (side + gap), side, side, Color.white); places["item" + i] = r;
            string count = Amount(i < goods ? Owned(Useful[i]) : Progress.Shards(shards[i - goods]));
            if (i < goods) Worth(r, 65, 34, 120, Useful[i]);
            else { var k = Kit.Of(shards[i - goods]); Draw(At(r, 55, 24, 140, 140), Head(k), Color.white).Cut(24); Flat(At(r, 55, 154, 140, 10), Element(k).strip); }
            Word(At(r, 20, 176, side - 40, 56), count, 46, Ink, TextAnchor.MiddleRight, true, false);
            if (i == thing) Flat(At(r, 0, 0, side, side), Fire).Cut(28).Line(7);
            OnTap(Flat(At(r, 0, 0, side, side), Clear), () => { thing = n; Open("items"); });
        }
        // The chosen one: what it is and where it comes from.
        var p = Sheet_(all, 1150, 60, 730, 990, Color.white); bool shard = thing >= goods; var what = shard ? Reward.Of.Tickets : Useful[thing]; string key = shard ? "item.shards" : WorthKeys[(int)what], name = shard ? Said(key, Kit.Of(shards[thing - goods]).hero) : Said(key);
        Word(At(p, 40, 30, 650, 66), name, (int)Mathf.Min(50, 50 * 650 / Wide(name, 50)), Ink, thick: true, dark: false); Flat(At(p, 40, 106, 90, 6), Fire);
        Word(At(p, 40, 130, 650, 130), Said(key + ".text"), 30, Lead, TextAnchor.UpperLeft, false, false, true);
        Word(At(p, 40, 268, 650, 40), Said("where"), 28, Ink, thick: true, dark: false);
        // Where it comes from, as Amounts has it.
        string[] from = shard ? new[] { "recruit" } : what switch { Reward.Of.Coins => new[] { "story", "missions", "mail", "gift" }, Reward.Of.Gems => new[] { "story" }, Reward.Of.Tickets => new[] { "missions", "mail", "shop" }, _ => Drawing ? new[] { "story", "missions", "shop", "gift" } : new[] { "story", "missions", "gift" } };
        for (int i = 0; i < from.Length; i++)
        {
            string way = from[i], page = way == "story" ? "chapters" : way == "gift" ? "shop" : way; float y = 316 + i * (Finger + 1);
            Flat(At(p, 40, y + (Finger - 140) / 2, 650, 140), A(Plate, .6f)).Cut(20); Word(At(p, 70, y, 400, Finger), Said("where." + way), 34, Ink, thick: true, dark: false);
            Press(p, 454, y + (Finger - 90) / 2, 216, 90, "itemgo" + i, Said("go"), Kind_.White, () => Go(page), size: 36);          // drawn inside its row; the finger still has all it needs
        }
    }

    // ---------------------------------------------------------------- shop

    void ShopPage()
    {
        // Without recruiting there is nothing to buy: the page is the daily gift alone.
        var all = Ledger("shop", Said(Drawing ? "shop" : "shop.gift"), () => Open(Back_("shop")), Reward.Of.Coins, Drawing ? Reward.Of.Gems : Reward.Of.Books);
        const float w = 520, h = 700, gap = 60; IReadOnlyList<Good> goods = Drawing ? Progress.Shop : Array.Empty<Good>(); float x = 960 - ((goods.Count + 1) * w + goods.Count * gap) / 2;
        // The free daily gift first.
        bool ready = Progress.GiftReady; var gift = Card(x, "shop.gift"); for (int i = 0; i < Progress.Gift.Count; i++) { var g = Progress.Gift[i]; float cx = w / 2 - Progress.Gift.Count * 110 + i * 220; Worth(gift, cx + 40, 170, 140, g.what); Word(At(gift, cx, 330, 220, 60), "+" + Amount(g.amount), 48, Ink, TextAnchor.MiddleCenter, true, false); }
        Orange(gift, (w - SmallW) / 2, 536, false, "shopgift", Said(ready ? "shop.free" : "shop.taken"), () => { if (Progress.TakeGift()) { Sound.Play(Cue.Reward); Open("shop"); } }, can: ready);
        if (ready) Waits_(gift, w - 20, -12);
        foreach (var good in goods)
        {
            x += w + gap; var one_ = Card(x, "shop." + good.id); var g = good.gives[0]; Worth(one_, w / 2 - 80, 160, 160, g.what); Word(At(one_, 0, 340, w, 60), "x" + Amount(g.amount), 48, Ink, TextAnchor.MiddleCenter, true, false);
            bool can = Owned(good.price.what) >= good.price.amount; var buy = Press(one_, 40, 500, w - 80, 160, "shop" + good.id, "", Kind_.Ink, () => { if (Progress.Buy(good)) Open("shop"); }, can);
            string price = Amount(good.price.amount); float wide = 64 + 18 + Wide(price, 52), left = (w - 80 - wide) / 2; MenuSign(At(buy, left, 48, 64, 64), Worths[(int)good.price.what], can ? Color.white : Lead); Word(At(buy, left + 82, 0, wide, 160), price, 52, can ? Color.white : Lead, thick: true, dark: false);
        }
        if (Drawing) Word(At(all, 0, 940, 1920, 50), Said("shop.note"), 30, Lead, TextAnchor.MiddleCenter, false, false);

        RectTransform Card(float at, string key) { var r = Sheet_(all, at, 180, w, h, Color.white); Word(At(r, 20, 40, w - 40, 70), Said(key), 44, Ink, TextAnchor.MiddleCenter, true, false); Flat(At(r, w / 2 - 40, 120, 80, 6), Fire); return r; }
    }
}
