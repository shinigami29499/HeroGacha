using UnityEngine;

/// <summary>The block stance of warrior and knight, heroes and enemies (owner, 28 December 2026): guard up while in melee or while a shot is aimed at them, also over a walk or a run. It only changes how arms, chest and head are held; speeds and the chance to block stay.</summary>
public abstract partial class Ranked
{
    /// <summary>So long it stays up after its reason has ended, so that the arms do not pump.</summary>
    public const float Lingers = .5f;
    const float Lifts = 7;          // how fast the arms come up and down, parts a second
    float aimed, stays, raised_;

    /// <summary>Has a default block and so takes the stance.</summary>
    public bool Guarder => Stats.Of(Class).angle > 0 && this is not Foe { Giant: true } && !(this is Foe { Dummy: true } && Playground.Still);
    /// <summary>The stance is wanted: the reason is there, or has just ended.</summary>
    public bool InStance => Alive && Time.time < stays;
    protected override float Guarded => raised_;
    /// <summary>For the checks: the arms are up, on their way up or on their way down.</summary>
    public bool Covered => raised_ > 0;
    /// <summary>For the checks: there is a reason for the stance right now.</summary>
    public bool Provoked { get; private set; }

    /// <summary>A shot is on its way to this one, for so many seconds; from: the direction it comes from. Whoever has nobody to fight turns to it, everybody else keeps facing the own target.</summary>
    public void Aimed(float seconds, Vector3 from)
    {
        aimed = Mathf.Max(aimed, Time.time + seconds); from.y = 0;
        if (Guarder && Alive && !Stunned && !Striking && !(Against is Ranked { Alive: true }) && from.sqrMagnitude > .01f) Face(from);
    }

    /// <summary>Every picture.</summary>
    void Stands()
    {
        if (!Guarder || !Alive || !Arena.Fighting) { stays = 0; Provoked = false; raised_ = Mathf.MoveTowards(raised_, 0, Time.deltaTime * Lifts); return; }
        bool shot = Time.time < aimed; if (!shot) foreach (var f in All) if (Foe_(f, out var r) && r.Far && !r.Close && r.Against == this && r.Striking) { shot = true; break; }          // somebody who fights from afar winds up
        Provoked = InCombat || shot; if (Provoked) stays = Time.time + Lingers;
        raised_ = Mathf.MoveTowards(raised_, InStance && !Dashing && !Stunned ? 1 : 0, Time.deltaTime * Lifts);
    }
}
