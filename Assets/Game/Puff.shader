// Round balls of smoke and fire: light and shadow in plain colours, a dark edge, boiling outline; they are eaten away at the end. Colour alpha: life left; _Heat: starts as fire.
Shader "Game/Puff"
{
    Properties { _Heat ("Fire", Range(0,1)) = 0 _Lump ("Lumps, metres", Float) = .06 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            half _Heat, _Lump;
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float3 w : TEXCOORD1; half4 c : COLOR; };
            V vert(float4 p : POSITION, float3 n : NORMAL, half4 c : COLOR)
            {
                V o; o.w = TransformObjectToWorld(p.xyz); o.n = normalize(TransformObjectToWorldNormal(n));
                o.w += o.n * (abs(Noise(o.n.xy * 2.6 + o.n.z * 1.9 + floor(o.w.z * 2)) - .5) * 2.4 - .5) * _Lump; o.p = TransformWorldToHClip(o.w); o.c = c; return o;
            }
            half4 frag(V i) : SV_Target
            {
                float3 n = normalize(i.n); float s = Noise(i.w.xy * 5.5 + i.w.z * 4), old = 1 - i.c.a;
                clip(s * .9 + .30 - old * 1.35);
                float turn = dot(n, float3(.5, .62, -.6)) + (s - .5) * .5;
                half3 smoke = i.c.rgb * (turn > .35 ? 1 : turn > -.1 ? .62 : .34);
                float hot = saturate(1 - old * 2.1) + turn * .35 + (s - .5) * .5;
                half3 fire = hot > .95 ? half3(2.0, 1.7, 1.0) : hot > .6 ? half3(1.8, .85, .15) : hot > .3 ? half3(1.0, .17, .05) : smoke;
                half3 c = lerp(smoke, fire, _Heat);
                c = -n.z < .30 ? c * .22 : c;
                return half4(lerp(c, 1, _Impact), 1);
            }
            ENDHLSL
        }
    }
}
