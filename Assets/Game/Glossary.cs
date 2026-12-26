using System;
using System.Globalization;
using System.Reflection;
using System.Text;
using UnityEngine;

/// <summary>What the coloured words of the skill texts mean, for all heroes: one colour for one thing in the whole game (shared with the numbers and words over the heads, Texts.cs), the explanation that opens on press and hold, and the numbers the texts name. The rules for writing stand in Design/WORDS.md.
/// How a skill text is written (Kit.cs, Celeste.cs): [stun:Stuns] is the word "Stuns" in the colour of stun, bold, and with its explanation; [near m=2.4:nearby] also tells the explanation how far this skill reaches, in metres. Every other number stands in the skill text only. Marks without an explanation: on (when something happens), n (a number), dim (a quiet addition). @evade is a number out of the rules, see Fact. A new line is a new thought.
/// How an explanation is written: true for every hero, enemy and skill, so never a name and never an effect of one skill. It tells what happens, never how long (owner, 27 December 2026). {within $m m of|close to}: the first part if the skill gives m, else the second.</summary>
public static class Glossary
{
    public static readonly Color Event = Texts.Event, Number = Texts.Gold, Stun = Texts.Dazed, Burn = Texts.Fire, Heal = Texts.Life, Poison = Texts.Venom, Quiet = Hex(0x9EA3AE), Plain = Hex(0xD5D8DE), Strong = Hex(0xF7FAFF);
    static Color Hex(int c) => new((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f);

    /// <summary>One explained word. sign: a name out of the sheet of signs (Hud), or "star".</summary>
    public class Entry { public string id, name, sign, text; public Color color; }
    static Entry E(string id, string name, string sign, Color color, string text) => new() { id = id, name = name, sign = sign, color = color, text = text };

    public static readonly Entry[] All =
    {
        // what happens to a body
        E("stun", "Stun", "star", Stun, "Unable to act. Stars and a white bar show it."),
        E("mini", "Mini stun", "hammer", Stun, "Breaks off what the other one is doing. No stars and no bar."),
        E("knock", "Knock away", "hammer", Event, "Pushed back. The push itself does no damage."),
        E("push", "Push away", "speed", Event, "Pushed back, without falling. The push itself does no damage."),
        E("pull", "Drag", "again", Event, "Pulled to one point. The drag itself does no damage."),
        E("burn", "Burn", "burn", Burn, "Every [n:@burnstep] stacks become one level, without a limit. Stacks alone do no damage. Each level takes health every second, by the attack of the hero who set it. New burn starts the time again. Each hero's burn counts on its own."),
        E("poison", "Poison", "skull", Poison, "Loses health every second. Purple on the health bar is what it will still take."),
        // what keeps damage away
        E("block", "Block", "guard", Event, "The hit is stopped. It does no damage."),
        E("evade", "Evade", "vanish", Event, "Slips out of the way. The hit misses and does no damage."),
        E("safe", "Invulnerable", "wall", Event, "Cannot be damaged."),
        E("immune", "Immune", "lock", Event, "Not affected by what the skill names, for example a stun."),
        E("less", "Less damage taken", "knight", Event, "Hits do less damage. Burn and poison do as much as before."),
        // health
        E("heal", "Heal", "healer", Heal, "Gives lost health back, never more than full health."),
        E("regen", "Healing", "aura", Heal, "Gets lost health back bit by bit."),
        E("leech", "Life steal", "heart", Heal, "A part of the damage dealt comes back as health."),
        E("revive", "Revive", "rebirth", Heal, "A fallen hero gets up again and fights on."),
        E("weak", "Lowest health", "health", Strong, "The one with the smallest part of full health left."),
        // blows
        E("counter", "Counter", "fist", Event, "A strike back, right after evading or blocking a hit."),
        E("crit", "Critical hit", "power", Number, "A hit that does more damage than usual. Burn and poison are never critical."),
        E("point", "Weak point", "hunt", Number, "A hit there is always critical."),
        E("more", "More damage", "hammer", Number, "Does more damage than usual."),
        E("speed", "Attack speed", "fangs", Strong, "How fast attacks follow each other. It does not change how fast one walks."),
        E("stacks", "Stacks", "bless", Strong, "The same effect added up. The skill says how often, and when they are lost."),
        // where
        E("area", "Around the impact", "range", Strong, "Every enemy {within [n:$m m] of|close to} the point of impact."),
        E("near", "Nearby", "lock", Strong, "Every enemy {within [n:$m m] of|close to} the hero."),
        E("range", "Range", "reach", Strong, "How far away the target may be. The field is [n:@field m] wide."),
        // using skills
        E("mana", "Mana", "spark", Event, "Full mana makes the ultimate ready. It fills by itself in a fight. Every hit that lands adds more."),
        E("wait", "Waiting time", "again", Event, "The skill can be used again after this time."),
        E("ultimate", "Ultimate", "storm", Burn, "The strongest skill of a hero. It uses all the mana. No hit does damage to the hero meanwhile."),
        E("passive", "Passive", "auto", Event, "Works by itself. It needs no button and no mana."),
    };

    /// <summary>The explained word of a mark, without its values.</summary>
    public static string Head(string mark) { int i = mark.IndexOf(' '); return i < 0 ? mark : mark.Substring(0, i); }

    /// <summary>The explanation of a mark, "near" or with the value of a skill, "near m=2.4": the number then stands in its text. Null: nobody knows the word.</summary>
    public static Entry Of(string mark)
    {
        string head = Head(mark); foreach (var e in All) if (e.id == head) return new Entry { id = e.id, name = e.name, sign = e.sign, color = e.color, text = Tell(e.text, mark) }; return null;
    }

    /// <summary>What is wrong with a mark, or null: an unknown word, or a value that is no number. A value the explanation does not use is left out.</summary>
    public static string Fault(string mark)
    {
        if (!Tone(mark, out _)) return "[" + mark + ":";
        foreach (string v in Values(mark)) { int i = v.IndexOf('='); if (i != 1 || !float.TryParse(v.Substring(2), NumberStyles.Float, CultureInfo.InvariantCulture, out _)) return "[" + mark + ":"; } return null;
    }
    static string[] Values(string mark) { string head = Head(mark); return mark.Substring(head.Length).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); }

    /// <summary>Puts the values of a mark into an explanation. Of {a|b} the first part stays if all its values are there, else the second, or nothing.</summary>
    static string Tell(string text, string mark)
    {
        var s = new StringBuilder(); var values = Values(mark); int at = 0;
        while (true)
        {
            int a = text.IndexOf('{', at), b = a < 0 ? -1 : text.IndexOf('}', a); if (b < 0) return s.Append(text, at, text.Length - at).ToString(); s.Append(text, at, a - at); at = b + 1;
            string part = text.Substring(a + 1, b - a - 1), other = ""; int or = part.IndexOf('|'); if (or >= 0) { other = part.Substring(or + 1); part = part.Substring(0, or); }
            foreach (string v in values) if (v.Length > 2 && v[1] == '=') part = part.Replace("$" + v[0], v.Substring(2)); s.Append(part.IndexOf('$') < 0 ? part : other);
        }
    }

    /// <summary>Colour of a mark. False: nobody knows this mark.</summary>
    public static bool Tone(string mark, out Color c)
    {
        switch (mark) { case "on": c = Event; return true; case "n": c = Number; return true; case "dim": c = Quiet; return true; }
        string head = Head(mark); foreach (var e in All) if (e.id == head) { c = e.color; return true; } c = Plain; return false;
    }

    // ---------------------------------------------------------------- numbers

    /// <summary>A number out of the rules, as it is written, or null if nobody knows it. k: whose skill it is.</summary>
    public static string Fact(string name, Kit k)
    {
        float v = name switch
        {
            // the class
            "evade" => k.evade * 100, "rest" => k.rest, "charge" => k.charge, "mend" => k.mend * 100, "guard" => (1 - k.soak) * 100, "reach" => k.reach, "shot" => Mathf.Round(k.shot * k.might), "often" => k.often * 100, "times" => k.times,
            // the warrior
            "haste" => Rule("Faster") * 100, "might" => Hero.Stronger * 100, "most" => Hero.Most, "fresh" => Rule("Fresh"),
            "dometime" => Rule("DomeTime"), "domestun" => Stunned(Rule("DomeStun")), "domeheal" => Rule("HealTime") * Rule("HealRate"), "domeseconds" => Rule("HealTime"),
            "fist" => Mathf.Round(Blow("Great") * k.might), "fiststun" => Stunned(Rule("FistStun")),
            "leap" => Rule("Reach_"), "slam" => Mathf.Round(Blow("Quake") * k.might), "area" => Rule("SlamWide"), "cyclone" => Rule("CycloneWide"), "slamstun" => Stunned(Rule("SlamStun")), "slamlevel" => Rule("SlamLevel"),
            "block" => Rule("BlockChance") * 100, "punch" => Mathf.Round(Blow("Crescent") * k.might), "point" => Mathf.Round(Blow("Point") * k.might * k.times), "fistburn" => Rule("FistBurn"), "pointburn" => Rule("PointBurn"), "hitburn" => Rule("HitBurn"), "burnevery" => Rule("BurnEvery"),
            "burnstep" => Rule("BurnStep"), "burnlasts" => Rule("BurnLasts"), "flame" => k.flame * k.might,
            "emberfull" => Kit.EmberFull * 100, "embermight" => Kit.EmberMight * 100, "emberguard" => Kit.EmberGuard * 100, "leech" => Kit.EmberLeech * 100,
            // the healer
            "third" => Celeste.Third * 100, "shelter" => Celeste.SanctuaryTime, "shelterhurt" => Celeste.SanctuaryHurt * 100, "shelteridle" => Celeste.SanctuaryIdle, "shelterwide" => Celeste.SanctuaryWide, "shelterstun" => Stunned(Celeste.SanctuaryStun),
            "vowfirst" => Celeste.Lines[0] * 100, "vowsecond" => Celeste.Lines[1] * 100, "vowsafe" => Celeste.VowSafe, "vowwide" => Celeste.VowWide, "vowstun" => Stunned(Celeste.VowStun), "vowrest" => Celeste.VowRest,
            "back" => Celeste.Back * 100, "grace" => Celeste.Mend * 100, "light" => Celeste.BlessTime, "lightguard" => Celeste.BlessGuard * 100, "lightmend" => Celeste.BlessMend * 100,
            // the drafts
            "knightheal" => Rule("KnightHeal"), "walltime" => Rule("WallTime"), "wallguard" => (1 - Rule("WallSoak")) * 100, "wallslam" => Mathf.Round(Blow("Quake") * k.might * Rule("WallPart")), "wallarea" => Rule("SlamWide") + Rule("WallMore"),
            "strikes" => Rule("Strikes"), "ballwide" => Rule("BallWide"), "ballstacks" => Rule("BallStacks"), "rainballs" => Rule("RainBalls"), "rainwide" => Rule("RainWide"), "rainstacks" => Rule("RainStacks"),
            "sharp" => Rule("Sharp"), "sharptimes" => Rule("SharpTimes"), "fans" => Rule("Fans"), "fan" => Rule("Fan"),
            "songtime" => Rule("SongTime"), "songhaste" => (Rule("SongHaste") - 1) * 100, "inner" => (Rule("InnerFire") - 1) * 100, "blesstime" => Rule("BlessTime"), "blesshaste" => (Rule("BlessHaste") - 1) * 100, "blessmight" => (Rule("BlessMight") - 1) * 100,
            // everybody
            "field" => Fighter.Edge * 2, _ => float.NaN,
        };
        return float.IsNaN(v) ? null : v.ToString("0.##", CultureInfo.InvariantCulture);
    }

    /// <summary>A constant that Hero keeps for itself. link.xml keeps the fields in the build for the phone. NaN if it is no longer called so: the text then shows a question mark and the check says WRONG.</summary>
    public static float Rule(string name)
    {
        var f = typeof(Hero).GetField(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic); return f != null && f.IsLiteral ? Convert.ToSingle(f.GetValue(null), CultureInfo.InvariantCulture) : float.NaN;
    }
    /// <summary>The damage of a blow that Hero keeps for itself, before anything makes it stronger.</summary>
    static float Blow(string name) => typeof(Hero).GetField(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(null) is Fighter.Strike s ? s.damage : float.NaN;
    /// <summary>So long a stun really lasts, see Fighter.Stagger.</summary>
    static float Stunned(float seconds) => Mathf.Max(Defence.Least, seconds);
}
