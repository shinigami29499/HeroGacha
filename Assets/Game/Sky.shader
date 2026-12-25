// Evening sky: three soft colour bands and a sun glow.
Shader "Game/Sky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct V { float4 p : SV_POSITION; float3 d : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.p = TransformObjectToHClip(p.xyz); o.d = p.xyz; return o; }
            half4 frag(V i) : SV_Target
            {
                float3 d = normalize(i.d);
                half3 c = lerp(half3(1, .6, .42), half3(.72, .36, .6), smoothstep(-.02, .17, d.y));
                c = lerp(c, half3(.17, .16, .45), smoothstep(.12, .5, d.y));
                float s = dot(d, normalize(float3(-.13, .055, 1)));
                c += half3(1, .75, .45) * (smoothstep(.9992, .9993, s) * .9 + pow(saturate(s), 90) * .22);
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
