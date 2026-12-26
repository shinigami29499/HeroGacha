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
                // Life in the painting, all of it only shifted reading and brightness: no further pictures are read.
                float t = _Time.y;
                float2 q = float2((at.x + _Pan.x * .12) / 13 + .5, saturate((at.y - .1) / 2.33));
                float high = smoothstep(.55, 1, q.y);                       // clouds roll, castle and mountains below them stand still
                q.x += high * (.012 * sin(t * .09) + .0022 * sin(q.x * 40 + q.y * 9 - t * .5)); q.y = min(1, q.y + high * .006 * sin(q.x * 31 + t * .37));
                half3 c = SAMPLE_TEXTURE2D(_SkyMap, sampler_SkyMap, q).rgb * .8;
                c *= 1 + saturate(c.r * 1.7 - .55) * (.16 * sin(t * .8 + q.x * 22) + .07 * sin(t * 2.3 - q.x * 41));       // light behind the clouds, glow of the volcano
                float2 u = float2((at.x + _Pan.x * .4) / 10 + .62, (at.y + .38) / 2.1);
                // The two flags wave, more the further they hang down; the fires in the bowls lick. x is measured in the picture, which repeats mirrored.
                float side = frac(u.x * .5) * 2; side = side > 1 ? 2 - side : side;
                float2 cloth = saturate(float2(.030, .058) - abs(side - float2(.326, .9))) * float2(70, 50) * smoothstep(float2(.77, .97), float2(.55, .5), u.y) * smoothstep(float2(.42, .42), float2(.55, .6), u.y);
                float wave = min(1, max(cloth.x, cloth.y));
                u += wave * float2(.0024 * sin(u.y * 13 + t * 2.4), .008 * sin(side * 80 - t * 3.2));
                float bowl = max(saturate(1 - abs(side - .561) * 55), saturate(1 - abs(side - .751) * 55)) * smoothstep(.36, .42, u.y) * smoothstep(.56, .46, u.y);
                u.x += bowl * .0035 * sin(u.y * 60 - t * 9);
                half4 m = SAMPLE_TEXTURE2D(_Ruins, sampler_Ruins, float2(u.x, saturate(u.y))); m.a *= step(u.y, 1);
                half glow = saturate((m.r - m.b * 1.5 - .3) * 2);
                m.rgb = lerp(m.rgb, half3(.30, .12, .09), .22) * .82;
                m.rgb *= 1 + glow * (.28 * sin(t * 7 + side * 60) * sin(t * 3.1 + side * 25) + .2);      // a little haze, the figures come first
                c = lerp(c, m.rgb, m.a);
                u = float2((at.x + _Pan.x) / 9.15 + .5, (at.y + 2.35) / 2.5);
                half4 f = SAMPLE_TEXTURE2D(_Floor, sampler_Floor, float2(u.x, saturate(u.y))); f.a *= step(u.y, 1);
                half fire = saturate((f.r - f.b * 1.6 - .25) * 2);        // the cracks breathe
                f.rgb = lerp(dot(f.rgb, half3(.3, .55, .15)), f.rgb, .8) * half3(.56, .55, .6) + f.rgb * fire * (.4 + .22 * sin(t * 1.7 + u.x * 9) + .2 * sin(t * 1.1 - u.x * 23 + u.y * 17));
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
