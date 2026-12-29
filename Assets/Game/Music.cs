using UnityEngine;

/// <summary>The music (Songs says what plays where). Home and the fight have two layers each, of the same length, which begin at the same instant. At home the tune rests while a story is told; in the fight the full layer comes in while a round is at work, and a giant has a piece of its own. The music steps back under the great sounds and in the pause, is silent when a fight has ended so that its last phrase stands alone, and goes on at home where it was left. A piece is loaded only while it is heard, and read bit by bit from the package. Follows the sound switch and has its own volume (Saved.Music).</summary>
public class Music : MonoBehaviour
{
    static Music one; readonly AudioSource[] plays = new AudioSource[Songs.Names.Length]; readonly AudioClip[] clips = new AudioClip[Songs.Names.Length]; readonly float[] share = new float[Songs.Names.Length];
    Beds.Place under = Beds.Place.Home; float step = 1, own, left; bool away;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin() { if (one || !Sound.Ready) return; var go = new GameObject("Music"); DontDestroyOnLoad(go); one = go.AddComponent<Music>(); }
    void Awake() { for (int i = 0; i < plays.Length; i++) { var v = plays[i] = gameObject.AddComponent<AudioSource>(); v.playOnAwake = false; v.spatialBlend = 0; v.loop = true; v.priority = 0; } own = Saved.Music; }
    /// <summary>Set in the settings; kept here so that the saved value is not read every picture.</summary>
    public static float Volume { get => Saved.Music; set { Saved.Music = value; if (one) one.own = Saved.Music; } }
    void OnApplicationPause(bool paused) { away = paused; foreach (var v in plays) if (paused) v.Pause(); else v.UnPause(); }

    void Update()
    {
        if (away) return; float dt = Mathf.Min(Time.unscaledDeltaTime, .1f), master = Sound.On ? Sound.Volume * own : 0; string page = Hud.Page; var place = Beds.Where(page, ref under);
        step = Mathf.MoveTowards(step, Sound.Breathless ? 0 : Sound.Great ? Cues.Under : page == "pause" ? .5f : 1, dt * (Sound.Breathless ? 10 : Sound.Great && step > Cues.Under ? 8 : .8f));
        for (int first = 0; first < plays.Length; first = Songs.After(first)) Group(first, Songs.After(first), place, page == "end", master, dt);
    }
    /// <summary>The layers of one piece: loaded, begun and let go together, so that they never drift apart.</summary>
    void Group(int from, int to, Beds.Place place, bool over, float master, float dt)
    {
        bool wanted = false, there = true, heard = false, runs = plays[from].isPlaying, giant = Arena.Round > 0 && Arena.Round % Amounts.GiantEvery == 0;
        for (int i = from; i < to; i++) if (master > 0 && Songs.Loud(i, place, Arena.Fighting, giant, over) > 0) wanted = true;
        for (int i = from; i < to; i++)
        {
            if (wanted && !clips[i]) { clips[i] = Resources.Load<AudioClip>("Music/" + Songs.Names[i]); if (clips[i]) clips[i].LoadAudioData(); }
            if (!clips[i] || clips[i].loadState != AudioDataLoadState.Loaded) there = false;
        }
        if (wanted && there && !runs) { double at = AudioSettings.dspTime + .2; for (int i = from; i < to; i++) { plays[i].clip = clips[i]; plays[i].volume = 0; plays[i].time = from == 0 && left < clips[i].length ? left : 0; plays[i].PlayScheduled(at); } }
        for (int i = from; i < to; i++)
        {
            float goal = wanted ? Songs.Loud(i, place, Arena.Fighting, giant, over) : 0; share[i] = there && master > 0 ? Mathf.MoveTowards(share[i], goal, dt / (goal > share[i] ? Songs.Comes : Songs.Goes)) : 0; plays[i].volume = share[i] * share[i] * Songs.Full[i] * master * step; heard |= share[i] > 0;
        }
        if (wanted || heard || !clips[from]) return; if (from == 0) left = plays[0].time;
        for (int i = from; i < to; i++) { plays[i].Stop(); plays[i].clip = null; if (clips[i]) Resources.UnloadAsset(clips[i]); clips[i] = null; }
    }
}
