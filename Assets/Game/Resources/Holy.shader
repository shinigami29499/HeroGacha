// The one light of Celeste: every holy effect is drawn with it, all together in one mesh (HolyArt.cs), as Game/Fire is for Lin.
// White-gold light on the bright side, gold at every edge, rose and violet in the shadows. It is light: its colours are the same on every ground and in every weather; on snow it only covers more of the white.
// Around petals, feathers, stars and the light that flies runs a thin brown-gold line, thicker below (Ink.hlsl).
// Nothing here blinks: brightness only follows the age that HolyArt gives, and the movement inside the light is slow.
// a: x along (or -1..1 to the side), y across -1..1, z kind, w own number. b: x burnt away 0..1, y light on this spot 0..1, z strength 0..1, w depends on the kind.
Shader "Game/Holy"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+12" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../Noise.hlsl"
            #include "../Ink.hlsl"
            float4 _Air;          // z: snow, set by Weather
            float Snowy() { return saturate(_Air.z * 1.6); }          // on white ground it covers more, so that the white does not wash it out; its colours stay
            struct A { float3 p : POSITION; float4 a : TEXCOORD0; float4 b : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; float2 a : TEXCOORD0; float4 b : TEXCOORD1; nointerpolation float2 what : TEXCOORD2; float high : TEXCOORD3; };          // what: kind, own number; never blended, or the noise jumps between two rows
            V vert(A i) { V o; o.p = TransformWorldToHClip(i.p); o.a = i.a.xy; o.what = i.a.zw; o.b = i.b; o.high = i.p.y; return o; }          // the mesh lies in the world already

            // Violet, rose, gold, pale gold, cream. The steps melt into each other.
            half3 Grace(float h)
            {
                half3 c = lerp(half3(.23, .11, .34), half3(.66, .30, .48), smoothstep(-.05, .28, h)); c = lerp(c, half3(1.02, .60, .20), smoothstep(.20, .48, h));
                c = lerp(c, half3(1.16, .92, .50), smoothstep(.44, .74, h)); return lerp(c, half3(1.24, 1.17, 1.00), smoothstep(.70, 1.0, h));
            }
            // The inside of petals and feathers: lilac in the shade, white in the light.
            half3 Silk(float h) { half3 c = lerp(half3(.30, .20, .50), half3(.80, .60, .84), smoothstep(-.05, .42, h)); return lerp(c, half3(1.22, 1.15, 1.02), smoothstep(.34, .90, h)); }
            float2 Turned(float2 p, float a) { float s, c; sincos(a, s, c); return float2(p.x * c - p.y * s, p.x * s + p.y * c); }
            // Four-pointed star with hollow sides, her sign. Below 0 inside.
            float Star(float2 p, float r) { p = abs(p); return (sqrt(p.x + .0004) + sqrt(p.y + .0004) - sqrt(r)) * sqrt(r) * .75; }
            // A ray that starts broad at r0 and ends in a point at r1.
            float Ray(float2 p, float a, float r0, float r1, float w) { p = Turned(p, -a); float s = saturate((p.x - r0) / (r1 - r0)); return max(abs(p.y) - w * (1 - s) * (.55 + .45 * smoothstep(0, .25, s)), max(r0 - p.x, p.x - r1)); }
            // A ring with a gap at the angle g, half as wide as open; its ends run out thin.
            float Hoop(float2 p, float r, float w, float g, float open) { float a = abs(atan2(p.y, p.x) - g); a = min(a, 6.2832 - a); float k = smoothstep(open, open + .5, a); return abs(length(p) - r) - w * k + .05 * smoothstep(.25, 0, k); }
            half4 Paint(half3 c, float a) { return Shine(lerp(c, 1, _Impact) * a, a); }

            // Ribbon of light: dense at its head, thin veils towards its end. b.w: how torn.
            half4 Ribbon(V i)
            {
                float x = i.a.x, y = abs(i.a.y), s = i.what.y, t = _Time.y, n = Noise(float2(i.a.y * 1.6 + s, x * 5 - t * 1.5 + s)) * .65 + Noise(float2(i.a.y * 4 - s, x * 11 - t * 2.4)) * .35;
                float body = 1.05 - y * (.72 + .55 * x) - x * .55 + (n - .5) * (.45 + 1.1 * x) * (.4 + i.b.w) - i.b.x * (.6 + n);
                float m = smoothstep(.08, .08 + max(.07, fwidth(body) * 1.5), body); half ink = Drawn(body - .10, i.high, max(smoothstep(.35, .80, x), i.b.x)) * .8; return Paint(lerp(Grace(Steps(saturate(body * .95 + .10 * i.b.y + .12 * i.a.y), .5)), InkHoly, ink), max(m, ink * smoothstep(.04, .10, body)) * i.b.z * (1 - .35 * x));
            }

            // Petal: warm white, nearly solid at its tip and clear at its foot, so that it never takes on the colour of the floor; one thin golden edge all round and a fold along its middle, nothing else on it. b.w: 0 clear at the foot .. 1 full.
            half4 Petal(V i)
            {
                float x = i.a.x, y = i.a.y, side = abs(y), s = i.what.y, n = Noise(float2(y * 2.2 + s * 3, x * 1.5 + s - _Time.y * .2)), e = fwidth(side) * 1.2 + .01, open = smoothstep(.0, .10, x);
                float rim = smoothstep(.87 - e, .87 + e, max(side + (1 - open) * .1, x * .935)), step_ = smoothstep(.02, .06, i.b.y * .55 + x * .42 + (n - .5) * .16 + y * .16 - .60);
                half3 c = lerp(half3(.98, .74, .40), half3(1.06, .96, .73), max(step_, smoothstep(.15, .60, x))); c *= lerp(half3(1, 1, 1), half3(.80, .70, .58), smoothstep(.10, -.10, y + (n - .5) * .16) * .75 * (1 - i.b.w)); c = lerp(c, half3(1.26, 1.16, .92), i.b.w * step_); c = lerp(c, lerp(half3(.95, .56, .12), half3(1.32, 1.02, .46), step_), rim);
                float a = lerp(.05 + .87 * smoothstep(.05, .72, x + .12 * side), .95, i.b.w); a = max(a, rim * .95) * smoothstep(1, 1 - e * 2, side);
                // eaten from the tip downwards, with a golden seam
                float left = (1.15 - i.b.x * 1.55) - x * .45 - (Noise(float2(y * 3 + s, x * 5 + s)) - .5) * .5, keep = smoothstep(0, .10, left), seam = keep * smoothstep(.22, .04, left) * step(.01, i.b.x); c = lerp(c, Grace(.72), seam);
                float snow = Snowy(); a = lerp(a, max(a, .50 * smoothstep(1, 1 - e * 2, side)), snow);
                half ink = Drawn((1 - side) * .26, i.high, max(smoothstep(.80, 1, x) * .6, step(.01, i.b.x) * smoothstep(.3, .0, left))) * .85; c = lerp(c, InkHoly, ink); a = max(a, ink * .95);
                return Paint(c, saturate(a + seam * .4) * keep * i.b.z * smoothstep(1, .55, i.b.x));
            }

            // Circle on the floor: two broken rings, rays, small lozenges, leaf arcs between them. b.y: how far it is drawn 0..1; b.w: 1 only the thin ring for the buff.
            half4 Circle(V i)
            {
                float2 p = i.a.xy; float r = length(p), t = _Time.y, a = atan2(p.y, p.x), n = Noise(p * 5 + i.what.y), e = fwidth(r) * .8 + .001, bow = abs(sin(a * 4)), d = Hoop(p, .72, .004 + .020 * bow, .785, .20);
                if (i.b.w < .5)
                {
                    float w = 6.2832 / 8, k = floor(a / w + .5), z = a - k * w; float2 q = float2(cos(z), sin(z)) * r; bool long_ = abs(frac(k * .5)) < .25, lost = abs(k - 1) < .5;          // the ray over the gap is missing
                    d = min(d, Hoop(p, .545, .002 + .011 * (1 - bow), .785, .10)); if (!lost) d = min(d, Ray(q, 0, .735, lerp(long_ ? .97 : .84, .76, saturate(i.b.w * 2.2)), long_ ? .040 : .026));
                    float half_ = z > 0 ? z - w * .5 : z + w * .5; float2 m = float2(cos(half_), sin(half_)) * r - float2(.62, 0); d = min(d, abs(m.x) * .55 + abs(m.y) - .026);
                    d = min(d, abs(length(q - float2(.38, 0)) - .150) - .006 * saturate(1.6 - r * 3.4) - .001);          // leaves: eight circles that cross each other
                }
                else { float three = abs(sin(a * 1.5)); d = abs(r - .72 - .05 * three) - .030 * three * three + .05 * smoothstep(.45, .1, three); float w = 6.2832 / 3; float2 m = float2(cos(a - w * round(a / w)), sin(a - w * round(a / w))) * r - float2(.74, 0); d = min(d, abs(m.x) * .6 + abs(m.y) - .040); }          // three brush strokes with her lozenge between them
                float drawn = smoothstep(0, .12, i.b.y * 1.15 - abs(frac(a / 6.2832 + .5 - .143) - .5) * 1.7 * (1 - .25 * r)), keep = drawn * smoothstep(0, .18, 1.1 - i.b.x * 1.3 - n * .2) * i.b.z;
                d -= .007 * Snowy(); float lineA = smoothstep(e, -e, d) * (.82 + .18 * n), glow = exp(-max(d, 0) * 64), pool = smoothstep(.76, .30, r) * (.55 + .45 * n) * (1 - i.b.w);
                half3 c = lerp(Grace(.02), Grace(.40), saturate(glow * 1.1)); c = lerp(c, Silk(.62), pool * (1 - glow) * .8); c = lerp(c, Grace(.60 + .28 * n), lineA);          // violet round every line: seen on white ground too
                float snow = Snowy();
                return Paint(c, max(lineA * .95, max(glow * lerp(.46, .85, snow), pool * lerp(.24, .34, snow))) * keep);
            }

            // A soft wave of light that runs out over the floor. b.y: age 0..1. No line: broad, uneven, the front golden, violet behind it.
            half4 Wave(V i)
            {
                float2 p = i.a.xy; float r = length(p), age = i.b.y, m = max(i.b.w, .3), d = (r - (.12 + .82 * age)) * m, e = fwidth(d) * .8 + .001; if (d > .06 || r > 1) return half4(0, 0, 0, 0);
                float a = atan2(p.y, p.x), n = Noise(float2(cos(a), sin(a)) * 7 + i.what.y), fine = Noise(float2(cos(a), sin(a)) * 19 - i.what.y), late = smoothstep(.55, 1, age), thick = .085 * (1 - .72 * late) * (.75 + .5 * n);
                float band = smoothstep(e, -e, abs(d + thick * .5) - thick * .5), back = -d - thick, long_ = (.10 + .75 * fine * fine) * (1 - .6 * late), wake = saturate(1 - back / long_) * step(0, back) * smoothstep(.49, .53, fine);
                half3 c = lerp(half3(.86, .46, .08), half3(1.14, .82, .32), smoothstep(-.55, -.50, d / thick - .15)); c = lerp(c, half3(1.45, 1.36, 1.10), smoothstep(-.52, -.44, d / thick) * smoothstep(-.12, -.20, d / thick)); c = lerp(c, half3(.42, .17, .03), smoothstep(-.012 - e, -.012 + e, d) * .9);
                return Paint(lerp(Grace(.52), c, band), max(band * .96, wake * .34) * i.b.z * (1 - late * late));
            }

            // Her star, rounded like a cut stone. b.y: extra light.
            half4 Sign(V i)
            {
                float d = Star(i.a.xy, .92), e = fwidth(d) * .8 + .001; float2 p = i.a.xy; float facet = (p.x * p.y > 0 ? .5 : -.5) * (abs(p.x) > abs(p.y) ? 1 : -1), core = exp(-dot(p, p) * 14);
                half3 c = Grace(saturate(.62 + .16 * facet + .5 * core - smoothstep(-.10, 0, d) * .22 + .2 * i.b.y)); float glow = exp(-max(d, 0) * 26) * smoothstep(1, .45, length(p)) * .30, a = smoothstep(e, -e, d);
                c = lerp(c, InkHoly, Drawn(-d, i.high, 0) * .85); return Paint(lerp(Grace(.44), c, a), max(a * .96, glow) * i.b.z * (1 - i.b.x));
            }

            // The broken sun behind her. b.w: 1 one ray is lost, 2 two rays and a second gap. b.y: how far it has opened.
            float HaloD(float2 p, float broken)
            {
                float two = step(1.5, broken), gap = 1.05, d = Hoop(p, .56, .040, gap, .22); d = max(d, two * (.10 - length(p - .56 * float2(cos(3.7), sin(3.7))))); d = min(d, Hoop(p - float2(.0, .05), .33, .020, 2.6, .30));
                float w = 6.2832 / 8, a = atan2(p.y, p.x), k = floor(a / w + .5), z = a - k * w; bool lost = abs(k - 1) < .5 || two > .5 && abs(k + 3) < .5;
                if (!lost) d = min(d, Ray(float2(cos(z), sin(z)) * length(p), 0, .585, abs(frac(k * .5)) < .25 ? .98 : .76, .062));
                return min(d, abs(abs(p.x)) * 1.1 + abs(p.y - .56) * .55 - .062);
            }
            half4 Halo(V i)
            {
                float2 p = i.a.xy; float d = HaloD(p, i.b.w), e = fwidth(d) * .8 + .001, n = Noise(p * 3 + i.what.y), h = .012;
                float2 g = float2(HaloD(p + float2(h, 0), i.b.w) - d, HaloD(p + float2(0, h), i.b.w) - d) / h; float light = dot(g, float2(-.45, .80)) * smoothstep(-.045, -.004, d);          // round like a bent rod: lit from above, violet below
                half3 c = Grace(saturate(.66 + .34 * light + .14 * (n - .5))); float a = smoothstep(e, -e, d), glow = exp(-max(d, 0) * 34) * .38, veil = smoothstep(.62, .1, length(p)) * .05;
                c = lerp(c, InkHoly, Drawn(-d, i.high, 0) * .75); float shown = smoothstep(0, .2, i.b.y * 1.3 - length(p) * .9), keep = shown * smoothstep(0, .16, 1.12 - i.b.x * 1.35 - n * .3);
                return Paint(lerp(Grace(.36), c, a), max(a * .97, max(glow, veil) * smoothstep(1, .7, length(p))) * keep * i.b.z);
            }

            // The barrier: her halo in six parts, clockwise from the top. b.w: 0..1, so much of it is left; b.y: 1 it was struck just now. Strong gold in two steps, a white star in each, a dark edge never thinner than a pixel, clear gaps, a brown shade round it that parts it from light stones; where a part is gone only a faint line stays.
            half4 Sixths(V i)
            {
                float2 p = i.a.xy * 1.35; float r = length(p), off = r - 1; if (abs(off) > .34) return half4(0, 0, 0, 0);
                const float W = 6.2832 / 6; float a = atan2(p.x, p.y); a += a < 0 ? 6.2832 : 0; float k = min(floor(a / W), 5), z = a - (k + .5) * W, kept = saturate(i.b.w * 6 - k), mid = 1 - z * z * 4 / (W * W);
                float along = min(W * .5 - .085 - abs(z), (kept * W - z - W * .5) + step(1, kept)), f = min(along, .105 + .050 * mid - abs(off)), px = fwidth(off), e = px * .7 + .001, rim = max(.026, px * 1.3);
                float light = saturate(.5 + off * 3.2 + p.y * .28), star = Star(float2(z, off), .150), hit = i.b.y;
                half3 c = lerp(half3(.72, .31, .020), half3(1.02, .56, .055), smoothstep(.40, .47, light)); c = lerp(c, half3(1.55, 1.46, 1.20), max(smoothstep(e, -e, star), hit * .42));
                c = lerp(c, half3(.17, .050, .008), smoothstep(rim + e, rim - e, f) * .95);
                float body = smoothstep(-e, e, f), line_ = smoothstep(.012 + e, .012, abs(off)) * step(kept, .999) * .45, glow = exp(-max(-f, 0) * 32) * smoothstep(.34, .20, abs(off)) * (.42 + .3 * hit) * step(.001, kept);
                return Paint(lerp(lerp(half3(.26, .10, .012), half3(1.10, .62, .12), hit), c, body), max(body * .97, max(line_, glow)) * i.b.z * (1 - i.b.x));
            }

            // Haze: soft uneven glow without an edge. b.y: how light it is; b.w: 1 a dark shade on the floor instead, against which pale things stand out.
            half4 Haze(V i) { float2 p = i.a.xy; float r = length(p), n = Noise(p * 2.2 + i.what.y + _Time.y * .15) * .6 + Noise(p * 5 - i.what.y) * .4, m = smoothstep(.86, .10, r + (n - .5) * .5) * (1 - r * r) * .85; return Paint(lerp(Grace(i.b.y * (1 - .55 * r)), half3(.045, .028, .050), i.b.w), saturate(m) * i.b.z * (1 - i.b.x)); }

            // The great beam. a.x: metres above the floor; b.x: height of its lower end in metres; b.w: width at the foot, in metres. Uneven edges, curtains of light that sink inside it.
            half4 Beam(V i)
            {
                float h = i.a.x, y = i.a.y, t = _Time.y, s = i.what.y, left = Noise(float2(h * .55 + t * .55, s)) * .6 + Noise(float2(h * 1.7 + t * .9, s + 9)) * .4, right = Noise(float2(h * .55 + t * .48, s + 31)) * .6 + Noise(float2(h * 1.7 + t * .8, s + 47)) * .4;
                float edge = .58 + .42 * (y < 0 ? left : right), r = abs(y) / edge, sway = y + .10 * sin(h * 1.1 + t * .9 + s);
                float veil = Noise(float2(sway * 3.2 + s, h * .20 + t * .55)) * .6 + Noise(float2(sway * 8 - s, h * .42 + t * .9)) * .4, m = saturate(1 - r * r); m = m * m * (.26 + 1.05 * smoothstep(.40, .60, veil));
                float tip = smoothstep(0, .9, h - i.b.x + (veil - .5) * .7), high = lerp(1, .55, smoothstep(1.2, 5.5, h));
                half3 c = lerp(Grace(saturate(.98 - r * .66 + (veil - .5) * .9)), Silk(.45 + veil * .7), smoothstep(.75, .2, r) * .55);
                float foot = smoothstep(.10, 1.05, h + .16 * (1 - y * y) + (veil - .5) * .30); return Paint(c, saturate(m) * tip * high * foot * i.b.z);          // it melts into the light on the floor
            }

            // A feather: shaft, slanted barbs, a notch or two.
            half4 Feather(V i)
            {
                float x = i.a.x, y = i.a.y, side = abs(y), s = i.what.y, barb = Noise(float2((x * 1.0 - side * .32) * 15 + s, s * 3)), cut = smoothstep(.62, .80, Noise(float2((x - side * .32) * 5 + s * 7, sign(y) * 3 + s))) * smoothstep(.25, .8, side);
                float d = 1 - side - .28 * barb * side - cut; half a = smoothstep(0, max(.03, fwidth(d) * 1.4), d) * smoothstep(0, .06, x); half3 c = Silk(saturate(.34 + .62 * i.b.y - .18 * smoothstep(.45, 1, side) + (barb - .5) * .30 + .18 * y)); c = lerp(c, Grace(.46), smoothstep(.62, .92, side + .2 * barb) * .8);
                c = lerp(c, Grace(.55), smoothstep(.10, .03, side)); c = lerp(c, InkHoly, Drawn(d - .05, i.high, smoothstep(.6, 1, x)) * .8); return Paint(c, a * .95 * i.b.z * (1 - i.b.x));
            }

            // The light that stays on a blessed body: a soft outline behind it, wisps rise at its edges.
            half4 Aura(V i)
            {
                float x = i.a.x, y = i.a.y, t = _Time.y, s = i.what.y, n = Noise(float2(y * 2.6 + s, x * 2.4 - t * .85)) * .6 + Noise(float2(y * 6 - s, x * 5 - t * 1.4)) * .4, r = length(float2(y * (.92 + .5 * x), (x - .44) * 1.9));
                float m = smoothstep(.90, .56, r + (n - .5) * .60 * (.3 + x)) * smoothstep(.02, .26, x); return Paint(Grace(saturate(.30 + .74 * m)), m * i.b.z * (1 - i.b.x) * .72);
            }

            // The beam of a heal: holy light in three clear steps (white hot heart, pale gold, deep gold), a drawn edge and a soft glow round it. It streams down to its round head. a.x: how far above the head, in half widths.
            half4 Column(V i)
            {
                float back = i.a.x, y = i.a.y * 1.5, t = _Time.y, s = i.what.y;
                float edge = Noise(float2(back * .62 + t * 2.6, s + (y < 0 ? 0 : 17))) - .5, wave = Noise(float2(y * 1.9 + s, back * .34 + t * 2.1)) - .5;
                float q = length(float2(y * (1 - .26 * edge), max(0, 1.2 - back))), f = 1 - q, w = max(fwidth(q) * .8, .006);
                float body = smoothstep(-w, w, f), pale = smoothstep(w, -w, q - .72 + .22 * wave), heart = smoothstep(w, -w, q - .38 + .28 * wave);
                float streak = smoothstep(.70, .76, Noise(float2(y * 5.5 - s, back * .11 + t * 2.7))) * smoothstep(w, -w, q - .72);
                half3 c = lerp(half3(1.00, .58, .12), half3(1.18, .90, .40), pale); c = lerp(c, half3(1.60, 1.46, 1.14), max(heart, streak));
                c = lerp(c, half3(.62, .28, .03), smoothstep(-w, w, .09 - f)); c = lerp(c, InkHoly, Drawn(f, i.high, 0) * .8);          // the drawn gold edge
                float glow = exp(-max(q - 1, 0) * 11.0) * smoothstep(1.5, 1.05, q) * .45;
                return Paint(lerp(half3(1.10, .70, .22), c, body), lerp(glow, lerp(.90, 1, pale), body) * i.b.z);
            }

            // A spark or a thin streak of light: bright along its middle, gold at its sides, no line. a.x: 0 its tail .. 1 its head.
            half4 Spark(V i)
            {
                float x = i.a.x, y = abs(i.a.y), a = (1 - y * y) * smoothstep(0, .55, x) * smoothstep(1, .86, x);
                return Paint(lerp(half3(1.50, 1.32, .92), half3(1.00, .55, .10), smoothstep(.15, .75, y)), smoothstep(0, .5, a) * i.b.z);
            }

            // A full, round band of light, made like the body of Lin's dragon: solid, two clear tones (deep gold and a pale belly) that meet in a soft waving line, a round head, light that streams towards the head. a.x: how far behind the head, in half widths; b.y: 1 the column of the heal.
            half4 Stream(V i)
            {
                if (i.b.y > .5) return Column(i);
                float back = i.a.x, y = i.a.y * 1.5, t = _Time.y, s = i.what.y, sway = Noise(float2(back * .34 + t * 1.5, s + (y < 0 ? 0 : 17))) - .5, bend = Noise(float2(back * .26 + t * 1.3, s + 31)) - .5;
                float r = length(float2(y * (1 - .30 * sway), max(0, 1.5 - back))), f = 1 - r, flow = Noise(float2(y * 2.6 + s, back * .16 + t * 1.6)) * .6 + Noise(float2(y * 6.0 - s, back * .30 + t * 2.4)) * .4;
                float body = smoothstep(0, max(fwidth(f) * 1.2, .015), f), wave = bend * .5 + (flow - .5) * .45, belly = smoothstep(-.03, .05, y + wave);
                half3 c = Grace(lerp(.40 + .15 * flow, .74 + .24 * flow, belly) - .10 * smoothstep(.22, 0, f)); c = lerp(c, InkHoly, Drawn(f, i.high, 0) * .8);
                float glow = exp(-max(r - 1, 0) * 13.0) * smoothstep(1.5, 1.05, r) * .30; return Paint(lerp(Grace(.41), c, body), max(body, glow) * i.b.z);
            }

            half4 frag(V i) : SV_Target
            {
                float k = i.what.x; 
                if (k < .5) return Ribbon(i); if (k < 1.5) return Petal(i); if (k < 2.5) return Circle(i); if (k < 3.5) return Wave(i); if (k < 4.5) return Sign(i);
                if (k < 5.5) return Halo(i); if (k < 6.5) return Haze(i); if (k < 7.5) return Beam(i); if (k < 8.5) return Feather(i); if (k < 9.5) return Aura(i); if (k < 10.5) return Stream(i); if (k < 11.5) return Spark(i); return Sixths(i);
            }
            ENDHLSL
        }
    }
}
