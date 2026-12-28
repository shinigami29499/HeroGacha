using System.Collections.Generic;
using UnityEngine;

/// <summary>Being thrown down or away by the slam of Dragon Flame.</summary>
public partial class Fighter
{
    const float Quick_ = 11; protected const float Flight = .38f;           // metres a second at most; seconds from the slam until a thrown one comes to rest
    float hover, tossed; Vector3 tossFrom, tossTo; float high_, tossTime = Flight, tossUp = .34f;          // hover: metres off the floor; tossed: seconds of the flight left; high_: height at which the slam threw it
    /// <summary>The slam has thrown this one out and it is not at rest yet.</summary>
    public bool Tossed => tossed > 0 && Alive;
    bool Borne => tossed > 0;

    /// <summary>How far off the floor the body is seen. Only for what is drawn above it.</summary>
    public float Aloft => lift;

    /// <summary>The slam throws this one to that place. The stun lasts so many seconds from the moment it lies still; a stun that is running goes on, without a new word.
    /// It is an ultimate, so the breath does not help; every other immunity does (Design/REACTIONS.md): immune to Move or lying, it stays where it is; immune to Stun by a dome or a skill, it is not stunned. Damage is the business of whoever calls.</summary>
    public void Toss(Vector3 to, float seconds)
    {
        if (!Alive) return; bool deaf = noStun > 0 || this is Hero { Guarding: true }, stays = Unmovable || Downed;
        if (!deaf) { if (!Dizzy) Daze_(true); Cancel(); freeze = .1f; dizzy = stun = Mathf.Max(dizzy, seconds); dazed = Mathf.Max(dazed, dizzy); steady = Toughness.steady; }
        if (stays) return;
        if (deaf) { Cancel(); freeze = .1f; stun = Mathf.Max(stun, .5f); if (!Dizzy) { current = null; Play("react", .03f, .0001f); hurting = 0; pose = Poses.Reel; } }          // thrown, its head stays clear
        throwing = true; tossTime = Flight; tossUp = .34f; push = Vector3.zero;
        high_ = hover; tossed = Flight; tossFrom = Flat(transform.position); tossTo = to; Fx.Dust(transform.position, Flat(to - tossFrom).normalized * 1.6f, 6);
    }
    /// <summary>Whoever fell under the slam flies out of the crater as well.</summary>
    public void Fling(Vector3 speed) => push = speed;

    /// <summary>Thrown by the slam: the way of this picture, metres a second.</summary>
    bool Carry(float dt, out Vector3 way)
    {
        way = Vector3.zero; if (!Borne) { hover = 0; return false; } if (!Alive) { tossed = hover = 0; return false; } push = Vector3.zero;
        if (freeze > 0) return true;
        tossed -= dt; float u = 1 - Mathf.Clamp01(tossed / tossTime); hover = high_ * (1 - u * u) + tossUp * 4 * u * (1 - u); way = Vector3.ClampMagnitude(Flat(Vector3.Lerp(tossFrom, tossTo, 1 - (1 - u) * (1 - u)) - transform.position) / dt, Quick_);
        if (tossed <= 0) { tossed = hover = 0; Fx.Dust(transform.position, way * .2f, 6); } return true;
    }
}

/// <summary>The slam of Dragon Flame: the leap reaches farther than a blow. It knocks those of the inner area down where they are and those of the outer one away from the middle. Nobody is pulled or stunned before it lands (owner, 28 December 2026: "remove the swirling and pull up effect").</summary>
public partial class Hero
{
    const float CycloneWide = Sizes.Large, CoreWide = Sizes.Small;          // metres: the reach of the slam; of its inner area
    const float Fallen_ = .95f, Fallen2 = 1.3f, Outside_ = 3.4f, Farther = 4, Apart_ = 1, Lying_ = .8f;          // metres from the middle: where those of the inner area lie, a second ring; where those of the outer one are thrown, a second ring; the room between two who are thrown, and between two who fall
    static readonly List<(Vector3 at, float room)> taken = new(); static readonly List<(Foe who, float angle, float far)> thrown = new();
    /// <summary>The middle of the slam. For checks: how many the last slam hit.</summary>
    public Vector3 Eye => Flat(land + Aim * .5f);
    public static int Hit { get; private set; } public static float Inner => CoreWide;

    static Vector3 Out(Vector3 mid, float angle, float far) => mid + new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle)) * far;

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
        thrown.Clear(); taken.Clear(); Hit = 0; at = Flat(at); int inner = 0; float x = 0, z = 0; taken.Add((Flat(transform.position), .55f)); var core = Strong(Core); var brim = Strong(Brim);
        for (int i = All.Count - 1; i >= 0; i--)
        {
            if (i >= All.Count || All[i] is not Foe { Alive: true } f) continue; var d = Flat(f.transform.position - at); float far = d.magnitude; if (far >= CycloneWide) continue; var way = far > .01f ? d / far : Aim; Hit++;
            f.Hurt(this, far < CoreWide ? core : brim, f.Drawn + Vector3.up * (.6f + f.Aloft)); if (!f.Alive) { f.Fling(way * (far < CoreWide ? 1.5f : 4)); continue; }
            f.Sear(this, 0, SlamLevel); if (f.Unmovable || f.Downed) { taken.Add((Flat(f.transform.position), .55f)); f.Toss(f.transform.position, SlamStun); continue; }          // it is not thrown: its place is taken
            thrown.Add((f, Mathf.Atan2(way.z, way.x), far)); if (far < CoreWide) inner++;
        }
        thrown.Sort(static (a, b) => a.angle.CompareTo(b.angle));
        foreach (var (f, angle, far) in thrown) if (far >= CoreWide) { float a = Away(at, angle, far, f.Giant ? far + .7f : Outside_, out float r); f.Toss(Out(at, a, r), SlamStun); }
        int k = 0; foreach (var (_, angle, far) in thrown) if (far < CoreWide) { float a = angle - k++ * 2 * Mathf.PI / inner; x += Mathf.Cos(a); z += Mathf.Sin(a); } float first = Mathf.Atan2(z, x); k = 0;
        foreach (var (f, _, far) in thrown) if (far < CoreWide) { float a = Free(at, first + k++ * 2 * Mathf.PI / inner, Fallen_, Fallen2, Lying_, out float r); f.Toss(Out(at, a, r), SlamStun); }
    }
}
