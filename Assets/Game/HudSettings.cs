using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The page Settings, out of the pause menu: the frame rate and what the fight shows.</summary>
public partial class Hud
{
    RectTransform settings; string settingsBuilt; Slab settingsBack; Action settingsShow;

    void Settings()
    {
        var offer = Frames.Offered(); string key = ((RectTransform)pages).rect.width + " " + string.Join(" ", offer);
        if (settings && settingsBuilt == key) { settingsShow(); return; }
        Forget("settings", ref settings); settingsBuilt = key; foreach (int old in new[] { 90, 120 }) places.Remove("fps" + old);
        var all = Hall("Settings", out settings); var back = Header(all, "setback", "Settings", () => Open(hub)); settingsBack = back.GetComponent<Slab>(); var way = back.GetComponentInChildren<Tap>(); Reach(way, 26, 28, 170, Finger); places["setbackarea"] = (RectTransform)way.transform;
        all = Middle(all); var shows = new List<Action>(); settingsShow = () => { foreach (var s in shows) s(); };
        // The frame rate: one tile for each rate this screen can do.
        const float step = 248, high = Finger, first = 60, under = 62;
        Part(first, "Frame rate"); const float W = 442, Gap = 24; float x = 960 - (offer.Count * (W + Gap) - Gap) / 2;
        foreach (int rate in offer)
        {
            var r = At(all, x, first + under, W, high); x += W + Gap; places["fps" + rate] = r; var plate = Tile(r, W, high);
            var number = Word(At(r, 0, 0, 150, high), rate.ToString(), 64, Ink, TextAnchor.MiddleCenter, true, false);
            var line = Word(At(r, 156, 0, W - 176, high), rate == 30 ? "Saves the most battery" : rate == 60 ? "Smooth, normal battery use" : rate == 90 ? "Smoother, more battery use" : "Smoothest, most battery use", 28, Lead, TextAnchor.MiddleLeft, false, false, true);
            shows.Add(() => { bool on = rate == Frames.Chosen; plate.color = on ? Fire : Color.white; number.color = on ? Color.white : Ink; line.color = on ? Color.white : Lead; });
            OnTap(Flat(At(r, 0, 0, W, high), Clear), () => { Saved.Rate = rate; settingsShow(); });
        }
        float y = first + step; Part(y, "In the fight"); y += under; const float Third = (1840 - 2 * Gap) / 3, SoundWide = 340, ShakeWide = 376, Rails = (1840 - 4 * Gap - SoundWide - ShakeWide) / 3;          // the row of the sound: a switch, three volumes, a switch
        Switch(0, y, "Damage numbers", "numbers", () => Texts.Numbers, on => Texts.Numbers = on); Switch(1, y, "Status words", "words", () => Texts.Words, on => Texts.Words = on); Switch(2, y, "Screen shake", "shake", () => FollowCam.Shaking, on => FollowCam.Shaking = on);
        if (Sound.Ready) { y += step - under; Part(y, Said("set.sound.head")); y += under; Switch(0, y, Said("set.sound"), "sound", () => Sound.On, on => Sound.On = on, SoundWide); Loud(0, y, Said("set.volume"), "volume", () => Sound.Volume, v => Sound.Volume = v); Loud(1, y, Said("set.surround"), "surround", () => Surroundings.Volume, v => Surroundings.Volume = v); Loud(2, y, Said("set.music"), "music", () => Music.Volume, v => Music.Volume = v); } else y += high + Gap;          // without sound the vibration is one more line of the fight
        Switch(0, y, Said("set.vibration"), "vibration", () => Sound.Vibration, on => { Sound.Vibration = on; if (on) Sound.Shiver(40, 160); }, Sound.Ready ? ShakeWide : Third, Sound.Ready ? 1840 - ShakeWide : 0); y += step - under;
        Part(y, "Screen"); y += under; Switch(0, y, "Keep screen on", "keepon", () => Saved.KeepOn, on => Saved.KeepOn = on); Smooth();
        settingsShow();

        // How the last fight ran on this phone: two figures to read, nothing to touch.
        void Smooth()
        {
            float w = 2 * Third + Gap; var r = At(all, 40 + Third + Gap, y, w, high); places["frames"] = r; Tile(r, w, high); Word(At(r, 36, 0, 340, high), Said("settings.frames"), 30, Ink, dark: false);
            var middle = Word(At(r, 390, 0, 390, high), "", 32, Ink, TextAnchor.MiddleLeft, true, false); var slow = Word(At(r, 790, 0, w - 820, high), "", 32, Ink, TextAnchor.MiddleLeft, true, false);
            string Ms(float ms) => ms.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
            shows.Add(() => { var last = FrameLog.Last; middle.text = last is { } a ? Said("settings.frames.middle", Ms(a.middle)) : Said("settings.frames.none"); slow.text = last is { } b ? Said("settings.frames.slow", Ms(b.slow)) : ""; });
        }
        // How loud: a rail for the finger, the name above it. Without sound it is grey and does nothing.
        void Loud(int i, float y, string text, string place, Func<float> get, Action<float> set)
        {
            var r = At(all, 40 + SoundWide + Gap + i * (Rails + Gap), y, Rails, high); places[place] = r; Tile(r, Rails, high); var name = Word(At(r, 36, 4, Rails - 72, high * .55f), text, 30, Ink, dark: false);
            const float from = 48, long_ = Rails - 2 * from; float mid = high * .72f; var rail = At(r, from, mid - 6, long_, 12); Flat(rail, Hair).Round(6); var full = Flat(At(r, from, mid - 6, long_, 12), Fire).Round(6); var dot = Flat(At(r, from, mid - 18, 36, 36), Fire).Capsule(18);
            shows.Add(() => { bool on = Sound.On; float v = get(); full.color = dot.color = on ? Fire : Lead; name.color = on ? Ink : Lead; full.rectTransform.sizeDelta = new Vector2(Mathf.Max(12, long_ * v), 12); dot.rectTransform.anchoredPosition = new Vector2(from + long_ * v - 18, -(mid - 18)); });
            var finger = Flat(At(r, 0, 0, Rails, high), Clear); finger.raycastTarget = true; var push = finger.gameObject.AddComponent<Rail>(); push.on = rail; push.act = v => { if (!Sound.On) return; set(Mathf.Round(v * 20) / 20); settingsShow(); };
        }
        void Part(float y, string text) { Word(At(all, 40, y, 500, 44), text, 30, Ink, thick: true, dark: false); Flat(At(all, 40, y + 54, 1840, 1.5f), Hair); Flat(At(all, 40, y + 52, 56, 5), Fire); }
        Slab Tile(RectTransform r, float w, float h) { Flat(At(r, 0, 6, w, h), new Color(.1f, .1f, .18f, .22f)).Round(14).Soft(20); var plate = Flat(At(r, 0, 0, w, h), Color.white).Round(14); Flat(At(r, 0, 0, w, h), Hair).Round(14).Line(1.5f); return plate; }
        void Switch(int i, float y, string text, string name, Func<bool> get, Action<bool> set, float w = Third, float from = 0)
        {
            var r = At(all, 40 + from + i * (w + Gap), y, w, high); places[name] = r; Tile(r, w, high); Word(At(r, 36, 0, w - 250, high), text, 30, Ink, dark: false);
            var rail = Flat(At(r, w - 120, high / 2 - 20, 84, 40), Lead).Capsule(20); var dot = Flat(At(r, w - 115, high / 2 - 15, 30, 30), Color.white).Capsule(15); var word = Word(At(r, w - 212, 0, 74, high), "", 27, Lead, TextAnchor.MiddleRight, dark: false);
            shows.Add(() => { bool on = get(); rail.color = on ? Fire : Hair; dot.rectTransform.anchoredPosition = new Vector2(on ? w - 69 : w - 115, -(high / 2 - 15)); word.text = on ? "On" : "Off"; });
            OnTap(Flat(At(r, 0, 0, w, high), Clear), () => { set(!get()); settingsShow(); });
        }
    }
}
