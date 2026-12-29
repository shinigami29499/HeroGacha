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
    /// <summary>The menu of a fight (owner, 30 December 2026: "bad pause menu"): the fight that waits stands at the left, the team with its health, the rounds of the chapter and its enemies; the ways are dark tiles in one column at the right.</summary>
    void Menu()
    {
        const float high = PageH - 70, Tile = 170, Between = 14;
        var r = Whole(pages, "Pause"); menu = r; menuBack = Draw(Whole(r, "Back"), blur, new Rect(0, 0, 1, 1), new Color(.62f, .66f, .74f)); menuBack.raycastTarget = true;
        // Beside a camera hole or round corners the column and the notice stand further in.
        float unit = PageH / Screen.height, wide = Screen.width * unit; float left = EdgeL, right = EdgeR;
        float w = Mathf.Clamp(wide * .40f, 900, 1000), one_ = (w - Between) / 2;
        var p = Box(r, new Vector2(1, .5f), -right, 0, w, high, new Vector2(1, .5f));
        NewsWay(p, w - 240, 0, 240, 68); HomeWay(p, w - 240 - 100, 0, 68);
        float lw = wide - left - right - w - 80;
        Word(At(r, left, 170, 500, 90), "Paused", 72, Color.white, thick: true, dark: false); menuSub = Word(At(r, left, 262, lw, 44), "", 34, Pale, dark: false); pauseAt = At(r, left, 322, lw, 700);
        NewNotice("pause", menu, Vector2.zero, Vector2.zero, new Vector2(left, EdgeB), Mathf.Min(1140, lw));
        BackOn(r, "pauseback", "", () => Open("")); Word(At(r, left + 156, EdgeT, 600, 72), Updates.Installed, 28, Pale);

        // Where to go, and now and then help, the settings, the weather and a new start. The weather's tile puts the five weathers in the place of all tiles.
        usual = At(p, 0, 120, w, 4 * Tile + 3 * Between); skies = At(p, 0, 120, w, 4 * Tile + 3 * Between); var row = new List<(string name, Action<RectTransform> face, string text, string note, Action act)>();
        int heroes = Everybody().Count; row.Add(("heroes", t => Sign(At(t, 8, 8, 64, 64), "heroes", Fire), "Heroes", heroes == 1 ? "1 hero" : $"{heroes} heroes", () => Open("heroes")));
        row.Add(("playground", t => Sign(At(t, 8, 8, 64, 64), "fist", Fire), "Playground", "Try a hero", () => Try(Playground.Who)));
        if (HelpWay) row.Add(("help", t => Word(At(t, 0, 0, 80, 80), "?", 64, Fire, TextAnchor.MiddleCenter, true, false), "Help", "", () => Open("help")));
        row.Add(("legend", t => Tome(t, 8, 12, Color.white, Slate), Said("world"), "", () => Open("legend")));
        row.Add(("settings", t => { var c = Box(t, Corner, 40, -40, 56, 56); Cog(c, 28, 28, Color.white); c.localScale = Vector3.one * 1.5f; }, "Settings", "", () => Open("settings")));
        row.Add(("weather", null, "", "", () => Skies(true)));
        row.Add(("restart", t => Sign(At(t, 12, 12, 56, 56), "again", Color.white), "Restart", "from round 1", Again));
        for (int i = 0; i < row.Count; i++)
        {
            var (name, face, text, note, act) = row[i]; bool last = i == row.Count - 1 && i % 2 == 0; float tile = last ? w : one_; var t = MenuTile(usual, i % 2 * (one_ + Between), i / 2 * (Tile + Between), tile, Tile, name, act, Slate, 24, out _);
            var sign = At(t, 30, (Tile - 80) / 2, 80, 80); if (face != null) face(sign); else skyNow = sign;
            if (text != "") Named_(t, tile, text, note); else skyName = Word(At(t, 134, 60, tile - 150, 50), "", 40, Color.white, TextAnchor.MiddleLeft, true, false);
        }
        if (places.TryGetValue("settings", out var set)) places["settingsarea"] = set;
        void Named_(RectTransform t, float tile, string text, string note) { Word(At(t, 134, note == "" ? 60 : 36, tile - 150, 50), text, (int)Mathf.Min(40, 40 * (tile - 150) / Wide(text, 40)), Color.white, TextAnchor.MiddleLeft, true, false); if (note != "") Word(At(t, 134, 96, tile - 150, 38), note, 28, Pale, TextAnchor.MiddleLeft, dark: false); }

        var plates_ = new Slab[5]; var marks = new RectTransform[5];
        for (int i = 0; i < 5; i++)
        {
            int k = i; var t = MenuTile(skies, i % 2 * (one_ + Between), i / 2 * (Tile + Between), one_, Tile, "weather" + i, () => { if (k != Weather.Kind) { Weather.Set(k); Change(); Pick(); } Skies(false); }, Slate, 24, out plates_[i]);
            marks[i] = At(t, 30, (Tile - 80) / 2, 80, 80); Named_(t, one_, Weather.Names[i], "");
        }
        void Pick()
        {
            for (int i = 0; i < 5; i++)
            {
                bool on = i == Weather.Kind; var fill = on ? Fire : Slate; plates_[i].color = fill; Clean(marks[i]); Heaven(marks[i], 8, 8, i, on ? Color.white : Fire, fill);
            }
            Clean(skyNow); Heaven(skyNow, 8, 8, Weather.Kind, Fire, Slate); skyName.text = Weather.Names[Weather.Kind];
        }
        showSky = Pick; Pick(); Skies(false);

        // The way back into the fight.
        Orange(p, w - MainW, high - MainH, true, "resume", "Resume", () => Open(""), "play");
    }

    /// <summary>The fight that waits, anew at every opening of the menu: the heroes with their health, the rounds of the chapter and who comes against them.</summary>
    void PauseNow()
    {
        if (!pauseAt) return; Clean(pauseAt); float lw = pauseAt.sizeDelta.x;
        if (StoryRun.On) { int rounds = StoryRun.Rounds(StoryRun.Chapter), now = Mathf.Max(1, Arena.Round); float each = Mathf.Min(150, (lw - (rounds - 1) * 10) / rounds); for (int i = 0; i < rounds; i++) Flat(At(pauseAt, i * (each + 10), 0, each, 10), i + 1 < now ? Color.white : i + 1 == now ? Fire : A(Color.white, .22f)).Capsule(5); }
        var team = Hero.Team.FindAll(h => h); if (team.Count == 0) return; const float Top = 46, Gap = 16; float cw = Mathf.Min(270, (lw - (team.Count - 1) * Gap) / team.Count), ch = cw * 1.45f;
        for (int i = 0; i < team.Count; i++)
        {
            var h = team[i]; var c = At(pauseAt, i * (cw + Gap), Top, cw, ch); var deep = new Color(.045f, .02f, .035f); float share = Mathf.Clamp01(h.Health / h.maxHealth); string word = h.half == Hero.Half.Mor ? "Mor" : h.half == Hero.Half.Eva ? "Eva" : h.Kit.hero;
            Flat(At(c, 0, 0, cw, ch), deep).Round(18); Draw(At(c, 0, 0, cw, ch), Portrait(h.Kit, h.Place, cw / ch, .72f), h.Alive ? Color.white : new Color(.35f, .35f, .4f)).Round(18);
            Flat(At(c, 0, ch - 110, cw, 110), A(deep, 0)).Foot(A(deep, .92f)).Ramp(0, .75f).Round(18).free = true; Word(At(c, 8, ch - 56, cw - 16, 46), word, (int)Mathf.Min(34, 34 * (cw - 20) / Wide(word, 34)), h.Alive ? Color.white : Pale, TextAnchor.MiddleCenter, true);
            Flat(At(c, 0, ch + 12, cw, 14), A(Color.white, .18f)).Capsule(7); if (share > 0) Flat(At(c, 0, ch + 12, Mathf.Max(14, cw * share), 14), share > .3f ? new Color(.45f, .85f, .45f) : Fire).Capsule(7);
        }
        if (!StoryRun.On) return; float y = Top + ch + 56; const float Foe_ = 150; if (Has("ready.foes")) Word(At(pauseAt, 0, y, lw, 40), Said("ready.foes"), 30, Pale, dark: false); int seen = 0;
        foreach (var kind in Arena.Kinds(StoryRun.Chapter)) if (Resources.Load<Texture>("Foes/" + kind) is { } face) Draw(At(pauseAt, seen++ * (Foe_ + 18), y + 50, Foe_, Foe_), face, new Rect(0, 0, 1, 1), Color.white).Round(16);
    }
    static readonly Color Pale = new(.79f, .81f, .84f);
    RectTransform usual, skies, skyNow, pauseAt; Action showSky; Text skyName;
    static readonly Color Slate = new(.09f, .10f, .14f, .94f);

    /// <summary>An open book, 64 wide: two pages with their lines.</summary>
    void Tome(RectTransform on, float x, float y, Color leaf, Color line)
    {
        for (int side = 0; side < 2; side++) { float at = x + side * 34; Flat(At(on, at, y + 6, 30, 46), leaf).Round(5); for (int i = 0; i < 3; i++) Flat(At(on, at + 6, y + 15 + i * 11, 18, 4), line); }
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
        const float W = 880, home = 330, gap = 30; var p = Panel("End", W, 570, "Defeated", out endBack); end = (RectTransform)p.parent; BackOn(end, "endback", "", ToHome); NewNotice("end", end, Mid, Mid, new Vector2(0, -363), 1240); Word(At(p, 0, 124, W, 30), "ROUND", 24, Lead, TextAnchor.MiddleCenter, true, false); endRound = Number(At(p, 0, 164, W, 116), "1", Ink, .5f); Flat(At(p, 190, 221, 130, 2), Hair); Flat(At(p, W - 320, 221, 130, 2), Hair);
        float x = (W - home - gap - MainW) / 2; Press(p, x, 374, home, MainH, "endhome", Said("result.home"), Kind_.White, ToHome); Orange(p, x + home + gap, 374, true, "again", "Fight again", Again, "again");
    }
}
