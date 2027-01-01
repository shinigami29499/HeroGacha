using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>Solenne, the first mage (Teams/confirmed/mage.md, Design/MAGE.md). She stands far behind and points, and stars fall on groups. Whoever they hit carries night stars: defense stacks down, so the whole team hits harder. Dark Star draws a group together, Nightfall bursts all night stars. While nobody comes near her she hits harder herself.
/// She has no poses of her own yet (Motion) and her stars are not drawn yet (VFX): every moment that needs a pose or an effect is one named call of Acts.</summary>
public partial class Hero
{
    public const int BlindStacks = 2; public const float BlindTime = 3;          // a star on whoever carries all night stars already: attack stacks down, seconds
    public const int NightHit = 1; public const float StarWide_ = Sizes.Small, SweepApart = 2.2f, SweepPart = .55f; const float StarFalls = .45f, StarLeads = .30f;          // stacks of a falling star; metres one star reaches; metres between the three of attack 2; damage of each of these, against attack 1; seconds of the fall; so many seconds ahead of a walking enemy she aims
    public const int DarkBurn = BurnStep, NightBurn = BurnStep;          // burn stacks the burst of Sun Well leaves on each enemy; burn stacks each burst of Crimson Dawn leaves
    public const float DarkFar = 8, DarkDraws = Sizes.Medium, DarkTime = 1.5f, DarkWide = Sizes.Small, DarkRest = 10; public const int DarkStars = 1, DarkWorth = 3;          // Dark Star: metres; metres around it from which it draws; seconds; metres of the burst; night stars; so many enemies are worth it
    const float DarkSpeed = 2.5f, DarkPoints = .35f, DarkAfter = .25f, DomeGap = 2.4f;          // metres a second; seconds she points, and stands afterwards; so far from an open dome it stays
    public const float NightFar = 8, NightWide = Sizes.Large; public const int NightAdds = 1; const float NightBegins = .60f, NightEach = .12f, NightEnds = .45f; const int NightMost = 12;          // Nightfall: metres; metres around the place; night stars for everybody in it; seconds; enemies that burst one after the other, the rest go with the last
    public const float PeaceWide = 4, PeaceAfter = 2; public const int PeaceStacks = 2;          // Out of Reach: metres; seconds; attack stacks

    static readonly Strike
        Dark_ = new() { name = "dark star", damage = 18, freeze = .08f, push = 0, weight = 1 },
        Nightfall_ = new() { name = "nightfall", great = true, damage = 20, freeze = .05f, push = 0, weight = 1 };          // for each night star

    /// <summary>Solenne wears her own body (Assets/Solenne, Setup.Night). Off: she borrows Lin's. Whether players get her is another switch: Amounts.Solenne.</summary>
    public static bool NightBody = true;
    /// <summary>The mage.</summary>
    bool Starry => job == Job.Mage;
    /// <summary>For the checks: stars of her attacks that fell, Dark Stars, enemies they burst on, Nightfalls, night stars that burst in them.</summary>
    public static int StarsFell, DarkStars_, Darkened, Nights, NightBursts;

    // ---------------------------------------------------------------- the two attacks

    /// <summary>One star on the target, then three side by side across her line of sight, in turn. Each enemy is hit by one star at most, the nearest.</summary>
    IEnumerator Stars_(Fighter foe)
    {
        bool sweep = shots % 2 == 0; var mid = Flat(foe.transform.position) + Flat(foe is Ranked r ? r.Going : Vector3.zero) * StarLeads; var way = Flat(mid - transform.position).normalized; var side = new Vector3(-way.z, 0, way.x) * SweepApart;
        var at = sweep ? new[] { mid - side, mid, mid + side } : new[] { mid }; Acts(sweep ? "sweep" : "point", StarFalls, mid, foe); foreach (var p in at) Own_(Areas.Show(Areas.Kind.Attack, Areas.Sign.None, p, StarWide_, StarFalls));
        yield return new WaitForSeconds(StarFalls); var s = Missile(sweep ? SweepPart : 1); s.push = 0;
        foreach (var p in at) { StarsFell++; Acts("star", 0, p); }
        foreach (var f in All.ToArray()) if (f is Foe { Alive: true } && at.Min(p => Flat(f.transform.position - p).magnitude) < StarWide_) { f.Hurt(this, s, f.Drawn + Vector3.up * .7f); if (f.NightStars >= Fighter.NightMost_) f.Grant(Source.Blind, this, Trait.Attack, -BlindStacks, BlindTime); f.Star_(NightHit); }
    }

    // ---------------------------------------------------------------- the skill

    /// <summary>Where Dark Star would open: in the middle of the thickest group, but not inside or right beside an open dome, because the dome pushes out whom the star draws in.</summary>
    Vector3 Group_(out int many) => Heart_(DarkFar, DarkDraws, out many);
    /// <summary>The place in her reach with the most enemies around it: on one of them or in the middle between two. Of equal places the one they stand closest to. many: how many it reaches, 0: nobody is there.</summary>
    Vector3 Heart_(float reach, float wide, out int many)
    {
        many = 0; var here = Flat(transform.position); var best = here + Aim * 3; float least = 0;
        for (int i = 0; i < All.Count; i++)
            for (int k = i; k < All.Count; k++)
            {
                if (!Seen_(All[i]) || !Seen_(All[k])) continue; var c = Flat(All[i].transform.position + All[k].transform.position) / 2; if ((c - here).magnitude > reach) continue; int n = 0; float sum = 0;
                foreach (var f in All) if (Seen_(f)) { float d = Flat(f.transform.position - c).magnitude; if (d < wide) { n++; sum += d; } }
                if (n > many || n == many && sum < least) { many = n; least = sum; best = c; }
            }
        return best;
        static bool Seen_(Fighter f) => f is Foe { Alive: true, Safe: false } && Mathf.Abs(f.transform.position.x) <= Edge;
    }
    static Vector3 Clear_(Vector3 at) { foreach (var h in Team) if (h.Alive && h.Rim > 0) { var off = Flat(at - h.transform.position); if (off.magnitude < DomeGap) at = Flat(h.transform.position) + (off.magnitude > .05f ? off.normalized : Vector3.right) * DomeGap; } return Inside(at); }
    /// <summary>It comes by itself when enough enemies stand close together; with fewer left, for all that are left.</summary>
    bool Gathers_() { if (Foe.Left <= 0) return false; Group_(out int many); return many >= Mathf.Min(DarkWorth, Foe.Left); }
    /// <summary>For the playground: the skill now.</summary>
    public void AskStar() { if (Starry && Alive && !casting && !Stunned) StartCoroutine(Opens_()); }

    IEnumerator Opens_()
    {
        int me = Scene_(); Wait = Kit.rest; var at = Clear_(Group_(out _)); Face(at - transform.position); Acts("dark", DarkPoints, at);
        yield return new WaitForSeconds(DarkPoints); if (!On_(me)) yield break; DarkStars_++; StartCoroutine(Darkens_(at)); yield return new WaitForSeconds(DarkAfter); Over_(me);
    }

    /// <summary>The star itself. It goes on without her.</summary>
    IEnumerator Darkens_(Vector3 at)
    {
        Acts("draws", DarkTime, at); Own_(Areas.Show(Areas.Kind.Attack, Areas.Sign.None, at, DarkDraws, DarkTime)); Well_(at, DarkDraws, DarkSpeed, DarkTime); yield return new WaitForSeconds(DarkTime);
        Acts("bursts", 0, at); FollowCam.Kick(.12f); foreach (var f in All.ToArray()) if (f is Foe { Alive: true } && Flat(f.transform.position - at).magnitude < DarkWide) { Darkened++; f.Hurt(this, Strong(Dark_), f.Drawn + Vector3.up * .6f); f.Star_(DarkStars); f.Sear(this, DarkBurn); }
    }

    // ---------------------------------------------------------------- the ultimate

    /// <summary>AUTO keeps it for three enemies in the circle, a giant, or an enemy who is badly hurt.</summary>
    bool Worthy_(Fighter foe) { if (Saved.AtOnce || foe is Foe { Giant: true } || foe.Health < foe.maxHealth * Dying) return true; Heart_(NightFar, NightWide, out int many); return many >= Crowded; }

    IEnumerator Nights_()
    {
        int me = Scene_(); Nights++;
        var at = sending ? goal : told && Foe.Crusher is { } c && Flat(c.transform.position - transform.position) is { magnitude: < NightFar + NightWide - .5f } to ? Flat(transform.position) + Vector3.ClampMagnitude(to, NightFar) : Heart_(NightFar, NightWide, out _); Face(at - transform.position); Acts("night", NightBegins, at); Own_(Areas.Show(Areas.Kind.Attack, Areas.Sign.None, at, NightWide, NightBegins));
        yield return new WaitForSeconds(NightBegins); if (!On_(me)) yield break;
        var inside = All.OfType<Foe>().Where(f => f.Alive && Flat(f.transform.position - at).magnitude < NightWide).ToList(); foreach (var f in inside) f.Star_(NightAdds); int n = 0;
        foreach (var f in inside.OrderByDescending(f => f.NightStars)) { if (f && f.Alive) Bursts_(f); if (++n < NightMost) yield return new WaitForSeconds(NightEach); if (!On_(me)) yield break; }
        FollowCam.Kick(.25f); Acts("dawn", NightEnds, at); yield return new WaitForSeconds(NightEnds); Over_(me);
    }
    /// <summary>All night stars on this one burst in one blow and are gone. While it lands they still count as defense stacks down.</summary>
    void Bursts_(Foe f) { int stars = Mathf.Max(1, f.NightStars); NightBursts += stars; var s = Strong(Nightfall_); s.damage *= stars; Acts("burst", 0, f.transform.position, f); f.Hurt(this, s, f.Drawn + Vector3.up * .7f); f.Star_(0); f.Sear(this, NightBurn); }

    // ---------------------------------------------------------------- Out of Reach

    float peace = PeaceAfter;          // seconds in which no enemy has been near
    /// <summary>No enemy has been near her for long enough.</summary>
    public bool Peaceful => Starry && peace >= PeaceAfter;
    void Listens_(float dt) { if (!Starry) return; peace += dt; foreach (var f in All) if (f is Foe { Alive: true } && Flat(f.transform.position - transform.position).magnitude < PeaceWide) { peace = 0; return; } }
}

public partial class Fighter
{
    public const int NightMost_ = 3; public const float NightLasts = 8;          // night stars at most on one enemy; seconds, a new one renews them all

    /// <summary>The night stars this one carries. They are nothing but defense stacks down, one for each, so whatever takes those away takes the stars too.</summary>
    public int NightStars { get { if (Alive) foreach (var p in portions) if (p.from == Source.NightStar && p.until > Time.time) return -p.count; return 0; } }
    /// <summary>So many night stars more; 0: they are gone. Two mages share them, there are never more than the most.</summary>
    internal void Star_(int more) { if (!Alive || Safe && more > 0) return; Grant(Source.NightStar, this, Trait.Defense, more == 0 ? 0 : -Mathf.Min(NightMost_, NightStars + more), NightLasts); }

    const float Heart = .5f;          // metres from the middle at which the pull ends: the bodies stand side by side there
    static readonly List<(Vector3 at, float wide, float speed, float until)> wells = new();
    /// <summary>For so long this place draws every enemy near it closer. It breaks off no blow, whoever is drawn can go on striking. Giants, whoever stands firm or lies, and whoever is pushed out of a dome are not drawn.</summary>
    protected static void Well_(Vector3 at, float wide, float speed, float seconds) => wells.Add((at, wide, speed, Time.time + seconds));
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] internal static void Dries() => wells.Clear();
    /// <summary>The way a dark star draws this one now, metres a second. Its own steps away from the star do not count meanwhile.</summary>
    Vector3 Lured(float dt, ref Vector3 walk)
    {
        for (int i = wells.Count - 1; i >= 0; i--) if (Time.time >= wells[i].until) wells.RemoveAt(i); if (wells.Count == 0 || this is not Foe { Alive: true, Giant: false } || Safe || Unmovable || Downed || Lying || Airborne || tumble != null && tumble.Now is not (Tumble.Part.None or Tumble.Part.Reels) || push.magnitude > .5f) return Vector3.zero;          // a push wins: whoever is being thrown is drawn again only when that is over
        foreach (var w in wells)
        {
            var to = Flat(w.at - transform.position); float far = to.magnitude; if (far >= w.wide || far < Heart) continue; to /= far; if (Vector3.Dot(walk, to) is < 0 and var back) walk -= to * back; return to * Mathf.Min(w.speed, (far - Heart) / dt);
        }
        return Vector3.zero;
    }
}
