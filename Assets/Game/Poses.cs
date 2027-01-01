using System.Collections.Generic;
using UnityEngine;

/// <summary>One key pose, seen from the side: x towards the enemy, y up, z towards the viewer. "Lead" is the side nearer to the enemy; facing left the whole pose is mirrored by itself.
/// Lengths: hips and feet in leg lengths, hands in arm lengths from their own shoulder, so (1, 0, 0) is an arm stretched at the enemy.</summary>
public class Pose
{
    public Vector2 hip = new(0, .9f);                 // middle of the hip joints
    public float pelvis, turn = 55, chest, twist = 45, roll;                                     // lean towards the enemy and degrees the front is turned from the enemy to the viewer, for pelvis and chest; roll: towards the viewer
    public Vector3 lead = new(.5f, .1f, 0), rear = new(.4f, .1f, -.2f);                          // hands
    public Vector3 leadElbow = new(.1f, -1, .3f), rearElbow = new(-.2f, -1, .4f);                // where the elbows point
    public Vector3 leadFoot = new(.35f, 0, -.05f), rearFoot = new(-.35f, 0, .08f);               // from the spot on the floor; free: from the hip joint
    public Vector3 leadKnee = new(1, 0, .25f), rearKnee = new(.7f, 0, .75f);
    public float leadHeel, rearHeel, leadFree, rearFree, open;                                    // degrees the heel is up (free foot: toes stretched); 1 = the foot is in the air; open: hands open instead of fists
    // The healer only (HealerMoves.cs): where the head of her staff points; 1 = the free hand holds the staff too, so far above the other one (metres); 1 = she lies; 1 = the free hand has taken up the robe.
    public Vector3 staff = new(.05f, 1, .02f); public float both, above, lying, hold;
    // Lielle only (LielleMoves.cs, RapierHand.cs): how much her blade points where "staff" says; 0: it follows her forearm.
    public float aim;
    // Amarante only (AmaranteMoves.cs, RapierHand.cs), who also uses staff and aim, "both" for the left fist on the grip and "hold" for the left hand on the scabbard: how far the blade is in the scabbard; up to .3 it only finds the mouth, 1: to the guard.
    public float sheath;
    // Evamor only (EvamorMoves.cs, SpiritHand.cs), who also uses staff and aim for her blade and the upper limb of her bow, and both and above for the hand at the string: where the open leading hand looks with its palm, and how much that counts.
    public Vector3 palm = new(1, 0, 0); public float ward;
    // Isveig only (IsveigMoves.cs, AxeHands.cs): where the heads of her two axes point, that of the leading hand and that of the other; the length says how much that counts, 0: the axe is only carried.
    public Vector3 leadAxe, rearAxe;
    // Solenne only (SolenneMoves.cs, NightHands.cs): where the fingers of each hand point, the length says how much that counts; where the palm looks, zero: by itself, down when she points ahead; 1 = only the first finger is stretched. brow, yawn: how far the leading hand is at her brow or before her mouth.
    public Vector3 leadFingers, rearFingers, leadPalm, rearPalm; public float leadOne, rearOne, brow, yawn;

    /// <summary>The same pose told from the other side: the other foot leads, the viewer stands on the other hand.</summary>
    public Pose Flipped()
    {
        static Vector3 N(Vector3 v) => new(v.x, v.y, -v.z);
        return new Pose { hip = hip, pelvis = pelvis, turn = -turn, chest = chest, twist = -twist, roll = -roll, lead = N(rear), rear = N(lead), leadElbow = N(rearElbow), rearElbow = N(leadElbow), leadFoot = N(rearFoot), rearFoot = N(leadFoot), leadKnee = N(rearKnee), rearKnee = N(leadKnee), leadHeel = rearHeel, rearHeel = leadHeel, leadFree = rearFree, rearFree = leadFree, open = open, staff = N(staff), both = both, above = above, lying = lying, hold = hold, aim = aim, sheath = sheath, palm = N(palm), ward = ward, leadAxe = N(rearAxe), rearAxe = N(leadAxe), leadFingers = N(rearFingers), rearFingers = N(leadFingers), leadPalm = N(rearPalm), rearPalm = N(leadPalm), leadOne = rearOne, rearOne = leadOne, brow = brow, yawn = yawn };
    }

    /// <summary>The same picture with the arms exchanged: whoever holds a blade in one hand keeps it there, and where it was, when the body is mirrored.</summary>
    public Pose Crossed() { var p = Mix(this, this, 0); (p.lead, p.rear, p.leadElbow, p.rearElbow, p.leadAxe, p.rearAxe) = (rear, lead, rearElbow, leadElbow, rearAxe, leadAxe); return p; }

    /// <summary>These legs with the arms of another pose, and what they hold.</summary>
    public Pose Armed(Pose arms) { var p = Mix(this, this, 0); p.lead = arms.lead; p.rear = arms.rear; p.leadElbow = arms.leadElbow; p.rearElbow = arms.rearElbow; p.staff = arms.staff; p.aim = arms.aim; p.palm = arms.palm; p.ward = arms.ward; p.both = arms.both; p.above = arms.above; p.sheath = arms.sheath; p.open = arms.open; p.leadAxe = arms.leadAxe; p.rearAxe = arms.rearAxe; p.leadFingers = arms.leadFingers; p.rearFingers = arms.rearFingers; p.leadPalm = arms.leadPalm; p.rearPalm = arms.rearPalm; p.leadOne = arms.leadOne; p.rearOne = arms.rearOne; p.brow = arms.brow; p.yawn = arms.yawn; return p; }

    /// <summary>A mixture; t over 1 goes past the second pose.</summary>
    public static Pose Mix(Pose a, Pose b, float t) => Mix(a, b, t, new Pose());

    /// <summary>The same, written into a pose the caller owns, so nothing new is made. Only for a mixture that nobody holds on to after it is used.</summary>
    public static Pose Mix(Pose a, Pose b, float t, Pose into)
    {
        float F(float x, float y) => x + (y - x) * t; Vector3 V(Vector3 x, Vector3 y) => x + (y - x) * t;
        Vector3 Arc(Vector3 x, Vector3 y) => t > 1 ? V(x, y) : Vector3.Slerp(x, y, t);            // hands swing, they do not cut through the body
        into.hip = V(a.hip, b.hip); into.pelvis = F(a.pelvis, b.pelvis); into.turn = F(a.turn, b.turn); into.chest = F(a.chest, b.chest); into.twist = F(a.twist, b.twist); into.roll = F(a.roll, b.roll);
        into.lead = Arc(a.lead, b.lead); into.rear = Arc(a.rear, b.rear); into.leadElbow = V(a.leadElbow, b.leadElbow); into.rearElbow = V(a.rearElbow, b.rearElbow);
        into.leadFoot = V(a.leadFoot, b.leadFoot); into.rearFoot = V(a.rearFoot, b.rearFoot); into.leadKnee = V(a.leadKnee, b.leadKnee); into.rearKnee = V(a.rearKnee, b.rearKnee);
        into.leadHeel = F(a.leadHeel, b.leadHeel); into.rearHeel = F(a.rearHeel, b.rearHeel); into.leadFree = Mathf.Clamp01(F(a.leadFree, b.leadFree)); into.rearFree = Mathf.Clamp01(F(a.rearFree, b.rearFree)); into.open = Mathf.Clamp01(F(a.open, b.open));
        float shown = a.aim * (1 - t) + b.aim * t; into.staff = a.aim <= 0 && b.aim <= 0 || shown <= 0 ? V(a.staff, b.staff) : t > 1 || a.aim == b.aim ? V(a.staff, b.staff) : a.staff * (a.aim * (1 - t) / shown) + b.staff * (b.aim * t / shown); into.aim = Mathf.Clamp01(shown);          // a pose that says nothing about the blade has no say in where it points
        into.both = Mathf.Clamp01(F(a.both, b.both)); into.above = F(a.above, b.above); into.lying = Mathf.Clamp01(F(a.lying, b.lying)); into.hold = Mathf.Clamp01(F(a.hold, b.hold)); into.sheath = Mathf.Clamp01(F(a.sheath, b.sheath)); into.palm = V(a.palm, b.palm); into.ward = Mathf.Clamp01(F(a.ward, b.ward)); into.leadAxe = V(a.leadAxe, b.leadAxe); into.rearAxe = V(a.rearAxe, b.rearAxe);
        into.leadFingers = V(a.leadFingers, b.leadFingers); into.rearFingers = V(a.rearFingers, b.rearFingers); into.leadPalm = V(a.leadPalm, b.leadPalm); into.rearPalm = V(a.rearPalm, b.rearPalm); into.leadOne = Mathf.Clamp01(F(a.leadOne, b.leadOne)); into.rearOne = Mathf.Clamp01(F(a.rearOne, b.rearOne)); into.brow = Mathf.Clamp01(F(a.brow, b.brow)); into.yawn = Mathf.Clamp01(F(a.yawn, b.yawn));
        return into;
    }
}

/// <summary>A blow as key poses: drawn back, on the way (may be missing), thrown. part: which body part hits. swing: the blow is swung and comes from 0 below, 90 our side, 180 above, -90 the far side; none: a straight one. back: the pose it comes home through (may be missing): a kick bends its knee again before the foot goes down, a flying knee lands on bent legs; with it the leg is also drawn up calmly before the blow and not torn up.</summary>
public class Blow { public Pose coil, way, hit, back, wide; public Pose[] run; public int at;          // run: a captured blow played in place of the poses above, at: the one that counts (LinCapture.cs)
    public Part part; public float? swing; public bool through, own; public enum Part { LeadHand, RearHand, LeadKnee, RearKnee, LeadFoot, RearFoot } }

/// <summary>All key poses. Drawn after what fighters do in Guilty Gear: hips very low, feet far apart, the chest wrung from one side to the other, one long line from the standing foot into the blow.</summary>
public static partial class Poses
{
    static readonly Dictionary<Blow, Blow> hard = new(); static readonly Dictionary<Pose, Pose> harsh = new();
    /// <summary>The same blow as a critical one: wound up further, hips and shoulders turned further into it, and past the hit the hand sweeps on in the way of the turn (wide). Where and when it hits does not change.</summary>
    public static Blow Hard(Blow b)
    {
        if (hard.TryGetValue(b, out var h)) return h;
        float side = b.hit.twist >= b.coil.twist ? 1 : -1; bool lead = b.part == Blow.Part.LeadHand, rear = b.part == Blow.Part.RearHand;
        Pose Turned(Pose p, float twist, float turn) { var q = Pose.Mix(p, p, 0); q.twist += side * twist; q.turn += side * turn; return q; }
        bool blade = b.hit.aim > 0 || b.hit.leadAxe != Vector3.zero; float draw = blade ? 0 : .30f;          // a blade drawn back like a fist would go through her own dress: there the whole body sinks back instead
        var coil = blade ? Turned(b.coil, 0, -8) : Turned(b.coil, -30, -20); coil.hip += blade ? new Vector2(-.13f, -.08f) : new Vector2(-.08f, -.06f); if (lead) { coil.lead.x -= draw; coil.lead.y -= .06f; } if (rear) { coil.rear.x -= draw; coil.rear.y -= .06f; }
        var hit = blade ? Turned(b.hit, 4, 3) : Turned(b.hit, 14, 10); hit.hip.x += .04f; var wide = blade ? Turned(hit, 12, 8) : Turned(hit, 34, 22); wide.hip += new Vector2(.05f, -.03f);          // a thrust stays in its line; only then the blade is torn out to the side
        if (b.through) return hard[b] = new Blow { coil = coil, way = b.way, hit = hit, back = b.back, wide = Turned(hit, 5, 4), part = b.part, swing = b.swing, through = true, run = b.run, at = b.at };          // a long shaft goes on straight: torn aside, its other half would go through her
        if (b.own) return hard[b] = new Blow { coil = coil, way = b.way, hit = hit, back = b.back, wide = b.wide, part = b.part, swing = b.swing, own = true };          // the long sword has a follow through of its own, and a critical one ends there too
        Vector3 On(Vector3 v) => Quaternion.AngleAxis((blade ? -20 : -48) * side, Vector3.up) * v; if (blade && b.swing == null) wide.staff = Quaternion.AngleAxis(-32 * side, Vector3.up) * wide.staff;
        if (lead) { wide.lead = On(wide.lead).normalized * .97f; wide.leadElbow = On(wide.leadElbow); } if (rear) { wide.rear = On(wide.rear).normalized * .97f; wide.rearElbow = On(wide.rearElbow); }
        if (rear && !blade) { wide.twist -= side * 18; wide.rear = (Quaternion.AngleAxis(-20 * side, Vector3.up) * hit.rear + Vector3.down * .42f).normalized * .97f; }          // the back hand sweeps down across her, not away from us, where it looked like a raised arm
        return hard[b] = new Blow { coil = coil, way = b.way, hit = hit, back = b.back, wide = wide, part = b.part, swing = b.swing, run = b.run, at = b.at };
    }
    static readonly Dictionary<Blow, Pose> past = new();
    /// <summary>Where a punch of bare fists drifts to while it stands: hips and shoulders go on a little in the way of the turn and the weight sinks onto the front foot, so that the blow never freezes. Much less than after a critical one (Hard).</summary>
    public static Pose Past(Blow b)
    {
        if (past.TryGetValue(b, out var p)) return p; float side = b.hit.twist >= b.coil.twist ? 1 : -1; p = Pose.Mix(b.hit, b.hit, 0); bool lead = b.part == Blow.Part.LeadHand; p.twist += (lead ? 13 : 4) * side; p.turn += 8 * side; p.hip += new Vector2(.035f, -.03f); p.rearHeel += 6;
        if (lead) { p.lead = Quaternion.AngleAxis(-16 * side, Vector3.up) * p.lead; p.leadElbow = Quaternion.AngleAxis(-16 * side, Vector3.up) * p.leadElbow; } else p.rear.y -= .16f;          // the back hand would swing away from us, which looks like a raised arm from the high camera: it sinks instead
        return past[b] = p;
    }
    /// <summary>A hurt pose after a critical blow: the same, thrown further out of the stance.</summary>
    public static Pose Harsh(Pose hurt, Pose stance, float much) => harsh.TryGetValue(hurt, out var p) ? p : harsh[hurt] = Pose.Mix(stance, hurt, much);

    static Vector2 H(float x, float y) => new(x, y);

    // The crushing blow over its wind-up, in shares of it: sunk to gather, heaved up, stretched back further and further, off the floor, held still at the top, down.
    const float Sunk_ = .12f, Heaved = .50f, Off_ = .74f, Top_ = .87f, Down_ = .915f;
    public const float SlamAir = .72f;          // how far the feet leave the floor, in the measure of the hips
    /// <summary>The crushing blow of an enemy (owner, 29 December 2026: "the giant monster slam feel no power"). The weight is in the timing: a slow heave, a dead stop high in the air, a fall of a quarter of a second, and a slow way up again.
    /// u: share of the wind-up, the hit is at 1; held: seconds the hit has stood; let: 0..1 of the way back to the stance.</summary>
    public static Pose Slam(Blow b, Pose start, Pose stance, float u, bool landed, float held, float let, out float thrown)
    {
        var load = Pose.Mix(b.coil, b.hit, .5f); load.hip = H(-.12f, .56f); load.chest = 30; load.lead = P(.46f, -.62f, .34f); load.rear = P(-.30f, -.66f, .40f);
        var sunk = Pose.Mix(b.coil, b.hit, 1); sunk.hip = H(.13f, .43f); sunk.pelvis = 42; sunk.chest = 80; sunk.lead = P(.60f, -.70f, .16f); sunk.rear = P(.54f, -.72f, -.08f);          // the body keeps going after the fists have stopped
        if (landed)
        {
            thrown = 1 - Mathf.Clamp01(let * 3);
            var down = Pose.Mix(b.hit, sunk, Mathf.Sin(Mathf.PI / 2 * Mathf.Clamp01(held / .14f))); if (let <= 0) return down;
            // Up slowly: first it pushes itself off the floor with the head still low, then the back comes up.
            var push = Pose.Mix(b.hit, stance, .25f); push.chest = 64; push.lead = b.hit.lead; push.rear = b.hit.rear;
            return let < .55f ? Pose.Mix(down, push, Mathf.SmoothStep(0, 1, let / .55f)) : Pose.Mix(push, stance, Mathf.SmoothStep(0, 1, (let - .55f) / .45f));
        }
        thrown = 0;
        if (u < Sunk_) return Pose.Mix(start, load, Mathf.SmoothStep(0, 1, u / Sunk_));
        if (u < Heaved) return Pose.Mix(load, b.coil, Mathf.SmoothStep(0, 1, (u - Sunk_) / (Heaved - Sunk_)));
        float more = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Heaved, Top_, u)); var top = Pose.Mix(load, b.coil, 1 + .12f * more);
        top.chest -= 12 * more; top.leadHeel += 24 * more; top.rearHeel += 14 * more;
        // Down into the legs before it springs, and long again in the air.
        float gather = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.56f, Off_, u)) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(Off_, .81f, u))); top.hip.y -= .20f * gather; top.leadHeel *= 1 - gather; top.rearHeel *= 1 - gather;
        // Shaking with the strain, more and more, and not at all in the last moment before the fall.
        if (u < Top_) { float shake = Mathf.Sin(u * 190) * 2.6f * more; top.chest += shake; top.twist += shake * .6f; }
        float air = u < Off_ ? 0 : u < Down_ ? Mathf.Sin(Mathf.PI / 2 * Mathf.InverseLerp(Off_, Top_, u)) : 1;
        float fall = Mathf.Pow(Mathf.InverseLerp(Down_, 1, u), 2.2f); thrown = fall;
        var out_ = fall > 0 ? Pose.Mix(top, b.hit, fall) : top;
        // The leap: the whole body leaves the floor, the knees drawn up a little; it comes down with the fists.
        float high = SlamAir * air * (1 - fall); out_.hip.y += high * 1.1f; out_.leadFoot.y += high; out_.rearFoot.y += high * 1.25f;
        return out_;
    }
    static Vector3 P(float x, float y, float z = 0) => new(x, y, z);

    // Victory (owner, 29 December 2026: "have victory pose for each char and monster diff"). Lielle, Eva, Mor and Celestia have theirs with their moves.
    /// <summary>Lin: no cheer. Feet together, both fists set against each other before her chest, one slow breath after the other.</summary>
    public static Pose Salute(float t, Pose into)
    {
        var p = new Pose { hip = H(-.02f, .97f), turn = 58, chest = 5 + 1.5f * Mathf.Sin(t * 2), twist = 56, lead = P(.28f, -.03f, .46f), rear = P(.34f, -.07f, .36f), leadElbow = P(.7f, -.7f, -.4f), rearElbow = P(-.7f, -.7f, .4f), leadFoot = P(.13f, 0, -.05f), rearFoot = P(-.13f, 0, .07f), leadKnee = P(.9f, 0, .4f), rearKnee = P(.5f, 0, .9f) };
        return Pose.Mix(p, p, 0, into);
    }

    /// <summary>An enemy over a fallen party, each kind in its own way (Design/unquiet). t: seconds, for the rhythm.</summary>
    public static Pose Gloat(string kind, Pose stance, float t, Pose into)
    {
        var a = Pose.Mix(stance, stance, 0); var b = Pose.Mix(stance, stance, 0); float way;
        switch (kind)
        {
            case "shield":          // the shield set down before it, the other fist knocking on it
                a.lead = b.lead = P(.52f, -.58f, -.02f); a.hip = b.hip = H(-.02f, .93f); a.chest = -12; b.chest = 14; a.rear = P(.02f, .86f, .42f); b.rear = P(.56f, -.40f, -.12f); a.rearElbow = P(-1, 0, .6f);
                way = Mathf.Pow(.5f + .5f * Mathf.Sin(t * 9), 3); break;
            case "caster":          // arms spread, one open hand rising while the other sinks, the body swaying with them
                a.hip = b.hip = H(0, .97f); a.lead = P(.88f, .10f, -.15f); b.lead = P(.55f, .76f, -.15f); a.rear = P(-.55f, .76f, .20f); b.rear = P(-.88f, .10f, .20f); a.leadElbow = b.leadElbow = P(.2f, -1, -.2f); a.rearElbow = b.rearElbow = P(-.2f, -1, .2f); a.chest = b.chest = -10; a.roll = -7; b.roll = 7; a.open = b.open = 1;
                way = .5f + .5f * Mathf.Sin(t * 2.6f); break;
            case "giant":           // beats its chest, one fist after the other
                a.hip = b.hip = H(-.04f, .90f); a.chest = b.chest = -22; a.lead = P(.12f, -.30f, .20f); b.lead = P(.42f, -.04f, -.80f); a.rear = P(.42f, -.04f, .80f); b.rear = P(.12f, -.30f, -.20f); a.leadElbow = b.leadElbow = P(0, -.2f, -1); a.rearElbow = b.rearElbow = P(0, -.2f, 1); a.twist = 44; b.twist = 68;
                way = Mathf.SmoothStep(0, 1, .5f + .8f * Mathf.Sin(t * 11)); break;
            case "eldest":          // its one arm straight up, and then nothing moves but its breath
                a.hip = b.hip = H(0, .97f); a.lead = b.lead = P(.12f, .97f, -.18f); a.rear = b.rear = P(.12f, .97f, .18f); a.leadElbow = b.leadElbow = P(1, 0, -.2f); a.rearElbow = b.rearElbow = P(1, 0, .2f); a.chest = -8; b.chest = -14;
                way = .5f + .5f * Mathf.Sin(t * 1.6f); break;
            case "eater":           // full: leaning back, both hands under the lights in its belly, rocking
                a.hip = H(-.02f, .84f); b.hip = H(.04f, .90f); a.chest = -10; b.chest = -24; a.pelvis = b.pelvis = -6; a.turn = b.turn = 40; a.twist = b.twist = 36; a.lead = b.lead = P(.40f, -.66f, -.30f); a.rear = b.rear = P(.40f, -.66f, .30f);
                way = .5f + .5f * Mathf.Sin(t * 3.2f); break;
            default:                // the fighter: both blades flung up and apart, the chest thrown out, a roar that shakes it
                a.hip = b.hip = H(0, .82f); a.chest = -24; b.chest = -34; a.lead = b.lead = P(.62f, .72f, -.10f); a.rear = b.rear = P(-.70f, .62f, .16f); a.leadElbow = b.leadElbow = P(.6f, -.6f, -.4f); a.rearElbow = b.rearElbow = P(-.6f, -.6f, .4f); a.leadFoot = b.leadFoot = P(.46f, 0, -.12f); a.rearFoot = b.rearFoot = P(-.46f, 0, .12f);
                way = .5f + .5f * Mathf.Sin(t * 13); break;
        }
        return Pose.Mix(a, b, way, into);
    }

    public static readonly Pose
        Guard = new() { hip = H(-.02f, .88f), pelvis = 1, turn = 50, chest = 1, twist = 52, lead = P(.66f, .10f, .22f), leadElbow = P(.05f, -1, .25f), rear = P(.34f, -.02f, .40f), rearElbow = P(-.35f, -1, .55f), leadFoot = P(.38f, 0, -.12f), rearFoot = P(-.36f, 0, .10f), rearHeel = 14, leadKnee = P(1, 0, .22f), rearKnee = P(.18f, 0, 1) },
        Sink = new() { hip = H(-.01f, .82f), pelvis = 1, turn = 54, chest = 1, twist = 57, lead = P(.64f, .04f, .22f), leadElbow = P(.05f, -1, .25f), rear = P(.34f, -.07f, .40f), rearElbow = P(-.35f, -1, .55f), leadFoot = P(.38f, 0, -.12f), rearFoot = P(-.36f, 0, .10f), rearHeel = 20, leadHeel = 3, leadKnee = P(1, 0, .22f), rearKnee = P(.18f, 0, 1) },
        // Dome: as tall as in the stance (the middle of Guard and Sink), one open palm at the enemy, the other raised behind.
        Dome = new() { hip = H(0, .85f), pelvis = 4, turn = 80, chest = 9, twist = 78, lead = P(.90f, .20f, .15f), rear = P(-.72f, .52f, .2f), leadElbow = P(0, -1, .2f), rearElbow = P(-.3f, -1, .1f), leadFoot = P(.42f, 0, 0), rearFoot = P(-.42f, 0, .04f), rearHeel = 10, leadKnee = P(1, 0, .5f), rearKnee = P(-.4f, 0, .9f), open = 1 },
        Cover = new() { hip = H(-.14f, .74f), pelvis = 10, turn = 50, chest = 18, twist = 40, lead = P(.74f, 0, .12f), leadElbow = P(.10f, -1, -.45f), rear = P(.66f, -.16f, .04f), rearElbow = P(.15f, -1, .65f), leadFoot = P(.34f, 0), rearFoot = P(-.52f, 0, .08f), rearHeel = 34 },
        // Hit in the face: head and chest thrown back, arms left hanging in front. Then the stagger.
        Reel = new() { hip = H(-.18f, .80f), pelvis = -16, turn = 60, chest = -44, twist = 66, roll = 8, lead = P(.72f, -.28f, .15f), rear = P(.45f, -.42f, .5f), leadElbow = P(-.2f, -1, .6f), rearElbow = P(-.4f, -.8f, .8f), leadFoot = P(.44f, 0), rearFoot = P(-.44f, 0, .12f), leadHeel = -22, rearHeel = 20, open = .6f },
        Totter = new() { hip = H(-.12f, .78f), pelvis = 6, turn = 55, chest = 22, twist = 50, roll = 6, lead = P(.32f, -.62f, .1f), rear = P(.18f, -.66f, .2f), leadFoot = P(.30f, 0), rearFoot = P(-.50f, 0, .12f), rearHeel = 34, open = .5f },
        // Hit in the belly: folded over the blow.
        Fold = new() { hip = H(-.30f, .74f), pelvis = 26, turn = 50, chest = 66, twist = 46, lead = P(.30f, -.72f, .1f), rear = P(.44f, -.62f, -.1f), leadElbow = P(.6f, .2f, .8f), rearElbow = P(-.6f, .2f, .8f), leadFoot = P(.20f, 0), rearFoot = P(-.50f, 0, .10f), rearHeel = 26, leadHeel = 24, open = .4f },
        Daze = new() { hip = H(-.04f, .82f), pelvis = 4, turn = 62, chest = 24, twist = 60, lead = P(.16f, -.88f, .1f), rear = P(.02f, -.90f, .2f), leadFoot = P(.26f, 0), rearFoot = P(-.30f, 0, .10f), leadKnee = P(.6f, 0, .8f), open = .7f },
        // Dragged by the cyclone: leaning back against the pull, arms torn forwards, the heels in front.
        Towed = new() { hip = H(-.10f, .78f), pelvis = -18, turn = 60, chest = -30, twist = 62, lead = P(.72f, .30f, .2f), rear = P(.56f, .46f, .4f), leadElbow = P(0, -.6f, 1), rearElbow = P(-.3f, -.4f, 1), leadFoot = P(.50f, .06f), rearFoot = P(.08f, .08f, .1f), leadHeel = -20, rearHeel = 10, leadKnee = P(1, .2f, .3f), rearKnee = P(.8f, 0, .6f), open = 1 },
        // In the air: bent like a bow, arms and legs left behind.
        Flung = new() { hip = H(-.10f, .74f), pelvis = -58, turn = 62, chest = -96, twist = 72, lead = P(.62f, .42f, .3f), rear = P(.30f, .62f, .6f), leadElbow = P(0, .4f, 1), rearElbow = P(-.4f, .4f, 1), leadFoot = P(.86f, .16f), rearFoot = P(.62f, -.40f, .1f), leadFree = 1, rearFree = 1, leadHeel = 40, rearHeel = 40, leadKnee = P(.4f, 1, .2f), rearKnee = P(.4f, 1, .4f), open = 1 },
        // Thrown straight up, to come down on the feet: the hips go first and arms and legs hang after them; at the top they float up; coming down the legs reach for the floor and the arms are still above.
        Lifted = new() { hip = H(.02f, .94f), pelvis = -14, turn = 62, chest = -46, twist = 66, lead = P(.24f, -.90f, .25f), rear = P(-.16f, -.86f, .42f), leadElbow = P(-.4f, -.4f, 1), rearElbow = P(-.8f, -.2f, .7f), leadFoot = P(-.16f, -.95f, .02f), rearFoot = P(-.48f, -.78f, .16f), leadFree = 1, rearFree = 1, leadHeel = 70, rearHeel = 78, leadKnee = P(1, 0, .2f), rearKnee = P(1, -.3f, .6f), open = .8f },
        Floats = new() { hip = H(-.09f, .92f), pelvis = -36, turn = 62, chest = -58, twist = 68, lead = P(.62f, .52f, .40f), rear = P(.10f, .66f, .70f), leadElbow = P(0, -.3f, 1), rearElbow = P(-.6f, 0, 1), leadFoot = P(.80f, -.30f, .02f), rearFoot = P(.40f, -.56f, .20f), leadFree = 1, rearFree = 1, leadHeel = 40, rearHeel = 52, leadKnee = P(.7f, 1, .2f), rearKnee = P(1, .8f, .6f), open = 1 },
        Falls = new() { hip = H(-.02f, .92f), pelvis = 4, turn = 58, chest = 22, twist = 58, lead = P(.44f, .82f, .35f), rear = P(-.06f, .84f, .48f), leadElbow = P(.2f, -.3f, .9f), rearElbow = P(-.5f, -.2f, .8f), leadFoot = P(.22f, -.92f, -.02f), rearFoot = P(-.26f, -.88f, .10f), leadFree = 1, rearFree = 1, leadHeel = 34, rearHeel = 40, leadKnee = P(1, .2f, .3f), rearKnee = P(1, .1f, .6f), open = .8f },
        Cheer = new() { hip = H(-.02f, .97f), pelvis = -1, turn = 66, chest = -2, twist = 62, roll = 1, lead = P(-.30f, -.60f, .05f), leadElbow = P(1, .1f, -.1f), rear = P(-.16f, .97f, .22f), rearElbow = P(-1, 0, .6f), leadFoot = P(.24f, 0, .05f), rearFoot = P(-.12f, 0, 0), leadHeel = 8, leadKnee = P(.9f, 0, .4f) };

    static readonly Dictionary<string, Blow> blows = new()
    {
        // Lead straight: chest closed, then the whole lead side is thrown out.
        ["hit1"] = new()
        {
            part = Blow.Part.LeadHand,
            coil = new() { hip = H(-.14f, .76f), pelvis = 0, turn = 40, chest = 2, twist = 12, lead = P(.10f, -.12f, -.3f), leadElbow = P(-.8f, -.6f, -.2f), rear = P(.45f, .15f, -.1f), leadFoot = P(.30f, 0), rearFoot = P(-.48f, 0, .1f), rearHeel = 18 },
            hit = new() { hip = H(.22f, .68f), pelvis = 12, turn = 82, chest = 20, twist = 104, lead = P(1, .10f, 0), leadElbow = P(0, -1, .2f), rear = P(-.36f, -.05f, .25f), rearElbow = P(-1, .2f, .2f), leadFoot = P(.68f, 0, -.03f), rearFoot = P(-.66f, 0, .08f), rearHeel = 48 },
        },
        // Rear straight: drawn like a bow, then one line from the back heel to the fist.
        ["hit2"] = new()
        {
            part = Blow.Part.RearHand,
            coil = new() { hip = H(-.26f, .66f), pelvis = -8, turn = 85, chest = -16, twist = 108, lead = P(.86f, .16f, .1f), rear = P(-.42f, -.02f, .2f), rearElbow = P(-1, .35f, .1f), leadFoot = P(.52f, 0), rearFoot = P(-.56f, 0, .1f), rearKnee = P(-.3f, 0, 1), leadHeel = -14, open = .0f },
            hit = new() { hip = H(.34f, .58f), pelvis = 18, turn = 14, chest = 36, twist = -28, lead = P(-.80f, -.10f, -.3f), leadElbow = P(-.3f, .8f, -.4f), rear = P(1, .16f, 0), rearElbow = P(0, -.6f, .8f), leadFoot = P(.78f, 0, -.05f), rearFoot = P(-.92f, 0, .1f), rearHeel = 58, rearKnee = P(1, -.2f, .4f) },
        },
        // Rear overhand: comes down over the top.
        ["hit3"] = new()
        {
            part = Blow.Part.RearHand, swing = 165,
            coil = new() { hip = H(-.22f, .80f), pelvis = -10, turn = 80, chest = -26, twist = 104, lead = P(.80f, .05f, .1f), rear = P(-.55f, .55f, .3f), rearElbow = P(-.6f, .3f, .8f), leadFoot = P(.34f, .05f), leadHeel = 10, rearFoot = P(-.50f, 0, .1f), rearKnee = P(-.1f, 0, 1) },
            way = new() { hip = H(.08f, .76f), pelvis = 6, turn = 45, chest = 8, twist = 40, lead = P(.2f, -.4f, -.2f), rear = P(.42f, .84f, .2f), rearElbow = P(-.2f, .5f, 1), leadFoot = P(.62f, 0), rearFoot = P(-.62f, 0, .1f), rearHeel = 36 },
            hit = new() { hip = H(.34f, .58f), pelvis = 26, turn = 16, chest = 52, twist = -30, lead = P(-.70f, .20f, -.3f), leadElbow = P(-.2f, 1, -.3f), rear = P(.96f, .02f, 0), rearElbow = P(-.1f, .8f, .6f), leadFoot = P(.76f, 0, -.05f), rearFoot = P(-.88f, 0, .1f), rearHeel = 58 },
        },
        // Lead hook with a long step, wrung right through.
        ["hit9"] = new()
        {
            part = Blow.Part.LeadHand, swing = -68,
            coil = new() { hip = H(-.10f, .64f), pelvis = 14, turn = 30, chest = 24, twist = -18, roll = 6, lead = P(-.30f, -.30f, -.45f), leadElbow = P(-1, .1f, -.5f), rear = P(.42f, .15f, -.1f), leadFoot = P(.44f, 0), rearFoot = P(-.50f, 0, .1f), rearHeel = 26 },
            way = new() { hip = H(.14f, .64f), pelvis = 8, turn = 62, chest = 10, twist = 50, lead = P(.30f, -.05f, -.85f), leadElbow = P(-.4f, .4f, -1), rear = P(.2f, .05f, .1f), leadFoot = P(.66f, 0), rearFoot = P(-.60f, 0, .1f), rearHeel = 40 },
            hit = new() { hip = H(.24f, .62f), pelvis = 2, turn = 100, chest = 2, twist = 136, roll = -4, lead = P(.88f, .18f, .12f), leadElbow = P(.1f, .5f, -1), rear = P(-.55f, .10f, .2f), rearElbow = P(-.7f, .6f, .4f), leadFoot = P(.68f, 0, -.05f), rearFoot = P(-.70f, 0, .05f), rearHeel = 46, leadHeel = 16, leadKnee = P(.6f, 0, .8f) },
        },
        // Rear uppercut: from a deep crouch up on the toes.
        ["hit8"] = new()
        {
            part = Blow.Part.RearHand, swing = 14,
            coil = new() { hip = H(-.10f, .52f), pelvis = 16, turn = 74, chest = 40, twist = 92, roll = 8, lead = P(.44f, .22f, .1f), rear = P(-.12f, -.78f, .3f), rearElbow = P(-1, .1f, .3f), leadFoot = P(.48f, 0), rearFoot = P(-.46f, 0, .1f), rearHeel = 30 },
            way = new() { hip = H(.12f, .74f), pelvis = 6, turn = 50, chest = 14, twist = 40, lead = P(.1f, -.2f, .1f), rear = P(.62f, -.32f, .2f), rearElbow = P(-.8f, -.8f, .3f), leadFoot = P(.46f, 0), rearFoot = P(-.46f, 0, .1f), rearHeel = 46 },
            hit = new() { hip = H(.22f, 1.02f), pelvis = -6, turn = 26, chest = -26, twist = -20, lead = P(-.50f, -.62f, -.2f), leadElbow = P(-.8f, .2f, -.4f), rear = P(.44f, .86f, 0), rearElbow = P(.6f, -.6f, .5f), leadFoot = P(.30f, 0), leadHeel = 40, rearFoot = P(-.46f, .06f, .08f), rearHeel = 62 },
        },
        // Flying knee.
        ["hit7"] = new()
        {
            part = Blow.Part.RearKnee, swing = 20,
            coil = new() { hip = H(-.14f, .56f), pelvis = 18, turn = 50, chest = 38, twist = 44, lead = P(.66f, .30f, .1f), rear = P(.50f, .30f, -.1f), leadFoot = P(.34f, 0), rearFoot = P(-.56f, 0, .1f), rearHeel = 44, open = .8f },
            hit = new() { hip = H(.22f, 1.02f), pelvis = -20, turn = 34, chest = -6, twist = 24, lead = P(.30f, -.62f, .15f), leadElbow = P(-1, .3f, 0), rear = P(-.46f, -.46f, .3f), rearElbow = P(-1, .5f, .3f), rearFoot = P(.10f, -.40f, 0), rearFree = 1, rearHeel = 46, rearKnee = P(1, .7f, .1f), leadFoot = P(-.50f, -.80f), leadFree = 1, leadHeel = 62, leadKnee = P(1, -.2f, .1f) },
        },
        // Roundhouse: rear leg around at the height of the ribs.
        ["hit6"] = new()
        {
            part = Blow.Part.RearFoot, swing = 62,
            coil = new() { hip = H(-.14f, .74f), pelvis = 6, turn = 80, chest = 22, twist = 96, lead = P(.62f, .10f, .1f), rear = P(-.40f, .30f, .3f), rearElbow = P(-1, 0, .4f), leadFoot = P(.24f, 0), rearFoot = P(-.60f, 0, .14f), rearHeel = 40 },
            way = new() { hip = H(0, .92f), pelvis = -14, turn = 55, chest = -6, twist = 50, lead = P(.10f, -.4f, .1f), rear = P(-.30f, .1f, .4f), leadFoot = P(.04f, 0), leadHeel = 20, rearFoot = P(.10f, -.28f, .50f), rearFree = 1, rearHeel = 40, rearKnee = P(1, .4f, .6f) },
            hit = new() { hip = H(.08f, .95f), pelvis = -36, turn = 30, chest = -56, twist = 34, lead = P(-.62f, -.55f, .1f), leadElbow = P(-.6f, -.4f, .6f), rear = P(-.70f, .34f, .35f), rearElbow = P(-.6f, .7f, .4f), leadFoot = P(.02f, 0), leadHeel = 30, leadKnee = P(.5f, 0, .9f), rearFoot = P(.96f, .24f, 0), rearFree = 1, rearHeel = 58, rearKnee = P(0, 1, .4f) },
        },
        // Snap kick: the lead knee comes up, the foot shoots out to the belly.
        ["snap"] = new()
        {
            part = Blow.Part.LeadFoot,
            coil = new() { hip = H(-.14f, .84f), pelvis = 6, turn = 62, chest = 18, twist = 66, lead = P(.46f, .12f, .15f), rear = P(.34f, .16f, .1f), leadElbow = P(-.3f, -1, .3f), rearElbow = P(-.5f, -1, .3f), leadFoot = P(.30f, -.44f, 0), leadFree = 1, leadHeel = 20, leadKnee = P(1, 1, .1f), rearFoot = P(-.20f, 0, .06f), rearKnee = P(.6f, 0, .8f) },
            hit = new() { hip = H(.12f, .92f), pelvis = -26, turn = 56, chest = -20, twist = 50, lead = P(-.42f, -.62f, .2f), leadElbow = P(-.8f, 0, .5f), rear = P(.36f, .14f, .2f), rearElbow = P(-.4f, -1, .4f), leadFoot = P(.99f, -.04f, 0), leadFree = 1, leadHeel = -14, leadKnee = P(.1f, 1, .1f), rearFoot = P(-.16f, 0, .04f), rearHeel = 26, rearKnee = P(.5f, 0, .9f) },
        },
        // Low kick: the rear leg sweeps down through the thigh.
        ["low"] = new()
        {
            part = Blow.Part.RearFoot, swing = 104,
            coil = new() { hip = H(-.16f, .76f), pelvis = 8, turn = 82, chest = 20, twist = 100, lead = P(.66f, .14f, .1f), rear = P(-.36f, .22f, .3f), rearElbow = P(-1, 0, .4f), leadFoot = P(.30f, 0), rearFoot = P(-.62f, 0, .14f), rearHeel = 44 },
            way = new() { hip = H(.02f, .80f), pelvis = 0, turn = 54, chest = 6, twist = 48, lead = P(.2f, -.2f, .1f), rear = P(-.3f, .1f, .4f), leadFoot = P(.12f, 0), leadHeel = 14, rearFoot = P(.10f, -.62f, .46f), rearFree = 1, rearHeel = 40, rearKnee = P(1, .1f, .7f) },
            hit = new() { hip = H(.12f, .78f), pelvis = -18, turn = 24, chest = -14, twist = 6, lead = P(.30f, .22f, .2f), leadElbow = P(-.2f, -1, .3f), rear = P(-.74f, -.24f, .3f), rearElbow = P(-.7f, .4f, .4f), leadFoot = P(.08f, 0), leadHeel = 22, leadKnee = P(.6f, 0, .8f), rearFoot = P(.86f, -.46f, 0), rearFree = 1, rearHeel = 56, rearKnee = P(.5f, .8f, .6f) },
        },
        // Slam: high in the air, bent like a bow with both fists overhead, then on one knee with the fist in the floor.
        ["slam"] = new()
        {
            part = Blow.Part.RearHand, swing = 172,
            coil = new() { hip = H(-.10f, .96f), pelvis = -22, turn = 62, chest = -40, twist = 70, lead = P(.18f, .96f, .25f), leadElbow = P(.8f, .1f, .5f), rear = P(-.30f, .94f, .25f), rearElbow = P(-1, .1f, .4f), leadFoot = P(.10f, -.42f, .05f), leadFree = 1, leadHeel = 40, leadKnee = P(1, .5f, .2f), rearFoot = P(-.55f, -.45f, .1f), rearFree = 1, rearHeel = 60, rearKnee = P(.4f, -1, .3f) },
            hit = new() { hip = H(-.02f, .40f), pelvis = 34, turn = 42, chest = 62, twist = 22, roll = 4, lead = P(-.62f, .50f, .15f), leadElbow = P(-.6f, .8f, .3f), rear = P(.42f, -.92f, .05f), rearElbow = P(-.4f, .3f, 1), leadFoot = P(.42f, 0, -.08f), rearFoot = P(-.55f, 0, .12f), rearHeel = 62, rearKnee = P(.5f, -.9f, .5f) },
        },
        // Crushing blow: both feet planted wide, both fists high over the head and the back bent like a bow; then the whole body comes down and the fists go into the floor.
        ["crush"] = new()
        {
            part = Blow.Part.RearHand, swing = 172,
            coil = new() { hip = H(-.10f, .84f), pelvis = -14, turn = 66, chest = -30, twist = 68, lead = P(.14f, .97f, .22f), leadElbow = P(.8f, .1f, .5f), rear = P(-.18f, .96f, .20f), rearElbow = P(-1, .1f, .4f), leadFoot = P(.46f, 0, -.06f), rearFoot = P(-.50f, 0, .10f), rearHeel = 10, leadKnee = P(1, 0, .35f), rearKnee = P(-.1f, 0, 1) },
            hit = new() { hip = H(.10f, .48f), pelvis = 40, turn = 58, chest = 78, twist = 56, lead = P(.52f, -.86f, .12f), leadElbow = P(.3f, .3f, 1), rear = P(.46f, -.88f, -.05f), rearElbow = P(-.3f, .3f, 1), leadFoot = P(.52f, 0, -.08f), rearFoot = P(-.60f, 0, .12f), rearHeel = 34, leadKnee = P(1, 0, .5f), rearKnee = P(.2f, 0, 1) },
        },
        // Calling: bent over crossed arms, then both hands open to the sky.
        ["cast"] = new()
        {
            part = Blow.Part.RearHand,
            coil = new() { hip = H(-.04f, .66f), pelvis = 14, turn = 72, chest = 34, twist = 70, lead = P(.34f, -.34f, .5f), rear = P(.30f, -.40f, .4f), leadElbow = P(.5f, -.6f, .6f), rearElbow = P(-.6f, -.5f, .6f), leadFoot = P(.40f, 0), rearFoot = P(-.42f, 0, .08f), leadKnee = P(.9f, 0, .5f), rearKnee = P(-.1f, 0, 1) },
            hit = new() { hip = H(0, .95f), pelvis = -4, turn = 78, chest = -14, twist = 76, lead = P(.50f, .82f, .15f), rear = P(-.46f, .84f, .15f), leadElbow = P(.8f, .1f, .3f), rearElbow = P(-.8f, .1f, .3f), leadFoot = P(.34f, 0), rearFoot = P(-.34f, 0, .06f), leadHeel = 12, rearHeel = 16, open = 1 },
        },
        // Calling the fallen back: head bowed over both hands before the heart, then up on the toes, both hands open to the sky.
        ["pray"] = new()
        {
            part = Blow.Part.RearHand,
            coil = new() { hip = H(-.03f, .86f), pelvis = 6, turn = 66, chest = 16, twist = 64, lead = P(.40f, .02f, .10f), rear = P(.36f, .06f, .06f), leadElbow = P(-.1f, -1, .5f), rearElbow = P(-.4f, -1, .4f), leadFoot = P(.26f, 0), rearFoot = P(-.28f, 0, .06f), leadKnee = P(.9f, 0, .5f), rearKnee = P(.2f, 0, 1) },
            hit = new() { hip = H(.02f, .98f), pelvis = -5, turn = 74, chest = -16, twist = 72, lead = P(.48f, .84f, .15f), rear = P(-.44f, .86f, .15f), leadElbow = P(.8f, .1f, .3f), rearElbow = P(-.8f, .1f, .3f), leadFoot = P(.20f, 0), rearFoot = P(-.24f, 0, .06f), leadHeel = 18, rearHeel = 24, open = 1 },
        },
        // Side kick: the body lies flat behind the leg.
        ["hit4"] = new()
        {
            part = Blow.Part.LeadFoot,
            coil = new() { hip = H(-.10f, .80f), pelvis = -10, turn = 92, chest = 24, twist = 96, lead = P(.30f, .02f, .2f), rear = P(-.10f, .20f, .3f), leadFoot = P(.10f, -.34f, .1f), leadFree = 1, leadKnee = P(.8f, .9f, .2f), rearFoot = P(-.12f, 0), rearKnee = P(.4f, 0, 1) },
            hit = new() { hip = H(.16f, .84f), pelvis = -52, turn = 100, chest = -78, twist = 104, lead = P(.50f, -.42f, .3f), leadElbow = P(.2f, -.4f, 1), rear = P(-.66f, .46f, .2f), rearElbow = P(-.6f, .4f, .8f), leadFoot = P(1, .10f, 0), leadFree = 1, leadHeel = -4, leadKnee = P(0, 1, .5f), rearFoot = P(-.10f, 0), rearHeel = 14, rearKnee = P(.2f, 0, 1) },
        },
        // The big one: straight up to the head, standing on the toes.
        ["hit5"] = new()
        {
            part = Blow.Part.RearFoot, swing = 16,
            coil = new() { hip = H(-.18f, .54f), pelvis = 20, turn = 70, chest = 46, twist = 84, roll = 6, lead = P(.50f, .02f, .1f), rear = P(-.50f, -.30f, .3f), rearElbow = P(-1, .3f, .2f), leadFoot = P(.28f, 0), rearFoot = P(-.70f, 0, .14f), rearHeel = 48 },
            way = new() { hip = H(0, .92f), pelvis = -10, turn = 40, chest = 0, twist = 40, lead = P(-.1f, -.7f, .1f), rear = P(-.5f, -.2f, .3f), leadFoot = P(.02f, 0), leadHeel = 24, rearFoot = P(.34f, -.30f, .15f), rearFree = 1, rearHeel = 40, rearKnee = P(.7f, 1, .2f) },
            hit = new() { hip = H(.10f, .99f), pelvis = -34, turn = 26, chest = -44, twist = 40, lead = P(-.42f, -.76f, .1f), leadElbow = P(-.8f, 0, .5f), rear = P(-.88f, .10f, .3f), rearElbow = P(-.3f, .8f, .4f), leadFoot = P(0, 0), leadHeel = 36, leadKnee = P(.6f, 0, .8f), rearFoot = P(.72f, .68f, 0), rearFree = 1, rearHeel = 62, rearKnee = P(-.6f, .8f, .4f) },
        },
    };

    public static Blow Find(string name) => name != null && (skills.TryGetValue(name, out var b) || blows.TryGetValue(name, out b)) ? b : null;
}

/// <summary>Puts the bones of a body into key poses. Works on every body of the same build, facing left or right.</summary>
public class Poser
{
    public Quaternion Rest(HumanBodyBones b) => all.TryGetValue(b, out var t) ? t.rest : Quaternion.identity;          // how this bone lies in the resting body
    public bool East = true;                          // which way the pose looks
    readonly Transform root; readonly Animator body; readonly Dictionary<HumanBodyBones, (Transform bone, Quaternion rest)> all = new();
    readonly List<(Transform bone, Quaternion rest)> leftFingers = new(), rightFingers = new();
    readonly Dictionary<HumanBodyBones, Quaternion> line = new();                                 // direction of a limb bone and of its joint in the rest pose
    readonly float thigh0, shin0, ankle0, foot0; float leg0 => thigh0 + shin0; readonly Builds build; readonly Vector3 socket0; float leg, ankle, foot; Vector3 socket;                              // socket: from the hips bone to the middle of the hip joints

    static readonly HumanBodyBones[] Trunk = { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.UpperChest, HumanBodyBones.LeftShoulder, HumanBodyBones.RightShoulder };
    static readonly HumanBodyBones[] Left = { HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.LeftToes };
    static readonly HumanBodyBones[] Right = { HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, HumanBodyBones.RightToes };

    /// <summary>To be made while the body still stands in its rest pose.</summary>
    public Poser(Animator a)
    {
        body = a; root = a.transform; var back = Quaternion.Inverse(root.rotation);
        void Keep(HumanBodyBones b) { var t = a.GetBoneTransform(b); if (t) all[b] = (t, back * t.rotation); }
        foreach (var list in new[] { Trunk, Left, Right }) foreach (var b in list) Keep(b); foreach (var b in new[] { HumanBodyBones.Neck, HumanBodyBones.Head }) { var t = a.GetBoneTransform(b); if (t) skull[b] = (t, back * t.rotation); }
        foreach (var s in new[] { Left, Right })
            foreach (var (i, hint) in new[] { (0, Vector3.back), (1, Vector3.back), (3, Vector3.forward), (4, Vector3.forward) }) line[s[i]] = Quaternion.Inverse(Quaternion.LookRotation(back * (At(s[i + 1]) - At(s[i])), hint));
        thigh0 = Vector3.Distance(At(Left[3]), At(Left[4])); shin0 = Vector3.Distance(At(Left[4]), At(Left[5]));
        ankle0 = At(Left[5]).y - root.position.y; foot0 = all.ContainsKey(Left[6]) ? Vector3.Distance(At(Left[5]), At(Left[6])) : .1f;
        toes0 = all.ContainsKey(Left[6]) ? At(Left[5]).y - At(Left[6]).y : 0;
        socket0 = back * ((At(Left[3]) + At(Right[3])) / 2 - At(HumanBodyBones.Hips));
        for (var b = HumanBodyBones.LeftThumbProximal; b <= HumanBodyBones.RightLittleDistal; b++) { var t = a.GetBoneTransform(b); if (t) (b < HumanBodyBones.RightThumbProximal ? leftFingers : rightFingers).Add((t, t.localRotation)); }
        if (RapierHand.Find(a) is { } blade && blade) Blade = new RapierHand(a, blade); Spirit = SpiritHand.Find(a); fist = new Fist(a); if (AxeHands.Find(a, true) is { } left && left && AxeHands.Find(a, false) is { } right && right) Axes = new AxeHands(a, left, right, fist); if (!Holds && NightHands.Fits(a)) Night = new NightHands(a); if (!Holds && StaffHand.Fits(a)) { Wand = new StaffHand(a); Pole = Wand.Pole; } build = Builds.Of(a);          // no empty-hand caster on a body with a weapon: Lielle wears the same lily
        Size(false);
    }

    /// <summary>The rapier or katana in her right hand; null: none.</summary>
    public readonly RapierHand Blade;
    /// <summary>The weapons of Eva or Mor; null: none.</summary>
    public readonly SpiritHand Spirit;
    /// <summary>The two axes of Isveig; null: none.</summary>
    public readonly AxeHands Axes;
    /// <summary>The empty hands of Solenne; null: this is not her body.</summary>
    public readonly NightHands Night;
    /// <summary>The staff in the right hand of Celestia; null: none.</summary>
    public readonly StaffHand Wand;
    /// <summary>She fights with something in her hands that is long enough by itself.</summary>
    public bool Holds => Blade != null || Spirit != null || Axes != null;
    /// <summary>The sword or spear that is part of a soldier's hand; null: none.</summary>
    public PoleHand Pole { get; private set; } public Transform Limb(HumanBodyBones b) => all[b].bone;
    /// <summary>From now on this hand holds such a weapon (PoleHand.cs).</summary>
    public void Hold(HumanBodyBones hand, Vector3 axis, float ahead, float behind, Vector3? carried) => Pole = new PoleHand(root, all[hand].bone, all[hand].rest, axis, ahead, behind, carried);
    /// <summary>She strikes with bare fists: they are closed in code (Fist.cs), as far as the pose does not open the hand.</summary>
    public bool Bare; readonly Fist fist;
    /// <summary>She carries a staff in her leading hand.</summary>
    public bool Staff;
    bool small;
    /// <summary>Lengths of the build that is worn now (Builds.cs).</summary>
    public void Size(bool chibi) { small = chibi; leg = chibi ? thigh0 * build.upperLeg + shin0 * build.lowerLeg : thigh0 + shin0; ankle = ankle0 * (chibi ? build.foot : 1); foot = foot0 * (chibi ? build.foot : 1); socket = socket0 * (chibi ? build.hips : 1); }
    /// <summary>Metres of a leg; and a place of a pose (x towards the enemy, z towards the viewer, in leg lengths) as a way over the floor.</summary>
    public float Leg => leg; public Vector3 Spot(Vector3 p) { var ahead = root.forward; var near = East ? Vector3.Cross(Vector3.up, ahead) : Vector3.Cross(ahead, Vector3.up); return (ahead * p.x + near * p.z) * leg; }
    /// <summary>From the ankle to the toes along the floor, leg lengths.</summary>
    public float Toe { get { float d = toes0 * (foot / foot0); return Mathf.Sqrt(Mathf.Max(0, foot * foot - d * d)) / leg; } }
    readonly float toes0;                             // how far the toe joint lies below the ankle
    /// <summary>So far, in leg lengths ahead and up, a foot has to be set differently to roll exactly over its toes when the heel comes up.</summary>
    public Vector2 Roll(float heel) { float a = Mathf.Max(0, heel) * Mathf.Deg2Rad, s = Mathf.Sin(a), c = 1 - Mathf.Cos(a), d = toes0 * (foot / foot0), f = Mathf.Sqrt(Mathf.Max(0, foot * foot - d * d)); return new Vector2(((f - foot) * c + d * s) / leg, ((f - foot) * s - d * c) / leg); }
    readonly Dictionary<HumanBodyBones, (Transform bone, Quaternion rest)> skull = new();          // neck and head, which no pose moves
    /// <summary>For the checks: how far this bone is bent ahead, and to our side, against standing upright, degrees.</summary>
    public Vector2 Tilt(HumanBodyBones b) { if (!all.TryGetValue(b, out var t) && !skull.TryGetValue(b, out t)) return new Vector2(999, 999); var up = t.bone.rotation * Quaternion.Inverse(t.rest) * Vector3.up; return new Vector2(Mathf.Atan2(Vector3.Dot(up, root.forward), up.y), Mathf.Atan2(Vector3.Dot(up, root.right), up.y)) * Mathf.Rad2Deg; }
    /// <summary>How high the hips are against the grown body, for recorded moves.</summary>
    public float Height => (leg + ankle) / (leg0 + ankle0);

    Vector3 At(HumanBodyBones b) => body.GetBoneTransform(b).position;

    /// <summary>The bone a blow hits with, for the side she faces now.</summary>
    public static HumanBodyBones Bone(Blow.Part part, bool right) => part switch
    {
        Blow.Part.LeadHand => right ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand, Blow.Part.RearHand => right ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand,
        Blow.Part.LeadKnee => right ? HumanBodyBones.LeftLowerLeg : HumanBodyBones.RightLowerLeg, Blow.Part.RearKnee => right ? HumanBodyBones.RightLowerLeg : HumanBodyBones.LeftLowerLeg,
        Blow.Part.LeadFoot => right ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot, _ => right ? HumanBodyBones.RightFoot : HumanBodyBones.LeftFoot,
    };

    /// <summary>How far a blow reaches in front of the body, metres.</summary>
    public float Reach(Blow b)
    {
        var hips = body.GetBoneTransform(HumanBodyBones.Hips); var at = hips.localPosition; var old = new List<(Transform, Quaternion)>(); foreach (var (t, _) in all.Values) old.Add((t, t.localRotation));
        var (shift, rough, soles, down) = (Shift, Rough, (sole[0], sole[1]), bent); Shift = Vector3.zero; Rough = false;          // always measured on the flat floor
        Apply(b.hit, 1, 0); float far = Vector3.Dot(At(Bone(b.part, East)) - root.position, root.forward);
        hips.localPosition = at; foreach (var (t, q) in old) t.localRotation = q;
        (Shift, Rough, (sole[0], sole[1]), bent) = (shift, rough, soles, down); return Mathf.Round(far * 1000) / 1000;
    }

    readonly Dictionary<HumanBodyBones, Quaternion> was = new();

    /// <summary>share: how much of the recorded pose is replaced. lift: metres off the floor.</summary>
    /// <summary>A speed over the floor as the poses count: x towards the enemy, z towards the viewer, in leg lengths.</summary>
    public Vector3 Along(Vector3 v) { var ahead = root.forward; var near = East ? Vector3.Cross(Vector3.up, ahead) : Vector3.Cross(ahead, Vector3.up); return new Vector3(Vector3.Dot(v, ahead), 0, Vector3.Dot(v, near)) / leg; }

    // Uneven ground (Crater.cs). Shift: where the body is drawn; Seat: how high it stands; Late: what is still to fall after the ground gave way.
    public Vector3 Shift; public float Seat, Late; public bool Rough; readonly float[] sole = new float[2]; readonly Vector3[] trod = new Vector3[2]; float bent;
    readonly (Vector3 spot, Vector3 ankle, Transform bone, bool stands)[] feet = new (Vector3, Vector3, Transform, bool)[2];
    /// <summary>For the checks: metres between a foot (0 the leading, 1 the rear one) and the drawn ground at the place where it stands; below 0: it does not stand now.</summary>
    public float Off(int i) { var f = feet[i]; return f.stands && f.bone && Time.frameCount - applied < 2 ? (f.bone.position - f.ankle - Crater.Shift(f.spot)).magnitude : -1; }

    /// <summary>For the checks: where this foot really is over the floor, also if the leg is too short for its place, and whether it stands on it.</summary>
    public bool Foot(int i, out Vector3 at) { var f = feet[i]; at = f.spot; if (f.bone) at += f.bone.position - f.ankle - Crater.Shift(f.spot); return f.stands && Time.frameCount - applied < 2; }
    /// <summary>Where the leading (0) or the rear foot was drawn last, in the world, and how high, in leg lengths; also right when the body has turned round since. False: too long ago.</summary>
    public bool Was(int i, out Vector3 at, out float up) { if (eastThen != East) i = 1 - i; at = feet[i].spot; up = high[i]; return Time.frameCount - applied < 2; }
    bool eastThen; readonly float[] high = new float[2]; public bool Then => eastThen;

    /// <summary>How far a foot is drawn from where it would be if the whole body stood on one height: each foot finds its own ground.</summary>
    Vector3 Sole(int i, Vector3 spot, float lift, float free)
    {
        if (!Rough) { sole[i] = 0; return Vector3.zero; }
        float goal = Mathf.Lerp(Crater.Ground(spot) - Late, Seat, Mathf.Clamp01(Mathf.Max(free, lift * 4))); sole[i] = Mathf.MoveTowards(sole[i], goal, 3 * Time.deltaTime + 2.5f * (spot - trod[i]).magnitude); trod[i] = spot;          // a foot that is thrown to a new spot is on its ground at once, a standing one is never pulled
        return Crater.Shift(spot, sole[i]) - Shift;
    }

    int applied = -9;                                 // the last picture in which a pose was laid over the body
    public void Apply(Pose p, float share, float lift, Vector3 aloft = default)
    {
        if (share <= 0) return; applied = Time.frameCount; eastThen = East;
        if (!East && Spirit is { Archer: true }) p = p.Crossed();          // a bow stays in the left hand facing left too (SpiritHand.cs)
        Vector3 ahead = root.forward, up = Vector3.up, near = East ? Vector3.Cross(up, ahead) : Vector3.Cross(ahead, up), from = root.position + Shift + aloft + up * lift;
        Vector3 World(Vector3 v) => ahead * v.x + up * v.y + near * v.z;
        Quaternion Flat(float turn) => Quaternion.LookRotation(ahead * Mathf.Cos(turn * Mathf.Deg2Rad) + near * Mathf.Sin(turn * Mathf.Deg2Rad), up);
        Quaternion Frame(float lean, float turn) => Quaternion.AngleAxis(lean, Vector3.Cross(up, ahead)) * Quaternion.AngleAxis(p.roll, Vector3.Cross(up, near)) * Flat(turn);
        was.Clear(); if (share < 1) foreach (var b in all) was[b.Key] = b.Value.bone.rotation;          // only a half laid pose needs to know how the bones stood
        void Put(HumanBodyBones b, Quaternion q) { if (all.TryGetValue(b, out var t)) t.bone.rotation = share >= 1 ? q * t.rest : Quaternion.Slerp(was[b], q * t.rest, share); }

        Vector3 leadAt = World(new Vector3(p.leadFoot.x, 0, p.leadFoot.z)) * leg, rearAt = World(new Vector3(p.rearFoot.x, 0, p.rearFoot.z)) * leg, leadOff = Sole(0, root.position + leadAt, lift, p.leadFree), rearOff = Sole(1, root.position + rearAt, lift, p.rearFree);
        // Where one foot stands far down the hips give, just so far that the leg reaches it.
        float tall = (small ? Mathf.Lerp(p.hip.y, .95f, .22f) : p.hip.y) * leg, give = 0;
        float Needs(Vector3 to) { float far = (to - ahead * (p.hip.x * leg)).magnitude + .02f, most = .985f * leg; return Mathf.Max(0, tall - Mathf.Sqrt(Mathf.Max(0, most * most - far * far))); }          // only what the hole adds: in the run the legs fall short of the floor on flat ground too, and near any crater she would sink to the knees
        if (Rough) { if (p.leadFree <= 0) give = Needs(leadAt + leadOff) - Needs(leadAt); if (p.rearFree <= 0) give = Mathf.Max(give, Needs(rearAt + rearOff) - Needs(rearAt)); bent = Mathf.MoveTowards(bent, Mathf.Clamp(give, 0, .45f * leg), 1.8f * Time.deltaTime); } else bent = 0;
        var hips = all[HumanBodyBones.Hips].bone; var low = Frame(p.pelvis, p.turn);
        hips.position = Vector3.Lerp(hips.position, from + ahead * (p.hip.x * leg) + up * (tall + ankle - bent) - low * socket, share);
        Quaternion Between(float t) => Frame(Mathf.LerpUnclamped(p.pelvis, p.chest, t), Mathf.LerpUnclamped(p.turn, p.twist, t));
        Put(HumanBodyBones.Hips, low); Put(HumanBodyBones.Spine, Between(.35f)); Put(HumanBodyBones.Chest, Between(.7f)); Put(HumanBodyBones.UpperChest, Between(1));
        bool right = East; HumanBodyBones[] lead = right ? Left : Right, rear = right ? Right : Left;

        void Arm(HumanBodyBones[] s, HumanBodyBones shoulder, Vector3 hand, Vector3 elbow)
        {
            var way = World(hand); var top = Between(1);
            if (all.ContainsKey(shoulder))                                                       // the shoulder goes some way with the arm
            {
                Put(shoulder, top); var bone = all[shoulder].bone; var side = all[s[0]].bone.position - bone.position;
                // It rises and reaches with the arm, but a hanging arm does not pull it down.
                var go = way; float down = Vector3.Dot(go, up); if (down < 0) go -= up * (down * .8f); go += side.normalized * .35f;
                bone.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(side, go), .34f * share * Mathf.Clamp01(way.magnitude)) * bone.rotation;
            }
            float now = Vector3.Distance(all[s[0]].bone.position, all[s[1]].bone.position) + Vector3.Distance(all[s[1]].bone.position, all[s[2]].bone.position);         // the build for the fight has longer arms
            Bend(s[0], s[1], s[2], all[s[0]].bone.position + way * now, World(elbow), out var fore); Put(s[2], fore * line[s[1]]);
        }
        void Limb(HumanBodyBones[] s, Vector3 spot, Vector3 knee, float heel, float free, Vector3 off, int i)
        {
            var hip = all[s[3]].bone.position; var toes = World(new Vector3(knee.x, 0, knee.z)); if (toes.sqrMagnitude < .01f) toes = ahead;
            float a = Mathf.Max(0, heel) * Mathf.Deg2Rad; var flat = Quaternion.LookRotation(toes, up);
            var floor = from + World(spot) * leg + up * (ankle + Mathf.Sin(a) * foot) + flat * Vector3.forward * ((1 - Mathf.Cos(a)) * foot) + off;
            high[i] = Mathf.Max(spot.y, free > .02f ? .1f : 0); feet[i] = (root.position + World(new Vector3(spot.x, 0, spot.z)) * leg, floor - off - Shift, all[s[5]].bone, share >= 1 && free <= 0 && lift <= 0 && spot.y <= .001f);
            Bend(s[3], s[4], s[5], Vector3.Lerp(floor, hip + World(spot) * leg, free), World(knee), out var shin);
            var hang = Quaternion.AngleAxis(heel, shin * Vector3.right) * shin * line[s[4]]; var stand = flat * Quaternion.Euler(heel, 0, 0);
            Put(s[5], Quaternion.Slerp(stand, hang, free)); Put(s[6], Quaternion.Slerp(heel > 0 ? flat : stand, hang, free));
        }
        void Bend(HumanBodyBones upper, HumanBodyBones lower, HumanBodyBones end, Vector3 goal, Vector3 hint, out Quaternion last)
        {
            Vector3 a = all[upper].bone.position, way = goal - a; float x = Vector3.Distance(a, all[lower].bone.position), y = Vector3.Distance(all[lower].bone.position, all[end].bone.position), d = Mathf.Clamp(way.magnitude, Mathf.Abs(x - y) + .02f, (x + y) * .998f);
            way = way.sqrMagnitude > 1e-6f ? way.normalized : ahead; hint = Vector3.ProjectOnPlane(hint, way); hint = hint.sqrMagnitude > 1e-5f ? hint.normalized : Vector3.ProjectOnPlane(near, way).normalized;
            float c = Mathf.Clamp((x * x + d * d - y * y) / (2 * x * d), -1, 1); var joint = way * (c * x) + hint * (Mathf.Sqrt(1 - c * c) * x);
            Put(upper, Quaternion.LookRotation(joint, hint) * line[upper]); last = Quaternion.LookRotation(way * d - joint, hint); Put(lower, last * line[lower]);
        }

        Arm(lead, right ? HumanBodyBones.LeftShoulder : HumanBodyBones.RightShoulder, p.lead, p.leadElbow); Arm(rear, right ? HumanBodyBones.RightShoulder : HumanBodyBones.LeftShoulder, p.rear, p.rearElbow);
        Limb(lead, p.leadFoot, p.leadKnee, p.leadHeel, p.leadFree, leadOff, 0); Limb(rear, p.rearFoot, p.rearKnee, p.rearHeel, p.rearFree, rearOff, 1);
        if (Bare) { fist.Close(true, share); fist.Close(false, share); }
        // A hand that holds a staff is a fist round it, whatever the pose says: the leading one always, the other as far as it holds on too.
        if (p.open > 0) { Open(right ? leftFingers : rightFingers, Staff ? p.open * p.lying : p.open); Open(right ? rightFingers : leftFingers, Staff ? p.open * (1 - p.both) : p.open); }
        void Open(List<(Transform, Quaternion)> list, float open) { if (open > 0) foreach (var (t, rest) in list) t.localRotation = Quaternion.Slerp(t.localRotation, rest, open * share * .85f); }
        Blade?.Lay(p, ahead, near, share); Spirit?.Lay(p, East, share); Axes?.Lay(p, East, ahead, near, share); Pole?.Lay(p, ahead, near, share); Wand?.Lay(p, share); Night?.Lay(p, East, ahead, near, share);
    }
}
