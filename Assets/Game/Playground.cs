using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The demo playground (owner, 27 December 2026): one hero and dummies that stand still and never fall, to look at every skill, move and mechanic as often as one likes. No rounds, no rewards, the best round stays as it is.
/// Here are the mode and the list of what the buttons do; the screen draws them. What a hero or a dummy does on such an order stands in Orders.cs. Every action runs the real rules of the fight: a block is a real blow that is really blocked.</summary>
public static partial class Playground
{
    public enum Group { Skills, Moves, Happens, Dummies }
    /// <summary>One button. skill: the place in Kit.skills, 4 is Kit.Own, -1: no skill, then name says what it is. can: it works now. on: for a switch, whether it is chosen now; null for everything else.</summary>
    public class Act { public Group group; public string name; public int skill = -1; public Func<bool> can, on; public Action run; }

    /// <summary>The mode runs. Who: the hero that is shown.</summary>
    public static bool On { get; private set; } public static Job Who { get; private set; } = Job.Warrior;
    /// <summary>False: she waits for a button and only follows the stick. True: she fights the dummies by herself, with all her rules.</summary>
    public static bool Alone { get => alone; set { alone = value; foreach (var h in Hero.Team) h.Drill(0); } } static bool alone;
    /// <summary>1 as usual, less is slow motion.</summary>
    public static float Speed { get => speed; set { speed = Mathf.Clamp(value, .1f, 2); if (On) Fx.Speed = speed; } } static float speed = 1;
    /// <summary>The dummies stand still. False: they fight as in a round, but still never fall.</summary>
    public static bool Still { get; private set; } = true;
    /// <summary>An action is being shown.</summary>
    public static bool Busy { get; private set; }
    /// <summary>Heroes do nothing by themselves.</summary>
    public static bool Waits => On && !alone;

    static int back, crowd = 1; static Arena arena; static readonly List<Foe> dummies = new();          // back: the round that was interrupted, 0: none; crowd: how many dummies
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { On = alone = Busy = false; Still = true; speed = 1; back = 0; crowd = 1; arena = null; dummies.Clear(); }          // the editor keeps them from the last run

    /// <summary>Starts the scene again with this hero and the dummies; also to change the hero.</summary>
    public static void Enter(Job who) { if (!On) { back = Hero.Beaten ? 0 : Arena.Round; alone = false; Still = true; speed = 1; crowd = 1; } On = true; Who = who; Arena.Restart(); }
    /// <summary>Back to the fight. The interrupted round begins again, with the health and mana it had at its beginning; after a defeat a new game.</summary>
    public static void Leave() { if (!On) return; On = false; Arena.Return(back); }
    /// <summary>Everything as at the beginning. Speed, number of dummies and the switches stay.</summary>
    public static void Reset() { if (On) Arena.Restart(); }

    /// <summary>The healer has an ally with her, or her light would have nobody.</summary>
    public static Job[] Team => Who == Job.Healer ? new[] { Job.Healer, Job.Warrior } : new[] { Who };
    static Hero Star => Hero.Team.Count > 0 ? Hero.Team[0] : null; static Hero Ally => Hero.Team.Count > 1 ? Hero.Team[1] : null;
    static readonly Vector3 Place = new(-2.4f, 0, .3f), Behind = new(-4.2f, 0, .3f), Beside = new(-1.9f, 0, -.9f);          // where a hero stands who fights by hand, one who fights from afar, and the ally
    static readonly Vector3[] Spots = { new(1.6f, 0, .3f), new(2.7f, 0, 1.4f), new(2.7f, 0, -.8f), new(3.8f, 0, .3f), new(4.4f, 0, 1.7f), new(4.4f, 0, -1.1f), new(5.4f, 0, 1.0f), new(5.4f, 0, -.4f) };

    /// <summary>Arena runs this instead of the rounds.</summary>
    public static IEnumerator Run(Arena a)
    {
        arena = a; Busy = false; dummies.Clear(); Fx.Speed = speed; Star.Await(Star.Kit.Far ? Behind : Place); if (Ally) Ally.Await(Beside); Gather(crowd);
        while (true)
        {
            var h = Star; if (h && !h.Alive && h.Down > 2.4f && !Holy.Returning(h)) h.Rise(1);          // nobody stays down here; the ally does, until the healer calls her back or she is needed
            yield return null;
        }
    }

    static void Gather(int many)
    {
        crowd = many; dummies.RemoveAll(d => !d); while (dummies.Count > many) { UnityEngine.Object.Destroy(dummies[^1].gameObject); dummies.RemoveAt(dummies.Count - 1); }
        while (dummies.Count < many) dummies.Add(arena.Dummy(Spots[dummies.Count]));
    }
    /// <summary>The nearest dummy that can act now.</summary>
    static Foe Near(Hero h) { Foe best = null; float least = 1e9f; foreach (var d in dummies) if (d && d.Alive) { float far = (d.transform.position - h.transform.position).sqrMagnitude + (d.Stunned ? 400 : 0); if (far < least) { least = far; best = d; } } return best; }

    // ---------------------------------------------------------------- the buttons

    /// <summary>Everything this hero can show, in the order of the groups.</summary>
    public static List<Act> Actions(Job who)
    {
        var all = new List<Act>(); var kit = Kit.Of(who);
        void Add(Group g, string name, Func<IEnumerator> show, int skill = -1) => all.Add(new Act { group = g, name = name, skill = skill, can = Free, run = () => { if (Free()) arena.StartCoroutine(Show(show())); } });
        void Skill(int i, Func<IEnumerator> show) => Add(Group.Skills, (i < 4 ? kit.skills[i] : kit.Own).name, show, i);
        void Switch(string name, Func<bool> on, Action run) => all.Add(new Act { group = Group.Dummies, name = name, can = Free, on = on, run = () => { if (Free()) run(); } });

        switch (who)
        {
            case Job.Warrior:
                Skill(0, () => Blows(12)); Skill(1, Dome); Skill(2, Counters); Skill(3, Ultimate); Skill(4, Ember);
                Add(Group.Moves, "Attack 1", () => Blows(3)); Add(Group.Moves, "Attack 2", () => Blows(3, true)); Add(Group.Moves, "Flying knee", Knee);
                Add(Group.Moves, "Block and counter", () => Struck(Hero.Fate.Block)); Add(Group.Moves, "Evade and counter", () => Struck(Hero.Fate.Evade));
                Add(Group.Moves, "Evade a shot", () => Struck(Hero.Fate.Evade, Foe.Order.Star)); Add(Group.Moves, "Return a shot", () => Struck(Hero.Fate.Dome, Foe.Order.Star)); Add(Group.Moves, "Dome breaks", Breaks); break;
            case Job.Healer:
                Skill(0, Third); Skill(1, Sanctuary); Skill(2, Vow); Skill(3, Return); Skill(4, Gentle);
                Add(Group.Moves, "Holy shot", () => Blows(1)); Add(Group.Moves, "Staff push", Push); Add(Group.Moves, "Heal an ally", Grace); Add(Group.Moves, "Cleanse", Cleanse); break;
            default:          // not designed yet
                Skill(0, () => Blows(3)); if (kit.second == Kit.Second.Dome) Skill(1, () => Struck(Hero.Fate.Dome)); if (kit.second == Kit.Second.Slip) Skill(1, () => Struck(Hero.Fate.Evade)); Skill(3, Ultimate); break;
        }
        Add(Group.Happens, "Light hit", () => Struck(Hero.Fate.None)); Add(Group.Happens, "Heavy hit", () => Struck(Hero.Fate.None, Foe.Order.Heavy)); Add(Group.Happens, "Shot", () => Struck(Hero.Fate.None, Foe.Order.Star));
        Vector3 Off(Hero h, float far) => Flat_(h.transform.position - Near(h).transform.position).normalized * far;
        Add(Group.Happens, "Push", () => Now(h => h.React(Fighter.Reaction.Push, Off(h, .8f)))); Add(Group.Happens, "Pull", () => Now(h => h.React(Fighter.Reaction.Pull, Off(h, -.8f)))); Add(Group.Happens, "Throw", () => Now(h => h.React(Fighter.Reaction.Throw, Off(h, 1.7f)))); Add(Group.Happens, "Launch", () => Now(h => h.React(Fighter.Reaction.Launch, Vector3.zero))); Add(Group.Happens, "Slam", () => Now(h => h.React(Fighter.Reaction.Slam, Vector3.zero))); Add(Group.Happens, "Throw and stun", () => Now(h => h.React(Fighter.Reaction.Throw, Off(h, 1.7f), true)));
        Add(Group.Happens, "Stun", () => Now(h => h.Stagger((h.transform.position - Near(h).transform.position).normalized * 3, Defence.Held))); Add(Group.Happens, "Burn", () => Now(h => h.Ignite(Near(h), 5, 4))); Add(Group.Happens, "Poison", () => Now(h => h.Poison(Near(h), 5, 4)));
        Add(Group.Happens, "Lightning", Thunder); Add(Group.Happens, "Low health", () => Now(h => h.Leave(.2f))); Add(Group.Happens, "Full health", () => Now(h => h.Leave(1))); Add(Group.Happens, "Defeat", () => Fall(Star)); if (who == Job.Healer) Add(Group.Happens, "Ally defeated", () => Fall(Ally));

        Switch("One", () => crowd == 1, () => Gather(1)); Switch("Three", () => crowd == 3, () => Gather(3)); Switch("Eight", () => crowd == 8, () => Gather(8));
        Switch("Stand still", () => Still, () => Still = true); Switch("Fight back", () => !Still, () => Still = false);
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

    static IEnumerator Blows(int many, bool kicks = false) { Star.Drill(many, kicks); for (float t = 0; t < 14 && Star.Alive && Star.Drilling; t += Time.deltaTime) yield return null; yield return Wait(Star.Kit.Far ? 1.2f : .5f); }          // a shot has to arrive
    static IEnumerator Knee() { Star.Drill(1, knee: true); for (float t = 0; t < 6 && Star.Alive && Star.Drilling; t += Time.deltaTime) yield return null; }

    /// <summary>The nearest dummy comes and strikes, or throws; she answers it like this.</summary>
    static IEnumerator Struck(Hero.Fate fate, Foe.Order how = Foe.Order.Blow, Hero at = null)
    {
        var h = at ? at : Star; if (fate == Hero.Fate.Dome) { h.Refresh(); if (h.Health > h.maxHealth * .7f) h.Leave(.7f); }          // the dome heals: that has to be seen
        h.Expect(fate); var by = Near(h); by.Do(how, h); int met = h.Meets; for (float t = 0; t < 6 && h.Alive && h.Meets == met && (by.Ordered || t < 2.5f); t += Time.deltaTime) yield return null; yield return Wait(.6f);
    }
    /// <summary>After the dome she heals for some seconds.</summary>
    static IEnumerator Dome() { yield return Struck(Hero.Fate.Dome); yield return Rest(); yield return Wait(3); }
    static IEnumerator Counters() { yield return Struck(Hero.Fate.Block); yield return Rest(); yield return Wait(.6f); yield return Struck(Hero.Fate.Evade); }
    static IEnumerator Breaks()
    {
        var h = Star; h.Refresh(); h.Rear(Near(h)); yield return Wait(.7f); h.Absorb(9999); yield return Wait(.6f);
    }
    static IEnumerator Ultimate() { Star.Fill(); Star.Ask(); yield return Wait(.3f); }
    /// <summary>Little health is left: she strikes harder and wins health back.</summary>
    static IEnumerator Ember() { Star.Leave(.2f); yield return Wait(.4f); yield return Blows(5); }

    static IEnumerator Up() { if (Ally && !Ally.Alive && !Holy.Returning(Ally)) { Ally.Rise(1); yield return Wait(.6f); } }
    static IEnumerator Third() { yield return Up(); Ally.Leave(.5f); Star.Renew(); yield return Blows(3); }
    static IEnumerator Gentle() { Star.Leave(.5f); yield return Blows(1); yield return Wait(1.5f); }
    /// <summary>A dummy stands before her, then she uses it, then the next blow meets the petals.</summary>
    static IEnumerator Sanctuary() { yield return Up(); Ally.Leave(.5f); yield return Holds(); Star.Refresh(); Star.AskSkill(); yield return Wait(2); yield return Struck(Hero.Fate.None); }
    static IEnumerator Vow() { var h = Star; h.Renew(); h.Leave(.68f); yield return Struck(Hero.Fate.None); yield return Wait(1.6f); h.Leave(.35f); yield return Struck(Hero.Fate.None); yield return Wait(.6f); }
    static IEnumerator Return() { if (Ally.Alive) yield return Fall(Ally); yield return Ultimate(); for (float t = 0; t < 5 && !Ally.Alive; t += Time.deltaTime) yield return null; yield return Wait(1); }
    static IEnumerator Grace() { yield return Up(); Ally.Leave(.3f); yield return Ultimate(); yield return Wait(1); }
    static IEnumerator Cleanse() { yield return Up(); var by = Near(Star); foreach (var h in Hero.Team) { h.Ignite(by, 6, 3); h.Poison(by, 6, 3); } yield return Wait(1.2f); Star.Refresh(); Star.AskSkill(); yield return Wait(.8f); }
    static IEnumerator Push() { yield return Holds(); yield return Blows(1); }
    /// <summary>The nearest dummy comes up to her and stays there for a moment.</summary>
    static IEnumerator Holds() { var by = Near(Star); by.Do(Foe.Order.Hold, Star); for (float t = 0; t < 4 && !Star.Close; t += Time.deltaTime) yield return null; yield return Wait(.3f); }

    static IEnumerator Thunder() { Weather.Thunder(Star.transform.position); yield return Wait(1.4f); }
    /// <summary>Beaten. The healer's vow holds twice before that, as always.</summary>
    static IEnumerator Fall(Hero h) { for (float t = 0; t < 6 && h.Alive; t += Time.deltaTime) { if (!h.Safe) h.Take(h, new Fighter.Strike { damage = 9999, freeze = .05f, push = 1, heavy = true }, h.transform.position + Vector3.up * .6f); yield return null; } yield return Wait(1.4f); }
}
