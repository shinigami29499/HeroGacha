using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The scenes of Story mode: the heroes speak before and after the fight of a chapter (Design/story/STORYMODE.md, "How a scene plays"). The words are the story lead's and stand in Resources/scenes.txt.
/// Lin stands at the left, Celestia at the right, Lielle a step behind her until she steps in front. Whoever speaks is bright. A tap shows the whole line, the next one the next line; nothing moves on by itself. "Skip" ends only this scene.
/// Seen when a fight is started from the page of its chapter, not when it is only tried again; the scene after a fight is shown at the first win in any case.</summary>
public partial class Hud
{
    class Scene { public readonly List<(string who, string line)> before = new(), after = new(); }          // who: null for the line that stands alone
    List<Scene> scenes; static bool fromPage;          // fromPage: this fight was started from the page of its chapter. Static, because every fight loads the scene anew
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Untold() => fromPage = false;

    List<Scene> Scenes
    {
        get
        {
            if (scenes != null) return scenes; scenes = new(); Scene s = null; bool after = false;
            foreach (var raw in (Resources.Load<TextAsset>("scenes") is { } file ? file.text : "").Split('\n'))
            {
                var line = raw.Trim(); if (line == "" || line.StartsWith("//")) continue;
                if (line.StartsWith("## ")) { scenes.Add(s = new Scene()); after = false; }
                else if (s == null) continue;
                else if (line == "[before]") after = false; else if (line == "[after]") after = true;
                else if (line.StartsWith("! ")) s.before.Add((null, line[2..])); else if (line.StartsWith("> ")) s.after.Add((null, line[2..]));
                else { int at = line.IndexOf(": "); if (at > 0) (after ? s.after : s.before).Add((line[..at], line[(at + 2)..])); }
            }
            return scenes;
        }
    }
    List<(string who, string line)> Lines(int chapter, bool after) => chapter < 0 || chapter >= Scenes.Count ? new() : after ? Scenes[chapter].after : Scenes[chapter].before;

    /// <summary>The fight of a chapter from its page: first what the heroes say.</summary>
    void ToFight(int chapter) { fromPage = true; if (Lines(chapter, false).Count > 0) Tell(chapter, false); else StartStory(chapter); }
    /// <summary>Whether the scene after this fight is shown now, before its result.</summary>
    bool Told(int chapter, bool won) => !won || Lines(chapter, true).Count == 0 || !fromPage && Progress.Listed("told", chapter);
    void Tell(int chapter, bool after) { sceneOf = chapter; sceneAfter = after; Open("scene"); }

    // ---------------------------------------------------------------- the page

    const string Steps = "Stay behind me"; const int StepsIn = 6;          // the chapter and the words with which Lielle steps in front of Celestia, for good
    const float SaidH = 250, Letters = 46;                               // Letters: a second
    static readonly string[] Cast = { "Lin", "Lielle", "Celestia" };      // from the back to the front
    static readonly Color Dim_ = new(.42f, .43f, .5f);
    static readonly (Color, Color)[] Blocks_ = { (new(.94f, .63f, .56f), new(.87f, .45f, .40f)), (new(.68f, .80f, .94f), new(.44f, .62f, .84f)), (new(.95f, .85f, .58f), new(.88f, .69f, .31f)) };

    int sceneOf, beat; bool sceneAfter, sceneOver, sceneMoves; float typed, came_;
    List<(string who, string line)> said_; readonly Slab[] figures = new Slab[3]; readonly List<(Slab slab, int who)> leaning = new();
    RectTransform panel, tag_, strip; Text sceneLine, sceneName, alone; Slab more;

    void ScenePage()
    {
        if (screens.TryGetValue("scene", out var old)) { screens.Remove("scene"); Forget("scene", ref old); }
        said_ = Lines(sceneOf, sceneAfter); beat = 0; came_ = 0; sceneOver = false; leaning.Clear(); System.Array.Clear(figures, 0, 3);
        var root = Whole(pages, "Scene"); screens["scene"] = root; float wide = ((RectTransform)pages).rect.width, unit = 1080f / Screen.height, side = Mathf.Max(60, (Screen.width - Screen.safeArea.xMax) * unit + 16), left = Mathf.Max(60, Screen.safeArea.xMin * unit + 16);
        var ground = Draw(Whole(root, "Ground"), page, new Rect(0, 0, 1, 1), Color.white); ground.raycastTarget = true; grounds.Add(ground);
        bool three = false; foreach (var s in new[] { Lines(sceneOf, false), Lines(sceneOf, true) }) foreach (var l in s) three |= l.who == "Lielle";
        void Lean(int who, float x, float y, float w, float h) { var s = Flat(At(root, x, y, w, h), Blocks_[who].Item1).Foot(Blocks_[who].Item2); s.lean = h * .25f; leaning.Add((s, who)); }
        Lean(0, 150, 120, 760, 250); Lean(0, 60, 410, 560, 330); Lean(2, wide - 840, 120, 760, 250); Lean(2, wide - 560, 410, 560, 330); if (three) Lean(1, wide / 2 - 60, 250, 300, 420);
        // The figures: whole drawings, the feet below the edge of the page. Lin and Celestia are turned towards each other.
        void Stand_(int who, string art, float w, float h, bool turned)
        {
            var r = At(root, 0, 0, w, h); var s = figures[who] = Draw(r, null, new Rect(0, 0, 1, 1), Dim_); var part = turned ? new Rect(1, 0, -1, 1) : new Rect(0, 0, 1, 1);
            larges.Add(new Large { page = "scene", on = s, file = "Cards/" + art + "/stand", part = part, old = () => new Pic { from = icons, part = new Rect(0, 0, 0, 0) } });
        }
        Stand_(0, "lin", 1024, 1188, true); if (three) Stand_(1, "lielle", 893, 1250, false); Stand_(2, "celeste", 864, 1210, true);
        // The panel with the line and the name of who says it.
        float pw = Mathf.Min(1800, wide - left - side); panel = At(root, (wide - pw) / 2, 1080 - SaidH - 40, pw, SaidH); Flat(At(panel, -10, -10, pw + 20, SaidH + 20), A(Color.white, .45f)).Cut(16); Flat(At(panel, 0, 0, pw, SaidH), A(Color.white, .96f)).Cut(10);
        tag_ = At(panel, 0, 0, 520, 76); Flat(At(tag_, 0, 0, 520, 76), Ink); sceneName = Word(At(tag_, 0, 0, 520, 76), "", 44, Color.white, TextAnchor.MiddleCenter, true, false);
        sceneLine = Word(At(panel, 60, 76, pw - 160, SaidH - 76), "", 48, Ink, dark: false, wrap: true); more = Flat(At(panel, pw - 62, SaidH - 62, 30, 30), Fire).Cut(15);
        // The line that nobody says, on a dark strip across the page.
        strip = Whole(root, "Strip"); strip.anchorMin = new Vector2(0, .5f); strip.anchorMax = new Vector2(1, .5f); strip.sizeDelta = new Vector2(0, 220); Flat(Whole(strip, "Dark"), A(Night, .93f)); var words = Whole(strip, "Words"); words.offsetMin = new Vector2(left + 40, 0); words.offsetMax = new Vector2(-side - 40, 0); alone = Word(words, "", 52, Color.white, TextAnchor.MiddleCenter, true, false, true);
        var all = Whole(root, "Next"); places["scenenext"] = all; OnTap(Flat(all, Clear), NextLine);
        Press(root, wide - side - SmallW, 40, SmallW, SmallH, "sceneskip", Said("scene.skip"), Kind_.White, SceneDone, true, 36);
        Line_();
    }

    /// <summary>Lielle stands in front of Celestia from her words in chapter 7 on.</summary>
    bool InFront { get { if (sceneOf != StepsIn) return sceneOf > StepsIn; if (sceneAfter) return true; for (int i = 0; i <= beat && i < said_.Count; i++) if (said_[i].line.Contains(Steps)) return true; return false; } }

    /// <summary>Shows the line that is due, from its first letter.</summary>
    void Line_()
    {
        if (places.TryGetValue("sceneskip", out var skip) && skip) skip.gameObject.SetActive(beat < said_.Count - 1);          // on the last line nothing is left to skip
        if (beat >= said_.Count) return; var (who, line) = said_[beat]; typed = 0; bool spoken = who != null; panel.gameObject.SetActive(spoken); strip.gameObject.SetActive(!spoken); more.enabled = false;
        if (!spoken) { alone.text = line; typed = line.Length; return; }
        sceneName.text = who; tag_.anchoredPosition = new Vector2(who == "Lin" ? 0 : panel.sizeDelta.x - 520, 0); Letter();
    }
    /// <summary>The letters that are not there yet are written without colour, so no word jumps to the next row.</summary>
    void Letter() { var line = said_[beat].line; int n = Mathf.Min((int)typed, line.Length); sceneLine.text = n >= line.Length ? line : line[..n] + "<color=#00000000>" + line[n..] + "</color>"; more.enabled = n >= line.Length; }

    void NextLine()
    {
        if (open != "scene" || sceneOver || beat >= said_.Count) return; var (who, line) = said_[beat];
        if (who != null && typed < line.Length) { typed = line.Length; Letter(); return; }
        if (++beat < said_.Count) Line_(); else SceneDone();
    }

    /// <summary>On from the scene: into the fight, or to the result.</summary>
    void SceneDone()
    {
        if (open != "scene" || sceneOver) return; sceneOver = true; if (!sceneAfter) { StartStory(sceneOf); return; } Progress.Mark("told", sceneOf); Open("result");
    }
    /// <summary>The back key: to the page of the chapter, or on to the result.</summary>
    void SceneBack() { if (sceneAfter) SceneDone(); else if (!sceneOver) Read(sceneOf); }

    /// <summary>Once a picture: the letters come, the figures take their places, the light goes to who speaks.</summary>
    void Speak()
    {
        sceneMoves = false; if (open != "scene" || !figures[0]) return; float dt = Tick; came_ = Mathf.Min(1, came_ + dt / .45f); string who = beat < said_.Count ? said_[beat].who : null;
        if (who != null && typed < said_[beat].line.Length) { sceneMoves = true; typed += dt * Letters; Letter(); }
        float off = 90 * Mathf.Pow(1 - came_, 3), wide = ((RectTransform)pages).rect.width; bool front = InFront; sceneMoves |= came_ < 1;
        for (int i = 0; i < 3; i++)
        {
            var f = figures[i]; if (!f) continue; var r = f.rectTransform; var goal = i == 0 ? new Vector2(-150 - off, -10) : i == 2 ? new Vector2(wide - 864 + off, 20) : front ? new Vector2(wide - 1280 + off, 10) : new Vector2(wide - 1320 + off, -30);
            if (came_ < 1 || i != 1) { if (r.anchoredPosition != goal) r.anchoredPosition = goal; } else if (r.anchoredPosition != goal) { r.anchoredPosition = Vector2.MoveTowards(r.anchoredPosition, goal, dt * 200); sceneMoves = true; }
            if (i == 1) { int at = figures[2].transform.GetSiblingIndex(), mine = r.GetSiblingIndex(); if (front != mine > at) r.SetSiblingIndex(at); }
            f.color = To(f.color, who == Cast[i] ? Color.white : Dim_);
        }
        foreach (var (slab, i) in leaning) slab.color = To(slab.color, A(Blocks_[i].Item1, who == Cast[i] ? 1 : .4f));
        Color To(Color from, Color to) { if (from == to) return to; sceneMoves = true; var c = Vector4.MoveTowards(from, to, dt * 6); return c; }
    }

    /// <summary>Only for checks: which line is shown, of how many, whether it is whole, and who speaks.</summary>
    public static (int beat, int all, bool whole, string who) SceneState => one.said_ == null || one.beat >= one.said_.Count ? (0, 0, false, "") : (one.beat, one.said_.Count, one.typed >= one.said_[one.beat].line.Length, one.said_[one.beat].who ?? "");
    /// <summary>Only for checks, on the open page: opens this scene; and how far the longest line of all scenes runs past its place (0 or less: every line fits).</summary>
    public static void ShowScene(int chapter, bool after) => one.Tell(chapter, after);
    public static float SceneOver()
    {
        float over = -999; var was = one.sceneLine.text; bool shown = one.strip.gameObject.activeSelf; one.strip.gameObject.SetActive(true); Canvas.ForceUpdateCanvases(); string sole = one.alone.text;
        foreach (var s in one.Scenes) foreach (var list in new[] { s.before, s.after }) foreach (var (who, line) in list) { var t = who == null ? one.alone : one.sceneLine; t.text = line; over = Mathf.Max(over, t.preferredHeight - t.rectTransform.rect.height); }
        one.sceneLine.text = was; one.alone.text = sole; one.strip.gameObject.SetActive(shown); return over;
    }
    /// <summary>Only for checks: how many scenes there are, and how many lines name somebody who is not in the cast.</summary>
    public static (int all, int strangers) ScenesRead { get { int bad = 0; foreach (var s in one.Scenes) foreach (var list in new[] { s.before, s.after }) foreach (var l in list) if (l.who != null && System.Array.IndexOf(Cast, l.who) < 0) bad++; return (one.Scenes.Count, bad); } }
}
