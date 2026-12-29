using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Only for checks (owner, 29 December 2026: "Back button not consitent location. Also some ui too close to edge"): goes through all pages and what lies over them, takes a picture of each and says WRONG where Back stands elsewhere, where something to read or to touch crosses the margin, and where words run out of their place.</summary>
public partial class Hud
{
    /// <summary>The glass is taken to have this safe area, in points from the lower left corner; null: that of the device.</summary>
    public static Rect? Hole;
    static Rect SafeA => Hole ?? Screen.safeArea;

    /// <summary>What the open page does wrong. back: whether a Back button belongs on it. "" if all is well.</summary>
    public static string Faults(bool back)
    {
        var h = one; float k = Screen.height / PageH; var root = h.open == "" ? h.fight : h.Root(h.open); if (!root) return " no page;"; string bad = ""; int seen = 0;
        foreach (var (name, r) in h.backs) { if (!r || !r.gameObject.activeInHierarchy || !r.IsChildOf(root)) continue; seen++; var a = OnGlass(r, r.rect); if (Mathf.Abs(a.xMin / k - EdgeL) > 1 || Mathf.Abs((Screen.height - a.yMax) / k - EdgeT) > 1 || Mathf.Abs(a.width / k - 128) > 1 || Mathf.Abs(a.height / k - 80) > 1) bad += $" {name} at {a.xMin / k:0}, {(Screen.height - a.yMax) / k:0}, {a.width / k:0} x {a.height / k:0};"; }
        if (back != seen > 0) bad += back ? " no Back;" : " a Back that does not belong here;";
        var inside = Rect.MinMaxRect(EdgeL - 1, EdgeB - 1, Screen.width / k - EdgeR + 1, PageH - EdgeT + 1); var said = new HashSet<string>();
        foreach (var g in root.GetComponentsInChildren<Graphic>())
        {
            if (!g.enabled || g.color.a * Through(g.transform) < .1f || !Read_(g, out var own, out string what)) continue; var a = OnGlass(g.rectTransform, own); a = Rect.MinMaxRect(a.xMin / k, a.yMin / k, a.xMax / k, a.yMax / k);
            var mask = g.GetComponentInParent<RectMask2D>(); bool list = mask;
            if (mask) { var m = OnGlass(mask.rectTransform, mask.rectTransform.rect); var seen_ = Rect.MinMaxRect(m.xMin / k, m.yMin / k, m.xMax / k, m.yMax / k); if (!seen_.Overlaps(a)) continue; a.xMin = Mathf.Max(a.xMin, seen_.xMin); a.xMax = Mathf.Min(a.xMax, seen_.xMax); }          // a list runs on under the lower edge
            string off = a.xMin < inside.xMin ? $"left {a.xMin:0}" : a.xMax > inside.xMax ? $"right {Screen.width / k - a.xMax:0}" : !list && a.yMin < inside.yMin ? $"below {a.yMin:0}" : !list && a.yMax > inside.yMax ? $"above {PageH - a.yMax:0}" : ""; if (off != "" && said.Add(what)) bad += $" {what} {off};";
            if (g is Text t && t.text != "" && Spills(t) is { } spill && said.Add("+" + what)) bad += $" {what} {spill};";
        }
        return bad;
    }

    /// <summary>What is read or touched: words, signs, and drawn buttons. own: the part of its box that is really filled.</summary>
    static bool Read_(Graphic g, out Rect own, out string what)
    {
        own = g.rectTransform.rect; what = "";
        if (g is Text t)
        {
            if (string.IsNullOrWhiteSpace(t.text)) return false; float w = Mathf.Min(own.width, t.preferredWidth), h = Mathf.Min(own.height, t.preferredHeight); int side = (int)t.alignment % 3, up = (int)t.alignment / 3;
            float x = side == 0 ? own.xMin : side == 1 ? own.center.x - w / 2 : own.xMax - w, y = up == 0 ? own.yMax - h : up == 1 ? own.center.y - h / 2 : own.yMin; own = new Rect(x, y, w, h); what = "\"" + (t.text.Length > 24 ? t.text[..24] : t.text).Replace('\n', ' ') + "\""; return true;
        }
        if (g is Prose) { what = "text"; return true; }
        if (g is not Slab s || s.soft > 0) return false; if (s.picture && (s.picture == one.icons && s.part != Cell("") || s.picture == one.menuSigns)) { what = $"sign in {g.transform.parent.name} {own.width:0}"; return true; }
        // A button: the plate itself takes the finger, or the pane that does lies over it.
        var tap = g.GetComponent<Tap>(); if (!tap) foreach (Transform x in g.transform.parent) if (x.TryGetComponent(out Tap other) && ((RectTransform)x).rect.width < 1000 && other.TryGetComponent(out Slab pane) && pane.color.a < .1f) { tap = other; break; }
        if (!tap || own.width > 1100 || own.height > 900) return false; what = "button"; foreach (var (name, r) in one.places) if (r && (r == tap.transform || r == tap.transform.parent)) what = name; return true;
    }
    static string Spills(Text t)
    {
        var r = t.rectTransform.rect; if (t.horizontalOverflow == HorizontalWrapMode.Overflow) return t.preferredWidth > r.width + 2 ? $"wider by {t.preferredWidth - r.width:0}" : null; return t.preferredHeight > r.height + 3 ? $"higher by {t.preferredHeight - r.height:0}" : null;
    }
    static float Through(Transform t) { float a = 1; for (; t; t = t.parent) if (t.TryGetComponent(out CanvasGroup g)) a *= g.alpha; return a; }
    static Rect OnGlass(RectTransform r, Rect own) { Vector3 a = r.TransformPoint(own.min), b = r.TransformPoint(own.max); return Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y)); }

    /// <summary>Every page once, on the glass as it is and then with a camera hole at the left and a bar for gestures below. Begins in the fight and ends there.</summary>
    public static IEnumerator Edges(StringWriter log, Func<string, string> touch, Func<string, IEnumerator> shot)
    {
        IEnumerator Calm() { yield return null; for (int i = 0; i < 200 && Fading; i++) yield return null; for (int i = 0; i < 45; i++) yield return null; }
        string size = Screen.width + "x" + Screen.height; int faults = 0, pages = 0; var saved = Progress.Team;
        IEnumerator One(string name, bool back = true)
        {
            yield return Calm(); string bad = Faults(back); pages++; if (bad != "") faults++; log.WriteLine($"page {name}, {size}{(Hole != null ? " with a hole" : "")}:{bad} {(bad == "" ? "ok" : "WRONG")}"); if (Hole == null) yield return shot($"page-{size}-{name}");
        }
        // What lies over the home screen and the fight, and states the list above does not reach. Without the hole only.
        IEnumerator More()
        {
            Open("home"); yield return Calm(); touch("homehero"); yield return One("home-line", false); one.Unsay(); touch("homeswap"); yield return One("home-board", false); one.Uncover(); touch("homehide"); yield return One("home-hidden", false); one.Uncover();
            one.outcome = (0, false, new List<Reward>()); Open("result"); yield return One("result-lost"); one.outcome = null;
            for (int c = one.Chapters.Count - 1; c > 0; c--) if (one.Chapters[c].world != one.Chapters[0].world) { ChapterBring(c); yield return One("chapters-world"); break; }
            Open(""); yield return Calm(); float speed = Fx.Speed; bool auto = Hero.Auto, blessed = Saved.Blessings; SetAuto(true); Fx.Speed = 3; yield return One("fight-x3", false); SetAuto(false); Fx.Speed = 1;
            Saved.Blessings = true; Boons.Ask(2); yield return One("fight-blessings", false); Boons.Take(0); Boons.Ask(3); Boons.Take(1); yield return One("fight-blessings-held", false); Boons.Begin(-1, 0); Saved.Blessings = blessed; Fx.Speed = speed; SetAuto(auto);
        }
        foreach (bool hole in new[] { false, true })
        {
            Hole = hole ? new Rect(Screen.width * .045f, Screen.height * .025f, Screen.width * .955f, Screen.height * .975f) : null; Fitted(one.fight); one.homeBuilt = default; one.built = default; one.framed = default; one.settingsBuilt = null; one.Forget("legend", ref one.legend); one.helpBuilt = default; one.Forget("pause", ref one.menu); one.Forget("title", ref one.title); one.Forget("end", ref one.end); one.tales.Clear();
            foreach (string page in new[] { "title", "home" }) { Open(page); yield return One(page, false); }
            foreach (string page in new[] { "chapters", "chapter", "ready", "recruit", "items", "shop", "missions", "mail", "pause", "settings", "legend", "news", "help", "heroes" }) { if (page == "chapter") one.chosen = 0; Open(page); yield return One(page); if (page != "settings") continue; for (int g = 1; g < 3; g++) { touch("setgroup" + g); yield return One("settings-" + g); } touch("setgroup0"); }
            foreach (var job in Heroes) { one.inStory = false; Turn(job); yield return One("hero-" + Kit.Of(job).hero); if (hole) continue; one.inStory = true; Open("hero"); yield return One("hero-" + Kit.Of(job).hero + "-story"); one.inStory = false; }
            Turn(Heroes[0]); yield return Calm(); touch("heroskill1"); yield return One("hero-note"); Open("skill"); yield return One("skill"); Open("raise"); yield return One("raise"); ShowCard("Lin", "lin"); yield return One("card");
            Open("recruit"); one.NoteOver("chances"); yield return One("recruit-chances"); one.NoteOver("past"); yield return One("recruit-past"); one.NoteOver("");
            one.sceneOf = 1; one.sceneAfter = false; Open("scene"); yield return One("scene"); one.outcome = (0, true, new List<Reward> { new(Reward.Of.Coins, 2 * Amounts.RoundCoins), new(Reward.Of.Books, 1) }); Open("result"); yield return One("result"); one.outcome = null; one.fought = false; Open("end"); yield return One("end"); Open(""); yield return Calm(); yield return One("fight", false);
            if (!hole) yield return More();
        }
        Hole = null; Fitted(one.fight); one.homeBuilt = default; one.built = default; one.framed = default; one.settingsBuilt = null; one.helpBuilt = default; one.Forget("legend", ref one.legend); one.Forget("pause", ref one.menu); one.Forget("title", ref one.title); one.Forget("end", ref one.end); Open("");
        log.WriteLine($"pages, {size}: {pages} looked at, {faults} with faults {(faults == 0 && string.Join(" ", saved) == string.Join(" ", Progress.Team) ? "ok" : "WRONG")}"); yield return Calm();
    }
}
