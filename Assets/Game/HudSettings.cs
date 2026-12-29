using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The page Settings, out of the pause menu: the graphics, the frame rate, what the fight shows and the sound.</summary>
public partial class Hud
{
    RectTransform settings; string settingsBuilt; RectTransform settingsBack; Action settingsShow;

    /// <summary>The row of the graphics levels is shown. Off until the levels of the VFX lead (claude/vfx-graphics) are in the game: without them a choice would do nothing.</summary>
    public static readonly bool Levels = false;

    void Settings()
    {
        var offer = Frames.Offered(); string key = ((RectTransform)pages).rect.width + " " + string.Join(" ", offer);
        if (settings && settingsBuilt == key) { settingsShow(); return; }
        Forget("settings", ref settings); settingsBuilt = key; foreach (int old in new[] { 90, 120 }) places.Remove("fps" + old);
        var all = Hall("Settings", out settings); settingsBack = Header(all, "setback", "Settings", () => Open(hub));
        all = Middle(all); var shows = new List<Action>(); settingsShow = () => { foreach (var s in shows) s(); };
        const float step = 248, high = Finger, first = 60, under = 62, Gap = 24; float span = Broad - 80, W = (span - 3 * Gap) / 4, y = first;
        // The graphics: one tile for each level, the richest on the right; a line of its own marks the one that suits this device.
        if (Levels) Part(y, Said("set.graphics"));
        for (int i = 0; Levels && i < Quality.Count; i++) { int level = i; Choice("graphics" + i, 40 + i * (W + Gap), Said("set.graphics." + i), 36, 190, () => Said(level == Quality.Suits ? "set.graphics.suits" : "set.graphics.line." + level), () => level == Quality.Level, () => Quality.Level = level); }
        // The frame rate: one tile for each rate this screen can do.
        if (Levels) y += step; Part(y, "Frame rate"); Smooth(); float x = 40;
        foreach (int one in offer) { int rate = one; Choice("fps" + rate, x, rate.ToString(), 64, 150, () => rate == 30 ? "Saves the most battery" : rate == 60 ? "Smooth, normal battery use" : rate == 90 ? "Smoother, more battery use" : "Smoothest, most battery use", () => rate == Frames.Chosen, () => Saved.Rate = rate); x += W + Gap; }
        y += step; Part(y, "In the fight"); y += under; const float SoundWide = 340, ShakeWide = 376; float Rails = (span - 4 * Gap - SoundWide - ShakeWide) / 3;          // the row of the sound: a switch, three volumes, a switch
        Switch(0, y, "Damage numbers", "numbers", () => Texts.Numbers, on => Texts.Numbers = on, W); Switch(1, y, "Status words", "words", () => Texts.Words, on => Texts.Words = on, W); Switch(2, y, "Screen shake", "shake", () => FollowCam.Shaking, on => FollowCam.Shaking = on, W); Switch(3, y, "Keep screen on", "keepon", () => Saved.KeepOn, on => Saved.KeepOn = on, W);
        if (Sound.Ready) { y += step - under; Part(y, Said("set.sound.head")); y += under; Switch(0, y, Said("set.sound"), "sound", () => Sound.On, on => Sound.On = on, SoundWide); Loud(0, y, Said("set.volume"), "volume", () => Sound.Volume, v => Sound.Volume = v); Loud(1, y, Said("set.surround"), "surround", () => Surroundings.Volume, v => Surroundings.Volume = v); Loud(2, y, Said("set.music"), "music", () => Music.Volume, v => Music.Volume = v); } else y += high + Gap;          // without sound the vibration is one more line of the fight
        Switch(0, y, Said("set.vibration"), "vibration", () => Sound.Vibration, on => { Sound.Vibration = on; if (on) Sound.Shiver(40, 160); }, Sound.Ready ? ShakeWide : W, Sound.Ready ? span - ShakeWide : 0);
        settingsShow();

        // One of several to choose from: a large word, a line on what it means, and orange while it is the chosen one.
        void Choice(string place, float x, string text, int size, float wide, Func<string> means, Func<bool> chosen, Action act)
        {
            var r = At(all, x, y + under, W, high); places[place] = r; var plate = Tile(r, W, high);
            var name = Word(At(r, 8, 0, wide - 8, high), text, size, Ink, TextAnchor.MiddleCenter, true, false); var line = Word(At(r, wide + 6, 0, W - wide - 26, high), means(), 28, Lead, TextAnchor.MiddleLeft, false, false, true);
            shows.Add(() => { bool on = chosen(); plate.color = on ? Fire : Color.white; name.color = on ? Color.white : Ink; line.color = on ? Color.white : Lead; });
            OnTap(Flat(At(r, 0, 0, W, high), Clear), () => { act(); settingsShow(); });
        }
        // How the last fight ran on this device: figures to read beside the heading, nothing to touch.
        void Smooth()
        {
            var r = At(all, span + 40 - 1040, y, 1040, 44); places["frames"] = r; var line = Word(r, "", 28, Lead, TextAnchor.MiddleRight, dark: false);
            string Ms(float ms) => ms.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
            shows.Add(() => line.text = Said("settings.frames") + ":   " + (FrameLog.Last is { } a ? Said("settings.frames.middle", Ms(a.middle)) + "   " + Said("settings.frames.slow", Ms(a.slow)) : Said("settings.frames.none")));
        }
        // How loud: a rail for the finger, the name above it. Without sound it is grey and does nothing.
        void Loud(int i, float y, string text, string place, Func<float> get, Action<float> set)
        {
            var r = At(all, 40 + SoundWide + Gap + i * (Rails + Gap), y, Rails, high); places[place] = r; Tile(r, Rails, high); var name = Word(At(r, 36, 4, Rails - 72, high * .55f), text, 30, Ink, dark: false);
            const float from = 48; float long_ = Rails - 2 * from, mid = high * .72f; var rail = At(r, from, mid - 6, long_, 12); Flat(rail, Hair).Round(6); var full = Flat(At(r, from, mid - 6, long_, 12), Fire).Round(6); var dot = Flat(At(r, from, mid - 18, 36, 36), Fire).Capsule(18);
            shows.Add(() => { bool on = Sound.On; float v = get(); full.color = dot.color = on ? Fire : Lead; name.color = on ? Ink : Lead; full.rectTransform.sizeDelta = new Vector2(Mathf.Max(12, long_ * v), 12); dot.rectTransform.anchoredPosition = new Vector2(from + long_ * v - 18, -(mid - 18)); });
            var finger = Flat(At(r, 0, 0, Rails, high), Clear); finger.raycastTarget = true; var push = finger.gameObject.AddComponent<Rail>(); push.on = rail; push.act = v => { if (!Sound.On) return; set(Mathf.Round(v * 20) / 20); settingsShow(); };
        }
        void Part(float y, string text) { Word(At(all, 40, y, 500, 44), text, 30, Ink, thick: true, dark: false); Flat(At(all, 40, y + 54, span, 1.5f), Hair); Flat(At(all, 40, y + 52, 56, 5), Fire); }
        Slab Tile(RectTransform r, float w, float h) { Flat(At(r, 0, 6, w, h), new Color(.1f, .1f, .18f, .22f)).Round(28).Soft(20); var plate = Flat(At(r, 0, 0, w, h), Color.white).Round(28); return plate; }
        void Switch(int i, float y, string text, string name, Func<bool> get, Action<bool> set, float w, float from = 0)
        {
            var r = At(all, 40 + from + i * (w + Gap), y, w, high); places[name] = r; Tile(r, w, high); Word(At(r, 28, 0, w - 240, high), text, 30, Ink, dark: false, wrap: true);
            var rail = Flat(At(r, w - 120, high / 2 - 20, 84, 40), Lead).Capsule(20); var dot = Flat(At(r, w - 115, high / 2 - 15, 30, 30), Color.white).Capsule(15); var word = Word(At(r, w - 212, 0, 74, high), "", 27, Lead, TextAnchor.MiddleRight, dark: false);
            shows.Add(() => { bool on = get(); rail.color = on ? Fire : Hair; dot.rectTransform.anchoredPosition = new Vector2(on ? w - 69 : w - 115, -(high / 2 - 15)); word.text = on ? "On" : "Off"; });
            OnTap(Flat(At(r, 0, 0, w, high), Clear), () => { set(!get()); settingsShow(); });
        }
    }
}
