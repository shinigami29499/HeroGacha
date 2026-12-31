using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static Verdict;

/// <summary>Only for checks (Autopilot.Touch, part "music"): whether each place has its music and its surroundings, whether layers stay together over the seam, how the music steps back, and whether every sound can be played. It reads what the sources really do; whether it is beautiful, crackles or stutters, only an ear can say. Lines that begin with "music". It runs at the real speed, about two minutes.</summary>
public static class MusicCheck
{
    const float Main = .6f, Own = .7f; const int Together = 64;          // the volumes during the check; samples by which two layers may lie apart (1.5 ms)
    static AudioSource[] plays, beds; static readonly float[] wave = new float[1024]; static bool good; static float took, longest;

    static bool Silent => AudioListener.volume <= 0;          // a run without sound (QuietRuns.cs): Unity does not work the sources out then, so only their playing and their volume can be judged
    static bool Heard(AudioSource v) { if (!v.isPlaying || v.volume <= 0) return false; if (Silent) return true; v.GetOutputData(wave, 0); foreach (float x in wave) if (x != 0) return true; return false; }          // any sound at all: the full layer of the fight rests for its first 15 s, and only a source that gives nothing is really silent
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

    /// <summary>A piece is moved to shortly before its end and goes over the seam.</summary>
    static IEnumerator Seam(StringWriter log, int a)
    {
        string name = Songs.Names[a]; if (!plays[a].clip) { log.WriteLine($"music, {name}: not there for the seam WRONG"); yield break; }
        int rate = plays[a].clip.frequency; plays[a].timeSamples = plays[a].clip.samples - rate * 3; yield return Until(() => plays[a].timeSamples < rate * 4, 7); log.WriteLine($"music, {name}: over the seam {Say(good)}, still heard {Say(plays[a].isPlaying)}");
    }
    static IEnumerator Fight() { yield return Until(() => Arena.Fighting && Hud.Page == "", 20); }

    public static IEnumerator Run(StringWriter log)
    {
        var player = GameObject.Find("Music"); var around = GameObject.Find("Surroundings"); if (!player || !around) { log.WriteLine($"music: player {(player ? "there" : "missing")}, surroundings {(around ? "there" : "missing")} WRONG"); yield break; }
        if (Silent) log.WriteLine("music: this run is silent, so whether the sources really give a sound is not judged");
        plays = player.GetComponents<AudioSource>(); beds = new AudioSource[Beds.Names.Length]; Array.Copy(around.GetComponents<AudioSource>(), beds, beds.Length);
        bool on = Sound.On; float main = Sound.Volume, own = Music.Volume, beside = Surroundings.Volume; int sky = Weather.Kind, before = Arena.Best, rate = Time.captureFramerate; bool auto = Hero.Auto; string played = null; void Hears(string name, float pitch, float loud) { if (!name.StartsWith("stop ")) played = name; }
        try
        {
            Time.captureFramerate = 0; Sound.On = true; Sound.Volume = Main; Music.Volume = Own; Surroundings.Volume = Own; Weather.Set(0); Sound.Played += Hears;

            Hud.Open("home"); yield return Calm(); yield return Until(() => Only(1, Songs.Home), 14); log.WriteLine($"music, home: {Now()} {Say(good)}, after {took:0.0} s, longest picture {longest * 1000:0} ms"); yield return Until(() => Fits(Beds.Place.Home), 6); log.WriteLine($"music, home, around it: {Around()} {Say(good)}");
            foreach (int i in new[] { Songs.Home }) if (plays[i].clip is { } c) log.WriteLine($"music, {c.name}: {c.loadType}, {c.channels} channels, {c.frequency} Hz {Say(c.loadType == AudioClipLoadType.Streaming && c.channels == 2 && c.frequency == 32000)}");
            foreach (var b in beds) if (b.clip is { } c) log.WriteLine($"music, {c.name}: {c.loadType}, loaded at the start {c.preloadAudioData} {Say(c.loadType == AudioClipLoadType.CompressedInMemory && !c.preloadAudioData)}");

            var silent = new List<string>(); foreach (Cue cue in Enum.GetValues(typeof(Cue))) { played = null; Sound.Play(cue); if (played == null || played.Split('-')[0] != cue.ToString()) silent.Add(cue.ToString()); yield return Wait(.05f); Sound.Hush(cue); yield return Wait(.15f); }
            log.WriteLine($"music, every sound once: not played {(silent.Count > 0 ? string.Join(" ", silent) : "none")} {Say(silent.Count == 0)}"); yield return Until(() => !Sound.Great && Only(1, Songs.Home), 14); log.WriteLine($"music, after a great sound at its full loudness again {Say(good)}");

            Sound.Breath(1); yield return Until(() => Only(1) && Around() == "nothing", .5f); log.WriteLine($"music, breath held: music and surroundings silent after {took:0.00} s {Say(good)}"); yield return Until(() => Only(1, Songs.Home) && Fits(Beds.Place.Home), 14); log.WriteLine($"music, breath over: both back after {took:0.0} s {Say(good && took > .5f)}");
            Music.Volume = 0; yield return Until(() => Array.TrueForAll(plays, v => !v.clip), 2); log.WriteLine($"music, its volume at nothing: all let go {Say(good)}, around it {Around()} {Say(Fits(Beds.Place.Home))}"); Music.Volume = Own; yield return Until(() => Only(1, Songs.Home), 14); log.WriteLine($"music, its volume back: {Say(good)}");

            Hud.ShowScene(0, false); yield return Calm(); yield return Until(() => Only(1, Songs.World1), 8); log.WriteLine($"music, story talk: {Now()} {Say(good)}"); yield return Until(() => Fits(Beds.Place.Talk), 6); log.WriteLine($"music, story talk, around it: {Around()} {Say(good)}");
            Hud.Open("home"); yield return Calm(); yield return Until(() => Only(1, Songs.Home), 14); log.WriteLine($"music, home after the talk: {Say(good)}"); float left = plays[Songs.Home].time;

            Hud.Open(""); yield return Calm(); Arena.Restart(); yield return null; yield return null;
            yield return Until(() => Arena.Fighting && Only(1, Songs.Battle), 24); log.WriteLine($"music, fight, round {Arena.Round}: {Now()} {Say(good)}, longest picture {longest * 1000:0} ms"); yield return Until(() => Fits(Beds.Place.Fight), 6); log.WriteLine($"music, fight, around it: {Around()} {Say(good)}");
            log.WriteLine($"music, home let go in the fight {Say(!plays[Songs.Home].clip)}"); yield return Seam(log, Songs.Battle);
            Hud.Open("pause"); yield return Calm(); yield return Until(() => Only(.5f, Songs.Battle) || Only(.5f * Songs.Resting * Songs.Resting, Songs.Battle), 6); log.WriteLine($"music, pause, half as loud: {Now()} {Say(good)}"); Hud.Open(""); yield return Calm();

            Arena.Return(Amounts.GiantEvery); yield return null; yield return null; yield return Fight(); yield return Until(() => Arena.Fighting && Only(1, Songs.Boss), 14); log.WriteLine($"music, round {Arena.Round} with a giant: {Now()} {Say(good)}");
            played = null; Sound.Play(Cue.DrawGreat); yield return Until(() => plays[Songs.Boss].volume <= Songs.Full[Songs.Boss] * Main * Own * Cues.Under * 1.03f, 1); log.WriteLine($"music, under a great sound: {plays[Songs.Boss].volume:0.000} after {took:0.00} s {Say(good && played != null)}");
            Hud.Open("end"); yield return Calm(); yield return Until(() => Only(1), 4); log.WriteLine($"music, end of the fight: silent after {took:0.0} s {Say(good)}");

            Hud.Open("home"); yield return Until(() => plays[Songs.Home].isPlaying && plays[Songs.Home].volume > 0, 6); float again = plays[Songs.Home].time - left; if (again < -1 && plays[Songs.Home].clip) again += plays[Songs.Home].clip.length;          // it may have gone round meanwhile
            log.WriteLine($"music, home goes on where it was left: {again:0.0} s further {Say(good && again is >= -.1f and < 4.5f)}"); yield return Until(() => Only(1, Songs.Home), 14); log.WriteLine($"music, home again: {Now()} {Say(good)}"); yield return Seam(log, Songs.Home);
        }
        finally
        {
            Sound.Played -= Hears; Sound.On = on; Sound.Volume = main; Music.Volume = own; Surroundings.Volume = beside; Weather.Set(sky); Arena.Forget(before); Hero.Auto = auto; Time.captureFramerate = rate; if (Hud.Page != "") Hud.Open(""); Arena.Restart();
        }
        for (int i = 0; i < 10; i++) yield return null;
    }
}
