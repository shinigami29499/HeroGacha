using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Raising a hero (Design/UI.md, drawing 12).</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- raising a hero

    /// <summary>What the level adds to health and attack, as the fight counts it (Hero.Grown).</summary>
    static float Grown(int level) => 1 + Amounts.Gain * (Mathf.Max(1, level) - 1);
    static string Hits(Kit k, float grown) => k.Far ? $"{k.shot * grown:0}" : $"{7 * k.blow * grown:0} - {20 * k.blow * grown:0}";

    bool grew;
    void RaisePage()
    {
        var all = Ledger("raise", Said("raise"), () => Open("hero"), Reward.Of.Coins, Reward.Of.Books);
        var job = shown; var k = Kit.Of(job); int level = Progress.Level(job); bool top = level >= Amounts.Top; var (coins, books) = Progress.RaiseCost(job);
        HeroCard(all, "raise", job, 60, 150, 460, false);
        var p = At(all, 580, 150, 1300, 620); float old = grew ? Grown(level - 1) : Grown(level); bool rises = grew; grew = false;          // grew: just raised, so the numbers climb to where they are now
        float now = 620, next = 1000;
        Word(At(p, now - 300, 40, 300, 44), Said("raise.now"), 32, Lead, TextAnchor.MiddleRight, true, false); if (!top) Word(At(p, next - 300, 40, 300, 44), Said("raise.next"), 32, Fire, TextAnchor.MiddleRight, true, false);
        Line(100, 190, Said("raise.level"), _ => level.ToString(), (level + 1).ToString(), 130);
        Flat(At(p, 60, 312, 1180, 2), Hair);
        Line(340, 100, Said("raise.health"), v => $"{k.health * v:0}", $"{k.health * Grown(level + 1):0}", 56);
        Line(460, 100, Said("raise.attack"), v => Hits(k, v), Hits(k, Grown(level + 1)), 56);
        if (top) { Word(At(all, 580, 800, 1300, 90), Said("raise.top"), 52, Ink, TextAnchor.MiddleCenter, true, false); return; }

        // What it costs, and what is there of it.
        Word(At(all, 580, 800, 400, 50), Said("raise.cost"), 32, Lead, thick: true, dark: false);
        Price(580, Reward.Of.Coins, coins); Price(940, Reward.Of.Books, books);
        bool can = Progress.Coins >= coins && Progress.Books >= books;
        Orange(all, 1880 - MainW, 836, true, "raisedo", Said("raise.button"), () => { if (Progress.Raise(job)) { grew = true; Sound.Play(Cue.LevelUp); Open("raise"); } }, can: can);
        if (!can) Word(At(all, 580, 970, 760, 50), Said(Progress.Coins < coins ? "raise.coins" : "raise.books"), 32, new Color(.78f, .16f, .12f), thick: true, dark: false);

        void Line(float y, float high, string name, Func<float, string> was, string will, float size)
        {
            Word(At(p, 60, y, 260, high), name, 38, Ink, thick: true, dark: false); var here = Word(At(p, now - 340, y, 340, high), was(old), (int)size, Ink, TextAnchor.MiddleRight, true, false); if (rises) Climb(here, old, Grown(level), was); if (!top) Word(At(p, next - 340, y, 340, high), will, (int)size, Fire, TextAnchor.MiddleRight, true, false);
        }
        void Price(float x, Reward.Of what, int need)
        {
            var r = At(all, x, 856, 330, 110); Worth(r, 0, 27, 56, what); string n = Amount(need); Word(At(r, 100, 0, 220, 110), n, (int)Mathf.Min(46, 46 * 200 / Wide(n, 46)), Owned(what) >= need ? Ink : new Color(.78f, .16f, .12f), thick: true, dark: false);
        }
    }
}
