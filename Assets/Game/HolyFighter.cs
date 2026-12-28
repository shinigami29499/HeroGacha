using UnityEngine;

/// <summary>What Celeste's light does to any fighter, hero or enemy: it cleanses, and Weaken takes strength from a blow. The numbers stand in Celeste.</summary>
public partial class Fighter
{
    public bool Weakened => Left(Source.GentleFlame) > 0;
    /// <summary>Weaken: less attack for some seconds.</summary>
    public void Weaken(Fighter by, float seconds) => Grant(Source.GentleFlame, by, Trait.Attack, -Celeste.WeakenStacks, seconds);
    /// <summary>A blow of this one has landed on somebody.</summary>
    protected virtual void Weakens(Fighter other) { }

    /// <summary>Only for checks: somebody has been cleansed out of a stun.</summary>
    public static System.Action<Fighter> Cleaned;

    /// <summary>Takes burn, poison, bleed, stun, silence and all stacks of less attack and less defense off. Whoever lies on the floor stands up as always, only without the wait. True: something was taken off.</summary>
    public bool Cleanse()
    {
        if (!Alive) return false; bool had = Dizzy || Poisoned || Silenced; had |= Purge(); had |= Drain() > 0;
        // The entries stay until Smart drops them in its next picture: the vow may cleanse while Smart walks through this list.
        foreach (var b in burns) { had |= b.level > 0 || b.stacks > 0; b.levels.Clear(); b.stacks = 0; }
        poisoned = 0; silentUntil = 0;
        if (Dizzy) { Cleaned?.Invoke(this); dizzy = 0; knocked = false; if (tumble == null || tumble.Now is Tumble.Part.None or Tumble.Part.Reels) stun = 0; }
        return had;
    }
}
