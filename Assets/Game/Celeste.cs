using UnityEngine;

/// <summary>The rules of Celeste the healer as numbers and choices, one object for each of her in the fight. It moves nobody and deals no damage: Hero asks it and acts. Written before she is in the game, against what Hero and Fighter show in public.
/// Source: Design/celeste/CELESTE.md. Numbers without a word of the owner are ours and wait for a test in play.</summary>
public class Celeste
{
    /// <summary>Close attack: part of the damage of a bolt. She is weak there (owner).</summary>
    public const float Staff = 1 / 3f;
    /// <summary>Third Light: health for one ally with every third attack, part of the ally's full health.</summary>
    public const float Third = .08f;
    /// <summary>Sanctuary: waiting time, how long it protects, how far enemies are thrown from (metres), how fast, how long they stagger.</summary>
    public const float SanctuaryRest = 10, SanctuaryTime = 3, SanctuaryWide = 1.6f, SanctuaryPush = 7, SanctuaryStun = .5f;
    /// <summary>Unbroken Vow: the lines (owner), waiting time of each, seconds she cannot be hurt, how far and how long enemies are knocked out.</summary>
    public const float VowRest = 45, VowSafe = 1.0f, VowWide = 2.4f, VowPush = 6, VowStun = 1.6f; public static readonly float[] Lines = { .66f, .33f };
    /// <summary>Return to Light: health of the one who comes back, least healing of one who stands (owner: 50 %), then the white light: seconds, part of the damage that is kept away, part of the full health won each second.</summary>
    public const float Back = .5f, Mend = .5f, BlessTime = 8, BlessGuard = .30f, BlessMend = .02f;
    /// <summary>Gentle Flame: part of her full health she wins each second.</summary>
    public const float Gentle = .01f;

    int attacks; readonly float[] ready = { float.NegativeInfinity, float.NegativeInfinity };

    /// <summary>To be asked once for every attack: true for each third one.</summary>
    public bool Attack() { attacks++; if (attacks < 3) return false; attacks = 0; return true; }

    /// <summary>Unbroken Vow: what is left of her health after a blow. health: before it; left: after it, may be below zero; now: seconds of play. line: 0 nothing held, 1 at 66 %, 2 at 33 %.
    /// One blow through both lines stops at the upper one. A line that still waits lets the blow through to the next. Standing exactly on a line she has already used it.</summary>
    public float Hold(float health, float left, float full, float now, out int line)
    {
        for (int i = 0; i < Lines.Length; i++) { float at = Lines[i] * full; if (health <= at + .001f || left >= at || now < ready[i]) continue; ready[i] = now + VowRest; line = i + 1; return at; }
        line = 0; return left;
    }
    /// <summary>Seconds until a line (1 or 2) holds again, for the screen.</summary>
    public float Wait(int line, float now) => Mathf.Max(0, ready[line - 1] - now);

    /// <summary>Whom Third Light heals: the ally with the least health for its size; herself only if nobody else is hurt or left.</summary>
    public static Hero Weakest(Hero self)
    {
        Hero best = null; float least = 1; foreach (var h in Hero.Team) if (h && h != self && h.Alive && h.Health / h.maxHealth < least) { least = h.Health / h.maxHealth; best = h; }
        return best ? best : self;
    }

    /// <summary>Who shares Sanctuary with her: the ally in most danger. Lost health counts, and so does every enemy close by. Null if nobody else stands.</summary>
    public static Hero Endangered(Hero self)
    {
        Hero best = null; float most = -1; foreach (var h in Hero.Team) if (h && h != self && h.Alive) { float v = 1.6f * (1 - h.Health / h.maxHealth) + .35f * Near(h, SanctuaryWide); if (v > most) { most = v; best = h; } }
        return best;
    }

    /// <summary>For whom Return to Light is cast: whoever has been down longest, else the weakest of the others, else herself. Somebody who is already on the way back does not count.</summary>
    public static Hero Called(Hero self)
    {
        Hero best = null; foreach (var h in Hero.Team) if (h && h != self && !h.Alive && !Holy.Returning(h) && (!best || h.Down > best.Down)) best = h;
        return best ? best : Weakest(self);
    }

    /// <summary>Is Return to Light worth its mana now? Somebody is down, or an ally has lost at least as much as it heals.</summary>
    public static bool Worth(Hero self) { var h = Called(self); return !h.Alive || h.Health <= h.maxHealth * (1 - Mend); }

    /// <summary>Should Sanctuary be cast now? An enemy is at her, or the ally in most danger is hurt and in a fight.</summary>
    public static bool Shelter(Hero self) { if (Near(self, SanctuaryWide) > 0) return true; var h = Endangered(self); return h && h.Health < h.maxHealth * .6f && Near(h, SanctuaryWide) > 0; }

    /// <summary>Living enemies around somebody.</summary>
    public static int Near(Fighter who, float wide) { int n = 0; foreach (var f in Fighter.All) if (f is Foe && f.Alive && Way(who, f).sqrMagnitude < wide * wide) n++; return n; }

    /// <summary>Throws all living enemies around somebody away and stuns them: Sanctuary when it rises, Unbroken Vow with longer numbers. Gives back how many.</summary>
    public static int Repel(Fighter who, float wide, float push, float stun)
    {
        int n = 0; for (int i = Fighter.All.Count - 1; i >= 0; i--) { var f = Fighter.All[i]; if (f is not Foe || !f.Alive || f.Safe) continue; var d = Way(who, f); float far = d.magnitude; if (far > wide) continue; f.Stagger((far > .01f ? d / far : who.Aim) * push, stun); n++; }
        return n;
    }
    static Vector3 Way(Fighter a, Fighter b) { var d = b.transform.position - a.transform.position; d.y = 0; return d; }

    /// <summary>Her skills as the player reads them, in the order of Kit.skills, then the passive of the healer.</summary>
    public static readonly (string name, string tag, string text)[] Texts =
    {
        ("Third Light", "Passive", $"Every third attack also heals the ally with the least health by {Third * 100:0}%."),
        ("Sanctuary", $"{SanctuaryRest:0} s", $"Holy petals rise around her and the ally in most danger for {SanctuaryTime:0} s. Enemies close by are knocked away."),
        ("Unbroken Vow", "Passive", $"At {Lines[0] * 100:0}% and {Lines[1] * 100:0}% health a blow stops there. She cannot be hurt for a moment, and enemies nearby are knocked out. Each once in {VowRest:0} s."),
        ("Return to Light", "100 mana", $"Calls a fallen ally back with {Back * 100:0}% health, or heals the weakest by {Mend * 100:0}%. For {BlessTime:0} s that ally takes less damage and heals."),
        ("Gentle Flame", "Healer passive", "Wins back health all the time."),
    };
}
