using UnityEngine;

/// <summary>The sounds of the fight, calculated: sines that fall and fade, and soft noise. Nothing is loaded. Every one begins without a click, ends in silence and has its top cut (Top), so that none is shrill. Listen to them outside Unity: Tools/sim/run.sh tones, which writes them as files and measures them.</summary>
public static class Tones
{
    public enum Kind { Light, Heavy, Block, Evade, Critical, Warning, Broken, Slam, Fire, Holy, Water, Call, Win, Lose, Button }
    public const int Rate = 32000; public const int Count = (int)Kind.Button + 1;
    const float Top = 4200, Low = 450, Bite = 9, Tau = Mathf.PI * 2;          // Hz above which everything is taken back
    /// <summary>The loudest point of each, 0..1: what is heard often is quiet.</summary>
    static readonly float[] Peak = { .26f, .42f, .32f, .22f, .46f, .40f, .55f, .70f, .55f, .50f, .50f, .50f, .50f, .45f, .22f };

    public static float[] Make(Kind k)
    {
        uint seed = 0x9E3779B9u * ((uint)k + 1); float[] s;
        switch (k)
        {
            case Kind.Light: s = New(.09f); Tone(s, 0, .08f, 640, 360, .8f, .020f); Noise(s, 0, .07f, 1700, 900, 1.3f, .018f, ref seed); break;
            case Kind.Heavy: s = New(.24f); Tone(s, 0, .23f, 135, 48, .7f, .075f); Tone(s, 0, .14f, 480, 170, .8f, .036f); Noise(s, 0, .16f, 1600, 600, 1.4f, .040f, ref seed); break;
            case Kind.Block: s = New(.20f); Tone(s, 0, .19f, 430, 415, .55f, .040f); Tone(s, 0, .15f, 1010, 990, .28f, .028f); Tone(s, 0, .12f, 160, 90, .8f, .040f); Noise(s, 0, .03f, 1600, 900, .4f, .010f, ref seed); break;
            case Kind.Evade: s = New(.20f); Swell(s, 0, .19f, 500, 1500, 1, .45f, ref seed); break;
            case Kind.Critical: s = New(.34f); Tone(s, 0, .25f, 150, 46, 1, .085f); Noise(s, 0, .10f, 1300, 400, .8f, .030f, ref seed); Tone(s, .012f, .32f, 660, 660, .22f, .090f); Tone(s, .012f, .32f, 990, 990, .12f, .070f); break;
            case Kind.Warning: s = New(1.10f); for (int i = 0; i < 2; i++) { Hum(s, i * .50f, .48f, 98, 131, .4f); Hum(s, i * .50f, .48f, 196, 262, .6f); Hum(s, i * .50f, .48f, 392, 523, .5f); Hum(s, i * .50f, .48f, 588, 785, .16f); } break;
            case Kind.Broken: s = New(.70f); Tone(s, 0, .30f, 120, 45, 1, .090f); Noise(s, 0, .16f, 2600, 900, .7f, .040f, ref seed); float[] glass = { 740, 988, 1175, 1480, 1760 }; for (int i = 0; i < glass.Length; i++) Tone(s, .015f + i * .032f, .50f, glass[i], glass[i] * .995f, .20f, .110f); break;
            case Kind.Slam: s = New(.80f); Tone(s, 0, .75f, 95, 30, .7f, .200f); Tone(s, 0, .30f, 400, 130, .7f, .070f); Noise(s, 0, .75f, 1500, 380, 2, .150f, ref seed); break;
            case Kind.Fire: s = New(.95f); Swell(s, 0, .85f, 260, 1100, 1, .55f, ref seed); Hum(s, 0, .80f, 73, 110, .7f); Tone(s, .50f, .42f, 110, 50, .8f, .130f); break;
            case Kind.Holy: s = New(1.20f); float[] chord = { 440, 554.37f, 659.26f, 880 }; for (int i = 0; i < 4; i++) { Tone(s, i * .070f, 1.10f - i * .070f, chord[i], chord[i], .34f - i * .05f, .300f, .020f); Tone(s, i * .070f, .60f, chord[i] * 2, chord[i] * 2, .06f, .120f, .020f); } break;
            case Kind.Water: s = New(.90f); Swell(s, 0, .60f, 400, 900, .5f, .35f, ref seed); float[] drops = { 620, 465, 350 }; for (int i = 0; i < 3; i++) Tone(s, .06f + i * .13f, .40f, drops[i], drops[i] * 1.12f, .5f, .100f, .006f); Tone(s, .32f, .50f, 100, 55, .7f, .130f); break;
            case Kind.Call: s = New(.80f); Swell(s, 0, .65f, 400, 1200, 1.2f, .55f, ref seed); Hum(s, 0, .70f, 98, 147, .3f); Hum(s, 0, .70f, 392, 587, .45f); break;
            case Kind.Win: s = New(1.70f); float[] up = { 392, 523.25f, 659.26f, 783.99f }; for (int i = 0; i < 4; i++) { float at = i * .15f; Tone(s, at, 1.65f - at, up[i], up[i], .40f, i == 3 ? .420f : .260f, .010f); Tone(s, at, .60f, up[i] / 2, up[i] / 2, .22f, .200f, .010f); } break;
            case Kind.Lose: s = New(1.70f); float[] down = { 587.33f, 466.16f, 349.23f }; for (int i = 0; i < 3; i++) { float at = i * .30f; Tone(s, at, 1.65f - at, down[i], down[i] * .99f, .5f, .320f, .030f); Tone(s, at, .90f, down[i] / 2, down[i] / 2, .35f, .300f, .030f); } break;
            default: s = New(.06f); Tone(s, 0, .055f, 520, 470, 1, .014f); break;
        }
        return End(s, Peak[(int)k]);
    }

    /// <summary>The loudest point that may leave the game, 0..1: 1 dB below the top.</summary>
    public const float Limit = .89f;
    /// <summary>Keeps the sum of all sounds below Limit. What is quieter stays as it is; a louder moment is turned down at once and comes back softly, so nothing is cut off. held: the loudest point just now, kept from one call to the next; rate: samples a second of data.</summary>
    public static void Hold(float[] data, int channels, int rate, ref float held)
    {
        float back = Mathf.Exp(-1 / (.12f * rate));
        for (int i = 0; i + channels <= data.Length; i += channels)
        {
            float loud = 0; for (int c = 0; c < channels; c++) loud = Mathf.Max(loud, Mathf.Abs(data[i + c]));
            held = Mathf.Max(loud, held * back); if (held <= Limit) continue; float less = Limit / held; for (int c = 0; c < channels; c++) data[i + c] *= less;
        }
    }

    static float[] New(float seconds) => new float[(int)(seconds * Rate)];
    /// <summary>A sine that falls from one height to another and fades: fade is the time in which it loses two thirds.</summary>
    static void Tone(float[] s, float at, float length, float from, float to, float loud, float fade, float rise = .002f)
    {
        int first = (int)(at * Rate), n = Mathf.Min(s.Length - first, (int)(length * Rate)); float phase = 0;
        for (int i = 0; i < n; i++) { float t = i / (float)Rate, x = i / (float)n; phase += Tau * Mathf.Lerp(to, from, Mathf.Exp(-x * 4)) / Rate; if (phase > Tau) phase -= Tau; s[first + i] += Mathf.Sin(phase) * loud * Mathf.Min(1, t / rise) * Mathf.Exp(-t / fade) * Mathf.Min(1, (1 - x) * 8); }
    }
    /// <summary>A sine that swells and goes again.</summary>
    static void Hum(float[] s, float at, float length, float from, float to, float loud)
    {
        int first = (int)(at * Rate), n = Mathf.Min(s.Length - first, (int)(length * Rate)); float phase = 0;
        for (int i = 0; i < n; i++) { float x = i / (float)n; phase += Tau * Mathf.Lerp(from, to, x) / Rate; if (phase > Tau) phase -= Tau; float w = Mathf.Sin(x * Mathf.PI); s[first + i] += Mathf.Sin(phase) * loud * w * w; }
    }
    /// <summary>Soft noise that fades; its top falls from one height to another.</summary>
    static void Noise(float[] s, float at, float length, float from, float to, float loud, float fade, ref uint seed)
    {
        int first = (int)(at * Rate), n = Mathf.Min(s.Length - first, (int)(length * Rate)); float a = 0, b = 0;
        for (int i = 0; i < n; i++) { float t = i / (float)Rate, x = i / (float)n, k = 1 - Mathf.Exp(-Tau * Mathf.Lerp(from, to, x) / Rate); a += (Next(ref seed) - a) * k; b += (a - b) * k; s[first + i] += b * 2.5f * loud * Mathf.Min(1, t / .002f) * Mathf.Exp(-t / fade) * Mathf.Min(1, (1 - x) * 8); }
    }
    /// <summary>A breath of air: noise around a height that climbs, loudest at the share top of its length.</summary>
    static void Swell(float[] s, float at, float length, float from, float to, float loud, float top, ref uint seed)
    {
        int first = (int)(at * Rate), n = Mathf.Min(s.Length - first, (int)(length * Rate)); float a = 0, b = 0, c = 0;
        for (int i = 0; i < n; i++) { float x = i / (float)n, high = Mathf.Lerp(from, to, x), k = 1 - Mathf.Exp(-Tau * high / Rate), low = 1 - Mathf.Exp(-Tau * high * .4f / Rate); a += (Next(ref seed) - a) * k; b += (a - b) * k; c += (b - c) * low; float w = x < top ? x / top : (1 - x) / (1 - top); s[first + i] += (b - c) * 3.5f * loud * w * w * (3 - 2 * w); }
    }
    static float Next(ref uint seed) { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return seed / 2147483648f - 1; }

    /// <summary>The small loudspeaker of a phone plays next to nothing below Low Hz. So what lies below is also given as its overtones, which the ear hears as the same deep sound. Then the top is taken back, the end fades, and the loudest point is set.</summary>
    static float[] End(float[] s, float peak)
    {
        float l = 1 - Mathf.Exp(-Tau * Low / Rate), deep = 0, was = 0, dry = 0, loud = .0001f; foreach (float v in s) loud = Mathf.Max(loud, Mathf.Abs(v));
        for (int i = 0; i < s.Length; i++) { float x = s[i] / loud * Bite, rich = x / (1 + Mathf.Abs(x)) + .35f * Mathf.Abs(x) / (1 + Mathf.Abs(x)); deep += (rich - deep) * l; was += (deep - was) * l; dry += (s[i] / loud - dry) * l; s[i] = s[i] / loud - dry * .8f + (rich - was) * 1.2f; }
        float k = 1 - Mathf.Exp(-Tau * Top / Rate), a = 0, b = 0, most = .0001f; for (int i = 0; i < s.Length; i++) { a += (s[i] - a) * k; b += (a - b) * k; s[i] = b * Mathf.Min(1, (s.Length - 1 - i) / (.006f * Rate)); most = Mathf.Max(most, Mathf.Abs(s[i])); }
        for (int i = 0; i < s.Length; i++) s[i] *= peak / most; return s;
    }
}
