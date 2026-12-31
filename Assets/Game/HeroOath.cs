using System.Collections;
using System.Linq;
using UnityEngine;

/// <summary>Reinhart, the second knight (Teams/confirmed/reinhart.md): a long sword and a round shield. He has the row, the block, the targets and the class passive of every knight.
/// His own is that what he holds off, he holds off for the others: the last blow of his attack weakens an enemy, his skill raises the shield over whoever is worst hurt, the first hero who is about to fall gets a barrier, and his ultimate stops everything around him.
/// His blows carry the common moves and he borrows the plain body until the Model and Motion leads give him his own.</summary>
public partial class Hero
{
    public const int RimStacks = 2; public const float RimTime = 4;          // the last blow of his attack: attack stacks down; seconds
    public const float StandWide = Sizes.Small, StandTaunt = 3, StandShell = .10f, StandTime = 4, StandRest = 10; public const int StandStacks = 2, StandMost = 2;          // the skill: metres; seconds enemies fight only him; barrier, part of his full health; its seconds; seconds of rest; defense stacks; so many of the worst hurt beside himself
    public const float OathLow = .35f, OathShell = .12f, OathTime = 4, OathRest = 12;          // the passive: so little health another hero has; barrier, part of his full health; its seconds; seconds until it can come again
    public const float UnbrokenWide = Sizes.Large, UnbrokenStun = 1.5f, UnbrokenTaunt = 4, UnbrokenShell = .15f, UnbrokenTime = 5; public const int UnbrokenStacks = 2;          // the ultimate: metres around him; seconds; seconds; barrier of every hero, part of his full health; its seconds; defense stacks
    const float StandAfter = .35f, UnbrokenAfter = .55f, UnbrokenEnds = .45f;          // seconds of the pictures

    static readonly Strike Unbroken_ = new() { name = "unbroken", great = true, damage = 45, freeze = .18f, push = 3, weight = 3 };
    /// <summary>Reinhart.</summary>
    bool Sworn => job == Job.Guard;
    float oathAt = -99;
    Transform round_; Vector3 face_;          // the shield's bone, and in it the way the wood faces: up in the resting body
    /// <summary>No wrist turns the disc to the front by itself, it lay flat on one side: it is turned to face ahead and a little to the viewer, fully while the guard is up, so that the shield is seen to be held.</summary>
    protected override void TurnsHeld()
    {
        if (!Sworn || !Alive) return;
        if (!round_) { var hand = GetComponent<Animator>().GetBoneTransform(HumanBodyBones.LeftHand); round_ = hand ? hand.Find("Shield") : null; if (!round_) return; face_ = Quaternion.Inverse(poser.Rest(HumanBodyBones.LeftHand) * round_.localRotation) * Vector3.up; }
        var to = (transform.forward + Vector3.back * .9f + Vector3.up * .15f).normalized; var turned = Quaternion.FromToRotation(round_.rotation * face_, to) * round_.rotation;
        round_.rotation = Quaternion.Slerp(round_.rotation, turned, Mathf.Max(Guarded, .8f));
    }
    /// <summary>His guard (Motion): the round shield in front, whichever way he faces; over a walk or a run only arms and chest are taken from it.</summary>
    protected override Pose ShieldUp => !Sworn ? base.ShieldUp : ReinhartMoves.Guard.At(poser.East);
    protected override Pose ShieldRun(Pose run)
    {
        if (!Sworn) return base.ShieldRun(run);
        var g = ShieldUp; var p = Pose.Mix(run, run, 0); p.chest = run.chest + 8; p.lead = g.lead; p.rear = g.rear; p.leadElbow = g.leadElbow; p.rearElbow = g.rearElbow; p.staff = g.staff; p.aim = 1; return p;
    }
    /// <summary>For the checks: last blows that weakened, skills, barriers of the passive, ultimates.</summary>
    public static int Rims, Stood, Oaths, Walls;

    void Cover_(Hero h, float part, float seconds) { h.Shell(maxHealth * part, seconds); Holy.Barrier(h, seconds, false, from: this); }

    /// <summary>One picture of the passive.</summary>
    void Watches_()
    {
        if (!Sworn || !Alive || Stunned || Time.time - oathAt < OathRest) return;
        foreach (var h in Team) if (h != this && h.Alive && h.InCombat && h.Health < h.maxHealth * OathLow) { oathAt = Time.time; Oaths++; Cover_(h, OathShell, OathTime); return; }
    }

    // ---------------------------------------------------------------- the skill

    /// <summary>For the playground: the skill now.</summary>
    public void AskStand() { if (Sworn && Alive && !casting && !Stunned) StartCoroutine(Stands_Fast()); }
    /// <summary>Is it worth it: somebody is hurt, or enemies crowd him.</summary>
    bool Needed_() => Foe.Left > 0 && (Team.Exists(h => h.Alive && h.InCombat && h.Health < h.maxHealth * .75f) || Celeste.Near(this, StandWide) >= 2);
    IEnumerator Stands_Fast()
    {
        int me = Scene_(); Wait = Kit.rest; Stood++; Acts("stand", StandAfter, transform.position); Own_(Areas.Show(Areas.Kind.Help, Areas.Sign.None, transform.position, StandWide, StandAfter)); yield return new WaitForSeconds(StandAfter); if (!On_(me)) yield break;
        foreach (var f in All) if (f is Foe { Alive: true } r && Flat(r.transform.position - transform.position).magnitude < StandWide) r.Drawn_(this, StandTaunt);
        foreach (var h in Team.Where(h => h.Alive && h != this).OrderBy(h => h.Health / h.maxHealth).Take(StandMost).Append(this).ToArray()) { Cover_(h, StandShell, StandTime); h.Grant(Source.StandFast, this, Trait.Defense, StandStacks, StandTime); }
        Over_(me); Safe = false;
    }

    // ---------------------------------------------------------------- the ultimate

    IEnumerator Walls_()
    {
        int me = Scene_(); Walls++; Acts("wall", UnbrokenAfter, transform.position); Own_(Areas.Show(Areas.Kind.Help, Areas.Sign.None, transform.position, UnbrokenWide, UnbrokenAfter)); yield return new WaitForSeconds(UnbrokenAfter); if (!On_(me)) yield break;
        FollowCam.Kick(.35f); var here = Flat(transform.position);
        foreach (var f in All.ToArray()) if (f is Foe { Alive: true, Safe: false } r && Flat(f.transform.position) - here is var off && off.magnitude < UnbrokenWide) { f.Hurt(this, Strong(Unbroken_), f.Drawn + Vector3.up * .7f); if (!f.Alive) continue; f.Stagger((off.magnitude > .1f ? off.normalized : Aim) * Unbroken_.push, UnbrokenStun); r.Drawn_(this, UnbrokenTaunt); }
        foreach (var h in Team) if (h.Alive) { Cover_(h, UnbrokenShell, UnbrokenTime); h.Grant(Source.UnbrokenWall, this, Trait.Defense, UnbrokenStacks, UnbrokenTime); }
        yield return new WaitForSeconds(UnbrokenEnds); Over_(me);
    }
}
