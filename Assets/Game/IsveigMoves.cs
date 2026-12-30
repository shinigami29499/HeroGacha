using UnityEngine;

/// <summary>Isveig's own key poses: a calm fighter with two heavy axes. She stands low and open, one axe before her and one drawn back; every blow is swung from the hips with the whole weight of the head behind it, and one axe goes back while the other comes.
/// Both hands hold the same, so every pose stands here once and is mirrored by itself. Counted as in Poses.cs: x to the enemy, y up, z to the viewer; leadAxe and rearAxe are where the heads point.</summary>
public static class IsveigMoves
{
    static Vector2 H(float x, float y) => new(x, y);
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);

    static Pose A(Vector2 hip, float pelvis, float turn, float chest, float twist, Vector3 lead, Vector3 leadElbow, Vector3 leadAxe, Vector3 rear, Vector3 rearElbow, Vector3 rearAxe, float front, float back, float heel = 10, float roll = 0) => new()
    {
        hip = hip, pelvis = pelvis, turn = turn, chest = chest, twist = twist, roll = roll, lead = lead, leadElbow = leadElbow, leadAxe = leadAxe.normalized, rear = rear, rearElbow = rearElbow, rearAxe = rearAxe.normalized,
        leadFoot = P(front, 0, -.08f), rearFoot = P(back, 0, .10f), rearHeel = heel, leadKnee = P(1, 0, .22f), rearKnee = P(.35f, 0, 1),
    };
    static Pose But(Pose p, System.Action<Pose> more) { var q = Pose.Mix(p, p, 0); more(q); return q; }
    static float S(float a, float b, float t) => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(a, b, t));

    // ---------------------------------------------------------------- standing

    public static readonly Pose
        Stance = A(H(-.02f, .87f), 2, 50, 4, 46, P(.50f, -.52f, -.06f), P(-.3f, -1, -.3f), P(.82f, .42f, -.38f), P(-.36f, -.64f, .40f), P(-.9f, -.2f, .5f), P(-.84f, -.10f, .50f), .34f, -.33f),
        Low = But(Stance, p => { p.hip = H(-.01f, .845f); p.chest = 6; p.lead += P(.01f, -.03f); p.rear += P(0, -.03f); p.rearHeel = 13; }),
        /// <summary>Struck: the chest is thrown back and the heavy heads swing out. Folded: a blow into the belly. Totters: the axes drag her down before she stands again.</summary>
        Struck = But(A(H(-.17f, .82f), -10, 60, -30, 64, P(.58f, .10f, -.40f), P(-.1f, -.8f, -.6f), P(.45f, .78f, -.44f), P(-.40f, -.10f, .74f), P(-.6f, -.7f, .4f), P(-.42f, .52f, .74f), .38f, -.42f, 14), p => p.leadHeel = -16),
        Folded = A(H(-.24f, .76f), 20, 52, 46, 48, P(.44f, -.62f, .02f), P(.2f, -.4f, -.9f), P(.78f, -.42f, -.46f), P(.22f, -.70f, .44f), P(-.7f, -.2f, .7f), P(.40f, -.36f, .84f), .26f, -.46f, 26),
        Totters = A(H(-.12f, .80f), 5, 54, 18, 50, P(.44f, -.66f, -.10f), P(-.1f, -1, -.4f), P(.72f, -.56f, -.40f), P(-.20f, -.74f, .42f), P(-.8f, -.4f, .5f), P(-.42f, -.52f, .74f), .32f, -.46f, 28),
        /// <summary>Both shafts crossed before her.</summary>
        Shields = A(H(-.12f, .78f), 6, 54, 12, 50, P(.62f, .02f, .16f), P(.1f, -1, -.5f), P(-.10f, .84f, .52f), P(.58f, -.06f, .02f), P(-.1f, -1, .6f), P(.16f, .84f, -.50f), .34f, -.46f, 24),
        /// <summary>No cheer: she stands up straight, sets one head down beside her and lays the other axe over her shoulder.</summary>
        Won = A(H(-.02f, .965f), -2, 60, -3, 56, P(.50f, -.74f, -.20f), P(-.4f, -.8f, -.4f), P(.66f, -.68f, -.32f), P(-.26f, .84f, .30f), P(-.8f, -.1f, .5f), P(-.36f, .88f, .30f), .19f, -.17f, 5);

    // ---------------------------------------------------------------- blows

    /// <summary>The rear axe comes down across her from behind the shoulder.</summary>
    static readonly Blow Cleaves = new()
    {
        part = Blow.Part.RearHand, swing = 150,
        coil = A(H(-.14f, .80f), -6, 78, -14, 100, P(.62f, -.14f, -.10f), P(-.1f, -1, -.3f), P(.72f, .54f, -.42f), P(-.42f, .66f, .40f), P(-.8f, .1f, .7f), P(-.80f, .54f, .26f), .36f, -.48f, 12),
        way = A(H(.06f, .76f), 6, 50, 6, 44, P(.20f, -.45f, -.40f), P(-.7f, -.6f, -.4f), P(.30f, -.20f, -.92f), P(.40f, .80f, .36f), P(-.3f, .2f, 1), P(.24f, .95f, .20f), .56f, -.56f, 34),
        hit = A(H(.26f, .67f), 16, 24, 30, -10, P(-.52f, -.44f, -.40f), P(-.9f, .1f, -.5f), P(-.72f, .02f, -.70f), P(.88f, -.26f, -.04f), P(.1f, -.4f, 1), P(.92f, -.36f, -.12f), .66f, -.66f, 50),
    };
    /// <summary>The front axe swings up and out from across her knees, like the back of a hand.</summary>
    static readonly Blow Reaps = new()
    {
        part = Blow.Part.LeadHand, swing = -66,
        coil = A(H(-.04f, .68f), 14, 26, 24, -12, P(.34f, -.62f, .36f), P(-.2f, -.8f, .6f), P(.16f, -.16f, .97f), P(.30f, -.42f, .50f), P(-.2f, -.8f, .8f), P(.62f, .20f, .76f), .46f, -.52f, 30),
        way = A(H(.12f, .72f), 8, 56, 8, 52, P(.62f, -.36f, .50f), P(-.2f, -.8f, .3f), P(.50f, -.14f, .86f), P(-.10f, -.52f, .62f), P(-.7f, -.5f, .6f), P(-.10f, .10f, .98f), .58f, -.58f, 40),
        hit = A(H(.22f, .74f), 2, 88, -4, 114, P(.92f, .02f, -.18f), P(.1f, -.7f, -.6f), P(.90f, .24f, -.36f), P(-.60f, -.34f, .34f), P(-.9f, .1f, .4f), P(-.90f, -.06f, .42f), .64f, -.62f, 44),
    };
    /// <summary>Both axes over the head, then down with everything she has.</summary>
    static readonly Blow Falls = new()
    {
        part = Blow.Part.RearHand, swing = 172,
        coil = A(H(-.12f, .92f), -12, 62, -30, 64, P(.16f, .88f, -.36f), P(.5f, .1f, -.8f), P(-.34f, .82f, -.46f), P(-.16f, .88f, .40f), P(-.4f, .1f, .9f), P(-.52f, .72f, .46f), .30f, -.42f, 26),
        way = A(H(.06f, .80f), 6, 56, 8, 58, P(.56f, .78f, -.18f), P(.5f, .1f, -.8f), P(.50f, .84f, -.20f), P(.46f, .80f, .26f), P(.1f, .1f, .9f), P(.50f, .84f, .20f), .56f, -.54f, 36),
        hit = A(H(.18f, .52f), 32, 52, 54, 52, P(.82f, -.46f, -.20f), P(.2f, -.2f, -1), P(.88f, -.38f, -.28f), P(.78f, -.50f, .22f), P(-.1f, -.2f, 1), P(.88f, -.38f, .28f), .60f, -.60f, 50),
    };
    /// <summary>She lets the rear axe run out on its chain and swings it round before her (Whirls, below, says where it is).</summary>
    static readonly Blow Slings = new()
    {
        part = Blow.Part.RearHand, swing = -90,
        coil = A(H(-.14f, .74f), 4, 94, 8, 126, P(.56f, -.24f, -.06f), P(-.1f, -1, -.3f), P(.76f, .46f, -.44f), P(-.76f, -.10f, .46f), P(-.8f, -.5f, .3f), P(-.90f, .06f, .42f), .40f, -.52f, 14),
        way = A(H(.02f, .74f), 4, 62, 6, 56, P(.30f, -.46f, -.40f), P(-.6f, -.7f, -.4f), P(.30f, .10f, -.94f), P(.06f, .02f, .98f), P(-.4f, -.7f, .3f), P(.10f, .04f, .98f), .52f, -.54f, 34),
        hit = A(H(.12f, .70f), 8, 22, 10, -26, P(-.58f, -.40f, -.36f), P(-.9f, -.1f, -.4f), P(-.80f, .10f, -.58f), P(.90f, .02f, .02f), P(.1f, -.6f, .8f), P(.98f, .06f, -.10f), .56f, -.60f, 44),
    };
    /// <summary>The leap: off both feet with the axes behind her, bent back like a bow in the air, both heads down as she comes to the floor.</summary>
    static readonly Blow Dives = new()
    {
        part = Blow.Part.RearHand, swing = 168,
        coil = A(H(-.08f, .58f), 20, 52, 38, 50, P(-.36f, -.62f, -.44f), P(-.9f, .1f, -.5f), P(-.86f, -.02f, -.50f), P(-.48f, -.56f, .46f), P(-.9f, .1f, .5f), P(-.86f, -.02f, .50f), .34f, -.42f, 40),
        way = Airs(A(H(.02f, .98f), -14, 58, -34, 60, P(.02f, .94f, -.20f), P(.5f, .1f, -.8f), P(-.66f, .66f, -.36f), P(-.20f, .90f, .28f), P(-.3f, .1f, .9f), P(-.74f, .60f, .30f), 0, 0), P(.10f, -.50f, -.06f), P(-.62f, -.44f, .12f), 50),
        hit = Airs(A(H(.10f, .84f), 24, 54, 44, 52, P(.86f, -.32f, -.20f), P(.3f, -.2f, -1), P(.90f, -.32f, -.28f), P(.82f, -.36f, .22f), P(.1f, -.2f, 1), P(.90f, -.32f, .28f), 0, 0), P(.36f, -.62f, -.06f), P(-.34f, -.66f, .12f), 24),
        back = But(Falls.hit, p => { p.hip = H(.10f, .50f); p.leadFoot = P(.46f, 0, -.08f); p.rearFoot = P(-.44f, 0, .12f); }),
    };
    static Pose Airs(Pose p, Vector3 lead, Vector3 rear, float heel) { p.leadFoot = lead; p.rearFoot = rear; p.leadFree = p.rearFree = 1; p.leadHeel = heel; p.rearHeel = heel + 14; p.leadKnee = P(1, .3f, .2f); p.rearKnee = P(1, -.1f, .4f); return p; }

    /// <summary>Her own wind-up and follow-through (owner, 30 December 2026): the whole back goes into drawing the heads, and after the blow their weight drags her on round and down before she heaves them back. The hit itself is as before.</summary>
    static IsveigMoves()
    {
        foreach (var b in new[] { Cleaves, Reaps, Falls, Slings })
        {
            float side = b.hit.twist >= b.coil.twist ? 1 : -1; var c = b.coil; c.twist -= side * 24; c.turn -= side * 12; c.hip.y -= .07f; c.hip.x -= .05f;
        }
        // The heads go where they read from far off: straight up behind her, far out low, and both as high as they reach.
        { var c = Cleaves.coil; c.chest = -26; c.rear = P(-.30f, .88f, .36f); c.rearAxe = P(-.92f, .20f, .34f).normalized; c.lead = P(.90f, .04f, -.16f); }
        { var c = Reaps.coil; c.chest = 36; c.hip.y = .58f; c.lead = P(.06f, -.70f, .44f); c.leadAxe = P(-.50f, -.20f, .84f).normalized; c.rear = P(-.10f, .40f, .66f); }
        { var c = Falls.coil; c.hip.y = 1.0f; c.chest = -42; c.pelvis = -18; c.lead = P(-.14f, .96f, -.26f); c.rear = P(-.34f, .90f, .30f); c.leadAxe = P(-.90f, .20f, -.38f).normalized; c.rearAxe = P(-.94f, .10f, .34f).normalized; c.leadHeel = c.rearHeel = 36; }
        { var c = Slings.coil; c.chest = -14; c.rear = P(-.90f, .28f, .34f); }
        Cleaves.wide = But(Cleaves.hit, p => { p.hip = H(.28f, .56f); p.chest = 46; p.twist = -40; p.turn = 8; p.rear = P(.30f, -.72f, -.56f); p.rearElbow = P(.1f, -.4f, 1); p.rearAxe = P(-.30f, -.62f, -.72f).normalized; p.lead = P(-.70f, -.20f, -.46f); p.leadAxe = P(-.90f, .34f, -.30f).normalized; });
        Reaps.wide = But(Reaps.hit, p => { p.hip = H(.20f, .86f); p.chest = -18; p.twist = 140; p.turn = 108; p.lead = P(.20f, .66f, -.56f); p.leadAxe = P(-.50f, .72f, -.48f).normalized; p.rear = P(-.74f, -.44f, .30f); p.rearHeel = 62; });
        Falls.wide = But(Falls.hit, p => { p.hip = H(.20f, .40f); p.pelvis = 40; p.chest = 66; p.lead = P(.66f, -.72f, -.22f); p.leadAxe = P(.70f, -.66f, -.28f).normalized; p.rear = P(.62f, -.76f, .22f); p.rearAxe = P(.70f, -.66f, .28f).normalized; });
    }

    /// <summary>The blow of this name in her attacks (Axes1, Axes2 and Vault, Hero.cs and HeroFrost.cs).</summary>
    public static Blow For(string name) => name switch { "hit9" => Cleaves, "hit2" => Reaps, "hit8" => Falls, "hit6" => Slings, "hit3" => Dives, _ => Cleaves };
    /// <summary>The axe flies round on its chain in this blow.</summary>
    public static bool Flings(string name) => name == "hit6";

    // ---------------------------------------------------------------- on the way

    /// <summary>Over a walk or a run: both axes trail beside her, swinging a little with the step.</summary>
    static readonly Pose Trails = A(H(0, .9f), 0, 0, 0, 0, P(-.30f, -.66f, -.42f), P(-.9f, -.2f, -.5f), P(-.86f, .02f, -.50f), P(-.36f, -.62f, .50f), P(-.9f, -.2f, .5f), P(-.84f, .02f, .54f), 0, 0);
    public static Pose Carried(Pose run, float much = 1)
    {
        var p = run.Armed(Trails); p.lead = Vector3.Lerp(run.lead, Trails.lead, .78f * much); p.rear = Vector3.Lerp(run.rear, Trails.rear, .78f * much); p.leadElbow = Vector3.Lerp(run.leadElbow, Trails.leadElbow, much); p.rearElbow = Vector3.Lerp(run.rearElbow, Trails.rearElbow, much); p.open = 0; p.pelvis += 3; p.chest += 7; p.hip.x += .02f; return p;
    }
    /// <summary>The dash: low and flat, the axes straight behind her.</summary>
    public static readonly Pose Dash = Carried(new Pose { hip = H(.12f, .66f), pelvis = 32, turn = 60, chest = 48, twist = 62, lead = P(-.42f, -.34f, -.46f), rear = P(-.52f, -.28f, .46f), leadFoot = P(.50f, .12f, -.08f), rearFoot = P(-.66f, .20f, .10f), leadHeel = -10, rearHeel = 54, leadKnee = P(1, 0, .2f), rearKnee = P(1, 0, .3f) }, .5f);

    /// <summary>The way to a blow, each share 0 to 1 and more: down on both legs, off, and into the coil of the blow.</summary>
    public static Pose Darts(Pose from, float down, float off, float brakes, Pose coil) => down < 1 ? Pose.Mix(from, Dives.coil, S(0, 1, down)) : brakes <= 0 ? Pose.Mix(Dives.coil, Dash, S(0, 1, off)) : Pose.Mix(Dash, coil, S(0, 1, brakes));
    /// <summary>In a step aside the axes hang low beside her, out of the way of legs and face.</summary>
    public static Pose Slips(Pose p) { var q = p.Armed(Low); q.lead = P(.34f, -.62f, -.24f); q.leadAxe = P(.62f, -.10f, -.78f); return q; }

    // ---------------------------------------------------------------- the skill and the ultimate

    static readonly Pose
        /// <summary>Haul: both axes far back, thrown, and then the whole body against the chains.</summary>
        Draws = A(H(-.18f, .74f), -6, 74, -14, 82, P(.22f, .24f, -.84f), P(-.2f, -.6f, -.9f), P(-.14f, .62f, -.77f), P(-.66f, .36f, .48f), P(-.8f, -.2f, .6f), P(-.86f, .42f, .28f), .40f, -.46f, 8),
        Throws = A(H(.24f, .70f), 14, 54, 24, 52, P(.94f, .06f, -.18f), P(.1f, -.8f, -.6f), P(.98f, .08f, -.16f), P(.90f, .04f, .26f), P(-.1f, -.8f, .6f), P(.98f, .08f, .16f), .64f, -.60f, 44),
        Tugs = But(A(H(-.30f, .62f), -14, 66, -26, 74, P(.38f, -.22f, -.30f), P(-.7f, -.3f, -.7f), P(.86f, .30f, -.40f), P(.04f, -.26f, .56f), P(-.9f, -.1f, .5f), P(.70f, .40f, .60f), .52f, -.50f, 0), p => p.leadHeel = -10),
        /// <summary>Winter's Ring: she gathers, spins with both arms out, jumps and brings both axes down.</summary>
        Gathers = A(H(-.06f, .64f), 10, 40, 18, 18, P(.20f, -.44f, .60f), P(-.2f, -.8f, .6f), P(-.10f, -.10f, .98f), P(-.60f, -.34f, -.10f), P(-.9f, -.4f, .1f), P(-.90f, .10f, -.42f), .34f, -.36f, 20),
        Spins = A(H(0, .78f), 0, 90, -4, 90, P(.94f, .02f, 0), P(.1f, -1, 0), P(1, .06f, 0), P(-.94f, .02f, 0), P(-.1f, -1, 0), P(-1, .06f, 0), .24f, -.24f, 18),
        Rises = Airs(A(H(-.04f, 1.02f), -18, 62, -40, 64, P(.06f, .95f, -.18f), P(.5f, .1f, -.8f), P(-.66f, .66f, -.34f), P(-.18f, .94f, .26f), P(-.3f, .1f, .9f), P(-.72f, .62f, .30f), 0, 0), P(.14f, -.46f, -.06f), P(-.52f, -.50f, .12f), 50),
        Breaks = A(H(.14f, .44f), 38, 54, 64, 54, P(.78f, -.56f, -.22f), P(.2f, -.1f, -1), P(.88f, -.36f, -.30f), P(.74f, -.60f, .24f), P(-.1f, -.1f, 1), P(.88f, -.36f, .30f), .58f, -.58f, 54);

    /// <summary>The same pose turned about the upright line, degrees from the enemy to the viewer; the feet go round with it.</summary>
    static Pose Turned(Pose p, float by)
    {
        float c = Mathf.Cos(by * Mathf.Deg2Rad), s = Mathf.Sin(by * Mathf.Deg2Rad); Vector3 R(Vector3 v) => new(v.x * c - v.z * s, v.y, v.x * s + v.z * c); var q = Pose.Mix(p, p, 0); q.turn += by; q.twist += by;
        q.lead = R(p.lead); q.rear = R(p.rear); q.leadElbow = R(p.leadElbow); q.rearElbow = R(p.rearElbow); q.leadAxe = R(p.leadAxe); q.rearAxe = R(p.rearAxe); q.leadFoot = R(p.leadFoot); q.rearFoot = R(p.rearFoot); q.leadKnee = R(p.leadKnee); q.rearKnee = R(p.rearKnee); return q;
    }

    public const float Let = .13f, Back = .27f;          // the skill, seconds: the axes leave the hands so long after its beginning; they are back so long after they began to pull
    /// <summary>Haul, t seconds after its beginning; pulls: seconds since the axes caught, below 0: not yet.</summary>
    public static Pose Hauls(Pose from, float t, float flies, float pulls, float drags)
    {
        if (pulls < 0) return t < Let ? Pose.Mix(Pose.Mix(from, Draws, S(0, .09f, t)), Throws, Mathf.Pow(Mathf.InverseLerp(.07f, Let + .03f, t), 1.6f)) : Pose.Mix(Pose.Mix(Draws, Throws, Mathf.Pow(Mathf.InverseLerp(.07f, Let + .03f, t), 1.6f)), Throws, S(Let, flies, t));
        return pulls < .24f ? Pose.Mix(Throws, Tugs, 1 - Mathf.Pow(1 - pulls / .24f, 2.6f)) : Pose.Mix(Tugs, Stance, S(.24f, drags + .06f, pulls));
    }

    /// <summary>Degrees she and the axes have gone round, t seconds after the ring began: it gathers speed, goes evenly and runs out in the way up, five whole turns in all.</summary>
    public static float Round(float t, float begins, float each, float turns)
    {
        float w = 360 / each, even = begins + each * turns, run = w * begins / 2 + 360 * turns, left = Mathf.CeilToInt(run / 360) * 360 - run, slows = 2 * left / w;
        return t < begins ? w * t * t / (2 * begins) : t < even ? w * begins / 2 + w * (t - begins) : t < even + slows ? run + w * (t - even) - w * (t - even) * (t - even) / (2 * slows) : 0;
    }
    const float High = .55f;          // how far she leaps before the axes come down, leg lengths
    static Pose Up(Pose p, float much) { p.hip.y += High * much * 1.28f; p.leadFoot.y += High * much * (1 - p.leadFree); p.rearFoot.y += High * much * (1 - p.rearFree); return p; }          // 1.28: Poser takes 78 of a hundred of a rise of the hips; a free foot goes along with them
    /// <summary>Winter's Ring: t as in Round; falls: seconds from the last turn until the axes are down; ends: until she stands.</summary>
    public static Pose Rings(Pose from, float t, float begins, float each, float turns, float falls, float ends)
    {
        float even = begins + each * turns, round = Round(t, begins, each, turns);
        if (t < even) return Turned(Pose.Mix(Pose.Mix(from, Gathers, S(0, begins * .5f, t)), Spins, S(begins * .35f, begins, t)), round);
        float d = t - even, up = falls * .74f; if (d < up) return Up(Turned(Pose.Mix(Spins, Rises, S(falls * .10f, up, d)), round), Mathf.Sin(Mathf.PI / 2 * Mathf.InverseLerp(falls * .30f, up, d)));
        if (d < falls) { float f = Mathf.InverseLerp(up, falls, d); return Up(Pose.Mix(Rises, Breaks, Mathf.Pow(f, 1.5f)), 1 - f * f); }
        return Pose.Mix(Breaks, Stance, S(falls + ends * .30f, falls + ends + .12f, t - even));
    }
}
