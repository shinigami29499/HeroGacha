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
        showing = Mathf.MoveTowards(showing, free ? 1 : 0, dt * (free ? 3 : job == Job.Healer ? 4 : blow ? 14 : 7));          // hers moves the staff: it goes home gently, or the head of it whips
        if (showing <= 0) return;
        float w = showing, t = Time.time + home * 3.7f;
        float Round_(float every) => Mathf.Repeat(standing + every - 1.2f + home * 1.3f, every);          // the first one soon after she comes to rest
        float side = Right ? 1 : -1;
        if (Fences) Salutes(p, Round_(5.2f), t, side, w);
        else if (Slices) Flicks(p, Round_(5.8f), side, w);
        else if (Hews) Shoulders_(p, Round_(6.4f), t, w);
        else if (Conjures) Stretches(p, Round_(6.6f), t, w);
        else if (Armed) { if (!Angelic) if (Elder) Twirls(p, Round_(4.8f), side, w); else Draws_(p, Round_(5.4f), w); }
        else if (job == Job.Healer) Prays(p, Round_(6.0f), w);
        else if (job == Job.Warrior) Jabs(p, Round_(3.4f), w);
    }

    /// <summary>Lin: two quick jabs at the air, then a cross with the shoulders in it.</summary>
    static void Jabs(Pose p, float c, float w)
    {
        float one = Act_(c, 0, .08f, .03f, .14f) * w, two = Act_(c, .28f, .08f, .03f, .14f) * w, cross = Act_(c, .60f, .11f, .08f, .26f) * w, all = Act_(c, 0, .15f, .80f, .30f) * w;
        float jab = Mathf.Max(one, two);
        p.lead = To(p.lead, 1.0f, .08f, .10f, jab); p.rear = To(p.rear, .97f, .06f, .14f, cross);
        p.twist += -16 * cross + 10 * jab; p.turn -= 10 * cross; p.chest += 6 * all; p.hip.y -= .045f * all; p.hip.x += .03f * jab + .05f * cross; p.rearHeel += 20 * cross;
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

    /// <summary>Severine: very still; then she sinks, lifts the blade and snaps it down and aside, as if to shake it clean, and comes up slowly.</summary>
    void Flicks(Pose p, float c, float side, float w)
    {
        float lift = Act_(c, 0, .55f, .20f, .12f) * w, snap = Act_(c, .75f, .09f, .60f, .75f) * w, sink = Act_(c, 0, .60f, .85f, .80f) * w;
        ref var hand = ref Right ? ref p.rear : ref p.lead; ref var elbow = ref Right ? ref p.rearElbow : ref p.leadElbow;
        hand = To(hand, .30f, .34f, .30f * side, lift); elbow = To(elbow, -.3f, -.5f, .9f * side, lift); p.staff = Aim_(p.staff, -.20f, .90f, .36f * side, lift);
        hand = To(hand, .40f, -.52f, .66f * side, snap); p.staff = Aim_(p.staff, .40f, -.55f, .74f * side, snap);
        if (lift + snap > 0) p.both = Mathf.Lerp(p.both, 0, Mathf.Clamp01(lift + snap));
        p.hip.y -= .11f * sink; p.chest += 8 * sink; p.pelvis += 5 * sink;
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

    /// <summary>Nashira: swings lazily from hip to hip; every round a long stretch with both arms over her head.</summary>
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

    /// <summary>Celestia: every round she lifts her face and a hand to the light, up on her toes, and settles again. The staff stays with her other hand, gently.</summary>
    static void Prays(Pose p, float c, float w)
    {
        float up = Act_(c, 0, .9f, .9f, .9f) * w;
        p.rear = To(p.rear, .66f, .46f, .30f, .8f * up); p.chest -= 8 * up; p.pelvis -= 2 * up; p.hip.y += .045f * up; p.leadHeel += 16 * up; p.rearHeel += 18 * up;
    }

    /// <summary>Her run, over the common one and whatever her arms carry. Walking, half of it.</summary>
    protected override Pose RunStyle(Pose run)
    {
        var p = Pose.Mix(run, run, 0); float much = 1 - .5f * Softly, bob = run.hip.y - .915f, swing = run.lead.x - run.rear.x, side = Right ? 1 : -1;
        ref var hand = ref Right ? ref p.rear : ref p.lead; ref var free = ref Right ? ref p.lead : ref p.rear;
        // The lean stays inside what the owner allows a runner (RunCheck.cs): the difference is in the spring, the height and the arms.
        if (Fences) { p.hip.y += (bob * .35f + .012f) * much; p.chest -= 2 * much; free = To(free, -.60f, .02f + 1.5f * bob, -.46f * side, .9f * much); }          // light long strides, the free arm flung out behind
        else if (Slices) { p.hip.y -= (.060f + bob * .7f) * much; p.pelvis += 2 * much; p.chest += 3 * much; p.twist *= 1 - .7f * much; p.turn *= 1 - .6f * much; free = To(free, .10f, -.62f, -.16f * side, .9f * much); hand.y -= .22f * much; }          // low and flat, nothing swings
        else if (Hews) { p.hip.y += (bob * .35f - .040f) * much; p.chest += 2.5f * much; p.twist += 16 * swing * much; p.turn += 9 * swing * much; p.lead.y += bob * 5 * much; p.rear.y += bob * 5 * much; }          // heavy: the shoulders roll and the axes swing with every step
        else if (Conjures) { p.hip.y += (.010f - bob * .8f) * much; p.pelvis -= 1.5f * much; p.chest -= 3 * much; p.lead = To(p.lead, -.40f, -.44f, -.56f, .85f * much); p.rear = To(p.rear, -.46f, -.40f, .58f, .85f * much); p.leadElbow = To(p.leadElbow, -.6f, -.3f, -.8f, .85f * much); p.rearElbow = To(p.rearElbow, -.6f, -.3f, .8f, .85f * much); }          // she glides, the hands drifting behind
        else if (Armed && Elder) { p.hip.y += (bob * .35f + .010f) * much; p.chest -= 2 * much; p.twist += 12 * swing * much; p.lead.z -= .28f * much; p.rear.z += .28f * much; p.lead.y += .12f * much; p.rear.y += .12f * much; }          // skips, both blades held wide
        else if (Armed) { p.hip.y -= .045f * much; p.chest += 2 * much; }          // Mor stalks, low
        else if (job == Job.Warrior) { p.chest += 1 * much; p.lead.x += (p.lead.x - .1f) * .45f * much; p.rear.x += (p.rear.x - .1f) * .45f * much; p.lead.y += Mathf.Max(0, p.lead.x) * .28f * much; p.rear.y += Mathf.Max(0, p.rear.x) * .28f * much; }          // the fists pumping up to the chin
        return p;
    }
}
