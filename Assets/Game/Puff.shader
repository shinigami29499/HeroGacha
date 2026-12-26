// Drawn dust: a round soft cloud in two tones, warm like the stage.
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
                float2 q = i.uv * 2 - 1; float r = length(q) + (Noise(i.uv * 3 + i.c.r * 40) - .5) * .5;
                half a = smoothstep(0, .3, .82 - r - (1 - i.c.a) * .5) * i.c.a;
                return half4(lerp(half3(.30, .23, .23), half3(.72, .60, .54), smoothstep(-.5, .6, q.y - q.x * .3)), a * .6);
            }
            ENDHLSL
        }
    }
}
