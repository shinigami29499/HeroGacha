using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The demo playground (owner, 27 December 2026): one hero and dummies that stand still and never fall, to look at every skill, move and mechanic as often as one likes. No rounds, no rewards, the best round stays as it is.
/// What is the same for every hero (walking, the reactions, falling) is shown once, on a board of its own with a plain model (owner, 28 December 2026: "A blank model or base model can be use for common stuff that the same for all. So the ui dont get stacked").
/// Here are the mode and the list of what the buttons do; the screen draws them. What a hero or a dummy does on such an order stands in Orders.cs. Every action runs the real rules of the fight: a block is a real blow that is really blocked.</summary>
public static partial class Playground
{
    /// <summary>The hero's skills, the blocks of moves, and the dummies.</summary>
    public enum Group { Skills, Moves, Dummies }
    /// <summary>One button. name: its own, the checks press it by this; label: what stands on it, where that is not the name; tab: the page of the list it stands on, null for the dummies; the tabs come in the order in which they first come up here. head: the word over a block inside a tab, whose moves follow each other; null: no word over them. skill: the place in Kit.skills, -1: no skill. can: it works now.
    /// on: whether it is chosen now: for a dummies switch its choice, for a skill or a move whether it loops.</summary>
    public class Act { public Group group; public string name, label, tab, head; public int skill = -1; public Func<bool> can, on; public Action run; public string Label => label ?? name; }

    /// <summary>The mode runs. Who: the hero that is shown.</summary>
    public static bool On { get; private set; } public static Job Who { get; private set; } = Job.Warrior;
    /// <summary>The Common board is shown, with the plain model: a hero in the rules and moves, without skills, card or fire.</summary>
    public static bool Plain { get; private set; }
    /// <summary>On: a tapped move or skill loops until another is tapped or this goes off; going off lets the one that runs finish. Off: a tap plays it once. Off again each time the playground is entered from the fight.</summary>
    public static bool Repeat { get => repeat; set { repeat = value; if (!value) again = null; } } static bool repeat;
    /// <summary>False: she waits for a button. True: she fights the dummies by herself, with all her rules. The plain model always waits: by herself she would use Lin's skills.</summary>
    public static bool Alone { get => alone && !Plain; set { alone = value; foreach (var h in Hero.Team) h.Drill(0); } } static bool alone;
    /// <summary>1 as usual, less is slow motion.</summary>
    public static float Speed { get => speed; set { speed = Mathf.Clamp(value, .1f, 2); if (On) Fx.Speed = speed; } } static float speed = 1;
    /// <summary>The dummies stand still. False: they fight as in a round, but still never fall.</summary>
    public static bool Still { get; private set; } = true;
    /// <summary>An action is being shown.</summary>
    public static bool Busy { get; private set; }
    /// <summary>Heroes do nothing by themselves.</summary>
    public static bool Waits => On && !Alone;

    static Func<IEnumerator> again, queued; static string looping;          // what loops and what is to run once in between; the name of the button that loops
    static int back, crowd = 1; static bool squad, golden; static string boss; static Arena arena; static readonly List<Foe> dummies = new();          // back: the round that was interrupted, 0: none; crowd: how many dummies; squad: they are the Bright Guard, a line of eight
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { On = alone = Busy = repeat = Plain = false; Still = true; speed = 1; back = 0; crowd = 1; squad = false; boss = null; again = queued = null; arena = null; dummies.Clear(); }          // the editor keeps them from the last run

    /// <summary>Starts the scene again with this hero and the dummies; also to change the hero.</summary>
    public static void Enter(Job who) => Open_(who, false);
    /// <summary>The same with the plain model and the Common board.</summary>
    public static void EnterPlain() => Open_(Job.Warrior, true);          // the plain model moves as Lin does: the skeleton is hers
    static void Open_(Job who, bool plain) { if (!On) { back = Hero.Beaten ? 0 : Arena.Round; alone = repeat = false; Still = true; speed = 1; crowd = 1; squad = golden = false; boss = null; } On = true; Who = who; Plain = plain; again = queued = null; Arena.Restart(); }
    /// <summary>Back to the fight. The interrupted round begins again, with the health and mana it had at its beginning; after a defeat a new game.</summary>
    public static void Leave() { if (!On) return; On = Plain = false; again = queued = null; Arena.Return(back); }
    /// <summary>Everything as at the beginning. Speed, number of dummies and the switches stay.</summary>
    public static void Reset() { again = queued = null; if (On) Arena.Restart(); }

    /// <summary>The healer has an ally with her, or her light would have nobody.</summary>
    public static Job[] Team => Who == Job.Healer ? new[] { Job.Healer, Job.Warrior } : new[] { Who };
    static Hero Star => Hero.Team.Count > 0 ? Hero.Team[0].Standing_ : null; static Hero Ally => Hero.Team.Count > 1 ? Hero.Team[1] : null;
    static readonly Vector3 Place = new(-2.4f, 0, .3f), Behind = new(-4.2f, 0, .3f), Beside = new(-1.9f, 0, -.9f);          // where a hero stands who fights by hand, one who fights from afar, and the ally
    static readonly Vector3[] Spots = { new(1.6f, 0, .3f), new(2.7f, 0, 1.4f), new(2.7f, 0, -.8f), new(3.8f, 0, .3f), new(4.4f, 0, 1.7f), new(4.4f, 0, -1.1f), new(5.4f, 0, 1.0f), new(5.4f, 0, -.4f) };

    /// <summary>Arena runs this instead of the rounds.</summary>
    public static IEnumerator Run(Arena a)
    {
        arena = a; Busy = false; again = queued = null; dummies.Clear(); Fx.Speed = speed; Star.Await(Star.Kit.Far ? Behind : Place); if (Ally) Ally.Await(Beside); Gather(crowd, squad, golden, boss); float idle = 0;
        while (true)
        {
            var h = Star; if (h && !h.Alive && h.Down > 2.4f && !Holy.Returning(h)) h.Rise(1, h.half == Hero.Half.None && h.job is Job.Warrior or Job.Assassin);          // nobody stays down here; the ally does, until the healer calls her back or she is needed
            idle = Free() ? idle + Time.deltaTime : 0; if (idle > .4f && (queued ?? again) is { } next) { queued = null; arena.StartCoroutine(Show(next())); }          // a short breath between two
            yield return null;
        }
    }

    /// <summary>A move or skill was tapped: it takes the place of what loops. It runs now, or, with Repeat on, when the one under way is over.</summary>
    static void Want(string name, Func<IEnumerator> show) { queued = null; again = repeat ? show : null; looping = name; if (Free()) arena.StartCoroutine(Show(show())); }
    static bool Open() => Free() || again != null && On;

    static void Gather(int many, bool soldiers = false, bool gold = false, string mini = null)
    {
        crowd = many; dummies.RemoveAll(d => !d); golden = gold; if (soldiers != squad || soldiers || mini != boss) { boss = mini; foreach (var d in dummies) UnityEngine.Object.Destroy(d.gameObject); dummies.Clear(); squad = soldiers; } while (dummies.Count > many) { UnityEngine.Object.Destroy(dummies[^1].gameObject); dummies.RemoveAt(dummies.Count - 1); }
        while (dummies.Count < many) { var post = squad ? Foe.PostOf(dummies.Count, many) : Foe.Watch.None; dummies.Add(arena.Dummy(squad ? Foe.Parade(dummies.Count, many) : Spots[dummies.Count], post, golden, dummies.Count == 0 ? boss : null)); }
    }
    /// <summary>The nearest dummy that can act now.</summary>
    static Foe Near(Hero h) { Foe best = null; float least = 1e9f; foreach (var d in dummies) if (d && d.Alive) { float far = (d.transform.position - h.transform.position).sqrMagnitude + (d.Stunned ? 400 : 0); if (far < least) { least = far; best = d; } } return best; }

    // ---------------------------------------------------------------- the buttons

    /// <summary>Everything this hero can show, in the order of the screen: tab by tab, and in a tab block by block (owner, 28 December 2026: "detail list with play button like epic seven"). While Plain is true the Common board, whoever is asked for; common asks for one or the other.</summary>
    public static List<Act> Actions(Job who, bool? common = null)
    {
        var all = new List<Act>(); var kit = Kit.Of(who); string tab = "Skills", head = null;
        Act Put(Group g, string name, Func<IEnumerator> show, string label = null)
        {
            var a = new Act { group = g, name = name, label = label, tab = tab, head = head, can = Open, run = () => Want(name, show), on = () => again != null && looping == name }; all.Add(a); return a;
        }
        void Skill(int i, Func<IEnumerator> show) => Put(Group.Skills, kit.skills[i].name, show).skill = i;
        void Move(string name, Func<IEnumerator> show, string label = null) => Put(Group.Moves, name, show, label);
        void Switch(string name, string label, Func<bool> on, Action run) => all.Add(new Act { group = Group.Dummies, name = name, label = label, can = Open, on = on, run = () => { if (Free()) run(); else if (again != null) queued = () => Now(_ => run()); } });          // what loops goes on after it

        Vector3 Off(Hero h, float far) => Flat_(h.transform.position - Near(h).transform.position).normalized * far;
        void Light() => Move("Light hit", () => Struck(Hero.Fate.None));
        void Pushed() => Move("Push", () => Now(h => h.React(Fighter.Reaction.Push, Off(h, .8f))), "Push back");
        void Stun() => Move("Stun", () => Now(h => h.Stagger((h.transform.position - Near(h).transform.position).normalized * 3, Defence.Held)));
        void Tab(string name, string over = null) { tab = name; head = over; }
        void Poses() { Tab("Poses"); Move("Idle", Idle); Move("Victory", Victory); Move("Defeated", Defeated); }

        if (common ?? Plain)
        {
            Tab("Movement"); Move("Idle", Idle); Move("Walk", Walk); Move("Run", Run);
            Tab("Reactions"); Light(); Move("Heavy hit", () => Struck(Hero.Fate.None, Foe.Order.Heavy)); Move("Crushing blow", () => Crushing(false)); Move("Interrupt", () => Crushing(true)); Move("Shot", () => Struck(Hero.Fate.None, Foe.Order.Star));
            Pushed(); Move("Pull", () => Now(h => h.React(Fighter.Reaction.Pull, Off(h, -.8f))), "Drag"); Move("Slam", () => Now(h => h.React(Fighter.Reaction.Slam, Vector3.zero)), "Knockdown"); Move("Throw", () => Now(h => h.React(Fighter.Reaction.Throw, Off(h, 1.7f))), "Push back +\nknockdown");
            Stun(); Move("Burn", () => Now(h => h.Ignite(Near(h), 5, 4))); Move("Attack down", () => Now(h => Lowers(h, Fighter.Trait.Attack))); Move("Defense down", Opened); Move("Lightning", Thunder); Move("Low health", () => Now(h => h.Leave(.2f)));
            Tab("Fall"); Move("Down", Down); Move("Get up", GetUp); Move("Launch", () => Now(h => h.React(Fighter.Reaction.Launch, Vector3.zero))); Move("Defeated", Defeated);
        }
        else switch (who)
        {
            case Job.Warrior:
                Skill(1, Dome); Skill(2, Counters); Skill(3, Ultimate); Skill(0, () => Blows(12));
                Tab("Actions", "Close"); Move("Attack 1", () => Blows(3)); Move("Attack 2", () => Blows(3, true));
                head = "Dash attack"; Move("Dash", Dash); Move("Flying knee", Knee);
                head = "Targeting"; Move("Threat", Threaten);
                Tab("Defense", "Block"); Move("Only block", OnlyBlock); Move("Block a shot", BlockShot); Move("Deflect a shot", () => Struck(Hero.Fate.Dome, Foe.Order.Star)); Move("Dome breaks", Breaks);
                head = "Evade"; Move("Only evade", OnlyEvade); Move("Evade a shot", () => Struck(Hero.Fate.Evade, Foe.Order.Star));
                head = "Counter"; Move("Block and counter", () => Struck(Hero.Fate.Block), "All in front"); Move("Evade and counter", () => Struck(Hero.Fate.Evade), "Weak point");
                head = "Reactions"; Light();
                Poses();
                break;
            case Job.Healer:
                Skill(0, Third); Skill(1, Sanctuary); Skill(2, Vow); Skill(3, Return);
                Tab("Actions"); Move("Bottle shot", () => Blows(1)); Move("Shove", Push); Move("Heal an ally", Grace); Move("Cleanse", Cleanse); Move(kit.Own.name, Gentle); Move("Walk", Walk);
                Tab("Defense", "Reactions"); Light(); Pushed(); Stun();
                Poses();
                break;
            case Job.Assassin:          // not offered before she has her own body
                Skill(1, () => Now(h => h.AskPierce(Near(h)))); Skill(3, Ultimate); Skill(0, Flows); Skill(2, () => Now(h => { Near(h).Bleed(h, Hero.BleedUses); h.Drill(1); }));
                Tab("Actions"); Move("Attack 1", () => Blows(2)); Move("Attack 2", () => Blows(2, true)); Move("Dash", Dash);
                Tab("Defense"); Move("Only evade", OnlyEvade); Move("Evade a shot", () => Struck(Hero.Fate.Evade, Foe.Order.Star)); Light();
                Poses();
                break;
            case Job.Frost:          // not offered before she has her own body
                Skill(0, () => Blows(5)); Skill(1, () => Now(h => h.AskHaul())); Skill(2, () => Now(h => { Near(h).Chill(h, Fighter.ChillMost); })); Skill(3, Ultimate);
                Tab("Actions"); Move("Attack 1", () => Blows(3)); Move("Attack 2", () => Blows(3, true)); Move("Dash", Dash);
                Tab("Defense", "Reactions"); Light(); Pushed(); Stun();
                Poses();
                break;
            case Job.Mage:          // not offered before her body has moves
                Skill(0, () => Blows(4)); Skill(1, () => Now(h => h.AskStar())); Skill(3, Ultimate);
                Tab("Actions"); Move("Attack 1", () => Blows(1)); Move("Attack 2", () => Blows(2));
                Tab("Defense", "Reactions"); Light(); Pushed(); Stun();
                Poses();
                break;
            case Job.Knight:          // not offered before she has her own body
                Skill(0, () => Struck(Hero.Fate.Block)); Skill(1, () => Now(h => h.AskStance())); Skill(2, () => Now(h => { for (int i = 0; i < Hero.ResolveMost; i++) h.Fend(Near(h)); h.Drill(1); })); Skill(3, Ultimate);
                Tab("Actions"); Move("Attack 1", () => Blows(3)); Move("Attack 2", () => Blows(3, true));
                Tab("Defense", "Reactions"); Light(); Pushed(); Stun();
                Poses();
                break;
            case Job.Guard:
                Skill(0, () => Blows(3)); Skill(1, () => Now(h => h.AskStand())); Skill(2, () => Now(h => Hero.Team[1].Leave(Hero.OathLow * .5f))); Skill(3, Ultimate);
                Tab("Actions"); Move("Attack 1", () => Blows(3)); Move("Attack 2", () => Blows(3, true));
                Tab("Defense", "Reactions"); Light(); Pushed(); Stun();
                Poses();
                break;
            case Job.Wanderer:
                Skill(0, () => Blows(3)); Skill(1, () => Now(h => h.AskDraw())); Skill(2, () => Blows(3, true)); Skill(3, Ultimate);
                Tab("Actions"); Move("Attack 1", () => Blows(3)); Move("Attack 2", () => Blows(3, true));
                Tab("Defense", "Reactions"); Light(); Pushed(); Stun();
                Poses();
                break;
            case Job.Supporter:          // Eva is the star, Mor the ally; Eva shoots, Mor fights by hand; a true form needs the other one down for a while
                Tab("Eva"); Skill(0, () => Arrows(Hero.MarkEvery + 1)); Skill(1, () => Now(_ => Hero.Team[0].AskSlip())); Skill(2, () => Calls(0)); Move(kit.Own.name, Shadow);
                Tab("Mor"); var her = Kit.MorPair; Move(her.First.name, Darts); Move(her.Other.name, () => Struck(Hero.Fate.Parry, Foe.Order.Blow, Hero.Team[1])); Move(her.Ultimate.name, () => Calls(1));
                Tab("Wolf"); her = Kit.Wolf; Move(her.First.name, () => Alone_(true, h => Drills(h, 3))); Move(her.Other.name, () => Alone_(true, h => Struck(Hero.Fate.Evade, Foe.Order.Blow, h))); Move(her.Ultimate.name, () => Alone_(true, h => { foreach (var d in dummies) if (d && d.Alive) d.Bleed(h, 4); return Great(h); })); Move(her.Active.name, () => Alone_(true, Own));
                Tab("Angel"); her = Kit.Spear; Move(her.First.name, () => Alone_(false, h => Swaps(h, 0))); Move(her.Other.name, () => Alone_(false, Bash)); Move(Kit.Bow.Other.name, () => Alone_(false, h => Swaps(h, 4))); Move(her.Ultimate.name, () => Alone_(false, h => Great(h))); Move(her.Active.name, () => Alone_(false, Own)); Move(Kit.Bow.Active.name, () => Alone_(false, Star_));
                Tab("Actions", "Eva"); Move("Arrows", () => Arrows(3)); head = "Mor"; Move("Attack 1", () => Cuts());
                Tab("Defense", "Reactions"); Light(); Pushed(); Stun();
                Poses();
                break;
            default:          // not designed yet
                Skill(0, () => Blows(3)); if (kit.second == Kit.Second.Dome) Skill(1, () => Struck(Hero.Fate.Dome)); Skill(3, Ultimate);
                Poses();
                break;
        }

        Tab(null);
        Switch("One", "1", () => crowd == 1 && !squad && boss == null, () => Gather(1)); Switch("Three", "3", () => crowd == 3 && !squad && boss == null, () => Gather(3)); Switch("Eight", "8", () => crowd == 8 && !squad && boss == null, () => Gather(8)); if (Foe.Watches) { Switch("Bright Guard", null, () => squad && !golden, () => Gather(Foe.Fars ? Foe.WatchAll : Foe.WatchFew, true)); if (Foe.Golds) Switch("The Vigil", null, () => squad && golden, () => Gather(Foe.Fars ? Foe.WatchAll : Foe.WatchFew, true, true)); }
        Switch("Captain", null, () => boss == "highcaptain", () => Gather(1, mini: "highcaptain")); Switch("Kiln Brute", null, () => boss == "kilnbrute", () => Gather(1, mini: "kilnbrute"));
        Switch("Stand still", null, () => Still, () => Still = true); Switch("Fight back", null, () => !Still, () => Still = false);
        return all;
    }

    static Vector3 Flat_(Vector3 v) { v.y = 0; return v; }
    static bool Free() => On && arena && !Busy && Star && Star.Alive && dummies.Count > 0;

    // ---------------------------------------------------------------- what they show

    /// <summary>One action at a time. It is over when she has come to rest, at the latest after some seconds.</summary>
    static IEnumerator Show(IEnumerator what)
    {
        Busy = true; yield return what; yield return Rest(); Star.Drill(0); foreach (var h in Hero.Team) h.Expect(Hero.Fate.None); Busy = false;
    }
    static IEnumerator Rest(float most = 6) { yield return Wait(.15f); for (float t = 0; t < most && Star.Alive && Star.Engrossed; t += Time.deltaTime) yield return null; }
    static IEnumerator Wait(float seconds) { for (float t = 0; t < seconds; t += Time.deltaTime) yield return null; }
    static IEnumerator Now(Action<Hero> what) { what(Star); yield return Wait(.3f); }

    static IEnumerator Blows(int many, bool kicks = false) { if (many < 3) Star.Renew(); Star.Drill(many, kicks); for (float t = 0; t < 14 && Star.Alive && Star.Drilling; t += Time.deltaTime) yield return null; yield return Wait(Star.Kit.Far ? 1.2f : .5f); }          // Renew: Celestia counts from the start, so that it is a blow and not her third attack, which only heals; the wait: a shot has to arrive
    static IEnumerator Flows() { yield return Blows(2); yield return Rest(); yield return OnlyEvade(); }          // Like Water: the wave and the bleed of her second blow, then the evade
    static IEnumerator Knee() { Star.Drill(1, knee: true); for (float t = 0; t < 6 && Star.Alive && Star.Drilling; t += Time.deltaTime) yield return null; }

    /// <summary>The nearest dummy comes and strikes, or throws; she answers it like this.</summary>
    static IEnumerator Struck(Hero.Fate fate, Foe.Order how = Foe.Order.Blow, Hero at = null)
    {
        var h = at ? at : Star; if (fate == Hero.Fate.Dome) { h.Refresh(); if (h.Health > h.maxHealth * .7f) h.Leave(.7f); }          // the dome heals: that has to be seen
        h.Expect(fate); var by = Near(h); by.Do(how, h); int met = h.Meets; float since = 0; for (float t = 0; t < 10 && h.Alive && h.Meets == met && since < 2.5f; t += Time.deltaTime) { if (!by.Ordered) since += Time.deltaTime; yield return null; } yield return Wait(.6f);          // since: from when the dummy does it, so that a stunned one's star still arrives
    }
    /// <summary>The nearest dummy comes and prepares a crushing blow. stop: she interrupts it with her ultimate.</summary>
    static IEnumerator Crushing(bool stop)
    {
        var by = Near(Star); by.Do(Foe.Order.Crush, Star); for (float t = 0; t < 6 && by && by.Crushing < 0; t += Time.deltaTime) yield return null; if (stop) { yield return Wait(.6f); Star.Fill(); Star.Ask(); }
        for (float t = 0; t < 4 && by && by.Crushing >= 0; t += Time.deltaTime) yield return null; yield return Wait(2);
    }
    /// <summary>After the dome she heals for some seconds.</summary>
    static IEnumerator Dome() { yield return Struck(Hero.Fate.Dome); yield return Rest(); yield return Wait(3); }
    static IEnumerator Counters() { yield return Struck(Hero.Fate.Block); yield return Rest(); yield return Wait(.6f); yield return Struck(Hero.Fate.Evade); }
    static IEnumerator Breaks()
    {
        var h = Star; h.Refresh(); h.Rear(Near(h)); yield return Wait(.7f); h.Absorb(9999); yield return Wait(.6f);
    }
    static IEnumerator Ultimate() { Star.Fill(); Star.Ask(); yield return Wait(.3f); }

    // Evamor. Eva is the first of the team, Mor the second.
    static IEnumerator Calls(int who) { yield return Both(1, 1); yield return Great(Hero.Team[who]); for (float t = 0; t < 5 && Hero.Team.Exists(h => h.Casting); t += Time.deltaTime) yield return null; yield return Wait(.6f); }
    /// <summary>Her ultimate, or the skill of her true form, once she can begin it.</summary>
    static IEnumerator Great(Hero h, int n = Hero.CallGreat) { if (n == Hero.CallGreat) h.Fill(); else h.Refresh(); for (float t = 0; t < 3 && !h.ReadyFor(n); t += Time.deltaTime) yield return null; h.Ask(n); yield return Wait(.3f); }
    static IEnumerator Own(Hero h) => Great(h, Hero.CallOwn);
    /// <summary>Falling Star belongs to the bow, so the angel changes to it first.</summary>
    static IEnumerator Star_(Hero h) { h.AskSwap(); yield return Wait(.3f); for (float t = 0; t < 4 && h.Casting; t += Time.deltaTime) yield return null; yield return Own(h); }
    static IEnumerator Drills(Hero h, int many) { h.Drill(many); for (float t = 0; t < 10 && h.Alive && h.Drilling; t += Time.deltaTime) yield return null; yield return Wait(h.Kit.Far ? 1.2f : .5f); }
    /// <summary>The angel changes to the bow and shoots so often; without a shot she goes back to the spear.</summary>
    static IEnumerator Swaps(Hero h, int shots) { h.AskSwap(); yield return Wait(.3f); for (float t = 0; t < 4 && h.Casting; t += Time.deltaTime) yield return null; if (shots > 0) yield return Drills(h, shots); else { yield return Wait(.8f); h.AskSwap(); yield return Wait(.6f); } }
    static IEnumerator Bash(Hero h) { h.AskBash(Near(h)); yield return Wait(.8f); yield return Drills(h, Hero.GuardEvery + 1); }
    static IEnumerator Both(float eva, float mor) { foreach (var h in Hero.Team) if (!h.Alive) { h.Rise(1, false); yield return Wait(.8f); } Hero.Team[0].Leave(eva); Hero.Team[1].Leave(mor); yield return Wait(.5f); }
    /// <summary>A blow at Eva, of which Mor takes a part.</summary>
    static IEnumerator Shadow() { yield return Both(1, 1); yield return Struck(Hero.Fate.None, Foe.Order.Blow, Hero.Team[0]); }
    static IEnumerator Arrows(int many) { yield return Both(1, 1); yield return Drills(Hero.Team[0], many); }
    static IEnumerator Cuts() { yield return Both(1, 1); yield return Drills(Hero.Team[1], 5); }
    /// <summary>Mor's low dash to the nearest dummy, then back to her post.</summary>
    static IEnumerator Darts() { yield return Both(1, 1); var h = Hero.Team[1]; h.Sprint(Near(h)); for (float t = 0; t < 2 && h.Alive && h.Sprinting; t += Time.deltaTime) yield return null; yield return Wait(.3f); h.Await(Beside); yield return Wait(.8f); }
    /// <summary>One of the two falls, the other takes her true form and shows this, then both stand again.</summary>
    static IEnumerator Alone_(bool mor, Func<Hero, IEnumerator> what)
    {
        yield return Both(1, 1); Hero gone = Hero.Team[mor ? 0 : 1], left = Hero.Team[mor ? 1 : 0]; yield return Fall(gone); if (!left.Alive) yield break; for (float t = 0; t < 3 && left.Casting; t += Time.deltaTime) yield return null; yield return what(left); for (float t = 0; t < 5 && left.Alive && (left.Engrossed || left.Casting); t += Time.deltaTime) yield return null;
        if (!gone.Alive) gone.Rise(1, false); yield return Wait(.8f);
    }

    static IEnumerator Up() { if (Ally && !Ally.Alive && !Holy.Returning(Ally)) { Ally.Rise(1, Ally.job is Job.Warrior or Job.Assassin); yield return Wait(.6f); } }
    static IEnumerator Third() { yield return Up(); Ally.Leave(.5f); Star.Renew(); yield return Blows(3); }
    static IEnumerator Gentle() { Star.Leave(.5f); yield return Blows(3); yield return Wait(1.5f); }          // Spare Tonic: three attacks, the third gives every hero a stack
    /// <summary>A dummy stands before her, then she uses it, then the next blow meets the petals.</summary>
    static IEnumerator Sanctuary() { yield return Up(); Ally.Leave(.5f); yield return Holds(); Star.Refresh(); Star.AskSkill(); yield return Wait(2); yield return Struck(Hero.Fate.None); }
    static IEnumerator Vow() { var h = Star; h.Renew(); h.Leave(.68f); yield return Struck(Hero.Fate.None); while (h && h.Flees) yield return null; yield return Wait(.8f); h.Leave(.35f); yield return Struck(Hero.Fate.None); while (h && h.Flees) yield return null; yield return Wait(.6f); }          // both lines, each with its three pushes
    static IEnumerator Return() { if (Ally.Alive) yield return Fall(Ally); yield return Ultimate(); for (float t = 0; t < 5 && !Ally.Alive; t += Time.deltaTime) yield return null; yield return Wait(1); }
    static IEnumerator Grace() { yield return Up(); Ally.Leave(.3f); yield return Ultimate(); yield return Wait(1); }
    static IEnumerator Cleanse() { yield return Up(); var by = Near(Star); foreach (var h in Hero.Team) { h.Ignite(by, 6, 3); Lowers(h, Fighter.Trait.Attack); Lowers(h, Fighter.Trait.Defense); } yield return Wait(1.2f); Star.Refresh(); Star.AskSkill(); yield return Wait(.8f); }
    /// <summary>The nearest dummy takes stacks from her for some seconds, as a skill of an enemy would.</summary>
    static void Lowers(Hero h, Fighter.Trait of) => h.Grant(of == Fighter.Trait.Attack ? Fighter.Source.GentleFlame : Fighter.Source.DefenseBreak, Near(h), of, -30, 6);
    /// <summary>With less defense the same light blow takes more.</summary>
    static IEnumerator Opened() { Lowers(Star, Fighter.Trait.Defense); yield return Wait(.6f); yield return Struck(Hero.Fate.None); }
    static IEnumerator Push() { yield return Holds(); yield return Blows(1); }
    /// <summary>The nearest dummy comes up to her and stays there for a moment.</summary>
    static IEnumerator Holds() { var by = Near(Star); by.Do(Foe.Order.Hold, Star); for (float t = 0; t < 4 && !Star.Close; t += Time.deltaTime) yield return null; yield return Wait(.3f); }

    static IEnumerator Thunder() { Weather.Thunder(Star.transform.position); yield return Wait(1.4f); }
    /// <summary>Beaten, to look at the fall itself: from health below the lines of the healer's vow, or she would show that twice first. It has a button of its own.</summary>
    static IEnumerator Defeated() { if (Who == Job.Supporter) return Lost(); Star.Renew(); Star.Leave(Mathf.Min(Star.Health / Star.maxHealth, .3f)); return Fall(Star); }
    static IEnumerator Lost() { yield return Fall(Hero.Team[1]); yield return Fall(Hero.Team[0]); }
    /// <summary>Loses all health. The healer's vow holds before that, as always.</summary>
    static IEnumerator Fall(Hero h) { for (float t = 0; t < 6 && h.Alive; t += Time.deltaTime) { if (!h.Safe) h.Take(h, new Fighter.Strike { damage = 9999, freeze = .05f, push = 1, heavy = true }, h.transform.position + Vector3.up * .6f); yield return null; } yield return Wait(1.4f); }
}
