using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>The screen of the playground (Playground.cs has the mode and the list of the buttons): the fight stays in sight, the hero is chosen at the top, who is tried and the dummies stand at the top, what she does in a panel at the right.
/// The owner's drawing of 28 December 2026: the skills stay in sight above four tabs; a skill that is tapped runs once and opens a row under it.
/// Every button is 144 units each way to the finger (48 dp; main session, 28 December 2026), so what a tab holds is a list that is pushed up and down; the skills, the tabs and the keys below stay.</summary>
public partial class Hud
{
    const float PanelW = 600, PanelH = 1080, Margin = 12, Across = PanelW - 2 * Margin, Finger = 144, SkillsY = 68, FootY = 936, ListEnd = 900, ListPad = 12;          // ListPad: in the list a button is drawn at the top of its place, so that no empty band stands under the tabs
    RectTransform play; readonly List<Lamp> lamps = new();
    /// <summary>A button that follows the game: orange while it is chosen, flat and grey while it cannot be used (every action waits until the one before is over). live: 1 usable, 0 not, and the way between.</summary>
    class Lamp { public Slab plate, shade, picture; public Text word; public CanvasGroup fade; public Func<bool> on, can; public Func<string> says; public float live = 1; }
    // What is shown of the panel. It stays as it is when the scene starts again.
    static Playground.Group playTab = Playground.Group.Actions; static string playSkill, playDefense;
    ScrollRect playList; GameObject playUp, playDown; Playground.Group playListOf;
    RectTransform playSide, playBody; readonly Dictionary<string, Slab> playFrames = new(); List<Playground.Act> playAll; int playFixed;          // playFixed: the lamps that are not part of the tabs

    /// <summary>Into the playground with this hero, or to another one. The scene is loaded anew; the page comes back by itself (Update).</summary>
    static void Try(Job job) { Fx.Paused = false; Playground.Enter(job); }
    static void Quit() { Fx.Paused = false; Playground.Leave(); }

    void Yard()
    {
        Forget("play", ref play); lamps.Clear(); playFrames.Clear(); playBody = null; foreach (var gone in new List<string>(places.Keys)) if (gone.StartsWith("act:") || gone.StartsWith("tab:")) places.Remove(gone); play = Whole(pages, "Playground"); var tried = Playground.Who; var k = Kit.Of(tried);
        // She still follows the stick: it moves from the hidden fight onto the glass of the pages, under the panel. Leaving loads the scene anew.
        if (fight && fight.Find("Stick") is { } stick) { stick.SetParent(pages, false); stick.SetAsFirstSibling(); }
        // The top: the way back, who is tried, and the dummies.
        var head = Box(play, Corner, 0, 0, 1280, Finger, Corner); var back = At(head, 40, 28, 118, 64); places["playback"] = back; Flat(back, Ink).Cut(12); Sign(At(back, 40, 13, 38, 38), "back", White);
        var way = At(back, -40, -28, 184, Finger); places["playbackarea"] = way; OnTap(Flat(way, Clear), Quit); float x = 188;
        foreach (var job in Everybody())
        {
            var cell = At(head, x, 0, Finger, Finger); x += Finger; places["play" + job] = cell; var f = At(cell, 26, 26, 92, 92); bool mine = job == tried; Flat(f, mine ? Fire : Color.white).Cut(10);
            Draw(At(f, 5, 5, 82, 82), Portrait(Kit.Of(job), 0, 1, .8f), mine ? Color.white : new Color(.7f, .7f, .72f)).Round(8); var j = job; OnTap(Flat(At(cell, 0, 0, Finger, Finger), Clear), () => { if (j != Playground.Who) Try(j); });
        }
        playAll = Playground.Actions(tried); x += 16; Word(At(head, x + 8, 6, 200, 28), "Dummies", 22, White, thick: true);
        foreach (var a in playAll.FindAll(a => a.group == Playground.Group.Dummies)) { Key(head, x, 0, Finger, Finger, a.Label, "act:" + a.name, a.run, a.on, a.can, wide: a.label != null ? 92 : 134, high: 70); x += Finger; }
        // The panel at the right.
        var side = Box(play, new Vector2(1, .5f), -40, 0, PanelW, PanelH, new Vector2(1, .5f)); playSide = side; places["playpanel"] = side;          // no scaling: the pages are always 1080 units high, and just after the scene loads their height is not yet set
        var sheet = Flat(At(side, 0, 0, PanelW, PanelH), A(Paper, .96f)).Round(14); sheet.raycastTarget = true;          // a finger on the panel moves neither the hero nor the camera
        Flat(At(side, Margin, 8, Across, 54), Ink).Round(10); Word(At(side, 36, 8, Across - 48, 54), k.hero + "  ·  " + k.Name, 32, Color.white, thick: true, dark: false);
        // The skills, always in sight.
        var skills = playAll.FindAll(a => a.group == Playground.Group.Skills && !a.inside);
        for (int i = 0; i < skills.Count && i < 4; i++)
        {
            var a = skills[i]; var cell = At(side, Margin + i * Finger, SkillsY, Finger, Finger); places["act:" + a.name] = cell; var r = At(cell, 22, 8, 100, 100);
            playFrames[a.name] = Flat(At(r, -6, -6, 112, 112), Fire).Cut(16); Flat(At(r, 0, 0, 100, 100), Color.white).Round(12);
            var s = k.skills[a.skill]; var picture = Draw(At(r, 4, 4, 92, 92), null, new Rect(0, 0, 1, 1), Color.white).Round(10); Late("play", picture, k, "skill" + a.skill, () => OldSkill(s, 1));
            Word(At(r, -17, 105, 134, 28), a.name, (int)Mathf.Min(20, 20 * 132 / Wide(a.name, 20)), Ink, TextAnchor.MiddleCenter, true, false);
            OnTap(Flat(At(cell, 0, 0, Finger, Finger), Clear), () => { a.run?.Invoke(); playSkill = a.name; Body(); }); Follow(r, null, null, a.can, picture: picture);
        }
        // The keys, below the list.
        Flat(At(side, 24, FootY, PanelW - 48, 2), Hair); float third = Across / 3;
        static string Pace() => Playground.Speed > .9f ? "Speed 1x" : Playground.Speed > .4f ? "Speed 1/2" : "Speed 1/4";
        Key(side, Margin, FootY, third, Finger, Pace(), "playslow", () => Playground.Speed = Playground.Speed > .9f ? .5f : Playground.Speed > .4f ? .25f : 1, () => Playground.Speed < .9f, null, says: Pace);
        Key(side, Margin + third, FootY, third, Finger, "By herself", "playalone", () => Playground.Alone = !Playground.Alone, () => Playground.Alone, null);
        Key(side, Margin + 2 * third, FootY, third, Finger, "Reset", "playreset", () => { Fx.Paused = false; Playground.Reset(); }, null, null, true);
        playFixed = lamps.Count; Body();
    }

    /// <summary>What stands between the skills and the keys: the row of the tapped skill, the four tabs and the list of what the chosen one holds.</summary>
    void Body()
    {
        float off = playList && playListOf == playTab ? playList.content.anchoredPosition.y : 0; playListOf = playTab;          // the list keeps its place when a button is pressed
        if (playBody) { playBody.gameObject.SetActive(false); Destroy(playBody.gameObject); }
        lamps.RemoveRange(playFixed, lamps.Count - playFixed);
        foreach (var a in playAll) if (a.group != Playground.Group.Dummies && !(a.group == Playground.Group.Skills && !a.inside)) places.Remove("act:" + a.name);
        var body = playBody = At(playSide, 0, 0, PanelW, FootY); float y = SkillsY + Finger;
        var skill = playAll.Find(a => a.group == Playground.Group.Skills && !a.inside && a.name == playSkill);
        foreach (var f in playFrames) f.Value.enabled = skill != null && f.Key == skill.name;
        if (skill?.more != null)
        {
            int at = playAll.FindAll(a => a.group == Playground.Group.Skills && !a.inside).IndexOf(skill);
            Open(body, Margin, y + 4, Across, Finger - 8, Margin + (at + .5f) * Finger); Row(body, skill.more, Margin, y, skill.more.Count, false); y += Finger;
        }
        // The tabs, with their signs.
        var tabs = new[] { (Playground.Group.Actions, "fist"), (Playground.Group.Defense, "guard"), (Playground.Group.Movement, ""), (Playground.Group.Poses, "heroes") };
        for (int i = 0; i < tabs.Length; i++)
        {
            var (group, sign) = tabs[i]; bool on = group == playTab; var cell = At(body, Margin + i * Finger, y, Finger, Finger); places["tab:" + group] = cell; Color ink = on ? Color.white : Ink;
            var r = At(cell, 5, 22, 134, 100); Flat(r, on ? Ink : Color.white).Cut(12); if (!on) Flat(At(r, 0, 0, 134, 100), Hair).Cut(12).Line(1.5f); else Flat(At(r, 19, 94, 96, 4), Fire);
            if (sign != "") Sign(At(r, 50, 17, 34, 34), sign, ink); else Boot(At(r, 51, 21, 32, 26), ink);
            Word(At(r, 0, 60, 134, 30), group.ToString(), 23, ink, TextAnchor.MiddleCenter, true, false); var g = group; OnTap(Flat(At(cell, 0, 0, Finger, Finger), Clear), () => { playTab = g; Body(); });
        }
        y += Finger;
        // The list, with a sign above and below where there is more.
        float top = y, high = ListEnd - top; var view = At(body, Margin, top, Across, high); Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); places["playbody"] = view;
        var list = At(view, 0, 0, Across, high); playList = view.gameObject.AddComponent<ScrollRect>(); playList.content = list; playList.viewport = view; playList.horizontal = false; playList.scrollSensitivity = 40; playList.movementType = ScrollRect.MovementType.Clamped;
        var these = playAll.FindAll(a => a.group == playTab && !a.inside); float end = 0;
        switch (playTab)
        {
            case Playground.Group.Actions:
                for (int first = 0; first < these.Count;)
                {
                    var under = these.FindAll(a => a.head == these[first].head); Head(list, end, under[0].head); end = Row(list, under, 0, end + 36, under.Count, true); first += under.Count;
                }
                break;
            case Playground.Group.Defense:
                var open = these.Find(a => a.name == playDefense && a.more != null);
                for (int i = 0; i < these.Count; i++)
                {
                    var a = these[i]; float w = Across / 2; var run = a.more == null ? a.run : () => { playDefense = a.name; Body(); };
                    if (a.Built) Key(list, i * w, 0, w, Finger, a.Label, "act:" + a.name, run, () => playDefense == a.name && a.more != null, a.can, late: true); else Unbuilt(list, i * w, 0, w, Finger, a);
                }
                end = Finger;
                if (these.Count == 0) Word(At(list, 8, 30, Across - 16, 40), Kit.Of(Playground.Who).hero + " has no block and no evade.", 25, Lead, TextAnchor.MiddleCenter, dark: false);
                if (open != null) { int rows = (open.more.Count + 1) / 2; Open(list, 0, end - 4, Across, rows * Finger - 32, (these.IndexOf(open) + .5f) * Across / 2); end = Row(list, open.more, 0, end, 2, true); }
                break;
            case Playground.Group.Movement: end = Row(list, these, 0, 0, 1, true); break;
            case Playground.Group.Poses: end = Row(list, these, 0, 0, 3, true); break;
        }
        list.sizeDelta = new Vector2(Across, Mathf.Max(high, end)); list.anchoredPosition = new Vector2(0, Mathf.Clamp(off, 0, list.sizeDelta.y - high));
        playUp = More(body, PanelW / 2 - 50, top - 34, 1); playDown = More(body, PanelW / 2 - 50, ListEnd + 1, -1);
        Lamps();
    }

    /// <summary>A white field under a button that has been tapped, with its point at x.</summary>
    void Open(Transform on, float left, float y, float w, float h, float x)
    {
        Flat(At(on, left, y, w, h), Color.white).Cut(14); var tip = Box(on, Corner, x, -y, 18, 18); tip.localRotation = Quaternion.Euler(0, 0, 45); Flat(tip, Color.white);
    }
    /// <summary>Buttons in rows of so many, over the whole width. late: they stand in the list that is pushed. Returns where the rows end.</summary>
    float Row(Transform on, List<Playground.Act> these, float x, float y, int across, bool late)
    {
        float w = Across / across;
        for (int i = 0; i < these.Count; i++)
        {
            var a = these[i]; float left = x + i % across * w, top = y + i / across * Finger;
            if (a.Built) Key(on, left, top, w, Finger, a.Label, "act:" + a.name, a.run, a.on, a.can, late: late); else Unbuilt(on, left, top, w, Finger, a);
        }
        return y + (these.Count + across - 1) / across * Finger;
    }
    void Head(Transform on, float y, string text) { Word(At(on, 8, y, Across - 16, 34), text, 25, Ink, thick: true, dark: false); Flat(At(on, 8, y + 38, Across - 16, 2), Hair); Flat(At(on, 8, y + 36, 40, 6), Fire); }
    /// <summary>A move that is still to be made: grey, and it says so.</summary>
    void Unbuilt(Transform on, float x, float y, float w, float h, Playground.Act a)
    {
        var cell = At(on, x, y, w, h); places["act:" + a.name] = cell; float wide = w - 12, high = 80; var r = At(cell, 6, ListPad, wide, high); Flat(r, Plate).Capsule(high / 2); Flat(At(r, 0, 0, wide, high), Hair).Capsule(high / 2).Line(1.5f);
        float top = high / 2 - 24; Word(At(r, 0, top, wide, 28), a.Label, (int)Mathf.Min(23, 23 * (wide - 20) / Wide(a.Label, 23)), Lead, TextAnchor.MiddleCenter, true, false); Word(At(r, 0, top + 29, wide, 20), "not built yet", 17, Lead, TextAnchor.MiddleCenter, dark: false);
    }
    /// <summary>The sign of the movement tab: a boot and the air behind it.</summary>
    void Boot(RectTransform r, Color c)
    {
        Flat(At(r, 14, 3, 8, 16), c).Round(2); Flat(At(r, 14, 16, 15, 7), c).Round(2); for (int i = 0; i < 3; i++) Flat(At(r, i == 1 ? 3 : 5, 6 + i * 6, i == 1 ? 8 : 6, 2), c);
    }

    /// <summary>A round button: the place (x, y, w, h) is what the finger hits, the drawn shape, wide x high, lies in its middle (in the list: at its top). on: whether it shows as chosen now; can: whether it works now; says: a word that changes; late: it stands in a list that is pushed.</summary>
    void Key(Transform to, float x, float y, float w, float h, string text, string name, Action act, Func<bool> on, Func<bool> can, bool main = false, Func<string> says = null, bool late = false, float wide = 0, float high = 80)
    {
        var cell = At(to, x, y, w, h); places[name] = cell; if (wide == 0) wide = w - 12; var r = At(cell, (w - wide) / 2, late ? ListPad : (h - high) / 2, wide, high);
        var shade = Flat(At(r, 1, 4, wide - 2, high), new Color(.1f, .1f, .16f, .24f)).Capsule(high / 2).Soft(10); bool now = main || on != null && on();
        float size = text.Contains('\n') ? 21 : 27; float longest = 0; foreach (var row in text.Split('\n')) longest = Mathf.Max(longest, Wide(row, size)); var plate = Flat(At(r, 0, 0, wide, high), now ? Fire : Color.white).Capsule(high / 2); var word = Word(At(r, 0, 0, wide, high), text, (int)Mathf.Min(size, size * (wide - 16) / longest), now ? Color.white : Ink, TextAnchor.MiddleCenter, true, false);
        Flat(At(r, 0, 0, wide, high), A(Hair, .7f)).Capsule(high / 2).Line(1.5f); var tap = Flat(At(cell, 0, 0, w, h), Clear); OnTap(tap, act); tap.GetComponent<Tap>().late = late; Follow(r, plate, word, can, on, says, shade);
    }
    void Follow(RectTransform r, Slab plate, Text word, Func<bool> can, Func<bool> on = null, Func<string> says = null, Slab shade = null, Slab picture = null)
    {
        if (can != null || on != null || says != null) lamps.Add(new Lamp { plate = plate, shade = shade, picture = picture, word = word, can = can, on = on, says = says, fade = picture ? r.gameObject.AddComponent<CanvasGroup>() : null });
    }

    /// <summary>Only for checks: every place of the playground that can be touched now, with what of its area is in sight.</summary>
    public static List<(string name, Rect seen)> PlayTaps() => Taps(one.play);
    /// <summary>Only for checks: pushes the list so that this button of it is in sight; a button outside a list stays.</summary>
    public static void Reveal(string name)
    {
        if (!one.places.TryGetValue(name, out var r) || !r) return; var push = r.GetComponentInParent<ScrollRect>(); if (!push) return;
        float top = 0; for (var t = r; t != push.content; t = (RectTransform)t.parent) top -= t.anchoredPosition.y;
        float view = push.viewport.sizeDelta.y; push.velocity = Vector2.zero; push.content.anchoredPosition = new Vector2(0, Mathf.Clamp(top - (view - r.sizeDelta.y) / 2, 0, push.content.sizeDelta.y - view));
    }

    /// <summary>Every picture: the buttons follow what is so.</summary>
    void Lamps()
    {
        if (playList) { float y = playList.content.anchoredPosition.y; playUp.SetActive(y > 2); playDown.SetActive(y < playList.content.sizeDelta.y - playList.viewport.sizeDelta.y - 2); }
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
