// Glow, embers and sparks of Last Ember (Kindle.cs): soft round spots of light, laid over the picture. uv: -1 to 1 across the spot; colour: tone, a = how strong.
Shader "Game/Kindle"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            struct V { float4 p : SV_POSITION; half2 uv : TEXCOORD0; half4 c : COLOR; };
            V vert(A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; o.c = i.c; return o; }
            half4 frag(V i) : SV_Target { half m = saturate(1 - dot(i.uv, i.uv)); return half4(i.c.rgb * (m * m * i.c.a), 0); }
            ENDHLSL
        }
    }
}
