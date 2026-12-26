// Splinters of the floor: plain facets, dark on top, lit by the fire from below, glowing while they are fresh.
Shader "Game/Rock"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+20" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; half4 c : COLOR; };
            V vert(float4 p : POSITION, float3 n : NORMAL, half4 c : COLOR) { V o; o.p = TransformObjectToHClip(p.xyz); o.n = TransformObjectToWorldNormal(n); o.c = c; return o; }
            half4 frag(V i) : SV_Target
            {
                half up = normalize(i.n).y;
                half3 c = lerp(half3(.10, .075, .075), half3(.36, .27, .23), step(.25, up));
                return half4(lerp(c, i.c.rgb, step(up, -.15) * i.c.a), 1);
            }
            ENDHLSL
        }
    }
}
