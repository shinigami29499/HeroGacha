// Swings and thrusts (Slashes.cs), all in one draw. a: x along, 0 tail .. 1 head, y across, -1 .. 1, z kind (0 swing, 1 thrust, 2 ripple), w age 0..1; b: x how far it has come apart, y own number, z look (0 fire, 1 water), w swing and thrust: length by width, not used by the ripple.
// One large shape with a bright edge in front, two clear steps behind it. It ends in strands along its way: first the tail and the inside, the outer edge last.
Shader "Game/Slash"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+55" }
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
            struct A { float3 p : POSITION; float4 a : TEXCOORD0; float4 b : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; float4 a : TEXCOORD0; float4 b : TEXCOORD1; float high : TEXCOORD2; };
            V vert(A i) { V o; float3 at = TransformObjectToWorld(i.p); o.p = TransformWorldToHClip(at); o.a = i.a; o.b = i.b; o.high = at.y; return o; }
            // BEGIN PAINT
            // Fine threads along the way, long in x and narrow in y.
            float Strands(float x, float y, float own, float run) { return .62 * Noise(float2(x * 2.2 - run, y * 5.0 + own)) + .38 * Noise(float2(x * 5.0 - run * 1.7, y * 13.0 + own * 3.0)); }
            half4 Paint(float2 p, float kind, float t, float gone, float own, float look, float more, float high)
            {
                float water = step(.5, look), w = max(fwidth(p.y), 1e-4) * 1.2; half3 low, mid, top, white, ink;
                if (look > .5) { low = half3(.095, .175, .310); mid = half3(.250, .430, .680); top = half3(.700, .930, 1.130); white = half3(1.45, 1.58, 1.66); ink = half3(.020, .046, .090); }
                else { low = half3(.70, .040, .004); mid = half3(1.30, .25, .008); top = half3(1.70, .72, .040); white = half3(2.30, 1.75, .70);          // the colours of Blaze.shader, so crescent and ball are one fire
                       ink = half3(.30, .015, .008); }

                if (kind > 1.5)          // the ripple: x how thick it is here, y across the band; never quite closed
                {
                    float in_ = p.x - abs(p.y), sum = smoothstep(-w * .5, w, in_) * step(.05, p.x); half3 c = lerp(mid, white, smoothstep(.2, .6, in_ / max(p.x, .05))); return half4(c * sum, sum * .9);
                }

                float x = p.x, y = p.y, run = t * 1.6, n = Strands(x * more * .30, y, own, run), outer, thick, inner, edge;
                if (kind < .5) { outer = .30; thick = 1.18 * pow(saturate(x), .85) * pow(saturate(1.0 - x), .42) * 1.45; }          // the crescent: both ends sharp, thickest behind the head
                else { thick = pow(saturate(x), 1.25) * pow(saturate(1.0 - x), .42) * 2.35; outer = thick * .5; }               // the thrust: a long drop, thickest near the point
                thick *= .74 * (1.0 - .45 * gone); if (kind > .5) outer = thick * .5; inner = outer - thick;

                // The outer edge: a little restless, in fire more so.
                float wave = Noise(float2(x * more * 1.3 - run * 3.0, own + 7.0)) - .5; outer += wave * lerp(.17, .07, water) * smoothstep(.02, .3, thick);
                // The inner side is drawn out into strands, the more the older.
                float back = kind < .5 ? outer - y : abs(y) * 1.6, lick = Noise(float2(x * lerp(max(more, 4.2) * 2.6, more * 2.3, water) + back * 2.1 + run * 2.2, own * 5.0 + y * .7)); lick = lick * lick * 1.75 - .30;          // in fire tongues stream off the inner side and lie back
                float torn = lerp(-lick * .98, (n - .42) * .46, water) * (.60 + lerp(.35, .9, water) * gone) * smoothstep(1.02, .60, x); inner += torn * smoothstep(.02, .4, thick);
                float d = kind > .5 && water < .5 ? 9.0 : min(outer - y, y - inner); if (kind > .5)
                {
                    // A kick straight ahead: broad at the heel, tongues on both sides that lie back and run out thin towards the hip.
                    float notch = Noise(float2(x * more * 1.5 + abs(y) * 2.6 + run * 2.4, own * 5.0 + step(0.0, y) * 17.0)); notch = smoothstep(.34, .72, notch) * smoothstep(.98, .72, x) * (.62 + .25 * gone);          // cuts only into the edge, the body stays whole
                    d = min(d, lerp(thick * .5 * (1.35 - notch) - abs(y), thick * .5 - abs(y) + torn * .35 * smoothstep(.02, .4, thick), water));
                }
                float deep = saturate((outer - y) / max(lerp(outer - inner, thick, water), .02));          // 0 at the outer edge, 1 at the inner one
                if (kind > .5) deep = saturate(abs(y) / max(thick * .5, .02));

                // It comes apart along the strands: tail and inside first.
                float hold = kind < .5 ? smoothstep(.0, .75, deep) : smoothstep(.1, .9, deep), eat = gone * (.72 + .45 * (1.0 - x) + .50 * hold) - .16; d -= max(0.0, eat - n) * .80 * smoothstep(0.0, .25, gone);
                float soft_ = lerp(.13, 0.0, water), full = smoothstep(-w * .5, w + soft_, d) * (1.0 - smoothstep(.86, 1.0, t));          // fire has no hard edge

                // Two clear steps behind a bright edge.
                float heat = 1.0 - deep * (1.05 + .25 * gone) + (1.0 - water) * .04 + (n - .5) * .55 - .35 * gone + .10 * x - (1.0 - water) * step(.5, kind) * saturate(.80 - x) * 1.25; float soft = max(fwidth(heat) * .8, .035);
                half3 c = lerp(low, mid, smoothstep(.22 - soft, .22 + soft, heat)); c = lerp(c, top, smoothstep(.60 - soft, .60 + soft, heat)); c = lerp(c, white, smoothstep(.84 - soft, .84 + soft, heat) * (1.0 - .8 * gone));
                c = lerp(c, ink, Drawn(d, high, saturate(1.0 - water + smoothstep(.75, 1.0, x) + gone * .6)));          // only water is drawn with a line
                half4 o = half4(c * full, full * lerp(.86, .92, water));

                // What flies off the outer edge: drops of water, sparks of fire. One in every cell along the way, the later the farther out.
                if (kind < .5)
                {
                    float many = floor(more * 2.6), cell = floor(x * many), a = Hash(float2(cell, own)), b = Hash(float2(own + 3.0, cell)), s = saturate((t - .10 - .25 * a) / .62), far = outer + (.10 + .62 * b) * (1.0 - (1.0 - s) * (1.0 - s));
                    float2 q = float2((frac(x * many) - .5 - (a - .5) * .5) * more / many * lerp(.38 + .5 * a, 1.0, water), y - far); float fat = (.020 + .085 * b * b) * sin(3.1416 * saturate(s * 1.02)) * step(.52, a + b * .4) * smoothstep(.08, .3, x), in_ = fat - length(q), k = smoothstep(-w * .5, w, in_) * step(.004, fat);
                    o = half4(lerp(o.rgb, lerp(top, white, smoothstep(.2, .7, in_ / max(fat, .001))) * k, k), max(o.a, k));
                }
                return o;
            }
            // END PAINT
            half4 frag(V i) : SV_Target { half4 c = Paint(i.a.xy, i.a.z, i.a.w, i.b.x, i.b.y, i.b.z, i.b.w, i.high); clip(c.a - .004); return Shine(c.rgb, c.a); }
            ENDHLSL
        }
    }
}
