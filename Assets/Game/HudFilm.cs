using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>The large card of a hero that moves. Whoever has a video "loop" beside the drawing "portrait" (Tools/cards.py) moves, everybody else stays a drawing; nothing else has to be set.
/// The drawing is there at once. The video begins with the same picture, so it can come softly over it as soon as it runs. If it cannot be played or the phone saves its battery, the drawing stays.
/// Only one video runs at a time. It stops when no page with this hero is open any more, and its memory is given back as soon as nothing of it is seen.</summary>
public partial class Hud
{
    /// <summary>One video and the picture it plays into.</summary>
    class Reel { public string file; public VideoClip clip; public VideoPlayer player; public RenderTexture into; public bool runs; public long last = -1; public float still, at; public int lost; }
    Reel reel; readonly List<Reel> spent = new();     // spent: stopped, but its last picture is still seen on a page that fades away
    static readonly HashSet<string> broken = new();   // videos this device could not play; not tried again until the game is started anew
    const int Tries = 3;                              // so often a video may stand still or fall back before it is given up; after two such videos no other is tried
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() => broken.Clear();          // the editor keeps it from the last run
    const float Coming = .4f, Tall = 1995f / 2048;    // seconds until the video covers the drawing; the drawing of the card is the upper part of the picture in the video

    /// <summary>The clear pane over the drawing on which the video appears.</summary>
    void Film(Large l, Kit k)
    {
        if (k.art == null) return; var s = l.on; var p = s.part; l.loop = File(k, "loop"); l.hero = k.hero;
        l.film = Draw(Whole(s.transform, "Film"), null, new Rect(p.x, 1 - (1 - p.y) * Tall, p.width, p.height * Tall), A(Color.white, 0)); l.film.round = s.round; l.film.enabled = false;
    }

    /// <summary>Which video belongs to this page: that of the hero who was looked at last, else the first one there is.</summary>
    void Choose(string page)
    {
        Large best = null; string name = Kit.Of(shown).hero;
        if (broken.Count < 2) foreach (var l in larges) if (l.film && l.page == page && l.held && !broken.Contains(l.loop) && (best == null || l.hero == name && best.hero != name) && (reel?.file == l.loop || Resources.Load<VideoClip>(l.loop))) best = l;
        if (best != null && reel?.file == best.loop) return; if (reel != null) { reel.player.Pause(); spent.Add(reel); reel = null; }
        if (best != null && !Saving) reel = Thread(best.loop);
    }

    Reel Thread(string file)
    {
        var clip = Resources.Load<VideoClip>(file); var r = new Reel { file = file, clip = clip, into = new RenderTexture((int)clip.width, (int)clip.height, 0) { name = "Film" } };
        var go = new GameObject("Film"); go.transform.SetParent(transform, false); var p = r.player = go.AddComponent<VideoPlayer>(); p.playOnAwake = false; p.source = VideoSource.VideoClip; p.clip = clip; p.audioOutputMode = VideoAudioOutputMode.None; p.isLooping = true; p.skipOnDrop = true; p.waitForFirstFrame = true;
        p.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;          // the time of the game stands still behind the pages
        p.renderMode = VideoRenderMode.RenderTexture; p.targetTexture = r.into; p.errorReceived += (_, why) => { Debug.LogWarning($"Video {file}: {why}"); broken.Add(file); }; p.prepareCompleted += x => { if (reel == r) x.Play(); }; p.Prepare(); return r;
    }

    /// <summary>Unity on Windows can lose the device that decodes the video. It then tries again for ever and tells nobody but its log, so the pictures themselves are watched: a video that does not begin within 5 s, or three times stands still for a second or falls back in the middle, is given up and the drawing stays.</summary>
    static void Watch(Reel r)
    {
        float now = Time.realtimeSinceStartup, dt = r.at > 0 ? Mathf.Min(now - r.at, .1f) : 0; r.at = now; long f = r.player.frame;          // real time, for the video runs by it; a long stop of the game itself does not count
        if (f != r.last) { if (r.runs && f < r.last - 2 && r.last < (long)r.clip.frameCount - 45) r.lost++; r.last = f; r.still = 0; }
        else if ((r.still += dt) > (r.runs ? 1 : 5)) { r.lost = r.runs ? r.lost + 1 : Tries; r.still = 0; }
        if (r.lost >= Tries && broken.Add(r.file)) Debug.LogWarning($"Video {r.file}: given up at picture {f}, the drawing stays");
    }

    /// <summary>Every picture: the video comes over the drawing once it runs; what nobody sees any more is given back.</summary>
    void Roll()
    {
        if (reel != null && !broken.Contains(reel.file)) Watch(reel);
        if (reel != null && broken.Contains(reel.file)) { reel.player.Pause(); spent.Add(reel); reel = null; }
        if (reel != null && !reel.runs) reel.runs = reel.player.isPlaying && reel.player.frame > 0;
        foreach (var l in larges)
        {
            if (!l.film) continue; if (!l.on.picture) { Dark(l); continue; }
            if (reel is { runs: true } && l.loop == reel.file && l.film.picture != reel.into) { l.film.picture = reel.into; l.film.color = A(Color.white, 0); l.film.enabled = true; l.film.SetAllDirty(); }
            if (!l.film.picture) continue; bool good = !broken.Contains(l.loop); float a = Mathf.MoveTowards(l.film.color.a, good ? 1 : 0, Tick / Coming); if (a != l.film.color.a) l.film.color = A(Color.white, a); if (a <= 0 && !good) Dark(l);
        }
        for (int i = spent.Count - 1; i >= 0; i--) { var r = spent[i]; if (larges.Exists(l => l.film && l.film.picture == r.into)) continue; spent.RemoveAt(i); Free(r); }
    }
    static void Dark(Large l) { if (!l.film || !l.film.picture) return; l.film.picture = null; l.film.enabled = false; l.film.SetAllDirty(); }

    void Free(Reel r)
    {
        if (r.player) { r.player.Stop(); r.player.targetTexture = null; r.player.clip = null; Destroy(r.player.gameObject); } if (r.into) { r.into.Release(); Destroy(r.into); }
        if (r.clip && reel?.file != r.file && !spent.Exists(x => x.file == r.file)) Resources.UnloadAsset(r.clip);
    }
    /// <summary>The pages outlive the scene for a moment (Parting): they keep the last picture of the videos and give it back themselves.</summary>
    List<RenderTexture> Hand() { if (reel != null) spent.Add(reel); reel = null; var all = new List<RenderTexture>(); foreach (var r in spent) { if (r.player) { r.player.Stop(); r.player.targetTexture = null; } all.Add(r.into); r.into = null; } spent.Clear(); return all; }
    /// <summary>The scene goes: all videos too.</summary>
    void Rolled() { if (reel != null) spent.Add(reel); reel = null; foreach (var r in spent) if (r.into) { r.into.Release(); Destroy(r.into); } spent.Clear(); }

    /// <summary>Whether the phone saves its battery now. Asked each time a page opens.</summary>
    static bool Saving
    {
        get
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try { using var unity = new AndroidJavaClass("com.unity3d.player.UnityPlayer"); using var act = unity.GetStatic<AndroidJavaObject>("currentActivity"); using var power = act.Call<AndroidJavaObject>("getSystemService", "power"); return power.Call<bool>("isPowerSaveMode"); }
            catch (Exception e) { Debug.LogWarning("Battery: " + e.Message); }
#endif
            return false;
        }
    }

    /// <summary>Only for checks: the videos that were given up.</summary>
    public static string Broken => string.Join(", ", broken);
    /// <summary>Only for checks: the video that runs ("" = none), its picture now, how many videos there are in memory, and on how many cards of the page it is fully seen.</summary>
    public static (string file, long frame, int held, int seen) Films(string page) { int n = 0; foreach (var l in one.larges) if (l.page == page && l.film && l.film.picture && l.film.color.a >= 1) n++; var r = one.reel; return (r?.file ?? "", r != null && r.player ? r.player.frame : -1, one.spent.Count + (r == null ? 0 : 1), n); }
}
