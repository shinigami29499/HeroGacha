using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The pause menu and the end of a run, in iron and coloured glass (the owner's choice, 27 December 2026).</summary>
public partial class Hud
{
    /// <summary>The soft picture of the fight, darkened, and a board on it.</summary>
    RectTransform Veil(string name, out Slab back)
    {
        var r = Whole(pages, name); back = Draw(Whole(r, "Back"), blur, new Rect(0, 0, 1, 1), new Color(.40f, .42f, .50f)); back.raycastTarget = true; var all = Box(r, Mid, 0, 0, 1920, 1080); all.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.width / 1920); return all;
    }

    /// <summary>Right an iron door with what to do, near the thumb and where the pause button is; left how it looks: settings and weather.</summary>
    void Menu()
    {
        var all = Veil("Pause", out menuBack); menu = (RectTransform)all.parent; const float DoorX = 1130, DoorW = 700;
        // The door reaches over the whole height of the glass, also when that is higher than the board.
        var door = At(all, DoorX, -400, DoorW, 1880); Flat(At(door, -30, 0, DoorW + 60, 1880), A(Color.black, .5f)).Soft(40); Flat(At(door, 0, 0, DoorW, 1880), new Color(.125f, .145f, .19f)); foreach (float x in new[] { 0f, DoorW - 3 }) Flat(At(door, x, 0, 3, 1880), Brass); foreach (float x in new[] { 12f, DoorW - 14 }) Flat(At(door, x, 0, 2, 1880), IronLine);
        Word(At(all, DoorX, 70, DoorW, 90), "Paused", 72, Bright, TextAnchor.MiddleCenter, true); menuRound = Word(At(all, DoorX, 172, DoorW, 40), "", 28, Soft, TextAnchor.MiddleCenter);
        (string sign, string text, string name, Action act)[] list = { ("play", "Resume", "resume", () => Open("")), ("heroes", "Heroes", "heroes", () => Open("heroes")), ("melee", "Team positions", "team", () => Open("team")), ("again", "Start again", "restart", Again) };
        for (int i = 0; i < list.Length; i++) Bar_(all, DoorX + 50, 262 + i * 156, DoorW - 100, 124, list[i].sign, list[i].text, i == 0, list[i].name, list[i].act);
        Caption("Settings", 84); Switch(166, "Damage numbers", "numbers", () => Texts.Numbers, on => Texts.Numbers = on); Switch(272, "Status words", "words", () => Texts.Words, on => Texts.Words = on); Switch(378, "Screen shake", "shake", () => FollowCam.Shaking, on => FollowCam.Shaking = on);
        // The weathers. The soft picture behind the page shows the choice at once.
        Caption("Weather", 520); const float W = 176, H = 316, Step = 199; var windows = new Pane[5]; var words = new Text[5]; var marks = new Slab[5];
        Color[] sky = { new(.92f, .60f, .30f), new(.46f, .66f, .76f), new(.62f, .56f, .88f), new(.86f, .92f, .96f), new(.21f, .32f, .58f) }, low = { new(.44f, .20f, .33f), new(.15f, .26f, .37f), new(.15f, .14f, .32f), new(.44f, .55f, .66f), new(.05f, .08f, .19f) };
        for (int i = 0; i < 5; i++)
        {
            int k = i; var r = At(all, 80 + i * Step, 600, W, H); places["weather" + i] = r; var air = Window(At(r, 4, 4, W - 8, H - 8), null, new Rect(0, 0, 1, 1), sky[i], 0, (W - 8) * .62f); air.sky = true; air.Foot(low[i]); Paint(r, i);
            windows[i] = Window(At(r, 0, 0, W, H), null, new Rect(0, 0, 1, 1), Amber, 15, W * .62f); windows[i].open = true; words[i] = Word(At(r, -10, H + 8, W + 20, 40), Weather.Names[i], 27, Soft, TextAnchor.MiddleCenter, true); marks[i] = Flat(At(r, W / 2 - 40, H + 52, 80, 4), Glow).Round(2); OnTap(Flat(At(r, -8, 0, W + 16, H + 56), Clear), () => { Weather.Set(k); Pick(); Blur(); });
        }
        void Pick() { for (int i = 0; i < 5; i++) { bool on = i == Weather.Kind; windows[i].lit = on ? 1 : 0; windows[i].SetVerticesDirty(); words[i].color = on ? Glow : Soft; marks[i].enabled = on; } } Pick();

        void Caption(string text, float y) { var w = Word(At(all, 80, y, 400, 56), text, 42, Bright, thick: true); float after = 80 + w.preferredWidth + 28; Flat(At(all, after, y + 29, 1060 - after, 2), Brass).Far(A(Brass, 0)).free = true; }
        void Switch(float y, string text, string name, Func<bool> get, Action<bool> set)
        {
            const float w = 980, h = 92; var line = At(all, 80, y, w, h); places[name] = line; Forged(line, 0, 0, w, h); Word(At(line, 34, 0, 600, h), text, 31, Bright); var word = Word(At(line, w - 296, 0, 90, h), "", 27, Soft, TextAnchor.MiddleRight);
            Flat(At(line, w - 156, 28, 112, 36), IronLine); var rail = Flat(At(line, w - 154, 30, 108, 32), Ground); var knob = At(line, 0, 0, 60, 60); Flat(At(knob, 0, 0, 60, 60), Ground).Cut(30); var gem = Flat(At(knob, 4, 4, 52, 52), Color.white).Cut(26);
            void Show() { bool on = get(); rail.color = on ? Amber : Ground; gem.color = on ? new Color(1, .94f, .76f) : new Color(.36f, .39f, .46f); knob.anchoredPosition = new Vector2(on ? w - 78 : w - 182, -16); word.text = on ? "On" : "Off"; word.color = on ? Glow : Soft; } Show(); OnTap(Flat(At(line, 0, 0, w, h), Clear), () => { set(!get()); Show(); });
        }
        // What the weather looks like, out of plain plates.
        void Paint(RectTransform r, int kind)
        {
            Flat(At(r, 14, 214, W - 28, 88), A(Ground, .42f)); if (kind == 0) Flat(At(r, W / 2 - 30, 150, 60, 60), new Color(1, .92f, .70f)).Round(30);
            if (kind == 1) foreach (var (x, y) in new[] { (50f, 90f), (86f, 78f), (122f, 96f), (66f, 146f), (106f, 140f) }) { var d = At(r, x, y, 5, 40); d.localRotation = Quaternion.Euler(0, 0, -14); Flat(d, Color.white).Round(2.5f); }
            if (kind == 2) foreach (var (x, y, w, h, turn) in new[] { (84f, 70f, 13f, 78f, -24f), (70f, 124f, 40f, 12f, 0f), (92f, 122f, 13f, 82f, -24f) }) { var d = At(r, x, y, w, h); d.localRotation = Quaternion.Euler(0, 0, turn); Flat(d, new Color(1, .96f, .78f)).Cut(w > h ? 0 : 5); }
            if (kind == 3) foreach (var (x, y, d) in new[] { (52f, 88f, 14f), (102f, 74f, 12f), (80f, 126f, 17f), (124f, 118f, 13f), (54f, 162f, 12f), (108f, 170f, 14f) }) Flat(At(r, x, y, d, d), Color.white).Round(d / 2);
            if (kind == 4) { Flat(At(r, 52, 92, 74, 74), new Color(.96f, .90f, .72f)).Round(37); Flat(At(r, 74, 82, 70, 70), Color.Lerp(sky[4], low[4], .12f)).Round(35); }
        }
    }

    static void Again() { Fx.Paused = false; Arena.Restart(); }

    void End()
    {
        var all = Veil("End", out endBack); end = (RectTransform)all.parent; const float X = 620, W = 680; Forged(all, X, 190, W, 700, cut: 22); Flat(At(all, X + 12, 202, W - 24, 676), A(Brass, .8f)).Cut(16).Line(1.5f);
        Word(At(all, X, 240, W, 80), "Defeated", 62, Bright, TextAnchor.MiddleCenter, true); Flat(At(all, X + 90, 340, W - 180, 2), Brass); Word(At(all, X, 372, W, 34), "Round", 28, Soft, TextAnchor.MiddleCenter); endRound = Word(At(all, X, 404, W, 160), "", 140, Glow, TextAnchor.MiddleCenter, true);
        endBest = Word(At(all, X, 580, W, 44), "", 30, Soft, TextAnchor.MiddleCenter); Bar_(all, X + 60, 690, W - 120, 124, "again", "Fight again", true, "again", Again);
    }
}
