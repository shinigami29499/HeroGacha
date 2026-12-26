// Soft smoke: round clear puffs that lie behind the fire, a little lighter where the light falls, red from below while they are young. Colour alpha: life left.
Shader "Game/Smoke"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float3 w : TEXCOORD1; half4 c : COLOR; };
            V vert(float4 p : POSITION, float3 n : NORMAL, half4 c : COLOR)
            {
                V o; o.w = TransformObjectToWorld(p.xyz); o.n = normalize(TransformObjectToWorldNormal(n)); o.w += o.n * (Noise(o.n.xy * 1.7 + o.n.z * 1.4 + c.r * 40) * 1.5 - .6) * .10; o.p = TransformWorldToHClip(o.w); o.c = c; return o;
            }
            half4 frag(V i) : SV_Target
            {
                float3 n = normalize(i.n); float face = saturate(dot(n, normalize(_WorldSpaceCameraPos - i.w))), s = Noise(i.w.xy * 3 + i.w.z * 2 - _Time.y * .6), left = i.c.a, young = saturate(left * 2.2 - 1.2);
                half light = smoothstep(-.35, .75, dot(n, float3(.42, .72, -.55)) + (s - .5) * .5); half3 c = i.c.rgb * lerp(.62, 1.25, light);
                c = lerp(c, half3(.95, .20, .10), young * .55 * smoothstep(.35, -.6, n.y));
                half a = smoothstep(.02, .48, face + (s - .5) * .25) * .52 * smoothstep(0, .45, left) * smoothstep(1, .90, left);
                return half4(c * a, a);
            }
            ENDHLSL
        }
    }
}
