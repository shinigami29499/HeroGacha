// Soft painted shadow under a fighter. Always faces the camera, so it costs one small quad and no shadow map.
Shader "Game/Blob"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+5" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V { float4 p : SV_POSITION; float2 q : TEXCOORD0; };
            V vert(float4 p : POSITION)
            {
                V o; o.q = p.xy * 2;
                float3 w = float3(UNITY_MATRIX_M._m03, .01, UNITY_MATRIX_M._m23);
                o.p = TransformWorldToHClip(w + float3(o.q.x * .5, 0, o.q.y * .32));
                return o;
            }
            half4 frag(V i) : SV_Target { return half4(.03, .03, .06, smoothstep(.78, .12, dot(i.q, i.q)) * .40); }
            ENDHLSL
        }
    }
}
