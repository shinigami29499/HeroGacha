using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The end of a story fight (Design/UI.md, drawings 08 and 09): won or lost, what it gave, and where to go on.</summary>
public partial class Hud
{
    (int chapter, bool won, IReadOnlyList<Reward> got)? outcome; float outcomeAt; bool fought;          // fought: this field was a story fight, so the end of the endless fight is never shown over it

    void Heed(int chapter, bool won, IReadOnlyList<Reward> got) { outcome = (chapter, won, got); outcomeAt = Time.unscaledTime; fought = true; }

    /// <summary>A moment after the fight has ended, its result; a lost one a little later, so that the last fall is seen.</summary>
    void Outcome() { if (outcome is { } o && open == "" && Time.unscaledTime - outcomeAt > (o.won ? .3f : 2)) Open("result"); }

    /// <summary>The fight after this chapter. The scene is loaded anew.</summary>
    void StartStory(int chapter) { Fx.Paused = false; StoryRun.Fight(chapter); }

    void ResultPage()
    {
        if (screens.TryGetValue("result", out var old)) { screens.Remove("result"); Forget("result", ref old); }
        if (outcome is not { } o) return; int chapter = o.chapter;
        var p = Panel("Result", 1400, 800, Said(o.won ? "result.won" : "result.lost"), out var back); screens["result"] = (RectTransform)p.parent; back.picture = blur;
        hub = "home";
        if (chapter >= 0 && chapter < Chapters.Count) Word(At(p, 0, 150, 1400, 60), Chapters[chapter].title, 44, Ink, TextAnchor.MiddleCenter, true, false);
        Word(At(p, 0, 230, 1400, 44), Said(o.got.Count > 0 ? "result.gained" : "result.nothing"), 30, Lead, TextAnchor.MiddleCenter, false, false);
        float x = 700 - o.got.Count * 130;
        foreach (var r in o.got) { var t = At(p, x + 20, 300, 220, 230); x += 260; Flat(t, A(Plate, .8f)).Cut(28); Worth(t, 55, 32, 110, r.what); Word(At(t, 0, 160, 220, 56), "+" + Amount(r.amount), 48, Ink, TextAnchor.MiddleCenter, true, false); }
        const float y = 590, h = 160, w = 400, gap = 40; bool more = o.won && chapter + 1 < StoryRun.Chapters;
        float at = (1400 - (more || !o.won ? 3 * w + 2 * gap : 2 * w + gap)) / 2;
        Press(p, at, y, w, h, "resulthome", Said("result.home"), Kind_.White, ToHome); at += w + gap;
        if (o.won)
        {
            Press(p, at, y, w, h, "resultagain", Said("result.again"), more ? Kind_.White : Kind_.Orange, () => StartStory(chapter)); at += w + gap;
            if (more) Press(p, at, y, w, h, "resultnext", Said("result.next"), Kind_.Orange, () => { came.Clear(); Read(chapter + 1); });
        }
        else
        {
            Press(p, at, y, w, h, "resultheroes", Said("result.heroes"), Kind_.White, () => { came.Clear(); Open("heroes"); }); at += w + gap;
            Press(p, at, y, w, h, "resultagain", Said("result.retry"), Kind_.Orange, () => StartStory(chapter));
        }
    }
}
