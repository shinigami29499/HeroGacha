// The painted stage in three layers: sky, ruins, floor. One pass over the whole picture, so nothing is painted twice. All sizes in metres of the fight plane, seen from the middle of the picture.
Shader "Game/Sky"
{
    Properties
    {
        _SkyMap ("Sky", 2D) = "black" {}
        _Ruins ("Ruins", 2D) = "black" {}
        _Floor ("Floor", 2D) = "black" {}
    }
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
            TEXTURE2D(_SkyMap); SAMPLER(sampler_SkyMap); TEXTURE2D(_Ruins); SAMPLER(sampler_Ruins); TEXTURE2D(_Floor); SAMPLER(sampler_Floor);
            float4 _Pan;                              // camera x and y, half width and half height of the picture
            float4 _Flare; half4 _FlareTone; half _Dim; // light of a hit: x, y, strength, size; how dark the stage is meanwhile
            struct V { float4 p : SV_POSITION; float4 s : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.p = TransformObjectToHClip(p.xyz); o.s = o.p; o.s.y *= _ProjectionParams.x; return o; }
            half4 frag(V i) : SV_Target
            {
                float2 at = i.s.xy / i.s.w * _Pan.zw; at.y += _Pan.y;
                half3 c = SAMPLE_TEXTURE2D(_SkyMap, sampler_SkyMap, float2((at.x + _Pan.x * .12) / 13 + .5, saturate((at.y - .1) / 2.33))).rgb * .8;
                float2 u = float2((at.x + _Pan.x * .4) / 10 + .62, (at.y + .38) / 2.1);
                half4 m = SAMPLE_TEXTURE2D(_Ruins, sampler_Ruins, float2(u.x, saturate(u.y))); m.a *= step(u.y, 1);
                m.rgb = lerp(m.rgb, half3(.30, .12, .09), .22) * .82;      // a little haze, the figures come first
                c = lerp(c, m.rgb, m.a);
                u = float2((at.x + _Pan.x) / 9.15 + .5, (at.y + 2.35) / 2.5);
                half4 f = SAMPLE_TEXTURE2D(_Floor, sampler_Floor, float2(u.x, saturate(u.y))); f.a *= step(u.y, 1);
                half fire = saturate((f.r - f.b * 1.6 - .25) * 2);        // the cracks breathe
                f.rgb = lerp(dot(f.rgb, half3(.3, .55, .15)), f.rgb, .8) * half3(.56, .55, .6) + f.rgb * fire * (.35 + .2 * sin(_Time.y * 1.7 + u.x * 9));
                c = lerp(c, f.rgb, f.a);
                float2 d = at - _Flare.xy; d.y *= lerp(1.2, 2.6, f.a); d /= _Flare.w + .01;
                c = c * (1 - _Dim) + (c * 1.6 + .05) * _FlareTone.rgb * (_Flare.z * exp(-dot(d, d)));
                if (_Impact > .5) c = ImpactBack * (.25 + dot(c, .6));
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
