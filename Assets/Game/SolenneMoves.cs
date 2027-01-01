using UnityEngine;

/// <summary>Solenne's own key poses: a grown teacher, proud, theatrical and a little sleepy. Her feet hardly move; the arm, the wrist and the long sleeve do the work, and the raised finger is hers: Lielle has it from her.
/// Her hands are empty, so one pose serves both sides and is mirrored by itself: the leading hand is always the one that points. Counted as in Poses.cs: x to the enemy, y up, z to the viewer; hands in arm lengths from their own shoulder. leadFingers and rearFingers say where the fingers point (NightHands.cs), open how far the hands are open.</summary>
public static class SolenneMoves
{
    static Vector2 H(float x, float y) => new(x, y);
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);

    /// <summary>A pose on her narrow, upright legs.</summary>
    static Pose K(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 lead, Vector3 leadElbow, Vector3 rear, Vector3 rearElbow, float front = .17f, float back = -.16f, float heel = 5) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, lead = lead, leadElbow = leadElbow, rear = rear, rearElbow = rearElbow, open = 1,
        leadFoot = P(front, 0, -.04f), rearFoot = P(back, 0, .07f), rearHeel = heel, leadKnee = P(1, 0, .25f), rearKnee = P(.45f, 0, 1),
    };
    static Pose But(Pose p, System.Action<Pose> more) { var q = Pose.Mix(p, p, 0); more(q); return q; }
    /// <summary>The leading hand raises its first finger there; palm: where the palm looks, zero: by itself.</summary>
    static Pose One(Pose p, Vector3 way, Vector3 palm = default) { p.leadFingers = way.normalized; p.leadPalm = palm; p.leadOne = 1; return p; }
    static float S(float a, float b, float t) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, t));
    /// <summary>Slow at first, fastest at the end.</summary>
    static float Falls(float a, float b, float t) { float u = Mathf.InverseLerp(a, b, t); return u * u; }

    // ---------------------------------------------------------------- standing

    public static readonly Pose
        /// <summary>The stance: the weight on the back leg, one finger raised beside her cheek, the other arm folded under that elbow.</summary>
        Stance = Folds(One(K(H(-.05f, .975f), -2, 62, -4, 58, P(.42f, .10f, .10f), P(.30f, -1, -.25f), default, default, .13f, -.13f), P(.12f, 1, .06f), P(.45f, 0, .90f))),
        Low = But(Stance, p => { p.hip = H(-.05f, .966f); p.chest = -2; p.lead += P(0, -.03f, .01f); p.rear += P(0, -.02f, 0); }),
        /// <summary>Struck: the shoulders give, the hands fly open. Folded: a blow into the belly, both arms before her. Totters: she catches herself.</summary>
        Struck = K(H(-.13f, .90f), -7, 58, -22, 62, P(.62f, .12f, -.20f), P(0, -1, -.4f), P(.30f, -.40f, .40f), P(-.6f, -.8f, .5f), .28f, -.32f, 8),
        Folded = But(K(H(-.17f, .82f), 14, 56, 34, 54, P(.26f, -.64f, .28f), P(.5f, -.3f, -.7f), P(.50f, -.52f, .05f), P(-.5f, -.4f, .7f), .24f, -.36f, 22), p => p.open = .7f),
        Totters = K(H(-.08f, .87f), 5, 60, 14, 58, P(.40f, -.40f, .22f), P(.3f, -1, -.3f), P(.10f, -.80f, .30f), P(-.7f, -.6f, .5f), .26f, -.36f, 20),
        /// <summary>Dizzy on her feet: one hand at her brow, the other feels for a hold.</summary>
        Reels = But(K(H(-.03f, .80f), 6, 60, 18, 58, P(.36f, .30f, .20f), P(.3f, -1, -.3f), P(.10f, -.74f, .44f), P(-.7f, -.5f, .6f)), p => p.brow = 1),
        /// <summary>A block: both open palms before her, crossed at the wrists' height, the face behind them turned aside.</summary>
        Wards = Palms(K(H(-.12f, .88f), 2, 56, -4, 50, P(.66f, .10f, .05f), P(.1f, -1, -.4f), P(.70f, -.10f, -.02f), P(-.2f, -1, .4f), .28f, -.34f, 14)),
        /// <summary>Victory: a yawn behind her hand, then the finger beside her cheek and a look to us.</summary>
        Yawns = But(K(H(-.05f, .945f), -4, 70, -10, 72, P(.40f, .26f, .20f), P(.3f, -1, -.2f), default, default, .13f, -.12f, 3), p => { p.yawn = 1; Folds(p); p.rear = P(.62f, -.40f, .16f); }),
        Won = But(Folds(One(K(H(-.05f, .96f), -2, 72, -4, 74, P(.38f, .13f, .02f), P(.35f, -1, -.25f), default, default, .13f, -.12f, 3), P(.20f, 1, .10f), P(.30f, 0, .95f))), p => p.rear = P(.62f, -.40f, .16f));

    /// <summary>The other arm lies across her waist, its hand under the leading elbow.</summary>
    static Pose Folds(Pose p) { p.rear = P(.56f, -.42f, .04f); p.rearElbow = P(-.6f, -.7f, .6f); p.rearFingers = P(.85f, .30f, -.35f); p.rearPalm = P(-.3f, .65f, -.65f); return p; }
    static Pose Palms(Pose p) { p.leadFingers = P(.40f, .90f, .15f); p.leadPalm = P(.80f, -.35f, .45f); p.rearFingers = P(.40f, .90f, -.15f); p.rearPalm = P(.80f, -.35f, -.45f); return p; }

    /// <summary>Lazy, and yet large (owner, 30 December 2026): she is wound up further and the arm sails on through, the hips swinging after it.</summary>
    static SolenneMoves()
    {
        Sky.chest -= 12; Sky.hip.x -= .06f; Sky.lead.y += .08f;
        Far.twist += 26; Far.turn += 12; Far.hip.x -= .06f; Far.chest -= 6;
        Near.twist -= 22; Near.turn -= 10; Near.hip.x += .08f; Near.hip.y -= .05f; Near.chest += 12;
        Shoos.coil.twist += 16; Shoos.coil.chest -= 8; Shoos.wide = But(Shoos.hit, p => { p.twist -= 16; p.chest += 8; p.hip.x += .06f; p.lead = P(.86f, .34f, -.30f); });
    }

    /// <summary>By hand, when somebody will not let go of her: she shoos him off with the flat hand, more bored than angry.</summary>
    public static readonly Blow Shoos = new()
    {
        part = Blow.Part.LeadHand, through = true,          // through: also a critical one ends where it hits, it does not carry her arm round behind her
        coil = Lifts(K(H(-.10f, .92f), -3, 58, -8, 70, P(.40f, .10f, .20f), P(-.1f, -1, -.4f), P(.02f, -.80f, .44f), P(-.8f, -.3f, .5f), .20f, -.24f, 6), P(.10f, 1, .20f), P(.80f, 0, .60f)),
        hit = Lifts(K(H(.06f, .91f), 3, 50, 2, 40, P(.95f, .10f, 0), P(0, -1, -.2f), P(-.16f, -.78f, .44f), P(-.8f, -.1f, .5f), .32f, -.30f, 20), P(.45f, .90f, 0), P(.90f, -.45f, 0)),
    };
    static Pose Lifts(Pose p, Vector3 fingers, Vector3 palm) { p.leadFingers = fingers.normalized; p.leadPalm = palm; return p; }

    // ---------------------------------------------------------------- on the way

    /// <summary>Over a walk or a run: she glides. The chest is up, both hands are low and behind her, so that cape and sleeves trail; the feet are lifted less than others lift them.</summary>
    public static Pose Carried(Pose run, float walks)
    {
        var p = Pose.Mix(run, run, 0); float a = run.lead.x, b = run.rear.x; p.chest = run.chest * .35f - 2; p.pelvis *= .6f; p.open = 1; p.leadFoot.y *= .72f; p.rearFoot.y *= .72f;
        p.lead = Vector3.Lerp(P(-.38f, -.88f, -.22f), P(-.12f, -.94f, -.18f), walks) + P(.10f, .02f) * a; p.rear = Vector3.Lerp(P(-.42f, -.86f, .26f), P(-.14f, -.94f, .20f), walks) + P(.10f, .02f) * b; p.leadElbow = P(-1, -.3f, -.25f); p.rearElbow = P(-1, -.3f, .25f); return p;
    }

    /// <summary>A quick way over the floor, low for her, both arms and the cape behind.</summary>
    public static readonly Pose Dash = But(K(H(.06f, .84f), 16, 56, 22, 54, P(-.50f, -.62f, -.36f), P(-.7f, .3f, -.6f), P(-.56f, -.58f, .42f), P(-.7f, .3f, .6f), .40f, -.48f, 44), p => { p.leadFoot.y = .10f; p.rearFoot.y = .18f; p.leadHeel = -8; });

    /// <summary>In a step aside: she turns out of the way as if somebody had brushed against her, one hand before her, the other keeps the cape out of the way.</summary>
    public static Pose Slips(Pose dodge)
    {
        var p = Pose.Mix(dodge, dodge, 0); p.hip.y = Mathf.Lerp(p.hip.y, .84f, .5f); p.chest *= .7f; p.lead = P(.52f, -.10f, .10f); p.leadElbow = P(.1f, -1, -.4f); p.rear = P(-.06f, -.78f, .52f); p.rearElbow = P(-.8f, -.2f, .5f); p.leadFingers = P(.40f, .85f, .10f); p.leadPalm = P(.90f, -.40f, .10f); p.open = 1; return p;
    }

    // ---------------------------------------------------------------- her moments (HeroNight.cs)

    static readonly Pose
        /// <summary>Attack 1: the finger to the sky. Where it comes down is said by the target (Aimed).</summary>
        Sky = One(K(H(-.06f, .975f), -3, 60, -7, 60, P(.42f, .87f, .05f), P(.7f, -.1f, -.6f), P(.0f, -.82f, .42f), P(-.8f, -.3f, .5f), .18f, -.18f, 7), P(.10f, 1, 0), P(.75f, 0, .65f)),
        /// <summary>Attack 2: the open hand on her far side, past the middle, and on her near side; the chest goes with it.</summary>
        Far = Flat(K(H(-.05f, .94f), -1, 50, -2, 30, P(.74f, .10f, -.60f), P(0, -1, -.6f), P(-.02f, -.82f, .42f), P(-.8f, -.3f, .5f), .20f, -.20f, 6), P(.76f, .10f, -.62f)),
        Middle = Flat(K(H(.02f, .92f), 2, 56, 3, 46, P(.97f, .04f, -.08f), P(0, -1, -.3f), P(-.08f, -.80f, .42f), P(-.8f, -.1f, .5f), .26f, -.22f, 12), P(1, .02f, -.05f)),
        Near = Flat(K(H(.03f, .925f), 1, 70, 2, 86, P(.62f, -.10f, .74f), P(.6f, -.9f, 0), P(-.06f, -.80f, .46f), P(-.8f, 0, .5f), .26f, -.22f, 14), P(.62f, -.10f, .78f)),
        /// <summary>The skill: both hands round a ball before her, one above and one below; then they close.</summary>
        Holds = Ball(K(H(-.04f, .92f), 2, 52, 4, 46, default, P(.2f, -.2f, -1), default, P(-.5f, -1, .4f), .20f, -.20f, 8), P(.70f, -.12f, .28f), .34f),
        Closes = Ball(K(H(-.02f, .90f), 5, 52, 10, 46, default, P(.2f, -.4f, -1), default, P(-.5f, -1, .4f), .20f, -.20f, 10), P(.72f, -.16f, .26f), .09f),
        /// <summary>The ultimate: she gathers herself, then one arm straight up, the head back, on her toes.</summary>
        Gathers = One(K(H(-.05f, .87f), 5, 62, 12, 60, P(.34f, -.56f, .26f), P(.2f, -.8f, -.5f), P(.0f, -.86f, .36f), P(-.8f, -.3f, .5f), .20f, -.20f, 8), P(.85f, -.35f, .20f), P(-.30f, -.80f, .30f)),
        Night = But(One(K(H(-.02f, .985f), -5, 64, -14, 66, P(.16f, .98f, -.02f), P(.8f, 0, -.5f), P(-.36f, -.50f, .72f), P(-.8f, -.3f, .3f), .15f, -.17f, 16), P(.04f, 1, 0), P(.55f, 0, .85f)), p => { p.rearFingers = P(-.20f, -.30f, .90f); p.rearPalm = P(.65f, -.70f, -.1f); p.leadHeel = 8; }),
        Flicks = But(Night, p => { p.lead = P(.36f, .88f, .04f); p.leadFingers = P(.62f, .78f, 0); p.chest = -11; p.hip.y = .975f; }),
        /// <summary>The end of it: the arm sinks, the hand closes, the chin goes down.</summary>
        Dawns = But(K(H(-.04f, .93f), 2, 62, 8, 58, P(.40f, -.22f, .22f), P(.1f, -1, -.4f), P(.0f, -.88f, .32f), P(-.8f, -.3f, .5f), .17f, -.16f, 6), p => { p.open = 0; p.leadFingers = P(.35f, .92f, 0); p.leadPalm = P(-.25f, .1f, .95f); p.rearFingers = P(.10f, -1, .10f); p.rearPalm = P(.20f, 0, -1); });

    static Pose Flat(Pose p, Vector3 fingers) { p.leadFingers = fingers.normalized; p.leadPalm = P(fingers.x * .25f, -1, fingers.z * .25f); return p; }
    /// <summary>The leading hand so far above this place and the other below it, arm lengths; the place counts from the middle between the shoulders.</summary>
    static Pose Ball(Pose p, Vector3 at, float half)
    {
        float a = p.twist * Mathf.Deg2Rad; var side = P(Mathf.Sin(a), 0, -Mathf.Cos(a)) * Shoulder; p.lead = at + P(-.10f, half) - side; p.rear = at + P(-.10f, -half) + side; p.leadFingers = P(.80f, -.10f, .45f); p.leadPalm = P(.15f, -.85f, .55f); p.rearFingers = P(.90f, .10f, -.30f); p.rearPalm = P(.10f, .80f, -.60f); return p;
    }
    const float Shoulder = .27f;          // arm lengths from the middle of the chest to a shoulder

    /// <summary>Arm and finger one straight line onto the place; to: the way there from her leading shoulder. The chest goes with it.</summary>
    static Pose Aimed(Vector3 to)
    {
        float round = Mathf.Atan2(to.z, Mathf.Max(.2f, to.x)) * Mathf.Rad2Deg; var p = One(K(H(.03f, .925f), 3, 54 + .3f * round, 5, 44 + .5f * round, to * .985f, P(0, -1, -.35f), P(-.12f, -.80f, .42f), P(-.8f, -.1f, .5f), .27f, -.23f, 14), to, P(-.2f, -1, .35f)); return p;
    }

    /// <summary>Attack 1, t seconds since it began; to: the way from her leading shoulder to the place, lands: when the star is there.</summary>
    public static Pose Points(Pose from, float t, Vector3 to, float lands) { var down = Aimed(to); return t < .40f * lands ? Pose.Mix(from, Sky, S(0, .36f * lands, t)) : t < lands + .16f ? Pose.Mix(Sky, down, Falls(.50f * lands, .93f * lands, t)) : Pose.Mix(down, Stance, S(lands + .16f, lands + .55f, t)); }
    /// <summary>Attack 2: one flat line, and the hand is open.</summary>
    public static Pose Sweeps(Pose from, float t, float lands) => t < .42f * lands ? Pose.Mix(from, Far, S(0, .38f * lands, t)) : t < .74f * lands ? Pose.Mix(Far, Middle, Falls(.44f * lands, .74f * lands, t)) : t < lands + .16f ? Pose.Mix(Middle, Near, 1 - Mathf.Pow(1 - Mathf.InverseLerp(.74f * lands, 1.10f * lands, t), 2)) : Pose.Mix(Near, Stance, S(lands + .16f, lands + .55f, t));
    /// <summary>The skill: round the ball, and when the star opens the hands close.</summary>
    public static Pose Shuts(Pose from, float t, float opens) => t < .62f * opens ? Pose.Mix(from, Holds, S(0, .55f * opens, t)) : t < opens + .22f ? Pose.Mix(Holds, Closes, Falls(.62f * opens, opens, t)) : Pose.Mix(Closes, Stance, S(opens + .22f, opens + .58f, t));
    /// <summary>The ultimate as long as it lasts; flick: seconds since the last night stars burst.</summary>
    public static Pose Calls(Pose from, float t, float begins, float flick)
    {
        if (t < .36f * begins) return Pose.Mix(from, Gathers, S(0, .32f * begins, t)); var up = Pose.Mix(Gathers, Night, 1 - Mathf.Pow(1 - Mathf.InverseLerp(.36f * begins, .92f * begins, t), 3)); if (flick > .12f) return up;
        return Pose.Mix(up, Flicks, Mathf.Sin(Mathf.PI * Mathf.Pow(flick / .12f, .6f)));
    }
    /// <summary>The end of the ultimate.</summary>
    public static Pose Ends(Pose from, float t, float lasts) => t < .85f * lasts ? Pose.Mix(from, Dawns, S(0, .70f * lasts, t)) : Pose.Mix(Dawns, Stance, S(.85f * lasts, .85f * lasts + .45f, t));
    /// <summary>In victory: the yawn, then the finger.</summary>
    public static Pose Wins(float t, Pose into) => Pose.Mix(Yawns, Won, S(.95f, 1.30f, t), into);
}
