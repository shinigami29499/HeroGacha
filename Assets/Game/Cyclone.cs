using System.Collections.Generic;
using UnityEngine;

/// <summary>Being carried along by the cyclone of Dragon Flame and thrown down or away by its slam. The look is in Whirl.cs.</summary>
public partial class Fighter
{
    const float Quick_ = 11; protected const float Flight = .38f;           // metres a second at most; seconds from the slam until a thrown one comes to rest
    /// <summary>Seconds the stun of the drag still lasts for whoever is let go without being hit by the slam.</summary>
    protected const float DragStun = Defence.Held;
    bool swept; float sweptAt, had, hover, tossed; Vector3 haul, tossFrom, tossTo; float loft, own_, high_, tossTime = Flight, tossUp = .34f;          // loft: metres this one is lifted; own_: so that no two hang alike; high_: height at which the slam threw it
                                                                                          // sweptAt: when the cyclone last said where this one is; had: until when an older stun would have lasted; hover: metres off the floor; tossed: seconds of the flight left; haul: the place in the whirl
    /// <summary>The cyclone has this one; the slam has thrown it out and it is not at rest yet.</summary>
    public bool Swept => swept && Alive; public bool Tossed => tossed > 0 && Alive;
    bool Borne => swept || tossed > 0;

    static int caughtNo;
    /// <summary>How far off the floor the body is seen. Only for what is drawn above it.</summary>
    public float Aloft => lift;
    /// <summary>Metres the cyclone lifts: each one to a height of its own, giants hardly.</summary>
    public const float LiftLow = .8f, LiftHigh = 1.5f, LiftGiant = .4f;

    /// <summary>The cyclone catches this one: stunned from now on, for so many seconds if nothing cuts it short.</summary>
    public void Catch(Vector3 mid, float seconds)
    {
        had = Time.time + StunLeft; Face(mid - transform.position); Daze_(true); push = Vector3.zero; dizzy = dazed = stun = Mathf.Max(dizzy, seconds); freeze = 0; swept = true; tossed = hover = 0; own_ = ++caughtNo * 2.4f; loft = this is Foe { Giant: true } ? LiftGiant : Mathf.Lerp(LiftLow, LiftHigh - .08f, Mathf.Repeat(caughtNo * .618f, 1)); haul = Flat(transform.position); sweptAt = Time.time;          // the stun is held as long as the whirl turns
    }
    /// <summary>To be called every picture as long as the cyclone turns: where this one is in it now, and how much of its own height it has reached, 0 to 1.</summary>
    public void Sweep(Vector3 to, float rise, Vector3 mid)
    {
        if (!swept) return; haul = to; hover = rise * (loft + .08f * Mathf.Sin(Time.time * 5 + own_)); sweptAt = Time.time;
        Face(Quaternion.AngleAxis(80 * rise * Mathf.Sin(Time.time * 2.6f + own_), Vector3.up) * Flat(mid - transform.position));          // each one turns on its own
    }
    /// <summary>The slam throws this one to that place. The stun lasts so many seconds from the moment it lies still; a stun that is running goes on, without a new word.</summary>
    public void Toss(Vector3 to, float seconds)
    {
        if (!Alive) return; if (!Dizzy) Daze_(true); swept = false; throwing = true; tossTime = Flight; tossUp = .34f; Cancel(); push = Vector3.zero; freeze = .1f; dizzy = stun = Mathf.Max(dizzy, seconds); dazed = Mathf.Max(dazed, dizzy); steady = Toughness.steady;
        high_ = hover; tossed = Flight; tossFrom = Flat(transform.position); tossTo = to; Fx.Dust(transform.position, Flat(to - tossFrom).normalized * 1.6f, 6);
    }
    /// <summary>Whoever fell under the slam flies out of the crater as well.</summary>
    public void Fling(Vector3 speed) => push = speed;

    /// <summary>In the whirl or thrown out of it: the way of this picture, metres a second.</summary>
    bool Carry(float dt, out Vector3 way)
    {
        way = Vector3.zero; if (!Borne) { hover = 0; return false; } if (!Alive) { swept = false; tossed = hover = 0; return false; } push = Vector3.zero;
        if (swept)
        {
            if (Time.time - sweptAt > .1f) { swept = false; hover = 0; float left = Mathf.Max(DragStun, had - Time.time); if (dizzy > left) { dazed *= left / dizzy; dizzy = stun = left; } return false; }          // let go; the bar goes on where it is
            way = Vector3.ClampMagnitude(Flat(haul - transform.position) / dt, Quick_); return true;
        }
        if (freeze > 0) return true;
        tossed -= dt; float u = 1 - Mathf.Clamp01(tossed / tossTime); hover = high_ * (1 - u * u) + tossUp * 4 * u * (1 - u); way = Vector3.ClampMagnitude(Flat(Vector3.Lerp(tossFrom, tossTo, 1 - (1 - u) * (1 - u)) - transform.position) / dt, Quick_);
        if (tossed <= 0) { tossed = hover = 0; Fx.Dust(transform.position, way * .2f, 6); } return true;
    }

    /// <summary>In the whirl: leaning back against the pull, arms torn forwards, the heels dragging.</summary>
    Pose Towed()
    {
        float a = beat * 7 + own_, up = Mathf.Clamp01(hover / LiftLow); var p = Pose.Mix(Poses.Towed, Poses.Flung, up * (.45f + .35f * Mathf.Sin(a * .4f)));          // off the floor the body hangs loose
        p.chest += 8 * Mathf.Sin(a); p.roll += (10 + 22 * up) * Mathf.Sin(a * .6f); p.lead.y += .16f * Mathf.Sin(a + 1); p.rear.y += .16f * Mathf.Sin(a + 2.4f);
        p.leadFoot.y += .05f * Mathf.Sin(a) - .18f * up; p.rearFoot.y += .06f * Mathf.Cos(a) + .12f * up; p.leadFoot.x += .14f * up * Mathf.Sin(a * .8f); p.rearFoot.x += .14f * up * Mathf.Cos(a * .8f); if (up > .2f) p.leadFree = p.rearFree = 1; return p;
    }
}

/// <summary>The cyclone of Dragon Flame: when she leaves the floor it pulls up the enemies who stand in a small area around her, there where she starts (owner, 27 December 2026), and carries them along to where she comes down. Then the slam reaches farther: it knocks those of the inner area down where they are and those of the outer one away from the middle.</summary>
public partial class Hero
{
    const float CycloneWide = Sizes.Large, CoreWide = Sizes.Small, PullWide = Sizes.Small, Tight = .62f, Loose_ = 1.08f, Between = .54f;          // metres: the reach of the slam; of its inner area; of the pull before it; the ring in which those who are pulled up end, a second one if that is full; the room between two
    const float Turning = 1.7f, There = .93f, Late = .25f;          // radians it carries them round; share of the drag after which they are there; whoever comes in later than this share is not caught any more
    const float Fallen_ = .95f, Fallen2 = 1.3f, Outside_ = 3.4f, Farther = 4, Apart_ = 1, Lying_ = .8f;          // metres from the middle: where those of the inner area lie, a second ring; where those of the outer one are thrown, a second ring; the room between two who are thrown, and between two who fall
    struct Drawn_ { public Foe who; public float begun, far, angle, toFar, toAngle; }          // where it was caught, and where it ends
    readonly List<Drawn_> whirl = new(); static readonly List<(Vector3 at, float room)> taken = new(); static readonly List<(Foe who, float angle, float far)> thrown = new();
    /// <summary>The middle of the slam; the place where the leap began, around which enemies are pulled up. For checks: how many the last slam hit.</summary>
    public Vector3 Eye => Flat(land + Aim * .5f); public Vector3 Begin => Flat(leapt);
    const float Sets_ = .06f, Eases = .14f;          // shares of the drag: the whirl sets off from the start; it gathers speed and slows down for so long, in between it is steady
    /// <summary>The middle of the whirl; v: 0 when she leaves the floor, 1 at the impact.</summary>
    Vector3 Middle_(float v) { float t = Mathf.InverseLerp(Sets_, There, v), a = Eases, w = t < a ? t * t / (2 * a) : t > 1 - a ? 1 - a - (1 - t) * (1 - t) / (2 * a) : t - a / 2; return Vector3.Lerp(Begin, Eye, w / (1 - a)); }
    public static int Hit { get; private set; } public static float Inner => CoreWide;

    static float Around_2(float a) => Mathf.Repeat(a + Mathf.PI, 2 * Mathf.PI) - Mathf.PI;
    static Vector3 Out(Vector3 mid, float angle, float far) => mid + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * far;

    /// <summary>One picture of the drag; v: 0 when she leaves the floor, 1 at the impact.</summary>
    void Whirl_(float v)
    {
        var mid = Middle_(v); Fx.Cyclone(this, mid, PullWide, v);
        if (v < Late)
        {
            bool more = false;
            foreach (var f in All)
            {
                if (f is not Foe { Alive: true, Swept: false } x) continue; if (Flat(x.transform.position - Begin).magnitude > PullWide) continue; var d = Flat(x.transform.position - mid); bool known = false; foreach (var w in whirl) known |= w.who == x; if (known) continue;
                whirl.Add(new Drawn_ { who = x, begun = v, far = d.magnitude, angle = Mathf.Atan2(d.z, d.x) }); x.Catch(mid, strike.windup - raised + SlamStun); more = true;
            }
            if (more) Arrange(Eye);
        }
        foreach (var w in whirl)
        {
            if (!w.who || !w.who.Alive) continue; float t = Mathf.Pow(Mathf.InverseLerp(w.begun, There, v), 1.25f), e = t * t * (3 - 2 * t); var at = Out(mid, Mathf.Lerp(w.angle, w.toAngle, Mathf.Pow(e, 1.3f)), Mathf.Lerp(w.far, w.toFar, e));
            at.x = Mathf.Clamp(at.x, -Edge, Edge); at.z = Mathf.Clamp(at.z, Front_, Back); w.who.Sweep(at, Mathf.SmoothStep(0, 1, (v - w.begun) / .4f), mid);
        }
    }

    /// <summary>Gives everybody in the whirl a place around the middle: as evenly as the edge of the court allows, in the order in which they stand, so nobody has to pass through another one. Giants only come half of the way.</summary>
    void Arrange(Vector3 mid)
    {
        whirl.Sort(static (a, b) => a.angle.CompareTo(b.angle)); taken.Clear(); int n = 0, k = 0; float x = 0, z = 0;
        for (int i = 0; i < whirl.Count; i++)
        {
            var w = whirl[i]; if (!w.who.Giant) { n++; continue; }
            w.toFar = Mathf.Min(w.far, 1.15f); w.toAngle = w.angle + Turning * .5f; whirl[i] = w; taken.Add((Out(mid, w.toAngle, w.toFar), Between + .2f));
        }
        if (n == 0) return; foreach (var w in whirl) if (!w.who.Giant) { float a = w.angle + Turning - k++ * 2 * Mathf.PI / n; x += Mathf.Cos(a); z += Mathf.Sin(a); } float first = Mathf.Atan2(z, x); k = 0;
        for (int i = 0; i < whirl.Count; i++) { var w = whirl[i]; if (w.who.Giant) continue; float to = Free(mid, first + k++ * 2 * Mathf.PI / n, Tight, Loose_, Between, out w.toFar), carried = w.angle + Turning; w.toAngle = carried + Around_2(to - carried); whirl[i] = w; }
    }

    /// <summary>The free place nearest to this angle, on the inner or the outer ring, on the court. It counts as taken from now on.</summary>
    static float Free(Vector3 mid, float angle, float inner, float outer, float room, out float far)
    {
        float least = 1e9f, best = angle; far = inner;
        for (int ring = 0; ring < 2; ring++)
            for (int i = 0; i < 36; i++)
            {
                float turn = (i + 1) / 2 * (i % 2 == 0 ? 1 : -1) * Mathf.PI / 18, r = ring == 0 ? inner : outer, cost = Mathf.Abs(turn) + ring * 1.5f; var at = Out(mid, angle + turn, r); if (Mathf.Abs(at.x) > Edge || at.z > Back || at.z < Front_) cost += 100;
                foreach (var (there, wide) in taken) { float gap = Flat(there - at).magnitude, want = Mathf.Max(room, wide); if (gap < want) cost += 5 + 20 * (want - gap); }
                foreach (var h in Team) if (h.Rim > 0 && Flat(h.transform.position - at).magnitude < h.Rim) cost += 50;
                if (cost < least) { least = cost; best = angle + turn; far = r; }
            }
        taken.Add((Out(mid, best, far), room)); return best;
    }

    /// <summary>The place to which somebody of the outer area is thrown: straight away from the middle, as far as the court allows; where it ends too soon, a little to the side.</summary>
    static float Away(Vector3 mid, float angle, float from, float want, out float far)
    {
        float least = 1e9f, best = angle; far = from;
        for (int ring = 0; ring < 2; ring++)
            for (int i = 0; i < 17; i++)
            {
                float turn = (i + 1) / 2 * (i % 2 == 0 ? 1 : -1) * Mathf.PI / 36, a = angle + turn, x = Mathf.Cos(a), z = Mathf.Sin(a), goal = want + ring * (Farther - Outside_), r = goal;
                if (Mathf.Abs(x) > .01f) r = Mathf.Min(r, ((x > 0 ? Edge : -Edge) - mid.x) / x); if (Mathf.Abs(z) > .01f) r = Mathf.Min(r, ((z > 0 ? Back : Front_) - mid.z) / z);
                var at = Out(mid, a, r); float cost = Mathf.Abs(turn) + (want - Mathf.Min(r, want)) * 1.1f + ring * .3f; foreach (var (there, wide) in taken) { float gap = Flat(there - at).magnitude, room = Mathf.Max(Apart_, wide); if (gap < room) cost += 2 + 4 * (room - gap); }
                if (cost < least) { least = cost; best = a; far = r; }
            }
        taken.Add((Out(mid, best, far), Apart_)); return best;
    }

    /// <summary>The slam of the leap, for everybody the marker covers: more damage in the inner area, and they fall where they are; less in the outer one, and they are knocked away. All burn and are stunned.</summary>
    void Burst(Vector3 at)
    {
        thrown.Clear(); taken.Clear(); Hit = 0; at = Flat(at); int inner = 0; float x = 0, z = 0; whirl.Clear(); taken.Add((Flat(transform.position), .55f)); var core = Strong(Core); var brim = Strong(Brim);
        for (int i = All.Count - 1; i >= 0; i--)
        {
            if (i >= All.Count || All[i] is not Foe { Alive: true } f) continue; var d = Flat(f.transform.position - at); float far = d.magnitude; if (far >= CycloneWide) continue; var way = far > .01f ? d / far : Aim; Hit++;
            f.Hurt(this, far < CoreWide ? core : brim, f.Drawn + Vector3.up * (.6f + f.Aloft)); if (!f.Alive) { f.Fling(way * (far < CoreWide ? 1.5f : 4)); continue; }
            f.Sear(this, 0, SlamLevel); thrown.Add((f, Mathf.Atan2(way.z, way.x), far)); if (far < CoreWide) inner++;
        }
        thrown.Sort(static (a, b) => a.angle.CompareTo(b.angle));
        foreach (var (f, angle, far) in thrown) if (far >= CoreWide) { float a = Away(at, angle, far, f.Giant ? far + .7f : Outside_, out float r); f.Toss(Out(at, a, r), SlamStun); }
        int k = 0; foreach (var (_, angle, far) in thrown) if (far < CoreWide) { float a = angle - k++ * 2 * Mathf.PI / inner; x += Mathf.Cos(a); z += Mathf.Sin(a); } float first = Mathf.Atan2(z, x); k = 0;
        foreach (var (f, _, far) in thrown) if (far < CoreWide) { float a = Free(at, first + k++ * 2 * Mathf.PI / inner, Fallen_, Fallen2, Lying_, out float r); f.Toss(Out(at, a, r), SlamStun); }
    }
}
