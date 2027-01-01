using UnityEngine;

/// <summary>The three main classes and their seven sub classes (owner, 26 December 2026).</summary>
public enum Role { Melee, Range, Support }
/// <summary>Who a hero is: the key the saved file, the team and the pages know her by. The first seven stand for the first hero of the class of that name (Warrior is Lin) and for the class itself; whoever comes later into a class that has a hero gets a key of her own here, and her kit says which class it is (Kit.Class, Hero.Class). So: job asks "is it Lin?", Class asks "is it a warrior?". The names are written into the saved file: never rename one, never change the order, new ones at the end.</summary>
public enum Job { Warrior, Knight, Assassin, Mage, Ranger, Healer, Supporter, Frost, Guard, Wanderer, Priest, Captain }
/// <summary>How far a class fights: hand to hand, med range or long range. An assassin takes long range before med range.</summary>
public enum Band { Close, Med, Long }

/// <summary>The base stats (owner, 28 December 2026, Design/STATS.md): one row for each class, and every hero of a class reads its row. No hero has numbers of its own here; skills keep theirs.
/// health. defense: a number n stops n / (n + 100) of a hit, not of burn or bleed. attack: damage a second of the plain attack, as a part of the middle one. dodge and block: chance for each hit. pierce: part of the other one's defense number that does not count. healing: what its heals are multiplied with.</summary>
public readonly struct Stats
{
    public const float LowHealth = 90, MedHealth = 120, HighHealth = 215;
    public const float VeryLowDefense = 0, LowDefense = 100f / 9, MedDefense = 25, HighDefense = 700f / 13;          // they stop 0, 10, 20 and 35 %
    public const float LowAttack = .8f, MedAttack = 1, HighAttack = 1.2f, VeryHighAttack = 1.4f;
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
    public static Stats Of(Job job) => rows[(int)Kit.Of(job).Class];
    /// <summary>The part of a hit that comes through this defense, against somebody who pierces that part of it.</summary>
    public static float Passes(float defense, float pierce) => 100 / (100 + defense * (1 - pierce));
}

/// <summary>One skill as the player reads it. text: short, one thought to a line, with marked words and numbers out of the rules, see Glossary.cs and Design/WORDS.md. art: number of its old picture in Assets/UI/skills.png, for heroes without drawings (see Kit.art); auto: it triggers by itself and cannot be touched, the screen shows it as a round medal instead of a card; afar: it cannot be used in close combat (Ranked.Close), then its text must say so. Every other skill can.</summary>
public class Skill { public string name, tag, text, icon; public int art; public bool auto, afar; }

/// <summary>Everything that makes a class. The owner's rule: every hero shows one skill with a short waiting time and one ultimate that costs mana, and has two passives; the plain attack does not count as a skill. Besides that every class has a passive of its own that fits how it fights (Own; Last Ember for the warrior, Gentle Flame for the healer). The page of the hero tells it.
/// The warrior (Lin), the healer (Celeste, Design/celeste/CELESTE.md) and the assassin (Lielle, Design/LIELLE.md; offered to the player with her own body: Amounts.Lielle) are designed. Evamor takes the place of the supporter with kits of her own. The other four are drafts that are not in the game: wait for the owner's design.</summary>
public class Kit
{
    /// <summary>Critical blows of heroes and usual enemies: how often, and how many times the damage. A class may have its own: often, times.</summary>
    public const float Often = .15f, Times = 2;          // owner, 28 December 2026: "Critchance base set to 15% critdame base set to +100% currnet damage"
    public float often = Often, times = Times, flame = 2;          // flame: health a second that one level of her burn takes, before anything makes her stronger
    public enum Second { Dome, Pierce, Leap, Sanctuary, Song, Spirit, Chains, Stance, Star, Rampart, Gourd, Herbs, Banner }
    public Job job; public Role role; public string about;
    /// <summary>The class. It is the key itself, except for a hero who came into a class that had one already: she names it in into.</summary>
    public Job Class => into ?? job; public Job? into;
    public float might = 1, pace = 5.6f, interval = .85f, rest = 9, charge = 46, impact, mend;       // might: strength of the class's own skills, not of its plain attack; charge: seconds until the ultimate is full; impact: so hard a plain shot counts against a defence, this many / 9 usual blows; mend: part of the full health that comes back every second, before the healing of the class
    // The base stats of the class, out of its row (Stats).
    public Stats Stat => Stats.Of(Class);
    public float health => (life > 0 ? life : Stat.health) * Amounts.HeroLife; public float life, strike = 1, more, far;          // of one body of Evamor: its own health; its plain attack times this; block on top of the class; metres its attack reaches
    public float defense => Stat.defense; public float pierce => Stat.pierce; public float healing => Stat.healing; public float attack => Stat.attack * strike;
    /// <summary>The part of a hit that comes through the defense of the class.</summary>
    public float soak => Stats.Passes(defense, 0);
    /// <summary>The front angle of the block of this class. A passive that widens it adds here; none does today.</summary>
    public float angle => Stat.angle;
    /// <summary>Chance to evade and to block a hit: what every hero of the class has, and for the warrior Ember Step on top (owner: "lin add more on top").</summary>
    public float evade => Stat.dodge + (job == Job.Warrior ? StepEvade : second == Second.Pierce ? Hero.DodgePlus : 0); public float block => Stat.block + more + (job == Job.Warrior ? StepBlock : 0);
    public const float StepEvade = .15f, StepBlock = .05f;
    public float reach => far > 0 ? far : Stat.Range;
    /// <summary>The plain attack, so that damage a second follows the attack of the class whatever its pace: what the blows of the chain are multiplied with, and the damage of one shot.</summary>
    public float blow => attack * interval / Stats.MiddlePace; public float shot => Far ? Stats.MiddleBlow * blow : 0;
    /// <summary>Passive of the warrior, Last Ember: so many stacks of attack and of defense once the health is down to the share EmberFull. Above that it grows evenly from nothing at full health.</summary>
    public const float EmberFull = .20f; public const int EmberAttack = 4, EmberDefense = 4;
    /// <summary>The same passive: this part of the damage dealt comes back as health once it is fully awake, less above that.</summary>
    public const float EmberLeech = .20f;
    /// <summary>How far the passive of the class is awake at this share of the health: 0 to 1, always 0 for the other classes.</summary>
    public float Ember(float life) => Class == Job.Warrior ? Mathf.Clamp01((1 - life) / (1 - EmberFull)) : 0;
    /// <summary>The drawn pictures of the hero: the folder in Assets/UI/Resources/Cards and how many different portraits it has. No folder: her portrait is Lin's and the skills keep their old pictures. How the drawings are cut stands in Tools/cards.py.</summary>
    public string art; public int faces = 1;
    /// <summary>The name of the hero who fights in this class.</summary>
    public string hero = "Lin";
    public Second second; public Skill[] skills;       // passive, skill, passive, ultimate; Eva and Mor as sisters have no skill with a waiting time, so only three
    public Skill Own;                         // the passive of the class, null while it has none; for the two sisters in its place Shared Breath (owner, 29 December 2026)
    public Skill Active => skills.Length > 3 ? skills[1] : null; public Skill Ultimate => skills[^1]; /// <summary>She has a skill with a waiting time. Only the two sisters have none.</summary>
    public bool Cools => Active != null;
    public Skill First => skills[0]; public Skill Other => skills[^2];
    public bool Far => role != Role.Melee;
    public string Name => second == Second.Spirit ? "Twinsoul" : Class.ToString();          // the class as the player reads it

    static Skill S(string name, string tag, string icon, string text) => new() { name = name, tag = tag, icon = icon, text = text, art = icon switch { "dome" => 0, "dragon" => 1, "fist" => 2, _ => 3 }, auto = icon is "dome" };
    static Skill Hers(int i, string icon) { var t = Celeste.Texts[i]; return S(t.name, t.tag, icon, t.text); }
    static Skill Priest(int i, string icon) { var t = Celeste.PriestTexts[i]; return S(t.name, t.tag, icon, t.text); }

    // Evamor (HeroTwins.cs, HeroForms.cs): one kit for each body and form. The names and texts are the UI writer's (Design/EVAMOR2_WORDS.md). As sisters everything she can be told to do is an ultimate; each true form has one ultimate and one skill with a waiting time (owner, 29 December 2026).
    static readonly Skill breath = S("Shared Breath", "Passive", "heart", "[on:When one sister is hit:] the other takes [n:@bondpart%] of it too.\n[dim:This cannot bring her down.]\nBoth have [n:@bondleech%] [leech:life steal].\n[on:On heal or life steal:] the other gets [n:@bondshare%] of it too.\n[on:When one sister falls:] the other takes her true form, with full health.\n[on:On revive:] both are sisters again."), descent = S("Descent", "Passive", "light", "[on:On taking this shape:] rise high and slam down: [n:@descentdamage damage] to enemies [area m=@descentwide:around her]. [push:Push back] and [stun:stun] for [n:@descentstun s].\n[on:After @spearfor s:] change to the bow. Dash behind your team, [hidden:invisible] and [safe:invulnerable], and rain [n:@rainvolleys] volleys of [n:@raindamage damage] on the largest group.\n[on:After @bowfor s:] back to the spear."), wings = S("Under Her Wings", "Ultimate", "wall", "[on:All heroes:] [safe:invulnerable] for [n:@wingstime s]."), rally = S("At Your Side", "Skill", "guard", "Dash to the hero in combat with the [weak:lowest health].\n[on:All heroes within @rallywide m:] [n:+@rallystacks] [defup:defense stacks] and a [barrier:barrier] of [n:@rallybarrier%] of their health for [n:@rallytime s].\n[on:Then:] enemies [area m=@rallytauntwide:around her] fight only her for [n:@rallytaunt s]."), star = S("Falling Star", "Skill", "storm", "A spear of light falls on a place up to [range:@starfar m] away.\n[on:Within @starcore m:] [n:@starcoredamage damage].\n[on:Up to @starwide m:] [n:@stardamage damage].\n[on:Both:] [push:Push back] and [stun:stun] for [n:@starstun s].");
    static readonly Skill[]
        eva = { S("Follow My Arrow", "Attack", "arrow", "[on:On hit:] [n:-1] [atkdown:attack stack] on the enemy for [n:@quelltime s], up to [n:@quellmost]. Each hit renews them all.\n[on:After every @markevery shots:] the next one marks.\n[on:The marked enemy:] [n:-@markstacks] [defdown:defense stacks] for [n:@marktime s].\n[on:Mor:] break free of every state and dash to it."), S("Slip Away", "Passive", "leap", "[on:When an enemy reaches her:] dash to the safest place within [n:@slipfar m], [hidden:invisible] and [safe:invulnerable].\nThen [n:+@sliphaste%] [speed:attack speed] for [n:@sliptime s].\n[on:While this dash is ready:] [n:+@slipstacks] [atkup:attack stacks].\n[dim:Once every @sliprest s.]"), S("Black Veil", "Ultimate", "vanish", "Mor dashes to the enemy with the most others around it and holds it for [n:@veilhold s].\nEva is [safe:invulnerable] while she shoots [n:@veilvolleys] volleys there.\n[on:First volley:] black smoke [area m=@veilwide:around it] for [n:@veiltime s]. Enemies in it move [n:@veilslow%] slower and cannot [evade:evade] or [block:block].\n[on:Each later volley:] [n:@veildamage damage] to all enemies in the smoke.") },
        mor = { S("Unseen Step", "Attack", "step", "[on:On hit:] [n:-1] [defdown:defense stack] on the enemy for [n:@opentime s], up to [n:@openmost]. Each hit renews them all.\n[on:While dashing:] [hidden:invisible] and [safe:invulnerable]."), S("Turned Blade", "Passive", "guard", "[n:@parry%] chance to [parry:parry] a blow by hand.\n[on:After a parry:] [stun:stun] the attacker for [n:@parrystun s]. It gets [n:-@parrystacks] [defdown:defense stacks] for [n:@parrytime s].\nDash behind it, [safe:invulnerable], for [n:@parrydamage damage] to a [point:weak point], and [down:knock it down]."), S("Call Her Down", "Ultimate", "rebirth", "Point at a place up to [range:@callfar m] away. Eva marks it with a dark arrow, takes the angel's shape, flies up and comes down there.\n[on:On landing:] [n:@calldamage damage] to enemies [area m=@callwide:around the mark]. [push:Push back] and [stun:stun] for [n:@callstun s].\nThen Eva is herself again.") },
        wolf = { S("Red Trail", "Attack", "fangs", "[on:On hit:] add [n:@trailbleed] [bleed:bleed stack].\n[on:On the third bite:] add [n:@maulbleed] more [bleed:bleed stacks].\n[on:Against a bleeding enemy:] [n:@trailleech%] [leech:life steal]."), S("Howl of Grief", "Skill", "burn", "[n:@howlbleed] [bleed:bleed stacks] to enemies [area m=@howlwide:around her]. They get [n:-@howlstacks] [atkdown:attack stacks] for [n:@howltime s].\n[on:All heroes:] [n:+@howlleech%] [leech:life steal] for [n:@howltime s]."), S("Made of Smoke", "Passive", "vanish", "[n:@smokeevade%] [evade:evade] chance, [n:+@smokerise%] for every second since her last evade, at most [n:@smokemost%].\n[on:After an evade:] turn to smoke, [safe:invulnerable], and take shape at the enemy with the [weak:lowest health]. [down:Knock it down] and add [n:@smokebleed] [bleed:bleed stacks]."), S("Moonless Night", "Ultimate", "hunt", "Appear behind each bleeding enemy and strike it once for every [n:@huntper] bleed stacks on it, at least once.\n[on:Each strike:] [n:@huntdamage damage] and [n:@huntbleed] [bleed:bleed stacks].\nUp to [n:@huntmost] strikes. [safe:Invulnerable] until the last one.\n[dim:Needs a bleeding enemy.]") },
        spear = { descent, rally, S("Guarding Light", "Attack", "taunt", "[n:+@guardblock%] [block:block] chance.\n[on:Enemy within @guardfar m, none in reach:] dash in behind the shield: [mini:mini stun]. Enemies [near m=@guardwide:nearby] fight only her for [n:@guardtaunt s].\n[on:After every @guardevery hits:] the next blow hits all enemies before her: [n:-@sweepstacks] [atkdown:attack stacks] for [n:@sweeptime s]."), wings },
        bow = { descent, star, S("Far Light", "Attack", "eye", "[n:+@farstacks] [atkup:attack stacks].\n[on:After every @farevery hits:] the next is an arrow of light through every enemy in its line, with a [mini:mini stun].\nEnemies cannot choose her as a target while another hero of the team stands."), wings };

    static readonly Kit[] all =
    {
        new() { job = Job.Warrior, strike = 1.1f, role = Role.Melee, about = "Attacks faster with every hit.", rest = 10, second = Second.Dome, art = "lin", faces = 5, skills = new[] {
            S("Rising Flame", "Attack", "fist", "[on:On hit:] [n:+@haste%] [speed:attack speed], up to [n:@most] times.\nEach one lasts its own [n:@fresh s].\n[on:Every @burnevery basic hits:] add [n:@hitburn] [burn:burn stack].\n[on:On the last blow of her attack:] [n:@blazestacks] [burn:burn stacks] to enemies [area m=@blazewide:around the target]."),
            S("Fire Dome", "Skill", "dome", "[on:Before a hit:] a dome with a [barrier:barrier] of [n:@barrier] for up to [n:@dometime s].\n[push:Push back] the enemies inside and melee attackers.\n[deflect:Deflect] shots.\n[on:On break:] [n:@domeblast damage] and [n:@domeburn] [burn:burn stacks] to [near m=@domeblastwide:nearby enemies].\n[on:When the dome ends:] [heal:heal] [n:@domeheal health/sec] for [n:@domeseconds s]."),
            S("Ember Step", "Passive", "step", "[n:@evade%] [evade:evade] and [n:@block%] [block:block] chance.\n[on:After a block:] [n:@punch damage] and [n:@fistburn] [burn:burn stack] to all enemies in front.\n[on:After an evade:] [n:@point damage] and [n:@pointburn] [burn:burn stacks] to a [point:weak point] within [n:@pointfar m].\n[dim:After a counter lands, the same one waits @counterrest s.]"),
            S("Dragon Flame", "Ultimate", "dragon", "Leap up to [range:@leap m] to the largest group of enemies.\n[on:On landing, within @core m:] [n:@slam damage] and [down:knock down].\n[on:Up to @cyclone m:] [n:@slamouter damage], [push:push back] and [down:knock down].\n[on:Both areas:] [stun:stun] for [n:@slamstun s] and add [n:@slamlevel] [burn:burn level]: [n:@flame damage/sec] for [n:@burnlasts s].") },
            Own = S("Last Ember", "Warrior passive", "burn", "[on:As her health drops:] up to [n:+@embermight] [atkup:attack stacks], [n:+@emberguard] [defup:defense stacks] and [n:+@leech%] [leech:life steal].\n[dim:Full strength at @emberfull% health.]") },
        // Amarante (Teams/confirmed/katana-tank.md). Not offered to the player before her body is there: Amounts.Amarante. The names and texts of her skills are Fight's drafts until the UI writer has written them.
        new() { job = Job.Knight, strike = 1.2f, role = Role.Melee, about = "Parries what the team cannot take, and cuts back.", hero = "Amarante", art = "amarante", pace = 5, interval = 1.05f, rest = Hero.StanceRest, charge = 50, second = Second.Stance, skills = new[] {
            S("Answer in Kind", "Passive", "guard", "Her [block:block] is a [parry:parry]: [n:@block%] chance from the front, also against shots.\n[on:After a parry of a blow by hand:] [n:@ripostedamage damage] to all enemies in front and [n:-@ripostestacks] [defdown:defense stacks] on them for [n:@ripostetime s]. [mini:Mini stun] the attacker."),
            S("Come Closer", "Skill", "taunt", "Enemies [area m=@stancewide:around her] fight only her for [n:@stancetime s].\n[on:During this time:] [n:+@stanceparry%] [parry:parry] chance."),
            S("Third Lesson", "Attack", "power", "[on:After every @resolvemost parries:] her next basic attack is a drawn cut: [n:@drawndamage damage] to all enemies up to [range:@drawnfar m] in front, and [down:knock down].\n[on:On the last blow of her attack, or the drawn cut:] a [barrier:barrier] of [n:@guardshell%] of her full health for [n:@guardshelltime s]."),
            S("Clean Cut", "Ultimate", "wall", "[n:@severdamage damage] to all enemies in a line up to [range:@severfar m], and [stun:stun] for [n:@held s].\n[on:All heroes:] a [barrier:barrier] of [n:@severshell%] of their full health for [n:@severshelltime s].") },
            Own = S("Unbowed", "Knight passive", "guard", "[on:As her health drops:] up to [n:-@knightmost%] damage taken.\n[dim:Full strength at @knightlow% health.]\n[on:On falling to @knightlow% health:] [cleanse:cleanse] herself.\n[dim:Once every @knightrest s.]") },
        new() { job = Job.Assassin, role = Role.Melee, about = "Slips behind an enemy, makes it bleed, then lowers its defense.", hero = "Lielle", art = Amounts.Lielle ? "lielle" : null, might = 1, pace = 6.6f, interval = .62f, rest = 5, charge = 35, often = Often + Hero.EdgeOften, times = Times, second = Second.Pierce, skills = new[] {
            S("Like Water", "Attack", "step", "[on:On the last blow of her attack:] [n:+@wavedamage damage] to the target.\n[on:Every @bleedevery basic hits:] add [n:@bleedhit] [bleed:bleed stack].\n[n:@evade%] [evade:evade] chance."),
            S("Silent Current", "Skill", "vanish", "Dash behind a target up to [n:@piercefar m] away and hit a [point:weak point]: [n:@stab damage].\n[on:On hit:] [silence:silence] for [n:@silencelasts s] and add [n:@piercebleed] [bleed:bleed stack].\n[on:During the dash:] [safe:invulnerable]."),
            S("Broken Trust", "Passive", "fangs", "[on:On a hit against @bleeduses or more bleed stacks:] use up all [bleed:bleed] for a [crit:critical hit], at least as strong as her strongest basic attack.\n[n:-@breakcut] [defdown:defense stacks] on the enemy for [n:@breaklasts s].\n[on:When an enemy falls to her or her bleed:] [heal:heal] [n:@preymend%] health, and her skill is ready [n:@preyrest s] sooner."),
            S("Parting Smile", "Ultimate", "hunt", "Leave the current fight and appear behind the enemy with the [weak:lowest health].\n[on:On hit:] [n:@execute damage] and [n:@fallbleed] [bleed:bleed stack].\n[on:Against a ranged enemy:] always a [crit:critical hit].") },
            Own = S("Gathering Tide", "Assassin passive", "power", "[n:@often%] chance of a [crit:critical hit].\n[on:On a hit that is not critical:] [n:+@edgegain%] critical damage for the next hits.\n[on:On a critical hit:] lose this bonus.") },
        // Solenne, high sorcerer of the red kingdom, fire spells (owner, 1 January 2027; Design/MAGE.md, HeroNight.cs). Offered to the player since her body has moves and a card: Amounts.Solenne. The names and texts of her skills are Fight's drafts until the UI writer has written them.
        new() { job = Job.Mage, role = Role.Range, about = "Lets fire fall on whole groups and makes them weaker for the team.", hero = "Solenne", art = "solenne", pace = 4.8f, interval = 1.35f, impact = 13, rest = Hero.DarkRest, charge = 50, second = Second.Star, skills = new[] {
            S("Meteor Fall", "Attack", "ball", "[on:In turn:] one fireball for [n:@shot damage], or three side by side for [n:@sweepdamage damage] each, on enemies [area m=@fallwide:around the impact], [range:from afar].\n[on:On hit:] add [n:@nighthit] [scorch:scorch] for [n:@nightlasts s], up to [n:@nightmost] on one enemy.\n[on:On hit against @nightmost scorch:] [n:-@blindstacks] [atkdown:attack stacks] for [n:@blindtime s]."),
            S("Sun Well", "Skill", "dome", "Open a small sun in the thickest group, up to [range:@darkfar m] away.\n[on:For @darktime s:] [pull:drag] enemies [area m=@darkdraws:around it] toward its middle.\n[on:Then it bursts:] [n:@darkdamage damage], [n:@darkstars] [scorch:scorch] and [n:@darkburn] [burn:burn stacks] to enemies [area m=@darkwide:in the middle].\n[dim:Does not drag giants.]"),
            S("Out of Reach", "Passive", "eye", "[on:While no enemy is within @peacewide m for @peaceafter s:] [n:+@peacestacks] [atkup:attack stacks]."),
            S("Crimson Dawn", "Ultimate", "storm", "[n:@nightadds] [scorch:scorch] to enemies [area m=@nightwide:in a wide circle].\n[on:Then their scorch bursts:] [n:@nightdamage damage] for each one, and it is used up.\n[safe:Invulnerable] until the end.") },
            Own = S("Deep Study", "Mage passive", "eye", "[n:+@studyedge%] damage.") },
        new() { job = Job.Ranger, role = Role.Range, about = "Quick shots, keeps a distance.", might = .95f, pace = 5.8f, interval = .70f, impact = 7, rest = 5, charge = 44, second = Second.Leap, skills = new[] {
            S("Fire Arrows", "Attack", "arrow", "Fast attacks [range:from afar].\n[n:@shot damage]."),
            S("Leap Back", "Skill", "leap", "[on:Enemy close:] leap away. Cannot be hit during the leap."),
            S("Keen Eye", "Passive", "eye", "[on:Every @sharp arrows:] deal [n:@sharptimes] times the damage."),
            S("Arrow Storm", "Ultimate", "storm", "[n:@fans] times [n:@fan] arrows.\nPierce all enemies in the way.") } },
        new() { job = Job.Healer, into = Job.Supporter, far = Stats.LongRange, role = Role.Support, about = "Stays back and tends the team with bottled remedies.", hero = "Tansy", might = .55f, pace = 5, interval = 1.2f, impact = 9, rest = Celeste.SanctuaryRest, charge = 56, second = Second.Herbs, art = "tansy", faces = 5, skills = new[] { Hers(0, "light"), Hers(1, "aura"), Hers(2, "guard"), Hers(3, "rebirth") }, Own = Hers(4, "heart") },
        // Evamor as the pages show her: one hero, for now with the skills of Eva. In the fight each of the two has a kit of her own, see below.
        new() { job = Job.Supporter, role = Role.Support, about = "Two sisters who fight as one.", hero = "Evamor", art = Amounts.Evamor ? "evamor" : null, pace = 5.6f, interval = .70f, impact = 7, rest = 8, charge = 50, second = Second.Spirit, Own = breath, skills = eva },
        // The second warrior (Teams/confirmed/frost-warrior.md). Not offered to the player before her body is there: Amounts.Frost.
        // The names and texts are Fight's drafts until the UI writer has written them.
        new() { job = Job.Frost, strike = 2.2f, might = 1.6f, into = Job.Warrior, role = Role.Melee, about = "Drags enemies in with her chains and freezes them.", hero = "Isveig", art = "isveig", rest = Hero.HaulRest, second = Second.Chains, skills = new[] {
            S("Frostbite", "Attack", "fist", "[on:On a basic hit:] add [n:@frosthit] [chill:chill stack] for [n:@chilllasts s].\n[on:On the last blow of her attack:] [n:@frostspread] [chill:chill stack] to the target and every enemy [area m=@frostwide:around it].\n[on:At @chillmost stacks:] [freeze:freeze] the enemy for [n:@held s]."),
            S("Haul", "Skill", "hammer", "Throw both axes up to [range:@haulfar m] and hook [n:@haulmost] enemies, ranged ones first, then the farthest.\n[on:On hit:] [n:@hauldamage damage] and [n:@haulchill] [chill:chill stacks], and [pull:drag] them to her."),
            S("Shatter", "Passive", "guard", "[on:When an enemy freezes:] it gets [n:-@brittle] [defdown:defense stacks] for [n:@brittletime s].\n[on:Then, all heroes:] a [barrier:barrier] of [n:@iceshell%] of their full health for [n:@iceshelltime s].\n[on:When a chilled or frozen enemy falls to her:] [n:@sharddamage damage] and [n:@shardchill] [chill:chill stacks] to [near m=@shardwide:nearby enemies]."),
            S("Winter's Ring", "Ultimate", "storm", "Swing both axes on their chains [n:@ringturns] times.\n[on:Each time:] [n:@ringdamage damage] and [n:@ringchill] [chill:chill stack] to enemies [area m=@ringwide:around her], and [pull:drag] them closer.\n[on:Then:] both axes come down: [n:@crashdamage damage], and [freeze:freeze] them all.\n[safe:Invulnerable] until the end.") },
            Own = S("Last Ember", "Warrior passive", "burn", "[on:As her health drops:] up to [n:+@embermight] [atkup:attack stacks], [n:+@emberguard] [defup:defense stacks] and [n:+@leech%] [leech:life steal].\n[dim:Full strength at @emberfull% health.]") },
        // Reinhart, the second knight (Teams/confirmed/reinhart.md, HeroOath.cs). Names and texts: the UI writer's.
        new() { job = Job.Guard, strike = 1.2f, into = Job.Knight, role = Role.Melee, about = "Holds the line and covers whoever is about to fall.", hero = "Reinhart", art = "reinhart", pace = 5, interval = 1.05f, rest = Hero.StandRest, charge = 50, second = Second.Rampart, skills = new[] {
            S("Iron Rim", "Attack", "power", "[on:On the last blow of his attack:] [n:-@rimstacks] [atkdown:attack stacks] on the enemy for [n:@rimtime s]. [mini:Mini stun] it."),
            S("Stand Fast", "Skill", "taunt", "A [barrier:barrier] of [n:@standshell%] of his full health and [n:+@standstacks] [defup:defense stacks] for [n:@standtime s], to himself and the [n:@standmost] allies with the [weak:lowest health].\nEnemies [area m=@standwide:around him] fight only him for [n:@standtaunt s]."),
            S("Sworn Word", "Passive", "guard", "[on:When an ally falls below @oathlow% health:] a [barrier:barrier] of [n:@oathshell%] of his full health on them for [n:@oathtime s].\n[dim:Once every @oathrest s.]"),
            S("Unbroken Wall", "Ultimate", "wall", "[n:@unbrokendamage damage] to enemies [area m=@unbrokenwide:around him]. [push:Push back] and [stun:stun] for [n:@unbrokenstun s]. They fight only him for [n:@unbrokentaunt s].\n[on:All heroes:] a [barrier:barrier] of [n:@unbrokenshell%] of his full health and [n:+@unbrokenstacks] [defup:defense stacks] for [n:@unbrokentime s].") },
            Own = S("Unbowed", "Knight passive", "guard", "[on:As his health drops:] up to [n:-@knightmost%] damage taken.\n[dim:Full strength at @knightlow% health.]\n[on:On falling to @knightlow% health:] [cleanse:cleanse] himself.\n[dim:Once every @knightrest s.]\n[on:After a block of a blow by hand:] [n:@ripostedamage damage] to the attacker, and [mini:mini stun] them.") },
        // Suyin, the second assassin (Teams/confirmed/new-assassin.md, HeroGourd.cs). The names and texts of her skills are the UI writer's.
        new() { job = Job.Wanderer, strike = 1.8f, might = 1.5f, into = Job.Assassin, role = Role.Melee, about = "Walks in among the enemies and strikes hardest at those busy with others.", hero = "Suyin", art = "suyin", pace = 6.2f, interval = .74f, rest = Hero.DrawRest, charge = 40, often = Often + Hero.EdgeOften, times = Times, second = Second.Gourd, skills = new[] {
            S("Measured Cut", "Attack", "power", "[on:On the last blow of her attack:] [n:-1] [defdown:defense stack] on the enemy for [n:@measuretime s], up to [n:@measuremost]. Each hit renews them all."),
            S("Still Water Draw", "Skill", "hunt", "[n:@drawdamage damage] and [silence:silence] for [n:@drawsilence s] to enemies [area m=@drawwide:around her].\n[on:While drawing:] [safe:invulnerable]."),
            S("Unwatched Blade", "Passive", "eye", "[n:+@unseenmore%] damage against an enemy that is fighting another hero."),
            S("Three Crossings", "Ultimate", "vanish", "Appear in the thickest group and cross it [n:@crosscuts] times.\n[on:Each time:] [n:@crossdamage damage] to enemies [area m=@crosswide:around its middle].\n[on:On the last cut:] [stun:stun] for [n:@crossstagger s].\n[safe:Invulnerable] until the end.") },
            Own = S("Gathering Tide", "Assassin passive", "power", "[n:@often%] chance of a [crit:critical hit].\n[on:On a hit that is not critical:] [n:+@edgegain%] critical damage for the next hits.\n[on:On a critical hit:] lose this bonus.") },
        // Celestia (owner, 1 January 2027, Teams/confirmed/celestia-anselm-kits.md): the healer of the old kit, made better. Not offered before her body is accepted: Amounts.Celestia. Until then the fight borrows Tansy's body.
        new() { job = Job.Priest, into = Job.Healer, role = Role.Support, about = "Keeps the whole team standing with holy light, and calls the fallen back.", hero = "Celestia", might = .55f, pace = 5, interval = 1.2f, impact = 9, mend = .01f, rest = Celeste.SanctuaryRest, charge = 50, second = Second.Sanctuary, art = Amounts.Celestia ? "celestia" : null, skills = new[] { Priest(0, "light"), Priest(1, "aura"), Priest(2, "guard"), Priest(3, "rebirth") }, Own = Priest(4, "heart") },
        // Anselm, "The White Rampart" (owner, 1 January 2027, Teams/confirmed/celestia-anselm-kits.md): the third knight. Not offered before his body is accepted: Amounts.Anselm. Names and texts are Fight's drafts until the UI writer has written them.
        new() { job = Job.Captain, strike = 1f, into = Job.Knight, life = Hero.CaptainLife, more = Hero.CaptainBlock, role = Role.Melee, about = "Stands before the team and takes the blows meant for others.", hero = "Anselm", art = Amounts.Anselm ? "anselm" : null, pace = 5, interval = 1.05f, rest = Hero.FireRest, charge = 55, second = Second.Banner, skills = new[] {
            S("Rampart Thrust", "Attack", "power", "[on:On the last blow of his attack:] [n:+1] [defup:defense stack] on himself for [n:@rampartime s], up to [n:@rampartmost]."),
            S("Draw the Fire", "Skill", "taunt", "Enemies [area m=@firewide:around him] fight only him for [n:@firetaunt s].\n[on:Himself:] a [barrier:barrier] of [n:@fireshell%] of his full health and [n:+@firestacks] [defup:defense stacks] for [n:@firetime s]."),
            S("Company's Shield", "Passive", "guard", "[on:While he stands:] he takes [n:@captainshare%] of the damage every other hero would take, and all of what would hit Celestia.\n[on:When one ally is left beside him:] that ally takes no damage and he takes all of it, until he falls.\n[dim:He takes it after his own defense. It is no blow he can block.]"),
            S("Spear in the Ground", "Ultimate", "wall", "He plants his spear. [on:All heroes:] [n:+@plantguard] [defup:defense stacks] and [n:+@plantmight] [atkup:attack stack] for [n:@planttime s], and a [barrier:barrier] of [n:@plantshell%] of his full health.\n[on:Golden soldiers answer:] 3 the first time, 5 the second, 10 with a captain the third.\n[on:Every use after:] the buff is stronger (up to [n:@plantguardmost] defense stacks, [n:@plantshellmost%] barrier) and up to [n:@plantrevive] fallen soldiers rise, the highest rank first.") },
            Own = S("Unbowed", "Knight passive", "guard", "[on:As his health drops:] up to [n:-@knightmost%] damage taken.\n[dim:Full strength at @knightlow% health.]\n[on:On falling to @knightlow% health:] [cleanse:cleanse] himself.\n[dim:Once every @knightrest s.]") },
    };

    /// <summary>Evamor in the fight: one kit for each of the two sisters, and one for each true form.</summary>
    public static readonly Kit
        EvaPair = new() { job = Job.Ranger, role = Role.Range, hero = "Evamor", life = 75, pace = 5.6f, interval = .70f, impact = 7, charge = 50, second = Second.Spirit, Own = breath, skills = eva },
        MorPair = new() { job = Job.Assassin, role = Role.Melee, hero = "Evamor", life = 165, pace = 6.2f, interval = .85f, charge = 50, second = Second.Spirit, Own = breath, skills = mor },
        Wolf = new() { job = Job.Assassin, role = Role.Melee, hero = "Mor", life = 150, pace = 6.8f, interval = .70f, charge = 40, often = Often + Hero.EdgeOften, second = Second.Spirit, skills = wolf, rest = Hero.HowlRest, Own = S("Black Fang", "Assassin passive", "power", "[n:@often%] chance of a [crit:critical hit].\n[on:On a hit that is not critical:] [n:+@edgegain%] critical damage for the next hits.\n[on:On a critical hit:] lose this bonus.") },
        Spear = new() { job = Job.Knight, role = Role.Melee, hero = "Eva", life = 180, more = Hero.GuardBlock, pace = 5.4f, interval = 1.05f, charge = 45, second = Second.Spirit, skills = spear, rest = Hero.RallyRest, Own = S("Steady Shield", "Knight passive", "guard", "[on:After a block:] [n:+@steadystacks] [defup:defense stacks] for [n:@steadytime s].") },
        Bow = new() { job = Job.Ranger, role = Role.Range, hero = "Eva", life = 180, far = 8, pace = 5.6f, interval = .80f, impact = 7, charge = 45, second = Second.Spirit, skills = bow, rest = Hero.StarRest, Own = S("Long Aim", "Ranger passive", "eye", "[on:On a hit from farther than @aimfar m:] [n:+@aimmore%] damage.") };

    public static Kit Of(Job j) => all[(int)j];
}
