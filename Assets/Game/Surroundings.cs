using UnityEngine;

/// <summary>The sounds of the surroundings: soft loops under everything (Beds says which where), a far temple bell now and then, and the thunder after a lightning. A change of place or weather fades one into the other. A loop is loaded only while it is heard. Everything follows the sound switch, stops when the game goes to the background, and has its own volume (Saved.Around).</summary>
public class Surroundings : MonoBehaviour
{
    const float Fade = 2.2f, Full = .5f;          // seconds from silent to full; loudness of a loop at the full mix and full volume
    static Surroundings one;
    readonly AudioSource[] beds = new AudioSource[Beds.Names.Length]; readonly AudioClip[] loops = new AudioClip[Beds.Names.Length]; readonly float[] share = new float[Beds.Names.Length];
    AudioSource bell, thunder; AudioClip[] bells, thunders; Beds.Place under = Beds.Place.Home; float toBell = 12, toThunder = -1, step = 1, around; bool away;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (one || !Sound.Ready) return; var go = new GameObject("Surroundings"); DontDestroyOnLoad(go); one = go.AddComponent<Surroundings>();
    }
    void Awake()
    {
        AudioSource Source(bool loop) { var v = gameObject.AddComponent<AudioSource>(); v.playOnAwake = false; v.spatialBlend = 0; v.loop = loop; v.priority = 0; return v; }          // a crowd of blows must not take a loop away
        for (int i = 0; i < beds.Length; i++) beds[i] = Source(true); bell = Source(false); thunder = Source(false); around = Saved.Around;
        bells = new[] { Resources.Load<AudioClip>("Surroundings/Bell-1"), Resources.Load<AudioClip>("Surroundings/Bell-2") }; thunders = new[] { Resources.Load<AudioClip>("Surroundings/Thunder-1"), Resources.Load<AudioClip>("Surroundings/Thunder-2") };
        foreach (var clip in bells) if (clip) clip.LoadAudioData(); foreach (var clip in thunders) if (clip) clip.LoadAudioData();          // small, and a thunder must not come late
    }
    /// <summary>Set in the settings; kept here so that the saved value is not read every picture.</summary>
    public static float Volume { get => Saved.Around; set { Saved.Around = value; if (one) one.around = Saved.Around; } }
    /// <summary>A lightning has come down: its thunder follows a moment later.</summary>
    public static void Thunder() { if (one) one.toThunder = .35f; }
    void OnApplicationPause(bool paused) { away = paused; foreach (var v in GetComponents<AudioSource>()) if (paused) v.Pause(); else v.UnPause(); }

    void Update()
    {
        if (away) return; float dt = Mathf.Min(Time.unscaledDeltaTime, .1f); bool on = Sound.On; float master = on ? Sound.Volume * around : 0;
        var place = Beds.Where(Hud.Page, ref under); var want = Beds.Mix(place, Weather.Kind); step = Mathf.MoveTowards(step, Sound.Breathless ? 0 : Sound.Great ? Cues.Under : 1, dt * (Sound.Breathless ? 10 : 1.5f));
        for (int i = 0; i < beds.Length; i++)
        {
            float to = master > 0 ? want[i] : 0; var v = beds[i];
            if (to > 0 && !loops[i]) { loops[i] = Resources.Load<AudioClip>("Surroundings/" + Beds.Names[i]); if (loops[i]) loops[i].LoadAudioData(); }
            if (!loops[i]) continue; bool ready = loops[i].loadState == AudioDataLoadState.Loaded;
            if (ready) share[i] = on ? Mathf.MoveTowards(share[i], to, dt / Fade) : 0; v.volume = share[i] * Full * master * step;
            if (ready && share[i] > 0 && !v.isPlaying) { v.clip = loops[i]; v.time = Random.Range(0, loops[i].length - .1f); v.Play(); }
            if (share[i] <= 0 && to <= 0) { v.Stop(); v.clip = null; Resources.UnloadAsset(loops[i]); loops[i] = null; }
        }
        if (!on) { bell.Stop(); thunder.Stop(); toThunder = -1; return; }
        if ((toBell -= dt) < 0) { toBell = Random.Range(45f, 100f); if (!(place == Beds.Place.Fight && Weather.Kind == 2)) Once(bell, bells, place == Beds.Place.Fight ? .22f : .35f); }
        if (toThunder >= 0 && (toThunder -= dt) < 0) Once(thunder, thunders, .9f);
        void Once(AudioSource v, AudioClip[] of, float loud) { var clip = of[Random.Range(0, of.Length)]; if (!clip || master <= 0) return; v.clip = clip; v.volume = loud * master; v.Play(); }
    }
}
