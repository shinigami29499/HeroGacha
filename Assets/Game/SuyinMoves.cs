using UnityEngine;
using static LielleMoves;

/// <summary>Suyin's own key poses, a Chinese swordswoman with a straight sword, the jian (owner, 31 December 2026: "fix animation be be more of chinese assassin swordmen style. allow pierce + slash").
/// The empty hand holds the "sword fingers" and balances the blade: raised behind her in the stance and in the thrust, pointing at the enemy before it. The blows: a thrust in a long bow step, a chop from over her head, a level sweep from the waist.
/// Only the poses: when a blow lands, how far it reaches and what it does stand in Hero.cs. Counted as in LielleMoves.cs, every pose once for each side.</summary>
public static class SuyinMoves
{
    static Vector2 H(float x, float y) => new(x, y);
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);

    /// <summary>The empty step: weight on the back leg, the front foot light on its toe, the point at the enemy's throat, the sword fingers raised in an arc behind her head.</summary>
    public static readonly Two
        Stance = new(
            But(W(H(-.10f, .80f), 2, 58, 2, 56, P(.56f, -.24f, .06f), P(-.3f, -1, -.35f), P(1, .34f, .04f), P(-.26f, .36f, .24f), P(-.8f, .1f, .6f), .24f, -.22f, 4), p => p.leadHeel = 34),
            But(E(H(-.10f, .80f), 2, 40, 2, 32, P(.58f, -.26f, .08f), P(-.3f, -1, .45f), P(1, .34f, -.05f), P(-.30f, .36f, -.24f), P(-.8f, .1f, -.6f), .24f, -.22f, 4), p => p.leadHeel = 34)),
        Low = new(
            But(Stance.west, p => { p.hip = H(-.10f, .775f); p.lead += P(.01f, -.03f); p.rear += P(0, -.04f); p.staff = P(1, .27f, .04f); }),
            But(Stance.east, p => { p.hip = H(-.10f, .775f); p.rear += P(.01f, -.03f); p.lead += P(0, -.04f); p.staff = P(1, .27f, -.05f); }));

    public static readonly Hit
        /// <summary>The thrust: the hilt drawn back to her waist while the sword fingers point the way, then the whole body in one line behind the point.</summary>
        Pierce = new(
            new() { coil = W(H(-.20f, .72f), 0, 44, 4, 24, P(.06f, -.34f, -.08f), P(-1, -.2f, -.4f), P(1, .06f, 0), P(.52f, -.02f, .26f), P(-.2f, -1, .5f), .28f, -.42f, 14),
                    hit = W(H(.28f, .66f), 10, 78, 14, 92, P(1, .02f, 0), P(0, -1, -.2f), P(1, 0, 0), P(-.72f, .34f, .20f), P(-.5f, .5f, .6f), .76f, -.66f, 40) },
            new() { coil = E(H(-.20f, .72f), 0, 58, 4, 76, P(-.20f, -.34f, .24f), P(-1, -.2f, .4f), P(1, .06f, -.04f), P(.50f, -.02f, -.20f), P(-.2f, -1, -.5f), .28f, -.42f, 14),
                    hit = E(H(.28f, .66f), 8, 26, 12, 2, P(1, .04f, -.06f), P(-.1f, -1, .3f), P(1, 0, -.02f), P(-.68f, .30f, -.22f), P(-.5f, .5f, -.6f), .76f, -.66f, 40) }),
        /// <summary>The chop: the blade high over her head, its point behind her, and straight down before her as she sinks.</summary>
        Chop = new(
            new() { swing = 70, coil = W(H(-.10f, .90f), -8, 56, -10, 50, P(-.02f, .56f, .08f), P(.5f, -.2f, -.9f), P(-.80f, .50f, .06f), P(.50f, -.06f, .24f), P(-.2f, -1, .5f), .26f, -.30f, 8),
                    way = W(H(.06f, .86f), 2, 66, 2, 70, P(.56f, .46f, 0), P(0, -.6f, -.8f), P(.36f, .93f, 0), P(-.20f, .02f, .34f), P(-.6f, -.4f, .6f), .42f, -.36f, 16),
                    hit = W(H(.20f, .68f), 12, 74, 18, 86, P(.92f, -.14f, 0), P(0, -1, -.3f), P(.94f, -.34f, 0), P(-.54f, .40f, .24f), P(-.8f, .2f, .6f), .60f, -.50f, 30) },
            new() { swing = 70, coil = E(H(-.10f, .90f), -8, 50, -10, 60, P(-.14f, .56f, .18f), P(.5f, -.2f, .9f), P(-.80f, .50f, -.04f), P(.50f, -.06f, -.22f), P(-.2f, -1, -.5f), .26f, -.30f, 8),
                    way = E(H(.06f, .86f), 2, 36, 2, 26, P(.54f, .46f, .10f), P(0, -.6f, .8f), P(.36f, .93f, -.04f), P(-.20f, .02f, -.34f), P(-.6f, -.4f, -.6f), .42f, -.36f, 16),
                    hit = E(H(.20f, .68f), 10, 24, 16, 2, P(.94f, -.14f, -.08f), P(0, -1, .4f), P(.94f, -.34f, -.03f), P(-.50f, .40f, -.26f), P(-.8f, .2f, -.6f), .60f, -.50f, 30) }),
        /// <summary>The level sweep: wound up on the far side of her waist, then drawn across at chest height as the hips turn.</summary>
        Sweep = new(
            new() { swing = 62, coil = W(H(-.10f, .76f), 4, 30, 6, 0, P(.02f, -.14f, .46f), P(.3f, -.4f, .9f), P(-.86f, .04f, .52f), P(.34f, -.10f, .40f), P(-.4f, -.8f, .6f), .30f, -.38f, 16),
                    way = W(H(.08f, .74f), 6, 56, 8, 50, P(.64f, -.08f, .44f), P(.1f, -.9f, .4f), P(.50f, .02f, .86f), P(-.14f, .04f, .38f), P(-.7f, -.2f, .6f), .48f, -.42f, 24),
                    hit = W(H(.18f, .72f), 6, 82, 8, 102, P(.92f, .02f, -.22f), P(0, -1, -.4f), P(.82f, .06f, -.56f), P(-.70f, .24f, .24f), P(-.6f, .4f, .6f), .56f, -.46f, 30) },
            new() { swing = 62, coil = E(H(-.10f, .76f), 4, 64, 6, 90, P(-.44f, -.14f, .38f), P(-.8f, -.1f, .5f), P(-.70f, .04f, .72f), P(.40f, -.10f, -.24f), P(-.4f, -.8f, -.6f), .30f, -.38f, 16),
                    way = E(H(.08f, .74f), 6, 34, 8, 20, P(.48f, -.08f, .60f), P(-.4f, -.8f, .5f), P(.48f, .02f, .88f), P(.06f, .04f, -.36f), P(-.5f, -.5f, -.6f), .48f, -.42f, 24),
                    hit = E(H(.18f, .72f), 6, 12, 8, -24, P(.92f, .02f, -.14f), P(0, -1, .5f), P(.80f, .06f, -.60f), P(-.62f, .24f, -.28f), P(-.6f, .4f, -.6f), .56f, -.46f, 30) });

    /// <summary>Past the hit the blade goes on: the thrust flicks up, the chop sinks to the floor, the sweep travels on round her.</summary>
    static SuyinMoves()
    {
        foreach (var right in new[] { false, true })
        {
            float z = right ? -1 : 1;
            Follow(Pierce.At(right), right, H(.30f, .62f), 14, P(.94f, .14f, .04f * z), P(.86f, .50f, -.04f * z));
            Follow(Chop.At(right), right, H(.22f, .62f), 24, P(.80f, -.44f, .04f * z), P(.70f, -.70f, .06f * z));
            Follow(Sweep.At(right), right, H(.14f, .76f), 2, P(.56f, .06f, -.50f * z), P(.14f, .10f, -.98f * z));
        }
    }
    static void Follow(Blow b, bool right, Vector2 hip, float chest, Vector3 hand, Vector3 point) => b.wide = But(b.hit, p => { p.hip = hip; p.chest = chest; p.staff = point.normalized; if (right) p.rear = hand; else p.lead = hand; });

    /// <summary>Which of them a blow is.</summary>
    public static Hit For(in Fighter.Strike s) => s.name == "hit9" ? Chop : s.name == "hit2" ? Sweep : Pierce;
}
