// Shadows of the garden's things on the ground, thrown the same way as those of the figures (Toon.shader, pass Cast). Second material of the same mesh.
Shader "Game/Cast"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+30" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off ZWrite Off Blend DstColor Zero
            Stencil { Ref 16 ReadMask 16 WriteMask 16 Comp NotEqual Pass Replace }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            #include "Light.hlsl"
            struct V { float4 p : SV_POSITION; float up : TEXCOORD0; float3 w : TEXCOORD1; };
            V vert(float4 p : POSITION)
            {
                float3 w = TransformObjectToWorld(p.xyz); float y = clamp(w.y, 0, 1.7); float2 off = -_Sun.xz / max(_Sun.y, .3), away = (w.xz - _Strike.xz) * .4; off = lerp(off, away / max(1, length(away)), saturate(_Strike.w * 1.4)); w.xz += off * y; w.y = .010; V o; o.p = TransformWorldToHClip(w); o.up = y; o.w = w; return o;
            }
            // Where the sun throws real shadows only what is left under a cloud and in a lightning is painted.
            half4 frag(V i) : SV_Target { return half4(1 - (1 - half3(.44, .42, .56)) * lerp(1, .55, saturate(i.up / 1.7)) * max(_Real.x > .5 ? .30 * (1 - Open(i.w)) : .30 + .70 * Open(i.w) * saturate(dot(_SunTone.rgb, .9)), _Strike.w * .8), 1); }
            ENDHLSL
        }
    }
}
