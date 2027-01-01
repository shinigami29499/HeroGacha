using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

/// <summary>Something the player gets or pays.</summary>
public readonly struct Reward
{
    public enum Of { Coins, Gems, Tickets, Books }
    public readonly Of what; public readonly int amount;
    public Reward(Of what, int amount) { this.what = what; this.amount = amount; }
}

/// <summary>A mission, found by its id; the screens have the words. daily: it starts again every day.</summary>
public class Mission
{
    public readonly string id; public readonly bool daily; public readonly int need; public IReadOnlyList<Reward> reward => gives(); readonly Func<IReadOnlyList<Reward>> gives;
    public int have { get; internal set; } public bool taken { get; internal set; }
    internal Mission(string id, bool daily, int need, Func<IReadOnlyList<Reward>> gives) { this.id = id; this.daily = daily; this.need = need; this.gives = gives; }
}

/// <summary>A letter in the mail, found by its id. kind: which words it has ("mail.{kind}.title"). The daily gift comes as a letter of its own each day: day is the day it was sent (0: a letter without a date, which stays until it is deleted).</summary>
public class Letter
{
    public readonly string id, kind; public readonly IReadOnlyList<Reward> reward; public readonly int day; public bool taken { get; internal set; } public bool read { get; internal set; }
    /// <summary>When it was sent and when it is gone, in local time; only for a letter with a day.</summary>
    public DateTime Sent => new DateTime(day * TimeSpan.TicksPerDay).AddHours(Amounts.DayStarts);
    public DateTime Ends => Sent.AddDays(Amounts.GiftStays);
    internal Letter(string id, IReadOnlyList<Reward> reward, string kind = null, int day = 0) { this.id = id; this.reward = reward; this.kind = kind ?? id; this.day = day; }
}

/// <summary>Something the shop sells, found by its id. price: coins or gems.</summary>
public class Good
{
    public readonly string id; public readonly Reward price; public readonly IReadOnlyList<Reward> gives;
    internal Good(string id, Reward price, IReadOnlyList<Reward> gives) { this.id = id; this.price = price; this.gives = gives; }
}

/// <summary>Everything the player has, saved in one file in one place. The file is the truth: it is held in memory as it was read, so what this version does not know stays in it.
/// Writing: a new file beside the saved one, flushed to the disk, then it takes the place of the saved one, and the one before stays as a copy. A file that cannot be understood is never written over, and one that cannot be opened is left alone.
/// Every call that spends changes and saves as one step: if it cannot be saved, nothing has happened.</summary>
public static partial class Progress
{
    /// <summary>The version of the saved file this code writes.</summary>
    public const int Version = 1;
    public const string FileName = "progress.json", CopyName = "progress.json.bak", NewName = "progress.json.tmp", BadName = "progress.json.bad";
    /// <summary>What Problem can say; the screens have the words. Copy: the saved file was missing or could not be read and the copy before it was taken. Newer: the file is of a later version of the game, nothing is saved.
    /// Unreadable: neither file could be understood, both are kept under other names and a new save was begun. Save: the last writing did not work, or a file could not be opened and nothing is saved this time.</summary>
    public const string Copy = "copy", Newer = "newer", Unreadable = "unreadable", NotSaved = "save";

    /// <summary>After anything below changed; the screens redraw.</summary>
    public static event Action Changed;

    /// <summary>Only for checks: another folder than the one of the game, and another clock.</summary>
    public static string Folder; public static Func<DateTime> Clock;
    /// <summary>Only for checks: how many times the file was written.</summary>
    public static int Saves { get; private set; }

    static Dictionary<string, object> doc; static string problem; static bool locked;          // locked: play on without writing
    static readonly string[] keys = Array.ConvertAll((Job[])Enum.GetValues(typeof(Job)), j => j.ToString().ToLowerInvariant());
    static readonly string[] money = { "coins", "gems", "tickets", "books" };          // in the order of Reward.Of
    static readonly UTF8Encoding utf = new(false, true);

    public static string Problem { get { Load(); return problem; } }

    /// <summary>Only for checks: forgets what is loaded; the next call reads the files again. It deletes nothing.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    public static void Reset() { doc = null; problem = null; locked = false; Saves = 0; Changed = null; }

    /// <summary>For checks and films: from now on this folder is the saved place, and the player in it is a new one. The files an earlier run left there are removed. Null: the folder of the game again.</summary>
    public static void Apart(string folder)
    {
        Folder = folder; Reset();
        if (folder != null && Directory.Exists(folder)) foreach (var file in Directory.GetFiles(folder, FileName + "*")) File.Delete(file);
    }

    /// <summary>Tells the screens. One that fails must not break what was just done, nor keep the others from hearing it.</summary>
    static void Tell() { if (Changed != null) foreach (Action one in Changed.GetInvocationList()) try { one(); } catch (Exception e) { Debug.LogError(e); } }

    public static int Coins => Have(Reward.Of.Coins);
    public static int Gems => Have(Reward.Of.Gems);
    public static int Tickets => Have(Reward.Of.Tickets);
    public static int Books => Have(Reward.Of.Books);
    static int Have(Reward.Of what) { Load(); return Int(doc, money[(int)what]); }

    // Heroes.
    static Dictionary<string, object> Heroes => Map(doc, "heroes");
    static Dictionary<string, object> Own(Job hero) { Load(); return Heroes.TryGetValue(keys[(int)hero], out var h) ? h as Dictionary<string, object> : null; }
    public static bool Owns(Job hero) => Own(hero) != null;
    /// <summary>0 if the player does not have this hero.</summary>
    public static int Level(Job hero) => Own(hero) is { } h ? Amounts.MaxAll ? Amounts.Top : Int(h, "level") : 0;
    public static int Shards(Job hero) => Own(hero) is { } h ? Int(h, "shards") : 0;

    static bool Stands(Job hero) => Owns(hero) && Array.IndexOf(Amounts.Built, hero) >= 0;
    static Job? Named(object name) { int i = name is string s ? Array.IndexOf(keys, s) : -1; return i >= 0 && Stands((Job)i) ? (Job)i : null; }

    /// <summary>Who stands on the home screen.</summary>
    public static Job HomeHero
    {
        get { Load(); return doc.TryGetValue("home", out var n) && Named(n) is { } j ? j : Amounts.Starts[0]; }
        set { Load(); if (!Stands(value) || HomeHero == value && doc.ContainsKey("home")) return; doc["home"] = keys[(int)value]; Keep(); }
    }

    /// <summary>The places of the team, Amounts.TeamMost of them; every hero stands once at most (owner, 30 December 2026: "do not allow 2 same hero in a team") and a place may be empty. Evamor stands in one entry and takes two places (Amounts.Places), so beside her one entry stays empty; whoever finds no place then, the last ones first, is left out. A team without anybody is not taken. A team saved while there were five places has the later ones empty.</summary>
    public static Job?[] Team
    {
        get { Load(); return Read(doc.TryGetValue("team", out var t) ? t as List<object> : null) ?? Usual(); }
        set
        {
            Load(); if (value == null) return; value = Held(value); var list = new List<object>(); bool any = false; var before = Team; var raw = doc.TryGetValue("team", out var t) ? t as List<object> : null;
            for (int i = 0; i < Amounts.TeamMost; i++) { string name = i < value.Length && value[i] is { } j && Stands(j) && !Twice(value, i, j) ? keys[(int)j] : null; any |= name != null; list.Add(name == null && before[i] == null && raw != null && i < raw.Count && raw[i] is string old && Named(old) == null ? old : name); }          // a hero this build cannot show keeps her key where nobody was put
            if (!any) return; doc["team"] = list; Touched(before, Team); Keep();
        }
    }

    /// <summary>A saved team as it can stand now; null: nobody of it can. A team from before 30 December 2026 may name a hero more than once: she stays at her first place, and somebody else the player has takes each of the others, so that
    /// nobody is left with half a team. The file keeps what it holds until the player changes the team.</summary>
    static Job?[] Read(List<object> names)
    {
        var team = new Job?[Amounts.TeamMost]; var again = new List<int>(); bool any = false;
        for (int i = 0; names != null && i < team.Length && i < names.Count; i++)
            if (Named(names[i]) is { } j) { if (Array.IndexOf(team, (Job?)j) >= 0) again.Add(i); else { team[i] = j; any = true; } }
        if (!any) return null;
        foreach (int i in again) team[i] = Free(team, i);
        return Held(team);
    }
    static Job?[] Usual()
    {
        var team = new Job?[Amounts.TeamMost]; int usual = Amounts.Team.Length;          // the later places stay empty until the player puts somebody there
        for (int i = 0; i < usual; i++) if (Stands(Amounts.Team[i])) team[i] = Amounts.Team[i];          // first everybody at her own place
        for (int i = 0; i < usual; i++) team[i] ??= Free(team, i);
        return team;
    }
    /// <summary>Somebody the player has who is not in this team yet: the usual one of this place, else one of the usual team, else any; null: there is nobody left.</summary>
    static Job? Free(Job?[] team, int place)
    {
        bool Out(Job j) => Stands(j) && Array.IndexOf(team, (Job?)j) < 0;
        if (place < Amounts.Team.Length && Out(Amounts.Team[place])) return Amounts.Team[place];
        foreach (var j in Amounts.Team) if (Out(j)) return j;
        foreach (var j in Amounts.Built) if (Out(j)) return j;
        return null;
    }
    /// <summary>This hero stands in the team already, before this place.</summary>
    static bool Twice(Job?[] team, int place, Job hero) => Array.IndexOf(team, (Job?)hero) < place;
    /// <summary>The team without those for whom there is no place beside Evamor, the last one first; she herself stays.</summary>
    static Job?[] Held(Job?[] team)
    {
        team = (Job?[])team.Clone(); for (int i = team.Length - 1; i >= 0 && Filled(team) > Amounts.TeamMost; i--) if (team[i] is { } j && Amounts.Places(j) == 1) team[i] = null; return team;
    }
    static int Filled(Job?[] team) { int n = 0; foreach (var j in team) if (j is { } hero) n += Amounts.Places(hero); return n; }
    /// <summary>So many of the Amounts.TeamMost places are taken.</summary>
    public static int Taken => Filled(Team);
    /// <summary>The player has this hero, who is not in the team yet, and there is room.</summary>
    public static bool Fits(Job hero) { var team = Team; return Stands(hero) && Array.IndexOf(team, (Job?)hero) < 0 && Filled(team) + Amounts.Places(hero) <= Amounts.TeamMost; }
    /// <summary>The hero comes into the team; where everybody stands follows from who is in it (Formation.Stand). False: she is in it already, or there is no room.</summary>
    public static bool Join(Job hero) { if (!Fits(hero)) return false; var team = Team; team[Array.IndexOf(team, null)] = hero; Team = team; return true; }
    /// <summary>The hero leaves the team. False: she is not in it, or nobody would be left.</summary>
    public static bool Leave(Job hero) { var team = Team; int at = Array.IndexOf(team, (Job?)hero); if (at < 0 || !Array.Exists(team, j => j is { } other && other != hero)) return false; team[at] = null; Team = team; return true; }
    /// <summary>Puts a hero into a place of the team, or nobody. A hero who stands elsewhere changes places.</summary>
    public static void Seat(int place, Job? hero)
    {
        var team = Team; if (hero is { } one) for (int i = 0; i < team.Length; i++) if (i != place && team[i] == one) team[i] = team[place];
        team[place] = hero; Team = team;
    }
    /// <summary>The team as the fight takes it: the empty places left out.</summary>
    internal static Job[] Fielded() { var all = new List<Job>(); foreach (var j in Team) if (j is { } hero) all.Add(hero); return all.ToArray(); }

    /// <summary>Is there a next level for this hero: the player has it and it is not at the top.</summary>
    public static bool CanGrow(Job hero) { int l = Level(hero); return l >= 1 && l < Amounts.Top; }
    /// <summary>What the next level costs; nothing if there is none or upgrades are free.</summary>
    public static (int coins, int books) RaiseCost(Job hero) { int l = Level(hero); return !CanGrow(hero) || Amounts.FreeUpgrades ? (0, 0) : (Amounts.RaiseCoins * l, 1 + l / Amounts.BookEvery); }

    public static bool Raise(Job hero)
    {
        Today(); var (coins, books) = RaiseCost(hero); if (!CanGrow(hero) || Coins < coins || Books < books) return false;
        return Step(() => { Pay(Reward.Of.Coins, coins); Pay(Reward.Of.Books, books); var h = Own(hero); h["level"] = (long)(Int(h, "level") + 1); Count("raises"); });
    }

    static readonly RandomNumberGenerator dice = RandomNumberGenerator.Create(); static readonly byte[] rolled = new byte[4];
    /// <summary>A number from 0 to count - 1, every one with the same chance: a roll above the last full round of count numbers is thrown away. The fight's own chance is not touched.</summary>
    internal static int Pick(int count)
    {
        ulong fair = (1UL << 32) / (ulong)count * (ulong)count; uint roll;
        do { dice.GetBytes(rolled); roll = BitConverter.ToUInt32(rolled, 0); } while (roll >= fair);
        return (int)(roll % (uint)count);
    }

    // Missions.
    static readonly Mission[] missions =
    {
        new("daily_rounds", true, Amounts.MissionRounds, () => Amounts.ForRounds), new("daily_giant", true, Amounts.MissionGiants, () => Amounts.ForGiant), new("daily_raise", true, Amounts.MissionRaises, () => Amounts.ForRaise),
        new("daily_all", true, 3, () => Amounts.ForAll), new("once_first_chapter", false, 1, () => Amounts.ForFirstChapter),
    };
    public static IReadOnlyList<Mission> Missions { get { Today(); Count_(); return missions; } }

    static void Count_()
    {
        var day = Map(doc, "day"); var done = List_(day, "taken"); var once = List_(doc, "taken"); int all = 0;
        for (int i = 0; i < missions.Length; i++) { var m = missions[i]; m.taken = (m.daily ? done : once).Contains(m.id); if (i < 3 && m.taken) all++; }
        missions[0].have = Math.Min(missions[0].need, Int(day, "rounds")); missions[1].have = Math.Min(missions[1].need, Int(day, "giants")); missions[2].have = Math.Min(missions[2].need, Int(day, "raises"));
        missions[3].have = all; missions[4].have = Listed("read", 0) ? 1 : 0;
    }

    public static bool Take(Mission m)
    {
        if (m == null) return false; Today(); Count_(); Mission own = null; foreach (var x in missions) if (x.id == m.id) own = x;
        if (own == null || own.taken || own.have < own.need) return false;
        bool done = Step(() => { List_(own.daily ? Map(doc, "day") : doc, "taken").Add(own.id); Give(own.reward); }); Count_(); return done;
    }

    // Mail. In the file: "daily", the days whose gift letter is still in the box; "mail", the claimed letters; "seen", the opened ones; "gone", the deleted ones that have no day.
    const string GiftId = "gift:";
    public static IReadOnlyList<Letter> Mail { get { Today(); return Letters(); } }

    /// <summary>The letters in the box: the daily gifts, the newest first, then the others.</summary>
    static List<Letter> Letters()
    {
        List<object> taken = List_(doc, "mail"), seen = List_(doc, "seen"), gone = List_(doc, "gone"); var days = new List<int>(); foreach (var x in List_(doc, "daily")) if (x is long n && !days.Contains((int)n)) days.Add((int)n);
        days.Sort((a, b) => b - a); var all = new List<Letter>(); foreach (var n in days) all.Add(new Letter(GiftId + n, Amounts.Gift, "gift", n));
        foreach (var l in Amounts.Mail) if (!gone.Contains(l.id)) all.Add(new Letter(l.id, l.reward));
        foreach (var l in all) { l.taken = taken.Contains(l.id); l.read = l.taken || seen.Contains(l.id); }
        return all;
    }
    static Letter Held(Letter l) { if (l == null) return null; Today(); return Letters().Find(x => x.id == l.id); }

    public static bool Take(Letter l)
    {
        var own = Held(l); if (own == null || own.taken) return false;
        bool done = Step(() => { List_(doc, "mail").Add(own.id); Give(own.reward); }); l.taken = List_(doc, "mail").Contains(own.id); return done;
    }

    /// <summary>Every letter that is not claimed yet, as one step.</summary>
    public static bool TakeAll()
    {
        var due = Mail is List<Letter> all ? all.FindAll(x => !x.taken) : new(); if (due.Count == 0) return false;
        return Step(() => { foreach (var l in due) { List_(doc, "mail").Add(l.id); Give(l.reward); } });
    }

    /// <summary>The letter was opened.</summary>
    public static void Open_(Letter l) { var own = Held(l); if (own == null || own.read) return; List_(doc, "seen").Add(own.id); own.read = l.read = true; Keep(); }

    /// <summary>Takes the claimed letters out of the box. One that is not claimed stays.</summary>
    public static bool DeleteRead()
    {
        var done = Mail is List<Letter> all ? all.FindAll(x => x.taken) : new(); if (done.Count == 0) return false;
        return Step(() => { foreach (var l in done) Remove_(l); });
    }
    /// <summary>Takes this one letter out of the box, if it is claimed.</summary>
    public static bool Delete(Letter l) { var own = Held(l); return own != null && own.taken && Step(() => Remove_(own)); }
    static void Remove_(Letter l) { if (l.day == 0) List_(doc, "gone").Add(l.id); else Drop(l.day); }

    static void Drop(int day) { List_(doc, "daily").RemoveAll(x => x is long n && n == day); List_(doc, "mail").Remove(GiftId + day); List_(doc, "seen").Remove(GiftId + day); }

    /// <summary>The letters of the day: those that are too old go, and once a day the gift is sent. A save from before the gift came by mail that had claimed it that day gets none for that day.</summary>
    static void Post()
    {
        var day = Map(doc, "day"); int today = Int(day, "number");
        foreach (var x in List_(doc, "daily").ToArray()) if (x is long n && (n > today || today - n >= Amounts.GiftStays)) Drop((int)n);          // n > today: sent while the clock was far ahead
        if (day.TryGetValue("sent", out var s) && s is true) return;
        if (!(day.TryGetValue("gift", out var g) && g is true) && !List_(doc, "daily").Contains((long)today)) List_(doc, "daily").Add((long)today);
        day["sent"] = day["gift"] = true; Save();          // "gift" stays set, so that an older version of the game does not give it a second time
    }

    // Shop.
    public static IReadOnlyList<Good> Shop => Amounts.Shop;

    public static bool Buy(Good g)
    {
        if (g == null) return false; Load(); Good own = null; foreach (var x in Amounts.Shop) if (x.id == g.id) own = x;
        if (own == null || Have(own.price.what) < own.price.amount) return false;
        return Step(() => { Pay(own.price.what, own.price.amount); Give(own.gives); });
    }

    // The daily gift: the letter of today.
    static Letter Todays { get { Today(); return Letters().Find(l => l.day != 0 && l.day == Int(Map(doc, "day"), "number")); } }
    public static bool GiftReady => Todays is { taken: false };
    public static bool TakeGift() => Take(Todays);

    // Story: which chapters are read and which fights are won.
    internal static bool Listed(string list, int chapter) { Load(); foreach (var x in List_(doc, list)) if (x is long n && n == chapter) return true; return false; }
    internal static void Mark(string list, int chapter) { if (Listed(list, chapter)) return; List_(doc, list).Add((long)chapter); Keep(); }

    /// <summary>A round of the story fight is cleared: what it gives, saved at once, together with the fight being won if it was the last one. A giant gives books every time, more of them the first time (coordinator, 28 December 2026); its gems and its extra coins come only once, and never again after the fight has been won.
    /// If it cannot be saved the player keeps it, and it is written with the next change.</summary>
    internal static List<Reward> RoundCleared(int chapter, int round, bool last)
    {
        Today(); var got = Pays(chapter, round, out bool giant, out bool first);
        if (first) List_(doc, "prizes").Add((long)Prize(chapter, round));
        Give(got); Count("rounds"); if (giant) Count("giants"); if (last && !Listed("won", chapter)) List_(doc, "won").Add((long)chapter); Keep(); return got;
    }

    static int Prize(int chapter, int round) => chapter * 1000 + round;          // one giant of one fight
    static List<Reward> Pays(int chapter, int round, out bool giant, out bool first)
    {
        int paid = Math.Min(chapter, Amounts.Top - 1); giant = round % Amounts.GiantEvery == 0; first = giant && !Listed("won", chapter) && !Listed("prizes", Prize(chapter, round));
        var got = new List<Reward> { new(Reward.Of.Coins, Amounts.RoundCoins + (first ? Amounts.FirstCoins * paid + (paid >= Amounts.LateFrom ? Amounts.LateCoins * (paid + 1) : 0) : 0)) }; if (giant) got.Add(new(Reward.Of.Books, first ? Amounts.GiantFirst * (1 + (paid + 1) / Amounts.BookEvery) : Amounts.GiantBooks)); if (first) got.Add(new(Reward.Of.Gems, Amounts.GiantGems)); return got;
    }
    /// <summary>What all rounds of this fight would give if it were won now, in the order of Reward.Of. Gives nothing.</summary>
    public static int[] Ahead(int chapter) { Load(); var sum = new int[4]; for (int n = 1; n <= StoryRun.Rounds(chapter); n++) foreach (var r in Pays(chapter, n, out _, out _)) sum[(int)r.what] += r.amount; return sum; }

    // Changing.
    static void Give(IReadOnlyList<Reward> rewards) { foreach (var r in rewards) doc[money[(int)r.what]] = (long)Sum(Int(doc, money[(int)r.what]), r.amount); }
    static void Pay(Reward.Of what, int amount) => doc[money[(int)what]] = (long)Math.Max(0, Int(doc, money[(int)what]) - amount);
    static void Count(string what) { var day = Map(doc, "day"); day[what] = (long)Sum(Int(day, what), 1); }
    static int Sum(int a, int b) => (int)Math.Max(0L, Math.Min(Amounts.Max, (long)a + b));

    /// <summary>Change and save as one step: if it cannot be saved, the change is taken back.</summary>
    static bool Step(Action change)
    {
        Load(); var before = SaveText.Write(doc); change();
        if (Save()) { Tell(); return true; }
        doc = SaveText.Read(before); Tell(); return false;
    }

    /// <summary>For what costs nothing: it stays even if it cannot be written now.</summary>
    static void Keep() { Save(); Tell(); }

    // The day. number: the day that the daily things belong to. back: the day the clock showed when it was first seen to be behind that one; 0: it is not behind.
    static int Now() { var now = (Clock?.Invoke() ?? DateTime.Now).AddHours(-Amounts.DayStarts); return (int)(now.Ticks / TimeSpan.TicksPerDay); }

    /// <summary>Starts a new day if one has begun. A clock that is set back gives nothing new; if it stays behind (it was far ahead by mistake), the next day it shows starts afresh, so nobody waits longer than one day.</summary>
    static void Today() { Turn(); Post(); }
    static void Turn()
    {
        Load(); var day = Map(doc, "day"); int today = Now(), at = Int(day, "number"), back = Int(day, "back");
        if (today == at) { if (back == 0) return; day["back"] = 0L; }
        else if (today < at && (back == 0 || today < back)) day["back"] = (long)today;
        else if (today < at && today == back) return;
        else { day["number"] = (long)today; day["back"] = 0L; day["gift"] = false; day["sent"] = false; day["draw"] = false; day["rounds"] = 0L; day["giants"] = 0L; day["raises"] = 0L; day["taken"] = new List<object>(); }
        Save();
    }

    // The files.
    static string At(string name) => Path.Combine(Folder ?? Application.persistentDataPath, name);
    static Dictionary<string, object> Hero() => new() { { "level", 1L }, { "shards", 0L } };

    static Dictionary<string, object> Fresh()
    {
        var all = new Dictionary<string, object> { { "version", (long)Version }, { "coins", (long)Amounts.Coins }, { "gems", (long)Amounts.Gems }, { "tickets", (long)Amounts.Tickets }, { "books", (long)Amounts.Books } };
        var heroes = new Dictionary<string, object>(); foreach (var j in Amounts.Given) heroes[keys[(int)j]] = Hero(); all["heroes"] = heroes; return all;
    }

    /// <summary>What is at a place. Shut: there is something that cannot be opened, so nothing is known about it. Broken: it was read and is not a whole saved file.</summary>
    enum Found { Nothing, Whole, Broken, Shut }

    static Found Open(string path, out Dictionary<string, object> all)
    {
        all = null; byte[] bytes;
        try { bytes = File.ReadAllBytes(path); }
        catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException) { return Found.Nothing; }
        catch (Exception e) { Debug.LogError(e); return Found.Shut; }
        try
        {
            var read = SaveText.Read(utf.GetString(bytes));
            if (read == null || !(read.TryGetValue("version", out var v) && (v is long n && n >= 1 || v is SaveText.Raw r && r.Value > Version))) return Found.Broken;
            all = read; return Found.Whole;
        }
        catch (Exception e) { Debug.LogError(e); return Found.Broken; }
    }

    /// <summary>Gives a file that cannot be understood another name, one that is still free. False: it could not be moved.</summary>
    static bool Aside(string path)
    {
        try { var bad = At(BadName); for (int i = 2; File.Exists(bad) || Directory.Exists(bad); i++) bad = At(BadName + i); File.Move(path, bad); return true; }
        catch (Exception e) { Debug.LogError(e); return false; }
    }

    static bool Later(Dictionary<string, object> all) => all["version"] is not long n || n > Version;

    static void Load()
    {
        if (doc != null) return; problem = null; locked = false; string real = At(FileName), copy = At(CopyName); bool restore = false;
        var first = Open(real, out var read);
        if (first != Found.Whole)
        {
            var second = Open(copy, out var spare);
            if (first == Found.Shut || second == Found.Shut) { read = spare; locked = true; problem = NotSaved; }          // a passing fault: play on, move and write nothing
            else if (second == Found.Whole) { read = spare; problem = Copy; restore = first == Found.Nothing || Aside(real); locked = !restore; }
            else if (first == Found.Broken || second == Found.Broken)
            {
                problem = Unreadable; restore = first == Found.Nothing || Aside(real);
                if (second == Found.Broken) restore &= Aside(copy);
                locked = !restore;
            }
        }
        if (read != null && Later(read)) { problem = Newer; locked = true; restore = false; }
        doc = read ?? Fresh(); Clamp(); if (restore) Save();
    }

    /// <summary>Puts every value this version knows into its range. What it does not know stays as it is.</summary>
    static void Clamp()
    {
        foreach (var name in money) doc[name] = (long)Within(doc, name, 0, Amounts.Max);
        var heroes = Map(doc, "heroes"); foreach (var j in Amounts.Given) if (!(heroes.TryGetValue(keys[(int)j], out var x) && x is Dictionary<string, object>)) heroes[keys[(int)j]] = Hero();
        foreach (var name in keys) if (heroes.TryGetValue(name, out var v))
        {
            if (v is not Dictionary<string, object> h) { heroes.Remove(name); continue; }
            h["level"] = (long)Within(h, "level", 1, Amounts.Top); h["shards"] = (long)Within(h, "shards", 0, Amounts.Max); if (h.ContainsKey("stars")) h["stars"] = (long)Within(h, "stars", 0, Amounts.StarsMost);
        }
        var day = Map(doc, "day"); foreach (var name in new[] { "number", "back", "rounds", "giants", "raises" }) day[name] = (long)Within(day, name, 0, Amounts.Max);
    }

    static int Within(Dictionary<string, object> from, string name, int low, int high)
    {
        double n = !from.TryGetValue(name, out var v) ? low : v is long l ? l : v is SaveText.Raw r ? r.Value : low;
        return double.IsNaN(n) || n < low ? low : n > high ? high : (int)n;
    }
    static int Int(Dictionary<string, object> from, string name) => from.TryGetValue(name, out var v) && v is long n ? (int)n : 0;
    static Dictionary<string, object> Map(Dictionary<string, object> from, string name)
    {
        if (from.TryGetValue(name, out var v) && v is Dictionary<string, object> m) return m; m = new(); from[name] = m; return m;
    }
    static List<object> List_(Dictionary<string, object> from, string name)
    {
        if (from.TryGetValue(name, out var v) && v is List<object> l) return l; l = new(); from[name] = l; return l;
    }

    static bool Save()
    {
        if (locked) return true;
        try
        {
            string real = At(FileName), copy = At(CopyName), next = At(NewName); Directory.CreateDirectory(Path.GetDirectoryName(real));
            var bytes = utf.GetBytes(SaveText.Write(doc));
            using (var file = new FileStream(next, FileMode.Create, FileAccess.Write, FileShare.None)) { file.Write(bytes, 0, bytes.Length); file.Flush(true); }
            if (File.Exists(real)) { File.Delete(copy); File.Move(real, copy); }          // cut off between the two moves: the copy is taken
            File.Move(next, real);
            if (problem == NotSaved) problem = null; Saves++; return true;
        }
        catch (Exception e) { Debug.LogError(e); problem ??= NotSaved; return false; }
    }
}

/// <summary>The saved file is JSON. This reads all of it or nothing, and writes back every field it read, also those nobody knows.</summary>
static class SaveText
{
    /// <summary>A number that is not a whole one of usual size: kept as it was written.</summary>
    public sealed class Raw { public readonly string text; public Raw(string t) { text = t; } public double Value => double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture); }
    const int Deepest = 32;

    public static string Write(object value) { var to = new StringBuilder(); Put(to, value); return to.ToString(); }

    static void Put(StringBuilder to, object value)
    {
        switch (value)
        {
            case null: to.Append("null"); break;
            case bool b: to.Append(b ? "true" : "false"); break;
            case long n: to.Append(n.ToString(CultureInfo.InvariantCulture)); break;
            case Raw r: to.Append(r.text); break;
            case string s: Put(to, s); break;
            case Dictionary<string, object> m:
                to.Append('{'); bool first = true; foreach (var x in m) { if (!first) to.Append(','); first = false; Put(to, x.Key); to.Append(':'); Put(to, x.Value); } to.Append('}'); break;
            case List<object> l:
                to.Append('['); for (int i = 0; i < l.Count; i++) { if (i > 0) to.Append(','); Put(to, l[i]); } to.Append(']'); break;
        }
    }

    static void Put(StringBuilder to, string s)
    {
        to.Append('"'); foreach (char c in s) if (c is '"' or '\\') to.Append('\\').Append(c); else if (c < ' ' || char.IsSurrogate(c)) to.Append("\\u").Append(((int)c).ToString("x4")); else to.Append(c); to.Append('"');
    }

    /// <summary>The object the text holds, or null if it is not one whole JSON object.</summary>
    public static Dictionary<string, object> Read(string text)
    {
        try { int i = 0; var value = Value(text, ref i, 0); Space(text, ref i); return i == text.Length ? value as Dictionary<string, object> : null; }
        catch (Exception e) when (e is FormatException or IndexOutOfRangeException or ArgumentOutOfRangeException or OverflowException) { return null; }
    }

    static void Space(string t, ref int i) { while (i < t.Length && t[i] is ' ' or '\t' or '\r' or '\n') i++; }
    static void Expect(string t, ref int i, char c) { Space(t, ref i); if (t[i++] != c) throw new FormatException(); }
    static bool Next(string t, ref int i, char close) { Space(t, ref i); char c = t[i++]; if (c == ',') return true; if (c == close) return false; throw new FormatException(); }
    static bool Empty(string t, ref int i, char close) { Space(t, ref i); if (t[i] != close) return false; i++; return true; }

    static object Value(string t, ref int i, int depth)
    {
        if (depth > Deepest) throw new FormatException(); Space(t, ref i); char c = t[i];
        if (c == '{')
        {
            i++; var m = new Dictionary<string, object>(); if (Empty(t, ref i, '}')) return m;
            do { Space(t, ref i); var key = Word(t, ref i); Expect(t, ref i, ':'); m[key] = Value(t, ref i, depth + 1); } while (Next(t, ref i, '}'));
            return m;
        }
        if (c == '[')
        {
            i++; var l = new List<object>(); if (Empty(t, ref i, ']')) return l;
            do l.Add(Value(t, ref i, depth + 1)); while (Next(t, ref i, ']'));
            return l;
        }
        if (c == '"') return Word(t, ref i);
        if (string.CompareOrdinal(t, i, "true", 0, 4) == 0) { i += 4; return true; }
        if (string.CompareOrdinal(t, i, "false", 0, 5) == 0) { i += 5; return false; }
        if (string.CompareOrdinal(t, i, "null", 0, 4) == 0) { i += 4; return null; }
        int from = i; while (i < t.Length && t[i] is >= '0' and <= '9' or '-' or '+' or '.' or 'e' or 'E') i++;
        var number = t.Substring(from, i - from);
        if (long.TryParse(number, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long n)) return n;
        var raw = new Raw(number); _ = raw.Value; return raw;          // throws if it is no number
    }

    static string Word(string t, ref int i)
    {
        if (t[i++] != '"') throw new FormatException(); var s = new StringBuilder();
        while (true)
        {
            char c = t[i++]; if (c == '"') return s.ToString(); if (c < ' ') throw new FormatException(); if (c != '\\') { s.Append(c); continue; }
            c = t[i++];
            if (c == 'u') { s.Append((char)ushort.Parse(t.Substring(i, 4), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture)); i += 4; continue; }
            s.Append(c switch { '"' => '"', '\\' => '\\', '/' => '/', 'b' => '\b', 'f' => '\f', 'n' => '\n', 'r' => '\r', 't' => '\t', _ => throw new FormatException() });
        }
    }
}
