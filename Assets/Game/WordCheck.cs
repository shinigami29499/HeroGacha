using System;
using System.Collections.Generic;
using System.IO;

/// <summary>Only for checks: the words of the skill texts and explanations, see Design/WORDS.md. Needs no page and no picture; whether a text fits its card is seen by BookCheck.</summary>
public static class WordCheck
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
    public static List<string> Run(TextWriter log)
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
}
