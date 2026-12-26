// Drawn dust: a round cloud with a hard uneven edge that is eaten from below.
Shader "Game/Puff"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-5" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0, half4 c : COLOR) { V o; o.p = TransformObjectToHClip(p.xyz); o.uv = uv; o.c = c; return o; }
            half4 frag(V i) : SV_Target
            {
                float2 q = i.uv * 2 - 1; float r = length(q) + (Noise(i.uv * 5 + i.c.r * 40) - .5) * .45;
                clip(.8 - r - (1 - i.c.a) * .8);
                return half4(lerp(half3(.42, .44, .5), half3(.78, .8, .85), smoothstep(-.1, .1, q.y + .15 - q.x * .3)), .85);
            }
            ENDHLSL
        }
    }
}
