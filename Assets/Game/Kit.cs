using UnityEngine;

/// <summary>The three main classes and their seven sub classes (owner, 26 December 2026).</summary>
public enum Role { Melee, Range, Support }
public enum Job { Warrior, Knight, Assassin, Mage, Ranger, Healer, Supporter }

/// <summary>One skill as the player reads it. art: number of its old picture in Assets/UI/skills.png, for heroes without drawings (see Kit.art); auto: it triggers by itself and cannot be touched, the screen shows it as a round medal instead of a card; afar: it cannot be used in close combat (Ranked.Close), then its text must say so. Every other skill can.</summary>
public class Skill { public string name, tag, text, icon; public int art; public bool auto, afar; }

/// <summary>Everything that makes a class. The owner's rule: every hero shows one skill with a short waiting time and one ultimate that costs mana, and has two passives; the plain attack does not count as a skill. Besides that every class has a passive of its own that fits how it fights (Own; Last Ember for the warrior, Gentle Flame for the healer). The page of the hero tells it.
/// Only the warrior is designed (Lin). The other six are drafts that are not in the game: wait for the owner's design.</summary>
public class Kit
{
    /// <summary>Critical blows of heroes and usual enemies: how often, and how many times the damage. A class may have its own: often, times.</summary>
    public const float Often = .10f, Times = 1.5f;
    public float often = Often, times = Times;
    public enum Second { Dome, Slip, Leap, Mend, Song }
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
    public Second second; public Skill[] skills;       // passive, skill, passive, ultimate
    public Skill Own;                                  // the passive of the class, null while it has none
    public Skill Active => skills[1]; public Skill Ultimate => skills[3]; public Skill First => skills[0]; public Skill Other => skills[2];
    public bool Far => role != Role.Melee;
    public string Name => job.ToString();

    static Skill S(string name, string tag, string icon, string text) => new() { name = name, tag = tag, icon = icon, text = text, art = icon switch { "dome" => 0, "dragon" => 1, "fist" => 2, _ => 3 }, auto = icon == "dome" };

    static readonly Kit[] all =
    {
        new() { job = Job.Warrior, role = Role.Melee, about = "Gets faster and stronger with every hit.", health = 130, soak = .85f, evade = .40f, rest = 7, second = Second.Dome, art = "lin", faces = 5, skills = new[] {
            S("Rising Flame", "Passive", "fist", "Every hit raises attack speed by 5% and damage by 4%, up to 12 times. Fades after 4 s without a hit."),
            S("Fire Dome", "7 s", "dome", "Rises by itself when a blow would hit. Stops it, stuns the attacker, throws shots back, then heals 20 health in 4 s."),
            S("Ember Step", "Passive", "step", "40% chance to step aside. After a step or a block she answers with a giant fist of fire."),
            S("Dragon Flame", "100 mana", "dragon", "Leaps up to 7 m, hangs in the air and dives with the fire dragon into the thickest crowd. Stuns and burns everybody around.") },
            Own = S("Last Ember", "Warrior passive", "warrior", $"Grows as health falls. At {EmberFull * 100:0}% health: {EmberMight * 100:0}% more damage, {EmberGuard * 100:0}% less taken, {EmberLeech * 100:0}% of the damage dealt comes back as health.") },
        new() { job = Job.Knight, role = Role.Melee, about = "Stands in front and takes the blows.", health = 210, might = .75f, soak = .55f, pace = 5, interval = 1.05f, evade = .08f, rest = 7, charge = 22, second = Second.Dome, skills = new[] {
            S("Guard Breaker", "Attack", "hammer", "Steady heavy blows. Each hit gives back 2 health."),
            S("Fire Dome", "7 s", "dome", "Rises when a blow would hit. Stops it, stuns the attacker and throws shots back."),
            S("Challenge", "Passive", "taunt", "Enemies go for the knight first. Takes 45% less damage."),
            S("Dragon Wall", "Ultimate", "wall", "Strikes the floor. Enemies nearby are stunned, all heroes take 60% less damage for 6 s.") } },
        new() { job = Job.Assassin, role = Role.Melee, about = "Hunts the weakest enemy.", health = 95, might = 1.05f, pace = 6.6f, interval = .62f, evade = .50f, rest = 8, charge = 18, often = .25f, times = 2, second = Second.Slip, skills = new[] {
            S("Twin Fangs", "Attack", "fangs", "Very fast blows at the enemy with the least health. 25% chance for double damage."),
            S("Vanish", "8 s", "vanish", "Slips away from a blow that would have hit."),
            S("Ember Step", "Passive", "step", "50% chance to step aside and answer with a giant fist of fire."),
            S("Burning Hunt", "Ultimate", "hunt", "Leaps from enemy to enemy, five strikes, each for heavy damage.") } },
        new() { job = Job.Mage, role = Role.Range, about = "Burns whole groups from afar.", health = 80, might = 1.1f, pace = 4.8f, interval = 1.35f, reach = 7.2f, shot = 13, evade = .10f, rest = 13, charge = 22, second = Second.Dome, skills = new[] {
            S("Fireball", "Attack", "ball", "A slow ball of fire that bursts and hits everybody close by."),
            S("Fire Dome", "13 s", "dome", "Rises when a blow would hit. Stops it and stuns the attacker."),
            S("Kindle", "Passive", "burn", "Every fireball sets its target on fire for 3 s."),
            S("Rain of Fire", "Ultimate", "rain", "Ten fireballs fall on the enemies. The floor breaks open where they land.") } },
        new() { job = Job.Ranger, role = Role.Range, about = "Quick shots, keeps a distance.", health = 85, might = .95f, pace = 5.8f, interval = .70f, reach = 7.4f, shot = 7, evade = .22f, rest = 5, charge = 19, second = Second.Leap, skills = new[] {
            S("Fire Arrows", "Attack", "arrow", "Quick arrows of fire from a long way off."),
            S("Leap Back", "5 s", "leap", "Leaps away when an enemy comes too close."),
            S("Keen Eye", "Passive", "eye", "Every third arrow deals double damage."),
            S("Arrow Storm", "Ultimate", "storm", "Three fans of seven arrows that fly through everybody.") } },
        new() { job = Job.Healer, role = Role.Support, about = "Keeps the team standing.", health = 90, might = .55f, pace = 5, interval = 1.2f, reach = 7, shot = 9, mend = .01f, evade = .12f, rest = 5, charge = 26, second = Second.Mend, skills = new[] {
            S("Warm Light", "Attack", "light", "A small ball of light at the nearest enemy."),
            S("Mending Flame", "5 s", "heart", "Heals the hero with the least health by 24."),
            S("Light Step", "Passive", "step", "12% chance to step aside from a blow."),
            S("Rebirth", "Ultimate", "rebirth", "Heals all heroes by 45% and brings fallen heroes back with 40% health.") },
            Own = S("Gentle Flame", "Healer passive", "heart", "Regains 1% of full health every second.") },
        new() { job = Job.Supporter, role = Role.Support, about = "Makes everybody else better.", health = 95, might = .65f, pace = 5.2f, interval = 1.05f, reach = 7, shot = 9, evade = .15f, rest = 9, charge = 24, second = Second.Song, skills = new[] {
            S("Spark", "Attack", "spark", "Throws a spark at the nearest enemy."),
            S("War Song", "9 s", "song", "All heroes attack 25% faster for 5 s."),
            S("Inner Fire", "Passive", "inner", "The ultimates of all heroes fill 20% faster."),
            S("Dragon Blessing", "Ultimate", "bless", "For 8 s all heroes attack 40% faster and deal 30% more damage.") } },
    };

    public static Kit Of(Job j) => all[(int)j];
}
