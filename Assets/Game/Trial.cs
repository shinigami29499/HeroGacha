using UnityEngine;

/// <summary>What is special about the fight that runs: the endless one, or one of the 102 chapters of ten worlds (Design/CHAPTERS.md, Design/story/WORLDS.md). Arena, Foe and Targets ask here; nothing else knows the chapter.</summary>
public static class Trial
{
    public class Rule
    {
        public float start;                       // so many rounds stronger than round 1 of the endless fight
        public float life = 1;                    // times the health of every enemy, so that a round does not drag
        public int crushFrom = 99;                // from this round on somebody strikes crushing blows: only where the giant has a name
        public bool ready;                        // the first hero begins with a full ultimate
        public bool plain;                        // only warriors
        public bool alone;                        // Lin fights by herself, whoever is in the player's team; the team stays as it is
        public bool eldest;                       // the giant's crushing blow is wider and comes more often
        public float crowd = 1;                   // times the number of enemies
        public float might = 1;                   // times the damage of their blows
        public bool eater;                        // the giant wears the body of the Lantern Eater
        public int watch;                         // this round opens with a squad of the Bright Guard (FoeWatch.cs); 0: none. The endless fight has its own beat (Arena)
        public int watchMany = 8;                 // how many the squad of that round has
        public bool guard;                        // every round is a squad of the Bright Guard and nothing else: no Gloam and no giant
        public int says;                          // the line "rule.N" that says what is new in this fight (screens.txt); 0: nothing is new
        public int named;                         // the giant has the name of the line "giant.N"; 0: none
        public bool watchGold;                    // the squad is of the golden kingdom
        public int captain, brute;                // the round that also brings the captain of the silver kingdom, or the demon (FoeMini.cs); 0: none
    }

    static readonly Rule Endless = new() { crushFrom = 3 }, Quiet = new();
    // Chapters 31 to 102 (worlds 4 to 10, Design/story/worlds/PLAN.md), a row for each world and a letter for each fight:
    // p plain, b the world's boss, g soldiers. Only a boss has anything of its own: crushing blows, with their warning (owner, 30 December 2026).
    // Nearly none of their enemies is built. Stand-ins: every beast, spirit and demon is the Gloam, every boss its giant, every soldier the silver Bright Guard.
    // Chapters whose start is not that of their row or letter: far too easy or too hard in the simulator, and since 30 December 2026 set again for a team of five different heroes.
    static readonly (int chapter, float start)[] Tuned = { (3, 9.25f), (4, 4.5f), (5, 10.5f), (6, 10.25f), (7, 10.75f), (8, 11.25f), (9, 11), (10, 10.5f), (11, 8.5f), (12, 12), (13, 11.5f), (14, 14.25f), (15, 13.5f), (16, 15.25f), (17, 12), (18, 12.5f), (19, 12.5f), (20, 8.5f), (21, 13.25f), (22, 15.25f), (23, 13.5f), (24, 13.5f), (25, 13.75f), (26, 14.75f), (27, 13.5f), (28, 10), (29, 14.5f), (30, 12.5f), (31, 14.5f), (32, 15.25f), (33, 17), (34, 14.5f), (35, 16.5f), (36, 14.75f), (37, 14.75f), (38, 17), (39, 11), (40, 16.5f), (41, 13.75f), (42, 15.25f), (43, 14.25f), (44, 17.25f), (45, 14.5f), (46, 14.5f), (47, 15), (48, 15.25f), (49, 16), (50, 10), (51, 14.5f), (52, 14.75f), (53, 17.5f), (54, 14.75f), (55, 16.25f), (56, 14.75f), (57, 17.5f), (58, 16), (59, 12), (60, 15), (61, 15), (62, 14.5f), (63, 14.25f), (64, 14.5f), (65, 15.25f), (66, 15), (67, 14.75f), (68, 15), (69, 12), (70, 14.5f), (71, 15.25f), (72, 15.75f), (73, 14.25f), (74, 15.5f), (75, 17.25f), (76, 16.75f), (77, 16), (78, 16.5f), (79, 12), (80, 16.5f), (81, 15.25f), (82, 14.75f), (83, 15.25f), (84, 15), (85, 14.5f), (86, 14.5f), (87, 14.75f), (88, 15.25f), (89, 15), (90, 11.75f), (91, 15), (92, 15.25f), (93, 15), (94, 14.5f), (95, 15.25f), (96, 12), (97, 14.5f), (98, 15), (99, 10), (100, 14.5f), (101, 15), (102, 14.5f) };
    static readonly string[] Later = { "ppgpgppgbg", "pppgppppgb", "ppgpgpggbp", "ppppppppbp", "pgppggggbg", "pppppppppb", "pppppbppbppp" };
    // Heroes stop growing at level 30 (Amounts.Top), about chapter 30, so from here on the fights of one kind are equally strong.
    static Rule Kind(char c, int chapter) => new()
    {
        start = c == 'g' ? 16 : c == 'b' ? 10.5f : 10, life = Shorter, guard = c == 'g',
        named = c == 'b' ? chapter : 0,          // the line "giant.N" goes by the number of the chapter
    };
    // The mini bosses (Design/CAPTAIN-AND-DEMON.md): the captain closes the fights in which the silver company comes for somebody; the demon stands in the middle of two fights in Cindral, where the Kiln Brutes come for the debtors.
    static readonly int[] Captains = { 8, 12, 15 }, Brutes = { 62, 64 };
    const int CaptainRound = 5, BruteRound = 3;
    static readonly Rule[] Chapters = All(new Rule[]
    {
        // World 1, The Waking World (Design/story/STORYMODE.md). Not built yet, so a stand-in fights: the cult of chapter 7 is the Gloam.
        new() { start = 0, life = .45f, crowd = 1.3f, might = 1.5f, plain = true, ready = true, alone = true, says = 1 },
        new() { start = 2, life = Shorter },
        new() { start = 7, life = Shorter },
        new() { start = 5.25f, life = Shorter, eldest = true, says = 4, named = 4 },
        new() { start = 9.2f, life = Shorter },
        new() { start = 9.75f, life = Shorter },
        new() { start = 11, life = Shorter },
        new() { start = 9.75f, life = Shorter, guard = true },
        new() { start = 11, life = Shorter },
        new() { start = 9.75f, life = Shorter },
        new() { start = 7, life = Shorter, eater = true, named = 8 },
        new() { start = 12, life = Shorter, guard = true },
        // World 2, The Silver Kingdom (Design/story/WORLDS.md). Stand-ins: the great one of chapter 18 and Nashira (chapter 20) are the giant of the Gloam.
        new() { start = 13, life = Shorter },
        new() { start = 11.5f, life = Shorter, guard = true },
        new() { start = 11.25f, life = Shorter, guard = true },
        new() { start = 13.2f, life = Shorter, guard = true },
        new() { start = 11.25f, life = Shorter },
        new() { start = 11.5f, life = Shorter },
        new() { start = 12.5f, life = Shorter },
        new() { start = 7.5f, life = Shorter, named = 20 },
        new() { start = 14.25f, life = Shorter },
        // World 3, The Lampless. Stand-ins: the golden Vigil (chapter 22) is the silver Bright Guard; the other new beings are the Gloam and its giant.
        new() { start = 13.25f, life = Shorter, guard = true },
        new() { start = 11.5f, life = Shorter },
        new() { start = 14.5f, life = Shorter },
        new() { start = 13.75f, life = Shorter },
        new() { start = 15, life = Shorter },
        new() { start = 14, life = Shorter },
        new() { start = 11.25f, life = Shorter, eldest = true, named = 4 },
        new() { start = 13.5f, life = Shorter },
        new() { start = 10.25f, life = Shorter, named = 30 },
    });
    static Rule[] All(Rule[] first) { var all = new System.Collections.Generic.List<Rule>(first); foreach (var world in Later) foreach (char c in world) all.Add(Kind(c, all.Count + 1)); foreach (var (chapter, start) in Tuned) all[chapter - 1].start = start; foreach (var chapter in Captains) all[chapter - 1].captain = CaptainRound; foreach (var chapter in Brutes) all[chapter - 1].brute = BruteRound; foreach (var r in all) if (r.named > 0) r.crushFrom = 1; return all.ToArray(); }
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
    /// <summary>A field is built.</summary>
    internal static void Begin() { Now = Playground.On ? Quiet : StoryRun.On ? Chapters[StoryRun.Chapter] : Filmed >= 0 ? Chapters[Filmed] : Endless; Foe.Fresh_(); }
}
