using UnityEngine;

/// <summary>What Celeste's light does to any fighter, hero or enemy: it cleanses, and Weaken takes strength from a blow. The numbers stand in Celeste.</summary>
public partial class Fighter
{
    float weakUntil;          // the moment Weaken ends
    /// <summary>Seconds Weaken still lasts.</summary>
    public float WeakenLeft => Alive ? Mathf.Max(0, weakUntil - Time.time) : 0;
    public bool Weakened => WeakenLeft > 0;
    /// <summary>Part of its damage that this one deals now. It counts for the health taken, not for how hard a blow strikes against the defence.</summary>
    public float Dealt => Weakened ? 1 - Celeste.WeakenCut : 1;
    /// <summary>Weaken starts again; it never adds up and never gets shorter.</summary>
    public void Weaken(float seconds) { if (Alive) weakUntil = Mathf.Max(weakUntil, Time.time + seconds); }
    /// <summary>A blow of this one has landed on somebody.</summary>
    protected virtual void Weakens(Fighter other) { }

    /// <summary>Only for checks: somebody has been cleansed out of a stun.</summary>
    public static System.Action<Fighter> Cleaned;

    /// <summary>Takes burn, poison, bleed, stun, silence, defense break and Weaken off. Whoever lies on the floor stands up as always, only without the wait. True: something was taken off.</summary>
    public bool Cleanse()
    {
        if (!Alive) return false; bool had = Dizzy || Poisoned || Weakened || Silenced || Broken; had |= Drain() > 0;
        // The entries stay until Smart drops them in its next picture: the vow may cleanse while Smart walks through this list.
        foreach (var b in burns) { had |= b.level > 0 || b.stacks > 0; b.levels.Clear(); b.stacks = 0; }
        poisoned = 0; weakUntil = silentUntil = brokenUntil = 0;
        if (Dizzy) { Cleaned?.Invoke(this); dizzy = 0; knocked = false; if (tumble == null || tumble.Now is Tumble.Part.None or Tumble.Part.Reels) stun = 0; }
        return had;
    }
}
