using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The pause menu and the end of a run: light paper, straight cut corners, dark letters, orange for what is meant, the soft fight behind.</summary>
public partial class Hud
{
    /// <summary>The soft picture of the fight and a light panel in the middle of it.</summary>
    RectTransform Panel(string name, float w, float h, string title, out Slab back)
    {
        var r = Whole(pages, name); back = Draw(Whole(r, "Back"), blur, new Rect(0, 0, 1, 1), new Color(.62f, .66f, .74f)); back.raycastTarget = true; var p = Box(r, Mid, 0, 0, w, h); Flat(At(p, 0, 0, w, h), new Color(0, 0, .04f, .55f)).Round(14).Soft(46); Flat(At(p, 0, 0, w, h), Paper).Round(14).Foot(new Color(.86f, .87f, .89f)); Flat(At(p, 12, 12, w - 24, h - 24), A(Hair, .55f)).Round(9).Line(1.5f);
        foreach (var (x, y) in new[] { (0f, 0f), (1f, 0f), (0f, 1f), (1f, 1f) }) Flat(At(p, 22 + (w - 50) * x, 22 + (h - 50) * y, 6, 6), Hair).Cut(3);
        // A dark head with an orange edge, so that the light panel does not stand there all pale.
        Flat(At(p, 12, 12, w - 24, 88), Ink).Round(10); Flat(At(p, 12, 100, w - 24, 5), Fire); Flat(At(p, 12, 105, 90, 5), Ink); Word(At(p, 0, 32, w, 48), title, 38, Color.white, TextAnchor.MiddleCenter, true, false); return p;
    }

    /// <summary>A long round button: orange for what is meant, white for the rest.</summary>
    void Pill(Transform on, float y, float w, string sign, string text, bool main, string name, Action act)
    {
        const float h = 84; var r = Box(on, new Vector2(.5f, 1), 0, -y, w, h, new Vector2(.5f, 1)); places[name] = r; Flat(At(r, 2, 5, w - 4, h), new Color(.1f, .1f, .16f, .30f)).Capsule(h / 2).Soft(14); var plate = Flat(At(r, 0, 0, w, h), main ? new Color(.96f, .49f, .14f) : Color.white).Capsule(h / 2); if (main) plate.Foot(new Color(.90f, .38f, .09f));
        var ink = main ? Color.white : Ink; Flat(At(r, 18, 17, 50, 50), main ? Color.white : Lead).Capsule(25).Line(3); if (sign == "cog") Cog(r, 43, 42, ink); else Sign(At(r, 28, 27, 30, 30), sign, ink); Word(At(r, 0, 0, w, h), text, 31, ink, TextAnchor.MiddleCenter, main, false); for (int i = 0; i < 3; i++) Flat(At(r, w - 50, 30 + i * 11, 4, 4), A(ink, .45f)).Capsule(2); OnTap(Flat(At(r, 0, 0, w, h), Clear), act);
    }

    /// <summary>A cog: the sheet of the signs has no free field, so it is built of a ring and eight round teeth.</summary>
    void Cog(RectTransform on, float x, float y, Color c)
    {
        for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4; Flat(At(on, x + 11.5f * Mathf.Cos(a) - 3.5f, y + 11.5f * Mathf.Sin(a) - 3.5f, 7, 7), c).Capsule(2.5f); }
        Flat(At(on, x - 10.5f, y - 10.5f, 21, 21), c).Capsule(10.5f).Line(6);
    }

    // ---------------------------------------------------------------- the pause menu

    /// <summary>A light card as high as the screen at the right, under the right thumb (drawing A of 28 December 2026): where to go as large tiles, what is done now and then as small ones, Resume largest of all at the foot.
    /// The fight, made soft, stays seen at the left, with the version and the notice of a new one.</summary>
    void Menu()
    {
        const float high = 1020;
        var r = Whole(pages, "Pause"); menu = r; menuBack = Draw(Whole(r, "Back"), blur, new Rect(0, 0, 1, 1), new Color(.62f, .66f, .74f)); menuBack.raycastTarget = true;
        // Beside a camera hole or round corners the card and the notice stand further in.
        float unit = 1080f / Screen.height, wide = Screen.width * unit; var safe = Screen.safeArea; float left = Mathf.Max(40, safe.xMin * unit + 16), right = Mathf.Max(40, (Screen.width - safe.xMax) * unit + 16);
        float w = Mathf.Clamp(wide - left - right - 500, 900, 1060), inner = w - 60;
        var p = Box(r, new Vector2(1, .5f), -right, 0, w, high, new Vector2(1, .5f));
        Flat(At(p, 0, 8, w, high), new Color(0, 0, .04f, .5f)).Round(24).Soft(40); Flat(At(p, 0, 0, w, high), Paper).Round(24).Foot(new Color(.86f, .87f, .89f));
        Flat(At(p, 14, 14, w - 28, 124), Ink).Round(16); Flat(At(p, 14, 138, w - 28, 6), Fire);
        Word(At(p, 50, 28, 400, 58), "Paused", 48, Color.white, thick: true, dark: false); menuSub = Word(At(p, 50, 88, 500, 36), "", 28, Pale, dark: false); NewsWay(p, w - 280, 44, 240, 68); HomeWay(p, w - 280 - 130, 44, 68);
        NewNotice("pause", menu, Vector2.zero, Vector2.zero, new Vector2(left, 40), Mathf.Min(1140, wide - left - right - w - 20));
        Word(At(r, left + 8, 40, 600, 36), Updates.Installed, 26, Pale);

        // Where to go.
        float big = (inner - 40) / 3;
        int heroes = Everybody().Count; Big(0, "heroes", "Heroes", heroes == 1 ? "1 hero" : $"{heroes} heroes", "heroes", () => Open("heroes")); Big(1, "melee", "Team", "positions", "team", () => Open("team")); Big(2, "fist", "Playground", "Try a hero", "playground", () => Try(Playground.Who));

        // Now and then: help, the settings, the weather and a new start. The weather's tile puts the five weathers in the place of this row.
        usual = At(p, 30, 530, inner, 160); skies = At(p, 30, 530, inner, 160); var row = new List<(string name, Action<RectTransform, float> face, string text, string note, Action act)>();
        if (HelpWay) row.Add(("help", (t, x) => Word(At(t, x, 14, 80, 80), "?", 64, Fire, TextAnchor.MiddleCenter, true, false), "Help", "", () => Open("help")));
        row.Add(("legend", (t, x) => Tome(t, x + 8, 22), "Records", "", () => Open("legend")));
        row.Add(("settings", (t, x) => { var c = Box(t, Corner, x + 40, -54, 56, 56); Cog(c, 28, 28, Ink); c.localScale = Vector3.one * 1.8f; }, "Settings", "", () => Open("settings")));
        row.Add(("weather", null, "", "", () => Skies(true)));
        row.Add(("restart", (t, x) => Sign(At(t, x + 12, 24, 56, 56), "again", Ink), "Restart", "from round 1", Again));
        float small = (inner - (row.Count - 1) * 13) / row.Count;
        for (int i = 0; i < row.Count; i++)
        {
            var (name, face, text, note, act) = row[i]; var t = MenuTile(usual, i * (small + 13), 0, small, 160, name, act, Color.white, 14, out _);
            float x = (small - 80) / 2; if (face != null) face(t, x); else skyNow = At(t, 0, 0, small, 160);
            if (text == "") continue; Word(At(t, 0, note == "" ? 102 : 88, small, 38), text, 30, Ink, TextAnchor.MiddleCenter, true, false); if (note != "") Word(At(t, 0, 122, small, 28), note, 22, Lead, TextAnchor.MiddleCenter, dark: false);
        }
        if (places.TryGetValue("settings", out var set)) places["settingsarea"] = set;

        var plates_ = new Slab[5]; var marks = new RectTransform[5]; var words = new Text[5]; float one_ = (inner - 4 * 13) / 5;
        for (int i = 0; i < 5; i++)
        {
            int k = i; var t = MenuTile(skies, i * (one_ + 13), 0, one_, 160, "weather" + i, () => { if (k != Weather.Kind) { Weather.Set(k); Change(); Pick(); } Skies(false); }, Color.white, 14, out plates_[i]);
            marks[i] = At(t, 0, 0, one_, 160); words[i] = Word(At(t, 0, 102, one_, 38), Weather.Names[i], 28, Ink, TextAnchor.MiddleCenter, true, false);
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

        // The way back into the fight, largest of all.
        var go = MenuTile(p, 30, 724, inner, 260, "resume", () => Open(""), new Color(1, .55f, .18f), 22, out var orange); orange.Foot(new Color(.91f, .39f, .09f));
        float said = Wide("Resume", 82), from = (inner - 104 - 36 - said) / 2; Sign(At(go, from, 78, 104, 104), "play", Color.white); Word(At(go, from + 140, 0, said, 260), "Resume", 82, Color.white, thick: true, dark: false);

        void Big(int i, string sign, string text, string note, string name, Action act)
        {
            var t = MenuTile(p, 30 + i * (big + 20), 174, big, 330, name, act, Color.white, 18, out _); Sign(At(t, 30, 30, 84, 84), sign, Fire);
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
        var p = Panel("End", 660, 520, "Defeated", out endBack); end = (RectTransform)p.parent; NewNotice("end", end, Mid, Mid, new Vector2(0, -318 - 20), 1240); Word(At(p, 0, 124, 660, 30), "ROUND", 24, Lead, TextAnchor.MiddleCenter, true, false); endRound = Number(At(p, 0, 164, 660, 116), "1", Ink, .5f); Flat(At(p, 80, 221, 130, 2), Hair); Flat(At(p, 450, 221, 130, 2), Hair);
        endBest = Word(At(p, 0, 298, 660, 40), "", 27, Fire, TextAnchor.MiddleCenter, true, false); Pill(p, 378, 560, "again", "Fight again", true, "again", Again);
    }
}
