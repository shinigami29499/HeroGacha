using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>The page with the places of the team.</summary>
public partial class Hud
{
    // ---------------------------------------------------------------- team positions

    class Card { public int place, slot; public Job job; public Kit kit; public Hero live; public RectTransform at; public Slab line; public Vector2 goal; public bool held; }
    class Lane { public Slab plate, line, sign; public Figure number; public Text name, who; }
    string seated; readonly List<Card> cards = new(); readonly Lane[] lanes = new Lane[Formation.Columns + 1]; Card picked; Text advice, when; RectTransform redo;
    const float LaneW = 380, LaneGap = 24, LaneY = 146, LaneH = 880, CardW = 340, CardH = 140;
    /// <summary>Column 1 is on the right, next to the enemies, as in the fight.</summary>
    static float LaneX(int column) => 500 + (Formation.Columns - column) * (LaneW + LaneGap);

    /// <summary>Three columns seen as in the fight, the enemies on the right. Drag a hero into a column, or touch the hero and then the column.</summary>
    void Positions()
    {
        // The team the player has chosen. It may differ from the one on the field, which was built before a change.
        var fielded = Progress.Fielded(); string now = string.Join(" ", fielded); if (team && seated != now) { cards.Clear(); picked = null; Forget("team", ref team); } seated = now;
        if (!team)
        {
            var hall = Hall("Team", out team); Header(hall, "teamback", "Team positions", () => Open(cameFrom)); var all = Middle(hall);
            var who = At(hall, PageW - 420, 28, 380, 64); Flat(who, Color.white).Capsule(32); Flat(At(who, 0, 0, 380, 64), Hair).Capsule(32).Line(1.5f); Word(At(who, 0, 0, 380, 64), Said("members.button"), 30, Ink, TextAnchor.MiddleCenter, true, false); OnTap(Flat(places["members"] = At(who, 0, -28, 380, Finger), Clear), () => Open("members"));
            // What the rule is, and the answer to the last touch.
            Rule(LaneY, "melee", "Melee", "Column 1 or 2"); Rule(LaneY + 118, "range", "Ranged and support", "Column 2 or 3");
            advice = Word(At(all, 76, LaneY + 268, 380, 200), "", 28, Ink, TextAnchor.UpperLeft, dark: false, wrap: true); when = Word(At(all, 76, LaneY + 590, 380, 170), "", 23, Lead, TextAnchor.LowerLeft, dark: false, wrap: true); redo = At(all, 70, LaneY + LaneH - 100, 390, 90); Orange(redo, 0, 0, false, "redo", "Restart round", Arena.Redo, "again");
            string[] names = { "", "Front", "Middle", "Back" }, whom = { "", "Melee", Said("team.all"), "Ranged, support" };
            for (int i = 1; i <= Formation.Columns; i++)
            {
                int c = i; var r = At(all, LaneX(c), LaneY, LaneW, LaneH); places["column" + c] = At(r, 0, 0, LaneW, 104); var l = lanes[c] = new Lane { plate = Flat(At(r, 0, 0, LaneW, LaneH), Color.white).Round(14), line = Flat(At(r, 0, 0, LaneW, LaneH), Hair).Round(14) }; l.line.line = 1.5f;
                l.number = Number(At(r, 28, 26, 60, 54), c.ToString(), Ink); l.name = Word(At(r, 86, 18, 220, 40), names[c], 30, Ink, thick: true, dark: false); l.who = Word(At(r, 86, 56, 240, 30), whom[c], 22, Lead, dark: false); l.sign = Sign(At(r, LaneW - 66, 32, 38, 38), "lock", Lead); Flat(At(r, 24, 103, LaneW - 48, 1.5f), Hair);
                OnTap(Flat(At(r, 0, 0, LaneW, LaneH), Clear), () => { if (picked == null) advice.text = Said("team.first"); else Send(picked, c); });
            }
            // Where the enemies are.
            var foes = At(all, LaneX(1) + LaneW + LaneGap, LaneY, 138, LaneH); Flat(foes, new Color(.80f, .81f, .84f)).Round(14); Sign(At(foes, 41, LaneH / 2 - 62, 56, 56), "skull", Ink); Word(At(foes, 0, LaneH / 2 + 6, 138, 40), "Enemies", 25, Ink, TextAnchor.MiddleCenter, dark: false);
            for (int i = 0; i < fielded.Length; i++)
            {
                var h = new Card { place = i, slot = Progress.Slot(i), job = fielded[i], kit = Kit.Of(fielded[i]), live = i < Hero.Team.Count && (Hero.Team[i].job == fielded[i] || fielded[i] == Job.Supporter && Hero.Team[i].half == Hero.Half.Eva) ? Hero.Team[i] : null }; var r = At(all, 0, 0, CardW, CardH); places["card" + i] = r; var k = h; k.at = r; cards.Add(k); Flat(At(r, 0, 5, CardW, CardH), new Color(.1f, .1f, .18f, .35f)).Round(12).Soft(18); Flat(At(r, 0, 0, CardW, CardH), new Color(.16f, .10f, .13f)).Round(12);
                Draw(At(r, 10, 0, 118, CardH), Portrait(h.kit, i, 118 / CardH, .80f), Color.white); Edge(r, 11, Element(h.kit).strip); Number(At(r, 148, 20, 40, 32), (i + 1).ToString(), White); Word(At(r, 184, 14, 140, 42), h.kit.hero, 33, White, thick: true); Sign(At(r, 148, 78, 34, 34), Names[(int)h.job], Gold); Word(At(r, 192, 74, 140, 42), h.kit.Name, 25, Dim);
                k.line = Flat(At(r, 0, 0, CardW, CardH), White).Round(12); var glass = Flat(At(r, 0, 0, CardW, CardH), Clear); OnTap(glass, () => Pick(k)); var grip = glass.gameObject.AddComponent<Grip>(); grip.board = all; grip.moved = at => { k.held = true; k.at.SetAsLastSibling(); k.at.anchoredPosition = at + new Vector2(-CardW / 2, CardH / 2); }; grip.dropped = () => Drop(k);
            }
            void Rule(float y, string sign, string text, string more) { var r = At(all, 70, y, 390, 100); Flat(r, A(Color.white, .75f)).Round(8); Flat(At(r, 20, 22, 56, 56), Ink).Round(8); Sign(At(r, 29, 31, 38, 38), sign, White); Word(At(r, 94, 14, 290, 38), text, 27, Ink, thick: true, dark: false); Word(At(r, 94, 52, 290, 32), more, 24, Lead, dark: false); }
        }
        Pick(null); Settle(); Ask(); foreach (var k in cards) { k.held = false; k.at.anchoredPosition = k.goal; }
    }

    /// <summary>This hero is meant. Columns the class may not take turn grey and show a lock.</summary>
    void Pick(Card k)
    {
        picked = k; foreach (var x in cards) { bool on = x == k; x.line.color = on ? Fire : A(White, .30f); x.line.line = on ? 5 : 2; x.line.SetVerticesDirty(); }
        for (int c = 1; c <= Formation.Columns; c++)
        {
            bool open = k == null || Formation.Allowed(k.job, c), good = open && k != null; var l = lanes[c]; l.plate.color = open ? A(Color.white, .85f) : new Color(.70f, .715f, .745f); l.line.color = good ? Fire : Hair; l.line.line = good ? 3 : 1.5f; l.line.SetVerticesDirty(); l.sign.enabled = !open; l.number.color = l.name.color = open ? Ink : A(Ink, .40f); l.who.color = open ? Lead : A(Lead, .55f);
        }
        advice.text = k == null ? Said("team.hint") : Said("team.choose", Title(k));
    }
    /// <summary>What becomes of the change. In a fight the player chooses: wait for the next round, or begin this one again with the new places.</summary>
    void Ask()
    {
        bool moved = false; foreach (var k in cards) moved |= k.live && Formation.Of(k.slot, k.job) != k.live.Column; moved &= Arena.Fighting; redo.gameObject.SetActive(moved);
        when.text = !Arena.Fighting ? Said("team.now") : moved ? Said("team.moved") : Said("team.later");
    }
    string Title(Card k) { int n = 0; foreach (var x in cards) if (x.kit.hero == k.kit.hero) n++; return n > 1 ? k.kit.hero + " " + (k.place + 1) : k.kit.hero; }
    /// <summary>The name of a hero, with the number of the place only if the same hero stands in the team more than once.</summary>
    public static string Called(Hero h) { int n = 0; foreach (var x in Hero.Team) if (x.half != Hero.Half.Mor && x.Kit.hero == h.Kit.hero) n++; return n > 1 ? h.Kit.hero + " " + (h.Place + 1) : h.Kit.hero; }

    void Send(Card k, int column)
    {
        bool was = Formation.Of(k.slot, k.job) == column, done = Formation.Put(k.slot, k.job, column); Settle(); Ask();
        advice.text = !done ? Formation.Allowed(k.job, column) ? Said("team.full", Formation.Most) : k.kit.Far ? "Ranged and support heroes never stand in front." : "Melee heroes never stand in the back." : was ? Title(k) + " stays\nin column " + column + "." : Title(k) + " now stands\nin column " + column + ".";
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
            int n = 0, i = 0; foreach (var k in cards) if (Formation.Of(k.slot, k.job) == c) n++; float room = Mathf.Min(CardH + 40, (LaneH - 124 - CardH) / Mathf.Max(1, n - 1)), mid = LaneY + 104 + (LaneH - 104) / 2;
            foreach (var k in cards) if (Formation.Of(k.slot, k.job) == c) k.goal = new Vector2(LaneX(c) + (LaneW - CardW) / 2, -(mid + (i++ - (n - 1) / 2f) * room - CardH / 2));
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
