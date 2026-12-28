using UnityEngine;

/// <summary>Who is winning (coordinator, 29 December 2026): one slim bar at the top of the fight in place of the enemy count. The team fills it from the left, the enemies from the right, and both meet where the fight stands.</summary>
public partial class Hud
{
    const float BalanceW = 620, BalanceH = 16; Slab ours; RectTransform meet; float stands = .5f, drawnAt = -1; int countedIn = -1; float most;

    void Balance_()
    {
        var r = Box(fight, new Vector2(.5f, 1), 0, -28, BalanceW, BalanceH, new Vector2(.5f, 1)); places["balance"] = r; Flat(At(r, -4, -4, BalanceW + 8, BalanceH + 8), A(Night, .66f)).Cut(6);
        Flat(At(r, 0, 0, BalanceW, BalanceH), new Color(.90f, .12f, .20f)).Foot(new Color(.72f, .08f, .24f)).Cut(4); ours = Flat(At(r, 0, 0, BalanceW, BalanceH), new Color(.45f, .95f, .42f)).Foot(new Color(.22f, .86f, .66f)).Cut(4);
        meet = At(r, 0, -7, 6, BalanceH + 14); Flat(meet, White).Cut(3);          // the place alone tells it too, for whoever cannot tell green from red
    }

    /// <summary>How much each side still has, from 1 at the start of the round to 0. The enemies who are still to come count in full. The one place that knows how strength is counted.</summary>
    (float team, float foes) Sides()
    {
        if (countedIn != Arena.Round) { countedIn = Arena.Round; most = 0; } float has = 0, full = 0, stand = Arena.Coming;
        foreach (var h in Hero.Team) if (h) { full += h.maxHealth; if (h.Alive) has += h.Health; } foreach (var f in Fighter.All) if (f is Foe && f.Alive) stand += f.Health / f.maxHealth;
        most = Mathf.Max(most, Foe.Left + Arena.Coming); return (full > 0 ? has / full : 0, most > 0 ? Mathf.Clamp01(stand / most) : 0);
    }

    void Weigh(float dt)
    {
        var (team, foes) = Sides(); float goal = team + foes > 0 ? team / (team + foes) : stands; stands = Mathf.Lerp(stands, goal, 1 - Mathf.Exp(-6 * dt)); if (Mathf.Abs(goal - stands) < .002f) stands = goal;
        if (Mathf.Abs(stands - drawnAt) < .002f) return; drawnAt = stands; ours.Fill = stands; meet.anchoredPosition = new Vector2(stands * BalanceW - 3, meet.anchoredPosition.y);          // nothing moves while nothing changes
    }

    /// <summary>Only for checks: what each side still has, and where the bar shows them meeting (0 left, 1 right).</summary>
    public static (float team, float foes, float at) Balance { get { var (team, foes) = one.Sides(); return (team, foes, one.stands); } }
}
