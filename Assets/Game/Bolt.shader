// A far lightning: a pale line with a soft violet glow and a thin deep blue edge (Ink.hlsl), so that it also stands out before a bright sky or snow. uv.x across the line, colour alpha: how bright.
Shader "Game/Bolt"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+40" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Ink.hlsl"
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0, half4 c : COLOR) { V o; o.p = TransformObjectToHClip(p.xyz); o.uv = uv; o.c = c; return o; }
            half4 frag(V i) : SV_Target { float r = abs(i.uv.y * 2 - 1); half3 c = half3(.20, .22, .95) * exp(-r * r * 6) * .34 + half3(.42, .55, 1.6) * exp(-r * r * 60) * .9 + half3(1.5, 1.6, 1.9) * smoothstep(.11, .04, r); half shine = i.c.a * i.c.a * smoothstep(1, .75, r), ink = smoothstep(.10, .15, r) * smoothstep(.27, .19, r) * i.c.a * .75; return half4(c * shine * (1 - ink) + InkCold * ink, ink); }
            ENDHLSL
        }
    }
}
