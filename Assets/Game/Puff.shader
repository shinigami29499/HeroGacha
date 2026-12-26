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
            AlphaToMask On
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
                o.w += o.n * (Noise(o.n.xy * 1.9 + o.n.z * 1.6) * 1.6 - .6) * _Lump; o.p = TransformWorldToHClip(o.w); o.c = c; return o;
            }
            half4 frag(V i) : SV_Target
            {
                float3 n = normalize(i.n); float s = Noise(i.w.xy * 4 + i.w.z * 3) * .7 + Noise(i.w.yx * 9 - i.w.z * 5) * .3, old = 1 - i.c.a;
                float left = s * .9 + .30 - old * 1.35, mask = saturate(left / max(fwidth(left) * 1.5, .001)); clip(mask - .02);
                float turn = dot(n, float3(.5, .62, -.6)) + (s - .5) * .5;
                half3 smoke = i.c.rgb * lerp(lerp(.50, .74, smoothstep(-.25, .05, turn)), 1, smoothstep(.22, .50, turn));
                float hot = saturate(1 - old * 2.1) + turn * .35 + (s - .5) * .5;
                half3 fire = lerp(lerp(lerp(smoke, half3(1.0, .17, .05), smoothstep(.22, .36, hot)), half3(1.8, .80, .13), smoothstep(.50, .68, hot)), half3(2.0, 1.7, 1.0), smoothstep(.86, 1.02, hot));
                half3 c = lerp(smoke, fire, _Heat);
                c *= lerp(.45 + .4 * _Heat * saturate(hot), 1, smoothstep(.12, .42, -n.z));
                return half4(lerp(c, 1, _Impact), mask);
            }
            ENDHLSL
        }
    }
}
