using UnityEngine;
using UnityEngine.UI;

/// <summary>Who is winning (coordinator, 29 December 2026): one slim bar at the top of the fight in place of the enemy count. The team fills it from the left, the enemies from the right, and both meet where the fight stands.</summary>
public partial class Hud
{
    const float BalanceW = 620, BalanceH = 16; Slab ours; RectTransform meet; float stands = .5f, drawnAt = -1;

    void Balance_()
    {
        var r = Box(fight, new Vector2(.5f, 1), 0, -41, BalanceW, BalanceH, new Vector2(.5f, 1)); places["balance"] = r; Flat(At(r, -4, -4, BalanceW + 8, BalanceH + 8), A(Night, .66f)).Cut(6);
        Shaded(Flat(At(r, 0, 0, BalanceW, BalanceH), White), Hostile).Cut(4); ours = Shaded(Flat(At(r, 0, 0, BalanceW, BalanceH), White), Healthy).Cut(4);
        meet = At(r, 0, -7, 6, BalanceH + 14); Flat(meet, White).Cut(3);          // the place alone tells it too, for whoever cannot tell green from red
    }

    void Weigh(float dt)
    {
        float team = Arena.TeamHealth, foes = Arena.FoeHealth, goal = Arena.Fighting && team + foes > 0 ? team / (team + foes) : stands;          // between rounds it stays where the last one ended: the enemies count as whole again then
        stands = Mathf.Lerp(stands, goal, 1 - Mathf.Exp(-6 * dt)); if (Mathf.Abs(goal - stands) < .002f) stands = goal;
        if (Mathf.Abs(stands - drawnAt) < .002f) return; drawnAt = stands; ours.Fill = stands; meet.anchoredPosition = new Vector2(stands * BalanceW - 3, meet.anchoredPosition.y);          // nothing moves while nothing changes
    }


    /// <summary>Only for checks: what each side still has, and where the bar shows them meeting (0 left, 1 right).</summary>
    public static (float team, float foes, float at) Balance => (Arena.TeamHealth, Arena.FoeHealth, one.stands);
}
