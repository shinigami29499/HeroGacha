#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch): presses every button of the demo playground for every designed hero, and looks whether what it says has happened, whether she waits between them, whether no dummy falls, and whether the fight goes on where it was.</summary>
public static class PlayCheck
{
    static string Say(bool ok) => ok ? "ok" : "WRONG"; static readonly Job[] Heroes = { Job.Warrior, Job.Healer };
    // What happened since the button was pressed.
    static int blows, shots, hurt, heavy, broke; static bool lay, stunned, burnt, poisoned, fell, allyFell; static float healed, moved, high;

    public static IEnumerator Run(StringWriter log)
    {
        int round = Arena.Round, best = Arena.Best; float speed = Fx.Speed; int rate = Time.captureFramerate; Time.captureFramerate = 60;          // the same steps alone and in a long list of parts, so its time limit fits both
        foreach (var who in Heroes) { Playground.Enter(who); for (int i = 0; i < 10; i++) yield return null; yield return One(log); }
        Playground.Leave(); for (int i = 0; i < 6; i++) yield return null; for (float t = 0; t < 3 && Arena.Round < Mathf.Max(1, round); t += Time.deltaTime) yield return null;          // the round counts up a moment after the new start
        log.WriteLine($"playground: back in round {Arena.Round} of {round}, best {Arena.Best} of {best}, team of {Hero.Team.Count} {Say(!Playground.On && Arena.Round == Mathf.Max(1, round) && Arena.Best == best && Hero.Team.Count == 5)}"); Fx.Speed = speed; Time.captureFramerate = rate;
    }

    /// <summary>A button that shows its action over and over: it has to come a second time by itself, and to end when the once of the same skill is pressed.</summary>
    static IEnumerator Over(StringWriter log, Job who, Playground.Act a)
    {
        var once = Playground.Actions(who).Find(x => x.name == a.name.Replace(", over and over", ", once")); for (float t = 0; t < 8 && !a.can(); t += Time.deltaTime) yield return null;
        int runs = 0; bool was = false; a.run(); for (float t = 0; t < 50 && runs < 2; t += Time.deltaTime) { if (Playground.Busy && !was) runs++; was = Playground.Busy; yield return null; }
        bool chosen = a.on(); once.run(); float quiet = 0; for (float t = 0; t < 60 && quiet < 3; t += Time.deltaTime) { quiet = Playground.Busy ? 0 : quiet + Time.deltaTime; yield return null; }
        log.WriteLine($"playground, {who}, {a.name}: came {runs} times, then ended {Say(runs >= 2 && chosen && quiet >= 3 && once.on())}");
    }

    /// <summary>The hero who is on the field now.</summary>
    public static IEnumerator One(StringWriter log)
    {
        var who = Playground.Who; var star = Hero.Team[0]; var landed = Fighter.Landed; var ended = (Action<Hero, float, bool>)((h, s, b) => { if (b) broke++; }); Hero.DomeEnded += ended;
        Fighter.Landed = (f, by, s) => { landed?.Invoke(f, by, s); if (f is Foe && by is Hero) { blows++; if (s.kind == Texts.Kind.Holy) shots++; } if (f == star) { hurt++; if (s.heavy) heavy++; } }; star.Got += Got; void Got(float much) { healed += much; }
        int before = blows = 0; float at = Time.time; for (; Time.time < at + 3;) yield return null; log.WriteLine($"playground, {who}: waits, {blows} blows in 3 s {Say(blows == 0 && !star.Drilling)}, dummies {Foe.Left} {Say(Foe.Left == 1)}, can be pressed {Say(Playground.Actions(who).TrueForAll(a => a.can() == a.Built))}"); before = 0;
        foreach (var a in Playground.Actions(who))
        {
            if (a.group == Playground.Group.Dummies) continue;
            if (!a.Built) { log.WriteLine($"playground, {who}, {a.name}: not built yet {Say(!a.can())}"); continue; }
            if (a.run == null) continue;          // it only opens its row
            if (a.name.EndsWith(", over and over")) { yield return Over(log, who, a); continue; }
            string what = a.name.Replace(", once", "").Replace(", from afar", ""); for (float t = 0; t < 8 && !a.can(); t += Time.deltaTime) yield return null; if (!a.can()) { log.WriteLine($"playground, {who}, {a.name}: cannot be pressed WRONG"); continue; }
            star.Leave(1); star.Cleanse(); star.Renew(); for (at = Time.time; Time.time < at + 1;) yield return null;
            blows = shots = hurt = heavy = broke = 0; healed = moved = high = 0; lay = stunned = burnt = poisoned = fell = allyFell = false; bool turned = false; int answers = star.Answers, blocks = Hero.Wards, dodges = Hero.Dodges, flights = Hero.Flights, sent = Hero.Deflects, casts = Hero.Calls, thirds = Hero.Thirds, havens = Hero.Havens, vows = Hero.Vows, back = Hero.Returns, graces = Hero.Graces, domes = Hero.Blocks;
            var stood = star.transform.position; a.run(); at = Time.time; float least = star.Health; for (; Time.time < at + 25 && Playground.Busy;) { var gone = star.transform.position - stood; high = Mathf.Max(high, gone.y); gone.y = 0; moved = Mathf.Max(moved, gone.magnitude); turned |= star.Against is Ranked { Raised: > 0 }; lay |= star.Downed; stunned |= star.Dizzy; burnt |= star.BurnTime > 0; poisoned |= star.Poisoned; fell |= !star.Alive; allyFell |= Hero.Team.Count > 1 && !Hero.Team[1].Alive; least = Mathf.Min(least, star.Health); yield return null; }
            float took = Time.time - at; answers = star.Answers - answers; blocks = Hero.Wards - blocks; dodges = Hero.Dodges - dodges; flights = Hero.Flights - flights; sent = Hero.Deflects - sent; casts = Hero.Calls - casts; thirds = Hero.Thirds - thirds; havens = Hero.Havens - havens; vows = Hero.Vows - vows; back = Hero.Returns - back; graces = Hero.Graces - graces; domes = Hero.Blocks - domes;
            bool good = what switch
            {
                "Rising Flame" => blows >= 9 && star.Stacks >= 9, "Walk" or "Run" or "Dash" => moved > .3f, "Idle" or "Victory" => blows == 0 && hurt == 0, "Down" => lay && stunned && !star.Downed, "Get up" => lay && !star.Downed, "Only block" => blocks == 1 && answers == 0, "Block a shot" => blocks == 1 && sent == 0 && hurt == 0, "Only evade" => dodges == 1 && answers == 0, "Fire Dome" => domes == 1 && hurt == 0 && healed > 10, "Ember Step" => blocks == 1 && dodges == 1 && answers == 2 && blows >= 2, "Dragon Flame" => casts == 1 && blows >= 1,
                "Attack 1" or "Attack 2" => blows is 2 or 3 && flights == 0, "Flying knee" => flights == 1 && blows == 1, "Block and counter" => blocks == 1 && answers == 1 && blows >= 1, "Evade and counter" => dodges == 1 && answers == 1 && blows >= 1, "Evade a shot" => dodges == 1 && answers == 0 && hurt == 0, "Deflect a shot" => sent == 1 && hurt == 0, "Dome breaks" => broke == 1,
                "Third Light" => thirds == 1 && shots == 2, "Sanctuary" => havens == 1 && hurt >= 1, "Unbroken Vow" => vows == 2, "Return to Light" => back == 1 && allyFell && Hero.Team[1].Alive, "Gentle Flame" => shots == 1 && healed > 3,
                "Holy shot" => shots == 1, "Staff push" => blows == 1 && shots == 0, "Heal an ally" => graces == 1, "Cleanse" => havens == 1 && burnt && poisoned && star.BurnTime <= 0 && !star.Poisoned,
                "Light hit" => hurt == 1, "Heavy hit" => heavy == 1, "Shot" => hurt == 1, "Push" or "Pull" => moved is > .4f and < 1.3f && !lay && !stunned, "Throw" => moved > 1 && lay && !stunned, "Launch" => high > .25f && !lay && !stunned, "Slam" => lay && moved < .3f && !stunned, "Stun" => stunned, "Burn" => burnt, "Poison" => poisoned, "Lightning" => hurt == 1, "Low health" => star.Health < star.maxHealth * .4f, "Defeated" => fell, "Threat" => turned, _ => false,
            };
            log.WriteLine($"playground, {who}, {a.name}: {took:0.0} s, {blows} blows ({shots} of light), {hurt} against her, {healed:0} healed, least health {least / star.maxHealth:0%} {Say(good && took < 24)}");
        }
        int met = 0;
        // The dummies: how many, that they never fall, and that they fight when told to.
        foreach (var a in Playground.Actions(who)) if (a.group == Playground.Group.Dummies)
        {
            for (float t = 0; t < 8 && !a.can(); t += Time.deltaTime) yield return null; if (a.name == "Fight back") { star.Leave(1); hurt = 0; met = star.Meets + Hero.Dodges + Hero.Blocks; } a.run(); yield return null; int want = a.name switch { "One" => 1, "Three" => 3, _ => 8 }; bool ok = a.on() && Foe.Left == want;
            if (a.name == "Fight back") { Playground.Alone = true; blows = 0; for (at = Time.time; Time.time < at + 20;) yield return null; ok &= star.Meets + Hero.Dodges + Hero.Blocks + hurt > met && blows > 5 && Foe.Left == 8; }
            log.WriteLine($"playground, {who}, dummies \"{a.name}\": {Foe.Left} stand {Say(ok)}{(a.name == "Fight back" ? $", alone she lands {blows} blows in 20 s, {hurt} against her" : "")}");
        }
        for (float t = 0; t < 8 && !star.Alive; t += Time.deltaTime) yield return null; foreach (var a in Playground.Actions(who)) if (a.name is "One" or "Stand still") a.run(); Playground.Alone = false; Hero.DomeEnded -= ended; star.Got -= Got; Fighter.Landed = landed;
    }
}
#endif
