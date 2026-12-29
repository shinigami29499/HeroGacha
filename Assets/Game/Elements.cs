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
        (Element.Ice, Element.Ice),            // Lin alone: her fire is strong here, so the first fight shows what an element does
        (Element.Dark, Element.Ice),
        (Element.Light, Element.Fire),
        (Element.Spirit, Element.Ice),
        (Element.Water, Element.Light),
        (Element.Ice, Element.Spirit),
        (Element.Fire, Element.Water),
        (Element.Dark, Element.Fire),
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
