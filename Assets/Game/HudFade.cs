using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>How the pages come and go: softly, because the step from the dark fight to the light paper would be a flash. Time does not matter here, the fight stands still behind them.
/// The pages lie one above the other in a fixed order. A page further up comes over the one below and lets it go once it covers it; on the way back it fades away and the lower one is already there. Whatever is touched next, no page ever jumps.</summary>
public partial class Hud
{
    /// <summary>Seconds a page needs to come or to go; the same after the scene was loaded anew, from a light page straight into the dark fight; and seconds until another weather is seen behind the menu.</summary>
    public const float Soft = .45f, Leaving = .75f, Turning = .5f;
    static readonly string[] Order = { "home", "chapters", "chapter", "recruit", "items", "shop", "missions", "mail", "pause", "settings", "legend", "news", "heroes", "hero", "skill", "card", "raise", "help", "team", "members", "play", "end", "scene", "result", "title" };          // from the lowest to the highest

    /// <summary>One page on its way. share: 0 away, 1 fully there. going: it was made anew, this is the old one that only fades away.</summary>
    class Leaf { public int rank; public RectTransform root; public CanvasGroup group; public float share; public bool going; }
    readonly List<Leaf> leaves = new();              // from the lowest to the highest
    readonly List<Slab> grounds = new(); string open = "";

    /// <summary>The page that is open or coming, "" in the fight.</summary>
    public static string Page => one ? one.open : "";
    /// <summary>Whether a page is still coming or going, or the weather behind the menu still changing.</summary>
    public static bool Fading { get { if (one && one.mist > 0 || Parting.Left) return true; if (one && one.sheet && (one.sheetGoes || one.sheetShare < 1)) return true; if (one) foreach (var l in one.leaves) if (l.share > 0 && (l.share < 1 || !one.Mine(l))) return true; return false; } }

    bool Mine(Leaf l) => !l.going && open != "" && Order[l.rank] == open;
    RectTransform Root(string name) => name switch { "title" => title, "home" => home, "chapters" => chapterList, "chapter" => chapterPage, "pause" => menu, "settings" => settings, "legend" => legend, "news" => news, "heroes" => gallery, "hero" => book, "team" => team, "help" => help, "play" => play, "end" => end, _ => screens.TryGetValue(name, out var made) ? made : null };

    /// <summary>The time from one picture to the next, never so long that a hitch would make the page jump.</summary>
    static float Tick => Time.captureFramerate > 0 ? 1f / Time.captureFramerate : Mathf.Min(Time.unscaledDeltaTime, 1 / 30f);
    /// <summary>How much of a page is seen. Colours are mixed in linear light, so a little light over dark is seen at once, and the last bit of light under dark is seen until the end: the change must be gentle at both ends, a little more at the beginning. Measured with the real pages: at most about 6 of 255 from one picture to the next at 60 a second; share^1.5, gentle only at the beginning, gave 11 where dark cards cover the light page.</summary>
    public static float Seen(float share) => 1 - Mathf.Pow(1 - Mathf.Pow(Mathf.Clamp01(share), 1.8f), 1.5f);

    /// <summary>From now on this page is the open one. It has been made already.</summary>
    void Show(string what)
    {
        open = what; bool made = false;
        for (int i = 0; i < Order.Length; i++)
        {
            var root = Root(Order[i]); if (!root || leaves.Exists(l => l.root == root)) continue; made = true;
            int at = leaves.FindIndex(l => l.rank >= i); var leaf = new Leaf { rank = i, root = root, group = root.gameObject.AddComponent<CanvasGroup>() }; root.gameObject.SetActive(false); leaves.Insert(at < 0 ? leaves.Count : at, leaf);          // below the old one of the same page
        }
        if (made) foreach (var l in leaves) l.root.SetAsLastSibling();
        bool covered = false;
        for (int i = leaves.Count - 1; i >= 0; i--)
        {
            var l = leaves[i]; bool mine = Mine(l); l.group.blocksRaycasts = mine;
            if (mine) { if (covered) l.share = 1; l.group.alpha = Seen(l.share); l.root.gameObject.SetActive(true); }          // under a page that covers everything it may be there at once
            covered |= l.share >= 1 && Order[l.rank] != "play";          // the playground hides nothing
        }
        Hold(what); Bare(Covering);          // a way back to the fight: the camera has all back before the next picture
        // Paper is a little darker while the light outside is low.
        var tone = Weather.Snowing ? Color.white : new Color(.93f, .93f, .94f); grounds.RemoveAll(g => !g); foreach (var g in grounds) if (g.color != tone) g.color = tone;
    }

    // Another weather behind the menu: the old soft picture lies over the new one and fades away.
    RenderTexture former; Slab veil; float mist; bool stale;          // mist: how much of the old picture is left; stale: chosen once more meanwhile, comes afterwards

    /// <summary>The weather is another one: the soft picture follows without a jump.</summary>
    void Change()
    {
        if (mist > 0) { stale = true; return; } if (!blur || !menuBack) { Blur(); return; }
        if (!former) former = new RenderTexture(blur.width, blur.height, 0) { name = "Former" }; Graphics.Blit(blur, former); Blur();
        if (!veil) { var r = Whole(menuBack.transform, "Former"); veil = Draw(r, former, new Rect(0, 0, 1, 1), menuBack.color); } mist = 1; Thin();
    }
    void Thin() { veil.color = A(menuBack.color, Mathf.SmoothStep(0, 1, mist)); if (veil.enabled != mist > 0) veil.enabled = mist > 0; }

    void LateUpdate()
    {
        if (mist > 0) { mist = Mathf.MoveTowards(mist, 0, Tick / Turning); Thin(); if (mist <= 0 && stale) { stale = false; Change(); } }
        Slides(); Speak(); Roll(); Loops(); bool covered = false; float step = Tick / (open == "hero" ? Soft * 1.3f : Soft); int now = Array.IndexOf(Order, open);
        for (int i = leaves.Count - 1; i >= 0; i--)
        {
            var l = leaves[i]; if (l.share <= 0 && !Mine(l)) { if (l.root.gameObject.activeSelf || l.going) Away(l); continue; }
            if (Mine(l)) { l.share = Mathf.MoveTowards(l.share, 1, step); covered = l.share >= 1 && Order[l.rank] != "play"; } else if (covered) l.share = 0; else if (l.going || l.rank > now) l.share = Mathf.MoveTowards(l.share, 0, step);          // one further down waits until it is covered
            if (l.share <= 0) Away(l); else if (l.group.alpha != Seen(l.share)) l.group.alpha = Seen(l.share);
        }
        var hud = fight.parent.gameObject; bool see = open == "" || !covered && open != "play"; if (hud.activeSelf != see) hud.SetActive(see);          // no blocks of the team in the playground
        Rest();
    }

    // Parts of a page that come from the side while it opens. Only their place changes, nothing is drawn anew.
    const float SlideTime = .32f; readonly List<(RectTransform at, float goal, float off, float since)> slides = new();
    /// <summary>This part comes to its place from so far to the right (below 0: from the left).</summary>
    void Slide(RectTransform r, float off) { slides.Add((r, r.anchoredPosition.x, off, 0)); r.anchoredPosition += new Vector2(off, 0); }
    void Slides()
    {
        for (int i = slides.Count - 1; i >= 0; i--)
        {
            var (at, goal, off, since) = slides[i]; if (!at) { slides.RemoveAt(i); continue; } since += Tick; float left = 1 - Mathf.Clamp01(since / SlideTime); at.anchoredPosition = new Vector2(goal + off * left * left * left, at.anchoredPosition.y);
            if (left <= 0) slides.RemoveAt(i); else slides[i] = (at, goal, off, since);
        }
    }

    /// <summary>Nothing of this page is seen any more: its large pictures go, and an old one goes altogether.</summary>
    void Away(Leaf l)
    {
        foreach (var x in larges) if (x.on && x.on.transform.IsChildOf(l.root)) Leave(x); l.root.gameObject.SetActive(false); if (!l.going) return;
        larges.RemoveAll(x => !x.on || x.on.transform.IsChildOf(l.root)); leaves.Remove(l); Destroy(l.root.gameObject);
    }

    /// <summary>A page is made anew: the old one fades away above the new one, or goes at once if nobody sees it.</summary>
    void Forget(string page, ref RectTransform it)
    {
        if (!it) return; var root = it; it = null; foreach (var x in larges) if (x.page == page) x.page = "old";
        var leaf = leaves.Find(l => l.root == root); if (leaf == null) { Destroy(root.gameObject); return; } leaf.going = true; leaf.group.blocksRaycasts = false; if (leaf.share <= 0) Away(leaf); else if (leaf.share >= 1) foreach (var g in grounds) if (g && g.transform.IsChildOf(root)) g.enabled = false;          // the new page has the same paper; a second one would shine through the cards for a moment
    }

    /// <summary>The scene is about to be loaded anew: the open page stays on the glass and fades away over the new fight.</summary>
    public static void Part()
    {
        if (!one || one.pages.GetComponent<Parting>() || !one.leaves.Exists(l => l.share > 0)) return; var go = one.pages.gameObject; go.transform.SetParent(null, false); DontDestroyOnLoad(go); go.GetComponent<GraphicRaycaster>().enabled = false; go.GetComponent<Canvas>().sortingOrder = 4;          // the first test: a second restart before the scene is loaded finds them on their way already
        var p = go.AddComponent<Parting>(); p.blur = one.blur; p.former = one.former; p.films = one.Hand(); one.blur = one.former = null; one.mist = 0;
    }

    /// <summary>The pages of the scene before, on their way out.</summary>
    class Parting : MonoBehaviour
    {
        /// <summary>Whether pages of the scene before are still on the glass.</summary>
        public static bool Left => left > 0; static int left;
        public RenderTexture blur, former; public List<RenderTexture> films = new(); CanvasGroup group; float share = 1; int wait = 3;          // the first pictures of the new scene are not finished yet
        void Awake() { left++; group = gameObject.AddComponent<CanvasGroup>(); }
        void LateUpdate() { if (wait-- > 0) return; share -= Tick / Leaving; if (share <= 0) Destroy(gameObject); else group.alpha = Seen(share); }
        void OnDestroy() { left--; foreach (var t in new[] { blur, former }) if (t) { t.Release(); Destroy(t); } foreach (var t in films) if (t) { t.Release(); Destroy(t); } }
    }
}
