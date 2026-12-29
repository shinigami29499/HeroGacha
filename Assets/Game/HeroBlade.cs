using System.Collections;
using System.Linq;
using UnityEngine;

/// <summary>Severine, the first knight (Teams/confirmed/katana-tank.md, Design/SEVERINE.md). Where the class blocks, she parries: same chance, same front angle, no damage, and she cuts back at once. Parries gather into one drawn cut. Her skill calls the enemies to her and makes her parry nearly everything, her ultimate is one cut through a whole line, behind which the team is covered.
/// Until she has a body of her own (KnightBody) she borrows the common one, so no katana is seen yet. Every moment that needs a pose or an effect is one named call of Acts.</summary>
public partial class Hero
{
    public const float RiposteWide = 2.2f, RiposteTime = 4; public const int RiposteStacks = 2;          // the cut after a parry: metres in front of her; how long the attacker has less defense; stacks
    public const int ResolveMost = 3; public const float DrawnFar = 3.2f;          // so many parries for one drawn cut; metres it reaches
    public const float StanceRest = 10, StanceTime = 4, StanceWide = 4.5f, StanceParry = .45f;          // the skill: seconds; how long the stance and the call last; metres; more chance to parry
    public const float SeverFar = 8, SeverHalf = 1.3f, SeverShell = .25f, SeverShellTime = 5;          // the ultimate: metres of the line, half its width; the barrier of every hero, part of the own full health; seconds
    public const float RiposteHalf = 75; const float RiposteAfter = .12f, StanceAfter = .35f, SeverDraws = .60f, SeverSheathes = .55f;          // degrees to each side; seconds of the pictures

    static readonly Strike
        Riposte_ = new() { name = "riposte", damage = 16, freeze = .08f, push = 1.5f, weight = 1 },
        Drawn_Cut = new() { basic = true, name = "hit9", windup = .34f, hold = .20f, recover = .46f, damage = 55, freeze = .20f, push = 5, far = DrawnFar, flow = true, heavy = true, weight = 2 },
        Sever_ = new() { name = "sever", great = true, damage = 55, freeze = .18f, push = 1, weight = 3 };

    /// <summary>Severine. Eva and Mor fight by the row of the knight too in one of their forms, but have rules of their own.</summary>
    bool Bladed => job == Job.Knight && half == Half.None;
    int resolve; float stanceEnd = -9;
    /// <summary>Severine wears her own body (Assets/Severine, Setup.Knight). Off until the Model lead has exported it. Whether players get her is another switch: Amounts.Severine.</summary>
    public static bool KnightBody = false;
    /// <summary>Parries gathered for the drawn cut, and whether her skill holds now. For the signs beside her.</summary>
    public int Resolve => Bladed && Alive ? resolve : 0; public bool Stancing => Bladed && Alive && Time.time < stanceEnd; public float StanceLeft => Stancing ? stanceEnd - Time.time : 0;
    /// <summary>Chance to block or parry now.</summary>
    float Blocking => Kit.block + (Stancing ? StanceParry : 0);
    /// <summary>For the checks: cuts after a parry, drawn cuts, skills, ultimates.</summary>
    public static int Ripostes, DrawnCuts, Stances, Severs;

    /// <summary>She has turned a blow or a shot aside. Whoever struck by hand is cut at once, with everybody else in front of her.</summary>
    void Parried_(Fighter by, bool shot) { resolve = Mathf.Min(ResolveMost, resolve + 1); Acts("parry", RiposteAfter, by.transform.position, by); if (!shot) StartCoroutine(Ripostes_(by)); }
    IEnumerator Ripostes_(Fighter by)
    {
        yield return new WaitForSeconds(RiposteAfter); if (!Alive || Stunned) yield break; Ripostes++; var here = Flat(transform.position); var dir = by ? Flat(by.transform.position) - here : Aim; if (dir.magnitude < .1f) dir = Aim; Acts("riposte", .08f, here + dir.normalized, by);
        foreach (var f in All.ToArray()) if (f is Foe { Alive: true, Safe: false } && Flat(f.transform.position) - here is var off && off.magnitude < RiposteWide && (off.magnitude < .3f || Vector3.Angle(dir, off) < RiposteHalf)) { f.Hurt(this, Strong(Riposte_), f.Drawn + Vector3.up * .7f); if (!f.Alive) continue; f.Grant(Source.Riposte, this, Trait.Defense, -RiposteStacks, RiposteTime); if (f == by) f.Startle(Vector3.zero); }
    }
    /// <summary>Enough parries: the next basic attack is the drawn cut.</summary>
    bool Draws_() { if (!Bladed || resolve < ResolveMost) return false; resolve = 0; chain = Over; DrawnCuts++; return true; }

    // ---------------------------------------------------------------- the skill

    /// <summary>For the playground: the skill now.</summary>
    public void AskStance() { if (Bladed && Alive && !casting && !Stunned) StartCoroutine(Stances_()); }
    IEnumerator Stances_()
    {
        int me = Scene_(); Wait = Kit.rest; Stances++; Acts("stance", StanceAfter, transform.position); Areas.Show(Areas.Kind.Help, Areas.Sign.None, transform.position, StanceWide, StanceAfter); yield return new WaitForSeconds(StanceAfter); if (!On_(me)) yield break;
        stanceEnd = Time.time + StanceTime; foreach (var f in All) if (f is Foe { Alive: true } r && Flat(r.transform.position - transform.position).magnitude < StanceWide) r.Drawn_(this, StanceTime); Over_(me); Safe = false;
    }

    // ---------------------------------------------------------------- the ultimate

    /// <summary>Everybody on the line from her in this direction.</summary>
    Foe[] Lined_(Vector3 way) { var here = Flat(transform.position); return All.OfType<Foe>().Where(f => f.Alive && !f.Safe && Flat(f.transform.position) - here is var off && Vector3.Dot(off, way) is > -.4f and < SeverFar && Mathf.Abs(way.x * off.z - way.z * off.x) < SeverHalf).ToArray(); }
    /// <summary>The direction in which the line meets the most; a crushing blow the player wants stopped comes first.</summary>
    Vector3 Lane_()
    {
        var best = Aim; int most = 0; var here = Flat(transform.position); if (told && Foe.Crusher is { } c && Flat(c.transform.position) - here is { magnitude: > .1f and < SeverFar } to) return to.normalized;
        foreach (var f in All) if (f is Foe { Alive: true } && Flat(f.transform.position) - here is { magnitude: > .1f and < SeverFar } off) { int n = Lined_(off.normalized).Length; if (n > most) { most = n; best = off.normalized; } } return best;
    }
    IEnumerator Severs_()
    {
        int me = Scene_(); Severs++; var way = Lane_(); Face(way); var end = Flat(transform.position) + way * SeverFar; Acts("sheathe", SeverDraws, end); yield return new WaitForSeconds(SeverDraws); if (!On_(me)) yield break;
        Acts("sever", .10f, end); FollowCam.Kick(.35f); foreach (var f in Lined_(way)) { f.Hurt(this, Strong(Sever_), f.Drawn + Vector3.up * .7f); if (f.Alive) f.React(Reaction.None, Vector3.zero, true, true); }
        foreach (var h in Team) if (h.Alive) { h.Shell(h.maxHealth * SeverShell, SeverShellTime); Holy.Barrier(h, SeverShellTime, false); }
        yield return new WaitForSeconds(SeverSheathes); Over_(me);
    }
}
