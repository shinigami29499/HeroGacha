using System.Collections;
using System.IO;
using UnityEngine;

/// <summary>Only for looking (Autopilot, command "film"): Lin in the demo playground, seen by the camera of the game (with the word "side" among the names: everything a second time, level with her hips, straight from the side), 30 pictures a second cut out around her. Standing, running in eight directions out of the stance, and the moves below (and, only when asked for by name, "Light hit", "Block stance", "Hit from behind" and "pace 3.6" for any speed), first facing right, then facing left. Every scene has a folder of its own, so ffmpeg can make a film of each. "film Attack 1,Dome breaks": only these, by the names of the playground buttons, and "Stand".
/// More words among the names: "healer": Celestia instead of Lin, with Lin as her ally; "lielle": Lielle; "suyin": the second assassin; "isveig", "nashira", "severine", "suyin" and "reinhart": those heroes; "evamor": both sisters, cut out around the middle between them, and with "eva" or "mor" around one of them, with "wide" the nearest enemy too; "ally": cut out around that ally; "hard": every blow by hand looks like a critical one, the damage stays; "wide": the whole height of the picture, around the middle between the two. "film healer,wide,Third Light".
/// "level0" through "level3": temporary graphics level for move captures. Evamor-only names: "shared healing", and "wolf", "angel" (spear) or "bow" followed by "fall" or "reactions".</summary>
public static class FilmCheck
{
    static readonly string[] Moves = { "Attack 1", "Attack 2", "Flying knee", "Evade and counter", "Block and counter", "Heavy hit", "Throw", "Dome breaks" };
    static readonly string[] Hers = { "Stand", "Walk", "Holy shot", "Staff push", "Third Light", "Sanctuary", "Heavy hit", "Slam", "Get up" };

    static bool Ending(string x) => x.Equals("won", System.StringComparison.OrdinalIgnoreCase) || x.Equals("lost", System.StringComparison.OrdinalIgnoreCase);
    static bool Whole(string x) => Chapter(x) >= 0 || Ending(x) || x.Equals("field", System.StringComparison.OrdinalIgnoreCase) || x.Equals("domes", System.StringComparison.OrdinalIgnoreCase) || Levels(x) || Squad(x) > 0;
    // "squad": the first round with the Bright Guard; "squad 9": that round. 0: another word.
    static int Squad(string x) => x.Equals("squad", System.StringComparison.OrdinalIgnoreCase) ? Foe.WatchFrom : x.StartsWith("squad ", System.StringComparison.OrdinalIgnoreCase) && int.TryParse(x.Substring(6), out int n) ? n : 0;
    static bool Levels(string x) => x.Equals("levels", System.StringComparison.OrdinalIgnoreCase);
    static bool TakeWord(ref string[] words, string word) { int had = words.Length; words = System.Array.FindAll(words, x => !x.Equals(word, System.StringComparison.OrdinalIgnoreCase)); return words.Length < had; }

    // The same five in every film, whoever the player has: four of Lin and Celestia; with the word "lielle" beside a chapter or the field two of Lielle in place of two of Lin, with "evamor" Evamor in the first place. false: back to the team of the game.
    static Job[] mix; static bool hers, two;
    static void Five(bool on) { if (on && mix == null) { mix = Arena.Mix; Arena.Mix = new[] { two ? Job.Supporter : Job.Warrior, Job.Warrior, hers ? Job.Assassin : Job.Warrior, hers ? Job.Assassin : Job.Warrior, Job.Healer }; } else if (!on && mix != null) { Arena.Mix = mix; mix = null; } Arena.Mixed = on; }

    // "chapter 6" .. : 0 to 7, otherwise -1.
    static int Chapter(string x) => x.StartsWith("chapter ", System.StringComparison.OrdinalIgnoreCase) && int.TryParse(x.Substring(8), out int n) && n >= 1 && n <= StoryRun.Chapters ? n - 1 : -1;

    /// <summary>With the word "blessings": twice in it three blessings are offered and the suggested one is taken. "chapter 6", "chapter 8": the fight with the rules of that chapter as the player sees it, 25 s with 15 pictures a second, without a story fight, so nothing is won or saved. Chapter 8 begins with the round of the giant.</summary>
    static IEnumerator Story(string folder, StringWriter log, int chapter)
    {
        int best = Arena.Best, sky = Weather.Kind, shot = 0; bool auto = Hero.Auto, plain = Hero.Plain; float speed = Fx.Speed; var places = Formation.Saved(); var end = new WaitForEndOfFrame(); string name = "chapter " + (chapter + 1), into = folder + "/" + name; Directory.CreateDirectory(into);
        Time.captureFramerate = 60; Formation.Restore(new int[5]); Random.InitState(7); Trial.Filmed = chapter; Five(true); Arena.Restart(); yield return null; yield return null; Hero.Auto = true; Hero.Plain = false; Fx.Speed = 1; Weather.Set(0); Weather.Hold();
        for (int i = 0; i < 1200 && !Arena.Fighting; i++) yield return null;
        if (Trial.Now.eater) { Arena.Return(Amounts.GiantEvery); yield return null; yield return null; for (int i = 0; i < 1200 && !Arena.Fighting; i++) yield return null; }
        log.WriteLine($"{name}: round {Arena.Round}, {Hero.Team.Count} heroes, story fight {(StoryRun.On ? "runs WRONG" : "does not run ok")}, rules {(Trial.Now == Trial.Of(chapter) ? "ok" : "WRONG")}");
        int step = 0; var heard = new StringWriter(); void Hear(string what, float pitch, float loud) => heard.WriteLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}|{1}|{2:0.000}|{3:0.0000}", step, what, pitch, loud)); Sound.Played += Hear;          // in sixtieths of a second, for Tools/listen.py
        for (int i = 0; i < 1500; i++)
        {
            step = i;
            yield return end;
            if (i % 4 == 0) { var all = ScreenCapture.CaptureScreenshotAsTexture(2); File.WriteAllBytes($"{into}/{shot++:000}.jpg", all.EncodeToJPG(92)); Object.Destroy(all); }
            yield return null;
        }
        Sound.Played -= Hear; File.WriteAllText(into + "/sounds.txt", heard.ToString());
        log.WriteLine($"{name}: {shot} pictures"); Trial.Filmed = -1; Five(false); Weather.Free(); Formation.Restore(places); Arena.Forget(best); Hud.SetAuto(auto); Hero.Plain = plain; Fx.Speed = speed; Weather.Set(sky); Time.captureFramerate = 0; Arena.Restart(); yield return null; yield return null;
    }

    /// <summary>"field": the first round as it is played, five heroes and six enemies, the whole picture as the player sees it, 15 s with 30 pictures a second. Can one still tell who is who? "domes": the same round, but two of Lin stand so close that their Fire Domes overlap, a third beside them; after 3 s one dome bursts. Afterwards everything is as it was.</summary>
    static IEnumerator Field(string folder, StringWriter log, bool domes)
    {
        int best = Arena.Best, sky = Weather.Kind, shot = 0; bool auto = Hero.Auto, plain = Hero.Plain; float speed = Fx.Speed; var places = Formation.Saved(); var end = new WaitForEndOfFrame(); string name = domes ? "domes" : "field", into = folder + "/" + name; Directory.CreateDirectory(into);
        Time.captureFramerate = 60; Formation.Restore(new int[5]); Random.InitState(7); Five(true); Arena.Restart(); yield return null; yield return null; Hero.Auto = true; Hero.Plain = false; Fx.Speed = 1; Weather.Set(0); Weather.Hold();
        for (int i = 0; i < 1200 && !Arena.Fighting; i++) yield return null; int foes = 0; foreach (var f in Fighter.All) if (f is Foe { Alive: true }) foes++; log.WriteLine($"{name}: {Hero.Team.Count} heroes, {foes} enemies {(Hero.Team.Count == (two && Hero.OwnBodies ? 6 : 5) && foes >= 5 ? "ok" : "WRONG")}");
        var lins = domes ? Hero.Team.FindAll(h => h.job == Job.Warrior) : null; if (domes && lins.Count < 3) { log.WriteLine("domes: fewer than three of Lin WRONG"); domes = false; }
        for (int i = 0; i < (domes ? 480 : 900); i++)
        {
            if (domes && i == 90)
            {
                Foe near = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) near = x; var mid = new Vector3(-.4f, 0, 0); lins[0].Put(mid + new Vector3(-.45f, 0, .30f)); lins[1].Put(mid + new Vector3(.45f, 0, -.25f)); lins[2].Put(mid + new Vector3(-1.5f, 0, -.45f));
                if (near) { lins[0].Rear(near); lins[1].Rear(near); } log.WriteLine($"domes: both stand {(lins[0].Guarding && lins[1].Guarding ? "ok" : "WRONG")}");
            }
            if (domes && i == 270) Fx.Shatter(lins[1]);
            yield return end; if (i % 2 == 0) { var all = ScreenCapture.CaptureScreenshotAsTexture(2); File.WriteAllBytes($"{into}/{shot++:000}.jpg", all.EncodeToJPG(92)); Object.Destroy(all); }
            yield return null;
        }
        log.WriteLine($"{name}: {shot} pictures"); Five(false); Weather.Free(); Formation.Restore(places); Arena.Forget(best); Hud.SetAuto(auto); Hero.Plain = plain; Fx.Speed = speed; Weather.Set(sky); Time.captureFramerate = 0; Arena.Restart(); yield return null; yield return null;
    }

    /// <summary>"squad", "squad 9": a round of the endless fight with the Bright Guard (FoeWatch.cs), five heroes on AUTO, the whole picture as the player sees it, from the moment they march in until the round is over, at most 30 s with 30 pictures a second. The log counts the soldiers, and says when the line stood, when the captain fell and how many ran off the court.</summary>
    static IEnumerator Line_(string folder, StringWriter log, int round)
    {
        int best = Arena.Best, sky = Weather.Kind, shot = 0, line = -1, fell = -1, ran = 0; bool auto = Hero.Auto, plain = Hero.Plain; float speed = Fx.Speed; var places = Formation.Saved(); var end = new WaitForEndOfFrame(); string name = "squad " + round, into = folder + "/" + name; Directory.CreateDirectory(into);
        Time.captureFramerate = 60; Formation.Restore(new int[5]); Random.InitState(7); Five(true); Arena.Restart(); yield return null; yield return null; Arena.Jump(round); Hero.Auto = true; Hero.Plain = false; Fx.Speed = 1; Weather.Set(0); Weather.Hold();
        int step = 0; var heard = new StringWriter(); void Hear(string what, float pitch, float loud) => heard.WriteLine(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}|{1}|{2:0.000}|{3:0.0000}", step, what, pitch, loud)); Sound.Played += Hear;
        for (int i = 0; i < 1200 && Arena.Round != round; i++) yield return null; var all = new System.Collections.Generic.List<Foe>(); var kinds = new System.Collections.Generic.Dictionary<string, int>(); Foe captain = null;
        for (int i = 0, after = 0; i < 1800 && after < 150; i++)
        {
            step = i; foreach (var f in Fighter.All) if (f is Foe { Soldier: true } o && !all.Contains(o)) { all.Add(o); kinds[o.kind] = kinds.TryGetValue(o.kind, out int n) ? n + 1 : 1; if (Foe.RankOf(o.kind) == Foe.Watch.Captain) captain = o; }
            if (line < 0 && Foe.Marching) line = shot; if (fell < 0 && !ReferenceEquals(captain, null) && (!captain || !captain.Alive)) fell = shot; if (all.Count > 0 && (Arena.Round != round || Foe.Left == 0)) after++;
            yield return end; if (i % 2 == 0) { var shows = ScreenCapture.CaptureScreenshotAsTexture(2); File.WriteAllBytes($"{into}/{shot++:000}.jpg", shows.EncodeToJPG(92)); Object.Destroy(shows); }
            yield return null;
        }
        foreach (var o in all) if (!o) ran++; Sound.Played -= Hear; File.WriteAllText(into + "/sounds.txt", heard.ToString()); string who = ""; foreach (var k in kinds) who += $"{k.Value} {k.Key}, ";
        log.WriteLine($"{name}: {who}{shot} pictures; the line stands in picture {line}, the captain falls in {fell}, {ran} are gone from the court {(all.Count >= Foe.WatchFew && line >= 0 && kinds.Count == (Foe.Fars && all.Count > Foe.WatchFew ? 6 : 3) ? "ok" : "WRONG")}");
        Five(false); Weather.Free(); Formation.Restore(places); Arena.Forget(best); Hud.SetAuto(auto); Hero.Plain = plain; Fx.Speed = speed; Weather.Set(sky); Time.captureFramerate = 0; Arena.Restart(); yield return null; yield return null;
    }

    /// <summary>"levels": the same round in Evening for every level of the picture (Quality), the usual one first and once more at the end. Each run captures the same moments, then a picture in each other weather. The log compares positions and health at each sampled moment of the Evening fights.</summary>
    static IEnumerator Rungs(string folder, StringWriter log)
    {
        int best = Arena.Best, sky = Weather.Kind; bool auto = Hero.Auto, plain = Hero.Plain; float speed = Fx.Speed; var places = Formation.Saved(); var end = new WaitForEndOfFrame(); string first = null; Directory.CreateDirectory(folder + "/levels");
        void Shoot(string name) { var all = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes($"{folder}/levels/{name}.jpg", all.EncodeToJPG(95)); Object.Destroy(all); }
        foreach (int level in new[] { 1, 0, 2, 3, 1 })
        {
            string name = first != null && level == 1 ? "again" : level.ToString();
            Quality.Hold(level); Time.captureFramerate = 60; Formation.Restore(new int[5]); Random.InitState(7); Five(true); Arena.Restart(); yield return null; yield return null; Hero.Auto = true; Hero.Plain = false; Fx.Speed = 1; Weather.Set(0); Weather.Hold();
            for (int i = 0; i < 1200 && !Arena.Fighting; i++) yield return null; Random.InitState(7); var went = new StringWriter();
            for (int i = 0; i <= 660; i++)
            {
                if (i % 60 == 0) foreach (var f in Fighter.All) went.Write($"{f.transform.position.x:0.00} {f.transform.position.z:0.00} {f.Health:0} ");
                yield return end; if (i % 60 == 0) Shoot($"{name}-{i:000}"); yield return null;
            }
            for (int k = 1; k < Weather.Names.Length; k++) { Weather.Set(k); Weather.Hold(); for (int i = 0; i < 40; i++) yield return null; yield return end; Shoot($"{name}-{Weather.Names[k]}"); yield return null; }
            var said = went.ToString(); first ??= said; log.WriteLine($"level {level}: {(said == first ? "the same fight ok" : "another fight than the first one")}");
        }
        Quality.Hold(-1); Five(false); Weather.Free(); Formation.Restore(places); Arena.Forget(best); Hud.SetAuto(auto); Hero.Plain = plain; Fx.Speed = speed; Weather.Set(sky); Time.captureFramerate = 0; Arena.Restart(); yield return null;
    }

    /// <summary>"won", "lost": the first round for three seconds, then one side falls: the hold, the camera and the victory poses, the whole picture, 6 s in all with 30 pictures a second. Afterwards everything is as it was.</summary>
    static IEnumerator Ends(string folder, StringWriter log, bool won)
    {
        int best = Arena.Best, sky = Weather.Kind, shot = 0, over = -1; bool auto = Hero.Auto, plain = Hero.Plain; float speed = Fx.Speed; var places = Formation.Saved(); var end = new WaitForEndOfFrame(); string name = won ? "won" : "lost", into = folder + "/" + name; Directory.CreateDirectory(into);
        Time.captureFramerate = 60; Formation.Restore(new int[5]); Random.InitState(7); Five(true); Arena.Restart(); yield return null; yield return null; Hero.Auto = true; Hero.Plain = false; Fx.Speed = 1; Weather.Set(0); Weather.Hold();
        for (int i = 0; i < 1200 && !Arena.Fighting; i++) yield return null; Arena.Final = won;
        for (int i = 0; i < 360; i++)
        {
            if (i >= 180 && Arena.Over == 0) foreach (var f in Fighter.All.ToArray()) if (f && f.Alive && f is Foe == won) { Fighter by = null; foreach (var o in Fighter.All) if (o && o.Alive && o is Foe != won) by = o; if (by) f.Take(by, new Fighter.Strike { damage = 9999, freeze = .05f, push = 2 }, f.Middle); }
            if (over < 0 && Arena.Over != 0) over = shot;
            yield return end; if (i % 2 == 0) { var all = ScreenCapture.CaptureScreenshotAsTexture(2); File.WriteAllBytes($"{into}/{shot++:000}.jpg", all.EncodeToJPG(92)); Object.Destroy(all); }
            yield return null;
        }
        log.WriteLine($"{name}: {shot} pictures, decided in picture {over} {(over >= 0 ? "ok" : "WRONG")}"); Arena.Final = false; Five(false); Weather.Free(); Formation.Restore(places); Arena.Forget(best); Hud.SetAuto(auto); Hero.Plain = plain; Fx.Speed = speed; Weather.Set(sky); Time.captureFramerate = 0; Arena.Restart(); yield return null; yield return null;
    }

    public static IEnumerator Run(string folder, string[] only)
    {
        if (Directory.Exists(folder)) Directory.Delete(folder, true); Directory.CreateDirectory(folder);
        float speed = Fx.Speed; int sky = Weather.Kind; var log = new StringWriter();
        int level = -1; for (int i = 0; i < Quality.Count; i++) if (TakeWord(ref only, "level" + i)) level = i;
        Storm.On = !System.Array.Exists(only, Plates); only = System.Array.FindAll(only, x => !Plates(x)); static bool Plates(string x) => x.Equals("plates", System.StringComparison.OrdinalIgnoreCase);          // "plates": with the old shell of the Fire Dome, to compare
        if (System.Array.Exists(only, Whole)) { static bool Lielle(string x) => x.Equals("lielle", System.StringComparison.OrdinalIgnoreCase); hers = System.Array.Exists(only, Lielle); if (hers) only = System.Array.FindAll(only, x => !Lielle(x)); static bool Evamor(string x) => x.Equals("evamor", System.StringComparison.OrdinalIgnoreCase); two = System.Array.Exists(only, Evamor); if (two) only = System.Array.FindAll(only, x => !Evamor(x)); foreach (var x in only) if (Chapter(x) >= 0) yield return Story(folder, log, Chapter(x)); else if (Levels(x)) yield return Rungs(folder, log); else if (Squad(x) > 0) yield return Line_(folder, log, Squad(x)); else if (Ending(x)) yield return Ends(folder, log, x.Equals("won", System.StringComparison.OrdinalIgnoreCase)); else if (Whole(x)) yield return Field(folder, log, x.Equals("domes", System.StringComparison.OrdinalIgnoreCase)); hers = two = false; only = System.Array.FindAll(only, x => !Whole(x)); if (only.Length == 0) { File.WriteAllText(folder + "/log.txt", log.ToString()); yield break; } }
        int savedLevel = Quality.Held; bool held = level >= 0 && only.Length > 0;
        var run = Named(folder, only, log, speed, sky);
        try
        {
            if (held) { Quality.Hold(level); log.WriteLine($"move captures: graphics level {Quality.Level}"); }
            while (run.MoveNext()) yield return run.Current;
        }
        finally { (run as System.IDisposable)?.Dispose(); if (held) Quality.Hold(savedLevel); }
        File.WriteAllText(folder + "/log.txt", log.ToString());
    }

    static IEnumerator Named(string folder, string[] only, StringWriter log, float speed, int sky)
    {
        var end = new WaitForEndOfFrame(); Texture2D cut = null; Fighter aim = null; string scene = ""; int shot = 0, tick = 0;
        bool Word(string word) => TakeWord(ref only, word);
        bool sided = Word("side"), healer = Word("healer"), ally = Word("ally") && healer, wide = Word("wide"), lielle = Word("lielle") && !healer, frost = Word("isveig"), night = Word("nashira"), knight = Word("severine"), wanderer = Word("suyin"), sworn = Word("reinhart"), pair = Word("evamor") && !healer && !lielle, mor = Word("mor") && pair, eva = Word("eva") && pair; Vector3? look = null; Fighter.Fateful = Word("hard"); foreach (var kind in new[] { "fighter", "shield", "caster", "giant", "eldest", "eater", "soldier", "spearman", "captain", "goldguard", "goldspear", "goldcaptain" }) if (Word(kind)) Arena.Worn = kind; var who = healer ? Job.Healer : lielle ? Job.Assassin : pair ? Job.Supporter : frost ? Job.Frost : night ? Job.Mage : knight ? Job.Knight : wanderer ? Job.Wanderer : sworn ? Job.Guard : Job.Warrior; if (healer && only.Length == 0) only = Hers; if ((lielle || frost || night || knight || wanderer || sworn) && only.Length == 0) only = new[] { "Attack 1", "Attack 2" }; if (pair && only.Length == 0) only = new[] { "Stand", "Attack 1", "Arrows" };
        Time.captureFramerate = 60; Fx.Speed = 1; Weather.Set(0); Playground.Enter(who); for (int i = 0; i < 30; i++) yield return null;
        for (int view = 0; view < (sided ? 2 : 1); view++)
        for (int side = 0; side < 2; side++)
        {
            FollowCam.Level = view == 1 ? Hero.Team[0].transform : null;
            string way = side == 0 ? "right" : "left"; float far = healer || night ? 5.8f : 4; var place = new Vector3(Mathf.Min(1.6f + (side == 0 ? -far : far), Fighter.Edge - .4f), 0, .3f);          // the dummy stands at 1.6; beyond the edge of the court nobody arrives, and she would walk on the spot
            if (only.Length == 0) { yield return Back(); Begin("stand"); for (int i = 0; i < 90; i++) yield return Picture(); }
            for (int d = 0; only.Length == 0 && side == 0 && d < 8; d++)
            {
                yield return Back(); Begin("run " + d * 45); for (int i = 0; i < 12; i++) yield return Picture();
                TouchPad.Demo = new Vector2(Mathf.Cos(d * Mathf.PI / 4), Mathf.Sin(d * Mathf.PI / 4)); for (int i = 0; i < 48; i++) yield return Picture();
                TouchPad.Demo = Vector2.zero; for (int i = 0; i < 24; i++) yield return Picture();
            }
            foreach (string name in only.Length == 0 ? Moves : only)
            {
                yield return Back();
                string pick = name.ToLowerInvariant();
                Form form = pick switch { "wolf fall" or "wolf reactions" => Form.Wolf, "angel fall" or "angel reactions" => Form.Spear, "bow fall" or "bow reactions" => Form.Bow, _ => Form.None };
                if (pick == "shared healing" || form != Form.None) { yield return EvamorShot(name, form, pick.EndsWith(" fall")); continue; }
                if (name.Equals("Stand", System.StringComparison.OrdinalIgnoreCase)) { Begin(name); for (int i = 0; i < 180; i++) yield return Picture(); continue; }
                if (name.StartsWith("burning", System.StringComparison.OrdinalIgnoreCase))          // "Burning 6": a dummy that burns at that level, 0: stacks alone
                {
                    Foe foe = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) foe = x; if (!foe || !int.TryParse(name.Substring(7), out int level)) { log.WriteLine($"{name}: no dummy or no level WRONG"); continue; }
                    Hero.Team[0].Await(foe.transform.position + Vector3.right * (side == 0 ? -1.6f : 1.6f)); for (int i = 0; i < 40; i++) yield return null; Begin(name); aim = foe; foe.Ignite(null, 0, 0); foe.Sear(Hero.Team[0], level > 0 ? 0 : 3, level); for (int i = 0; i < 90; i++) yield return Picture();
                    aim = null; foe.Ignite(null, 0, 0); continue;
                }
                if (name.Equals("figures", System.StringComparison.OrdinalIgnoreCase))          // the standing figure of the menu, before the hero of the fight: it stands, then makes its gesture. With "evamor" both sisters
                {
                    var at = Hero.Team[0].transform.position + new Vector3(0, 0, -1.8f); at.y = 0; var stands = Exhibit.Make(who, at); if (!stands) { log.WriteLine($"{name}: no figure WRONG"); continue; }
                    stands.Eye = Camera.main; look = at; Begin(name); for (int i = 0; i < 120; i++) yield return Picture(); stands.Cheer(); for (int i = 0; i < 150; i++) yield return Picture(); look = null; Object.Destroy(stands.gameObject); yield return null; continue;
                }
                if (name.ToLowerInvariant() is "thrown" or "slammed" or "launched")          // the whole team at once: thrown away, knocked down, thrown up, and up again
                {
                    Begin(name); for (int i = 0; i < 8; i++) yield return Picture(); var kind = name.ToLowerInvariant() == "thrown" ? Fighter.Reaction.Throw : name.ToLowerInvariant() == "slammed" ? Fighter.Reaction.Slam : Fighter.Reaction.Launch;
                    foreach (var h in Hero.Team) h.React(kind, kind == Fighter.Reaction.Throw ? Vector3.right * (side == 0 ? -1.7f : 1.7f) : Vector3.zero); for (int i = 0; i < 260; i++) yield return Picture(); continue;
                }
                if (name.Equals("critical", System.StringComparison.OrdinalIgnoreCase))          // a usual blow of her fist, then two critical ones
                {
                    Foe foe = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) foe = x; if (!foe) { log.WriteLine($"{name}: no dummy WRONG"); continue; }
                    var star = Hero.Team[0]; star.Await(foe.transform.position + Vector3.right * (side == 0 ? -1.0f : 1.0f)); for (int i = 0; i < 40; i++) yield return null; Begin(name); aim = foe; for (int i = 0; i < 10; i++) yield return Picture();
                    for (int n = 0; n < 3; n++) { star.Stack(6); foe.Leave(1); foe.Take(star, new Fighter.Strike { damage = 6, push = 1, freeze = .1f, critical = n > 0, hand = true }, foe.Middle); for (int i = 0; i < 50; i++) yield return Picture(); }
                    aim = null; continue;
                }
                if (name.Equals("markers", System.StringComparison.OrdinalIgnoreCase))          // the kinds of ground markers beside each other: ours, the chosen target, help, danger, a heavy attack
                {
                    Begin(name); var mid = new Vector3(0, 0, .3f); Areas.Show(Areas.Kind.Attack, Areas.Sign.Fire, mid + Vector3.left * 3.4f, 1.2f, 2); Areas.Thin(Areas.Last(Areas.Kind.Attack, Areas.Sign.None, mid + new Vector3(-1.3f, 0, -.8f), .7f, 2)); Areas.Show(Areas.Kind.Help, Areas.Sign.Light, mid + new Vector3(0, 0, .9f), 1, 2);
                    Areas.Show(Areas.Kind.Danger, Areas.Sign.None, mid + Vector3.right * 1.7f, 1, 2); Areas.Show(Areas.Kind.Break, Areas.Sign.None, mid + Vector3.right * 4, 1.2f, 2); for (int i = 0; i < 130; i++) yield return Picture(); continue;
                }
                if (pick != "light hit" && name.StartsWith("light ", System.StringComparison.OrdinalIgnoreCase))          // "light barrier": one of Celestia's lights by itself on whoever stands there: barrier, sanctuary, vow, pulse, blink, heal, shot
                {
                    var star = Hero.Team[0]; var feet = star.transform.position; feet.y = 0; Vector3 ahead = Vector3.right * (side == 0 ? 1 : -1), chest = Vector3.up * .75f; Begin(name); for (int i = 0; i < 8; i++) yield return Picture();
                    switch (name.Substring(6).ToLowerInvariant())
                    {
                        case "barrier": case "barrier half": case "barrier last":          // whole; three of six parts; the last one, then gone
                            Holy.Left = name.EndsWith("half") ? .5f : name.EndsWith("last") ? 1 / 6f : 1; Holy.Barrier(star, 9, false, star.job == Job.Healer); for (int i = 0; i < 110; i++) yield return Picture(); Holy.Left = 0; for (int i = 0; i < 50; i++) yield return Picture(); Holy.Left = -1; continue;
                        case "sanctuary": Holy.Sanctuary(star, 1.6f); break;
                        case "vow": Holy.Vow(star, 1); break;
                        case "pulse": for (int k = 1; k < 4; k++) { Holy.Pulse(star, k, 2.4f); for (int i = 0; i < 40; i++) yield return Picture(); } break;
                        case "blink": Holy.Blink(star, feet - ahead * 1.2f, feet + ahead * 1.2f); break;
                        case "heal": Holy.Third(star); break;
                        case "shot": Holy.Hit(feet + chest, ahead); break;
                        case "break":          // round the enemy, she stands beside it
                        {
                            Foe foe = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) foe = x; if (!foe) { log.WriteLine($"{name}: no dummy WRONG"); break; }
                            star.Await(foe.transform.position - ahead * 1.3f); aim = foe; for (int i = 0; i < 40; i++) yield return null; var under = foe.transform.position; under.y = 0;
                            int plate = Areas.Show(Areas.Kind.Break, Areas.Sign.None, under, 3, 2.6f); for (int i = 0; i < 120; i++) yield return Picture(); Areas.Shatter(plate); Fx.Broken(foe); for (int i = 0; i < 90; i++) yield return Picture(); aim = null; continue;
                        }
                        case "heavy": Areas.Show(Areas.Kind.Break, Areas.Sign.None, feet, 3, 2.6f); for (float t = 0; t < 2.6f; t += Time.deltaTime) yield return Picture(); Fx.Heavy(feet, 3, Arena.Worn is "giant" or "eldest"); break;
                        default: log.WriteLine($"{name}: no such light WRONG"); break;
                    }
                    for (int i = 0; i < 150; i++) yield return Picture(); continue;
                }
                if (name.StartsWith("stacks ", System.StringComparison.OrdinalIgnoreCase))          // "stacks 8": her fire with that many stacks: she stands, throws her two attacks and takes a few quick steps
                {
                    if (!int.TryParse(name.Substring(7), out int n)) { log.WriteLine($"{name}: no number WRONG"); continue; }
                    var star = Hero.Team[0]; Begin(name); for (int i = 0; i < 180; i++) { star.Stack(n); yield return Picture(); }
                    foreach (var button in new[] { "Attack 1", "Attack 2" }) { var blow = Playground.Actions(Job.Warrior).Find(a => a.name == button); for (int i = 0; i < 300 && !blow.can(); i++) { star.Stack(n); yield return null; } blow.run(); for (int i = 0; i < 600 && Playground.Busy; i++) { star.Stack(n); yield return Picture(); } }
                    TouchPad.Demo = new Vector2(1, 0); for (int i = 0; i < 80; i++) { star.Stack(n); yield return Picture(); } TouchPad.Demo = Vector2.zero; for (int i = 0; i < 60; i++) { star.Stack(n); yield return Picture(); }
                    continue;
                }
                if (name.Equals("long dash", System.StringComparison.OrdinalIgnoreCase))          // she fights by herself and has her target 5.5 m away: low run, then the knee
                {
                    Foe foe = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) foe = x; if (!foe) { log.WriteLine($"{name}: no dummy WRONG"); continue; }
                    Hero.Team[0].Await(foe.transform.position + Vector3.right * (side == 0 ? -5.5f : 5.5f)); for (int i = 0; i < 60; i++) yield return null; Begin(name); for (int i = 0; i < 8; i++) yield return Picture(); bool auto = Hero.Auto; Hero.Auto = false; Playground.Alone = true; for (int i = 0; i < 110; i++) yield return Picture(); Hero.Auto = auto;
                    Playground.Alone = false; for (int i = 0; i < 60; i++) yield return null; continue;
                }
                if (name.Equals("Light hit", System.StringComparison.OrdinalIgnoreCase))          // an enemy walks in from the side and Lin meets it with a light blow by hand: its feet hold for a moment
                {
                    Foe walker = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) walker = x; if (!walker) { log.WriteLine($"{name}: no dummy WRONG"); continue; }
                    float from = side == 0 ? 1 : -1, at = 1.6f + from; Hero.Team[0].Await(new Vector3(at, 0, -.6f)); for (int i = 0; i < 40; i++) yield return null; walker.Put(new Vector3(1.6f + from * 4.5f, 0, .1f));          // it walks back to its place, past her
                    Begin(name); for (int i = 0; i < 200 && Mathf.Abs(walker.transform.position.x - at) > 2; i++) yield return Picture(); Hero.Team[0].Drill(1); for (int i = 0; i < 90; i++) yield return Picture(); continue;
                }
                if (name.Equals("Block stance", System.StringComparison.OrdinalIgnoreCase))          // a shot comes, she raises her hands, walks so to both sides and lets them down again
                {
                    Foe by = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) by = x; if (!by) { log.WriteLine($"{name}: no dummy WRONG"); continue; }
                    var star = Hero.Team[0]; star.Await(by.transform.position + Vector3.right * (side == 0 ? -4.5f : 4.5f)); for (int i = 0; i < 90; i++) yield return null; Begin(name); for (int i = 0; i < 24; i++) yield return Picture();
                    by.Do(Foe.Order.Star, star); for (int i = 0; i < 300 && by.Ordered; i++) { star.Aimed(.1f, by.transform.position - star.transform.position); yield return Picture(); } star.Aimed(3, by.transform.position - star.transform.position); for (int i = 0; i < 30; i++) yield return Picture();
                    foreach (var go in new[] { Vector2.right, Vector2.left }) { TouchPad.Demo = go; for (int i = 0; i < 40; i++) yield return Picture(); }
                    TouchPad.Demo = Vector2.zero; for (int i = 0; i < 180; i++) yield return Picture(); continue;
                }
                if (name.Equals("foe", System.StringComparison.OrdinalIgnoreCase))          // the enemy itself, close: it stands for two seconds, then strikes once. With "giant,foe" the dummy wears that body
                {
                    Foe by = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) by = x; if (!by) { log.WriteLine($"{name}: no dummy WRONG"); continue; }
                    var star = Hero.Team[0]; star.Await(by.transform.position + Vector3.right * (side == 0 ? -1.6f : 1.6f)); aim = by; for (int i = 0; i < 40; i++) yield return null; Begin(name); for (int i = 0; i < 120; i++) yield return Picture();
                    star.Expect(Hero.Fate.None); int met = star.Meets; by.Do(Foe.Order.Blow, star); for (int i = 0; i < 300 && star.Meets == met; i++) yield return Picture(); for (int i = 0; i < 50; i++) yield return Picture(); aim = null; continue;
                }
                if (name.Equals("Hit from behind", System.StringComparison.OrdinalIgnoreCase))          // in the stance with her back to the enemy: its blow is not blocked
                {
                    Foe by = null; foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) by = x; if (!by) { log.WriteLine($"{name}: no dummy WRONG"); continue; }
                    var star = Hero.Team[0]; star.Await(by.transform.position + Vector3.right * (side == 0 ? -1.6f : 1.6f)); for (int i = 0; i < 40; i++) yield return null; Begin(name); star.Expect(Hero.Fate.None); by.Do(Foe.Order.Blow, star); int met = star.Meets;
                    for (int i = 0; i < 300 && star.Meets == met; i++) { star.Look_(star.transform.position - by.transform.position); yield return Picture(); } for (int i = 0; i < 90; i++) yield return Picture(); star.Expect(Hero.Fate.None); continue;
                }
                if (name.StartsWith("pace ", System.StringComparison.OrdinalIgnoreCase))          // "pace 3.6": out of the stance 6 m away and back at so many metres a second, up to the fast walk a walk, above it a run
                {
                    if (!float.TryParse(name.Substring(5), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float pace)) { log.WriteLine($"{name}: no speed WRONG"); continue; }
                    var star = Hero.Team[0]; var home = new Vector3(side == 0 ? -7 : 7, 0, -.9f); star.Await(home); for (int i = 0; i < 75; i++) yield return null; Begin(name); for (int i = 0; i < 12; i++) yield return Picture();
                    star.Stride_(pace, pace <= Pace.WalkFast ? 1 : 0); foreach (var to in new[] { home + Vector3.right * (side == 0 ? 6 : -6), home }) { star.Head_(to); for (int i = 0; i < 60 * 8 && Mathf.Abs(star.transform.position.x - to.x) > .75f; i++) yield return Picture(); for (int i = 0; i < 24; i++) yield return Picture(); }
                    star.Stride_(0, 0); continue;
                }
                if (name.StartsWith("swapped ", System.StringComparison.OrdinalIgnoreCase))          // "swapped Attack 1": the button, and while it lasts the dummy changes sides, so she turns in the middle of her blows
                {
                    var swung = Button(name.Substring(8)); if (swung == null) { log.WriteLine($"{name}: no such button WRONG"); continue; } for (int i = 0; i < 300 && !swung.can(); i++) yield return null; if (!swung.can()) { log.WriteLine($"{name}, {way}: cannot be pressed WRONG"); continue; }
                    Begin(name); for (int i = 0; i < 12; i++) yield return Picture(); swung.run(); var star = Hero.Team[0];
                    for (int i = 1; i < 300 && Playground.Busy; i++) { if (i % 11 == 0) foreach (var f in Fighter.All) if (f is Foe { Alive: true } x) { x.Put(star.transform.position + Vector3.right * (star.transform.position.x - x.transform.position.x)); break; } yield return Picture(); }
                    for (int i = 0; i < 30; i++) yield return Picture(); continue;
                }
                var act = Button(name); if (act == null) { log.WriteLine($"{name}: no such button WRONG"); continue; } for (int i = 0; i < 300 && !act.can(); i++) yield return null; if (!act.can()) { log.WriteLine($"{name}, {way}: cannot be pressed WRONG"); continue; }
                Begin(name); for (int i = 0; i < 12; i++) yield return Picture(); act.run(); for (int i = 0; i < 600 && Playground.Busy; i++) yield return Picture(); for (int i = 0; i < 48; i++) yield return Picture();
            }

            // Reactions such as "Stun" and "Heavy hit" stand on the common board only, but they work on whoever is the star.
            Playground.Act Button(string name) { bool Named(Playground.Act a) => a.name.Equals(name, System.StringComparison.OrdinalIgnoreCase); return Playground.Actions(who).Find(Named) ?? Playground.Actions(who, true).Find(Named); }
            void Begin(string name) { if (scene != "") log.WriteLine($"{scene}: {shot} pictures"); scene = name + ", " + way + (view == 1 ? ", from the side" : ""); shot = tick = 0; Directory.CreateDirectory($"{folder}/{scene}"); }
            IEnumerator Back() { TouchPad.Demo = Vector2.zero; var star = Hero.Team[0]; star.Leave(1); star.Cleanse(); star.Renew(); star.Await(place); if (healer && Hero.Team.Count > 1 && Hero.Team[1].Alive) { Hero.Team[1].Leave(1); Hero.Team[1].Await(place + new Vector3(side == 0 ? 2.3f : -2.3f, 0, -1.2f)); } if (pair && Hero.Team.Count > 1 && Hero.Team[1].Alive) { Hero.Team[1].Leave(1); Hero.Team[1].Await(place + new Vector3(side == 0 ? -1.1f : 1.1f, 0, .2f)); } for (int i = 0; i < 75; i++) yield return null; }          // the camera comes after her

            IEnumerator EvamorShot(string name, Form form, bool fall)
            {
                string take = name + ", " + way + (view == 1 ? ", from the side" : "");
                if (!pair || Hero.Team.Count < 2 || Hero.Team[0].half != Hero.Half.Eva || Hero.Team[1].half != Hero.Half.Mor)
                { log.WriteLine($"{take}: unavailable; requires the Evamor pair"); yield break; }
                var elder = Hero.Team[0]; var younger = Hero.Team[1];
                var subject = form == Form.Wolf ? younger : elder; var other = subject.Twin;
                if (!other || other.Twin != subject) { log.WriteLine($"{take}: unavailable; sisters are not linked"); yield break; }
                var cam = FollowCam.Level;
                try
                {
                    Revive();
                    elder.Await(place); younger.Await(place + new Vector3(side == 0 ? -1.1f : 1.1f, 0, .2f));
                    for (int i = 0; i < 180 && (!elder.Joined || !younger.Joined || elder.Safe || younger.Safe); i++) yield return null;
                    if (!elder.Joined || !younger.Joined || elder.Safe || younger.Safe) { log.WriteLine($"{take}: unavailable; sisters did not settle together"); yield break; }

                    if (form == Form.None)
                    {
                        elder.Leave(.5f); younger.Leave(.5f);
                        look = (elder.transform.position + younger.transform.position) / 2;
                        Begin(name); for (int i = 0; i < 12; i++) yield return Picture();
                        float before = younger.Health; int effects = SpiritShow.Passes;
                        elder.Heal(elder.maxHealth * .4f);
                        if (younger.Health <= before) log.WriteLine($"{take}: healing did not reach Mor WRONG");
                        else if (SpiritShow.Passes == effects || !SpiritShow.Heals) log.WriteLine($"{take}: shared healing did not trigger its effect WRONG");
                        for (int i = 0; i < 100; i++) yield return Picture();
                        yield break;
                    }

                    Fell(other);
                    yield return Ready(form == Form.Bow ? Form.Spear : form);
                    if (form == Form.Bow && IsReady(Form.Spear)) { subject.AskSwap(); yield return Ready(Form.Bow); }
                    if (!IsReady(form)) { log.WriteLine($"{take}: unavailable; {form} did not become ready"); yield break; }

                    string body = form == Form.Wolf ? "Wolf" : "Angel";
                    var prefab = Resources.Load<GameObject>(body);
                    var model = prefab ? subject.transform.Find(prefab.name + "(Clone)") : null;
                    if (!model || !model.gameObject.activeInHierarchy || form == Form.Wolf && !subject.Beastly)
                        log.WriteLine($"{take}: final {body} body unavailable; fallback footage only");
                    aim = subject; if (view == 1) FollowCam.Level = subject.transform;
                    var across = Vector3.right * (side == 0 ? -1 : 1);
                    subject.Look_(-across);
                    Begin(name); for (int i = 0; i < 6; i++) yield return Picture();
                    if (fall)
                    {
                        if (!IsReady(form)) { log.WriteLine($"{take}: unavailable; {form} was lost before the fall"); yield break; }
                        Fell(subject);
                        if (subject.Alive) { log.WriteLine($"{take}: lethal hit did not bring down {form} WRONG"); yield break; }
                        for (int i = 0; i < 120 && !subject.Alive; i++) yield return Picture();
                        if (subject.Alive) log.WriteLine($"{take}: playground revived the sisters; footage stops at revival");
                        yield break;
                    }

                    foreach (var reaction in new[] { Fighter.Reaction.Push, Fighter.Reaction.None, Fighter.Reaction.Throw, Fighter.Reaction.Launch, Fighter.Reaction.Slam })
                    {
                        bool stun = reaction == Fighter.Reaction.None;
                        bool Settled() => !subject.Stunned && !subject.Unmovable && (!stun || !subject.Clearheaded);
                        for (int i = 0; i < 240 && !Settled(); i++) yield return Picture();
                        if (!IsReady(form)) { log.WriteLine($"{take}: unavailable; {form} was lost during reactions"); yield break; }
                        string move = stun ? "stun" : reaction.ToString();
                        if (!Settled()) { log.WriteLine($"{take}: {form} did not settle before {move} WRONG"); yield break; }
                        if (!subject.React(reaction, across * (reaction == Fighter.Reaction.Throw ? 1.7f : .8f), stun)) { log.WriteLine($"{take}: {form} {move} did not run WRONG"); yield break; }
                        for (int i = 0; i < 36; i++) yield return Picture();
                    }
                    for (int i = 0; i < 180 && subject.Stunned; i++) yield return Picture();
                    if (subject.Stunned) log.WriteLine($"{take}: recovery did not finish within the capture bound");
                    for (int i = 0; i < 24; i++) yield return Picture();
                }
                finally { aim = null; look = null; FollowCam.Level = cam; Revive(); }

                void Revive() { if (!elder.Alive) elder.Rise(1, false); if (!younger.Alive) younger.Rise(1, false); }
                bool IsReady(Form want) => subject.Alive && !other.Alive && subject.Form == want && !subject.Casting && !subject.Safe;
                IEnumerator Ready(Form want) { for (int i = 0; i < 240 && subject.Alive && !other.Alive && !IsReady(want); i++) yield return null; }
                static void Fell(Hero h) => h.Take(h, new Fighter.Strike { damage = 9999, freeze = .05f, push = 1, heavy = true }, h.Middle);
            }
        }
        FollowCam.Level = null; Arena.Worn = null; Fighter.Fateful = false; if (scene != "") log.WriteLine($"{scene}: {shot} pictures"); Playground.Leave(); if (cut) Object.Destroy(cut); Fx.Speed = speed; Weather.Set(sky); Time.captureFramerate = 0;

        IEnumerator Picture()
        {
            yield return end; if (tick++ % 2 == 0)
            {
                if ((lielle || knight) && Hero.Team[0].WrongHand) log.WriteLine($"{scene}, picture {shot}: the empty hand leads the blade WRONG");
                // The game window is small, so the picture is drawn at twice its size. The dome and Dragon Flame need nearly all of its height.
                var all = ScreenCapture.CaptureScreenshotAsTexture(2); float big = all.width / (float)Screen.width; var spot = (aim ? aim : Hero.Team[0]).transform.position; if (healer && Hero.Team.Count > 1) { var other = Hero.Team[1].transform.position; spot = ally ? other : wide ? (spot + other) / 2 : spot; } if (pair && !aim && Hero.Team.Count > 1) { var other = Hero.Team[1].transform.position; spot = mor ? other : eva ? spot : (spot + other) / 2; if (wide) { Fighter near = null; float least = 1e9f; foreach (var f in Fighter.All) if (f is Foe { Alive: true } && (f.transform.position - spot).sqrMagnitude is var d && d < least) { least = d; near = f; } if (near) spot = (spot + near.transform.position) / 2; } } if (look is { } fixed_) spot = fixed_; var at = Camera.main.WorldToScreenPoint(spot + Vector3.up * .7f) * big;
                int h = (int)(all.height * (wide || scene.StartsWith("dome", System.StringComparison.OrdinalIgnoreCase) || scene.StartsWith("dragon", System.StringComparison.OrdinalIgnoreCase) || scene.StartsWith("light", System.StringComparison.OrdinalIgnoreCase) ? .95f : .5f)) & ~1, w = h * 4 / 3 & ~1, x = Mathf.Clamp((int)at.x - w / 2, 0, all.width - w), y = Mathf.Clamp((int)at.y - h / 2, 0, all.height - h);
                if (!cut || cut.width != w || cut.height != h) { if (cut) Object.Destroy(cut); cut = new Texture2D(w, h, TextureFormat.RGB24, false); }
                cut.SetPixels(all.GetPixels(x, y, w, h)); Object.Destroy(all); File.WriteAllBytes($"{folder}/{scene}/{shot++:000}.jpg", cut.EncodeToJPG(93));
            }
            yield return null;
        }
    }
}
