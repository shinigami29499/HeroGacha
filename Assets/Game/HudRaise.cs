using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Raising a hero (Design/UI.md, drawing 12).</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- raising a hero

    /// <summary>What the level adds to health and attack, as the fight counts it (Hero.Grown).</summary>
    static float Grown(int level, int stars) => Amounts.Grown(Mathf.Max(1, level), stars);
    static string Hits(Kit k, float grown) => k.Far ? $"{k.shot * grown:0}" : $"{7 * k.blow * grown:0} - {20 * k.blow * grown:0}";

    float grew = -1;          // just raised: what the numbers were before, so that they climb to where they are now; below 0: nothing changed
    void RaisePage()
    {
        var all = Ledger("raise", Said("raise"), () => Open("hero"), Reward.Of.Coins, Reward.Of.Books);
        var job = shown; var k = Kit.Of(job); int level = Progress.Level(job), stars = Progress.Stars(job); bool top = level >= Amounts.Top; var (coins, books) = Progress.RaiseCost(job);
        const float CardW = 600, From = 740; HeroCard(all, "raise", job, 60, 110, CardW, false);          // the hero is what this page is about
        float room = Broad - 40 - From; var p = At(all, From, 110, room, 660); float is_ = Grown(level, stars), old = grew > 0 ? grew : is_; bool rises = grew > 0; grew = -1;
        float now = room * .54f, next = room - 60;
        Word(At(p, now - 300, 40, 300, 44), Said("raise.now"), 32, Lead, TextAnchor.MiddleRight, true, false); if (!top) Word(At(p, next - 300, 40, 300, 44), Said("raise.next"), 32, Fire, TextAnchor.MiddleRight, true, false);
        Line(100, 190, Said("raise.level"), _ => level.ToString(), (level + 1).ToString(), 130);
        Flat(At(p, 60, 312, room - 120, 2), Hair);
        Line(340, 100, Said("raise.health"), v => $"{k.health * v:0}", $"{k.health * Grown(level + 1, stars):0}", 56);
        Line(460, 100, Said("raise.attack"), v => Hits(k, v), Hits(k, Grown(level + 1, stars)), 56);
        // Her stars, for shards of hers: small diamonds, what the next one costs, and the button.
        int cost = Progress.StarCost(job), have = Progress.Shards(job); for (int i = 0; i < Amounts.StarsMost; i++) Flat(At(p, 60 + i * 44, 604, 36, 36), i < stars ? new Color(.93f, .66f, .22f) : A(Hair, .45f)).Cut(18);
        Word(At(p, 300, 598, 520, 48), cost > 0 ? Said("raise.shards", have, cost) : Said("raise.stars.top"), 29, cost > 0 && have >= cost ? Ink : Lead, dark: false); if (cost > 0) Press(p, next - 330, 582, 330, 80, "raisestar", Said("raise.star"), Kind_.White, () => { if (Progress.RaiseStar(job)) { grew = is_; Sound.Play(Cue.LevelUp); Open("raise"); } }, have >= cost, 31);
        if (top) { Word(At(all, From, 800, room, 90), Said("raise.top"), 52, Ink, TextAnchor.MiddleCenter, true, false); return; }

        // What it costs, and what is there of it.
        Word(At(all, From + 60, 800, 400, 50), Said("raise.cost"), 32, Lead, thick: true, dark: false);
        Price(From + 60, Reward.Of.Coins, coins); Price(From + 400, Reward.Of.Books, books);
        bool can = Progress.Coins >= coins && Progress.Books >= books;
        Orange(all, From + next - MainW, 836, true, "raisedo", Said("raise.button"), () => { if (Progress.Raise(job)) { grew = is_; Sound.Play(Cue.LevelUp); Open("raise"); } }, can: can);
        if (!can) Word(At(all, From + 60, 970, 760, 50), Said(Progress.Coins < coins ? "raise.coins" : "raise.books"), 32, new Color(.78f, .16f, .12f), thick: true, dark: false);

        void Line(float y, float high, string name, Func<float, string> was, string will, float size)
        {
            Word(At(p, 60, y, 260, high), name, 38, Ink, thick: true, dark: false); var here = Word(At(p, now - 340, y, 340, high), was(old), (int)size, Ink, TextAnchor.MiddleRight, true, false); if (rises) Climb(here, old, is_, was); if (!top) Word(At(p, next - 340, y, 340, high), will, (int)size, Fire, TextAnchor.MiddleRight, true, false);
        }
        void Price(float x, Reward.Of what, int need)
        {
            var r = At(all, x, 856, 330, 110); Worth(r, 0, 27, 56, what); string n = Amount(need); Word(At(r, 100, 0, 220, 110), n, (int)Mathf.Min(46, 46 * 200 / Wide(n, 46)), Owned(what) >= need ? Ink : new Color(.78f, .16f, .12f), thick: true, dark: false);
        }
    }
}
