using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Items and shop (Design/UI.md, "Shapes and motion"), with what the rules have: four kinds of things and the shards of each hero, two goods and the free daily gift.
/// A thing looks the same wherever it is shown (Item_): its picture on a soft round glow, the amount at its foot, no frame and no box.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- how a thing looks

    /// <summary>How rare each kind is, 1 to 3. Only how it is shown; no rule of the game asks for it.</summary>
    static readonly Dictionary<string, int> Rarities = new() { { "coin", 1 }, { "book", 2 }, { "gem", 3 }, { "ticket", 3 }, { "shard", 3 } };
    static readonly Color[] RareTones = { new(.45f, .60f, .86f), new(.62f, .40f, .90f), new(.93f, .66f, .22f) };          // rarity 1, 2, 3: pale blue, violet, gold, as the light of a draw
    static Color RareTone(string kind) => RareTones[Rarities[kind] - 1];

    /// <summary>One thing in a square of s units: its picture on a glow in the colour of its rarity, the amount small at its foot and under that one to three small diamonds, so that the rarity is read without telling colours apart.
    /// The picture is Resources "Items/" and the kind where the painted one is there, else the sign of the thing or, for shards, the head of the hero. lead: what stands before the amount. was: the amount counts from this one.</summary>
    RectTransform Item_(Transform on, float x, float y, float s, Reward.Of what, int amount, string lead = "", Job? shard = null, int? was = null, Color? ink = null)
    {
        var r = At(on, x, y, s, s); string kind = shard != null ? "shard" : Worths[(int)what]; var tone = RareTone(kind); int rare = Rarities[kind];
        float mid = s * .36f, d = s * .46f; Flat(At(r, (s - d) / 2, mid - d / 2, d, d), A(tone, .26f + .08f * rare)).Capsule(d / 2).Soft(s * .2f);
        if (Resources.Load<Texture>("Items/" + kind) is { } painted)
        {
            float p = s * .68f; Draw(At(r, (s - p) / 2, mid - p / 2, p, p), painted, new Rect(0, 0, 1, 1), Color.white);
            if (shard is { } whose) { float h = s * .3f; Draw(At(r, s - h - s * .08f, mid + p / 2 - h, h, h), Head(Kit.Of(whose)), Color.white).Capsule(h / 2); }          // one painted shard for all: the small head says whose
        }
        else if (shard is { } job) { float p = s * .56f; Draw(At(r, (s - p) / 2, mid - p / 2, p, p), Head(Kit.Of(job)), Color.white).Capsule(p / 2); }
        else { float p = s * .5f; Worth(r, (s - p) / 2, mid - p / 2, p, what); }
        string said = lead + Amount(amount); float size = s * .17f; var t = Word(At(r, 0, s * .66f, s, s * .2f), said, (int)Mathf.Min(size, size * s / Wide(said, size)), ink ?? Ink, TextAnchor.MiddleCenter, true, false);
        if (was is { } from) Climb(t, from, amount, v => lead + Amount(Mathf.RoundToInt(v)));
        float m = s * .07f, step = m * 1.4f; for (int i = 0; i < rare; i++) Flat(At(r, s / 2 + (i - (rare - 1) / 2f) * step - m / 2, s * .89f, m, m), Color.Lerp(tone, ink ?? Ink, .35f)).Cut(m / 2);
        return r;
    }

    /// <summary>This thing is used up: it stands there pale.</summary>
    static void Faded(RectTransform r) => r.gameObject.AddComponent<CanvasGroup>().alpha = .45f;

    readonly Dictionary<string, int> lastSeen = new();
    /// <summary>The amount that was last shown under this name, for a number that counts from there. The first time it is the one of now.</summary>
    int Before(string name, int now) { int was = lastSeen.TryGetValue(name, out int b) ? b : now; lastSeen[name] = now; return was; }

    // ---------------------------------------------------------------- items

    int thing, shownThing;          // the one that is chosen: first what is useful, then one for the shards of each hero the player has; and the one shown last
    RectTransform itemsList;

    void ItemsPage()
    {
        bool fresh = open != "items"; float pushed = !fresh && itemsList ? itemsList.anchoredPosition.y : 0;          // a choice makes the page anew: the grid stays where it was pushed to
        var all = Ledger("items", Said("items"), () => Open(Back_("items"))); Deck(screens["items"], Court);
        var shards = new List<Job>(); if (Drawing) foreach (var j in Amounts.Built) if (Progress.Owns(j)) shards.Add(j); int goods = Useful.Length, many = goods + shards.Count;
        thing = Mathf.Clamp(thing, 0, many - 1); bool turned = fresh || thing != shownThing; shownThing = thing;
        var held = new int[many]; var was = new int[many];
        for (int i = 0; i < many; i++) { held[i] = i < goods ? Owned(Useful[i]) : Progress.Shards(shards[i - goods]); was[i] = Before(i < goods ? Worths[(int)Useful[i]] : "shard" + shards[i - goods], held[i]); }

        // The tiles at the left fill their half; pushed up and down when there are more than the glass holds.
        const float gap = 16, seen = 1024, side = 860; float gridW = Broad - side - 134; int columns = Mathf.Min(gridW >= 1400 || many % 4 == 0 && gridW >= 940 ? 4 : 3, Mathf.Max(2, many)), rows = (many + columns - 1) / columns;
        float cw = (gridW - (columns - 1) * gap) / columns, ch = Mathf.Clamp((seen - (rows - 1) * gap) / rows, 300, 700), whole = rows * (ch + gap) - gap; bool moves = whole > seen + 1;
        var view = At(all, 40, 40, gridW, seen); Flat(view, Clear).raycastTarget = true; var sheet = itemsList = At(view, 0, 0, gridW, Mathf.Max(seen, whole)); Come(view, Vector2.zero, 0);
        if (moves) { var mask = view.gameObject.AddComponent<RectMask2D>(); mask.softness = new Vector2Int(0, 30); var push = view.gameObject.AddComponent<ScrollRect>(); push.content = sheet; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped; sheet.anchoredPosition = new Vector2(0, Mathf.Clamp(pushed, 0, whole - seen)); }
        for (int i = 0; i < many; i++)
        {
            int n = i; Job? shard = i < goods ? null : shards[i - goods]; var what = i < goods ? Useful[i] : Reward.Of.Tickets;          // for shards the kind of reward is not looked at
            var r = At(sheet, i % columns * (cw + gap), i / columns * (ch + gap), cw, ch); places["item" + i] = r; bool on = i == thing; var tone = RareTone(shard != null ? "shard" : Worths[(int)what]);
            string called = shard is { } whose_ ? Said("item.shards", Kit.Of(whose_).hero) : Said(WorthKeys[(int)what]);
            Flat(At(r, 0, 0, cw, ch), shard != null ? Pit : Color.white).Round(20);
            if (shard is { } job)
            {
                // Shards: the hero's drawing fills the tile, grey while there are none.
                var tint = held[i] > 0 ? Color.white : new Color(.55f, .55f, .62f); var kit = Kit.Of(job);
                if (kit.art == null) Draw(At(r, 0, 0, cw, ch), Portrait(kit, 0, cw / ch, .72f), tint).Round(20);
                else { var art = Draw(At(r, 0, 0, cw, ch), null, new Rect(0, 0, 1, 1), tint).Round(20); float shape = cw / ch; larges.Add(new Large { page = "items", on = art, file = File(kit, "portrait"), part = art.part, window = shape, old = () => OldFace(0, shape) }); }
                Flat(At(r, 0, ch - 130, cw, 130), A(Pit, 0)).Foot(A(Pit, .94f)).Ramp(0, .75f).Round(20).free = true;
                var count = Word(At(r, 0, ch - 96, cw, 58), Amount(held[i]), 52, White, TextAnchor.MiddleCenter, true); Climb(count, was[i], held[i], v => Amount(Mathf.RoundToInt(v)));
                for (int d = 0; d < Rarities["shard"]; d++) Flat(At(r, cw / 2 + (d - 1) * 28 - 10, ch - 34, 20, 20), Color.Lerp(tone, White, .2f)).Cut(10);
            }
            else
            {
                float s = Mathf.Min(cw - 24, ch - 84); Item_(r, (cw - s) / 2, 72 + (ch - 76 - s) / 2, s, what, held[i], "", null, was[i]);
            }
            Flat(At(r, 0, 0, cw, 66), on ? Ink : A(shard != null ? Pit : Ink, shard != null ? .8f : .07f)).Round(20);
            var title = Word(At(r, 12, 0, cw - 24, 66), called, 32, on || shard != null ? White : Ink, TextAnchor.MiddleCenter, true, false); while (title.preferredWidth > cw - 56 && title.fontSize > 20) title.fontSize -= 1;
            Marks(r, cw, ch, A(tone, .9f));
            if (on) Flat(At(r, 0, 0, cw, ch), Fire).Round(20).Line(7);
            var tap = Flat(At(r, 0, 0, cw, ch), Clear); OnTap(tap, () => { thing = n; Open("items"); }); tap.GetComponent<Tap>().late = moves;
            if (fresh) Come(r, new Vector2(0, -Rise), .03f * (i % columns + i / columns));
        }

        // The chosen one, large, straight on the ground: what it is and where it comes from.
        Framed(At(all, Broad - side - 70, 40, side + 60, 1024), side + 60, 1024, .96f); var p = At(all, Broad - side - 40, 52, side, 1008); if (turned) Slide(p, 50);
        bool mine = thing >= goods; Job? whose = mine ? shards[thing - goods] : null; var kind = mine ? Reward.Of.Tickets : Useful[thing]; string key = mine ? "item.shards" : WorthKeys[(int)kind], name = mine ? Said(key, Kit.Of(shards[thing - goods]).hero) : Said(key);
        Item_(p, 0, 0, 280, kind, held[thing], "", whose, was[thing]);
        Word(At(p, 310, 30, 550, 70), name, (int)Mathf.Min(54, 54 * 550 / Wide(name, 54)), Ink, thick: true, dark: false); Flat(At(p, 310, 110, 90, 5), Fire).Capsule(2.5f);
        Word(At(p, 310, 132, 550, 160), Said(key + ".text"), 30, Lead, TextAnchor.UpperLeft, false, false, true);
        Word(At(p, 20, 292, 650, 40), Said("where"), 28, Ink, thick: true, dark: false);
        // Where it comes from, as Amounts has it.
        string[] from = mine ? new[] { "recruit" } : kind switch { Reward.Of.Coins => new[] { "story", "missions", "mail", "gift" }, Reward.Of.Gems => new[] { "story" }, Reward.Of.Tickets => new[] { "missions", "mail", "shop" }, _ => Drawing ? new[] { "story", "missions", "shop", "gift" } : new[] { "story", "missions", "gift" } };
        for (int i = 0; i < from.Length; i++)
        {
            string way = from[i], page = way == "story" ? "chapters" : way == "gift" ? "shop" : way; float y = 344 + i * (Finger + 1);
            Flat(At(p, 0, y + 6, side, Finger - 12), A(Ink, .06f)).Round(16); Word(At(p, 20, y, 480, Finger), Said("where." + way), 34, Ink, thick: true, dark: false);
            Press(p, side - 236, y + (Finger - 90) / 2, 216, 90, "itemgo" + i, Said("go"), Kind_.Ink, () => Go(page), size: 36);          // drawn inside its row; the finger still has all it needs
        }
    }

    /// <summary>A light framed panel, so that a page is filled by what stands on it (owner, 29 December 2026: "ui screen is filled").</summary>
    void Framed(RectTransform r, float w, float h, float light) { Flat(At(r, 0, 0, w, h), A(Color.white, light)).Round(22); Flat(At(r, 8, 8, w - 16, h - 16), A(Hair, .7f)).Round(16).Line(1.5f); Marks(r, w, h, A(Fire, .8f)); }

    // ---------------------------------------------------------------- shop

    void ShopPage()
    {
        bool fresh = open != "shop";
        // Without recruiting there is nothing to buy: the page is the daily gift alone.
        var all = Ledger("shop", Said(Drawing ? "shop" : "shop.gift"), () => Open(Back_("shop")), Reward.Of.Coins, Drawing ? Reward.Of.Gems : Reward.Of.Books); Deck(screens["shop"], "Places/home");
        const float h = 950, gap = 24; IReadOnlyList<Good> goods = Drawing ? Progress.Shop : Array.Empty<Good>(); float w = Mathf.Min(900, (Broad - 80 - 2 * gap) / 3), x = Broad / 2 - ((goods.Count + 1) * w + goods.Count * gap) / 2; int column = 0;
        // The free daily gift first.
        bool ready = Progress.GiftReady; var gift = Column("shop.gift", new Color(.62f, .28f, .10f), "Places/home", 0);
        Flat(At(gift, w / 2 - 130, 120, 260, 260), A(Gold, ready ? .35f : .12f)).Capsule(130).Soft(90);
        if (Resources.Load<Texture>("Items/gift") is { } painted) Draw(At(gift, w / 2 - 120, 130, 240, 240), painted, new Rect(0, 0, 1, 1), Color.white); else MenuSign(At(gift, w / 2 - 110, 140, 220, 220), "star", ready ? Gold : Dim);
        int count = Progress.Gift.Count; float each = Mathf.Min(320, (w - 30) / Mathf.Max(1, count));
        for (int i = 0; i < count; i++) { var g = Progress.Gift[i]; var it = Item_(gift, w / 2 + (i - count / 2f) * each, 420, each, g.what, g.amount, "+", null, null, White); if (!ready) Faded(it); }
        Orange(gift, (w - SmallW) / 2, 820, false, "shopgift", Said(ready ? "shop.free" : "shop.taken"), () => { if (Progress.TakeGift()) { Sound.Play(Cue.Reward); Open("shop"); } }, can: ready);
        if (ready) Waits_(gift, (w + SmallW) / 2 - 16, 804);
        foreach (var good in goods)
        {
            var g = good.gives[0]; var one_ = Column("shop." + good.id, Color.Lerp(RareTone(Worths[(int)g.what]), Pit, .35f), "Places/court", column * .5f);
            float s = Mathf.Min(w - 80, 580); Item_(one_, (w - s) / 2, 120 + (650 - s) / 2, s, g.what, g.amount, "x", null, null, White);
            // The price is the button that buys.
            const float bh = 100; float bw = w - 80; bool can = Owned(good.price.what) >= good.price.amount; var buy = Press(one_, 40, 812, bw, bh, "shop" + good.id, "", Kind_.White, () => { if (Progress.Buy(good)) Open("shop"); }, can);
            float more = (Finger - bh) / 2; string price = Amount(good.price.amount); float wide = 52 + 14 + Wide(price, 48), left = (bw - wide) / 2; MenuSign(At(buy, left, more + 24, 52, 52), Worths[(int)good.price.what], can ? WorthTones[(int)good.price.what] : Lead); Word(At(buy, left + 66, more, wide, bh), price, 48, can ? Ink : Lead, thick: true, dark: false);
        }
        if (Drawing) Word(At(all, 0, 1002, Broad, 50), Said("shop.note"), 30, Dim, TextAnchor.MiddleCenter, false, false);

        RectTransform Column(string key, Color tone, string place, float at)
        {
            var r = At(all, x, 40, w, h); x += w + gap; Flat(At(r, 0, 8, w, h), new Color(0, 0, .03f, .45f)).Round(26).Soft(24); Flat(At(r, 0, 0, w, h), tone).Foot(Color.Lerp(tone, Color.black, .78f)).Round(26);          // two shades of one colour, the lighter one above
            View(At(r, 0, 0, w, h), place, new Color(1, 1, 1, .16f), at).Round(26);
            Flat(At(r, 10, 10, w - 20, h - 20), A(White, .25f)).Round(20).Line(1.5f); Marks(r, w, h, Gold);
            Word(At(r, 20, 24, w - 40, 70), Said(key), 48, White, TextAnchor.MiddleCenter, true); Flat(At(r, w / 2 - 40, 102, 80, 5), Fire).Capsule(2.5f);
            if (fresh) Come(r, new Vector2(0, -Rise), .08f * column); column++; return r;
        }
    }
}
