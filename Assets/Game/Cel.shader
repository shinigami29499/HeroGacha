// Effects as round, dense bodies in the room: colour flows softly from white heat to deep red, fine streaks run along the movement, edges melt away.
// _Burst: age 0..1, shape, kind (0 arc of a blow, 1 splash, 2 ring, 3 fire column, 4 feathers of the phoenix, 5 ribbon of wind, 6 plain body, 7 flames along an edge, 8 flash), extra (arc: 1 = flies as a whole; ribbon: how hot; feathers: how far shown)
Shader "Game/Cel"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+20" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            float4 _Burst; half4 _Edge, _Core;
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; float3 to : TEXCOORD2; };
            float Flow(float2 p) { return Noise(p) * .55 + Noise(p.yx * 2.03 + 7.7) * .29 + Noise(p * 4.1 + 3.1) * .16; }
            V vert(float4 p : POSITION, float3 n : NORMAL, float2 uv : TEXCOORD0)
            {
                V o; float a = _Burst.x, s = _Burst.y, kind = _Burst.z;
                if (kind > 2.5 && kind < 3.5)
                {
                    float2 w = float2(sin(uv.x * 6.2832), cos(uv.x * 6.2832)) * 1.3 + s; float swell = Noise(w + float2(0, uv.y * 2.6 - a * 5)) - .45;
                    p.xz *= 1 + swell * 1.1 * saturate(uv.y * 4 + .3); p.x += (Noise(float2(s + 9, uv.y * 2.2 - a * 4)) - .5) * .6 * uv.y; p.y *= smoothstep(0, .25, a) * .75 + .35 * a;
                }
                float3 w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(w); o.uv = uv; o.n = TransformObjectToWorldNormal(n); o.to = GetWorldSpaceViewDir(w); return o;
            }
            // heat 0..1: deep, plain colour, orange, warm, white
            half3 Heat(float h)
            {
                half3 mid = lerp(_Edge.rgb, _Core.rgb, .45), c = lerp(_Edge.rgb * .38, _Edge.rgb, smoothstep(.02, .24, h));
                c = lerp(c, mid, smoothstep(.30, .46, h)); c = lerp(c, _Core.rgb, smoothstep(.52, .66, h)); return lerp(c, _Core.rgb * .5 + 1.35, smoothstep(.74, .92, h));
            }
            half4 frag(V i) : SV_Target
            {
                float a = _Burst.x, x = i.uv.x, y = i.uv.y, s = _Burst.y, kind = _Burst.z, h, m; float face = abs(dot(normalize(i.n), normalize(i.to)));
                if (kind < .5)
                {
                    float hair = Noise(float2(x * 1.6 + s, y * 13 + s)) * .6 + Noise(float2(x * 2.6 - s, y * 31)) * .4, tail = lerp(a * 1.25 - .15, a * a * .9 - .35, _Burst.w);
                    float body = smoothstep(tail, tail + .55, x + (hair - .5) * .45 * (1.15 - x)), front = 1 - smoothstep(.965, 1, x);
                    m = body * front * smoothstep(0, .62, y - (1 - x) * .25 * hair) * (1 - smoothstep(.94, 1, y)) * lerp(smoothstep(.25, .75, hair) * 1.1, 1, y * y * y); m *= 1 - smoothstep(.72, 1, a);
                    h = saturate(pow(y, 2.6) * (.58 + .5 * x) + (hair - .5) * .5 + .14 - a * .25);
                }
                else if (kind < 1.5)
                {
                    // petals of flame shoot out and are eaten up from their roots
                    float n = Flow(float2(x * 1.6 + s, y * 2.2 - a * 2)), hair = Noise(float2(x * 9, y * 1.6 - a * 3 + s)), side = abs(x - .5) * 2, tip = sqrt(saturate(a * 4 + .35)), root = a * a * 1.35 - .12;
                    m = smoothstep(0, .30, tip - y + (n - .5) * .3) * smoothstep(root, root + .35, y + .12 + (hair - .5) * .5) * (1 - smoothstep(.55, 1, side + (n - .5) * .3)) * (1 - smoothstep(.7, 1, a));
                    h = saturate(1.12 - y * .72 - side * .35 + (hair - .5) * .5 - a * .35);
                }
                else if (kind < 2.5)
                {
                    float w = x * 6.2832, n = Flow(float2(cos(w), sin(w)) * 2.2 + s), line_ = Noise(float2(cos(w), sin(w)) * 5 + float2(s, y * 7));
                    m = sin(saturate(y) * 3.1416); m = smoothstep(a * .55, a * .55 + .45, m * (.65 + .6 * n)) * (.55 + .45 * line_) * (1 - smoothstep(.55, 1, a)); h = saturate(m * .85 + .15 - a * .2);
                }
                else if (kind < 3.5)
                {
                    float2 w = float2(sin(x * 6.2832), cos(x * 6.2832)) * 1.6 + s; float n = Flow(w + float2(0, y * 3 - a * 6)), thin = Noise(w * 3 + float2(0, y * 5 - a * 11));
                    h = 1.12 - y * .85 - a * a * 1.1 + (n - .5) * 1.3 * (.35 + y) + (thin - .5) * .25; m = smoothstep(.10, .34, h) * smoothstep(.05, .45, face); h = saturate(h * (.55 + .5 * face));
                }
                else if (kind < 4.5)
                {
                    float n = Flow(float2(x * 2 + s, y * 3 - _Time.y * 3)), out_ = saturate(a * 3.2 - 2.2), side = abs(x - .5) * 2, barb = Noise(float2((y * 2.2 + side * .9) * 9, side * 1.3 + s));
                    m = smoothstep(0, .16, saturate(a * 7) * 1.3 - y * (1 - _Burst.w) + _Burst.w) * smoothstep(0, .3, n + 1.05 - y * .35 - out_ * 1.7) * (1 - smoothstep(.72, 1, side + (barb - .5) * .25)) * (1 - smoothstep(.86, 1, y));
                    h = saturate(1.10 - y * .80 - side * .34 + (n - .5) * .35 + (barb - .5) * .18 + .12 * (1 - smoothstep(0, .12, side)));
                }
                else if (kind < 5.5)
                {
                    float w = x * 6.2832, n = Noise(float2(cos(w), sin(w)) * 2.4 + float2(s, y * 9)); float ends = smoothstep(0, .35, x) * (1 - smoothstep(.55, .75, x));
                    m = ends * sin(y * 3.1416) * smoothstep(.2, .7, n + a * .4) * a; h = saturate(.35 + n * .5 + _Burst.w * .5);
                }
                else if (kind < 6.5) { float turn = dot(normalize(i.n), normalize(float3(.5, .62, -.6))) * .5 + .5; h = .30 + .55 * smoothstep(.25, .9, turn); m = 1; }
                else if (kind < 7.5)
                {
                    float n = Flow(float2(x * 9 + s, y * .9 - _Time.y * 2.1)), high = saturate((n * 2 - .55)) * a; m = smoothstep(0, .16, high - y) ; h = saturate((high - y) / max(high, .001) * 1.05);
                }
                else
                {
                    float2 d = i.uv * 2 - 1; float r = length(d), ray = exp(-abs(d.x) * 26) * exp(-abs(d.y) * 2.6) + exp(-abs(d.y) * 26) * exp(-abs(d.x) * 2.6);
                    float left = (1 - a) * (1 - a); m = (exp(-r * r * 9) * .8 + ray * _Burst.w) * left * smoothstep(1, .7, r); h = saturate(m * 1.5 + .2); half3 c = Heat(h) * m; return half4(lerp(c, m, _Impact), m * .55);
                }
                m = saturate(m); return half4(lerp(Heat(h), 1, _Impact) * m, m);
            }
            ENDHLSL
        }
    }
}
