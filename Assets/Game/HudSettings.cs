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
        var all = Hall("Settings", out settings); var back = Header(all, "setback", "Settings", () => Open(hub)); settingsBack = back.GetComponent<Slab>(); var way = back.GetComponentInChildren<Tap>(); Reach(way, 26, 28, 170, 144); places["setbackarea"] = (RectTransform)way.transform;
        var shows = new List<Action>(); settingsShow = () => { foreach (var s in shows) s(); };
        // The frame rate: one tile for each rate this screen can do.
        Part(130, "Frame rate"); const float W = 442, Gap = 24; float x = 960 - (offer.Count * (W + Gap) - Gap) / 2;
        foreach (int rate in offer)
        {
            var r = At(all, x, 200, W, 260); x += W + Gap; places["fps" + rate] = r; var plate = Tile(r, W, 260);
            var number = Word(At(r, 0, 36, W, 100), rate.ToString(), 84, Ink, TextAnchor.MiddleCenter, true, false);
            var line = Word(At(r, 12, 160, W - 24, 60), rate == 30 ? "Saves the most battery" : rate == 60 ? "Smooth, normal battery use" : rate == 90 ? "Smoother, more battery use" : "Smoothest, most battery use", 28, Lead, TextAnchor.MiddleCenter, false, false);
            shows.Add(() => { bool on = rate == Frames.Chosen; plate.color = on ? Fire : Color.white; number.color = on ? Color.white : Ink; line.color = on ? Color.white : Lead; });
            OnTap(Flat(At(r, 0, 0, W, 260), Clear), () => { Saved.Rate = rate; settingsShow(); });
        }
        Part(520, "In the fight"); const float Third = (1840 - 2 * Gap) / 3;
        Switch(0, 590, "Damage numbers", "numbers", () => Texts.Numbers, on => Texts.Numbers = on); Switch(1, 590, "Status words", "words", () => Texts.Words, on => Texts.Words = on); Switch(2, 590, "Screen shake", "shake", () => FollowCam.Shaking, on => FollowCam.Shaking = on);
        Part(780, "Screen"); Switch(0, 850, "Keep screen on", "keepon", () => Saved.KeepOn, on => Saved.KeepOn = on); Smooth();
        settingsShow();

        // How the last fight ran on this phone: two figures to read, nothing to touch.
        void Smooth()
        {
            float w = 2 * Third + Gap; var r = At(all, 40 + Third + Gap, 850, w, 150); places["frames"] = r; Tile(r, w, 150); Word(At(r, 36, 0, 340, 150), Said("settings.frames"), 30, Ink, dark: false);
            var middle = Word(At(r, 390, 0, 390, 150), "", 32, Ink, TextAnchor.MiddleLeft, true, false); var slow = Word(At(r, 790, 0, w - 820, 150), "", 32, Ink, TextAnchor.MiddleLeft, true, false);
            string Ms(float ms) => ms.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
            shows.Add(() => { var last = FrameLog.Last; middle.text = last is { } a ? Said("settings.frames.middle", Ms(a.middle)) : Said("settings.frames.none"); slow.text = last is { } b ? Said("settings.frames.slow", Ms(b.slow)) : ""; });
        }
        void Part(float y, string text) { Word(At(all, 40, y, 500, 44), text, 30, Ink, thick: true, dark: false); Flat(At(all, 40, y + 54, 1840, 1.5f), Hair); Flat(At(all, 40, y + 52, 56, 5), Fire); }
        Slab Tile(RectTransform r, float w, float h) { Flat(At(r, 0, 6, w, h), new Color(.1f, .1f, .18f, .22f)).Round(14).Soft(20); var plate = Flat(At(r, 0, 0, w, h), Color.white).Round(14); Flat(At(r, 0, 0, w, h), Hair).Round(14).Line(1.5f); return plate; }
        void Switch(int i, float y, string text, string name, Func<bool> get, Action<bool> set)
        {
            var r = At(all, 40 + i * (Third + Gap), y, Third, 150); places[name] = r; Tile(r, Third, 150); Word(At(r, 36, 0, 300, 150), text, 30, Ink, dark: false);
            var rail = Flat(At(r, Third - 120, 55, 84, 40), Lead).Capsule(20); var dot = Flat(At(r, Third - 115, 60, 30, 30), Color.white).Capsule(15); var word = Word(At(r, Third - 212, 0, 74, 150), "", 27, Lead, TextAnchor.MiddleRight, dark: false);
            shows.Add(() => { bool on = get(); rail.color = on ? Fire : Hair; dot.rectTransform.anchoredPosition = new Vector2(on ? Third - 69 : Third - 115, -60); word.text = on ? "On" : "Off"; });
            OnTap(Flat(At(r, 0, 0, Third, 150), Clear), () => { set(!get()); settingsShow(); });
        }
    }
}
