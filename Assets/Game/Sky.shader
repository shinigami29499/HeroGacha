// Plain painted backdrop: the figures are judged first, a real scene comes later.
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
            #include "Noise.hlsl"
            struct V { float4 p : SV_POSITION; float3 d : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.p = TransformObjectToHClip(p.xyz); o.d = p.xyz; return o; }
            half4 frag(V i) : SV_Target
            {
                float2 s = i.d.xy / max(i.d.z, .01);
                if (_Impact > .5) return half4(ImpactBack * (.8 + .5 * step(.55, Noise(float2(atan2(s.y, s.x) * 14, 3)))), 1);
                return half4(lerp(StageFar, half3(.30, .40, .54), smoothstep(0, .22, s.y)), 1);
            }
            ENDHLSL
        }
    }
}
