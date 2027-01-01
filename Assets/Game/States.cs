using UnityEngine;

/// <summary>What is on a fighter now, for icons and explanations. Only to be read: nothing here changes a rule.</summary>
public partial class Fighter
{
    public enum Mark { Stun, Burn, Flame, Dome, Sanctuary, Light, Invulnerable, Song, Blessing, Barrier, Bleed, Silence, AttackUp, AttackDown, DefenseUp, DefenseDown, SpeedUp }
    /// <summary>left: seconds it still lasts; full: how long it lasted when it began, 0 if nobody knows; count: stacks, 1 for whatever does not stack; AttackUp to DefenseDown: what is left after up and down cancel out, with the time of the longest portion, at most one of each pair; level: of the burn, 0 for everything else. The burn is the highest entry with the longest time of all levels; it stands here as soon as there are stacks, level 0 and their time while it only builds up.</summary>
    public readonly struct State { public readonly Mark what; public readonly float left, full; public readonly int count, level; public State(Mark what, float left, float full = 0, int count = 1, int level = 0) { this.what = what; this.left = left; this.full = full; this.count = count; this.level = level; } }
    /// <summary>As many states as somebody can have at once.</summary>
    public const int MostStates = 16;

    /// <summary>Writes the states into this list (MostStates long, made once and used again) and gives back how many there are.</summary>
    public virtual int States(State[] into)
    {
        int n = 0; if (Dizzy) into[n++] = new State(Mark.Stun, StunLeft, StunFull); if (Alive && Hottest() is { } b) into[n++] = b.level > 0 ? new State(Mark.Burn, BurnTime, Hero.BurnLasts, b.stacks, b.level) : new State(Mark.Burn, b.wait, Hero.StacksLast, b.stacks); if (BleedStacks > 0) into[n++] = new State(Mark.Bleed, BleedTime, BleedLasts, BleedStacks); if (Silenced) into[n++] = new State(Mark.Silence, SilenceLeft, SilenceLasts);
        Worthy(Trait.Attack, AttackStacks, Mark.AttackUp, Mark.AttackDown); Worthy(Trait.Defense, DefenseStacks, Mark.DefenseUp, Mark.DefenseDown); Worthy(Trait.Speed, SpeedStacks, Mark.SpeedUp, Mark.SpeedUp); return n;
        void Worthy(Trait of, int count, Mark up, Mark down) { if (count == 0) return; var (left, full) = Longest(of, count > 0); into[n++] = new State(count > 0 ? up : down, left, full, Mathf.Abs(count)); }
    }
}

public partial class Hero
{
    public override int States(State[] into)
    {
        int n = base.States(into); if (!Alive) return n;
        if (Stacks > 0) into[n++] = new State(Mark.Flame, Freshest, Fresh, Stacks);
        if (Guarding) into[n++] = new State(Mark.Dome, Mathf.Max(0, DomeTime - guard), DomeTime);
        if (Sheltered) into[n++] = new State(Mark.Sanctuary, haven, Celeste.SanctuaryTime);
        if (Hallowed || Steeped) into[n++] = blest >= steeped ? new State(Mark.Light, blest, Celeste.BlessTime) : new State(Mark.Light, steeped, Celeste.RejuvTime);          // one sign for health by the second, with the longer time
        if (LightBarrier > 0) into[n++] = new State(Mark.Barrier, LightBarrierLeft, Celeste.LightBarrierTime);
        if (unhurt > 0) into[n++] = new State(Mark.Invulnerable, unhurt);
        if (Sung) into[n++] = new State(Mark.Song, songEnd - Time.time, SongTime);
        if (Blessed) into[n++] = new State(Mark.Blessing, blessEnd - Time.time, BlessTime);
        return n;
    }
}
