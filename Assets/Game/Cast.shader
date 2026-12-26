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
            half _Impact;
            float4 vert(float4 p : POSITION) : SV_POSITION
            {
                float3 w = TransformObjectToWorld(p.xyz); float y = clamp(w.y, 0, 1.7); w.x -= y * .42; w.z += y * .55; w.y = .010; return TransformWorldToHClip(w);
            }
            half4 frag() : SV_Target { return half4(lerp(half3(.50, .44, .56), 1, _Impact), 1); }
            ENDHLSL
        }
    }
}
