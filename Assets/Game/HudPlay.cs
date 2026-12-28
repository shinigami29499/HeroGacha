using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The screen of the playground (Playground.cs has the mode and the list of the buttons): the fight stays in sight, the hero is chosen at the top, everything to try stands in a panel at the right.
/// The owner's drawing of 28 December 2026: the skills stay in sight above four tabs; a skill that is tapped runs once and opens a row under it; nothing is pushed up or down.</summary>
public partial class Hud
{
    const float PanelW = 600, PanelH = 1032, Inner = 528, FootLine = 791;
    RectTransform play; readonly List<Lamp> lamps = new();
    /// <summary>A button that follows the game: orange while it is chosen, flat and grey while it cannot be used (every action waits until the one before is over). live: 1 usable, 0 not, and the way between.</summary>
    class Lamp { public Slab plate, shade, picture; public Text word; public CanvasGroup fade; public Func<bool> on, can; public Func<string> says; public float live = 1; }
    // What is shown of the panel. It stays as it is when the scene starts again.
    static Playground.Group playTab = Playground.Group.Actions; static string playSkill, playDefense;
    RectTransform playSide, playBody; readonly Dictionary<string, Slab> playFrames = new(); List<Playground.Act> playAll; int playFixed;          // playFixed: the lamps that are not part of the tabs

    /// <summary>Into the playground with this hero, or to another one. The scene is loaded anew; the page comes back by itself (Update).</summary>
    static void Try(Job job) { Fx.Paused = false; Playground.Enter(job); }
    static void Quit() { Fx.Paused = false; Playground.Leave(); }

    void Yard()
    {
        Forget("play", ref play); lamps.Clear(); playFrames.Clear(); playBody = null; foreach (var gone in new List<string>(places.Keys)) if (gone.StartsWith("act:") || gone.StartsWith("tab:")) places.Remove(gone); play = Whole(pages, "Playground"); var tried = Playground.Who; var k = Kit.Of(tried);
        // She still follows the stick: it moves from the hidden fight onto the glass of the pages, under the panel. Leaving loads the scene anew.
        if (fight && fight.Find("Stick") is { } stick) { stick.SetParent(pages, false); stick.SetAsFirstSibling(); }
        // Upper left: the way back and who is tried.
        var head = Box(play, Corner, 0, 0, 1000, 130, Corner); var back = At(head, 40, 28, 118, 64); places["playback"] = back; Flat(back, Ink).Cut(12); Sign(At(back, 40, 13, 38, 38), "back", White); OnTap(Flat(At(back, -40, -28, 184, 144), Clear), Quit);
        Word(At(head, 184, 28, 280, 64), "Playground", 40, White, thick: true); float x = 470;
        foreach (var job in Everybody())
        {
            var f = At(head, x, 16, 92, 92); x += 104; places["play" + job] = f; bool mine = job == tried; Flat(f, mine ? Fire : Color.white).Cut(10);
            Draw(At(f, 5, 5, 82, 82), Portrait(Kit.Of(job), 0, 1, .8f), mine ? Color.white : new Color(.7f, .7f, .72f)).Round(8); var j = job; OnTap(Flat(At(f, -6, -16, 104, 144), Clear), () => { if (j != Playground.Who) Try(j); });
        }
        // The panel at the right.
        var side = Box(play, new Vector2(1, .5f), -40, 0, PanelW, PanelH, new Vector2(1, .5f)); side.localScale = Vector3.one * Mathf.Min(1, ((RectTransform)pages).rect.height / 1080); playSide = side; places["playpanel"] = side;
        var sheet = Flat(At(side, 0, 0, PanelW, PanelH), A(Paper, .96f)).Round(14); sheet.raycastTarget = true;          // a finger on the panel moves neither the hero nor the camera
        Flat(At(side, 12, 12, PanelW - 24, 70), Ink).Round(10); Word(At(side, 36, 12, Inner, 70), k.hero + "  ·  " + k.Name, 32, Color.white, thick: true, dark: false);
        playAll = Playground.Actions(tried);
        // The skills, always in sight.
        var skills = playAll.FindAll(a => a.group == Playground.Group.Skills && !a.inside);
        for (int i = 0; i < skills.Count && i < 4; i++)
        {
            var a = skills[i]; float left = 48 + i * 134.3f; var r = At(side, left, 96, 100, 100); places["act:" + a.name] = r;
            playFrames[a.name] = Flat(At(r, -6, -6, 112, 112), Fire).Cut(16); Flat(At(r, 0, 0, 100, 100), Color.white).Round(12);
            var s = k.skills[a.skill]; var picture = Draw(At(r, 4, 4, 92, 92), null, new Rect(0, 0, 1, 1), Color.white).Round(10); Late("play", picture, k, "skill" + a.skill, () => OldSkill(s, 1));
            Word(At(r, -17, 105, 134, 28), a.name, (int)Mathf.Min(20, 20 * 132 / Wide(a.name, 20)), Ink, TextAnchor.MiddleCenter, true, false);
            OnTap(Flat(At(r, -17, -13, 134, 153), Clear), () => { a.run?.Invoke(); playSkill = a.name; Body(); }); Follow(r, null, null, a.can, picture: picture);
        }
        // The dummies and the keys, below the tabs.
        Flat(At(side, 24, FootLine, PanelW - 48, 2), Hair); Word(At(side, 36, 808, 200, 24), "Dummies", 22, Lead, thick: true, dark: false);
        float at = 36;
        foreach (var a in playAll.FindAll(a => a.group == Playground.Group.Dummies))
        {
            bool number = a.label != null; float w = number ? 67 : 144; if (!number && at < 268) at = 268;
            Key(side, at, 841, w, 61, a.Label, "act:" + a.name, a.run, a.on, a.can, reach: new Vector4(3.5f, 48, 3.5f, 10)); at += w + (number ? 7 : 8);
        }
        Flat(At(side, 24, 925, PanelW - 48, 2), Hair);
        var foot = new Vector4(6, 33, 6, 41);
        static string Pace() => Playground.Speed > .9f ? "Speed 1x" : Playground.Speed > .4f ? "Speed 1/2" : "Speed 1/4";
        Key(side, 36, 945, 168, 70, Pace(), "playslow", () => Playground.Speed = Playground.Speed > .9f ? .5f : Playground.Speed > .4f ? .25f : 1, () => Playground.Speed < .9f, null, says: Pace, reach: foot);
        Key(side, 216, 945, 168, 70, "By herself", "playalone", () => Playground.Alone = !Playground.Alone, () => Playground.Alone, null, reach: foot);
        Key(side, 396, 945, 168, 70, "Reset", "playreset", () => { Fx.Paused = false; Playground.Reset(); }, null, null, true, reach: foot);
        playFixed = lamps.Count; Body();
    }

    /// <summary>What stands between the skills and the dummies: the row of the tapped skill, the four tabs and what the chosen one holds.</summary>
    void Body()
    {
        if (playBody) { playBody.gameObject.SetActive(false); Destroy(playBody.gameObject); }
        lamps.RemoveRange(playFixed, lamps.Count - playFixed);
        foreach (var a in playAll) if (a.group != Playground.Group.Dummies && !(a.group == Playground.Group.Skills && !a.inside)) places.Remove("act:" + a.name);
        var body = playBody = At(playSide, 0, 0, PanelW, FootLine); places["playbody"] = body; float y = 237;
        var skill = playAll.Find(a => a.group == Playground.Group.Skills && !a.inside && a.name == playSkill);
        foreach (var f in playFrames) f.Value.enabled = skill != null && f.Key == skill.name;
        if (skill?.more != null)
        {
            int at = playAll.FindAll(a => a.group == Playground.Group.Skills && !a.inside).IndexOf(skill);
            Open(body, 239, 66, 98 + at * 134.3f); Row(body, skill.more, 246, 52, skill.more.Count, 58, 9, 18); y = 317;
        }
        // The tabs, with their signs.
        var tabs = new[] { (Playground.Group.Actions, "fist"), (Playground.Group.Defense, "guard"), (Playground.Group.Movement, ""), (Playground.Group.Poses, "heroes") };
        for (int i = 0; i < tabs.Length; i++)
        {
            var (group, sign) = tabs[i]; bool on = group == playTab; var r = At(body, 36 + i * 134, y, 126, 67); places["tab:" + group] = r; Color ink = on ? Color.white : Ink;
            Flat(r, on ? Ink : Color.white).Cut(12); if (!on) Flat(At(r, 0, 0, 126, 67), Hair).Cut(12).Line(1.5f); else Flat(At(r, 15, 61, 96, 4), Fire);
            if (sign != "") Sign(At(r, 49, 7, 28, 28), sign, ink); else Boot(At(r, 47, 8, 32, 26), ink);
            Word(At(r, 0, 36, 126, 26), group.ToString(), 21, ink, TextAnchor.MiddleCenter, true, false); var g = group; OnTap(Flat(At(r, -4, 0, 134, 80), Clear), () => { playTab = g; Body(); });
        }
        y += 80; var these = playAll.FindAll(a => a.group == playTab && !a.inside);
        switch (playTab)
        {
            case Playground.Group.Actions:
                for (int first = 0; first < these.Count;)
                {
                    var under = these.FindAll(a => a.head == these[first].head); Head(body, y - 1, under[0].head); Row(body, under, y + 48, 57, under.Count, 0, 29, 30); first += under.Count; y += 116;
                }
                break;
            case Playground.Group.Defense:
                var open = these.Find(a => a.name == playDefense && a.more != null);
                for (int i = 0; i < these.Count; i++)
                {
                    var a = these[i]; float w = (Inner - 11) / 2; var run = a.more == null ? a.run : () => { playDefense = a.name; Body(); };
                    if (a.Built) Key(body, 36 + i * (w + 11), y, w, 69, a.Label, "act:" + a.name, run, () => playDefense == a.name && a.more != null, a.can, reach: new Vector4(5.5f, 0, 5.5f, 24)); else Unbuilt(body, 36 + i * (w + 11), y, w, 69, a);
                }
                if (open != null) { int rows = (open.more.Count + 1) / 2; y += 90; Open(body, y, 8 + rows * 70, 36 + (these.IndexOf(open) + .5f) * (Inner + 11) / 2 - 5.5f); Row(body, open.more, y + 8, 61, 2, 70, 5, 4); }
                break;
            case Playground.Group.Movement: Row(body, these, y, 69, 1, 82, 0, 13); break;
            case Playground.Group.Poses: Row(body, these, y, 49, 3, 55, 0, 6); break;
        }
        Lamps();
    }

    /// <summary>A white field under a button that has been tapped, with its point at x.</summary>
    void Open(Transform on, float y, float h, float x)
    {
        Flat(At(on, 25, y, 551, h), Color.white).Cut(14); var tip = Box(on, Corner, x, -y, 18, 18); tip.localRotation = Quaternion.Euler(0, 0, 45); Flat(tip, Color.white);
    }
    /// <summary>Buttons in rows of so many, over the whole width. up, down: how far the area of a touch reaches into the free room above and below.</summary>
    void Row(Transform on, List<Playground.Act> these, float y, float h, int across, float step, float up, float down)
    {
        float w = (Inner - (across - 1) * 11) / across;
        for (int i = 0; i < these.Count; i++)
        {
            var a = these[i]; float left = 36 + i % across * (w + 11), top = y + i / across * step;
            if (a.Built) Key(on, left, top, w, h, a.Label, "act:" + a.name, a.run, a.on, a.can, reach: new Vector4(5.5f, up, 5.5f, down)); else Unbuilt(on, left, top, w, h, a);
        }
    }
    void Head(Transform on, float y, string text) { Word(At(on, 36, y, Inner, 34), text, 25, Ink, thick: true, dark: false); Flat(At(on, 36, y + 38, Inner, 2), Hair); Flat(At(on, 36, y + 36, 40, 6), Fire); }
    /// <summary>A move that is still to be made: grey, and it says so.</summary>
    void Unbuilt(Transform on, float x, float y, float w, float h, Playground.Act a)
    {
        var r = At(on, x, y, w, h); places["act:" + a.name] = r; Flat(r, Plate).Capsule(h / 2); Flat(At(r, 0, 0, w, h), Hair).Capsule(h / 2).Line(1.5f);
        float top = h / 2 - 22; Word(At(r, 0, top, w, 28), a.Label, (int)Mathf.Min(23, 23 * (w - 20) / Wide(a.Label, 23)), Lead, TextAnchor.MiddleCenter, true, false); Word(At(r, 0, top + 27, w, 18), "not built yet", 15, Lead, TextAnchor.MiddleCenter, dark: false);
    }
    /// <summary>The sign of the movement tab: a boot and the air behind it.</summary>
    void Boot(RectTransform r, Color c)
    {
        Flat(At(r, 14, 3, 8, 16), c).Round(2); Flat(At(r, 14, 16, 15, 7), c).Round(2); for (int i = 0; i < 3; i++) Flat(At(r, i == 1 ? 3 : 5, 6 + i * 6, i == 1 ? 8 : 6, 2), c);
    }

    /// <summary>A round button of the panel. on: whether it shows as chosen now; can: whether it works now; says: a word that changes; reach: how far the area of a touch goes past the drawn button (left, up, right, down), only into free gaps.</summary>
    void Key(Transform to, float x, float y, float w, float h, string text, string name, Action act, Func<bool> on, Func<bool> can, bool main = false, Func<string> says = null, Vector4 reach = default)
    {
        var r = At(to, x, y, w, h); places[name] = r; var shade = Flat(At(r, 1, 4, w - 2, h), new Color(.1f, .1f, .16f, .24f)).Capsule(h / 2).Soft(10); bool now = main || on != null && on();
        float size = text.Contains('\n') ? 19 : h < 55 ? 25 : 27; float wide = 0; foreach (var row in text.Split('\n')) wide = Mathf.Max(wide, Wide(row, size)); var plate = Flat(At(r, 0, 0, w, h), now ? Fire : Color.white).Capsule(h / 2); var word = Word(At(r, 0, 0, w, h), text, (int)Mathf.Min(size, size * (w - 16) / wide), now ? Color.white : Ink, TextAnchor.MiddleCenter, true, false);
        Flat(At(r, 0, 0, w, h), A(Hair, .7f)).Capsule(h / 2).Line(1.5f); OnTap(Flat(At(r, -reach.x, -reach.y, w + reach.x + reach.z, h + reach.y + reach.w), Clear), act); Follow(r, plate, word, can, on, says, shade);
    }
    void Follow(RectTransform r, Slab plate, Text word, Func<bool> can, Func<bool> on = null, Func<string> says = null, Slab shade = null, Slab picture = null)
    {
        if (can != null || on != null || says != null) lamps.Add(new Lamp { plate = plate, shade = shade, picture = picture, word = word, can = can, on = on, says = says, fade = picture ? r.gameObject.AddComponent<CanvasGroup>() : null });
    }

    /// <summary>Only for checks: the buttons and tabs of the panel that are there now. body: it stands between the skills and the dummies.</summary>
    public static List<(string name, bool body)> Played()
    {
        var all = new List<(string, bool)>(); foreach (var p in one.places) if (p.Value && (p.Key.StartsWith("act:") || p.Key.StartsWith("tab:") || p.Key is "playslow" or "playalone" or "playreset")) all.Add((p.Key, one.playBody && p.Value.IsChildOf(one.playBody)));
        return all;
    }

    /// <summary>Every picture: the buttons follow what is so.</summary>
    void Lamps()
    {
        foreach (var l in lamps)
        {
            if (l.says != null) { var s = l.says(); if (l.word.text != s) l.word.text = s; }
            l.live = Mathf.MoveTowards(l.live, l.can == null || l.can() ? 1 : 0, Tick * 6);          // softly: with every action all of them change
            if (l.plate)
            {
                bool on = l.on != null && l.on(); l.plate.color = Color.Lerp(on ? Color.Lerp(Fire, Plate, .55f) : Plate, on ? Fire : Color.white, l.live); l.word.color = Color.Lerp(on ? Ink : Lead, on ? Color.white : Ink, l.live); l.shade.color = new Color(.1f, .1f, .16f, .24f * l.live);
            }
            if (l.picture) { l.picture.Grey(1 - l.live); l.fade.alpha = Mathf.Lerp(.55f, 1, l.live); }
        }
    }
}
