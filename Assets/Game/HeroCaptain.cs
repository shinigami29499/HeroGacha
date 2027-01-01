using System.Collections;
using System.Linq;
using UnityEngine;

/// <summary>Anselm, the third knight (owner, 1 January 2027, Teams/confirmed/celestia-anselm-kits.md): "knight class with ability to take damage from other hero. Will not counter on block like others tank but have more chance to block. Extremely tanky with defensive skill. If on field, prevent 1 last ally from dying, immune to damage until he is dead."
/// He has the row, the walk, the block and the class passive of every knight, but no answer to a blow he blocked (Answers_ is Reinhart's). His own: while he stands he takes a part of what every other hero would lose; when one ally is the last one besides him, that ally takes nothing and he takes all of it; his skill draws the enemies to him and covers him, his ultimate puts all blows at the team on him for a few seconds. Numbers are ours.</summary>
public partial class Hero
{
    public const float CaptainShare = .35f, CaptainBlock = .25f, CaptainLife = 330;          // the part of an ally's loss he takes; block on top of the class (half of the blows in all); his own health (the class has 215)
    public const float FireWide = Sizes.Small, FireTaunt = 4, FireShell = .20f, FireTime = 5, FireRest = 10, FireAfter = .35f; public const int FireStacks = 3;          // Draw the Fire: metres; seconds enemies fight only him; barrier, part of his full health; its seconds; seconds of rest; defense stacks
    public const float LineWide = Sizes.Large;          // Spear in the Ground: metres of the ring on the floor
    public const float RampartTime = 6; public const int RampartMost = 4;          // the last blow of his attack: a defense stack for himself, up to so many, seconds each
    /// <summary>Anselm.</summary>
    public bool Captain => job == Job.Captain;
    float holding;          // kept for a later rule; 0
    /// <summary>For the checks: blows taken for others, health taken for them, last allies kept alive, Draw the Fire, Spear in the Ground, stacks of the last blow.</summary>
    public static int CapTakes, Rescues, Fires_, Ramparts; public static float Taken;

    /// <summary>The captain who stands for the others now, if any: alive, and not this one.</summary>
    Hero Guardian_() { foreach (var h in Team) if (h && h.Captain && h.Alive && h != this) return h; return null; }
    /// <summary>What this hero keeps of a loss: the captain takes a part of it (all of it when this is the last ally besides him, or while he holds the line).</summary>
    float Shared_(float loss)
    {
        var by = struckBy; if (loss <= 0 || Captain) return loss; var cap = Guardian_(); if (!cap) return loss;
        int others = 0; foreach (var h in Team) if (h && h.Alive && h != cap) others++;
        bool last = others <= 1, all = last || job == Job.Priest; float part = all ? loss : loss * CaptainShare;
        CapTakes++; Taken += part; cap.Bears_(by ? by : this, part); return loss - part;
    }

    void Rampart_(Fighter foe) { Ramparts++; Grant(Source.Rampart, this, Trait.Defense, Mathf.Min(RampartMost, Given(Source.Rampart, this, Trait.Defense) + 1), RampartTime); }

    // ---------------------------------------------------------------- the skill

    /// <summary>For the playground: the skill now.</summary>
    public void AskFire() { if (Captain && Alive && !casting && !Stunned) StartCoroutine(Draws_Fire()); }
    IEnumerator Draws_Fire()
    {
        int me = Scene_(); Wait = Kit.rest; Fires_++; Acts("stand", FireAfter, transform.position); Own_(Areas.Show(Areas.Kind.Help, Areas.Sign.None, transform.position, FireWide, FireAfter)); yield return new WaitForSeconds(FireAfter); if (!On_(me)) yield break;
        foreach (var f in All) if (f is Foe { Alive: true } r && Flat(r.transform.position - transform.position).magnitude < FireWide) r.Drawn_(this, FireTaunt);
        Cover_(this, FireShell, FireTime); Grant(Source.StandFast, this, Trait.Defense, FireStacks, FireTime); Over_(me); Safe = false;
    }

    // ---------------------------------------------------------------- the ultimate

    /// <summary>Spear in the Ground (owner, 1 January 2027): he plants his spear, buffs the allies and calls golden soldiers: 1st use 3 (sword, spear), 2nd 5 (sword, spear, mage), 3rd 10 of every kind with 1 captain; every use after: a stronger buff and up to 3 fallen soldiers rise, the highest rank first. Read as: the company grows to that size (only the difference is called). The numbers of the buff and of the soldiers are ours.</summary>
    public const float PlantTime = 6, PlantShell = .10f, PlantShellMore = .02f, PlantShellMost = .20f, PlantAfter = .60f, PlantEnds = .40f; public const int PlantGuard = 2, PlantGuardMost = 6, PlantMight = 1, PlantMightLater = 2, PlantRevive = 3;          // seconds of the buff; barrier of every hero, part of his full health, more for each use after the third, at most; seconds of the pictures; defense stacks, at most; attack stacks, and from the fourth use; soldiers who rise
    public enum Rank_ { Sword, Spear, Mage, Captain }
    /// <summary>What the soldiers are worth, as a share of a knight's health (215) and of his attack; the mage shoots. The bodies are Follower.cs: they wear the bodies of the golden enemies, and fight, fall and rise as the Company says.</summary>
    public static readonly (float health, float attack, bool far)[] Soldier_ = { (.30f, .50f, false), (.22f, .70f, false), (.16f, 1.00f, true), (.60f, .80f, false) };
    static readonly Rank_[][] Bands_ = { new[] { Rank_.Sword, Rank_.Sword, Rank_.Spear }, new[] { Rank_.Sword, Rank_.Sword, Rank_.Spear, Rank_.Spear, Rank_.Mage }, new[] { Rank_.Sword, Rank_.Sword, Rank_.Sword, Rank_.Spear, Rank_.Spear, Rank_.Spear, Rank_.Mage, Rank_.Mage, Rank_.Mage, Rank_.Captain } };
    /// <summary>His company: each soldier with his rank, standing or fallen. It follows the bodies (Troop): a soldier who falls in the fight is marked fallen (Fell_), and Fall_ brings a body down for the checks.</summary>
    public readonly System.Collections.Generic.List<(Rank_ rank, bool alive)> Company = new(); int planted;
    /// <summary>The bodies of the company (Follower.cs), number by number like Company; null where there is none (no body to take, or SoldierBodies is off).</summary>
    public readonly System.Collections.Generic.List<Follower> Troop = new();
    public static bool SoldierBodies = true;          // false: the soldiers are only counted, nobody sees them (the checks that compare with the fight before the bodies)
    /// <summary>Uses of the ultimate so far; the size the company has after this one.</summary>
    public int SpearsPlanted => planted; public static int CompanySize(int use) => use <= 0 ? 0 : use == 1 ? 3 : use == 2 ? 5 : 10;
    /// <summary>The buff of the use: defense stacks, attack stacks, the barrier of every hero.</summary>
    public static (int guard, int might, float shell) Plant_(int use) { int later = Mathf.Max(0, use - 3); return (Mathf.Min(PlantGuardMost, PlantGuard + later), later > 0 ? PlantMightLater : PlantMight, Mathf.Min(PlantShellMost, PlantShell + later * PlantShellMore)); }
    /// <summary>A soldier falls: for the checks, and for whatever else brings one down. His body goes down with him.</summary>
    public void Fall_(int at) { if (at < 0 || at >= Company.Count) return; Company[at] = (Company[at].rank, false); if (at < Troop.Count && Troop[at] is { Alive: true } body) body.Down_(); }
    /// <summary>The body of soldier number at has fallen in the fight.</summary>
    public void Fell_(int at, Follower body) { if (at >= 0 && at < Company.Count && at < Troop.Count && Troop[at] == body) Company[at] = (Company[at].rank, false); }
    /// <summary>Soldier number at stands on the court, with full health, beside the captain; the old body of a fallen one is left to go by itself.</summary>
    void Stand_(int at, bool back = false)
    {
        if (!SoldierBodies) return; while (Troop.Count <= at) Troop.Add(null); if (Troop[at] && Troop[at].Alive) return;
        Troop[at] = Follower.Call(this, at, Company[at].rank); if (Troop[at] && back) Follower.Returns++;
    }
    /// <summary>So many fallen soldiers rise, the highest rank first. Gives back who rose.</summary>
    System.Collections.Generic.List<int> Rise_(int most)
    {
        var rose = new System.Collections.Generic.List<int>();
        for (int n = 0; n < most; n++) { int best = -1; for (int i = 0; i < Company.Count; i++) if (!Company[i].alive && (best < 0 || Company[i].rank > Company[best].rank)) best = i; if (best < 0) break; rose.Add(best); Company[best] = (Company[best].rank, true); }
        return rose;
    }
    public static int CapPlanted, CapCalled, CapRose;

    IEnumerator Plants_Spear()
    {
        int me = Scene_(); int use = ++planted; CapPlanted++; Acts("wall", PlantAfter, transform.position); Own_(Areas.Show(Areas.Kind.Help, Areas.Sign.None, transform.position, LineWide, PlantAfter)); yield return new WaitForSeconds(PlantAfter); if (!On_(me)) yield break;
        FollowCam.Kick(.3f); var (guard, might, shell) = Plant_(use);
        foreach (var h in Team) if (h.Alive) { Cover_(h, shell, PlantTime); h.Grant(Source.UnbrokenWall, this, Trait.Defense, guard, PlantTime); h.Grant(Source.Captain, this, Trait.Attack, might, PlantTime); }
        int size = CompanySize(use); if (use <= 3) { var call = Bands_[use - 1]; for (int i = Company.Count; i < call.Length && Company.Count < size; i++) { Company.Add((call[i], true)); CapCalled++; Stand_(Company.Count - 1); } } else { var rose = Rise_(PlantRevive); CapRose += rose.Count; foreach (int i in rose) Stand_(i, true); }
        foreach (var s in Troop) if (s && s.Alive) { s.Grant(Source.UnbrokenWall, this, Trait.Defense, guard, PlantTime); s.Grant(Source.Captain, this, Trait.Attack, might, PlantTime); }          // the buff is theirs as well
        Acts("soldiers", 0, transform.position); yield return new WaitForSeconds(PlantEnds); Over_(me);
    }
}
