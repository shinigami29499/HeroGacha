/// <summary>What a hero or an enemy is made of (Design/ELEMENTS.md; owner, 30 December 2026: "add counter element pro and cons"). Two circles of three; each one beats one and loses to one: fire melts ice, ice stills water, water puts out fire; light drives out the dark, the dark swallows spirits, spirits pass through light.</summary>
public enum Element { None, Fire, Ice, Water, Light, Dark, Spirit }

/// <summary>The rule of the elements, and which element the enemies of a fight have. Every hit, burn and bleed asks Against; healing and barriers have no element.</summary>
public static class Elements
{
    /// <summary>So much more damage does an element do to the one it beats, and so much less to the one that beats it. It is no stack: it counts on top of them, like the defense of a class.</summary>
    public const float Edge = .20f;
    /// <summary>The passive of the mages: so much more damage where their element is strong, instead of Edge. Being weak costs them as much as everybody.</summary>
    public const float MageEdge = .35f;
    /// <summary>Only for checks: false, and no element does anything.</summary>
    public static bool On = true;

    /// <summary>The one this element beats.</summary>
    public static Element Beats(Element e) => e switch { Element.Fire => Element.Ice, Element.Ice => Element.Water, Element.Water => Element.Fire, Element.Light => Element.Dark, Element.Dark => Element.Spirit, Element.Spirit => Element.Light, _ => Element.None };
    /// <summary>The one that beats this element.</summary>
    public static Element Fears(Element e) => Beats(Beats(e));
    /// <summary>1: by is strong against on, -1: weak, 0: neither.</summary>
    public static int Sign(Element by, Element on) => !On || by == Element.None || on == Element.None ? 0 : Beats(by) == on ? 1 : Beats(on) == by ? -1 : 0;
    /// <summary>What the damage of by to on is multiplied with.</summary>
    public static float Against(Element by, Element on) => 1 + Edge * Sign(by, on);

    // The enemies of each story fight: two of three and the giant have the first element, every third the second. Every hero is strong in some chapters and weak in others.
    static readonly (Element most, Element some)[] Fights =
    {
        (Element.Ice, Element.Ice),                  // 1 Gloam
        (Element.Dark, Element.Ice),                 // 2 great Gloam
        (Element.Water, Element.Dark),               // 3 Gloam at the ford
        (Element.Ice, Element.Dark),                 // 4 the Eldest
        (Element.Dark, Element.Spirit),              // 5 Gloam at the farm
        (Element.Spirit, Element.Dark),              // 6 Gloam over the town
        (Element.Light, Element.Dark),               // 7 pale robes
        (Element.Water, Element.Ice),                // 8 Bright Guard
        (Element.Fire, Element.Dark),                // 9 Gloam on the road
        (Element.Water, Element.Dark),               // 10 Gloam after the newcomer
        (Element.Spirit, Element.Ice),               // 11 Gloam under the village
        (Element.Ice, Element.Water),                // 12 Bright Guard
        (Element.Ice, Element.Dark),                 // 13 Gloam on the trail
        (Element.Water, Element.Ice),                // 14 Bright Guard
        (Element.Ice, Element.Water),                // 15 Bright Guard captain
        (Element.Ice, Element.Dark),                 // 16 palace guard
        (Element.Water, Element.Dark),               // 17 Gloam in the palace
        (Element.Water, Element.Dark),               // 18 Gloam from the lake
        (Element.Dark, Element.Spirit),              // 19 the stair
        (Element.Light, Element.Fire),               // 20 Nashira's lies
        (Element.Ice, Element.Spirit),               // 21 Gloam on the stair
        (Element.Light, Element.Fire),               // 22 the Vigil
        (Element.Water, Element.Light),              // 23 things in the black mere
        (Element.Dark, Element.Spirit),              // 24 Wickmen
        (Element.Spirit, Element.Dark),              // 25 keepers of the orchard
        (Element.Dark, Element.Ice),                 // 26 Wickmen
        (Element.Dark, Element.Light),               // 27 the dark come for Lielle
        (Element.Ice, Element.Dark),                 // 28 the Eldest
        (Element.Spirit, Element.Dark),              // 29 the hill of lamps
        (Element.Dark, Element.Spirit),              // 30 the Lady's hosts
        (Element.Light, Element.Fire),               // 31 gilt lions
        (Element.Light, Element.Dark),               // 32 pale robes
        (Element.Light, Element.Fire),               // 33 the Vigil
        (Element.Water, Element.Light),              // 34 Gloam from the well
        (Element.Light, Element.Spirit),             // 35 the Vigil
        (Element.Spirit, Element.Light),             // 36 pale robes in the vault
        (Element.Light, Element.Dark),               // 37 the Council's servants
        (Element.Light, Element.Fire),               // 38 the Vigil
        (Element.Light, Element.Dark),               // 39 the Gilded Mother
        (Element.Light, Element.Water),              // 40 the last rank
        (Element.Ice, Element.Ice),                  // 41 rime stags
        (Element.Dark, Element.Ice),                 // 42 Gloam among the sleepers
        (Element.Ice, Element.Fire),                 // 43 young hunters
        (Element.Ice, Element.Spirit),               // 44 the guard asleep
        (Element.Water, Element.Ice),                // 45 stone pilgrim of the storm
        (Element.Dark, Element.Spirit),              // 46 Wickmen
        (Element.Ice, Element.Light),                // 47 the eldest of the guard
        (Element.Dark, Element.Ice),                 // 48 great Gloam
        (Element.Ice, Element.Fire),                 // 49 the roused guard
        (Element.Water, Element.Spirit),             // 50 the Last Gale
        (Element.Water, Element.Light),              // 51 tide serpents
        (Element.Fire, Element.Water),               // 52 bottle runners
        (Element.Water, Element.Spirit),             // 53 Drowned Watch
        (Element.Water, Element.Ice),                // 54 tide serpents
        (Element.Fire, Element.Water),               // 55 captains' crews
        (Element.Spirit, Element.Fire),              // 56 Patchwork
        (Element.Water, Element.Spirit),             // 57 Drowned Watch
        (Element.Water, Element.Fire),               // 58 harbour folk
        (Element.Spirit, Element.Fire),              // 59 Hazard
        (Element.Fire, Element.Ice),                 // 60 the losers with iron
        (Element.Fire, Element.Fire),                // 61 ember foxes
        (Element.Fire, Element.Dark),                // 62 Kiln Brutes
        (Element.Dark, Element.Fire),                // 63 Bargainers
        (Element.Fire, Element.Spirit),              // 64 Cinderlings
        (Element.Dark, Element.Fire),                // 65 the collectors
        (Element.Fire, Element.Dark),                // 66 great Brute
        (Element.Spirit, Element.Fire),              // 67 Patchwork
        (Element.Fire, Element.Ice),                 // 68 the Foreman's Brutes
        (Element.Fire, Element.Dark),                // 69 the Foreman
        (Element.Fire, Element.Light),               // 70 the last Brutes
        (Element.Spirit, Element.Water),             // 71 thorn boars
        (Element.Light, Element.Ice),                // 72 guards of both kingdoms
        (Element.Spirit, Element.Fire),              // 73 woken beasts
        (Element.Fire, Element.Light),               // 74 War's quarrel
        (Element.Fire, Element.Dark),                // 75 War's soldiers
        (Element.Spirit, Element.Fire),              // 76 soldiers of no colour
        (Element.Fire, Element.Spirit),              // 77 War's men
        (Element.Light, Element.Water),              // 78 gold, silver and beasts
        (Element.Fire, Element.Dark),                // 79 War
        (Element.Light, Element.Water),              // 80 axe crews with lanterns
        (Element.Spirit, Element.Water),             // 81 the Unclaimed
        (Element.Spirit, Element.Light),             // 82 Echoes
        (Element.Spirit, Element.Water),             // 83 the Unclaimed
        (Element.Fire, Element.Spirit),              // 84 Echoes of the fire
        (Element.Water, Element.Spirit),             // 85 Echoes of the pools
        (Element.Ice, Element.Spirit),               // 86 Echoes of the shut village
        (Element.Spirit, Element.Light),             // 87 the Unclaimed
        (Element.Spirit, Element.Water),             // 88 the Unclaimed
        (Element.Light, Element.Light),              // 89 Dream's sleepers
        (Element.Light, Element.Fire),               // 90 Dream
        (Element.Spirit, Element.Dark),              // 91 Gloam in the net
        (Element.Dark, Element.Light),               // 92 the dark in his shape
        (Element.Ice, Element.Dark),                 // 93 the grey at the gate
        (Element.Water, Element.Light),              // 94 Gloam at the ford
        (Element.Dark, Element.Ice),                 // 95 great Gloam
        (Element.Dark, Element.Light),               // 96 the man himself
        (Element.Light, Element.Water),              // 97 echoes of the five gods
        (Element.Ice, Element.Light),                // 98 Gloam on the mountain
        (Element.Dark, Element.Fire),                // 99 What He Carries
        (Element.Fire, Element.Ice),                 // 100 the last knot
        (Element.Ice, Element.Dark),                 // 101 strays over the fence
        (Element.Dark, Element.Spirit),              // 102 the last Gloam
    };
    /// <summary>The two elements of a story fight, for the page before it: which most of the enemies have and the giant, and which the others have.</summary>
    public static (Element most, Element some) Of(int chapter) => Fights[chapter % Fights.Length];
    /// <summary>In the endless fight every round has one element, in turn.</summary>
    public static Element Turn(int round) => (Element)(1 + (round - 1) % 6);
    /// <summary>The element of number i of a round. chapter -1: the endless fight.</summary>
    public static Element Foe(int chapter, int round, int i, bool giant) => chapter < 0 ? Turn(round) : !giant && i % 3 == 2 ? Of(chapter).some : Of(chapter).most;
}

public partial class Fighter
{
    /// <summary>The element of this one; None for the plain ones of the playground and of checks.</summary>
    public virtual Element Element => Element.None;
    /// <summary>What the element does to the damage of this attacker here; nobody: 1.</summary>
    public float Versus(Fighter by) => !by ? 1 : by is Hero { Class: Job.Mage } && Elements.Sign(by.Element, Element) > 0 ? 1 + Elements.MageEdge : Elements.Against(by.Element, Element);
}

public partial class Hero { public override Element Element => Kit.element; }

public partial class Foe
{
    /// <summary>Given when it is sent into the fight (Arena.Send).</summary>
    public Element Made; public override Element Element => Made;
}
