using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Puts the team on the field and sends enemies in rounds without end. Every round brings more and stronger ones, every fifth a giant.
/// Between the rounds the heroes go back to their columns (Formation), the enemies come in as a team from the right and take theirs; the fight begins when they stand.</summary>
public class Arena : MonoBehaviour
{
    public Foe foe; public Hero hero;
    const int Team_ = 8;                              // so many, a pack counted as one, come in as a team before the round; the others follow at once and wait for nobody (owner, 1 January 2027: "monster don't limit how many can enter")
    const float Follow = .22f;                        // seconds from one of those who follow to the next
    public static int Round { get; private set; } public static int Coming { get; private set; }       // Coming: how many of this round are still to come, each of a pack counted
    public static float Began { get; private set; } = -9;                                              // when the round began, unscaled
    public static int Best { get => PlayerPrefs.GetInt("best round", 0); private set => PlayerPrefs.SetInt("best round", value); }
    /// <summary>Only for checks: a test is not a record.</summary>
    public static void Forget(int before) => Best = before;
    /// <summary>Only for checks: the next round is a later one.</summary>
    public static void Jump(int round) => Round = Mathf.Max(Round, round - 1);
    static readonly float[] Rows = { 1.6f, -1.5f, 2.6f, .2f, -.7f, 2.1f, .9f, -2f };
    /// <summary>The round is being fought. False while both teams take their places.</summary>
    public static bool Fighting { get; private set; }
    /// <summary>Only for checks: a team of five different classes (Mix, a check may put others there) instead of four times Lin and Celeste. Counts from the next start.</summary>
    public static bool Mixed;
    /// <summary>Only for checks: five times Lin, without Celeste. Counts from the next start.</summary>
    public static bool Lins;
    public static Job[] Mix = { Job.Knight, Job.Warrior, Job.Assassin, Job.Mage, Job.Healer };
    static readonly Job[] Team = Amounts.Team;          // for the check with five times Lin only: the team of the game is Progress.Team

    /// <summary>Some rounds begin with a squad of the Bright Guard (FoeWatch.cs), in the endless fight by a steady beat, in a story fight the one the chapter names (Trial.Rule.watch): how many it has; 0: none.</summary>
    static int Squad(int round)
    {
        var rule = Trial.Now; if (rule.guard) return Mathf.Min(Foe.WatchAll, 5 + round); if (!Foe.Watches || rule.plain) return 0; if (rule.watch > 0) return round == rule.watch ? rule.watchMany : 0;
        return rule != Trial.Free || round < Foe.WatchFrom || (round - Foe.WatchFrom) % Foe.WatchEvery != 0 ? 0 : round < Foe.WatchFrom + Foe.WatchEvery ? Foe.WatchFew : Foe.WatchAll;
    }
    /// <summary>The squad of this round is of the golden kingdom: in a story fight as the chapter says, in the endless fight every second one.</summary>
    static bool Gold(int round) { var rule = Trial.Now; return rule.watch > 0 || rule.guard ? rule.watchGold : Foe.Golds && (round - Foe.WatchFrom) / Foe.WatchEvery % 2 == Foe.GoldTurn; }
    static Foe.Watch Watch_(int i, int round) => Foe.PostOf(i, Squad(round));
    /// <summary>The column in which number i comes in.</summary>
    static int Row(int i, bool giant) => Watch_(i, Round) switch { Foe.Watch.Guard => 1, Foe.Watch.Spear => 2, Foe.Watch.Captain or Foe.Watch.Bow or Foe.Watch.Mage or Foe.Watch.Extra => 3, _ => Formation.Usual(Post(i, Round, giant).job) };
    /// <summary>What number i of a round is. From round 2 on every fourth throws, from round 3 on every eighth is a knight, an assassin or a warrior who breaks up dashes. That warrior stands in the middle in even rounds and at the edge in odd ones.</summary>
    static (Job job, bool drilled) Post(int i, int round, bool giant)
    {
        if (Watch_(i, round) is var w and not Foe.Watch.None) return (Foe.Trade(w), false);
        if (giant || Trial.Now.plain) return (Job.Warrior, false); round += Mathf.RoundToInt(Trial.Now.start); if (round > 1 && i % 4 == 3) return (Job.Ranger, false); if (round < 3) return (Job.Warrior, false);
        return (i % 8) switch { 1 => (Job.Knight, false), 2 => (Job.Assassin, false), var n => (Job.Warrior, n == (round % 2 == 0 ? 4 : 6)) };
    }

    /// <summary>So many bodies number i of a round has: a pack, or 1 (FoePack.cs).</summary>
    static int Bodies(int i, int round, bool giant) { var (job, drilled) = Post(i, round, giant); return Foe.Packs(job, drilled || Strong(i, round), giant, Watch_(i, round)) ? Foe.PackMany : 1; }
    /// <summary>Where crushing blows are struck, the first of every eight is a big fighter by himself: a small one strikes none (Crush.cs), and their beat has to go on while no giant is there.</summary>
    static bool Strong(int i, int round) => i % 8 == 0 && round >= Trial.Now.crushFrom;

    /// <summary>The places of those who come in as a team: by columns like the heroes, but a column has as many ranks as it needs, and the next column stands behind the last of them. Whoever belongs to a pack stands beside the others of it.</summary>
    static Vector3[] Ranks(int first, bool giant)
    {
        const int Wide = 6; const float Rank = .62f; var at = new Vector3[first * Foe.PackMany]; float x = Formation.Front;
        for (int c = 1; c <= Formation.Columns; c++)
        {
            int many = 0, k = 0; for (int i = 0; i < first; i++) if (Row(i, giant && i == 0) == c) many += Bodies(i, Round, giant && i == 0); if (many == 0) continue; x = Mathf.Max(x, Formation.Front + Formation.Step * (c - 1));
            for (int i = 0; i < first; i++) if (Row(i, giant && i == 0) == c) for (int p = 0; p < Bodies(i, Round, giant && i == 0); p++, k++) { int rank = k / Wide; var spot = Formation.Spot(1, k % Wide, Mathf.Min(Wide, many - rank * Wide), 1); at[i * Foe.PackMany + p] = new Vector3(x + rank * Rank, 0, spot.z); }
            x += (many - 1) / Wide * Rank + Formation.Step;
        }
        return at;
    }

    /// <summary>The kinds of enemy a story fight brings (the names of Body), for the screen before it: as Post and the giant's round decide it.</summary>
    public static System.Collections.Generic.List<string> Kinds(int chapter)
    {
        var rule = Trial.Of(chapter); if (rule.guard) return rule.captain > 0 ? new() { "soldier", "spearman", "captain", "highcaptain" } : new() { "soldier", "spearman", "captain" }; int rounds = StoryRun.Rounds(chapter), reach = rounds + Mathf.RoundToInt(rule.start); var kinds = new System.Collections.Generic.List<string> { "fighter" };
        if (!rule.plain && reach >= 3) kinds.Add("shield"); if (!rule.plain && reach >= 2) kinds.Add("caster"); if (rounds >= Amounts.GiantEvery) kinds.Add(rule.eldest ? "eldest" : rule.eater ? "eater" : "giant");
        if (rule.captain > 0) kinds.Add("highcaptain"); if (rule.brute > 0) kinds.Add("kilnbrute");
        return kinds;
    }

    int story;                                        // the run of the story fight this field was built for
    bool Telling => StoryRun.On && story == StoryRun.Number;

    void Awake()
    {
        here = this; story = StoryRun.Number; Trial.Begin(); Voice.Begin();
        Physics.IgnoreLayerCollision(8, 8); Foe.Left = 0; Foe.Seen = false; Round = 0; Coming = 0; Hero.Clear(); Fighting = false; Over = 0; var stands = Trial.Field(Trial.Now); var team = Playground.On ? Playground.Team : Mixed ? Mix : Lins ? System.Array.ConvertAll(Team, _ => Job.Warrior) : System.Array.ConvertAll(System.Array.FindAll(stands, j => j != null), j => j.Value); bool even = Playground.On || Mixed || Lins;
        var slot = new int[team.Length]; var field = even ? System.Array.ConvertAll(team, j => (Job?)j) : stands; for (int i = 0, s = 0; i < team.Length; i++, s++) { while (field[s] == null) s++; slot[i] = s; } var bodies = Formation.Stand(field);
        for (int i = 0; i < team.Length; i++)
        {
            var b = bodies.Find(x => x.place == slot[i] && x.half != Hero.Half.Mor); int c = b.column; var at = Formation.Spot(c, b.index, b.count, -1);
            var h = Instantiate(Of(team[i], team[i] == Job.Supporter ? Hero.Half.Eva : Hero.Half.None), at, Quaternion.LookRotation(Vector3.right)); h.Blank = Playground.On && Playground.Plain; h.name = h.Blank ? "Plain" : Mixed && !Playground.On ? team[i] + " " + (i + 1) : team[i] == Job.Healer ? "Celeste" : (team[i] == Job.Frost ? "Isveig " : team[i] == Job.Mage ? "Solenne " : "Lin ") + (i + 1); h.job = team[i] == Job.Supporter ? Job.Knight : team[i]; h.half = team[i] == Job.Supporter ? Hero.Half.Eva : Hero.Half.None; h.Column = c; h.Slot = slot[i]; h.home = at.z + i; h.level = even ? 1 : Progress.Level(team[i]); h.stars = even ? 0 : Progress.Stars(team[i]); h.gameObject.SetActive(true);
        }
        // The second body of Evamor comes after everybody else, so the places of the others stay.
        for (int i = 0; i < team.Length; i++) if (team[i] == Job.Supporter && Hero.Team[i] is { half: Hero.Half.Eva } eva)
        {
            var b = bodies.Find(x => x.half == Hero.Half.Mor); int c = b.column; var at = Formation.Spot(c, b.index, b.count, -1); var m = Instantiate(Of(Job.Ranger, Hero.Half.Mor), at, eva.transform.rotation); m.name = "Mor"; eva.name = "Eva"; m.job = Job.Ranger; m.half = Hero.Half.Mor; m.Column = c; m.Slot = eva.Slot; m.home = at.z + team.Length; m.level = eva.level; m.stars = eva.stars; m.gameObject.SetActive(true); Hero.Pair(eva, m);
        }
        if (Trial.Now.ready) Hero.Team[0].Begin_(); Fought = into = 0; Hero.One = Hero.Team[0]; if (again > 0) { Round = again - 1; again = 0; foreach (var h in Hero.Team) h.Resume(life[h.Place], power[h.Place]); if (!Hero.One.Alive) Hero.One = Hero.Team.Find(h => h.Alive) ?? Hero.One; }
    }

    static Hero anselm, healer, priestess, assassin, frost, night, knight, guard, wanderer, common, sister, other;
    /// <summary>Only for checks: the plain model has its own body, not Lin's.</summary>
    public static bool Grey { get; private set; }
    /// <summary>The body of this class: Celestia has her own, made by the setup (Setup.Healer), once Celeste.OwnBody is on, Lielle hers with LielleMoves.OwnBody, Isveig hers with Hero.FrostBody, Solenne hers with Hero.NightBody and Amarante hers with Hero.KnightBody. The plain model of the playground has one too (Setup.Common); as long as that is not made, it is Lin's.</summary>
    /// <summary>Only for films (FilmCheck.cs, word "celestia"): Celestia stands in the place of Tansy, with her moves, until she has a kit of her own.</summary>
    public static bool Priestess;
    /// <summary>Only for films (FilmCheck.cs, word "anselm"): Anselm stands in the place of Reinhart, with his moves, until he has a kit of his own.</summary>
    public static bool Paladin;
    Hero Of(Job job, Hero.Half half)
    {
        Grey = false; if (Playground.On && Playground.Plain) { if (!common) common = Resources.Load<Hero>("Common"); Grey = common; return common ? common : hero; }
        if (job == Job.Assassin && LielleMoves.OwnBody) { if (!assassin) assassin = Resources.Load<Hero>("Lielle"); if (!assassin) Debug.LogError("The body of Lielle is missing: Game / Build Lielle"); return assassin ? assassin : hero; }
        if (job == Job.Frost && Hero.FrostBody) { if (!frost) frost = Resources.Load<Hero>("Isveig"); if (!frost) Debug.LogError("The body of Isveig is missing: Game / Build Isveig"); return frost ? frost : hero; }
        if (job == Job.Mage && Hero.NightBody) { if (!night) night = Resources.Load<Hero>("Solenne"); if (!night) Debug.LogError("The body of Solenne is missing: Game / Build Solenne"); return night ? night : hero; }
        if (job == Job.Knight && half == Hero.Half.None && Hero.KnightBody) { if (!knight) knight = Resources.Load<Hero>("Amarante"); if (!knight) Debug.LogError("The body of Amarante is missing: Game / Build Amarante"); return knight ? knight : hero; }
        if (job == Job.Guard && Paladin) { if (!anselm) anselm = Resources.Load<Hero>("Anselm"); if (!anselm) Debug.LogError("The body of Anselm is missing: Game / Build Anselm"); else return anselm; }
        if (job == Job.Guard) { if (!guard) guard = Resources.Load<Hero>("Reinhart"); if (guard) return guard; if (!common) common = Resources.Load<Hero>("Common"); return common ? common : hero; }          // the plain body until Assets/Reinhart is built
        if (job == Job.Wanderer) { if (!wanderer) wanderer = Resources.Load<Hero>("Suyin"); if (wanderer) return wanderer; if (!common) common = Resources.Load<Hero>("Common"); return common ? common : hero; }          // the plain body until Assets/Suyin is built
        if (half != Hero.Half.None && Hero.OwnBodies)
        {
            bool eva = half == Hero.Half.Eva; if (!sister) sister = Resources.Load<Hero>("Eva"); if (!other) other = Resources.Load<Hero>("Mor"); var body = eva ? sister : other;
            if (!body) Debug.LogError("The bodies of Evamor are missing: Game / Build Evamor"); return body ? body : hero;
        }
        if (job == Job.Captain) { if (!common) common = Resources.Load<Hero>("Common"); return common ? common : hero; }          // the plain body until Assets/Anselm is built
        if ((job == Job.Priest || job == Job.Healer && Priestess) && !priestess) priestess = Resources.Load<Hero>("Celestia");          // Priestess: the films' word "celestia" shows her in the healer's place
        if ((job == Job.Priest || job == Job.Healer && Priestess) && priestess) return priestess;
        if (job == Job.Priest && Amounts.Celestia) Debug.LogError("The body of Celestia is missing: Game / Build Celestia");
        if (job is not (Job.Healer or Job.Priest)) return hero; if (!healer) healer = Resources.Load<Hero>("Tansy"); if (healer) return healer; if (!common) common = Resources.Load<Hero>("Common"); return common ? common : hero;          // the plain body until Assets/Tansy is built
    }

    static Arena here;
    /// <summary>The body this class has in the fight, asleep, for whoever shows a hero elsewhere (Exhibit.cs); null while no field is loaded.</summary>
    public static Hero Model(Job job, Hero.Half half) { if (!here) return null; bool grey = Grey; var body = here.Of(job, half); Grey = grey; return body; }

    // How every hero was when the round began, and the round that is to begin again.
    static readonly float[] life = new float[10], power = new float[10]; static int again;
    /// <summary>Back from the playground: this round begins again. Health, mana and the fallen are as they were when it began, so nobody is healed by it; 0: a new game.</summary>
    public static void Return(int round) { again = round; Restart(); }


    IEnumerator Start()
    {
        if (Playground.On) { yield return null; Foe.Hard = 1; Foe.Fury = Foe.Blow; Crater.Shut(); Marks.Shut(); Fighting = true; yield return Playground.Run(this); }
        yield return new WaitForSeconds(.6f);
        while (true)
        {
            Round++; foreach (var h in Hero.Team) { life[h.Place] = h.Alive ? h.Health / h.maxHealth : 0; power[h.Place] = h.Power; } Began = Time.unscaledTime; Crater.Shut(); Marks.Shut(); if (!StoryRun.On && Round > Best) Best = Round;
            var rule = Trial.Now; int units = rule.guard ? Squad(Round) : Mathf.RoundToInt((4 + Round * 2) * rule.crowd); bool giant = !rule.guard && Round % Amounts.GiantEvery == 0; float harder = Mathf.Pow(1.12f, Round - 1 + rule.start); Foe.Hard = harder * rule.life * Amounts.FoeLife; Foe.Fury = Foe.Blow * harder * rule.might; int sent = 0; whole = into = 0; Coming = 0; for (int i = 0; i < units; i++) { int n = Bodies(i, Round, giant && i == 0); Coming += n; whole += n * Weighs(i, giant && i == 0); } rest = whole; plain_ = foe.maxHealth * Foe.Hard;
            var mini = rule.captain == Round ? Foe.Mini.Captain : rule.brute == Round ? Foe.Mini.Brute : Foe.Mini.None; if (mini != Foe.Mini.None) { whole += Foe.Worth(mini); Lead(mini); }          // a mini boss comes in with the first of them
            // The first of them come in as a team.
            int first = Mathf.Min(units, Mathf.Max(Squad(Round), Mathf.Min(Team_, 4 + Round)));          // a squad comes in all at once
            var places = Ranks(first, giant);
            for (float t = 0; sent < first || t < 2.2f && !Stand() && !Touching(); t += Time.deltaTime)
            {
                FollowCam.Wide = .8f;                 // both teams are in the picture
                if (sent < first && t >= sent * .07f)
                {
                    for (int p = 0, n = Bodies(sent, Round, giant); p < n; p++) { var spot = places[sent * Foe.PackMany + p]; var f = Send(sent, giant, new Vector3(Mathf.Max(spot.x + 6.5f - t * Foe.March, spot.x), 0, spot.z), n > 1); f.Spot = spot; f.Eager = true; Coming--; }
                    sent++; giant = false;
                }
                yield return null;
            }
            Fighting = true; if (Round == 1) Voice.Any(Voice.Kind.Enter, StoryRun.Number); foreach (var h in Hero.Team) h.Eager = true; FollowCam.Wide = 1.2f;
            while (Coming > 0 || Foe.Left > 0)
            {
                Fought += Time.deltaTime; into += Time.deltaTime;
                if (Hero.Beaten) { End(false); if (Telling) StoryRun.Lost(); yield break; }
                if (Coming > 0) { for (int p = 0, n = Bodies(sent, Round, false); p < n; p++) { Send(sent, false, Outside(sent) + (n > 1 ? Foe.InPack(p) : Vector3.zero), n > 1).Appear(); Coming--; } sent++; yield return new WaitForSeconds(Follow); }
                else yield return null;
            }
            Fighting = false; whole = into = 0; if (Hero.Beaten) { End(false); if (Telling) StoryRun.Lost(); yield break; } if (Final || Telling && Round >= StoryRun.Rounds(StoryRun.Chapter)) Over = 1; foreach (var h in Hero.Team) h.Heal(h.maxHealth * .25f);
            for (float t = 0, least = Over > 0 ? Cheers : 1.2f; t < least || t < 2.4f && !Hero.Team.TrueForAll(h => h.Settled); t += Over > 0 ? Blaze.Real : Time.deltaTime) yield return null;          // the hold by the real clock: at double speed it would be over in one second
            // A story fight pays and saves the round now, well after the last blow; after its last round nothing more comes.
            if (Telling) { if (Round >= StoryRun.Rounds(StoryRun.Chapter)) Voice.Any(Voice.Kind.Win, StoryRun.Number + 1); StoryRun.Cleared(Round); if (!StoryRun.On) yield break; }
        }
    }

    /// <summary>While both teams come in: half way between the outermost of them, the enemies counted where they are going to stand. None: they fight already, or no enemy is there yet.</summary>
    public static float? Between
    {
        get
        {
            if (Fighting || Playground.On) return null; float left = 99, right = -99; bool foes = false;
            foreach (var f in Fighter.All) if (f.Alive) { float x = f.transform.position.x; if (f is Foe o) { x = o.Spot.x; foes = true; } left = Mathf.Min(left, x); right = Mathf.Max(right, x); }
            return foes ? (left + right) / 2 : null;
        }
    }

    /// <summary>The fight is decided: 1 the heroes have won it, -1 the enemies; 0 not yet. The camera goes to the winners (FollowCam).</summary>
    public static int Over { get; private set; }
    /// <summary>Only for looking (FilmCheck, "won"): this round ends like the last one of a chapter.</summary>
    public static bool Final;
    const float Cheers = 2;          // seconds the field stays with the winners before the result (owner: a victory pose for each)
    /// <summary>Lost: whoever of the enemies is left stays where it stands.</summary>
    static void End(bool won) { Fighting = false; whole = into = 0; Over = won ? 1 : -1; foreach (var f in Fighter.All) if (f is Foe o) o.Spot = o.transform.position; }
    static bool Stand() { foreach (var f in Fighter.All) if (f is Foe { Settled: false }) return false; return true; }
    /// <summary>Somebody already stands before an enemy, because a check led her there: no more waiting.</summary>
    static bool Touching() { foreach (var f in Fighter.All) if (f is Foe && f.Alive) foreach (var h in Hero.Team) if (h.Alive && (h.transform.position - f.transform.position).sqrMagnitude < 4) return true; return false; }

    /// <summary>Where the ones who follow later come in: beside the court, outside of what the camera shows by itself, from the side of the enemies, never from behind the heroes (owner, 30 December 2026).</summary>
    static Vector3 Outside(int i) => new(Fighter.Edge + 2 + i % 3, 0, Rows[i % Rows.Length]);

    /// <summary>Seconds this field has been fought on, without the way in and the pauses between rounds.</summary>
    public static float Fought { get; private set; } static float whole, rest, plain_ = 1;          // whole: the health of all enemies of this round together, one plain enemy counts 1; rest: of those who have not come yet; plain_: the health of a plain one
    /// <summary>So many plain enemies this one is worth in health. A knight stands longer and an assassin falls sooner than the others: together as much as two plain ones. Of a pack: each of the three.</summary>
    static float Weighs(int i, bool giant) => giant ? 6 : Watch_(i, Round) is var w and not Foe.Watch.None ? Foe.Worth(w) : Post(i, Round, false).job switch { Job.Knight => 1.4f, Job.Assassin => .6f, _ => 1 } * (Bodies(i, Round, false) > 1 ? Foe.PackLife : 1);
    const float Long = 25, Rises = .15f; static float into;          // seconds of a story round after which blows grow; by so much each second; into: seconds this round has been fought
    /// <summary>Times the damage of every blow, of heroes and enemies alike, and healing is divided by it. A story round that drags on, nearly always Celestia alone against the giant, comes to its end by it.</summary>
    public static float Pressing => StoryRun.On ? 1 + Mathf.Max(0, into - Long) * Rises : 1;
    /// <summary>For the bar that shows who is winning, both 0..1: the health the whole team has left, the fallen as 0; and the health all enemies of this round have left, with those who have not come yet. Before the first enemy stands and between rounds the enemies are 1.</summary>
    public static float TeamHealth { get { float has = 0, most = 0; foreach (var h in Hero.Team) if (h) { most += h.maxHealth; if (h.Alive) has += h.Health; } return most > 0 ? has / most : 0; } }
    public static float FoeHealth { get { if (whole <= 0) return 1; float has = 0; foreach (var f in Fighter.All) if (f is Foe { Alive: true, Dummy: false }) has += f.Health; return Mathf.Clamp01((has / plain_ + rest) / whole); } }

    static readonly System.Collections.Generic.Dictionary<string, Foe> bodies = new();
    /// <summary>The body of an enemy of this kind: the one of the Unquiet if it has been built (Setup.Unquiet), otherwise the dark one of the field.</summary>
    Foe Body(Job job, bool giant)
    {
        string kind = giant ? Trial.Now.eldest ? "eldest" : Trial.Now.eater ? "eater" : "giant" : job is Job.Warrior or Job.Assassin ? "fighter" : job == Job.Knight ? "shield" : "caster";
        return Body(kind);
    }
    /// <summary>stand: the kind whose body is worn while this one is not built.</summary>
    Foe Body(string kind, string stand = null) { if (!bodies.TryGetValue(kind, out var b) || !b) bodies[kind] = b = Resources.Load<Foe>("Unquiet " + kind); return b ? b : stand != null ? Body(stand) : foe; }
    /// <summary>The bodies of the soldiers; while one is missing, the silver one stands in for the golden one and the Unquiet of the same class for the silver one.</summary>
    Foe Soldier(Foe.Watch post, bool gold) { string own = Foe.Dress(post), stand = post == Foe.Watch.Guard ? "shield" : Foe.Trade(post) == Job.Ranger ? "caster" : "fighter"; if (!gold) return Body(own, stand); string of = Foe.Dress(post, true); var b = Body(of); return b != foe ? b : Body(own, stand); }
    /// <summary>The body of a golden soldier who fights for the heroes (Follower.cs): that of the golden enemy of the same rank; null while no field is loaded.</summary>
    public static Foe Guise(Foe.Watch post) => here ? here.Soldier(post, true) : null;
    /// <summary>Only for films: the body the dummies of the playground wear (Foe.kind); null: the dark one.</summary>
    public static string Worn;

    /// <summary>A mini boss (FoeMini.cs) walks in behind the middle of the others.</summary>
    void Lead(Foe.Mini mini)
    {
        string kind = mini == Foe.Mini.Captain ? "highcaptain" : "kilnbrute"; var spot = new Vector3(3.6f, 0, .3f); var f = Instantiate(Body(kind, Foe.Stand(mini)), spot + Vector3.right * 6.5f, Quaternion.LookRotation(Vector3.left));
        f.kind = kind; f.job = Job.Warrior; f.Column = 2; f.home = at_++; f.Spot = spot; f.Eager = true; f.maxHealth = foe.maxHealth * Foe.Hard * Foe.Worth(mini); f.Enter(); f.gameObject.SetActive(true);
    }
    static float at_ = 50;

    Foe Send(int i, bool giant, Vector3 at, bool small = false)
    {
        var f = Instantiate(!giant && Watch_(i, Round) is var w and not Foe.Watch.None ? Soldier(w, Gold(Round)) : Body(Post(i, Round, giant).job, giant), at, Quaternion.LookRotation(Vector3.left)); (f.job, f.Drilled) = Post(i, Round, giant); f.post = giant ? Foe.Watch.None : Watch_(i, Round); if (f.post != Foe.Watch.None) f.kind = Foe.Dress(f.post, Gold(Round)); f.Column = Row(i, giant);
        f.home = at.z + i; f.maxHealth = foe.maxHealth * Foe.Hard * Weighs(i, giant); rest = Mathf.Max(0, rest - Weighs(i, giant)); if (giant) { f.Giant = true; f.transform.localScale = Vector3.one * 1.45f; } if (small) f.Shrink(); f.Enter(); f.gameObject.SetActive(true); return f;
    }

    /// <summary>A dummy for the playground: an enemy of round 1 with more health.</summary>
    public Foe Dummy(Vector3 at, Foe.Watch post = Foe.Watch.None, bool gold = false, string boss = null)
    {
        var f = Instantiate(boss != null ? Body(boss, Foe.Stand(Foe.MiniOf(boss))) : post != Foe.Watch.None ? Soldier(post, gold) : Worn == null ? foe : Body(Worn), at, Quaternion.LookRotation(Vector3.left)); f.name = "Dummy"; if (Worn is "giant" or "eldest" or "eater") f.transform.localScale = Vector3.one * 1.45f; f.Dummy = true; f.job = Foe.Trade(post); f.post = post; if (post != Foe.Watch.None) f.kind = Foe.Dress(post, gold); f.Column = 1; f.home = at.z; f.Spot = at; f.maxHealth = foe.maxHealth * 3; if (boss != null) f.kind = boss; f.gameObject.SetActive(true); return f;
    }

    public static void Restart() { Hud.Part(); Fx.Paused = false; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
}
