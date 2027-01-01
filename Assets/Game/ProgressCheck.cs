using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

/// <summary>Checks of the saved progress and the story rules, by really doing it: files are cut, broken and blocked, the clock is turned, money is spent that is not there.
/// It works only in the folder it is given, never in the one of the game, and needs no picture: the simulator runs it as "progress" (Tools/sim).</summary>
public static class ProgressCheck
{
    static string root, dir; static DateTime now; static Action<string> log; static int wrong;

    public static int Run(string folder, Action<string> say)
    {
        root = folder; log = say; wrong = 0;
        bool topped = Amounts.MaxAll; try { Amounts.MaxAll = false; Amounts.FreeUpgrades = false; New(); Everybody(); Keys(); Cut(); Broken(); Later(); Unknown(); Blocked(); Poor(); Raising(); Draws(); Alone(); Stars_(); Days(); Letters_(); Missions_(); Pace_(); Story(); Held(); Handlers(); Twice(); Apart_(); Teams_(); }
        catch (Exception e) { Ok("the check ran to its end: " + e, false); }
        Amounts.FreeUpgrades = true; Amounts.MaxAll = topped; Progress.Folder = null; Progress.Clock = null; Progress.Reset(); StoryRun.Quit();
        log(wrong == 0 ? "progress: all ok" : $"progress: {wrong} WRONG"); return wrong;
    }

    static void Ok(string what, bool good) { if (!good) wrong++; log($"{(good ? "ok   " : "WRONG")} {what}"); }

    /// <summary>A folder of its own with nothing in it, at noon of a day.</summary>
    static void Start(string name)
    {
        dir = Path.Combine(root, name); if (Directory.Exists(dir)) Directory.Delete(dir, true); Directory.CreateDirectory(dir);
        now = new DateTime(2026, 12, 27, 12, 0, 0); Progress.Folder = dir; Progress.Clock = () => now; Again(); StoryRun.Quit();
    }
    /// <summary>As if the game were started again.</summary>
    static void Again() => Progress.Reset();
    static string At(string name) => Path.Combine(dir, name);
    static string Real => At(Progress.FileName);
    static string Copy => At(Progress.CopyName);
    static void Put(string json, string path = null) { File.WriteAllText(path ?? Real, json); Again(); }
    static byte[] Bytes(string path) => File.Exists(path) ? File.ReadAllBytes(path) : null;
    static bool Same(byte[] a, byte[] b) => a == null ? b == null : b != null && a.SequenceEqual(b);
    static string Saved(int coins = 1000, int gems = 100, int tickets = 3, int books = 5, int version = 1, string more = "") =>
        $"{{\"version\":{version},\"coins\":{coins},\"gems\":{gems},\"tickets\":{tickets},\"books\":{books}{more}}}";
    static string Purse() => $"{Progress.Coins}/{Progress.Gems}/{Progress.Tickets}/{Progress.Books}";
    static Mission M(string id) => Progress.Missions.First(m => m.id == id);
    static Good G(string id) => Progress.Shop.First(g => g.id == id);
    static Letter Welcome { get { foreach (var l in Progress.Mail) if (l.id == "welcome") return l; return null; } }

    static void New()
    {
        Start("new");
        Ok("a new player has 1000 coins, 100 gems, 3 tickets, 5 books", Purse() == "1000/100/3/5" && Progress.Problem == null);
        Ok("and Lin and Celestia at level 1", Progress.Owns(Job.Warrior) && Progress.Owns(Job.Healer) && !Progress.Owns(Job.Ranger) && Progress.Level(Job.Warrior) == 1 && Progress.Level(Job.Healer) == 1 && Progress.Level(Job.Ranger) == 0);
        Ok("the usual team", Progress.Team.SequenceEqual(Full(Amounts.Team.Select(j => (Job?)j))) && Progress.HomeHero == Job.Warrior);
        Ok("nothing is written before anything happens", !File.Exists(Real));
        int told = 0; Progress.Changed += () => told++;
        Ok("a book is bought for 300 coins and the screens are told", Progress.Buy(G("book")) && Purse() == "700/100/3/6" && told == 1);
        var first = Bytes(Real); Ok("a ticket is bought for 100 gems", Progress.Buy(G("ticket")) && Purse() == "700/0/4/6");
        Ok("the file before the last one is kept as the copy", Same(Bytes(Copy), first) && !Same(Bytes(Real), first) && !File.Exists(At(Progress.NewName)));
        Progress.HomeHero = Job.Healer; var team = new Job?[] { Job.Healer, null, Job.Ranger, Job.Warrior, Job.Healer }; Progress.Team = team; Again();
        Ok("after a new start all is there", Purse() == "700/0/4/6" && Progress.HomeHero == Job.Healer && Progress.Problem == null);
        Ok("the team is kept, a hero the player does not have leaves its place empty", Progress.Team.SequenceEqual(Full(new Job?[] { Job.Healer, null, null, Job.Warrior })));
        Progress.Team = new Job?[5]; Progress.HomeHero = Job.Ranger; Again();
        Ok("a team of nobody and a home hero the player does not have are not taken", Progress.Team[0] == Job.Healer && Progress.HomeHero == Job.Healer);
    }

    /// <summary>The heroes everybody has come into a new game and into one that is played already, and nothing else changes.</summary>
    static void Everybody()
    {
        Start("everybody"); Ok($"a new player has {string.Join(", ", Amounts.Given)} and nobody else", Enum.GetValues(typeof(Job)).Cast<Job>().All(j => Progress.Owns(j) == Amounts.Given.Contains(j)) && Amounts.Given.All(j => Progress.Level(j) == 1 && Progress.Shards(j) == 0));
        Put(Saved(4321, 77, 9, 12, more: ",\"home\":\"healer\",\"team\":[\"healer\",\"warrior\",null,null,null],\"heroes\":{\"warrior\":{\"level\":17,\"shards\":60},\"healer\":{\"level\":4,\"shards\":0}}"));
        Ok("a saved game gets those who are missing, at level 1", Amounts.Given.All(Progress.Owns) && Amounts.Given.Where(j => !Amounts.Starts.Contains(j)).All(j => Progress.Level(j) == 1 && Progress.Shards(j) == 0));
        Ok("and keeps its levels, shards, money, team and home hero", Progress.Level(Job.Warrior) == 17 && Progress.Shards(Job.Warrior) == 60 && Progress.Level(Job.Healer) == 4 && Purse() == "4321/77/9/12" && Progress.HomeHero == Job.Healer && Progress.Team.SequenceEqual(Full(new Job?[] { Job.Healer, Job.Warrior })) && Progress.Problem == null);
        Progress.Buy(G("book")); Again(); Ok("the same after it was saved and read again", Amounts.Given.All(Progress.Owns) && Progress.Level(Job.Warrior) == 17 && Progress.Shards(Job.Warrior) == 60 && Progress.Books == 13);
        if (!Amounts.Built.Contains(Job.Assassin)) return; Put(Saved(more: ",\"heroes\":{\"warrior\":{\"level\":2,\"shards\":0},\"healer\":{\"level\":1,\"shards\":0},\"assassin\":{\"level\":9,\"shards\":40}}"));
        Ok("whoever has Lielle already keeps her as she is", Progress.Level(Job.Assassin) == 9 && Progress.Shards(Job.Assassin) == 40);
        const string four = ",\"team\":[\"warrior\",\"warrior\",\"warrior\",\"warrior\",\"healer\"],\"teamat\":0,\"teams\":[null,{\"heroes\":[\"healer\",\"warrior\",\"healer\",null,null]}],\"heroes\":{\"warrior\":{\"level\":17,\"shards\":60},\"healer\":{\"level\":4,\"shards\":0}}";
        Start("repeats"); Put(Saved(4321, 77, 9, 12, more: four)); var bytes = Bytes(Real); string Line(Job?[] t) => string.Join(" ", t.Select(j => j?.ToString() ?? "-"));
        bool all = Amounts.Team.All(Amounts.Built.Contains); var now = Progress.Team; var held = Progress.SavedTeam(1);
        Ok($"a team with a hero more than once loads with everybody once, the other places filled ({Line(now)})", now.Take(5).All(j => j != null) && now.Take(5).Distinct().Count() == 5 && now.Skip(5).All(j => j == null) && now[0] == Job.Warrior && now[4] == Job.Healer && (!all || now.SequenceEqual(Full(Amounts.Team.Select(j => (Job?)j)))));
        Ok($"so does a saved team that does not fight ({Line(held)})", held.Where(j => j != null).Distinct().Count() == 3 && held.Count(j => j != null) == 3 && held[0] == Job.Healer && held[1] == Job.Warrior);
        Ok("and nothing of the save is lost or written by looking", Same(bytes, Bytes(Real)) && Progress.Level(Job.Warrior) == 17 && Progress.Shards(Job.Warrior) == 60 && Purse() == "4321/77/9/12" && Progress.Problem == null);
    }

    /// <summary>A hero is saved by her own key, not by her class: two of one class do not share a level, and the keys of those who play already never change.</summary>
    static void Keys()
    {
        Start("keys"); string all = string.Join(" ", Enum.GetNames(typeof(Job))); Ok($"the keys of the heroes are the old ones, new ones come at the end: {all}", all.StartsWith("Warrior Knight Assassin Mage Ranger Healer Supporter"));
        Ok("the new warrior reads the row of the warriors and has a kit of her own", Kit.Of(Job.Frost).Class == Job.Warrior && Kit.Of(Job.Warrior).Class == Job.Warrior && Kit.Of(Job.Frost).health == Kit.Of(Job.Warrior).health && Kit.Of(Job.Frost).Name == Kit.Of(Job.Warrior).Name && Kit.Of(Job.Frost).hero != Kit.Of(Job.Warrior).hero && Enum.GetValues(typeof(Job)).Cast<Job>().All(j => Kit.Of(j).job == j));
        Put(Saved(more: ",\"home\":\"warrior\",\"team\":[\"warrior\",\"frost\",\"warrior\",null,\"healer\"],\"heroes\":{\"warrior\":{\"level\":17,\"shards\":60},\"healer\":{\"level\":4,\"shards\":0},\"frost\":{\"level\":3,\"shards\":5}}"));
        bool built = Amounts.Built.Contains(Job.Frost); Ok("both warriors keep a level and shards of their own", Progress.Level(Job.Warrior) == 17 && Progress.Shards(Job.Warrior) == 60 && Progress.Level(Job.Frost) == 3 && Progress.Shards(Job.Frost) == 5);
        Ok($"she stands in the team only when she is built ({(built ? "she is" : "not yet")}), beside Lin, and a second Lin gives way to somebody else", Progress.Team.SequenceEqual(Full(new Job?[] { Job.Warrior, built ? Job.Frost : null, Amounts.Team[2], null, Job.Healer })));
        Progress.Buy(G("book")); Progress.Raise(Job.Warrior); Again(); Ok("raising one warrior leaves the other alone, also after it was saved and read again", Progress.Level(Job.Frost) == 3 && Progress.Shards(Job.Frost) == 5 && Progress.Level(Job.Warrior) >= 17);
    }

    /// <summary>The team with its empty places at the end, as Progress.Team gives it.</summary>
    static IEnumerable<Job?> Full(IEnumerable<Job?> team) => team.Concat(new Job?[Amounts.TeamMost]).Take(Amounts.TeamMost);

    /// <summary>Three saved teams (ProgressTeams.cs): the chosen one is the team that fights, each keeps its heroes, Evamor takes two places, and nothing a later version wrote is lost.</summary>
    static void Teams_()
    {
        {
            Job? w = Job.Warrior, h = Job.Healer; string Now(int slot) => Progress.SavedTeam(slot) is { } t ? string.Join(" ", t.Select(j => j?.ToString() ?? "-")) : "nothing";
            Start("teams"); Put(Saved(more: ",\"team\":[\"warrior\",null,\"healer\",null,null]"));
            Ok("a file from before knows one team, the one that fights, and the other places are free", Progress.TeamAt == 0 && Progress.Team.SequenceEqual(Full(new[] { w, null, h })) && Now(0) == "Warrior - Healer - - - -" && Now(1) == "nothing" && Now(2) == "nothing");
            var bytes = Bytes(Real); Ok("the chosen one, or a place that is not there, changes nothing", !Progress.ChooseTeam(0) && !Progress.ChooseTeam(-1) && !Progress.ChooseTeam(Progress.TeamsMost) && Same(bytes, Bytes(Real)));
            string first = Now(0); Ok("a free place begins as a copy", Progress.ChooseTeam(1) && Progress.TeamAt == 1 && Now(1) == first);
            Progress.Seat(2, null); Progress.Seat(4, h); string second = Now(1); Ok("a change there leaves the first one as it was", second != first && Now(0) == first);
            bool back = Progress.ChooseTeam(0) && Now(0) == first; Again(); Ok("back to the first, also after the game was started again", back && Progress.TeamAt == 0 && string.Join(" ", Progress.Team.Select(j => j?.ToString() ?? "-")) == first && Now(1) == second);
            Ok("and the second kept its change", Progress.ChooseTeam(1) && Now(1) == second);
            const string far = ",\"team\":[\"warrior\",null,null,null,\"healer\"],\"teamat\":0,\"teams\":[{\"heroes\":[\"warrior\",\"stranger\",null,null,\"healer\"],\"columns\":[1,3,0,0,3,0],\"name\":\"mine\"},{\"heroes\":[\"stranger\",\"warrior\",null,null,null],\"columns\":[3,1,0,0,0,0]}]";
            Start("teams of later"); Put(Saved(more: far)); Ok("a hero this version does not know leaves her place empty", Now(0) == "Warrior - - - Healer - -" && Now(1) == "- Warrior - - - - -");
            Progress.ChooseTeam(1); Progress.ChooseTeam(0); Progress.ChooseTeam(1); Again(); string text = File.ReadAllText(Real); Ok("she and what else a later version wrote stay in the file, however often the teams are changed", text.Split(new[] { "stranger" }, StringSplitOptions.None).Length >= 3 && text.Contains("\"mine\""));
            Progress.Seat(0, h); Progress.ChooseTeam(0); text = File.ReadAllText(Real); Ok("until the player puts somebody into her place", Now(1) == "Healer Warrior - - - - -" && text.Split(new[] { "stranger" }, StringSplitOptions.None).Length == 2);
            // Seven heroes, and what was saved while there were five (1 January 2027).
            Start("teams of five"); Put(Saved(more: ",\"team\":[\"warrior\",\"healer\",null,null,\"supporter\"],\"teamat\":0,\"teams\":[null,{\"heroes\":[\"supporter\",\"warrior\",\"healer\",null,null],\"columns\":[1,2,3,0,0,2]}]"));
            Ok($"a save of five heroes loads, places 6 and 7 are empty ({Now(0)}; {Now(1)})", Now(0) == "Warrior Healer - - Supporter - -" && Now(1) == "Supporter Warrior Healer - - - -");
            Progress.ChooseTeam(1); Progress.ChooseTeam(0); Ok("the columns the player chose before are gone from what is saved", !File.ReadAllText(Real).Contains("\"columns\""));
            var seven = new Job?[] { Job.Warrior, Job.Knight, Job.Assassin, Job.Mage, Job.Healer, Job.Frost, Job.Guard }; Progress.Team = seven; string all7 = Now(0);
            Ok($"seven heroes are kept ({all7})", Progress.Team.SequenceEqual(seven) && Progress.ChooseTeam(1) && Progress.ChooseTeam(0)); Again(); Ok("also after the game was started again", Now(0) == all7 && Progress.Team.SequenceEqual(seven));
            // The sisters take two of the seven places (1 January 2027).
            Start("teams, two places"); Put(Saved(more: ",\"team\":[\"warrior\",\"knight\",\"assassin\",\"mage\",\"healer\",\"supporter\",\"frost\"]")); Ok($"a saved team of seven with Evamor loads without its last hero ({Now(0)}, {Progress.Taken} places)", Now(0) == "Warrior Knight Assassin Mage Healer Supporter -" && Progress.Taken == 7);
            Ok("nobody else comes in then", !Progress.Fits(Job.Frost) && !Progress.Join(Job.Frost) && Progress.Taken == 7); Ok("one leaves, one comes", Progress.Leave(Job.Knight) && Progress.Taken == 6 && Progress.Join(Job.Frost) && Progress.Taken == 7 && Now(0) == "Warrior Frost Assassin Mage Healer Supporter -");
            Ok("Evamor leaves two places, and one place is not enough for her", Progress.Leave(Job.Supporter) && Progress.Taken == 5 && Progress.Join(Job.Knight) && !Progress.Join(Job.Supporter) && Progress.Leave(Job.Knight) && Progress.Join(Job.Supporter) && !Progress.Join(Job.Supporter));
            foreach (var j in Progress.Fielded()) Progress.Leave(j); Ok($"the last one stays ({Now(0)})", Progress.Fielded().Length == 1);
            Start("teams broken"); Put(Saved(more: ",\"team\":[\"warrior\",null,null,null,null],\"teamat\":77,\"teams\":[5,{\"heroes\":\"no\"},{\"heroes\":[1,null],\"columns\":\"no\"}]")); bool stands = Progress.Team[0] == w; for (int i = 0; i < Progress.TeamsMost; i++) { _ = Now(i); Progress.ChooseTeam(i); stands &= Progress.Team.Any(j => j != null); }
            Ok("nonsense in the saved teams never leaves the player without a team", stands);
            Start("teams locked"); Put(Saved(version: 2, more: ",\"team\":[\"warrior\",null,null,null,null]")); bytes = Bytes(Real); Ok("nothing is chosen while nothing can be saved", !Progress.ChooseTeam(1) && Progress.TeamAt == 0 && Same(bytes, Bytes(Real)));
        }
    }

    static void Cut()
    {
        Start("cut"); Progress.Buy(G("book")); Progress.Buy(G("book")); var good = Bytes(Real); var before = Bytes(Copy); int failed = 0;
        for (int length = 0; length < good.Length; length++)
        {
            foreach (var f in Directory.GetFiles(dir)) File.Delete(f); var part = good.Take(length).ToArray(); File.WriteAllBytes(Real, part); File.WriteAllBytes(Copy, before); Again();
            bool fine = Progress.Coins == 700 && Progress.Books == 6 && Progress.Problem == Progress.Copy && Same(Bytes(At(Progress.BadName)), part) && Same(Bytes(Copy), before);
            Again(); fine &= Progress.Coins == 700 && Progress.Problem == null; if (!fine) failed++;          // and the file is whole again at the next start
        }
        Ok($"the file cut off at every one of its {good.Length} places: the copy is taken, the cut one kept ({failed} failed)", failed == 0);
    }

    static void Broken()
    {
        Start("broken"); Progress.Buy(G("book")); Progress.Buy(G("book")); var before = Bytes(Copy);
        var all = new (string what, byte[] bytes)[] { ("noise", new byte[] { 0xff, 0x00, 0x8c, 0x33 }), ("empty", new byte[0]), ("a list", Encoding.UTF8.GetBytes("[1,2]")), ("without a version", Encoding.UTF8.GetBytes("{\"coins\":5}")), ("with text after it", Encoding.UTF8.GetBytes(Saved() + "x")), ("nested without end", Encoding.UTF8.GetBytes(new string('[', 100000))) };
        foreach (var (what, bytes) in all)
        {
            foreach (var f in Directory.GetFiles(dir)) File.Delete(f); File.WriteAllBytes(Copy, before); File.WriteAllBytes(Real, bytes); Again();
            Ok($"a file that is {what}: the copy is taken", Progress.Coins == 700 && Progress.Problem == Progress.Copy && Same(Bytes(At(Progress.BadName)), bytes));
        }
        File.WriteAllText(Real, "once more"); Again();
        Ok("a second broken file gets a name of its own", Progress.Coins == 700 && File.ReadAllText(At(Progress.BadName + "2")) == "once more" && File.ReadAllBytes(At(Progress.BadName)).Length == 100000);
        File.Delete(Real); Again(); Ok("the file is missing: the copy is taken", Progress.Coins == 700 && Progress.Problem == Progress.Copy && File.Exists(Real));
        foreach (var (real, copy) in new[] { ("broken", "also broken"), ("broken", null), (null, "broken") })
        {
            foreach (var f in Directory.GetFiles(dir)) File.Delete(f); if (real != null) File.WriteAllText(Real, real); if (copy != null) File.WriteAllText(Copy, copy); Again();
            bool fine = Progress.Problem == Progress.Unreadable && Purse() == "1000/100/3/5";
            var kept = Directory.GetFiles(dir, Progress.BadName + "*").Select(File.ReadAllText).OrderBy(x => x).ToArray();
            fine &= kept.SequenceEqual(new[] { real, copy }.Where(x => x != null).OrderBy(x => x)) && Progress.Buy(G("book"));
            Again(); fine &= Progress.Problem == null && Purse() == "700/100/3/6";
            Ok($"file {real ?? "missing"}, copy {copy ?? "missing"}: both are kept under other names and a new save works", fine);
        }
    }

    /// <summary>A file that another program holds cannot be opened: that says nothing about what is in it.</summary>
    static void Held()
    {
        foreach (var (what, held, real, copy) in new[] {
            ("the file, with a good copy", Progress.FileName, Saved(5000), Saved(4000)), ("the file, without a copy", Progress.FileName, Saved(5000), null),
            ("the copy, behind a broken file", Progress.CopyName, "broken", Saved(4000)), ("the copy, with no file", Progress.CopyName, null, Saved(4000)) })
        {
            Start("held"); if (real != null) File.WriteAllText(Real, real); if (copy != null) File.WriteAllText(Copy, copy); Again(); bool played; int seen;
            using (new FileStream(At(held), FileMode.Open, FileAccess.Read, FileShare.None)) { played = Progress.Problem == Progress.NotSaved && Progress.Buy(G("book")) && Progress.TakeGift(); seen = Progress.Coins; }
            bool same = (real == null ? !File.Exists(Real) : File.ReadAllText(Real) == real) && (copy == null ? !File.Exists(Copy) : File.ReadAllText(Copy) == copy) && Directory.GetFiles(dir).Length == (real != null ? 1 : 0) + (copy != null ? 1 : 0);
            Ok($"{what} cannot be opened: play on without saving, nothing is moved or written ({seen})", played && same && seen == (held == Progress.FileName && copy != null ? 3900 : 900));
            Again(); Ok($"{what}, then it can: all is as before", Progress.Coins == (real == Saved(5000) ? 5000 : 4000));
        }
    }

    static void Handlers()
    {
        Start("handlers"); int heard = 0, told = 0; Progress.Changed += () => throw new InvalidOperationException("a screen fails"); Progress.Changed += () => heard++;
        void Broke(int c, bool won, IReadOnlyList<Reward> got) => throw new InvalidOperationException("the result screen fails");
        void Hear(int c, bool won, IReadOnlyList<Reward> got) => told++;
        StoryRun.Ended += Broke; StoryRun.Ended += Hear; bool good = false;
        try { good = Progress.Buy(G("book")) && heard == 1; StoryRun.MarkRead(0); StoryRun.Fight(0); for (int r = 1; r <= 3; r++) StoryRun.Cleared(r); good &= StoryRun.Won(0) && !StoryRun.On && told == 1; }
        catch (InvalidOperationException) { good = false; }
        StoryRun.Ended -= Broke; StoryRun.Ended -= Hear; Again();
        Ok("a screen that fails when it is told breaks nothing, and the others are still told", good);
    }

    static void Twice()
    {
        Start("twice"); var ended = new List<string>(); void Hear(int c, bool won, IReadOnlyList<Reward> got) => ended.Add($"{won} {string.Join(" ", got.Select(r => r.what + " " + r.amount))}");
        StoryRun.Ended += Hear; StoryRun.MarkRead(0); StoryRun.Fight(0); StoryRun.Cleared(1); StoryRun.Cleared(2);
        StoryRun.Cleared(1); StoryRun.Cleared(2); Ok("restarted from round 1: the rounds this fight already paid give and count nothing", Progress.Coins == 1100 && M("daily_rounds").have == 2);
        StoryRun.Cleared(3); Ok("and the round after them does", ended.LastOrDefault() == "True Coins 150" && Progress.Coins == 1150 && M("daily_rounds").have == 3);
        StoryRun.Fight(0); StoryRun.Cleared(1); StoryRun.Quit(); Ok("a new run of a won fight pays its coins again", Progress.Coins == 1200);
        StoryRun.Ended -= Hear;
        // A fight longer than to its first giant: it is left after the giant and begun again.
        Progress.RoundCleared(1, 5, false); var had = Purse(); Again(); Progress.RoundCleared(1, 5, false);
        Ok($"the gems and the many books of a giant only once, one book every time, also when its fight was never won ({had}, then {Purse()})", had == "1500/110/3/8" && Purse() == "1550/110/3/9");
        Progress.RoundCleared(1, 10, false); Ok("the next giant of that fight has its own", Purse() == "1850/120/3/12");
    }

    static void Apart_()
    {
        Start("apart"); Progress.Buy(G("book")); var mine = Bytes(Real); var other = Path.Combine(root, "apart-check");
        Progress.Apart(other); bool fresh = Purse() == "1000/100/3/5" && Progress.Buy(G("book")) && Progress.Buy(G("book"));
        Progress.Apart(other); fresh &= Purse() == "1000/100/3/5" && Progress.Level(Job.Warrior) == 1 && Progress.Problem == null;
        Ok("a check has a folder of its own and a new player each time, the saved game is not touched", fresh && Same(Bytes(Real), mine));
    }

    static void Later()
    {
        Start("later"); var text = Saved(5000, 500, 9, 50, 2, ",\"new\":{\"a\":1}"); Put(text); var bytes = Bytes(Real);
        Ok("a file of a later version is read", Progress.Problem == Progress.Newer && Purse() == "5000/500/9/50");
        bool played = Progress.Buy(G("book")) && Progress.Raise(Job.Warrior) && Progress.TakeGift() && Progress.Take(Welcome) && Progress.Recruit() != null; StoryRun.MarkRead(0); Progress.HomeHero = Job.Healer; now = now.AddDays(3); _ = Progress.GiftReady;
        Ok("one plays on and it is never written over", played && Same(Bytes(Real), bytes) && !File.Exists(Copy) && !File.Exists(At(Progress.NewName)) && Progress.Coins != 5000);
        File.Delete(Real); File.WriteAllText(Copy, text); Again(); Progress.Buy(G("book"));
        Ok("a later copy without a file is not written either", Progress.Problem == Progress.Newer && !File.Exists(Real) && File.ReadAllText(Copy) == text);
        File.WriteAllText(Real, "broken"); File.WriteAllText(Copy, text); Again(); Progress.Buy(G("book"));
        Ok("nor behind a broken file", Progress.Problem == Progress.Newer && !File.Exists(Real) && File.ReadAllText(Copy) == text);
    }

    static void Unknown()
    {
        Start("unknown");
        Put(Saved(more: ",\"extra\":{\"list\":[1,2.5,null,true,\"a\\\"\\\\b\"],\"big\":123456789012345678901234567890},\"heroes\":{\"warrior\":{\"level\":4,\"shards\":1,\"star\":2},\"lielle\":{\"level\":7,\"bond\":3}},\"day\":{\"later\":9},\"taken\":[\"old_mission\"]"));
        Progress.Buy(G("book")); now = now.AddDays(1); Progress.TakeGift(); Progress.Take(Welcome); var text = File.ReadAllText(Real);
        foreach (var part in new[] { "\"extra\":{\"list\":[1,2.5,null,true,\"a\\\"\\\\b\"],\"big\":123456789012345678901234567890}", "\"star\":2", "\"lielle\":{\"level\":7,\"bond\":3}", "\"later\":9", "\"old_mission\"" })
            Ok("what nobody knows survives a load and a save: " + part, text.Contains(part));
        Ok("and a known hero keeps its level", Progress.Level(Job.Warrior) == 4 && Progress.Shards(Job.Warrior) == 1 && Progress.Level(Job.Healer) == 1);
        Put("{\"version\":1,\"coins\":-5,\"gems\":1e30,\"tickets\":\"many\",\"books\":99999999999999,\"heroes\":{\"warrior\":{\"level\":99,\"shards\":-1},\"healer\":{\"level\":0,\"shards\":2.7}},\"team\":7,\"day\":[],\"read\":5,\"home\":3}");
        Ok("values out of range are put into it", Purse() == $"0/{Amounts.Max}/0/{Amounts.Max}" && Progress.Level(Job.Warrior) == Amounts.Top && Progress.Level(Job.Healer) == 1 && Progress.Shards(Job.Warrior) == 0 && Progress.Shards(Job.Healer) == 2);
        Ok("wrong kinds of values do no harm", Progress.Team[0] == Job.Warrior && Progress.HomeHero == Job.Warrior && Progress.GiftReady && !StoryRun.Read(0) && Progress.Problem == null);
        Put(Saved(Amounts.Max - 1, Amounts.Max, Amounts.Max, Amounts.Max, more: $",\"heroes\":{{\"warrior\":{{\"level\":1,\"shards\":{Amounts.Max - 5}}},\"healer\":{{\"level\":1,\"shards\":{Amounts.Max - 5}}},\"assassin\":{{\"level\":1,\"shards\":{Amounts.Max - 5}}},\"supporter\":{{\"level\":1,\"shards\":{Amounts.Max - 5}}}}}"));
        Progress.Recruit(); Progress.Take(Welcome); Progress.TakeGift();          // the draw first: it takes a ticket
        Ok("sums stop at the top and never turn round", Purse() == $"{Amounts.Max}/{Amounts.Max}/{Amounts.Max}/{Amounts.Max}" && Amounts.Built.All(j => Progress.Shards(j) is 0 or 10 or 40 or Amounts.Max - 5 or Amounts.Max));          // the draw may be about anybody
    }

    static void Blocked()
    {
        foreach (var (what, name) in new[] { ("the new file cannot be written", Progress.NewName), ("the old file cannot be moved", Progress.CopyName) })
        {
            Start("blocked"); Put(Saved(5000, 500, 3, 9)); Progress.TakeGift(); StoryRun.MarkRead(0); Progress.Take(M("once_first_chapter")); Put(Saved(5000, 500, 3, 9, more: ",\"read\":[0]")); _ = Progress.GiftReady;          // the day is set before the way is blocked
            var bytes = Bytes(Real); var block = At(name); if (File.Exists(block)) File.Delete(block); Directory.CreateDirectory(block); File.WriteAllText(Path.Combine(block, "x"), "x"); var purse = Purse();
            bool none = !Progress.Buy(G("book")) && !Progress.Raise(Job.Warrior) && !Progress.TakeGift() && !Progress.Take(Welcome) && !Progress.Take(M("once_first_chapter")) && Progress.Recruit() == null;
            Ok($"{what}: every spending call says no", none);
            Ok($"{what}: nothing has happened", Purse() == purse && Progress.Level(Job.Warrior) == 1 && Progress.Shards(Job.Warrior) + Progress.Shards(Job.Healer) == 0 && Progress.GiftReady && !Welcome.taken && !M("once_first_chapter").taken && M("daily_raise").have == 0 && Same(Bytes(Real), bytes) && Progress.Problem == Progress.NotSaved);
            Directory.Delete(block, true);
            Ok($"{what}, then it can again: the call works and the problem is gone", Progress.Buy(G("book")) && Progress.Problem == null && !Same(Bytes(Real), bytes));
        }
        Start("kept"); Progress.TakeGift(); Directory.CreateDirectory(At(Progress.NewName)); StoryRun.MarkRead(0); bool kept = StoryRun.Read(0); Directory.Delete(At(Progress.NewName)); Progress.Buy(G("book")); Again();
        Ok("what costs nothing stays although it could not be written, and goes in with the next change", kept && StoryRun.Read(0));
    }

    static void Poor()
    {
        Start("poor"); Put(Saved(0, 0, 0, 0)); _ = Progress.GiftReady; var bytes = Bytes(Real);
        Ok("without coins, gems, tickets and books nothing is bought, raised or drawn", !Progress.Buy(G("book")) && !Progress.Buy(G("ticket")) && !Progress.Raise(Job.Warrior) && Progress.Recruit() == null && Purse() == "0/0/0/0" && Same(Bytes(Real), bytes));
        Put(Saved(99, 99, 0, 9)); Ok("one coin or gem too few is too few", !Progress.Raise(Job.Warrior) && !Progress.Buy(G("ticket")) && Purse() == "99/99/0/9");
        Put(Saved(9999, 0, 0, 0)); Ok("coins without books raise nobody", !Progress.Raise(Job.Warrior) && Progress.Coins == 9999);
        Put(Saved(100, 100, 0, 1)); Ok("just enough is enough, and leaves nothing below zero", Progress.Raise(Job.Warrior) && Progress.Buy(G("ticket")) && Purse() == "0/0/1/0");
    }

    static void Raising()
    {
        Amounts.FreeUpgrades = true; Start("gifts"); Ok("while upgrades are free the gift is a ticket and the three missions give the price of a ticket in gems", !Amounts.Recruiting || Progress.TakeGift() && Purse() == "1000/100/4/5" && M("daily_rounds").reward[0].amount + M("daily_giant").reward[0].amount + M("daily_raise").reward[0].amount == G("ticket").price.amount && M("daily_raise").reward[0].what == Reward.Of.Gems); Start("free"); Put(Saved(7, 0, 0, 3)); bool free = Progress.Raise(Job.Warrior) && Progress.RaiseStar(Job.Warrior);
        Again(); Ok("free upgrades: a level and a star cost nothing and are saved, and what is held stays", free && Progress.Level(Job.Warrior) == 2 && Progress.Stars(Job.Warrior) == 1 && Progress.Coins == 7 && Progress.Books == 3);
        while (Progress.Raise(Job.Warrior)) { } while (Progress.RaiseStar(Job.Warrior)) { }
        Ok("free upgrades stop at the top level and the last star, and give nothing to whoever is not there", Progress.Level(Job.Warrior) == Amounts.Top && Progress.Stars(Job.Warrior) == Amounts.StarsMost && !Progress.Raise(Job.Ranger) && !Progress.RaiseStar(Job.Ranger));
        Amounts.FreeUpgrades = false;
        Start("raise"); Put(Saved(100000, 0, 0, 100)); bool all = true; int coins = 0, books = 0;
        for (int l = 1; l < Amounts.Top; l++)
        {
            var (c, b) = Progress.RaiseCost(Job.Warrior); all &= c == 100 * l && b == 1 + l / 10; int had = Progress.Coins, shelf = Progress.Books;
            all &= Progress.Raise(Job.Warrior) && Progress.Level(Job.Warrior) == l + 1 && had - Progress.Coins == c && shelf - Progress.Books == b; coins += c; books += b;
        }
        Ok($"raised from 1 to 30: every step costs 100 x level coins and 1 + level / 10 books ({coins} coins, {books} books)", all && coins == 43500 && books == 59);
        Again(); Ok("level 30 is the top", Progress.Level(Job.Warrior) == 30 && Progress.RaiseCost(Job.Warrior) == (0, 0) && !Progress.Raise(Job.Warrior) && Progress.Level(Job.Warrior) == 30 && Progress.Coins == 56500 && Progress.Books == 41);
        Ok("nobody the player does not have is raised", !Progress.Raise(Job.Ranger) && Progress.Level(Job.Ranger) == 0 && Progress.Coins == 56500);
    }

    /// <summary>Evamor brings two bodies, so a team takes her once.</summary>
    static void Alone()
    {
        if (!Amounts.Evamor) return; Start("alone"); Put(Saved(tickets: 400)); for (int i = 0; i < 400 && !Progress.Owns(Job.Supporter); i++) Progress.Recruit(); string Now() => string.Join(" ", Progress.Team.Select(j => j?.ToString() ?? "-"));
        Ok("a draw brings Evamor", Progress.Owns(Job.Supporter)); Progress.Team = new Job?[] { Job.Warrior, Job.Supporter, Job.Supporter, null, Job.Healer }; Ok($"she stands in a team only once ({Now()})", Now() == "Warrior Supporter - - Healer - -");
        Progress.Seat(4, Job.Supporter); Again(); Ok($"set on another place she changes with whoever stands there ({Now()})", Now() == "Warrior Healer - - Supporter - -");
        Progress.Seat(4, Job.Supporter); Progress.Seat(2, Job.Warrior); Ok($"set on her own place she stays, and nobody else stands twice either ({Now()})", Now() == "- Healer Warrior - Supporter - -");
    }

    static void Draws()
    {
        const int Times = 20000; Start("draws"); Put(Saved(tickets: Times, version: 2)); Progress.Wish = Job.Healer;          // a later version: nothing is written, so so many draws take no time
        var shares = Progress.Chances; Ok($"the shares of all {shares.Count} results are 1 together", Math.Abs(shares.Sum(x => x.share) - 1) < 1e-4f && shares.All(x => x.share > 0)); int[] seen = new int[shares.Count], start = { Progress.Coins, Progress.Books, Amounts.Built.Sum(Progress.Shards) };
        int early = 0, sure = 0, shards = 0, coins = 0, books = 0, unknown = 0, since = 0, longest = 0; bool counted = true;
        for (int i = 0; i < Times / 10; i++)
        {
            if (Progress.Recruit(10) is not { Count: 10 } ten) { counted = false; break; }
            foreach (var d in ten)
            {
                since++; longest = Math.Max(longest, since); if (d.sure && since != Amounts.SureAfter || !d.sure && since == Amounts.SureAfter) counted = false; if (d.rank == 3) since = 0; shards += d.shards; if (d.gives is { } g) { if (g.what == Reward.Of.Coins) coins += g.amount; else books += g.amount; }
                if (d.sure) { sure++; continue; } early++; int k = shares.FindIndex(x => x.rank == d.rank && x.hero == d.hero && x.shards == d.shards && x.gives?.what == d.gives?.what && x.gives?.amount == d.gives?.amount); if (k < 0) unknown++; else seen[k]++;
            }
            counted &= Progress.UntilSure == Amounts.SureAfter - since;
        }
        Ok($"{Times} draws, ten at once: each takes one ticket, the great one comes at the latest with draw {Amounts.SureAfter} ({longest}, {sure} times), the count is right", counted && longest == Amounts.SureAfter && sure > 0 && Progress.Tickets == 0 && Progress.Recruit() == null);
        // The guaranteed one comes only after draws that were not great, so a plain draw is judged without the last one of each such row.
        Ok($"every result comes as often as its share says: {string.Join(", ", shares.Select((x, i) => $"{x.hero?.ToString() ?? x.gives?.what.ToString()} {100.0 * seen[i] / early:0.0} of {100 * x.share:0.0} %"))}", unknown == 0 && shares.Select((x, i) => Math.Abs(seen[i] - early * (double)x.share) <= 5 * Math.Sqrt(early * x.share * (1 - x.share))).All(x => x));
        Ok($"all of it has arrived: {shards} shards, {coins} coins, {books} books", Amounts.Built.Sum(Progress.Shards) - start[2] == shards && Progress.Coins - start[0] == coins && Progress.Books - start[1] == books);
        foreach (int count in new[] { 3, 7 })
        {
            var n = new int[count]; bool inside = true; for (int i = 0; i < Times; i++) { int k = Progress.Pick(count); if (k < 0 || k >= count) inside = false; else n[k]++; }
            Ok($"a pick out of {count} is even: {string.Join(" ", n)}", inside && Even(n, Times));
        }
        Start("draw"); string Line(Drawn d) => $"{d.rank} {d.hero} {d.shards} {d.gives?.what} {d.gives?.amount} {d.fresh} {d.sure}";
        Ok("not more than the tickets, none, or eleven at once", Progress.Recruit(4) == null && Progress.Recruit(0) == null && Progress.Recruit(11) == null && Progress.Tickets == 3 && Progress.Drawings.Count == 0);
        var made = Progress.Recruit(3); Again(); var past = Progress.Drawings;
        Ok("three draws are saved, with the count and the history, the newest first", made is { Count: 3 } && Progress.Tickets == 0 && past.Count == 3 && past.Select(Line).SequenceEqual(made.AsEnumerable().Reverse().Select(Line)) && past[0].at == now && Progress.UntilSure == Amounts.SureAfter - made.AsEnumerable().Reverse().TakeWhile(d => d.rank < 3).Count());
        Ok("one free draw a day, one at a time, without a ticket", Progress.FreeDraw && Progress.Recruit(2, true) == null && Progress.Recruit(1, true) is { Count: 1 } && !Progress.FreeDraw && Progress.Recruit(1, true) == null && Progress.Tickets == 0);
        Again(); bool again = Progress.FreeDraw; now = now.AddDays(1); Ok("the next day there is a new one", !again && Progress.FreeDraw);
        Progress.Wish = Job.Warrior; Again(); Ok("whom the player looks for is kept", Progress.Wish == Job.Warrior); Progress.Wish = Job.Ranger; Ok("nobody who is not built can be looked for", Progress.Wish == Job.Warrior);
        Put(Saved(tickets: 100, more: ",\"draws\":{\"since\":29}")); Ok("the guaranteed one", Progress.UntilSure == 1 && Progress.Recruit() is { } last && last[0].sure && last[0].rank == 3 && Progress.UntilSure == Amounts.SureAfter);
        for (int i = 0; i < 9; i++) Progress.Recruit(10); Ok($"the history keeps the last {Amounts.DrawsKept}", Progress.Drawings.Count == Amounts.DrawsKept);
        Put(Saved(more: ",\"draws\":{\"since\":-4,\"wish\":7,\"past\":[3,{\"at\":\"x\"},{\"at\":5,\"rank\":9,\"hero\":\"nobody\"},{\"at\":5,\"rank\":2,\"hero\":\"healer\",\"shards\":10}]}")); Ok("wrong values in it do no harm", Progress.UntilSure == Amounts.SureAfter && Progress.Drawings.Count == 1 && Progress.Recruit(3) != null && Progress.Drawings.Count == 4);
    }

    static void Stars_()
    {
        Start("stars"); int all = 0; for (int n = 1; n <= Amounts.StarsMost; n++) all += Amounts.StarShards * n;
        Put(Saved(more: $",\"heroes\":{{\"warrior\":{{\"level\":3,\"shards\":{all + 5}}},\"healer\":{{\"level\":1,\"shards\":19}}}}")); bool good = Progress.Stars(Job.Warrior) == 0; int paid = 0;
        for (int n = 1; n <= Amounts.StarsMost; n++) { int cost = Progress.StarCost(Job.Warrior); paid += cost; good &= cost == Amounts.StarShards * n && Progress.RaiseStar(Job.Warrior) && Progress.Stars(Job.Warrior) == n; }
        Again(); Ok($"{Amounts.StarsMost} stars cost {paid} shards and are saved", good && paid == all && Progress.Stars(Job.Warrior) == Amounts.StarsMost && Progress.Shards(Job.Warrior) == 5 && Progress.Level(Job.Warrior) == 3);
        Ok("no star beyond the last, without the shards, or for nobody", Progress.StarCost(Job.Warrior) == 0 && !Progress.RaiseStar(Job.Warrior) && !Progress.RaiseStar(Job.Healer) && Progress.Stars(Job.Healer) == 0 && !Progress.RaiseStar(Job.Ranger));
        Put(Saved(more: ",\"heroes\":{\"warrior\":{\"level\":3,\"shards\":0,\"stars\":77}}")); Ok("too many stars in the file count as the most", Progress.Stars(Job.Warrior) == Amounts.StarsMost);
    }
    /// <summary>Within five times the usual spread: a fair pick is outside this about once in a million runs.</summary>
    static bool Even(int[] got, int times) { double p = 1.0 / got.Length, spread = Math.Sqrt(times * p * (1 - p)); return got.All(n => Math.Abs(n - times * p) <= 5 * spread); }

    static void Days()
    {
        Start("days"); DateTime Day(int d, int hour, int minute = 0) => new(2026, 12, d, hour, minute, 0);
        Ok("the gift gives 200 coins and 1 book, once", Progress.GiftReady && Progress.TakeGift() && !Progress.GiftReady && !Progress.TakeGift() && Purse() == "1200/100/3/6");
        StoryRun.MarkRead(0); StoryRun.Fight(0); StoryRun.Cleared(1); StoryRun.Cleared(2); StoryRun.Quit();
        now = Day(28, 3, 59); Ok("at 03:59 it is still the same day", !Progress.GiftReady && M("daily_rounds").have == 2);
        now = Day(28, 4); Ok("at 04:00 a new day begins: gift and daily missions", Progress.GiftReady && M("daily_rounds").have == 0 && Progress.TakeGift());
        StoryRun.Fight(0); StoryRun.Cleared(1); StoryRun.Quit(); var purse = Purse();
        now = Day(25, 12); Again(); Ok("the clock set back: no second gift and no fresh missions", !Progress.GiftReady && !Progress.TakeGift() && M("daily_rounds").have == 1 && Purse() == purse);
        now = Day(28, 12); Again(); Ok("set right again: still none", !Progress.GiftReady && M("daily_rounds").have == 1);
        now = new DateTime(2028, 1, 1, 12, 0, 0); Ok("set far ahead: that day has its own", Progress.TakeGift() && M("daily_rounds").have == 0);
        now = Day(29, 12); Again(); Ok("and back: nothing right away", !Progress.GiftReady);
        now = Day(29, 23); Again(); Ok("nor later that day", !Progress.GiftReady);
        now = Day(30, 4); Again(); Ok("but no longer than one day: the next one is a new day", Progress.GiftReady && M("daily_rounds").have == 0 && Progress.TakeGift() && !Progress.GiftReady);
        now = Day(31, 4); Ok("and from then on as usual", Progress.GiftReady);
    }

    /// <summary>The gift by mail: an old save, claiming once, claim all, delete, and letters that run out.</summary>
    static void Letters_()
    {
        Start("letters"); now = new DateTime(2026, 12, 10, 12, 0, 0); int number = (int)(now.AddHours(-Amounts.DayStarts).Ticks / TimeSpan.TicksPerDay);
        Put(Saved(more: $",\"mail\":[\"welcome\"],\"day\":{{\"number\":{number},\"gift\":true}}"));
        Ok("a save from before that claimed today's gift gets no letter for it", Progress.Mail.Count == 1 && Welcome.taken && !Progress.TakeGift() && !Progress.TakeAll() && Purse() == "1000/100/3/5");
        Start("letters-old"); Put(Saved(more: $",\"day\":{{\"number\":{number},\"gift\":false}}"));
        Ok("one that had not claimed it gets the letter, once", Progress.Mail.Count == 2 && Progress.Mail.Count == 2 && Progress.GiftReady);
        now = now.AddDays(1); Ok("a gift not claimed is still there the next day, beside the new one", Progress.Mail.Count == 3);
        Ok("delete removes nothing that is not claimed", !Progress.DeleteRead() && Progress.Mail.Count == 3);
        var old = Progress.Mail[1]; Ok("claim all takes every letter, once", Progress.TakeAll() && !Progress.TakeAll() && !Progress.Take(old) && Purse() == "1900/100/6/7");
        Ok("delete removes the claimed ones", Progress.DeleteRead() && Progress.Mail.Count == 0 && !Progress.Take(old)); Again();
        Ok("and they stay away after a new start, with nothing to claim again", Progress.Mail.Count == 0 && !Progress.GiftReady && Purse() == "1900/100/6/7");
        now = now.AddDays(1); var first = Progress.Mail[0].id; now = now.AddDays(Amounts.GiftStays - 1); bool held = Progress.Mail.Any(l => l.id == first); now = now.AddDays(1);
        Ok($"a letter stays {Amounts.GiftStays} days and then is gone", held && !Progress.Mail.Any(l => l.id == first));
    }

    /// <summary>The mission gives what it promises, and only once.</summary>
    static bool Gave(string id)
    {
        var r = M(id).reward[0]; int Of() => r.what switch { Reward.Of.Coins => Progress.Coins, Reward.Of.Gems => Progress.Gems, Reward.Of.Tickets => Progress.Tickets, _ => Progress.Books };
        int had = Of(); return Progress.Take(M(id)) && !Progress.Take(M(id)) && Of() == had + r.amount;
    }

    /// <summary>Whoever only plays the story, each chapter once, and takes the welcome letter can raise three heroes to level 2 before chapter 2 and so on to level 30, the highest, before chapter 30.</summary>
    static void Pace_()
    {
        Start("pace"); Progress.Take(Welcome); int coins = Progress.Coins, books = Progress.Books; string way = ""; bool enough = true;
        for (int c = 0; c < StoryRun.Chapters; c++)
        {
            if (c > 0 && c < Amounts.Top) { coins -= 3 * Amounts.RaiseCoins * c; books -= 3 * (1 + c / Amounts.BookEvery); enough &= coins >= 0 && books >= 0; way += $" {coins}/{books}"; }
            int had = Progress.Coins, shelf = Progress.Books; StoryRun.MarkRead(c); StoryRun.Fight(c); for (int r = 1; r <= StoryRun.Rounds(c); r++) StoryRun.Cleared(r); coins += Progress.Coins - had; books += Progress.Books - shelf;
        }
        Ok($"the story alone raises three heroes in step with its chapters (coins/books left before chapters 2 to {Amounts.Top}:{way})", enough);
    }

    static void Missions_()
    {
        Start("missions"); Put(Saved(1000, 100, 0, 5));
        Ok("the daily missions and the one for once", Progress.Missions.Count == 5 && Progress.Missions.Count(m => m.daily) == 4 && Progress.Missions.All(m => m.have == 0 && !m.taken && m.reward.Count == 1));
        Ok("a mission that is not done cannot be taken", !Progress.Take(M("daily_rounds")) && !Progress.Take(M("daily_all")) && !Progress.Take(M("once_first_chapter")) && Purse() == "1000/100/0/5");
        StoryRun.MarkRead(0); Ok("the first chapter is read: its reward, once", M("once_first_chapter").have == 1 && Gave("once_first_chapter"));
        StoryRun.Fight(0); StoryRun.Cleared(1); StoryRun.Cleared(2); StoryRun.Cleared(3); StoryRun.MarkRead(1); StoryRun.Fight(1); StoryRun.Cleared(1); Ok("four rounds are not five", M("daily_rounds").have == 4 && !Progress.Take(M("daily_rounds")));
        StoryRun.Cleared(2); StoryRun.Cleared(3); StoryRun.Cleared(4); StoryRun.Cleared(5);
        var rounds = M("daily_rounds"); int coins = Progress.Coins;
        Ok("five rounds: 200 coins, once", rounds.have == 5 && Progress.Take(rounds) && rounds.taken && !Progress.Take(rounds) && !Progress.Take(M("daily_rounds")) && Progress.Coins == coins + 200);
        int books = Progress.Books; Ok("a giant: 1 book, once", M("daily_giant").have == 1 && Progress.Take(M("daily_giant")) && !Progress.Take(M("daily_giant")) && Progress.Books == books + 1);
        Ok("all three are not all while one is missing", M("daily_all").have == 2 && !Progress.Take(M("daily_all")));
        Progress.Raise(Job.Warrior); coins = Progress.Coins; Ok("a raised hero: 100 coins", Progress.Take(M("daily_raise")) && Progress.Coins == coins + 100);
        Ok("all three taken: its reward, once", Gave("daily_all"));
        Again(); Ok("taken stays taken after a new start", Progress.Missions.All(m => m.taken));
        var old = M("daily_rounds"); now = now.AddDays(1); Ok("the next day the daily ones are new, the one for once stays taken", !Progress.Take(old) && Progress.Missions.Count(m => m.daily && !m.taken && m.have == 0) == 4 && M("once_first_chapter").taken);
        coins = Progress.Coins; int tickets = Progress.Tickets; var letter = Welcome; Ok("the welcome letter: 3 tickets and 500 coins, once", !letter.taken && Progress.Take(letter) && letter.taken && !Progress.Take(letter) && Progress.Tickets == tickets + 3 && Progress.Coins == coins + 500);
        Again(); Ok("also after a new start", Welcome.taken && !Progress.Take(Welcome));
    }

    static void Story()
    {
        Start("story"); var ended = new List<string>(); void Hear(int c, bool won, IReadOnlyList<Reward> got) => ended.Add($"{c} {won} {string.Join(" ", got.Select(r => r.what + " " + r.amount))}");
        StoryRun.Ended += Hear;
        Ok("102 chapters, the first fight has 3 rounds, the others 5", StoryRun.Chapters == 102 && StoryRun.Rounds(0) == 3 && StoryRun.Rounds(1) == 5 && StoryRun.Rounds(101) == 5);
        Ok("only the first chapter is open, and it is not read", StoryRun.Open(0) && !StoryRun.Open(1) && !StoryRun.Open(-1) && !StoryRun.Open(102) && !StoryRun.Read(0) && !StoryRun.Fight(0) && !StoryRun.On);
        StoryRun.MarkRead(1); Ok("a chapter that is not open cannot be read or fought", !StoryRun.Read(1) && !StoryRun.Fight(1));
        StoryRun.MarkRead(0); Ok("read: its fight starts", StoryRun.Read(0) && StoryRun.Fight(0) && StoryRun.On && StoryRun.Chapter == 0);
        StoryRun.Lost(); Ok("lost at once: nothing is taken or given, the next chapter stays shut", ended.LastOrDefault() == "0 False " && !StoryRun.On && !StoryRun.Won(0) && !StoryRun.Open(1) && Purse() == "1000/100/3/5");
        StoryRun.Fight(0); StoryRun.Cleared(1); StoryRun.Cleared(2); StoryRun.Lost(); Ok("lost after two rounds: what they gave stays", ended.LastOrDefault() == "0 False Coins 100" && Progress.Coins == 1100 && !StoryRun.Won(0));
        StoryRun.Fight(0); for (int r = 1; r <= 3; r++) StoryRun.Cleared(r);
        Ok("won: the next chapter is open", ended.LastOrDefault() == "0 True Coins 150" && !StoryRun.On && StoryRun.Won(0) && StoryRun.Open(1) && !StoryRun.Open(2) && Progress.Coins == 1250);
        int heard = ended.Count; StoryRun.Cleared(4); StoryRun.Lost(); Ok("after its end a fight says nothing more", ended.Count == heard && Progress.Coins == 1250);
        Ok("the second chapter has to be read first", !StoryRun.Fight(1)); StoryRun.MarkRead(1); StoryRun.Fight(1); for (int r = 1; r <= 5; r++) StoryRun.Cleared(r);
        Ok("the first win of a fight with a giant: coins, 3 books and 10 gems", ended.LastOrDefault() == "1 True Coins 500 Gems 10 Books 3" && Purse() == "1750/110/3/8" && StoryRun.Open(2) && !StoryRun.Open(3));
        StoryRun.Fight(1); for (int r = 1; r <= 5; r++) StoryRun.Cleared(r);
        Ok("won again: the coins and one book, but no gems", ended.LastOrDefault() == "1 True Coins 250 Books 1" && Purse() == "2000/110/3/9");
        Again(); Ok("read and won are saved", StoryRun.Read(0) && StoryRun.Read(1) && !StoryRun.Read(2) && StoryRun.Won(0) && StoryRun.Won(1) && !StoryRun.Won(2) && StoryRun.Open(2));
        for (int c = 2; c < StoryRun.Chapters; c++) { StoryRun.MarkRead(c); StoryRun.Fight(c); for (int r = 1; r <= StoryRun.Rounds(c); r++) StoryRun.Cleared(r); }
        Ok("one after the other to the last", StoryRun.Won(StoryRun.Chapters - 1) && !StoryRun.Open(StoryRun.Chapters));
        StoryRun.Ended -= Hear;
    }
}
