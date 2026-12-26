// Plain floor that fades into the backdrop. Faint brush strokes show how fast the figures travel.
Shader "Game/Ground"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.w); return o; }
            half4 frag(V i) : SV_Target
            {
                if (_Impact > .5) return half4(ImpactBack * .3, 1);
                half stroke = smoothstep(.45, .8, Noise(i.w.xz * float2(.8, 5))) * .13;
                half3 c = half3(.27, .28, .33) * (1 - stroke);
                c = lerp(c, StageFar, smoothstep(1.5, 5, i.w.z));
                return half4(lerp(c, half3(.34, .44, .58), smoothstep(5, 18, i.w.z)), 1);
            }
            ENDHLSL
        }
    }
}
