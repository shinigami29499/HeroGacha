using UnityEngine;

/// <summary>Cold on a fighter, from the second warrior (Design/FROST.md). Stacks of chill make it walk slower; a new stack starts the time of all of them again. With all of them it freezes: a real stun, the one every stun is, so whoever cannot be stunned now keeps the stacks and freezes when that is over. Freezing uses the stacks up.</summary>
public partial class Fighter
{
    public const int ChillMost = 5; public const float ChillLasts = 4, ChillSlow = .06f;          // stacks at most, and so many freeze; seconds; so much slower on foot for each

    int cold; float chilling; Hero cooler; bool iced;          // cold: stacks; chilling: seconds left; cooler: who made the last one; iced: the stun that runs is her ice
    public int ChillStacks => Alive && chilling > 0 ? cold : 0; public float ChillTime => ChillStacks > 0 ? chilling : 0;
    /// <summary>Stunned by her ice at this moment.</summary>
    public bool Frozen => iced && Dizzy;
    /// <summary>The same for somebody who has just fallen: what was on it when it fell.</summary>
    internal int Cold => chilling > 0 ? cold : 0; internal bool Frozen_ => iced;
    /// <summary>What its steps are multiplied with.</summary>
    protected float Chilly => 1 - ChillSlow * ChillStacks;
    /// <summary>For the checks: so often somebody froze.</summary>
    public static int Freezes;
    /// <summary>Somebody froze, by this hero. For effects and sound.</summary>
    public static event System.Action<Fighter, Hero> Froze;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Thaws() { Froze = null; Freezes = 0; }

    public void Chill(Hero by, int stacks) { if (!Alive || !by || stacks <= 0 || Frozen) return; cold = Mathf.Min(ChillMost, ChillStacks + stacks); chilling = ChillLasts; cooler = by; }
    /// <summary>Freezes it now, if a stun can hold it. great: an ultimate, which also goes through the breath after an earlier stun.</summary>
    public bool Freeze(Hero by, bool great = false)
    {
        if (!Alive || Safe || Sealed || Firm || Clearheaded && !great || !React(Reaction.None, Vector3.zero, true, great) || !Dizzy) return false;
        cold = 0; chilling = 0; iced = true; Grant(Source.Brittle, by, Trait.Defense, -Hero.BrittleStacks, Hero.BrittleTime); Freezes++; Froze?.Invoke(this, by); by.Iced(); return true;
    }
    void Chills_()
    {
        if (iced && !Dizzy) iced = false; if (chilling <= 0) return; if (!Alive || (chilling -= Time.deltaTime) <= 0) { cold = 0; chilling = 0; return; } if (cold >= ChillMost && cooler) Freeze(cooler);
    }
}
