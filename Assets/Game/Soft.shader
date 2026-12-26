// Lays the picture of the ghost trail over the stage, beside the figures and never on them.
Shader "Game/Soft"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off ZTest Always Cull Off
            Stencil { Ref 8 ReadMask 8 Comp NotEqual }
            HLSLPROGRAM
            #pragma vertex lay
            #pragma fragment show
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float _Impact;
            TEXTURE2D(_Shades);
            float4 lay(float4 p : POSITION) : SV_POSITION { return float4(p.xy * 2, .5, 1); }
            half4 show(float4 p : SV_POSITION) : SV_Target { return SAMPLE_TEXTURE2D_LOD(_Shades, sampler_LinearClamp, GetNormalizedScreenSpaceUV(p), 0) * (1 - _Impact); }      // not in the red picture of a heavy hit
            ENDHLSL
        }
    }
}
