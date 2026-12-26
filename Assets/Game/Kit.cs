using UnityEngine;

/// <summary>The three main classes and their seven sub classes (owner, 26 December 2026).</summary>
public enum Role { Melee, Range, Support }
public enum Job { Warrior, Knight, Assassin, Mage, Ranger, Healer, Supporter }

/// <summary>One skill as the player reads it. text: short, one thought to a line, with marked words and numbers out of the rules, see Glossary.cs and Design/WORDS.md. art: number of its old picture in Assets/UI/skills.png, for heroes without drawings (see Kit.art); auto: it triggers by itself and cannot be touched, the screen shows it as a round medal instead of a card; afar: it cannot be used in close combat (Ranked.Close), then its text must say so. Every other skill can.</summary>
public class Skill { public string name, tag, text, icon; public int art; public bool auto, afar; }

/// <summary>Everything that makes a class. The owner's rule: every hero shows one skill with a short waiting time and one ultimate that costs mana, and has two passives; the plain attack does not count as a skill. Besides that every class has a passive of its own that fits how it fights (Own; Last Ember for the warrior, Gentle Flame for the healer). The page of the hero tells it.
/// The warrior (Lin) and the healer (Celeste, Design/celeste/CELESTE.md) are designed. The other five are drafts that are not in the game: wait for the owner's design.</summary>
public class Kit
{
    /// <summary>Critical blows of heroes and usual enemies: how often, and how many times the damage. A class may have its own: often, times.</summary>
    public const float Often = .10f, Times = 1.5f;
    public float often = Often, times = Times, flame = 2;          // flame: health a second that one level of her burn takes, before anything makes her stronger
    public enum Second { Dome, Slip, Leap, Sanctuary, Song }
    public Job job; public Role role; public string about;
    public float health = 100, might = 1, soak = 1, pace = 5.6f, interval = .85f, reach = 2.35f, evade, rest = 9, charge = 20, shot, mend;       // soak: part of the damage that comes through; charge: seconds until the ultimate is full; shot: damage of the plain attack of those who fight from afar; mend: part of the full health that comes back every second
    /// <summary>Passive of the warrior, Last Ember: so much more damage dealt and so much less taken once the health is down to the share EmberFull. Above that it grows evenly from nothing at full health.</summary>
    public const float EmberMight = .40f, EmberGuard = .40f, EmberFull = .20f;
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
        new() { job = Job.Warrior, role = Role.Melee, about = "Gets faster and stronger with every hit.", health = 130, soak = .85f, evade = .40f, rest = 7, second = Second.Dome, art = "lin", faces = 5, skills = new[] {
            S("Rising Flame", "Passive", "fist", "[on:Each hit that lands:] one [stacks:stack] of [n:+@haste%] [speed:attack speed] and [n:+@might%] damage. At most [n:@most], lost after [n:@fresh s] without a hit.\n[on:Every @burnevery hits:] [n:@hitburn] [burn:burn stack]."),
            S("Fire Dome", "Skill", "dome", "[on:When a hit would land:] a dome [block:blocks] all hits for up to [n:@dometime s]. Shots fly back.\n[push:Pushes away] enemies inside. [immune:Immune] to [push:push] and [knock:knock away].\n[counter:Counters] again and again.\nWhoever strikes it is [stun:stunned] for [n:@domestun s].\nAfterwards it [heal:heals] [n:@domeheal] health in [n:@domeseconds s]."),
            S("Ember Step", "Passive", "step", "[evade:Evades] [n:@evade%], [block:blocks] [n:@block%] of hits.\n[on:After a block:] [counter:counters] all in front, [n:@punch] damage, [n:@fistburn] [burn:burn stack].\n[on:After evading:] a hit at the [point:weak point], [n:@point] damage, [n:@pointburn] [burn:burn stacks]."),
            S("Dragon Flame", "Ultimate", "dragon", "Leaps up to [range:@leap m] to where most enemies stand.\nA cyclone [stun:stuns] and [pull:drags] enemies within [n:@cyclone m] to the impact.\n[area m=@area:Enemies around the impact] take [n:@slam] damage, are [knock:knocked away] and [stun:stunned] for [n:@slamstun s].\nThey get [n:@slamlevel] [burn:burn level]: [n:@flame] health a second for [n:@burnlasts s].") },
            Own = S("Last Ember", "Warrior passive", "burn", "[on:The lower her health:] up to [n:+@embermight%] damage, [n:@emberguard%] [less:less damage taken], [n:@leech%] [leech:life steal].\n[dim:Full strength at @emberfull% health.]") },
        new() { job = Job.Knight, role = Role.Melee, about = "Stands in front and takes the hits.", health = 210, might = .75f, soak = .55f, pace = 5, interval = 1.05f, evade = .08f, rest = 7, charge = 22, second = Second.Dome, skills = new[] {
            S("Guard Breaker", "Attack", "hammer", "Slow blows.\n[on:Each hit that lands:] [heal:heals] [n:@knightheal] health."),
            S("Fire Dome", "Skill", "dome", "[on:When a hit would land:] a dome [block:blocks] all hits for up to [n:@dometime s]. Shots fly back.\n[push:Pushes away] enemies inside.\nStands still, [immune:immune] to [push:push] and [knock:knock away].\nWhoever strikes it is [stun:stunned] for [n:@domestun s]."),
            S("Challenge", "Passive", "taunt", "Enemies like to attack the knight first.\nTakes [n:@guard%] [less:less damage]."),
            S("Dragon Wall", "Ultimate", "wall", "Strikes the floor.\n[area m=@wallarea:Enemies around the impact] take [n:@wallslam] damage and are [stun:stunned] for [n:@slamstun s].\nAll heroes take [n:@wallguard%] [less:less damage] for [n:@walltime s].") } },
        new() { job = Job.Assassin, role = Role.Melee, about = "Hunts the enemies in the back row.", health = 95, might = 1.05f, pace = 6.6f, interval = .62f, evade = .50f, rest = 8, charge = 18, often = .25f, times = 2, second = Second.Slip, skills = new[] {
            S("Twin Fangs", "Attack", "fangs", "Very fast blows. Looks for enemies in the back row first.\n[n:@often%] chance of a [crit:critical hit] with [n:@times] times the damage."),
            S("Vanish", "Skill", "vanish", "[on:When a hit would land:] [evade:evades] it for sure."),
            S("Ember Step", "Passive", "step", "[n:@evade%] chance to [evade:evade] a hit.\n[on:After evading:] [counter:counters] with a giant fire fist. [n:@fist] damage to every enemy in its way. [stun:Stuns] the attacker for [n:@fiststun s]."),
            S("Burning Hunt", "Ultimate", "hunt", "Jumps from enemy to enemy.\n[n:@strikes] strong strikes in a row.") } },
        new() { job = Job.Mage, role = Role.Range, about = "Burns whole groups from afar.", health = 80, might = 1.1f, pace = 4.8f, interval = 1.35f, reach = 7.2f, shot = 13, flame = 3, evade = .10f, rest = 13, charge = 22, second = Second.Dome, skills = new[] {
            S("Fireball", "Attack", "ball", "A slow ball of fire, [range:from afar].\n[n:@shot] damage to [area m=@ballwide:enemies around the impact]."),
            S("Fire Dome", "Skill", "dome", "[on:When a hit would land:] a dome [block:blocks] all hits for up to [n:@dometime s]. Shots fly back.\n[push:Pushes away] enemies inside.\nStands still, [immune:immune] to [push:push] and [knock:knock away].\nWhoever strikes it is [stun:stunned] for [n:@domestun s]."),
            S("Kindle", "Passive", "burn", "[on:Each fireball that lands:] its target gets [n:@ballstacks] [burn:burn stacks].\nA [burn:burn level] takes [n:@flame] health a second for [n:@burnlasts s]."),
            S("Rain of Fire", "Ultimate", "rain", "[n:@rainballs] fireballs fall on the enemies.\n[area m=@rainwide:Enemies around the impact] take damage and get [n:@rainstacks] [burn:burn stacks].") } },
        new() { job = Job.Ranger, role = Role.Range, about = "Quick shots, keeps a distance.", health = 85, might = .95f, pace = 5.8f, interval = .70f, reach = 7.4f, shot = 7, evade = .22f, rest = 5, charge = 19, second = Second.Leap, skills = new[] {
            S("Fire Arrows", "Attack", "arrow", "Quick arrows of fire, [range:from afar].\n[n:@shot] damage each."),
            S("Leap Back", "Skill", "leap", "[on:When an enemy comes too close:] leaps away. No hit lands during the leap."),
            S("Keen Eye", "Passive", "eye", "[on:One in @sharp arrows:] [n:@sharptimes] times the damage."),
            S("Arrow Storm", "Ultimate", "storm", "Shoots [n:@fans] times [n:@fan] arrows.\nThey fly through every enemy in their way.") } },
        new() { job = Job.Healer, role = Role.Support, about = "Heals and protects the team.", hero = "Celeste", health = 90, might = .55f, pace = 5, interval = 1.2f, reach = 7, shot = 9, mend = .01f, rest = Celeste.SanctuaryRest, charge = 26, second = Second.Sanctuary, art = "celeste", faces = 5, skills = new[] { Hers(0, "light"), Hers(1, "aura"), Hers(2, "guard"), Hers(3, "rebirth") }, Own = Hers(4, "heart") },
        new() { job = Job.Supporter, role = Role.Support, about = "Makes the whole team stronger.", health = 95, might = .65f, pace = 5.2f, interval = 1.05f, reach = 7, shot = 9, evade = .15f, rest = 9, charge = 24, second = Second.Song, skills = new[] {
            S("Spark", "Attack", "spark", "Throws a spark at an enemy, [range:from afar].\n[n:@shot] damage."),
            S("War Song", "Skill", "song", "[on:When an enemy is near:] all heroes get [n:+@songhaste%] [speed:attack speed] for [n:@songtime s]."),
            S("Inner Fire", "Passive", "inner", "The [mana:mana] of all heroes fills [n:@inner%] faster by itself."),
            S("Dragon Blessing", "Ultimate", "bless", "All heroes get [n:+@blesshaste%] [speed:attack speed] and [n:+@blessmight%] damage for [n:@blesstime s].") } },
    };

    public static Kit Of(Job j) => all[(int)j];
}
