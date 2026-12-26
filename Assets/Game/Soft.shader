// The shades as a soft picture. Pass 0 and 1: blur sideways and upwards. Pass 2: laid over the stage, under every figure.
Shader "Game/Soft"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        float _Impact;
        TEXTURE2D(_Shades); float4 _Shades_TexelSize;
        struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
        V full(uint id : SV_VertexID)
        {
            V o; o.uv = float2((id << 1) & 2, id & 2); o.p = float4(o.uv * 2 - 1, 0, 1);
            #if UNITY_UV_STARTS_AT_TOP
            o.p.y = -o.p.y;
            #endif
            return o;
        }
        half4 blur(float2 uv, float2 way)
        {
            half4 c = 0; half all = 0;
            for (int i = -4; i <= 4; i++) { half w = exp(-i * i / 7.0); c += w * SAMPLE_TEXTURE2D_LOD(_Shades, sampler_LinearClamp, uv + way * i * _Shades_TexelSize.xy, 0); all += w; }
            return c / all;
        }
        half4 sideways(V i) : SV_Target { return blur(i.uv, float2(.75, 0)); }
        half4 upwards(V i) : SV_Target { return blur(i.uv, float2(0, .75)); }
        V lay(float4 p : POSITION) { V o; o.p = float4(p.xy * 2, .5, 1); o.uv = 0; return o; }
        half4 show(V i) : SV_Target { return SAMPLE_TEXTURE2D_LOD(_Shades, sampler_LinearClamp, GetNormalizedScreenSpaceUV(i.p), 0) * (1 - _Impact); }      // not in the red picture of a heavy hit
        ENDHLSL
        Pass { Name "Sideways" Tags { "LightMode"="Off" } ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex full
            #pragma fragment sideways
            ENDHLSL }
        Pass { Name "Upwards" Tags { "LightMode"="Off" } ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex full
            #pragma fragment upwards
            ENDHLSL }
        Pass { Name "Lay" Tags { "LightMode"="UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off ZTest Always Cull Off
            Stencil { Ref 8 ReadMask 8 Comp NotEqual }
            HLSLPROGRAM
            #pragma vertex lay
            #pragma fragment show
            ENDHLSL }
    }
}
