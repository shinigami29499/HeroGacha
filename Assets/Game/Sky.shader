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
                half3 c = lerp(half3(.95, .69, .6), half3(.55, .45, .72), smoothstep(-.02, .28, d.y));
                c = lerp(c, half3(.2, .24, .52), smoothstep(.2, .8, d.y));
                float s = dot(d, normalize(float3(-.4, .16, .9)));
                c += half3(1, .75, .45) * (smoothstep(.994, .996, s) + pow(saturate(s), 24) * .4);
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
