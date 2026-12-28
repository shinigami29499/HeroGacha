#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System;
using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch): whoever stands, walks or lies in a crater goes with the drawn ground. Distances of the feet in the middle, half way and at the rim, a walk right through, and two pictures.</summary>
public static class GroundCheck
{
    const float Wide = 1.4f, Near = .03f, Step = .02f;          // radius of the test hole; how far a foot may be off; the most a body may rise or sink from one picture to the next
    static string Say(bool ok) => ok ? "ok" : "WRONG";

    public static IEnumerator Run(StringWriter log, Func<string, IEnumerator> shot, Func<IEnumerator> busy)
    {
        float wrong = Crater.Clay.Wrong(); log.WriteLine($"ground: height against the drawn crater, at most {wrong * 1000:0.0} mm off {Say(wrong < .005f)}");
        bool plain = Hero.Plain, auto = Hero.Auto; int sky = Weather.Kind; Hero.Plain = true; Hero.Auto = false; Weather.Set(0);
        bool stood = false, crossed = false; for (int tries = 0; tries < 8; tries++)
        {
            yield return busy(); Hero hero = null; bool Free(Hero h) => h && h.Alive && !h.Casting && !h.Guarding && !h.Safe && !h.Stunned && !h.Carried && !h.Striking && !h.Rushing;
            for (int i = 0; i < 240 && !hero; i++) { hero = Hero.Team.Find(h => Free(h) && h.job == Job.Warrior); yield return null; } if (!hero) continue;          // the warrior: the hole is that of her Dragon Flame
            int round = Arena.Round; var mid = new Vector3(Mathf.Clamp(hero.transform.position.x, -6, 6), 0, .4f); Crater.Shut(); for (int i = 0; i < 60; i++) yield return null; if (!Free(hero)) continue;
            bool Fine() => hero && hero.Alive && !hero.Stunned && !hero.Safe && Arena.Round == round && Crater.At(mid);
            void Keep(Fighter f, Vector3 at) { if (!f || !f.Alive) return; f.Leave(1); f.Stand(.2f); ((Ranked)f).Put(at); }
            void Clear() { foreach (var f in Fighter.All) if (f is Foe { Alive: true } x && x.transform.position - mid is var d && Mathf.Abs(d.x) < 4.2f) x.Put(new Vector3(mid.x + (d.x < 0 ? -4.3f : 4.3f), 0, x.transform.position.z)); }          // nobody near: a blow would throw the feet about

            // Standing: from the middle to the rim. The ground gives way while the hero stands in the middle.
            string said = ""; bool dug = stood, whole = true;
            if (!stood) foreach (var (name, far) in new[] { ("middle", 0f), ("half way", .55f), ("rim", 1.06f) })
            {
                var spot = mid + Vector3.right * (far * Wide); if (!dug) { Keep(hero, spot); dug = Crater.Dig(mid, Wide, 1); if (!dug) break; }
                float body = 0, feet = 0; int judged = 0, calm = 0; string then = ""; var drawn = new WaitForEndOfFrame();          // the feet are measured when the picture is posed: a step later the body may already have turned, and the pose of the last picture with it
                for (int i = 0; i < 52 && whole; i++)
                {
                    Clear(); Keep(hero, spot); yield return drawn; if (!Fine()) { whole = false; break; } calm = hero.Striking || hero.Rushing ? 0 : calm + 1; if (i < 36 || calm < 16) continue;
                    body = Mathf.Max(body, (hero.Shift - Crater.Shift(hero.transform.position, Crater.Level(hero.transform.position))).magnitude); for (int k = 0; k < 2; k++) if (hero.Frame.Off(k) is >= 0 and var off) { judged++; if (off > feet) { feet = off; if (off >= Near) { hero.Frame.Foot(k, out var place); then = $", foot {k} in picture {i}: {hero.Showing}, steps {hero.Steps.magnitude:0.00}, facing {hero.transform.forward.x:0.0}, pushed {hero.Nudged.magnitude:0.00}, ground there {(Crater.Ground(place) - hero.Seat) * 100:0} cm over the body"; } } }
                }
                if (judged == 0) whole = false; if (!whole) break; bool ok = body < Near && feet < Near; said += $" {name} at {Crater.Ground(spot):0.00} m: body {body * 100:0.0} cm, feet {feet * 100:0.0} cm off ({judged} judged{then}) {Say(ok && Mathf.Abs(Crater.Ground(spot)) > .01f)};";
            }
            if (!dug) { log.WriteLine("ground: WRONG, no crater. Has the scene been built since Crater.shader came?"); break; }
            if (!whole) { log.WriteLine($"ground: try {tries + 1} was disturbed, once more"); continue; }
            if (!stood)
            {
                stood = true; log.WriteLine($"ground, standing ({hero.name}, {hero.Showing}):{said}");
                for (int i = 0; i < 300 && Crater.Seen > 0; i++) yield return null; for (int i = 0; i < 20; i++) yield return null; log.WriteLine($"ground, closed again: {hero.name} stands {hero.Seat * 100:0.0} cm high, drawn {hero.Shift.magnitude * 100:0.0} cm away {Say(Crater.Seen > 0 || hero.Seat == 0 && hero.Shift == Vector3.zero)}");
            }

            // Walking right through, as fast as the footwork goes.
            if (!Free(hero)) continue; float jump = 0, behind = 0, low = 0, high = 0; int walked = 0; Crater.Dig(mid, Wide, 1); for (int i = 0; i < 20; i++) { Keep(hero, mid + Vector3.left * 2.6f); yield return null; }
            float last = hero.Seat; for (float x = -2.6f; x < 2.6f && Fine(); x += Fighter.Stride * Time.deltaTime) { Keep(hero, mid + Vector3.right * x); yield return null; walked++; jump = Mathf.Max(jump, Mathf.Abs(hero.Seat - last)); last = hero.Seat; low = Mathf.Min(low, last); high = Mathf.Max(high, last); behind = Mathf.Max(behind, Mathf.Abs(last - Crater.Level(hero.transform.position))); }
            if (walked < 120) { log.WriteLine($"ground, walking: disturbed after {walked} pictures, once more"); continue; } crossed = true;
            log.WriteLine($"ground, walking through: {walked} pictures, from {high:0.00} m on the rim down to {low:0.00} m, at most {jump * 100:0.0} cm from one picture to the next {Say(jump < Step && low < -.6f)}, body at most {behind * 100:0.0} cm behind its height {Say(behind < .20f)}");

            // Pictures: some who stand, one who fell in it.
            for (int i = 0; i < 300 && Crater.Seen > 0; i++) yield return null; yield return busy(); if (!hero || !hero.Alive) hero = Hero.Team.Find(h => h.Alive); if (!hero) break; mid = new Vector3(Mathf.Clamp(Hero.One.transform.position.x, -6, 6), 0, .4f);
            Foe one = null, two = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) { if (!one) one = x; else if (!two) two = x; } Hero other = Hero.Team.Find(h => h != hero && h.Alive); Crater.Dig(mid, Wide, 1);
            IEnumerator Pose_(int pictures) { for (int i = 0; i < pictures; i++) { Keep(hero, mid + new Vector3(-.25f, 0, .1f)); Keep(one, mid + new Vector3(.75f, 0, 0)); Keep(other, mid + new Vector3(-1.50f, 0, -.1f)); yield return null; } }
            if (two) { two.Put(mid + new Vector3(.2f, 0, -.75f)); two.Leave(.01f); two.Take(hero, new Fighter.Strike { damage = 9999, push = .1f, freeze = .02f }, two.Middle); }
            yield return Pose_(45); yield return shot("ground0"); yield return Pose_(30); yield return shot("ground1"); log.WriteLine($"ground: pictures ground0 and ground1, {(two ? $"the fallen one lies {two.Seat:0.00} m high" : "nobody was there to fall")}"); break;
        }
        if (!stood || !crossed) log.WriteLine($"ground: {(stood ? "walking" : "standing and walking")} not judged, it was disturbed every time"); Hero.Plain = plain; Hero.Auto = auto; Weather.Set(sky);
    }
}
#endif
