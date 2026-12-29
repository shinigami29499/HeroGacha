using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The end of a story fight (Design/UI.md, "The story scene"): the hero stands in the same place as the scene before, without a box: won or lost, what it gave, and where to go on.</summary>
public partial class Hud
{
    (int chapter, bool won, IReadOnlyList<Reward> got)? outcome; float outcomeAt; bool fought, slipped;          // slipped: lost because too many enemies got past the heroes; fought: this field was a story fight, so the end of the endless fight is never shown over it

    void Heed(int chapter, bool won, IReadOnlyList<Reward> got) { outcome = (chapter, won, got); outcomeAt = Time.unscaledTime; fought = true; slipped = !won && Trial.Now.through > 0 && Trial.Through >= Trial.Now.through; Progress.Mark("fought", 0); }

    /// <summary>A moment after the fight has ended, its result; a lost one a little later, so that the last fall is seen.</summary>
    void Outcome() { if (outcome is { } o && open == "" && Time.unscaledTime - outcomeAt > (o.won ? .3f : 2)) { if (Told(o.chapter, o.won)) Open("result"); else Tell(o.chapter, true); } }

    /// <summary>The fight after this chapter. The scene is loaded anew.</summary>
    void StartStory(int chapter) { Fx.Paused = false; StoryRun.Fight(chapter); }
    /// <summary>The same fight once more, without the scene before it.</summary>
    void Again_(int chapter) { fromPage = false; StartStory(chapter); }

    void ResultPage()
    {
        if (screens.TryGetValue("result", out var old)) { screens.Remove("result"); Forget("result", ref old); }
        if (outcome is not { } o) return; int chapter = o.chapter; var got = Given(o.got); hub = "home";
        var all = Whole(pages, "Result"); screens["result"] = all; var (file, tone) = Place_(o.chapter); Behind_(all, "result", o.won ? tone : Alone_, file); Air(all, o.won ? new Color(1, .80f, .50f, .6f) : new Color(.7f, .76f, .9f, .3f), o.won ? 26 : 12, o.won);
        float wide = ((RectTransform)pages).rect.width, unit = PageH / Screen.height, left = Mathf.Max(0, Screen.safeArea.xMin * unit), edge = Mathf.Max(60, (Screen.width - Screen.safeArea.xMax) * unit + 16);
        // The hero of the home screen, dimmed after a lost fight.
        var figure = Staged(all, "result", Kit.Of(Progress.HomeHero), left * Size + 560); if (!o.won && !Standing) Tint(figure, Dusk_, true); else if (!o.won) { figure.color = A(Dusk_, figure.color.a); figure.Far(Dusk_); }
        var shade = Flat(At(all, wide - 1500, 0, 1500, PageH), A(Night, 0)); shade.free = true; shade.Far(A(Night, .85f)).Ramp(0, .5f);
        const float W = 950, H = 960, half = (W - 30) / 2; var p = At(all, wide - edge - W, (PageH - H) / 2, W, H); Slide(p, 50);
        Flat(At(p, 0, 166, 150, 6), o.won ? Fire : Lead);
        Word(At(p, 0, 0, W - 80, slipped ? 118 : 166), Said(o.won ? "result.won" : "result.lost"), slipped ? 72 : 84, Color.white, thick: true); if (slipped) Word(At(p, 0, 108, W - 80, 48), Said("result.passed"), 34, Gold);
        if (chapter >= 0 && chapter < Chapters.Count) Word(At(p, 0, 196, W - 80, 60), Chapters[chapter].title, 44, White, thick: true);
        Word(At(p, 0, 262, W - 80, 44), Said(got.Count > 0 ? "result.gained" : "result.nothing"), 32, Dim);
        // What it gave, on its own light: the ground here is dark, so a soft pale glow carries the dark numbers.
        float x = 0; int nth = 0; foreach (var r in got) { var t = At(p, x, 320, 220, 220); x += 236; Flat(At(t, 14, 10, 192, 200), A(Color.white, .88f)).Round(30); Item_(t, 14, 8, 192, r.what, r.amount, "+", null, 0); Come(t, new Vector2(0, -Rise * 1.5f), .3f + .12f * nth++); }
        // Two white buttons, and below them the one that leads on.
        const float y = 640, on = H - MainH; bool more = o.won && chapter + 1 < StoryRun.Chapters;
        bool young = Newcomer; if (!young) Press(p, 0, y, half, 104, "resulthome", Said("result.home"), Kind_.White, ToHome);
        if (!o.won) Press(p, young ? 0 : half + 30, y, half, 104, "resultheroes", Said("result.heroes"), Kind_.White, () => { came.Clear(); Open("heroes"); });
        else if (more) Press(p, half + 30, y, half, 104, "resultagain", Said("result.again"), Kind_.White, () => Again_(chapter));
        if (more) Orange(p, W - MainW, on, true, "resultnext", Said("result.next"), () => { came.Clear(); Read(chapter + 1); }); else Orange(p, W - MainW, on, true, "resultagain", Said(o.won ? "result.again" : "result.retry"), () => Again_(chapter));
    }
}
