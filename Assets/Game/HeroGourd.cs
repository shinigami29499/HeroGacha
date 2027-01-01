using System.Collections;
using System.Linq;
using UnityEngine;

/// <summary>Suyin (working name), the second assassin: a straight sword, a woven hat, gourds at her belt (Teams/confirmed/new-assassin.md). She has the targets, the lock and the class passive of every assassin.
/// Lielle goes behind one and bleeds it. Hers is to stand among them: the last blow of her attack opens one guard further, her draw cuts and silences all who are close, her blade goes deeper into whoever is busy with somebody else, and her ultimate crosses a whole group.
/// Her blows carry the common moves and she borrows the plain body until the Model and Motion leads give her her own.</summary>
public partial class Hero
{
    public const int MeasureMost = 3; public const float MeasureTime = 4;          // the last blow of her attack: defense stacks down, one each time, at most; seconds
    public const float DrawWide = Sizes.Small, DrawSilence = 2, DrawRest = 8;          // the skill: metres around her; seconds of silence; seconds of rest
    public const float UnseenMore = .20f;          // the passive: so much more damage on an enemy who fights another hero
    public const float CrossWide = Sizes.Medium, CrossStagger = 1; public const int CrossCuts = 3;          // the ultimate: metres around the middle of the group; seconds the last cut staggers; cuts
    const float DrawCoil = .35f, DrawEnds = .25f, CrossCoil = .30f, CrossBeat = .22f, CrossEnds = .30f;          // seconds of the pictures

    static readonly Strike
        Draw_Cut = new() { name = "draw", damage = 40, freeze = .12f, push = 2.5f, weight = 2, silence = DrawSilence },
        Cross_ = new() { name = "cross", great = true, damage = 35, freeze = .08f, push = 1, weight = 2 };
    /// <summary>Suyin.</summary>
    bool Wandering => job == Job.Wanderer;
    /// <summary>For the checks: last blows that opened a guard, skills, hits her passive made deeper, ultimates.</summary>
    public static int Measures, Draws, Backs, Crosses;

    // ---------------------------------------------------------------- the skill

    /// <summary>For the playground: the skill now.</summary>
    public void AskDraw() { if (Wandering && Alive && !casting && !Stunned) StartCoroutine(Draws_Sword()); }
    /// <summary>Is it worth it: somebody stands within the cut.</summary>
    bool Close_() => Celeste.Near(this, DrawWide) >= 1;
    IEnumerator Draws_Sword()
    {
        int me = Scene_(); Wait = Kit.rest; Draws++; Acts("draw", DrawCoil, transform.position); Own_(Areas.Show(Areas.Kind.Help, Areas.Sign.None, transform.position, DrawWide, DrawCoil)); Play("idle", .08f); yield return new WaitForSeconds(DrawCoil); if (!On_(me)) yield break;
        Play("hit9", .04f); Sweep_(Flat(transform.position), DrawWide, Draw_Cut, 0);
        yield return new WaitForSeconds(DrawEnds); Over_(me); Safe = false;
    }
    void Sweep_(Vector3 at, float wide, in Strike s, float stagger)
    {
        var blow = Strong(s);
        foreach (var f in All.ToArray()) if (f is Foe { Alive: true, Safe: false } && Flat(f.transform.position) - at is var off && off.magnitude < wide) { f.Hurt(this, blow, f.Drawn + Vector3.up * .7f); if (f.Alive && stagger > 0) f.Stagger((off.magnitude > .1f ? off.normalized : Aim) * blow.push, stagger); }
    }

    // ---------------------------------------------------------------- the ultimate

    /// <summary>The enemy with the most others around it; of equal ones the nearest.</summary>
    Foe Thickest_()
    {
        Foe best = null; float most = 0;
        foreach (var f in All) if (f is Foe { Alive: true, Safe: false } r && Mathf.Abs(r.transform.position.x) <= Edge) { float v = All.Count(o => o is Foe { Alive: true, Safe: false } && Flat(o.transform.position - r.transform.position).magnitude < CrossWide) - .01f * Flat(r.transform.position - transform.position).magnitude; if (!best || v > most) { best = r; most = v; } }
        return best;
    }
    int crossing = -1; float crossedAt;          // which of the cuts she is at, below 0: none yet, and since when: for her poses (Crossing_)
    IEnumerator Crosses_()
    {
        int me = Scene_(); crossing = -1; Acts("cross", CrossCoil, transform.position); yield return new WaitForSeconds(CrossCoil); if (!On_(me)) yield break;
        var foe = Thickest_(); if (!foe) { Power = 1; Over_(me); Safe = false; yield break; }          // nobody left: the mana comes back
        Crosses++; var mid = Flat(foe.transform.position); var from = Flat(transform.position) - mid; from = from.magnitude > .1f ? from.normalized : -Aim;
        Fx.Shade(this, Tone, .22f, .30f, true, .55f, .4f, 0, .05f); Fx.Dust(transform.position, Vector3.zero, 8); Breakaway();
        for (int i = 0; i < CrossCuts; i++)
        {
            var side = Quaternion.AngleAxis(i * 360f / CrossCuts, Vector3.up) * from * (CrossWide * .5f); var at = mid + side; at.x = Mathf.Clamp(at.x, -Edge + .1f, Edge - .1f); at.z = Mathf.Clamp(at.z, Front_ + .05f, Back - .05f);
            Ghosts.Leave(this, 4, CrossWide, CrossBeat); Place_(at + Vector3.up * .02f); Face(mid - at); crossing = i; crossedAt = Time.time; Play(i == 1 ? "hit2" : "hit9", .04f); Fx.Dust(at, Vector3.zero, 6); yield return new WaitForSeconds(CrossBeat); if (!On_(me)) yield break;
            FollowCam.Kick(.2f); Sweep_(mid, CrossWide, Cross_, i == CrossCuts - 1 ? CrossStagger : 0);
        }
        yield return new WaitForSeconds(CrossEnds); Over_(me); Safe = false;
    }

    // ---------------------------------------------------------------- how both look (SuyinMoves.cs)

    /// <summary>The pose of her skill or her ultimate; null: neither runs. A blow of hers or a step afterwards ends the picture.</summary>
    Pose Crossing_
    {
        get
        {
            if (!Fences || !Wandering || !Alive || Act is not ("draw" or "cross")) return null; bool cross = Act == "cross"; float t = Time.time - ActedAt, last = cross ? crossing < CrossCuts - 1 ? 99 : Time.time - crossedAt - CrossBeat - .34f : t - DrawCoil - .30f;
            if (!casting && (last > 0 || Going.sqrMagnitude > .04f || cross && crossing < 0)) return null;
            if (momentAt != ActedAt) { momentAt = ActedAt; momentFrom = Pose.Mix(Posed, Posed, 0); }
            swung = Time.time; if (cross ? crossing >= 0 : t > DrawCoil * .7f) Frame.Blade.Struck = Time.frameCount;
            return cross ? SuyinMoves.Crosses(momentFrom, Right, t, CrossCoil, crossing, Time.time - crossedAt, CrossBeat) : SuyinMoves.Draws(momentFrom, Right, t, DrawCoil);
        }
    }
}
