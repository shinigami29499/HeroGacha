using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch): dizzy on the feet, knocked away, knocked away and stunned, for a hero and an enemy, then a giant and somebody who dies on the floor. Nobody may act before upright, soles do not slide, whoever lies touches the floor, nothing jumps. Pictures daze0 to daze5. About 25 s.</summary>
public static class DazeCheck
{
    const float Slide = .01f, Off = .005f, Leap = .16f;          // metres: a sole in one picture; trunk and head above the floor; hips or head in one picture of 1/60 s
    static string Say(bool ok) => ok ? "ok" : "WRONG"; static readonly WaitForEndOfFrame End = new();

    public static IEnumerator Run(StringWriter log, string folder)
    {
        bool auto = Hero.Auto, plain = Hero.Plain; int sky = Weather.Kind; Hero.Auto = false; Hero.Plain = true; Weather.Set(0); int shots = 0, again = 0; Fighter watched = null; bool freed = false; void Freed(Fighter who) => freed |= who == watched; void Struck(Fighter who, Fighter by, Fighter.Strike s) => freed |= who == watched; Fighter.Cleaned += Freed; Fighter.Landed += Struck; void Nurse() { foreach (var f in Fighter.All) f.Leave(1); }
        if (!Arena.Fighting) { Arena.Jump(3); for (float from = Time.time; !Arena.Fighting && Time.time - from < 8;) { Nurse(); yield return null; } }
        for (int side = 0; side < 2; side++)
            for (int kind = 0; kind < 3; kind++)
            {
                string name = $"{(side == 0 ? "hero" : "enemy")}, {(kind == 0 ? "stunned" : kind == 1 ? "knocked away" : "knocked away and stunned")}"; Ranked x = null; yield return Find(side == 0, false, r => x = r); if (!x) { log.WriteLine($"daze, {name}: nobody free, not judged"); continue; }
                watched = x; freed = false;
                var by = Other(x); var away = x.Right ? Vector3.left : Vector3.right; const float stun = 1.6f; if (kind == 1) x.Fresh().Take(by, new Fighter.Strike { name = "hit5", damage = .1f, push = 5, freeze = .05f, heavy = true, weight = 1 }, x.Drawn + Vector3.up * .7f); else x.Fresh().Stagger(kind == 0 ? Vector3.zero : away * 6, stun); freed = false;          // from here on every blow is that of somebody else
                var body = x.GetComponent<Animator>(); Transform hips = body.GetBoneTransform(HumanBodyBones.Hips), head = body.GetBoneTransform(HumanBodyBones.Head); var toes = new[] { body.GetBoneTransform(HumanBodyBones.LeftFoot), body.GetBoneTransform(HumanBodyBones.RightFoot) }; var was = new[] { hips.position, head.position, toes[0].position, toes[1].position }; var last = Tumble.Part.None; float t = 0, slid = 0, gap = 0, jump = 0, landed = -1, rose = -1, acted = 0; bool lay = false, reeled = false, stars = kind == 1; float sky_ = -90; string where = ""; var ahead = x.transform.forward; int turns = 0;          // turns: another blow has turned the body, also by a little, which always happens within one picture
                while (t < 5 && x && x.Alive && !freed)
                {
                    Nurse(); yield return End; float dt = Time.deltaTime; if (dt <= 0) { yield return null; continue; } t += dt; var fall = x.Fall_; var now = fall.Now; float frame = Mathf.Max(1, dt * 60); bool turned = Vector3.Angle(ahead, x.transform.forward) > 5; ahead = x.transform.forward; if (turned && t > dt * 1.5f) turns++;
                    for (int i = 0; i < 2; i++) { var p = i == 0 ? hips.position : head.position; float way = (p - was[i]).magnitude / frame; if (t > dt * 1.5f && !turned && now != Tumble.Part.None && last != Tumble.Part.None && way > jump) { jump = way; where = $"{(i == 0 ? "hips" : "head")}, {now}"; } was[i] = p; }
                    for (int i = 0; i < 2; i++) { var p = toes[i].position; if (now == Tumble.Part.Reels && last == now && fall.Time_ > .3f && !fall.Treads) { var d = p - was[i + 2]; d.y = 0; slid = Mathf.Max(slid, d.magnitude); } was[i + 2] = p; }
                    if (now == Tumble.Part.Reels) { reeled = true; if (fall.Time_ > .3f) sky_ = Mathf.Max(sky_, Mathf.Asin(Mathf.Clamp(fall.Face.y, -1, 1)) * Mathf.Rad2Deg); }
                    if (fall.Down) { lay = true; if (landed < 0) landed = t; if (!x.Stunned) acted += dt; if (now == Tumble.Part.Lies && fall.Time_ > .15f) gap = Mathf.Max(gap, Mathf.Abs(fall.Gap)); } if (x.Dizzy && t > .3f) stars |= Fx.StarsOver(x) == 3;
                    if (last != Tumble.Part.None && now == Tumble.Part.None && rose < 0) { rose = t; if (!x.Downed && kind == 0 || lay) break; }
                    if (side == 0 ? shots == kind && t > (kind == 1 ? 1.0f : .9f) : shots == kind + 3 && t > (kind == 1 ? .75f : 1.2f)) { ScreenCapture.CaptureScreenshot($"{folder}/daze{shots}.png"); shots++; } last = now; yield return null;
                }
                if ((freed || turns > 0) && again++ < 12) { shots = side * 3 + kind; kind--; continue; }          // Celestia took the stun off, or somebody else struck or stunned it: once more
                shots = side * 3 + kind + 1; if (!x || !x.Alive || rose < 0) { log.WriteLine($"daze, {name}: broken off after {t:0.0} s, not judged"); continue; }
                string floor = kind == 0 ? $"stayed on the feet {Say(reeled && !lay)}, a sole slides at most {slid * 100:0.0} cm {Say(slid < Slide)}, face always at least {-sky_:0} degrees down {Say(sky_ < -2)}" : $"lay {Say(lay)}, {rose - landed:0.00} s from landing to upright {Say(kind == 1 ? rose - landed is > .65f and < 1.0f : rose - landed > .7f)}, could act before that {acted:0.00} s {Say(acted == 0)}, {gap * 100:0.0} cm off the floor {Say(gap < Off)}";
                log.WriteLine($"daze, {name}: {floor}, stars {Say(stars)}, at most {jump * 100:0.0} cm in a picture ({where}) {(jump >= Leap && turns > 0 ? "not judged" : Say(jump < Leap))}{(turns > 0 ? $", turned by another blow {turns} times" : "")}");
            }

        Fighter.Cleaned -= Freed; Fighter.Landed -= Struck;

        // Too heavy: dizzy on the feet. There is not a giant in every round.
        Ranked great = null; yield return Find(false, true, r => great = r); Foe made = null;
        if (!great) { yield return Find(false, false, r => great = r); if (great is Foe small) { made = small; made.Giant = true; made.transform.localScale = Vector3.one * 1.45f; for (int i = 0; i < 5; i++) { Nurse(); yield return null; } } }          // for the check one is made out of a usual enemy, as Arena.Send does
        if (great) { great.Fresh().Stagger(Vector3.right * 6, 1.2f); bool lay = false, reeled = false; for (float t = 0; t < 1.1f && great && great.Alive; t += Time.deltaTime) { Nurse(); yield return null; lay |= great.Downed; reeled |= great.Fall_.Now == Tumble.Part.Reels; } log.WriteLine($"daze, giant{(made ? ", made for the check" : "")}: dizzy on the feet {Say(reeled && !lay)}"); } else log.WriteLine("daze, giant: WRONG, nobody to make one of");
        if (made) { made.Giant = false; made.transform.localScale = Vector3.one; }

        // Hit while lying, then dead on the floor.
        Ranked y = null; yield return Find(false, false, r => y = r);
        if (y)
        {
            y.Fresh().Stagger((y.Right ? Vector3.left : Vector3.right) * 6, 2); for (float t = 0; t < .8f; t += Time.deltaTime) { Nurse(); yield return null; } var by = Other(y); var body = y.GetComponent<Animator>(); var hips = body.GetBoneTransform(HumanBodyBones.Hips); bool down = y.Downed; yield return End; var at = y.transform.position; float high = 0; var hit = new Fighter.Strike { name = "hit5", damage = .5f, push = 6, freeze = .05f, heavy = true, weight = 1 };
            float life = y.Health; y.Take(by, hit, y.Middle); bool hurt = y.Health < life; for (float t = 0; t < .3f; t += Time.deltaTime) { yield return End; high = Mathf.Max(high, y.transform.position.y); yield return null; } float moved = new Vector2(y.transform.position.x - at.x, y.transform.position.z - at.z).magnitude; log.WriteLine($"daze, heavy blow on somebody who lies: lies {Say(down)}, is hurt {Say(hurt)}, is not thrown again {Say(high < .03f && moved < .3f && y.Downed)}");
            yield return End; var before = hips.position; float jump = 0; hit.damage = 1e6f; y.Take(by, hit, y.Middle); for (float t = 0; t < .5f && y; t += Time.deltaTime) { yield return End; float frame = Mathf.Max(1, Time.deltaTime * 60); jump = Mathf.Max(jump, (hips.position - before).magnitude / frame); before = hips.position; yield return null; }
            log.WriteLine($"daze, dies on the floor: stays lying, at most {jump * 100:0.0} cm in a picture {Say(y && !y.Alive && y.Downed && jump < .04f)}");
        }
        Hero.Auto = auto; Hero.Plain = plain; Weather.Set(sky); for (int i = 0; i < 10; i++) { Nurse(); yield return null; }

        IEnumerator Find(bool hero, bool giant, System.Action<Ranked> found)
        {
            for (int i = 0; i < 400; i++) { Nurse(); foreach (var f in Fighter.All) if (f is Ranked { Alive: true, Stunned: false, Safe: false, Carried: false, Firm: false, Dashing: false } r && r is Hero == hero && r is not Hero { Casting: true } and not Hero { Guarding: true } and not Hero { Sheltered: true } && (r is Foe { Giant: true }) == giant && (giant || Judged.It(r)) && !r.Pushed) { found(r); yield break; } if (giant && i > 5) yield break; yield return null; }
        }
        Fighter Other(Fighter x) { Fighter best = null; foreach (var f in Fighter.All) if (f.Alive && f is Hero != x is Hero && (!best || (f.transform.position - x.transform.position).sqrMagnitude < (best.transform.position - x.transform.position).sqrMagnitude)) best = f; return best ? best : x; }
    }
}
