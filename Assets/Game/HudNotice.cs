using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The notice of a new version (Updates.cs): a flat strip at the lower left of the pause menu and under the panel of the end of a run, never in the fight. What is new, how far it is and the button, along the lower edge a thin line while it loads. Calm: it comes softly once and nothing blinks.</summary>
public partial class Hud
{
    class Notice { public string page; public RectTransform at; public CanvasGroup fade; public Text title, news, line, button; public Slab plate, rail, load; public Updates.Step step; public RectTransform all; public float high, head, pitch, wide; public int size, headSize; }
    readonly List<Notice> notices = new(); float asking; string noticed = "";

    /// <summary>Lays the strip at this place. It stays hidden until there is something to say. A wide one (the end of a run) has the progress left of the button; a narrower one (the pause menu) is higher, with larger letters and the progress under the button; on glass too narrow for both, the button stands below the news.</summary>
    void NewNotice(string page, Transform on, Vector2 anchor, Vector2 pivot, Vector2 at, float w)
    {
        bool low = w >= 1200, stacked = w < 640; float h = low ? 116 : stacked ? 250 : 180, bw = low ? 196 : 260, bh = low ? 76 : 90, bx = w - bw - 22, by = low ? (h - bh) / 2 : stacked ? h - bh - 18 : 26;
        var r = Box(on, anchor, at.x, at.y, w, h, pivot); var n = new Notice { page = page, at = r, fade = r.gameObject.AddComponent<CanvasGroup>(), high = stacked ? h - bh - 20 : h, head = low ? 38 : 44, pitch = low ? 26 : 32, size = low ? 21 : 26, headSize = low ? 28 : 34, wide = low ? 730 : stacked ? w - 68 : bx - 54 }; n.fade.alpha = 0;
        Flat(At(r, 0, 0, w, h), new Color(0, 0, .04f, .5f)).Round(14).Soft(30); var back = Flat(At(r, 0, 0, w, h), Paper).Round(14); back.raycastTarget = true; Flat(At(r, 0, 16, 6, h - 32), Fire).Round(3);
        n.title = Word(At(r, 34, 0, 700, 40), "", n.headSize, Ink, thick: true, dark: false); n.news = Word(At(r, 34, 46, n.wide + 10, 56), "", n.size, Lead, TextAnchor.UpperLeft, dark: false);
        var progress = low ? At(r, bx - 24 - 210, 0, 210, h) : stacked ? At(r, 34, by, bx - 54, bh) : At(r, bx, by + bh + 8, bw, h - by - bh - 18); n.line = Word(progress, "", low ? 23 : 24, Lead, low ? TextAnchor.MiddleRight : stacked ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter, dark: false, wrap: true);
        var b = At(r, bx, by, bw, bh); places[page + "Update"] = b; n.plate = Flat(At(b, 0, 0, bw, bh), Fire).Capsule(bh / 2); n.button = Word(At(b, 0, 0, bw, bh), "", 30, Color.white, TextAnchor.MiddleCenter, true, false); OnTap(Flat(At(b, 0, (bh - 144) / 2, bw, 144), Clear), () => { Updates.Go(); asking = 0; });
        if (page == "pause") { n.all = At(r, 0, 0, 160, 40); Word(n.all, "All changes", low ? 21 : 24, Fire, dark: false); places["pauseNews"] = At(r, 0, 0, stacked ? w : bx - 20, stacked ? n.high : h); OnTap(Flat(places["pauseNews"], Clear), () => Tell(Updates.Missed)); }          // the whole left side leads to all changes this phone has missed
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
        void Put(Text t, string s) { if (t.text != s) t.text = s; } string news = one.Short(Updates.News, n.wide, n.size); Put(n.title, Updates.Title); Put(n.news, news); Put(n.line, Updates.Line); Put(n.button, Updates.Button);
        // Title and news together stand in the middle of the strip, however many lines there are.
        int lines = news == "" ? 0 : news.Split('\n').Length; float y = (n.high - n.head - lines * n.pitch) / 2; n.title.rectTransform.anchoredPosition = new Vector2(34, -y); n.news.rectTransform.anchoredPosition = new Vector2(34, -y - n.head - 2); if (n.all) { n.all.anchoredPosition = new Vector2(34 + one.Wide(n.title.text, n.headSize + 1) + 26, -y - 2); bool has = Updates.Missed.Count > 0; if (n.all.gameObject.activeSelf != has) n.all.gameObject.SetActive(has); }
        n.step = Updates.Now; bool loads = n.step == Updates.Step.Loading; n.plate.color = loads ? Hair : Fire; n.rail.enabled = n.load.enabled = loads; n.load.Fill = Updates.Share;
    }

    /// <summary>The news in two rows at most: one change may take both, of two each gets one.</summary>
    string Short(string news, float w, int size)
    {
        var asked = (news, w, size); if (asked == shortOf) return shortened; shortOf = asked; var l = news.Split('\n'); if (l.Length < 2) return shortened = Break(news, w, size, 2);
        for (int i = 0; i < l.Length; i++) l[i] = Break(l[i], w, size, 1); return shortened = string.Join("\n", l);
    }
    (string, float, int) shortOf; string shortened;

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
