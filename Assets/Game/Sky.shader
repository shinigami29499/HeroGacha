// Dead sky: a black sun with a torn red crown, drifting smoke, dull red haze over the ruins.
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
                float2 s = i.d.xy / max(i.d.z, .01) * .6, c = s - float2(-.075, .047);   // .6: fits the wider lens
                float r = length(c), a = atan2(c.y, c.x);
                if (_Impact > .5) return half4(ImpactBack * (.8 + .5 * step(.55, Noise(float2(a * 14, 3)))), 1);

                half3 o = lerp(half3(.14, .07, .095), half3(.045, .05, .08), smoothstep(-.02, .075, s.y));
                o = lerp(o, half3(.012, .016, .03), smoothstep(.05, .16, s.y));
                float t = _Time.y * .006;
                float2 q = s * float2(9, 26) + float2(t * 5, 0);
                half smoke = Noise(q) * .6 + Noise(q * 2.3 + 7 - t * 9) * .4;
                // Two hard steps make the smoke look painted.
                o *= .72 + .34 * smoothstep(.40, .44, smoke) + .22 * smoothstep(.58, .61, smoke);

                const float R = .043;
                float spike = Noise(float2(a * 5 + 9, t * 30)) * .6 + Noise(float2(a * 17, 5 - t * 40)) * .4;
                half crown = smoothstep(R * (1.06 + spike * spike * 1.5), R * 1.02, r);
                o += half3(.95, .07, .06) * exp(-max(r - R, 0) * 34) * .34;
                o = lerp(o, half3(1.5, .16, .10), crown);
                o = lerp(o, half3(2.2, 1.3, 1.0), smoothstep(R * 1.05, R * 1.03, r));
                o = lerp(o, half3(.006, .004, .012), smoothstep(R * 1.01, R * .985, r));
                return half4(o, 1);
            }
            ENDHLSL
        }
    }
}
