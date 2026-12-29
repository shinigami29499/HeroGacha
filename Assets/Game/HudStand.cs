using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The hero of the home screen (Teams/confirmed/ui-czn.md, A1: "The chosen hero stands large in the middle, still, and a tap shows one of her lines in a bubble. A small button changes who stands there."), and the button that hides the menu.
/// Only her card and her lines that are already in the game. Who stands there is kept by Progress.HomeHero.</summary>
public partial class Hud
{
    RectTransform homeMenu, homeShow, homePick, homeSays; int homeSaid;

    /// <summary>Her card in the middle of the glass, its edges running out into the place. It does not move (owner, 30 December 2026: "Stop it everywhere").</summary>
    void HomeStand(RectTransform r, float wide, float from, float to)
    {
        var job = Progress.HomeHero; var k = Kit.Of(job); if (k.art == null) return;
        float h = PageH - Finger - 20, w = h * 5 / 7, x = Mathf.Clamp((from + to - w) / 2, 0, wide - w); var card = At(r, x, PageH - h, w, h);
        var art = At(card, 0, 0, w, h).gameObject.AddComponent<SoftCard>(); art.raycastTarget = false; art.part = new Rect(0, 0, 1, 1); art.color = new Color(.96f, .96f, .98f);
        larges.Add(new Large { page = "home", on = art, file = File(k, "portrait"), part = art.part, old = () => OldFace(0, w / h) });
        var tap = At(card, w * .2f, h * .1f, w * .6f, h * .86f); places["homehero"] = tap; OnTap(Flat(tap, Clear), () => Speak_(k.hero, x + w / 2));
    }

    /// <summary>One of the lines of this hero, what is said on coming onto the field and after a won fight, by turns. Both sisters of Evamor answer in two rows.</summary>
    void Speak_(string hero, float middle)
    {
        string line = Line_(hero, homeSaid++ % 2 == 0 ? Voice.Kind.Enter : Voice.Kind.Win); if (line == null) return; Unsay();
        var rows = line.Split(new[] { Parted }, StringSplitOptions.None); const float W = 720, Row = 56; float h = 96 + rows.Length * Row;
        var home_ = (RectTransform)homeMenu.parent; var b = homeSays = At(home_, middle - W / 2, PageH - EdgeB - h, W, h); b.SetSiblingIndex(homeMenu.GetSiblingIndex());          // under the menu and under what lies over it
        Flat(At(b, 0, 8, W, h), new Color(0, 0, .03f, .5f)).Cut(20).Soft(26); Flat(At(b, 0, 0, W, h), A(Night, .9f)).Cut(20); Flat(At(b, W / 2 - 16, -16, 32, 32), A(Night, .9f)).Cut(16);
        Word(At(b, 32, 14, W - 64, 46), hero, 32, Gold, thick: true); Flat(At(b, 32, 66, 60, 4), Fire);
        for (int i = 0; i < rows.Length; i++) Word(At(b, 32, 80 + i * Row, W - 64, Row), rows[i], (int)Mathf.Min(38, 38 * (W - 64) / Wide(rows[i], 38)), White);
        b.gameObject.AddComponent<Brief>(); OnTap(Flat(At(b, 0, 0, W, h), Clear), Unsay);
    }
    void Unsay() { if (homeSays) { homeSays.gameObject.SetActive(false); Destroy(homeSays.gameObject); } homeSays = null; }

    /// <summary>What goes by itself after a while.</summary>
    class Brief : MonoBehaviour
    {
        float left = 6;
        void Update() { if ((left -= Time.unscaledDeltaTime) < 0) Destroy(gameObject); }
    }

    /// <summary>The two small buttons in the lower right corner: who stands here, and the menu away.</summary>
    void HomeButtons(RectTransform on, float wide)
    {
        float y = PageH - EdgeB - Finger, x = wide - EdgeR - Finger;
        var hide = At(on, x, y, Finger, Finger); places["homehide"] = hide; const float d = 116; Flat(At(hide, (Finger - d) / 2, (Finger - d) / 2, d, d), A(Night, .66f)).Cut(22); Sign(At(hide, (Finger - 60) / 2, (Finger - 60) / 2, 60, 60), "eye", White); OnTap(Flat(At(hide, 0, 0, Finger, Finger), Clear), Hidden_);
        var many = Pickable(); if (many.Count < 2) return;
        string word = Said("home.change"); float w = Mathf.Max(Finger, Wide(word, 34) + 136); var swap = At(on, x - 16 - w, y, w, Finger); places["homeswap"] = swap; Flat(At(swap, 0, (Finger - d) / 2, w, d), A(Night, .66f)).Cut(22); Sign(At(swap, 32, (Finger - 52) / 2, 52, 52), "heroes", White); Word(At(swap, 104, 0, w - 104, Finger), word, 34, White, TextAnchor.MiddleLeft, true); OnTap(Flat(At(swap, 0, 0, w, Finger), Clear), Picker);
    }

    static List<Job> Pickable() => Everybody().FindAll(j => Progress.Owns(j) && Array.IndexOf(Amounts.Built, j) >= 0);

    /// <summary>Only the hero and the place are seen; a tap anywhere brings the menu back.</summary>
    void Hidden_()
    {
        Unsay(); homeMenu.gameObject.SetActive(false); homeShow = Whole(homeMenu.parent, "Show"); places["homeshow"] = homeShow; OnTap(Flat(homeShow, Clear), () => Uncover());
    }

    /// <summary>Every owned hero as a face; a tap puts her on the home screen, a tap beside the board closes it.</summary>
    void Picker()
    {
        Uncover(); Unsay(); var home_ = (RectTransform)homeMenu.parent; float wide = home_.rect.width; var all = homePick = Whole(home_, "Pick"); var dim = Flat(Whole(all, "Dim"), A(Night, .7f)); OnTap(dim, () => Uncover());
        var list = Pickable(); const float Face = 240, Gap = 28, Pad = 48; int across = Mathf.Min(list.Count, 6), rows = (list.Count + across - 1) / across; string title = Said("home.pick");
        float w = Mathf.Max(across * (Face + Gap) - Gap, Wide(title, 40)) + 2 * Pad, h = 130 + rows * (Face + 70 + Gap) - Gap + Pad; var p = At(all, (wide - w) / 2, (PageH - h) / 2, w, h); Flat(p, A(Night, .96f)).Cut(24).raycastTarget = true;
        Word(At(p, 0, 36, w, 60), title, 40, White, TextAnchor.MiddleCenter, true); Flat(At(p, w / 2 - 40, 108, 80, 5), Fire);
        float x0 = (w - across * (Face + Gap) + Gap) / 2;
        for (int i = 0; i < list.Count; i++)
        {
            var job = list[i]; var k = Kit.Of(job); bool on = job == Progress.HomeHero; var c = At(p, x0 + i % across * (Face + Gap), 140 + i / across * (Face + 70 + Gap), Face, Face + 70); places["homepick" + job] = c;
            Flat(At(c, -6, -6, Face + 12, Face + 12), on ? Fire : A(White, .25f)).Cut(20); Draw(At(c, 0, 0, Face, Face), Head(k), Color.white).Cut(16);
            Word(At(c, 0, Face + 14, Face, 48), k.hero, (int)Mathf.Min(34, 34 * Face / Wide(k.hero, 34)), on ? Gold : White, TextAnchor.MiddleCenter, true);
            OnTap(Flat(At(c, 0, 0, Face, Face + 70), Clear), () => { Uncover(); if (job == Progress.HomeHero) return; Progress.HomeHero = job; homeSaid = 0; Open("home"); });
        }
    }

    /// <summary>Takes away what lies over the home screen or brings its menu back. False: there was nothing of the kind.</summary>
    bool Uncover()
    {
        bool did = false; if (homePick) { homePick.gameObject.SetActive(false); Destroy(homePick.gameObject); homePick = null; did = true; }
        if (homeShow) { homeShow.gameObject.SetActive(false); Destroy(homeShow.gameObject); homeShow = null; if (homeMenu) homeMenu.gameObject.SetActive(true); did = true; }
        return did;
    }
}

/// <summary>A picture whose left, right and upper edge run out into what lies behind it. A Slab, so that the large pictures of a page can hold it like any other.</summary>
public class SoftCard : Slab
{
    const float Side = .22f, Head = .14f;          // shares of the width and of the height that the edges take
    static readonly float[] across = { 0, .05f, .11f, .17f, .22f, .78f, .83f, .89f, .95f, 1 }, up = { 0, .86f, .89f, .93f, .96f, 1 };

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear(); var r = rectTransform.rect; Vector2 half = r.size / 2, mid = r.center; int n = across.Length;
        foreach (float y in up) foreach (float x in across)
        {
            var v = UIVertex.simpleVert; var at = new Vector2(r.x + r.width * x, r.y + r.height * y); var c = color; c.a *= Mathf.SmoothStep(0, 1, Mathf.Min(x, 1 - x) / Side) * Mathf.SmoothStep(0, 1, (1 - y) / Head);
            v.position = at; v.color = c; v.uv0 = new Vector4(part.x + part.width * x, part.y + part.height * y, 0, 0); v.uv1 = new Vector4(at.x - mid.x, at.y - mid.y, half.x, half.y); v.uv2 = new Vector4(0, 0, 0, grey); vh.AddVert(v);
        }
        for (int j = 0; j < up.Length - 1; j++) for (int i = 0; i < n - 1; i++) { int a = j * n + i; vh.AddTriangle(a, a + n, a + n + 1); vh.AddTriangle(a + n + 1, a + 1, a); }
    }
}
