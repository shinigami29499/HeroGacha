using System;
using UnityEngine;

/// <summary>The numbers and words that rise over the fighters: what is said, for how long, and when it gives way. Where and how it is drawn stands in Print.cs.
/// The rules call only Number and Say. There are never more than Most at once, all made in advance, so nothing is thrown away in the fight. Everything follows the time of the game: twice as fast at x2, still in the menu.
/// One colour for one thing in words and stars: the colours stand here. Numbers have no colour of an element (owner, 29 December 2026): damage to an enemy is white, a critical hit orange, healing green, damage to a hero red.</summary>
public static class Texts
{
    /// <summary>What a number means. A strike carries its kind (Fighter.Strike.kind); against a hero every usual blow becomes Hurt by itself.</summary>
    public enum Kind { Plain, Critical, Burn, Holy, Hurt, Heal, Word, Bleed }

    public static readonly Color Dazed = Hex(0xFFF0A8), Fire = Hex(0xFF9440), Life = Hex(0x7FE59A), Gold = Hex(0xFFD45E), Event = Hex(0x84CBF5), Red = Hex(0xFF6A5C), White = Hex(0xF6F8FF), Struck = Hex(0xFF8A1C), Wound = Hex(0xE5486D);
    static Color Hex(int c) => new((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f);

    public const string Stun = "Stun", Burn = "Burn", Block = "Block", Deflect = "Deflect", Evaded = "Evade", Parry = "Parry", Invulnerable = "Invulnerable", Revive = "Revive", Interrupted = "Interrupt", Silence = "Silence";
    /// <summary>All letters the font needs from the start. Words of others may use them too.</summary>
    public const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz ";

    public const int MostWords = 3, MostNumbers = 8, Most = MostWords + MostNumbers;          // more than that at once nobody reads (outside review, 28 December 2026)
    /// <summary>Of a number: a blow that takes this share of somebody's health, or more, is written as large as a number gets.</summary>
    public const float Heavy = .2f;
    /// <summary>One text in the air. heft: 0..1 how hard the blow was for the one it hit. place: which spot beside the body it has; age below 0: it still waits for the word before it.</summary>
    public class Note { public bool on, big; public Fighter who; public Vector3 at; public float tall, sum, age, life, heft; public Kind kind; public int place, number; public string word; public Color color; }
    public static readonly Note[] All = new Note[Most];

    // Burn, bleed and healing come in drops: they are summed and shown now and then.
    class Drops { public Fighter who; public Kind kind; public float sum, rest, quiet; public bool on; }
    static readonly Drops[] drops = new Drops[48];
    // What was said a moment ago is not said again.
    struct Said { public Fighter who; public string word; public float when; }
    static readonly Said[] said = new Said[48]; static int last; static float clock;

    static Texts() { for (int i = 0; i < Most; i++) All[i] = new Note(); for (int i = 0; i < drops.Length; i++) drops[i] = new Drops(); }

    static bool? numbers, words;
    /// <summary>The two switches of the menu. They count at once and are kept.</summary>
    public static bool Numbers { get => numbers ??= Saved.Numbers; set { numbers = value; Saved.Numbers = value; if (!value) Drop(false); } }
    public static bool Words { get => words ??= Saved.Words; set { words = value; Saved.Words = value; if (!value) Drop(true); } }
    static void Drop(bool word) { foreach (var n in All) if (n.on && n.kind == Kind.Word == word) n.on = false; if (!word) foreach (var d in drops) d.on = false; }

    /// <summary>A new game: nothing is left of the old one.</summary>
    public static void Clear() { foreach (var n in All) { n.on = false; n.who = null; } foreach (var d in drops) { d.on = false; d.who = null; } Array.Clear(said, 0, said.Length); clock = last = 0; }

    /// <summary>For the checks: how many are in the air; what was printed: who, kind, how much was added to the number, the word.</summary>
    public static int Live { get { int c = 0; foreach (var n in All) if (n.on) c++; return c; } }
    public static Action<Fighter, Kind, int, string> Printed;

    // ---------------------------------------------------------------- what the rules call

    /// <summary>Health lost or won. Burn, bleed and healing may be called every picture. For the light of Celeste use Kind.Holy, or give it to her strike.</summary>
    public static void Number(Fighter who, float much, Kind kind = Kind.Plain, bool critical = false)
    {
        if (!Numbers || much <= 0 || !who) return;
        if (kind is Kind.Burn or Kind.Bleed or Kind.Heal) { Collect(who, much, kind); return; }
        if (who is Hero) kind = Kind.Hurt; else if (critical) kind = Kind.Critical;
        // Many quick blows on one body: the number that has only just come grows instead.
        foreach (var n in All) if (n.on && n.kind == kind && n.big == critical && n.age < .30f && n.who == who) { int was = n.number; n.sum += much; n.heft = Heft(who, n.sum); n.number = Mathf.RoundToInt(n.sum); if (n.number != was) Printed?.Invoke(who, kind, n.number - was, null); return; }
        Rise(who, much, kind, critical);
    }

    /// <summary>One short word over the head. The same word for the same body is not said again within the pause, so it may be called more than once.</summary>
    public static void Say(Fighter who, string word, Color color, float pause = 1)
    {
        if (!Words || !who) return; foreach (var s in said) if ((object)s.word != null && clock - s.when < pause && s.word == word && s.who == who) return;
        int count = 0; float wait = 0; Note old = null;
        foreach (var n in All) { if (!n.on || n.kind != Kind.Word) continue; count++; if (old == null || Weighs(n.word) < Weighs(old.word) || Weighs(n.word) == Weighs(old.word) && n.age > old.age) old = n; if (n.who == who) wait = Mathf.Max(wait, Apart - n.age); }
        if (count >= MostWords) { if (Weighs(word) <= Weighs(old.word)) return; old.on = false; }          // what matters more takes the place, everything else is told by the body and the flames
        said[last] = new Said { who = who, word = word, when = clock }; last = (last + 1) % said.Length;
        var w = Free(); w.on = true; w.big = false; w.who = who; w.kind = Kind.Word; w.word = word; w.color = color; w.age = -wait; w.life = Lasts(Kind.Word); w.place = 0; Follow(w); Printed?.Invoke(who, Kind.Word, 0, word);
    }

    // ----------------------------------------------------------------

    /// <summary>What a word means for the player: a body that is out of the fight or back in it counts most, then what stops a blow; fire is seen anyway.</summary>
    static int Weighs(string word) => word is Stun or Revive or Invulnerable or Interrupted ? 2 : word is Burn ? 0 : 1;
    const float Apart = .42f;                         // seconds between two words over one head
    static float Lasts(Kind k) => k switch { Kind.Plain => .75f, Kind.Critical => 1.05f, Kind.Burn or Kind.Bleed => 1.1f, Kind.Holy => .9f, Kind.Hurt => .8f, Kind.Heal => 1, _ => 1.15f };
    static Color Tone(Kind k) => k switch { Kind.Critical => Struck, Kind.Hurt => Red, Kind.Heal => Life, _ => White };

    /// <summary>A free one, else the one nearest to its end.</summary>
    static Note Free() { Note best = null; float most = -99; foreach (var n in All) { if (!n.on) return n; if (n.age / n.life > most) { most = n.age / n.life; best = n; } } return best; }

    static void Rise(Fighter who, float much, Kind kind, bool big)
    {
        int number = Mathf.RoundToInt(much); if (number < 1) return; int used = 0; foreach (var o in All) if (o.on && o.kind != Kind.Word && o.who == who) used |= 1 << o.place; int place = 0; while (place < 4 && (used >> place & 1) == 1) place++;
        int count = 0; Note last_ = null; foreach (var o in All) if (o.on && o.kind != Kind.Word) { count++; if (last_ == null || o.age / o.life > last_.age / last_.life) last_ = o; } if (count >= MostNumbers) last_.on = false;
        var n = Free(); n.on = true; n.big = big; n.who = who; n.kind = kind; n.word = null; n.sum = much; n.heft = Heft(who, much); n.number = number; n.color = Tone(kind); n.age = 0; n.life = Lasts(kind); n.place = place; Follow(n); Printed?.Invoke(who, kind, number, null);
    }

    static float Heft(Fighter who, float much) => who.maxHealth > 0 ? Mathf.Clamp01(much / who.maxHealth / Heavy) : 0;

    static void Collect(Fighter who, float much, Kind kind)
    {
        Drops free = null; foreach (var d in drops) { if (!d.on) { free ??= d; continue; } if (d.kind == kind && d.who == who) { d.sum += much; d.quiet = 0; return; } }
        if (free == null) return; free.on = true; free.who = who; free.kind = kind; free.sum = much; free.quiet = 0; free.rest = Pause(kind);
    }
    static float Pause(Kind k) => k == Kind.Heal ? .6f : 1;

    static void Follow(Note n) { if (!n.who) return; n.at = n.who.Drawn; n.tall = n.who.transform.lossyScale.y; }

    /// <summary>Once a picture, with the time of the game.</summary>
    public static void Step(float dt)
    {
        if (dt <= 0) return; clock += dt;
        foreach (var d in drops)
        {
            if (!d.on) continue; if (!d.who) { d.on = false; continue; } d.rest -= dt; d.quiet += dt; bool over = d.quiet > .3f || !d.who.Alive; if (d.rest > 0) continue;
            if (d.sum >= (over ? .5f : d.kind == Kind.Heal ? 3 : 1)) { float much = d.sum; int shown = Mathf.RoundToInt(much); d.sum -= shown; d.rest = Pause(d.kind); Rise(d.who, much, d.kind, false); } else if (over) d.on = false;
        }
        int live = Live;
        foreach (var n in All)
        {
            if (!n.on) continue; n.age += live > Most * 3 / 4 && n.age > n.life * .5f ? dt * 1.8f : dt; if (n.age >= n.life) { n.on = false; n.who = null; continue; }          // in a crowd the old ones go sooner
            if (n.kind == Kind.Word || n.age < .12f) Follow(n);          // words stay with the body, numbers stay where it was hit
        }
    }
}
