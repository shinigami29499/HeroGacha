using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The notice of a new version (Updates.cs): a flat strip under the panel of the pause menu and of the end of a run, never in the fight. Left what is new, right how far it is and the button, along the lower edge a thin line while it loads. Calm: it comes softly once and nothing blinks.</summary>
public partial class Hud
{
    class Notice { public string page; public RectTransform at; public CanvasGroup fade; public Text title, news, line, button; public Slab plate, rail, load; public Updates.Step step; public RectTransform all; }
    readonly List<Notice> notices = new(); float asking; string noticed = "";
    const float NoticeWide = 1240, NoticeHigh = 116;

    /// <summary>Lays the strip below a panel of this height. It stays hidden until there is something to say.</summary>
    void NewNotice(string page, Transform on, float panel)
    {
        const float w = NoticeWide, h = NoticeHigh, bw = 196, bh = 76, bx = w - bw - 22, by = (h - bh) / 2; var r = Box(on, Mid, 0, -(panel + h) / 2 - 20, w, h); var n = new Notice { page = page, at = r, fade = r.gameObject.AddComponent<CanvasGroup>() }; n.fade.alpha = 0;
        Flat(At(r, 0, 0, w, h), new Color(0, 0, .04f, .5f)).Round(14).Soft(30); var back = Flat(At(r, 0, 0, w, h), Paper).Round(14); back.raycastTarget = true; Flat(At(r, 0, 16, 6, h - 32), Fire).Round(3);
        n.title = Word(At(r, 34, 0, 700, 40), "", 28, Ink, thick: true, dark: false); n.news = Word(At(r, 34, 46, 740, 56), "", 21, Lead, TextAnchor.UpperLeft, dark: false); n.line = Word(At(r, bx - 24 - 210, 0, 210, h), "", 23, Lead, TextAnchor.MiddleRight, dark: false, wrap: true);
        var b = At(r, bx, by, bw, bh); places[page + "Update"] = b; n.plate = Flat(At(b, 0, 0, bw, bh), Fire).Capsule(bh / 2); n.button = Word(At(b, 0, 0, bw, bh), "", 28, Color.white, TextAnchor.MiddleCenter, true, false); OnTap(Flat(At(b, 0, 0, bw, bh), Clear), () => { Updates.Go(); asking = 0; });
        if (page == "pause") { n.all = At(r, 0, 0, 150, 40); Word(n.all, "All changes", 21, Fire, dark: false); places["pauseNews"] = At(r, 0, 0, bx - 240, h); OnTap(Flat(places["pauseNews"], Clear), () => Tell(Updates.Missed, Updates.Title)); }          // the whole left side leads to all changes this phone has missed
        n.rail = Flat(At(r, 16, h - 7, w - 32, 4), A(Hair, .5f)).Round(2); n.load = Flat(At(r, 16, h - 7, w - 32, 4), Fire); n.rail.enabled = n.load.enabled = false; r.gameObject.SetActive(false); notices.Add(n);
    }

    /// <summary>Every picture; the words are asked five times a second, for the values change while the page is open.</summary>
    void Notices(float dt)
    {
        if (Page != noticed) { noticed = Page; asking = 0; } bool ask = (asking -= dt) <= 0; if (ask) asking = .2f;
        foreach (var n in notices)
        {
            if (!n.at) continue; bool on = Updates.Now != Updates.Step.None; if (!on || n.page != Page) { if (!on && n.at.gameObject.activeSelf) n.at.gameObject.SetActive(false); continue; }
            if (!n.at.gameObject.activeSelf) { n.at.gameObject.SetActive(true); n.fade.alpha = 0; ask = true; } n.fade.alpha = Mathf.MoveTowards(n.fade.alpha, 1, dt * 3); if (ask) Tell(n);
        }
    }

    static void Tell(Notice n)
    {
        void Put(Text t, string s) { if (t.text != s) t.text = s; } string news = one.Short(Updates.News); Put(n.title, Updates.Title); Put(n.news, news); Put(n.line, Updates.Line); Put(n.button, Updates.Button);
        // Title and news together stand in the middle of the strip, however many lines there are.
        int lines = news == "" ? 0 : news.Split('\n').Length; float y = (NoticeHigh - 38 - lines * 26) / 2; n.title.rectTransform.anchoredPosition = new Vector2(34, -y); n.news.rectTransform.anchoredPosition = new Vector2(34, -y - 40); if (n.all) { n.all.anchoredPosition = new Vector2(34 + one.Wide(n.title.text, 29) + 26, -y - 2); bool has = Updates.Missed.Count > 0; if (n.all.gameObject.activeSelf != has) n.all.gameObject.SetActive(has); }
        n.step = Updates.Now; bool loads = n.step == Updates.Step.Loading; n.plate.color = loads ? Hair : Fire; n.rail.enabled = n.load.enabled = loads; n.load.Fill = Updates.Share;
    }

    /// <summary>The news in two rows at most: one change may take both, of two each gets one.</summary>
    string Short(string news)
    {
        if (news == shortOf) return shortened; shortOf = news; const float w = 730; var l = news.Split('\n'); if (l.Length < 2) return shortened = Break(news, w, 21, 2);
        for (int i = 0; i < l.Length; i++) l[i] = Break(l[i], w, 21, 1); return shortened = string.Join("\n", l);
    }
    string shortOf, shortened;

    /// <summary>Only for checks: whether the notice of the open page is seen, its words, and whether it lies inside the glass and beside the panel.</summary>
    public static (bool seen, string words, bool inside) Noted
    {
        get
        {
            foreach (var n in one.notices) if (n.at && n.page == Page && n.at.gameObject.activeSelf) { var r = n.at.rect; Vector2 a = n.at.TransformPoint(r.min), b = n.at.TransformPoint(r.max); return (n.fade.alpha >= 1, $"{n.title.text} | {n.news.text.Replace("\n", " / ")} | {n.line.text} | {n.button.text}", a.x >= 0 && a.y >= 0 && b.x <= Screen.width && b.y <= Screen.height); }
            return (false, "", true);
        }
    }
}
