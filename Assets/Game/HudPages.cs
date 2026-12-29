using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The pause menu and the end of a run: soft shapes, orange for what is meant, the soft fight behind.</summary>
public partial class Hud
{
    /// <summary>The soft picture of the fight and a light panel in the middle of it.</summary>
    RectTransform Panel(string name, float w, float h, string title, out Slab back)
    {
        var r = Whole(pages, name); back = Draw(Whole(r, "Back"), blur, new Rect(0, 0, 1, 1), new Color(.62f, .66f, .74f)); back.raycastTarget = true; var p = Box(r, Mid, 0, 0, w, h); Flat(At(p, 0, 0, w, h), new Color(0, 0, .04f, .55f)).Round(28).Soft(46); Flat(At(p, 0, 0, w, h), Paper).Round(28).Foot(new Color(.86f, .87f, .89f));
        Flat(At(p, w / 2 - 36, 96, 72, 5), Fire).Capsule(2.5f); Word(At(p, 0, 32, w, 56), title, 44, Ink, TextAnchor.MiddleCenter, true, false); return p;
    }

    /// <summary>A cog: the sheet of the signs has no free field, so it is built of a ring and eight round teeth.</summary>
    void Cog(RectTransform on, float x, float y, Color c)
    {
        for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4; Flat(At(on, x + 11.5f * Mathf.Cos(a) - 3.5f, y + 11.5f * Mathf.Sin(a) - 3.5f, 7, 7), c).Capsule(2.5f); }
        Flat(At(on, x - 10.5f, y - 10.5f, 21, 21), c).Capsule(10.5f).Line(6);
    }

    // ---------------------------------------------------------------- the pause menu

    /// <summary>At the right, under the right thumb, straight on the soft picture of the fight, which darkens towards that side: where to go as large tiles, what is done now and then as small ones, Resume at the foot under the thumb.
    /// The fight, made soft, stays seen at the left, with the version and the notice of a new one.</summary>
    void Menu()
    {
        const float high = 900, Low_ = 168;          // Low_: a tile of the lower row
        var r = Whole(pages, "Pause"); menu = r; menuBack = Draw(Whole(r, "Back"), blur, new Rect(0, 0, 1, 1), new Color(.62f, .66f, .74f)); menuBack.raycastTarget = true;
        // Beside a camera hole or round corners the card and the notice stand further in.
        float unit = PageH / Screen.height, wide = Screen.width * unit; var safe = Screen.safeArea; float left = Mathf.Max(40, safe.xMin * unit + 16), right = Mathf.Max(40, (Screen.width - safe.xMax) * unit + 16);
        float w = Mathf.Clamp(wide - left - right - 500, 900, 1060), inner = w - 60;
        var p = Box(r, new Vector2(1, .5f), -right, 0, w, high, new Vector2(1, .5f));
        var shade = Box(r, new Vector2(1, .5f), 0, 0, right + w + 260, PageH, new Vector2(1, .5f)); Flat(shade, A(Night, 0)).Far(A(Night, .74f)).Ramp(0, .45f); shade.SetSiblingIndex(p.GetSiblingIndex());
        Word(At(p, 50, 28, 400, 58), "Paused", 48, Color.white, thick: true, dark: false); menuSub = Word(At(p, 50, 88, 500, 36), "", 28, Pale, dark: false); NewsWay(p, w - 280, 44, 240, 68); HomeWay(p, w - 280 - 130, 44, 68);
        NewNotice("pause", menu, Vector2.zero, Vector2.zero, new Vector2(left, 40), Mathf.Min(1140, wide - left - right - w - 20));
        Word(At(r, left + 8, 40, 600, 36), Updates.Installed, 26, Pale);

        // Where to go.
        bool lone = Lone; int ways = lone ? 2 : 3; float big = (inner - (ways - 1) * 20) / ways;
        int heroes = Everybody().Count; Big(0, "heroes", "Heroes", heroes == 1 ? "1 hero" : $"{heroes} heroes", "heroes", () => Open("heroes")); if (!lone) Big(1, "melee", "Team", Said("team.note"), "team", () => Open("team")); Big(ways - 1, "fist", "Playground", "Try a hero", "playground", () => Try(Playground.Who));

        // Now and then: help, the settings, the weather and a new start. The weather's tile puts the five weathers in the place of this row.
        usual = At(p, 30, 530, inner, Low_); skies = At(p, 30, 530, inner, Low_); var row = new List<(string name, Action<RectTransform, float> face, string text, string note, Action act)>();
        if (HelpWay) row.Add(("help", (t, x) => Word(At(t, x, 14, 80, 80), "?", 64, Fire, TextAnchor.MiddleCenter, true, false), "Help", "", () => Open("help")));
        row.Add(("legend", (t, x) => Tome(t, x + 8, 22), Said("world"), "", () => Open("legend")));
        row.Add(("settings", (t, x) => { var c = Box(t, Corner, x + 40, -54, 56, 56); Cog(c, 28, 28, Ink); c.localScale = Vector3.one * 1.8f; }, "Settings", "", () => Open("settings")));
        row.Add(("weather", null, "", "", () => Skies(true)));
        row.Add(("restart", (t, x) => Sign(At(t, x + 12, 24, 56, 56), "again", Ink), "Restart", "from round 1", Again));
        float small = (inner - (row.Count - 1) * 13) / row.Count;
        for (int i = 0; i < row.Count; i++)
        {
            var (name, face, text, note, act) = row[i]; var t = MenuTile(usual, i * (small + 13), 0, small, Low_, name, act, Color.white, 24, out _);
            float x = (small - 80) / 2; if (face != null) face(t, x); else skyNow = At(t, 0, 0, small, Low_);
            if (text == "") continue; Word(At(t, 0, note == "" ? 102 : 88, small, 38), text, 30, Ink, TextAnchor.MiddleCenter, true, false); if (note != "") Word(At(t, 0, 122, small, 28), note, 22, Lead, TextAnchor.MiddleCenter, dark: false);
        }
        if (places.TryGetValue("settings", out var set)) places["settingsarea"] = set;

        var plates_ = new Slab[5]; var marks = new RectTransform[5]; var words = new Text[5]; float one_ = (inner - 4 * 13) / 5;
        for (int i = 0; i < 5; i++)
        {
            int k = i; var t = MenuTile(skies, i * (one_ + 13), 0, one_, Low_, "weather" + i, () => { if (k != Weather.Kind) { Weather.Set(k); Change(); Pick(); } Skies(false); }, Color.white, 24, out plates_[i]);
            marks[i] = At(t, 0, 0, one_, Low_); words[i] = Word(At(t, 0, 102, one_, 38), Weather.Names[i], 28, Ink, TextAnchor.MiddleCenter, true, false);
        }
        void Pick()
        {
            for (int i = 0; i < 5; i++)
            {
                bool on = i == Weather.Kind; var fill = on ? Fire : Color.white; plates_[i].color = fill; words[i].color = on ? Color.white : Ink; Clean(marks[i]); Heaven(marks[i], (one_ - 64) / 2, 22, i, on ? Color.white : Fire, fill);
            }
            Clean(skyNow); Heaven(skyNow, (small - 64) / 2, 22, Weather.Kind, Fire, Color.white); Word(At(skyNow, 0, 102, small, 38), Weather.Names[Weather.Kind], 30, Ink, TextAnchor.MiddleCenter, true, false);
        }
        showSky = Pick; Pick(); Skies(false);

        // The way back into the fight.
        Orange(p, w - 30 - MainW, high - 36 - MainH, true, "resume", "Resume", () => Open(""), "play");

        void Big(int i, string sign, string text, string note, string name, Action act)
        {
            var t = MenuTile(p, 30 + i * (big + 20), 174, big, 330, name, act, Color.white, 28, out _); Sign(At(t, 30, 30, 84, 84), sign, Fire);
            int size = (int)Mathf.Min(44, 44 * (big - 44) / Wide(text, 44)); Word(At(t, 30, note == "" ? 246 : 220, big - 40, 60), text, size, Ink, thick: true, dark: false); if (note != "") Word(At(t, 30, 274, big - 40, 34), note, 26, Lead, dark: false);
        }
    }
    static readonly Color Pale = new(.79f, .81f, .84f);
    RectTransform usual, skies, skyNow; Action showSky;

    /// <summary>An open book, 64 wide: two pages with their lines.</summary>
    void Tome(RectTransform on, float x, float y)
    {
        for (int side = 0; side < 2; side++) { float at = x + side * 34; Flat(At(on, at, y + 6, 30, 46), Ink).Round(5); for (int i = 0; i < 3; i++) Flat(At(on, at + 6, y + 15 + i * 11, 18, 4), Color.white); }
    }

    /// <summary>A tile of the menu: it gives way under the finger as a whole, with all that stands on it.</summary>
    RectTransform MenuTile(Transform on, float x, float y, float w, float h, string name, Action act, Color fill, float corner, out Slab plate)
    {
        var r = At(on, x, y, w, h); places[name] = r; OnTap(Flat(r, Clear), act); Flat(At(r, 0, 7, w, h), new Color(.06f, .06f, .12f, .24f)).Round(corner).Soft(14); plate = Flat(At(r, 0, 0, w, h), fill).Round(corner); return r;
    }

    /// <summary>The five weathers instead of the row of small tiles, or back. Returns whether they were shown.</summary>
    bool Skies(bool on) { if (!skies) return false; bool was = skies.gameObject.activeSelf; skies.gameObject.SetActive(on); usual.gameObject.SetActive(!on); return was; }

    /// <summary>Only for checks: another weather, as a second tap right after the first would choose it.</summary>
    public static void PickWeather(int kind) { Weather.Set(kind); one.Change(); one.showSky(); }

    static void Clean(RectTransform r) { foreach (Transform old in r) { old.gameObject.SetActive(false); Destroy(old.gameObject); } }

    /// <summary>The sign of a weather, 64 wide, at this place. behind: the colour under it, which cuts the moon to a sickle.</summary>
    void Heaven(RectTransform on, float x, float y, int kind, Color c, Color behind)
    {
        var r = At(on, x, y, 64, 64);
        if (kind == 3) { for (int i = 0; i < 3; i++) { var bar = Box(r, Mid, 0, 0, 6, 60); bar.localRotation = Quaternion.Euler(0, 0, i * 60); Flat(bar, c).Capsule(3); for (int end = -1; end < 2; end += 2) Flat(Box(bar, Mid, 0, end * 24, 14, 14), c).Capsule(7); } return; }
        if (kind == 4) { Flat(At(r, 6, 6, 52, 52), c).Capsule(26); Flat(At(r, 22, -2, 46, 46), behind).Capsule(23); return; }
        Sign(r, kind == 0 ? "light" : kind == 1 ? "rain" : "spark", c);
    }

    static readonly Color Plate = new(.86f, .875f, .895f);

    static void Again() { Fx.Paused = false; Arena.Restart(); }

    void End()
    {
        const float W = 880, home = 330, gap = 30; var p = Panel("End", W, 570, "Defeated", out endBack); end = (RectTransform)p.parent; NewNotice("end", end, Mid, Mid, new Vector2(0, -363), 1240); Word(At(p, 0, 124, W, 30), "ROUND", 24, Lead, TextAnchor.MiddleCenter, true, false); endRound = Number(At(p, 0, 164, W, 116), "1", Ink, .5f); Flat(At(p, 190, 221, 130, 2), Hair); Flat(At(p, W - 320, 221, 130, 2), Hair);
        float x = (W - home - gap - MainW) / 2; Press(p, x, 374, home, MainH, "endhome", Said("result.home"), Kind_.White, ToHome); Orange(p, x + home + gap, 374, true, "again", "Fight again", Again, "again");
    }
}
