// The spinning dome of the guard: hexagon plates of embers with runes. Lines and runes are solid, the plates between them clear, so she stays visible; the far half is drawn first.
// _Burst: how far it is up 0..1, shape, breaking apart 0..1, flash of a stopped blow 1..0. _HitAt: where the blow met it.
Shader "Game/Dome"
{
    Properties { _Side ("Side", Float) = 2 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull [_Side]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            float4 _Burst, _HitAt; half4 _Edge, _Core; float _Side;
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; float2 q : TEXCOORD1; };       // n: middle of the plate; uv: 0 in its middle .. 1 at its rim, own number; q: place on the plate
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float2 q : TEXCOORD1; float3 w : TEXCOORD2; float3 n : TEXCOORD3; };
            V vert(A i)
            {
                float own = i.uv.y, b = _Burst.z; float3 c = i.n, d = i.p.xyz - c;
                d *= smoothstep(0, 1, saturate(_Burst.x * 2.2 - (1 - c.y) * .8 - own * .4)) * (1 - b * b);
                float s, k; sincos(b * (3 + 7 * own), s, k); d.xy = float2(d.x * k - d.y * s, d.x * s + d.y * k);
                c *= 1 + b * (.18 + .55 * own); c.y -= b * b * .35 * own;
                V o; o.w = TransformObjectToWorld(c + d); o.p = TransformWorldToHClip(o.w); o.n = normalize(TransformObjectToWorldNormal(i.n)); o.uv = i.uv; o.q = i.q; return o;
            }
            float Bar(float2 p, float2 a, float2 b) { p -= a; b -= a; return length(p - b * saturate(dot(p, b) / dot(b, b))); }
            float Rune(float2 p, float own)
            {
                float r = frac(own * 7.31), t = frac(own * 13.7), g = abs(abs(p.x) + abs(p.y) - .20);                  // a diamond, a gate or a hook, each with strokes
                float d = r < .4 ? min(g, Bar(p, float2(0, -.20), float2(0, -.40))) : r < .7 ? min(min(Bar(p, float2(-.2, -.3), float2(-.2, .28)), Bar(p, float2(-.2, .28), float2(.2, .28))), Bar(p, float2(.2, .28), float2(.2, -.05)))
                                                                                            : min(Bar(p, float2(-.22, .1), float2(0, .34)), min(Bar(p, float2(0, .34), float2(.22, .1)), Bar(p, float2(0, .34), float2(0, -.32))));
                return min(d, t < .5 ? Bar(p, float2(-.10, -.08), float2(.12, -.14)) : Bar(p, float2(0, .05), float2(.14, -.12)));
            }
            half4 frag(V i) : SV_Target
            {
                float round_ = length(i.q), own = i.uv.y, d = max(i.uv.x, round_ + .07), e = fwidth(d) + .002, b = _Burst.z; half away = _Side > 1.5 ? 0 : 1;                                   // away: the half behind her
                float n = Noise(i.w.xy * 4 + i.w.z * 3 + own * 20), face = abs(dot(normalize(i.n), float3(0, 0, 1))), rim = smoothstep(.42, .12, face);
                float near = _Burst.w * _Burst.w * smoothstep(.85, .1, distance(i.w, _HitAt.xyz)), wave = _Burst.w * smoothstep(.16, 0, abs(distance(i.w, _HitAt.xyz) - (1 - _Burst.w) * 2.6));
                half3 deep = _Edge.rgb * .34 + half3(.03, .0, .0);
                half frame = smoothstep(.89 - e, .89 + e, d + (n - .5) * .05), glow = smoothstep(.72 - e, .72 + e, d + (n - .5) * .12);
                half rune = frac(own * 3.77) > .28 ? smoothstep(.045 + .02, .045, Rune(i.q, own)) : 0, inner = smoothstep(.03, .015, abs(d - .66)) * step(.28, frac(own * 3.77));
                half3 c = lerp(deep, _Edge.rgb * (n > .5 ? .62 : .42), glow); half a = lerp(away > .5 ? .62 : .10, away > .5 ? .8 : .20, glow);
                a = max(a, rim * .85); c = lerp(c, _Edge.rgb * .8, rim * .6);
                half line_ = max(frame, max(rune * (away > .5 ? 1 : .8), inner * (away > .5 ? .8 : 0))); half3 bright = lerp(_Core.rgb, _Core.rgb + .7, frame * step(.93, d));
                c = lerp(c, bright * (away > .5 ? .55 : 1), line_); a = max(a, line_ * (away > .5 ? .8 : 1));
                half hot = saturate(near * 1.3) + wave; c = lerp(c, _Core.rgb + .9, step(.70, hot)); c = lerp(c, _Core.rgb, step(.25, hot) * step(hot, .70) * (1 - line_)); a = max(a, step(.25, hot) * .85);
                clip(.95 - round_); clip(1.02 - b - n * b); a = max(a, step(.05, b) * .9);                                        // broken plates are solid and eaten away
                return half4(lerp(c, 1, _Impact) * a, a);
            }
            ENDHLSL
        }
    }
}
