// Slow warm smoke between the depths of the arena, lit from the lava below.
Shader "Game/Haze"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-400" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Stage.hlsl"
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 w : TEXCOORD1; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0) { V o; o.w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.w); o.uv = uv; return o; }
            half4 frag(V i) : SV_Target
            {
                float n = Noise(float2(i.w.x * .32 + SKY_CLOCK * .12, i.w.y * .7 - SKY_CLOCK * .16));
                half a = saturate((1 - i.uv.y) * 1.25 - .15 + (n - .5) * .8) * smoothstep(1, .7, i.uv.y);
                return half4(Air(lerp(half3(.40, .19, .24), half3(.95, .42, .22), (1 - i.uv.y) * (1 - i.uv.y)), i.w), a * .55);
            }
            ENDHLSL
        }
    }
}
