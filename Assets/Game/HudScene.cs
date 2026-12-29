using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The scenes of Story mode: the heroes speak before and after the fight of a chapter (Design/story/STORYMODE.md, "How a scene plays"). The words are the story lead's and stand in Resources/scenes.txt.
/// Only those who speak in the chapter are there: Lin at the left, Celestia at the right, Lielle a step behind her until she steps in front, in a painted place that fills the glass. Whoever speaks is lit and comes a little closer. A tap shows the whole line, the next one the next line; nothing moves on by itself. "Skip" ends only this scene.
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

    // One is in the scene, not in front of a chat (owner, 29 December 2026: "the story chat ui not very emersive"; Design/UI.md, "The story scene"): a painted place fills the glass, the heroes stand large in it, the words stand below on a soft dark without a box.
    const string Steps = "Stay behind me"; const int StepsIn = 6;          // the chapter and the words with which Lielle steps in front of Celestia, for good
    const string Court = "Places/court";                                  // the place behind them: a temple court with lanterns
    const float Letters = 46, Coming_ = .7f, Lighting = .4f, Closer = .03f;          // letters a second; seconds a hero needs to come and to be lit; how much larger she is while she speaks
    const float SaidW = 1500, SaidH = 124;                               // the place of the words: two rows
    static readonly string[] Cast = { "Lin", "Lielle", "Celestia" };      // from the back to the front
    static readonly Color Dim_ = new(.42f, .43f, .5f), Dusk_ = new(.5f, .52f, .62f), Day_ = new(.8f, .8f, .84f), Alone_ = new(.42f, .43f, .5f), Night_ = new(.34f, .37f, .52f);          // Dusk_: a hero who listens; Day_, Alone_: the place behind the heroes, and while nobody is there
    static readonly (Color, Color)[] Blocks_ = { (new(.94f, .63f, .56f), new(.87f, .45f, .40f)), (new(.68f, .80f, .94f), new(.44f, .62f, .84f)), (new(.95f, .85f, .58f), new(.88f, .69f, .31f)), (new(.82f, .79f, .92f), new(.62f, .57f, .78f)) };

    const string Village = "Places/village"; const int NightFight = 0, LinComes = 1;          // the first fight is the night of the ember: a village street with a burning house. Until its picture is there the court lies in the dark. LinComes: the scene Lin comes into with her first words
    /// <summary>The place of a chapter and how bright it is.</summary>
    static (string file, Color tone) Place_(int chapter) => chapter != NightFight ? (Court, Day_) : Resources.Load<Texture>(Village) ? (Village, new Color(.96f, .95f, .95f)) : (Court, Night_);
    Color sceneTone; bool Speaks(int who) { foreach (var s in new[] { Lines(sceneOf, false), Lines(sceneOf, true) }) foreach (var l in s) if (l.who == Cast[who]) return true; return false; }
    /// <summary>Words of nobody between spoken ones: the heroes stay, unlit. Before the first and after the last spoken line nobody is there.</summary>
    bool Between_ { get { bool before = false, after = false; for (int i = 0; i < said_.Count; i++) if (said_[i].who != null) { before |= i < beat; after |= i > beat; } return before && after; } }

    int sceneOf, beat; bool sceneAfter, sceneOver, sceneMoves; float typed, spare, shift, quiet_;          // spare: how far the place reaches past the glass at each side; shift: where it stands, -1 to 1; quiet_: how far the words of nobody have come
    List<(string who, string line)> said_; readonly Slab[] figures = new Slab[3]; readonly float[] lit = new float[3], here = new float[3]; Slab view_;          // lit: she speaks; here: she has come. Both 0 to 1
    RectTransform panel, strip; Text sceneLine, sceneName, alone; Slab more;

    void ScenePage()
    {
        if (screens.TryGetValue("scene", out var old)) { screens.Remove("scene"); Forget("scene", ref old); }
        said_ = Lines(sceneOf, sceneAfter); beat = 0; sceneOver = false; shift = quiet_ = 0; step_ = InFront ? 1 : 0; for (int i = 0; i < 3; i++) { figures[i] = null; lit[i] = here[i] = 0; }
        var root = Whole(pages, "Scene"); screens["scene"] = root; float wide = ((RectTransform)pages).rect.width, unit = PageH / Screen.height, side = Mathf.Max(60, (Screen.width - Screen.safeArea.xMax) * unit + 20), left = Mathf.Max(60, Screen.safeArea.xMin * unit + 20);
        var (file, tone) = Place_(sceneOf); sceneTone = tone; view_ = Behind_(root, "scene", tone, file); spare = Mathf.Min(90, (view_.rectTransform.sizeDelta.x - wide) / 2);
        bool three = Speaks(1);
        // The heroes: whole drawings, cut by the lower edge. On narrow glass three of them stand smaller. Lin and Celestia are turned towards each other.
        crowd = three ? Mathf.Min(1, wide * Size / 2300) : 1; var cast = Painted(root, 0, wide * Size);
        void Stand_(int who, string art, bool turned)
        {
            if (!Standing) { bool left_ = who == 0; var card = figures[who] = Draw(Box(cast, Vector2.zero, 0, 0, PanelWide, PanelHigh, new Vector2(left_ ? 0 : 1, 0)), null, new Rect(0, 0, 1, 1), Clear); larges.Add(new Large { page = "scene", on = card, file = "Cards/" + art + "/portrait", part = turned ? new Rect(1, 0, -1, 1) : new Rect(0, 0, 1, 1), old = () => new Pic { from = icons, part = new Rect(0, 0, 0, 0) } }); return; }
            var s = figures[who] = Draw(Hung(cast, Cast[who], 0, 0, 1, turned), null, new Rect(0, 0, 1, 1), Clear); var part = turned ? new Rect(1, 0, -1, 1) : new Rect(0, 0, 1, 1);
            larges.Add(new Large { page = "scene", on = s, file = "Cards/" + art + "/stand", part = part, old = () => new Pic { from = icons, part = new Rect(0, 0, 0, 0) } });
        }
        if (Speaks(0)) Stand_(0, "lin", true); if (three) Stand_(1, "lielle", !Standing); if (Speaks(2)) Stand_(2, "celeste", true);
        var high = Flat(At(root, 0, 0, wide, 200), A(Night, .6f)); high.free = true; high.Foot(A(Night, 0));          // behind "Skip"
        // A soft dark at the foot, and on it the name and the words.
        var low = At(root, 0, PageH - 550, wide, 550); var shade = Flat(low, A(Night, 0)); shade.free = true; shade.Foot(A(Night, .9f)).Ramp(0, .75f);
        float w_ = Mathf.Min(SaidW, wide - left - side); panel = At(root, Mathf.Clamp((wide - w_) / 2, left, wide - side - w_), PageH - 250, w_, 230);
        sceneName = Word(At(panel, 0, 0, w_, 46), "", 38, White, thick: true); Flat(At(panel, 0, 58, 70, 3), Fire);
        sceneLine = Word(At(panel, 0, 80, w_, SaidH), "", 42, White, TextAnchor.UpperLeft, wrap: true); more = Flat(At(panel, w_ + 16, 98, 16, 16), Fire).Cut(8);
        // The words that nobody says: the heroes go, the place grows dark.
        strip = At(root, left + 40, PageH - 250, wide - left - side - 80, 150); alone = Word(Whole(strip, "Words"), "", 45, White, TextAnchor.MiddleCenter, wrap: true);
        var all = Whole(root, "Next"); places["scenenext"] = all; OnTap(Flat(all, Clear), NextLine);
        var skip = At(root, wide - side - 220, 0, 220, Finger); places["sceneskip"] = skip; OnTap(Flat(skip, Clear), SceneDone); Word(At(skip, 0, 24, 200, 60), Said("scene.skip"), 32, White, TextAnchor.MiddleRight, true);
        for (int i = 0; i < 3; i++) here[i] = Came(i) && beat < said_.Count && said_[0].who != null ? .4f : 0; Line_(); Blocking();
    }
    float crowd = 1;
    /// <summary>The painted place behind a page, a little larger than the glass, so that it can move. It stands on the lower edge.</summary>
    Slab Behind_(RectTransform root, string page, Color tone, string file = Court)
    {
        const float Own_ = 2048f / 944; float wide = ((RectTransform)pages).rect.width, high = Mathf.Max(PageH * 1.1f, wide * 1.06f / Own_); var s = Draw(Box(root, new Vector2(.5f, 0), 0, 0, high * Own_, high, new Vector2(.5f, 0)), null, new Rect(0, 0, 1, 1), tone);
        s.raycastTarget = true; larges.Add(new Large { page = page, on = s, file = file, part = s.part, old = () => default }); return s;
    }

    /// <summary>Lielle stands in front of Celestia from her words in chapter 7 on.</summary>
    bool InFront { get { if (sceneOf != StepsIn) return sceneOf > StepsIn; if (sceneAfter) return true; for (int i = 0; i <= beat && i < said_.Count; i++) if (said_[i].line.Contains(Steps)) return true; return false; } }
    /// <summary>While the heroes are whole cards, only one has room at the right: whoever of Lielle and Celestia spoke last, or will speak first.</summary>
    int Right { get { int last = 0; for (int i = 0; i < said_.Count; i++) { int who = System.Array.IndexOf(Cast, said_[i].who); if (who < 1) continue; if (i <= beat || last == 0) last = who; if (i > beat) break; } return last == 0 ? 2 : last; } }
    /// <summary>In the first scene with the lantern Lin only comes by: she is not there before she speaks. Everybody else stands there from the start.</summary>
    bool Came(int who) { if (!Standing && who > 0 && Right != who) return false;  if (who != 0 || sceneOf != LinComes || sceneAfter) return true; for (int i = 0; i <= beat && i < said_.Count; i++) if (said_[i].who == Cast[0]) return true; return false; }

    /// <summary>Shows the line that is due, from its first letter.</summary>
    void Line_()
    {
        if (places.TryGetValue("sceneskip", out var skip) && skip) skip.gameObject.SetActive(beat < said_.Count - 1);          // on the last line nothing is left to skip
        if (beat >= said_.Count) return; var (who, line) = said_[beat]; typed = quiet_ = 0; bool spoken = who != null; panel.gameObject.SetActive(spoken); strip.gameObject.SetActive(!spoken); more.enabled = false;
        if (!spoken) { alone.text = line; alone.color = A(White, 0); typed = line.Length; return; }
        sceneName.text = who; int i = System.Array.IndexOf(Cast, who); sceneName.color = i < 0 ? White : Blocks_[i].Item1; Letter();
    }
    /// <summary>The letters that are not there yet are written without colour, so no word jumps to the next row.</summary>
    void Letter() { var line = said_[beat].line; int n = Mathf.Min((int)typed, line.Length); sceneLine.text = n >= line.Length ? line : line[..n] + "<color=#00000000>" + line[n..] + "</color>"; more.enabled = n >= line.Length; if (more.enabled) more.rectTransform.anchoredPosition = new Vector2(Mathf.Min(sceneLine.preferredWidth, sceneLine.rectTransform.sizeDelta.x) + 18, -98); }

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

    /// <summary>Once a picture: the letters come, the heroes come and go, the light goes to who speaks, and the place moves a little behind them.</summary>
    void Speak()
    {
        sceneMoves = false; if (open != "scene" || !view_) return; float dt = Tick; string who = beat < said_.Count ? said_[beat].who : null;
        if (who != null && typed < said_[beat].line.Length) { sceneMoves = true; typed += dt * Letters; Letter(); }
        bool moved = false; float Go(float from, float to, float time) { if (from == to) return to; moved = true; return Mathf.MoveTowards(from, to, dt / time); }
        for (int i = 0; i < 3; i++) { here[i] = Go(here[i], (who != null || Between_) && Came(i) ? 1 : 0, Coming_); lit[i] = Go(lit[i], who == Cast[i] ? 1 : 0, Lighting); }
        shift = Go(shift, who == Cast[0] ? 1 : who == null ? 0 : who == Cast[2] ? -1 : -.4f, 1.4f); quiet_ = Go(quiet_, who == null ? 1 : 0, Coming_); step_ = Go(step_, InFront ? 1 : 0, .6f);
        if (moved) { sceneMoves = true; Blocking(); }
    }
    float step_;          // how far Lielle has stepped in front

    /// <summary>Puts the heroes and the place where they are now. Sizes on a sheet 1080 high.</summary>
    void Blocking()
    {
        float wide = ((RectTransform)pages).rect.width * Size, mid = Mathf.SmoothStep(-1, 1, (shift + 1) / 2), dark = Mathf.SmoothStep(0, 1, quiet_);
        view_.rectTransform.anchoredPosition = new Vector2(mid * spare, 0); view_.color = Color.Lerp(sceneTone, new Color(sceneTone.r * .54f, sceneTone.g * .54f, sceneTone.b * .6f), dark); if (strip.gameObject.activeSelf) alone.color = A(White, dark);
        for (int i = 0; i < 3; i++)
        {
            var f = figures[i]; if (!f) continue; var r = f.rectTransform; float come = Mathf.SmoothStep(0, 1, here[i]), light = Mathf.SmoothStep(0, 1, lit[i]), off = 70 * (1 - come), front = Mathf.SmoothStep(0, 1, step_);
            if (!Standing) { r.anchoredPosition = new Vector2(i == 0 ? -off : wide + off, 0); r.localScale = Vector3.one * (1 + Closer * light); Tint(f, A(Color.Lerp(Dusk_, Color.white, light), come), i == 0); f.enabled = come > 0; continue; }
            // Where the eyes are, and how high the head: the same for all, only Lielle is a little smaller while she stands a step behind.
            float x = i == 0 ? 458 * crowd - off : i == 2 ? wide - 520 * crowd + off : wide - Mathf.Lerp(1190, 1130, front) * crowd + off, head = i == 1 ? Mathf.Lerp(288, 312, front) : 312;
            r.anchoredPosition = new Vector2(x, (1080 - 286) * crowd - 1080); r.localScale = Vector3.one * (head / Measures(Cast[i]).head * crowd * (1 + Closer * light)); f.color = A(Color.Lerp(Dusk_, Color.white, light), come); f.enabled = come > 0;
        }
        if (figures[1] && figures[2] && Standing) { int hers = figures[2].transform.GetSiblingIndex(), mine = figures[1].transform.GetSiblingIndex(); if (InFront != mine > hers) figures[1].transform.SetSiblingIndex(hers); }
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
