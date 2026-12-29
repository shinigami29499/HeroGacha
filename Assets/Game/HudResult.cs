using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The end of a story fight (Design/UI.md, drawings 08 and 09): won or lost, what it gave, and where to go on.</summary>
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
        var all = Whole(pages, "Result"); screens["result"] = all; var ground = Draw(Whole(all, "Ground"), page, new Rect(0, 0, 1, 1), Color.white); ground.raycastTarget = true; grounds.Add(ground);
        float wide = ((RectTransform)pages).rect.width, unit = PageH / Screen.height, left = Mathf.Max(0, Screen.safeArea.xMin * unit), edge = Mathf.Max(60, (Screen.width - Screen.safeArea.xMax) * unit + 16);
        // The hero of the home screen, dimmed after a lost fight.
        var figure = Staged(all, "result", Kit.Of(Progress.HomeHero), left); if (!o.won) figure.color = Dim_;
        const float W = 950, H = 960, half = (W - 30) / 2; var p = At(all, wide - edge - W, (PageH - H) / 2, W, H); Slide(p, 50);
        Flat(At(p, -10, -10, W + 20, 610), A(Color.white, .5f)).Cut(16); Flat(At(p, 0, 0, W, 590), A(Color.white, .96f)).Cut(10); Flat(At(p, 0, 0, W, 170), Ink).Cut(10); Flat(At(p, 40, 166, 150, 8), o.won ? Fire : Lead);
        Word(At(p, 40, 0, W - 80, slipped ? 118 : 166), Said(o.won ? "result.won" : "result.lost"), slipped ? 72 : 84, Color.white, thick: true, dark: false); if (slipped) Word(At(p, 40, 108, W - 80, 48), Said("result.passed"), 34, Gold, dark: false);
        if (chapter >= 0 && chapter < Chapters.Count) Word(At(p, 40, 196, W - 80, 60), Chapters[chapter].title, 44, Ink, thick: true, dark: false);
        Word(At(p, 40, 262, W - 80, 44), Said(got.Count > 0 ? "result.gained" : "result.nothing"), 32, Lead, dark: false);
        float x = 40; foreach (var r in got) { var t = At(p, x, 330, 205, 220); x += 220; Flat(t, A(Plate, .8f)).Cut(16); Worth(t, 52, 26, 100, r.what); Word(At(t, 0, 146, 205, 56), "+" + Amount(r.amount), 46, Ink, TextAnchor.MiddleCenter, true, false); }
        // Two white buttons, and below them the one that leads on.
        const float y = 640, on = H - MainH; bool more = o.won && chapter + 1 < StoryRun.Chapters;
        bool young = Newcomer; if (!young) Press(p, 0, y, half, 130, "resulthome", Said("result.home"), Kind_.White, ToHome);
        if (!o.won) Press(p, young ? 0 : half + 30, y, half, 130, "resultheroes", Said("result.heroes"), Kind_.White, () => { came.Clear(); Open("heroes"); });
        else if (more) Press(p, half + 30, y, half, 130, "resultagain", Said("result.again"), Kind_.White, () => Again_(chapter));
        if (more) Orange(p, W - MainW, on, true, "resultnext", Said("result.next"), () => { came.Clear(); Read(chapter + 1); }); else Orange(p, W - MainW, on, true, "resultagain", Said(o.won ? "result.again" : "result.retry"), () => Again_(chapter));
    }
}
