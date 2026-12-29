using System.Collections.Generic;
using UnityEngine;

/// <summary>Whom a fighter fights: the one place that chooses, for heroes and enemies (Design/TARGETS.md). Threat, search range and the rule of each class.
/// A fighter searches only out of combat. The first line that fits counts: a dash that has begun keeps its target; a duel; locked, the highest threat of the group; from afar and in combat, the present one;
/// else it searches: a knight in the search range; the rule of the class; nobody in the search range, the nearest. An assassin that searches knows no knight as long as anybody else is left. Orders of the player and of the playground are given past all of this: they set the target and hold it.</summary>
public abstract partial class Ranked
{
    /// <summary>So much threat can be raised, all raises together: less than one class is apart from the next.</summary>
    public const float MostRaised = 900;
    /// <summary>So many who fight hand to hand find room around one target, the one it fights not counted.</summary>
    public const int Room_ = 2;
    const float Near_ = 2.6f;          // metres: who is so near the target stands at it

    readonly List<(float amount, float until)> raises = new();
    /// <summary>More threat for some seconds, for skills. Several add up, each ends by itself; death and the end of the round end all of them.</summary>
    public void Raise(float amount, float seconds) { raises.RemoveAll(r => Time.time >= r.until); raises.Add((amount, Time.time + seconds)); }
    /// <summary>What has been raised now.</summary>
    public float Raised { get { float sum = 0; foreach (var r in raises) if (Time.time < r.until) sum += r.amount; return Mathf.Min(sum, MostRaised); } }
    /// <summary>The higher, the sooner it is chosen: the class in thousands, what was raised in hundreds.</summary>
    public float Threat => Stats.Of(Class).threat + Raised;
    /// <summary>Metres inside which this one chooses whom to fight.</summary>
    public float Search => Stats.Of(Class).search;

    float Away(Ranked r) => Flat(r.transform.position - transform.position).magnitude;
    /// <summary>Can be fought now: not outside of the court on the way back in, not in a leap. One that cannot be hurt stays a target.</summary>
    bool Open(Ranked r) => Mathf.Abs(r.transform.position.x) <= Edge + .1f && !r.Leaping;
    bool Leaping => move != null && !landed && Leaps;

    static readonly List<Ranked> open_ = new(), some = new();
    System.Predicate<Ranked> full_;          // made once: a choice gives out no memory

    /// <summary>Everybody who could be chosen. Whoever this one was just driven off from only counts when there is nobody else.</summary>
    List<Ranked> Open_()
    {
        open_.Clear(); foreach (var f in All) if (Foe_(f, out var r) && Open(r) && !Shuns_(r)) open_.Add(r);
        if (open_.Count == 0) foreach (var f in All) if (Foe_(f, out var r) && Open(r)) open_.Add(r);
        return open_;
    }

    /// <summary>No place left at this one for somebody who fights hand to hand.</summary>
    bool Full(Ranked t)
    {
        if (Far || t.Against == this) return false; float mine = Away(t) + .25f; int ahead = 0;
        foreach (var f in All) if (f != this && f is Ranked { Alive: true, Far: false } o && o.Flank == Flank && o.Against == t) { float d = o.Away(t); if (d < Near_ && d < mine) ahead++; }
        return ahead >= Room_;
    }

    /// <summary>The target of this moment, or null: nobody is left. present: whom it fights now, kept unless another one is clearly better.</summary>
    protected Ranked Choose(Ranked present)
    {
        var chosen = Dashing && mark && mark.Alive ? mark : Rival ?? First_(present);
        if (ward && ward.Attacker != chosen) { if (ward.keeper == this) ward.keeper = null; ward = null; }          // somebody else comes first now
        return chosen;
    }

    Ranked First_(Ranked present)
    {
        var all = Open_(); if (all.Count == 0) return Close ? Holder : null; bool hunts = Class == Job.Assassin;
        // The player has pointed at a soldier of the Old Watch who stands in the line: nobody in the line follows a hero, so nobody there holds one back either.
        if (Flank < 0 && !Close && Hero.Wanted is { InLine: true } post && all.Contains(post)) return post;
        // Locked: the highest threat of the group.
        some.Clear(); foreach (var r in all) if (Bound(r) || r == Holder) some.Add(r);
        if (some.Count > 0) return Highest(some, present);
        // Free, and the player has pointed at an enemy: that one. In the chapter where they are all after one hero: she.
        if ((Flank < 0 ? (Ranked)Hero.Wanted : Trial.Hunted) is { } wish && all.Contains(wish)) return wish;
        // From afar and in combat, because somebody stands in the attack range: it keeps its target, as long as that is inside the search range.
        if (Far && present && all.Contains(present) && Away(present) < Search && Reached_(Stats.Of(Class).Range)) return present;
        // Out of combat: it searches. In the search range, and with a place left, if there is such a one.
        some.Clear(); foreach (var r in all) if (Away(r) < Search) some.Add(r);
        bool none = some.Count == 0; if (none) some.AddRange(all);
        if (hunts && some.Exists(r => r.Class != Job.Knight)) some.RemoveAll(r => r.Class == Job.Knight);
        else if (hunts && all.Exists(r => r.Class != Job.Knight)) { some.Clear(); some.AddRange(all); some.RemoveAll(r => r.Class == Job.Knight); }          // only a knight is near: it takes somebody farther off
        foreach (var r in some) if (!Full(r)) { some.RemoveAll(full_ ??= Full); break; }
        // A knight comes before every rule of a class.
        if (!hunts && !none && some.Exists(Fronts_)) { some.RemoveAll(r => !Fronts_(r)); return Highest(some, present); }
        if (Help() is { } threat) return threat;
        return Best(some, present, none);
    }

    /// <summary>A knight who draws this one. Eva draws nobody who strikes from afar while Mor stands behind her: they see past her shield. And whoever strikes from afar, and every assassin, goes for Mor first (Line), or she would never be hit and Eva would always fall first (HeroTwins.cs).</summary>
    bool Fronts_(Ranked r) => r.Class == Job.Knight && r is not Hero { Joined: true };

    /// <summary>Highest threat, then the nearest.</summary>
    Ranked Highest(List<Ranked> of, Ranked present)
    {
        Ranked best = null; float threat = 0, least = 0;
        foreach (var r in of) { float t = r.Threat, d = Away(r) - (r == present ? Kept : 0); if (!best || t > threat || t == threat && d < least) { best = r; threat = t; least = d; } }
        return best;
    }

    /// <summary>The line of the class: the lower comes first, whatever the rest says.</summary>
    int Line(Ranked r) => (Far || Class == Job.Assassin) && r is Hero { Joined: true, half: Hero.Half.Mor } ? -1 : Class switch { Job.Ranger => r.Class == Job.Assassin ? 0 : 1, Job.Mage => r.Class == Job.Warrior ? 0 : 1, Job.Assassin => Later(r), _ => 0 };
    /// <summary>The order in which an assassin takes them: long range, then med range, then whoever fights hand to hand (owner, 28 December 2026).</summary>
    static int Later(Ranked r) => Stats.Of(r.Class).band switch { Band.Long => 0, Band.Med => 1, _ => 2 };
    bool Weakest_ => Class is Job.Assassin or Job.Ranger;

    /// <summary>Inside one line, the lower the better: least health for ranger and assassin, else the distance. The small terms only settle which of equal ones: they spread a team out and never beat a line or threat.</summary>
    float Measure(Ranked r, bool nearest)
    {
        if (Weakest_ && !nearest) return r.Health;
        float v = Away(r); if (nearest && Class == Job.Assassin) return v;
        if (Class == Job.Warrior && r.Class == Job.Assassin && v < Guards) v -= Nearer;
        if (Class == Job.Knight && Beyond(r) is > 0 and var deep && Company()) v += 3 + 3 * deep;          // the knight holds the front
        bool ours = this is Hero; if (r.Against == this) v -= ours ? .9f : 1.2f;
        foreach (var f in All) if (f != this && f is Ranked { Alive: true } o && o.Flank == Flank && o.Against == r) v += ours ? 1.3f : 1.1f;
        if (ours && Hero.First is { } first && first != this) v += Mathf.Max(0, Flat(r.transform.position - first.transform.position).magnitude - 4) * .8f;          // the team keeps together around its first one, whomever the player looks at
        return v;
    }

    /// <summary>The rule of the class. In each class the nearest or weakest one stands for it, and one of the same class with raised threat takes its place. nearest: nobody is in the search range.</summary>
    Ranked Best(List<Ranked> of, Ranked present, bool nearest)
    {
        bool stays = present && of.Contains(present); if (stays) { float high = present.Threat; foreach (var r in of) if (r.Threat > high && (nearest || Line(r) == Line(present))) { stays = false; break; } }
        float held = stays ? Weakest_ && !nearest ? Stays : Kept : 0;
        Ranked best = null; int line = 0; float least = 0;
        foreach (var r in of)
        {
            var who = r; float v = Measure(r, nearest) - (r == present ? held : 0);
            foreach (var o in of)
            {
                if (o == r || o.Class != r.Class) continue; float w = Measure(o, nearest) - (o == present ? held : 0); if (w < v) v = w;          // the class comes as early as its first one
                if (o.Raised > who.Raised || o.Raised == who.Raised && who != r && w < Measure(who, nearest) - (who == present ? held : 0)) who = o;
            }
            if (who == r) foreach (var o in of) if (o != r && o.Class == r.Class && o.Raised == r.Raised && Measure(o, nearest) - (o == present ? held : 0) < Measure(r, nearest) - (r == present ? held : 0)) { who = null; break; }
            if (!who) continue; int l = nearest ? 0 : Line(who);
            if (!best || l < line || l == line && (v < least - .001f || v < least + .001f && (who.Threat > best.Threat || who.Threat == best.Threat && Away(who) < Away(best)))) { best = who; line = l; least = v; }
        }
        return best;
    }

    // ---------------------------------------------------------------- choose at once

    bool knight_, locked_; Ranked inside_;          // what was so in the last picture: a knight in the search range, locked, the target inside it
    /// <summary>Every picture: a knight who comes into the search range, a lock that begins and a target that leaves the range are answered at once. Everything else waits for the next choice.</summary>
    void Notice_()
    {
        if (!Alive || !Arena.Fighting) { knight_ = locked_ = false; inside_ = null; return; }
        bool knight = false; if (Class != Job.Assassin) foreach (var f in All) if (Foe_(f, out var r) && r.Class == Job.Knight && !Shuns_(r) && Open(r) && Away(r) < Search + (knight_ ? Kept : 0)) knight = true;
        bool locked = false; foreach (var f in All) if (Foe_(f, out var r) && r.Locking == this) locked = true;
        var foe = Against as Ranked; bool left = foe && foe.Alive && foe == inside_ && Away(foe) > Search + Kept;
        if (look_ <= 1 && (knight && !knight_ || locked && !locked_ || left)) look_ = 0;          // above 1 an order or a check holds its choice
        knight_ = knight; locked_ = locked; inside_ = foe && foe.Alive && Away(foe) < (inside_ == foe ? Search + Kept : Search) ? foe : null;
    }
}
