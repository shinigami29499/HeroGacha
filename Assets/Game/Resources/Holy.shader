// The herbs of Tansy (the names in the code are still Celeste's, who had them first): every effect of hers is drawn with it, all together in one mesh (HolyArt.cs), as Game/Fire is for Lin.
// Leaves, vines, green vapour, her bottle and drops of the brew. No light of its own: no white-hot core, no glow, nothing brighter than the picture.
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

            // Herbs: deep leaf, leaf, fresh leaf, young leaf. Nothing is brighter than the picture, so that nothing glows like holy light (owner, 31 December 2026: nature, not holy).
            half3 Green(float h)
            {
                half3 c = lerp(half3(.020, .075, .030), half3(.070, .230, .045), smoothstep(-.05, .30, h)); c = lerp(c, half3(.220, .470, .065), smoothstep(.25, .55, h));
                return lerp(c, half3(.560, .760, .230), smoothstep(.58, 1.0, h));
            }
            // Vapour of a brew: dark moss to pale sage.
            half3 Fume(float h) { half3 c = lerp(half3(.055, .150, .085), half3(.190, .420, .170), smoothstep(.0, .5, h)); return lerp(c, half3(.580, .780, .420), smoothstep(.45, 1.0, h)); }
            half4 Paint(half3 c, float a) { return Shine(lerp(c, 1, _Impact) * a, a); }
            float2 Turned(float2 p, float a) { float s, c; sincos(a, s, c); return float2(p.x * c - p.y * s, p.x * s + p.y * c); }
            // A leaf along x from -1 (stalk) to 1 (tip), so wide. Below 0 inside.
            float LeafD(float2 p, float wide) { float x = clamp(p.x, -1, 1); return max(abs(p.y) - wide * sqrt(max(0, 1 - x * x)) * (1 - .32 * x), abs(p.x) - 1); }
            // Its colour: two halves of two greens, a midrib and slanted veins.
            half3 Blade(float2 p, float wide, float light)
            {
                float side = p.y / wide, rib = smoothstep(.13, .04, abs(side)) * step(p.x, .75), vein = smoothstep(.84, .97, abs(frac((p.x - abs(side) * .55) * 2.6) - .5) * 2) * step(abs(side), .7);
                half3 c = Green(.50 + .24 * light + .14 * step(0, side) + .10 * p.x); c = lerp(c, Green(.90), max(rib, vein * .45)); return c;
            }

            // A wisp of vapour: thick at its head, torn towards its end. b.w: how torn.
            half4 Ribbon(V i)
            {
                float x = i.a.x, y = abs(i.a.y), s = i.what.y, t = _Time.y, n = Noise(float2(i.a.y * 1.4 + s, x * 4 - t * 1.1 + s)) * .65 + Noise(float2(i.a.y * 3.4 - s, x * 9 - t * 1.8)) * .35;
                float body = 1.0 - y * (.80 + .50 * x) - x * .50 + (n - .5) * (.9 + 1.2 * x) * (.6 + i.b.w) - i.b.x * (.6 + n);
                float m = smoothstep(.0, .45, body); return Paint(Fume(saturate(.20 + body * .55 + (n - .5) * .5 + .2 * i.a.y)), m * i.b.z * (1 - .35 * x) * .82);
            }

            // A leaf that stands, falls or lies open. x: 0 its stalk .. 1 its tip. b.w: 0 thin and young .. 1 full.
            half4 Petal(V i)
            {
                float x = i.a.x, y = i.a.y, side = abs(y), e = fwidth(side) * 1.2 + .01, wide = min(1, (1.0 - x) * 1.9 + .02) * (.55 + .45 * smoothstep(.0, .35, x));
                float d = side - wide + .05 * (Noise(float2(x * 9, i.what.y)) - .5), body = smoothstep(e, -e, d);
                half3 c = Blade(float2(x * 2 - 1, y), 1, i.b.y); c = lerp(c, Green(.08), smoothstep(-.14 - e, -.02, d));          // a dark drawn edge
                float left = (1.15 - i.b.x * 1.55) - x * .45 - (Noise(float2(y * 3 + i.what.y, x * 5)) - .5) * .5, keep = smoothstep(0, .10, left);          // withers from the tip
                c = lerp(c, half3(.42, .25, .04), keep * smoothstep(.22, .04, left) * step(.01, i.b.x));
                return Paint(c, body * lerp(.88, .97, i.b.w) * keep * i.b.z * smoothstep(1, .55, i.b.x));
            }

            // Circle on the floor: a vine with herb leaves on both sides of it, over a pool of vapour. b.y: how far it is drawn 0..1; b.w: 1 only the thin ring for the buff.
            half4 Circle(V i)
            {
                float2 p = i.a.xy; float r = length(p), a = atan2(p.y, p.x), n = Noise(p * 4 + i.what.y), e = fwidth(r) * .9 + .001, few = step(.5, i.b.w);
                float vine = .70 + .022 * sin(a * 7 + i.what.y), d = abs(r - vine) - .012, count = lerp(14, 8, few), w = 6.2832 / count, k = floor(a / w), z = a - (k + .5) * w, out_ = frac(k * .5) < .25 ? 1 : -1;
                float2 q = Turned(float2(z * r, r - vine - out_ * .085), -out_ * .62); float size = lerp(.135, .095, few), leaf = LeafD(q / size, .50) * size;
                float drawn = smoothstep(0, .12, i.b.y * 1.15 - abs(frac(a / 6.2832 + .5 - .143) - .5) * 1.7 * (1 - .25 * r)), keep = drawn * smoothstep(0, .18, 1.1 - i.b.x * 1.3 - n * .2) * i.b.z;
                float stem = smoothstep(e, -e, d), in_ = smoothstep(e, -e, leaf), pool = smoothstep(.86, .25, r) * smoothstep(.35, .75, n) * (1 - few), edge = smoothstep(e * 2 + .014, .0, leaf);
                half3 c = lerp(Fume(.35 + .5 * n), Green(.05), max(edge, stem)); c = lerp(c, Green(.42), stem * .7); c = lerp(c, Blade(q / size, .50, .2), in_);
                return Paint(c, max(max(in_ * .96, max(stem, edge) * .85), pool * .34) * keep);
            }

            // A ring of vapour that runs out over the floor. b.y: age 0..1. Puffs, no line.
            half4 Wave(V i)
            {
                float2 p = i.a.xy; float r = length(p), age = i.b.y, a = atan2(p.y, p.x), t = _Time.y; if (r > 1) return half4(0, 0, 0, 0);
                float n = Noise(float2(cos(a), sin(a)) * 6 + i.what.y + t * .5), fine = Noise(p * 9 - i.what.y - t * .7), front = .14 + .78 * age + .10 * (n - .5), back = r - front, late = smoothstep(.55, 1, age);
                float band = smoothstep(.07, -.01, back) * smoothstep(-.34, -.02, back + (fine - .5) * .22);
                return Paint(Fume(saturate(.25 + .9 * (fine - .5) + .45 + back * 1.6)), saturate(band * (.45 + .8 * fine)) * i.b.z * (1 - late * late));
            }

            // A drop or a splash of the brew; small ones are round drops. b.y: extra light.
            half4 Sign(V i)
            {
                float2 p = i.a.xy; float r = length(p), a = atan2(p.y, p.x), n = Noise(float2(cos(a), sin(a)) * 2.6 + i.what.y), d = r - .40 - .50 * (n - .35), e = fwidth(r) * .9 + .002, m = smoothstep(e, -e, d), shine = smoothstep(.17, .08, length(p - float2(-.13, .16)));
                half3 c = Green(.52 + .20 * i.b.y + .22 * p.y); c = lerp(c, Green(.10), smoothstep(-.11, -.02, d)); c = lerp(c, half3(.80, .92, .60), shine);
                return Paint(c, m * .94 * i.b.z * (1 - i.b.x));
            }

            // The wreath round her: leaves on a round twig. b.w: 1 one leaf is lost, 2 three. b.y: how far it has opened.
            half4 Halo(V i)
            {
                float2 p = i.a.xy; float r = length(p), a = atan2(p.y, p.x), n = Noise(p * 3 + i.what.y), e = fwidth(r) * .9 + .001, w = 6.2832 / 12, k = floor(a / w), z = a - (k + .5) * w, out_ = frac(k * .5) < .25 ? 1 : -1;
                float2 q = Turned(float2(z * r, r - .60 - out_ * .09), -out_ * .55); bool lost = k == 1 || i.b.w > 1.5 && (k == -4 || k == 4); float leaf = lost ? 1 : LeafD(q / .17, .52) * .17, twig = abs(r - .60) - .016;
                float in_ = smoothstep(e, -e, leaf), stem = smoothstep(e, -e, twig), edge = smoothstep(e * 2 + .02, 0, min(leaf, twig));
                half3 c = lerp(Green(.04), half3(.20, .12, .035), stem); c = lerp(c, Blade(q / .17, .52, .3), in_);
                float shown = smoothstep(0, .2, i.b.y * 1.3 - r * .9), keep = shown * smoothstep(0, .16, 1.12 - i.b.x * 1.35 - n * .3);
                return Paint(c, max(max(in_, stem) * .97, edge * .75) * keep * i.b.z);
            }

            // The barrier: six broad leaves round a twig, clockwise from the top. b.w: 0..1, so much of it is left; b.y: 1 it was struck just now. Where a leaf is gone only the thin twig stays.
            half4 Sixths(V i)
            {
                float2 p = i.a.xy * 1.35; float r = length(p); if (abs(r - 1) > .34) return half4(0, 0, 0, 0);
                const float W = 6.2832 / 6; float a = atan2(p.x, p.y); a += a < 0 ? 6.2832 : 0; float k = min(floor(a / W), 5), z = a - (k + .5) * W, kept = saturate(i.b.w * 6 - k), e = fwidth(r) * .8 + .002, hit = i.b.y;
                float2 q = float2(z, r - 1 - .07 * (1 - z * z * 4 / (W * W)) + .04) / .44; float there = step(.02, kept), d = lerp(1, LeafD(q / (.25 + .75 * kept), .46) * .44, there);
                float in_ = smoothstep(e, -e, d), edge = smoothstep(.05 + e, .0, d), twig = smoothstep(.018 + e, .012, abs(r - 1));
                half3 c = Green(.05); c = lerp(c, half3(.20, .12, .035), twig); c = lerp(c, lerp(Blade(q, .46, .25), Green(.95), hit * .5), in_);
                return Paint(c, max(max(in_ * .97, edge * .8), twig * .55) * i.b.z * (1 - i.b.x));
            }

            // Haze: soft uneven vapour without an edge. b.y: how light it is; b.w: 1 a dark shade on the floor instead, against which pale things stand out.
            half4 Haze(V i) { float2 p = i.a.xy; float r = length(p), n = Noise(p * 2.2 + i.what.y + _Time.y * .3) * .6 + Noise(p * 5 - i.what.y - _Time.y * .2) * .4, m = smoothstep(.86, .10, r + (n - .5) * .9) * (1 - r * r); return Paint(lerp(Fume(saturate(i.b.y * .8 + (n - .5) * .7)), half3(.012, .040, .018), i.b.w), saturate(m) * i.b.z * (1 - i.b.x)); }

            // A plume of vapour that wells up from the floor. a.x: height, 0 the floor .. 1 its top; b.x: what of it is gone from below.
            half4 Beam(V i)
            {
                float h = i.a.x, y = i.a.y, t = _Time.y, s = i.what.y, n = Noise(float2(y * 2.2 + s, h * 3.2 - t * 1.5)) * .6 + Noise(float2(y * 5 - s, h * 7 - t * 2.6)) * .4;
                float m = saturate((1 - abs(y) - (n - .5) * 1.1) * 1.5) * smoothstep(1.0, .55, h + (n - .5) * .5) * smoothstep(0, .10, h) * smoothstep(-.15, .15, h - i.b.x + (n - .5) * .4) * smoothstep(1, .8, abs(y));
                return Paint(Fume(saturate(.15 + (n - .5) * 1.5 + .45 + h * .25)), m * i.b.z * .85);
            }

            // A small long leaf that drifts.
            half4 Feather(V i)
            {
                float x = i.a.x * 2 - 1, y = i.a.y, d = LeafD(float2(x, y), .80), e = fwidth(y) * 1.2 + .02;
                half3 c = Blade(float2(x, y), .80, i.b.y - .4); c = lerp(c, Green(.06), smoothstep(-.20 - e, -.02, d)); return Paint(c, smoothstep(e, -e, d) * .95 * i.b.z * (1 - i.b.x));
            }

            // The vapour that stays on a strengthened body: it rises at its edges.
            half4 Aura(V i)
            {
                float x = i.a.x, y = i.a.y, t = _Time.y, s = i.what.y, n = Noise(float2(y * 2.6 + s, x * 2.4 - t * .85)) * .6 + Noise(float2(y * 6 - s, x * 5 - t * 1.4)) * .4, r = length(float2(y * (.92 + .5 * x), (x - .44) * 1.9));
                float m = smoothstep(.90, .56, r + (n - .5) * .80 * (.3 + x)) * smoothstep(.02, .26, x) * smoothstep(.30, .70, r + (n - .5)); return Paint(Fume(saturate(.20 + (n - .5) + .55)), m * i.b.z * (1 - i.b.x) * .60);
            }

            // A stream of liquid with a round head; its vapour round it. a.x: how far behind the head, in half widths.
            half4 Stream(V i)
            {
                float back = i.a.x, y = i.a.y * 1.5, t = _Time.y, s = i.what.y, sway = Noise(float2(back * .5 + t * 1.8, s + (y < 0 ? 0 : 17))) - .5, flow = Noise(float2(y * 2.6 + s, back * .30 + t * 2.4));
                float r = length(float2(y * (1 - .55 * sway), max(0, 1.5 - back))), f = 1 - r, body = smoothstep(-.04, .10, f), fume = smoothstep(1.5, .7, r) * smoothstep(.35, .75, flow) * .55;
                half3 c = Green(.36 + .50 * flow + .12 * y); c = lerp(c, Green(.10), smoothstep(.22, .02, f)); return Paint(lerp(Fume(.6), c, body), max(body * .94, fume) * i.b.z);
            }

            // A thin curl of vapour. a.x: 0 its tail .. 1 its head.
            half4 Spark(V i) { float x = i.a.x, y = abs(i.a.y), a = (1 - y * y) * smoothstep(0, .55, x) * smoothstep(1, .80, x); return Paint(Fume(.85 - .4 * y), a * .80 * i.b.z); }

            // Her bottle: round belly, short neck, cork; the brew swings in it. b.y: how full.
            half4 Flask(V i)
            {
                float2 p = i.a.xy; float belly = length(p - float2(0, -.30)) - .58, neck = max(abs(p.x) - .19, abs(p.y - .36) - .28), lip = max(abs(p.x) - .27, abs(p.y - .60) - .065), cork = max(abs(p.x) - .17, abs(p.y - .78) - .15), e = fwidth(p.x) * .9 + .002;
                float glass = min(min(belly, neck), lip), all = min(glass, cork), level = -.55 + .65 * i.b.y + .05 * sin(p.x * 6 + _Time.y * 9);
                half3 c = lerp(half3(.42, .66, .58), Green(.60 - .25 * p.x), smoothstep(level + e, level - e, p.y)); c = lerp(c, half3(.30, .15, .05), smoothstep(e, -e, cork));
                c = lerp(c, half3(.88, .97, .86), smoothstep(.09 + e, .09 - e, length((p - float2(-.27, -.20)) * float2(2.0, .8)))); c = lerp(c, Green(.02), smoothstep(-.085 - e, -.085 + e, all));
                return Paint(c, smoothstep(e, -e, all) * i.b.z);
            }

            // The barrier of the other heroes, its band of light and its motes: as they were before Tansy got leaves (31 December 2026).
            half3 Gilt(float h)
            {
                half3 c = lerp(half3(.23, .11, .34), half3(.66, .30, .48), smoothstep(-.05, .28, h)); c = lerp(c, half3(1.02, .60, .20), smoothstep(.20, .48, h));
                c = lerp(c, half3(1.16, .92, .50), smoothstep(.44, .74, h)); return lerp(c, half3(1.24, 1.17, 1.00), smoothstep(.70, 1.0, h));
            }
            float Star(float2 p, float r) { p = abs(p); return (sqrt(p.x + .0004) + sqrt(p.y + .0004) - sqrt(r)) * sqrt(r) * .75; }
            // The colour of who gave it, in the hundreds of the own number: 0 light as drawn, 1 ice, 2 steel.
            half4 Painted(half3 c, float a, float own) { float t = floor(own / 100 + .001); if (t > 1.5) { float g = dot(c, half3(.30, .55, .15)); c = g * g * half3(.86, .93, 1.12) + .02; } else if (t > .5) c = c.bgr; return Shine(lerp(c, 1, _Impact) * a, a); }
            half4 OldSign(V i)
            {
                float d = Star(i.a.xy, .92), e = fwidth(d) * .8 + .001; float2 p = i.a.xy; float facet = (p.x * p.y > 0 ? .5 : -.5) * (abs(p.x) > abs(p.y) ? 1 : -1), core = exp(-dot(p, p) * 14);
                half3 c = Gilt(saturate(.62 + .16 * facet + .5 * core - smoothstep(-.10, 0, d) * .22 + .2 * i.b.y)); float glow = exp(-max(d, 0) * 26) * smoothstep(1, .45, length(p)) * .30, a = smoothstep(e, -e, d);
                c = lerp(c, InkHoly, Drawn(-d, i.high, 0) * .85); return Painted(lerp(Gilt(.44), c, a), max(a * .96, glow) * i.b.z * (1 - i.b.x), i.what.y);
            }
            half4 OldSixths(V i)
            {
                float2 p = i.a.xy * 1.35; float r = length(p), off = r - 1; if (abs(off) > .34) return half4(0, 0, 0, 0);
                const float W = 6.2832 / 6; float a = atan2(p.x, p.y); a += a < 0 ? 6.2832 : 0; float k = min(floor(a / W), 5), z = a - (k + .5) * W, kept = saturate(i.b.w * 6 - k), mid = 1 - z * z * 4 / (W * W);
                float along = min(W * .5 - .085 - abs(z), (kept * W - z - W * .5) + step(1, kept)), f = min(along, .105 + .050 * mid - abs(off)), px = fwidth(off), e = px * .7 + .001, rim = max(.026, px * 1.3);
                float light = saturate(.5 + off * 3.2 + p.y * .28), star = Star(float2(z, off), .150), hit = i.b.y;
                half3 c = lerp(half3(.72, .31, .020), half3(1.02, .56, .055), smoothstep(.40, .47, light)); c = lerp(c, half3(1.55, 1.46, 1.20), max(smoothstep(e, -e, star), hit * .42));
                c = lerp(c, half3(.17, .050, .008), smoothstep(rim * 2 + e, 0, f) * .45);
                float body = smoothstep(-e, e, f), line_ = smoothstep(.012 + e, .012, abs(off)) * step(kept, .999) * .45, glow = exp(-max(-f, 0) * 32) * smoothstep(.34, .20, abs(off)) * (.42 + .3 * hit) * step(.001, kept);
                return Painted(lerp(lerp(half3(.26, .10, .012), half3(1.10, .62, .12), hit), c, body), max(body * .97, max(line_, glow)) * i.b.z * (1 - i.b.x), i.what.y);
            }
            half4 OldStream(V i)
            {
                float back = i.a.x, y = i.a.y * 1.5, t = _Time.y, s = i.what.y, sway = Noise(float2(back * .34 + t * 1.5, s + (y < 0 ? 0 : 17))) - .5, bend = Noise(float2(back * .26 + t * 1.3, s + 31)) - .5;
                float r = length(float2(y * (1 - .30 * sway), max(0, 1.5 - back))), f = 1 - r, flow = Noise(float2(y * 2.6 + s, back * .16 + t * 1.6)) * .6 + Noise(float2(y * 6.0 - s, back * .30 + t * 2.4)) * .4;
                float body = smoothstep(-.03, .16, f), wave = bend * .5 + (flow - .5) * .45, belly = smoothstep(-.03, .05, y + wave);
                half3 c = Gilt(lerp(.40 + .15 * flow, .74 + .24 * flow, belly) - .10 * smoothstep(.22, 0, f)); 
                float glow = exp(-max(r - 1, 0) * 13.0) * smoothstep(1.5, 1.05, r) * .30; return Painted(lerp(Gilt(.41), c, body), max(body, glow) * i.b.z, i.what.y);
            }

            half4 frag(V i) : SV_Target
            {
                float k = i.what.x; 
                if (k < .5) return Ribbon(i); if (k < 1.5) return Petal(i); if (k < 2.5) return Circle(i); if (k < 3.5) return Wave(i); if (k < 4.5) return Sign(i);
                if (k < 5.5) return Halo(i); if (k < 6.5) return Haze(i); if (k < 7.5) return Beam(i); if (k < 8.5) return Feather(i); if (k < 9.5) return Aura(i); if (k < 10.5) return Stream(i); if (k < 11.5) return Spark(i); if (k < 12.5) return Sixths(i); if (k < 13.5) return Flask(i); if (k < 14.5) return OldSixths(i); if (k < 15.5) return OldStream(i); return OldSign(i);
            }
            ENDHLSL
        }
    }
}
