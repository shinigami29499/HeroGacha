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
            struct V { float4 p : SV_POSITION; float up : TEXCOORD0; };
            V vert(float4 p : POSITION)
            {
                float3 w = TransformObjectToWorld(p.xyz); float y = clamp(w.y, 0, 1.7); w.x -= y * .42; w.z += y * .55; w.y = .010; V o; o.p = TransformWorldToHClip(w); o.up = y; return o;
            }
            half4 frag(V i) : SV_Target { return half4(1 - (1 - half3(.44, .42, .56)) * lerp(1, .55, saturate(i.up / 1.7)) * lerp(.45, 1, _Air.x), 1); }
            ENDHLSL
        }
    }
}
