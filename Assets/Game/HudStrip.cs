using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A row of tabs for any number of names: the pages of "The world" and the worlds of Story mode. While all fit, they stand side by side. When they do not, the row is pushed with the finger or the mouse or turned with the wheel, and it ends in a half tab, so it is seen that it goes on (no arrows).</summary>
public partial class Hud
{
    const float StripTab = 64, StripGap = 24;          // how high a tab is drawn; the air between two
    readonly Dictionary<string, ScrollRect> strips = new();

    /// <summary>Text too long for its box is pushed up and down inside it, with a soft edge where it goes on.</summary>
    void Pushed(RectTransform view, RectTransform sheet, float high)
    {
        Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 30); sheet.sizeDelta = new Vector2(sheet.sizeDelta.x, high);
        var push = view.gameObject.AddComponent<ScrollRect>(); push.content = sheet; push.viewport = view; push.horizontal = false; push.scrollSensitivity = 40; push.movementType = ScrollRect.MovementType.Clamped;
    }

    /// <summary>Only for checks: pushes the row until the tab n of this place is seen whole.</summary>
    public static void StripBring(string place, int n)
    {
        if (!one.strips.TryGetValue(place, out var push) || !push || !one.places.TryGetValue(place + n, out var tab) || !tab) return;
        var row = push.content; float wide = push.viewport.rect.width, left = tab.anchoredPosition.x, w = tab.rect.width, at = -row.anchoredPosition.x; if (left >= at && left + w <= at + wide) return;
        push.velocity = Vector2.zero; row.anchoredPosition = new Vector2(-Mathf.Clamp(left - (wide - w) / 2, 0, row.rect.width - wide), row.anchoredPosition.y);
    }

    /// <summary>x, y: the upper left corner of the first tab as it is drawn; the finger hits Finger. place: the tab n is places[place + n]. Returns what shows the chosen tab and brings it into sight.</summary>
    Action<int> Strip(RectTransform on, float x, float y, float wide, IReadOnlyList<string> names, string place, Action<int> pick)
    {
        float was = strips.TryGetValue(place, out var old) && old ? -old.content.anchoredPosition.x : 0; int n = names.Count;
        var view = At(on, x, y - (Finger - StripTab) / 2, wide, Finger); var row = At(view, 0, 0, wide, Finger);
        var signs = new (Slab plate, Slab line, Text name)[n]; var own = new float[n]; float sum = 0;
        for (int i = 0; i < n; i++)
        {
            var t = At(row, 0, (Finger - StripTab) / 2, 0, StripTab); var plate = Flat(t, Color.white).Cut(CornerS); var under = Flat(At(t, 30, 55, 0, 5), Fire); var name = Word(At(t, 0, 0, 0, StripTab), names[i], TextNote, Ink, TextAnchor.MiddleCenter, true, false); signs[i] = (plate, under, name); own[i] = name.preferredWidth; sum += own[i];
        }
        float room = Mathf.Min(120, (wide - (n - 1) * StripGap - sum) / Mathf.Max(1, n));          // round each name; a short row does not stretch over the page
        float W(int i, float air) => Mathf.Max(Finger, own[i] + air);
        float Left(int i, float air) { float at = 0; for (int k = 0; k < i; k++) at += W(k, air) + StripGap; return at; }
        float Centre(int i, float air) => Left(i, air) + W(i, air) / 2;
        bool moves = n > 1 && (room < 24 || Left(n, room) - StripGap > wide + 1);
        if (moves)
        {
            // The air round the names is chosen so that the middle of a tab stands on the right edge.
            room = 64; int cut = 0; while (cut + 1 < n && Centre(cut + 1, room) <= wide) cut++; while (cut > 0 && Centre(cut, room) < wide) room += 1;
        }
        float end = 0;          // how far the row can be pushed; there the left edge cuts a tab in half too
        if (moves) { float over = Left(n, room) - StripGap - wide; int k = 0; while (k + 1 < n && Centre(k, room) < over) k++; end = Mathf.Max(over, Centre(k, room)); }
        ScrollRect push = null;
        if (moves)
        {
            Flat(view, Clear).raycastTarget = true; view.gameObject.AddComponent<RectMask2D>(); row.sizeDelta = new Vector2(wide + end, Finger);
            push = view.gameObject.AddComponent<ScrollRect>(); push.content = row; push.viewport = view; push.vertical = false; push.scrollSensitivity = -40; push.movementType = ScrollRect.MovementType.Clamped;          // below zero: the wheel towards the player goes on to the right
            row.anchoredPosition = new Vector2(-Mathf.Clamp(was, 0, end), 0);
        }
        strips[place] = push;
        for (int i = 0; i < n; i++)
        {
            int me = i; float w = W(i, room); var t = signs[i].plate.rectTransform; t.anchoredPosition = new Vector2(Left(i, room), t.anchoredPosition.y); t.sizeDelta = new Vector2(w, StripTab); signs[i].line.rectTransform.sizeDelta = new Vector2(w - 60, 5); signs[i].name.rectTransform.sizeDelta = new Vector2(w, StripTab);
            var area = At(row, Left(i, room), 0, w, Finger); places[place + i] = area; var tap = Flat(area, Clear); OnTap(tap, () => pick(me)); tap.GetComponent<Tap>().late = push;
        }
        return chosen =>
        {
            for (int i = 0; i < n; i++) { bool lit = i == chosen; signs[i].plate.color = lit ? Ink : Color.white; signs[i].line.enabled = lit; signs[i].name.color = lit ? Color.white : Ink; }
            if (!push || chosen < 0 || chosen >= n) return;
            float at = -row.anchoredPosition.x; if (Left(chosen, room) >= at && Left(chosen, room) + W(chosen, room) <= at + wide) return;          // already in sight: the row does not jump under the finger
            push.velocity = Vector2.zero; row.anchoredPosition = new Vector2(-Mathf.Clamp(chosen == 0 ? 0 : Centre(chosen - 1, room), 0, end), 0);
        };
    }
}
