// Live fire (owner, 28 December 2026: "i want sth more of a burning"): flames, cords, their light, round smoke and embers, all drawn here from moving noise, so nothing repeats and nothing has a drawn outline; balls of fire with their trails and burnt ground too.
// One mesh and one draw for all of it (Pyre.cs), premultiplied: what glows mostly adds, what is thick covers. Outside Unity: Tools/look (run.sh lin, dome).
// uv: x across -1..1, y along 0 root .. 1 tip; uv1: push behind (+) or in front (-) for the depth alone (metres), kind, own number, speed of its own clock; uv2: strength, how hollow its middle is (trail: how long; burnt ground: 1 a ring, and the speed of the clock is its heat), how far beside and above a head it lies, counted in heads (Pyre.Face): there it burns away.
Shader "Game/Blaze"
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
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; float4 one : TEXCOORD1; float4 two : TEXCOORD2; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 kind : TEXCOORD1; float4 two : TEXCOORD2; };
            V vert(A i)
            {
                V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.uv = i.uv; o.kind = i.one.yzw; o.two = i.two;
                float3 on = -UNITY_MATRIX_V[2].xyz; float far = i.one.x; if (on.y < -.05 && (far > 0 || o.kind.x > 1.5 && o.kind.x < 2.5)) far = min(far, (w.y - .03) / -on.y);          // never under the floor, which would cut it off flat; what hangs below it comes forward
                float4 behind = TransformWorldToHClip(w + on * far); o.p.z = behind.z / behind.w * o.p.w;
                return o;
            }
            // Colour of fire by its heat: dark red tips, red, orange, yellow, the white-yellow heart (it blooms).
            float3 Ramp(float heat)
            {
                float3 c = float3(.26, .010, .004);
                c = lerp(c, float3(.78, .045, .003), smoothstep(.03, .21, heat));
                c = lerp(c, float3(1.30, .25, .005), smoothstep(.21, .39, heat));
                c = lerp(c, float3(1.70, .80, .035), smoothstep(.39, .57, heat));
                return lerp(c, float3(2.50, 2.05, .95), smoothstep(.57, .75, heat));
            }
            // A soft round cord of fire: a swirl round an arm. far: how many times longer than half its width.
            float4 Strip(float x, float y, float seed, float t, float power, float far, float bare)
            {
                float roll = Billow(float2(x * .9 + seed, y * far * .55 - t * 2.4)), rest = min(y, 1 - y) * far, wide = .74, thick = rest < wide ? sqrt(max(0, wide * wide - (wide - rest) * (wide - rest))) : wide;          // round at both ends
                float d = thick * (.72 + .40 * roll) - abs(x) - bare * 1.6, cover = smoothstep(0, .30, d) * .90 * power;
                return float4(Ramp(.24 + d * .52 + (roll - .4) * .20) * cover, cover);
            }
            static const float Look = 2;
            // The same fire drawn by hand: five clear tones, dark red outside, red, orange, yellow, a small pale heart (owner, 29 December 2026: "need more refined").
            float3 Tones(float h)
            {
                float w = Look < 1.5 ? .07 : .025; float3 c = float3(.24, .010, .005);
                c = lerp(c, float3(.88, .062, .004), smoothstep(.175 - w, .175 + w, h)); c = lerp(c, float3(1.38, .30, .007), smoothstep(.375 - w, .375 + w, h));
                c = lerp(c, float3(1.60, .78, .040), smoothstep(.595 - w, .595 + w, h)); return lerp(c, float3(1.85, 1.50, .55), smoothstep(.845 - w, .845 + w, h));
            }
            // One rolling flame, longer than wide and round at both ends: bright at its root, dark over its back, its tones hook round. x: how deep inside (1 its middle), y: its heat. way: to which side it rolls.
            float2 Curl(float2 p, float r, float way, float turn, float slim)
            {
                if (p.y > 0) p.y *= .74; p.y *= slim; float l = length(p) / max(r, .001), side = .5 + .5 * cos(atan2(p.x * way, -p.y) + l * 1.9 + turn);
                return float2(1 - l, smoothstep(0, .20, 1 - l) * lerp(.30, .80, smoothstep(.20, .80, side * .75 + .35 * (1 - l))));
            }
            // A ball of fire: round flames of different size are born at its front, roll over it to its back, rise beyond its edge there and fold in. So its outline lives, and nothing in it ends in a point (owner, 29 December 2026: "a circle flame following the motion"; "need more refined").
            // line: 0 a ball, or half the line round which it lies, see Pyre.Orb. Up to .50 it is closed whatever the flames do: what burns is not seen. It is never cut off before a face, which would give it corners: Flames.cs makes it smaller there.
            float4 Ball(float x, float y, float seed, float t, float power, float line_, float warm)
            {
                float far = floor(line_) / 64, sn, cs; sincos((frac(line_) - .01) / .98 * 6.28318, sn, cs); float2 on = float2(cs, sn);
                float2 full = float2(x, y * 2 - .74) * (1 + far), q = full - on * clamp(dot(full, on), -far, far); float room = (1 - max(abs(x), abs(y * 2 - 1))) * .8 * (1 + far);
                float roll = Billow(full * 1.7 + float2(seed, seed * 1.7 - t * 1.6)), r = length(q), d = .50 + .07 * roll - r, heat = lerp(.17, .50, warm) * smoothstep(0, .16, d) + (roll - .35) * .30;
                for (float k = 0; k < 6; k += 1)
                {
                    float odd = k - 2 * floor(k * .5), way = odd > .5 ? 1 : -1, u = t * 1.05 + k * .382 + odd * .17 + seed, turn = floor(u), f = u - turn, h = Hash(float2(turn * .73 + k * 3.1, floor(seed * 7) + k)), g = Hash(float2(turn * 1.31 + k, floor(seed * 5) + 9));
                    float size = (.17 + .17 * h) * (way > 0 ? 1 : .82) * (Look > 2.5 ? 1.18 : 1) * smoothstep(-.1, .25, f) * (1 - .62 * smoothstep(.50, 1, f)), show = smoothstep(0, .16, f) * (1 - smoothstep(.80, 1, f)); if (Look < 1.5 && k > 3.5) show = 0;
                    float2 at = float2(way * lerp(.06 + .26 * g, .34 - .16 * h, sin(f * 2.6)), lerp(-.30, (Look < 1.5 ? .46 : Look > 2.5 ? .68 : .56) + .14 * g, f)) + on * far * (g * 1.7 - .85) * (1 - .4 * f);
                    float sl, cl; sincos(way * (.55 - 1.1 * f), sl, cl); float2 p = full - at, c = Curl(float2(p.x * cl - p.y * sl, p.x * sl + p.y * cl), size, way, (f - .5) * 1.6, 1); float e = c.x * size - (1 - show) * .20;
                    heat = lerp(heat, max(c.y * lerp(.72, 1.05, warm) * (1.10 - .55 * f), .42 * (1 - smoothstep(.10, .40, f))), smoothstep(0, .035, e) * smoothstep(.02, .25, f)); d = max(d, e);          // a young one has no dark rim: small dark rings would look like eyes
                }
                heat = max(heat, smoothstep(.30, .02, length(full + float2(0, .06)) / (1 + .8 * far) + (roll - .4) * .30) * warm);
                d = max(min(d, room), .52 - r); float cover = smoothstep(0, .045, d) * power; return float4(Tones(heat) * cover, cover);
            }
            // A standing flame of the same strokes: round flames rise out of its root one after the other and fold in at the top, which is round too (owner, 29 December 2026: "pointy flame is bad").
            float4 Flame(float x, float y, float seed, float t, float power, float hollow, float bare)
            {
                float2 q = float2(x, y * 2); q.x += (Noise(float2(seed + y * 1.3 - t * 1.8, seed * 3.7)) - .5) * .7 * y;
                float roll = Billow(q * float2(1.3, 1) + float2(seed, seed * 1.7 - t * 1.9)), d = .40 + .10 * roll - length((q - float2(0, .50)) * float2(.85, 1)), heat = .46 * smoothstep(0, .16, d) + (roll - .35) * .30;
                for (float k = 0; k < 4; k += 1)
                {
                    float odd = k - 2 * floor(k * .5), way = odd > .5 ? 1 : -1, u = t * 1.25 + k * .29 + seed, turn = floor(u), f = u - turn, h = Hash(float2(turn * .73 + k * 3.1, floor(seed * 7) + k)), size = (.30 + .14 * h) * smoothstep(-.1, .25, f) * (1 - .50 * smoothstep(.40, 1, f)), show = smoothstep(0, .16, f) * (1 - smoothstep(.80, 1, f));
                    float2 at = float2(way * (.10 + .22 * h) * sin(f * 2.8), lerp(.36, 1.36, f)), c = Curl(q - at, size, way, (f - .5) * 1.6, 1); float e = c.x * size - (1 - show) * .25; heat = lerp(heat, c.y * (1.10 - .50 * f), smoothstep(0, .035, e)); d = max(d, e);
                }
                heat = max(heat, smoothstep(.30, .02, length(q - float2(0, .42)) + (roll - .4) * .30) * .95); d = min(d, (1 - max(abs(x), abs(y * 2 - 1))) * .8) - bare * 1.6;
                float cover = smoothstep(0, .05, d) * power; if (hollow > 0) cover *= 1 - hollow * (1 - smoothstep(.15, .75, length(float2(x * 1.15, (y - .27) * 2.6))));
                return float4(Tones(heat) * cover, cover);
            }
            // The trail behind a ball: as wide as the ball there, of the same flames, longer, which the ball leaves behind. It narrows softly, breaks into a few round flakes and goes over into smoke. far: how many times longer than half its width.
            float4 Tail(float x, float y, float seed, float t, float power, float far)
            {
                float s = y * far; x -= (Noise(float2(s * .55 - t * 1.6 + seed, seed * 3.1)) - .5) * .55 * smoothstep(0, .5, y);
                float roll = Billow(float2(x * 1.2 + seed, s * .55 - t * 2.2)), wide = lerp(.80, .42, y), d = wide * min(1, s * .6 + .55) * (.74 + .42 * roll) - abs(x) - 1.5 * smoothstep(.42, .86, y), heat = smoothstep(0, .24, d) * .44 + (roll - .35) * .36, go = t * 2.0, cell = floor(s * .52 - go);
                for (float k = 0; k < 6; k += 1)
                {
                    float odd = k - 2 * floor(k * .5), way = odd > .5 ? 1 : -1, n = cell + floor(k * .5) - 1, h = Hash(float2(n * 1.7 + way, seed + way * 3)), g = Hash(float2(n * .9 + 4, seed - way * 5));
                    float at = (n + .5 + (g - .5) * .5 + way * .25 + go) / .52, along = at / far, big = .20 + .24 * h, size = max(.27, big), show = smoothstep(-.05, .10, along) * (1 - smoothstep(.58 + .26 * h, .66 + .26 * h, along)) * step(.22, h + step(along, .55));
                    float2 p = float2(x - way * (wide * (.30 + .55 * g) - .35 * big), s - at); p.x -= p.y * way * (.10 + .30 * (g - .5)); float2 c = Curl(p, size, way, (h - .5) * 1.2, .60); float e = c.x * size - (1 - show) * .45;
                    heat = lerp(heat, c.y * 1.04 * (1 - .40 * along), smoothstep(0, .05, e)); d = max(d, e);
                }
                float cover = smoothstep(0, .06, d) * power * (1 - .45 * smoothstep(.55, .95, y)), smoke = smoothstep(0, .45, wide * 1.35 * (.60 + .55 * roll) - abs(x)) * smoothstep(.28, .60, y) * (1 - smoothstep(.70, 1, y)) * (Look < 1.5 ? .5 : .7) * power * (1 - cover);
                return float4(Tones(heat - .22 * y) * cover + lerp(float3(.030, .024, .026), float3(.120, .098, .094), roll) * smoke, cover + smoke);
            }
            // Burnt ground, lying flat: soot in patches and embers in it. ring 0: a print; 1: only a band round an open middle, so it never looks like a hole. heat: 1 fresh .. 0 cold. Nothing here has a slope or a shaded edge.
            float4 Burnt(float x, float y, float seed, float heat, float cover, float ring)
            {
                float2 q = float2(x, y * 2 - 1); float r = length(q), t = _Time.y; q = q * lerp(1.7, 6.5, ring) + seed;
                float n = Noise(q * 1.3), fine = Noise(q * 3.7), e = ring > .5 ? abs(r - .82) / .18 : r;
                float soot = smoothstep(1.0, .40, e + ((n - .5) * .75 + (fine - .5) * .3) * lerp(.45, 1, ring)) * (1 - smoothstep(.92, 1, r)) * .66 * cover;
                float vein = 1 - abs(Noise(q * 2.3 + 7) * 2 - 1), glow = smoothstep(1.15 - .45 * heat, 1.25, vein + (fine - .5) * .4 + .45 * heat * smoothstep(.9, .1, e)) * soot * 1.5 * (.75 + .25 * sin(t * 5 + n * 20)) * smoothstep(0, .25, heat);
                if (ring < .5) glow = smoothstep(.75, .10, r + (n - .5) * .35) * heat * .9 * cover;          // a print is warm in its middle, without cracks or dots of fire
                // A ring burns along one ragged line that breaks into embers as it cools, with a few embers beside it: a net of glowing cracks would look like plates of lava again.
                if (ring > .5) glow = max(glow * .28, smoothstep(.42, .06, abs(r - .82 + (n - .5) * .16) / .18) * (.35 + .65 * smoothstep(.25, .6, Noise(q * 1.1 + float2(t * .9, -t * .7)))) * smoothstep(0, .6, heat) * smoothstep(.72 - .85 * heat, 1 - .85 * heat, fine * .6 + n * .4)) * cover;
                float3 c = float3(.016, .012, .013) * soot; float g = saturate(glow); return float4(c * (1 - g) + Ramp(.14 + .50 * heat * g) * g, soot + g * (1 - soot));
            }
            // One puff of smoke, drawn out of five round lumps that melt into each other, each light above and dark below. As its strength goes all of it thins out from below; it never falls into pieces.
            float4 Fume(float x, float y, float seed, float t, float power)
            {
                float2 q = float2(x, y * 2 - 1); float thin = saturate(1 - power), sway = Noise(q * 1.6 + float2(seed, seed * 1.7 - t * .5)) - .5; q += sway * float2(.22, -.16);
                float d = -1, lit = 0, a = seed * 2.4 + t * .25;
                for (float i = 0; i < 5; i += 1)
                {
                    float own = Hash(float2(i + 1.7, floor(seed * 7) + 3)), far = i < .5 ? 0 : .26 + .12 * own, r = i < .5 ? .58 : .36 + .14 * own; float2 c = q - float2(cos(a + i * 1.57), sin(a + i * 1.57)) * far;
                    float e = r - length(c), h = saturate(.5 + .5 * (e - d) / .20); lit = lerp(lit, dot(c, float2(-.22, .86)) / r, h); d = lerp(d, e, h) + .20 * h * (1 - h);
                }
                float cover = smoothstep(0, .50 + .24 * thin, d) * smoothstep(-1.0 + .7 * thin, -.1 + .5 * thin, q.y) * min(1, power * 1.25) * .78;          // a soft foot: with a hard one it would lie there like a stone
                return float4(lerp(float3(.030, .024, .026), float3(.150, .126, .122), smoothstep(-.60, .95, lit * .75 + q.y * .35)) * cover, cover);
            }
            half4 frag(V i) : SV_Target
            {
                float x = i.uv.x, y = i.uv.y, seed = i.kind.y, t = _Time.y * i.kind.z, power = i.two.x, kind = i.kind.x, bare = 1 - smoothstep(.80, 1.30, length(i.two.zw));
                if (kind < 1.5 || kind > 4.5)
                {
                    if (kind > 6.5) { if (_Impact > .5) return half4(0, 0, 0, 0); float4 b = Burnt(x, y, seed, i.kind.z, power, i.two.y); return Shine(b.rgb, b.a); }
                    float4 c = kind < .5 ? Flame(x, y, seed, t, power, i.two.y, bare) : kind < 1.5 ? Strip(x, y, seed, t, power, i.two.y, bare) : kind < 5.5 ? Ball(x, y, seed, t, power, i.two.y, i.kind.z) : Tail(x, y, seed, t, power, i.two.y);
                    if (_Impact > .5) return half4(1, 1, 1, 1) * step(.4, c.a);
                    return Shine(c.rgb, c.a);
                }
                if (_Impact > .5) return half4(0, 0, 0, 0); power *= 1 - bare;
                if (kind > 2.5 && kind < 3.5) return Fume(x, y, seed, t, power);
                float r = length(float2(x, (y - .5) * 2));
                if (kind < 2.5) { float k = pow(saturate(1 - r), 2) * power; return Shine(float3(1, .34, .035) * k, k * .10); }          // light: it hardly covers
                float spark = saturate(1 - r) * power;
                return Shine(float3(2.6, 1.0, .08) * spark, saturate(spark * 1.4));
            }
            ENDHLSL
        }
    }
}
