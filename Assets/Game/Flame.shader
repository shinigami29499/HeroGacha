// Drawn fire: three plain colours with hard licking edges. It turns to the camera. uv 0..1, colour red: shape of its own; _Smoke: drifting haze instead.
Shader "Game/Flame"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="Geometry+3" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Stage.hlsl"
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half own : TEXCOORD1; float3 w : TEXCOORD2; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0, half4 c : COLOR) { V o; o.w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.w); o.uv = uv; o.own = c.r * 37; return o; }
            half4 frag(V i) : SV_Target
            {
                float t = floor(_Time.y * 14) / 14; float2 q = i.uv;                     // drawn on steps, like the figures
                q.x += (Noise(float2(i.own, q.y * 3 - t * 2.4)) - .5) * .7 * q.y;
                float heat = (1 - abs(q.x * 2 - 1) * (1.05 + q.y * .9)) * 1.25 - q.y * .95 + (Noise(float2(q.x * 5 + i.own, q.y * 3.5 - t * 3.2)) - .5) * 1.1 * (q.y + .15);
                clip(heat - .16);
                half3 c = heat > .72 ? half3(2.1, 1.75, .9) : heat > .42 ? half3(1.9, .92, .16) : half3(1.25, .24, .05);
                return half4(_Impact > .5 ? 1 : c, 1);
            }
            ENDHLSL
        }
    }
}
