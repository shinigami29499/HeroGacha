// Inked anime shading: hard deep shadows, hatching where light turns, bright coloured edge, ink outline. Light enough for phones.
Shader "Game/Toon"
{
    Properties
    {
        _BaseMap ("Picture", 2D) = "white" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _Shade ("Shadow colour", Color) = (.4,.4,.56,1)
        _Accent ("Colour that replaces strong colours", Color) = (.8,.08,.12,1)
        _Plain ("Colour that replaces white and grey", Color) = (.3,.31,.37,1)
        _Grade ("How much is recoloured", Range(0,1)) = 0
        _Rim ("Edge light", Color) = (.9,.95,1,1)
        _Void ("Void body with glowing cracks", Range(0,1)) = 0
        [HDR] _Crack ("Crack glow", Color) = (.1,1.6,1.4,1)
        _Dense ("How many cracks", Range(0,1)) = 1
        _Windows ("Building with windows", Range(0,1)) = 0
        _Eye ("Glowing eye", Range(0,1)) = 0
        _Fighter ("Fighter, not scenery", Range(0,1)) = 0
        _Cutoff ("Cut-out", Range(0,1)) = 0
        _Line ("Outline", Range(0,3)) = 1
        _Face ("No shadows from hair", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Noise.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
        float4 _BaseMap_ST; half4 _Tint, _Shade, _Accent, _Plain, _Rim, _Crack; half _Grade, _Void, _Dense, _Windows, _Eye, _Fighter, _Cutoff, _Line, _Face;
        CBUFFER_END

        // Strong colours of the picture become the accent, white and grey become the plain colour; light and dark stay.
        half3 Recolour(half3 c)
        {
            half top = max(c.r, max(c.g, c.b)), low = min(c.r, min(c.g, c.b)), light = dot(c, half3(.3, .55, .15));
            half strong = smoothstep(.25, .6, (top - low) / max(top, .01));
            return lerp(c, lerp(_Plain.rgb * light, _Accent.rgb * (.25 + top * .85), strong), _Grade);
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; float3 w : TEXCOORD2; half fog : TEXCOORD3; };
            V vert(A i)
            {
                V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w);
                o.n = TransformObjectToWorldNormal(i.n); o.uv = TRANSFORM_TEX(i.uv, _BaseMap); o.fog = ComputeFogFactor(o.p.z);
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                clip(c.a - _Cutoff);
                float3 n = normalize(i.n), v = normalize(GetWorldSpaceViewDir(i.w));
                half edge = 1 - saturate(dot(n, v));
                if (_Impact > .5) return half4(_Fighter > .5 ? (half3)(step(.7, edge) * (1 - _Face)) : ImpactBack * .45, 1);

                c.rgb = Recolour(c.rgb) * _Tint.rgb;
                Light l = GetMainLight(TransformWorldToShadowCoord(i.w));
                half turn = dot(n, l.direction) * .9 + .06, cast = max(_Face, smoothstep(.3, .6, l.shadowAttenuation));
                half lit = smoothstep(.02, .06, turn) * cast;
                // Pen strokes where the light turns into shadow. Measured on a 1080 high picture, so they look alike on every screen.
                float2 px = i.p.xy * 1080 / _ScreenParams.y;
                half pen = step(.62, frac((px.x + px.y) * .11)) * step(turn, .3) * step(.02, turn) * _Fighter * (1 - _Face);
                lit *= 1 - pen * .75;
                half3 o = c.rgb * lerp(_Shade.rgb, l.color, lit);

                // Void body: almost black, glowing cracks that breathe.
                half light = dot(c.rgb, half3(.3, .55, .15));
                float2 q = i.uv * 26;
                half crack = smoothstep(.07, .015, abs(Noise(q + Noise(q * .7) * 2) - .5)) * smoothstep(.42, .62, Noise(i.uv * 7 + 4) - (1 - _Dense) * .3);
                half3 dark = half3(.012, .01, .024) + light * half3(.05, .05, .085) * (.25 + lit * .75);
                dark += _Crack.rgb * crack * (.75 + .35 * sin(_Time.y * 2.4 + i.w.y * 5)) * (1 - _Face);
                o = lerp(o, dark, _Void);

                half rim = smoothstep(.62, .68, edge) * saturate(n.y * .5 + .65) * (1 - _Face);
                o += _Rim.rgb * rim * (.18 + light * .8) * _Rim.a;
                o = lerp(o, _Crack.rgb * (.5 + light), _Eye);
                // Rows of dead windows, very few still burning; mist lies at the foot of everything far away.
                float2 room = i.w.xy * float2(3.2, 2.4), cell = floor(room), hole = abs(frac(room) - .5);
                half window = step(hole.x, .27) * step(hole.y, .3) * step(.25, Hash(cell + 3)) * _Windows * step(.5, abs(n.z));
                o = lerp(o, Hash(cell + 17) > .965 ? half3(2.2, .35, .2) : o * .35, window);
                half far = saturate((i.w.z - 6) / 14) * (1 - _Fighter);
                o = lerp(o, unity_FogColor.rgb, far * smoothstep(2.2, -.2, i.w.y) * .8);
                return half4(MixFog(o, i.fog), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Outline"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half fog : TEXCOORD1; };
            V vert(A i)
            {
                V o; float3 w = TransformObjectToWorld(i.p.xyz);
                float d = min(distance(w, _WorldSpaceCameraPos), 8);
                // The line swells and thins like a pen stroke.
                w += TransformObjectToWorldNormal(i.n) * _Line * (.0009 + .0009 * Noise(i.uv * 9)) * d;
                o.p = TransformWorldToHClip(w); o.uv = TRANSFORM_TEX(i.uv, _BaseMap); o.fog = ComputeFogFactor(o.p.z);
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                clip(_Line - .01);
                if (_Impact > .5) return 1;
                half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                return half4(MixFog(Recolour(c.rgb) * _Tint.rgb * half3(.07, .05, .09), i.fog), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 vert(float4 p : POSITION, float3 n : NORMAL) : SV_POSITION
            {
                float4 c = TransformWorldToHClip(ApplyShadowBias(TransformObjectToWorld(p.xyz), TransformObjectToWorldNormal(n), _LightDirection));
                return ApplyShadowClamping(c);
            }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(float4 p : POSITION) : SV_POSITION { return TransformObjectToHClip(p.xyz); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
