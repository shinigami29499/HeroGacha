// Painted smear of a fast hand or foot: glowing core, colour towards a soft streaky edge, eaten away from its tail.
Shader "Game/Smear"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off ZTest Always Cull Off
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
                float x = i.uv.x, side = abs(i.uv.y * 2 - 1), hair = Noise(float2(x * 2.2 + _Burst.y, i.uv.y * 8)), left = x - _Burst.x * 1.2 - hair * .45 * (1 - x);
                half a = smoothstep(1, .45, side + hair * .55 * (1.1 - x)) * smoothstep(0, .3, left) * smoothstep(1, .93, x);
                half heat = a * (.35 + x * .8) * (1 - side * .75) * (1.1 - _Burst.x);
                clip(a - .3);              // plain colours with hard edges, like the solid effects
                half3 c = heat > .74 ? 1.8 : heat > .46 ? _Edge.rgb * 1.2 + half3(.45, .32, .05) : heat > .22 ? _Edge.rgb : _Edge.rgb * .12;
                return half4(c * (1 - _Impact * .5), 1);
            }
            ENDHLSL
        }
    }
}
