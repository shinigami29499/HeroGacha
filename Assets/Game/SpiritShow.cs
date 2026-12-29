using System.Collections.Generic;
using UnityEngine;

/// <summary>Which picture belongs to which move of Evamor (names: Design/EVAMOR.md, "Names of the moves"). The rules tell only what happens; everything that is seen of it is chosen here, from the pieces in SpiritForms.cs and SpiritArt.cs.</summary>
public static class SpiritShow
{
    const float ConeWide = 2.8f, ConeOpen = 110;          // the wide blow of the spear: metres and degrees
    const float Beside = .95f;          // so far from an enemy her ways end
    const float HuntRest = .6f;          // after so long without a strike the next one opens a new hunt
    const float Again = .35f;          // so often at most the thread between the sisters is seen
    static float harmed = -9, healed = -9; static readonly Dictionary<Hero, (float when, Vector3 at)> hunts = new();

    /// <summary>From now on the rules are heard. They forget everybody who listens when the game starts (Hero.Deaf_), so this comes after it.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void Listen() { Hero.Acted -= Moves; Hero.Acted += Moves; Hero.Formed -= Changes; Hero.Formed += Changes; Hero.Passed -= Hurts; Hero.Passed += Hurts; Hero.Shared -= Mends; Hero.Shared += Mends; }
    static void Moves(Hero h) => Acted(h, h.Act, h.ActFor, h.ActAt, h.ActOn);
    static void Hurts(Hero from, Hero to, float much) => Went(from, to, false); static void Mends(Hero from, Hero to, float much) => Went(from, to, true);
    /// <summary>From spear to bow and back is a move of its own ("swap"). When a round begins anew with one of them down, she has her true form already and nothing is shown.</summary>
    static void Changes(Hero h, Form old, Form now) { if (now == Form.Sister) Formed(h, false, false); else if (old == Form.Sister && Arena.Fighting) Formed(h, now == Form.Wolf, true); }

    static Vector3 Flat(Vector3 v) => new(v.x, 0, v.z);
    static Vector3 Chest(Component who) => Fighter.Spot_(who.transform) + Vector3.up * .72f;
    static Vector3 Hand(Hero h) => h.Armed && h.Frame.Spirit.Archer ? h.Frame.Spirit.Bow : Chest(h);

    /// <summary>A move begins. seconds: until its blow falls or its way ends; at: the place it is about; on: the enemy, or null.</summary>
    public static void Acted(Hero h, string name, float seconds, Vector3 at, Fighter on)
    {
        if (!h || h.half == Hero.Half.None) return; var here = Fighter.Spot_(h.transform); bool white = h.half == Hero.Half.Eva; var to = on ? Chest(on) : at + Vector3.up * .72f; var way = to - Chest(h); way = way.sqrMagnitude > .01f ? way.normalized : h.transform.forward;
        if (on && Flat(at - Fighter.Spot_(on.transform)).magnitude < .1f && Flat(at - here) is { magnitude: > Beside } far) at -= far.normalized * Beside;          // a way ends beside the enemy, not inside it
        switch (name)
        {
            // Eva, two swords
            case "dash": SpiritArt.Slip(here, at, true, seconds); SpiritArt.After(seconds, () => SpiritArt.Haste(h.transform, true, Hero.StepTime)); break;
            case "parry": SpiritArt.Parry(Chest(h) + way * .5f, way); if (on) SpiritArt.Slip(here, Fighter.Spot_(on.transform) + Flat(way).normalized * Beside, true, .22f); break;
            case "behind": SpiritArt.After(seconds, () => SpiritArt.Weak(to, way)); break;
            case "doom": SpiritArt.Great(h.transform, true); SpiritArt.Slip(here, at, true, seconds); if (on) SpiritArt.After(seconds, () => SpiritArt.Doom(on.transform, Hero.VeilHold)); break;
            // Mor, the bow
            case "marked": if (on) SpiritArt.After(seconds, () => SpiritArt.Mark(on.transform, Hero.MarkTime)); break;
            case "away": SpiritArt.Slip(here, at, false, seconds); SpiritArt.After(seconds, () => SpiritArt.Haste(h.transform, false, Hero.SlipTime)); break;
            case "dark": SpiritArt.Great(h.transform, false); SpiritArt.Herald(Hand(h), at, Hero.CallWide, seconds); break;
            case "volley1": SpiritArt.Volley(Hand(h), at, Hero.VeilWide, seconds); SpiritArt.After(seconds, () => SpiritArt.Veil(at, Hero.VeilWide, Hero.VeilTime)); break;
            case "volley2": case "volley3": SpiritArt.Volley(Hand(h), at, Hero.VeilWide, seconds); break;
            // the angel
            case "leap": if (h.Borrowed) Formed(h, false, false); SpiritArt.Soar(here); break;
            case "slam": SpiritArt.Descend(at, h.Borrowed ? Hero.CallWide : Hero.DescentWide, seconds); if (h.Borrowed) SpiritArt.After(seconds + Hero.CallStays, () => Formed(h, false, false)); break;          // the bodies are exchanged Swaps after she is herself again (FormBody.cs), when the light has closed
            case "bash": SpiritArt.Slip(here, at, true, seconds); SpiritArt.After(seconds, () => SpiritArt.Bash(to - way * .3f, way)); break;
            case "cone": SpiritArt.After(seconds, () => SpiritArt.Cone(here, way, ConeWide, ConeOpen)); break;
            case "rally": SpiritArt.Slip(here, at, true, seconds); SpiritArt.After(seconds, () => SpiritArt.Haste(h.transform, true, Hero.StepTime)); break;
            case "shelter":
                // her spear sweeps all round her at the edge of the barrier, and light winds round everybody it covers (the barrier itself is Holy.Barrier in the rules)
                SpiritArt.After(seconds, () => { SpiritArt.Cone(here, h.transform.forward, Hero.RallyWide, 355); foreach (var a in Hero.Team) if (a.Alive && Flat(Fighter.Spot_(a.transform) - here).magnitude < Hero.RallyWide) SpiritArt.Coil(a.transform, true, false, 1.2f); });
                break;
            case "taunt": foreach (var f in Fighter.All) if (f is Foe { Alive: true } foe && Flat(Fighter.Spot_(foe.transform) - here).magnitude < Hero.RallyWide) SpiritArt.Parry(Chest(foe), here - Fighter.Spot_(foe.transform)); break;
            case "swap": if (Flat(at - here).magnitude > .3f) SpiritArt.Slip(here, at, true, seconds); SpiritArt.After(Mathf.Max(0, seconds - SpiritArt.Swaps), () => Formed(h, false, false)); break;
            case "rain": SpiritArt.Rain(Hand(h), at, Hero.RainWide_, seconds); break;
            case "beam": SpiritArt.Ray(Hand(h), here + Flat(at - here) + Vector3.up * .72f, .30f, seconds); break;
            case "heaven": SpiritArt.Great(h.transform, true, 1.25f); foreach (var a in Hero.Team) if (a.Alive) SpiritArt.After(seconds, () => SpiritArt.Heaven(a.transform, Hero.WingsTime)); break;
            case "spear": SpiritArt.Great(h.transform, true, .65f); SpiritArt.Spear(at, Hero.StarCore, Hero.StarWide, seconds); break;
            // the wolf
            case "bite": SpiritArt.After(seconds, () => SpiritArt.Claw(to, (way + Vector3.down * .5f).normalized, .75f)); break;
            case "claw": SpiritArt.After(seconds, () => SpiritArt.Claw(to, way)); break;
            case "maul": SpiritArt.After(seconds, () => SpiritArt.Claw(to, (way + Vector3.down * .9f).normalized, 1.35f)); break;
            case "smoke": SpiritArt.Vanish(here, false); SpiritArt.After(Mathf.Max(0, seconds - .25f), () => SpiritArt.Vanish(at, true)); break;
            case "rend":
            {
                // every strike comes out of the smoke of the one before it; the first one opens the night
                if (!hunts.TryGetValue(h, out var last) || Time.time - last.when > HuntRest || Time.time < last.when) SpiritArt.Great(h.transform, false, 1.45f); else SpiritArt.Slip(last.at, here, false, seconds); hunts[h] = (Time.time, here);
                var by = Vector3.ProjectOnPlane(way, Vector3.up).normalized; var foot = on ? Fighter.Spot_(on.transform) : at; SpiritArt.After(seconds, () => SpiritArt.Rip(foot - by * 1.2f, foot + by * 1.2f)); break;
            }
            case "howl": SpiritArt.Great(h.transform, false, .65f); SpiritArt.After(seconds, () => SpiritArt.Howl(h.transform, Hero.HowlWide)); foreach (var a in Hero.Team) if (a.Alive) SpiritArt.After(seconds + .15f, () => SpiritArt.Coil(a.transform, false, true, 1.2f)); break;
        }
    }

    /// <summary>One form has become another. wolf: she is the wolf now; true_: it is the form she keeps, and not only a change of role or a moment.</summary>
    public static void Formed(Hero h, bool wolf, bool true_) { if (!h) return; bool white = h.half == Hero.Half.Eva; if (true_) SpiritArt.Great(h.transform, white, 1.45f); SpiritArt.Turn(h.transform, white, wolf ? 1.35f : .80f, wolf ? 1.75f : 1.85f); }          // the wolf is longer than she is high

    /// <summary>A part of what hurts one goes over to her sister (black), or of what heals her (white).</summary>
    public static void Went(Hero from, Hero to, bool heals) { if (!from || !to || Time.time - (heals ? healed : harmed) < Again) return; if (heals) healed = Time.time; else harmed = Time.time; Passes++; Heals = heals; SpiritArt.Share(from.transform, to.transform, heals); }
    /// <summary>For the health bars (Bond.cs): how often something went over, and what it was the last time.</summary>
    public static int Passes { get; private set; } public static bool Heals { get; private set; }
    /// <summary>For a new fight: the clock may have begun again.</summary>
    public static void Clear() { harmed = healed = -9; hunts.Clear(); }
}
