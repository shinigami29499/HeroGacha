using System;
using UnityEngine;

/// <summary>How the trail of an evade looks, one entry for each hero (owner, 29 December 2026: "Each hero evade should have have own ghost trail effect"). Ghosts.cs lays the images, Ghost.shader draws them, Flake.shader the small things that come off. Only for moves a hero really has: it gets its entry in All when it is in the game with such a move (owner: "For hero with no dash (yet) then dont make one").</summary>
public sealed class Wake
{
    /// <summary>How an image goes. Burn: round holes eat it. Drops: it breaks into round drops. Fade: it gets thin evenly.</summary>
    public enum Ends { Burn, Drops, Fade }
    /// <summary>What comes off it.</summary>
    public enum Bit { Spark, Petal, Drop }

    public string name; public Func<Hero, bool> whose;
    public Color old, young, line, heart;          // the oldest image and the youngest (a: how solid); the line round the body (a: how strong); the edge where it goes
    public Ends ends; public float life = .5f, begins = .2f, grain = 6, order;          // seconds one image is seen; from which part of it on it goes; holes or drops for each metre; from where it goes: 1 the feet first, -1 the head first, 0 everywhere at once
    public float sway, waves = 5, rise, swell;          // while it goes: metres to the side, waves for each metre of height; how much taller it gets (minus: it sinks); metres it gets wider
    public Bit bit; public int bits = 3; public float size = .05f, stays = .5f, wild = .3f, weight, flutter; public Vector3 way; public Color dark, light;          // for each image; metres, seconds, metres a second into any direction; how much faster it falls each second (minus: it rises), metres to the side

    static Color C(float r, float g, float b, float a = 1) => new(r, g, b, a);
    // The first one that fits is taken; the last one fits everybody.
    static readonly Wake[] All =
    {
        // Tansy: the copies stand still in green vapour and get thin from the feet upwards; a few leaves sink from them.
        new() { name = "light", whose = h => h.job is Job.Healer or Job.Priest, old = C(.28f, .50f, .20f, .72f), young = C(.66f, .82f, .46f, .88f), line = C(.07f, .22f, .08f, .85f), heart = C(.86f, .95f, .70f), ends = Ends.Fade, life = .62f, begins = .15f, order = .55f, rise = .05f, swell = .012f,
            bit = Bit.Petal, bits = 2, size = .085f, stays = .75f, wild = .28f, way = new(0, .25f, 0), weight = .8f, flutter = .07f, dark = C(.20f, .42f, .10f), light = C(.62f, .80f, .28f) },
        // Lielle: the copies waver like a picture in water, sink and break into round drops from the head down.
        new() { name = "water", whose = h => h.job == Job.Assassin, old = C(.36f, .50f, .66f, .74f), young = C(.70f, .80f, .88f, .88f), line = C(.13f, .20f, .32f, .9f), heart = C(.94f, .97f, 1), ends = Ends.Drops, life = .52f, begins = .18f, grain = 6.5f, order = -.7f, sway = .05f, waves = 7, rise = -.22f,
            bit = Bit.Drop, bits = 4, size = .05f, stays = .42f, wild = .55f, way = new(0, .5f, 0), weight = 5, dark = C(.34f, .47f, .62f), light = C(.82f, .90f, .96f) },
        // Isveig: pale blue copies of ice that get thin evenly; small drops of frost fall from them.
        new() { name = "frost", whose = h => h.job == Job.Frost, old = C(.24f, .48f, .80f, .74f), young = C(.70f, .90f, 1, .90f), line = C(.08f, .18f, .40f, .85f), heart = C(.92f, .98f, 1), ends = Ends.Fade,
            bit = Bit.Drop, bits = 3, size = .04f, stays = .45f, wild = .40f, way = new(0, .2f, 0), weight = 3, dark = C(.40f, .66f, .95f), light = C(.90f, .97f, 1) },
        // Amarante: copies of ink that sink a little and get thin evenly; a few steel sparks.
        new() { name = "ink", whose = h => h.job == Job.Knight && h.half == Hero.Half.None, old = C(.05f, .04f, .08f, .72f), young = C(.20f, .20f, .30f, .86f), line = C(.02f, .01f, .04f, .9f), heart = C(.80f, .84f, .94f), ends = Ends.Fade, swell = -.04f,
            bit = Bit.Spark, bits = 2, size = .03f, stays = .4f, wild = .45f, way = new(0, .5f, 0), weight = .5f, dark = C(.45f, .48f, .60f), light = C(.92f, .94f, 1) },
        // Solenne: violet copies of the night that rise and get thin, with small lights.
        new() { name = "night", whose = h => h.job == Job.Mage, old = C(.14f, .06f, .36f, .74f), young = C(.55f, .34f, .95f, .90f), line = C(.06f, .02f, .16f, .85f), heart = C(.90f, .82f, 1), ends = Ends.Fade, rise = .10f,
            bit = Bit.Spark, bits = 4, size = .028f, stays = .7f, wild = .30f, way = new(0, .45f, 0), weight = -.3f, flutter = .04f, dark = C(.50f, .28f, .95f), light = C(.92f, .84f, 1) },
        // Lin, and whoever has no entry: round holes with glowing edges eat the copies from the head down (from the feet up the hood was left last, as an arch that looked like an arrowhead), sparks rise.
        new() { name = "embers", whose = _ => true, old = C(.80f, .13f, .05f, .74f), young = C(1, .57f, .13f, .92f), line = C(.10f, .02f, .03f, 1), heart = C(1, .80f, .34f), ends = Ends.Burn, begins = .22f, grain = 5, order = -.5f, sway = .02f, waves = 4, rise = .14f,
            bit = Bit.Spark, bits = 4, size = .034f, stays = .55f, wild = .5f, way = new(0, .8f, 0), weight = -.9f, flutter = .03f, dark = C(.95f, .28f, .05f), light = C(1, .86f, .42f) },
    };
    public static Wake Of(Hero who) => Array.Find(All, w => w.whose(who));

    /// <summary>When the next image of a trail is due: so many along the next metres, all of them within the time.</summary>
    public struct Steps
    {
        public int count, left; public float way, seconds; float went, time; Vector3 last;
        public Steps(int count, float way, float seconds, Vector3 at) { this.count = count; this.way = way; this.seconds = seconds; left = 0; went = time = 0; last = at; }
        public bool Next(Vector3 at, float dt) { went += (at - last).magnitude; last = at; time += dt; if (Over || went < way * left / count) return false; left++; return true; }
        public readonly bool Over => left >= count || time >= seconds + .1f;
    }

    // ---------------------------------------------------------------- what comes off the images: all of all heroes in one list, drawn at once

    struct Flake { public Wake wake; public Vector3 at, way; public float age, own; }
    const int Most = 64; static readonly Flake[] flakes = new Flake[Most]; static int live, made;
    static float Any(float n) { n = Mathf.Sin(n * 12.9898f + made * 78.233f) * 43758.547f; return n - Mathf.Floor(n); }          // not Unity's Random: the fight would run otherwise with a trail than without
    public static void Clear() => live = 0;
    /// <summary>Some of them leave the body that stands at this place on the floor.</summary>
    public void Shed(Vector3 foot, float wait = 0)
    {
        for (int i = 0; i < bits && live < Most; i++)
        {
            made++; var off = new Vector3(Any(1) * .5f - .25f, .15f + 1.05f * (i + Any(2)) / bits, Any(3) * .2f - .1f);
            flakes[live++] = new Flake { wake = this, at = foot + off, way = way + new Vector3(Any(4) * 2 - 1, Any(5) - .5f, Any(6) * 2 - 1) * wild, age = -wait - life * (begins + .3f * Any(7)), own = Any(8) };
        }
    }
    /// <summary>One picture further. lay: its middle, half its size, its turn in radians, kind, colours dark and light, how much of it is there.</summary>
    public delegate void Lay(Vector3 at, float half, float turn, Bit kind, Color dark, Color light, float there);
    public static void Step(float dt, Lay lay)
    {
        for (int i = live - 1; i >= 0; i--)
        {
            ref var f = ref flakes[i]; var w = f.wake; f.age += dt; if (f.age >= w.stays) { flakes[i] = flakes[--live]; continue; } if (f.age < 0) continue;
            float t = f.age / w.stays, turn = f.own * 6.283f + (w.bit == Bit.Petal ? f.age * (f.own - .5f) * 9 : 0); f.way.y -= w.weight * dt; f.at += f.way * dt; if (f.at.y < .02f) { f.at.y = .02f; f.way = Vector3.zero; }
            var at = f.at + Vector3.right * (w.flutter * Mathf.Sin(f.age * 9 + f.own * 6.283f));
            float whole = Mathf.SmoothStep(0, 1, t / .15f) * (1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.55f, 1, t)));
            lay(at, w.size * (.7f + .6f * f.own) * (w.bit == Bit.Petal ? 1 : .45f + .55f * whole), w.bit == Bit.Drop ? 0 : turn, w.bit, w.dark, w.light, whole);
        }
    }
}
