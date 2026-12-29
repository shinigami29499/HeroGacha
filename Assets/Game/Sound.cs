using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Plays the recordings (Cues.cs says which belongs to what). At most Cues.Most at once: what matters more takes the place of what matters less, and the same one does not come again before its gap is over, so a crowd does not rattle. The same recording never comes twice in a row if there is another. Two switches and a volume in the settings, and a short vibration when a crushing blow is interrupted or lands.</summary>
public class Sound : MonoBehaviour
{
    const int Most = Cues.Most; const float Fade = .08f; static Sound one; static List<AudioClip>[] clips;
    readonly AudioSource[] voices = new AudioSource[Most]; readonly int[] what = new int[Most]; readonly float[] leaves = new float[Most], loud = new float[Most], last = new float[Cues.All.Length]; readonly int[] before = new int[Cues.All.Length];
    readonly float[] heat = new float[Cues.All.Length]; readonly int[] step = new int[Cues.All.Length]; Cues.Told told; static readonly Action<Cue> tell = c => Play(c); float great, breath, sting; string page; bool filmed; readonly List<(Cue cue, float left, Hero who)> soon = new();          // soon: sounds of moves that have begun and not yet landed, in the time of the fight
    /// <summary>One of the great sounds is playing: the others step back.</summary>
    public static bool Great => one && Now < one.great;
    /// <summary>The world holds its breath: music and surroundings are silent for so many seconds and then come back softly. For the moment before a great result.</summary>
    public static void Breath(float seconds) { if (one) one.breath = Now + seconds; }
    public static bool Breathless => one && Now < one.breath;
    /// <summary>The phrase of victory or defeat is playing: the music waits for it.</summary>
    public static bool Sting => one && Now < one.sting;

    /// <summary>There are recordings. Without them nothing is played and the settings do not offer sound; vibration works all the same.</summary>
    public static bool Ready { get; private set; }
    public static bool On { get => Ready && PlayerPrefs.GetInt("sound", 1) == 1; set { PlayerPrefs.SetInt("sound", value ? 1 : 0); PlayerPrefs.Save(); on = value; if (!value && one) foreach (var v in one.voices) v.Stop(); } }
    /// <summary>0 to 1. Like the switches it is saved at once: Android may close the game without a word.</summary>
    public static float Volume { get => PlayerPrefs.GetFloat("volume", .6f); set { value = Mathf.Clamp01(value); if (value == volume) return; volume = value; PlayerPrefs.SetFloat("volume", volume); PlayerPrefs.Save(); } }
    public static bool Vibration { get => PlayerPrefs.GetInt("vibration", 1) == 1; set { PlayerPrefs.SetInt("vibration", value ? 1 : 0); PlayerPrefs.Save(); } }
    static bool on; static float volume;
    /// <summary>Only for films: what was played: name of the recording, pitch and loudness; "stop" and the name of the sound when it is hushed.</summary>
    public static event Action<string, float, float> Played;
    static float Now => Time.captureFramerate > 0 ? Time.time : Time.unscaledTime;          // a film runs slower than the clock on the wall

    /// <summary>Before the first page is built, because the settings ask whether there is sound.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Find()
    {
        clips = new List<AudioClip>[Cues.All.Length]; Ready = false;
        foreach (var clip in Resources.LoadAll<AudioClip>("Sounds")) if (Enum.TryParse(clip.name.Split('-')[0], out Cue cue)) { (clips[(int)cue] ??= new()).Add(clip); Ready = true; } else Debug.LogWarning("sound without a place: " + clip.name);
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (one || !Ready) return; on = On; volume = Volume; var go = new GameObject("Sound"); DontDestroyOnLoad(go); one = go.AddComponent<Sound>();
        Hero.Acted += h => Cues.Moves(h.half == Hero.Half.None ? h.job : null, h.Act, h.ActFor, (cue, wait) => { if (wait <= 0) Play(cue); else one.soon.Add((cue, wait, h)); }); Hero.Formed += (_, old, now) => Play(Cues.Forms(old, now));
        for (int i = 0; i < Most; i++) { var v = one.voices[i] = go.AddComponent<AudioSource>(); v.playOnAwake = false; v.spatialBlend = 0; } for (int i = 0; i < Cues.All.Length; i++) { one.last[i] = -99; one.before[i] = -1; } Guard(); UnityEngine.SceneManagement.SceneManager.sceneLoaded += (_, _) => Guard();
    }
    /// <summary>The ear of the scene gets the limit; every scene has a new one.</summary>
    static void Guard() { var ear = FindAnyObjectByType<AudioListener>(); if (ear && !ear.GetComponent<Limiter>()) ear.gameObject.AddComponent<Limiter>(); }

    public static void Play(Cue cue) { if (one && on && volume > 0 && !Cues.Silent(cue)) one.Play_((int)cue); }
    public static void Play(Cue? cue) { if (cue is { } c) Play(c); }
    void Play_(int k)
    {
        var all = clips[k]; if (all == null) return; ref readonly var row = ref Cues.All[k]; float now = Now; if (now < last[k] + row.gap) return; int best = -1;
        for (int i = 0; i < Most; i++) { if (!voices[i].isPlaying) { best = i; break; } int rank = Cues.All[what[i]].rank; if (rank < row.rank && (best < 0 || rank < Cues.All[what[best]].rank)) best = i; }
        if (best < 0) return; float again = Cues.Again(row.rank, now - last[k], ref heat[k]), climb = Cues.Climb((Cue)k, now - last[k], ref step[k]); last[k] = now; what[best] = k; leaves[best] = 0; loud[best] = Mathf.Pow(10, row.level / 20) * again * (row.rank < 2 && now < great ? Cues.Under : 1); if (row.rank == 3) great = Mathf.Max(great, now + row.longest * .8f); if ((Cue)k is Cue.Victory or Cue.Defeat) sting = now + row.longest;
        int pick = UnityEngine.Random.Range(0, all.Count); if (pick == before[k]) pick = (pick + 1) % all.Count; before[k] = pick;
        var v = voices[best]; v.Stop(); v.clip = all[pick]; v.pitch = climb * (1 + UnityEngine.Random.Range(-row.spread, row.spread)); v.volume = volume * loud[best]; v.Play(); Played?.Invoke(v.clip.name, v.pitch, loud[best]);
    }
    /// <summary>This one is over before its end: it fades in a moment.</summary>
    public static void Hush(Cue cue) { if (one) Played?.Invoke("stop " + cue, 1, 0); if (one) for (int i = 0; i < Most; i++) if (one.what[i] == (int)cue && one.leaves[i] <= 0 && one.voices[i].isPlaying) one.leaves[i] = Fade; }
    void Update()
    {
        if (filmed != Time.captureFramerate > 0) { filmed = !filmed; great = breath = sting = 0; for (int i = 0; i < last.Length; i++) last[i] = -99; }          // another clock from now on (Now): times of the old one would keep sounds silent
        if (Fx.Paused) Hush(Cue.CrushRise);          // the fight stands still, so nothing may go on rising
        if (page != Hud.Page) { page = Hud.Page; if (page is "" or "home" or "title" && sting > 0) { Hush(Cue.Victory); Hush(Cue.Defeat); if (Now < sting) great = 0; sting = 0; } }
        Cues.Pace(Cues.Course.Now(Hud.Page), ref told, tell);          // game start, rounds, danger, the last enemy
        for (int i = soon.Count - 1; i >= 0; i--) { var (cue, left, who) = soon[i]; left -= Time.deltaTime; if (left > 0 && who && who.Alive) { soon[i] = (cue, left, who); continue; } soon.RemoveAt(i); if (who && who.Alive) Play(cue); }
        for (int i = 0; i < Most; i++) if (leaves[i] > 0) { leaves[i] -= Time.unscaledDeltaTime; if (leaves[i] <= 0) voices[i].Stop(); else voices[i].volume = volume * loud[i] * leaves[i] / Fade; }
    }

    /// <summary>A blow has landed.</summary>
    public static void Struck(Fighter who, Fighter by, Fighter.Strike s) { if (!one || Cues.Of(who, by, s) is not { } cue) return; Play(cue); if (s.critical && by is Hero) Play(Cue.Critical); }
    /// <summary>A hero begins an ultimate.</summary>
    public static void Ultimate(Job job) => Play(Cues.Ultimate(job));

    /// <summary>A short push of the phone; strength 1 to 255.</summary>
    public static void Shiver(int milliseconds, int strength)
    {
        if (!Vibration) return;
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using var version = new AndroidJavaClass("android.os.Build$VERSION"); if (version.GetStatic<int>("SDK_INT") < 26) { Handheld.Vibrate(); return; }          // naming Handheld.Vibrate also makes Unity ask for the right to vibrate
            using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"); using var activity = player.GetStatic<AndroidJavaObject>("currentActivity"); using var motor = activity.Call<AndroidJavaObject>("getSystemService", "vibrator"); if (motor == null || !motor.Call<bool>("hasVibrator")) return;
            using var effects = new AndroidJavaClass("android.os.VibrationEffect"); using var push = effects.CallStatic<AndroidJavaObject>("createOneShot", (long)milliseconds, motor.Call<bool>("hasAmplitudeControl") ? strength : -1); motor.Call("vibrate", push);
        }
        catch (Exception e) { Debug.LogWarning("vibration: " + e.Message); }
#endif
    }
}

/// <summary>Beside the ear of the scene: the sum of all sounds never goes over the top, at any volume (Cues.Hold). Unity calls it on its sound thread.</summary>
public class Limiter : MonoBehaviour
{
    int rate; float held;
    void Awake() => rate = AudioSettings.outputSampleRate;
    void OnAudioFilterRead(float[] data, int channels) { if (rate > 0) Cues.Hold(data, channels, rate, ref held); }
}
