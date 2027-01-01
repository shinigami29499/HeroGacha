using System;
using System.Collections.Generic;

/// <summary>What one draw gave. rank: 1 common, 2 rare, 3 great. hero: whom it is about, null for goods; fresh: she is new; shards: of hers; gives: the goods, if it was no hero; sure: it was the guaranteed one.</summary>
public struct Drawn { public int rank, shards; public Job? hero; public bool fresh, sure; public Reward? gives; public DateTime at; }
/// <summary>One thing a draw can give, and its share of all draws. shards 0 with a hero: she comes herself.</summary>
public struct Chance { public int rank, shards; public Job? hero; public Reward? gives; public float share; }

/// <summary>Drawing heroes and their shards, and what shards are good for (Design/RECRUIT.md; owner, 29 December 2026: "Improve gâcha system, interface"). All amounts are in Amounts. Tickets are earned in the game, never bought with money.</summary>
public static partial class Progress
{
    static Dictionary<string, object> Draws => Map(doc, "draws");

    /// <summary>The free draw of the day is still there.</summary>
    public static bool FreeDraw { get { Today(); return !(Map(doc, "day").TryGetValue("draw", out var g) && g is true); } }
    /// <summary>The great result comes at the latest with this draw from now: 1 is the next one.</summary>
    public static int UntilSure { get { Load(); return Amounts.SureAfter - Within(Draws, "since", 0, Amounts.SureAfter - 1); } }

    /// <summary>The hero the player looks for: a part of all results that are about a hero is hers.</summary>
    public static Job Wish
    {
        get { Load(); int i = Draws.TryGetValue("wish", out var n) && n is string s ? Array.IndexOf(keys, s) : -1; return i >= 0 && Array.IndexOf(Amounts.Built, (Job)i) >= 0 ? (Job)i : Amounts.Built[^1]; }
        set { Load(); if (Array.IndexOf(Amounts.Built, value) < 0 || Wish == value && Draws.ContainsKey("wish")) return; Draws["wish"] = keys[(int)value]; Keep(); }
    }

    /// <summary>Whom a result of this rank can be about.</summary>
    static List<Job> Whom(int rank) { var all = new List<Job>(); foreach (var j in Amounts.Built) if (rank == 3 || Owns(j)) all.Add(j); return all; }
    /// <summary>The share of this hero among the results that are about one of these.</summary>
    static float Part(List<Job> all, Job hero) => all.Count < 2 || !all.Contains(Wish) ? 1f / all.Count : hero == Wish ? Amounts.WishPart / 100f : (1 - Amounts.WishPart / 100f) / (all.Count - 1);

    /// <summary>Everything the next draw can give, each with its share; together 1. The guaranteed result comes on top of it.</summary>
    public static List<Chance> Chances
    {
        get
        {
            Load(); var all = new List<Chance>();
            foreach (int rank in new[] { 3, 2 }) { var whom = Whom(rank); foreach (var j in whom) all.Add(new Chance { rank = rank, hero = j, shards = rank == 2 ? Amounts.RareShards : Owns(j) ? Amounts.GreatShards : 0, share = (rank == 3 ? Amounts.Great : Amounts.Rare) / 100f * Part(whom, j) }); }
            foreach (var (gives, part) in Amounts.Common) all.Add(new Chance { rank = 1, gives = gives, share = part / 100f }); return all;
        }
    }

    /// <summary>So many draws at once, for tickets or, one of them each day, for nothing. Everything they gave is saved before this returns. Null: it cannot be paid or not be saved, and nothing has happened.</summary>
    public static List<Drawn> Recruit(int count = 1, bool free = false)
    {
        Today(); if (count < 1 || count > Amounts.DrawsMost || free && (count > 1 || !FreeDraw) || !free && Tickets < Amounts.DrawCost(count)) return null;
        var got = new List<Drawn>(); bool done = Step(() => { if (free) Map(doc, "day")["draw"] = true; else Pay(Reward.Of.Tickets, Amounts.DrawCost(count)); for (int i = 0; i < count; i++) got.Add(Draw()); });
        return done ? got : null;
    }

    static Drawn Draw()
    {
        bool sure = UntilSure == 1; int roll = Pick(100), rank = sure || roll < Amounts.Great ? 3 : roll < Amounts.Great + Amounts.Rare ? 2 : 1; var d = new Drawn { rank = rank, sure = sure, at = Clock?.Invoke() ?? DateTime.Now };
        Draws["since"] = rank == 3 ? 0L : (long)(Amounts.SureAfter - UntilSure + 1);
        if (rank == 1) { roll -= Amounts.Great + Amounts.Rare; foreach (var (gives, part) in Amounts.Common) { if (roll < part) { d.gives = gives; break; } roll -= part; } Give(new[] { d.gives.Value }); }
        else
        {
            var whom = Whom(rank); bool hers = whom.Count > 1 && whom.Contains(Wish); if (hers && Pick(100) < Amounts.WishPart) d.hero = Wish; else { if (hers) whom.Remove(Wish); d.hero = whom[Pick(whom.Count)]; }
            if (Own(d.hero.Value) is { } h) { d.shards = rank == 3 ? Amounts.GreatShards : Amounts.RareShards; h["shards"] = (long)Sum(Int(h, "shards"), d.shards); } else { d.fresh = true; Heroes[keys[(int)d.hero.Value]] = Hero(); }
        }
        var line = new Dictionary<string, object> { { "at", d.at.Ticks / TimeSpan.TicksPerSecond }, { "rank", (long)rank } }; if (sure) line["sure"] = true;
        if (d.hero is { } who) { line["hero"] = keys[(int)who]; if (d.fresh) line["fresh"] = true; else line["shards"] = (long)d.shards; } else { line["gives"] = money[(int)d.gives.Value.what]; line["amount"] = (long)d.gives.Value.amount; }
        var past = List_(Draws, "past"); past.Add(line); if (past.Count > Amounts.DrawsKept) past.RemoveRange(0, past.Count - Amounts.DrawsKept); return d;
    }

    /// <summary>The last draws, the newest first. A line this version does not understand is left out.</summary>
    public static List<Drawn> Drawings
    {
        get
        {
            Load(); var all = new List<Drawn>(); var past = List_(Draws, "past");
            for (int i = past.Count - 1; i >= 0; i--)
            {
                if (past[i] is not Dictionary<string, object> l || !(l.TryGetValue("at", out var t) && t is long at && at >= 0 && at <= DateTime.MaxValue.Ticks / TimeSpan.TicksPerSecond)) continue; bool Is(string name) => l.TryGetValue(name, out var v) && v is true;
                var d = new Drawn { rank = Within(l, "rank", 1, 3), sure = Is("sure"), fresh = Is("fresh"), shards = Within(l, "shards", 0, Amounts.Max), at = new DateTime(at * TimeSpan.TicksPerSecond) };
                if (l.TryGetValue("hero", out var h) && h is string who) { int j = Array.IndexOf(keys, who); if (j < 0) continue; d.hero = (Job)j; }
                else if (l.TryGetValue("gives", out var g) && g is string what) { int m = Array.IndexOf(money, what); if (m < 0) continue; d.gives = new Reward((Reward.Of)m, Within(l, "amount", 0, Amounts.Max)); }
                else continue; all.Add(d);
            }
            return all;
        }
    }

    // ---- stars

    /// <summary>The stars of a hero, 0 to Amounts.StarsMost; 0 if the player does not have her.</summary>
    public static int Stars(Job hero) => Own(hero) is { } h ? Amounts.MaxAll ? Amounts.StarsMost : Within(h, "stars", 0, Amounts.StarsMost) : 0;
    /// <summary>Is there a next star for this hero.</summary>
    public static bool CanStar(Job hero) => Owns(hero) && Stars(hero) < Amounts.StarsMost;
    /// <summary>How many of her shards the next star costs; 0 if there is none or upgrades are free.</summary>
    public static int StarCost(Job hero) { int n = Stars(hero); return CanStar(hero) && !Amounts.FreeUpgrades ? Amounts.StarShards * (n + 1) : 0; }
    public static bool RaiseStar(Job hero)
    {
        int cost = StarCost(hero); if (!CanStar(hero) || Shards(hero) < cost) return false;
        return Step(() => { var h = Own(hero); h["shards"] = (long)(Int(h, "shards") - cost); h["stars"] = (long)(Stars(hero) + 1); });
    }
}
