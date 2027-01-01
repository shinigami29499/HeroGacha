using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static Verdict;

/// <summary>Only for checks (Autopilot.Touch): presses every button of the demo playground, for every designed hero and for the plain model, and looks whether each board holds what it should, whether what a button says has happened, once and with Repeat, whether she waits between them, whether no dummy falls, and whether the fight goes on where it was.</summary>
public static class PlayCheck
{
    // What happened since the button was pressed.
    static int blows, shots, hurt, heavy, broke; static bool lay, stunned, burnt, weaker, opened, fell, allyFell; static float healed, moved, high;

    // The boards as they are to be: the tab and, behind a stroke, the head of a block, then its buttons; name=label where the two differ. The words are final (UI writer, 28 December 2026).
    static readonly string[][] Lin =
    {
        new[] { "Skills", "Fire Dome", "Ember Step", "Dragon Flame", "Rising Flame" },
        new[] { "Actions/Close", "Attack 1", "Attack 2" },
        new[] { "Actions/Dash attack", "Dash", "Flying knee" },
        new[] { "Actions/Targeting", "Threat" },
        new[] { "Defense/Block", "Only block", "Block a shot", "Deflect a shot", "Dome breaks" },
        new[] { "Defense/Evade", "Only evade", "Evade a shot" },
        new[] { "Defense/Counter", "Block and counter=All in front", "Evade and counter=Weak point" },
        new[] { "Defense/Reactions", "Light hit" },
        new[] { "Poses", "Idle", "Victory", "Defeated" },
    };
    static readonly string[][] Tansy =
    {
        new[] { "Skills", "Third Remedy", "Herb Screen", "Last Draught", "Wake-Up Draught" },
        new[] { "Actions", "Bottle shot", "Shove", "Heal an ally", "Cleanse", "Spare Tonic", "Walk" },
        new[] { "Defense/Reactions", "Light hit", "Push=Push back", "Stun" },
        new[] { "Poses", "Idle", "Victory", "Defeated" },
    };
    static readonly string[][] Common =
    {
        new[] { "Movement", "Idle", "Walk", "Run" },
        new[] { "Reactions", "Light hit", "Heavy hit", "Crushing blow", "Interrupt", "Shot", "Push=Push back", "Pull=Drag", "Slam=Knockdown", "Throw=Push back +\nknockdown", "Stun", "Burn", "Attack down", "Defense down", "Lightning", "Low health" },
        new[] { "Fall", "Down", "Get up", "Launch", "Defeated" },
    };

    public static IEnumerator Run(StringWriter log)
    {
        int round = Arena.Round, best = Arena.Best; float speed = Fx.Speed; int rate = Time.captureFramerate; Time.captureFramerate = 60;          // the same steps alone and in a long list of parts, so its time limit fits both
        Playground.Repeat = true; Playground.Enter(Job.Warrior); log.WriteLine($"playground: entered from the fight, Repeat is off {Say(!Playground.Repeat)}"); for (int i = 0; i < 10; i++) yield return null; yield return One(log);
        Playground.Repeat = true; Playground.Enter(Job.Healer); log.WriteLine($"playground: another hero, Repeat stays {Say(Playground.Repeat)}"); Playground.Repeat = false; for (int i = 0; i < 10; i++) yield return null; yield return One(log);
        Playground.EnterPlain(); for (int i = 0; i < 10; i++) yield return null; yield return One(log);
        Playground.Leave(); for (int i = 0; i < 6; i++) yield return null; for (float t = 0; t < 3 && Arena.Round < Mathf.Max(1, round); t += Time.deltaTime) yield return null;          // the round counts up a moment after the new start
        log.WriteLine($"playground: back in round {Arena.Round} of {round}, best {Arena.Best} of {best}, team of {Hero.Team.Count} {Say(!Playground.On && !Playground.Plain && Arena.Round == Mathf.Max(1, round) && Arena.Best == best && Hero.Team.Count == 5)}"); Fx.Speed = speed; Time.captureFramerate = rate;
    }

    /// <summary>The board has these buttons, with their words, in this order, and the dummies behind them.</summary>
    static void Board(StringWriter log, string who, List<Playground.Act> acts, string[][] want)
    {
        var should = new List<string>(); foreach (var block in want) { var place = block[0].Split('/'); for (int i = 1; i < block.Length; i++) { if (false && block[i] is ("Shove" or "Walk")) continue; var part = block[i].Split('='); should.Add($"{(block[0] == "Skills" ? "Skills" : "Moves")}|{place[0]}|{(place.Length > 1 ? place[1] : "")}|{part[0]}|{part[part.Length - 1]}"); } }
        foreach (var d in new[] { "One|1", "Three|3", "Eight|8", "Bright Guard|Bright Guard", Foe.Golds ? "The Vigil|The Vigil" : "", "Captain|Captain", "Kiln Brute|Kiln Brute", "Stand still|Stand still", "Fight back|Fight back" }) if (d != "") should.Add($"Dummies|||{d}");
        var has = acts.ConvertAll(a => $"{a.group}|{a.tab}|{a.head}|{a.name}|{a.Label}");
        for (int i = 0; i < Mathf.Max(should.Count, has.Count); i++) { string s = i < should.Count ? should[i] : "nothing", h = i < has.Count ? has[i] : "nothing"; if (s != h) { log.WriteLine($"playground, {who}: button {i} is \"{h}\", should be \"{s}\" WRONG"); return; } }
        log.WriteLine($"playground, {who}: {has.Count} buttons as listed ok");
    }

    /// <summary>With Repeat on: it has to come a second time by itself, and, with Repeat off again, to finish and not to come once more.</summary>
    static IEnumerator Over(StringWriter log, string who, Playground.Act a)
    {
        Playground.Repeat = true; for (float t = 0; t < 8 && !a.can(); t += Time.deltaTime) yield return null;
        int runs = 0; bool was = false; a.run(); for (float t = 0; t < 50 && runs < 2; t += Time.deltaTime) { if (Playground.Busy && !was) runs++; was = Playground.Busy; if (runs < 2) yield return null; }
        bool chosen = a.on(), under = Playground.Busy; Playground.Repeat = false; yield return null; bool kept = under && Playground.Busy;          // the one that runs is not cut off
        float quiet = 0; int more = 0; was = Playground.Busy; for (float t = 0; t < 60 && quiet < 3; t += Time.deltaTime) { quiet = Playground.Busy ? 0 : quiet + Time.deltaTime; if (Playground.Busy && !was) more++; was = Playground.Busy; yield return null; }
        log.WriteLine($"playground, {who}, {a.name}, repeated: came {runs} times, then {more} more {Say(runs >= 2 && chosen && kept && more == 0 && quiet >= 3 && !a.on())}");
    }

    /// <summary>With Repeat on, a tap on another button takes over, and a change of the dummies does not end the loop.</summary>
    static IEnumerator Another(StringWriter log, string who, Playground.Act a, Playground.Act b, Playground.Act three, Playground.Act one)
    {
        Playground.Repeat = true; for (float t = 0; t < 8 && !a.can(); t += Time.deltaTime) yield return null;
        a.run(); yield return null; bool open = b.can(); b.run(); bool taken = b.on() && !a.on();
        int runs = 0; bool was = Playground.Busy; for (float t = 0; t < 50 && runs < 2; t += Time.deltaTime) { if (Playground.Busy && !was) runs++; was = Playground.Busy; yield return null; }
        three.run(); int after = 0; for (float t = 0; t < 60 && after < 3; t += Time.deltaTime) { if (Playground.Busy && !was) after++; was = Playground.Busy; yield return null; }
        bool stands = Foe.Left == 3, still = b.on(); Playground.Repeat = false; for (float t = 0; t < 30 && Playground.Busy; t += Time.deltaTime) yield return null; one.run(); yield return null;
        log.WriteLine($"playground, {who}, {a.name} then {b.name}: the second loops, also with three dummies {Say(open && taken && runs >= 2 && after >= 3 && stands && still)}");
    }

    /// <summary>The hero who is on the field now.</summary>
    public static IEnumerator One(StringWriter log)
    {
        var job = Playground.Who; bool plain = Playground.Plain; string who = plain ? "Everyone" : job == Job.Healer ? "Tansy" : "Lin"; var star = Hero.Team[0]; var landed = Fighter.Landed; var ended = (Action<Hero, float, bool>)((h, s, b) => { if (b) broke++; }); Hero.DomeEnded += ended;
        Fighter.Landed = (f, by, s) => { landed?.Invoke(f, by, s); if (f is Foe && by is Hero) { blows++; if (by == star && s.basic) shots++; } if (f == star) { hurt++; if (s.heavy) heavy++; } }; star.Got += Got; void Got(float much) { healed += much; }
        int before = blows = 0; float at = Time.time; for (; Time.time < at + 3;) yield return null; log.WriteLine($"playground, {who}: waits, {blows} blows in 3 s {Say(blows == 0 && !star.Drilling)}, dummies {Foe.Left} {Say(Foe.Left == 1)}, can be pressed {Say(Playground.Actions(job).TrueForAll(a => a.can()))}");
        Board(log, who, Playground.Actions(job), plain ? Common : job == Job.Healer ? Tansy : Lin);
        if (plain)
        {
            Playground.Alone = true; bool waits = !Playground.Alone; Playground.Alone = false; bool body = Arena.Grey == (bool)Resources.Load<Hero>("Common");
            log.WriteLine($"playground, {who}: the plain model, {(Arena.Grey ? "its own body" : "Lin's body, there is no plain one yet")}, team of {Hero.Team.Count}, no skills, waits for a button {Say(star.Blank && body && Hero.Team.Count == 1 && waits && !Playground.Actions(job).Exists(a => a.group == Playground.Group.Skills))}");
        }
        bool glows = false;          // the plain model: none of Lin's fire and no glow, at no time
        foreach (var a in Playground.Actions(job))
        {
            if (a.group == Playground.Group.Dummies) continue;
            string what = a.name; for (float t = 0; t < 8 && !a.can(); t += Time.deltaTime) yield return null; if (!a.can()) { log.WriteLine($"playground, {who}, {a.name}: cannot be pressed WRONG"); continue; }
            star.Leave(1); star.Cleanse(); star.Renew(); for (at = Time.time; Time.time < at + 1;) yield return null;
            blows = shots = hurt = heavy = broke = 0; healed = moved = high = 0; lay = stunned = burnt = weaker = opened = fell = allyFell = false; bool turned = false; int stops = Foe.Interrupts, answers = star.Answers, blocks = Hero.Wards, dodges = Hero.Dodges, flights = Hero.Flights, sent = Hero.Deflects, casts = Hero.Calls, thirds = Hero.Thirds, havens = Hero.Havens, vows = Hero.Vows, pushes = Hero.Pulses, back = Hero.Returns, graces = Hero.Graces, domes = Hero.Blocks;
            var stood = star.transform.position; a.run(); at = Time.time; float least = star.Health; int full = 0; for (; Time.time < at + 25 && Playground.Busy;) { var gone = star.transform.position - stood; high = Mathf.Max(high, gone.y); gone.y = 0; moved = Mathf.Max(moved, gone.magnitude); turned |= star.Against is Ranked { Raised: > 0 }; lay |= star.Downed; stunned |= star.Dizzy; burnt |= star.BurnTime > 0; weaker |= star.AttackStacks < 0; opened |= star.DefenseStacks < 0; full = Mathf.Max(full, star.Stacks); fell |= !star.Alive; allyFell |= Hero.Team.Count > 1 && !Hero.Team[1].Alive; least = Mathf.Min(least, star.Health); glows |= plain && (star.Ember > 0 || star.GetComponent<Flames>()); yield return null; }
            float took = Time.time - at; bool again = false; for (float t = 0; t < 1.5f; t += Time.deltaTime) { again |= Playground.Busy; yield return null; }          // once is once
            answers = star.Answers - answers; blocks = Hero.Wards - blocks; dodges = Hero.Dodges - dodges; flights = Hero.Flights - flights; sent = Hero.Deflects - sent; casts = Hero.Calls - casts; thirds = Hero.Thirds - thirds; havens = Hero.Havens - havens; vows = Hero.Vows - vows; pushes = Hero.Pulses - pushes; back = Hero.Returns - back; graces = Hero.Graces - graces; domes = Hero.Blocks - domes;
            bool good = what switch
            {
                "Rising Flame" => blows >= 9 && full == Hero.Most, "Walk" or "Run" or "Dash" => moved > .3f, "Idle" or "Victory" => blows == 0 && hurt == 0, "Down" => lay && stunned && !star.Downed, "Get up" => lay && !star.Downed, "Only block" => blocks == 1 && answers == 0, "Block a shot" => blocks == 1 && sent == 0 && hurt == 0, "Only evade" => dodges == 1 && answers == 0, "Fire Dome" => domes == 1 && hurt == 0 && healed > 10, "Ember Step" => blocks == 1 && dodges == 1 && answers == 2 && blows >= 2, "Dragon Flame" => casts == 1 && blows >= 1,
                "Attack 1" or "Attack 2" => blows is 2 or 3 && flights == 0, "Flying knee" => flights == 1 && blows == 1, "Block and counter" => blocks == 1 && answers == 1 && blows >= 1, "Evade and counter" => dodges == 1 && answers == 1 && blows >= 1, "Evade a shot" => dodges == 1 && answers == 0 && hurt == 0, "Deflect a shot" => sent == 1 && hurt == 0, "Dome breaks" => broke == 1,
                "Third Remedy" => thirds == 1 && shots == 2, "Herb Screen" => havens == 1 && hurt >= 1, "Last Draught" => vows == 2 && pushes == 2 * Celeste.Pulses, "Wake-Up Draught" => back == 1 && allyFell && Hero.Team[1].Alive, "Spare Tonic" => thirds == 1 && shots == 2 && Hero.Team.TrueForAll(h => !h.Alive || h.AttackStacks + h.SpeedStacks + h.DefenseStacks >= 1),
                "Bottle shot" => shots == 1, "Shove" => blows == 1 && shots == 0, "Heal an ally" => graces == 1, "Cleanse" => havens == 1 && burnt && weaker && opened && star.BurnTime <= 0 && star.AttackStacks >= 0 && star.DefenseStacks >= 0,
                "Light hit" => hurt == 1, "Heavy hit" => heavy == 1, "Crushing blow" => star.Health < star.maxHealth * .5f && lay, "Interrupt" => Foe.Interrupts > stops && star.Health > star.maxHealth * .9f, "Shot" => hurt == 1, "Push" or "Pull" => moved is > .4f and < 1.3f && !lay && !stunned, "Throw" => moved > 1 && lay && !stunned, "Launch" => high > .25f && !lay && !stunned, "Slam" => lay && moved < .3f && !stunned, "Stun" => stunned, "Burn" => burnt, "Attack down" => weaker && !opened, "Defense down" => opened && !weaker && hurt == 1, "Lightning" => hurt == 1, "Low health" => star.Health < star.maxHealth * .4f, "Defeated" => fell && vows == 0, "Threat" => turned, _ => false,
            };
            log.WriteLine($"playground, {who}, {a.name}: {took:0.0} s, {blows} blows ({shots} of light), {hurt} against her, {healed:0} healed, least health {least / star.maxHealth:0%} {Say(good && took < 24 && !again)}");
            yield return Over(log, who, a);
        }
        if (plain) log.WriteLine($"playground, {who}: no fire on hands, feet or steps and no glow {Say(!glows && !star.GetComponent<Flames>())}");
        // A dummy that is stunned when the button is tapped: it has to wait and do it then, not forget it.
        if (plain) foreach (string name in new[] { "Shot", "Light hit" })
        {
            var a = Playground.Actions(job).Find(x => x.name == name); for (float t = 0; t < 8 && !a.can(); t += Time.deltaTime) yield return null; for (at = Time.time; Time.time < at + 1;) yield return null;
            bool dazed = false; hurt = 0; a.run(); at = Time.time; for (; Time.time < at + 25 && Playground.Busy;) { if (Time.time < at + 2.5f) foreach (var f in Fighter.All) if (f is Foe { Alive: true }) { f.Fresh().Stagger(Vector3.zero, 1); dazed |= f.Stunned; } yield return null; }          // stunned again as soon as it is over: about four seconds
            log.WriteLine($"playground, {who}, {name} from a stunned dummy: {hurt} against her {Say(dazed && hurt == 1)}");
        }
        {
            var acts = Playground.Actions(job); var moves = acts.FindAll(a => a.group == Playground.Group.Moves);
            yield return Another(log, who, moves[0], moves[1], acts.Find(a => a.name == "Three"), acts.Find(a => a.name == "One"));
        }
        int met = 0;
        // The dummies: how many, that they never fall, and that they fight when told to.
        foreach (var a in Playground.Actions(job)) if (a.group == Playground.Group.Dummies)
        {
            for (float t = 0; t < 8 && !a.can(); t += Time.deltaTime) yield return null; if (a.name == "Fight back") { star.Leave(1); hurt = 0; met = star.Meets + Hero.Dodges + Hero.Blocks; } int had = Foe.Left; a.run(); yield return null; int want = a.name switch { "One" or "Captain" or "Kiln Brute" => 1, "Three" => 3, "Eight" => 8, "Stand still" or "Fight back" => had, _ => Foe.Fars ? Foe.WatchAll : Foe.WatchFew }; bool ok = a.on() && Foe.Left == want;
            if (a.name == "Fight back") { Playground.Alone = true; blows = 0; for (at = Time.time; Time.time < at + 20;) yield return null; ok &= star.Meets + Hero.Dodges + Hero.Blocks + hurt > met && (plain ? blows == 0 : blows > 5) && Foe.Left == want; }          // the plain model only takes the blows
            log.WriteLine($"playground, {who}, dummies \"{a.name}\": {Foe.Left} stand {Say(ok)}{(a.name == "Fight back" ? $", alone she lands {blows} blows in 20 s, {hurt} against her" : "")}");
        }
        for (float t = 0; t < 8 && !star.Alive; t += Time.deltaTime) yield return null; foreach (var a in Playground.Actions(job)) if (a.name is "One" or "Stand still") a.run(); Playground.Alone = false; Hero.DomeEnded -= ended; star.Got -= Got; Fighter.Landed = landed;
    }
}
