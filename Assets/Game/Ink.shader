// Burst of a hit: a torn ink splash with a red ring and a white heart. Age and shape come from Fx.
Shader "Game/Ink"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+10" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            float4 _Burst;                            // age 0..1, shape number, heavy 0 or 1
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0) { V o; o.p = TransformObjectToHClip(p.xyz); o.uv = uv * 2 - 1; return o; }
            half4 frag(V i) : SV_Target
            {
                float r = length(i.uv), a = atan2(i.uv.y, i.uv.x);
                // Round trip in angle, so the splash has no seam.
                float2 ring = float2(cos(a), sin(a));
                float n = Noise(ring * 5 + _Burst.y) * .55 + Noise(ring * 13 + _Burst.y * 3) * .45;
                float reach = .22 + pow(n, 3) * 2.1, age = _Burst.x;
                float hole = age * age * (.35 + n * .9);       // it tears open from inside
                float e = fwidth(r) + .01;
                half ink = smoothstep(reach + e, reach, r) * smoothstep(hole - e, hole, r);
                half red = smoothstep(reach * .62 + e, reach * .62, r), white = smoothstep(reach * .36 + e, reach * .36, r);
                half3 c = lerp(half3(.01, .006, .02), half3(1.3, .05, .07), red);
                c = lerp(c, half3(2, 1.8, 1.7), white * step(age, .55));
                return half4(_Impact > .5 ? (half3)red : c, ink * step(r, .98));
            }
            ENDHLSL
        }
    }
}
