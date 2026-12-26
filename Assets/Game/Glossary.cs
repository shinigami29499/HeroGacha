using System;
using System.Globalization;
using System.Reflection;
using UnityEngine;

/// <summary>What the coloured words of the skill texts mean, for all heroes: one colour for one thing in the whole game (shared with the numbers and words over the heads, Texts.cs), the explanation that opens on press and hold, and the numbers the texts name.
/// How a text is written (Kit.cs, and the explanations here): [stun:Stuns] is the word "Stuns" in the colour of stun, bold, and with its explanation; marks without one: on (when something happens), n (a number), dim (a quiet addition). @evade is a number out of the rules, see Fact. A new line is a new thought.</summary>
public static class Glossary
{
    public static readonly Color Event = Texts.Event, Number = Texts.Gold, Stun = Texts.Dazed, Burn = Texts.Fire, Heal = Texts.Life, Poison = Texts.Venom, Quiet = Hex(0x9EA3AE), Plain = Hex(0xD5D8DE), Strong = Hex(0xF7FAFF);
    static Color Hex(int c) => new((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f);

    /// <summary>One explained word. sign: a name out of the sheet of signs (Hud), or "star".</summary>
    public class Entry { public string id, name, sign, text; public Color color; }
    static Entry E(string id, string name, string sign, Color color, string text) => new() { id = id, name = name, sign = sign, color = color, text = text };

    public static readonly Entry[] All =
    {
        E("fist", "Giant fire fist", "warrior", Burn, "The answer to a dodge or a block. It flies through everybody in its way. The one it was meant for is [stun:stunned] for [n:@fiststun s]."),
        E("stun", "Stun", "star", Stun, "Cannot move or strike, with stars over the head. A white bar shows how long: at least [n:@least s]."),
        E("mini", "Mini stun", "hammer", Stun, "A hard blow breaks off what the other one is doing, for [n:@mini s]. No stars and no bar."),
        E("burn", "Burn", "burn", Burn, "Loses health every second. The orange end of the health bar is what the fire will still take."),
        E("poison", "Poison", "skull", Poison, "Loses health every second. The purple end of the health bar is what the poison will still take."),
        E("leech", "Life steal", "heart", Heal, "A part of the damage dealt comes back as health. The lower the health, the larger that part."),
        E("block", "Block", "guard", Event, "The hit is stopped and does no damage."),
        E("dodge", "Dodge", "vanish", Event, "A quick step aside: the hit misses and does no damage. The chance is [n:@evade%] for every hit."),
        E("heal", "Heal", "healer", Heal, "Gives lost health back, never more than was lost."),
        E("mana", "Mana", "spark", Event, "Fills by itself in about [n:@charge s] of fighting, sooner with every hit that lands. Full mana means the ultimate is ready."),
        E("wait", "Waiting time", "again", Event, "So long until the skill can be used again."),
        E("stacks", "Stacks", "bless", Strong, "Every hit that lands adds one, up to [n:@most]. Together that is [n:+@fullhaste%] attack speed and [n:+@fullmight%] damage. [n:@fresh s] without a hit and all are lost."),
        E("area", "Where it hits", "range", Strong, "Everybody up to [n:@area m] from the landing is hit. The place is chosen by itself: up to [n:@leap m] away, where most enemies stand together."),
        E("revive", "Revive", "rebirth", Heal, "A fallen hero stands up again and fights on."),
        E("resist", "Resistance", "knight", Event, "Every hit does less damage for as long as it lasts."),
        E("knock", "Knock away", "speed", Event, "Pushed off with force, out of reach for a moment."),
        E("safe", "Cannot be hurt", "wall", Strong, "No hit does any damage for as long as it lasts."),
    };

    public static Entry Of(string id) { foreach (var e in All) if (e.id == id) return e; return null; }

    /// <summary>Colour of a mark. False: nobody knows this mark.</summary>
    public static bool Tone(string mark, out Color c)
    {
        switch (mark) { case "on": c = Event; return true; case "n": c = Number; return true; case "dim": c = Quiet; return true; }
        var e = Of(mark); c = e?.color ?? Plain; return e != null;
    }

    // ---------------------------------------------------------------- numbers

    /// <summary>A number out of the rules, as it is written, or null if nobody knows it. k: whose skill it is.</summary>
    public static string Fact(string name, Kit k)
    {
        float v = name switch
        {
            // the class
            "evade" => k.evade * 100, "rest" => k.rest, "charge" => k.charge, "mend" => k.mend * 100, "guard" => (1 - k.soak) * 100,
            // the warrior
            "haste" => Rule("Faster") * 100, "might" => Hero.Stronger * 100, "most" => Hero.Most, "fresh" => Rule("Fresh"), "fullhaste" => Rule("Faster") * Hero.Most * 100, "fullmight" => Hero.Stronger * Hero.Most * 100,
            "domeheal" => Rule("HealTime") * Rule("HealRate"), "domeseconds" => Rule("HealTime"), "fiststun" => Rule("FistStun"), "leap" => Rule("Reach_"), "area" => Rule("SlamWide"),
            "emberfull" => Kit.EmberFull * 100, "embermight" => Kit.EmberMight * 100, "emberguard" => Kit.EmberGuard * 100, "leech" => Kit.EmberLeech * 100,
            // everybody
            "least" => Defence.Least, "mini" => Defence.Mini, _ => float.NaN,
        };
        return float.IsNaN(v) ? null : v.ToString("0.##", CultureInfo.InvariantCulture);
    }

    /// <summary>A constant that Hero keeps for itself. link.xml keeps the fields in the build for the phone. NaN if it is no longer called so: the text then shows a question mark and the check says WRONG.</summary>
    static float Rule(string name)
    {
        var f = typeof(Hero).GetField(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic); return f != null && f.IsLiteral ? Convert.ToSingle(f.GetValue(null), CultureInfo.InvariantCulture) : float.NaN;
    }
}
