// Cracked wet slabs: black sun mirrored as a red streak, puddles, hard shadows.
Shader "Game/Ground"
{
    Properties { _Near ("Near", Color) = (.12,.13,.17,1) _Far ("Far", Color) = (.36,.27,.33,1) }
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
            #include "Noise.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Near, _Far;
            CBUFFER_END
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.w); return o; }
            half4 frag(V i) : SV_Target
            {
                half s = smoothstep(.3, .6, GetMainLight(TransformWorldToShadowCoord(i.w)).shadowAttenuation);
                if (_Impact > .5) return half4(ImpactBack * .3 * s, 1);
                half3 c = lerp(_Near.rgb, _Far.rgb, smoothstep(1, 24, i.w.z));
                // Slabs with uneven edges.
                float2 at = i.w.xz + (Noise(i.w.xz * 1.7) - .5) * .22;
                float2 g = float2(at.x / 2.3 + .5 * fmod(abs(floor(at.y / 1.5)), 2), at.y / 1.5), f = abs(frac(g) - .5), a = fwidth(g);
                half near = saturate(1 - i.w.z / 16);
                c *= 1 + (Hash(floor(g) + 40) - .5) * .4;
                c *= 1 - .65 * near * max(smoothstep(.485 - a.x, .485, f.x), smoothstep(.48 - a.y, .48, f.y));
                half split = smoothstep(.03, .008, abs(Noise(i.w.xz * 1.3 + 20) - .5)) * step(.5, Noise(i.w.xz * .45));
                c *= 1 - split * .6 * near;
                // Puddles catch the red sky, most of all below the black sun (it stands left of the middle of the picture).
                half wet = smoothstep(.54, .58, Noise(i.w.xz * float2(.55, 1.1) + 3));
                float side = (i.w.x - _WorldSpaceCameraPos.x) / (i.w.z - _WorldSpaceCameraPos.z) + .075;
                half ripple = Noise(float2(i.w.x * 1.2, i.w.z * 7));
                c = lerp(c, half3(.055, .04, .06) + half3(.9, .07, .06) * exp(-abs(side) * 22) * smoothstep(.35, .7, ripple), wet * .75);
                c *= lerp(half3(.22, .22, .32), 1, s);
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
