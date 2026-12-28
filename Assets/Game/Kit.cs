using UnityEngine;

/// <summary>The three main classes and their seven sub classes (owner, 26 December 2026).</summary>
public enum Role { Melee, Range, Support }
public enum Job { Warrior, Knight, Assassin, Mage, Ranger, Healer, Supporter }
/// <summary>How far a class fights: hand to hand, med range or long range. An assassin takes long range before med range.</summary>
public enum Band { Close, Med, Long }

/// <summary>The base stats (owner, 28 December 2026, Design/STATS.md): one row for each class, and every hero of a class reads its row. No hero has numbers of its own here; skills keep theirs.
/// health. defense: a number n stops n / (n + 100) of a hit, not of burn or poison. attack: damage a second of the plain attack, as a part of the middle one. dodge and block: chance for each hit. pierce: part of the other one's defense number that does not count. healing: what its heals are multiplied with.</summary>
public readonly struct Stats
{
    public const float LowHealth = 90, MedHealth = 120, HighHealth = 190;
    public const float VeryLowDefense = 0, LowDefense = 100f / 9, MedDefense = 25, HighDefense = 700f / 13;          // they stop 0, 10, 20 and 35 %
    public const float LowAttack = .7f, MedAttack = 1, HighAttack = 1.2f, VeryHighAttack = 1.45f;
    /// <summary>The middle attack, as Lin struck when the table came: five blows of 57 damage in all, one blow every .85 s. Her attack of three blows keeps that for each blow: 34.2 damage.</summary>
    public const float MiddleBlow = 57f / 5, MiddlePace = .85f;
    public const float MedRange = 5, LongRange = 8, HandReach = 2.35f;          // metres; med and long are the owner's
    public const float Healing = 1, HealingSpecial = 1.10f, Penetration = .10f;
    /// <summary>Part of the damage of a blocked hit that still gets through (owner: "block takes no damage").</summary>
    public static readonly float Blocked = 0;

    public readonly float health, defense, attack, dodge, block, pierce, healing; public readonly Band band;
    /// <summary>threat: the higher, the sooner an enemy chooses one of this class. search: metres inside which it chooses whom to fight (Targets.cs).</summary>
    public readonly float threat, search;
    /// <summary>Degrees of the front angle inside which the default block works, seen from where the body faces; 0: the class has none.</summary>
    public readonly float angle;
    /// <summary>Metres its attack reaches.</summary>
    public float Range => band switch { Band.Med => MedRange, Band.Long => LongRange, _ => HandReach };
    Stats(float health, float defense, float attack, float dodge, float block, float pierce, float healing, Band band, float threat, float search, float angle) { this.angle = angle; this.threat = threat; this.search = search; this.health = health; this.defense = defense; this.attack = attack; this.dodge = dodge; this.block = block; this.pierce = pierce; this.healing = healing; this.band = band; }

    static readonly Stats[] rows =          // in the order of Job
    {
        //   health      defense         attack          dodge  block  pierce       healing          range      threat search angle
        new(MedHealth,  HighDefense,    MedAttack,      .10f,  .10f,  0,           Healing,         Band.Close, 4000, 6, 150),          // warrior
        new(HighHealth, HighDefense,    LowAttack,      0,     .25f,  0,           Healing,         Band.Close, 8000, 6, 180),          // knight
        new(MedHealth,  MedDefense,     HighAttack,     .25f,  0,     0,           Healing,         Band.Close, 3000, 999, 0),          // assassin
        new(LowHealth,  VeryLowDefense, VeryHighAttack, 0,     0,     Penetration, Healing,         Band.Long, 1000, 11, 0),           // mage
        new(MedHealth,  LowDefense,     HighAttack,     0,     0,     0,           Healing,         Band.Med, 2000, 8, 0),            // ranger
        new(LowHealth,  VeryLowDefense, LowAttack,      0,     0,     0,           HealingSpecial,  Band.Long, 1000, 11, 0),           // healer
        new(MedHealth,  LowDefense,     LowAttack,      0,     0,     0,           Healing,         Band.Med, 2000, 8, 0),            // supporter
    };
    public static Stats Of(Job job) => rows[(int)job];
    /// <summary>The part of a hit that comes through this defense, against somebody who pierces that part of it.</summary>
    public static float Passes(float defense, float pierce) => 100 / (100 + defense * (1 - pierce));
}

/// <summary>One skill as the player reads it. text: short, one thought to a line, with marked words and numbers out of the rules, see Glossary.cs and Design/WORDS.md. art: number of its old picture in Assets/UI/skills.png, for heroes without drawings (see Kit.art); auto: it triggers by itself and cannot be touched, the screen shows it as a round medal instead of a card; afar: it cannot be used in close combat (Ranked.Close), then its text must say so. Every other skill can.</summary>
public class Skill { public string name, tag, text, icon; public int art; public bool auto, afar; }

/// <summary>Everything that makes a class. The owner's rule: every hero shows one skill with a short waiting time and one ultimate that costs mana, and has two passives; the plain attack does not count as a skill. Besides that every class has a passive of its own that fits how it fights (Own; Last Ember for the warrior, Gentle Flame for the healer). The page of the hero tells it.
/// The warrior (Lin), the healer (Celeste, Design/celeste/CELESTE.md) and the assassin (Lielle, Design/LIELLE.md; offered to the player with her own body: Amounts.Lielle) are designed. The other four are drafts that are not in the game: wait for the owner's design.</summary>
public class Kit
{
    /// <summary>Critical blows of heroes and usual enemies: how often, and how many times the damage. A class may have its own: often, times.</summary>
    public const float Often = .15f, Times = 2;          // owner, 28 December 2026: "Critchance base set to 15% critdame base set to +100% currnet damage"
    public float often = Often, times = Times, flame = 2;          // flame: health a second that one level of her burn takes, before anything makes her stronger
    public enum Second { Dome, Pierce, Leap, Sanctuary, Song, Spirit }
    public Job job; public Role role; public string about;
    public float might = 1, pace = 5.6f, interval = .85f, rest = 9, charge = 46, impact, mend;       // might: strength of the class's own skills, not of its plain attack; charge: seconds until the ultimate is full; impact: so hard a plain shot counts against a defence, this many / 9 usual blows; mend: part of the full health that comes back every second, before the healing of the class
    // The base stats of the class, out of its row (Stats).
    public Stats Stat => Stats.Of(job);
    public float health => Stat.health; public float defense => Stat.defense; public float pierce => Stat.pierce; public float healing => Stat.healing; public float attack => Stat.attack;
    /// <summary>The part of a hit that comes through the defense of the class.</summary>
    public float soak => Stats.Passes(defense, 0);
    /// <summary>The front angle of the block of this class. A passive that widens it adds here; none does today.</summary>
    public float angle => Stat.angle;
    /// <summary>Chance to evade and to block a hit: what every hero of the class has, and for the warrior Ember Step on top (owner: "lin add more on top").</summary>
    public float evade => Stat.dodge + (job == Job.Warrior ? StepEvade : job == Job.Assassin ? Hero.DodgePlus : 0); public float block => Stat.block + (job == Job.Warrior ? StepBlock : 0);
    public const float StepEvade = .15f, StepBlock = .05f;
    /// <summary>The full health: that of the class, or half of the supporter's for each of the two of Evamor while both stand.</summary>
    public float Whole => together ? Stats.Of(Job.Supporter).health / 2 : health; public bool together;
    public float reach => Stat.Range;
    /// <summary>The plain attack, so that damage a second follows the attack of the class whatever its pace: what the blows of the chain are multiplied with, and the damage of one shot.</summary>
    public float blow => attack * interval / Stats.MiddlePace; public float shot => Far ? Stats.MiddleBlow * blow : 0;
    /// <summary>Passive of the warrior, Last Ember: so many stacks of attack and of defense once the health is down to the share EmberFull. Above that it grows evenly from nothing at full health.</summary>
    public const float EmberFull = .20f; public const int EmberAttack = 40, EmberDefense = 40;
    /// <summary>The same passive: this part of the damage dealt comes back as health once it is fully awake, less above that.</summary>
    public const float EmberLeech = .20f;
    /// <summary>How far the passive of the class is awake at this share of the health: 0 to 1, always 0 for the other classes.</summary>
    public float Ember(float life) => job == Job.Warrior ? Mathf.Clamp01((1 - life) / (1 - EmberFull)) : 0;
    /// <summary>The drawn pictures of the hero: the folder in Assets/UI/Resources/Cards and how many different portraits it has. No folder: her portrait is Lin's and the skills keep their old pictures. How the drawings are cut stands in Tools/cards.py.</summary>
    public string art; public int faces = 1;
    /// <summary>The name of the hero who fights in this class.</summary>
    public string hero = "Lin";
    public Second second; public Skill[] skills;       // passive, skill, passive, ultimate
    public Skill Own;                                  // the passive of the class, null while it has none
    public Skill Active => skills[1]; public Skill Ultimate => skills[3]; public Skill First => skills[0]; public Skill Other => skills[2];
    public bool Far => role != Role.Melee;
    public string Name => job.ToString();

    static Skill S(string name, string tag, string icon, string text) => new() { name = name, tag = tag, icon = icon, text = text, art = icon switch { "dome" => 0, "dragon" => 1, "fist" => 2, _ => 3 }, auto = icon is "dome" };
    static Skill Hers(int i, string icon) { var t = Celeste.Texts[i]; return S(t.name, t.tag, icon, t.text); }

    static readonly Kit[] all =
    {
        new() { job = Job.Warrior, role = Role.Melee, about = "Gets faster and stronger with every hit.", rest = 10, second = Second.Dome, art = "lin", faces = 5, skills = new[] {
            S("Rising Flame", "Passive", "fist", "[on:On hit:] [n:+@might] [atkup:attack stacks] and [n:+@haste%] [speed:attack speed], up to [n:@most] times.\nAll are lost after [n:@fresh s] without a hit.\n[on:Every @burnevery basic hits:] add [n:@hitburn] [burn:burn stack]."),
            S("Fire Dome", "Skill", "dome", "[on:Before a hit:] a dome with a [barrier:barrier] of [n:@barrier] for up to [n:@dometime s].\n[push:Push back] the enemies inside and melee attackers.\n[deflect:Deflect] shots.\n[immune:Immune] to [cc:crowd control].\n[on:On break:] [n:@domeblast damage] and [n:@domeburn] [burn:burn stacks] to [near m=@domeblastwide:nearby enemies].\n[on:When the dome ends:] [heal:heal] [n:@domeheal health/sec] for [n:@domeseconds s]."),
            S("Ember Step", "Passive", "step", "[n:@evade%] [evade:evade] and [n:@block%] [block:block] chance.\n[on:After a block:] [n:@punch damage] and [n:@fistburn] [burn:burn stack] to all enemies in front.\n[on:After an evade:] [n:@point damage] and [n:@pointburn] [burn:burn stacks] to a [point:weak point] within [n:@pointfar m].\n[dim:After a counter lands, the same one waits @counterrest s.]"),
            S("Dragon Flame", "Ultimate", "dragon", "Leap up to [range:@leap m] to the largest group of enemies.\n[on:On landing, within @core m:] [n:@slam damage] and [down:knock down].\n[on:Up to @cyclone m:] [n:@slamouter damage], [push:push back] and [down:knock down].\n[on:Both areas:] [stun:stun] for [n:@slamstun s] and add [n:@slamlevel] [burn:burn level]: [n:@flame damage/sec] for [n:@burnlasts s].") },
            Own = S("Last Ember", "Warrior passive", "burn", "[on:As her health drops:] up to [n:+@embermight] [atkup:attack stacks], [n:+@emberguard] [defup:defense stacks] and [n:+@leech%] [leech:life steal].\n[dim:Full strength at @emberfull% health.]") },
        new() { job = Job.Knight, role = Role.Melee, about = "Stands in front and takes the hits.", might = .75f, pace = 5, interval = 1.05f, rest = 7, charge = 50, second = Second.Dome, skills = new[] {
            S("Guard Breaker", "Attack", "hammer", "Slow attacks.\n[on:On hit:] [heal:heal] [n:@knightheal health]."),
            S("Fire Dome", "Skill", "dome", "[on:Before hit:] dome for up to [n:@dometime s]. [block:Block] all hits, [deflect:deflect] shots.\n[push:Push back] enemies inside.\n[immune:Immune] to [push:push back], [down:knockdown], [stun:stun].\n[stun:Stun] melee attackers for [n:@domestun s]."),
            S("Challenge", "Passive", "taunt", "Enemies prefer to attack the knight.\nStops [n:@guard%] of every hit."),
            S("Dragon Wall", "Ultimate", "wall", "[n:@wallslam damage] to enemies [area m=@wallarea:around the impact]. [stun:Stun] for [n:@slamstun s].\n[on:All heroes:] [n:+@wallguard] [defup:defense stacks] for [n:@walltime s].") } },
        new() { job = Job.Assassin, role = Role.Melee, about = "Slips behind an enemy, makes it bleed, then lowers its defense.", hero = "Lielle", art = Amounts.Lielle ? "lielle" : null, might = 1, pace = 6.6f, interval = .62f, rest = 6, charge = 35, often = Often + Hero.EdgeOften, times = Times, second = Second.Pierce, skills = new[] {
            S("Like Water", "Passive", "step", "[n:@evade%] [evade:evade] chance.\n[on:After an evade:] [n:+@fleethaste%] [speed:attack speed] and [n:+@fleetpace%] movement speed for [n:@fleettime s].\n[on:Every @bleedevery basic hits:] add [n:@bleedhit] [bleed:bleed stack]."),
            S("Silent Current", "Skill", "vanish", "Dash behind a target up to [n:@piercefar m] away and hit a [point:weak point]: [n:@stab damage].\n[on:On hit:] [silence:silence] for [n:@silencelasts s] and add [n:@piercebleed] [bleed:bleed stack].\n[on:During the dash:] [safe:invulnerable]."),
            S("Broken Trust", "Passive", "fangs", "[on:On a hit against @bleeduses or more bleed stacks:] use up all [bleed:bleed] for a [crit:critical hit], at least as strong as her strongest basic attack.\n[n:-@breakcut] [defdown:defense stacks] on the enemy for [n:@breaklasts s].\n[on:When an enemy falls to her or her bleed:] [heal:heal] [n:@preymend%] health, and her skill is ready [n:@preyrest s] sooner."),
            S("Parting Smile", "Ultimate", "hunt", "Leave the current fight and appear behind the enemy with the [weak:lowest health].\n[on:On hit:] [n:@execute damage] and [n:@fallbleed] [bleed:bleed stack].\n[on:Against a ranged enemy:] always a [crit:critical hit].") },
            Own = S("Gathering Tide", "Assassin passive", "power", "[n:@often%] chance of a [crit:critical hit].\n[on:On a hit that is not critical:] [n:+@edgegain%] critical damage for the next hits.\n[on:On a critical hit:] lose this bonus.") },
        new() { job = Job.Mage, role = Role.Range, about = "Burns whole groups from afar.", might = 1.1f, pace = 4.8f, interval = 1.35f, impact = 13, flame = 3, rest = 13, charge = 50, second = Second.Dome, skills = new[] {
            S("Fireball", "Attack", "ball", "[n:@shot damage] to enemies [area m=@ballwide:around the impact], [range:from afar]."),
            S("Fire Dome", "Skill", "dome", "[on:Before hit:] dome for up to [n:@dometime s]. [block:Block] all hits, [deflect:deflect] shots.\n[push:Push back] enemies inside.\n[immune:Immune] to [push:push back], [down:knockdown], [stun:stun].\n[stun:Stun] melee attackers for [n:@domestun s]."),
            S("Kindle", "Passive", "burn", "[on:On hit:] [n:@ballstacks] [burn:burn stacks].\n[burn:Burn level]: [n:@flame damage/sec] for [n:@burnlasts s]."),
            S("Rain of Fire", "Ultimate", "rain", "[n:@rainballs] fireballs on the enemies.\n[on:Each:] damage and [n:@rainstacks] [burn:burn stacks] to enemies [area m=@rainwide:around the impact].") } },
        new() { job = Job.Ranger, role = Role.Range, about = "Quick shots, keeps a distance.", might = .95f, pace = 5.8f, interval = .70f, impact = 7, rest = 5, charge = 44, second = Second.Leap, skills = new[] {
            S("Fire Arrows", "Attack", "arrow", "Fast attacks [range:from afar].\n[n:@shot damage]."),
            S("Leap Back", "Skill", "leap", "[on:Enemy close:] leap away. Cannot be hit during the leap."),
            S("Keen Eye", "Passive", "eye", "[on:Every @sharp arrows:] deal [n:@sharptimes] times the damage."),
            S("Arrow Storm", "Ultimate", "storm", "[n:@fans] times [n:@fan] arrows.\nPierce all enemies in the way.") } },
        new() { job = Job.Healer, role = Role.Support, about = "Heals and protects the team.", hero = "Celestia", might = .55f, pace = 5, interval = 1.2f, impact = 9, mend = .02f, rest = Celeste.SanctuaryRest, charge = 56, second = Second.Sanctuary, art = "celeste", faces = 5, skills = new[] { Hers(0, "light"), Hers(1, "aura"), Hers(2, "guard"), Hers(3, "rebirth") }, Own = Hers(4, "heart") },
        new() { job = Job.Supporter, role = Role.Support, about = "Makes the whole team stronger.", might = .65f, pace = 5.2f, interval = 1.05f, impact = 9, rest = 9, charge = 55, second = Second.Song, skills = new[] {
            S("Spark", "Attack", "spark", "[n:@shot damage], [range:from afar]."),
            S("War Song", "Skill", "song", "[on:Enemy near:] [n:+@songhaste%] [speed:attack speed] for all heroes for [n:@songtime s]."),
            S("Inner Fire", "Passive", "inner", "Fill [mana:mana] of all heroes [n:@inner%] faster."),
            S("Dragon Blessing", "Ultimate", "bless", "[on:All heroes:] [n:+@blesshaste%] [speed:attack speed] and [n:+@blessmight] [atkup:attack stacks] for [n:@blesstime s].") } },
    };

    // Evamor (HeroTwins.cs): one kit for each of the two, together and alone. The names are the Story lead's, the texts the UI writer's.
    static readonly Skill[]
        pair = { S("In Her Shadow", "Passive", "guard", "[on:On a hit at one sister:] the other takes [n:@shadowpart%] of the damage, if the attacker is within her reach.\n[dim:Not under a stun. This part cannot bring her down.]"), S("Tipping Scale", "Skill", "bless", "[on:Eva has more health:] [n:+@scaleleast] to [n:+@scalemost] [defup:defense stacks] for all heroes for [n:@scaletime s].\n[on:Mor has more health:] the same in [atkup:attack stacks].\n[on:Nearly equal health:] [n:+@scaleboth] [atkup:attack stacks] and [n:+@scaleboth] [defup:defense stacks].\n[dim:Most at twice the other's health.]"), S("The Other Half", "Passive", "heart", "[on:When one sister falls:] the other fights on alone, Eva as a knight, Mor as a ranger.\n[on:At that moment:] [heal:heal] [n:@halfheal%] health, [push:push back] [near:nearby enemies] and be [safe:invulnerable] for [n:@halfsafe s].\n[on:On revive:] both fight together again."), S("Full Circle", "Ultimate", "rebirth", "Even out the health of the two sisters, then [heal:heal] each [n:@circleheal%] health.\n[on:All heroes:] [n:+@circlestacks] [atkup:attack stacks] and [n:+@circlestacks] [defup:defense stacks] for [n:@circletime s].") },
        mor = { S("In Her Shadow", "Passive", "guard", "[on:On a hit at one sister:] the other takes [n:@shadowpart%] of the damage, if the attacker is within her reach.\n[dim:Not under a stun. This part cannot bring her down.]"), S("Numbered Days", "Skill", "hunt", "Mark up to [n:@daysmost] enemies within [n:@daysfar m], those with the [weak:lowest health] first.\n[on:After @daystime s:] [n:@daysdamage damage] to each."), S("The Other Half", "Passive", "heart", "[on:When one sister falls:] the other fights on alone, Eva as a knight, Mor as a ranger.\n[on:At that moment:] [heal:heal] [n:@halfheal%] health, [push:push back] [near:nearby enemies] and be [safe:invulnerable] for [n:@halfsafe s].\n[on:On revive:] both fight together again."), S("Last Snow", "Ultimate", "storm", "[n:@snow damage] to enemies [area m=@snowwide:in a circle] where the most of them stand.\n[on:Against lower health:] more damage, up to [n:@snowmost].") },
        eva = { S("In Her Shadow", "Passive", "guard", "[on:On a hit at one sister:] the other takes [n:@shadowpart%] of the damage, if the attacker is within her reach.\n[dim:Not under a stun. This part cannot bring her down.]"), S("Come and Try", "Skill", "taunt", "All enemies within [n:@darewide m] fight only her for [n:@daretime s].\n[n:+@darestacks] [defup:defense stacks] for [n:@daretime s]."), S("The Other Half", "Passive", "heart", "[on:When one sister falls:] the other fights on alone, Eva as a knight, Mor as a ranger.\n[on:At that moment:] [heal:heal] [n:@halfheal%] health, [push:push back] [near:nearby enemies] and be [safe:invulnerable] for [n:@halfsafe s].\n[on:On revive:] both fight together again."), S("Sheltering Night", "Ultimate", "wall", "[n:@night damage] to enemies [area m=@nightwide:around her]. [down:Knock down] them.\n[on:All heroes:] a [barrier:barrier] of [n:@nightleast%] health, [n:+@nighteach%] for each enemy hit, up to [n:@nightmost%], for [n:@nighttime s].") };
    public static readonly Kit
        EvaPair = new() { job = Job.Knight, role = Role.Melee, hero = "Evamor", together = true, pace = 5.8f, interval = 1.05f, rest = 8, charge = 50, second = Second.Spirit, skills = pair },
        MorPair = new() { job = Job.Ranger, role = Role.Range, hero = "Evamor", together = true, pace = 5.6f, interval = .70f, impact = 7, rest = 8, charge = 50, second = Second.Spirit, skills = pair },
        Eva = new() { job = Job.Knight, role = Role.Melee, hero = "Eva", pace = 5.2f, interval = 1.05f, rest = 9, charge = 45, second = Second.Spirit, skills = eva },
        Mor = new() { job = Job.Ranger, role = Role.Range, hero = "Mor", pace = 5.8f, interval = .70f, impact = 7, rest = 8, charge = 45, second = Second.Spirit, skills = mor };

    public static Kit Of(Job j) => all[(int)j];
}
