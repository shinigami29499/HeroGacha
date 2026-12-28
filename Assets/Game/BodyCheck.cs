#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Only for checks: watches all bodies picture by picture. Whoever has fallen lies still, and on the way back to their places nobody is held up by a friend.</summary>
public static class BodyCheck
{
    const float Thrown = 1.5f, Slow = .3f, Goal = .8f;          // seconds a fallen body may fly, bounce and slide; slower than so many metres a second is standing; nearer to the place nobody has to walk any more
    class Look { public Vector3 at, hips, bed; public float down, still, spot, slow, way, seen, left; public bool dead; public void Rest() => still = spot = slow = left = 0; }
    static readonly Dictionary<Fighter, Look> looks = new(); static readonly List<Fighter> lost = new();
    static int heroes, foes, walkers, stops, walls; static float heroWay, foeWay, heroSeen, foeSeen, longest, slowest, onSpot, nearest, farthest, longestDown; static string worst;

    public static void Begin() { looks.Clear(); heroes = foes = walkers = stops = walls = 0; heroWay = foeWay = heroSeen = foeSeen = longest = slowest = onSpot = farthest = longestDown = 0; nearest = 99; worst = ""; }

    static bool on;
    /// <summary>Runs beside all other checks until Tell.</summary>
    public static IEnumerator Watch() { Begin(); on = true; while (on) { yield return null; Step(); } }

    /// <summary>Ends a round, with one hero fallen, and sets the others down so that all have to cross on the way back to their places. The fallen one gets up again afterwards.</summary>
    public static IEnumerator Run(StringWriter log)
    {
        bool auto = Hero.Auto; Hero.Auto = false; int before = walkers; Hero down = null;
        for (float from = Time.time; !Arena.Fighting && Time.time - from < 12;) yield return null;
        foreach (var h in Hero.Team) if (h != Hero.One && h.Alive && !h.Safe && !h.Sheltered && h.job != Job.Healer) down = h; if (down) down.Take(down, new Fighter.Strike { damage = 99999, push = 4, freeze = .05f, heavy = true }, down.transform.position + Vector3.up * .6f);
        for (float from = Time.time; Arena.Fighting && Time.time - from < 40;) { foreach (var f in Fighter.All.ToArray()) if (f is Foe { Alive: true }) f.Take(f, new Fighter.Strike { damage = 99999, push = 2 }, f.transform.position + Vector3.up * .6f); else if (f is Hero { Alive: true }) f.Leave(1); yield return null; }
        if (Arena.Fighting) { log.WriteLine("way back, crossing: the round did not end, not judged"); Hero.Auto = auto; if (down && !down.Alive) down.Rise(1, false); yield break; }
        yield return null; var mid = Vector3.zero; int n = 0; foreach (var h in Hero.Team) if (h.Alive) { mid += h.Spot; n++; } mid /= Mathf.Max(1, n);
        foreach (var h in Hero.Team) if (h.Alive) { var to = mid * 2 - h.Spot + Vector3.right * 2.5f; to.y = 0; to.z = Mathf.Clamp(to.z, Fighter.Front_ + .1f, Fighter.Back - .1f); h.Put(to); }
        for (float from = Time.time; !Arena.Fighting && Time.time - from < 8;) yield return null;
        log.WriteLine($"way back, crossing: {n} heroes, {walkers - before} pictures watched {(walkers > before ? "ok" : "WRONG")}"); if (down && !down.Alive) down.Rise(1, false); Hero.Auto = auto;
    }

    static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    /// <summary>Once a picture, after everybody has moved.</summary>
    public static void Step()
    {
        float dt = Time.deltaTime; if (dt <= 0) return; lost.Clear(); foreach (var f in looks.Keys) if (!f) lost.Add(f); foreach (var f in lost) looks.Remove(f);
        foreach (var f in Fighter.All)
        {
            var at = Flat(f.transform.position); var hips = Flat(f.Middle - f.Shift); if (!looks.TryGetValue(f, out var l)) looks[f] = l = new Look { at = at, hips = hips };
            if (f.Wall) walls++; if (!Judged.It(f)) continue;
            float went = (at - l.at).magnitude; l.at = at; l.hips = hips; if (went > .6f) { l.Rest(); continue; }          // put there by another check
            if (!f.Alive)
            {
                if (!l.dead) { l.dead = true; l.down = l.way = 0; l.seen = -1; if (f is Hero) heroes++; else foes++; }
                l.down += dt; l.Rest(); if (l.down < Thrown || f.Carried) continue; l.way += went; if (Holy.Returning(f)) l.seen = -1; else if (l.down > f.set.Find("fall").length + .3f && !Crater.Any) { if (l.seen < 0) { l.seen = 0; l.bed = hips; } l.seen = Mathf.Max(l.seen, (hips - l.bed).magnitude); }          // the clip itself still lets the body sink down; Return to Light lifts the body it calls back, that one does not lie
                if (f is Hero) { heroWay = Mathf.Max(heroWay, l.way); heroSeen = Mathf.Max(heroSeen, l.seen); longestDown = Mathf.Max(longestDown, l.down); } else { foeWay = Mathf.Max(foeWay, l.way); foeSeen = Mathf.Max(foeSeen, l.seen); }
                continue;
            }
            l.dead = false;
            if (f is not Hero h || Arena.Fighting || !Foe.Seen || Hero.Plain || h == Hero.One && TouchPad.Stick.magnitude > .1f || h.Stunned || h.Firm || h.Carried || h.Safe || h.Casting || h.Showing is not ("run" or "idle" or "win" or "rest") || Flat(h.Spot - at).magnitude < Goal) { l.Rest(); continue; }
            walkers++; float to = Flat(h.Spot - at).magnitude; l.slow = h.Showing == "run" && l.left > 0 && (l.left - to) / dt < h.Stroll * .5f ? l.slow + dt : 0; l.left = to; slowest = Mathf.Max(slowest, l.slow); if (went / dt >= Slow) { l.still = l.spot = 0; continue; }
            float least = 99; foreach (var g in Hero.Team) if (g != h && g.Alive) least = Mathf.Min(least, Flat(g.transform.position - at).magnitude);
            if (l.still == 0) stops++; l.still += dt; if (h.Showing == "run") l.spot += dt; onSpot = Mathf.Max(onSpot, l.spot); if (l.still > longest) { longest = l.still; worst = $"{h.name}, {h.Showing}, {Flat(h.Spot - at).magnitude:0.0} m to go"; }
            if (l.still > .1f) { nearest = Mathf.Min(nearest, least); farthest = Mathf.Max(farthest, least); }
        }
    }

    public static void Tell(StringWriter log)
    {
        on = false;
        static string Say(bool ok) => ok ? "ok" : "WRONG";
        string Lay(string who, int n, float way, float seen) => n == 0 ? $"{who}: nobody fell" : $"{n} {who}: feet {way * 100:0.0} cm {Say(way < .005f)}, hips {seen * 100:0.0} cm {Say(seen < .02f)}";
        log.WriteLine($"fallen, way after coming to rest: {Lay("heroes", heroes, heroWay, heroSeen)}; {Lay("enemies", foes, foeWay, foeSeen)}; a hero lay up to {longestDown:0} s");
        log.WriteLine(walkers == 0 ? "way back: nobody walked, not judged" : $"way back: stood {stops} times, longest {longest:0.00} s {Say(longest <= .3f)}{(longest > .3f ? $" ({worst})" : "")}, ran on the spot {onSpot:0.00} s {Say(onSpot <= .1f)}, slower than half the pace for {slowest:0.00} s {Say(slowest <= .15f)}; held up beside a friend at {(farthest == 0 ? "no distance" : $"{nearest:0.00} to {farthest:0.00} m")}"); log.WriteLine($"bodies that are a wall for others: {walls} {Say(walls == 0)}");
    }
}
#endif
