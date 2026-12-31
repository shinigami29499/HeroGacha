using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>The true forms of Evamor (Design/EVAMOR.md). Mor alone is a dark wolf and fights like an assassin: her hits make enemies bleed, she falls apart into smoke when she evades, and hunts whoever bleeds. Eva alone is an angel of light who changes between spear and shield, as a knight, and the bow, as a ranger behind the team.
/// The rules run on the body of the sister; what is seen of wolf and angel hangs on Form, Acted and Formed.</summary>
public partial class Hero
{
    // ---- the wolf
    public const int TrailBleed = 1, MaulBleed = 2, SmokeBleed = 2; public const float TrailLeech = .20f;          // Red Trail: bleed of every basic hit; life steal against whoever bleeds
    public const float SmokeEvade = .30f, SmokeRise = .04f, SmokeMost = .60f;          // Made of Smoke: chance to evade, more for every second since the last one, at most
    public const int HuntPer = 2, HuntBleed = 2, HuntMost = 12;          // Moonless Night: one strike for so many stacks; stacks of each strike; strikes at most
    public const float HowlWide = Sizes.Small, HowlTime = 6, HowlLeech = .10f; public const int HowlBleed = 2, HowlStacks = 2; public const float HowlRest = 12;          // Howl of Grief, a skill with a waiting time since 29 December 2026 (owner), so weaker than it was as an ultimate
    // ---- the angel
    public const float DescentWide = Sizes.Small, DescentStun = Defence.Held, SpearFor = 10, BowFor = 8, RainWide_ = Sizes.Small; public const int RainVolleys = 2;          // Descent: the slam; seconds in each role; the rain of the bow
    public const float GuardBlock = .20f, GuardFar = 6, BashStun = Defence.Mini, GuardWide = Sizes.Small, GuardTaunt = 3; public const int GuardEvery = 2;          // Guarding Light
    public const int FarStacks = 2, FarEvery = 2; const float BeamFar = 10, BeamWide = .5f, BeamTimes = 1.5f, ConeFar = 2.35f;          // Far Light; the arrow of light: metres, half its width, times a usual shot; how far the wide blow of the spear reaches
    public const int SteadyStacks = 3; public const float SteadyTime = 4, AimFar = 5, AimMore = .10f;          // class passives: of the knight after a block; of the ranger from farther away than this
    public const float WingsTime = 2;          // Under Her Wings
    public const float StarFar = 8, StarCore = .7f, StarWide = Sizes.Small, StarStun = Defence.Held, StarRest = 12;          // Falling Star, the skill of the bow
    public const float RallyRest = 12, RallyWide = 4, RallyTauntWide = Sizes.Small, RallyTime = 5, RallyBarrier = .15f, RallyTaunt = 3; public const int RallyStacks = 3;          // the skill of the spear: seconds; the circle for friends and enemies; how long defense and barrier last; the barrier, part of the full health of each hero; how long the enemies fight only her
    const float RallyAfter = .35f, RallyDraws = .40f, RallyBeats = .28f, RallyHurt = .75f;          // seconds from her arrival to the barrier, from there to the call, how much of that she swings the shaft; below this health a hero in combat needs her
    const float Mist = .35f, HuntEach = .17f, HuntHits = .10f, HowlAfter = .45f, RainAfter = .45f, RainEach = .5f, WingsAfter = .5f, StarAfter = .7f, BashSpeed = 11, BashRest = 3;          // seconds and metres a second of the pictures
    const int HuntWell = 2;          // AUTO hunts for so many strikes

    static readonly Strike
        Rend_ = new() { name = "moonless night", great = true, damage = 14, freeze = .05f, push = 1, weight = 2, bleed = HuntBleed },
        Descent_ = new() { name = "descent", damage = 28, freeze = .14f, push = 4, heavy = true, weight = 3 },
        Rain_ = new() { name = "rain of light", damage = 14, freeze = .05f, push = 1, weight = 1 },
        StarCore_ = new() { name = "falling star", damage = 44, freeze = .18f, push = 2, heavy = true, weight = 3 }, StarRim_ = new() { name = "falling star", damage = 22, freeze = .12f, push = 3, weight = 2 },
        Cone_ = new() { name = "hit8", pose = "cone", basic = true, windup = .32f, hold = .20f, recover = .46f, damage = 16, freeze = .2f, push = 5, far = ConeFar, flow = true, heavy = true, mild = true, weight = 1 };
    // The three blows of the wolf; damage and time for each blow as Lin's three.
    static readonly Strike[] Bites =
    {
        new() { basic = true, name = "hit9", pose = "bite", windup = .18f, hold = .06f, recover = .22f, damage = 8,     freeze = .09f, push = 2.6f, follow = 1.4f, far = 1.1f, flow = true },
        new() { basic = true, name = "hit2", pose = "claw", windup = .20f, hold = .06f, recover = .24f, damage = 10,    freeze = .11f, push = 3.2f, follow = 1.6f, far = 1.1f, flow = true },
        new() { basic = true, name = "hit8", pose = "maul", windup = .26f, hold = .14f, recover = .34f, damage = 16.2f, freeze = .20f, push = 4.6f, far = 1.1f, flow = true, heavy = true, mild = true, weight = 2 },
    };

    /// <summary>For the checks: smokes, hunts, their strikes, howls, changes of the angel's role, bashes, wide blows, arrows of light, wings, stars, descents, dashes to a friend in need; how many heroes the last of these covered.</summary>
    public static int Smokes, Hunts, Rends, Howls, Swaps, Bashes, Cones, Beams, Wings, Stars, Descents, Rallies, Rallied;

    /// <summary>She has just taken this form. again: only because the round began anew, so nothing is shown.</summary>
    void Changes_(bool again)
    {
        evadedAt = Time.time; edge = 0; landed_ = 0; bash = 0; Wait = otherWait = 0; swapLeft = SpearFor; if (again) { Over_(scene); return; }
        if (Form == Form.Wolf) { StartCoroutine(Stirs_(scene)); return; }
        Descents++; var on = Thickest_(transform.position, 5, DescentWide, out _); StartCoroutine(Descends_(scene, on ? on.transform.position : transform.position, Descent_, DescentWide, 4, Rises));
    }
    IEnumerator Stirs_(int me) { yield return new WaitForSeconds(1.2f); Over_(me); }          // so long the change is seen and nothing can hurt her

    /// <summary>Every picture of a true form.</summary>
    void Alone_(float dt)
    {
        bash -= dt; otherWait = Mathf.Max(0, otherWait - dt); if (Form == Form.Wolf || !Arena.Fighting || Foe.Left == 0 || casting || Stunned || Waits || Plain) return; if ((swapLeft -= dt) <= 0) Swap_();
    }

    // ---------------------------------------------------------------- the wolf

    float evadedAt; bool misty;
    /// <summary>The chance to evade now.</summary>
    public float Evasion => Form == Form.Wolf ? Mathf.Min(SmokeMost, SmokeEvade + SmokeRise * Mathf.Max(0, Time.time - evadedAt)) : Kit.evade;

    /// <summary>Instead of a step aside she falls apart into smoke and takes shape again at the weakest enemy.</summary>
    void Smokes_() { Dodges++; Smokes++; evadedAt = Time.time; Sound.Play(Cue.Evade); Texts.Say(this, Texts.Evaded, Texts.Event); StartCoroutine(Reforms_(Scene_())); }
    IEnumerator Reforms_(int me)
    {
        misty = true; var foe = Frailest(); Acts("smoke", Mist, foe ? At_(foe, true) : transform.position, foe); for (float t = 0; t < Mist && On_(me); t += Time.deltaTime) yield return null; misty = false; if (!On_(me)) yield break;
        if (!foe || !foe.Alive || foe.Safe) foe = Frailest(); if (foe) { Appears_(foe); foe.React(Reaction.Slam, Vector3.zero); foe.Bleed(this, SmokeBleed); next = Mathf.Min(next, .1f); } Over_(me);
    }
    /// <summary>She stands behind this enemy at once.</summary>
    void Appears_(Fighter foe) { var at = At_(foe, true); Breakaway(); Place_(at + Vector3.up * .02f); chosen = foe; look_ = 1; locked = false; Face(foe.transform.position - at); }

    static bool Bleeds_() { foreach (var f in All) if (f is Foe { Alive: true, BleedStacks: > 0 }) return true; return false; }
    /// <summary>So many strikes the hunt would have now.</summary>
    static int Strikes_() { int n = 0; foreach (var f in All) if (f is Foe { Alive: true, BleedStacks: > 0 } r) n += Mathf.Max(1, r.BleedStacks / HuntPer); return Mathf.Min(HuntMost, n); }

    /// <summary>Moonless Night: the stacks count as they are at the beginning, or the new ones of each strike would feed the next one without end.</summary>
    IEnumerator Hunts_()
    {
        int me = Scene_(); Hunts++; var on = All.OfType<Foe>().Where(f => f.Alive && f.BleedStacks > 0).OrderBy(f => f.Health).Select(f => (foe: f, times: Mathf.Max(1, f.BleedStacks / HuntPer))).ToList(); if (told && Foe.Crusher is { } c && on.FindIndex(x => x.foe == c) is > 0 and var i) { var first = on[i]; on.RemoveAt(i); on.Insert(0, first); }
        int left = HuntMost; for (int round_ = 0; left > 0 && On_(me); round_++)
        {
            bool any = false; foreach (var (foe, times) in on)
            {
                if (round_ >= times || !foe || !foe.Alive) continue; if (left-- <= 0) break; any = true; Appears_(foe); Acts("rend", HuntHits, foe.transform.position, foe); Rends++; yield return new WaitForSeconds(HuntHits); if (!On_(me)) { misty = false; yield break; }
                if (foe && foe.Alive) { aimed = true; foe.Hurt(this, Strong(Rend_), foe.Drawn + Vector3.up * .7f); } yield return new WaitForSeconds(HuntEach - HuntHits); if (!On_(me)) yield break;
            }
            if (!any) break;
        }
        Over_(me);
    }

    static float howlEnd = -9;
    IEnumerator Howls_()
    {
        int me = Scene_(); Howls++; Acts("howl", HowlAfter, transform.position); Own_(Areas.Show(Areas.Kind.Attack, Areas.Sign.Smoke, transform.position, HowlWide, HowlAfter)); yield return new WaitForSeconds(HowlAfter); if (!On_(me)) yield break;
        howlEnd = Time.time + HowlTime; foreach (var f in All.ToArray()) if (f is Foe { Alive: true, Safe: false } && Flat(f.transform.position - transform.position).magnitude < HowlWide) { f.Bleed(this, HowlBleed); f.Grant(Source.Howl, this, Trait.Attack, -HowlStacks, HowlTime); } yield return new WaitForSeconds(.35f); Over_(me);
    }

    // ---------------------------------------------------------------- the angel

    float swapLeft, bash, otherWait; int landed_, landedAt;          // otherWait: seconds until the skill of the other role is ready; it goes on while she is in this one; landed_: basic hits since the last wide blow or arrow of light
    /// <summary>Seconds until the angel changes her role, and the whole time of this one. 0: not the angel.</summary>
    public float SwapLeft => Form >= Form.Spear && Alive ? Mathf.Max(0, swapLeft) : 0; public float SwapFull => Form switch { Form.Spear => SpearFor, Form.Bow => BowFor, _ => 0 };
    /// <summary>For the playground: the other role now.</summary>
    public void AskSwap() { if (Form >= Form.Spear && Alive && !casting) Swap_(); }

    void Swap_()
    {
        Swaps++; float share = Share; int me = Scene_(); landed_ = 0; (Wait, otherWait) = (otherWait, Wait); if (Form == Form.Bow) { swapLeft = SpearFor; Wear_(Form.Spear, Kit.Spear, share); Acts("swap", .3f, transform.position); Sign(EvamorMoves.Takes, .5f, true); StartCoroutine(Stirs2_(me)); return; }
        swapLeft = BowFor; Wear_(Form.Bow, Kit.Bow, share); var to = Rear_(); float t = HopTime(Flat(to - transform.position).magnitude) + .08f; Acts("swap", t, to); Breakaway(); casting = true; Hop_(() => to, t, true, () => StartCoroutine(Rains_(me)));
    }
    IEnumerator Stirs2_(int me) { yield return new WaitForSeconds(.3f); Over_(me); }
    /// <summary>The safest place behind the team from which somebody can still be reached.</summary>
    Vector3 Rear_()
    {
        float front = 99; foreach (var h in Team) if (h.Alive && h != this) front = Mathf.Min(front, h.transform.position.x); var from = Flat(transform.position); var best = from; float most = float.MinValue;
        for (float x = -Edge + 1; x < Edge - 1; x += .8f) for (float z = Front_ + .5f; z < Back - .3f; z += .8f)
        {
            var p = new Vector3(x, 0, z); float near = 99; foreach (var f in All) if (f is Foe { Alive: true }) near = Mathf.Min(near, Flat(f.transform.position - p).magnitude); if (near > 90) return from;
            float v = Mathf.Min(near, 6) - Mathf.Max(0, near - 7) * 1.5f - (front < 90 ? Mathf.Max(0, x - front + .5f) * .8f : 0) - Flat(p - from).magnitude * .08f; if (v > most) { most = v; best = p; }
        }
        return best;
    }
    IEnumerator Rains_(int me)
    {
        for (int i = 0; i < RainVolleys && On_(me); i++)
        {
            var on = Thickest_(transform.position, 12, RainWide_, out _); if (!on) break; var at = Flat(on.transform.position); Signs__("rain", .2f, .06f, .12f, at); Acts("rain", RainAfter, at); Own_(Areas.Show(Areas.Kind.Attack, Areas.Sign.Light, at, RainWide_, RainAfter)); StartCoroutine(Drops_(at)); yield return new WaitForSeconds(RainEach);
        }
        Over_(me);
    }
    IEnumerator Drops_(Vector3 at) { yield return new WaitForSeconds(RainAfter); Sweeps_(at, RainWide_, Rain_, 0); }

    /// <summary>Guarding Light: nobody is in her reach, but somebody is near. True: she is on her way behind the shield.</summary>
    bool Bashes_(Fighter foe, float far)
    {
        if (Form != Form.Spear || bash > 0 || InCombat || !foe || foe.Safe || far <= Kit.reach || far > GuardFar) return false; Bash_((Ranked)foe); return true;
    }
    /// <summary>For the playground: the bash now, at this one.</summary>
    public void AskBash(Ranked foe) { if (Form == Form.Spear && Alive && !casting && foe) Bash_(foe); }
    void Bash_(Ranked foe)
    {
        bash = BashRest; Bashes++; float t = Mathf.Clamp(Flat(foe.transform.position - transform.position).magnitude / BashSpeed, .15f, .55f); Acts("bash", t, foe.transform.position, foe);
        Hop_(() => foe ? At_(foe, false) : Flat(transform.position), t, false, () => { if (foe && foe.Alive) { Face(foe.transform.position - transform.position); foe.Startle(Aim * 3); } foreach (var f in All) if (f is Foe { Alive: true } r && Flat(r.transform.position - transform.position).magnitude < GuardWide) r.Drawn_(this, GuardTaunt); next = Mathf.Min(next, .1f); });
    }

    /// <summary>The next basic blow of the spear is the wide one.</summary>
    bool Broad_() { if (Form != Form.Spear || landed_ < GuardEvery) return false; landed_ = 0; Cones++; return true; }
    /// <summary>The next shot of the bow is an arrow of light.</summary>
    bool Beaming_() { if (Form != Form.Bow || landed_ < FarEvery) return false; landed_ = 0; Beams++; return true; }
    IEnumerator Beam_(Fighter foe)
    {
        var from = Flat(transform.position); var way = Flat(foe.transform.position - from).normalized; const float seconds = .28f; Acts("beam", seconds, from + way * BeamFar, foe); var met = new HashSet<Fighter>(); var s = Missile(BeamTimes); s.name = "arrow of light"; s.push = 2.4f;
        for (float t = 0; t < seconds; t += Time.deltaTime)
        {
            float to = BeamFar * Mathf.Min(1, (t + Time.deltaTime) / seconds); foreach (var f in All.ToArray()) if (f is Foe { Alive: true } && !met.Contains(f) && Flat(f.transform.position - from) is var d && Vector3.Dot(d, way) is var along && along > 0 && along < to && (d - way * along).magnitude < BeamWide) { met.Add(f); f.Hurt(this, s, f.Drawn + Vector3.up * .7f); if (f.Alive && !f.Safe) f.Startle(Vector3.zero); } yield return null;
        }
    }

    /// <summary>A hero is badly hurt with enemies at the team, or several are.</summary>
    static bool Endangered_() { int n = 0; bool one = false; foreach (var h in Team) if (h.Alive && h.Share < .5f && Celeste.Near(h, 3) > 0) { n++; one |= h.Share < .3f; } return one || n > 1; }
    IEnumerator Shelters_()
    {
        int me = Scene_(); Wings++; Acts("heaven", WingsAfter, transform.position); Signs__("heaven", WingsAfter, .12f, .25f, transform.position); yield return new WaitForSeconds(WingsAfter); if (!On_(me)) yield break;
        foreach (var h in Team) if (h.Alive) { h.unhurt = Mathf.Max(h.unhurt, WingsTime); h.Safe = true; Texts.Say(h, Texts.Invulnerable, Texts.Event, 3); } yield return new WaitForSeconds(.3f); Over_(me);
    }
    /// <summary>Whom the angel with the spear runs to: of the others the one with the least health, and whoever is in combat comes before everybody else. Nobody else stands: herself.</summary>
    Hero Neediest_()
    {
        Hero best = null; foreach (var h in Team) if (h && h.Alive && h != this && (!best || (h.InCombat != best.InCombat ? h.InCombat : h.Share < best.Share))) best = h; return best ? best : this;
    }
    /// <summary>The skill of the spear (owner, 29 December 2026): she dashes to the friend in need, covers every hero around her, then calls every enemy around her to herself.</summary>
    IEnumerator Rallies_()
    {
        int me = Scene_(); Rallies++; Rallied = 0; var to = Neediest_();
        if (to != this)
        {
            float t = HopTime(Flat(to.transform.position - transform.position).magnitude); bool there = false; Acts("rally", t, to.transform.position, to); Hop_(() => to ? At_(to, false) : Flat(transform.position), t, false, () => there = true);
            while (On_(me) && Hopping && !there) yield return null; if (!On_(me)) yield break;
        }
        Signs__("shelter", RallyAfter, .12f, .25f, transform.position); Acts("shelter", RallyAfter, transform.position); Own_(Areas.Show(Areas.Kind.Help, Areas.Sign.Light, transform.position, RallyWide, RallyAfter)); yield return new WaitForSeconds(RallyAfter); if (!On_(me)) yield break;
        foreach (var h in Team) if (h.Alive && Flat(h.transform.position - transform.position).magnitude < RallyWide) { Rallied++; h.Grant(Source.Rally, this, Trait.Defense, RallyStacks, RallyTime); h.Shell(h.maxHealth * RallyBarrier, RallyTime); Holy.Barrier(h, RallyTime, false, from: this); }
        yield return new WaitForSeconds(RallyDraws - RallyBeats); if (!On_(me)) yield break;
        Signs__("taunt", RallyBeats, .20f, .30f, transform.position); yield return new WaitForSeconds(RallyBeats); if (!On_(me)) yield break;          // the shaft meets the shield as the call goes out
        Acts("taunt", 0, transform.position); foreach (var f in All) if (f is Foe { Alive: true } r && Flat(r.transform.position - transform.position).magnitude < RallyTauntWide) r.Drawn_(this, RallyTaunt); Over_(me);
    }
    IEnumerator Stars_()
    {
        int me = Scene_(); Stars++; Vector3 at = sending ? goal : Thickest_(transform.position, StarFar, StarWide, out _) is { } t ? t.transform.position : transform.position + Aim * 3; at = Flat(at);
        Signs__("spear", .35f, .25f, .25f, at); Acts("spear", StarAfter, at); int mark = Own_(Areas.Show(Areas.Kind.Attack, Areas.Sign.Light, at, StarWide, StarAfter)); Areas.Core(mark, StarCore); StartCoroutine(Pierces2_(at)); yield return new WaitForSeconds(StarAfter); Over_(me);
    }
    IEnumerator Pierces2_(Vector3 at)
    {
        yield return new WaitForSeconds(StarAfter); FollowCam.Kick(.4f); Crater.Dig(at, .6f, 0); foreach (var f in All.ToArray()) if (f is Foe { Alive: true } && Flat(f.transform.position - at) is var off && off.magnitude < StarWide) { f.Hurt(this, Strong(off.magnitude < StarCore ? StarCore_ : StarRim_), f.Drawn + Vector3.up * .6f); if (f.Alive) f.Stagger((off.magnitude > .05f ? off.normalized : Aim) * 3, StarStun); }
    }
}
