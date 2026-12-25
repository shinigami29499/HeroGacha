// Stone floor for the side view: big tiles, light from the low sun toward the horizon, toon shadows.
Shader "Game/Ground"
{
    Properties { _Near ("Near", Color) = (.24,.2,.38,1) _Far ("Far", Color) = (.95,.55,.5,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Near, _Far;
            CBUFFER_END
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.w); return o; }
            half4 frag(V i) : SV_Target
            {
                half3 c = lerp(_Near.rgb, _Far.rgb, smoothstep(-2, 16, i.w.z));
                float2 g = float2(i.w.x / 1.7 + .5 * fmod(abs(floor(i.w.z / 1.1)), 2), i.w.z / 1.1), f = abs(frac(g) - .5), a = fwidth(g);
                float2 cell = floor(g);
                c *= 1 + (frac(sin(dot(cell, float2(12.9, 78.2))) * 43758.5) - .5) * .12;
                float gap = max(smoothstep(.5 - .012 - a.x, .5 - .012, f.x), smoothstep(.5 - .018 - a.y, .5 - .018, f.y));
                c *= 1 - gap * .3 * saturate(1 - i.w.z / 14);
                half s = smoothstep(.3, .6, GetMainLight(TransformWorldToShadowCoord(i.w)).shadowAttenuation);
                c *= lerp(half3(.5, .45, .7), 1, s);
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
