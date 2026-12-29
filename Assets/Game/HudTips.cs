using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>The hints of the first minutes (Design/HINTS.md, words in Resources/screens.txt): a dark note beside the place it speaks of, with an orange frame around that place. Each is shown once in the life of a save, one at a time and one for each opening of a page, never over the middle of the field.
/// It catches no finger: the tap that closes it still does what it was meant to do. In the fight it goes by itself; only for the first crushing blow the fight stands still until the tap, because that is too quick to be read.</summary>
public partial class Hud
{
    enum Tip { Story, Fight, Ultimate, Hold, Auto, Lost, Level, Mark, Crush, Pass, Aim }          // the numbers are saved, so a new one goes to the end; Auto is not shown any more
    static readonly string[] TipKeys = { "hint.story", "hint.fight", "hint.ultimate", "hint.hold", "", "hint.lost", "hint.level", "hint.mark", "hint.crush", "hint.pass", "hint.aim" };
    const float TipStays = 6.5f, HoldsAtMost = 20, TipWide = 600;          // seconds in the fight; seconds the fight waits for a tap
    Canvas tips; RectTransform tipAt, tipFrame; CanvasGroup tipFade; Text tipText; Tip? tip; string tipPage = "", tipPlace; float tipSince, tipAsk; bool tipHad, tipGoes, tipHolds; string marked;          // tipHolds: the fight stands still for the hint; marked: the first tile of the home screen on which something waits

    static bool Seen_(Tip t) => Progress.Listed("hints", (int)t);
    static void Had(Tip t) { if (!Seen_(t)) Progress.Mark("hints", (int)t); }

    /// <summary>Which hint is due here and now, where it points, and what is filled in.</summary>
    (Tip tip, string place, string with)? Due_()
    {
        if (open == "home")
        {
            if (!StoryRun.Won(0) && !Seen_(Tip.Story)) return (Tip.Story, "homeplay", null);
            if (!Progress.Listed("fought", 0)) return null; bool raised = false; foreach (var j in Everybody()) raised |= Progress.Owns(j) && Progress.Level(j) > 1;
            if (!raised && !Seen_(Tip.Level)) return (Tip.Level, "homeheroes", null); if (marked != null && !Seen_(Tip.Mark)) return (Tip.Mark, marked, null); return null;
        }
        if (open == "chapter" && Newcomer) return Seen_(Tip.Story) ? null : (Tip.Story, "chapterfight", null);
        if (open == "result") return outcome is { won: false } && !Seen_(Tip.Lost) ? (Tip.Lost, "resultheroes", null) : null;
        // Chapter 6: the first enemy who gets as far as the heroes and walks on. Whoever has pointed at an enemy before knows it already.
        if (open == "" && !Seen_(Tip.Pass) && StoryRun.On && Arena.Fighting)
        {
            if (Hero.Wanted) Had(Tip.Pass); else if (Trial.Now.through > 0) foreach (var f in Fighter.All) if (f is Foe { Alive: true, Passer: true } && f.transform.position.x < Hero.One.transform.position.x + 1) return (Tip.Pass, "passed", null);
        }
        if (open != "" || !StoryRun.On || Hero.Auto || !Arena.Fighting || Time.unscaledTime - Arena.Began < 2.2f || blocks.Count == 0) return null;
        if (!Seen_(Tip.Crush) && Foe.Crusher is { } c && c.Crushing is >= 0 and < .6f) for (int i = 0; i < blocks.Count; i++) if (Full_(blocks[i], i, (h, n) => Stops(h, c)) is { } stop) return (Tip.Crush, stop.place, stop.name);
        if (!StoryRun.Won(0))
        {
            if (Arena.Round == 1 && !Seen_(Tip.Fight)) return (Tip.Fight, "row", null);
            if (!Seen_(Tip.Ultimate)) for (int i = 0; i < blocks.Count; i++) if (Full_(blocks[i], i, (_, _) => true) is { } full) return (Tip.Ultimate, full.place, full.name);
            if (Arena.Round == 2 && !Seen_(Tip.Hold)) for (int i = 0; i < blocks.Count; i++) if (blocks[i].who == Hero.One) return (Tip.Hold, "skill" + i, null);
        }
        else if (!Seen_(Tip.Aim)) for (int i = 0; i < blocks.Count; i++) if (Full_(blocks[i], i, (h, n) => h.AimsOf(n) != Hero.Aiming.None) is { } sends) return (Tip.Aim, sends.place, sends.name);          // from chapter 2 on, when tapping is known
        return null;
    }

    /// <summary>The first square of this block that shows a full ultimate of this kind: its place and its name.</summary>
    static (string place, string name)? Full_(Block b, int i, System.Func<Hero, int, bool> kind)
    {
        foreach (var (k, place) in new[] { (b.skill, "skill"), (b.great, "great") }) if (k.n >= 0 && k.who && k.who.ReadyFor(k.n) && kind(k.who, k.n)) return (place + i, k.who.GreatOf(k.n).name); return null;
    }

    /// <summary>This hero could stop the blow now: the ultimate is full, hits enemies (Celestia's does not) and gets there.</summary>
    static bool Stops(Hero h, Foe c) { var way = c.transform.position - h.transform.position; way.y = 0; return h.Ready && h.job != Job.Healer && way.magnitude < 7; }

    /// <summary>The player has tapped the picture of an ultimate.</summary>
    static void Greatly(Hero h, int n) { if (!h || !h.Alive) return; if (h.ReadyFor(n) && StoryRun.On) Had(Tip.Ultimate); h.Ask(n); }

    void Tips()
    {
        if (Playground.On) return; if (open != tipPage) { tipPage = open; tipHad = false; tipAsk = .3f; if (tip != null) tipGoes = true; }
        if (tip == null)
        {
            if ((tipAsk -= Time.unscaledDeltaTime) > 0 || Fading) return; tipAsk = .3f; if (tipHad && open != "" || Due_() is not { } due) return;
            Had(due.tip); tip = due.tip; tipPlace = due.place; tipSince = 0; tipHad = true; tipGoes = false; ShowTip(due.with == null ? Said(TipKeys[(int)due.tip]) : Said(TipKeys[(int)due.tip], due.with)); if (due.tip == Tip.Crush) tipHolds = Fx.Paused = true; return;
        }
        bool there = places.TryGetValue(tipPlace, out var at) && at && at.gameObject.activeInHierarchy; tipSince += Time.unscaledDeltaTime; if (!there || Tapped() && tipSince > .15f || open == "" && tipSince > (tipHolds ? HoldsAtMost : TipStays)) tipGoes = true;
        if (tipGoes && tipHolds) { tipHolds = false; if (open == "") Fx.Paused = false; }          // a page that was opened meanwhile holds the fight itself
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
            tips = Sheet("Tips", 5); var all = Whole(tips.transform, "All"); tipFade = all.gameObject.AddComponent<CanvasGroup>(); tipFade.blocksRaycasts = false; tipFrame = At(all, 0, 0, 10, 10); Flat(tipFrame, Amber).Round(24).Line(4);
            tipAt = At(all, 0, 0, TipWide, 100); Flat(Whole(tipAt, "Plate"), new Color(.09f, .09f, .13f, .94f)).Round(24);
            tipText = Word(At(tipAt, 34, 20, TipWide - 62, 60), "", 30, Color.white, TextAnchor.UpperLeft, true, false, true);
        }
        tips.gameObject.SetActive(true); tipFade.alpha = 0; tipText.text = words; float high = tipText.preferredHeight; tipText.rectTransform.sizeDelta = new Vector2(TipWide - 62, high); var size = new Vector2(TipWide, high + 44); tipAt.sizeDelta = size;
        // The note stands above the place, else beside or below it, inside the glass.
        float k = Screen.height / PageH; var board = new Rect(0, 0, Screen.width / k, PageH); var c = new Vector3[4]; places[tipPlace].GetWorldCorners(c); var spot = new Rect(c[0].x / k, board.height - c[1].y / k, (c[2].x - c[0].x) / k, (c[1].y - c[0].y) / k);          // not asked of the sheet: in the picture that makes it, it does not know its scale yet
        tipFrame.anchoredPosition = new Vector2(spot.x - 8, -spot.y + 8); tipFrame.sizeDelta = spot.size + new Vector2(16, 16); var view = Hint.Shrink(new Rect(0, 0, board.width, board.height)); float x = Mathf.Clamp(spot.center.x - size.x / 2, view.xMin, view.xMax - size.x), y;
        if (tipPage == "home" && spot.xMin - 30 - size.x >= view.xMin) { x = spot.xMin - 30 - size.x; y = Mathf.Clamp(spot.center.y - size.y / 2, view.yMin, view.yMax - size.y); }          // beside the menu nothing is covered, above it stand the coins
        else if (spot.yMin - 30 - size.y >= view.yMin) y = spot.yMin - 30 - size.y; else if (spot.yMax + 30 + size.y <= view.yMax) y = spot.yMax + 30; else { y = Mathf.Clamp(spot.center.y - size.y / 2, view.yMin, view.yMax - size.y); x = spot.xMin - 30 - size.x >= view.xMin ? spot.xMin - 30 - size.x : spot.xMax + 30; }
        tipAt.anchoredPosition = new Vector2(x, -y);
    }

    /// <summary>Only for checks: the words of the hint that is shown now, "" for none; and whether it lies on the glass with its frame round the place it speaks of.</summary>
    public static (string words, bool inside) TipState { get { if (one.tip == null || one.tipGoes) return ("", true); var c = new Vector3[4]; one.tipAt.GetWorldCorners(c); if (!one.places.TryGetValue(one.tipPlace, out var on) || !on) return (one.tipText.text, false); if ((on.TransformPoint(on.rect.center) - one.tipFrame.TransformPoint(one.tipFrame.rect.center)).magnitude > 12 * Screen.height / 1080f) return (one.tipText.text, false); return (one.tipText.text, c[0].x >= 0 && c[0].y >= 0 && c[2].x <= Screen.width && c[2].y <= Screen.height); } }
}
