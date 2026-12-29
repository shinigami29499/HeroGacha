using UnityEngine;

/// <summary>What is special about the fight that runs: the endless one, or one of the 102 chapters of ten worlds (Design/CHAPTERS.md, Design/story/WORLDS.md). Arena, Foe and Targets ask here; nothing else knows the chapter.</summary>
public static class Trial
{
    public class Rule
    {
        public float start;                       // so many rounds stronger than round 1 of the endless fight
        public float life = 1;                    // times the health of every enemy, so that a round does not drag
        public int crushFrom = 99;                // from this round on somebody strikes crushing blows
        public bool gentle;                       // a crushing blow never takes the last of a hero's health
        public bool ready;                        // the first hero begins with a full ultimate
        public bool plain;                        // only warriors
        public bool alone;                        // Lin fights by herself, whoever is in the player's team; the team stays as it is
        public bool ambush;                       // half of a round lies in wait and comes from behind the heroes
        public bool eldest;                       // the giant's crushing blow is wider and comes more often
        public int wave;                          // they come in groups of so many, the next one when only a few are left; 0: one after the other
        public float crowd = 1;                   // times the number of enemies
        public float might = 1;                   // times the damage of their blows
        public int through;                       // every third enemy walks past the heroes to the light behind them; this many there and the fight is lost; 0: nobody does
        public bool hunted;                       // all who are free go for one hero
        public bool eater;                        // the giant has swallowed a light for every crushing blow that nobody stopped, and grows with it
        public int watch;                         // this round opens with a squad of the Bright Guard (FoeWatch.cs); 0: none. The endless fight has its own beat (Arena)
        public int watchMany = 8;                 // how many the squad of that round has
        public bool guard;                        // every round is a squad of the Bright Guard and nothing else: no Gloam and no giant
        public int says;                          // the line "rule.N" that says what is new in this fight (screens.txt); 0: nothing is new
        public int named;                         // the giant has the name of the line "giant.N"; 0: none
        public bool watchGold;                    // the squad is of the golden kingdom
    }

    static readonly Rule Endless = new() { crushFrom = 3 }, Quiet = new();
    // Chapters 31 to 102 (worlds 4 to 10, Design/story/worlds/PLAN.md), a row for each world and a letter for each fight:
    // p plain, a from behind too, w waves, h all go for one hero, t a light behind the heroes, b the world's boss, g soldiers.
    // Nearly none of their enemies is built. Stand-ins: every beast, spirit and demon is the Gloam, every boss its giant, every soldier the silver Bright Guard.
    // Later chapters whose fight by its letter was far too easy or too hard in the simulator (the elements differ): their own start.
    static readonly (int chapter, float start)[] Tuned = { (34, 7), (36, 8.5f), (44, 17), (45, 8), (49, 17), (50, 8.5f), (56, 9) };
    static readonly string[] Later = { "ppgagpagbg", "wtagppppgb", "wpgwgpggbw", "wpawhppabp", "wgwhggggbg", "pawpapwhpb", "wptapbwwbpth" };
    // Heroes stop growing at level 30 (Amounts.Top), about chapter 30, so from here on the fights of one kind are equally strong.
    static Rule Kind(char c, int chapter) => new()
    {
        start = c == 'g' ? 16 : c == 'b' ? 10.5f : c == 'h' ? 8 : c == 't' ? 9 : 10, life = c == 'w' ? Shorter * .7f : Shorter, crushFrom = 1,
        guard = c == 'g', ambush = c == 'a', wave = c == 'w' ? 7 : 0, crowd = c == 'w' ? 1.6f : 1, hunted = c == 'h', through = c == 't' ? 5 : 0,
        named = c == 'b' ? chapter : 0,          // the line "giant.N" goes by the number of the chapter
    };
    static readonly Rule[] Chapters = All(new Rule[]
    {
        // World 1, The Waking World (Design/story/STORYMODE.md). Not built yet, so a stand-in fights: the cult of chapter 7 is the Gloam.
        new() { start = 0, life = .45f, crowd = 1.3f, might = 1.5f, plain = true, ready = true, alone = true, says = 1 },
        new() { start = 2, life = Shorter, crushFrom = 1, gentle = true, says = 2 },
        new() { start = 2, life = Shorter, crushFrom = 1, ambush = true, says = 3 },
        new() { start = 4.5f, life = Shorter, crushFrom = 1, eldest = true, says = 4, named = 4 },
        new() { start = 6.2f, life = Shorter * .7f, crushFrom = 1, wave = 7, crowd = 1.6f, says = 5 },
        new() { start = 3, life = Shorter, crushFrom = 1, through = 5, says = 6 },
        new() { start = 5, life = Shorter, crushFrom = 1 },
        new() { start = 12, life = Shorter, crushFrom = 1, guard = true },
        new() { start = 5, life = Shorter, crushFrom = 1, through = 5 },
        new() { start = 3, life = Shorter, crushFrom = 1, hunted = true, says = 7 },
        new() { start = 4, life = Shorter, crushFrom = 1, eater = true, says = 8, named = 8 },
        new() { start = 13.5f, life = Shorter, crushFrom = 1, guard = true },
        // World 2, The Silver Kingdom (Design/story/WORLDS.md). Stand-ins: the great one of chapter 18 and Nashira (chapter 20) are the giant of the Gloam.
        new() { start = 6, life = Shorter, crushFrom = 1, ambush = true },
        new() { start = 13, life = Shorter, crushFrom = 1, guard = true },
        new() { start = 15, life = Shorter, crushFrom = 1, guard = true },
        new() { start = 15.7f, life = Shorter, crushFrom = 1, guard = true },
        new() { start = 7, life = Shorter, crushFrom = 1 },
        new() { start = 7, life = Shorter * .7f, crushFrom = 1, wave = 7, crowd = 1.6f },
        new() { start = 7.5f, life = Shorter, crushFrom = 1, ambush = true },
        new() { start = 8, life = Shorter, crushFrom = 1, named = 20 },
        new() { start = 8, life = Shorter, crushFrom = 1, through = 5 },
        // World 3, The Lampless. Stand-ins: the golden Vigil (chapter 22) is the silver Bright Guard; the other new beings are the Gloam and its giant.
        new() { start = 15.5f, life = Shorter, crushFrom = 1, guard = true },
        new() { start = 7, life = Shorter, crushFrom = 1, ambush = true },
        new() { start = 8.5f, life = Shorter, crushFrom = 1 },
        new() { start = 8.5f, life = Shorter * .7f, crushFrom = 1, wave = 7, crowd = 1.6f },
        new() { start = 9, life = Shorter, crushFrom = 1 },
        new() { start = 9, life = Shorter, crushFrom = 1, ambush = true },
        new() { start = 9, life = Shorter, crushFrom = 1, eldest = true, named = 4 },
        new() { start = 9.5f, life = Shorter * .7f, crushFrom = 1, wave = 7, crowd = 1.6f },
        new() { start = 10, life = Shorter, crushFrom = 1, named = 30 },
    });
    static Rule[] All(Rule[] first) { var all = new System.Collections.Generic.List<Rule>(first); foreach (var world in Later) foreach (char c in world) all.Add(Kind(c, all.Count + 1)); foreach (var (chapter, start) in Tuned) all[chapter - 1].start = start; return all.ToArray(); }
    const float Shorter = .7f;
    /// <summary>The rule of a chapter: for the pages before the fight, and for checks that tune it.</summary>
    public static Rule Of(int chapter) => Chapters[chapter];
    /// <summary>Who takes the field under this rule, by the places of the team, empty ones too: the player's team, or Lin alone at the first place she has in it.</summary>
    public static Job?[] Field(Rule rule)
    {
        var team = Progress.Team; if (!rule.alone) return team;
        var one = new Job?[team.Length]; one[Mathf.Max(0, System.Array.IndexOf(team, Job.Warrior))] = Job.Warrior; return one;
    }

    /// <summary>Only for films (FilmCheck): the rules of this chapter without a story fight, so nothing is won, paid or saved; -1: as usual.</summary>
    public static int Filmed = -1;

    /// <summary>The rules of the endless fight.</summary>
    public static Rule Free => Endless;
    public static Rule Now { get; private set; } = Endless;
    /// <summary>Lights the Lantern Eater has swallowed in this fight; enemies who have reached the light behind the heroes in this round.</summary>
    public static int Swallowed; public static int Through;
    /// <summary>The hero everybody is after: Lielle, without her the healer, without both the first who stands.</summary>
    public static Hero Hunted { get { if (!Now.hunted) return null; foreach (var h in Hero.Team) if (h && h.Alive && h.job == Job.Assassin) return h; foreach (var h in Hero.Team) if (h && h.Alive && h.job == Job.Healer) return h; foreach (var h in Hero.Team) if (h && h.Alive) return h; return null; } }
    /// <summary>The place behind the heroes that the walkers want to reach.</summary>
    public static readonly Vector3 Light = new(-5.5f, 0, .2f);          // near enough to the middle to be in the picture while they fight there
    /// <summary>Every picture: the lanterns on that place. As many burn as may still be lost.</summary>
    internal static void Show() { if (Now.through > 0) Lanterns.Keep(Light, Now.through - Through, Now.through); else if (Now.eater) Lanterns.Keep(Light, Foe.SwallowMost - Mathf.Min(Swallowed, Foe.SwallowMost), Foe.SwallowMost); }

    /// <summary>A field is built.</summary>
    internal static void Begin() { Now = Playground.On ? Quiet : StoryRun.On ? Chapters[StoryRun.Chapter] : Filmed >= 0 ? Chapters[Filmed] : Endless; Swallowed = Through = 0; Foe.Fresh_(); }
}
