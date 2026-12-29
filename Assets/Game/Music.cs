using UnityEngine;

/// <summary>The music (Songs says what plays where). One piece at a time, passing into the next one. The music steps back under the great sounds and in the pause, waits for the phrase of victory or defeat, and home goes on where it was left. A piece is loaded only while it is heard, and read bit by bit from the package. Follows the sound switch and has its own volume (Saved.Music).</summary>
public class Music : MonoBehaviour
{
    static Music one; readonly AudioSource[] plays = new AudioSource[Songs.Names.Length]; readonly AudioClip[] clips = new AudioClip[Songs.Names.Length]; readonly float[] share = new float[Songs.Names.Length];
    Beds.Place under = Beds.Place.Home; float step = 1, own, left; bool away;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin() { if (one || !Sound.Ready) return; var go = new GameObject("Music"); DontDestroyOnLoad(go); one = go.AddComponent<Music>(); }
    void Awake() { for (int i = 0; i < plays.Length; i++) { var v = plays[i] = gameObject.AddComponent<AudioSource>(); v.playOnAwake = false; v.volume = 0; v.spatialBlend = 0; v.loop = true; v.priority = 0; } own = Saved.Music; }
    /// <summary>Set in the settings; kept here so that the saved value is not read every picture.</summary>
    public static float Volume { get => Saved.Music; set { Saved.Music = value; if (one) one.own = Saved.Music; } }
    void OnApplicationPause(bool paused) { away = paused; foreach (var v in plays) if (paused) v.Pause(); else v.UnPause(); }

    void Update()
    {
        if (away) return; float dt = Mathf.Min(Time.unscaledDeltaTime, .1f), master = Sound.On ? Sound.Volume * own : 0; string page = Hud.Page; var place = Beds.Where(page, ref under);
        step = Mathf.MoveTowards(step, Sound.Breathless || Sound.Sting ? 0 : Sound.Great ? Cues.Under : page == "pause" ? .5f : 1, dt * (Sound.Breathless ? 10 : Sound.Great && step > Cues.Under ? 8 : .8f));
        bool giant = Arena.Fighting && Arena.Round > 0 && Arena.Round % Amounts.GiantEvery == 0; int playing = Songs.Playing(page, place, giant, page == "end", Songs.Chapter, Songs.After);
        for (int i = 0; i < plays.Length; i++) Piece(i, Songs.Loud(i, playing, Arena.Fighting), master, dt);
    }
    void Piece(int i, float goal, float master, float dt)
    {
        var v = plays[i]; bool wanted = master > 0 && goal > 0;
        if (wanted && !clips[i]) { clips[i] = Resources.Load<AudioClip>("Music/" + Songs.Names[i]); if (clips[i]) clips[i].LoadAudioData(); }
        if (!clips[i]) return; bool there = clips[i].loadState == AudioDataLoadState.Loaded;
        if (wanted && there && !v.isPlaying) { v.clip = clips[i]; v.volume = 0; v.time = i == Songs.Home && left < clips[i].length ? left : 0; v.Play(); }
        share[i] = there && master > 0 ? Mathf.MoveTowards(share[i], goal, dt / (goal > share[i] ? Songs.Comes : Songs.Goes)) : 0; v.volume = share[i] * share[i] * Songs.Full[i] * master * step;
        if (wanted || share[i] > 0) return; if (i == Songs.Home) left = v.time;
        v.Stop(); v.clip = null; Resources.UnloadAsset(clips[i]); clips[i] = null;
    }
}
