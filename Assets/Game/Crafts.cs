using UnityEngine;

/// <summary>The effects of Isveig (ice), Severine (steel and ink) and Nashira (night and stars): none of them hits with Lin's fire. Only the pieces and their shapes are here, without anything of Unity that draws, so that Tools/look can show them; CraftsDraw.cs says when they appear and draws them as one mesh, Resources/Crafts.shader paints them.
/// Solid things (ice, stones, blades) are real bodies of flat faces, lit face by face, with crisp edges. Light, frost, ink and night are soft and have no drawn outline. No shape anywhere is a chevron or an arrow.</summary>
public static class Crafts
{
    /// <summary>The paint of one vertex (Crafts.shader). Solid: a face of a body. Soft: a cloud without an edge. Glow: light that adds. Band: a stroke with soft long edges. Beam: a stroke of light. Glint: a small star of four soft rays. Orb: the dark star. Ring: a soft ring on the floor. Sky: the night on the floor.</summary>
    public enum Paint { Solid, Soft, Glow, Band, Beam, Glint, Orb, Ring, Sky }
    /// <summary>One corner. The order is that of the vertex data.</summary>
    public struct Point { public Vector3 at; public Color tone; public Vector2 uv, how; }          // how: paint, own number
    public const int Room = 12000, Corners = 30000, Most = 700;
    public static readonly Point[] Points = new Point[Room];
    public static readonly ushort[] Order = new ushort[Corners];
    public static int Count { get; private set; }
    static int order;

    enum What { Free, Chip, Spike, Cloud, Flare, Spark, Star, Arc, Stroke, Floor, Wave, Night, Orb, Chain, Falls, Axe }
    struct Bit
    {
        public What what; public float age, life, delay, size, wide, spin, turn, gravity, own; public Vector3 at, vel, axis, side; public Color tone, rim; public Paint paint; public int tag, mode; public Transform from, to;
    }
    static readonly Bit[] all = new Bit[Most];
    static int next;
    public static int Live { get { int n = 0; foreach (var b in all) if (b.what != What.Free) n++; return n; } }
    public static void Clear() { System.Array.Clear(all, 0, Most); next = 0; Count = order = 0; }
    /// <summary>What was made under this number goes softly, now.</summary>
    public static void End(int tag) { for (int i = 0; i < Most; i++) if (all[i].what != What.Free && all[i].tag == tag) { float left = all[i].delay > 0 ? 0 : .25f; all[i].life = Mathf.Min(all[i].life, all[i].age + left); } }

    static int Add(in Bit b)
    {
        for (int i = 0; i < Most; i++) { int k = (next + i) % Most; if (all[k].what == What.Free) { all[k] = b; all[k].own = Random.Range(0, 60f); next = k + 1; return k; } }
        int j = next % Most; all[j] = b; all[j].own = Random.Range(0, 60f); next = j + 1; return j;          // full: the next in the row gives way
    }
    static int Some(float n) => Mathf.Max(1, Mathf.RoundToInt(n * Quality.Now.rich));
    static Color A(Color c, float a) => new(c.r, c.g, c.b, a);
    static Vector3 Round_(float a) => new(Mathf.Cos(a), 0, Mathf.Sin(a));
    static Vector3 Spread() { var v = new Vector3(Random.Range(-1f, 1f), Random.Range(-.6f, 1f), Random.Range(-1f, 1f)); return v.sqrMagnitude > .01f ? v.normalized : Vector3.up; }

    // ---------------------------------------------------------------- the colours
    public static readonly Color Ice = new(.30f, .66f, 1.02f), IceDeep = new(.025f, .11f, .40f), IceWhite = new(.80f, .96f, 1.12f), IceLight = new(.25f, .62f, 1.45f), Mist = new(.55f, .78f, 1.02f);
    public static readonly Color Steel = new(.78f, .82f, .90f), SteelDeep = new(.16f, .17f, .24f), Ink = new(.028f, .022f, .042f), InkSoft = new(.055f, .045f, .085f), Fire = new(2.2f, 1.7f, .9f), Gleam = new(1.5f, 1.55f, 1.8f);
    public static readonly Color Violet = new(.55f, .28f, 1.15f), Deep = new(.045f, .020f, .14f), Starlight = new(1.5f, 1.3f, 2.0f), Dusk = new(.20f, .10f, .46f), Rose = new(1.1f, .55f, 1.3f), Rock = new(.30f, .17f, .50f), RockDeep = new(.035f, .018f, .085f);

    // ---------------------------------------------------------------- the pieces

    static void Cloud(Vector3 at, Vector3 vel, float size, float life, Color tone, float delay = 0, int tag = 0) => Add(new Bit { what = What.Cloud, at = at, vel = vel, size = size, life = life, tone = tone, delay = delay, tag = tag, turn = Random.Range(0, 6.28f), spin = Random.Range(-.6f, .6f) });
    static void Flare(Vector3 at, float size, float life, Color tone, float delay = 0, int tag = 0) => Add(new Bit { what = What.Flare, at = at, size = size, life = life, tone = tone, delay = delay, tag = tag });
    static void Star(Vector3 at, float size, float life, Color tone, float delay = 0, Vector3 vel = default, int tag = 0) => Add(new Bit { what = What.Star, at = at, vel = vel, size = size, life = life, tone = tone, delay = delay, tag = tag, turn = Random.Range(-.25f, .25f) });
    static void Spark(Vector3 at, Vector3 vel, float wide, float life, Color tone, float gravity = 6, float delay = 0) => Add(new Bit { what = What.Spark, at = at, vel = vel, wide = wide, life = life, tone = tone, gravity = gravity, delay = delay });
    /// <summary>A solid chip that flies, falls and lies where it lands. thin: how long against its thickness.</summary>
    static void Chip(Vector3 at, Vector3 vel, float size, float life, Color tone, Color rim, float thin = 2.2f, float delay = 0) => Add(new Bit { what = What.Chip, at = at, vel = vel, size = size, wide = size / thin, life = life, tone = tone, rim = rim, delay = delay, gravity = 9, axis = Spread(), spin = Random.Range(-9f, 9f) });
    /// <summary>A crystal or stone that stands out of the floor. It shoots up, stands and sinks.</summary>
    static void Spike(Vector3 foot, Vector3 lean, float high, float thick, float life, Color tone, Color rim, float delay = 0, int tag = 0) => Add(new Bit { what = What.Spike, at = foot, axis = (Vector3.up + lean).normalized, size = high, wide = thick, life = life, tone = tone, rim = rim, delay = delay, tag = tag, turn = Random.Range(0, 6.28f) });
    static void Floor(Vector3 at, float wide, float life, Color tone, float delay = 0, int tag = 0, Paint paint = Paint.Soft) => Add(new Bit { what = What.Floor, at = at, size = wide, life = life, tone = tone, delay = delay, tag = tag, paint = paint, turn = Random.Range(0, 6.28f) });
    static void Wave(Vector3 at, float from, float to, float life, Color tone, float delay = 0) => Add(new Bit { what = What.Wave, at = at, size = from, wide = to, life = life, tone = tone, delay = delay });
    /// <summary>A sweep: it turns around mid from -span/2 to span/2 in the plane of u and v (u: to the middle of the way, v: the way it goes). wide: thickest place.</summary>
    static void Arc(Vector3 mid, Vector3 u, Vector3 v, float radius, float span, float wide, float life, Color tone, Paint paint, float delay = 0, Transform with = null) => Add(new Bit { what = What.Arc, at = with ? mid - with.position : mid, axis = u, side = v, size = radius, turn = span * Mathf.Deg2Rad, wide = wide, life = life, tone = tone, paint = paint, delay = delay, from = with });
    /// <summary>A straight stroke from at to to, thickest in the middle, both ends round. grows: share of its life in which it runs out.</summary>
    static void Stroke(Vector3 at, Vector3 to, float wide, float life, Color tone, Paint paint, float delay = 0, float grows = .25f, int tag = 0) => Add(new Bit { what = What.Stroke, at = at, axis = to - at, wide = wide, life = life, tone = tone, paint = paint, delay = delay, turn = Mathf.Max(.01f, grows), tag = tag });

    // ---------------------------------------------------------------- ice

    static void Splinters(Vector3 at, Vector3 way, int many, float size, float speed, float life = .8f, float delay = 0)
    {
        for (int i = 0; i < many; i++) { var v = (Spread() * .8f + way).normalized * Random.Range(.55f, 1.1f) * speed + Vector3.up * Random.Range(.6f, 1.8f); Chip(at + Spread() * size, v, size * Random.Range(.8f, 1.7f), life * Random.Range(.7f, 1.2f), Random.value < .5f ? Ice : IceWhite, IceDeep, 2.6f, delay); }
    }
    static void Crystals(Vector3 mid, float ring, int many, float high, float life, float delay = 0, int tag = 0, float outward = .35f)
    {
        float start = Random.Range(0, 6.28f);
        for (int i = 0; i < many; i++) { float a = start + (i + Random.Range(-.3f, .3f)) * 6.28f / many; var out_ = Round_(a); var foot = mid + out_ * (ring * Random.Range(.82f, 1.12f)); foot.y = 0; float h = high * Random.Range(.6f, 1.25f); Spike(foot, out_ * outward, h, h * .17f, life * Random.Range(.85f, 1.1f), Ice, IceDeep, delay + Random.Range(0, .06f), tag); if (i % 2 == 0) Spike(foot + Round_(a + 1.9f) * (h * .22f), out_ * (outward * 2), h * .55f, h * .11f, life * .9f, IceWhite, Ice, delay + .04f, tag); }
    }
    /// <summary>Frost on the floor: a pale cold patch with a harder white middle, soft at its rim.</summary>
    static void Rime(Vector3 at, float wide, float life, float delay = 0, int tag = 0) { at.y = 0; Floor(at, wide, life, A(Ice, .30f), delay, tag); Floor(at + Round_(Random.Range(0, 6.28f)) * (wide * .2f), wide * .55f, life * .85f, A(IceWhite, .24f), delay, tag);
        for (int i = 0; i < Some(wide * 7); i++) { float a = Random.Range(0, 6.28f); Star(at + Round_(a) * wide * Random.Range(.2f, .85f) + Vector3.up * .03f, Random.Range(.07f, .15f), life * Random.Range(.4f, .8f), A(IceWhite, .9f), delay + Random.Range(0, .2f), default, tag); } }

    /// <summary>A blow of an axe lands. grade: 0 it only makes flinch, 1 usual, 2 heavy, 3 ultimate.</summary>
    static void IceHit(Vector3 at, Vector3 away, int grade)
    {
        float s = grade == 0 ? .6f : grade == 1 ? 1 : grade == 2 ? 1.3f : 1.6f; var foot = new Vector3(at.x, 0, at.z) + away * .2f;
        Flare(at, .46f * s, .18f, A(IceLight, 1)); Star(at, .75f * s, .20f, A(IceWhite, 1));
        Splinters(at, away * .9f, Some(3 + 3 * grade), .075f * s, 2.6f * s);
        for (int i = 0; i < Some(1 + grade); i++) Cloud(at + Spread() * .12f, away * .5f + Spread() * .35f + Vector3.up * .2f, Random.Range(.16f, .26f) * s, Random.Range(.35f, .6f), A(Mist, .42f));
        if (grade < 2) return;
        Rime(foot, .55f * s, 1.3f); Crystals(foot, .28f * s, Some(4 + grade), .30f * s, 1.1f);
    }

    /// <summary>The sweep of an axe: a crisp blade of ice light along the way of the hand, frost and splinters come off it.</summary>
    static void IceSwing(Vector3 mid, Vector3 u, Vector3 v, float radius, bool heavy, Transform with)
    {
        float wide = heavy ? .30f : .22f, life = heavy ? .34f : .28f, span = heavy ? 170 : 140;
        Arc(mid, u, v, radius, span, wide, life, A(IceDeep, .80f), Paint.Band, 0, with);
        Arc(mid, u, v, radius + wide * .12f, span, wide * .55f, life * .9f, A(Ice, .95f), Paint.Band, 0, with);
        Arc(mid, u, v, radius + wide * .34f, span, wide * .14f, life * .85f, A(IceWhite, 1), Paint.Band, 0, with);
        for (int i = 0; i < Some(heavy ? 7 : 4); i++) { float a = Random.Range(-.3f, .5f) * span * Mathf.Deg2Rad; var p = mid + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * (radius + Random.Range(-.05f, .2f)); var go = (v * Mathf.Cos(a) - u * Mathf.Sin(a)); Chip(p, go * Random.Range(.8f, 2), Random.Range(.04f, .075f), Random.Range(.3f, .55f), IceWhite, Ice, 2.8f, .06f); if (i % 2 == 0) Cloud(p, go * .4f, .15f, .4f, A(Mist, .26f), .05f); }
    }

    /// <summary>An ice axe flies out on its chain from the hand to whom it hooks (out), or drags him back (back). Both ends follow what they hang on.</summary>
    public static void Haul(Transform hand, Transform to, Vector3 aim, float life, bool back, int side)
    {
        Add(new Bit { what = What.Chain, from = hand, to = to, at = hand ? hand.position : aim, axis = aim, life = life, mode = back ? 1 : 0, spin = side });
        if (!back) return; var p = to ? to.position : aim; p.y = 0; Rime(p, .5f, 1.1f, life * .7f); for (int i = 0; i < Some(5); i++) Cloud(p + Spread() * .25f, Vector3.up * .4f, .2f, .5f, A(Mist, .35f), life * .5f + i * .03f);
    }
    /// <summary>The frost ring begins: cold gathers on the floor around her as far as the ultimate reaches.</summary>
    public static void RingBegins(Vector3 at, float wide, float seconds)
    {
        at.y = 0; Floor(at, wide * .92f, seconds, A(Mist, .16f)); Wave(at, wide * 1.05f, wide * .25f, .34f, A(IceLight, .5f));
        for (int i = 0; i < Some(22); i++) { float a = i * 2.4f; var p = at + Round_(a) * Random.Range(.4f, 1f) * wide; Star(p + Vector3.up * Random.Range(.1f, 1.2f), Random.Range(.06f, .12f), .5f, A(IceWhite, .8f), Random.Range(0, .25f), -Round_(a) * .7f + Vector3.up * .3f); }
    }
    /// <summary>One turn: both axes swing round her on long chains and drag frost with them. axes: 1 for the last blow of attack 2, where one axe flies round.</summary>
    public static void Turn(Transform her, Vector3 at, float wide, float seconds, int index, int axes = 2)
    {
        float start = index * 1.9f, reach = Mathf.Lerp(wide * .62f, wide * .86f, index / 3f);
        for (int side = 0; side < axes; side++)
        {
            float a = start + side * Mathf.PI; var u = Round_(a); var v = Round_(a + Mathf.PI / 2);
            Add(new Bit { what = What.Chain, from = her, at = at, axis = u, side = v, size = reach, life = seconds, mode = 2 });
            Arc(at + Vector3.up * .55f, Round_(a + 1.9f), Round_(a + 1.9f + Mathf.PI / 2), reach, 220, .34f, seconds, A(Ice, .55f), Paint.Band);
            Arc(at + Vector3.up * .57f, Round_(a + 1.9f), Round_(a + 1.9f + Mathf.PI / 2), reach + .14f, 220, .07f, seconds, A(IceWhite, .9f), Paint.Band);
            for (int i = 0; i < Some(3); i++) Cloud(at + Round_(a + 1.2f + i * .7f) * reach + Vector3.up * .15f, v * .8f, .34f, .6f, A(Mist, .3f), seconds * .25f * i);
        }
    }
    /// <summary>The crash after so many seconds: ice breaks out of the floor in two rings around her, splinters and frost fly.</summary>
    public static void Crash(Vector3 at, float wide, float wait)
    {
        at.y = 0; Wave(at, wide, .5f, wait, A(Ice, .75f)); Floor(at, wide * .5f, wait + .1f, A(IceLight, .22f));          // the cold draws together before it breaks out
        for (int i = 0; i < Some(20); i++) { var o = Round_(i * 2.4f); float far = Random.Range(.55f, 1f) * wide; Star(at + o * far + Vector3.up * .2f, Random.Range(.08f, .15f), wait, A(IceWhite, .9f), Random.Range(0, wait * .3f), -o * (far * .8f / wait) + Vector3.up * .5f); }
        Rime(at, wide * .72f, 1.9f, wait); Wave(at, .4f, wide, .34f, A(IceLight, .85f), wait); Flare(at + Vector3.up * .3f, 1.3f, .24f, A(IceLight, .8f), wait);
        Crystals(at, wide * .34f, Some(8), .55f, 1.5f, wait, 0, .5f); Crystals(at, wide * .66f, Some(11), .80f, 1.7f, wait + .05f); Crystals(at, wide * .93f, Some(14), .42f, 1.3f, wait + .10f, 0, .6f);
        Splinters(at + Vector3.up * .25f, Vector3.up * .6f, Some(34), .11f, 5, 1.2f, wait);
        for (int i = 0; i < Some(16); i++) { var o = Round_(i * 6.28f / 16); Cloud(at + o * wide * .45f + Vector3.up * .15f, o * Random.Range(1.6f, 3f), Random.Range(.35f, .55f), Random.Range(.6f, .95f), A(Mist, .34f), wait + .02f); }
    }
    /// <summary>The cold that is on an enemy: more with every stack of chill.</summary>
    public static void Chilled(Vector3 at, int stacks)
    {
        at.y = 0; for (int i = 0; i < Some(stacks * .5f); i++) { var p = at + Round_(Random.Range(0, 6.28f)) * Random.Range(.15f, .38f); Star(p + Vector3.up * Random.Range(.05f, .5f), .09f, .5f, A(IceWhite, .85f), Random.Range(0, .2f), Vector3.up * .25f); }
        Cloud(at + Vector3.up * .12f, Vector3.up * .15f, .17f + .025f * stacks, .7f, A(Mist, .08f + .045f * stacks));
    }
    /// <summary>A frozen or chilled enemy breaks: splinters burst as far as they hurt.</summary>
    public static void Shatter(Vector3 at, float wide, float wait)
    {
        at.y = 0; var mid = at + Vector3.up * .55f; Flare(mid, .9f, .2f, A(IceLight, .9f), wait); Star(mid, 1.1f, .22f, A(IceWhite, 1), wait);
        for (int i = 0; i < Some(18); i++) { float a = i * 6.28f / 18 + Random.Range(-.15f, .15f); var o = Round_(a); Chip(mid + o * .15f, o * Random.Range(2.6f, 4.4f) + Vector3.up * Random.Range(.4f, 2.2f), Random.Range(.09f, .19f), Random.Range(.6f, 1.0f), i % 3 == 0 ? IceWhite : Ice, IceDeep, 2.8f, wait); }
        Wave(at, .3f, wide, .3f, A(IceLight, .55f), wait); Rime(at, wide * .45f, 1.2f, wait);
        for (int i = 0; i < Some(6); i++) Cloud(mid + Spread() * .2f, Spread() * .7f, Random.Range(.25f, .4f), .6f, A(Mist, .4f), wait);
    }
    /// <summary>Somebody is frozen: ice stands around the feet, low enough to leave the body to be seen.</summary>
    public static void Frozen(Vector3 at, float tall, int tag)
    {
        at.y = 0; Crystals(at, .34f * tall, Some(7), .46f * tall, 30, 0, tag, .22f); Rime(at, .62f * tall, 30, 0, tag);
        Flare(at + Vector3.up * .5f * tall, .6f * tall, .22f, A(IceLight, .8f));
        for (int i = 0; i < Some(5); i++) Star(at + Spread() * .35f * tall + Vector3.up * .6f * tall, .16f, .35f, A(IceWhite, .9f), i * .05f, default, tag);
    }
    /// <summary>The barrier of an enemy that froze: a few cold lights rise around a hero.</summary>
    public static void Cooled(Vector3 at)
    {
        at.y = 0; for (int i = 0; i < Some(7); i++) { var p = at + Round_(i * 2.4f) * .34f + Vector3.up * Random.Range(.05f, .5f); Chip(p, Vector3.up * Random.Range(1.6f, 2.6f), Random.Range(.035f, .06f), .5f, IceWhite, Ice, 3, i * .03f); Star(p, .11f, .4f, A(IceWhite, .8f), i * .03f, Vector3.up * .8f); }
    }

    // ---------------------------------------------------------------- steel and ink

    static void Sparks(Vector3 at, Vector3 way, int many, float speed, float wide = .016f, float delay = 0)
    {
        for (int i = 0; i < many; i++) Spark(at, (Spread() * .85f + way).normalized * Random.Range(.45f, 1.2f) * speed, wide * Random.Range(.7f, 1.3f), Random.Range(.16f, .34f), A(Random.value < .7f ? Fire : Gleam, 1), 9, delay);
    }
    static void Drops(Vector3 at, Vector3 way, int many, float size, float delay = 0)
    {
        for (int i = 0; i < many; i++) Chip(at + Spread() * .08f, (Spread() * .7f + way).normalized * Random.Range(1.4f, 3.2f) + Vector3.up * Random.Range(.2f, 1.2f), size * Random.Range(.6f, 1.5f), Random.Range(.35f, .65f), InkSoft, Ink, 1.7f, delay);
    }
    /// <summary>A cut in the floor: a dark line with a pale edge, stone broken up beside it.</summary>
    static void Gash(Vector3 from, Vector3 to, float wide, float life, float delay)
    {
        from.y = to.y = .012f; var way = (to - from).normalized; var side = new Vector3(-way.z, 0, way.x); float far = (to - from).magnitude;
        Stroke(from, to, wide, life, A(Ink, .92f), Paint.Band, delay, .08f); Stroke(from - side * (wide * .55f), to - side * (wide * .55f), wide * .16f, life * .8f, A(Steel, .7f), Paint.Band, delay, .08f);
        for (int i = 0; i < Some(far * 4); i++) { float k = Random.value; var p = from + way * (far * k) + side * Random.Range(-1f, 1f) * wide; Spike(new Vector3(p.x, 0, p.z), side * Random.Range(-1.2f, 1.2f), Random.Range(.07f, .2f), Random.Range(.05f, .09f), life * Random.Range(.7f, 1), SteelDeep, Ink, delay + k * .06f); if (i % 3 == 0) Chip(p + Vector3.up * .05f, side * Random.Range(-1.5f, 1.5f) + Vector3.up * Random.Range(1.5f, 3), Random.Range(.05f, .1f), .7f, SteelDeep, Ink, 1.6f, delay + k * .06f); }
    }

    static void SteelHit(Vector3 at, Vector3 away, int grade)
    {
        float s = grade == 0 ? .6f : grade == 1 ? 1 : grade == 2 ? 1.3f : 1.7f;
        // One short straight cut across the body, on a slant of its own: a single line.
        float a = Random.Range(.35f, 1.0f) * (Random.value < .5f ? 1 : -1); var right = Vector3.Cross(FollowCam.Near, Vector3.up).normalized; var up = Vector3.Cross(right, FollowCam.Near).normalized; var cut = (right * Mathf.Cos(a) + up * Mathf.Sin(a)) * (.58f * s);
        var p = at + FollowCam.Near * .12f;
        Stroke(p - cut, p + cut, .19f * s, .28f, A(Ink, .95f), Paint.Band, 0, .25f); Stroke(p - cut * .92f, p + cut * .92f, .070f * s, .23f, A(Gleam, 1), Paint.Beam, 0, .25f);
        Flare(at, .34f * s, .15f, A(Fire, .9f)); Star(at, .55f * s, .18f, A(Gleam, 1)); Sparks(at, away * .8f, Some(5 + 4 * grade), 3.8f * s, .028f); Drops(at, away, Some(2 + 2 * grade), .05f * s);
        for (int i = 0; i < Some(grade); i++) Cloud(at + Spread() * .1f, away * .6f + Spread() * .3f, Random.Range(.14f, .22f) * s, Random.Range(.3f, .5f), A(InkSoft, .62f));
        if (grade < 2) return;
        var foot = new Vector3(at.x, 0, at.z) + away * .2f; var side = new Vector3(-away.z, 0, away.x); Gash(foot - side * .45f * s, foot + side * .45f * s + away * .2f, .15f * s, 1.3f, 0);
    }
    static void SteelSwing(Vector3 mid, Vector3 u, Vector3 v, float radius, bool heavy, Transform with)
    {
        float wide = heavy ? .27f : .18f, life = heavy ? .32f : .25f, span = heavy ? 175 : 140;
        Arc(mid, u, v, radius, span, wide, life * 1.1f, A(Ink, .90f), Paint.Band, 0, with);
        Arc(mid, u, v, radius + wide * .30f, span, wide * .26f, life * .9f, A(Steel, 1), Paint.Band, 0, with);
        Arc(mid, u, v, radius + wide * .40f, span, wide * .08f, life * .8f, A(Gleam, 1), Paint.Beam, 0, with);
        for (int i = 0; i < Some(heavy ? 5 : 3); i++) { float a = Random.Range(-.4f, .4f) * span * Mathf.Deg2Rad; var p = mid + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * (radius - .05f); var go = v * Mathf.Cos(a) - u * Mathf.Sin(a); Cloud(p, go * .9f, .12f, .45f, A(InkSoft, .42f), .04f); if (i % 2 == 0) Drops(p, go, 1, .04f, .05f); }
    }
    /// <summary>The drawn cut after three parries: one wide, long cut in front of her.</summary>
    public static void DrawnCut(Vector3 at, Vector3 way, float reach)
    {
        way.y = 0; way.Normalize(); var side = new Vector3(-way.z, 0, way.x); var mid = new Vector3(at.x, .78f, at.z); float r = reach * .86f;
        Arc(mid, way, side, r, 130, .62f, .46f, A(Ink, .92f), Paint.Band); Arc(mid, way, side, r + .2f, 130, .16f, .40f, A(Steel, 1), Paint.Band); Arc(mid, way, side, r + .27f, 130, .05f, .36f, A(Gleam, 1), Paint.Beam);
        Arc(new Vector3(at.x, .03f, at.z), way, side, r * .92f, 110, .11f, 1.0f, A(Ink, .8f), Paint.Band, .08f);
        for (int i = 0; i < Some(10); i++) { float a = Random.Range(-1f, 1f); var o = way * Mathf.Cos(a) + side * Mathf.Sin(a); Cloud(mid + o * r, o * .7f, Random.Range(.18f, .3f), .6f, A(InkSoft, .4f), .08f); Sparks(mid + o * r, o, 1, 2.6f, .016f, .08f); }
    }
    /// <summary>Steel meets steel: a hard white flash at the meeting place, sparks fly to all sides, a ring runs out.</summary>
    public static void Parry(Vector3 at, Vector3 out_)
    {
        out_.y = 0; out_.Normalize(); var p = at + FollowCam.Near * .25f;
        Flare(p, .55f, .13f, A(Fire, 1)); Star(p, .95f, .20f, A(Gleam, 1)); Star(p, .55f, .26f, A(Fire, 1), .03f);
        Sparks(p, out_ * .5f, Some(16), 5.2f, .022f); Sparks(p, Vector3.up * .4f, Some(6), 3.2f, .014f, .03f);
        Wave(new Vector3(at.x, 0, at.z), .2f, 1.1f, .24f, A(Steel, .5f)); Cloud(p, out_ * .5f, .25f, .35f, A(InkSoft, .35f));
    }
    /// <summary>Her cut back after a parry, over everybody in front of her.</summary>
    public static void Riposte(Vector3 at, Vector3 way, float reach, float degrees)
    {
        way.y = 0; way.Normalize(); var side = new Vector3(-way.z, 0, way.x); var mid = new Vector3(at.x, .72f, at.z); float r = reach * .78f;
        Arc(mid, way, side, r, degrees * 2, .40f, .36f, A(Ink, .90f), Paint.Band); Arc(mid, way, side, r + .13f, degrees * 2, .10f, .30f, A(Steel, 1), Paint.Band); Arc(mid, way, side, r + .17f, degrees * 2, .035f, .27f, A(Gleam, 1), Paint.Beam);
        for (int i = 0; i < Some(7); i++) { float a = Random.Range(-1f, 1f) * degrees * Mathf.Deg2Rad; var o = way * Mathf.Cos(a) + side * Mathf.Sin(a); Drops(mid + o * r, o, 1, .05f, .06f); Cloud(mid + o * r, o * .5f, .2f, .45f, A(InkSoft, .34f), .06f); }
    }
    /// <summary>The stance: ink wells up around her feet and a ring runs out as far as her call.</summary>
    public static void Stance(Vector3 at, float wide, float wait)
    {
        at.y = 0; Wave(at, wide * .9f, .5f, wait, A(Ink, .45f)); Wave(at, .4f, wide, .40f, A(Steel, .7f), wait); Flare(at + Vector3.up * .9f, .8f, .25f, A(Gleam, .7f), wait);
        for (int i = 0; i < Some(12); i++) { var o = Round_(i * 6.28f / 12); Cloud(at + o * .5f + Vector3.up * .1f, Vector3.up * Random.Range(.5f, 1.1f) + o * .25f, Random.Range(.2f, .32f), .7f, A(InkSoft, .45f), wait + i * .01f); Spike(at + o * .72f, o * .5f, .16f, .05f, .9f, Steel, SteelDeep, wait); }
    }
    /// <summary>While the stance holds: two thin strokes of ink and steel circle low around her. She is followed until End(tag).</summary>
    public static void Guarding(Transform her, float seconds, int tag)
    {
        for (int i = 0; i < 2; i++) Add(new Bit { what = What.Orb, mode = 1, from = her, life = seconds, size = .58f + i * .08f, turn = i * Mathf.PI, spin = 3.2f, tone = i == 0 ? A(Ink, .9f) : A(Steel, .95f), tag = tag, wide = i == 0 ? .19f : .085f });
        Floor(her.position, .75f, seconds, A(InkSoft, .40f), 0, tag);
    }
    /// <summary>She sheathes: ink gathers along the line and a last gleam shows at her hip.</summary>
    public static void Sheathe(Vector3 at, Vector3 end, float half, float seconds)
    {
        at.y = end.y = 0; var way = (end - at).normalized; var side = new Vector3(-way.z, 0, way.x); float far = (end - at).magnitude;
        Stroke(at + Vector3.up * .02f, end + Vector3.up * .02f, .05f, seconds + .1f, A(Ink, .85f), Paint.Band, 0, .9f);
        for (int i = 0; i < Some(20); i++) { float k = Random.value; var p = at + way * (far * k) + side * Random.Range(-1f, 1f) * half; Cloud(p + Vector3.up * .1f, -side * Vector3.Dot(p - at, side) * 1.4f + Vector3.up * .2f, Random.Range(.16f, .28f), seconds * .8f, A(InkSoft, .45f), k * seconds * .5f); }
        Star(at + Vector3.up * .62f + way * .2f, .5f, .2f, A(Gleam, 1), seconds - .18f); Flare(at + Vector3.up * .62f + way * .2f, .25f, .18f, A(Gleam, .9f), seconds - .18f);
    }
    /// <summary>One cut through the whole line.</summary>
    public static void Sever(Vector3 at, Vector3 end, float half)
    {
        at.y = end.y = 0; var way = (end - at).normalized; var side = new Vector3(-way.z, 0, way.x); float far = (end - at).magnitude; var up = Vector3.up * .82f;
        Stroke(at + up, end + up, .72f, .50f, A(Ink, .94f), Paint.Band, 0, .14f); Stroke(at + up + Vector3.up * .06f, end + up + Vector3.up * .06f, .17f, .44f, A(Steel, 1), Paint.Band, 0, .14f); Stroke(at + up + Vector3.up * .08f, end + up + Vector3.up * .08f, .06f, .40f, A(Gleam, 1), Paint.Beam, 0, .14f);
        Gash(at + way * .5f, end, .24f, 2.0f, .05f);
        for (int i = 0; i < Some(22); i++) { float k = (i + Random.value) / Some(22); var p = at + way * (far * k); Cloud(p + up, side * Random.Range(-1f, 1f) + Vector3.up * Random.Range(.1f, .6f), Random.Range(.22f, .4f), .8f, A(InkSoft, .42f), .1f + k * .05f); Sparks(p + up, side * (i % 2 * 2 - 1), 2, 4, .02f, k * .07f); Drops(p + up, side * (i % 2 * 2 - 1) * half, 1, .075f, .06f + k * .05f); }
        Star(end + up, 1.1f, .25f, A(Gleam, 1), .08f);
    }
    /// <summary>The barrier her cut leaves: a steel gleam passes up a hero.</summary>
    // ---------------------------------------------------------------- Reinhart: steel that holds. Suyin: her gourd and her drawn blade.

    static readonly Color Brass = new(1.20f, .86f, .42f), Gourd = new(.62f, .34f, .10f);
    /// <summary>Plates of steel come out of the floor on a ring, low in front of nobody's face, and a ring of light runs to the reach. wait: seconds until the skill works.</summary>
    public static void Rampart(Vector3 at, float wide, float wait, bool great)
    {
        at.y = 0; int many = great ? 14 : 9; float high = great ? .62f : .40f, start = Random.Range(0, 6.28f);
        for (int i = 0; i < many; i++) { var out_ = Round_(start + i * 6.28f / many); Spike(at + out_ * (wide * .9f), out_ * .18f, high * Random.Range(.85f, 1.1f), high * .34f, .75f, Steel, SteelDeep, wait + i * .008f); Star(at + out_ * (wide * .9f) + Vector3.up * high, .16f, .22f, Gleam, wait + .08f); }
        Wave(at, wide * .25f, wide, .40f, A(Gleam, .8f), wait); Wave(at, wide * .15f, wide * .8f, .55f, A(Brass, .5f), wait + .08f);
    }
    /// <summary>Her gourd: drops of amber drink rise from her while she takes it, then a cut of steel runs round the reach.</summary>
    public static void Drawn(Vector3 at, float wide, float wait)
    {
        at.y = 0; for (int i = 0; i < Some(14); i++) { float a = Random.Range(0, 6.28f); Spark(at + Round_(a) * Random.Range(.15f, .5f) + Vector3.up * Random.Range(.2f, .9f), Vector3.up * Random.Range(.5f, 1.3f), .030f, Random.Range(.35f, .6f), Brass, -1, Random.Range(0, wait)); }
        Floor(at, wide * .55f, wait + .4f, A(Gourd, .22f)); Arc(at + Vector3.up * .45f, Vector3.right, Vector3.forward, wide * .92f, 340, .10f, .30f, A(Steel, 1), Paint.Band, wait); Arc(at + Vector3.up * .47f, Vector3.right, Vector3.forward, wide * .92f, 340, .035f, .24f, A(Gleam, 1), Paint.Beam, wait + .02f); Wave(at, wide * .3f, wide, .35f, A(Brass, .6f), wait);
    }
    /// <summary>Two cuts cross over the place she passes, amber under steel.</summary>
    public static void Crossing(Vector3 at, float wait)
    {
        at.y = 0; var mid = at + Vector3.up * .8f;
        for (int i = -1; i < 2; i += 2) { var way = new Vector3(i * .62f, .55f, 0); Stroke(mid - way, mid + way, .11f, .26f, A(Brass, .7f), Paint.Band, wait); Stroke(mid - way * 1.05f, mid + way * 1.05f, .040f, .22f, A(Gleam, 1), Paint.Beam, wait + .02f); }
        Flare(mid, .4f, .14f, A(Gleam, .9f), wait);
    }

    public static void Covered(Vector3 at, float wait)
    {
        at.y = 0; Wave(at, .75f, .45f, .4f, A(Steel, .65f), wait); for (int i = 0; i < Some(3); i++) Star(at + Round_(i * 2.1f) * .4f + Vector3.up * (.2f + .35f * i), .22f, .3f, A(Gleam, .9f), wait + i * .08f, Vector3.up * .5f);
    }

    // ---------------------------------------------------------------- night and stars

    static void Motes(Vector3 at, int many, float speed, float size, float life, float delay = 0, int tag = 0)
    {
        for (int i = 0; i < many; i++) Star(at + Spread() * size * 2, size * Random.Range(.6f, 1.4f), life * Random.Range(.6f, 1.2f), A(Random.value < .7f ? Starlight : Rose, 1), delay, Spread() * speed, tag);
    }
    /// <summary>Night stone: small dark rocks with violet edges that fly from where a star strikes.</summary>
    static void Rubble(Vector3 at, int many, float size, float delay = 0)
    {
        for (int i = 0; i < many; i++) { var o = Round_(Random.Range(0, 6.28f)); Chip(at + o * .15f + Vector3.up * .08f, o * Random.Range(1f, 2.6f) + Vector3.up * Random.Range(1.6f, 3.4f), size * Random.Range(.7f, 1.8f), Random.Range(.6f, 1.0f), Rock, RockDeep, 1.3f, delay); }
    }
    static void Burst(Vector3 foot, float wide, float delay)
    {
        foot.y = 0; var p = foot + Vector3.up * .45f;
        Flare(p, wide * 1.1f, .22f, A(Violet, 1), delay); Star(p, wide * 1.6f, .24f, A(Starlight, 1), delay);
        Wave(foot, .15f, wide, .30f, A(Violet, .9f), delay); Floor(foot, wide * .75f, 1.3f, A(Deep, .85f), delay);
        float start = Random.Range(0, 6.28f); for (int i = 0; i < Some(8); i++) { var o = Round_(start + i * 6.28f / 8); float h = wide * Random.Range(.28f, .55f); Spike(foot + o * wide * Random.Range(.28f, .44f), o * .9f, h, h * .30f, 1.0f, Rock, RockDeep, delay + .02f); Stroke(foot + o * wide * .18f + Vector3.up * .016f, foot + o * wide * Random.Range(.62f, .85f) + Vector3.up * .016f, .06f, 1.2f, A(Violet, .9f), Paint.Beam, delay, .1f); /* cracks of light between the broken stone */ }
        Rubble(foot, Some(7), .09f, delay); Motes(p, Some(8), 1.8f, .09f, .55f, delay);
        for (int i = 0; i < Some(4); i++) Cloud(p + Spread() * .15f, Spread() * .8f + Vector3.up * .3f, Random.Range(.25f, .4f) * wide, .7f, A(Dusk, .5f), delay);
    }
    /// <summary>A star falls on this place; it is there after so many seconds.</summary>
    public static void Falls(Vector3 at, float seconds, float size)
    {
        at.y = 0; Add(new Bit { what = What.Falls, at = at, axis = new Vector3(-1.3f, 4.6f, .7f), life = seconds, size = size });
        Floor(at, .55f, seconds, A(Dusk, .42f));
    }
    public static void StarLands(Vector3 at, float wide) => Burst(at, wide, 0);
    static void NightHit(Vector3 at, Vector3 away, int grade)
    {
        float s = grade == 0 ? .6f : grade == 1 ? 1 : grade == 2 ? 1.25f : 1.5f;
        Flare(at, .30f * s, .18f, A(Violet, 1)); Star(at, .58f * s, .22f, A(Starlight, 1)); Motes(at, Some(3 + 2 * grade), 1.6f * s, .07f, .45f);
        for (int i = 0; i < Some(1 + grade); i++) Cloud(at + Spread() * .1f, away * .5f + Spread() * .3f, Random.Range(.15f, .25f) * s, .45f, A(Dusk, .5f));
        for (int i = 0; i < Some(grade + 1); i++) Chip(at, (Spread() + away).normalized * Random.Range(1.5f, 2.8f) + Vector3.up, .06f * s, .5f, Rock, RockDeep, 1.4f);
    }
    static void NightSwing(Vector3 mid, Vector3 u, Vector3 v, float radius, bool heavy, Transform with)
    {
        float wide = heavy ? .22f : .16f, life = .34f, span = heavy ? 160 : 130;
        Arc(mid, u, v, radius, span, wide, life, A(Deep, .7f), Paint.Band, 0, with); Arc(mid, u, v, radius + wide * .2f, span, wide * .22f, life * .9f, A(Violet, .9f), Paint.Beam, 0, with);
        for (int i = 0; i < Some(6); i++) { float a = (i / 5f - .5f) * span * Mathf.Deg2Rad; var p = mid + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * (radius + Random.Range(-.12f, .16f)); Star(p, Random.Range(.08f, .15f), .4f, A(Starlight, 1), i * .02f, Vector3.up * -.15f, 0); }
    }
    /// <summary>She points: a little of the night gathers at her hand.</summary>
    public static void Pointing(Vector3 hand) { Flare(hand, .24f, .3f, A(Violet, .9f)); Star(hand, .28f, .3f, A(Starlight, 1)); Motes(hand, Some(4), .5f, .05f, .4f); }
    /// <summary>Dark Star is chosen: a point of night grows over the place.</summary>
    public static void Seeds(Vector3 at, float seconds)
    {
        at.y = 0; var p = at + Vector3.up * .95f; Add(new Bit { what = What.Orb, at = p, life = seconds + .05f, size = .24f, tone = A(Violet, 1) });
        for (int i = 0; i < Some(8); i++) { var o = Spread(); Star(p + o * .7f, .08f, seconds, A(Starlight, 1), 0, -o * (.6f / seconds)); }
    }
    /// <summary>The dark star draws for so many seconds from as far as wide: a black heart with a bright violet rim, night streaming into it.</summary>
    public static void Draws(Vector3 at, float wide, float seconds)
    {
        at.y = 0; var p = at + Vector3.up * .95f; Add(new Bit { what = What.Orb, at = p, life = seconds, size = .46f, tone = A(Violet, 1), mode = 2 });
        Floor(at, wide * .55f, seconds, A(Deep, .50f));
        for (int i = 0; i < Some(9); i++) { float a = i * 6.28f / 9; Add(new Bit { what = What.Arc, at = at + Vector3.up * (.10f + .09f * (i % 4)), axis = Round_(a), side = Round_(a + Mathf.PI / 2), size = wide * .85f, turn = 2.6f, wide = .13f, life = seconds, tone = A(i % 3 == 0 ? Violet : Dusk, .62f), paint = Paint.Band, mode = 1, spin = 2.2f }); }
        for (int i = 0; i < Some(30); i++) { float wait = Random.Range(0, seconds - .4f), a = Random.Range(0, 6.28f); var from = at + Round_(a) * Random.Range(.5f, 1f) * wide + Vector3.up * Random.Range(.1f, 1.2f); Star(from, Random.Range(.08f, .14f), .42f, A(Starlight, 1), wait, (p - from) / .46f); }
    }
    /// <summary>The dark star bursts.</summary>
    public static void Collapses(Vector3 at, float wide) { at.y = 0; Burst(at, wide, 0); Flare(at + Vector3.up * .95f, 1.2f, .2f, A(Starlight, .9f)); Motes(at + Vector3.up * .95f, Some(14), 3, .1f, .7f); }
    /// <summary>Nightfall: the night lies down in the circle and stars stand in it until the dawn (End(tag)).</summary>
    public static void Night(Vector3 at, float wide, float wait, int tag)
    {
        at.y = 0; Add(new Bit { what = What.Night, at = at, size = wide, life = 12, tone = A(Deep, .33f), tag = tag });          // phones: at most a third darker
        Wave(at, wide * 1.02f, wide * .4f, wait, A(Violet, .6f));
        for (int i = 0; i < Some(34); i++) { var p = at + Round_(i * 2.4f) * wide * Mathf.Sqrt((i + .5f) / Some(34)) + Vector3.up * Random.Range(1.7f, 2.9f); Star(p, Random.Range(.09f, .20f), 6, A(i % 4 == 0 ? Rose : Starlight, .95f), Random.Range(0, wait), default, tag); }
        for (int i = 0; i < Some(12); i++) { var o = Round_(i * 6.28f / 12); Cloud(at + o * wide * .8f + Vector3.up * .2f, o * -.25f, Random.Range(.5f, .8f), 2.2f, A(Deep, .26f), Random.Range(0, wait), tag); }
    }
    /// <summary>The stars of one enemy burst: a shaft of starlight falls on it.</summary>
    public static void Bursts(Vector3 at, int stars)
    {
        at.y = 0; float s = Mathf.Min(3, stars) / 3f; var top = at + new Vector3(-.5f, 3.4f, .2f);
        Stroke(top, at + Vector3.up * .1f, .24f + .1f * s, .30f, A(Violet, 1), Paint.Beam, 0, .2f); Stroke(top, at + Vector3.up * .1f, .08f, .24f, A(Starlight, 1), Paint.Beam, 0, .2f);
        Burst(at, .8f + .35f * s, .06f);
        for (int i = 0; i < stars; i++) Star(at + Round_(i * 2.1f) * .35f + Vector3.up * 1.1f, .34f, .28f, A(Starlight, 1), .03f * i);
    }
    public static void Dawn(Vector3 at, float wide) { at.y = 0; Wave(at, wide * .3f, wide * 1.05f, .45f, A(Rose, .65f)); Flare(at + Vector3.up * .5f, wide * .7f, .45f, A(Violet, .35f)); }
    /// <summary>A hero of the night rises again: stars climb around her.</summary>
    static void NightRise(Vector3 at) { Wave(at, .9f, .3f, .7f, A(Violet, .7f)); for (int i = 0; i < Some(16); i++) Star(at + Round_(i * .9f) * .42f + Vector3.up * (.05f * i), .14f, .55f, A(Starlight, 1), i * .04f, Vector3.up * 1.1f); Flare(at + Vector3.up * .8f, .8f, .6f, A(Violet, .5f), .1f); }

    // ---------------------------------------------------------------- what every one of the three has

    /// <summary>A blow of one of the three lands. craft: whose; grade: 0 it only makes flinch, 1 usual, 2 heavy, 3 ultimate.</summary>
    public static void Hit(Hits.Look craft, Vector3 at, Vector3 away, int grade)
    {
        away.y = 0; away = away.sqrMagnitude > .001f ? away.normalized : Vector3.right;
        if (craft == Hits.Look.Ice) IceHit(at, away, grade); else if (craft == Hits.Look.Steel) SteelHit(at, away, grade); else NightHit(at, away, grade);
    }
    /// <summary>The sweep of a blow. mid: what it turns around; u: to the middle of its way; v: the way it goes.</summary>
    public static void Swing(Hits.Look craft, Vector3 mid, Vector3 u, Vector3 v, float radius, bool heavy, Transform with)
    {
        if (craft == Hits.Look.Ice) IceSwing(mid, u, v, radius, heavy, with); else if (craft == Hits.Look.Steel) SteelSwing(mid, u, v, radius, heavy, with); else NightSwing(mid, u, v, radius, heavy, with);
    }
    /// <summary>A thrust: a straight stroke from the joint past the tip.</summary>
    public static void Thrust(Hits.Look craft, Vector3 from, Vector3 to, bool heavy)
    {
        var way = (to - from).normalized; float wide = heavy ? .22f : .15f;
        Color body = craft == Hits.Look.Ice ? A(Ice, .9f) : craft == Hits.Look.Steel ? A(Ink, .9f) : A(Deep, .8f), edge = craft == Hits.Look.Ice ? A(IceWhite, 1) : craft == Hits.Look.Steel ? A(Gleam, 1) : A(Violet, 1);
        Stroke(from, to + way * .35f, wide, .26f, body, Paint.Band); Stroke(from + way * .2f, to + way * .42f, wide * .26f, .22f, edge, Paint.Beam);
        if (craft == Hits.Look.Ice) Splinters(to, way, Some(4), .045f, 1.8f, .45f); else if (craft == Hits.Look.Steel) { Sparks(to + way * .3f, way, Some(3), 2.4f); Drops(to, way, Some(2), .035f); } else Motes(to, Some(4), 1, .06f, .4f);
    }
    /// <summary>A blow was stopped by her arms or her barrier.</summary>
    public static void Guard(Hits.Look craft, Vector3 at, Vector3 away, bool perfect)
    {
        if (craft == Hits.Look.Steel) { Parry(at, away); return; }
        if (craft == Hits.Look.Ice) { Flare(at, .35f, .15f, A(IceLight, 1)); Star(at, perfect ? .8f : .5f, .2f, A(IceWhite, 1)); Splinters(at, away, Some(perfect ? 10 : 5), .05f, 2.8f, .6f); Cloud(at, away * .5f, .25f, .4f, A(Mist, .4f)); return; }
        Flare(at, .4f, .2f, A(Violet, 1)); Star(at, perfect ? .8f : .5f, .22f, A(Starlight, 1)); Motes(at, Some(perfect ? 12 : 6), 2, .07f, .45f);
    }
    /// <summary>She rises again.</summary>
    public static void Rise(Hits.Look craft, Vector3 at)
    {
        at.y = 0;
        if (craft == Hits.Look.Ice) { Rime(at, .9f, 1.2f); Crystals(at, .5f, Some(8), .5f, .9f); Cooled(at); Flare(at + Vector3.up * .8f, .8f, .5f, A(IceLight, .6f)); }
        else if (craft == Hits.Look.Steel) { Wave(at, .9f, .3f, .7f, A(Ink, .6f)); for (int i = 0; i < Some(10); i++) Cloud(at + Round_(i * .63f) * .4f, Vector3.up * 1.2f, .24f, .7f, A(InkSoft, .45f), i * .03f); Covered(at, .2f); }
        else NightRise(at);
    }

    // ---------------------------------------------------------------- the mesh

    static Vector3 camRight, camUp, camNear;
    static readonly Vector3 sun = new Vector3(-.78f, .58f, -.24f).normalized;

    static int Corner(Vector3 at, Color tone, float u, float v, Paint paint, float own) { Points[Count] = new Point { at = at, tone = tone, uv = new Vector2(u, v), how = new Vector2((float)paint, own) }; return Count++; }
    static bool Full(int corners, int indices) => Count + corners > Room || order + indices > Corners;
    static void Tri(int a, int b, int c) { Order[order++] = (ushort)a; Order[order++] = (ushort)b; Order[order++] = (ushort)c; }
    static void Quad(Vector3 mid, Vector3 x, Vector3 y, Color tone, Paint paint, float own)
    {
        if (Full(4, 6)) return; int a = Corner(mid - x - y, tone, -1, -1, paint, own); Corner(mid - x + y, tone, -1, 1, paint, own); Corner(mid + x + y, tone, 1, 1, paint, own); Corner(mid + x - y, tone, 1, -1, paint, own); Tri(a, a + 1, a + 2); Tri(a, a + 2, a + 3);
    }
    /// <summary>A stroke through so many places; at(i) is where, wide how thick there.</summary>
    static readonly Vector3[] way_ = new Vector3[25]; static readonly float[] thick = new float[25];
    static void Ribbon(int n, Color tone, Paint paint, float own)
    {
        if (Full(n * 2, (n - 1) * 6)) return; int first = Count;
        for (int i = 0; i < n; i++)
        {
            var along = way_[Mathf.Min(n - 1, i + 1)] - way_[Mathf.Max(0, i - 1)]; var across = Vector3.Cross(along, camNear); across = across.sqrMagnitude > 1e-9f ? across.normalized : camUp;
            Corner(way_[i] - across * (thick[i] / 2), tone, i / (float)(n - 1), -1, paint, own); Corner(way_[i] + across * (thick[i] / 2), tone, i / (float)(n - 1), 1, paint, own);
        }
        for (int i = 0; i < n - 1; i++) { int a = first + i * 2; Tri(a, a + 1, a + 3); Tri(a, a + 3, a + 2); }
    }
    static readonly Vector3[] ring = new Vector3[6];
    /// <summary>A crystal: a ring of so many corners around at + axis * belly, a point at both ends. Only the faces towards the camera are laid, so a body needs no sorting of its own.</summary>
    static void Crystal(Vector3 foot, Vector3 axis, float high, float thick_, float belly, float turn, Color tone, Color rim, float alpha, float own)
    {
        const int sides = 5; if (Full(sides * 6, sides * 6)) return; axis = axis.sqrMagnitude > 1e-6f ? axis.normalized : Vector3.up;
        var u = Vector3.Cross(axis, Mathf.Abs(axis.y) < .9f ? Vector3.up : Vector3.right).normalized; var v = Vector3.Cross(axis, u); Vector3 mid = foot + axis * (high * belly), tip = foot + axis * high;
        for (int i = 0; i < sides; i++) { float a = turn + i * 6.2832f / sides, r = thick_ * (1 + .28f * Mathf.Sin(own * 3 + i * 2.3f)); ring[i] = mid + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * r; }
        for (int i = 0; i < sides; i++)
        {
            var p = ring[i]; var q = ring[(i + 1) % sides];
            Face(p, q, tip, mid, tone, rim, alpha, own); Face(q, p, foot, mid, tone, rim, alpha, own);
        }
    }
    static void Face(Vector3 a, Vector3 b, Vector3 c, Vector3 inside, Color tone, Color rim, float alpha, float own)
    {
        var n = Vector3.Cross(b - a, c - a); if (n.sqrMagnitude < 1e-12f) return; n.Normalize(); if (Vector3.Dot(n, (a + b + c) / 3 - inside) < 0) n = -n;
        float seen = Vector3.Dot(n, camNear); if (seen <= 0) return;
        float lit = Mathf.Clamp01(Vector3.Dot(n, sun) * 1.05f + .28f), edge = 1 - seen; edge *= edge;
        var col = Color.Lerp(rim, tone, lit); col = Color.Lerp(col, new Color(1.1f, 1.15f, 1.25f), edge * .45f * Mathf.Clamp01((tone.b - .55f) * 3) + (lit > .86f ? .18f * Mathf.Clamp01((tone.b - .55f) * 3) : 0)); col.a = alpha;
        // One side of a face a little darker than the other, and the point bright: the edges between the faces are seen.
        var low = Color.Lerp(col, rim, .34f); float shine = Mathf.Clamp01((tone.b - .55f) * 3) + .15f; var lifted = Color.Lerp(col, new Color(1, 1, 1), .14f * shine); var high = Color.Lerp(col, new Color(1, 1, 1), .30f * lit * shine); low.a = lifted.a = high.a = alpha;
        int k = Corner(a, low, 0, 0, Paint.Solid, own); Corner(b, lifted, 1, 0, Paint.Solid, own); Corner(c, high, .5f, 1, Paint.Solid, own); Tri(k, k + 1, k + 2);
    }

    static float Out(float u) { u = Mathf.Clamp01(u); return 1 - (1 - u) * (1 - u) * (1 - u); }
    static float In(float u) => Mathf.Clamp01(u / .12f);
    static float Fade(float age, float life, float tail) => 1 - Mathf.Clamp01((age - life * (1 - tail)) / Mathf.Max(.001f, life * tail));

    /// <summary>Lays everything for this picture and lets it grow older. near: towards the camera. Gives back how many indices there are.</summary>
    public static int Step(float dt, Vector3 near)
    {
        Count = order = 0; camNear = near.normalized; camRight = Vector3.Cross(camNear, Vector3.up).normalized; camUp = Vector3.Cross(camRight, camNear).normalized;
        for (int i = 0; i < Most; i++)
        {
            ref var b = ref all[i]; if (b.what == What.Free) continue;
            if (b.delay > 0) { b.delay -= dt; if (b.delay > 0) continue; if (b.life <= 0) b.what = What.Free; continue; }
            Move(ref b, dt); b.age += dt; if (b.age >= b.life) { b.what = What.Free; b.from = b.to = null; }
        }
        // The floor first, then what is soft, then the bodies, and the light over all.
        for (int layer = 0; layer < 4; layer++)
            for (int i = 0; i < Most; i++) { ref var b = ref all[i]; if (b.what != What.Free && b.delay <= 0 && Layer(b) == layer) Lay(ref b); }
        return order;
    }
    static int Layer(in Bit b) => b.what switch
    {
        What.Floor or What.Wave or What.Night => 0, What.Cloud => 1, What.Chip or What.Spike or What.Chain => 2, What.Stroke or What.Arc => b.at.y < .1f && b.from == null ? 0 : b.paint == Paint.Beam ? 3 : 1, _ => 3
    };
    static void Move(ref Bit b, float dt)
    {
        switch (b.what)
        {
            case What.Chip:
                b.vel.y -= b.gravity * dt; b.at += b.vel * dt; b.turn += b.spin * dt;
                if (b.at.y < b.wide) { b.at.y = b.wide; if (b.vel.y < -1.4f) { b.vel.y = -b.vel.y * .3f; b.vel.x *= .55f; b.vel.z *= .55f; b.spin *= .5f; } else { b.vel = default; b.spin = 0; b.axis.y *= .9f; } }
                break;
            case What.Spark: b.vel.y -= b.gravity * dt; b.vel *= 1 - 2.5f * dt; b.at += b.vel * dt; if (b.at.y < .02f) { b.at.y = .02f; b.vel.y = -b.vel.y * .4f; } break;
            case What.Cloud: b.vel *= 1 - Mathf.Min(1, 2.6f * dt); b.at += b.vel * dt; b.turn += b.spin * dt; break;
            case What.Star: b.at += b.vel * dt; break;
        }
    }
    static void Lay(ref Bit b)
    {
        float age = b.age, u = Mathf.Clamp01(age / b.life), own = b.own; var tone = b.tone;
        switch (b.what)
        {
            case What.Cloud:
            {
                float s = b.size * (.6f + .7f * Out(u)); tone.a *= In(u) * Fade(age, b.life, .7f); float c = Mathf.Cos(b.turn), sn = Mathf.Sin(b.turn);
                Quad(b.at, (camRight * c + camUp * sn) * s, (camUp * c - camRight * sn) * s, tone, Paint.Soft, own); break;
            }
            case What.Flare: { float s = b.size * (.7f + .5f * Out(u)); tone.a *= 1 - u * u; Quad(b.at, camRight * s, camUp * s, tone, Paint.Glow, own); break; }
            case What.Star:
            {
                float s = b.size * Out(age / .08f) * (.82f + .18f * Mathf.Sin(age * 9 + own)); tone.a *= Fade(age, b.life, .45f); float c = Mathf.Cos(b.turn), sn = Mathf.Sin(b.turn);
                Quad(b.at, (camRight * c + camUp * sn) * s / 2, (camUp * c - camRight * sn) * s / 2, tone, Paint.Glint, own); break;
            }
            case What.Spark:
            {
                var tail = b.vel * .045f; if (tail.magnitude < .03f) tail = Vector3.up * .03f; tone.a *= Fade(age, b.life, .5f);
                way_[0] = b.at - tail; way_[1] = b.at - tail * .45f; way_[2] = b.at + tail * .1f; thick[0] = 0; thick[1] = b.wide * 2; thick[2] = b.wide; Ribbon(3, tone, Paint.Beam, own); break;
            }
            case What.Chip:
            {
                float keep = Fade(age, b.life, .25f), s = b.size * (.4f + .6f * keep);
                var axis = Quaternion.AngleAxis(b.turn * 57.3f, camNear) * b.axis; Crystal(b.at - axis.normalized * (s / 2), axis, s, s * b.wide / b.size, .42f, b.turn, b.tone, b.rim, keep < .5f ? keep * 2 : 1, own); break;
            }
            case What.Spike:
            {
                float grow = Out(age / .09f) * (1 + .18f * Mathf.Sin(Mathf.Clamp01(age / .2f) * 3.1416f)), keep = Fade(age, b.life, .3f);
                Crystal(b.at - Vector3.up * .02f, b.axis, b.size * grow * (.35f + .65f * keep), b.wide * (.6f + .4f * grow), .28f, b.turn, b.tone, b.rim, Mathf.Clamp01(keep * 2.2f), own); break;
            }
            case What.Floor:
            {
                float s = b.size * (.45f + .55f * Out(age / .16f)); tone.a *= Fade(age, b.life, .45f); var x = Round_(b.turn) * s;
                Quad(new Vector3(b.at.x, .014f, b.at.z), x, new Vector3(-x.z, 0, x.x), tone, b.paint, own); break;
            }
            case What.Wave:
            {
                float s = Mathf.Lerp(b.size, b.wide, Out(u)); tone.a *= In(u) * (1 - u * u); Quad(new Vector3(b.at.x, .02f, b.at.z), Vector3.right * (s * 1.16f), Vector3.forward * (s * 1.16f), tone, Paint.Ring, own); break;
            }
            case What.Night:
            {
                float s = b.size * (.6f + .4f * Out(age / .5f)); tone.a *= Out(age / .4f) * Fade(age, b.life, Mathf.Min(1, .3f / b.life)); Quad(new Vector3(b.at.x, .010f, b.at.z), Vector3.right * s, Vector3.forward * s, tone, Paint.Sky, own); break;
            }
            case What.Arc:
            {
                const int n = 19; var mid = b.from ? b.from.position + b.at : b.at; float head, tail;
                if (b.mode == 1) { head = .5f * b.turn; tail = -.5f * b.turn; } else { head = Mathf.Lerp(-.5f, .5f, Out(u / .42f)) * b.turn; tail = Mathf.Lerp(-.5f, .5f, Mathf.Pow(Mathf.Clamp01((u - .16f) / .84f), 1.6f)) * b.turn; }
                if (head - tail < .02f) break; float turned = b.mode == 1 ? age * b.spin : 0, wide = b.wide * (1 - .5f * u);
                for (int i = 0; i < n; i++)
                {
                    float k = i / (float)(n - 1), a = Mathf.Lerp(tail, head, k) + turned, r = b.size;
                    if (b.mode == 1) r *= Mathf.Lerp(1, .14f, k) * (1 - .3f * u);          // a stream into the dark star
                    way_[i] = mid + (b.axis * Mathf.Cos(a) + b.side * Mathf.Sin(a)) * r; thick[i] = wide * Mathf.Sin(Mathf.PI * Mathf.Clamp(.06f + .9f * Mathf.Pow(k, .75f), 0, 1));
                }
                tone.a *= b.mode == 1 ? In(u) * Fade(age, b.life, .25f) : Fade(age, b.life, .45f); Ribbon(n, tone, b.paint, own); break;
            }
            case What.Stroke:
            {
                const int n = 13; float run = Out(u / b.turn), wide = b.wide * (1 - .65f * Mathf.Clamp01((u - b.turn) / (1 - b.turn)));
                for (int i = 0; i < n; i++) { float k = i / (float)(n - 1); way_[i] = b.at + b.axis * (k * run); thick[i] = wide * Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * (.04f + .92f * k))), .6f); }
                tone.a *= Fade(age, b.life, .5f); Ribbon(n, tone, b.paint, own); break;
            }
            case What.Orb when b.mode == 1:          // a stroke that circles around somebody
            {
                const int n = 15; var mid = (b.from ? b.from.position : b.at) + Vector3.up * (.34f + .06f * Mathf.Sin(age * 3 + b.turn)); float head = b.turn + age * b.spin;
                for (int i = 0; i < n; i++) { float k = i / (float)(n - 1), a = head - (1 - k) * 2.4f; way_[i] = mid + Round_(a) * b.size; thick[i] = b.wide * Mathf.Sin(Mathf.PI * (.05f + .9f * k)); }
                tone.a *= In(age / .3f) * Fade(age, b.life, .12f); Ribbon(n, tone, tone.r > .5f ? Paint.Beam : Paint.Band, own); break;
            }
            case What.Orb:
            {
                float s = b.size * (b.mode == 2 ? Out(age / .25f) * (1 + .06f * Mathf.Sin(age * 14)) * (1 - .35f * Mathf.Clamp01((u - .88f) / .12f)) : Out(u));
                Quad(b.at, camRight * s * 3.1f, camUp * s * 3.1f, A(Violet, .34f), Paint.Glow, own); Quad(b.at, camRight * s * 1.45f, camUp * s * 1.45f, tone, Paint.Orb, own); break;
            }
            case What.Chain: LayChain(ref b, u); break;
            case What.Falls:
            {
                float k = u * u * .55f + u * .45f; var p = b.at + b.axis * (1 - k) + Vector3.up * .12f; var back = b.axis.normalized * (1.5f * Mathf.Min(1, u * 3));
                for (int i = 0; i < 9; i++) { float t = i / 8f; way_[i] = p + back * (1 - t); thick[i] = .26f * b.size * t; }
                Ribbon(9, A(Violet, .95f), Paint.Beam, own); for (int i = 0; i < 9; i++) thick[i] *= .3f; Ribbon(9, A(Starlight, 1), Paint.Beam, own);
                float s = .34f * b.size * (.6f + .4f * k); Quad(p, camRight * s, camUp * s, A(Violet, .9f), Paint.Glow, own); float c = Mathf.Cos(age * 5), sn = Mathf.Sin(age * 5); Quad(p, (camRight * c + camUp * sn) * s * 1.25f, (camUp * c - camRight * sn) * s * 1.25f, A(Starlight, 1), Paint.Glint, own); break;
            }
        }
    }
    /// <summary>Chain and axe. mode 0: flies out from the hand; 1: comes back with whom it hooked; 2: swung round (axis, side: where it starts and goes; size: how far).</summary>
    static void LayChain(ref Bit b, float u)
    {
        Vector3 hand, end, onward;
        if (b.mode == 2)
        {
            var mid = b.from ? b.from.position : b.at; float a = Mathf.Lerp(-.3f, 3.5f, u); var o = b.axis * Mathf.Cos(a) + b.side * Mathf.Sin(a);
            hand = mid + Vector3.up * .72f + o * .28f; end = mid + Vector3.up * .55f + o * b.size; onward = b.side * Mathf.Cos(a) - b.axis * Mathf.Sin(a);
        }
        else
        {
            hand = b.from ? b.from.position : b.at; var to = b.to ? b.to.position + Vector3.up * .7f : b.axis + Vector3.up * .7f;
            end = b.mode == 0 ? Vector3.Lerp(hand, to, Mathf.Pow(u, .8f)) + Vector3.up * (Mathf.Sin(u * Mathf.PI) * .45f) + Vector3.Cross(Vector3.up, (to - hand).normalized) * (b.spin * .5f * Mathf.Sin(u * Mathf.PI)) : to; onward = end - hand; if (onward.sqrMagnitude < 1e-4f) onward = Vector3.right; onward.Normalize();
        }
        var haft = end - onward * .42f; var line = haft - hand; float far = line.magnitude; if (far < .05f) return;
        float sag = b.mode == 0 ? .22f * (1 - u) : .06f; int links = Mathf.Clamp((int)(far / .13f), 2, 34); var was = hand;
        for (int i = 1; i <= links; i++)
        {
            float k = i / (float)links; var p = hand + line * k - Vector3.up * (Mathf.Sin(k * Mathf.PI) * sag); var seg = p - was;
            // One link: a short flat body, every second one turned.
            var across = Vector3.Cross(seg, camNear).normalized * (i % 2 == 0 ? .064f : .030f);
            if (!Full(4, 6)) { var mid = (was + p) / 2; var half = seg * .62f; var col = i % 2 == 0 ? A(Ice, 1) : A(IceDeep, 1); int c = Corner(mid - half, col, 0, 0, Paint.Solid, b.own); Corner(mid - across, col, 1, 0, Paint.Solid, b.own); Corner(mid + half, i % 2 == 0 ? A(IceWhite, 1) : col, .5f, 1, Paint.Solid, b.own); Corner(mid + across, col, 1, 0, Paint.Solid, b.own); Tri(c, c + 1, c + 2); Tri(c, c + 2, c + 3); }
            was = p;
        }
        AxeHead(end, onward, b.own);
        // The cold it drags.
        for (int i = 0; i < 7; i++) { float t = i / 6f; way_[i] = Vector3.Lerp(hand, haft, .45f + .55f * t); way_[i] -= Vector3.up * (Mathf.Sin((.45f + .55f * t) * Mathf.PI) * sag); thick[i] = .2f * t; }
        Ribbon(7, A(IceLight, .55f), Paint.Beam, b.own);
    }
    /// <summary>An ice axe: a dark haft, and to one side of its end a half moon of ice with a white edge, a short blunt knob on the other.</summary>
    static void AxeHead(Vector3 at, Vector3 way, float own)
    {
        way.Normalize(); var side = Vector3.Cross(way, camNear); side = side.sqrMagnitude > 1e-6f ? side.normalized : camUp; if (side.y < 0) side = -side;
        // The haft: a straight dark stick with a lighter side and square ends, never a point.
        way_[0] = at - way * .46f; way_[1] = at + way * .13f; thick[0] = thick[1] = .085f; Ribbon(2, new Color(.16f, .09f, .07f), Paint.Solid, own); thick[0] = thick[1] = .030f; Ribbon(2, new Color(.48f, .34f, .24f), Paint.Solid, own);
        way_[0] = at; way_[1] = at - side * .08f; thick[0] = thick[1] = .10f; Ribbon(2, IceDeep, Paint.Solid, own);
        const int n = 8; if (Full((n + 1) * 3, n * 12)) return; var front = camNear * .03f; int first = Count;
        for (int i = 0; i <= n; i++)
        {
            float k = i / (float)n, a = Mathf.Lerp(-1.25f, 1.25f, k);
            var inner = at + side * .02f + way * Mathf.Lerp(-.07f, .07f, k); var bevel = at + side * (Mathf.Cos(a) * .12f + .03f) + way * (Mathf.Sin(a) * .15f); var rim = at + side * (Mathf.Cos(a) * .17f + .04f) + way * (Mathf.Sin(a) * .21f);
            Corner(inner + front, IceDeep, 0, 0, Paint.Solid, own); Corner(bevel + front, Color.Lerp(IceDeep, Ice, .35f + .65f * k), 1, 0, Paint.Solid, own); Corner(rim, IceWhite, 1, 1, Paint.Solid, own);
        }
        for (int i = 0; i < n; i++) { int c = first + i * 3; Tri(c, c + 1, c + 4); Tri(c, c + 4, c + 3); Tri(c + 1, c + 2, c + 5); Tri(c + 1, c + 5, c + 4); }
    }
}
