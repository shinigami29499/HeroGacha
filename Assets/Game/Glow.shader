// Sparks, embers and speed lines: small drawn slivers in two plain colours. uv.x above 1.5: the dark edge around a healing cross (Fx.Cross).
Shader "Game/Glow"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Ink.hlsl"
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            V vert(A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; o.c = i.c; return o; }
            half4 frag(V i) : SV_Target
            {
                if (i.uv.x > 1.5) return half4(InkLeaf, 1); float2 q = i.uv * 2 - 1;
                half a = i.c.a * exp(-q.y * q.y * 5) * pow(saturate(1 - q.x * q.x), 2) * saturate(3 - 3 * abs(q.y)); clip(a - .22);
                return Shine(a > .62 ? i.c.rgb * 1.2 + .8 : i.c.rgb * 1.25, 1);
            }
            ENDHLSL
        }
    }
}
