using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Only for checks (Autopilot, "touch"): the page of the hero and its explanations. Every text of every class fits and knows its marks; the explanations are general and show the numbers of the rules (Words); every marked word opens its explanation under a finger that stays, not under a short tap; the panel lies inside the glass and beside the word; it closes. Begins and ends in the pause menu. About 15 s.</summary>
public static class BookCheck
{
    static string Say(bool ok) => ok ? "ok" : "WRONG";

    /// <summary>Of each word with values one example out of a skill: which value, what stands behind it in the explanation, and what the rules say. The skill is found by its name.</summary>
    static readonly (Job job, string skill, string word, string shows, float rule)[] examples =
    {
        (Job.Warrior, "Rising Flame", "stacks", "at most # times", Hero.Most), (Job.Warrior, "Fire Dome", "stun", "for # s", Glossary.Rule("DomeStun")), (Job.Warrior, "Ember Step", "dodge", "is #%", Kit.Of(Job.Warrior).evade * 100), (Job.Warrior, "Ember Step", "stun", "for # s", Glossary.Rule("FistStun")),
        (Job.Warrior, "Dragon Flame", "stun", "for # s", Glossary.Rule("SlamStun")), (Job.Warrior, "Dragon Flame", "area", "within # m", Glossary.Rule("SlamWide")), (Job.Warrior, "Dragon Flame", "range", "up to # m", Glossary.Rule("Reach_")), (Job.Warrior, "Dragon Flame", "burn", "for # s", Glossary.Rule("SlamBurn")), (Job.Warrior, "Dragon Flame", "burn", "Loses # health", Glossary.Rule("SlamFire")),
        (Job.Healer, "Sanctuary", "stun", "for # s", Celeste.SanctuaryStun), (Job.Healer, "Sanctuary", "near", "within # m", Celeste.SanctuaryWide), (Job.Healer, "Unbroken Vow", "safe", "for # s", Celeste.VowSafe), (Job.Healer, "Unbroken Vow", "stun", "for # s", Celeste.VowStun), (Job.Healer, "Unbroken Vow", "near", "within # m", Celeste.VowWide),
        (Job.Healer, "Return to Light", "revive", "with #% health", Celeste.Back * 100), (Job.Healer, "Return to Light", "less", "does #% less", Celeste.BlessGuard * 100), (Job.Healer, "Return to Light", "less", "for # s", Celeste.BlessTime), (Job.Assassin, "Twin Fangs", "crit", "does # times", Kit.Of(Job.Assassin).times), (Job.Assassin, "Twin Fangs", "crit", "is #%", Kit.Of(Job.Assassin).often * 100),
    };

    /// <summary>The words alone, without the page: every mark and number of every class is known, no explanation names a hero, a class or a skill, each is whole with and without its values, and the examples show the numbers of the rules. Gives back every mark that is used, and every word without values.</summary>
    public static List<string> Words(TextWriter log)
    {
        static float Even(char c, bool thick, float size) => size / 2; static string Plain(Passage p) { var s = new System.Text.StringBuilder(); foreach (var r in p.runs) s.Append(r.text); return s.ToString(); }
        var marks = new List<string>(); foreach (var e in Glossary.All) marks.Add(e.id); marks.Add("mana s=" + Glossary.Fact("charge", Kit.Of(Job.Warrior))); marks.Add("wait s=" + Glossary.Fact("rest", Kit.Of(Job.Warrior))); marks.Add("poison s=3 d=4"); var names = new HashSet<string>(); int texts = 0, bad = 0;
        foreach (Job job in Enum.GetValues(typeof(Job)))
        {
            var k = Kit.Of(job); names.Add(k.hero); names.Add(k.Name); var all = new List<Skill>(k.skills); if (k.Own != null) all.Add(k.Own);
            foreach (var s in all) { texts++; names.Add(s.name); var p = Passage.Lay(s.text, k, 9999, 20, Even); if (p.wrong.Count > 0) { bad++; log.WriteLine($"text {job}, {s.name}: unknown {string.Join(" ", p.wrong)} WRONG"); } foreach (var w in p.spots) if (!marks.Contains(w.id)) marks.Add(w.id); }
        }
        log.WriteLine($"texts of the skills: {texts}, with something unknown {bad} {Say(bad == 0 && texts > 0)}"); bad = 0;
        foreach (string mark in marks)
        {
            var e = Glossary.Of(mark); if (e == null) { bad++; log.WriteLine($"explanation {mark}: there is none WRONG"); continue; } var p = Passage.Lay(e.text, Kit.Of(Job.Warrior), 9999, 20, Even); string say = e.name + " " + Plain(p), named = null; foreach (string n in names) if (System.Text.RegularExpressions.Regex.IsMatch(say, @"\b" + n + @"\b")) named = n;
            if (p.wrong.Count == 0 && Glossary.Fault(mark) == null && named == null && say.IndexOfAny(new[] { '{', '}', '|', '$', '@', '?' }) < 0) continue; bad++; log.WriteLine($"explanation {mark}: \"{say}\", unknown {string.Join(" ", p.wrong)}, names {named ?? "nobody"} WRONG");
        }
        log.WriteLine($"explanations: {marks.Count}, with something wrong {bad} {Say(bad == 0)}"); bad = 0;
        foreach (var (job, skill, word, shows, rule) in examples)
        {
            var k = Kit.Of(job); string mark = null; foreach (var s in k.skills) if (s.name == skill) foreach (var w in Passage.Lay(s.text, k, 9999, 20, Even).spots) if (Glossary.Head(w.id) == word) mark = w.id;
            string say = mark == null ? "no such word" : Plain(Passage.Lay(Glossary.Of(mark).text, k, 9999, 20, Even, flat: true)), want = shows.Replace("#", rule.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)); if (say.Contains(want)) continue; bad++; log.WriteLine($"example {skill}, {word}: \"{say}\", should say \"{want}\" WRONG");
        }
        log.WriteLine($"examples against the rules: {examples.Length}, wrong {bad} {Say(bad == 0)}"); return marks;
    }

    /// <param name="touch">Touches a button by its name.</param>
    /// <param name="shot">Saves a picture under this name.</param>
    public static IEnumerator Run(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        log.WriteLine($"page, {touch("heroes")}"); yield return null; yield return null;
        // Texts: every class once.
        foreach (Job job in Enum.GetValues(typeof(Job)))
        {
            Hud.Turn(job); yield return null; int bad = 0; float least = 99; foreach (var f in Hud.Fits) { least = Mathf.Min(least, f.size); if (f.ok) continue; bad++; log.WriteLine($"page {job}, {f.name}: size {f.size:0}, needs {f.high:0} of {f.room:0}, unknown marks: {(f.wrong == "" ? "none" : f.wrong)} WRONG"); }
            log.WriteLine($"page {job}: {Hud.Fits.Count} texts, smallest {least:0}, unfit {bad} {Say(bad == 0 && Hud.Fits.Count == (Kit.Of(job).Own == null ? 4 : 5))}"); if (job == Job.Healer) yield return shot("page-healer");
        }
        var marks = Words(log);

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
            Down(a.at.center); yield return Opened(); bool was = pane.Shown != null; string back = touch("back"); yield return null; bool gone = pane.Clear; Up(); touch("heroes"); yield return null; yield return null; log.WriteLine($"hold, {back} while a panel is open: closed {Say(was && gone && pane.Clear)}");
        }

        // The place of the panel for every word and every explanation on other glasses, also with the finger at the edge of the word.
        foreach (var (name, wide, high) in new[] { ("16:9", 1920f, 1080f), ("20:9", 2400f, 1080f), ("4:3", 1920f, 1440f) })
        {
            var view = Hint.Shrink(new Rect(960 - wide / 2, 540 - high / 2, wide, high)); int all = 0, bad = 0;
            foreach (string mark in marks)
            {
                var size = pane.fill(mark);
                foreach (var w in pane.words) foreach (var at in new[] { w.at.center, new Vector2(w.at.xMin - 30, w.at.yMax + 20), new Vector2(w.at.xMax + 30, w.at.yMin - 20) }) { all++; var p = new Rect(Hint.Beside(view, size, at, Whole(pane.words, w.group)), size); if (!Inside(view, p) || !Free(p, at, pane.words, w.group)) bad++; }
            }
            log.WriteLine($"explanations on {name}: {all} places, outside or over the word {bad} {Say(bad == 0)}");
        }

        // Pictures of two explanations with the numbers of the skill.
        int n = 0; foreach (string id in new[] { "area", "stun" }) { var w = pane.words.Find(x => Glossary.Head(x.id) == id); if (w.id == null) { log.WriteLine($"picture of {id}: no such word WRONG"); continue; } Down(w.at.center); yield return Opened(); yield return Wait(.15f); yield return shot("explain" + ++n); Up(); yield return Wait(.2f); }
        log.WriteLine($"page, {touch("back")}"); yield return null; yield return null;
    }

    static bool Inside(Rect view, Rect p) => p.xMin >= view.xMin - .5f && p.xMax <= view.xMax + .5f && p.yMin >= view.yMin - .5f && p.yMax <= view.yMax + .5f;
    static bool Free(Rect p, Vector2 finger, List<Hint.Word> words, int group) { if (p.Overlaps(Hint.Under(finger))) return false; foreach (var w in words) if (w.group == group && p.Overlaps(w.at)) return false; return true; }
    static Rect Whole(List<Hint.Word> words, int group) { Rect? all = null; foreach (var w in words) if (w.group == group) all = all is { } r ? Rect.MinMaxRect(Mathf.Min(r.xMin, w.at.xMin), Mathf.Min(r.yMin, w.at.yMin), Mathf.Max(r.xMax, w.at.xMax), Mathf.Max(r.yMax, w.at.yMax)) : w.at; return all ?? default; }
}
