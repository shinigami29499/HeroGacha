// Shield of the guard and the ring of a stopped blow. Painted, with torn edges, like the hit splash.
Shader "Game/Guard"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+5" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            float4 _Burst; half4 _Edge;       // shield: how far it is up, shape, flash of a hit, 0. ring: age, shape, 0, 1. stars: turn, 0, 0, 2
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0) { V o; o.p = TransformObjectToHClip(p.xyz); o.uv = uv * 2 - 1; return o; }
            half4 frag(V i) : SV_Target
            {
                float2 dir = normalize(i.uv + 1e-5);
                float r = length(i.uv), torn = Noise(dir * 6 + _Burst.y), e = fwidth(r) + .004;
                half bow_ = 0, fill = 0;
                if (_Burst.w > 1.5)
                {
                    // Stunned: three stars circle over the head, seen from slightly above.
                    for (int k = 0; k < 3; k++)
                    {
                        float a = _Burst.x + k * 2.094;
                        float2 q = abs(i.uv - float2(cos(a) * .55, sin(a) * .16)) / (.42 - .1 * sin(a));
                        bow_ = max(bow_, smoothstep(1, .8, pow(q.x + .001, .55) + pow(q.y + .001, .55)));
                    }
                }
                else if (_Burst.w > .5)
                {
                    float age = _Burst.x, at = .25 + .68 * sqrt(age), wide = .085 * (1 - age) * (.35 + torn);
                    bow_ = smoothstep(wide + e, wide, abs(r - at));
                }
                else
                {
                    // A bow in front of her: thickest in the middle, pointed at both ends.
                    float turn = abs(atan2(i.uv.y, i.uv.x)) / (1.15 * _Burst.x + .01), bow = saturate(1 - turn * turn);
                    float wide = (.035 + .07 * _Burst.z) * bow * (.7 + torn * .6);
                    bow_ = smoothstep(wide + e, wide, abs(r - .8)) * step(turn, 1);
                    fill = smoothstep(.3, .8, r) * step(r, .8) * bow * (.2 + .55 * _Burst.z);
                    // On a hit, waves run over it.
                    fill *= 1 + _Burst.z * step(.5, frac(r * 7 + _Burst.z * 3 + torn * .4));
                }
                half a = saturate(bow_ + fill) * _Edge.a * (1 - _Impact);
                half white = _Burst.w > .5 ? .25 : .6;
                return half4(lerp(_Edge.rgb, 1.4, bow_ * white) * a, a * lerp(.45, 1, bow_));
            }
            ENDHLSL
        }
    }
}
