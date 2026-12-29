using System.Collections;
using System.Linq;
using UnityEngine;

/// <summary>Evamor, one hero with two bodies (Teams/confirmed/twins.md has the owner's words; Design/EVAMOR.md says how they are built). Eva is a knight and Mor a ranger from the first moment, in everything that follows from the class: threat, defense, attack, reach. Together they are the supporter: each has half of its health, they share mana and the waiting time of the skill, and Eva never leaves Mor.
/// If one falls, the other takes the full health of her own class and its skills. If the fallen one comes back, both are together again. The hero is down only when both are.</summary>
public partial class Hero
{
    public enum Half { None, Eva, Mor }
    /// <summary>The one switch for Evamor: her two bodies (Resources/Eva and Mor, made by Setup.Sisters), and with them her page, the draws and her place in the team (Amounts.Evamor).</summary>
    public static bool OwnBodies = true;
    /// <summary>Which of the two this is. Set before she wakes (Arena).</summary>
    public Half half; public Hero Twin { get; private set; }
    /// <summary>Both stand: the supporter. alone: the other one has fallen and this one has her own class.</summary>
    public bool Joined => half != Half.None && !alone && Alive && Twin && Twin.Alive; bool alone;
    /// <summary>The one of the two who still stands: whom the card of the hero shows. Everybody else is herself.</summary>
    public Hero Standing_ => half != Half.None && !Alive && Twin && Twin.Alive ? Twin : this;

    // Numbers the skill texts name as well.
    public const float ScaleTime = 6, ScaleEven = .05f; public const int ScaleLeast = 20, ScaleMost = 35, ScaleBoth = 15;          // Tipping Scale: seconds; so near to each other the two count as even; stacks for a small lead, for twice the share, of both when even
    public const float CircleHeal = .25f, CircleTime = 8; public const int CircleStacks = 20;          // Full Circle: health for each as a part of all, seconds, stacks of attack and of defense
    public const float ShadowPart = 1 / 3f, HalfSafe = 1.5f, HalfHeal = .25f;          // In Her Shadow: the part of a blow at one of them that the other takes; The Other Half: seconds nobody can hurt the one who is left, and the health she gets back, as a part of her new full health
    public const float DaysFar = 7, DaysTime = 2; public const int DaysMost = 3;          // Numbered Days: metres, seconds until the marks break, marks
    public const float SnowWide = 3.6f;          // Last Snow: metres around its middle
    public const float DareWide = 6, DareTime = 3; public const int DareStacks = 40;          // Come and Try: metres, seconds, stacks of defense behind the shield
    public const float NightWide = 4.5f, NightLeast = .10f, NightEach = .04f, NightMost = .30f, NightTime = 8;          // Sheltering Night: metres; the shield as a part of the full health: always, for each enemy it hit, at most; seconds
    const float Leash = 3.2f, Nigh = 2.8f, Before = 1.1f, HalfBlow = .5f, Apart = 2.4f;          // metres from Mor an enemy may stand for Eva to fight it; so near Mor goes to an enemy while Eva has nobody to fight; how far before Mor she stands; the mana a blow of one of the two brings, against a usual one; so far Mor goes from Eva
    static readonly Strike Mark_ = new() { name = "numbered days", damage = 30, freeze = .08f, push = 1.5f, weight = 1 }, Snow_ = new() { name = "last snow", great = true, damage = 34, freeze = .12f, push = 2.5f, heavy = true, weight = 2 }, Night_ = new() { name = "sheltering night", great = true, damage = 30, freeze = .14f, push = 5, heavy = true, weight = 2 };
    const float SnowMore = 1.5f;          // so much more it takes from somebody with no health left, as a part; nothing more at full health

    /// <summary>For the checks: how often who was left alone, how often they came together again, and each skill.</summary>
    public static int EvaLeft, MorLeft, Joins, Scales, Circles, Days, Snows, Dares, Nights; public static float Shadowed, Lent;

    /// <summary>These two are one hero.</summary>
    public static void Pair(Hero eva, Hero mor) { eva.Twin = mor; mor.Twin = eva; mor.Power = eva.Power; }

    /// <summary>The part of the full health each of the two has.</summary>
    float Share => Health / maxHealth;
    void Form_(Kit kit, float share) { Kit = kit; maxHealth = kit.Whole * Grown; Health = maxHealth * Mathf.Clamp01(share); }

    /// <summary>Every picture, first of all: has the other one fallen, or come back?</summary>
    void Twins_()
    {
        if (half == Half.None || !Twin || !Alive) return;
        if (!alone && !Twin.Alive)
        {
            alone = true; Form_(half == Half.Eva ? Kit.Eva : Kit.Mor, Share + HalfHeal); if (half == Half.Eva) EvaLeft++; else MorLeft++;
            Cancel(); casting = answering = false; unhurt = Mathf.Max(unhurt, HalfSafe); Safe = true; Stand(HalfSafe); Wait = Mathf.Min(Wait, 1); chosen = null; look_ = 0; Celeste.Pulse(this); SpiritArt.Left(transform, half == Half.Eva, Celeste.PulseWide); Texts.Say(this, Texts.Invulnerable, Texts.Event, 3); Voice.Call(this, Voice.Kind.Enter, true);
        }
        else if (alone && Twin.Alive)
        {
            // Both have the share of the one who has more: what one of them had left to give is parted between two bodies of half the size.
            float share = Mathf.Max(Share, Twin.Share); Together_(share); Twin.Together_(share); Twin.Power = Power; Twin.Wait = Wait; Joins++; Voice.Call(this, Voice.Kind.Back);
        }
        if (Joined && half == Half.Mor) { Wait = Twin.Wait = Mathf.Max(Wait, Twin.Wait); Power = Twin.Power = Mathf.Max(Power, Twin.Power); }
    }
    void Together_(float share) { alone = false; Form_(half == Half.Eva ? Kit.EvaPair : Kit.MorPair, share); chosen = null; look_ = 0; }
    /// <summary>Both were down: whoever raises one of them raises both.</summary>
    void Both_(float share) { if (half != Half.None && Twin && !Twin.Alive) { alone = Twin.alone = false; Together_(share); Twin.Form_(Twin.half == Half.Eva ? Kit.EvaPair : Kit.MorPair, 0); Twin.Rise(share, false); } }

    // ---- together

    Fighter struckBy;          // who strikes this one at this moment
    /// <summary>In Her Shadow: Eva takes a part of a blow at Mor, if whoever strikes stands in her reach, and Mor the same part of a blow at Eva, in the reach of her bow. Whoever is stunned takes nothing. It counts against the defense of the one who takes it, and it never brings her down.</summary>
    float Shadow_(float loss)
    {
        var by = struckBy; struckBy = null; if (loss <= 0 || half == Half.None || !Joined || !by || by == this || Twin.Stunned || Twin.unhurt > 0 || Flat(by.transform.position - Twin.transform.position).magnitude > Twin.Kit.reach) return loss;
        float part = loss * ShadowPart, hers = part / Mathf.Max(.01f, Open) * Twin.Open; Twin.Spend(hers); if (half == Half.Mor) Shadowed += part; else Lent += part; return loss - part;
    }

    /// <summary>Whom Eva fights while both stand: only somebody near Mor, first whoever is after Mor.</summary>
    Fighter Beside_()
    {
        Ranked best = null; float least = 0; foreach (var f in All) if (f is Foe { Alive: true } r && Mathf.Abs(r.transform.position.x) <= Edge + .1f && Flat(r.transform.position - Twin.transform.position).magnitude is var d && d <= Leash) { float v = Flat(r.transform.position - transform.position).magnitude + d * .5f - (r.Against == Twin ? 2 : 0) - (r == chosen ? .6f : 0); if (!best || v < least) { best = r; least = v; } }
        return best;
    }
    /// <summary>Mor goes no farther from Eva than this, for Eva may be held up or thrown back: what leads away from her falls away.</summary>
    Vector3 Tether(Vector3 way) { if (half != Half.Mor || !Joined) return way; var to = Flat(Twin.transform.position - transform.position); float far = to.magnitude; if (far < Apart) return way; to /= far; float off = Vector3.Dot(way, to); return off < 0 ? way - to * off : way; }
    bool Strays => half == Half.Eva && Joined && !Drilling;          // on an order of the playground she goes to her enemy
    /// <summary>Where Eva stands while nobody is near enough: before Mor, towards the nearest enemy.</summary>
    Vector3 Shields_()
    {
        var at = Twin.transform.position; Fighter near = null; float least = 1e9f; foreach (var f in All) if (f is Foe { Alive: true } && Flat(f.transform.position - at).sqrMagnitude is var d && d < least) { least = d; near = f; }
        var way = near ? Flat(near.transform.position - at) : Vector3.right; way = way.sqrMagnitude > .01f ? way.normalized : Vector3.right; return Inside(at + way * Before);
    }

    /// <summary>Stacks of Tipping Scale: how many of defense and of attack for these shares of Eva and Mor.</summary>
    public static (int defense, int attack) Scale(float eva, float mor)
    {
        if (Mathf.Abs(eva - mor) <= ScaleEven) return (ScaleBoth, ScaleBoth); float more = Mathf.Max(eva, mor), less = Mathf.Max(.001f, Mathf.Min(eva, mor)); int n = Mathf.RoundToInt(Mathf.Lerp(ScaleLeast, ScaleMost, more / less - 1)); return eva > mor ? (n, 0) : (0, n);
    }
    void Tips_()
    {
        Rests(); Sign(Elder ? EvamorMoves.EvaWeighs : EvamorMoves.MorWeighs); Twin.Sign(Elder ? EvamorMoves.MorWeighs : EvamorMoves.EvaWeighs); Scales++; var eva = half == Half.Eva ? this : Twin; var (d, a) = Scale(eva.Share, eva.Twin.Share);
        foreach (var h in Team) { h.Grant(Source.TippingScale, eva, Trait.Defense, d, ScaleTime); h.Grant(Source.TippingScale, eva, Trait.Attack, a, ScaleTime); if (h.Alive) SpiritArt.Coil(h.transform, d > 0, a > 0, 1.0f); }
    }
    /// <summary>For the playground and the films: her skill now, whatever it is in this form.</summary>
    public void AskSpirit() { if (half == Half.None || !Alive) return; if (Joined) Tips_(); else if (half == Half.Mor) StartCoroutine(Marks_()); else Dares_(); }
    void Rests() { Wait = Kit.rest; if (Joined) Twin.Wait = Wait; }

    IEnumerator Closes_()
    {
        Circles++; if (Twin && Twin.Alive) { float all = (Share + Twin.Share) / 2; Health = maxHealth * all; Twin.Health = Twin.maxHealth * all; Twin.Heal(Twin.maxHealth * CircleHeal); } Heal(maxHealth * CircleHeal);
        foreach (var h in Team) { h.Grant(Source.FullCircle, this, Trait.Defense, CircleStacks, CircleTime); h.Grant(Source.FullCircle, this, Trait.Attack, CircleStacks, CircleTime); } foreach (var h in Team.ToArray()) { if (h.Alive) SpiritArt.Coil(h.transform, true, true, 1.2f); yield return new WaitForSeconds(.05f); }
    }
    const float CircleLow = .45f, CircleWell = .85f;          // AUTO closes the circle when one of them is as low as this, or for a crowd when both together have lost some

    // ---- alone

    IEnumerator Marks_()
    {
        Rests(); Sign(EvamorMoves.Counts); Days++; var from = transform.position; var on = All.OfType<Foe>().Where(f => f.Alive && !f.Safe && Flat(f.transform.position - from).magnitude < DaysFar).OrderBy(f => f.Health).Take(DaysMost).ToArray();
        foreach (var f in on) SpiritArt.Nail(Armed ? Frame.Spirit.Bow : Drawn + Vector3.up * .8f, f.transform, DaysTime);
        for (float t = 0; t < DaysTime; t += Time.deltaTime) yield return null;
        foreach (var f in on) if (f && f.Alive) { f.Hurt(this, Strong(Mark_), f.Drawn + Vector3.up * .7f); SpiritArt.Break(f.Drawn + Vector3.up * .7f, 1); }
    }

    /// <summary>The place where Last Snow meets the most enemies.</summary>
    Vector3 Snows_(Fighter foe)
    {
        var best = foe ? Flat(foe.transform.position) : transform.position + Aim * 3; float most = 0; foreach (var c in All) if (c is Foe { Alive: true } && Flat(c.transform.position - transform.position).magnitude < DaysFar + 1) { float v = 0; foreach (var f in All) if (f is Foe { Alive: true } && Flat(f.transform.position - c.transform.position).magnitude < SnowWide) v += 2 - f.Health / f.maxHealth; if (v > most) { most = v; best = Flat(c.transform.position); } }
        return best;
    }
    IEnumerator Falls_()
    {
        Snows++; var at = Snows_(chosen); Areas.Show(Areas.Kind.Attack, Areas.Sign.Smoke, at, SnowWide, .5f); SpiritArt.Snow(Armed ? Frame.Spirit.Bow : Drawn + Vector3.up * .8f, at, SnowWide, .5f); yield return new WaitForSeconds(.5f); FollowCam.Kick(.2f);
        foreach (var f in All.ToArray()) if (f is Foe && f.Alive && Flat(f.transform.position - at).magnitude < SnowWide) { var s = Strong(Snow_); s.damage *= 1 + SnowMore * (1 - f.Health / f.maxHealth); f.Hurt(this, s, f.Drawn + Vector3.up * .6f); }
    }

    /// <summary>Come and Try: whoever is near fights her for some seconds, whatever its rules say.</summary>
    void Dares_()
    {
        Rests(); Sign(EvamorMoves.Dares); Dares++; Grant(Source.ComeAndTry, this, Trait.Defense, DareStacks, DareTime); SpiritArt.Dare(transform, DareWide, DareTime); foreach (var f in All) if (f is Foe { Alive: true } r && Flat(r.transform.position - transform.position).magnitude < DareWide) r.Drawn_(this, DareTime);
    }
    /// <summary>Is it worth it: three are near, or one who is after somebody else.</summary>
    bool Dared() { int n = 0; foreach (var f in All) if (f is Foe { Alive: true } r && Flat(r.transform.position - transform.position).magnitude < DareWide - .5f) { n++; if (r.Against is Hero h && h != this || n >= Crowded) return true; } return false; }

    IEnumerator Shelters_()
    {
        Nights++; int n = 0; var at = transform.position; Crater.Dig(at, .85f, 0); SpiritArt.Night(at, NightWide); FollowCam.Kick(.3f);
        foreach (var f in All.ToArray()) if (f is Foe && f.Alive && Flat(f.transform.position - at).magnitude < NightWide) { n++; f.Hurt(this, Strong(Night_), f.Drawn + Vector3.up * .6f); }
        foreach (var h in Team) if (h.Alive) { h.Shell(h.maxHealth * Mathf.Min(NightMost, NightLeast + NightEach * n), NightTime); SpiritArt.Coil(h.transform, true, false, 1.2f); } yield break;
    }

    // ---- what the common code asks

    /// <summary>Her skill now, if there is reason. True: she used it or waits with it.</summary>
    bool Spirit(Fighter foe, float far)
    {
        if (half == Half.None) return false; if (!Arena.Fighting || Foe.Left == 0) return true;
        if (Joined) { if (foe && far < Kit.reach + 1) Tips_(); } else if (half == Half.Mor) { if (foe && !foe.Safe && far < DaysFar) StartCoroutine(Marks_()); } else if (Dared()) Dares_(); return true;
    }
    IEnumerator Ultimate_() => Joined ? Closes_() : half == Half.Mor ? Falls_() : Shelters_();
    bool Pays_(Fighter foe, float far) => Joined ? Mathf.Min(Share, Twin.Share) < CircleLow || (Share + Twin.Share) / 2 < CircleWell && foe && far < 7 && Pays(foe, 5) : foe && (half == Half.Mor ? far < 7 && Pays(foe, 7) : far < NightWide && Pays(foe, NightWide - .3f));
}
