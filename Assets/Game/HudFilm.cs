using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The cards of the heroes that move. Whoever has "moving.bytes" and "moving.png" beside the drawing "portrait" (Tools/moving.py) moves, everybody else stays a drawing; nothing else has to be set.
/// The drawing is there at once. The moving one begins with the same moment, so it can come softly over it as soon as it is loaded. If it cannot be drawn or the phone saves its battery, the drawing stays.
/// All cards of the open page move together, up to 30 pictures a second each, but never more than AtOnce are drawn for one picture of the screen: with many cards they take turns. In the row of all heroes only the part that is seen is drawn, in the size it has there.
/// They stop when their page is no longer open, and their memory is given back as soon as nothing of them is seen.</summary>
public partial class Hud
{
    /// <summary>One moving card. part, grid: which part of the card is drawn and into how large a picture; into: that picture; now: moment of the loop, 0 to 1; count: pictures drawn so far; since: seconds since the last one; wait: seconds it still has to fall back behind its clock.</summary>
    class Reel { public string file; public Rect part; public Vector2Int grid; public Puppet puppet; public ResourceRequest load; public Texture layers; public Stage stage; public RenderTexture into; public bool runs; public float now, since, wait; public long count; public bool For(Large l) => l.film && l.loop == file && l.part == part && l.grid == grid; }
    readonly List<Reel> reels = new(), spent = new();     // spent: stopped, but the last picture is still seen on a page that fades away
    static readonly Dictionary<string, bool> moves = new();      // which cards can move; asked once, false also after something went wrong
    static readonly HashSet<string> broken = new();   // cards that should move and could not
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Fresh() { moves.Clear(); broken.Clear(); }          // the editor keeps them from the last run
    /// <summary>Whether large cards move. Off: they were black in the game (27 December 2026) and the cure is not seen in Unity yet; everybody has the still drawing and nothing is loaded.</summary>
    public static readonly bool Lively = true;
    const float Alike = 20;                           // so far, of 255, the first picture may be from the drawing; a good one is below 6, a black one above 80, one upside down above 50
    const float Coming = .4f, Beat = 1 / 30f;         // seconds until the moving card covers the drawing; seconds from one picture to the next
    const int AtOnce = 2;                             // so many cards at most are drawn for one picture of the screen
    const float Longest = 1.2f;                       // so many seconds at most a card falls behind, so that the heroes do not blink together
    const float Slower = .4f;                         // by this share it moves slower until it has; it never stands (owner: a card did not move at once)
    const int FilmW = 668, FilmH = 1156;              // like the drawing "portrait"
    float held_ = -1;                                 // only for checks: the moment that is held, below 0 none

    /// <summary>The clear pane over the drawing on which the moving card appears. Its picture holds only the part that is seen of it.</summary>
    void Film(Large l, Kit k)
    {
        if (k.art == null) return; var s = l.on; l.loop = File(k, "moving"); l.grid = new Vector2Int(FilmW, FilmH); bool row = l.page == "heroes";
        if (row) { var size = s.rectTransform.sizeDelta * Mathf.Clamp(pages.GetComponent<Canvas>().scaleFactor, .6f, 1); l.grid = new Vector2Int(Mathf.CeilToInt(size.x), Mathf.CeilToInt(size.y)); } else l.part = new Rect(0, 0, 1, 1);
        l.film = Draw(Whole(s.transform, "Film"), null, new Rect(0, 0, 1, 1), A(Color.white, 0)); l.film.round = s.round; l.film.painted = true; l.film.enabled = false;
    }

    /// <summary>All cards of this page that can move do so, all others stop. One that has just stopped and is still seen goes on where it was.</summary>
    void Choose(string page)
    {
        bool saving = false, asked = false; var want = new List<Reel>();
        foreach (var l in larges)
        {
            if (!l.film || l.page != page || !l.held || want.Exists(r => r.For(l)) || !Moves(l.loop)) continue; if (!asked) { asked = true; saving = Saving; } if (saving) break;
            var r = reels.Find(x => x.For(l)); if (r == null && (r = spent.Find(x => x.For(l) && (!x.runs || Shows(x)))) != null) spent.Remove(r); want.Add(r ?? new Reel { file = l.loop, part = l.part, grid = l.grid, load = Resources.LoadAsync<Texture2D>(l.loop) });
        }
        foreach (var r in reels) if (!want.Contains(r)) spent.Add(r); reels.Clear(); reels.AddRange(want);
    }
    bool Shows(Reel r) => r.into && larges.Exists(l => l.film && l.film.picture == r.into);
    static bool Moves(string file) { if (!Lively) return false; if (moves.TryGetValue(file, out bool can)) return can; var t = Resources.Load<TextAsset>(file); moves[file] = can = t; if (t) Resources.UnloadAsset(t); return can; }
    static void Fail(string file, string why) { Debug.LogWarning($"Moving card {file}: {why}, the drawing stays"); moves[file] = false; broken.Add(file); }

    /// <summary>One step of getting a card ready; false if there is nothing to do yet. Only one step of one card is done for a picture of the screen, so that opening a page with many of them does not stutter.</summary>
    bool Ready(Reel r)
    {
        if (r.puppet == null)
        {
            var t = Resources.Load<TextAsset>(r.file); try { r.puppet = new Puppet(t.bytes); r.now = r.puppet.Start; } catch (Exception e) { Fail(r.file, e.Message); } finally { if (t) Resources.UnloadAsset(t); } return true;
        }
        if (!r.load.isDone || !larges.Exists(l => l.loop == r.file && l.held)) return false; r.layers = r.load.asset as Texture; var look = Resources.Load<Shader>("Puppet"); if (!r.layers || !look || !look.isSupported) { Fail(r.file, r.layers ? "the shader does not work here" : "no picture"); return true; }
        r.stage = new Stage(r.puppet, r.layers, look, r.grid.x, r.grid.y, r.part); r.into = r.stage.Into; r.stage.Draw(r.now); r.count = 1;
        // Never a black card: before anybody sees it, the first picture is held against the drawing it is to cover.
        float off = Apart(r); if (off > Alike) { Fail(r.file, $"its first picture is {off:0} of 255 from the drawing"); return true; } r.wait = Later(r); r.runs = true; return true;
    }

    /// <summary>Every card has to begin with the moment of its drawing. So that the heroes still do not blink together, this one moves a little slower at first, until its blinks fall between those of the others.</summary>
    float Later(Reel r)
    {
        float best = 0, room = -1; if (!reels.Exists(o => o != r && o.runs)) return 0;
        for (float w = 0; w <= Longest + .01f; w += .1f) { float near = Blinking(r, w); if (near > room + .01f) { room = near; best = w; } } return best;
    }
    /// <summary>Seconds between a blink of this card, if it waits so long, and the nearest one of any other.</summary>
    float Blinking(Reel r, float wait)
    {
        static float In(float to, float from, float seconds) => Mathf.Repeat(to - from, 1) * seconds; float near = 99, all = r.puppet.Seconds;
        foreach (var o in reels) if (o != r && o.runs) foreach (float a in r.puppet.Blinks) foreach (float b in o.puppet.Blinks) { float d = Mathf.Repeat(wait + In(a, r.now, all) - o.wait - In(b, o.now, o.puppet.Seconds), all); near = Mathf.Min(near, d, all - d); }
        return near;
    }

    /// <summary>Whether any of it is on the screen.</summary>
    bool InSight(Reel r)
    {
        var glass = ((RectTransform)pages).rect; foreach (var l in larges) { if (!l.film || l.film.picture != r.into) continue; var t = l.film.rectTransform; var a = pages.InverseTransformPoint(t.TransformPoint(t.rect.min)); var b = pages.InverseTransformPoint(t.TransformPoint(t.rect.max)); if (a.x < glass.xMax && b.x > glass.xMin && a.y < glass.yMax && b.y > glass.yMin) return true; } return false;
    }

    /// <summary>The cards go on by one picture when it is time, those that wait longest first, and among equals the one with the fewest pictures. Runs by the clock of the pages, for the time of the game stands still behind them.</summary>
    void Turns()
    {
        float dt = Time.captureFramerate > 0 ? Tick : Mathf.Min(Time.unscaledDeltaTime, .1f); int run = 0; foreach (var r in reels) { if (!r.runs) continue; if (!InSight(r)) { r.since = 0; continue; } r.since += dt; run++; }
        // Two cards at 60 pictures a second are drawn by turns, one each time.
        int most = held_ >= 0 ? run : Mathf.Clamp(Mathf.CeilToInt(run * dt / Beat - .2f), 1, AtOnce);
        for (int n = 0; n < most; n++)
        {
            Reel next = null; foreach (var r in reels) if (r.runs && r.since > 0 && (held_ >= 0 || r.since >= Beat * .9f) && (next == null || r.since > next.since + .004f || r.since > next.since - .004f && r.count < next.count)) next = r; if (next == null) return;
            float back = Mathf.Min(next.wait, next.since * Slower); if (held_ < 0) next.wait -= back; next.now = held_ >= 0 ? held_ : (next.now + (next.since - back) / next.puppet.Seconds) % 1; next.since = 0; next.stage.Draw(next.now); next.count++;
        }
    }

    /// <summary>Every picture: the moving cards come over the drawings once they are there; what nobody sees any more is given back.</summary>
    void Roll()
    {
        foreach (var r in reels) if (!r.runs && Ready(r)) break; for (int i = reels.Count - 1; i >= 0; i--) if (broken.Contains(reels[i].file)) { spent.Add(reels[i]); reels.RemoveAt(i); }
        Turns();
        foreach (var l in larges)
        {
            if (!l.film) continue; if (!l.on.picture) { Dark(l); continue; }
            foreach (var r in reels) if (r.runs && r.For(l) && l.film.picture != r.into) { l.film.picture = r.into; l.film.color = A(Color.white, 0); l.film.enabled = true; l.film.SetAllDirty(); }
            if (!l.film.picture) continue; float a = Mathf.MoveTowards(l.film.color.a, 1, Tick / Coming); if (a != l.film.color.a) l.film.color = A(Color.white, a);
        }
        for (int i = spent.Count - 1; i >= 0; i--) { var r = spent[i]; if (r.load is { isDone: false } || Shows(r)) continue; spent.RemoveAt(i); Free(r); }
    }
    static void Dark(Large l) { if (!l.film || !l.film.picture) return; l.film.picture = null; l.film.enabled = false; l.film.SetAllDirty(); }

    void Free(Reel r)
    {
        r.stage?.Close(); r.stage = null; if (r.into) { r.into.Release(); Destroy(r.into); } var t = r.layers ? r.layers : r.load is { isDone: true } ? r.load.asset as Texture : null;
        if (t && !reels.Exists(x => x != r && x.file == r.file) && !spent.Exists(x => x != r && x.file == r.file)) Resources.UnloadAsset(t);
    }
    /// <summary>The pages outlive the scene for a moment (Parting): they keep the last picture of the cards and give it back themselves.</summary>
    List<RenderTexture> Hand() { spent.AddRange(reels); reels.Clear(); var all = new List<RenderTexture>(); while (spent.Count > 0) { var r = spent[^1]; spent.RemoveAt(spent.Count - 1); if (r.into) all.Add(r.into); r.into = null; Free(r); } return all; }
    /// <summary>The scene goes: all moving cards too.</summary>
    void Rolled() { spent.AddRange(reels); reels.Clear(); while (spent.Count > 0) { var r = spent[^1]; spent.RemoveAt(spent.Count - 1); Free(r); } }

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
    /// <summary>Only for checks: holds the moving cards at this moment of the loop, 0 to 1; below 0 it goes on.</summary>
    public static void Freeze(float moment) => one.held_ = moment;
    /// <summary>Only for checks: the cards that move ("" = none), how many pictures the slowest of them has drawn, how many cards move and how many could on this page, how many there are in memory, and on how many cards of the page they are fully seen.</summary>
    public static (string file, long frame, int cards, int could, int held, int seen) Films(string page)
    {
        int seen = 0, could = 0; long least = -1; string all = ""; foreach (var l in one.larges) if (l.page == page && l.film) { if (l.film.picture && l.film.color.a >= 1) seen++; if (l.held && Moves(l.loop)) could++; }
        foreach (var r in one.reels) { all += (all == "" ? "" : ", ") + r.file; least = least < 0 ? r.count : Math.Min(least, r.count); } return (all, least, one.reels.Count, could, one.spent.Count + one.reels.Count, seen);
    }
    /// <summary>Only for checks: how far the moving cards, each at its first moment, are from the drawings below them: mean difference of 255 over a small copy, the worst of all. A picture upside down, empty or in wrong colours gives a large number. -1 if none runs.</summary>
    public static float Unlike() { float worst = -1; foreach (var r in one.reels) if (r.runs) worst = Mathf.Max(worst, one.Apart(r)); return worst; }
    /// <summary>Only for checks: a small copy of every card that moves, its moment and how many pictures it has drawn.</summary>
    public static List<(string file, float moment, long count, Color32[] copy)> Copies() { var all = new List<(string, float, long, Color32[])>(); foreach (var r in one.reels) if (r.runs) all.Add((r.file, r.now, r.count, Small_(r.into, RenderTextureReadWrite.Linear, new Rect(0, 0, 1, 1)))); return all; }
    /// <summary>Only for checks: seconds between the nearest blinks of two different cards, 99 if only one moves.</summary>
    public static float Blinks() { float near = 99; foreach (var r in one.reels) if (r.runs) near = Mathf.Min(near, one.Blinking(r, r.wait)); return near; }
    /// <summary>Only for checks: milliseconds the processor needs to work out and hand over one card, the mean of many, and how many cards are drawn at most for a picture of the screen.</summary>
    public static (float card, int most) Cost() { int n = 0; var clock = System.Diagnostics.Stopwatch.StartNew(); for (int i = 0; i < 40; i++) foreach (var r in one.reels) if (r.runs) { r.stage.Draw(i / 40f); n++; } float ms = (float)clock.Elapsed.TotalMilliseconds; foreach (var r in one.reels) if (r.runs) r.stage.Draw(r.now); return (n == 0 ? 0 : ms / n, AtOnce); }
    /// <summary>Only for checks: what of moving cards is in memory anywhere: pictures drawn into, nets, packed layers, and their size in MB.</summary>
    public static (int pictures, int nets, int layers, float mb) Weight()
    {
        int a = 0, b = 0, c = 0; long all = 0; long Size(UnityEngine.Object o) => UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(o);
        foreach (var x in Resources.FindObjectsOfTypeAll<RenderTexture>()) if (x.name == "Film") { a++; all += Size(x); } foreach (var x in Resources.FindObjectsOfTypeAll<Mesh>()) if (x.name == "Puppet") { b++; all += Size(x); } foreach (var x in Resources.FindObjectsOfTypeAll<Texture2D>()) if (x.name == "moving") { c++; all += Size(x); } return (a, b, c, all / 1048576f);
    }
    float Apart(Reel r)
    {
        Texture still = null; foreach (var l in larges) if (l.loop == r.file && l.held) still = l.held; if (!still) return -1; r.stage.Draw(r.puppet.Start); var a = Small_(r.into, RenderTextureReadWrite.Linear, new Rect(0, 0, 1, 1)); var b = Small_(still, RenderTextureReadWrite.sRGB, r.part); r.stage.Draw(r.now);
        float sum = 0; for (int i = 0; i < a.Length; i++) sum += Mathf.Abs(a[i].r - b[i].r) + Mathf.Abs(a[i].g - b[i].g) + Mathf.Abs(a[i].b - b[i].b); return sum / a.Length / 3;
    }
    static Color32[] Small_(Texture from, RenderTextureReadWrite how, Rect part)
    {
        var to = RenderTexture.GetTemporary(84, 144, 0, RenderTextureFormat.ARGB32, how); var old = RenderTexture.active; var half = RenderTexture.GetTemporary(336, 576, 0, RenderTextureFormat.ARGB32, how); var next = RenderTexture.GetTemporary(168, 288, 0, RenderTextureFormat.ARGB32, how); half.filterMode = next.filterMode = FilterMode.Bilinear;
        Graphics.Blit(from, half, part.size, part.position); Graphics.Blit(half, next); Graphics.Blit(next, to); RenderTexture.ReleaseTemporary(half); RenderTexture.ReleaseTemporary(next); RenderTexture.active = to;          // smaller by halves: single points of the large picture would make every thin line a difference
        var t = new Texture2D(84, 144, TextureFormat.RGBA32, false, how == RenderTextureReadWrite.Linear); t.ReadPixels(new Rect(0, 0, 84, 144), 0, 0); t.Apply(); RenderTexture.active = old; RenderTexture.ReleaseTemporary(to); var p = t.GetPixels32(); Destroy(t); return p;
    }
}
