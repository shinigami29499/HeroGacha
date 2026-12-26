// Painted smear of a fast hand or foot: white core, coloured torn edge, eaten away from its tail.
Shader "Game/Smear"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest Always Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            float4 _Burst; half4 _Edge;               // x: age 0..1, y: random shape
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0) { V o; o.p = TransformWorldToHClip(p.xyz); o.uv = uv; return o; }
            half4 frag(V i) : SV_Target
            {
                float torn = Noise(float2(i.uv.x * 3 + _Burst.y, i.uv.y * 9)), side = abs(i.uv.y * 2 - 1);
                float left = i.uv.x - _Burst.x * 1.25 - torn * .4 * (1 - i.uv.x);          // what the brush has not lost yet
                clip(min(left, 1 - side - torn * .25));
                half core = smoothstep(.62, .5, side + torn * .25) * smoothstep(.05, .25, left);
                return half4(lerp(_Edge.rgb, 1.15, core), 1);
            }
            ENDHLSL
        }
    }
}
