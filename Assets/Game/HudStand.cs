using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>What lies over the main menu: the board that changes who the player chose, a line of that hero, and the menu taken away. Who it is, is kept by Progress.HomeHero.</summary>
public partial class Hud
{
    RectTransform homeMenu, homeShow, homePick, homeSays; int homeSaid;

    /// <summary>One of the lines of this hero, what is said on coming onto the field and after a won fight, by turns. Both sisters of Evamor answer in two rows.</summary>
    void Speak_(string hero)
    {
        string line = Line_(hero, homeSaid++ % 2 == 0 ? Voice.Kind.Enter : Voice.Kind.Win); if (line == null) return; Unsay();
        var rows = line.Split(new[] { Parted }, StringSplitOptions.None); const float W = 720, Row = 56; float h = 96 + rows.Length * Row;
        var home_ = (RectTransform)homeMenu.parent; var b = homeSays = At(home_, EdgeL, EdgeT + Finger + 40, W, h); b.SetSiblingIndex(homeMenu.GetSiblingIndex());          // under the menu and under what lies over it
        Flat(At(b, 0, 8, W, h), new Color(0, 0, .03f, .5f)).Cut(20).Soft(26); Flat(At(b, 0, 0, W, h), A(Night, .9f)).Cut(20); Flat(At(b, 59, -16, 32, 32), A(Night, .9f)).Cut(16);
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
            OnTap(Flat(At(c, 0, 0, Face, Face + 70), Clear), () => { Uncover(); if (job != Progress.HomeHero) { Progress.HomeHero = job; homeSaid = 0; Open("home"); } Speak_(k.hero); });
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
