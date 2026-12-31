using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using static Verdict;

/// <summary>Only for checks: the row along the lower edge of the fight. The signs show what is on a hero and go with it; a finger that stays on a sign or a square opens its explanation inside the glass and uses nothing; a short touch still uses the skill.</summary>
public static class RowCheck
{
    public static IEnumerator Run(StringWriter log, Func<string, IEnumerator> shot)
    {
        bool plain = Hero.Plain, auto = Hero.Auto; Hero.Plain = true; Hero.Auto = false; var finger = new PointerEventData(EventSystem.current) { pointerId = 7 }; var hits = new List<RaycastResult>(); GameObject on = null;
        bool Down(string place) { finger.position = Hud.Where(place); hits.Clear(); EventSystem.current.RaycastAll(finger, hits); on = hits.Count == 0 ? null : ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, finger, ExecuteEvents.pointerDownHandler); return on && on.GetComponent<Tap>(); }
        void Up() { if (on) ExecuteEvents.Execute(on, finger, ExecuteEvents.pointerUpHandler); on = null; }
        IEnumerator Wait(float seconds) { float t = 0; while (t < seconds) { t += Mathf.Min(Time.unscaledDeltaTime, .05f); yield return null; } }
        void Nurse() { foreach (var h in Hero.Team) if (h.Alive) h.Leave(1); }

        var who = Hero.Team.Find(h => h.Alive && !h.Casting && !h.Guarding && h.Kit.Cools); if (!who) { log.WriteLine("row: nobody to try it on WRONG"); Hero.Plain = plain; Hero.Auto = auto; yield break; } int i = Hud.RowOf_(who);
        // The signs come from the same list as the rules, so both must name the same.
        who.Ignite(who, 6, .1f); who.Fresh().Stagger(Vector3.zero, 1.5f); Nurse(); yield return null; yield return null; int wrong = 0, seen = 0; var list = new Fighter.State[Fighter.MostStates];
        for (int f = 0; f < 90; f++) { Nurse(); yield return null; foreach (var h in Hero.Team) { if (!h) continue; int n = h.States(list); foreach (int id in Hud.Shows(h)) { seen++; bool has = false; for (int k = 0; k < n; k++) has |= (int)list[k].what == id; if (!has) wrong++; } } if (f == 20) yield return shot("row"); }
        log.WriteLine($"row: {seen} signs seen in 90 pictures, without a reason {wrong} {Say(wrong <= 6 && seen > 0)}");          // a hero can move on after the row was drawn in the same picture, so a few are no fault
        who.Ignite(who, 6, .1f); yield return null; yield return null; bool shows = Hud.Shows(who).Contains((int)Fighter.Mark.Burn); bool hit = Down("signs" + i); yield return Wait(Hint.Hold + .3f); var told = Hud.Tells; yield return shot("row-hold"); Up(); yield return Wait(.3f); log.WriteLine($"row, burn: sign {Say(shows)}, finger stays on the signs: \"{told.name}\" {Say(hit && told.name != "" && told.inside)}, closed again {Say(Hud.Tells.name == "")}");
        // The squares. While heroes are Plain nobody uses an ultimate at all, so it has to be off here, or "not used" would always be right and "used" never. Auto stays off: only a touch can call one.
        Hero.Plain = false; who.Ignite(who, 0, 0); bool Free() => who.Alive && !who.Casting && !who.Stunned && !who.Guarding && !who.Safe && who.Can(who.Kit.Ultimate);
        IEnumerator Calm() { for (float s = 0; s < 8 && !Free(); s += Time.deltaTime) { Nurse(); yield return null; } }          // a stun runs out by itself
        IEnumerator Called(int before, float seconds) { for (float s = 0; s < seconds && Hero.Calls == before; s += Time.deltaTime) { Nurse(); yield return null; } }
        // Whoever was asked for an ultimate before, by an earlier check, kept it back while Plain and does it now. That one is not from this finger, so it may pass first.
        for (float s = 0, quiet = 0; s < 8 && quiet < 1; s += Time.deltaTime) { int was = Hero.Calls; Nurse(); yield return null; quiet = Hero.Calls == was && !Hero.Team.Exists(h => h.Alive && h.Casting) ? quiet + Time.deltaTime : 0; }
        foreach (string place in new[] { "skill" + i, "great" + i })
        {
            yield return Calm(); Nurse(); who.Fill(); yield return null; int calls = Hero.Calls; hit = Down(place); yield return Wait(Hint.Hold + .3f); told = Hud.Tells; Up(); yield return Wait(.3f); yield return Calm(); yield return Called(calls, .5f); string name = (place[0] == 's' ? who.Kit.Active : who.Kit.Ultimate).name;
            log.WriteLine($"row, finger stays on {place}: \"{told.name}\" {Say(hit && told.name == name && told.inside)}, ultimate not used {(Hero.Calls == calls ? "ok" : $"WRONG, by {(Hero.Caller ? Hero.Caller.name : "nobody")}, held by {who.name}")}");
        }
        yield return Calm(); Nurse(); who.Fill(); yield return null; bool free = Free(); int had = Hero.Calls; hit = Down("great" + i); yield return null; Up(); yield return Called(had, 4); bool used = Hero.Calls == had + 1 && Hero.Caller == who;
        log.WriteLine($"row, short touch on great{i}: used {Say(hit && used)}{(hit && used ? "" : $" (square hit {hit}, free before {free}, now alive {who.Alive}, stunned {who.Stunned}, guarding {who.Guarding}, casting {who.Casting}, mana {who.Power:0.00}, calls {Hero.Calls - had})")}");
        // The ultimate sent by hand: drawn out onto the field the ground shows a place, back on the cards it is called off, lifted over the field it goes there.
        if (Hero.Team.Find(h => h.Alive && h.Kit.Cools && h.Aims == Hero.Aiming.Place) is { } thrower)
        {
            who = thrower; int n = Hud.RowOf_(who); var cam = Camera.main; Vector2 Over(float x) => (Vector2)cam.WorldToScreenPoint(who.transform.position + Vector3.right * x) - Vector2.up * Screen.height * .07f;
            yield return Calm(); Nurse(); who.Fill(); yield return null; had = Hero.Calls; hit = Down("great" + n); yield return null; finger.position = Over(2); yield return Wait(.3f); var shown = Aim.Now; yield return shot("row-aim"); finger.position = Hud.Where("skill" + n); yield return null; yield return null; bool goes = !Aim.Now.there; Up(); yield return Called(had, 1);
            log.WriteLine($"row, ultimate aimed by {who.name}: place shown {Say(hit && shown.there)}, back on the cards it goes {Say(goes)} and nothing is used {Say(Hero.Calls == had)}");
            yield return Calm(); Nurse(); who.Fill(); yield return null; had = Hero.Calls; hit = Down("great" + n); yield return null; finger.position = Over(who.transform.position.x > 0 ? -3 : 3); yield return Wait(.4f); Nurse(); yield return null; shown = Aim.Now; int own = Areas.Newest(Areas.Kind.Attack, Areas.Add.Dragons), blow = own; Up(); yield return Called(had, 4); for (float s = 0; s < 3 && (blow == 0 || blow == own); s += Time.deltaTime) { yield return null; blow = Areas.Newest(Areas.Kind.Attack, Areas.Add.Dragons); }
            float far = blow == 0 || blow == own ? 99 : (Areas.Where(blow).at - shown.at).magnitude; log.WriteLine($"row, ultimate sent by hand: used {Say(hit && Hero.Calls == had + 1 && Hero.Caller == who)}, {far:0.0} m from the place that was shown {Say(shown.there && far < 1.2f)}");
        }
        else log.WriteLine("row, ultimate sent by hand: not judged, nobody in the team can choose a place");
        // The two sisters: each has a block of her own, side by side. As sisters each has one ultimate, a true form has a skill and an ultimate, whoever is down has nothing to call. Every one explains itself, and a short touch calls exactly that one.
        // The saved team of the checks has no Evamor: for her part a mixed team with her in it, the normal team again after it.
        var mix = Arena.Mix; bool brought = !Hero.Team.Exists(h => h.half == Hero.Half.Eva);
        if (brought) { Arena.Mix = new[] { Job.Supporter, Job.Warrior, Job.Warrior, Job.Warrior, Job.Healer }; Arena.Mixed = true; Arena.Restart(); for (int f = 0; f < 6; f++) yield return null; for (float s = 0; s < 10 && !Arena.Fighting; s += Time.unscaledDeltaTime) yield return null; yield return Wait(1); }
        if (Hero.Team.Find(h => h.half == Hero.Half.Eva) is { Twin: not null } eva)
        {
            var mor = eva.Twin; log.WriteLine($"row, the sisters: blocks {Hud.RowOf_(eva)} and {Hud.RowOf_(mor)} of {Hero.Team.Count} {Say(Hud.RowOf_(eva) >= 0 && Hud.RowOf_(mor) == Hud.RowOf_(eva) + 1)}");
            foreach (var (down, what) in new[] { ((Hero)null, "both sisters"), (eva, "the wolf"), (mor, "the angel") })
            {
                foreach (var h in new[] { eva, mor }) if (!h.Alive) h.Rise(1, false); for (float s = 0; s < 6 && !eva.Joined; s += Time.deltaTime) { Nurse(); yield return null; } for (float s = 0; s < 6 && down && down.Alive; s += Time.deltaTime) { if (!down.Safe) down.Take(down, new Fighter.Strike { damage = 9999, freeze = .05f, push = 1, heavy = true }, down.transform.position + Vector3.up * .6f); yield return null; } yield return Wait(1); if (down) yield return shot("row-" + (down == eva ? "wolf" : "angel")); else yield return shot("row-sisters");
                var calls = new List<(string place, Hero caller, int which)>(); foreach (var h in new[] { eva, mor }) for (int k = 0; k < 2; k++) { int n = Hud.RowOf_(h); var (caller, which) = Hud.Calls_(n, k == 1); if (h.Alive && caller && which >= Hero.CallOwn) calls.Add(((k == 0 ? "skill" : "great") + n, caller, which)); }
                log.WriteLine($"row, the sisters, {what}: {calls.Count} to call {Say(calls.Count == 2 && (down ? calls.TrueForAll(c => c.caller == down.Twin) : calls.TrueForAll(c => c.which == Hero.CallGreat)))}");
                foreach (var (place, caller, which) in calls)
                {
                    bool Can() => caller.Alive && !caller.Casting && !caller.Stunned && !(caller.Twin.Alive && caller.Twin.Casting); Foe Near() { foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) return x; return null; }
                    for (float s = 0; s < 10 && !(Can() && Near()); s += Time.deltaTime) { Nurse(); yield return null; } caller.Fill(); caller.Refresh(); Near()?.Bleed(caller, 3); yield return null; hit = Down(place); yield return Wait(Hint.Hold + .3f); told = Hud.Tells; Up(); yield return Wait(.3f); string name = caller.GreatOf(which).name; bool reads = hit && told.name == name && told.inside;
                    for (float s = 0; s < 6 && !Can(); s += Time.deltaTime) { Nurse(); yield return null; } caller.Fill(); caller.Refresh(); Near()?.Bleed(caller, 3); yield return null; had = Hero.Calls; hit = Down(place); yield return null; Up(); if (which == Hero.CallGreat) yield return Called(had, 4); else for (float s = 0; s < 4 && caller.Wait <= 0; s += Time.deltaTime) yield return null; log.WriteLine($"row, Evamor, {what}, {place}: \"{told.name}\" {Say(reads)}, short touch calls it {Say(hit && (which == Hero.CallGreat ? Hero.Calls > had && Hero.Caller == caller : caller.Wait > 0))}");
                }
            }
            foreach (var h in new[] { eva, mor }) if (!h.Alive) h.Rise(1, false);
        }
        else log.WriteLine("row, Evamor: not judged, she is not in the team");
        if (brought) { Arena.Mix = mix; Arena.Mixed = false; Arena.Restart(); for (int f = 0; f < 6; f++) yield return null; for (float s = 0; s < 10 && !Arena.Fighting; s += Time.unscaledDeltaTime) yield return null; }
        // The strength of the dome: both bars there while it stands, the same share, gone after it; a finger on it explains it.
        // A warrior is made free for it: nobody starts another ultimate, no lightning, one who is down gets up, and the enemies are kept away from her until the ultimate just tried and every stun are over.
        Hero lin = null; Foe by = null; Hero.Plain = true; int sky = Weather.Kind; Weather.Set(0);
        for (float s = 0; s < 20 && !(lin && by); s += Time.deltaTime)
        {
            if (!Hero.Team.Exists(h => h.Alive && h.job == Job.Warrior) && Hero.Team.Find(h => h.job == Job.Warrior) is { } down) down.Rise(1, false); Nurse(); by = null;
            foreach (var h in Hero.Team) if (h.Alive && !h.Casting && h.job == Job.Warrior) { Apart(h); break; }
            foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) by = x;
            lin = Hero.Team.Find(h => h.Alive && h.job == Job.Warrior && !h.Casting && !h.Stunned && !h.Safe && !h.Guarding && !h.Carried && !h.Sheltered && Hud.Walls(h).block < 0); if (!(lin && by)) yield return null;
        }
        Hero.Plain = false;
        void Apart(Hero h) { var mid = h.transform.position; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x && x.transform.position - mid is var d && Mathf.Abs(d.x) < 3.5f) x.Put(new Vector3(mid.x + (d.x < 0 && mid.x > -5 || mid.x > 5 ? -4 : 4), 0, x.transform.position.z)); }
        if (lin && by)
        {
            int n = Hud.RowOf_(lin); var before = Hud.Walls(lin); lin.Rear(by); yield return null; yield return null; float full = Hud.Walls(lin).block; lin.Absorb(lin.BarrierFull * .4f / lin.Open); yield return null; yield return null; var w = Hud.Walls(lin); float real = 1 - lin.BarrierSpent;
            hit = Down("barrier" + n); yield return Wait(Hint.Hold + .15f); told = Hud.Tells; yield return shot("row-barrier"); Up(); for (float s = 0; s < 4 && (lin.Guarding || Hud.Walls(lin).block >= 0); s += Time.deltaTime) { Nurse(); yield return null; }
            log.WriteLine($"row, barrier of {lin.name}: none before {Say(!(before.block >= 0))}, full {full:0.00}, after a blow {w.block:0.00} and over the head {w.head:0.00} of {real:0.00} {Say(Mathf.Abs(w.block - real) < .02f && (w.head < 0 || Mathf.Abs(w.head - real) < .02f))}, finger on it: \"{told.name}\" {Say(hit && told.name != "" && told.inside)}, gone after it {Say(Hud.Walls(lin) is { block: < 0, head: < 0 })}");
        }
        else { string all = ""; foreach (var h in Hero.Team) if (h.job == Job.Warrior) all += $" {h.name}: alive {h.Alive}, casting {h.Casting}, stunned {h.Stunned}, safe {h.Safe}, guarding {h.Guarding}, carried {h.Carried};"; log.WriteLine($"row, barrier: not judged WRONG, for 20 s {(by ? "no warrior was free" : "no enemy was there")}.{all}"); }
        Weather.Set(sky); Hero.Plain = plain; Hero.Auto = auto;
    }
}
