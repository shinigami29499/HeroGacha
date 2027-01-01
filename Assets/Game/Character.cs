using UnityEngine;

/// <summary>Each hero stands and runs in a way that is plainly her own (owner, 30 December 2026: "Some char motion is too simple. Lack of liviness"): every few seconds she does something with her weapon or hands,
/// and her run has its own lean, spring and arms. A look only: a blow drops the standing gesture before it counts, and no time, reach, speed or number changes. Design/MOTION.md.</summary>
public partial class Hero
{
    float standing, showing;          // seconds she has stood; 0..1 how far the gesture is let through

    /// <summary>0 to 1 and back: up from "from" in "up" seconds, held, down in "down" seconds. c: seconds into the round.</summary>
    static float Act_(float c, float from, float up, float hold, float down) => c < from ? 0 : c < from + up ? Mathf.SmoothStep(0, 1, (c - from) / up) : c < from + up + hold ? 1 : Mathf.SmoothStep(1, 0, (c - from - up - hold) / down);
    static Vector3 To(Vector3 v, float x, float y, float z, float e) => Vector3.Lerp(v, new Vector3(x, y, z), e);
    static Vector3 Aim_(Vector3 v, float x, float y, float z, float e) => Vector3.Slerp(v, new Vector3(x, y, z).normalized, e);

    /// <summary>Laid over the stance. p is a pose of the caller's own.</summary>
    void Gestures(Pose p, bool stands, bool blow, float dt)
    {
        bool free = stands && !casting && Still == null;
        standing = free ? standing + dt : 0;
        showing = Mathf.MoveTowards(showing, free ? 1 : 0, dt * (free ? 3 : job is Job.Healer or Job.Priest ? 4 : blow ? 14 : 7));          // hers moves the staff: it goes home gently, or the head of it whips
        if (showing <= 0) return;
        float w = showing, t = Time.time + home * 3.7f;
        float Round_(float every) => Mathf.Repeat(standing + every - 1.2f + home * 1.3f, every);          // the first one soon after she comes to rest
        float side = Right ? 1 : -1;
        if (Fences && Wandering) Lingers(p, Round_(7.2f), side, w);
        else if (Fences) Salutes(p, Round_(5.2f), t, side, w);
        else if (Slices) Flicks(p, Round_(5.8f), side, w);
        else if (Hews) Shoulders_(p, Round_(6.4f), t, w);
        else if (Conjures) Stretches(p, Round_(6.6f), t, w);
        else if (Armed) { if (!Angelic) if (Cutter) Twirls(p, Round_(4.8f), side, w); else Draws_(p, Round_(5.4f), w); }
        else if (job is Job.Healer or Job.Priest) Gathers(p, Round_(6.4f), side, w);
        else if (job == Job.Warrior) Settles(p, Round_(5.6f), w);
    }

    /// <summary>Lin: every round one long breath, out of the bounce and back into it, the guard held. No blow at the air (owner, 31 December 2026: "fix idle model keep punching sth").</summary>
    static void Settles(Pose p, float c, float w)
    {
        float in_ = Act_(c, 0, .9f, .25f, .9f) * w, out_ = Act_(c, 1.6f, .7f, .2f, 1.0f) * w;
        p.hip.y += .030f * in_ - .040f * out_; p.chest += -4 * in_ + 3 * out_; p.lead.y += .03f * in_ - .03f * out_; p.rear.y += .02f * in_ - .02f * out_;
    }

    /// <summary>Lielle: a fencer's spring on the balls of her feet, and every round the salute: the blade up before her face, then swept down and out.</summary>
    void Salutes(Pose p, float c, float t, float side, float w)
    {
        float up = Act_(c, 0, .35f, .55f, .25f) * w, sweep = Act_(c, 1.0f, .16f, .45f, .55f) * w, spring = w * (1 - Mathf.Max(up, sweep));
        p.hip.x += .045f * Mathf.Sin(t * 5.2f) * spring; p.hip.y -= .045f * (.5f + .5f * Mathf.Cos(t * 10.4f)) * spring;
        ref var hand = ref Right ? ref p.rear : ref p.lead; ref var elbow = ref Right ? ref p.rearElbow : ref p.leadElbow; ref var free = ref Right ? ref p.lead : ref p.rear;
        hand = To(hand, .34f, .10f, .16f * side, up); elbow = To(elbow, -.1f, -1, .6f * side, up); p.staff = Aim_(p.staff, .04f, 1, .02f, up);
        hand = To(hand, .42f, -.62f, .50f * side, sweep); p.staff = Aim_(p.staff, .45f, -.62f, .65f * side, sweep);
        free = To(free, -.56f, -.34f, -.36f * side, sweep); p.hip.y += .085f * up; p.chest += -6 * up + 11 * sweep; p.pelvis += 3 * sweep;
    }

    /// <summary>Suyin: hardly moves. Every round she sinks a little into the back leg, the point of the blade goes slowly out to her side, and comes back.</summary>
    void Lingers(Pose p, float c, float side, float w)
    {
        float out_ = Act_(c, 0, 1.1f, .7f, 1.3f) * w; ref var hand = ref Right ? ref p.rear : ref p.lead;
        hand += new Vector3(-.10f, .02f, .10f * side) * out_; p.staff = Aim_(p.staff, .74f, -.38f, .52f * side, out_); p.hip.y -= .035f * out_; p.hip.x -= .02f * out_; p.turn += 5 * out_; p.twist += 3 * out_;
    }

    /// <summary>Amarante: very still; then she sinks, lifts the blade and snaps it down and aside, as if to shake it clean, and comes up slowly.</summary>
    void Flicks(Pose p, float c, float side, float w)
    {
        float lift = Act_(c, 0, .55f, .20f, .12f) * w, snap = Act_(c, .75f, .09f, .60f, .75f) * w, sink = Act_(c, 0, .60f, .85f, .80f) * w;
        ref var hand = ref Right ? ref p.rear : ref p.lead; ref var elbow = ref Right ? ref p.rearElbow : ref p.leadElbow;
        hand = To(hand, .56f, -.14f, .34f * side, lift); elbow = To(elbow, -.3f, -.8f, .6f * side, lift); p.staff = Aim_(p.staff, .16f, .95f, .24f * side, lift);
        hand = To(hand, .36f, -.56f, .62f * side, snap); p.staff = Aim_(p.staff, .62f, -.40f, .68f * side, snap);
        if (lift + snap > 0) p.both = Mathf.Lerp(p.both, 0, Mathf.Clamp01(lift + snap));
        p.hip.y -= .11f * sink; p.chest += 1 * sink;          // she sinks with a straight back: half turned to us, a bow reads as a lean to the side
    }

    /// <summary>Isveig: deep, slow breaths that lift both axes; every round she heaves the rear one onto her shoulder, stands tall, and lets it drop.</summary>
    static void Shoulders_(Pose p, float c, float t, float w)
    {
        float breath = Mathf.Sin(t * 2.2f) * w, up = Act_(c, 0, .65f, 1.1f, .30f) * w, drop = Act_(c, 2.05f, .10f, .10f, .55f) * w;
        p.lead.y += .07f * breath; p.rear.y += .07f * breath; p.chest -= 4 * breath; p.hip.y += .022f * breath;
        p.rear = To(p.rear, -.22f, .84f, .34f, up); p.rearElbow = To(p.rearElbow, -.8f, -.1f, .6f, up); p.rearAxe = Aim_(p.rearAxe, -.55f, .72f, .36f, up);
        p.hip.y += .08f * up; p.chest -= 9 * up; p.turn += 8 * up;
        p.hip.y -= .10f * drop; p.chest += 12 * drop;
    }

    /// <summary>Solenne: swings lazily from hip to hip; every round a long stretch with both arms over her head.</summary>
    static void Stretches(Pose p, float c, float t, float w)
    {
        float up = Act_(c, 0, .9f, .8f, .8f) * w, swing = Mathf.Sin(t * 1.5f) * w * (1 - up);
        p.hip.x += .050f * swing; p.turn += 9 * swing; p.twist += 6 * Mathf.Sin(t * 1.5f - .8f) * w * (1 - up); p.lead.y += .08f * Mathf.Sin(t * 3) * w * (1 - up); p.lead.z += .10f * Mathf.Cos(t * 1.5f) * w * (1 - up);
        p.lead = To(p.lead, .28f, .88f, .42f, up); p.rear = To(p.rear, -.30f, .86f, .46f, up); p.leadElbow = To(p.leadElbow, .2f, .2f, -1, up); p.rearElbow = To(p.rearElbow, -.2f, .2f, 1, up);
        p.chest -= 17 * up; p.pelvis -= 5 * up; p.hip.y += .040f * up; p.leadHeel += 14 * up; p.rearHeel += 18 * up;
    }

    /// <summary>Eva: light on her toes; every round the front blade goes once round in her hand and the rear one is lifted to her shoulder.</summary>
    void Twirls(Pose p, float c, float side, float w)
    {
        float on = Act_(c, 0, .20f, .85f, .30f) * w, rest = Act_(c, 1.25f, .35f, .80f, .45f) * w, round = 360 * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.10f, 1.05f, c)), t = standing * 6.2f;
        p.hip.y -= .030f * (.5f + .5f * Mathf.Cos(t)) * w; p.leadHeel += 14 * Mathf.Max(0, Mathf.Sin(t * .5f)) * w;
        p.lead = To(p.lead, .80f, -.04f, .26f, on); if (on > 0) p.palm = Vector3.Slerp(p.palm, Quaternion.AngleAxis(-round, Vector3.forward) * p.palm, on).normalized;
        p.rear = To(p.rear, -.12f, .46f, .42f, rest); p.rearElbow = To(p.rearElbow, -.5f, -.6f, .8f, rest); p.staff = Aim_(p.staff, -.80f, .52f, .30f, rest); p.chest -= 5 * rest; p.hip.x -= .03f * rest;
    }

    /// <summary>Mor: she raises the bow and tries the string, holds it, lets it go.</summary>
    static void Draws_(Pose p, float c, float w)
    {
        float up = Act_(c, 0, .45f, 1.0f, .45f) * w, pull = Act_(c, .40f, .55f, .45f, .07f) * w;
        p.lead = To(p.lead, .96f, .14f, .06f, up); p.staff = Aim_(p.staff, .10f, 1, .10f, up); p.rear = To(p.rear, .72f - .66f * pull, .12f, .22f, up); p.rearElbow = To(p.rearElbow, -.8f, .1f, .7f, up);
        p.twist += 18 * pull; p.chest -= 5 * pull; p.hip.y -= .035f * up;
    }

    /// <summary>Tansy, a herbalist: every round her left hand goes down to the satchel on her left hip and she bends to it, then lifts the sprig she took to her nose and straightens (owner, 31 December 2026: "Change her idle pose"; no prayer).</summary>
    void Gathers(Pose p, float c, float side, float w)
    {
        float dig = Act_(c, 0, .6f, .8f, .5f) * w, smell = Act_(c, 1.7f, .6f, 1.1f, .8f) * w;
        ref var hand = ref Right ? ref p.lead : ref p.rear; ref var elbow = ref Right ? ref p.leadElbow : ref p.rearElbow;          // her left
        ref var other = ref Right ? ref p.rear : ref p.lead; ref var bend = ref Right ? ref p.rearElbow : ref p.leadElbow;
        // At rest: the left hand on the strap of the satchel, the right one loose beside her dress; no hand held out as if for a staff.
        hand = To(hand, .14f, -.40f, -.14f * side, w); elbow = To(elbow, -.6f, -.7f, -.6f * side, w); other = To(other, .06f, -.66f, .30f * side, w); bend = To(bend, -.8f, -.4f, .5f * side, w);
        hand = To(hand, -.10f, -.70f, -.34f * side, dig); elbow = To(elbow, -1, -.2f, -.7f * side, dig); p.chest += 12 * dig; p.pelvis += 4 * dig; p.hip.y -= .050f * dig;
        hand = To(hand, .30f, .16f, -.06f * side, smell); elbow = To(elbow, 0, -1, -.6f * side, smell); p.chest += -3 * smell; p.hip.y += .020f * smell; p.leadHeel += 8 * smell; p.rearHeel += 8 * smell;
    }

    /// <summary>Her stride: Lin short and quick on wide feet, Lielle long leaps on one line, Amarante small smooth steps, Isveig slow wide stamps, Solenne slow floating steps, the sister with the blades quick, the one with the bow long and flat.</summary>
    protected override (float every, float lift, float wide) Strides => Fences ? (1.18f, 1.15f, .2f) : Slices ? (.80f, .45f, 1f) : Hews ? (1.14f, 1.2f, 2.6f) : Conjures ? (1.28f, .60f, .5f)
        : Armed ? Angelic ? (1, 1, 1) : Cutter ? (.82f, .75f, 1) : (1.08f, .70f, 1.4f) : job == Job.Warrior ? (.84f, 1.05f, 2f) : (1, 1, 1);

    /// <summary>Tansy walks under a long dress that hides her knees: longer steps, a clear rise and fall and the boots lifted higher, so that the fight camera reads a walk and no glide (owner, 31 December 2026).</summary>
    protected override (float stride, float bob, float lift) Gown => job is Job.Healer or Job.Priest ? (1.16f, 2.4f, 1.6f) : (1, 1, 1);

    /// <summary>Her run, over the common one and whatever her arms carry: posture, height, arms and how the weapon goes along, so that one can tell from the fight camera who it is. Walking, half of it.</summary>
    protected override Pose RunStyle(Pose run)
    {
        var p = Pose.Mix(run, run, 0); float much = 1 - .5f * Softly, bob = run.hip.y - .915f, swing = run.lead.x - run.rear.x, side = Right ? 1 : -1;
        ref var hand = ref Right ? ref p.rear : ref p.lead; ref var free = ref Right ? ref p.lead : ref p.rear;
        ref var elbow = ref Right ? ref p.rearElbow : ref p.leadElbow; ref var other = ref Right ? ref p.leadElbow : ref p.rearElbow;
        void Leans(float pelvis, float chest, float height) { p.pelvis += pelvis * much; p.chest += chest * much; p.hip.y += height * much; p.hip.x += .0016f * pelvis * much; }
        if (Fences && Wandering)          // like a shadow: low and level, the left hand keeps the scabbard still, the blade trails low and wide of her
        {
            Leans(3, 4, -.030f - bob * .5f);
            free = To(free, .02f, -.70f, -.38f * side, .95f); other = To(other, -.9f, -.1f, -.5f * side, .95f);
            hand = To(hand, -.36f, -.62f + bob, .50f * side, .9f * much); elbow = To(elbow, -.5f, -.3f, .9f * side, .9f * much); p.staff = Aim_(p.staff, -.82f, -.32f, .48f * side, .9f * much);
        }
        else if (Fences)          // upright and high, long leaps; the free arm flung up behind, the blade low and wide of her
        {
            Leans(-3, -4, .025f + bob * .9f);
            free = To(free, -.66f, .30f + 1.5f * bob, -.52f * side, .95f * much); other = To(other, -.5f, -.8f, -.5f * side, .95f * much);
            hand = To(hand, -.36f, -.62f + bob, .50f * side, .9f * much); elbow = To(elbow, -.5f, -.3f, .9f * side, .9f * much); p.staff = Aim_(p.staff, -.82f, -.32f, .48f * side, .9f * much);
        }
        else if (Slices)          // low hips, a straight back, level as on rails, the left shoulder ahead; both hands at her right hip, the long sword trails behind her (AmaranteMoves.Carried)
        {
            Leans(3, 2, -.055f - bob);
            p.twist = Mathf.Lerp(p.twist, 26 * side, .85f * much); p.turn *= 1 - .8f * much;
        }
        else if (Hews)          // bent into it, rolling and stamping; the axes held out wide on both sides
        {
            Leans(8, 9, -.040f + bob * 1.4f);
            p.twist += 22 * swing * much; p.turn += 12 * swing * much;
            p.lead = To(p.lead, -.05f, -.56f + bob * 4, -.60f, much); p.rear = To(p.rear, -.05f, -.56f + bob * 4, .60f, much); p.leadElbow = To(p.leadElbow, -.4f, .1f, -1, much); p.rearElbow = To(p.rearElbow, -.4f, .1f, 1, much);
            p.leadAxe = Aim_(p.leadAxe, -.80f, -.12f, -.58f, much); p.rearAxe = Aim_(p.rearAxe, -.80f, -.12f, .58f, much);
        }
        else if (Conjures)          // she floats along upright, arms spread as if the air carried her
        {
            Leans(-3, -5, .030f - bob * .6f);
            p.lead = To(p.lead, -.06f, -.20f - bob * 2, -.86f, .9f * much); p.rear = To(p.rear, -.06f, -.20f - bob * 2, .86f, .9f * much); p.leadElbow = To(p.leadElbow, -.3f, -1, -.6f, .9f * much); p.rearElbow = To(p.rearElbow, -.3f, -1, .6f, .9f * much);
        }
        else if (Armed && Angelic) { }
        else if (Armed && Cutter) { Leans(10, 13, -.035f + bob * .2f); p.lead = To(p.lead, -.70f, -.42f, -.34f, much); p.rear = To(p.rear, -.70f, -.42f, .34f, much); p.leadElbow = To(p.leadElbow, -.8f, .3f, -.5f, much); p.rearElbow = To(p.rearElbow, -.8f, .3f, .5f, much); p.staff = Aim_(p.staff, -.92f, -.08f, .38f, much); }          // head first, both blades swept back
        else if (Armed) { Leans(5, 5, -.065f - bob * .5f); p.lead = To(p.lead, .62f, -.26f, -.30f, much); p.staff = Aim_(p.staff, .45f, .28f, .85f, much); p.rear = To(p.rear, .05f, -.35f, .30f, .8f * much); }          // she stalks, the bow held out low and flat before her
        else if (job == Job.Warrior && Softly <= .5f)          // a brawler's charge: bent forward, fists pumping from hip to chin
        {
            Leans(4, 6, -.030f + bob * .4f);
            p.lead.x += (p.lead.x - .1f) * .25f * much; p.rear.x += (p.rear.x - .1f) * .25f * much; p.lead.y += Mathf.Max(0, p.lead.x) * .50f * much; p.rear.y += Mathf.Max(0, p.rear.x) * .50f * much;
            p.lead.z -= .12f * much; p.rear.z += .12f * much; p.twist += 8 * swing * much;
        }
        return p;
    }
}
