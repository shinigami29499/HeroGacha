using System.Collections.Generic;
using UnityEngine;

/// <summary>The burn. Every attacker has an entry of his own on whoever he burns: stacks, and levels made of them. Hero.BurnStep stacks turn into one level, the rest stays; levels have no upper limit. Only levels hurt, each of them so much a second as the attacker is worth (Flame). A new stack or level starts the time of his whole entry again; when it runs out, all of it is gone.</summary>
public partial class Fighter
{
    class Blaze_ { public Fighter by; public int stacks, level; public float left, power; }          // left: seconds; power: health a second for each level
    readonly List<Blaze_> burns = new(2); float scorch;          // scorch: seconds to the next flame

    /// <summary>Health a second that one level of this one's burn takes at this moment.</summary>
    public virtual float Flame => 4;
    /// <summary>At least one level burns. Stacks alone do not hurt yet.</summary>
    public bool Burning => Alive && Hottest() is { level: > 0 };
    /// <summary>The highest entry: its levels, and its stacks towards the next one.</summary>
    public (int level, int stacks) BurnTop => Alive && Hottest() is { } b ? (b.level, b.stacks) : default;
    /// <summary>The levels and the stacks of all entries together.</summary>
    public (int level, int stacks) BurnSum { get { int a = 0, b = 0; if (Alive) foreach (var x in burns) { a += x.level; b += x.stacks; } return (a, b); } }
    /// <summary>What this one has set on it.</summary>
    public (int level, int stacks) BurnOf(Fighter by) { if (Alive) foreach (var x in burns) if (x.by == by) return (x.level, x.stacks); return default; }
    /// <summary>Seconds until the last level is gone, and the damage all levels will still do in that time.</summary>
    public float BurnTime { get { float t = 0; if (Alive) foreach (var x in burns) if (x.level > 0) t = Mathf.Max(t, x.left); return t; } }
    public float BurnLeft { get { float sum = 0; if (Alive) foreach (var x in burns) sum += x.left * x.level * x.power; return sum; } }

    Blaze_ Hottest() { Blaze_ best = null; foreach (var x in burns) if (best == null || x.level > best.level || x.level == best.level && x.stacks > best.stacks) best = x; return best; }
    Blaze_ Entry(Fighter by) { foreach (var x in burns) if (x.by == by) return x; var b = new Blaze_ { by = by }; burns.Add(b); return b; }

    /// <summary>Adds stacks or whole levels to the entry of this attacker.</summary>
    public void Sear(Fighter by, int stacks, int levels = 0)
    {
        if (!Alive || !by || stacks <= 0 && levels <= 0) return; var b = Entry(by); b.left = Hero.BurnLasts; b.power = by.Flame;
        b.stacks += stacks; levels += b.stacks / Hero.BurnStep; b.stacks %= Hero.BurnStep; b.level += levels; if (levels > 0) Texts.Say(this, Texts.Burn, Texts.Fire);
    }

    /// <summary>Only for checks: burns for so many seconds with so much damage a second, whoever sets it. It never shortens or weakens an entry that still runs. No seconds: every burn is gone.</summary>
    public void Ignite(Fighter by, float seconds, float damage)
    {
        if (!Alive) return; if (seconds <= 0) { burns.Clear(); return; } if (!Burning) Texts.Say(this, Texts.Burn, Texts.Fire);
        var b = Entry(by); b.level = Mathf.Max(1, b.level); b.left = Mathf.Max(b.left, seconds); b.power = Mathf.Max(b.power, damage / b.level);
    }

    void Smart()
    {
        if (!Alive) { burns.Clear(); return; } if (burns.Count == 0) return; float dt = Time.deltaTime; var top = Hottest();          // who gets up again does not go on burning
        if ((scorch -= dt) < 0) { scorch = .15f; Fx.Ablaze(transform, top.by.Tone, top.level); }
        for (int i = burns.Count - 1; i >= 0 && Alive; i--)
        {
            var b = burns[i]; float time = Mathf.Min(b.left, dt); b.left -= dt; if (b.left <= 0) burns.RemoveAt(i); if (b.level > 0) Wither(b.by, b.level * b.power * time, Texts.Kind.Burn);
        }
    }

    /// <summary>A blow meant for one alone has hurt it.</summary>
    protected virtual void Pinned(Fighter foe, Vector3 point) { }
    /// <summary>Stacks of burn that this blow of the attacker gives besides its own (Strike.burn).</summary>
    protected virtual int Sparks(Fighter foe, in Strike s, Vector3 point) => 0;
}
