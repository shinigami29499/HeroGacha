using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Only for checks: the row along the lower edge of the fight. The signs show what is on a hero and go with it; a finger that stays on a sign or a square opens its explanation inside the glass and uses nothing; a short touch still uses the skill.</summary>
public static class RowCheck
{
    static string Say(bool good) => good ? "ok" : "WRONG";

    public static IEnumerator Run(StringWriter log, Func<string, IEnumerator> shot)
    {
        bool plain = Hero.Plain, auto = Hero.Auto; Hero.Plain = true; Hero.Auto = false; var finger = new PointerEventData(EventSystem.current) { pointerId = 7 }; var hits = new List<RaycastResult>(); GameObject on = null;
        bool Down(string place) { finger.position = Hud.Where(place); hits.Clear(); EventSystem.current.RaycastAll(finger, hits); on = hits.Count == 0 ? null : ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, finger, ExecuteEvents.pointerDownHandler); return on && on.GetComponent<Tap>(); }
        void Up() { if (on) ExecuteEvents.Execute(on, finger, ExecuteEvents.pointerUpHandler); on = null; }
        IEnumerator Wait(float seconds) { float t = 0; while (t < seconds) { t += Mathf.Min(Time.unscaledDeltaTime, .05f); yield return null; } }
        void Nurse() { foreach (var h in Hero.Team) if (h.Alive) h.Leave(1); }

        var who = Hero.Team.Find(h => h.Alive && !h.Casting && !h.Guarding); if (!who) { log.WriteLine("row: nobody to try it on WRONG"); Hero.Plain = plain; Hero.Auto = auto; yield break; } int i = Hero.Team.IndexOf(who);
        // The signs come from the same list as the rules, so both must name the same.
        who.Poison(who, 6, .1f); who.Stagger(Vector3.zero, 1.5f); Nurse(); yield return null; yield return null; int wrong = 0, seen = 0; var list = new Fighter.State[Fighter.MostStates];
        for (int f = 0; f < 90; f++) { Nurse(); yield return null; foreach (var h in Hero.Team) { if (!h) continue; int n = h.States(list); foreach (int id in Hud.Shows(h)) { seen++; bool has = id == Hud.EmberMark && h.Ember > 0; for (int k = 0; k < n; k++) has |= (int)list[k].what == id; if (!has) wrong++; } } if (f == 20) yield return shot("row"); }
        log.WriteLine($"row: {seen} signs seen in 90 pictures, without a reason {wrong} {Say(wrong <= 6 && seen > 0)}");          // a hero can move on after the row was drawn in the same picture, so a few are no fault
        who.Poison(who, 6, .1f); yield return null; yield return null; bool shows = Hud.Shows(who).Contains((int)Fighter.Mark.Poison); bool hit = Down("signs" + i); yield return Wait(Hint.Hold + .3f); var told = Hud.Tells; yield return shot("row-hold"); Up(); yield return Wait(.3f); log.WriteLine($"row, poison: sign {Say(shows)}, finger stays on the signs: \"{told.name}\" {Say(hit && told.name != "" && told.inside)}, closed again {Say(Hud.Tells.name == "")}");
        // The squares.
        foreach (string place in new[] { "skill" + i, "great" + i })
        {
            Nurse(); who.Fill(); yield return null; int calls = Hero.Calls; hit = Down(place); yield return Wait(Hint.Hold + .3f); told = Hud.Tells; Up(); yield return Wait(.3f); string name = (place[0] == 's' ? who.Kit.Active : who.Kit.Ultimate).name;
            log.WriteLine($"row, finger stays on {place}: \"{told.name}\" {Say(hit && told.name == name && told.inside)}, ultimate not used {Say(Hero.Calls == calls)}");
        }
        var hurt = Hero.Calls; float t = 0; while ((who.Casting || who.Stunned) && t < 6) { t += Time.deltaTime; Nurse(); yield return null; }
        Nurse(); who.Fill(); yield return null; hit = Down("great" + i); yield return null; Up(); for (t = 0; t < 3 && Hero.Calls == hurt; t += Time.deltaTime) { Nurse(); yield return null; } log.WriteLine($"row, short touch on great{i}: used {Say(hit && Hero.Calls == hurt + 1)}");
        Hero.Plain = plain; Hero.Auto = auto;
    }
}
