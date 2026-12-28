using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>The eight hints of the first minutes (Design/HINTS.md, words in Resources/screens.txt): a dark note beside the place it speaks of, with an orange frame around that place. Each is shown once in the life of a save, one at a time and one for each opening of a page, never over the middle of the field.
/// It catches no finger: the tap that closes it still does what it was meant to do. In the fight it goes by itself.</summary>
public partial class Hud
{
    enum Tip { Story, Fight, Ultimate, Hold, Auto, Lost, Level, Mark }          // in the order in which they come first when two are due; the numbers are saved
    static readonly string[] TipKeys = { "hint.story", "hint.fight", "hint.ultimate", "hint.hold", "hint.auto", "hint.lost", "hint.level", "hint.mark" };
    const float TipStays = 6.5f, TipWide = 620;          // seconds in the fight
    static int greats;          // ultimates the player has tapped since the game was started
    Canvas tips; RectTransform tipAt, tipFrame; CanvasGroup tipFade; Text tipText; Tip? tip; string tipPage = "", tipPlace; float tipSince, tipAsk; bool tipHad, tipGoes; string marked;          // marked: the first tile of the home screen on which something waits

    static bool Seen_(Tip t) => Progress.Listed("hints", (int)t);
    static void Had(Tip t) { if (!Seen_(t)) Progress.Mark("hints", (int)t); }

    /// <summary>Which hint is due here and now, where it points, and what is filled in.</summary>
    (Tip tip, string place, string with)? Due_()
    {
        if (open == "home" && !picking)
        {
            if (!StoryRun.Won(0) && !Seen_(Tip.Story)) return (Tip.Story, "homeplay", null);
            if (!Progress.Listed("fought", 0)) return null; bool raised = false; foreach (var j in Everybody()) raised |= Progress.Owns(j) && Progress.Level(j) > 1;
            if (!raised && !Seen_(Tip.Level)) return (Tip.Level, "homeheroes", null); if (marked != null && !Seen_(Tip.Mark)) return (Tip.Mark, marked, null); return null;
        }
        if (open == "chapter" && Newcomer) return Seen_(Tip.Story) ? null : (Tip.Story, "chapterfight", null);
        if (open == "result") return outcome is { won: false } && !Seen_(Tip.Lost) ? (Tip.Lost, "resultheroes", null) : null;
        if (open != "" || !StoryRun.On || Hero.Auto || !Arena.Fighting || Time.unscaledTime - Arena.Began < 2.2f || blocks.Count == 0) return null;
        if (!StoryRun.Won(0))
        {
            if (Arena.Round == 1 && !Seen_(Tip.Fight)) return (Tip.Fight, "row", null);
            if (!Seen_(Tip.Ultimate)) for (int i = 0; i < blocks.Count; i++) if (blocks[i].who && blocks[i].who.Ready) return (Tip.Ultimate, "great" + i, blocks[i].who.Kit.Ultimate.name);
            if (Arena.Round == 2 && !Seen_(Tip.Hold)) for (int i = 0; i < blocks.Count; i++) if (blocks[i].who == Hero.One) return (Tip.Hold, "skill" + i, null);
        }
        return greats >= 3 && !Seen_(Tip.Auto) ? (Tip.Auto, "auto", null) : null;
    }

    /// <summary>The player has tapped the picture of an ultimate.</summary>
    static void Greatly(Hero h) { if (!h.Alive) return; if (h.Ready && StoryRun.On) { greats++; Had(Tip.Ultimate); } h.Ask(); }

    void Tips()
    {
        if (Playground.On) return; if (open != tipPage) { tipPage = open; tipHad = false; tipAsk = .3f; if (tip != null) tipGoes = true; }
        if (tip == null)
        {
            if ((tipAsk -= Time.unscaledDeltaTime) > 0 || Fading) return; tipAsk = .3f; if (Hero.Auto && StoryRun.On && !Seen_(Tip.Auto)) Had(Tip.Auto); if (tipHad && open != "" || Due_() is not { } due) return;
            Had(due.tip); tip = due.tip; tipPlace = due.place; tipSince = 0; tipHad = true; tipGoes = false; ShowTip(due.with == null ? Said(TipKeys[(int)due.tip]) : Said(TipKeys[(int)due.tip], due.with)); return;
        }
        bool there = places.TryGetValue(tipPlace, out var at) && at && at.gameObject.activeInHierarchy; tipSince += Time.unscaledDeltaTime; if (!there || Tapped() && tipSince > .15f || open == "" && tipSince > TipStays) tipGoes = true;
        tipFade.alpha = Mathf.MoveTowards(tipFade.alpha, tipGoes ? 0 : 1, Tick * 6); if (tipGoes && tipFade.alpha <= 0) { tip = null; tips.gameObject.SetActive(false); }
    }

    /// <summary>A finger or the mouse has just come down.</summary>
    static bool Tapped()
    {
        if (Touchscreen.current is { } glass) { var all = glass.touches; for (int i = 0; i < all.Count; i++) if (all[i].press.wasPressedThisFrame) return true; }
        return Mouse.current is { } mouse && mouse.leftButton.wasPressedThisFrame;
    }

    void ShowTip(string words)
    {
        if (!tips)
        {
            tips = Sheet("Tips", 5); var all = Whole(tips.transform, "All"); tipFade = all.gameObject.AddComponent<CanvasGroup>(); tipFade.blocksRaycasts = false; tipFrame = At(all, 0, 0, 10, 10); Flat(tipFrame, Amber).Cut(14).Line(5);
            tipAt = At(all, 0, 0, TipWide, 100); Flat(Whole(tipAt, "Plate"), new Color(.09f, .09f, .13f, .97f)).Cut(12); var bar = Whole(tipAt, "Bar"); bar.anchorMax = new Vector2(0, 1); bar.sizeDelta = new Vector2(8, 0); bar.pivot = new Vector2(0, .5f); bar.anchoredPosition = Vector2.zero; Flat(bar, Amber);
            tipText = Word(At(tipAt, 34, 20, TipWide - 62, 60), "", 32, Color.white, TextAnchor.UpperLeft, true, false, true);
        }
        tips.gameObject.SetActive(true); tipFade.alpha = 0; tipText.text = words; float high = tipText.preferredHeight; tipText.rectTransform.sizeDelta = new Vector2(TipWide - 62, high); var size = new Vector2(TipWide, high + 44); tipAt.sizeDelta = size;
        // The note stands above the place, else beside or below it, inside the glass.
        var board = ((RectTransform)tips.transform).rect; var c = new Vector3[4]; places[tipPlace].GetWorldCorners(c); float k = tips.scaleFactor; var spot = new Rect(c[0].x / k, board.height - c[1].y / k, (c[2].x - c[0].x) / k, (c[1].y - c[0].y) / k);
        tipFrame.anchoredPosition = new Vector2(spot.x - 8, -spot.y + 8); tipFrame.sizeDelta = spot.size + new Vector2(16, 16); var view = Hint.Shrink(new Rect(0, 0, board.width, board.height)); float x = Mathf.Clamp(spot.center.x - size.x / 2, view.xMin, view.xMax - size.x), y;
        if (spot.yMin - 30 - size.y >= view.yMin) y = spot.yMin - 30 - size.y; else if (spot.yMax + 30 + size.y <= view.yMax) y = spot.yMax + 30; else { y = Mathf.Clamp(spot.center.y - size.y / 2, view.yMin, view.yMax - size.y); x = spot.xMin - 30 - size.x >= view.xMin ? spot.xMin - 30 - size.x : spot.xMax + 30; }
        tipAt.anchoredPosition = new Vector2(x, -y);
    }

    /// <summary>Only for checks: the words of the hint that is shown now, "" for none; and whether it lies on the glass.</summary>
    public static (string words, bool inside) TipState { get { if (one.tip == null || one.tipGoes) return ("", true); var c = new Vector3[4]; one.tipAt.GetWorldCorners(c); return (one.tipText.text, c[0].x >= 0 && c[0].y >= 0 && c[2].x <= Screen.width && c[2].y <= Screen.height); } }
}
