using System;
using System.Collections;
using UnityEngine;

/// <summary>Plays the calculated sounds (Tones.cs). At most Most at once: what matters more takes the place of what matters less, and the same kind does not come again before its gap is over, so a crowd does not rattle. Two switches and a volume in the settings, and a short vibration when a crushing blow is interrupted or lands.</summary>
public class Sound : MonoBehaviour
{
    const int Most = 6; static Sound one;
    readonly AudioClip[] clips = new AudioClip[Tones.Count]; readonly AudioSource[] voices = new AudioSource[Most]; readonly int[] rank = new int[Most]; readonly float[] last = new float[Tones.Count];
    // In the order of Tones.Kind: seconds until the same kind may be heard again; how much it matters, 0..3
    static readonly float[] Gap = { .09f, .12f, .12f, .15f, .14f, .5f, .2f, .2f, .3f, .3f, .3f, .3f, 1, 1, .05f };
    static readonly int[] Rank = { 0, 1, 1, 0, 1, 3, 3, 3, 2, 2, 2, 2, 3, 3, 2 };

    /// <summary>Off until the game has recorded sounds (coordinator, 29 December 2026: the calculated ones are not good enough). Nothing is played and the settings do not offer it; vibration works all the same.</summary>
    public static readonly bool Ready = false;
    public static bool On { get => Ready && PlayerPrefs.GetInt("sound", 1) == 1; set { PlayerPrefs.SetInt("sound", value ? 1 : 0); PlayerPrefs.Save(); on = value; if (!value && one) foreach (var v in one.voices) v.Stop(); } }
    /// <summary>0 to 1. Like the switches it is saved at once: Android may close the game without a word.</summary>
    public static float Volume { get => PlayerPrefs.GetFloat("volume", .6f); set { value = Mathf.Clamp01(value); if (value == volume) return; volume = value; PlayerPrefs.SetFloat("volume", volume); PlayerPrefs.Save(); } }
    public static bool Vibration { get => PlayerPrefs.GetInt("vibration", 1) == 1; set { PlayerPrefs.SetInt("vibration", value ? 1 : 0); PlayerPrefs.Save(); } }
    static bool on; static float volume;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (one || !Ready) return; on = On; volume = Volume; var go = new GameObject("Sound"); DontDestroyOnLoad(go); one = go.AddComponent<Sound>();
        for (int i = 0; i < Most; i++) { var v = one.voices[i] = go.AddComponent<AudioSource>(); v.playOnAwake = false; v.spatialBlend = 0; } for (int i = 0; i < Tones.Count; i++) one.last[i] = -9; one.StartCoroutine(one.Prepare()); Guard(); UnityEngine.SceneManagement.SceneManager.sceneLoaded += (_, _) => Guard();
    }
    /// <summary>The ear of the scene gets the limit; every scene has a new one.</summary>
    static void Guard() { var ear = FindAnyObjectByType<AudioListener>(); if (ear && !ear.GetComponent<Limiter>()) ear.gameObject.AddComponent<Limiter>(); }
    /// <summary>One sound a picture, so that the start does not stop.</summary>
    IEnumerator Prepare() { for (int i = 0; i < Tones.Count; i++) { Clip(i); yield return null; } }
    AudioClip Clip(int i) { if (clips[i]) return clips[i]; var wave = Tones.Make((Tones.Kind)i); clips[i] = AudioClip.Create(((Tones.Kind)i).ToString(), wave.Length, 1, Tones.Rate, false); clips[i].SetData(wave, 0); return clips[i]; }

    public static void Play(Tones.Kind kind, float loud = 1) { if (one && on && volume > 0) one.Play_((int)kind, loud); }
    void Play_(int k, float loud)
    {
        float now = Time.unscaledTime; if (now < last[k] + Gap[k]) return; int best = -1;
        for (int i = 0; i < Most; i++) { if (!voices[i].isPlaying) { best = i; break; } if (rank[i] < Rank[k] && (best < 0 || rank[i] < rank[best])) best = i; }
        if (best < 0) return; last[k] = now; rank[best] = Rank[k]; var v = voices[best]; v.Stop(); v.clip = Clip(k); v.pitch = Rank[k] < 2 ? UnityEngine.Random.Range(.94f, 1.06f) : 1; v.volume = volume * loud; v.Play();
    }

    /// <summary>A blow has landed. Burn, poison and bleed are silent. What the heroes take is a little quieter than what they give.</summary>
    public static void Struck(Fighter who, Fighter by, Fighter.Strike s)
    {
        if (by == who || s.damage <= 0 || s.kind is Texts.Kind.Burn or Texts.Kind.Poison or Texts.Kind.Bleed) return;
        Play(s.critical ? Tones.Kind.Critical : s.heavy || s.great ? Tones.Kind.Heavy : Tones.Kind.Light, who is Hero ? .75f : 1);
    }
    /// <summary>A hero begins an ultimate.</summary>
    public static void Ultimate(Job job) => Play(job switch { Job.Warrior => Tones.Kind.Fire, Job.Healer => Tones.Kind.Holy, Job.Assassin => Tones.Kind.Water, _ => Tones.Kind.Call });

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

/// <summary>Beside the ear of the scene: the sum of all sounds never goes over the top, at any volume (Tones.Hold). Unity calls it on its sound thread.</summary>
public class Limiter : MonoBehaviour
{
    int rate; float held;
    void Awake() => rate = AudioSettings.outputSampleRate;
    void OnAudioFilterRead(float[] data, int channels) { if (rate > 0) Tones.Hold(data, channels, rate, ref held); }
}
