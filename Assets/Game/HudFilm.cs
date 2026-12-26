using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The large card of a hero that moves. Whoever has "moving.bytes" and "moving.png" beside the drawing "portrait" (Tools/moving.py) moves, everybody else stays a drawing; nothing else has to be set.
/// The drawing is there at once. The moving one begins with the same moment, so it can come softly over it as soon as it is loaded. If it cannot be drawn or the phone saves its battery, the drawing stays.
/// Only one moves at a time, 30 pictures a second. It stops when no page with this hero is open any more, and its memory is given back as soon as nothing of it is seen.</summary>
public partial class Hud
{
    /// <summary>One moving card. into: the picture it is drawn into; now: moment of the loop, 0 to 1; count: pictures drawn so far; since: seconds since the last one.</summary>
    class Reel { public string file; public Puppet puppet; public ResourceRequest load; public Texture layers; public Stage stage; public RenderTexture into; public bool runs; public float now, since; public long count; }
    Reel reel; readonly List<Reel> spent = new();     // spent: stopped, but its last picture is still seen on a page that fades away
    static readonly Dictionary<string, bool> moves = new();      // which cards can move; asked once, false also after something went wrong
    static readonly HashSet<string> broken = new();   // cards that should move and could not
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { moves.Clear(); broken.Clear(); }          // the editor keeps them from the last run
    /// <summary>Whether large cards move. Off: they were black in the game (27 December 2026) and the cure is not seen in Unity yet; everybody has the still drawing and nothing is loaded.</summary>
    public static readonly bool Lively = false;
    const float Alike = 20;                           // so far, of 255, the first picture may be from the drawing; a good one is below 6, a black one above 80, one upside down above 50
    const float Coming = .4f, Beat = 1 / 30f;         // seconds until the moving card covers the drawing; seconds from one picture to the next
    const int FilmW = 668, FilmH = 1156;              // like the drawing "portrait"
    float held_ = -1;                                 // only for checks: the moment that is held, below 0 none

    /// <summary>The clear pane over the drawing on which the moving card appears. It shows the same part of it.</summary>
    void Film(Large l, Kit k)
    {
        if (k.art == null) return; var s = l.on; l.loop = File(k, "moving"); l.hero = k.hero;
        l.film = Draw(Whole(s.transform, "Film"), null, s.part, A(Color.white, 0)); l.film.round = s.round; l.film.painted = true; l.film.enabled = false;
    }

    /// <summary>Which card of this page moves: that of the hero who was looked at last, else the first one that can.</summary>
    void Choose(string page)
    {
        Large best = null; string name = Kit.Of(shown).hero;
        foreach (var l in larges) if (l.film && l.page == page && l.held && Moves(l.loop) && (best == null || l.hero == name && best.hero != name)) best = l;
        if (best != null && reel?.file == best.loop) return; if (reel != null) { spent.Add(reel); reel = null; }
        if (best != null && !Saving) reel = Thread(best.loop);
    }
    static bool Moves(string file) { if (!Lively) return false; if (moves.TryGetValue(file, out bool can)) return can; var t = Resources.Load<TextAsset>(file); moves[file] = can = t; if (t) Resources.UnloadAsset(t); return can; }
    static void Fail(string file, string why) { Debug.LogWarning($"Moving card {file}: {why}, the drawing stays"); moves[file] = false; broken.Add(file); }

    Reel Thread(string file)
    {
        var r = new Reel { file = file }; var t = Resources.Load<TextAsset>(file);
        try { r.puppet = new Puppet(t.bytes); r.now = r.puppet.Start; r.load = Resources.LoadAsync<Texture2D>(file); } catch (Exception e) { Fail(file, e.Message); return null; } finally { if (t) Resources.UnloadAsset(t); }
        return r;
    }

    /// <summary>Goes on by one picture when it is time. Runs by the clock of the pages, for the time of the game stands still behind them.</summary>
    void Turn_(Reel r)
    {
        if (r.stage == null)
        {
            if (!r.load.isDone || !larges.Exists(l => l.loop == r.file && l.held)) return; r.layers = r.load.asset as Texture; var look = Resources.Load<Shader>("Puppet"); if (!r.layers || !look || !look.isSupported) { Fail(r.file, r.layers ? "the shader does not work here" : "no picture"); return; }
            r.stage = new Stage(r.puppet, r.layers, look, FilmW, FilmH); r.into = r.stage.Into; r.stage.Draw(r.now); r.count = 1;
            // Never a black card: before anybody sees it, the first picture is held against the drawing it is to cover.
            float off = Apart(r); if (off > Alike) { Fail(r.file, $"its first picture is {off:0} of 255 from the drawing"); return; } r.runs = true; return;
        }
        r.since += Time.captureFramerate > 0 ? Tick : Mathf.Min(Time.unscaledDeltaTime, .1f); if (r.since < Beat * .9f && held_ < 0) return; r.now = held_ >= 0 ? held_ : (r.now + r.since / r.puppet.Seconds) % 1; r.since = 0; r.stage.Draw(r.now); r.count++;
    }

    /// <summary>Every picture: the moving card comes over the drawing once it is there; what nobody sees any more is given back.</summary>
    void Roll()
    {
        if (reel != null) { Turn_(reel); if (broken.Contains(reel.file)) { spent.Add(reel); reel = null; } }
        foreach (var l in larges)
        {
            if (!l.film) continue; if (!l.on.picture) { Dark(l); continue; }
            if (reel is { runs: true } && l.loop == reel.file && l.film.picture != reel.into) { l.film.picture = reel.into; l.film.color = A(Color.white, 0); l.film.enabled = true; l.film.SetAllDirty(); }
            if (!l.film.picture) continue; float a = Mathf.MoveTowards(l.film.color.a, 1, Tick / Coming); if (a != l.film.color.a) l.film.color = A(Color.white, a);
        }
        for (int i = spent.Count - 1; i >= 0; i--) { var r = spent[i]; if (r.load is { isDone: false } || r.into && larges.Exists(l => l.film && l.film.picture == r.into)) continue; spent.RemoveAt(i); Free(r); }
    }
    static void Dark(Large l) { if (!l.film || !l.film.picture) return; l.film.picture = null; l.film.enabled = false; l.film.SetAllDirty(); }

    void Free(Reel r)
    {
        r.stage?.Close(); r.stage = null; if (r.into) { r.into.Release(); Destroy(r.into); } var t = r.layers ? r.layers : r.load is { isDone: true } ? r.load.asset as Texture : null;
        if (t && reel?.file != r.file && !spent.Exists(x => x.file == r.file)) Resources.UnloadAsset(t);
    }
    /// <summary>The pages outlive the scene for a moment (Parting): they keep the last picture of the cards and give it back themselves.</summary>
    List<RenderTexture> Hand() { if (reel != null) spent.Add(reel); reel = null; var all = new List<RenderTexture>(); foreach (var r in spent) { if (r.into) all.Add(r.into); r.into = null; Free(r); } spent.Clear(); return all; }
    /// <summary>The scene goes: all moving cards too.</summary>
    void Rolled() { if (reel != null) spent.Add(reel); reel = null; foreach (var r in spent) Free(r); spent.Clear(); }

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

    /// <summary>Only for checks: the cards that should move and could not.</summary>
    public static string Broken => string.Join(", ", broken);
    /// <summary>Only for checks: holds the moving card at this moment of the loop, 0 to 1; below 0 it goes on.</summary>
    public static void Freeze(float moment) => one.held_ = moment;
    /// <summary>Only for checks: the card that moves ("" = none), how many pictures it has drawn, its moment, how many there are in memory, and on how many cards of the page it is fully seen.</summary>
    public static (string file, long frame, float moment, int held, int seen) Films(string page) { int n = 0; foreach (var l in one.larges) if (l.page == page && l.film && l.film.picture && l.film.color.a >= 1) n++; var r = one.reel; return (r?.file ?? "", r?.count ?? -1, r?.now ?? -1, one.spent.Count + (r == null ? 0 : 1), n); }
    /// <summary>Only for checks: how far the moving card, at its first moment, is from the drawing below it: mean difference of 255 over a small copy. A picture upside down, empty or in wrong colours gives a large number. -1 if none runs.</summary>
    public static float Unlike()
    {
        var r = one.reel; return r is { runs: true } ? one.Apart(r) : -1;
    }
    float Apart(Reel r)
    {
        Texture still = null; foreach (var l in larges) if (l.loop == r.file && l.held) still = l.held; if (!still) return -1; r.stage.Draw(r.puppet.Start); var a = Small_(r.into, RenderTextureReadWrite.Linear); var b = Small_(still, RenderTextureReadWrite.sRGB); r.stage.Draw(r.now);
        float sum = 0; for (int i = 0; i < a.Length; i++) sum += Mathf.Abs(a[i].r - b[i].r) + Mathf.Abs(a[i].g - b[i].g) + Mathf.Abs(a[i].b - b[i].b); return sum / a.Length / 3;
        static Color32[] Small_(Texture from, RenderTextureReadWrite how) { var to = RenderTexture.GetTemporary(84, 144, 0, RenderTextureFormat.ARGB32, how); var old = RenderTexture.active; Graphics.Blit(from, to); RenderTexture.active = to; var t = new Texture2D(84, 144, TextureFormat.RGBA32, false, how == RenderTextureReadWrite.Linear); t.ReadPixels(new Rect(0, 0, 84, 144), 0, 0); t.Apply(); RenderTexture.active = old; RenderTexture.ReleaseTemporary(to); var p = t.GetPixels32(); Destroy(t); return p; }
    }
}
