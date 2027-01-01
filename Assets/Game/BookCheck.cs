using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using static Verdict;

/// <summary>Only for checks (Autopilot, "touch"): the page of the hero: every text of every class fits and knows its marks, every skill opens its page. The help book and the playground too. Begins and ends in the pause menu. About 80 s.</summary>
public static class BookCheck
{
    /// <param name="touch">Touches a button by its name.</param>
    /// <param name="shot">Saves a picture under this name.</param>
    /// <param name="mean">Takes the screen into a picture and gives its mean brightness, 0 to 255.</param>
    public static IEnumerator Run(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot, Func<Texture2D, float> mean)
    {
        yield return Soft(log, mean, touch); yield return Notice(log, touch, shot); yield return Patch(log, mean, touch, shot);
        log.WriteLine($"gallery, {touch("heroes")}"); yield return null; yield return null; var who = Hud.Heroes; var hung = Hud.Larges("heroes"); log.WriteLine($"gallery: {who.Count} heroes, large pictures {hung.drawn} of {hung.all} {Say(hung.all == hung.drawn && hung.all == who.Count)}"); yield return shot("gallery");
        // Each hero out of the gallery, then along the small portraits, and once around by pushing the card.
        foreach (var job in who) { string s = touch("hero" + job); yield return null; yield return null; var p = Hud.Larges(); bool good = Hud.Page == "hero" && Hud.Shown == job && p.all == p.drawn; yield return shot("hero-" + job); string t = touch("back"); yield return null; log.WriteLine($"gallery, {s}, pictures {p.drawn} of {p.all}, {t} to {Hud.Page} {Say(good && Hud.Page == "heroes")}"); }
        touch("hero" + who[0]); yield return null; string round = ""; bool right = true; for (int i = 1; i < who.Count; i++) { round += " " + touch("to" + who[i]); yield return null; round += " " + Hud.Shown; right &= Hud.Shown == who[i]; } log.WriteLine($"next hero:{round} {Say(right)}");
        if (who.Count > 1) { Hud.Push(1); yield return null; var first = Hud.Shown; Hud.Push(-1); yield return null; log.WriteLine($"card pushed: {first}, back {Hud.Shown} {Say(first == who[0] && Hud.Shown == who[^1])}"); }
        yield return Moving(log, touch, shot); yield return Cards(log, touch, shot);
        yield return Tales(log, touch, shot);
        // Texts: every class once.
        foreach (Job job in Enum.GetValues(typeof(Job)))
        {
            Hud.Turn(job); yield return null; var now = Hud.HeroState; log.WriteLine($"page {job}: {now.skills} skills{now.fault} {Say(now.fault == "" && now.skills == Kit.Of(job).skills.Length + (Kit.Of(job).Own == null ? 0 : 1))}"); if (job is Job.Healer or Job.Warrior) { yield return new WaitForSecondsRealtime(1); yield return shot(job == Job.Healer ? "page-healer" : "page-warrior"); }
        }
        WordCheck.Run(log);
        Hud.Turn(Job.Warrior); yield return new WaitForSecondsRealtime(1); foreach (string place in new[] { "to" + who[0], "raise", "heroskill0", "heroskill4", "herotabarea0", "backarea" }) { var a = Hud.Area(place); if (a.width > 0) log.WriteLine($"page, {place}: {a.width / Hud.Unit:0} x {a.height / Hud.Unit:0} {Say(Mathf.Min(a.width, a.height) >= Hud.Touch * Hud.Unit - .5f)}"); }
        string tile = touch("heroskill1"); yield return new WaitForSecondsRealtime(1); var tip_ = Hud.Area("herotip"); log.WriteLine($"page, {tile}: a note {tip_.width / Hud.Unit:0} x {tip_.height / Hud.Unit:0} {Say(Hud.Page == "hero" && tip_.width > 0 && tip_.yMax <= Screen.height)}"); yield return shot("hero-note"); tile = touch("herotip"); yield return new WaitForSecondsRealtime(1); log.WriteLine($"page, {tile}: page {Hud.Page} {Say(Hud.Page == "skill")}"); yield return Skills(log, touch, shot); Hud.Turn(Job.Warrior); yield return null; yield return null;
        var ask = Hud.Area("helphero"); log.WriteLine($"help button of the hero page: {ask.width / Hud.Unit:0} x {ask.height / Hud.Unit:0} {Say(Mathf.Min(ask.width, ask.height) >= Hud.Touch * Hud.Unit - .5f)}");
        log.WriteLine($"page, {touch("back")}"); yield return null; yield return null; log.WriteLine($"gallery, {touch("back")}, {Hud.Page} {Say(Hud.Page == "pause")}"); yield return null;
        yield return Options(log, touch, shot); yield return World(log, touch, shot); yield return Homes(log, touch, shot); yield return Screens(log, touch, shot); yield return Resting(log); yield return Manual(log, mean, touch, shot); yield return Yard(log, touch, shot);
        // Every page has been open by now, so every button is known.
        var gaps = Hud.HelpGaps(); log.WriteLine($"help, without an entry: {(gaps.Count == 0 ? "nothing" : string.Join(" ", gaps))} {Say(gaps.Count == 0)}");
    }

    /// <summary>The whole card of every hero who has a drawing: it opens from the page of the hero, moves if there is a clip, leads back, and nothing of the clip stays in memory. Lielle has no page of her own yet, so her card is opened from the page of the last hero. Ends on the page of a hero.</summary>
    static IEnumerator Cards(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Calm() { yield return null; for (int i = 0; i < 200 && Hud.Fading; i++) yield return null; for (int i = 0; i < 20; i++) yield return null; }
        var all = new List<string>(); foreach (var j in Hud.Heroes) { Hud.Turn(j); yield return Calm(); string s = touch("herocard"); all.Add(Kit.Of(j).hero); yield return One(Kit.Of(j).hero, s, Kit.Of(j).art); }
        if (!all.Contains("Lielle")) { Hud.ShowCard("Lielle", "lielle"); yield return One("Lielle", "opened", "lielle"); }
        IEnumerator One(string who, string how, string art)
        {
            yield return Calm(); var p = Hud.Larges("card"); bool clip = Resources.Load<UnityEngine.Video.VideoClip>("Cards/" + art + "/loop"); float t = Time.realtimeSinceStartup; while (clip && !Hud.Loop.runs && Time.realtimeSinceStartup - t < 6) yield return null; float came = Time.realtimeSinceStartup - t; var a = Hud.Loop; yield return shot("card-" + who); yield return new WaitForSecondsRealtime(2.7f); var b = Hud.Loop; if (clip) yield return shot("card-" + who + "-later");
            log.WriteLine($"card, {who}, {how}: page {Hud.Page}, pictures {p.drawn} of {p.all}, {(clip ? $"moves after {came:0.0} s, {a.off:0.0} of 255 from the drawing, picture {a.frame} and 2.7 s later {b.frame}" : "no clip")} {Say(Hud.Page == "card" && p.drawn == p.all && p.all > 0 && a.runs == clip && (!clip || a.frame != b.frame))}");
            string back = touch("cardbackarea"); yield return Calm(); log.WriteLine($"card, {back}: page {Hud.Page}, {Hud.Loop.held} parts of a clip in memory {Say(Hud.Page == "hero" && Hud.Loop.held == 0)}");
        }
    }

    /// <summary>The skill page of every hero: all skills, each with its picture, its text and its words, places to touch large enough and alone, and back to the page of the hero. Begins on a skill page, ends on the page of a hero.</summary>
    static IEnumerator Skills(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Calm() { yield return null; for (int i = 0; i < 200 && Hud.Fading; i++) yield return null; for (int i = 0; i < 20; i++) yield return null; }
        foreach (var job in Hud.Heroes)
        {
            Hud.Turn(job); yield return Calm(); int forms = 0; while (Hud.Area("heroform" + forms).width > 0) forms++;
            for (int form = 0; form < Mathf.Max(1, forms); form++)
            {
            if (forms > 0) { string f = touch("heroform" + form); yield return Calm(); var page = Hud.HeroState; log.WriteLine($"page {job}, {f}: {page.skills} skills{page.fault} {Say(page.fault == "" && page.skills is 4 or 5)}"); yield return shot($"hero-{job}-form{form}"); }
            Hud.Open("skill"); yield return Calm(); int count = Hud.SkillState.count;
            for (int i = 0; i < count; i++)
            {
                string s = touch("skill" + i); yield return Calm(); var p = Hud.Larges("skill"); var names = new List<string> { "skillbackarea", "skillhome" }; for (int k = 0; k < count; k++) names.Add("skill" + k); if (Hud.Area("skilltry").width > 0) names.Add("skilltry");
                string bad = Hud.SkillState.fault; for (int n = 0; n < names.Count; n++) { var a = Hud.Area(names[n]); if (Mathf.Min(a.width, a.height) < Hud.Touch * Hud.Unit - .5f) bad += $" {names[n]} {a.width / Hud.Unit:0} x {a.height / Hud.Unit:0};"; for (int k = n + 1; k < names.Count; k++) if (a.Overlaps(Hud.Area(names[k]))) bad += $" {names[n]} over {names[k]};"; }
                log.WriteLine($"skill page, {job}, {s}: pictures {p.drawn} of {p.all}, words can be pushed by {Hud.Scroll("skillwords", 0):0}{bad} {Say(bad == "" && Hud.Page == "skill" && p.all == p.drawn && (p.all > 0 || forms > 0))}"); yield return shot($"skill-{job}-{(forms > 0 ? form + "-" : "")}{i}");
            }
            string t = touch("skillbackarea"); yield return Calm(); log.WriteLine($"skill page, {t}: page {Hud.Page} of {Hud.Shown} {Say(Hud.Page == "hero" && Hud.Shown == job)}");
            }
        }
    }

    /// <summary>The Story tab: no tabs without a story; with the file, and with made-up stories as long as a story may be, the tab shows it, all of it fits, and "Skills" leads back. Begins anywhere, ends in the pause menu.</summary>
    static IEnumerator Tales(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        static string Long(int letters) { string s = ""; while (s.Length < letters) s += "Only a check of the room a story has, in plain words. "; return s[..letters].Trim(); }
        var who = Hud.Heroes; Hud.Open("pause"); yield return null; Hud.TryStories(""); Hud.Turn(who[0]); yield return null; yield return null;
        log.WriteLine($"story: without one the hero page has no tabs {Say(!Hud.StoryState.tabs && Hud.HeroState.skills > 0)}");
        string all = ""; foreach (var job in who) all += $"# {Kit.Of(job).hero}\n## Past\n{Long(160)}\n## Path\n{Long(160)}\n## Heart\n{Long(160)}\n";
        foreach (var (stories, what) in new[] { (all, "longest"), ((string)null, "story") })          // null: the file
        {
        Hud.Open("pause"); yield return null; Hud.TryStories(stories);
        foreach (var job in who)
        {
            Hud.Turn(job); yield return null; yield return null; var area = Hud.Area("herotabarea1"); string s = touch("herotab1"); yield return null; yield return null; for (int i = 0; i < 100 && Hud.Fading; i++) yield return null;
            var now = Hud.StoryState; bool large = Mathf.Min(area.width, area.height) >= Hud.Touch * Hud.Unit - .5f;
            log.WriteLine($"{what} of {Kit.Of(job).hero}, {s}: shown {now.shown}, past the panel {Mathf.Max(0, now.over):0}, tab {area.width / Hud.Unit:0} x {area.height / Hud.Unit:0} {Say(now.shown && now.over <= 0 && large)}");
            yield return shot(what + "-" + job); string t = touch("herotab0"); yield return null; yield return null; log.WriteLine($"story, {t}: the skills again, {Hud.HeroState.skills} skills {Say(!Hud.StoryState.shown && Hud.HeroState.skills > 0)}");
        }
        }
        Hud.Open("pause");
    }

    /// <summary>The page Settings: from the menu, on a screen with one rate and on one with three; every frame rate offered is pressed, followed and kept, the switches turn there, every place to touch is large enough and alone, and back to the menu. Begins and ends in the pause menu.</summary>
    static IEnumerator Options(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Calm() { yield return null; for (int i = 0; i < 200 && Hud.Fading; i++) yield return null; for (int i = 0; i < 20; i++) yield return null; }
        int kept = Saved.Rate, held = Frames.Held; Frames.Held = 0;
        foreach (var screen in new[] { new float[] { 60 }, new float[] { 60, 90, 120 } })
        {
            Frames.Pretend = screen; string s = touch("settings"); yield return Calm(); var offer = Frames.Offered();
            var button = Hud.Area("settingsarea"); log.WriteLine($"settings, {s}: page {Hud.Page}, {offer.Count} frame rates {Say(Hud.Page == "settings" && offer.Count == (screen.Length > 1 ? 4 : 2))}");
            var names = new List<string> { "setbackarea", "numbers", "words", "shake", "keepon", "vibration" }; if (Sound.Ready) names.AddRange(new[] { "sound", "volume", "surround", "music" }); foreach (int rate in offer) names.Add("fps" + rate); for (int i = 0; Hud.Levels && i < Quality.Count; i++) names.Add("graphics" + i);
            names.AddRange(new[] { "setgroup0", "setgroup1", "setgroup2" }); string bad = ""; var met = new HashSet<string>();
            for (int g_ = 2; g_ >= 0; g_--)          // each group by itself, the first one last, because the frame rates are pressed next
            {
                touch("setgroup" + g_); yield return Calm(); var here = names.FindAll(Hud.Seen); met.UnionWith(here); if (g_ > 0) yield return shot("settings-group" + g_);
                for (int i = 0; i < here.Count; i++) { var a = Hud.Area(here[i]); if (Mathf.Min(a.width, a.height) < Hud.Touch * Hud.Unit - .5f) bad += $" {here[i]} {a.width / Hud.Unit:0} x {a.height / Hud.Unit:0};"; for (int k = i + 1; k < here.Count; k++) { var b = Hud.Area(here[k]); if (a.xMin + 1 < b.xMax && b.xMin + 1 < a.xMax && a.yMin + 1 < b.yMax && b.yMin + 1 < a.yMax) bad += $" {here[i]} over {here[k]};"; } }          // side by side is not over: a pixel of play
            }
            foreach (string n_ in names) if (!met.Contains(n_)) bad += $" {n_} is nowhere;";
            log.WriteLine($"settings, {names.Count} places to touch{bad} {Say(bad == "")}");
            foreach (int rate in offer) { s = touch("fps" + rate); yield return null; log.WriteLine($"settings, {s}: the game draws {Application.targetFrameRate}, kept {Saved.Rate} {Say(Application.targetFrameRate == rate && Saved.Rate == rate)}"); }
            int level = Quality.Level; bool chosen = PlayerPrefs.HasKey("graphics"); for (int i = 0; Hud.Levels && i < Quality.Count; i++) { s = touch("graphics" + i); yield return null; log.WriteLine($"settings, {s}: graphics level {Quality.Level} {Say(Quality.Level == i && PlayerPrefs.GetInt("graphics", -1) == i)}"); } if (Hud.Levels) { Quality.Level = level; if (!chosen) PlayerPrefs.DeleteKey("graphics"); }          // nothing chosen before: the device goes on choosing by itself
            bool n = Texts.Numbers, w = Texts.Words, sh = FollowCam.Shaking; touch("setgroup1"); yield return null; string g = touch("numbers"), h = touch("words"), j = touch("shake"); yield return null; bool turned = Texts.Numbers != n && Saved.Numbers != n && Texts.Words != w && Saved.Words != w && FollowCam.Shaking != sh && Saved.Shake != sh; touch("numbers"); touch("words"); touch("shake"); yield return null;
            log.WriteLine($"settings, {g}, {h}, {j}: turned, kept and back {Say(turned && Texts.Numbers == n && Texts.Words == w && FollowCam.Shaking == sh)}");
            touch("setgroup0"); yield return null; bool on = Saved.KeepOn; string turnedIt = "";
            for (int i = 0; i < 2; i++) { bool was = Saved.KeepOn; turnedIt = touch("keepon"); yield return null; log.WriteLine($"settings, {turnedIt}: keep screen on {Saved.KeepOn}, sleep timeout {Screen.sleepTimeout} {Say(Saved.KeepOn != was && Screen.sleepTimeout == (Saved.KeepOn ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting))}"); }
            log.WriteLine($"settings, keep screen on as found {Say(Saved.KeepOn == on)}");
            Frames.Held = held; yield return shot("settings-" + offer.Count); Frames.Held = 0; s = touch("setback"); yield return Calm(); log.WriteLine($"settings, {s}: page {Hud.Page} {Say(Hud.Page == "pause")}");
        }
        Saved.Rate = kept; Frames.Pretend = null; Frames.Held = held; Frames.Apply();
    }

    /// <summary>The story of the world: from the menu, every paragraph of the file on the page and all of it inside its panel, and back. Begins and ends in the pause menu.</summary>
    static IEnumerator World(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Calm() { yield return null; for (int i = 0; i < 200 && Hud.Fading; i++) yield return null; for (int i = 0; i < 20; i++) yield return null; }
        string s = touch("legend"); yield return Calm(); var file = Resources.Load<TextAsset>("world"); var parts = new List<List<string>>(); var hidden = new HashSet<List<string>>();
        foreach (var raw in (file ? file.text : "").Split('\n')) { var line = raw.Trim(); if (line == "" || line.StartsWith("//")) continue; if (line.StartsWith("# ")) parts.Add(new()); if (parts.Count == 0) continue; if (line.StartsWith("? ")) { if (int.TryParse(line[2..], out int after) && after > 0 && !Hud.TaleTold(after)) hidden.Add(parts[^1]); } else parts[^1].Add(line.TrimStart('#', ' ')); }          // "? 29" is no text: the part is there only once chapter 29 is won
        parts.RemoveAll(hidden.Contains);
        log.WriteLine($"world story, {s}: page {Hud.Page}, {Hud.LegendState.parts} of {parts.Count} parts {Say(Hud.Page == "legend" && parts.Count > 0 && Hud.LegendState.parts == parts.Count)}");
        string bad = ""; for (int i = 0; i < parts.Count; i++) { Hud.StripBring("legendtab", i); yield return null; yield return null; var a = Hud.Area("legendtab" + i); if (Mathf.Min(a.width, a.height) < Hud.Touch * Hud.Unit - .5f) bad += $" {i} too small;"; if (a.xMax > Screen.width + .5f) bad += $" {i} past the glass;"; if (a.Overlaps(Hud.Area("legendbackarea"))) bad += $" {i} over back;"; for (int k = i + 1; k < parts.Count; k++) if (a.Overlaps(Hud.Area("legendtab" + k))) bad += $" {i} over {k};"; } log.WriteLine($"world story, {parts.Count} tabs{bad} {Say(bad == "")}");
        for (int i = parts.Count - 1; i >= 0; i--)
        {
            Hud.StripBring("legendtab", i); yield return null; yield return null; s = touch("legendtab" + i); yield return Calm(); var now = Hud.LegendState; int shown = parts[i].FindAll(l => now.words.Contains(l)).Count;
            log.WriteLine($"world story, {s}: {parts[i][0]}, {shown} of {parts[i].Count} lines, past the panel {Mathf.Max(0, now.over):0} {Say(shown == parts[i].Count && now.over <= 0)}"); yield return shot(i == 0 ? "legend" : "legend-" + i);
        }
        s = touch("legendback"); yield return Calm(); log.WriteLine($"world story, {s}: page {Hud.Page} {Say(Hud.Page == "pause")}");
    }

    /// <summary>The home screen and the title: in from the head of the pause menu, every place on it large enough and alone, every page opened from it leads back to it, the title leads to it and Story into the fight. Begins and ends in the pause menu.</summary>
    static IEnumerator Homes(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Calm() { yield return null; for (int i = 0; i < 200 && Hud.Fading; i++) yield return null; for (int i = 0; i < 40; i++) yield return null; }
        string s = touch("pausehome"); yield return Calm(); log.WriteLine($"home, {s}: page {Hud.Page} {Say(Hud.Page == "home")}"); yield return shot("home");
        var names = new List<string> { "homemail", "homenews", "homestory", "homesettings", "homeheroes", "homeitems", "homeplayground", "homeplay", "homemissions", "homebanner", "homeswap", "homehide" }; if (Hud.Drawing) { names.Add("homerecruit"); names.Add("homeshop"); } if (Hud.Where("homehelp").x >= 0) names.Add("homehelp");
        string bad = ""; for (int i = 0; i < names.Count; i++) { var a = Hud.Area(names[i]); if (Mathf.Min(a.width, a.height) < Hud.TouchClose * Hud.Unit - .5f) bad += $" {names[i]} {a.width / Hud.Unit:0} x {a.height / Hud.Unit:0};"; if (a.xMin < 0 || a.yMin < 0 || a.xMax > Screen.width + .5f || a.yMax > Screen.height + .5f) bad += $" {names[i]} past the glass;"; for (int k = i + 1; k < names.Count; k++) if (a.Overlaps(Hud.Area(names[k]))) bad += $" {names[i]} over {names[k]};"; }
        log.WriteLine($"home, {names.Count} places to touch{bad} {Say(bad == "")}");
        foreach (var (on, page, back) in new[] { ("homeheroes", "heroes", "back"), ("homesettings", "settings", "setback"), ("homenews", "news", "newsback"), ("homestory", "legend", "legendback"), ("homemail", "mail", "mailback"), ("homemissions", "missions", "missionsback"), ("homerecruit", "recruit", "recruitback"), ("homeitems", "items", "itemsback"), ("homeshop", "shop", "shopback") })
        {
            if (!Hud.Drawing && page is "recruit" or "shop") { log.WriteLine($"home, no way to {page} {Say(Hud.Where(on).x < 0)}"); continue; }
            s = touch(on); yield return Calm(); log.WriteLine($"home, {s}: page {Hud.Page} {Say(Hud.Page == page)}");
            s = touch(back); yield return Calm(); log.WriteLine($"home, back from {page}: page {Hud.Page} {Say(Hud.Page == "home")}");
        }
        Hud.Open("title"); yield return Calm(); log.WriteLine($"title: page {Hud.Page} {Say(Hud.Page == "title")}"); yield return shot("title");
        s = touch("titlearea"); yield return Calm(); log.WriteLine($"title, {s}: page {Hud.Page} {Say(Hud.Page == "home")}");
        s = touch("homeplay"); yield return Calm(); int chapters = Hud.ChapterState.all; log.WriteLine($"story, {s}: page {Hud.Page}, {chapters} chapters {Say(Hud.Page == "chapters" && chapters == StoryRun.Chapters)}"); var tale = Hud.TaleState; log.WriteLine($"story, {tale.waiting} places wait for their text, the fights are shown as {tale.first} to {tale.last} {Say(tale.first >= 1 && tale.last == tale.waiting + chapters && (tale.waiting == 0 || Hud.Seen("waits1")))}"); yield return shot("chapters");
        // A new player has no home screen yet: the first chapter stands in its place, with the first hint at its button.
        if (Progress.Folder != null) Progress.Apart(Progress.Folder); Hud.Tested = false; Hud.Open("home"); yield return Calm(); yield return new WaitForSecondsRealtime(1); log.WriteLine($"a new player: page {Hud.Page}, hint \"{Hud.TipState.words}\" {Say(Hud.Page == "chapter" && Hud.TipState.words != "" && Hud.TipState.inside)}"); yield return shot("first-start"); Hud.Tested = true; Hud.Open("chapters"); yield return Calm();
        // With a new save only the first chapter is open; for the pictures of the others every fight counts as won.
        s = touch("chapter1"); yield return Calm(); log.WriteLine($"story, a locked chapter, {s}: page {Hud.Page} {Say(Hud.Page == "chapters" && !StoryRun.Open(1))}");
        for (int i = 0; i < chapters - 1; i++) Progress.Mark("won", i); Hud.Open("chapters"); yield return Calm();
        float worst = float.MinValue; string lost = "";
        for (int i = 0; i < chapters; i++)
        {
            Hud.ChapterBring(i); yield return Calm(); s = touch("chapter" + i); yield return Calm(); if (Hud.Page != "chapter") { lost += " " + s; continue; } worst = Mathf.Max(worst, Hud.ChapterState.over); if (i == 0 || i == 5) yield return shot("chapter-" + (i + 1)); if (i < chapters - 1) { touch("chapterback"); yield return Calm(); }
        }
        log.WriteLine($"story, every chapter opens{lost}, the longest runs {Mathf.Max(0, worst):0} past its panel {Say(lost == "" && worst <= 0)}");
        log.WriteLine($"story, a chapter that was opened counts as read {Say(StoryRun.Read(0))}");
        Hud.Open("pause"); yield return Calm();
    }

    /// <summary>The screens behind the saved progress, on the save of the checks: what each button takes and gives, every place to touch large enough, and a story fight from the chapter to both results (the fight itself is ended by hand).
    /// Begins and ends in the pause menu.</summary>
    static IEnumerator Screens(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Calm() { yield return null; for (int i = 0; i < 200 && Hud.Fading; i++) yield return null; for (int i = 0; i < 40; i++) yield return null; }
        IEnumerator Fight() { float t = Time.realtimeSinceStartup; yield return null; yield return null; while ((Hero.Team.Count == 0 || Hud.Page != "" || Arena.Round < 1) && Time.realtimeSinceStartup - t < 15) yield return null; for (int i = 0; i < 30; i++) yield return null; }
        void Large(string page, params string[] names)
        {
            string bad = ""; foreach (var name in names) { var a = Hud.Area(name); if (Mathf.Min(a.width, a.height) < Hud.Touch * Hud.Unit - .5f || a.xMin < -.5f || a.yMin < -.5f || a.xMax > Screen.width + .5f || a.yMax > Screen.height + .5f) bad += $" {name} {a.width / Hud.Unit:0} x {a.height / Hud.Unit:0};"; }
            log.WriteLine($"screens, {page}: {names.Length} places to touch{bad} {Say(bad == "" && Hud.Page == page)}");
        }
        string s;
        Hud.Open("home"); yield return Calm();
        int Gifts(Reward.Of what) { int n = 0; foreach (var r in Amounts.Gift) if (r.what == what) n += r.amount; return n; }
        // Mail.
        s = touch("homemail"); yield return Calm(); Large("mail", "mailbackarea", "letter0", "mailclaim", "mailall", "maildelete"); yield return shot("mail"); 
        int coins = Progress.Coins, books = Progress.Books, tickets = Progress.Tickets; s = touch("mailclaim"); yield return Calm(); log.WriteLine($"screens, {s}, the gift of the day: coins {coins} to {Progress.Coins}, books {books} to {Progress.Books} {Say(Progress.Coins == coins + Gifts(Reward.Of.Coins) && Progress.Books == books + Gifts(Reward.Of.Books) && Progress.Tickets == tickets + Gifts(Reward.Of.Tickets) && !Progress.GiftReady)}");
        touch("letter1"); yield return Calm(); coins = Progress.Coins; tickets = Progress.Tickets; s = touch("mailclaim"); yield return Calm(); log.WriteLine($"screens, {s}, the welcome: coins {coins} to {Progress.Coins}, tickets {tickets} to {Progress.Tickets} {Say(Progress.Coins == coins + 500 && Progress.Tickets == tickets + 3 && Welcome().taken)}");
        coins = Progress.Coins; s = touch("maildelete"); yield return Calm(); log.WriteLine($"screens, {s}: {Progress.Mail.Count} letters left, coins {coins} to {Progress.Coins} {Say(Progress.Mail.Count == 0 && Progress.Coins == coins)}"); yield return shot("mail-empty");
        static Letter Welcome() { foreach (var l in Progress.Mail) if (l.id == "welcome") return l; return null; }
        // Missions: the chapters were read a moment ago.
        Hud.Open("missions"); yield return Calm(); Large("missions", "missionsbackarea", "missionshome", "claimonce_first_chapter", "godaily_rounds"); yield return shot("missions");
        coins = Progress.Coins; tickets = Progress.Tickets; s = touch("claimonce_first_chapter"); yield return Calm(); log.WriteLine($"screens, {s}: coins {coins} to {Progress.Coins}, tickets {tickets} to {Progress.Tickets} {Say(Hud.Drawing ? Progress.Tickets == tickets + 1 : Progress.Coins == coins + 200)}");
        s = touch("godaily_raise"); yield return Calm(); bool went = Hud.Page == "heroes"; touch("back"); yield return Calm(); log.WriteLine($"screens, {s}, then back: page {Hud.Page} {Say(went)}");
        // Recruit.
        Hud.Open("recruit"); yield return Calm(); Large("recruit", "recruitbackarea", "recruithome", "recruitdraw", "recruitten", "recruitchances", "recruitpast", "recruitshop"); yield return shot("recruit");
        foreach (string leaf in new[] { "chances", "past" }) { s = touch("recruit" + leaf); yield return Calm(); float push_ = Hud.Scroll("recruitlist", 0); log.WriteLine($"recruit, {s}: a list that can be pushed by {push_:0} {Say(Hud.Seen("recruitlist"))}"); yield return shot("recruit-" + leaf); Hud.Back(); yield return Calm(); log.WriteLine($"recruit, back: the note is gone, page {Hud.Page} {Say(!Hud.Seen("recruitlist") && Hud.Page == "recruit")}"); }
        float shares = 0; foreach (var c in Progress.Chances) shares += c.share; log.WriteLine($"recruit: the chances add up to {shares * 100:0.00} % {Say(Mathf.Abs(shares - 1) < .0005f)}");
        IEnumerator Drawn_(string button, int count, bool skip)
        {
            string file = Path.Combine(Progress.Folder, Progress.FileName); File.WriteAllText(file, System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(file), "\"tickets\"\\s*:\\s*\\d+", $"\"tickets\":{count}")); Progress.Reset(); Hud.Open("home"); yield return Calm(); Hud.Open("recruit"); yield return Calm(); bool free = count == 1 && Progress.FreeDraw; tickets = Progress.Tickets; int past = Progress.Drawings.Count; s = touch(button); yield return Calm(); bool ran = Hud.DrawState.runs; int cost = free ? 0 : Amounts.DrawCost(count);
            log.WriteLine($"recruit, {s}: tickets {tickets} to {Progress.Tickets}, {Progress.Drawings.Count - past} new in the history, the scene runs {Say(ran && Progress.Tickets == tickets - cost && Progress.Drawings.Count == Mathf.Min(Amounts.DrawsKept, past + count))}"); yield return shot($"recruit-{count}-light"); if (skip) touch("recruitskip"); float t = Time.realtimeSinceStartup; while (Hud.DrawState.runs && Time.realtimeSinceStartup - t < 25) yield return null; float took = Time.realtimeSinceStartup - t; yield return Calm();
            var end = Hud.DrawState; log.WriteLine($"recruit, {count} drawn{(skip ? ", skipped" : "")}: over after {took:0.0} s, {end.cards} cards, all seen {end.open} {Say(!end.runs && end.cards == count && end.open && took < (skip ? 2 : 20))}"); Large("recruit", "recruitdone"); yield return shot($"recruit-{count}{(skip ? "-skipped" : "")}"); s = touch("recruitdone"); yield return Calm(); log.WriteLine($"recruit, {s}: the draw is put away {Say(Hud.DrawState.cards == 0 && Hud.Page == "recruit")}");
        }
        yield return Drawn_("recruitdraw", 1, false); yield return Drawn_("recruitten", 10, false); yield return Drawn_("recruitten", 10, true);
        // Shop.
        Hud.Open("shop"); yield return Calm(); if (Hud.Drawing) Large("shop", "shopbackarea", "shophome", "shopticket"); else Large("shop", "shopbackarea", "shophome"); yield return shot("shop");
        books = Progress.Books;
        if (!Hud.Drawing) log.WriteLine($"screens, nothing to buy {Say(!Hud.Seen("shopbook") && !Hud.Seen("shopticket"))}"); else if (Amounts.FreeUpgrades) log.WriteLine($"screens, no books for sale while upgrades are free {Say(!Hud.Seen("shopbook"))}"); else { coins = Progress.Coins; books = Progress.Books; s = touch("shopbook"); yield return Calm(); log.WriteLine($"screens, {s}: coins {coins} to {Progress.Coins}, books {books} to {Progress.Books} {Say(Progress.Coins == coins - 300 && Progress.Books == books + 1)}"); }
        // Items.
        Hud.Open("items"); yield return Calm(); Large("items", "itemsbackarea", "itemshome", "item0", "item1", "itemgo0"); yield return shot("items");
        if (!Hud.Drawing) { s = touch("item1"); yield return Calm(); Large("items", "itemgo0"); yield return shot("items-books"); s = touch("itemgo0"); yield return Calm(); went = Hud.Page == "chapters"; Hud.Back(); yield return Calm(); log.WriteLine($"screens, {s}, to the story and back: page {Hud.Page} {Say(went && Hud.Page == "items")}"); }
        else { s = touch("item4"); yield return Calm(); Large("items", "itemgo0"); yield return shot("items-shards"); s = touch("itemgo0"); yield return Calm(); went = Hud.Page == "recruit"; touch("recruitbackarea"); yield return Calm(); log.WriteLine($"screens, {s}, to recruit and back: page {Hud.Page} {Say(went && Hud.Page == "items")}"); }
        // Raising, from the page of a hero.
        Hud.Turn(Job.Warrior); yield return Calm(); Large("hero", "raise"); yield return shot("hero-raise"); s = touch("raise"); yield return Calm(); Large("raise", "raisebackarea", "raisehome", "raisedo"); yield return shot("raise");
        int level = Progress.Level(Job.Warrior), price = Progress.RaiseCost(Job.Warrior).coins; coins = Progress.Coins; s = touch("raisedo"); yield return Calm(); log.WriteLine($"screens, {s}: level {level} to {Progress.Level(Job.Warrior)}, coins {coins} to {Progress.Coins} {Say(Progress.Level(Job.Warrior) == level + 1 && Progress.Coins == coins - price)}");
        // The list of heroes and its filter, then the team page: who is in the team is chosen by tapping, where they stand is not chosen.
        var before = Progress.Team; Progress.Team = new Job?[] { Job.Warrior, Job.Knight, Job.Frost, Job.Assassin, Job.Healer };
        string Now() => string.Join(" ", System.Linq.Enumerable.Select(Progress.Team, j => j?.ToString() ?? "-"));
        Hud.Open("heroes"); yield return Calm(); Large("heroes", "backarea", "classall", "classWarrior", "classHealer", "herosort", "teamway", "heroWarrior"); yield return shot("heroes");
        s = touch("classHealer"); yield return Calm(); var only = Hud.Larges("heroes"); log.WriteLine($"heroes, {s}: only the healers {Say(Hud.Seen("heroHealer") && !Hud.Seen("heroWarrior") && only.drawn == only.all)}"); yield return shot("heroes-filtered"); touch("classall"); yield return Calm();
        s = touch("teamway"); yield return Calm(); Large("team", "teambackarea", "cardWarrior", "cardHealer", "pickWarrior", "pickSupporter", "teamset0"); log.WriteLine($"team, {s}: {Now()}, {Progress.Taken} places taken {Say(Progress.Taken == 5)}"); yield return shot("team");
        IEnumerator Picked(string what, string then, int taken) { string x = touch(what); yield return Calm(); log.WriteLine($"team, {x}: {Now()}, {Progress.Taken} places taken {Say(Now() == then && Progress.Taken == taken)}"); }
        yield return Picked("cardKnight", "Warrior - Frost Assassin Healer - -", 4);
        yield return Picked("pickKnight", "Warrior Knight Frost Assassin Healer - -", 5);
        yield return Picked("pickSupporter", "Warrior Knight Frost Assassin Healer Supporter -", 7); yield return shot("team-sisters");          // the two sisters take two places
        yield return Picked("pickGuard", "Warrior Knight Frost Assassin Healer Supporter -", 7);                                              // no room for another one
        yield return Picked("cardSupportermor", "Warrior Knight Frost Assassin Healer - -", 5);
        s = touch("teambackarea"); yield return Calm(); log.WriteLine($"team, {s}: page {Hud.Page} {Say(Hud.Page == "heroes")}");
        Hud.Open("home"); yield return Calm(); log.WriteLine($"team, the field is gone with its page {Say(!GameObject.Find("Team field"))}"); Progress.Team = before;
        // A story fight, lost and then won, by a new player: the hints and the second chapter depend on that. Never on the save of the game itself.
        if (Progress.Folder == null) { log.WriteLine("screens, the story fight: no save of its own WRONG"); yield break; } Progress.Apart(Progress.Folder);
        Hud.Open("home"); yield return Calm(); yield return new WaitForSecondsRealtime(1); var note = Hud.TipState; log.WriteLine($"hint, home: \"{note.words}\", on the glass {Say(note.words != "" && note.inside)}"); yield return shot("hint-home");
        Hud.ChapterBring(0); yield return Calm(); touch("chapter0"); yield return Calm(); touch("chapterfight"); yield return Calm(); if (Hud.Page == "ready") { touch("readyfight"); yield return Calm(); } Large("scene", "sceneskip"); var read = Hud.ScenesRead; float over = Hud.SceneOver();
        log.WriteLine($"scene, before the first fight: page {Hud.Page}, {read.all} scenes, {read.strangers} lines of nobody, the longest line {over:0} past its place {Say(Hud.Page == "scene" && read.all == StoryRun.Chapters && read.strangers == 0 && over <= 0)}");
        log.WriteLine($"scene, moods without a face: {(Hud.Faceless == "" ? "none ok" : Hud.Faceless + ", not judged, the calm face is shown")}");
        yield return new WaitForSecondsRealtime(2); var told = Hud.SceneState; yield return shot("scene-first"); touch("scenenext"); yield return null; yield return null; for (int i = 0; i < 4 && Hud.SceneState.who == ""; i++) { yield return new WaitForSecondsRealtime(1); yield return shot("scene-between"); touch("scenenext"); yield return null; yield return null; } var next = Hud.SceneState; touch("scenenext"); yield return null; yield return null; bool whole = Hud.SceneState.whole && Hud.SceneState.beat == next.beat;
        log.WriteLine($"scene, a tap: line {told.beat} of {told.all}, the next spoken one is {next.beat}, a tap while it is written shows the whole of it {Say(told.whole && next.beat > told.beat && !next.whole && whole)}"); yield return new WaitForSecondsRealtime(.6f); yield return shot("scene-second");
        for (int i = 0; i < 40 && Hud.SceneState.beat < Hud.SceneState.all - 1; i++) { touch("scenenext"); yield return null; yield return null; }
        log.WriteLine($"scene, the last line stands alone {Say(Hud.SceneState.who == "" && Hud.Page == "scene")}"); log.WriteLine($"scene, no Skip on the last line {Say(!Hud.Seen("sceneskip"))}"); yield return new WaitForSecondsRealtime(1); yield return shot("scene-foe"); s = touch("scenenext"); yield return Fight();
        log.WriteLine($"screens, {s}: a story fight {Say(StoryRun.On && StoryRun.Chapter == 0 && Hud.Page == "" && !Fx.Paused)}");
        yield return new WaitForSecondsRealtime(4); note = Hud.TipState; log.WriteLine($"hint, first fight: \"{note.words}\", on the glass {Say(Hero.Auto || note.words != "" && note.inside)}"); yield return shot("hint-fight");
        Hud.Open("pause"); yield return Calm(); yield return shot("pause-story"); log.WriteLine($"story, the first fight is Lin's alone: {Hero.Team.Count} on the field, no way to the team {Say(!Trial.Now.alone || Hero.Team.Count == 1 && Hero.Team[0].job == Job.Warrior && Hud.Seen("heroes"))}"); Hud.Open(""); yield return Calm();
        StoryRun.Lost(); yield return new WaitForSecondsRealtime(2.5f); yield return Calm(); Large("result", "resulthome", "resultheroes", "resultagain"); yield return shot("result-lost");
        s = touch("resultagain"); yield return Fight(); log.WriteLine($"screens, {s}: the fight once more {Say(StoryRun.On && Hud.Page == "")}");
        coins = Progress.Coins; StoryRun.Cleared(StoryRun.Rounds(0)); yield return new WaitForSecondsRealtime(1); yield return Calm(); log.WriteLine($"scene, after the first win: page {Hud.Page} {Say(Hud.Page == "scene")}"); yield return shot("scene-after"); touch("sceneskip"); yield return Calm(); Large("result", "resulthome", "resultagain", "resultnext"); yield return shot("result-won");
        log.WriteLine($"screens, won: coins {coins} to {Progress.Coins}, the second chapter open {Say(Progress.Coins > coins && StoryRun.Won(0) && StoryRun.Open(1) && !StoryRun.On)}");
        foreach (int c in new[] { 1, 2, 6, 7 }) { Hud.ShowScene(c, c == 6); yield return Calm(); yield return new WaitForSecondsRealtime(1.5f); yield return shot("scene-chapter" + (c + 1)); }
        Hud.Open("result"); yield return Calm(); s = touch("resultnext"); yield return Calm(); log.WriteLine($"screens, {s}: page {Hud.Page} {Say(Hud.Page == "chapter")}");
        // Home, and the endless fight again for the checks that follow.
        Hud.Open("home"); yield return Calm(); Arena.Restart(); yield return Fight(); log.WriteLine($"screens, the field of the checks again: the endless fight {Say(!StoryRun.On && Hud.Page == "" && Arena.Round == 1)}"); Hud.Open("pause"); yield return Calm();
        log.WriteLine($"screens, every word is written{(Hud.Unsaid == "" ? "" : ": missing " + Hud.Unsaid)} {Say(Hud.Unsaid == "")}");
    }

    /// <summary>Battery: on every page that covers the fight the camera draws nothing, a still page is drawn about 30 times a second, and both are back in the fight. No finger may be on the glass meanwhile. Begins and ends in the pause menu.</summary>
    static IEnumerator Resting(StringWriter log)
    {
        IEnumerator Calm() { float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t < 2.5f || Hud.Fading && Time.realtimeSinceStartup - t < 8) yield return null; }
        var cam = Camera.main; int held = Frames.Held, mask = cam.cullingMask == 0 ? -1 : cam.cullingMask; Frames.Held = 0; Frames.Apply();
        foreach (string page in new[] { "home", "title", "chapters", "chapter", "recruit", "items", "shop", "missions", "mail", "raise", "pause", "settings", "legend", "help", "heroes", "hero", "skill", "card", "news", "pause" })
        {
            Hud.Open(page); yield return Calm(); int cards = page is "home" or "title" or "heroes" or "hero" or "recruit" or "raise" ? Hud.Films(page).cards : 0, want = cards > 0 ? 1 : Mathf.Max(1, Application.targetFrameRate / 30), every = UnityEngine.Rendering.OnDemandRendering.renderFrameInterval;
            log.WriteLine($"battery, page {page}: the camera draws {(cam.cullingMask == 0 ? "nothing" : "the fight")}, every {every}. picture of {Application.targetFrameRate} a second is drawn, {cards} moving cards {Say(Hud.Page == page && cam.cullingMask == 0 && every == want)}");
        }
        Hud.Open(""); yield return null; yield return null;
        log.WriteLine($"battery, back in the fight: the camera draws {(cam.cullingMask == 0 ? "nothing" : "the fight")}, every {UnityEngine.Rendering.OnDemandRendering.renderFrameInterval}. picture {Say(cam.cullingMask != 0 && (mask == -1 || cam.cullingMask == mask) && UnityEngine.Rendering.OnDemandRendering.renderFrameInterval == 1)}");
        Frames.Held = held; Frames.Apply(); Hud.Open("pause"); yield return Calm();
    }

    /// <summary>The help book: from the menu, every category and every entry with its picture and no text cut off, its special cases as the large card and back, a word box that opens its entry, and back to the menu. Begins and ends in the pause menu.</summary>
    static IEnumerator Manual(StringWriter log, Func<Texture2D, float> mean, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Calm() { yield return null; for (int i = 0; i < 200 && Hud.Fading; i++) yield return null; for (int i = 0; i < 40; i++) yield return null; }
        // A finger down and up again without moving: the rows of a list act only then.
        string Press(string name)
        {
            var e = new PointerEventData(EventSystem.current) { position = Hud.Where(name), pointerId = 1 }; var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(e, hits); if (hits.Count == 0) return name + ": nothing there";
            var on = ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, e, ExecuteEvents.pointerDownHandler); if (on) { ExecuteEvents.Execute(on, e, ExecuteEvents.pointerUpHandler); ExecuteEvents.Execute(on, e, ExecuteEvents.pointerClickHandler); }
            return name + (on && on.GetComponent<Tap>() ? ": ok" : ": no button");
        }
        string Cut() { var cut = Hud.HelpCut(); return cut.Count == 0 ? "nothing cut ok" : "cut " + string.Join(" / ", cut) + " WRONG"; }
        // Every place to touch is at least Hud.Touch each way (48 dp), a row of the list at least Hud.TouchRow, and none lies over another.
        string Taps()
        {
            var taps = Hud.HelpTaps(); string bad = "";
            for (int i = 0; i < taps.Count; i++)
            {
                var a = Hud.Area(taps[i].name); float least = taps[i].name.StartsWith("chapter") || taps[i].name.StartsWith("entry") ? Hud.TouchRow : Hud.Touch;
                if (Mathf.Min(a.width, a.height) < least * Hud.Unit - .5f) bad += $" {taps[i].name} {a.width / Hud.Unit:0} x {a.height / Hud.Unit:0};";
                var s = taps[i].seen; var inner = Rect.MinMaxRect(s.xMin + 1, s.yMin + 1, s.xMax - 1, s.yMax - 1); for (int k = i + 1; k < taps.Count; k++) if (inner.width > 0 && inner.height > 0 && taps[k].seen.width > 2 && taps[k].seen.height > 2 && inner.Overlaps(taps[k].seen)) bad += $" {taps[i].name} over {taps[k].name};";
            }
            return $"{taps.Count} places to touch{(bad == "" ? ", all large enough ok" : bad + " WRONG")}";
        }
        // The list at the left is pushed until this row is in sight.
        IEnumerator Bring(string row) { Hud.HelpBring(row); yield return null; yield return null; }
        bool Seen(string name) { var v = Hud.Area("helprail"); var r = Hud.Area(name); return r.yMin >= v.yMin - 1 && r.yMax <= v.yMax + 1; }
        yield return Calm(); string s = ""; yield return Watch(log, "menu to the help book", mean, 0, () => s = touch("help")); yield return Calm(); var h = Hud.Helped;
        log.WriteLine($"help, {s}: page {Hud.Page}, {h.chapters} categories {Say(Hud.Page == "help" && h.chapters == 9 && h.at == 0)}, {Cut()}, {Taps()}"); if (Hud.Page != "help") yield break;
        yield return shot("help-start");
        bool parted = false, worded = false;
        for (int i = 0; i < h.chapters; i++)
        {
            if (i > 0) { yield return Bring("chapter" + i); s = Press("chapter" + i); yield return Calm(); }
            var c = Hud.Helped; log.WriteLine($"help, {c.title}: {c.cards} entries {Say(c.at == i && c.cards > 0)}{(i > 0 ? ", " + s : "")}");
            for (int k = 0; k < c.cards; k++)
            {
                if (k > 0) { yield return Bring("entry" + k); s = Press("entry" + k); yield return Calm(); }
                var shown = Hud.HelpShown; log.WriteLine($"help, {shown.entry}: {Say(shown.part == 0)}, chosen row in sight {Say(Seen("entry" + k))}, {Cut()}, {Taps()}{(k > 0 ? ", " + s : "")}"); yield return shot($"help-{i}-{k}");
                for (int n = 1; n <= shown.parts; n++)
                {
                    s = Press("part" + n); yield return Calm(); var at = Hud.HelpShown; log.WriteLine($"help, {s}: {at.entry} part {at.part} {Say(at.part == n)}, {Cut()}, {Taps()}"); yield return shot($"help-{i}-{k}-{n}");
                    if (!parted) { parted = true; Hud.Back(); yield return Calm(); log.WriteLine($"help, the back key from a special case: page {Hud.Page} {Say(Hud.Page == "help" && Hud.HelpShown.part == 0)}"); }
                    else { s = Press("part0"); yield return Calm(); log.WriteLine($"help, {s}: the entry is large again {Say(Hud.HelpShown.part == 0)}"); }
                }
                if (!worded && !Hud.Area("term0").size.Equals(Vector2.zero))
                {
                    worded = true; string was = Hud.HelpShown.entry; s = Press("term0"); yield return Calm(); log.WriteLine($"help, the first word box, {s}: from {was} to {Hud.HelpShown.entry} {Say(Hud.HelpShown.entry != was)}");
                    yield return Bring("chapter" + i); if (Hud.Helped.at != i) { Press("chapter" + i); yield return Calm(); }
                }
            }
        }
        log.WriteLine($"help, a special case and a word box were met {Say(parted && worded)}");
        yield return Watch(log, "help book to menu", mean, 0, () => s = touch("helpback")); yield return Calm(); log.WriteLine($"help, {s}: page {Hud.Page} {Say(Hud.Page == "pause")}");
    }

    /// <summary>The playground: from the menu, both designed heroes and the plain model, each board with a picture and nothing outside its place or over something else, a plain tap on buttons and the switch that goes on, and back to the fight. Begins and ends in the pause menu; the round begins anew.</summary>
    static IEnumerator Yard(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Until(Func<bool> done, float seconds) { float t = Time.realtimeSinceStartup; while (!done() && Time.realtimeSinceStartup - t < seconds) yield return null; }
        IEnumerator There(Job job, bool plain) { yield return null; yield return Until(() => Hud.Page == "play" && Playground.Plain == plain && (plain || Playground.Who == job) && Hero.Team.Count > 0, 10); yield return Until(() => !Hud.Fading, 5); for (int i = 0; i < 60; i++) yield return null; }
        IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        // A finger down and up again without moving, as the screen sends it.
        string Press(string name)
        {
            var e = new PointerEventData(EventSystem.current) { position = Hud.Where(name), pointerId = 1 }; var hits = new List<RaycastResult>(); EventSystem.current.RaycastAll(e, hits); if (hits.Count == 0) return name + ": nothing there";
            var on = ExecuteEvents.ExecuteHierarchy(hits[0].gameObject, e, ExecuteEvents.pointerDownHandler); if (on) { ExecuteEvents.Execute(on, e, ExecuteEvents.pointerUpHandler); ExecuteEvents.Execute(on, e, ExecuteEvents.pointerClickHandler); }
            return name + (on && on.GetComponent<Tap>() ? ": ok" : ": no button");
        }
        // The names of the rows of the list on this board.
        var rows = new HashSet<string>();
        // A move of the list: its tab is opened and its row brought into sight first.
        IEnumerator Bring(string move) { Hud.PlayTab(move); yield return Frames(3); }
        // Every place to touch is at least Hud.Touch each way (48 dp), a row of the list at least Hud.TouchRow, and none lies over another.
        IEnumerator Look(string who, string name)
        {
            yield return Frames(20); var taps = Hud.PlayTaps(); string bad = "";
            for (int i = 0; i < taps.Count; i++)
            {
                var a = Hud.Area(taps[i].name); float least = rows.Contains(taps[i].name) ? Hud.TouchRow : Hud.Touch; if (Mathf.Min(a.width, a.height) < least * Hud.Unit - .5f) bad += $" {taps[i].name} {a.width / Hud.Unit:0} x {a.height / Hud.Unit:0};";
                var s = taps[i].seen; var inner = Rect.MinMaxRect(s.xMin + 1, s.yMin + 1, s.xMax - 1, s.yMax - 1); for (int k = i + 1; k < taps.Count; k++) if (inner.width > 0 && inner.height > 0 && taps[k].seen.width > 2 && taps[k].seen.height > 2 && inner.Overlaps(taps[k].seen)) bad += $" {taps[i].name} over {taps[k].name} ({s} and {taps[k].seen});";
                var p = Hud.Area("playpanel"); if (s.xMin > p.xMin && (s.yMin < p.yMin - 1 || s.yMax > p.yMax + 1 || s.xMax > p.xMax + 1)) bad += $" {taps[i].name} past the board;";
            }
            log.WriteLine($"playground screen, {who}, {name}: {taps.Count} places to touch{bad} {Say(bad == "" && taps.Count > 12)}"); yield return shot($"play-{who}-{name}");
        }
        // The hero and the dummies are seen: every standing fighter is left of the panel, at the start of each number of dummies.
        IEnumerator Sight(string who, string what)
        {
            yield return Frames(5); float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t < 3) yield return null;          // the camera glides there
            float edge = Hud.Area("playpanel").xMin; string bad = ""; int seen = 0;
            foreach (var f in Fighter.All) if (f.Alive) { seen++; float x = Camera.main.WorldToScreenPoint(f.transform.position).x; if (x < 0 || x > edge) bad += $" {f.name} at {x:0};"; }
            log.WriteLine($"playground screen, {who}, {what}: {seen} in sight left of {edge:0}{bad} {Say(bad == "" && seen > 0)}");          // dummies that fight back may knock the others down
        }
        int round = Mathf.Max(1, Arena.Round), best = Arena.Best; bool auto = Hero.Auto; float speed = Fx.Speed; string s = touch("playground");
        yield return Until(() => Playground.On && Hud.Page == "play", 10); log.WriteLine($"playground screen, {s}: page {Hud.Page} {Say(Playground.On && Hud.Page == "play")}"); if (!Playground.On) yield break;
        yield return Frames(30); log.WriteLine($"battery, playground: every picture drawn and the fight seen {Say(UnityEngine.Rendering.OnDemandRendering.renderFrameInterval == 1 && Camera.main && Camera.main.cullingMask != 0)}");
        foreach (var (job, plain) in new[] { (Job.Warrior, false), (Job.Healer, false), (Job.Warrior, true) })
        {
            string who = plain ? "Common" : job.ToString();
            yield return There(Playground.Who, Playground.Plain);
            if (plain ? !Playground.Plain : Playground.Who != job || Playground.Plain) { touch("playpick"); yield return Frames(3); yield return shot($"play-{who}-who"); touch(plain ? "playcommon" : "play" + job); }
            yield return There(job, plain);
            var list = Playground.Actions(job); var skills = list.FindAll(a => a.group == Playground.Group.Skills); var moves = list.FindAll(a => a.group == Playground.Group.Moves);
            rows.Clear(); foreach (var a in list) if (a.group != Playground.Group.Dummies) { rows.Add("act:" + a.name); rows.Add("tip:" + a.name); } log.WriteLine($"playground screen, {who}, moves without a line that fits: {(Hud.PlayMute == "" ? "none" : Hud.PlayMute)} {Say(Hud.PlayMute == "")}");
            IEnumerator Free() { yield return Until(() => moves[0].can(), 25); }
            log.WriteLine($"playground screen, {who}: page {Hud.Page}, {skills.Count} skills, {moves.Count} moves {Say(Hud.Page == "play" && Playground.Plain == plain && moves.Count > 0 && skills.Count == (plain ? 0 : 4))}");
            // The numbers of dummies, first standing still from their places, then fighting back.
            IEnumerator Choose(string from, string what) { Press(from); yield return Frames(3); Press("act:" + what); yield return Frames(3); }
            Press("playdummies"); yield return Frames(10); yield return shot($"play-{who}-dummies"); Press("playdummies"); yield return Frames(3);
            foreach (string many in new[] { "One", "Three", "Eight" }) { yield return Choose("playdummies", many); yield return Sight(who, many + ", stand still"); }
            yield return Choose("playmood", "Fight back"); foreach (string many in new[] { "Eight", "Three", "One" }) { yield return Choose("playdummies", many); yield return Sight(who, many + ", fight back"); }
            yield return Choose("playmood", "Stand still"); yield return Frames(20);
            var tabs = new List<string>(); foreach (var a in list) if (a.tab != null && !tabs.Contains(a.tab)) tabs.Add(a.tab);
            for (int i = 0; i < tabs.Count; i++) { s = Press("playtab" + i); yield return Look(who, tabs[i]); var last = list.FindLast(a => a.tab == tabs[i]); yield return Bring(last.name); var row = Hud.Area("act:" + last.name); var keys = Hud.Area("playslow"); log.WriteLine($"playground screen, {who}, {s}, the last row {last.name} in sight {Say(row.yMin >= keys.yMax - 1)}"); yield return shot($"play-{who}-{tabs[i]}-end"); }
            // A tap on the row of a skill opens its whole text, the same again closes it.
            foreach (var skill in skills) { yield return Bring(skill.name); s = Press("tip:" + skill.name); yield return Frames(5); var open_ = Hud.PlayTip; yield return shot($"play-{who}-tip-{skill.name}"); Press("tip:" + skill.name); yield return Frames(3); log.WriteLine($"playground screen, {who}, {s}: its text {open_.row == "tip:" + skill.name || open_.row == skill.name}, inside and beside the board {open_.inside}, closed again {Say(open_.row == skill.name && open_.inside && Hud.PlayTip.row == "")}"); }
            // A plain tap on the play button of every skill and on the first move.
            foreach (var skill in skills) { yield return Free(); yield return Bring(skill.name); s = Press("act:" + skill.name); yield return null; log.WriteLine($"playground screen, {who}, {s}: it runs {Say(Playground.Busy)}"); }
            yield return Free(); yield return Bring(moves[0].name); s = Press("act:" + moves[0].name); yield return null; log.WriteLine($"playground screen, {who}, tap on {moves[0].name}, {s}: it runs {Say(Playground.Busy)}"); yield return Look(who, "picked");
            // The switch that goes on: a tapped move runs a second time by itself.
            yield return Free(); s = Press("playrepeat"); yield return null; bool looping = Playground.Repeat; Press("act:" + moves[0].name); int runs = 0; bool was = false; for (float t = Time.time; Time.time - t < 40 && runs < 2;) { if (Playground.Busy && !was) runs++; was = Playground.Busy; yield return null; } Press("playrepeat"); yield return null;
            log.WriteLine($"playground screen, {who}, {s}: on {looping}, came {runs} times, off again {Say(looping && runs >= 2 && !Playground.Repeat)}"); yield return Free();
            yield return Choose("playdummies", "Three"); yield return Frames(20); log.WriteLine($"playground screen, {who}, three from the list: {Foe.Left} dummies {Say(Foe.Left == 3)}"); yield return Choose("playdummies", "One"); yield return Frames(20);
            s = Press("playslow"); yield return null; float slow = Playground.Speed; Press("playslow"); Press("playslow"); yield return null; log.WriteLine($"playground screen, {who}, {s}: speed {slow}, after two more {Playground.Speed} {Say(slow < .9f && Playground.Speed > .9f)}");
        }
        s = touch("playback"); yield return Until(() => !Playground.On && Hero.Team.Count == 5 && Arena.Round >= round, 10); yield return Until(() => !Hud.Fading, 5); for (int i = 0; i < 30; i++) yield return null;          // the round counts up a moment after the new start
        log.WriteLine($"playground screen, {s}: back in round {Arena.Round} of {round}, best {Arena.Best} of {best}, team of {Hero.Team.Count} {Say(!Playground.On && Arena.Round == round && Arena.Best == best && Hero.Team.Count == 5)}");
        Hero.Auto = auto; Fx.Speed = speed; Hud.Open("pause"); yield return Until(() => !Hud.Fading, 5); yield return null; log.WriteLine($"playground screen, the menu again {Say(Hud.Page == "pause" && Fx.Paused)}");
    }

    /// <summary>The notice of a new version, played by Logs/update.txt: there on the menu, loads, can be installed, gone in the fight. Begins and ends in the pause menu.</summary>
    static IEnumerator Notice(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Until(Func<bool> done, float seconds) { float t = Time.realtimeSinceStartup; while (!done() && Time.realtimeSinceStartup - t < seconds) yield return null; }
        if (Updates.Now == Updates.Step.None) { log.WriteLine($"notice: nothing new, not judged; seen {Hud.Noted.seen} {Say(!Hud.Noted.seen)}"); yield break; }
        yield return Until(() => Hud.Noted.seen, 2); var n = Hud.Noted; log.WriteLine($"notice: \"{n.words}\" {Say(n.seen && n.inside)}"); yield return shot("notice");
        if (Updates.Now is Updates.Step.Offer or Updates.Step.Failed) { string s = touch("pauseUpdate"); yield return Until(() => Updates.Share > .3f || Updates.Now != Updates.Step.Loading, 8); yield return Until(() => false, .3f); n = Hud.Noted; log.WriteLine($"notice, {s}: \"{n.words}\" {Say(Updates.Now is Updates.Step.Loading or Updates.Step.Failed)}"); yield return shot("notice-load"); }
        string all = touch("pauseNews"); yield return null; string there = Hud.Page; yield return Until(() => !Hud.Fading, 2); touch("newsback"); yield return Until(() => !Hud.Fading, 2); log.WriteLine($"notice, all changes, {all}: page {there} {Say(there == "news" || Updates.Missed.Count == 0)}, back to {Hud.Page} {Say(Hud.Page == "pause")}");
        Hud.Open(""); yield return Until(() => !Hud.Fading, 2); yield return null; bool none = !Hud.Noted.seen; Hud.Open("pause"); yield return Until(() => !Hud.Fading, 2); yield return null; log.WriteLine($"notice, in the fight: none {Say(none)}");
    }

    /// <summary>The patch notes. First the real ones of the game: without any there is no way to the page. Then fourteen played versions: page, tickets, all changes, the sheet after an update. What the player has seen is not touched. Begins and ends in the pause menu.</summary>
    static IEnumerator Patch(StringWriter log, Func<Texture2D, float> mean, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Calm() { yield return null; for (int i = 0; i < 200 && Hud.Fading; i++) yield return null; for (int i = 0; i < 40; i++) yield return null; }
        yield return Calm(); var n = Hud.Newest; log.WriteLine($"notes: {Notes.All.Count} versions in the game, way to them {(n.way ? "there" : "hidden")} {Say(n.way == Notes.All.Count > 0)}, no sheet during checks {Say(!n.sheet)}, notice of a new version {(Updates.Now == Updates.Step.None ? "silent" : "plays " + Updates.Now)}, seen {Hud.Noted.seen} {Say(Hud.Noted.seen == (Updates.Now != Updates.Step.None))}");
        foreach (var v in Notes.All) if (v.lines.Count == 0 || v.lines.Exists(l => l.Length > 120)) log.WriteLine($"notes, version {v.name}: no changes, or one above 120 letters WRONG");
        const string Long = "- The bottom row is calmer to read, the signs of all states stand in a line of their own, and a long press explains it now"; string text = "# 14 1.14\n- One\n- Two\n- Three\n- Four\n- Five\n# 13 1.13\n"; for (int i = 0; i < 6; i++) text += Long + "\n"; for (int i = 12; i > 0; i--) text += $"# {i} 1.{i}\n- One\n" + (i == 12 ? "- Two\n- Three\n" : ""); var play = Notes.Read(text);
        Hud.Play(play); yield return null; string s = "", more = ""; yield return Watch(log, "menu to the notes", mean, 0, () => s = touch("whatsnew")); yield return Calm(); n = Hud.Newest;
        log.WriteLine($"notes, {s}: page {Hud.Page}, {n.tickets} versions, version {n.build} {Say(Hud.Page == "news" && n.tickets == 14 && n.fits)}"); yield return shot("notes");
        Hud.Choose(13); yield return Calm(); n = Hud.Newest; log.WriteLine($"notes, the longest version: {n.lines} changes, end at {n.low:0} of {Hud.PageH:0} {Say(n.build == 13 && n.lines == 6)}"); yield return shot("notes-all");
        more = touch("newsupdate"); yield return Calm(); log.WriteLine($"notes, {more}: {Updates.Checked}, {Updates.Now} {Say(Updates.Checked != Updates.Answer.NotYet || Updates.Now != Updates.Step.None)}"); yield return shot("notes-check");
        Hud.Choose(1); yield return Calm(); n = Hud.Newest; log.WriteLine($"notes, the oldest version: {n.lines} change {Say(n.build == 1 && n.lines == 1)}"); s = touch("newsback"); yield return Calm(); log.WriteLine($"notes, {s}, page {Hud.Page} {Say(Hud.Page == "pause")}");
        yield return Watch(log, "sheet after an update", mean, 0, () => Hud.Sheeted(play[1])); yield return Calm(); n = Hud.Newest; log.WriteLine($"notes, sheet: there {n.sheet}, fits {n.fits} {Say(n.sheet && n.fits)}"); yield return shot("notes-sheet");
        yield return Watch(log, "sheet closed", mean, 0, () => s = touch("gotit")); yield return Calm(); log.WriteLine($"notes, {s}: sheet gone {Say(!Hud.Newest.sheet)}, still in the menu {Say(Hud.Page == "pause")}"); Hud.Play(null); yield return null;
    }

    /// <summary>The large card that moves: comes over the drawing, goes on, also while the time of the game stands still, is the only one, and is gone from the memory after the page. Begins and ends on the page of a hero.</summary>
    static IEnumerator Moving(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Until(Func<bool> done, float seconds) { float t = Time.realtimeSinceStartup; int i = 0; while (!done() && (Time.realtimeSinceStartup - t < seconds || i < 30)) { i++; yield return null; } }
        if (!Hud.Lively) { foreach (var job in Hud.Heroes) { Hud.Turn(job); yield return null; } for (int i = 0; i < 30; i++) yield return null; var none = Hud.Films("hero"); log.WriteLine($"moving card: switched off (Hud.Lively), the drawing stays, in memory {none.held} {Say(none.file == "" && none.held == 0)}"); yield break; }
        foreach (var job in Hud.Heroes)
        {
            Hud.Turn(job); yield return null; var f = Hud.Films("hero"); if (f.file == "") { log.WriteLine($"moving card, {Hud.Shown}: none, the drawing stays{(Hud.Broken == "" ? "" : ", failed: " + Hud.Broken + " WRONG")}"); continue; }
            float t = Time.realtimeSinceStartup; yield return Until(() => Hud.Films("hero").seen == 1, 6); t = Time.realtimeSinceStartup - t; f = Hud.Films("hero"); long at = f.frame; yield return Until(() => Hud.Films("hero").frame > at + 5, 3); long then = Hud.Films("hero").frame; yield return Until(() => Hud.Films("hero").held == 1 && !Hud.Fading, 3); f = Hud.Films("hero"); float off = Hud.Unlike();
            log.WriteLine($"moving card, {Hud.Shown}: {f.file}, over the drawing after {t:0.0} s, picture {at} then {then}, time scale {Time.timeScale}, in memory {f.held}, {off:0.0} of 255 from the drawing{(Hud.Broken == "" ? "" : ", failed: " + Hud.Broken)} {Say(f.seen == 1 && then > at && f.held == 1 && off is >= 0 and < 9)}");
            // Four moments, one of them with shut eyes, to compare with the pictures of the designer.
            for (int i = 0; i < 4; i++) { Hud.Freeze(new[] { job == Job.Healer ? .0833f : .3333f, job == Job.Healer ? .3333f : .2278f, .5833f, .8333f }[i]); yield return null; yield return null; yield return shot($"moving-{Hud.Shown}-{i}"); } Hud.Freeze(-1);
        }
        // All heroes in the row, together.
        touch("back"); yield return null; int could = Hud.Films("heroes").could; yield return Until(() => { var x = Hud.Films("heroes"); return !Hud.Fading && x.seen == could && x.held == could; }, 8); var g = Hud.Films("heroes"); float worst = Hud.Unlike(); yield return Until(() => false, 1.4f);          // until the last one has stopped waiting
        yield return shot("row-moving-0"); var one = Hud.Copies(); float half = Time.realtimeSinceStartup; yield return Until(() => false, .5f); half = Time.realtimeSinceStartup - half; var two = Hud.Copies(); yield return shot("row-moving-1"); string said = ""; int moving = 0;
        for (int i = 0; i < one.Count && i < two.Count; i++) { float sum = 0; for (int k = 0; k < one[i].copy.Length; k++) { Color32 p = one[i].copy[k], q = two[i].copy[k]; sum += Mathf.Abs(p.r - q.r) + Mathf.Abs(p.g - q.g) + Mathf.Abs(p.b - q.b); } sum /= one[i].copy.Length * 3; long drawn = two[i].count - one[i].count; if (sum > .3f && drawn > 0) moving++; said += $" {one[i].file} {sum:0.0} of 255, {drawn} pictures;"; }
        log.WriteLine($"moving row: {g.cards} of {g.could} cards, all seen {Say(g.seen == g.could && g.cards == g.could)}, first picture at most {worst:0.0} of 255 from the drawing {Say(g.could == 0 || worst is >= 0 and < 9)}, moving {moving} {Say(moving == g.could)}, after {half:0.00} s changed by:{said} blinks {Hud.Blinks():0.00} s apart{(Hud.Broken == "" ? "" : ", failed: " + Hud.Broken + " WRONG")}");
        var cost = Hud.Cost(); var full = Hud.Weight(); log.WriteLine($"moving row: {cost.card:0.00} ms of the processor for one card, at most {cost.most} cards for a picture of the screen, so {cost.card * Mathf.Min(cost.most, Mathf.Max(1, g.cards)):0.00} ms; in memory {full.pictures} pictures, {full.nets} nets, {full.layers} packed layers, {full.mb:0.0} MB");
        Hud.Open("pause"); yield return Until(() => !Hud.Fading && Hud.Films("pause").held == 0, 3); yield return null; yield return null; var left = Hud.Weight(); log.WriteLine($"moving row, after closing: cards {Hud.Films("pause").held}, pictures {left.pictures}, nets {left.nets}, packed layers {left.layers}, {left.mb:0.0} MB {Say(Hud.Films("pause").held == 0 && left.pictures + left.nets + left.layers == 0)}"); Hud.Open("hero"); yield return null;
    }

    /// <summary>The pages come and go without a flash: every way between them, in the evening and at night, and every weather after the other behind the menu; how much the brightness changes at most from one picture to the next. The fight stands still meanwhile. Begins and ends in the pause menu. About 12 s.</summary>
    static IEnumerator Soft(StringWriter log, Func<Texture2D, float> mean, Func<string, string> touch)
    {
        int sky = Weather.Kind; string[] way = { "", "pause", "heroes", "hero", "next", "heroes", "", "pause" };
        foreach (int kind in new[] { 0, 4 })
        {
            Weather.Set(kind); Hud.Open(""); Fx.Paused = true; for (int i = 0; i < 40; i++) yield return null; Hud.Open("pause"); for (int i = 0; i < 40; i++) yield return null;
            foreach (string to in way)
            {
                string from = Hud.Page; yield return Watch(log, $"{Weather.Names[kind]}, {(from == "" ? "fight" : from)} to {(to == "" ? "fight" : to)}", mean, 0, () => { if (to == "next") { var all = Hud.Heroes; Hud.Turn(all[(all.IndexOf(Hud.Shown) + 1) % all.Count]); } else Hud.Open(to); Fx.Paused = true; });
            }
        }
        // From night to evening, through all of them, from snow back to night; then two quickly after each other.
        foreach (int k in new[] { 0, 1, 2, 3, 4, 3, 0 }) { string from = Weather.Names[Weather.Kind], said = ""; touch("weather"); yield return null; yield return null; yield return Watch(log, $"menu, {from} to {Weather.Names[k]}", mean, 0, () => said = touch("weather" + k)); if (Weather.Kind != k) log.WriteLine($"soft, {said}: weather is {Weather.Names[Weather.Kind]} WRONG"); }
        touch("weather"); yield return null; yield return null; yield return Watch(log, "menu, two weathers at once", mean, 0, () => { touch("weather3"); Hud.PickWeather(4); });
        Weather.Set(sky); Hud.Open("pause"); yield return null;
    }

    /// <summary>Does something and watches the brightness until no page moves any more, but at least so many pictures.</summary>
    public static IEnumerator Watch(StringWriter log, string name, Func<Texture2D, float> mean, int least, Action act)
    {
        var end = new WaitForEndOfFrame(); var photo = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); yield return end; float first = mean(photo), last = first, worst = 0; int at = 0, n = 0, still = 0; act();
        string all = $"{first:0}"; while (n < 120 && (n < least || still < 3)) { yield return end; n++; float now = mean(photo), jump = Mathf.Abs(now - last); if (jump > worst) { worst = jump; at = n; } last = now; all += $" {now:0}"; still = Hud.Fading ? 0 : still + 1; }
        log.WriteLine($"soft, {name}: {first:0} to {last:0} of 255 in {n} pictures, greatest change between two {worst:0.0} (picture {at}) {Say(worst <= 8 && Mathf.Min(first, last) > 8 && still >= 3)}"); if (worst > 8) log.WriteLine("  brightness of all pictures: " + all); UnityEngine.Object.Destroy(photo);
    }
}
