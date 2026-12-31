using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The page Settings, out of the pause menu: three groups at the left, and at the right one panel with plain rows, the name at the left and what is set at the right (owner, 29 December 2026: "Setting ui is bad", when every setting had a box of its own).</summary>
public partial class Hud
{
    RectTransform settings; string settingsBuilt; RectTransform settingsBack; Action settingsShow; int settingsAt;          // settingsAt: the group that is open

    /// <summary>The row of the graphics levels (Quality) is shown.</summary>
    public static readonly bool Levels = true;

    void Settings()
    {
        var offer = Frames.Offered(); string key = ((RectTransform)pages).rect.width + " " + WindowShape.Offered + " " + WindowShape.Mode + " " + string.Join(" ", offer);
        if (settings && settingsBuilt == key) { settingsShow(); return; }
        Forget("settings", ref settings); settingsBuilt = key; foreach (int old in new[] { 90, 120 }) places.Remove("fps" + old);
        var all = Hall("Settings", out settings); Deck(settings, Court); settingsBack = Header(all, "setback", "Settings", () => Open(hub));
        all = Middle(all); var shows = new List<Action>(); settingsShow = () => { foreach (var s in shows) s(); };
        const float Top = 104, Tall_ = 960, Row = 184, GroupW = 430, Pad = 60, Between_ = 16; float left = 40 + GroupW + 50, W = Broad - 40 - left, right = W - Pad; RectTransform on = null; float y = 0; int group = -1; var pages_ = new List<RectTransform>();
        // What the picture is like.
        Group();
        if (Levels) Choice("graphics", Said("set.graphics"), () => Said(Quality.Level == Quality.Suits ? "set.graphics.suits" : "set.graphics.line." + Quality.Level), Each(Quality.Count), i => Said("set.graphics." + i), () => Quality.Level, i => Quality.Level = i);
        Choice("fps", "Frame rate", () => Frames.Chosen switch { 30 => "Saves the most battery", 60 => "Smooth, normal battery use", 90 => "Smoother, more battery use", _ => "Smoothest, most battery use" }, offer, i => i.ToString(), () => Frames.Chosen, i => Saved.Rate = i); Smooth();
        Switch("Keep screen on", "keepon", () => Saved.KeepOn, v => Saved.KeepOn = v);
        Choice("shade", Said("set.ink"), () => Said("set.ink.note"), Each(Saved.Shades), i => Said("set.ink." + i), () => Saved.Shade, i => Saved.Shade = i);
        // What the fight shows.
        Group(); Switch("Damage numbers", "numbers", () => Texts.Numbers, v => Texts.Numbers = v); Switch("Status words", "words", () => Texts.Words, v => Texts.Words = v); Switch("Screen shake", "shake", () => FollowCam.Shaking, v => FollowCam.Shaking = v);
        Choice("autoult", Said("set.ult"), () => Said("set.ult.line." + (Saved.AtOnce ? 1 : 0)), Each(2), i => Said("set.ult." + i), () => Saved.AtOnce ? 1 : 0, i => Saved.AtOnce = i == 1);
        // What is heard and felt.
        Group();
        if (Sound.Ready) { Switch(Said("set.sound"), "sound", () => Sound.On, v => Sound.On = v); Loud(Said("set.volume"), "volume", () => Sound.Volume, v => Sound.Volume = v); Loud(Said("set.surround"), "surround", () => Surroundings.Volume, v => Surroundings.Volume = v); Loud(Said("set.music"), "music", () => Music.Volume, v => Music.Volume = v); }
        Switch(Said("set.vibration"), "vibration", () => Sound.Vibration, v => { Sound.Vibration = v; if (v) Sound.Shiver(40, 160); });
        // The window of the Windows game, and what the graphics card can do for it.
        if (WindowShape.Offered)
        {
            Group();
            Choice("windowmode", Said("set.window"), () => "", Each(WindowShape.Modes), i => Said("set.window." + i), () => WindowShape.Mode, WindowShape.ChooseMode);
            var sizes = WindowShape.Sizes(); if (sizes.Count > 0) Choice("resolution", Said("set.resolution"), () => $"{WindowShape.Size.x} × {WindowShape.Size.y}", Each(sizes.Count), i => $"{sizes[i].x} × {sizes[i].y}", () => sizes.IndexOf(WindowShape.Size), i => WindowShape.Choose(WindowShape.Mode, sizes[i]));
            if (Dlss.Offered) Choice("dlss", Said("set.dlss"), () => Said("set.dlss.line." + Dlss.Chosen), Each(Dlss.Count), i => Said("set.dlss." + i), () => Dlss.Chosen, i => Dlss.Chosen = i);
            else if (Dlss.Built) { Line(Said("set.dlss"), out _, out var why, true); why.text = Said("set.dlss.none"); }
        }
        settingsShow();

        // One group: its card at the left, its panel at the right. Under the rows, what is left of the panel shows a picture.
        void Group()
        {
            int me = ++group; on = At(all, left, Top, W, 0); pages_.Add(on); y = 0; var mine = on; var paper = Flat(At(on, 0, 0, W, 10), A(Color.white, .96f)).Round(CornerL); var shadow = Flat(At(on, 0, 8, W, 10), new Color(0, 0, .03f, .4f)).Round(CornerL).Soft(28); shadow.transform.SetAsFirstSibling();
            var art = At(on, 20, 0, W - 40, 100); var picture = View(art, "Places/home", new Color(.82f, .80f, .86f)); picture.Round(CornerM);
            var r = At(all, 40, Top + me * (Finger + Between_), GroupW, Finger); places["setgroup" + me] = r; var plate = Flat(At(r, 0, 0, GroupW, Finger), A(Color.white, .10f)).Round(CornerM); Flat(At(r, 8, 8, GroupW - 16, Finger - 16), A(Hair, .5f)).Round(CornerM).Line(1.5f);
            var sign = Sign(At(r, 40, (Finger - IconXL) / 2, IconXL, IconXL), me == 0 ? "eye" : me == 1 ? "fist" : me == 2 ? "song" : "aura", White); var name = Word(At(r, 126, 0, GroupW - 146, Finger), Said("set.group." + me), TextRow, White, TextAnchor.MiddleLeft, true, false); var mark = Flat(At(r, 0, 30, 10, Finger - 60), Fire).Capsule(5);
            shows.Add(() =>
            {
                bool open_ = settingsAt == me; mark.enabled = open_; plate.color = A(Color.white, open_ ? .97f : .10f); name.color = sign.color = open_ ? Ink : White; mine.gameObject.SetActive(open_); float high = 0; foreach (Transform t in mine) if (t.name == "Row") high += Row;
                paper.rectTransform.sizeDelta = shadow.rectTransform.sizeDelta = new Vector2(W, Mathf.Max(high, Tall_));          // the panel fills the page (owner: "ui screen is filled")
                float room = Tall_ - high - 20; art.gameObject.SetActive(room >= 180); if (room < 180) return;
                art.anchoredPosition = new Vector2(20, -high); art.sizeDelta = new Vector2(W - 40, room); if (picture.picture) picture.part = Crop(picture.picture, W - 40, room); picture.SetAllDirty();
            });
            OnTap(Flat(At(r, 0, 0, GroupW, Finger), Clear), () => { if (settingsAt == me) return; settingsAt = me; settingsShow(); foreach (Transform t in mine) if (t.name == "Row") Come((RectTransform)t, new Vector2(0, -14), .03f * t.GetSiblingIndex()); });
        }
        // One line of the panel with its name, and a second, quiet one under it if there is more to say.
        RectTransform Line(string text, out Text name, out Text means, bool more = false)
        {
            var r = At(on, 0, y, W, Row); r.name = "Row"; if (y > 0) Flat(At(r, Pad, 0, W - 2 * Pad, 1.5f), A(Hair, .5f)); y += Row;
            name = Word(At(r, Pad, more ? 40 : 0, 640, more ? 56 : Row), text, TextRow, Ink, TextAnchor.MiddleLeft, true, false); means = more ? Word(At(r, Pad, 98, 640, 46), "", TextNote, Lead, TextAnchor.MiddleLeft, dark: false) : null; return r;
        }
        // One of several to choose from: they stand side by side in one groove, and the chosen one is orange.
        void Choice(string place, string text, Func<string> about, IReadOnlyList<int> all_, Func<int, string> word, Func<int> now, Action<int> act)
        {
            var r = Line(text, out _, out var means, true); const float high = 100; float each = Mathf.Min(260, (right - Pad - 600) / all_.Count), from = right - each * all_.Count, up = (Row - high) / 2; Flat(At(r, from - 8, up - 8, each * all_.Count + 16, high + 16), Plate).Capsule(high / 2 + 8); shows.Add(() => means.text = about().Replace('\n', ' '));
            for (int i = 0; i < all_.Count; i++)
            {
                int me = all_[i]; var c = At(r, from + i * each, (Row - Finger) / 2, each, Finger); places[place + me] = c; var fill = Flat(At(c, 0, (Finger - high) / 2, each, high), Fire).Capsule(high / 2); string says = word(me); var name = Word(At(c, 0, 0, each, Finger), says, Into(says, TextRow, (each - 30)), Ink, TextAnchor.MiddleCenter, true, false);
                shows.Add(() => { bool it = now() == me; fill.enabled = it; name.color = it ? Color.white : Ink; }); OnTap(Flat(At(c, 0, 0, each, Finger), Clear), () => { act(me); settingsShow(); });
            }
        }
        void Switch(string text, string place, Func<bool> get, Action<bool> set)
        {
            var r = Line(text, out _, out _); places[place] = r; const float wide = 120, high = 60; float x = right - wide, up = (Row - high) / 2; var rail = Flat(At(r, x, up, wide, high), Hair).Capsule(high / 2); var dot = Flat(At(r, x + 7, up + 7, high - 14, high - 14), Color.white).Capsule(high / 2 - 7); var word = Word(At(r, x - 130, 0, 104, Row), "", TextBody, Lead, TextAnchor.MiddleRight, dark: false);
            shows.Add(() => { bool it = get(); rail.color = it ? Fire : Hair; dot.rectTransform.anchoredPosition = new Vector2(it ? right - high + 7 : x + 7, -up - 7); word.text = it ? "On" : "Off"; }); OnTap(Flat(At(r, 0, 0, W, Row), Clear), () => { set(!get()); settingsShow(); });
        }
        // How loud: a rail for the finger. Without sound it is grey and does nothing.
        void Loud(string text, string place, Func<float> get, Action<float> set)
        {
            var r = Line(text, out var name, out _); float long_ = Mathf.Min(900, right - Pad - 660), from = right - long_ - 20; const float mid = Row / 2; var field = At(r, from - 40, 0, long_ + 80, Row); places[place] = field; var rail = At(r, from, mid - 7, long_, 14); Flat(rail, Plate).Round(7); var full = Flat(At(r, from, mid - 7, long_, 14), Fire).Round(7); var dot = Flat(At(r, from, mid - 23, 46, 46), Fire).Capsule(23);
            shows.Add(() => { bool it = Sound.On; float v = get(); full.color = dot.color = it ? Fire : Hair; name.color = it ? Ink : Lead; full.rectTransform.sizeDelta = new Vector2(Mathf.Max(14, long_ * v), 14); dot.rectTransform.anchoredPosition = new Vector2(from + long_ * v - 23, 23 - mid); });
            var finger = Flat(At(field, 0, 0, long_ + 80, Row), Clear); finger.raycastTarget = true; var push = finger.gameObject.AddComponent<Rail>(); push.on = rail; push.act = v => { if (!Sound.On) return; set(Mathf.Round(v * 20) / 20); settingsShow(); };
        }
        // How the last fight ran on this device: for us, not for the player. A tap on the name of the frame rate shows it and hides it again.
        void Smooth()
        {
            var r = At(on, Pad, y - Row, 600, Row); places["frames"] = r; var line = Word(At(r, 0, 138, W, 40), "", TextNote, Lead, TextAnchor.MiddleLeft, dark: false); line.enabled = false; string Ms(float ms) => ms.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
            shows.Add(() => line.text = Said("settings.frames") + ":   " + (FrameLog.Last is { } a ? Said("settings.frames.middle", Ms(a.middle)) + "   " + Said("settings.frames.slow", Ms(a.slow)) : Said("settings.frames.none"))); OnTap(Flat(At(r, 0, 0, 600, Row), Clear), () => line.enabled = !line.enabled);
        }
        static int[] Each(int n) { var all_ = new int[n]; for (int i = 0; i < n; i++) all_[i] = i; return all_; }
    }
}
