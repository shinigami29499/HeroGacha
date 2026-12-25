// Additive light for sparks, trails and flashes: soft edges from the texture coordinate.
Shader "Game/Glow"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            V vert(A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; o.c = i.c; return o; }
            half4 frag(V i) : SV_Target
            {
                half2 e = 1 - abs(i.uv * 2 - 1);
                half a = saturate(e.y * 1.6) * saturate(e.x * 4) * i.c.a;
                return half4(i.c.rgb * a * 1.6 + a * a * .5, 1);
            }
            ENDHLSL
        }
    }
}
