// Live fire (owner, 28 December 2026: "i want sth more of a burning"): flames, swirls, their light, thin smoke and embers, all drawn here from moving noise, so nothing repeats and nothing has a drawn outline; balls of fire with their trails and burnt ground too.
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
            float4 Strip(float x, float y, float seed, float t, float power, float bare)
            {
                float n1 = Noise(float2(x * 1.3 + seed, y * 5.0 - t * 4.2));
                float n2 = Noise(float2(x * 3.0 - seed, y * 11.0 - t * 7.0));
                float bent = x + (Noise(float2(seed + y * 4.0 - t * 3.0, seed * 2.3)) - .5) * .7;
                float thick = pow(saturate(sin(PI * saturate(.06 + .92 * y))), .6) * (1 - .45 * y);
                float d = (1 - abs(bent) / max(thick * .80, .001)) * .58 + (n1 * .60 + n2 * .40 - .5) * (.80 + 1.3 * y);
                d *= 1 - smoothstep(.75, 1, abs(x)); d -= bare * 1.6;
                float cover = smoothstep(-.02, .30, d) * .88 * power;
                return float4(Ramp(d * (1.05 - .55 * y)) * cover, cover);
            }
            // A ball of fire: a round white-yellow heart, an orange body that boils, short tongues that lean back against its way (towards y = 1).
            // line: 0 a ball, or half the line round which it lies, see Pyre.Orb. Up to .50 it is closed whatever the noise and the face do: what burns is not seen.
            float4 Ball(float x, float y, float seed, float t, float power, float line_, float bare)
            {
                float far = floor(line_) / 64, sn, cs; sincos((frac(line_) - .01) / .98 * 6.28318, sn, cs); float2 on = float2(cs, sn);
                float2 q = float2(x, y * 2 - .74) * (1 + far); q -= on * clamp(dot(q, on), -far, far); float back = saturate(q.y + .15);
                float n = Noise(float2(x, y * 2) * (1 + far) * 2.7 + float2(seed, seed * 1.7 - t * 3.0)) * .6 + Noise(float2(x, y * 2) * (1 + far) * 5.6 + float2(-seed, -t * 5.8)) * .4 - .5;
                float r = length(float2(q.x * (1 + .30 * back * back), q.y * (q.y > 0 ? .78 : 1))), whole = length(q);
                float d = (1 - r / .62) + n * (.26 + .80 * back * back); d *= 1 - smoothstep(.84, 1, max(abs(x), abs(y * 2 - 1))); d = max(d - bare * 1.6, (.56 - whole) * 1.5);
                float cover = smoothstep(0, .09, d) * power;          // a clear round edge: orange all round, the heart in the middle
                return float4(Ramp(.24 + d * .56 + n * .22) * cover, cover);
            }
            // The trail behind a ball: full at the ball, thinner and redder to its end, torn along its way. far: how many times longer than half its width, so long and short ones tear alike.
            float4 Tail(float x, float y, float seed, float t, float power, float far, float bare)
            {
                float n = Noise(float2(x * 1.5 + seed, y * far * .42 - t * 3.4)) * .6 + Noise(float2(x * 3.4 - seed, y * far * .95 - t * 6.4)) * .4 - .5;
                float bent = x + (Noise(float2(seed + y * far * .30 - t * 2.2, seed * 2.3)) - .5) * .9 * y, thick = pow(saturate(1 - y), .55);
                float d = (1 - abs(bent) / max(thick * .82, .001)) * .74 + n * (.40 + 1.7 * y) - .10 * y; d *= (1 - smoothstep(.78, 1, abs(x))) * (1 - smoothstep(.88, 1, y)); d -= bare * 1.6;
                float cover = smoothstep(-.02, .24, d) * (.92 - .20 * y) * power;
                return float4(Ramp(d * (.92 - .58 * y)) * cover, cover);
            }
            // Burnt ground, lying flat: soot in patches and embers in it. ring 0: a print; 1: only a band round an open middle, so it never looks like a hole. heat: 1 fresh .. 0 cold. Nothing here has a slope or a shaded edge.
            float4 Burnt(float x, float y, float seed, float heat, float cover, float ring)
            {
                float2 q = float2(x, y * 2 - 1); float r = length(q), t = _Time.y; q = q * lerp(1.7, 6.5, ring) + seed;
                float n = Noise(q * 1.3), fine = Noise(q * 3.7), e = ring > .5 ? abs(r - .82) / .18 : r;
                float soot = smoothstep(1.0, .40, e + (n - .5) * .75 + (fine - .5) * .3) * (1 - smoothstep(.92, 1, r)) * .66 * cover;
                float vein = 1 - abs(Noise(q * 2.3 + 7) * 2 - 1), glow = smoothstep(1.15 - .45 * heat, 1.25, vein + (fine - .5) * .4 + .45 * heat * smoothstep(.9, .1, e)) * soot * 1.5 * (.75 + .25 * sin(t * 5 + n * 20)) * smoothstep(0, .25, heat);
                // A ring burns along one ragged line that breaks into embers as it cools, with a few embers beside it: a net of glowing cracks would look like plates of lava again.
                if (ring > .5) glow = max(glow * .28, smoothstep(.42, .06, abs(r - .82 + (n - .5) * .16) / .18) * (.35 + .65 * smoothstep(.25, .6, Noise(q * 1.1 + float2(t * .9, -t * .7)))) * smoothstep(0, .6, heat) * smoothstep(.72 - .85 * heat, 1 - .85 * heat, fine * .6 + n * .4)) * cover;
                float3 c = float3(.016, .012, .013) * soot; float g = saturate(glow); return float4(c * (1 - g) + Ramp(.14 + .50 * heat * g) * g, soot + g * (1 - soot));
            }
            float4 Fume(float x, float y, float seed, float t, float power)
            {
                // One full puff with a scalloped top and a soft foot. It thins out from below as its strength goes, so a cloud of several has no holes that look like stones.
                float2 q = float2(x * 1.12, (y - .5) * 2.1); q.x += (Noise(float2(seed + y * 1.6 - t * .5, seed)) - .5) * .35;
                float n1 = Noise(q * 1.7 + float2(seed, seed * 1.7 - t * .7)), n2 = Noise(q * 3.9 + float2(-seed, -t * 1.1));
                float d = 1 - length(q) + (n1 * .65 + n2 * .35 - .5) * .75, top = smoothstep(-.7, .5, q.y);
                float cover = smoothstep(0, lerp(.75, .20, top), d) * (1 - smoothstep(.82, 1, max(abs(x), abs(y * 2 - 1)))) * .50 * power;
                return float4(lerp(float3(.026, .020, .022), float3(.150, .128, .130), smoothstep(-.35, .75, q.y + (n1 - .5) * 1.3)) * cover, cover);
            }
            half4 frag(V i) : SV_Target
            {
                float x = i.uv.x, y = i.uv.y, seed = i.kind.y, t = _Time.y * i.kind.z, power = i.two.x, kind = i.kind.x, bare = 1 - smoothstep(.80, 1.30, length(i.two.zw));
                if (kind < 1.5 || kind > 4.5)
                {
                    if (kind > 6.5) { if (_Impact > .5) return half4(0, 0, 0, 0); float4 b = Burnt(x, y, seed, i.kind.z, power, i.two.y); return Shine(b.rgb, b.a); }
                    float4 c = kind < .5 ? Flame(x, y, seed, t, power, i.two.y, bare) : kind < 1.5 ? Strip(x, y, seed, t, power, bare) : kind < 5.5 ? Ball(x, y, seed, t, power, i.two.y, bare) : Tail(x, y, seed, t, power, i.two.y, bare);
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
