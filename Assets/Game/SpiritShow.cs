using UnityEngine;

/// <summary>Which picture belongs to which move of Evamor (names: Design/EVAMOR.md, "Names of the moves"). The rules tell only what happens; everything that is seen of it is chosen here, from the pieces in SpiritForms.cs and SpiritArt.cs.</summary>
public static class SpiritShow
{
    // Metres and seconds of the rules that a picture needs.
    const float DoomHolds = 3, MarkLasts = 5, VeilWide = 2.6f, VeilLasts = 5, CallWide = 3, SlamWide = 3.2f, RainWide = 2.4f, ConeWide = 2.8f, ConeOpen = 110, SpearCore = 1, SpearWide = 2.8f, HeavenLasts = 3, HowlWide = 5, FastLasts = 3;
    const float Again = .35f;          // so often at most the thread between the sisters is seen
    static float harmed = -9, healed = -9;

    static Vector3 Chest(Component who) => Fighter.Spot_(who.transform) + Vector3.up * .72f;
    static Vector3 Hand(Hero h) => h.Armed && h.Frame.Spirit.Archer ? h.Frame.Spirit.Bow : Chest(h);

    /// <summary>A move begins. seconds: until its blow falls or its way ends; at: the place it is about; on: the enemy, or null.</summary>
    public static void Acted(Hero h, string name, float seconds, Vector3 at, Fighter on)
    {
        if (!h) return; var here = Fighter.Spot_(h.transform); bool white = h.half == Hero.Half.Eva; var to = on ? Chest(on) : at + Vector3.up * .72f; var way = to - Chest(h); way = way.sqrMagnitude > .01f ? way.normalized : h.transform.forward;
        switch (name)
        {
            // Eva, two swords
            case "dash": SpiritArt.Slip(here, at, true, seconds); SpiritArt.After(seconds, () => SpiritArt.Haste(h.transform, true, FastLasts)); break;
            case "parry": SpiritArt.Parry(Chest(h) + way * .5f, way); break;
            case "behind": SpiritArt.Slip(here, at, true, seconds * .6f); SpiritArt.After(seconds, () => SpiritArt.Weak(to, to - (at + Vector3.up * .72f))); break;
            case "doom": SpiritArt.Great(h.transform, true); SpiritArt.Slip(here, at, true, seconds); if (on) SpiritArt.After(seconds, () => SpiritArt.Doom(on.transform, DoomHolds)); break;
            // Mor, the bow
            case "marked": if (on) SpiritArt.After(seconds, () => SpiritArt.Mark(on.transform, MarkLasts)); break;
            case "away": SpiritArt.Slip(here, at, false, seconds); SpiritArt.After(seconds, () => SpiritArt.Haste(h.transform, false, FastLasts)); break;
            case "dark": SpiritArt.Great(h.transform, false); SpiritArt.Herald(Hand(h), at, CallWide, seconds); break;
            case "volley1": SpiritArt.Volley(Hand(h), at, VeilWide, seconds); SpiritArt.After(seconds, () => SpiritArt.Veil(at, VeilWide, VeilLasts)); break;
            case "volley2": case "volley3": SpiritArt.Volley(Hand(h), at, VeilWide, seconds); break;
            // the angel
            case "leap": SpiritArt.Soar(here); break;
            case "slam": SpiritArt.Descend(at, SlamWide, seconds); break;
            case "bash": SpiritArt.Slip(here, at, true, seconds); SpiritArt.After(seconds, () => SpiritArt.Bash(to - way * .3f, way)); break;
            case "cone": SpiritArt.After(seconds, () => SpiritArt.Cone(here, way, ConeWide, ConeOpen)); break;
            case "swap": SpiritArt.Slip(here, at, true, seconds); break;
            case "rain": SpiritArt.Rain(Hand(h), at, RainWide, seconds); break;
            case "beam": SpiritArt.After(seconds, () => SpiritArt.Ray(Hand(h), at + Vector3.up * .72f, .30f)); break;
            case "heaven": SpiritArt.Great(h.transform, true, 1.25f); foreach (var a in Hero.Team) if (a.Alive) SpiritArt.After(seconds, () => SpiritArt.Heaven(a.transform, HeavenLasts)); break;
            case "spear": SpiritArt.Great(h.transform, true, 1.25f); SpiritArt.Spear(at, SpearCore, SpearWide, seconds); break;
            // the wolf
            case "bite": SpiritArt.After(seconds, () => SpiritArt.Claw(to, (way + Vector3.down * .5f).normalized, .75f)); break;
            case "claw": SpiritArt.After(seconds, () => SpiritArt.Claw(to, way)); break;
            case "maul": SpiritArt.After(seconds, () => SpiritArt.Claw(to, (way + Vector3.down * .9f).normalized, 1.35f)); break;
            case "smoke": SpiritArt.Vanish(here, false); SpiritArt.After(Mathf.Max(0, seconds - .25f), () => SpiritArt.Vanish(at, true)); break;
            case "rend": { var by = Vector3.ProjectOnPlane(way, Vector3.up).normalized; var foot = on ? Fighter.Spot_(on.transform) : at; SpiritArt.After(seconds, () => SpiritArt.Rip(foot - by * 1.2f, foot + by * 1.2f)); break; }
            case "howl": SpiritArt.Great(h.transform, false, 1.3f); SpiritArt.After(seconds, () => SpiritArt.Howl(h.transform, HowlWide)); foreach (var a in Hero.Team) if (a.Alive) SpiritArt.After(seconds + .15f, () => SpiritArt.Coil(a.transform, false, true, 1.2f)); break;
        }
    }

    /// <summary>One form has become another. wolf: she is the wolf now; true_: it is the form she keeps, and not only a change of role or a moment.</summary>
    public static void Formed(Hero h, bool wolf, bool true_) { if (!h) return; bool white = h.half == Hero.Half.Eva; if (true_) SpiritArt.Great(h.transform, white, 1.45f); SpiritArt.Turn(h.transform, white, wolf ? 1.05f : .80f, 1.85f); }

    /// <summary>A part of what hurts one goes over to her sister (black), or of what heals her (white).</summary>
    public static void Went(Hero from, Hero to, bool heals) { if (!from || !to || Time.time - (heals ? healed : harmed) < Again) return; if (heals) healed = Time.time; else harmed = Time.time; Passes++; Heals = heals; SpiritArt.Share(from.transform, to.transform, heals); }
    /// <summary>For the health bars (Bond.cs): how often something went over, and what it was the last time.</summary>
    public static int Passes { get; private set; } public static bool Heals { get; private set; }
    /// <summary>For a new fight: the clock may have begun again.</summary>
    public static void Clear() => harmed = healed = -9;
}
