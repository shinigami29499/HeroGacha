using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>The page with the places of the team.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- team positions

    class Card { public Hero who; public RectTransform at; public Slab line; public Vector2 goal; public bool held; }
    class Lane { public Slab plate, line, sign; public Text number, name, who; }
    readonly List<Card> cards = new(); readonly Lane[] lanes = new Lane[Formation.Columns + 1]; Card picked; Text advice, when; RectTransform redo;
    const float LaneW = 380, LaneGap = 24, LaneY = 146, LaneH = 880, CardW = 340, CardH = 140;
    /// <summary>Column 1 is on the right, next to the enemies, as in the fight.</summary>
    static float LaneX(int column) => 500 + (Formation.Columns - column) * (LaneW + LaneGap);

    /// <summary>Three columns seen as in the fight, the enemies on the right. Drag a hero into a column, or touch the hero and then the column.</summary>
    void Positions()
    {
        if (!team)
        {
            var all = Hall("Team", out team);
            Header(all, "teamback", "Team positions", () => Open(cameFrom));
            // What the rule is, and the answer to the last touch.
            Rule(LaneY, "melee", "Melee", "Column 1 or 2"); Rule(LaneY + 118, "range", "Ranged and support", "Column 2 or 3");
            advice = Word(At(all, 76, LaneY + 268, 380, 200), "", 30, Bright, TextAnchor.UpperLeft, wrap: true); when = Word(At(all, 76, LaneY + 590, 380, 170), "", 25, Soft, TextAnchor.LowerLeft, wrap: true); redo = Bar_(all, 70, LaneY + LaneH - 100, 400, 100, "again", "Restart round", true, "redo", Arena.Redo);
            string[] names = { "", "Front", "Middle", "Back" }, whom = { "", "Melee", "Everybody", "Ranged, support" };
            for (int i = 1; i <= Formation.Columns; i++)
            {
                int c = i; var r = At(all, LaneX(c), LaneY, LaneW, LaneH); places["column" + c] = At(r, 0, 0, LaneW, 104); var l = lanes[c] = new Lane(); (l.plate, l.line) = Forged(r, 0, 0, LaneW, LaneH, cut: 16);
                Gem(r, 18, 16, 72, Blue); l.number = Word(At(r, 18, 16, 72, 72), c.ToString(), 34, Bright, TextAnchor.MiddleCenter, true); l.name = Word(At(r, 106, 14, 200, 42), names[c], 32, Bright, thick: true); l.who = Word(At(r, 106, 54, 220, 32), whom[c], 24, Soft); l.sign = Sign(At(r, LaneW - 66, 32, 38, 38), "lock", Soft); Flat(At(r, 24, 103, LaneW - 48, 1.5f), Brass);
                OnTap(Flat(At(r, 0, 0, LaneW, LaneH), Clear), () => { if (picked == null) advice.text = "First touch a hero."; else Send(picked, c); });
            }
            // Where the enemies are.
            var foes = At(all, LaneX(1) + LaneW + LaneGap, LaneY, 138, LaneH); Forged(foes, 0, 0, 138, LaneH, cut: 16); Gem(foes, 19, LaneH / 2 - 100, 100, Ruby); Sign(At(foes, 45, LaneH / 2 - 74, 48, 48), "skull", Color.white); Word(At(foes, 0, LaneH / 2 + 10, 138, 40), "Enemies", 26, Bright, TextAnchor.MiddleCenter);
            for (int i = 0; i < Hero.Team.Count; i++)
            {
                var h = Hero.Team[i]; var r = At(all, 0, 0, CardW, CardH); places["card" + i] = r; var k = new Card { who = h, at = r }; cards.Add(k); var (_, edge) = Forged(r, 0, 0, CardW, CardH); edge.enabled = false;
                Window(At(r, 10, 8, 92, CardH - 16), Portrait(h.Kit, i, 92f / (CardH - 16), .80f), Glass_(h.Kit), 9, 58); Word(At(r, 118, 18, 210, 50), Called(h), 34, Bright, thick: true); Sign(At(r, 118, 78, 34, 34), Names[(int)h.job], Glow); Word(At(r, 162, 74, 170, 42), h.Kit.Name, 26, Soft);
                k.line = Flat(At(r, 0, 0, CardW, CardH), White).Cut(12); var glass = Flat(At(r, 0, 0, CardW, CardH), Clear); OnTap(glass, () => Pick(k)); var grip = glass.gameObject.AddComponent<Grip>(); grip.board = all; grip.moved = at => { k.held = true; k.at.SetAsLastSibling(); k.at.anchoredPosition = at + new Vector2(-CardW / 2, CardH / 2); }; grip.dropped = () => Drop(k);
            }
            void Rule(float y, string sign, string text, string more) { var r = At(all, 70, y, 400, 104); Forged(r, 0, 0, 400, 104); Gem(r, 16, 16, 72, Blue); Sign(At(r, 35, 35, 34, 34), sign, Color.white); Word(At(r, 104, 12, 290, 42), text, 28, Bright, thick: true); Word(At(r, 104, 54, 290, 34), more, 25, Soft); }
        }
        Pick(null); Settle(); Ask(); foreach (var k in cards) { k.held = false; k.at.anchoredPosition = k.goal; }
    }

    /// <summary>This hero is meant. Columns the class may not take turn grey and show a lock.</summary>
    void Pick(Card k)
    {
        picked = k; foreach (var x in cards) { bool on = x == k; x.line.color = on ? Glow : A(Brass, .75f); x.line.line = on ? 5 : 2; x.line.SetVerticesDirty(); }
        for (int c = 1; c <= Formation.Columns; c++)
        {
            bool open = k == null || Formation.Allowed(k.who.job, c), good = open && k != null; var l = lanes[c]; Heat(l.plate, l.line, false); if (good) { l.line.color = Glow; l.line.Foot(new Color(.80f, .47f, .18f)); } l.line.line = good ? 4 : 2; if (!open) { l.plate.color = new Color(.07f, .078f, .10f); l.plate.Foot(new Color(.05f, .056f, .075f)); } l.line.SetVerticesDirty(); l.sign.enabled = !open; l.number.color = l.name.color = open ? Bright : A(Bright, .40f); l.who.color = open ? Soft : A(Soft, .55f);
        }
        advice.text = k == null ? "Drag a hero into a column. Or touch the hero, then the column." : "Now choose a column\nfor " + Title(k) + ".";
    }
    /// <summary>What becomes of the change. In a fight the player chooses: wait for the next round, or begin this one again with the new places.</summary>
    void Ask()
    {
        bool moved = false; foreach (var k in cards) moved |= Formation.Of(k.who.Place, k.who.job) != k.who.Column; moved &= Arena.Fighting; redo.gameObject.SetActive(moved);
        when.text = !Arena.Fighting ? "Your heroes go there at once." : moved ? "The new places count from the next round. To use them now, restart this round: everybody is as at its beginning." : "Changes count from the next round.";
    }
    static string Title(Card k) => Called(k.who);
    /// <summary>The name of a hero, with the number of the place only if the same hero stands in the team more than once.</summary>
    public static string Called(Hero h) { int n = 0; foreach (var x in Hero.Team) if (x.Kit.hero == h.Kit.hero) n++; return n > 1 ? h.Kit.hero + " " + (h.Place + 1) : h.Kit.hero; }

    void Send(Card k, int column)
    {
        bool was = Formation.Of(k.who.Place, k.who.job) == column, done = Formation.Put(k.who.Place, k.who.job, column); Settle(); Ask();
        advice.text = !done ? k.who.Kit.Far ? "Ranged and support heroes never stand in front." : "Melee heroes never stand in the back." : was ? Title(k) + " stays\nin column " + column + "." : Title(k) + " now stands\nin column " + column + ".";
    }

    /// <summary>The finger lets go: the column under the middle of the card counts, else the card goes back.</summary>
    void Drop(Card k)
    {
        if (!k.held) return; k.held = false; float x = k.at.anchoredPosition.x + CardW / 2;
        for (int c = 1; c <= Formation.Columns; c++) if (x >= LaneX(c) - LaneGap / 2 && x < LaneX(c) + LaneW + LaneGap / 2) { Send(k, c); return; }
    }

    /// <summary>Whoever shares a column is spread evenly, in the same order as on the court.</summary>
    void Settle()
    {
        for (int c = 1; c <= Formation.Columns; c++)
        {
            int n = 0, i = 0; foreach (var k in cards) if (Formation.Of(k.who.Place, k.who.job) == c) n++; float room = Mathf.Min(CardH + 40, (LaneH - 124 - CardH) / Mathf.Max(1, n - 1)), mid = LaneY + 104 + (LaneH - 104) / 2;
            foreach (var k in cards) if (Formation.Of(k.who.Place, k.who.job) == c) k.goal = new Vector2(LaneX(c) + (LaneW - CardW) / 2, -(mid + (i++ - (n - 1) / 2f) * room - CardH / 2));
        }
    }
    void Glide(float dt) { foreach (var k in cards) if (!k.held && k.at.anchoredPosition != k.goal) { var p = Vector2.Lerp(k.at.anchoredPosition, k.goal, 1 - Mathf.Exp(-14 * dt)); k.at.anchoredPosition = (p - k.goal).sqrMagnitude < .2f ? k.goal : p; } }
}

/// <summary>Something a finger can carry over a page. moved: where the finger is, measured from the upper left corner of the board.</summary>
public class Grip : MonoBehaviour, IDragHandler, IPointerUpHandler
{
    public RectTransform board; public Action<Vector2> moved; public Action dropped; int id = int.MinValue;
    public void OnDrag(PointerEventData e)
    {
        if (id == int.MinValue) id = e.pointerId; if (id != e.pointerId || !RectTransformUtility.ScreenPointToLocalPointInRectangle(board, e.position, null, out var p)) return; var r = board.rect; moved(new Vector2(p.x - r.xMin, p.y - r.yMax));
    }
    public void OnPointerUp(PointerEventData e) { if (e.pointerId == id) { id = int.MinValue; dropped(); } }
    void OnDisable() => id = int.MinValue;          // the page was closed: nothing was dropped
}
