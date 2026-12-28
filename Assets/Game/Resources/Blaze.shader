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
            float4 Flame(float x, float y, float seed, float t, float power, float hollow, float bare)
            {
                float n1 = Noise(float2(x * 2.3 + seed, y * 3.0 - t * 3.6 + seed * 1.3));
                float n2 = Noise(float2(x * 5.0 - seed * 2.1, y * 6.4 - t * 7.4));
                float bent = x + (Noise(float2(seed + y * 1.9 - t * 2.4, seed * 3.7 + y * .4)) - .5) * 1.30 * y;
                float low = sqrt(saturate(1 - pow(abs(.28 - y) / .28, 2)));
                float wide = y < .28 ? low : pow(saturate((1 - y) / .72), .85);
                float body = max(1 - abs(bent) / max(wide * .80, .001), -.55);
                float d = body * .72 + (n1 * .58 + n2 * .42 - .5) * (.60 + 2.10 * y) - .24 * y * y;
                d -= (1 - smoothstep(0, .10, y)) * .4;
                d *= (1 - smoothstep(.86, 1, y)) * (1 - smoothstep(.80, 1, abs(x))); d -= bare * 1.6;
                float cover = smoothstep(-.02, .24, d) * (.94 - .24 * y) * power;
                if (hollow > 0) cover *= 1 - hollow * (1 - smoothstep(.15, .75, length(float2(x * 1.15, (y - .27) * 2.6))));
                return float4(Ramp(d * (1.42 - .95 * y)) * cover, cover);
            }
            // A soft round cord of fire: a swirl round an arm. far: how many times longer than half its width.
            float4 Strip(float x, float y, float seed, float t, float power, float far, float bare)
            {
                float roll = Billow(float2(x * .9 + seed, y * far * .55 - t * 2.4)), rest = min(y, 1 - y) * far, wide = .74, thick = rest < wide ? sqrt(max(0, wide * wide - (wide - rest) * (wide - rest))) : wide;          // round at both ends
                float d = thick * (.72 + .40 * roll) - abs(x) - bare * 1.6, cover = smoothstep(0, .30, d) * .90 * power;
                return float4(Ramp(.24 + d * .52 + (roll - .4) * .20) * cover, cover);
            }
            // A ball of fire: a round white-yellow heart, orange rolls round it, a clear round edge. No tongue and no point (owner, 29 December 2026: "a circle flame following the motion").
            // line: 0 a ball, or half the line round which it lies, see Pyre.Orb. Up to .50 it is closed whatever the billows do: what burns is not seen. It is never cut off before a face, which would give it corners: Flames.cs makes it smaller there.
            float4 Ball(float x, float y, float seed, float t, float power, float line_, float warm)
            {
                float far = floor(line_) / 64, sn, cs; sincos((frac(line_) - .01) / .98 * 6.28318, sn, cs); float2 on = float2(cs, sn);
                float2 p = float2(x, y * 2) * (1 + far), q = float2(x, y * 2 - .74) * (1 + far); float long_ = length(q); q -= on * clamp(dot(q, on), -far, far);
                float roll = Billow(p * 1.45 + float2(seed, seed * 1.7 - t * 1.5)), whole = length(q), r = length(float2(q.x, q.y * (q.y > 0 ? .88 : 1))), edge = .55 + .10 * roll;
                float d = edge - r; d = max(min(d, (1 - max(abs(x), abs(y * 2 - 1))) * .8), .52 - whole);
                float cover = smoothstep(0, .045, d) * power; return float4(Ramp(.27 + saturate(1 - lerp(r / edge, long_ / (edge + far), .55 * saturate(far * 3))) * lerp(.10, .50, warm) + (roll - .4) * .17) * cover, cover);          // warm: 1 white-yellow inside, less: only orange
            }
            // The trail behind a ball: one thick round band, as wide as the ball there, a little narrower and redder to its round end, where it fades out softly. far: how many times longer than half its width.
            float4 Tail(float x, float y, float seed, float t, float power, float far)
            {
                float roll = Billow(float2(x * 1.25 + seed, y * far * .85 - t * 2.6)), wide = lerp(.84, .70, y), rest = (1 - y) * far, thick = rest < wide ? sqrt(max(0, wide * wide - (wide - rest) * (wide - rest))) : wide;
                float d = thick * (.82 + .26 * roll) - abs(x), cover = smoothstep(0, .10 + .22 * y, d) * (1 - smoothstep(.25, 1, y)) * .96 * power;
                return float4(Ramp((.29 + d * .40 + (roll - .4) * .20) * (1 - .38 * y)) * cover, cover);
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
                float cover = smoothstep(0, .32 + .24 * thin, d) * smoothstep(-1.0 + .7 * thin, -.1 + .5 * thin, q.y) * min(1, power * 1.25) * .84;          // a soft foot: with a hard one it would lie there like a stone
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
