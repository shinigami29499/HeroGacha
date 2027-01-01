using System.Collections;
using UnityEngine;

/// <summary>The three of a large squad who fight from afar (Design/ENEMIES.md). The third (owner, 30 December 2026): silver brings an archer whose arrow comes down on the hero furthest back; golden a war mage whose small sun falls where most heroes stand. Of the other two one shoots, one has a craft of its own. Silver: a crossbowman who takes aim along a line on the floor and then reloads behind the shield on his back, and an alchemist who throws fire. Golden: an archer whose arrow comes down with the spears, on the captain's sign, and a mage whose lamp gives the others health. They stand beside the captain (FoeWatch.cs), and without a line they keep away like any thrower. Whatever flies is met by the rules of the thrown star: stepped aside from, blocked, or stopped by the dome.</summary>
public partial class Foe
{
    /// <summary>Large squads bring them. False: only checks do.</summary>
    public static bool Fars = true;

    public const float BoltAims = 1.1f, BoltFar = 9, BoltWide = .42f, BoltPace = 17, BoltHurts = 15, Reloads = 2.6f;          // seconds he aims; metres it flies, half the width of its line, metres a second; damage; seconds he reloads
    public const int PaviseStacks = 4;          // defense while he reloads
    public const float FlaskEvery = 5.5f, FlaskFlies = .95f, FlaskWide = 1.25f, FlaskHurts = 7, FlaskBurns = 1.6f;          // seconds; metres its fire reaches; damage at once, and of the burn in a second
    public const float ArrowEvery = 3.4f, ArrowFlies = .8f, ArrowWide = .8f, ArrowHurts = 7, ShotFar = 8.5f;          // the first only without a captain's sign; metres they shoot and throw
    public const float LampEvery = 7, LampRises = 1.5f, LampWide = 4.5f, LampMends = .10f, SparkEvery = 3.2f, SunEvery = 6, SunRises = .9f, SunFalls = .7f, SunWide = 1, SunHurts = 9;          // seconds; metres it reaches; share of full health; seconds between two small bolts of light

    static readonly Strike
        BoltShot = new() { name = "hit3", windup = BoltAims, hold = .15f, recover = .5f, stay = true, single = true, art = Art.Wave },
        ArrowShot = new() { name = "hit3", windup = .62f, hold = .12f, recover = .5f, stay = true, single = true, art = Art.Wave },          // as long as the thrust of a spear, so that both go off together
        FlaskThrow = new() { name = "hit3", windup = .7f, hold = .12f, recover = .6f, stay = true, single = true, art = Art.Wave },
        SunCast = new() { name = "hit3", windup = SunRises, hold = .2f, recover = .55f, stay = true, single = true, art = Art.Wave },
        LampLift = new() { name = "hit3", windup = LampRises, hold = .35f, recover = .5f, stay = true, single = true, art = Art.Wave };

    enum Deed { None, Bolt, Arrow, Flask, Lamp, Spark, Sun }
    Deed deed; float ready = 2, lamp = 4, reload; int aims; Vector3 aimed;          // seconds until the next shot, until the lamp rises again, while he still reloads; the marker of his line; where it goes
    public bool Afar_ => post is Watch.Bow or Watch.Mage or Watch.Extra;
    /// <summary>For the checks: he takes aim, he reloads; shots, those of them that were taken away in time, hits on heroes, health given back.</summary>
    public bool Aims_ => deed == Deed.Bolt; public bool Reloading => reload > 0;
    public static int Shots, Spoilt, ShotHits; public static float Mended;

    /// <summary>A burn of the alchemist hurts little and stays long.</summary>
    public override float Flame => post == Watch.Mage && !Golden ? FlaskBurns * Fury : base.Flame;

    /// <summary>Every picture, also while he is dazed: a shot that was broken off takes its marker with it.</summary>
    void Afield_()
    {
        if (!Afar_) return; Refills_(); Shines_(); ready -= Time.deltaTime; lamp -= Time.deltaTime; if (reload > 0) { reload -= Time.deltaTime; if (Alive) Grant(Source.ShieldWall, this, Trait.Defense, PaviseStacks, .3f); }
        if (deed == Deed.None || move != null && Alive) return; if (aims != 0) Areas.Drop(aims); aims = 0; deed = Deed.None; Spoilt++;
    }

    /// <summary>He begins a shot if it is time for one. True: this picture is taken.</summary>
    bool Shoots_()
    {
        if (move != null || Stunned || reload > 0 || !Arena.Fighting) return false; Hero at = null; float far = 0;
        if (Golden && post == Watch.Mage && lamp <= 0 && Hurt_()) { lamp = LampEvery; return Do(Deed.Lamp, LampLift); }
        if (Golden && post == Watch.Bow && Marching ? !volley : ready > 0) return false;
        if (post == (Golden ? Watch.Extra : Watch.Mage)) at = Crowd(out _); else foreach (var h in Hero.Team) { float d = Flat(h.transform.position - transform.position).magnitude; if (h.Alive && d < ShotFar && (!at || (post == (Golden ? Watch.Bow : Watch.Extra) ? d > far : d < far))) { at = h; far = d; } }          // the archer reaches those at the back, the others take whoever is nearest
        if (!at) return false; prey = at; aimed = Flat(at.transform.position - transform.position).normalized; Face(aimed);
        if (post == Watch.Mage) { ready = Golden ? SparkEvery : FlaskEvery; return Do(Golden ? Deed.Spark : Deed.Flask, Golden ? Throw : FlaskThrow); }
        if (post == Watch.Extra && Golden) { ready = SunEvery; return Do(Deed.Sun, SunCast); }
        ready = ArrowEvery; if (Golden || post == Watch.Extra) return Do(Deed.Arrow, ArrowShot);
        aims = Areas.Line(Areas.Kind.Danger, Areas.Sign.None, Flat(transform.position), aimed, BoltFar, BoltWide, BoltAims); return Do(Deed.Bolt, BoltShot);
    }
    bool Do(Deed what, Strike s) { Fx.Warn(Drawn + Vector3.up * 1.5f); if (what == Deed.Lamp) Sound.Play(Cue.SteelSign); target = null; ByHand = false; since = 0; s.single = true; shown = what; Begin(s); deed = what; Shots++; return true; }

    /// <summary>One of the squad near the lamp has lost enough for it to be worth while.</summary>
    bool Hurt_() { foreach (var f in All) if (f is Foe { Alive: true } o && o.post != Watch.None && o.Health < o.maxHealth * .8f && Flat(o.transform.position - transform.position).magnitude < LampWide) return true; return false; }
    /// <summary>The hero with the most others round him, so near that he can be reached.</summary>
    Hero Crowd(out int most)
    {
        Hero best = null; most = 0; foreach (var h in Hero.Team) if (h.Alive && Flat(h.transform.position - transform.position).magnitude < ShotFar) { int n = 0; foreach (var o in Hero.Team) if (o.Alive && Flat(o.transform.position - h.transform.position).magnitude < FlaskWide) n++; if (n > most) { most = n; best = h; } } return best;
    }

    /// <summary>The moment it leaves his hand.</summary>
    void Looses_()
    {
        var what = deed; deed = Deed.None; aims = 0; if (!prey && what != Deed.Lamp) return; Sound.Play(what == Deed.Lamp ? Cue.SteelSign : Cue.FoeShot);
        switch (what)
        {
            case Deed.Bolt: reload = Reloads; ready = Reloads + .8f; prey.StartCoroutine(Fly(this, aimed, new Strike { shot = true, damage = BoltHurts * Fury, freeze = .12f, push = 5, force = 2 }, BoltPace, BoltFar / BoltPace, Fx.Shaft.Bolt)); break;
            case Deed.Spark: prey.StartCoroutine(Fly(this, aimed, Lit(Star), 7.5f, 1.6f, Fx.Shaft.Star)); break;
            case Deed.Arrow: prey.StartCoroutine(Falls(this, prey.transform.position, ArrowFlies, 3.4f, ArrowWide, new Strike { shot = true, damage = ArrowHurts * Fury, freeze = .08f, push = 1.5f }, Fx.Shaft.Arrow)); break;
            case Deed.Flask: empty = 1.2f; prey.StartCoroutine(Falls(this, prey.transform.position, FlaskFlies, 2.2f, FlaskWide, new Strike { shot = true, damage = FlaskHurts * Fury, freeze = .08f, push = 2 }, Fx.Shaft.Flask)); break;
            case Deed.Sun: prey.StartCoroutine(Falls(this, prey.transform.position, SunFalls, 4, SunWide, new Strike { shot = true, damage = SunHurts * Fury, freeze = .1f, push = 3 }, Fx.Shaft.Star)); break;
            case Deed.Lamp:
                foreach (var f in All.ToArray()) if (f is Foe { Alive: true } o && o.post != Watch.None && Flat(o.transform.position - transform.position).magnitude < LampWide) { float was = o.Health; o.Health = Mathf.Min(o.maxHealth, was + o.maxHealth * LampMends); Mended += o.Health - was; Texts.Number(o, o.Health - was, Texts.Kind.Heal); for (int i = 0; i < 4; i++) Fx.Mend(o.Drawn, 1.3f); }
                if (poser?.Pole is { Gone: false } staff) Fx.Mend(staff.Point - Vector3.up * .5f, .5f);
                break;
        }
    }
    static Strike Lit(Strike s) { s.damage *= Fury * .7f; return s; }

    /// <summary>Thrown or shot high over the line: it comes down where the marker lies, and meets everybody who is still there.</summary>
    static IEnumerator Falls(Foe by, Vector3 at, float flies, float high, float wide, Strike s, Fx.Shaft look)
    {
        bool fire = look == Fx.Shaft.Flask; at = Flat(at); var from = by.Muzzle_; var foot = Flat(by.transform.position); int mark = Areas.Show(Areas.Kind.Danger, fire ? Areas.Sign.Fire : Areas.Sign.None, at, wide, flies); bool warned = false;
        Vector3 On(float u) => Vector3.Lerp(from, at + Vector3.up * .05f + Crater.Shift(at), u) + Vector3.up * (high * 4 * u * (1 - u));
        for (float t = 0; t < flies; t += Time.deltaTime)
        {
            float u = t / flies; Fx.Missile(look, On(u), (On(Mathf.Min(1, u + .02f)) - On(Mathf.Max(0, u - .02f))).normalized);
            if (!warned && flies - t < .15f) { warned = true; foreach (var h in Hero.Team.ToArray()) if (h.Alive && Flat(h.transform.position - at).magnitude < wide) h.Shot(by); }          // they may step aside or raise the dome in time
            yield return null;
        }
        if (fire) { Fx.Burst(at + Vector3.up * .2f, wide * .6f); Sound.Play(Cue.FoeShotHit); } else Fx.Land(at, by ? by.Tone : Silver, .10f); if (!by) yield break;
        foreach (var h in Hero.Team.ToArray())
        {
            if (!h.Alive || h.Safe || Flat(h.transform.position - at).magnitude > wide) continue; float was = h.Health; var hit = s; hit.way = Flat(h.transform.position - foot).normalized; h.Hurt(by, hit, h.transform.position + Vector3.up * .7f);
            if (h.Alive && h.Health < was) { ShotHits++; if (fire) h.Sear(by, 0, 1); }          // whoever blocks it does not burn
        }
        foreach (var p in Follower.Standing()) if (!p.Safe && Flat(p.transform.position - at).magnitude <= wide) { var hit = s; hit.way = Flat(p.transform.position - foot).normalized; p.Hurt(by, hit, p.transform.position + Vector3.up * .7f); }          // the soldiers of a captain in the same place
    }
}
