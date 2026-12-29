using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>Only for checks (Autopilot.Touch, part "music"): whether each place has its music and its surroundings, whether layers stay together over the seam, how the music steps back, and whether every sound can be played. It reads what the sources really do; whether it is beautiful, crackles or stutters, only an ear can say. Lines that begin with "music". It runs at the real speed, about two minutes.</summary>
public static class MusicCheck
{
    const float Main = .6f, Own = .7f; const int Together = 64;          // the volumes during the check; samples by which two layers may lie apart (1.5 ms)
    static AudioSource[] plays, beds; static readonly float[] wave = new float[1024]; static bool good; static float took, longest;
    static string Say(bool ok) => ok ? "ok" : "WRONG";

    static bool Heard(AudioSource v) { if (!v.isPlaying || v.volume <= 0) return false; v.GetOutputData(wave, 0); foreach (float x in wave) if (x != 0) return true; return false; }          // any sound at all: the full layer of the fight rests for its first 15 s, and only a source that gives nothing is really silent
    /// <summary>Exactly these pieces play, at this share of their loudness, and all others are silent.</summary>
    static bool Only(float part, params int[] on)
    {
        for (int i = 0; i < plays.Length; i++) { bool wanted = Array.IndexOf(on, i) >= 0; float full = Songs.Full[i] * Main * Own * part; if (wanted ? Mathf.Abs(plays[i].volume - full) > full * .03f || !Heard(plays[i]) : plays[i].volume > 0) return false; }
        return true;
    }
    static string Now() { string s = ""; for (int i = 0; i < plays.Length; i++) s += $"{(i > 0 ? ", " : "")}{Songs.Names[i]} {(plays[i].clip ? plays[i].volume.ToString("0.000") + (plays[i].isPlaying ? "" : " stopped") : "not loaded")}"; return s; }
    static string Around() { var s = new List<string>(); for (int i = 0; i < beds.Length; i++) if (beds[i].isPlaying && beds[i].volume > 0) s.Add(Beds.Names[i]); return s.Count > 0 ? string.Join(" ", s) : "nothing"; }
    /// <summary>The loops that belong here are heard, and no others.</summary>
    static bool Fits(Beds.Place place) { var want = Beds.Mix(place, Weather.Kind); for (int i = 0; i < beds.Length; i++) if (want[i] > 0 ? !Heard(beds[i]) : beds[i].isPlaying && beds[i].volume > 0) return false; return true; }

    /// <summary>Waits until it is so, at most so long; good and took say how it went, longest the longest picture meanwhile.</summary>
    static IEnumerator Until(Func<bool> so, float most) { float from = Time.realtimeSinceStartup; longest = 0; while (!(good = so()) && Time.realtimeSinceStartup - from < most) { yield return null; longest = Mathf.Max(longest, Time.unscaledDeltaTime); } took = Time.realtimeSinceStartup - from; }
    static IEnumerator Wait(float seconds) { for (float from = Time.realtimeSinceStartup; Time.realtimeSinceStartup - from < seconds;) yield return null; }
    static IEnumerator Calm() { yield return null; while (Hud.Fading) yield return null; }

    /// <summary>How many samples two layers lie apart. The smallest of 30 pictures: the sound thread may step on between the two questions.</summary>
    static IEnumerator Apart(int a, int b, Action<int> tell) { int least = int.MaxValue; for (int i = 0; i < 30; i++) { least = Mathf.Min(least, Mathf.Abs(plays[a].timeSamples - plays[b].timeSamples)); yield return null; } tell(least); }
    /// <summary>Both layers are moved to shortly before their end and go over the seam.</summary>
    static IEnumerator Seam(StringWriter log, int a, int b)
    {
        int start = 0, moved = 0, after = 0; string names = $"{Songs.Names[a]} and {Songs.Names[b]}"; if (!plays[a].clip || !plays[b].clip) { log.WriteLine($"music, {names}: not there for the seam WRONG"); yield break; }
        yield return Apart(a, b, x => start = x); int all = plays[a].clip.samples, other = plays[b].clip.samples, rate = plays[a].clip.frequency; plays[a].timeSamples = plays[b].timeSamples = Mathf.Min(all, other) - rate * 5; yield return Wait(1.5f); yield return Apart(a, b, x => moved = x);
        yield return Until(() => plays[a].timeSamples < rate * 4 && plays[b].timeSamples < rate * 4, 9); bool over = good; yield return Wait(1); yield return Apart(a, b, x => after = x);
        log.WriteLine($"music, {names}: as long as each other {Say(all == other)}, {start} samples apart {Say(start <= Together)}; moved to the end {moved}, over the seam {Say(over)}, then {after} {Say(Mathf.Abs(after - moved) <= Together)}, both still heard {Say(plays[a].isPlaying && plays[b].isPlaying)}");
    }
    static IEnumerator Fight() { yield return Until(() => Arena.Fighting && Hud.Page == "", 20); }

    public static IEnumerator Run(StringWriter log)
    {
        var player = GameObject.Find("Music"); var around = GameObject.Find("Surroundings"); if (!player || !around) { log.WriteLine($"music: player {(player ? "there" : "missing")}, surroundings {(around ? "there" : "missing")} WRONG"); yield break; }
        plays = player.GetComponents<AudioSource>(); beds = new AudioSource[Beds.Names.Length]; Array.Copy(around.GetComponents<AudioSource>(), beds, beds.Length);
        bool on = Sound.On; float main = Sound.Volume, own = Music.Volume, beside = Surroundings.Volume; int sky = Weather.Kind, before = Arena.Best, rate = Time.captureFramerate; bool auto = Hero.Auto; string played = null; void Hears(string name, float pitch, float loud) { if (!name.StartsWith("stop ")) played = name; }
        try
        {
            Time.captureFramerate = 0; Sound.On = true; Sound.Volume = Main; Music.Volume = Own; Surroundings.Volume = Own; Weather.Set(0); Sound.Played += Hears;

            Hud.Open("home"); yield return Calm(); yield return Until(() => Only(1, 0, 1), 14); log.WriteLine($"music, home: {Now()} {Say(good)}, after {took:0.0} s, longest picture {longest * 1000:0} ms"); yield return Until(() => Fits(Beds.Place.Home), 6); log.WriteLine($"music, home, around it: {Around()} {Say(good)}");
            foreach (int i in new[] { 0, 1 }) if (plays[i].clip is { } c) log.WriteLine($"music, {c.name}: {c.loadType}, {c.channels} channels, {c.frequency} Hz {Say(c.loadType == AudioClipLoadType.Streaming && c.channels == 2 && c.frequency == 44100)}");
            foreach (var b in beds) if (b.clip is { } c) log.WriteLine($"music, {c.name}: {c.loadType}, loaded at the start {c.preloadAudioData} {Say(c.loadType == AudioClipLoadType.CompressedInMemory && !c.preloadAudioData)}");

            var silent = new List<string>(); foreach (Cue cue in Enum.GetValues(typeof(Cue))) { played = null; Sound.Play(cue); if (played == null || played.Split('-')[0] != cue.ToString()) silent.Add(cue.ToString()); yield return Wait(.05f); Sound.Hush(cue); yield return Wait(.15f); }
            log.WriteLine($"music, every sound once: not played {(silent.Count > 0 ? string.Join(" ", silent) : "none")} {Say(silent.Count == 0)}"); yield return Until(() => !Sound.Great && Only(1, 0, 1), 14); log.WriteLine($"music, after a great sound at its full loudness again {Say(good)}");

            Sound.Breath(1); yield return Until(() => Only(1) && Around() == "nothing", .5f); log.WriteLine($"music, breath held: music and surroundings silent after {took:0.00} s {Say(good)}"); yield return Until(() => Only(1, 0, 1) && Fits(Beds.Place.Home), 14); log.WriteLine($"music, breath over: both back after {took:0.0} s {Say(good && took > .5f)}");
            Music.Volume = 0; yield return Until(() => Array.TrueForAll(plays, v => !v.clip), 2); log.WriteLine($"music, its volume at nothing: all let go {Say(good)}, around it {Around()} {Say(Fits(Beds.Place.Home))}"); Music.Volume = Own; yield return Until(() => Only(1, 0, 1), 14); log.WriteLine($"music, its volume back: {Say(good)}");

            Hud.ShowScene(0, false); yield return Calm(); yield return Until(() => Only(1, 0), 8); log.WriteLine($"music, story talk: {Now()} {Say(good)}"); yield return Until(() => Fits(Beds.Place.Talk), 6); log.WriteLine($"music, story talk, around it: {Around()} {Say(good)}");
            Hud.Open("home"); yield return Calm(); yield return Until(() => Only(1, 0, 1), 14); log.WriteLine($"music, home after the talk: {Say(good)}"); float left = plays[0].time;

            Hud.Open(""); yield return Calm(); Arena.Restart(); yield return null; yield return null; bool early = false; for (float from = Time.realtimeSinceStartup; !Arena.Fighting && Time.realtimeSinceStartup - from < 20;) { early |= plays[2].volume > 0 && plays[3].volume <= 0; yield return null; }
            log.WriteLine($"music, before the round: {(early ? "the low layer alone ok" : "the low layer was not heard alone, the round came too soon to judge it")}"); yield return Until(() => Arena.Fighting && Only(1, 2, 3), 14); log.WriteLine($"music, fight, round {Arena.Round}: {Now()} {Say(good)}, longest picture {longest * 1000:0} ms"); yield return Until(() => Fits(Beds.Place.Fight), 6); log.WriteLine($"music, fight, around it: {Around()} {Say(good)}");
            log.WriteLine($"music, home let go in the fight {Say(!plays[0].clip && !plays[1].clip)}"); yield return Seam(log, 2, 3);
            Hud.Open("pause"); yield return Calm(); yield return Until(() => Only(.5f, 2, 3) || Only(.5f, 2), 6); log.WriteLine($"music, pause, half as loud: {Now()} {Say(good)}"); Hud.Open(""); yield return Calm();

            Arena.Return(Amounts.GiantEvery); yield return null; yield return null; yield return Fight(); yield return Until(() => Arena.Fighting && Only(1, 4), 14); log.WriteLine($"music, round {Arena.Round} with a giant: {Now()} {Say(good)}");
            played = null; Sound.Play(Cue.DrawGreat); yield return Until(() => plays[4].volume <= Songs.Full[4] * Main * Own * Cues.Under * 1.03f, 1); log.WriteLine($"music, under a great sound: {plays[4].volume:0.000} after {took:0.00} s {Say(good && played != null)}");
            Hud.Open("end"); yield return Calm(); yield return Until(() => Only(1), 4); log.WriteLine($"music, end of the fight: silent after {took:0.0} s {Say(good)}");

            Hud.Open("home"); yield return Until(() => plays[0].isPlaying && plays[0].volume > 0, 6); float again = plays[0].time - left; log.WriteLine($"music, home goes on where it was left: {again:0.0} s further {Say(good && again is >= -.1f and < 4.5f)}"); yield return Until(() => Only(1, 0, 1), 14); log.WriteLine($"music, home again: {Now()} {Say(good)}"); yield return Seam(log, 0, 1);
        }
        finally
        {
            Sound.Played -= Hears; Sound.On = on; Sound.Volume = main; Music.Volume = own; Surroundings.Volume = beside; Weather.Set(sky); Arena.Forget(before); Hero.Auto = auto; Time.captureFramerate = rate; if (Hud.Page != "") Hud.Open(""); Arena.Restart();
        }
        for (int i = 0; i < 10; i++) yield return null;
    }
}
