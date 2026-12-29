using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

/// <summary>Only for checks: the words of the skill texts and explanations, see Design/WORDS.md. Needs no page and no picture; whether a text fits its card is seen by BookCheck.</summary>
public static class WordCheck
{
    static string Say(bool ok) => ok ? "ok" : "WRONG";

    /// <summary>Sentences out of the skill texts, and out of the explanation of a word in a skill, with what the rules say for #. No word: the skill text itself.</summary>
    static readonly (Job job, string skill, string word, string shows, float rule)[] examples =
    {
        (Job.Warrior, "Rising Flame", null, "up to # times", Hero.Most), (Job.Knight, "Fire Dome", null, "attackers for # s", Glossary.Rule("DomeStun")), (Job.Warrior, "Fire Dome", null, "barrier of # for", Glossary.Rule("DomeStrength")), (Job.Warrior, "Fire Dome", null, "On break: # damage", Glossary.Rule("DomeBlast") * Kit.Of(Job.Warrior).might), (Job.Warrior, "Fire Dome", "near", "within # m", Glossary.Rule("DomeBlastWide")), (Job.Warrior, "Ember Step", null, "one waits # s", Glossary.Rule("CounterRest")), (Job.Warrior, "Ember Step", null, "within # m", Glossary.Rule("PointFar")), (Job.Warrior, "Rising Flame", null, "Every # basic hits", Glossary.Rule("BurnEvery")), (Job.Warrior, "Ember Step", null, "#% evade", Kit.Of(Job.Warrior).evade * 100), (Job.Warrior, "Ember Step", null, "#% block chance", Kit.Of(Job.Warrior).block * 100), (Job.Warrior, "Ember Step", null, "# burn stacks", Glossary.Rule("PointBurn")), (Job.Warrior, "Ember Step", "burn", "Every # stacks", Glossary.Rule("BurnStep")),
        (Job.Warrior, "Dragon Flame", null, "up to # m", Glossary.Rule("Reach_")), (Job.Warrior, "Dragon Flame", null, "Up to # m", Glossary.Rule("CycloneWide")), (Job.Warrior, "Dragon Flame", null, "stun for # s", Glossary.Rule("SlamStun")), (Job.Warrior, "Dragon Flame", null, "damage/sec for # s", Glossary.Rule("BurnLasts")), (Job.Warrior, "Dragon Flame", null, ": # damage/sec", Kit.Of(Job.Warrior).flame * Kit.Of(Job.Warrior).might), (Job.Mage, "Kindle", null, "# burn stacks", Glossary.Rule("BallStacks")), (Job.Mage, "Rain of Fire", null, "# burn stacks", Glossary.Rule("RainStacks")), (Job.Warrior, "Dragon Flame", null, "landing, within # m", Glossary.Rule("CoreWide")),
        (Job.Healer, "Sanctuary", null, "danger for # s", Celeste.SanctuaryTime), (Job.Healer, "Sanctuary", null, "+# defense stacks", Celeste.SanctuaryStacks), (Job.Healer, "Sanctuary", null, "below #% health", Celeste.SanctuaryHurt * 100), (Job.Healer, "Sanctuary", null, "after # s unused", Celeste.SanctuaryIdle), (Job.Healer, "Sanctuary", null, "nearby enemies for # s", Celeste.SanctuaryStun), (Job.Healer, "Sanctuary", "near", "within # m", Celeste.SanctuaryWide), (Job.Healer, "Unbroken Vow", null, "invulnerable for # s", Celeste.VowSafe), (Job.Healer, "Unbroken Vow", null, "nearby enemies for # s", Celeste.VowStun), (Job.Healer, "Unbroken Vow", "near", "within # m", Celeste.VowWide),
        (Job.Healer, "Return to Light", null, "with #% health", Celeste.Back * 100), (Job.Healer, "Return to Light", null, "heal #%, rising to", Celeste.MendLeast * Kit.Of(Job.Healer).healing * 100), (Job.Healer, "Return to Light", null, "to #% the lower", Celeste.MendMost * Kit.Of(Job.Healer).healing * 100), (Job.Healer, "Return to Light", null, "barrier of #% health", Celeste.LightBarrier * 100), (Job.Healer, "Return to Light", null, "health for # s,", Celeste.LightBarrierTime), (Job.Healer, "Return to Light", null, "health/sec for # s", Celeste.BlessTime), (Job.Healer, "Gentle Flame", null, "on the enemy for # s", Celeste.WeakenTime), (Job.Healer, "Gentle Flame", null, "-# attack stacks", Celeste.WeakenStacks), (Job.Assassin, "Broken Trust", null, "heal #% health", Hero.PreyMend * 100), (Job.Assassin, "Broken Trust", null, "ready # s sooner", Hero.PreyRest), (Job.Assassin, "Gathering Tide", null, "#% chance", Kit.Of(Job.Assassin).often * 100), (Job.Assassin, "Gathering Tide", null, "+#% critical damage", Hero.EdgeGain * 100),
    };

    /// <summary>Forms of an action word that no text may use: there is one form, the plain one (Design/WORDS.md, rule 5).</summary>
    static readonly System.Text.RegularExpressions.Regex Other = new(@"\b(pushes|pushed|pushing|knocks|knocked|knocking|stuns|stunned|stunning|drags|dragged|dragging|launches|launched|heals|healed|healing|cleanses|cleansed|blocks|blocked|blocking|evades|evaded|evading|weakens|weakened|returns|returned|deflects|deflected|deflecting|leaps|leaped|revives|revived|counters|countered)\b", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    static readonly System.Text.RegularExpressions.Regex Marked = new(@"\[(?!on:|n:|dim:)[a-z]+[^:\]]*:([^\]]*)\]");

    /// <summary>The words alone, without the page: every mark and number of every class is known, no explanation names a hero, a class or a skill, each is whole with and without its values, and the examples show the numbers of the rules. Gives back every mark that is used, and every word without values.</summary>
    public static List<string> Run(TextWriter log)
    {
        static float Even(char c, bool thick, float size) => size / 2; static string Plain(Passage p) { var s = new System.Text.StringBuilder(); foreach (var r in p.runs) s.Append(r.text); return s.ToString(); }
        var marks = new List<string>(); foreach (var e in Glossary.All) marks.Add(e.id); var names = new HashSet<string>(); int texts = 0, bad = 0;
        foreach (Job job in Enum.GetValues(typeof(Job)))
        {
            var k = Kit.Of(job); names.Add(k.hero); names.Add(k.Name); var all = new List<Skill>(k.skills); if (k.Own != null) all.Add(k.Own);
            foreach (var s in all) { texts++; names.Add(s.name); var p = Passage.Lay(s.text, k, 9999, 20, Even); if (p.wrong.Count > 0) { bad++; log.WriteLine($"text {job}, {s.name}: unknown {string.Join(" ", p.wrong)} WRONG"); } foreach (var w in p.spots) if (!marks.Contains(w.id)) marks.Add(w.id); }
        }
        foreach (var k in new[] { Kit.EvaPair, Kit.MorPair, Kit.Wolf, Kit.Spear, Kit.Bow })          // Evamor: both sisters and the true forms
        {
            names.Add(k.hero); foreach (var s in k.skills.Append(k.Ultimate2).Append(k.Own).Where(s => s != null)) { texts++; names.Add(s.name); var p = Passage.Lay(s.text, k, 9999, 20, Even); if (p.wrong.Count > 0 || s.text == "") { bad++; log.WriteLine($"text {k.hero}, {s.name}: empty or unknown {string.Join(" ", p.wrong)} WRONG"); } foreach (var w in p.spots) if (!marks.Contains(w.id)) marks.Add(w.id); if (Other.Match(s.text) is { Success: true } o) { bad++; log.WriteLine($"text {k.hero}, {s.name}: {o.Value} is not the plain form WRONG"); } }
        }
        log.WriteLine($"texts of the skills: {texts}, with something unknown {bad} {Say(bad == 0 && texts > 0)}"); bad = 0;
        foreach (string mark in marks)
        {
            var e = Glossary.Of(mark); if (e == null) { bad++; log.WriteLine($"explanation {mark}: there is none WRONG"); continue; } var p = Passage.Lay(e.text, Kit.Of(Job.Warrior), 9999, 20, Even); string say = e.name + " " + Plain(p), named = null; foreach (string n in names) if (System.Text.RegularExpressions.Regex.IsMatch(say, @"\b" + n + @"\b")) named = n;
            if (p.wrong.Count == 0 && Glossary.Fault(mark) == null && named == null && say.IndexOfAny(new[] { '{', '}', '|', '$', '@', '?' }) < 0) continue; bad++; log.WriteLine($"explanation {mark}: \"{say}\", unknown {string.Join(" ", p.wrong)}, names {named ?? "nobody"} WRONG");
        }
        log.WriteLine($"explanations: {marks.Count}, with something wrong {bad} {Say(bad == 0)}"); bad = 0;
        // One plain form: the whole of a skill text, and the marked words of the explanations and of the help book.
        var forms = new List<string>();
        foreach (Job job in Enum.GetValues(typeof(Job))) { var k = Kit.Of(job); foreach (var s in k.Own == null ? k.skills : k.skills.Append(k.Own)) if (Other.Match(s.text) is { Success: true } m) forms.Add(s.name + ": " + m.Value); }
        var help = UnityEngine.Resources.Load<UnityEngine.TextAsset>("help");
        foreach (string text in Glossary.All.Select(e => e.text).Append(help ? help.text : "")) foreach (System.Text.RegularExpressions.Match w in Marked.Matches(text)) if (Other.IsMatch(w.Groups[1].Value)) forms.Add(w.Value);
        log.WriteLine($"action words in the plain form, others: {(forms.Count == 0 ? "none" : string.Join(" / ", forms))} {Say(forms.Count == 0 && help)}");
        foreach (var (job, skill, word, shows, rule) in examples)
        {
            var k = Kit.Of(job); string say = "no such word"; foreach (var s in k.Own == null ? k.skills : k.skills.Append(k.Own)) if (s.name == skill) { var p = Passage.Lay(s.text, k, 9999, 20, Even); if (word == null) say = Plain(p); else foreach (var w in p.spots) if (Glossary.Head(w.id) == word) say = Plain(Passage.Lay(Glossary.Of(w.id).text, k, 9999, 20, Even, flat: true)); }
            string want = shows.Replace("#", rule.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)); if (say.Contains(want)) continue; bad++; log.WriteLine($"example {skill}, {word ?? "text"}: \"{say}\", should say \"{want}\" WRONG");
        }
        log.WriteLine($"examples against the rules: {examples.Length}, wrong {bad} {Say(bad == 0)}"); return marks;
    }
}
