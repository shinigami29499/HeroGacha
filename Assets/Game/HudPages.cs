using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The pause menu and the end of a run: light paper, thin lines, dark letters, orange for the main button, the soft fight behind.</summary>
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
        var ink = main ? Color.white : Ink; Flat(At(r, 18, 17, 50, 50), main ? Color.white : Lead).Capsule(25).Line(3); Sign(At(r, 28, 27, 30, 30), sign, ink); Word(At(r, 0, 0, w, h), text, 31, ink, TextAnchor.MiddleCenter, main, false); for (int i = 0; i < 3; i++) Flat(At(r, w - 50, 30 + i * 11, 4, 4), A(ink, .45f)).Capsule(2); OnTap(Flat(At(r, 0, 0, w, h), Clear), act);
    }

    /// <summary>Left what to do (play, team), right how it looks (settings, weather). Wide instead of high, so that everything stays large enough for a thumb.</summary>
    void Menu()
    {
        const float half = 550; var p = Panel("Pause", 1240, 790, "Paused", out menuBack); menu = (RectTransform)p.parent; NewNotice("pause", menu, 790); Word(At(p, 56, 36, 300, 40), Updates.Installed, 22, Hair, dark: false); NewsWay(p, 1240);
        Flat(At(p, 50, 118, 1140, 62), Plate).Round(6); Word(At(p, 74, 118, 120, 62), "Round", 25, Lead, dark: false); menuRound = Number(At(p, 380, 134, 194, 30), "1", Ink, 1); Flat(At(p, 619, 132, 2, 34), Hair); Word(At(p, 664, 118, 120, 62), "Best", 25, Lead, dark: false); menuBest = Number(At(p, 970, 134, 194, 30), "1", Fire, 1);
        var left = At(p, 50, 0, half, 700); Pill(left, 208, half, "play", "Resume", true, "resume", () => Open("")); Pill(left, 310, half, "again", "Start again", false, "restart", Again); Divider(left, 422, half - 40); Pill(left, 458, half, "heroes", "Heroes", false, "heroes", () => Open("heroes")); Pill(left, 560, half, "melee", "Team positions", false, "team", () => Open("team")); Pill(left, 662, half, "hero", "Playground", false, "playground", () => Try(Playground.Who)); if (HelpWay) Pill(At(p, 640, 0, half, 700), 662, half, "spark", "Help", false, "help", () => Open("help"));
        Switch(208, "Damage numbers", "numbers", () => Texts.Numbers, on => Texts.Numbers = on); Switch(290, "Status words", "words", () => Texts.Words, on => Texts.Words = on); Switch(372, "Screen shake", "shake", () => FollowCam.Shaking, on => FollowCam.Shaking = on);
        // The weathers. The soft picture behind the panel shows the choice at once.
        Word(At(p, 664, 466, 300, 40), "Weather", 25, Lead, dark: false); var plates_ = new Slab[5]; var words = new Text[5];
        for (int i = 0; i < 5; i++) { int k = i; var r = At(p, 640 + i * 111, 514, 106, 130); places["weather" + i] = r; plates_[i] = Flat(At(r, 0, 0, 106, 130), Color.white).Round(10); Flat(At(r, 0, 0, 106, 130), Hair).Round(10).Line(1.5f); words[i] = Word(At(r, 0, 0, 106, 130), Weather.Names[i], 22, Ink, TextAnchor.MiddleCenter, true, false); OnTap(Flat(At(r, 0, 0, 106, 130), Clear), () => { if (k == Weather.Kind) return; Weather.Set(k); Pick(); Change(); }); }
        void Pick() { for (int i = 0; i < 5; i++) { bool on = i == Weather.Kind; plates_[i].color = on ? Fire : Color.white; words[i].color = on ? Color.white : Ink; } } Pick();
        void Switch(float y, string text, string name, Func<bool> get, Action<bool> set)
        {
            var line = At(p, 640, y, half, 72); places[name] = line; Flat(line, Plate).Round(6); Word(At(line, 24, 0, 300, 72), text, 26, Ink, dark: false); var rail = Flat(At(line, 440, 17, 84, 38), Lead).Capsule(19); var dot = Flat(At(line, 444, 21, 30, 30), Color.white).Capsule(15); var word = Word(At(line, 360, 0, 62, 72), "", 24, Lead, TextAnchor.MiddleRight, dark: false);
            void Show() { bool on = get(); rail.color = on ? Fire : Hair; dot.rectTransform.anchoredPosition = new Vector2(on ? 490 : 444, -21); word.text = on ? "On" : "Off"; } Show(); OnTap(Flat(At(line, 0, 0, half, 72), Clear), () => { set(!get()); Show(); });
        }
    }
    static readonly Color Plate = new(.86f, .875f, .895f);

    static void Again() { Fx.Paused = false; Arena.Restart(); }

    void End()
    {
        var p = Panel("End", 660, 520, "Defeated", out endBack); end = (RectTransform)p.parent; NewNotice("end", end, 520); Word(At(p, 0, 124, 660, 30), "ROUND", 24, Lead, TextAnchor.MiddleCenter, true, false); endRound = Number(At(p, 0, 164, 660, 116), "1", Ink, .5f); Flat(At(p, 80, 221, 130, 2), Hair); Flat(At(p, 450, 221, 130, 2), Hair);
        endBest = Word(At(p, 0, 298, 660, 40), "", 27, Fire, TextAnchor.MiddleCenter, true, false); Pill(p, 378, 560, "again", "Fight again", true, "again", Again);
    }
}
