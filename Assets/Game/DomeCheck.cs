using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static Verdict;

/// <summary>Only for checks (Autopilot.Touch): Lin crouches under her Fire Dome with her head well inside it, the others keep their height; whoever is in an open Fire Dome does not move, however hard she is struck and pushed, and the enemies inside are pushed out, all at once, one that comes later, and at the edge of the court.</summary>
public static class DomeCheck
{
    const float Drawn = 1.10f, Soon = .35f;           // metres: the edge as it is drawn; seconds until everybody has to be out
    const float Ball = 1.20f, Middle = .45f, Skull = .25f, Lin = .95f / 1.2f;          // metres: radius of the common ball and height of its middle; what of a head is above its bone, hair and all; Lin's ball against the common one
    static Vector3 Flat(Vector3 v) { v.y = 0; return v; }

    // How tall everybody with a dome is drawn, in the stance and inside the dome, on flat ground.
    class Tall { public double hips, head, size; public float top, out_; public int n; public void Add(float a, float b, float c, float aside) { hips += a; head += b; size += c; top = Mathf.Max(top, b); out_ = Mathf.Max(out_, aside); n++; } }
    static readonly Dictionary<Job, (Tall stance, Tall dome)> tall = new(); static readonly WaitForEndOfFrame End = new();
    /// <summary>Runs beside all other checks.</summary>
    public static IEnumerator Watch()
    {
        tall.Clear(); var since = new Dictionary<Hero, float>(); var size = new Dictionary<Hero, float>();
        while (true)
        {
            yield return End; if (Time.deltaTime <= 0) continue;
            foreach (var h in Hero.Team)
            {
                if (!Judged.It(h)) continue; bool up = h.Guarding && h.Showing == "block", calm = up || !h.Guarding && h.Alive && h.Showing == "idle" && !h.Stunned && !h.Safe && !h.Carried && !h.Rushing && h.Steps.magnitude < .25f; float t = since[h] = calm && h.Seat == 0 && size.GetValueOrDefault(h) == (up ? 1 : 2) ? since.GetValueOrDefault(h) + Time.deltaTime : 0; size[h] = up ? 1 : 2; if (t < .35f) continue;
                var body = h.GetComponent<Animator>(); if (!tall.TryGetValue(h.job, out var both)) tall[h.job] = both = (new Tall(), new Tall()); var hips = body.GetBoneTransform(HumanBodyBones.Hips); var head = body.GetBoneTransform(HumanBodyBones.Head).position - h.Drawn; (up ? both.dome : both.stance).Add(hips.position.y - h.Drawn.y, head.y, hips.lossyScale.y, new Vector3(head.x, head.y - Middle * h.DomeFit, head.z).magnitude);
            }
        }
    }
    public static void Tell(StringWriter log)
    {
        foreach (var (job, (a, b)) in tall)
        {
            if (b.n == 0) continue; if (a.n < 20 || b.n < 20) { log.WriteLine($"dome of the {job.ToString().ToLower()}, height: {a.n} pictures in the stance, {b.n} in the dome, too few to judge"); continue; }
            float hips = (float)(b.hips / b.n - a.hips / a.n) * 100, head = (float)(b.head / b.n - a.head / a.n) * 100, size = (float)(b.size / b.n - a.size / a.n);          // her boxing guard already holds the head about 4 cm lower than the stance before it did; the sums are doubles: thousands of pictures added up as floats are off by a thousandth
            if (job == Job.Warrior) { log.WriteLine($"dome of the warrior, the crouch against the stance: hips {hips:0.0} cm {Say(hips < -12)}, head {head:0.0} cm {Say(head < -13)}, head bone at most {b.top:0.00} m up and {b.out_:0.00} m from the middle of her ball (radius {Ball * Lin:0.00}) {Say(b.out_ < Ball * Lin - Skull)}, size {size:0.000} {Say(Mathf.Abs(size) < .0005f)}"); continue; }
            log.WriteLine($"dome of the {job.ToString().ToLower()}, against the stance on flat ground: hips {hips:0.0} cm {Say(Mathf.Abs(hips) < 2)}, head {head:0.0} cm {Say(Mathf.Abs(head) < 2)}, size {size:0.000} {Say(Mathf.Abs(size) < .0005f)}");
        }
    }

    public static IEnumerator Run(StringWriter log)
    {
        bool auto = Hero.Auto; Hero.Auto = false; int sky = Weather.Kind; void Nurse() { foreach (var f in Fighter.All) f.Leave(1); }
        foreach (var job in new[] { Job.Warrior })
            foreach (bool wall in new[] { false, true })
            {
                var h = Hero.Team.Find(x => x.job == job); string name = $"dome of the {job.ToString().ToLower()}{(wall ? " at the edge of the court" : "")}, pushed out"; if (!h) continue; string said = "not judged";
                for (int tries = 0; tries < 6 && said == "not judged"; tries++)
                {
                    Weather.Set(0); int Foes() { int n = 0; foreach (var f in Fighter.All) if (f is Foe { Alive: true }) n++; return n; }
                    if (!Arena.Fighting || Foes() < 3) { Arena.Jump(3); for (float from = Time.time; (!Arena.Fighting || Foes() < 3) && Time.time - from < 8;) { Nurse(); yield return null; } }
                    while (h.Guarding) { Nurse(); yield return null; }
                    for (float from = Time.time; !h.Guarding && Time.time - from < 20;) { Nurse(); if (h.Wait <= 0 && !h.Casting && !h.Safe) foreach (var f in Fighter.All) if (f is Foe { Alive: true }) { h.Hurt(f, new Fighter.Strike { damage = .1f, force = .01f, push = 0 }, h.transform.position + Vector3.up * .8f); break; } if (!h.Guarding) yield return null; }
                    if (!h.Guarding) continue;

                    // Three enemies right inside, a giant among them if there is one, and a friend.
                    h.Put(new Vector3(Mathf.Clamp(h.transform.position.x, -8, 8), 0, wall ? Fighter.Back - .25f : .3f)); var at = Flat(h.transform.position); var inside = new List<Foe>(); Hero friend = null;
                    foreach (var f in Fighter.All) if (f is Foe { Alive: true, Dashing: false } x) { if (x.Giant) inside.Insert(0, x); else inside.Add(x); } if (inside.Count > 4) inside.RemoveRange(4, inside.Count - 4); if (inside.Count < 2) continue;
                    foreach (var x in Hero.Team) if (x != h && x.Alive && !x.Safe && !x.Guarding && !x.Casting) friend = x; Foe late = inside.Count > 2 ? inside[^1] : null; if (late) { inside.Remove(late); late.Put(at + Vector3.left * 3); }
                    for (int i = 0; i < inside.Count; i++) inside[i].Put(at + new Vector3(i * .25f, 0, i * .1f)); if (friend) friend.Put(at + Vector3.left * .6f);

                    var was = new Dictionary<Fighter, Vector3>(); var entered = new Dictionary<Fighter, float>(); foreach (var f in Fighter.All) if (f is Foe) was[f] = f.transform.position;
                    var last = new Dictionary<Fighter, Vector3>(); var turned = new Dictionary<Fighter, int>(); int turns = 0, all_ = 0; float t = 0, slid = 0, jump = 0, longest = 0, blow = .30f, tight = 9; int blows = 0, hurt = 0; void Hurt(Fighter of, Fighter by, Fighter.Strike s) { if (by == h && s.name is not ("star sent back" or "giant fist") && s.kind == default && (s.name != null || !h.Kit.Far)) hurt++; }          // a counter, the burn, stars thrown back and own shots still in the air do hurt
                    Fighter.Landed += Hurt; bool off = false, came = false, giant = false; foreach (var x in inside) giant |= x.Giant;
                    while (h.Guarding && t < 3)
                    {
                        if (late && !came && t > .12f && late.Alive) { late.Put(at + Vector3.left * .4f); was[late] = late.transform.position; came = true; }
                        if (t > blow) { blow += .12f; blows++; h.Nudge(Vector3.right * 6); h.Hurt(inside[0], new Fighter.Strike { damage = h.BarrierFull > 0 ? 0 : 20, push = 9, heavy = true, weight = 2 }, h.transform.position + Vector3.up * .8f); foreach (var x in Hero.Team) if (x != h && x.Alive && !x.Safe) x.Nudge(Flat(h.transform.position - x.transform.position)); }
                        yield return null; if (!h.Guarding) break; t += Time.deltaTime;
                        slid = Mathf.Max(slid, Flat(h.transform.position - at).magnitude);
                        foreach (var f in Fighter.All)
                        {
                            if (f is not Foe { Alive: true } x) continue; var now = x.transform.position; if (was.TryGetValue(x, out var old) && !x.Dashing) jump = Mathf.Max(jump, Flat(now - old).magnitude / Mathf.Max(1, Time.deltaTime * 60)); if (old != default) { var step = Flat(now - old); if (last.TryGetValue(x, out var before) && step.magnitude > .04f && before.magnitude > .04f && !x.Stunned && !x.Striking && Vector3.Dot(step.normalized, before.normalized) < -.5f) { all_++; turns = Mathf.Max(turns, turned[x] = turned.TryGetValue(x, out int n_) ? n_ + 1 : 1); } last[x] = step; } was[x] = now; off |= old != default && Mathf.Abs(old.x) <= Fighter.Edge + .01f && old.z <= Fighter.Back + .01f && old.z >= Fighter.Front_ - .01f && (Mathf.Abs(now.x) > Fighter.Edge + .01f || now.z > Fighter.Back + .01f || now.z < Fighter.Front_ - .01f);
                            entered[x] = Flat(now - at).magnitude < Drawn * h.DomeFit ? entered.GetValueOrDefault(x) + Time.deltaTime : 0; longest = Mathf.Max(longest, entered[x]);
                        }
                        if (t is > Soon and < Soon + .1f) foreach (var a in inside) foreach (var b in inside) if (a && b && a != b && a.Alive && b.Alive && !a.Downed && !b.Downed) tight = Mathf.Min(tight, Flat(a.transform.position - b.transform.position).magnitude);
                        Nurse();
                    }
                    Fighter.Landed -= Hurt; if (t < Soon + .1f) continue;
                    said = $"up {t:0.00} s, hero moved {slid * 100:0.0} cm under {blows} blows and pushes {Say(slid < .0005f && blows > 0)}; {inside.Count} enemies inside{(giant ? " with a giant" : "")}{(came ? " and one later" : "")}, the last was out after {longest:0.00} s {Say(longest <= Soon)}, {tight:0.00} m between them {Say(tight > .36f)}, hurt by it {hurt} {Say(hurt == 0)}, on the court {Say(!off)}, at most {jump * 100:0} cm in 1/60 s {Say(jump < .25f)}, turned round on the spot {all_} times, one of them at most {turns} {Say(turns <= 3)}";
                }
                log.WriteLine($"{name}: {said}");
            }
        Weather.Set(sky); Hero.Auto = auto;
    }
}
