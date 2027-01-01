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
    public static readonly Color Event = Texts.Event, Number = Texts.Gold, Stun = Texts.Dazed, Burn = Texts.Fire, Heal = Texts.Life, Quiet = Hex(0x9EA3AE), Plain = Hex(0xD5D8DE), Strong = Hex(0xF7FAFF);
    static Color Hex(int c) => new((c >> 16 & 255) / 255f, (c >> 8 & 255) / 255f, (c & 255) / 255f);

    /// <summary>One explained word. sign: a name out of the sheet of signs (Hud), or "star".</summary>
    public class Entry { public string id, name, sign, text; public Color color; }
    static Entry E(string id, string name, string sign, Color color, string text) => new() { id = id, name = name, sign = sign, color = color, text = text };

    public static readonly Entry[] All =
    {
        // what happens to a body
        E("crush", "Crushing blow", "skull", Event, "A slow attack that ignores [block:block] and [evade:evade]. Any [ultimate:ultimate] that hits the enemy will [interrupt:interrupt] it."),
        E("interrupt", "Interrupt", "hunt", Number, "Stop a [crush:crushing blow]. The enemy gets [stun:stun] and [defdown:defense down]."),
        E("stun", "Stun", "star", Stun, "Unable to act."),
        E("mini", "Mini stun", "hammer", Stun, "A very short stop that cuts off the current action."),
        E("push", "Push back", "pace", Event, "Move back without falling."),
        E("down", "Knockdown", "hammer", Event, "Fall to the ground and be unable to act until back up. Giants stay standing."),
        E("pull", "Drag", "again", Event, "Move by force to one point."),
        E("cc", "Crowd control", "star", Stun, "Any of these: [push:push back], [down:knockdown], [pull:drag], launch, [stun:stun] and [mini:mini stun]."),
        E("burn", "Burn", "burn", Burn, "Take damage every second for each burn level. Every [n:@burnstep] [stacks:stacks] turn into 1 level. A new burn restarts the time of the stacks, not of the levels. Each hero's burn counts separately."),
        E("bleed", "Bleed", "fangs", Texts.Wound, "Take damage every second for each stack. A new stack restarts the time of all stacks."),
        E("silence", "Silence", "lock", Event, "Unable to use the skill or the ultimate. Melee enemies also cannot throw."),
        E("defdown", "Defense down", "cracked", Event, "Take [n:@stackworth%] more damage from hits for each defense stack."),
        E("atkdown", "Attack down", "snapped", Event, "Deal [n:@stackworth%] less damage with hits for each attack stack."),
        E("cleanse", "Cleanse", "bless", Heal, "Remove [burn:burn], [bleed:bleed], [stun:stun], [silence:silence], [atkdown:attack down] and [defdown:defense down]."),
        E("chill", "Chill", "pace", Event, "Move slower for each chill stack: [n:-@chillslow%] movement speed. At [n:@chillmost] stacks, [freeze:freeze]. A new stack restarts the time of all."),
        E("freeze", "Freeze", "lock", Stun, "Trapped in ice under a [stun:stun]. It uses up all [chill:chill] stacks."),
        E("scorch", "Scorch", "cracked", Event, "Each one counts as [n:-1] [defdown:defense stack]. A new one restarts the time of all."),
        // what keeps damage away
        E("block", "Block", "guard", Event, "Stop a hit and take no damage."),
        E("barrier", "Barrier", "dome", Event, "A shield that takes damage until it runs out."),
        E("evade", "Evade", "vanish", Event, "Avoid a hit and take no damage."),
        E("deflect", "Deflect", "again", Event, "Send a shot back to the thrower."),
        E("parry", "Parry", "guard", Event, "Turn a blow aside with a blade, so that it does no damage."),
        E("hidden", "Invisible", "vanish", Event, "Enemies cannot choose her as their target."),
        E("safe", "Invulnerable", "wall", Event, "Cannot be damaged."),
        E("immune", "Immune", "lock", Event, "Cannot be affected by the named effect."),
        E("defup", "Defense up", "guard", Event, "Take [n:@stackworth%] less damage from hits for each defense stack."),
        // health
        E("heal", "Heal", "healer", Heal, "Restore lost health."),
        E("rejuv", "Rejuvenation", "healer", Heal, "[heal:Heal] [n:@rejuv] health/sec for each stack. Each stack runs out on its own, after [n:@rejuvtime s]. Up to [n:@rejuvmost] stacks on one hero."),
        E("regen", "Healing", "aura", Heal, "Restore health every second."),
        E("leech", "Life steal", "heart", Heal, "Restore health from the damage you deal."),
        E("revive", "Revive", "rebirth", Heal, "Return a fallen hero to the fight."),
        E("weak", "Lowest health", "health", Strong, "Whoever has the smallest percentage of health left."),
        // blows
        E("counter", "Counter", "fist", Event, "Strike back at an enemy."),
        E("crit", "Critical hit", "power", Number, "A hit with extra damage. [burn:Burn] and [bleed:bleed] are never critical."),
        E("point", "Weak point", "hunt", Number, "A hit here is always [crit:critical]."),
        E("spdup", "Attack speed up", "song", Number, "Attack [n:@stackworth%] faster for each attack speed stack."),
        E("atkup", "Attack up", "power", Number, "Deal [n:@stackworth%] more damage with hits for each attack stack."),
        E("speed", "Attack speed", "fangs", Strong, "How fast attacks follow each other."),
        E("stacks", "Stacks", "bless", Strong, "Copies of one effect that add up."),
        // where
        E("area", "Around the impact", "range", Strong, "Enemies {within [n:$m m] of|close to} the point of impact."),
        E("near", "Nearby", "lock", Strong, "Enemies {within [n:$m m] of|close to} the hero."),
        E("range", "Range", "reach", Strong, "How far the skill reaches."),
        // using skills
        E("mana", "Mana", "spark", Event, "Fills over time and with every hit. When full, the [ultimate:ultimate] is ready."),
        E("wait", "Waiting time", "again", Event, "Time until the skill can be used again."),
        E("ultimate", "Ultimate", "storm", Burn, "The strongest skill. It uses all [mana:mana] and makes the user [safe:invulnerable] while it runs."),
        E("passive", "Passive", "auto", Event, "Always active. It needs no button and no [mana:mana]."),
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
    /// <summary>The damage that a hero's level raises (Hero.Grown): the texts name what this player's hero does. In the playground everybody is level 1.</summary>
    static readonly string[] Grows = { "sweepdamage", "darkdamage", "nightdamage", "hauldamage", "sharddamage", "ringdamage", "crashdamage", "calldamage", "parrydamage", "veildamage", "huntdamage", "descentdamage", "raindamage", "starcoredamage", "stardamage", "shot", "domeblast", "fist", "slam", "slamouter", "punch", "point", "flame", "ripostedamage", "unbrokendamage", "drawdamage", "crossdamage", "drawndamage", "severdamage", "stab", "execute", "executecrit", "bleedhurts", "wavedamage", "knee", "blowleast", "blowmost" };
    static float Grown(Job job) => Playground.On ? 1 : Amounts.Grown(Mathf.Max(1, Progress.Level(job)), Progress.Stars(job));
    public static string Fact(string name, Kit k)
    {
        float v = name switch
        {
            // the class
            "evade" => k.evade * 100, "rest" => k.rest, "charge" => k.charge, "mend" => k.mend * k.healing * 100, "guard" => (1 - k.soak) * 100, "reach" => k.reach, "shot" => Mathf.Round(k.shot), "often" => k.often * 100, "times" => k.times,
            // the warrior
            "haste" => Rule("Faster") * 100, "most" => Hero.Most, "fresh" => Rule("Fresh"),
            "dometime" => Rule("DomeTime"), "barrier" => Rule("DomeStrength"), "domeblast" => Mathf.Round(Rule("DomeBlast") * k.might), "domeburn" => Rule("DomeBurn"), "domeblastwide" => Rule("DomeBlastWide"), "counterrest" => Rule("CounterRest"), "pointfar" => Rule("PointFar"), "domestun" => Stunned(Rule("DomeStun")), "domeheal" => Rule("HealRate"), "domeseconds" => Rule("HealTime"),
            "fist" => Mathf.Round(Blow("Great") * k.might), "fiststun" => Stunned(Rule("FistStun")),
            "leap" => Rule("Reach_"), "slam" => Mathf.Round(Blow("Core") * k.might), "slamouter" => Mathf.Round(Blow("Brim") * k.might), "core" => Rule("CoreWide"), "cyclone" => Rule("CycloneWide"), "slamstun" => Stunned(Rule("SlamStun")), "slamlevel" => Rule("SlamLevel"),
            "block" => k.block * 100, "punch" => Mathf.Round(Blow("Crescent") * k.might), "point" => Mathf.Round(Blow("Point") * k.might * k.times), "fistburn" => Rule("FistBurn"), "pointburn" => Rule("PointBurn"), "hitburn" => Rule("HitBurn"), "burnevery" => Rule("BurnEvery"), "blazestacks" => Hero.BlazeStacks, "blazewide" => Hero.BlazeWide, "frostwide" => Hero.FrostWide, "frostspread" => Hero.FrostSpread, "guardshell" => Hero.GuardShell * 100, "guardshelltime" => Hero.GuardShellTime, "blindstacks" => Hero.BlindStacks, "blindtime" => Hero.BlindTime,
            "burnstep" => Rule("BurnStep"), "burnlasts" => Rule("BurnLasts"), "flame" => k.flame * k.might,
            "emberfull" => Kit.EmberFull * 100, "embermight" => Kit.EmberAttack, "emberguard" => Kit.EmberDefense, "leech" => Kit.EmberLeech * 100,
            // the healer
            "rampartime" => Hero.RampartTime, "rampartmost" => Hero.RampartMost, "firewide" => Hero.FireWide, "firetaunt" => Hero.FireTaunt, "fireshell" => Hero.FireShell * 100, "firetime" => Hero.FireTime, "firestacks" => Hero.FireStacks, "captainshare" => Hero.CaptainShare * 100, "planttime" => Hero.PlantTime, "plantguard" => Hero.PlantGuard, "plantmight" => Hero.PlantMight, "plantshell" => Hero.PlantShell * 100, "plantguardmost" => Hero.PlantGuardMost, "plantshellmost" => Hero.PlantShellMost * 100, "plantrevive" => Hero.PlantRevive, "rejuv" => Celeste.Rejuv * k.healing, "rejuvtime" => Celeste.RejuvTime, "rejuvmost" => Celeste.RejuvMost, "tonicevery" => Celeste.TonicEvery, "tonictime" => Celeste.TonicTime, "tonicmost" => Celeste.TonicMost, "screenrejuv" => Celeste.ScreenRejuv, "brewtime" => Celeste.BrewTime, "brewrejuv" => Celeste.BrewRejuv, "thirdallies" => Celeste.ThirdAllies, "shelterallies" => Celeste.SanctuaryAllies, "teammend" => Celeste.TeamMend * k.healing * 100, "screenguard" => Celeste.ScreenStacks, "screentime" => Celeste.ScreenTime, "third" => Celeste.Third * k.healing * 100, "thirdshell" => Celeste.ThirdShell * 100, "thirdshelltime" => Celeste.ThirdShellTime, "shelter" => Celeste.SanctuaryTime, "shelterguard" => Celeste.SanctuaryStacks, "shelterhurt" => Celeste.SanctuaryHurt * 100, "shelteridle" => Celeste.SanctuaryIdle, "shelterwide" => Celeste.SanctuaryWide, "shelterstun" => Stunned(Celeste.SanctuaryStun),
            "vowfirst" => Celeste.Lines[0] * 100, "vowsecond" => Celeste.Lines[1] * 100, "vowsafe" => Celeste.VowSafe, "vowwide" => Celeste.VowWide, "vowstun" => Stunned(Celeste.VowStun), "vowrest" => Celeste.VowRest, "vowpulses" => Celeste.Pulses,
            "back" => Celeste.Back * 100, "graceleast" => Celeste.MendLeast * k.healing * 100, "gracemost" => Celeste.MendMost * k.healing * 100, "gracefrom" => Celeste.MendFrom * 100, "light" => Celeste.BlessTime, "lightbarrier" => Celeste.LightBarrier * 100, "lightveil" => Celeste.LightBarrierTime, "weakencut" => Celeste.WeakenStacks, "weakentime" => Celeste.WeakenTime, "lightmend" => Celeste.BlessMend * k.healing * 100,
            // the help book
            "health" => k.health, "persec" => Mathf.Round(10 / k.interval) / 10, "blowleast" => Mathf.Round(7 * k.blow), "blowmost" => Mathf.Round(20 * k.blow), "bolt" => Weather.Reach, "held" => Defence.Held, "ministun" => Defence.Mini, "breath" => Fighter.Breath, "binds" => Ranked.Binds, "loses" => Ranked.Loses, "giantevery" => Amounts.GiantEvery, "secondfight" => Hud.Numbered(1), "giantfirst" => Amounts.GiantFirst, "giantgems" => Amounts.GiantGems, "giantbooks" => Amounts.GiantBooks, "roundcoins" => Amounts.RoundCoins, "gain" => Amounts.Gain * 100, "stargain" => Amounts.StarGain * 100, "seeks" => Stats.Of(Job.Warrior).search, "search" => Stats.Of(k.job).search, "threat" => Stats.Of(k.job).threat, "mostraised" => Ranked.MostRaised, "guards" => Ranked.Guards, "nearer" => Ranked.Nearer, "angle" => k.angle, "classblock" => Stats.Of(k.job).block * 100, "classevade" => Stats.Of(k.job).dodge * 100, "lingers" => Ranked.Lingers, "sure" => Ranked.Sure,
            "lookstays" => CamDrag.Stays, "stackslast" => Hero.StacksLast, "stackworth" => Fighter.StackWorth, "atkmost" => Fighter.AttackMost, "atkleast" => -Fighter.AttackLeast, "defmost" => Fighter.DefenseMost, "defleast" => -Fighter.DefenseLeast, "walkmed" => Pace.WalkMedium, "walkfast" => Pace.WalkFast, "runlow" => Pace.RunLow, "runmed" => Pace.RunMedium, "runfast" => Pace.RunFast, "dash" => Pace.Dash, "lindefense" => Stopped(Kit.Of(Job.Warrior).defense), "foedefense" => Stopped(Stats.MedDefense), "knee" => Mathf.Round(Blow("Flying") * Kit.Of(Job.Warrior).might),
            // the crushing blow
            "crushevery" => Foe.CrushEvery, "crushwind" => Foe.CrushWind, "crushwide" => Foe.CrushWide, "crushpart" => Foe.CrushPart * 100, "crushgiant" => Foe.CrushGiant * 100, "crushmore" => Foe.CrushStacks, "crushopen" => Foe.CrushOpen, "crushmana" => Foe.CrushMana * 100,
            // the drafts
            "ripostedamage" => Mathf.Round(Blow("Riposte_") * k.might), "ripostestacks" => Hero.RiposteStacks, "ripostetime" => Hero.RiposteTime, "stancewide" => Hero.StanceWide, "stancetime" => Hero.StanceTime, "stanceparry" => Hero.StanceParry * 100, "resolvemost" => Hero.ResolveMost, "drawndamage" => Mathf.Round(Blow("Drawn_Cut") * k.blow), "drawnfar" => Hero.DrawnFar, "severfar" => Hero.SeverFar, "severdamage" => Mathf.Round(Blow("Sever_") * k.might), "severshell" => Hero.SeverShell * 100, "severshelltime" => Hero.SeverShellTime,
            // the second knight (HeroOath.cs)
            "knightmost" => Hero.KnightMost * 100, "knightlow" => Hero.KnightLow * 100, "knightrest" => Hero.KnightRest, "rimstacks" => Hero.RimStacks, "rimtime" => Hero.RimTime, "standmost" => Hero.StandMost, "standshell" => Hero.StandShell * 100, "standstacks" => Hero.StandStacks, "standtime" => Hero.StandTime, "standwide" => Hero.StandWide, "standtaunt" => Hero.StandTaunt, "oathlow" => Hero.OathLow * 100, "oathshell" => Hero.OathShell * 100, "oathtime" => Hero.OathTime, "oathrest" => Hero.OathRest,
            "unbrokendamage" => Mathf.Round(Blow("Unbroken_") * k.might), "unbrokenwide" => Hero.UnbrokenWide, "unbrokenstun" => Hero.UnbrokenStun, "unbrokentaunt" => Hero.UnbrokenTaunt, "unbrokenshell" => Hero.UnbrokenShell * 100, "unbrokenstacks" => Hero.UnbrokenStacks, "unbrokentime" => Hero.UnbrokenTime,
            // the second assassin (HeroGourd.cs)
            "measuretime" => Hero.MeasureTime, "measuremost" => Hero.MeasureMost, "drawdamage" => Mathf.Round(Blow("Draw_Cut") * k.might), "drawwide" => Hero.DrawWide, "drawsilence" => Hero.DrawSilence, "unseenmore" => Hero.UnseenMore * 100, "crosscuts" => Hero.CrossCuts, "crossdamage" => Mathf.Round(Blow("Cross_") * k.might), "crosswide" => Hero.CrossWide, "crossstagger" => Hero.CrossStagger,
            // the assassin
            "dodgeplus" => Hero.DodgePlus * 100, "preyrest" => Hero.PreyRest, "preymend" => Hero.PreyMend * 100, "wavedamage" => Mathf.Round(Blow("Wave_") * k.blow), "bleedevery" => Hero.BleedEvery, "bleedhit" => Hero.BleedHit, "bleeduses" => Hero.BleedUses, "edgeoften" => Hero.EdgeOften * 100, "edgegain" => Hero.EdgeGain * 100,
            "stab" => Mathf.Round(Blow("Stab") * k.might * k.times), "execute" => Mathf.Round(Blow("Execute") * k.might), "executecrit" => Mathf.Round(Blow("Execute") * k.might * k.times), "piercebleed" => Hero.PierceBleed, "fallbleed" => Hero.FallBleed, "piercefar" => Hero.PierceFar,
            "bleedhurts" => Fighter.BleedHurts, "bleedlasts" => Fighter.BleedLasts, "bleedmost" => Fighter.BleedMost, "silencelasts" => Fighter.SilenceLasts, "breaklasts" => Fighter.BreakLasts, "breakcut" => Fighter.BreakStacks,
            // the mage (HeroNight.cs)
            "studyedge" => Fighter.StudyEdge * 100, "sweepdamage" => Mathf.Round(k.shot * Hero.SweepPart), "fallwide" => Hero.StarWide_, "nighthit" => Hero.NightHit, "nightlasts" => Fighter.NightLasts, "nightmost" => Fighter.NightMost_, "darkfar" => Hero.DarkFar, "darkdraws" => Hero.DarkDraws, "darktime" => Hero.DarkTime, "darkwide" => Hero.DarkWide, "darkstars" => Hero.DarkStars, "darkdamage" => Mathf.Round(Blow("Dark_") * k.might), "peacewide" => Hero.PeaceWide, "peaceafter" => Hero.PeaceAfter, "peacestacks" => Hero.PeaceStacks, "nightadds" => Hero.NightAdds, "nightwide" => Hero.NightWide, "nightdamage" => Mathf.Round(Blow("Nightfall_") * k.might), "darkburn" => Hero.DarkBurn,
            "sharp" => Rule("Sharp"), "sharptimes" => Rule("SharpTimes"), "fans" => Rule("Fans"), "fan" => Rule("Fan"),
            "songtime" => Rule("SongTime"), "songhaste" => (Rule("SongHaste") - 1) * 100, "blesstime" => Rule("BlessTime"), "blesshaste" => (Rule("BlessHaste") - 1) * 100, "blessmight" => Rule("BlessStacks"),
            // Evamor (HeroTwins.cs, HeroForms.cs)
            "bondpart" => Hero.BondPart * 100, "bondleech" => Hero.BondLeech * 100, "bondshare" => Hero.BondShare * 100, "markevery" => Hero.MarkEvery, "markstacks" => Hero.MarkStacks, "marktime" => Hero.MarkTime, "slipfar" => Hero.SlipFar, "sliphaste" => Hero.SlipHaste * 100, "sliptime" => Hero.SlipTime, "slipstacks" => Hero.SlipStacks, "sliprest" => Hero.SlipRest, "callfar" => Hero.CallFar, "calldamage" => Mathf.Round(Blow("CallBlow") * k.might), "callwide" => Hero.CallWide, "callstun" => Hero.CallStun,
            "openmost" => Hero.OpenMost, "opentime" => Hero.OpenTime, "quellmost" => Hero.QuellMost, "quelltime" => Hero.QuellTime, "sweepstacks" => Hero.SweepStacks, "sweeptime" => Hero.SweepTime, "parry" => Hero.ParryChance * 100, "parrystun" => Hero.ParryStun, "parrystacks" => Hero.ParryStacks, "parrytime" => Hero.ParryTime, "parrydamage" => Mathf.Round(Blow("Behind_") * k.might * k.times), "veilhold" => Hero.VeilHold, "veilvolleys" => Hero.VeilVolleys, "veilwide" => Hero.VeilWide, "veiltime" => Hero.VeilTime, "veilslow" => Hero.VeilSlow * 100, "veildamage" => Mathf.Round(Blow("Volley_") * k.might),
            "trailbleed" => Hero.TrailBleed, "maulbleed" => Hero.MaulBleed, "trailleech" => Hero.TrailLeech * 100, "smokeevade" => Hero.SmokeEvade * 100, "smokerise" => Hero.SmokeRise * 100, "smokemost" => Hero.SmokeMost * 100, "smokebleed" => Hero.SmokeBleed, "huntper" => Hero.HuntPer, "huntdamage" => Mathf.Round(Blow("Rend_") * k.might), "huntbleed" => Hero.HuntBleed, "huntmost" => Hero.HuntMost, "howlbleed" => Hero.HowlBleed, "howlwide" => Hero.HowlWide, "howlstacks" => Hero.HowlStacks, "howltime" => Hero.HowlTime, "howlleech" => Hero.HowlLeech * 100,
            "descentdamage" => Mathf.Round(Blow("Descent_") * k.might), "descentstun" => Hero.DescentStun, "descentwide" => Hero.DescentWide, "spearfor" => Hero.SpearFor, "rainvolleys" => Hero.RainVolleys, "raindamage" => Mathf.Round(Blow("Rain_") * k.might), "bowfor" => Hero.BowFor, "guardblock" => Hero.GuardBlock * 100, "guardfar" => Hero.GuardFar, "bashstun" => Hero.BashStun, "guardwide" => Hero.GuardWide, "guardtaunt" => Hero.GuardTaunt, "guardevery" => Hero.GuardEvery, "farstacks" => Hero.FarStacks, "farevery" => Hero.FarEvery, "wingstime" => Hero.WingsTime, "starfar" => Hero.StarFar, "starcore" => Hero.StarCore, "starcoredamage" => Mathf.Round(Blow("StarCore_") * k.might), "starwide" => Hero.StarWide, "stardamage" => Mathf.Round(Blow("StarRim_") * k.might), "starstun" => Hero.StarStun, "rallywide" => Hero.RallyWide, "rallytauntwide" => Hero.RallyTauntWide, "rallystacks" => Hero.RallyStacks, "rallybarrier" => Hero.RallyBarrier * 100, "rallytime" => Hero.RallyTime, "rallytaunt" => Hero.RallyTaunt, "steadystacks" => Hero.SteadyStacks, "steadytime" => Hero.SteadyTime, "aimfar" => Hero.AimFar, "aimmore" => Hero.AimMore * 100,
            // the second warrior (HeroFrost.cs, Chill.cs)
            "frosthit" => Hero.FrostHit, "chilllasts" => Fighter.ChillLasts, "chillslow" => Fighter.ChillSlow * 100, "chillmost" => Fighter.ChillMost, "haulfar" => Hero.HaulFar, "haulmost" => Hero.HaulMost, "hauldamage" => Mathf.Round(Blow("Hook_") * k.might), "haulchill" => Hero.HaulChill, "brittle" => Hero.BrittleStacks, "brittletime" => Hero.BrittleTime, "iceshell" => Hero.IceShell * 100, "iceshelltime" => Hero.IceShellTime, "sharddamage" => Mathf.Round(Blow("Shard_") * k.might), "shardchill" => Hero.ShardChill, "shardwide" => Hero.ShardWide, "ringturns" => Hero.RingTurns, "ringdamage" => Mathf.Round(Blow("Whirl_") * k.might), "ringchill" => Hero.RingChill, "ringwide" => Hero.RingWide, "crashdamage" => Mathf.Round(Blow("Crash_") * k.might),
            _ => float.NaN,
        };
        if (Array.IndexOf(Grows, name) >= 0) { float grown = Grown(name == "knee" ? Job.Warrior : k.job); v = name is "flame" or "bleedhurts" ? Mathf.Round(v * grown * 10) / 10 : Mathf.Round(v * grown); }
        return float.IsNaN(v) ? null : v.ToString("0.##", CultureInfo.InvariantCulture);
    }

    /// <summary>A constant that Hero keeps for itself. link.xml keeps the fields in the build for the phone. NaN if it is no longer called so: the text then shows a question mark and the check says WRONG.</summary>
    public static float Rule(string name)
    {
        var f = typeof(Hero).GetField(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic); return f != null && f.IsLiteral ? Convert.ToSingle(f.GetValue(null), CultureInfo.InvariantCulture) : float.NaN;
    }
    /// <summary>The damage of a blow that Hero keeps for itself, before anything makes it stronger.</summary>
    static float Blow(string name) => typeof(Hero).GetField(name, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(null) is Fighter.Strike s ? s.damage : float.NaN;
    /// <summary>The per cent of a hit that a defense number stops.</summary>
    static float Stopped(float defense) => Mathf.Round(defense / (defense + 100) * 100);
    /// <summary>So long a stun really lasts, see Fighter.Stagger.</summary>
    static float Stunned(float seconds) => Defence.Held;          // every stun lasts the same
}
