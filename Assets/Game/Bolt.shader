// A far lightning: a pale line with a soft violet glow. uv.x across the line, colour alpha: how bright.
Shader "Game/Bolt"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+40" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0, half4 c : COLOR) { V o; o.p = TransformObjectToHClip(p.xyz); o.uv = uv; o.c = c; return o; }
            half4 frag(V i) : SV_Target { float r = abs(i.uv.y * 2 - 1); return half4((half3(.30, .34, .85) * exp(-r * r * 7) * .5 + half3(.95, 1.0, 1.25) * smoothstep(.20, .06, r)) * i.c.a * smoothstep(1, .8, r), 1); }
            ENDHLSL
        }
    }
}
