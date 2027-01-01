using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The scenes of Story mode: the heroes speak before and after the fight of a chapter (Design/story/STORYMODE.md, "How a scene plays"). The words are the story lead's and stand in Resources/scenes.txt.
/// A painted place fills the glass. Whoever speaks is seen on a face card beside the words, with the face that belongs to the line (owner, 29 December 2026: "Throw in the face card better, u csn create diff emotion if needd"). A tap shows the whole line, the next one the next line; nothing moves on by itself. "Skip" ends only this scene.
/// Seen when a fight is started from the page of its chapter, not when it is only tried again; the scene after a fight is shown at the first win in any case.</summary>
public partial class Hud
{
    class Scene { public readonly List<(string who, string mood, string line)> before = new(), after = new(); }          // who: null for the line that stands alone; mood: "" for the calm face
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
                else if (line.StartsWith("! ")) s.before.Add((null, "", line[2..])); else if (line.StartsWith("> ")) s.after.Add((null, "", line[2..]));
                else { int at = line.IndexOf(": "); if (at < 1) continue; string who = line[..at], mood = ""; int open_ = who.IndexOf(" ("); if (open_ > 0 && who.EndsWith(")")) { mood = who[(open_ + 2)..^1]; who = who[..open_]; } (after ? s.after : s.before).Add((who, mood, line[(at + 2)..])); }
            }
            return scenes;
        }
    }
    List<(string who, string mood, string line)> Lines(int chapter, bool after) => chapter < 0 || chapter >= Scenes.Count ? new() : after ? Scenes[chapter].after : Scenes[chapter].before;

    /// <summary>The fight of a chapter from its page: first what the heroes say.</summary>
    void ToFight(int chapter) { fromPage = true; if (Lines(chapter, false).Count > 0) Tell(chapter, false); else StartStory(chapter); }
    /// <summary>Whether the scene after this fight is shown now, before its result.</summary>
    bool Told(int chapter, bool won) => !won || Lines(chapter, true).Count == 0 || !fromPage && Progress.Listed("told", chapter);
    void Tell(int chapter, bool after) { sceneOf = chapter; sceneAfter = after; Songs.Chapter = chapter; Songs.After = after; Open("scene"); }

    // ---------------------------------------------------------------- the page

    // One is in the scene, not in front of a chat (owner, 29 December 2026: "the story chat ui not very emersive"; Design/UI.md, "The story scene"): a painted place fills the glass, the words stand below on a soft dark without a box, beside the face of who says them.
    const string Court = "Places/court";                                  // the place behind them: a temple court with lanterns
    const float Letters = 46, Coming_ = .5f, Turning_ = .22f, FaceD = 520;          // letters a second; seconds a card needs to come and a face to change; how large the card is
    const float SaidW = 1500, SaidH = 124;                               // the place of the words: two rows
    /// <summary>Who may speak: the folder of the drawings, what stands before the mood in the name of the file, the moods in the sheet "faces" from left to right; one face may do for two, and the colour (Blocks_).</summary>
    static readonly Dictionary<string, (string art, string own, string[] sheet, int tone)> Cast = new() { ["Lin"] = ("lin", "", new[] { "angry", "calm", "soft" }, 0), ["Lielle"] = ("lielle", "", new[] { "glad", "sly calm" }, 1), ["Tansy"] = ("tansy", "", new[] { "glad", "calm", "worried" }, 2), ["Eva"] = ("evamor", "eva-", new[] { "calm" }, 3), ["Mor"] = ("evamor", "mor-", new[] { "", "", "calm" }, 3) };
    static readonly Color Day_ = new(.8f, .8f, .84f), Alone_ = new(.42f, .43f, .5f), Dusk_ = new(.5f, .52f, .62f);          // how bright a place is by day; the place and the hero after a lost fight
    static readonly (Color, Color)[] Blocks_ = { (new(.94f, .63f, .56f), new(.87f, .45f, .40f)), (new(.68f, .80f, .94f), new(.44f, .62f, .84f)), (new(.80f, .91f, .64f), new(.55f, .74f, .34f)), (new(.82f, .79f, .92f), new(.62f, .57f, .78f)) };

    // The views of the first twelve chapters, by the fight's number (Design/backgrounds/PLACES.md; drawn with Tools/comfy-style/backgrounds.py); later chapters have the court until theirs are drawn.
    static readonly string[] Views = { "lin-village", "mountain-yard", "ford", "mountain-yard", "valley-road", "elm-cross", "herb-village", "dawn-road", "dawn-road", "evening-road", "sheepfold-fork", "dawn-road" };
    static readonly Color Lit_ = new(.96f, .95f, .95f);          // a view that is dark by itself: a night or an evening
    /// <summary>The place of a chapter and how bright it is.</summary>
    static (string file, Color tone) Place_(int chapter) => chapter < 0 || chapter >= Views.Length ? (Court, Day_) : ("Places/" + Views[chapter], Views[chapter] is "lin-village" or "elm-cross" or "herb-village" or "evening-road" ? Lit_ : Day_);
    Color sceneTone;

    int sceneOf, beat; bool sceneAfter, sceneOver, sceneMoves; float typed, spare, shift, quiet_;          // spare: how far the place reaches past the glass at each side; shift: where it stands, -1 to 1; quiet_: how far the words of nobody have come
    List<(string who, string mood, string line)> said_; Slab view_, face_, faceWas; RectTransform faceCard; CanvasGroup faceFade; string facing; float here_, hop_, mix_; readonly Dictionary<string, Texture> moods_ = new();          // facing: whose card it is; here_: how far it is seen, hop_: how far it has come from the side, mix_: how far the new face lies over the old one. All 0 to 1
    RectTransform panel, strip; Text sceneLine, sceneName, alone; Slab more;

    void ScenePage()
    {
        if (screens.TryGetValue("scene", out var old)) { screens.Remove("scene"); Forget("scene", ref old); }
        said_ = Lines(sceneOf, sceneAfter); beat = 0; sceneOver = false; shift = quiet_ = 0; here_ = hop_ = mix_ = 0; facing = null; moods_.Clear(); foreach (var l in said_) if (l.who != null) Mood(l.who, l.mood);          // all faces are there before the first word
        var root = Whole(pages, "Scene"); screens["scene"] = root; float wide = ((RectTransform)pages).rect.width, side = EdgeR, left = EdgeL;
        var (file, tone) = Place_(sceneOf); sceneTone = tone; view_ = Behind_(root, "scene", tone, file); spare = Mathf.Min(90, (view_.rectTransform.sizeDelta.x - wide) / 2);
        var high = Flat(At(root, 0, 0, wide, 200), A(Night, .6f)); high.free = true; high.Foot(A(Night, 0));          // behind "Skip"
        // A soft dark at the foot, and on it the name and the words.
        var low = At(root, 0, PageH - 720, wide, 720); var shade = Flat(low, A(Night, 0)); shade.free = true; shade.Foot(A(Night, .9f)).Ramp(0, .8f);
        faceCard = At(root, left, PageH - EdgeB - FaceD, FaceD, FaceD); faceFade = faceCard.gameObject.AddComponent<CanvasGroup>(); faceFade.alpha = 0;
        faceWas = Draw(At(faceCard, 0, 0, FaceD, FaceD), null, new Rect(0, 0, 1, 1), Color.white).Round(34); face_ = Draw(At(faceCard, 0, 0, FaceD, FaceD), null, new Rect(0, 0, 1, 1), Color.white).Round(34);          // cut free of any ground, so no card stands behind it (owner, 31 December 2026)
        float from = left + FaceD + 60, w_ = Mathf.Min(SaidW, wide - from - side - 40); panel = At(root, from, PageH - EdgeB - FaceD / 2 - 70, w_, 230);
        sceneName = Word(At(panel, 0, 0, w_, 46), "", TextHead, White, thick: true); Flat(At(panel, 0, 58, 70, 3), Fire);
        sceneLine = Word(At(panel, 0, 80, w_, SaidH), "", TextHead, White, TextAnchor.UpperLeft, wrap: true); more = Flat(At(panel, w_ + 16, 98, 16, 16), Fire).Cut(8);
        // The words that nobody says: the heroes go, the place grows dark.
        strip = At(root, left + 40, PageH - 250, wide - left - side - 80, 150); alone = Word(Whole(strip, "Words"), "", TextHead, White, TextAnchor.MiddleCenter, wrap: true);
        var all = Whole(root, "Next"); places["scenenext"] = all; OnTap(Flat(all, Clear), NextLine);
        var skip = At(root, wide - side - 220, 0, 220, Finger); places["sceneskip"] = skip; OnTap(Flat(skip, Clear), SceneDone); Word(At(skip, 0, 24, 200, 60), Said("scene.skip"), TextBody, White, TextAnchor.MiddleRight, true);
        BackOn(root, "sceneback", "", SceneBack); Line_(); Blocking();
    }
    /// <summary>The painted place behind a page, a little larger than the glass, so that it can move. It stands on the lower edge.</summary>
    Slab Behind_(RectTransform root, string page, Color tone, string file = Court)
    {
        const float Own_ = 2048f / 944; float wide = ((RectTransform)pages).rect.width, high = Mathf.Max(PageH * 1.1f, wide * 1.06f / Own_); var s = Draw(Box(root, new Vector2(.5f, 0), 0, 0, high * Own_, high, new Vector2(.5f, 0)), null, new Rect(0, 0, 1, 1), tone);
        s.raycastTarget = true; larges.Add(new Large { page = page, on = s, file = file, part = s.part, old = () => default }); return s;
    }

    /// <summary>The face of this mood, the calm one if there is none.</summary>
    Pic Mood(string who, string mood)
    {
        if (!Cast.TryGetValue(who, out var c)) return new Pic { from = icons, part = new Rect(0, 0, 0, 0) }; Texture Of(string file) { if (!moods_.TryGetValue(file, out var t)) moods_[file] = t = Resources.Load<Texture>("Cards/" + c.art + "/" + file); return t; }
        foreach (string m in mood == "" ? new[] { "calm" } : new[] { mood, "calm" })
        {
            if (Of("face-" + c.own + m) is { } own && own) return new Pic { from = own, part = new Rect(0, 0, 1, 1), shape = 1 };
            const float e = .006f; int i = OnSheet(c.sheet, m); if (i >= 0) return new Pic { from = Of("faces"), part = new Rect((i + e) / 3, e, (1 - 2 * e) / 3, 1 - 2 * e), shape = 1 };
        }
        return new Pic { from = icons, part = new Rect(0, 0, 0, 0) };
    }
    static int OnSheet(string[] sheet, string mood) => System.Array.FindIndex(sheet, s => System.Array.IndexOf(s.Split(' '), mood) >= 0);
    /// <summary>The card shows who speaks now, and how.</summary>
    void Wears_(string who, string mood)
    {
        var p = Mood(who, mood); bool other = facing != who; if (!other && face_.picture == p.from && face_.part == p.part) return;
        faceWas.picture = other ? p.from : face_.picture; faceWas.part = other ? p.part : face_.part; face_.picture = p.from; face_.part = p.part; faceWas.SetAllDirty(); face_.SetAllDirty(); mix_ = other ? 1 : 0; if (other) hop_ = 0; facing = who;
    }

    /// <summary>Shows the line that is due, from its first letter.</summary>
    void Line_()
    {
        if (places.TryGetValue("sceneskip", out var skip) && skip) skip.gameObject.SetActive(beat < said_.Count - 1);          // on the last line nothing is left to skip
        if (beat >= said_.Count) return; var (who, mood, line) = said_[beat]; typed = quiet_ = 0; bool spoken = who != null; panel.gameObject.SetActive(spoken); strip.gameObject.SetActive(!spoken); more.enabled = false;
        if (!spoken) { alone.text = line; alone.color = A(White, 0); typed = line.Length; return; }
        Wears_(who, mood); sceneName.text = who; sceneName.color = Cast.TryGetValue(who, out var c) ? Blocks_[c.tone].Item1 : White; Letter();
    }
    /// <summary>The letters that are not there yet are written without colour, so no word jumps to the next row.</summary>
    void Letter() { var line = said_[beat].line; int n = Mathf.Min((int)typed, line.Length); sceneLine.text = n >= line.Length ? line : line[..n] + "<color=#00000000>" + line[n..] + "</color>"; more.enabled = n >= line.Length; if (more.enabled) more.rectTransform.anchoredPosition = new Vector2(Mathf.Min(sceneLine.preferredWidth, sceneLine.rectTransform.sizeDelta.x) + 18, -98); }

    void NextLine()
    {
        if (open != "scene" || sceneOver || beat >= said_.Count) return; var (who, _, line) = said_[beat];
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

    /// <summary>Once a picture: the letters come, the card comes, goes and changes its face, and the place moves a little behind it.</summary>
    void Speak()
    {
        sceneMoves = false; if (open != "scene" || !view_) return; float dt = Tick; string who = beat < said_.Count ? said_[beat].who : null;
        if (who != null && typed < said_[beat].line.Length) { sceneMoves = true; typed += dt * Letters; Letter(); }
        bool moved = false; float Go(float from, float to, float time) { if (from == to) return to; moved = true; return Mathf.MoveTowards(from, to, dt / time); }
        here_ = Go(here_, who != null ? 1 : 0, Coming_); hop_ = Go(hop_, who != null ? 1 : hop_, Coming_); mix_ = Go(mix_, 1, Turning_);
        shift = Go(shift, who == null ? 0 : who == "Lin" ? 1 : who == "Tansy" ? -1 : -.4f, 1.4f); quiet_ = Go(quiet_, who == null ? 1 : 0, Coming_);
        if (moved) { sceneMoves = true; Blocking(); }
    }
    /// <summary>Puts the card and the place where they are now.</summary>
    void Blocking()
    {
        float mid = Mathf.SmoothStep(-1, 1, (shift + 1) / 2), dark = Mathf.SmoothStep(0, 1, quiet_);
        view_.rectTransform.anchoredPosition = new Vector2(mid * spare, 0); view_.color = Color.Lerp(sceneTone, new Color(sceneTone.r * .54f, sceneTone.g * .54f, sceneTone.b * .6f), dark); if (strip.gameObject.activeSelf) alone.color = A(White, dark);
        faceFade.alpha = Mathf.SmoothStep(0, 1, here_); face_.color = A(Color.white, Mathf.SmoothStep(0, 1, mix_)); faceWas.color = A(Color.white, 1 - Mathf.SmoothStep(0, 1, mix_)); float late = 1 - hop_; faceCard.anchoredPosition = new Vector2(EdgeL - 70 * late * late, faceCard.anchoredPosition.y);
    }

    /// <summary>Only for checks: which line is shown, of how many, whether it is whole, and who speaks.</summary>
    public static (int beat, int all, bool whole, string who) SceneState => one.said_ == null || one.beat >= one.said_.Count ? (0, 0, false, "") : (one.beat, one.said_.Count, one.typed >= one.said_[one.beat].line.Length, one.said_[one.beat].who ?? "");
    /// <summary>Only for checks, on the open page: opens this scene; and how far the longest line of all scenes runs past its place (0 or less: every line fits).</summary>
    public static void ShowScene(int chapter, bool after) => one.Tell(chapter, after);
    public static float SceneOver()
    {
        float over = -999; var was = one.sceneLine.text; bool shown = one.strip.gameObject.activeSelf; one.strip.gameObject.SetActive(true); Canvas.ForceUpdateCanvases(); string sole = one.alone.text;
        foreach (var s in one.Scenes) foreach (var list in new[] { s.before, s.after }) foreach (var (who, _, line) in list) { var t = who == null ? one.alone : one.sceneLine; t.text = line; over = Mathf.Max(over, t.preferredHeight - t.rectTransform.rect.height); }
        one.sceneLine.text = was; one.alone.text = sole; one.strip.gameObject.SetActive(shown); return over;
    }
    /// <summary>Only for checks: how many scenes there are, and how many lines name somebody who is not in the cast.</summary>
    public static (int all, int strangers) ScenesRead { get { int bad = 0; foreach (var s in one.Scenes) foreach (var list in new[] { s.before, s.after }) foreach (var l in list) if (l.who != null && !Cast.ContainsKey(l.who)) bad++; return (one.Scenes.Count, bad); } }
    /// <summary>Only for checks: the moods in the lines that have no face of their own yet, "" if all have one.</summary>
    public static string Faceless { get { var none = new SortedSet<string>(); foreach (var s in one.Scenes) foreach (var list in new[] { s.before, s.after }) foreach (var l in list) if (l.who != null && l.mood != "" && Cast.TryGetValue(l.who, out var c) && OnSheet(c.sheet, l.mood) < 0 && !Resources.Load<Texture>("Cards/" + c.art + "/face-" + c.own + l.mood)) none.Add(l.who + " " + l.mood); return string.Join(", ", none); } }
}
