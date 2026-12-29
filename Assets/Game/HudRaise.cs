using System;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Raising a hero (Design/UI.md, drawing 12), and choosing who stands in the five places of the team.</summary>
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
        HeroCard(all, "raise", job, 60, 150, 460, false);
        var p = At(all, 580, 150, 1300, 620); float is_ = Grown(level, stars), old = grew > 0 ? grew : is_; bool rises = grew > 0; grew = -1;
        float now = 620, next = 1000;
        Word(At(p, now - 300, 40, 300, 44), Said("raise.now"), 32, Lead, TextAnchor.MiddleRight, true, false); if (!top) Word(At(p, next - 300, 40, 300, 44), Said("raise.next"), 32, Fire, TextAnchor.MiddleRight, true, false);
        Line(100, 190, Said("raise.level"), _ => level.ToString(), (level + 1).ToString(), 130);
        Flat(At(p, 60, 312, 1180, 2), Hair);
        Line(340, 100, Said("raise.health"), v => $"{k.health * v:0}", $"{k.health * Grown(level + 1, stars):0}", 56);
        Line(460, 100, Said("raise.attack"), v => Hits(k, v), Hits(k, Grown(level + 1, stars)), 56);
        // Her stars, for shards of hers: small diamonds, what the next one costs, and the button.
        int cost = Progress.StarCost(job), have = Progress.Shards(job); for (int i = 0; i < Amounts.StarsMost; i++) Flat(At(p, 60 + i * 44, 604, 36, 36), i < stars ? new Color(.93f, .66f, .22f) : A(Hair, .45f)).Cut(18);
        Word(At(p, 300, 598, 520, 48), cost > 0 ? Said("raise.shards", have, cost) : Said("raise.stars.top"), 29, cost > 0 && have >= cost ? Ink : Lead, dark: false); if (cost > 0) Press(p, 1000 - 330, 582, 330, 80, "raisestar", Said("raise.star"), Kind_.White, () => { if (Progress.RaiseStar(job)) { grew = is_; Sound.Play(Cue.LevelUp); Open("raise"); } }, have >= cost, 31);
        if (top) { Word(At(all, 580, 800, 1300, 90), Said("raise.top"), 52, Ink, TextAnchor.MiddleCenter, true, false); return; }

        // What it costs, and what is there of it.
        Word(At(all, 580, 800, 400, 50), Said("raise.cost"), 32, Lead, thick: true, dark: false);
        Price(580, Reward.Of.Coins, coins); Price(940, Reward.Of.Books, books);
        bool can = Progress.Coins >= coins && Progress.Books >= books;
        Orange(all, 1880 - MainW, 836, true, "raisedo", Said("raise.button"), () => { if (Progress.Raise(job)) { grew = is_; Sound.Play(Cue.LevelUp); Open("raise"); } }, can: can);
        if (!can) Word(At(all, 580, 970, 760, 50), Said(Progress.Coins < coins ? "raise.coins" : "raise.books"), 32, new Color(.78f, .16f, .12f), thick: true, dark: false);

        void Line(float y, float high, string name, Func<float, string> was, string will, float size)
        {
            Word(At(p, 60, y, 260, high), name, 38, Ink, thick: true, dark: false); var here = Word(At(p, now - 340, y, 340, high), was(old), (int)size, Ink, TextAnchor.MiddleRight, true, false); if (rises) Climb(here, old, is_, was); if (!top) Word(At(p, next - 340, y, 340, high), will, (int)size, Fire, TextAnchor.MiddleRight, true, false);
        }
        void Price(float x, Reward.Of what, int need)
        {
            var r = At(all, x, 856, 330, 110); Worth(r, 0, 27, 56, what); string n = Amount(need); Word(At(r, 100, 0, 220, 110), n, (int)Mathf.Min(46, 46 * 200 / Wide(n, 46)), Owned(what) >= need ? Ink : new Color(.78f, .16f, .12f), thick: true, dark: false);
        }
    }

    // ---------------------------------------------------------------- who is in the team

    int slot;

    void MembersPage()
    {
        var all = Ledger("members", Said("members"), () => Open("team")); var members = Progress.Team; slot = Mathf.Clamp(slot, 0, members.Length - 1);
        const float w = 330, gap = 24; float x = 960 - (members.Length * w + (members.Length - 1) * gap) / 2, h = Mathf.Round(w * 7 / 5);
        for (int i = 0; i < members.Length; i++, x += w + gap)
        {
            int n = i; var r = At(all, x, 150, w, h); places["member" + i] = r;
            if (members[i] is { } job) HeroCard(r, "members", job, 0, 0, w);
            else { Flat(At(r, 0, 0, w, h), A(Color.white, .55f)).Round(24); Flat(At(r, 0, 0, w, h), A(Lead, .45f)).Round(24).Line(2); Word(At(r, 0, 0, w, h), Said("members.empty"), 36, Lead, TextAnchor.MiddleCenter, true, false); }
            if (i == slot) Flat(At(r, -6, -6, w + 12, h + 12), Fire).Round(30).Line(8);
            OnTap(Flat(At(r, 0, 0, w, h), Clear), () => { slot = n; Open("members"); });
        }
        // Who can stand there.
        float y = 180 + h; x = 87;
        foreach (var job in Everybody())
        {
            if (!Progress.Owns(job)) continue; var k = Kit.Of(job); var j = job; var r = At(all, x, y, 180, 180); places["pick" + job] = r; x += 204;
            Draw(At(r, 0, 0, 180, 180), Head(k), Color.white).Cut(28); Flat(At(r, 0, 170, 180, 10), Element(k).strip); if (members[slot] == job) Flat(At(r, 0, 0, 180, 180), Fire).Cut(28).Line(8);
            OnTap(Flat(At(r, 0, 0, 180, 180), Clear), () => Seat(j));
        }
        Press(all, x, y, 260, 180, "pickempty", Said("members.empty"), Kind_.White, () => Seat(null), size: 34);
        Word(At(all, 87, y + 196, 1300, 44), Said("members.note"), 30, Lead, dark: false);
        Orange(all, 1880 - MainW, y + 15, true, "membersdone", Said("done"), () => Open("team"));
    }

    /// <summary>Into the chosen place. A team without anybody is not taken.</summary>
    void Seat(Job? job) { Progress.Seat(slot, job); Open("members"); }
}
