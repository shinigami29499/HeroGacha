using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The pause menu and the end of a run: soft shapes, orange for what is meant, the soft fight behind.</summary>
public partial class Hud
{
    /// <summary>A cog: the sheet of the signs has no free field, so it is built of a ring and eight round teeth.</summary>
    void Cog(RectTransform on, float x, float y, Color c)
    {
        for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4; Flat(At(on, x + 11.5f * Mathf.Cos(a) - 3.5f, y + 11.5f * Mathf.Sin(a) - 3.5f, 7, 7), c).Capsule(2.5f); }
        Flat(At(on, x - 10.5f, y - 10.5f, 21, 21), c).Capsule(10.5f).Line(6);
    }

    // ---------------------------------------------------------------- the pause menu

    /// <summary>The menu of a fight (owner, 30 December 2026: "bad pause menu"): the fight that waits stands at the left, the team with its health, the rounds of the chapter and its enemies; the ways are dark tiles in one column at the right.</summary>
    void Menu()
    {
        const float high = PageH - 70, Tile = 228, Between = 14;
        var r = Whole(pages, "Pause"); menu = r; menuBack = Behind_Fight(r);
        // Beside a camera hole or round corners the column and the notice stand further in.
        float unit = PageH / Screen.height, wide = Screen.width * unit; float left = EdgeL, right = EdgeR;
        float w = Mathf.Clamp(wide * .40f, 900, 1000), one_ = (w - Between) / 2;
        var p = Box(r, new Vector2(1, .5f), -right, 0, w, high, new Vector2(1, .5f));
        NewsWay(p, w - 240, 0, 240, 68); HomeWay(p, w - 240 - 100, 0, 68);
        float lw = wide - left - right - w - 80;
        Word(At(r, left, EdgeT + 96, 500, 90), "Paused", 72, Color.white, thick: true); menuSub = Word(At(r, left, EdgeT + 190, lw, 48), "", 40, Color.white, thick: true); pauseAt = At(r, left, EdgeT + 256, lw, 700);
        NewNotice("pause", menu, Vector2.zero, Vector2.zero, new Vector2(left, EdgeB), Mathf.Min(1140, lw));
        BackOn(r, "pauseback", "", () => Open("")); float said = Wide(Updates.Installed, 32) + 40; Flat(At(r, left + 150, EdgeT + 12, said, 56), A(Night, .7f)).Capsule(28); Word(At(r, left + 150, EdgeT + 12, said, 56), Updates.Installed, 32, Color.white, TextAnchor.MiddleCenter, dark: false);

        // Where to go, and now and then help, the settings, the weather and a new start. The weather's tile puts the five weathers in the place of all tiles.
        usual = At(p, 0, 100, w, 4 * Tile + 3 * Between); skies = At(p, 0, 100, w, 4 * Tile + 3 * Between); var row = new List<(string name, Action<RectTransform> face, string text, string note, Action act)>();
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
            if (text != "") Named_(t, tile, text, note); else skyName = Word(At(t, 134, (Tile - 50) / 2, tile - 150, 50), "", 40, Color.white, TextAnchor.MiddleLeft, true, false);
        }
        if (places.TryGetValue("settings", out var set)) places["settingsarea"] = set;
        void Named_(RectTransform t, float tile, string text, string note) { float y = (Tile - (note == "" ? 50 : 98)) / 2; Word(At(t, 134, y, tile - 150, 50), text, (int)Mathf.Min(40, 40 * (tile - 150) / Wide(text, 40)), Color.white, TextAnchor.MiddleLeft, true, false); if (note != "") Word(At(t, 134, y + 60, tile - 150, 38), note, 28, Pale, TextAnchor.MiddleLeft, dark: false); }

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

    /// <summary>The soft picture of the fight, darkened twice, so that it never reads as a flat pale sheet (gamer review, 30 December 2026: "as if a background were missing"). Returns the picture; the dark lies over it.</summary>
    Slab Behind_Fight(RectTransform page)
    {
        var back = Draw(Whole(page, "Back"), blur, new Rect(0, 0, 1, 1), new Color(.42f, .45f, .55f)); back.raycastTarget = true; Flat(Whole(page, "Dark"), A(Night, .45f)); return back;
    }

    /// <summary>The fight that waits, anew at every opening of the menu, in one framed panel: the chapter and its rounds, the heroes with their level and health, and who comes against them.</summary>
    void PauseNow()
    {
        // A page opened over another one has taken no picture of the fight yet.
        if (!blur) { Blur(); menuBack.picture = blur; menuBack.SetAllDirty(); }
        if (!pauseAt) return; Clean(pauseAt); float lw = pauseAt.sizeDelta.x; const float Pad = 32, Gap = 16; float inner = lw - 2 * Pad, y = 28;
        var ground = At(pauseAt, 0, 0, lw, 100); Flat(ground, A(Night, .62f)).Round(18); var rim = Whole(ground, "Rim"); Flat(rim, A(Color.white, .18f)).Round(18).Line(2);
        if (StoryRun.On)
        {
            if (StoryRun.Chapter < Chapters.Count) { string name = Chapters[StoryRun.Chapter].title; Word(At(pauseAt, Pad, y, inner, 50), name, (int)Mathf.Min(40, 40 * inner / Wide(name, 40)), Color.white, thick: true, dark: false); y += 62; }
            int rounds = StoryRun.Rounds(StoryRun.Chapter), now = Mathf.Max(1, Arena.Round); float each = (inner - (rounds - 1) * 10) / rounds; for (int i = 0; i < rounds; i++) Flat(At(pauseAt, Pad + i * (each + 10), y, each, 12), i + 1 < now ? Color.white : i + 1 == now ? Fire : A(Color.white, .22f)).Capsule(6); y += 34;
        }
        var team = Hero.Team.FindAll(h => h);
        if (team.Count > 0)
        {
            // Up to five stand in one line. A team of six or seven (eight bodies with both sisters) stands in two lines of wider, lower cards, else its names would be letters beside each other.
            int lines = team.Count > 5 ? 2 : 1, across = (team.Count + lines - 1) / lines; float cw = Mathf.Min(300, (inner - (across - 1) * Gap) / across), ch = lines == 1 ? cw * 1.45f : Mathf.Min(196, cw * 1.45f); const float Under = 80; float middle = lines == 1 ? 0 : (inner - across * cw - (across - 1) * Gap) / 2;
            for (int i = 0; i < team.Count; i++)
            {
                var h = team[i]; var c = At(pauseAt, Pad + middle + i % across * (cw + Gap), y + i / across * (ch + Under), cw, ch); var deep = new Color(.045f, .02f, .035f); float share = Mathf.Clamp01(h.Health / h.maxHealth); string word = h.half == Hero.Half.Mor ? "Mor" : h.half == Hero.Half.Eva ? "Eva" : h.Kit.hero;
                Flat(At(c, 0, 0, cw, ch), deep).Round(18); Draw(At(c, 0, 0, cw, ch), h.half != Hero.Half.None ? Sister(h.half == Hero.Half.Eva, cw / ch) : Portrait(h.Kit, h.Place, cw / ch, lines == 1 ? .72f : .55f), h.Alive ? Color.white : new Color(.35f, .35f, .4f)).Round(18);
                Flat(At(c, 0, ch - 140, cw, 140), A(deep, 0)).Foot(A(deep, .94f)).Ramp(0, .75f).Round(18).free = true; Word(At(c, 8, ch - 92, cw - 16, 46), word, (int)Mathf.Min(36, 36 * (cw - 20) / Wide(word, 36)), h.Alive ? Color.white : Pale, TextAnchor.MiddleCenter, true);
                if (h.level > 0) Word(At(c, 8, ch - 46, cw - 16, 40), Said("level", h.level), 30, Pale, TextAnchor.MiddleCenter);
                Flat(At(c, 0, ch + 12, cw, 16), A(Color.white, .18f)).Capsule(8); if (share > 0) Flat(At(c, 0, ch + 12, Mathf.Max(16, cw * share), 16), share > .3f ? new Color(.45f, .85f, .45f) : Fire).Capsule(8);
                Word(At(c, 0, ch + 34, cw, 38), $"{Mathf.CeilToInt(Mathf.Max(0, h.Health))}", 30, Color.white, TextAnchor.MiddleCenter, true, false);
            }
            y += lines * (ch + Under);
        }
        if (StoryRun.On)
        {
            const float Foe_ = 130; if (Has("ready.foes")) Word(At(pauseAt, Pad, y, inner, 40), Said("ready.foes"), 30, Pale, dark: false); int seen = 0;
            foreach (var kind in Arena.Kinds(StoryRun.Chapter)) if (Resources.Load<Texture>("Foes/" + kind) is { } face) Draw(At(pauseAt, Pad + seen++ * (Foe_ + 18), y + 44, Foe_, Foe_), face, new Rect(0, 0, 1, 1), Color.white).Round(16);
            y += 44 + Foe_;
        }
        ground.sizeDelta = new Vector2(lw, y + 24);
        foreach (var (cx, cy) in new[] { (14f, 14f), (lw - 40, 14f), (14f, y + 6), (lw - 40, y + 6) }) { Flat(At(pauseAt, cx, cy, 26, 4), A(Fire, .8f)); Flat(At(pauseAt, cx + (cx > lw / 2 ? 22 : 0), cy + (cy > y / 2 ? -22 : 0), 4, 26), A(Fire, .8f)); }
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

    /// <summary>The end of the endless fight, on the whole glass (HudDefeat.cs). The words and buttons stand; the team is laid anew at every showing.</summary>
    void End()
    {
        var r = Whole(pages, "End"); end = r; endBack = Behind_Fight(r); float wide = ((RectTransform)pages).rect.width, left = EdgeL, right = wide - EdgeR, y = PageH - EdgeB - MainH;
        var team = Whole(r, "Team"); BackOn(r, "endback", "", ToHome); NewNotice("end", r, Vector2.one, Vector2.one, new Vector2(-EdgeR, -EdgeT), 1000);
        Word(At(r, left, EdgeT + 90, 1200, 110), Said("result.lost"), 84, Color.white, thick: true); Word(At(r, left, 250, 200, 60), "ROUND", 36, Dim, thick: true); endRound = Number(At(r, left + 170, 248, 200, 64), "1", White); Word(At(r, left, 320, 1400, 48), Said("hint.lost"), 34, White);
        Press(r, left, y + 8, 330, 104, "endhome", Said("result.home"), Kind_.White, ToHome); Press(r, left + 360, y + 8, 330, 104, "endheroes", Said("result.heroes"), Kind_.White, () => { came.Clear(); hub = "home"; Open("heroes"); });
        Orange(r, right - MainW, y, true, "again", "Fight again", Again, "again");
        r.gameObject.AddComponent<Anew>().act = () =>
        {
            foreach (var x in larges) if (x.page == "end" && x.on && x.on.transform.IsChildOf(team)) { x.page = "old"; Leave(x); }
            larges.RemoveAll(x => x.page == "old" && x.on && x.on.transform.IsChildOf(team)); Clean(team); Fallen(team, "end"); Hold("end"); endRound.Text = Mathf.Max(1, Arena.Round).ToString();
        };
    }
}
