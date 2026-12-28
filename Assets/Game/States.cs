using UnityEngine;

/// <summary>What is on a fighter now, for icons and explanations. Only to be read: nothing here changes a rule.</summary>
public partial class Fighter
{
    public enum Mark { Stun, Burn, Poison, Flame, Dome, Sanctuary, Light, Invulnerable, Song, Blessing, Wall, Weaken, Barrier, Bleed, Silence, Break }
    /// <summary>left: seconds it still lasts; full: how long it lasted when it began, 0 if nobody knows; count: stacks, 1 for whatever does not stack; level: of the burn, 0 for everything else. The burn is the highest entry with the longest time of all levels; it stands here as soon as there are stacks, level 0 and their time while it only builds up.</summary>
    public readonly struct State { public readonly Mark what; public readonly float left, full; public readonly int count, level; public State(Mark what, float left, float full = 0, int count = 1, int level = 0) { this.what = what; this.left = left; this.full = full; this.count = count; this.level = level; } }
    /// <summary>As many states as somebody can have at once.</summary>
    public const int MostStates = 16;

    /// <summary>Writes the states into this list (MostStates long, made once and used again) and gives back how many there are.</summary>
    public virtual int States(State[] into)
    {
        int n = 0; if (Dizzy) into[n++] = new State(Mark.Stun, StunLeft, StunFull); if (Alive && Hottest() is { } b) into[n++] = b.level > 0 ? new State(Mark.Burn, BurnTime, Hero.BurnLasts, b.stacks, b.level) : new State(Mark.Burn, b.wait, Hero.StacksLast, b.stacks); if (Poisoned) into[n++] = new State(Mark.Poison, PoisonTime); if (Weakened) into[n++] = new State(Mark.Weaken, WeakenLeft, Celeste.WeakenTime); if (BleedStacks > 0) into[n++] = new State(Mark.Bleed, BleedTime, BleedLasts, BleedStacks); if (Silenced) into[n++] = new State(Mark.Silence, SilenceLeft, SilenceLasts); if (Broken) into[n++] = new State(Mark.Break, BreakLeft, BreakLasts); return n;
    }
}

public partial class Hero
{
    public override int States(State[] into)
    {
        int n = base.States(into); if (!Alive) return n;
        if (Stacks > 0) into[n++] = new State(Mark.Flame, fresh, Fresh, Stacks);
        if (Guarding) into[n++] = new State(Mark.Dome, Mathf.Max(0, DomeTime - guard), DomeTime);
        if (Sheltered) into[n++] = new State(Mark.Sanctuary, haven, Celeste.SanctuaryTime);
        if (Hallowed) into[n++] = new State(Mark.Light, blest, Celeste.BlessTime);
        if (LightBarrier > 0) into[n++] = new State(Mark.Barrier, LightBarrierLeft, Celeste.LightBarrierTime);
        if (unhurt > 0) into[n++] = new State(Mark.Invulnerable, unhurt);
        if (Sung) into[n++] = new State(Mark.Song, songEnd - Time.time, SongTime);
        if (Blessed) into[n++] = new State(Mark.Blessing, blessEnd - Time.time, BlessTime);
        if (Walled) into[n++] = new State(Mark.Wall, wallEnd - Time.time, WallTime);
        return n;
    }
}
