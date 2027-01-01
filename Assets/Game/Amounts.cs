/// <summary>Every amount of the game outside the fight, in one table (rules: Teams/confirmed/game-rules.md). The amounts are plain starting ones, easy to change; no other file holds a price, a reward or a number of a level.</summary>
public static class Amounts
{
    /// <summary>The most of anything the player can have; sums stop here.</summary>
    public const int Max = 999999999;

    /// <summary>Lielle is in the game: she has her page, every draw may bring her, and she can stand in the team. All of it follows her own body (LielleMoves.OwnBody), so that no version offers half of her.</summary>
    public static readonly bool Lielle = LielleMoves.OwnBody;
    /// <summary>Evamor is in the game, by the same rule: her two bodies decide it (Hero.OwnBodies).</summary>
    public static readonly bool Evamor = Hero.OwnBodies;
    /// <summary>Isveig and Amarante have their card pictures (Assets/UI/Resources/Cards): offered to the player since 1.33. False hides a hero whose cards are gone.</summary>
    const bool FrostCard = true, AmaranteCard = true, ReinhartCard = true, SuyinCard = true;
    /// <summary>Isveig, the second warrior, is in the game, by the same rule: her own body decides it (Hero.FrostBody), and Motion switches that on together with her moves. Offered only with her card (FrostCard).</summary>
    public static readonly bool Frost = Hero.FrostBody && FrostCard;
    /// <summary>Amarante, the first knight, is in the game. The same rule (Hero.KnightBody, AmaranteCard).</summary>
    public static readonly bool Amarante = Hero.KnightBody && AmaranteCard;
    /// <summary>Reinhart, the second knight, is in the game. He needs only his card: until his body is there he borrows the plain one (Arena.Of).</summary>
    public static readonly bool Reinhart = ReinhartCard;
    /// <summary>Suyin, the second assassin, is in the game. She needs only her card: until her body is there she borrows the plain one (Arena.Of).</summary>
    public static readonly bool Suyin = SuyinCard;
    /// <summary>Solenne, the first mage, is in the game. The same rule (Hero.NightBody): her body, her moves and her card are there since 1.33.</summary>
    public static readonly bool Solenne = Hero.NightBody;
    /// <summary>Celestia and Anselm are offered to the player (owner, 1 January 2027: "Celestia and Anselm already have art and model"). Celestia has her body (Assets/Celestia, joined from the Model lead's branch); Anselm borrows the plain body in Arena.Of until his own model is joined. Set a flag to false to hide the hero again.</summary>
    public static readonly bool Celestia = true, Anselm = true;
    /// <summary>Recruiting and the gem shop are open. They come with Lielle (coordinator, 28 December 2026): without her every draw gives shards that have no use. False also hides gems, tickets and shards, which are only good for them, and gives something useful in the two missions that would give a ticket.</summary>
    public static readonly bool Recruiting = Lielle;

    // A new player.
    public const int Coins = 1000, Gems = 100, Tickets = 3, Books = 5;
    /// <summary>The heroes a new player has.</summary>
    public static readonly Job[] Starts = { Job.Warrior, Job.Healer };
    /// <summary>The heroes that are built: a draw can be about each of these.</summary>
    public static Job[] Built { get; private set; } = Built_();          // the simulator adds heroes who are not offered yet
    static Job[] Built_() { var all = new System.Collections.Generic.List<Job> { Job.Warrior, Job.Healer }; if (Lielle) all.Add(Job.Assassin); if (Evamor) all.Add(Job.Supporter); if (Frost) all.Add(Job.Frost); if (Amarante) all.Add(Job.Knight); if (Reinhart) all.Add(Job.Guard); if (Suyin) all.Add(Job.Wanderer); if (Solenne) all.Add(Job.Mage); if (Celestia) all.Add(Job.Priest); if (Anselm) all.Add(Job.Captain); return all.ToArray(); }
    /// <summary>Everybody has every built hero, new players and those who play already (owner, 29 December 2026: "Unlock all hero"). False: only those of Starts, the others come out of draws; whoever has one keeps her.</summary>
    public static readonly bool Unlocked = true;
    /// <summary>The heroes everybody has without a draw.</summary>
    public static Job[] Given => Unlocked ? Built : Starts;
    /// <summary>So many heroes a team holds (owner, 1 January 2027: "allow up to 7 hero in team"); fewer may stand in it. The one place for this number: saves, the fight and the pages ask here.</summary>
    public const int TeamMost = 7;
    /// <summary>So many of these places a hero takes: Evamor two, one for each sister (owner, 1 January 2027: "twin count as 2 hero"), everybody else one.</summary>
    public static int Places(Job hero) => hero == Job.Supporter ? 2 : 1;
    /// <summary>The first five places of the team as long as the player has not chosen, one of each class; the places after them begin empty; also who comes first into a place where a saved team had somebody a second time (Progress.Team).</summary>
    public static readonly Job[] Team = { Job.Warrior, Job.Knight, Job.Assassin, Job.Mage, Job.Healer };

    // Levels: raising from level L to L + 1 costs RaiseCoins x L coins and 1 + L / BookEvery books (whole numbers).
    public const int Top = 30, RaiseCoins = 100, BookEvery = 10;
    /// <summary>What each level above 1 adds to attack and health: a part of the level 1 value.</summary>
    public const float Gain = .03f;

    /// <summary>The strength of a hero at this level with so many stars, against level 1 without any: attack and health.</summary>
    public static float Grown(int level, int stars) => 1 + Gain * (level - 1) + StarGain * stars;

    /// <summary>Levels and stars cost nothing (owner, 31 December 2026: "unlock upgrade hero for free"). False: they cost what is written above and below again. What players hold stays, and level and star limits stay. Not readonly: ProgressCheck.cs checks both ways.</summary>
    public static bool FreeUpgrades = true;
    /// <summary>EVERY HERO A PLAYER HAS IS AT THE TOP LEVEL AND TOP STAR, whatever the save says (owner, 1 January 2027; only until the owner's next wrap up). Levelling and star-up then give nothing (the top is reached). ONE switch: set it to false and the saved levels and stars count again; no levelling code is deleted, and the save is never changed. Not readonly: ProgressCheck.cs and the simulator's level option turn it off.</summary>
    public static bool MaxAll = true;
    /// <summary>Every hero's health is the class's health (or the hero's own) times this (owner, 1 January 2027: "Give heroes better health so a fight lasts longer"; a standing balance change, not temporary). Enemy health is untouched. One number: Kit.health reads it, so every page, barrier and share that counts in health follows.</summary>
    public const float HeroLife = 2f;
    /// <summary>Every enemy's health in the fights (not the playground) is this times what its round brings (owner, 1 January 2027, with HeroLife: fights are to last 1.5 to 2 times as long at max level). Not const: the simulator tries values (FOELIFE).</summary>
    public static float FoeLife = 2.2f;

    // Draws, in parts of a hundred (Design/RECRUIT.md). Great: a hero, or GreatShards of hers if the player has her already; Rare: RareShards of a hero the player has; the rest: goods. Together they are 100.
    public const int Great = 5, Rare = 35, GreatShards = 40, RareShards = 10;
    public static readonly (Reward gives, int part)[] Common = { (new(Reward.Of.Coins, 250), 40), (new(Reward.Of.Books, 3), 20) };
    /// <summary>The draw with this number after the last great one is great for certain.</summary>
    public const int SureAfter = 30;
    /// <summary>The part of a hundred of all results about a hero that is the one's the player looks for.</summary>
    public const int WishPart = 50;
    /// <summary>How many can be drawn at once, and how many of the past ones are kept.</summary>
    public const int DrawsMost = 10, DrawsKept = 50;
    /// <summary>Tickets for so many draws.</summary>
    public static int DrawCost(int count) => count;
    /// <summary>Stars: how many a hero can have; the first costs StarShards, each one that many more.</summary>
    public const int StarsMost = 5, StarShards = 20;
    /// <summary>What each star adds to attack and health: a part of the level 1 value.</summary>
    public const float StarGain = .04f;

    // Story: the chapters, the rounds of the fight after the first one and after every other one; every so many rounds a giant comes (in the endless fight too).
    public const int Chapters = 102, FirstFight = 3, StoryFight = 5, GiantEvery = 5;
    public const int RoundCoins = 50, GiantBooks = 1, GiantFirst = 3, GiantGems = 10;
    // GiantBooks: every win over a giant; GiantFirst: the first one instead. FirstCoins: with the first win over the giant of a chapter, times the chapters before it.
    // Together with the start, the welcome letter and the rounds this raises three heroes by one level before each new chapter, without any mission or gift; ProgressCheck counts it.
    public const int FirstCoins = 250;
    // From this chapter (counted from 0) on a level costs more than that pays: so many coins more for each chapter up to it, and the books of the first giant grow with the price of a level. From chapter Top on a first win pays what that one pays: no level is left to buy.
    public const int LateFrom = 7, LateCoins = 50;

    /// <summary>A day begins at this hour of local time.</summary>
    public const int DayStarts = 4;

    /// <summary>While levels and stars cost nothing, coins and books buy nothing and are not shown: then the gift and the three missions give what still has a use, tickets and the gems that buy them.</summary>
    static bool Unpaid => FreeUpgrades && Recruiting;
    public const int FreeRoundGems = 30, FreeGiantGems = 40, FreeRaiseGems = 30;          // the three daily ones together: one ticket (Shop)
    public static Reward[] Gift => Unpaid ? new Reward[] { new(Reward.Of.Tickets, 1) } : new Reward[] { new(Reward.Of.Coins, 200), new(Reward.Of.Books, 1) };

    /// <summary>For so many days the letter with the daily gift stays in the mail.</summary>
    public const int GiftStays = 7;

    // Missions: how often something has to be done, and what it gives. The last daily one is for taking all the other three.
    public const int MissionRounds = 5, MissionGiants = 1, MissionRaises = 1;
    public static Reward[] ForRounds => new Reward[] { Unpaid ? new(Reward.Of.Gems, FreeRoundGems) : new(Reward.Of.Coins, 200) };
    public static Reward[] ForGiant => new Reward[] { Unpaid ? new(Reward.Of.Gems, FreeGiantGems) : new(Reward.Of.Books, 1) };
    public static Reward[] ForRaise => new Reward[] { Unpaid ? new(Reward.Of.Gems, FreeRaiseGems) : new(Reward.Of.Coins, 100) };
    public static readonly Reward[] ForAll = { Recruiting ? new(Reward.Of.Tickets, 1) : new(Reward.Of.Books, 1) }, ForFirstChapter = { Recruiting ? new(Reward.Of.Tickets, 1) : new(Reward.Of.Coins, 200) };

    public static readonly Letter[] Mail = { new("welcome", new Reward[] { new(Reward.Of.Tickets, 3), new(Reward.Of.Coins, 500) }) };

    public static readonly Good[] Shop =
    {
        new("book", new(Reward.Of.Coins, 300), new Reward[] { new(Reward.Of.Books, 1) }),
        new("ticket", new(Reward.Of.Gems, 100), new Reward[] { new(Reward.Of.Tickets, 1) }),
    };
}
