#if UNITY_EDITOR || DEVELOPMENT_BUILD          // the checks do not go into the game
using System.Collections;
using System.IO;
using UnityEngine;
using Reaction = Fighter.Reaction;

/// <summary>Only for checks (Autopilot.Touch): every reaction of Design/REACTIONS.md, for a hero and an enemy, alone and together with a stun, with each of the two immunities; then the rules between them: which one replaces which, the breath after a stun, no stun without end, lying, a giant. Lines that begin with "reactions". About 60 s.</summary>
public static class ReactCheck
{
    static string Say(bool ok) => ok ? "ok" : "WRONG"; static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
    const float Held = 1.5f, Rest = 1;          // told once more on purpose: seconds of a stun, and after it without a new one
    const int Most = 900;          // pictures: no wait lasts longer, also when the time of the game stands
    struct Seen { public float way, high, stunned, lain, stop, free, health; public bool down, dizzy, struck; }          // metres along the wish, off the floor; seconds dizzy, until it lay, until it no longer flew, until it could act

    public static IEnumerator Run(StringWriter log)
    {
        bool auto = Hero.Auto, plain = Hero.Plain; int sky = Weather.Kind; Hero.Auto = false; Hero.Plain = true; Weather.Set(0); Ranked x = null; Seen s = default; var way = Vector3.right;
        bool shut = false;
        if (!Arena.Fighting) { Arena.Jump(3); for (int i = 0; !Arena.Fighting && i < Most; i++) { Nurse(); yield return null; } }
        for (int side = 0; side < 2; side++)
        {
            string who = side == 0 ? "hero" : "enemy";
            foreach (var what in new[] { Reaction.Push, Reaction.Pull, Reaction.Throw, Reaction.Launch, Reaction.Slam, Reaction.None }) for (int stun = what == Reaction.None ? 1 : 0; stun < 2; stun++)
            {
                float far = what switch { Reaction.Push or Reaction.Pull => .8f, Reaction.Throw => 1.7f, _ => 0 }; s.struck = true; for (int tries = 0; tries < 5 && s.struck; tries++) { yield return Find(side == 0); if (!x) continue; x.React(what, way * far, stun == 1); yield return Watch(stun == 1 ? 5 : 3); } if (!x || s.struck) { log.WriteLine($"reactions, {who}, {what}: nobody free, not judged"); continue; }
                bool lies = what is Reaction.Throw or Reaction.Slam, good = s.down == lies && (far == 0 ? Mathf.Abs(s.way) < .25f : s.way > far * .6f && s.way < far * 1.35f) && (what == Reaction.Launch ? s.high is > .25f and < .6f : s.high < .30f) && s.dizzy == (stun == 1); if (what == Reaction.Slam) good &= s.lain < (stun == 1 ? .31f : .26f);          // a stun holds the body .1 s first, a Slam alone .06 s
                if (stun == 1) good &= s.stunned - s.stop is > Held - .08f and < Held + .08f;
                log.WriteLine($"reactions, {who}, {(what == Reaction.None ? "Stun" : what + (stun == 1 ? " and Stun" : ""))}: {s.way:0.00} m of {far:0.0}, up to {s.high:0.00} m high, {(s.down ? $"lies after {s.lain:0.00} s" : "stays on the feet")}{(stun == 1 ? $", stunned {s.stunned - s.stop:0.00} s from coming to rest" : "")}, acts again after {s.free:0.00} s {Say(good && s.free > 0)}");
            }
            // The owner's example: knocked away and stunned, once immune to the stun, once to the Move, once to both.
            for (int k = 0; k < 3; k++)
            {
                bool move = k > 0, clear = k != 1; s.struck = true; for (int tries = 0; tries < 5 && s.struck; tries++) { yield return Find(side == 0); if (!x) continue; x.Resist(move, clear, 4); x.React(Reaction.Throw, way * 1.7f, true); yield return Watch(4); x.Resist(true, true, 0); } if (!x || s.struck) continue;
                log.WriteLine($"reactions, {who}, Throw and Stun, immune to {(k == 0 ? "Stun" : k == 1 ? "Move" : "both")}: {(s.down ? "thrown" : "not thrown")}, {(s.dizzy ? "stunned" : "not stunned")}, {s.way:0.00} m {Say(s.down == !move && s.dizzy == !clear && (move ? Mathf.Abs(s.way) < (clear ? .7f : .25f) : s.way > 1))}");
            }
            // No stun without end: a second one in the middle of the first changes nothing, one right after it neither, one after the breath counts.
            yield return Find(side == 0); if (x)
            {
                x.React(Reaction.None, default, true); yield return Pass(.7f); float left = x.StunLeft; x.React(Reaction.None, default, true); bool same = x.StunLeft <= left + .001f; for (int i = 0; x && x.Dizzy && i < Most; i++) { Nurse(); Room(); yield return null; } if (x && x.Dizzy) log.WriteLine($"reactions, {who}, one stun after another: still dizzy after {Most} pictures WRONG");
                yield return Pass(.3f); x.React(Reaction.None, default, true); bool calm = !x.Dizzy; yield return Pass(Rest - .15f); for (int i = 0; x && i < 90 && (x.Dashing || x.Safe); i++) { Nurse(); Room(); yield return null; } string state = $"breathes {x.Breathes}, safe {x.Safe}, dashes {x.Dashing}, lies {x.Downed}, alive {x.Alive}"; x.React(Reaction.None, default, true); bool again = x.Dizzy; if (!again) log.WriteLine($"reactions, {who}, one stun after another: {state}"); log.WriteLine($"reactions, {who}, one stun after another: not longer {Say(same)}, none 0.3 s after it {Say(calm)}, again after {Rest + .15f:0.00} s {Say(again)}"); yield return Pass(1.7f);
            }
            // The stronger Move wins, whoever lies is not moved.
            yield return Find(side == 0); if (x)
            {
                var from = Flat(x.transform.position); x.React(Reaction.Throw, way * 1.7f); yield return Pass(.1f); bool weaker = x.React(Reaction.Push, -way * .8f), up = x.React(Reaction.Launch, default); bool slam = x.React(Reaction.Slam, default); float waited = 0; for (int i = 0; waited < 1 && !x.Downed && i < Most; i++) { Nurse(); yield return null; waited += Time.deltaTime; }
                bool lay = x.Downed; var at = Flat(x.transform.position); bool moved = x.React(Reaction.Throw, way * 1.7f), dazed = x.React(Reaction.Throw, way * 1.7f, true) && x.Dizzy; yield return Pass(.25f); log.WriteLine($"reactions, {who}, in the flight of a Throw: no Push {Say(!weaker)}, no Launch {Say(!up)}, a Slam {Say(slam && lay)}; lying: not moved {Say(!moved && (Flat(x.transform.position) - at).magnitude < .1f)}, but stunned {Say(dazed)}"); yield return Pass(2.6f);
            }
        }
        // Not every round has a giant: one is made of a usual enemy, as Arena.Send does.
        yield return Find(false); if (x is Foe giant)
        {
            giant.Giant = true; giant.transform.localScale = Vector3.one * 1.45f; yield return Pass(.1f); giant.React(Reaction.Throw, way * 1.7f, true); yield return Watch(3); log.WriteLine($"reactions, giant, Throw and Stun: only pushed {s.way:0.00} m {Say(!s.down && s.way is > .2f and < .9f)}, stunned {Say(s.dizzy)}");
            yield return Pass(1.2f); giant.React(Reaction.Slam, default); yield return Watch(2); log.WriteLine($"reactions, giant, Slam: stays on the feet {Say(!s.down)}"); giant.Giant = false; giant.transform.localScale = Vector3.one;
        }
        // The slam of Dragon Flame: an ultimate goes through the breath, but not through an immunity, and whoever lies is not moved.
        string[] slams = { "free", "just after a stun", "immune to Move", "immune to Stun", "immune to both", "standing firm", "lying" };
        for (int k = 0; k < slams.Length; k++)
        {
            yield return Find(false); if (!x) { log.WriteLine($"reactions, slam of Dragon Flame, {slams[k]}: nobody free, not judged"); continue; }
            if (k == 1) { x.React(Reaction.None, default, true); for (int i = 0; x && x.Dizzy && i < Most; i++) { Nurse(); Room(); yield return null; } yield return Pass(.1f); }
            if (k is 2 or 4) x.Resist(true, false, 4); if (k is 3 or 4) x.Resist(false, true, 4); if (k == 5) x.Stand(4);
            if (k == 6) { x.React(Reaction.Slam, default); for (int i = 0; x && !x.Downed && i < Most; i++) { Nurse(); Room(); yield return null; } }
            if (!x) continue; bool stays = k is 2 or 4 or 5 or 6, deaf = k is 3 or 4; var from = Flat(x.transform.position); x.Toss(from + way * 2, Held); bool dizzy = x.Dizzy, flung = x.Tossed; yield return Pass(.7f); if (!x) continue;
            float gone = Vector3.Dot(Flat(x.transform.position) - from, way); log.WriteLine($"reactions, slam of Dragon Flame, {slams[k]}: {gone:0.00} m, {(dizzy ? "stunned" : "not stunned")} {Say(dizzy == !deaf && flung == !stays && (!stays ? gone > 1.5f : !dizzy || Mathf.Abs(gone) < .25f))}");          // who is not stunned walks on by itself
            x.Resist(true, true, 0); x.Stand(0); yield return Pass(2.6f);
        }
        // Lin's Fire Dome: every crowd control against her, then a blow by hand and a shot against the dome (owner, 28 December 2026).
        string[] tried = { "Push", "Pull", "Throw", "Launch", "Slam", "Stun", "a Throw of an ultimate", "a stun with a push", "a mini stun", "a nudge", "the slam of Dragon Flame", "a light blow nobody parries", "a heavy blow nobody parries" }; string bad = ""; int held = 0;
        for (int k = 0; k <= tried.Length + 1; k++)
        {
            yield return Find(true); if (x is not Hero { job: Job.Warrior } lin) { for (int i = 0; i < 6 && x is not Hero { job: Job.Warrior }; i++) yield return Find(true); lin = x as Hero; }
            Foe foe = null; for (int i = 0; i < 300 && !foe; i++) { foreach (var f in Fighter.All) if (f is Foe { Alive: true, Safe: false, Giant: false, Stunned: false, Downed: false } e && Judged.It(e)) foe = e; if (!foe) { Nurse(); yield return null; } }          // all may lie or be dazed from the case before
            if (!lin || lin.job != Job.Warrior || !foe) { bad += $" {k} nobody free"; continue; }
            Nurse(); lin.Rear(foe); yield return null; if (!lin.Guarding) { bad += $" {k} no dome"; continue; } var from = Flat(lin.transform.position); foe.Fresh();
            if (k < tried.Length)
            {
                switch (k)
                {
                    case < 5: lin.React((Reaction)(k + 1), way * 1.7f, k > 2); break; case 5: lin.React(Reaction.None, default, true); break; case 6: lin.React(Reaction.Throw, way * 1.7f, true, true); break; case 7: lin.Stagger(way * 6, Held); break; case 8: lin.Startle(way * 6); break; case 9: lin.Nudge(way * 6); break; case 10: lin.Toss(from + way * 2, Held); break;
                    default: lin.Take(foe, new Fighter.Strike { damage = 2, force = 99, push = 6, freeze = .05f, heavy = k == 12 }, lin.transform.position + Vector3.up * .7f); break;
                }
                bool stopped = lin.Dizzy || lin.Stunned || lin.Tossed || lin.Downed; float gone = 0; for (float t = 0; t < .4f && lin.Guarding; t += Time.deltaTime) { Nurse(); Room(); yield return null; stopped |= lin.Dizzy || lin.Stunned || lin.Downed; gone = Mathf.Max(gone, (Flat(lin.transform.position) - from).magnitude, lin.transform.position.y); }
                if (stopped || gone > .03f) bad += $" {tried[k]} ({(stopped ? "stopped, " : "")}{gone:0.00} m)"; else held++;
            }
            else
            {
                bool shot = k > tried.Length; foe.Put(from + way * 1.25f); var at = Flat(foe.transform.position); float life = foe.Health; bool dizzy = false, lay = false; float gone = 0; lin.Hurt(foe, new Fighter.Strike { damage = 1, push = 1, shot = shot }, lin.transform.position + Vector3.up * .7f);
                bool stopped = foe.Stunned; for (float t = 0; t < .35f && foe; t += Time.deltaTime) { Nurse(); yield return null; dizzy |= foe.Dizzy; lay |= foe.Downed; gone = Mathf.Max(gone, Vector3.Dot(Flat(foe.transform.position) - at, way)); }
                log.WriteLine($"reactions, Fire Dome of Lin, {(shot ? "who shoots at it is left alone" : "who strikes it by hand is pushed back")}: {gone:0.00} m, {(dizzy ? "stunned" : "not stunned")} {Say(!dizzy && !lay && (shot ? !stopped : gone is > .4f and < 1.2f))}");
            }
            for (int i = 0; lin && lin.Guarding && i < Most; i++) { Nurse(); Room(); yield return null; } yield return Pass(.3f);
        }
        log.WriteLine($"reactions, Fire Dome of Lin, immune to every crowd control: {held} of {tried.Length} {Say(held == tried.Length)}{bad}");
        Hero.Auto = auto; Hero.Plain = plain; Weather.Set(sky);

        void Nurse() { Close(); foreach (var f in Fighter.All) f.Leave(1); }
        // The check opens no page. An open one stops the time of the game, and what waits here would wait for ever.
        void Close()
        {
            if (Hud.Page is "" or "end" && !Fx.Paused) return;
            if (!shut) log.WriteLine($"reactions: page \"{Hud.Page}\" opened in the middle of the check, which opens none (a touch on the Game window, or a fault of the game); closed, goes on WRONG");
            shut = true; Hud.Open(""); Fx.Paused = false;
        }
        // Nobody else comes near the one that is watched.
        void Room() { foreach (var f in Fighter.All) if (f != x && f is Ranked { Alive: true } r && Flat(r.transform.position - x.transform.position).magnitude < 3.5f) r.Put(new Vector3(x.transform.position.x + (x.transform.position.x > 0 ? -7 : 7), 0, r.transform.position.z)); }
        IEnumerator Pass(float seconds) { float t = 0; for (int i = 0; t < seconds && x && i < Most; i++) { Nurse(); Room(); yield return null; t += Time.deltaTime; } }
        bool Free(Ranked r, bool hero) => r && r is { Alive: true, Stunned: false, Safe: false, Carried: false, Firm: false, Dashing: false, Breathes: false, Downed: false } && r is Hero == hero && r is not Hero { Casting: true } and not Hero { Sheltered: true } and not Foe { Giant: true };
        IEnumerator Find(bool hero)
        {
            // Within the pictures in which it comes to its place it may begin a dash or a guard of its own: wait until that is over, and if it does not end, take another one.
            Ranked busy = null; for (int tries = 0; tries < 12; tries++)
            {
                x = null; for (int i = 0; i < 600 && !x; i++) { Nurse(); foreach (var f in Fighter.All) if (f is Ranked r && Judged.It(r) && (r != busy || i > 120) && Free(r, hero)) { x = r; break; } if (!x) yield return null; }
                if (!x) yield break; x.Put(new Vector3(Mathf.Clamp(x.transform.position.x, -3, 3), 0, .3f)); x.Resist(true, true, 0); for (int i = 0; x && (i < 20 || i < 90 && !Free(x, hero)); i++) { Nurse(); Room(); yield return null; } if (!x) continue; way = x.transform.position.x > 0 ? Vector3.left : Vector3.right; if (Free(x, hero)) yield break; busy = x;
            }
            x = null;
        }
        IEnumerator Watch(float most)
        {
            s = default; var from = Flat(x.transform.position); float t = 0; bool ended = false; s.lain = -1; var landed = Fighter.Landed; Fighter.Landed = (of, by, blow) => { landed?.Invoke(of, by, blow); if (of == x) s.struck = true; };          // somebody else came in between
            for (int i = 0; t < most && x && x.Alive && !ended && i < Most; i++)
            {
                Nurse(); Room(); yield return null; t += Time.deltaTime; if (x.Stunned || t < .1f) s.way = Vector3.Dot(Flat(x.transform.position) - from, way); s.high = Mathf.Max(s.high, x.transform.position.y, x.Aloft); s.dizzy |= x.Dizzy; if (x.Downed && !s.down) { s.down = true; s.lain = t; s.stop = t; } if (x.transform.position.y > .005f) s.stop = t; if (x.Dizzy) s.stunned = t;
                if (!x.Stunned && t > .1f) { ended = true; s.free = t; }
            }
            Fighter.Landed = landed;
        }
    }
}
#endif
