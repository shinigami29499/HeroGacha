using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Only for checks (Autopilot, "touch"): the page of the hero and its explanations. Every text of every class fits and knows its marks; every marked word opens its explanation under a finger that stays, not under a short tap; the panel lies inside the glass and beside the word; it closes. Begins and ends in the pause menu. About 20 s.</summary>
public static class BookCheck
{
    static string Say(bool ok) => ok ? "ok" : "WRONG";

    // Celeste's texts, as long as her page (Design/celeste/CELESTE.md) will need them. Not in the game: they only prove that there is room.
    static readonly (string name, float width, float size, float room, string text)[] later =
    {
        ("Sanctuary", 284, 24, 358, "A holy barrier around herself and the ally in most danger, for [n:3 s].\n[on:When it opens:] [knock:knocks away] every enemy close to them.\n[dim:Also in close combat.]"),
        ("Return to Light", 334, 25, 342, "[revive:Revives] a fallen ally with [n:50%] health. A beam of light carries them up and back into the fight.\n[on:If nobody is down:] [heal:heals] the weakest ally by [n:50%].\nThen [resist:resistance] and healing for some seconds."),
        ("Third Light", 286, 22, 168, "[on:Every third attack:] a small holy light [heal:heals] the ally with the least health."),
        ("Unbroken Vow", 286, 22, 168, "[on:At 66% and 33% health:] the hit stops there. She [safe:cannot be hurt] for a moment, enemies near her are [stun:stunned].\n[dim:Each once in 45 s.]"),
        ("Gentle Flame", 286, 22, 141, "[heal:Heals] herself by [n:@mend%] of full health every second."),
    };

    /// <param name="touch">Touches a button by its name.</param>
    /// <param name="shot">Saves a picture under this name.</param>
    public static IEnumerator Run(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        log.WriteLine($"gallery, {touch("heroes")}"); yield return null; yield return null; var who = Hud.Heroes; var hung = Hud.Larges("heroes"); log.WriteLine($"gallery: {who.Count} heroes, large pictures {hung.drawn} of {hung.all} {Say(hung.all == hung.drawn && (who.Count > 8 || hung.all == who.Count))}"); yield return shot("gallery");
        // Each hero out of the gallery, then once around with the arrow.
        foreach (var job in who) { string s = touch("hero" + job); yield return null; yield return null; var p = Hud.Larges(); bool good = Hud.Page == "hero" && Hud.Shown == job && p.all == p.drawn; yield return shot("hero-" + job); string t = touch("back"); yield return null; log.WriteLine($"gallery, {s}, pictures {p.drawn} of {p.all}, {t} to {Hud.Page} {Say(good && Hud.Page == "heroes")}"); }
        touch("hero" + who[0]); yield return null; string round = ""; for (int i = 0; i < who.Count; i++) { round += " " + touch("next"); yield return null; round += " " + Hud.Shown; } log.WriteLine($"next hero:{round} {Say(Hud.Shown == who[0])}"); if (who.Count > 1) { touch("before"); yield return null; log.WriteLine($"hero before: {Hud.Shown} {Say(Hud.Shown == who[^1])}"); }
        // Texts: every class once.
        foreach (Job job in Enum.GetValues(typeof(Job)))
        {
            Hud.Turn(job); yield return null; int bad = 0; float least = 99; foreach (var f in Hud.Fits) { least = Mathf.Min(least, f.size); if (f.ok) continue; bad++; log.WriteLine($"page {job}, {f.name}: size {f.size:0}, needs {f.high:0} of {f.room:0}, unknown marks: {(f.wrong == "" ? "none" : f.wrong)} WRONG"); }
            log.WriteLine($"page {job}: {Hud.Fits.Count} texts, smallest {least:0}, unfit {bad} {Say(bad == 0 && Hud.Fits.Count == (Kit.Of(job).Own == null ? 4 : 5))}"); if (job == Job.Healer) yield return shot("page-healer");
        }
        foreach (var (name, width, size, room, text) in later) { float s = size; var p = Hud.Try(text, width, s); while ((p.high > room || p.torn) && s > Hud.Smallest) p = Hud.Try(text, width, --s); log.WriteLine($"page, later text {name}: size {s:0}, needs {p.high:0} of {room:0}, unknown marks {p.wrong.Count} {Say(p.high <= room && !p.torn && p.wrong.Count == 0)}"); }
        foreach (var e in Glossary.All) { var p = Hud.Try(e.text, 418, 23); if (p.wrong.Count > 0) log.WriteLine($"explanation {e.id}: unknown {string.Join(" ", p.wrong)} WRONG"); }

        Hud.Turn(Job.Warrior); yield return null; yield return null; var pane = Hud.Held; var finger = new PointerEventData(EventSystem.current) { pointerId = 1 }; var hits = new List<RaycastResult>(); GameObject on = null;
        void Down(Vector2 at) { finger.position = Hud.OnGlass(at); hits.Clear(); EventSystem.current.RaycastAll(finger, hits); on = hits.Count == 0 ? null : ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, finger, ExecuteEvents.pointerDownHandler); }
        void Move(Vector2 at) { finger.position = Hud.OnGlass(at); if (on) ExecuteEvents.Execute(on, finger, ExecuteEvents.dragHandler); }
        void Up() { if (on) ExecuteEvents.Execute(on, finger, ExecuteEvents.pointerUpHandler); on = null; }
        IEnumerator Wait(float seconds) { int i = 0; for (float t = 0; t < seconds || i < 8; t += Time.unscaledDeltaTime, i++) yield return null; }
        IEnumerator Opened() { int i = 0; for (float t = 0; (t < 1.5f || i < 30) && pane.Shown == null; t += Time.unscaledDeltaTime, i++) yield return null; }

        // Every marked word, by a finger beside its middle.
        var done = new HashSet<int>(); int fine = 0; string seen = "";
        foreach (var w in pane.words)
        {
            if (!done.Add(w.group)) continue; seen += " " + w.id; var at = w.at.center + new Vector2(0, 12); Down(at); bool caught = on == pane.gameObject; yield return Opened(); string open = pane.Shown; var p = pane.Place; bool inside = Inside(pane.View, p), free = Free(p, at, pane.words, w.group);
            yield return Wait(.15f); bool drawn = pane.panel.gameObject.activeSelf && pane.fade.alpha > .99f; Up(); bool shut = pane.Shown == null; yield return Wait(.2f); shut &= pane.Clear;
            if (caught && open == w.id && inside && free && drawn && shut) fine++; else log.WriteLine($"hold {w.id}: caught {caught}, opened {open ?? "nothing"}, inside {inside}, beside word and finger {free}, drawn {drawn}, closed {shut} WRONG");
        }
        log.WriteLine($"hold: {fine} of {done.Count} marked words explain themselves:{seen} {Say(fine == done.Count && fine > 0)}");

        // A short tap; sliding; the back button while a panel is open.
        if (pane.words.Count > 1)
        {
            var a = pane.words[0]; var b = pane.words.Find(w => w.id != a.id && w.group != a.group); Down(a.at.center); yield return null; Up(); yield return Wait(Hint.Hold + .2f); log.WriteLine($"hold, short tap opens nothing {Say(pane.Clear)}");
            Down(a.at.center); yield return Opened(); string first = pane.Shown; Move(b.at.center); string then = pane.Shown; Up(); yield return Wait(.2f); log.WriteLine($"hold, sliding from {first} to {then} {Say(first == a.id && then == b.id && pane.Shown == null)}");
            Down(a.at.center); yield return Opened(); bool was = pane.Shown != null; string back = touch("back"); yield return null; bool gone = pane.Clear; Up(); touch("heroWarrior"); yield return null; yield return null; log.WriteLine($"hold, {back} while a panel is open: closed {Say(was && gone && pane.Clear)}");
        }

        // The place of the panel for every word and every explanation on other glasses, also with the finger at the edge of the word.
        foreach (var (name, wide, high) in new[] { ("16:9", 1920f, 1080f), ("20:9", 2400f, 1080f), ("4:3", 1920f, 1440f) })
        {
            var view = Hint.Shrink(new Rect(960 - wide / 2, 540 - high / 2, wide, high)); int all = 0, bad = 0;
            foreach (var e in Glossary.All)
            {
                var size = pane.fill(e.id);
                foreach (var w in pane.words) foreach (var at in new[] { w.at.center, new Vector2(w.at.xMin - 30, w.at.yMax + 20), new Vector2(w.at.xMax + 30, w.at.yMin - 20) }) { all++; var p = new Rect(Hint.Beside(view, size, at, Whole(pane.words, w.group)), size); if (!Inside(view, p) || !Free(p, at, pane.words, w.group)) bad++; }
            }
            log.WriteLine($"explanations on {name}: {all} places, outside or over the word {bad} {Say(bad == 0)}");
        }

        // Pictures of two explanations.
        int n = 0; foreach (string id in new[] { "fist", "stun" }) { var w = pane.words.Find(x => x.id == id); if (w.id == null) { log.WriteLine($"picture of {id}: no such word WRONG"); continue; } Down(w.at.center); yield return Opened(); yield return Wait(.15f); yield return shot("explain" + ++n); Up(); yield return Wait(.2f); }
        log.WriteLine($"page, {touch("back")}"); yield return null; yield return null; log.WriteLine($"gallery, {touch("back")}, {Hud.Page} {Say(Hud.Page == "pause")}"); yield return null;
    }

    static bool Inside(Rect view, Rect p) => p.xMin >= view.xMin - .5f && p.xMax <= view.xMax + .5f && p.yMin >= view.yMin - .5f && p.yMax <= view.yMax + .5f;
    static bool Free(Rect p, Vector2 finger, List<Hint.Word> words, int group) { if (p.Overlaps(Hint.Under(finger))) return false; foreach (var w in words) if (w.group == group && p.Overlaps(w.at)) return false; return true; }
    static Rect Whole(List<Hint.Word> words, int group) { Rect? all = null; foreach (var w in words) if (w.group == group) all = all is { } r ? Rect.MinMaxRect(Mathf.Min(r.xMin, w.at.xMin), Mathf.Min(r.yMin, w.at.yMin), Mathf.Max(r.xMax, w.at.xMax), Mathf.Max(r.yMax, w.at.yMax)) : w.at; return all ?? default; }
}
