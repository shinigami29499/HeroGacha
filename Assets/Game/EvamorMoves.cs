using UnityEngine;

/// <summary>Evamor's own key poses, named after the bodies they were drawn on. Since 1 January 2027 the weapons have changed hands (the owner's new art): what is called Eva's here moves Mor, and what is called Mor's moves Eva (TwinFighter.cs). Eva, the elder, fights with two swords like an assassin: one blade before her, one low behind her, and every blow lets the other blade follow. Mor, the younger, stands upright and light behind her and draws a bow of smoke; nothing in her hurries. Eva alone is the angel, upright and wide, with spear and shield or with a bow of light. Mor alone is the wolf (WolfMoves.cs).
/// The bow is always in the hand nearer to the enemy and each of the two swords stays in its own hand (SpiritHand.cs), so every pose stands here once. Counted as in Poses.cs: x to the enemy, y up, z to the viewer. No wide splits and nothing that lifts a skirt.</summary>
public static class EvamorMoves
{
    static Vector2 H(float x, float y) => new(x, y);
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);

    /// <summary>Eva: front: the fist nearer to the enemy, ahead: where its blade points; blade and point: the same of the hand behind.</summary>
    static Pose E(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 front, Vector3 frontElbow, Vector3 ahead, Vector3 blade, Vector3 bladeElbow, Vector3 point, float foot, float back, float heel = 8, float ward = 1) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, lead = front, leadElbow = frontElbow, palm = ahead.normalized, ward = ward, rear = blade, rearElbow = bladeElbow, staff = point.normalized, aim = 1,
        leadFoot = P(foot, 0, -.05f), rearFoot = P(back, 0, .07f), rearHeel = heel, leadKnee = P(1, 0, .14f), rearKnee = P(.45f, 0, 1),
    };
    /// <summary>Mor: bow: the hand that holds it, limb: where its upper end points; free: the other hand; drawn: metres the string is drawn back, less than 0: the hand is not at the string.</summary>
    static Pose M(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 bow, Vector3 bowElbow, Vector3 limb, Vector3 free, Vector3 freeElbow, float drawn, float front, float back, float heel = 6) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, lead = bow, leadElbow = bowElbow, staff = limb.normalized, aim = 1, rear = free, rearElbow = freeElbow, both = drawn < 0 ? 0 : 1, above = Mathf.Max(0, drawn),
        leadFoot = P(front, 0, -.04f), rearFoot = P(back, 0, .06f), rearHeel = heel, leadKnee = P(1, 0, .2f), rearKnee = P(.4f, 0, 1),
    };
    static Blow Sword(float swing, Pose coil, Pose way, Pose hit, Blow.Part part = Blow.Part.RearHand) => new() { part = part, swing = swing, coil = coil, way = way, hit = hit };
    /// <summary>A thrust with the long spear: it stays in its line, a critical one too.</summary>
    static Blow Spear(float swing, Pose coil, Pose way, Pose hit) { var b = Sword(swing, coil, way, hit); b.through = true; return b; }

    // ---------------------------------------------------------------- Eva

    public static readonly Pose
        EvaStands = E(H(-.02f, .895f), 4, 52, 8, 46, P(.58f, -.30f, .02f), P(-.3f, -1, -.1f), P(.90f, .40f, .14f), P(-.34f, -.52f, .40f), P(-1, .1f, .5f), P(-.84f, .06f, .54f), .28f, -.28f, 12),
        EvaSinks = E(H(-.01f, .868f), 5, 52, 10, 47, P(.57f, -.33f, .02f), P(-.3f, -1, -.1f), P(.91f, .36f, .14f), P(-.35f, -.55f, .40f), P(-1, .1f, .5f), P(-.85f, .02f, .54f), .28f, -.28f, 15),
        /// <summary>Both blades crossed before her.</summary>
        EvaBlocks = E(H(-.06f, .84f), 3, 44, 6, 34, P(.56f, .00f, -.10f), P(-.3f, -1, -.4f), P(.62f, .72f, .32f), P(.52f, -.06f, .18f), P(-.3f, -1, .6f), P(.66f, .68f, -.30f), .30f, -.34f, 16),
        /// <summary>After the last enemy: a hand held out low for her sister, the other on her heart.</summary>
        EvaWon = new() { hip = H(-.01f, .97f), pelvis = 0, turn = 60, chest = -1, twist = 60, lead = P(.40f, -.74f, .22f), leadElbow = P(-.3f, -.6f, -.5f), rear = P(.30f, -.24f, .22f), rearElbow = P(-.6f, -.8f, .4f), leadFoot = P(.12f, 0, -.03f), rearFoot = P(-.12f, 0, .05f), leadKnee = P(.9f, 0, .4f), rearKnee = P(.5f, 0, .9f), open = 1 };

    public static readonly Blow
        /// <summary>The blade behind her comes from high down across the enemy, the other one makes room.</summary>
        Cut = Sword(150,
            E(H(-.12f, .85f), -4, 62, -6, 86, P(.64f, -.12f, -.02f), P(-.1f, -1, -.1f), P(.92f, .34f, .10f), P(-.30f, .66f, .36f), P(-1, .3f, .6f), P(-.58f, .74f, .28f), .30f, -.32f, 12),
            E(H(.04f, .84f), 3, 46, 4, 44, P(.34f, -.24f, -.22f), P(-.6f, -.8f, -.4f), P(.70f, .10f, -.60f), P(.50f, .60f, .34f), P(-.2f, .1f, 1), P(.52f, .82f, .20f), .40f, -.36f, 22),
            E(H(.13f, .80f), 8, 28, 13, 8, P(-.12f, -.46f, -.34f), P(-.9f, -.2f, -.5f), P(-.70f, -.06f, -.70f), P(.86f, -.20f, .12f), P(0, -.8f, .6f), P(.88f, -.34f, .26f), .44f, -.40f, 30)),
        /// <summary>The front blade, flat from our side out through the enemy.</summary>
        Sweep = Sword(-15,
            E(H(-.05f, .82f), 5, 34, 10, 12, P(.16f, -.10f, .30f), P(.3f, -.7f, .6f), P(-.50f, .16f, .85f), P(.30f, -.44f, .22f), P(-.6f, -.7f, .6f), P(.60f, -.40f, .68f), .36f, -.36f, 16),
            E(H(.06f, .82f), 5, 48, 8, 46, P(.78f, -.04f, .16f), P(.1f, -1, .1f), P(.80f, .06f, .60f), P(-.10f, -.50f, .42f), P(-.9f, -.3f, .5f), P(-.10f, -.20f, .97f), .42f, -.38f, 22),
            E(H(.11f, .83f), 4, 66, 5, 82, P(.90f, .02f, -.20f), P(0, -.9f, -.4f), P(.76f, .14f, -.64f), P(-.40f, -.50f, .42f), P(-1, 0, .5f), P(-.40f, -.24f, .88f), .44f, -.40f, 26), Blow.Part.LeadHand),
        /// <summary>Like scissors: the arms crossed before her chest, then both blades out through the enemy at once.</summary>
        Shears = Sword(10,
            E(H(-.12f, .80f), 5, 46, 12, 40, P(.36f, -.02f, .20f), P(-.2f, -.9f, .3f), P(.24f, .44f, .86f), P(.34f, -.12f, -.06f), P(-.4f, -.8f, .6f), P(.24f, .44f, -.86f), .32f, -.36f, 16),
            null,
            E(H(.16f, .80f), 9, 46, 15, 42, P(.82f, -.06f, -.36f), P(0, -.8f, -.6f), P(.78f, .06f, -.62f), P(.80f, -.10f, .42f), P(0, -.8f, .7f), P(.78f, .06f, .62f), .48f, -.44f, 32)),
        /// <summary>From low behind her up through the enemy, while the front blade drops out of the way.</summary>
        Rise = Sword(20,
            E(H(-.10f, .76f), 10, 60, 18, 78, P(.62f, -.02f, .00f), P(-.1f, -1, -.1f), P(.90f, .40f, .10f), P(-.52f, -.62f, .38f), P(-1, 0, .5f), P(-.80f, -.30f, .52f), .34f, -.36f, 18),
            E(H(.04f, .80f), 6, 42, 10, 40, P(.28f, -.30f, -.20f), P(-.7f, -.7f, -.4f), P(.60f, -.20f, -.70f), P(.36f, -.72f, .46f), P(-.7f, -.3f, .7f), P(.70f, -.40f, .58f), .42f, -.38f, 24),
            E(H(.12f, .92f), -2, 30, -6, 14, P(-.14f, -.50f, -.32f), P(-.9f, -.2f, -.5f), P(-.74f, -.24f, -.62f), P(.72f, .56f, .16f), P(.2f, -.7f, .7f), P(.62f, .76f, .14f), .40f, -.38f, 34)),
        /// <summary>The last and heaviest: both blades high over her head, then down together.</summary>
        Fell = Sword(172,
            E(H(-.10f, .94f), -8, 50, -13, 52, P(.12f, .84f, -.16f), P(.2f, .1f, -1), P(-.56f, .80f, -.10f), P(-.10f, .90f, .24f), P(-.8f, .2f, .8f), P(-.64f, .74f, .10f), .26f, -.32f, 20),
            E(H(.06f, .87f), 4, 44, 6, 40, P(.52f, .74f, -.18f), P(.1f, .1f, -1), P(.60f, .78f, -.06f), P(.48f, .78f, .24f), P(-.1f, .3f, 1), P(.56f, .80f, .08f), .44f, -.40f, 28),
            E(H(.18f, .71f), 14, 40, 25, 34, P(.82f, -.28f, -.16f), P(0, -.7f, -.7f), P(.92f, -.32f, -.12f), P(.80f, -.34f, .18f), P(-.1f, -.7f, .7f), P(.92f, -.34f, .12f), .50f, -.44f, 38)),
        /// <summary>The parry: out of the crossed blades she throws the weapon of the enemy up and aside.</summary>
        Parries = Sword(-20, EvaBlocks, null,
            E(H(.05f, .88f), -2, 46, -5, 40, P(.66f, .38f, -.34f), P(.1f, -.7f, -.7f), P(.46f, .70f, -.55f), P(.62f, .32f, .42f), P(0, -.7f, .8f), P(.46f, .66f, .60f), .38f, -.36f, 22)),
        /// <summary>From behind into the weak point: both blades straight ahead, the whole body in it.</summary>
        Pierces = Sword(0,
            E(H(-.10f, .76f), 10, 48, 20, 46, P(.04f, -.32f, -.26f), P(-1, -.1f, -.5f), P(.97f, .20f, .12f), P(-.26f, -.30f, .36f), P(-1, .1f, .5f), P(.97f, .16f, -.10f), .32f, -.38f, 24),
            null,
            E(H(.18f, .77f), 13, 48, 20, 44, P(.96f, -.04f, -.10f), P(-.1f, -.9f, -.4f), P(.99f, .02f, .08f), P(.90f, -.10f, .16f), P(-.2f, -.8f, .6f), P(.99f, .02f, -.08f), .50f, -.44f, 36)),
        /// <summary>Among them she drives both blades into the floor: nobody leaves this place.</summary>
        Dooms = Sword(172,
            E(H(-.03f, .95f), -4, 50, -9, 48, P(.30f, .72f, -.24f), P(.2f, -.3f, -1), P(.10f, .96f, -.24f), P(.10f, .78f, .34f), P(-.5f, -.1f, 1), P(-.10f, .96f, .24f), .22f, -.24f, 12),
            null,
            E(H(.04f, .66f), 12, 50, 22, 46, P(.56f, -.50f, -.20f), P(-.1f, -.5f, -.9f), P(.20f, -.97f, -.14f), P(.46f, -.56f, .26f), P(-.4f, -.3f, .9f), P(.20f, -.97f, .14f), .36f, -.36f, 34));

    /// <summary>Eva's own wind-up and follow-through (owner, 30 December 2026): she coils like a dancer, and every cut carries her on round, the blade ending far past where it struck. The hit itself is as before.</summary>
    static EvamorMoves()
    {
        foreach (var b in new[] { Cut, Sweep, Shears, Rise, Fell })
        {
            float side = b.hit.twist >= b.coil.twist ? 1 : -1; var c = b.coil; c.twist -= side * 22; c.turn -= side * 12; c.hip.y -= .07f; c.hip.x -= .05f;
        }
        { var c = Cut.coil; c.chest = -20; c.rear = P(-.34f, .86f, .36f); c.staff = P(-.90f, .34f, .28f).normalized; c.lead = P(.92f, .06f, -.04f); }
        { var c = Sweep.coil; c.chest = 20; c.lead = P(-.10f, .06f, .62f); c.staff = P(.30f, -.40f, -.87f).normalized; c.rear = P(-.50f, .36f, .30f); }
        { var c = Rise.coil; c.hip.y = .60f; c.chest = 30; c.rear = P(-.56f, -.62f, .40f); c.lead = P(.60f, .40f, -.06f); }
        { var c = Fell.coil; c.chest = -28; c.hip.y = .98f; c.leadHeel = c.rearHeel = 40; }
        foreach (var b in new[] { Thrust, Stoops, Lifts, Lunges }) { var c = b.coil; c.hip.x -= .06f; c.hip.y -= .04f; c.twist += 10; b.wide = On(b.hit, b.hit.hip + new Vector2(.07f, -.07f), b.hit.chest + 12, -8, p => { }); }
        Strikes.wide = On(Strikes.hit, H(.24f, .78f), 20, 16, p => { p.lead = P(.96f, .20f, -.10f); });
        Shot.wide = On(Shot.hit, Shot.hit.hip + new Vector2(-.05f, .02f), -12, -10, p => { p.rear = P(-.82f, .42f, .34f); p.staff = P(.52f, .84f, .10f).normalized; });
        Cut.wide = On(Cut.hit, H(.17f, .68f), 24, -24, p => { p.rear = P(.30f, -.66f, -.52f); p.staff = P(-.36f, -.56f, -.74f).normalized; p.lead = P(-.66f, -.28f, -.40f); });
        Sweep.wide = On(Sweep.hit, H(.16f, .80f), 2, 30, p => { p.lead = P(.28f, .22f, -.78f); p.staff = P(-.60f, -.20f, .77f).normalized; p.rear = P(-.72f, -.36f, .40f); });
        Shears.wide = On(Shears.hit, H(.20f, .72f), 22, 0, p => { p.lead = P(.20f, .16f, -.86f); p.rear = P(.20f, .02f, .86f); p.staff = P(.04f, .20f, .98f).normalized; });
        Rise.wide = On(Rise.hit, H(.14f, .98f), -20, -18, p => { p.rear = P(.26f, .86f, .14f); p.staff = P(-.46f, .88f, .10f).normalized; p.lead = P(-.50f, -.62f, -.36f); p.rearHeel = 46; });
        Fell.wide = On(Fell.hit, H(.22f, .54f), 42, 0, p => { p.lead = P(.54f, -.70f, -.38f); p.rear = P(.52f, -.72f, .38f); p.staff = P(.56f, -.82f, .08f).normalized; });
    }
    static Pose On(Pose hit, Vector2 hip, float chest, float twist, System.Action<Pose> more) { var q = Pose.Mix(hit, hit, 0); q.hip = hip; q.chest = chest; q.twist += twist; q.turn += twist * .5f; more(q); return q; }

    /// <summary>Which of Eva's blows this is. Her chain has five, as every knight's (Hero.Combo and Kicks, both look the same with a sword).</summary>
    public static Blow Eva(in Fighter.Strike s) => s.pose == "behind" ? Pierces : (s.name, s.pose) switch
    {
        ("hit1", _) or ("hit4", "snap") => Cut, ("hit2", _) or ("hit6", "low") => Sweep, ("hit9", _) or ("hit4", _) => Shears, ("hit3", _) or ("hit6", _) => Rise, _ => Fell,
    };

    // ---------------------------------------------------------------- the angel: Eva alone. She is no assassin any more: upright, wide and calm, the shield before her and the whole length of the spear behind it.

    /// <summary>The angel with spear and shield: shield: the fist behind it, looks: where it looks; spear: the other fist, point: where the spear points.</summary>
    static Pose A(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 shield, Vector3 shieldElbow, Vector3 looks, Vector3 spear, Vector3 spearElbow, Vector3 point, float foot, float back, float heel = 8) => E(hip, pelvis, turn, chest, twist, shield, shieldElbow, looks, spear, spearElbow, point, foot, back, heel);
    /// <summary>Both feet off the floor, hanging from the hips.</summary>
    static Pose Airs(Pose p, Vector3 front, Vector3 rear, float heel = 50) { p.leadFoot = front; p.rearFoot = rear; p.leadFree = p.rearFree = 1; p.leadHeel = p.rearHeel = heel; return p; }

    public static readonly Pose
        AngelStands = A(H(-.02f, .94f), 0, 52, -1, 48, P(.56f, -.30f, .00f), P(-.2f, -1, -.2f), P(1, .06f, .22f), P(.00f, -.42f, .40f), P(-.9f, -.5f, .5f), P(.72f, .68f, .14f), .22f, -.24f, 8),
        AngelSinks = A(H(-.02f, .918f), 1, 52, 1, 49, P(.55f, -.33f, .00f), P(-.2f, -1, -.2f), P(1, .04f, .22f), P(.00f, -.45f, .40f), P(-.9f, -.5f, .5f), P(.74f, .66f, .14f), .22f, -.24f, 10),
        /// <summary>Behind the shield, the spear drawn back level, ready.</summary>
        AngelBlocks = A(H(-.05f, .84f), 6, 46, 10, 40, P(.66f, .02f, .02f), P(-.1f, -1, -.2f), P(1, .10f, .10f), P(-.26f, -.36f, .42f), P(-1, .1f, .5f), P(.98f, .16f, .06f), .34f, -.36f, 16),
        /// <summary>After the last enemy: the spear upright beside her, the shield lowered, the free look up to where it came from.</summary>
        AngelWon = new() { hip = H(0, .975f), pelvis = -1, turn = 62, chest = -4, twist = 62, lead = P(.20f, -.86f, .02f), leadElbow = P(-.4f, -.8f, -.4f), rear = P(.10f, -.30f, .60f), rearElbow = P(-.6f, -.8f, .4f), palm = P(.6f, .1f, .8f), ward = 1, staff = P(.04f, 1, .04f), aim = 1, leadFoot = P(.10f, 0, -.03f), rearFoot = P(-.12f, 0, .05f), leadKnee = P(.9f, 0, .4f), rearKnee = P(.5f, 0, .9f) },
        /// <summary>Down on both legs before she rises, the arms drawn in.</summary>
        AngelDips = A(H(-.03f, .66f), 16, 56, 30, 54, P(.44f, -.52f, .06f), P(-.5f, -.8f, -.2f), P(.80f, .10f, .60f), P(-.20f, -.62f, .40f), P(-1, 0, .4f), P(.62f, .76f, .16f), .22f, -.26f, 26),
        /// <summary>Rising: one long line from the toes to the crown, the arms low and open.</summary>
        AngelSoars = Airs(A(H(0, .98f), -6, 60, -14, 60, P(.34f, -.66f, -.44f), P(-.4f, -.6f, -.6f), P(.6f, -.1f, -.8f), P(-.30f, -.62f, .50f), P(-.9f, -.2f, .6f), P(.34f, .93f, .10f), 0, 0), P(.10f, -.96f, -.02f), P(-.10f, -.90f, .06f), 62);

    public static readonly Blow
        /// <summary>The usual thrust: over the rim of the shield, the arm out to its full length.</summary>
        Thrust = Spear(0,
            A(H(-.12f, .85f), 3, 54, 4, 66, P(.60f, -.12f, .04f), P(-.1f, -1, -.2f), P(1, .06f, .16f), P(-.46f, .06f, .38f), P(-1, .2f, .5f), P(.99f, .06f, .05f), .30f, -.34f, 14), null,
            A(H(.14f, .81f), 8, 34, 12, 14, P(.14f, -.30f, -.34f), P(-.8f, -.5f, -.4f), P(.60f, .10f, -.80f), P(.96f, .00f, .12f), P(0, -1, .5f), P(.995f, -.04f, .02f), .46f, -.40f, 32)),
        /// <summary>The shield itself is the blow: her whole weight behind the fist.</summary>
        Strikes = new() { part = Blow.Part.LeadHand,
            coil = A(H(-.12f, .82f), 6, 38, 12, 22, P(.24f, -.10f, .20f), P(-.5f, -.9f, .1f), P(.94f, .10f, .34f), P(-.10f, -.44f, .40f), P(-1, -.1f, .5f), P(.80f, .58f, .12f), .32f, -.36f, 16),
            hit = A(H(.15f, .83f), 9, 58, 12, 70, P(.96f, .04f, -.04f), P(0, -1, -.3f), P(1, .06f, .02f), P(-.40f, -.42f, .40f), P(-1, .1f, .5f), P(.93f, .34f, .12f), .46f, -.40f, 30) },
        /// <summary>From above, over the shield down into the enemy.</summary>
        Stoops = Spear(172,
            A(H(-.10f, .93f), -5, 54, -9, 66, P(.62f, -.06f, .00f), P(-.1f, -1, -.2f), P(1, .14f, .12f), P(-.20f, .66f, .40f), P(-.8f, .3f, .7f), P(.94f, -.32f, .06f), .26f, -.32f, 18), null,
            A(H(.15f, .79f), 12, 36, 20, 18, P(.16f, -.36f, -.32f), P(-.8f, -.5f, -.4f), P(.60f, .05f, -.80f), P(.90f, -.06f, .14f), P(0, .2f, 1), P(.90f, -.44f, .02f), .46f, -.40f, 32)),
        /// <summary>Low from behind the shield up under the guard.</summary>
        Lifts = Spear(20,
            A(H(-.08f, .74f), 12, 52, 20, 60, P(.60f, .02f, .00f), P(-.1f, -1, -.2f), P(1, .16f, .10f), P(-.34f, -.62f, .40f), P(-1, 0, .5f), P(.97f, -.10f, .10f), .34f, -.38f, 20), null,
            A(H(.13f, .86f), 2, 32, 2, 14, P(.10f, -.40f, -.32f), P(-.8f, -.5f, -.4f), P(.60f, -.10f, -.80f), P(.88f, .16f, .24f), P(0, -1, .5f), P(.88f, .47f, .00f), .44f, -.40f, 34)),
        /// <summary>The last of the chain: a long step, and the spear goes through whatever stands there.</summary>
        Lunges = Spear(0,
            A(H(-.14f, .76f), 9, 56, 16, 74, P(.64f, .02f, .02f), P(-.1f, -1, -.2f), P(1, .08f, .12f), P(-.58f, -.10f, .34f), P(-1, .2f, .5f), P(.99f, .08f, .06f), .34f, -.42f, 26), null,
            A(H(.22f, .70f), 16, 32, 24, 8, P(-.30f, -.44f, -.34f), P(-.9f, -.1f, -.5f), P(-.20f, -.20f, -.95f), P(.98f, -.02f, .10f), P(0, -.8f, .7f), P(.99f, -.05f, .00f), .54f, -.48f, 42)),
        /// <summary>Every third blow: the spear flat round her, everybody before her gets it.</summary>
        Rounds = Sword(-15,
            A(H(-.08f, .80f), 5, 74, 9, 98, P(.40f, -.14f, .10f), P(-.4f, -.9f, -.1f), P(.90f, .10f, .40f), P(-.56f, -.34f, .30f), P(-1, .1f, .5f), P(-.42f, .12f, .90f), .34f, -.36f, 18),
            A(H(.05f, .79f), 7, 48, 11, 46, P(.10f, -.40f, -.30f), P(-.8f, -.5f, -.4f), P(.50f, 0, -.86f), P(.30f, -.30f, .80f), P(-.1f, -.5f, 1), P(.62f, .04f, .78f), .42f, -.38f, 26),
            A(H(.12f, .80f), 7, 22, 10, -4, P(-.30f, -.36f, -.30f), P(-1, -.1f, -.4f), P(-.50f, 0, -.86f), P(.66f, -.16f, -.18f), P(.1f, -.9f, .5f), P(.60f, .02f, -.80f), .46f, -.40f, 32)),
        /// <summary>Down out of the sky: the spear before her, the shield thrown back; then on one bent knee, its point in the floor.</summary>
        Slams = Sword(172,
            Airs(A(H(0, .98f), 22, 50, 34, 44, P(-.10f, .10f, -.62f), P(-.8f, .1f, -.7f), P(.10f, .30f, -.95f), P(.34f, .62f, .26f), P(-.3f, .3f, 1), P(.70f, -.71f, .04f), 0, 0), P(.10f, -.72f, -.02f), P(-.52f, -.70f, .06f)), null,
            A(H(.02f, .58f), 12, 50, 24, 42, P(-.06f, -.20f, -.56f), P(-.8f, .1f, -.7f), P(.10f, .10f, -.99f), P(.60f, -.26f, .20f), P(-.1f, -.2f, 1), P(.76f, -.65f, .02f), .40f, -.42f, 46)),
        /// <summary>Under Her Wings: she bows over the shield, then opens both arms over everybody.</summary>
        Covers = Sword(172,
            A(H(-.03f, .82f), 8, 60, 18, 60, P(.46f, -.40f, .10f), P(-.4f, -.9f, -.1f), P(.90f, .10f, .42f), P(.20f, -.50f, .36f), P(-.7f, -.6f, .5f), P(.50f, .85f, .12f), .22f, -.24f, 12), null,
            A(H(0, .97f), -4, 64, -12, 62, P(.62f, .56f, -.28f), P(.2f, -.7f, -.6f), P(.62f, .76f, -.10f), P(-.34f, .74f, .46f), P(-.8f, -.2f, .7f), P(-.10f, .99f, .08f), .20f, -.20f, 14)),
        /// <summary>The skill of the spear, first half: she sinks behind the shield, then plants the spear and lifts the shield like a roof over everybody near her.</summary>
        Shelters = Sword(172,
            A(H(-.06f, .77f), 10, 54, 18, 58, P(.42f, -.34f, .16f), P(-.4f, -.9f, -.1f), P(.86f, .20f, .46f), P(.16f, -.30f, .44f), P(-.7f, -.6f, .5f), P(.24f, .96f, .12f), .30f, -.34f, 20), null,
            A(H(.02f, .87f), -2, 56, -6, 54, P(.62f, .48f, -.12f), P(.2f, -.9f, -.5f), P(.70f, .70f, .10f), P(-.12f, -.20f, .60f), P(-.7f, -.6f, .5f), P(.03f, 1, .05f), .36f, -.38f, 14)),
        /// <summary>The skill of the spear, second half: she beats the shaft against the shield and calls the enemies to herself.</summary>
        Beats = Sword(60,
            A(H(-.04f, .86f), 0, 58, -4, 66, P(.54f, -.02f, .04f), P(-.1f, -1, -.2f), P(1, .06f, .26f), P(-.22f, -.06f, .66f), P(-.9f, -.3f, .6f), P(.42f, .80f, .42f), .32f, -.36f, 16), null,
            A(H(.08f, .85f), 3, 46, 4, 36, P(.60f, .02f, .02f), P(-.1f, -1, -.2f), P(1, .08f, .20f), P(.44f, -.08f, .30f), P(-.5f, -.8f, .6f), P(.30f, .95f, -.08f), .40f, -.40f, 24)),
        /// <summary>Falling Star: the spear is raised to the sky and calls the other one down to where it then points.</summary>
        Beckons = Sword(172,
            A(H(-.06f, .96f), -6, 58, -14, 62, P(.40f, -.36f, -.16f), P(-.5f, -.8f, -.3f), P(.80f, .10f, .50f), P(-.08f, .92f, .34f), P(-.6f, .2f, .8f), P(.16f, .98f, .06f), .24f, -.28f, 16), null,
            A(H(.12f, .80f), 10, 36, 18, 20, P(-.10f, -.44f, -.34f), P(-.9f, -.3f, -.4f), P(.20f, 0, -.98f), P(.82f, .12f, .26f), P(0, .1f, 1), P(.95f, -.30f, .02f), .44f, -.38f, 30)),
        /// <summary>She takes up spear and shield again.</summary>
        Takes = new() { coil = A(H(-.02f, .92f), 1, 56, 4, 56, P(.30f, -.50f, .20f), P(-.5f, -.8f, .1f), P(.60f, .10f, .80f), P(.10f, -.50f, .40f), P(-.8f, -.5f, .5f), P(.30f, .95f, .10f), .20f, -.22f), hit = A(H(-.01f, .95f), -2, 52, -6, 50, P(.80f, -.04f, -.20f), P(0, -1, -.3f), P(.96f, .06f, -.20f), P(-.20f, .10f, .52f), P(-1, -.1f, .6f), P(.66f, .74f, .16f), .22f, -.24f) };

    // With the bow she stands behind everybody, tall and still: a taller draw than Mor's, the bow upright.
    public static readonly Pose
        AngelWaits = M(H(-.01f, .955f), -1, 62, -3, 66, P(.72f, -.30f, .02f), P(0, -1, 0), P(.34f, .94f, .10f), P(-.20f, -.66f, .40f), P(-.8f, -.5f, .5f), -1, .16f, -.18f),
        AngelRests = M(H(-.01f, .935f), 0, 62, -1, 67, P(.71f, -.33f, .02f), P(0, -1, 0), P(.36f, .93f, .10f), P(-.20f, -.68f, .40f), P(-.8f, -.5f, .5f), -1, .16f, -.18f, 9),
        AngelShuns = M(H(-.08f, .87f), 0, 58, 2, 58, P(.64f, .06f, .06f), P(-.1f, -1, .1f), P(-.20f, 1, .40f), P(.30f, -.10f, .30f), P(-.5f, -1, .4f), -1, .26f, -.30f, 14);
    public static readonly Blow
        /// <summary>One arrow of light: chest open, the hand far behind the ear after it is gone.</summary>
        Looses = new() { part = Blow.Part.LeadHand,
            coil = M(H(-.05f, .94f), -3, 78, -5, 92, P(1, .08f, 0), P(0, -1, .2f), P(.04f, 1, .04f), P(-.1f, .1f, .2f), P(-1, .2f, .3f), SpiritHand.Full, .26f, -.26f),
            hit = M(H(-.02f, .94f), -2, 80, -4, 98, P(1, .10f, 0), P(0, -1, .2f), P(.34f, .94f, .04f), P(-.78f, .26f, .20f), P(-1, .3f, .2f), -1, .26f, -.26f, 12) },
        /// <summary>Two volleys into the sky: bent far back, the bow steep.</summary>
        Showers = new() { part = Blow.Part.LeadHand,
            coil = M(H(-.06f, .92f), -9, 76, -19, 88, P(.52f, .84f, 0), P(.5f, -.8f, .2f), P(-.84f, .54f, .06f), P(-.3f, 0, .2f), P(-1, -.3f, .4f), SpiritHand.Full, .24f, -.26f, 10),
            hit = M(H(-.04f, .95f), -8, 78, -17, 92, P(.52f, .86f, 0), P(.5f, -.8f, .2f), P(-.64f, .76f, .06f), P(-.70f, -.30f, .34f), P(-1, .1f, .4f), -1, .24f, -.26f, 16) },
        /// <summary>Under Her Wings, with the bow: held flat over her head like a roof.</summary>
        Roofs = new() { part = Blow.Part.LeadHand,
            coil = M(H(-.03f, .86f), 7, 62, 16, 62, P(.44f, -.56f, .12f), P(-.3f, -.8f, -.3f), P(.90f, .26f, .34f), P(.30f, -.50f, .30f), P(-.7f, -.6f, .4f), -1, .20f, -.22f),
            hit = M(H(0, .98f), -4, 66, -12, 66, P(.40f, .88f, .02f), P(.4f, -.6f, -.5f), P(-.94f, .30f, .16f), P(-.46f, .70f, .40f), P(-.8f, .1f, .5f), -1, .16f, -.18f, 14) };

    /// <summary>Which blow of the angel this is.</summary>
    public static Blow Angel(in Fighter.Strike s, bool far) => s.pose switch { "slam" => Slams, "heaven" => far ? Roofs : Covers, "spear" => far ? Showers : Beckons, "rain" => Showers, "cone" => Rounds, "shelter" => Shelters, "taunt" => Beats, _ => null } ?? (far ? Looses : (s.name, s.pose) switch
    {
        ("hit1", _) or ("hit4", "snap") => Thrust, ("hit2", _) or ("hit6", "low") => Strikes, ("hit9", _) or ("hit4", _) => Stoops, ("hit3", _) or ("hit6", _) => Lifts, _ => Lunges,
    });
    /// <summary>The arms of the angel over a walk or a run: the shield stays before her, the spear low and level beside her; or the bow.</summary>
    public static Pose Bears(Pose run, bool far)
    {
        var p = Pose.Mix(run, run, 0); float swing = run.rear.x; p.aim = 1; p.open = 0;
        if (far) { p.lead = P(.36f, -.62f, .02f) + P(.08f, .03f) * run.lead.x; p.leadElbow = P(-.6f, -.7f, -.3f); p.staff = P(.76f, .62f, .16f).normalized; p.both = 0; return p; }
        p.lead = P(.50f, -.30f, -.04f) + P(.06f, .03f) * run.lead.x; p.leadElbow = P(-.3f, -1, -.2f); p.palm = P(.97f, .04f, .22f); p.ward = 1; p.rear = P(-.16f, -.58f, .42f) + P(.10f, .03f) * swing; p.rearElbow = P(-1, .1f, .5f); p.staff = P(.93f, .34f + .04f * swing, .12f).normalized;
        return p;
    }

    // ---------------------------------------------------------------- Mor

    public static readonly Pose
        MorStands = M(H(-.01f, .945f), 0, 60, 0, 64, P(.78f, -.20f, .04f), P(0, -1, .1f), P(.22f, 1, .20f), P(.40f, -.1f, .2f), P(-.8f, -.5f, .5f), .02f, .18f, -.18f),
        MorSinks = M(H(-.01f, .925f), 0, 60, 1, 65, P(.77f, -.24f, .04f), P(0, -1, .1f), P(.25f, 1, .20f), P(.40f, -.1f, .2f), P(-.8f, -.5f, .5f), .02f, .18f, -.18f, 9),
        /// <summary>The bow across before her.</summary>
        MorBlocks = M(H(-.08f, .86f), 0, 56, 2, 54, P(.66f, .04f, .08f), P(-.1f, -1, .1f), P(-.30f, 1, .55f), P(.44f, .10f, .20f), P(-.4f, -1, .4f), -1, .26f, -.32f, 14),
        /// <summary>After the last enemy: both hands behind her back.</summary>
        MorWon = new() { hip = H(0, .975f), pelvis = -1, turn = 66, chest = -2, twist = 66, lead = P(-.30f, -.76f, -.20f), leadElbow = P(-.2f, -.4f, -1), rear = P(-.44f, -.70f, .04f), rearElbow = P(-.5f, -.3f, 1), leadFoot = P(.08f, 0, -.03f), rearFoot = P(-.10f, 0, .05f), leadKnee = P(.9f, 0, .4f), rearKnee = P(.5f, 0, .9f), leadHeel = 6, open = .6f };

    public static readonly Blow
        /// <summary>One calm shot: the arm out, the string to her cheek, the hand springs open.</summary>
        Shot = new()
        {
            part = Blow.Part.LeadHand,
            coil = M(H(-.05f, .92f), -1, 74, -3, 86, P(1, .06f, 0), P(0, -1, .2f), P(.02f, 1, .12f), P(-.1f, .1f, .2f), P(-1, .15f, .3f), SpiritHand.Full, .24f, -.24f),
            hit = M(H(-.03f, .92f), 1, 76, 0, 92, P(1, .06f, 0), P(0, -1, .2f), P(.22f, 1, .10f), P(-.62f, .14f, .26f), P(-1, .3f, .3f), -1, .24f, -.24f, 10),
        },
        /// <summary>Somebody is too close: she pushes him off with the bow.</summary>
        Shove = new()
        {
            part = Blow.Part.LeadHand,
            coil = M(H(-.12f, .88f), 0, 44, 2, 32, P(.34f, -.04f, .14f), P(-.7f, -.7f, .1f), P(-.10f, 1, .30f), P(.36f, -.1f, .20f), P(-.7f, -.7f, .4f), -1, .24f, -.32f, 12),
            hit = M(H(.10f, .88f), 6, 70, 9, 78, P(1, .02f, 0), P(0, -1, .1f), P(.10f, 1, .16f), P(-.36f, -.40f, .30f), P(-1, -.1f, .4f), -1, .38f, -.36f, 26),
        },
        /// <summary>The arrow that marks: down on one knee, drawn further and held.</summary>
        Marks = new()
        {
            part = Blow.Part.LeadHand,
            coil = M(H(-.08f, .70f), 4, 78, 4, 92, P(1, .04f, 0), P(0, -1, .2f), P(-.12f, 1, .16f), P(-.1f, .1f, .2f), P(-1, .1f, .3f), SpiritHand.Full, .36f, -.36f, 44),
            hit = M(H(-.05f, .72f), 5, 80, 6, 98, P(1, .05f, 0), P(0, -1, .2f), P(.40f, .90f, .12f), P(-.80f, .10f, .22f), P(-1, .2f, .3f), -1, .36f, -.36f, 46),
        },
        /// <summary>The dark arrow that calls her sister down: bent far back, one arrow to the sky, and she looks after it.</summary>
        Calls = new()
        {
            part = Blow.Part.LeadHand,
            coil = M(H(-.10f, .84f), -9, 76, -18, 88, P(.72f, .70f, 0), P(.5f, -.8f, .2f), P(-.66f, .74f, .12f), P(-.3f, 0, .2f), P(-1, -.3f, .4f), SpiritHand.Full, .30f, -.34f, 14),
            hit = M(H(-.02f, .96f), -4, 72, -10, 76, P(.60f, .82f, .04f), P(.4f, -.8f, .1f), P(-.30f, .95f, .10f), P(-.50f, .40f, .44f), P(-.9f, 0, .5f), -1, .20f, -.22f, 14),
        },
        /// <summary>The second and the third volley: the bow leans to the other side, then lies nearly level.</summary>
        Volley2 = new()
        {
            part = Blow.Part.LeadHand,
            coil = M(H(-.07f, .86f), -4, 72, -9, 80, P(.80f, .58f, 0), P(.4f, -.9f, .2f), P(-.44f, .72f, -.52f), P(-.3f, 0, .2f), P(-1, -.2f, .4f), SpiritHand.Full, .28f, -.30f, 14),
            hit = M(H(-.04f, .88f), -3, 74, -7, 86, P(.80f, .60f, 0), P(.4f, -.9f, .2f), P(-.24f, .82f, -.50f), P(-.66f, -.10f, .32f), P(-1, .1f, .4f), -1, .28f, -.30f, 18),
        },
        Volley3 = new()
        {
            part = Blow.Part.LeadHand,
            coil = M(H(-.10f, .78f), 0, 74, -4, 84, P(.88f, .44f, 0), P(.3f, -1, .2f), P(-.30f, .60f, .74f), P(-.3f, 0, .2f), P(-1, -.1f, .4f), SpiritHand.Full, .32f, -.36f, 22),
            hit = M(H(.00f, .82f), 1, 76, -1, 92, P(.90f, .44f, 0), P(.3f, -1, .2f), P(.00f, .78f, .62f), P(-.80f, .06f, .24f), P(-1, .2f, .3f), -1, .34f, -.36f, 28),
        },
        /// <summary>The first volley: one arrow, far up; many come down again.</summary>
        Skyward = new()
        {
            part = Blow.Part.LeadHand,
            coil = M(H(-.07f, .90f), -7, 74, -15, 84, P(.66f, .74f, 0), P(.5f, -.8f, .2f), P(-.72f, .68f, .10f), P(-.3f, 0, .2f), P(-1, -.3f, .4f), SpiritHand.Full, .24f, -.26f, 10),
            hit = M(H(-.05f, .92f), -6, 76, -13, 88, P(.66f, .74f, 0), P(.5f, -.8f, .2f), P(-.52f, .84f, .10f), P(-.60f, -.34f, .30f), P(-1, .1f, .4f), -1, .24f, -.26f, 14),
        };

    /// <summary>Which of Mor's blows this is.</summary>
    public static Blow Mor(in Fighter.Strike s, bool marks) => s.pose switch { "dark" => Calls, "volley2" => Volley2, "volley3" => Volley3, _ => null } ?? (s.art == Fighter.Art.Call ? Skyward : s.art == Fighter.Art.Bolt ? marks ? Marks : Shot : Shove);

    /// <summary>Standing there outside a fight: 0 to 1 is one breath.</summary>
    public static Pose Stands(bool eva, float breath, Pose into) => eva ? Pose.Mix(EvaStands, EvaSinks, breath, into) : Pose.Mix(MorStands, MorSinks, breath, into);

    // ---------------------------------------------------------------- on the way

    public static readonly Pose
        EvaDips = E(H(-.10f, .76f), 10, 54, 18, 54, P(.18f, -.50f, -.22f), P(-.9f, -.3f, -.4f), P(-.62f, -.10f, -.78f), P(-.46f, -.56f, .36f), P(-1, 0, .5f), P(-.92f, .04f, .40f), .28f, -.32f, 26),
        EvaDarts = Off(E(H(.10f, .76f), 20, 50, 32, 50, P(-.24f, -.46f, -.34f), P(-.9f, .3f, -.5f), P(-.95f, .14f, -.28f), P(-.58f, -.40f, .34f), P(-.9f, .3f, .5f), P(-.96f, .16f, .24f), .34f, -.44f, 48)),
        MorDips = M(H(-.08f, .80f), 8, 58, 14, 60, P(.44f, -.46f, .08f), P(-.4f, -.9f, 0), P(.78f, .58f, .20f), P(-.36f, -.50f, .30f), P(-1, 0, .4f), -1, .24f, -.30f, 22),
        MorDarts = Off(M(H(.08f, .82f), 14, 54, 24, 56, P(.40f, -.50f, .06f), P(-.5f, -.8f, -.1f), P(.86f, .46f, .20f), P(-.60f, -.44f, .26f), P(-.9f, .3f, .4f), -1, .32f, -.44f, 46));
    public static readonly Pose
        /// <summary>The angel on the way to a blow: behind the shield, the spear level beside her.</summary>
        AngelSets = A(H(-.08f, .78f), 9, 50, 16, 46, P(.56f, -.06f, .02f), P(-.2f, -1, -.2f), P(1, .08f, .10f), P(-.36f, -.46f, .42f), P(-1, .1f, .5f), P(.99f, .12f, .06f), .30f, -.34f, 24),
        AngelDarts = Off(A(H(.10f, .80f), 18, 46, 28, 40, P(.74f, .02f, .00f), P(-.1f, -1, -.2f), P(1, .02f, .06f), P(-.40f, -.34f, .40f), P(-1, .2f, .5f), P(.99f, .06f, .06f), .36f, -.44f, 46));
    /// <summary>Both feet leave the floor a little, the stride stays small under the skirt.</summary>
    static Pose Off(Pose p) { p.leadFoot.y = .10f; p.rearFoot.y = .16f; p.leadHeel = -8; return p; }
    /// <summary>The way to a blow: down (0 to 1), off along the floor (0 to 1), then drawn up for the blow already (0 to 1).</summary>
    public static Pose Darts(Pose from, bool eva, bool angel, float down, float off, float halt, Pose coil)
    {
        static float S(float t) => Mathf.SmoothStep(0, 1, t); Pose dips = angel ? AngelSets : eva ? EvaDips : MorDips, darts = angel ? AngelDarts : eva ? EvaDarts : MorDarts; if (down < 1) return Pose.Mix(from, dips, S(down)); if (halt <= 0 || coil == null) return Pose.Mix(dips, darts, S(off));
        var stop = Pose.Mix(coil, coil, 0); stop.hip = H(-.06f, .87f); stop.leadFoot = P(.30f, 0, -.05f); stop.leadHeel = -6; return Pose.Mix(darts, stop, S(halt));
    }

    /// <summary>Over the common walk or run: Eva lets both blades trail behind her, Mor carries the bow low beside her. The free arm swings as it did.</summary>
    public static Pose Carried(Pose run, bool eva)
    {
        var p = Pose.Mix(run, run, 0); float swing = run.rear.x; p.aim = 1;
        if (eva) { p.lead = P(-.10f, -.52f, -.28f) + P(.14f, .04f) * run.lead.x; p.leadElbow = P(-1, 0, -.5f); p.palm = P(-.88f, .04f + .05f * run.lead.x, -.42f).normalized; p.ward = 1; p.rear = P(-.50f, -.60f, .34f) + P(.10f, .03f) * swing; p.rearElbow = P(-1, .1f, .5f); p.staff = P(-.90f, .02f + .05f * swing, .42f).normalized; p.open = 0; }
        else { p.lead = P(.34f, -.62f, .02f) + P(.10f, .03f) * run.lead.x; p.leadElbow = P(-.6f, -.7f, -.3f); p.staff = P(.80f, .56f, .20f).normalized; p.both = 0; }
        return p;
    }
    /// <summary>Over the common dodge: the arms of her guard, so the weapons stay with her.</summary>
    public static Pose Slips(Pose dodge, Pose guard) => dodge.Armed(guard);
}
