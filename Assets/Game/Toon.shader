// Meant to look drawn, not 3D: flat colours, one hard shadow at the far side, ink outline, scenery as cut-out shapes. Light enough for phones.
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
        _Dye ("Only red cloth takes the accent colour", Range(0,1)) = 0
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
        _Cover ("Undershirt closes the neckline", Range(0,1)) = 0
        _Shine ("Band of light on the hair", Range(0,1)) = 0
        _Front ("Pulled to the front, metres", Range(0,.05)) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Noise.hlsl"
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
        float4 _BaseMap_ST; half4 _Tint, _Shade, _Accent, _Plain, _Rim, _Crack; half _Grade, _Dye, _Void, _Dense, _Windows, _Eye, _Fighter, _Cutoff, _Line, _Face, _Cover, _Shine; float _Front;
        CBUFFER_END

        // Fighters are drawn as if they were a flat picture standing at z = 0: parts nearer to the camera do not get bigger.
        float4 Flat(float3 w)
        {
            float4 own = TransformWorldToHClip(w + normalize(_WorldSpaceCameraPos - w) * _Front);
            if (_Fighter < .5) return own;
            float4 flat = TransformWorldToHClip(float3(w.xy, 0));
            flat.z = own.z / own.w * flat.w;
            return flat;
        }

        // Strong colours of the picture become the accent, white and grey become the plain colour; light and dark stay.
        half3 Recolour(half3 c)
        {
            half top = max(c.r, max(c.g, c.b)), low = min(c.r, min(c.g, c.b)), light = dot(c, half3(.3, .55, .15));
            half red = smoothstep(.4, .6, (c.r - max(c.g, c.b)) / max(c.r, .01)) * _Dye;
            c = lerp(c, _Accent.rgb * (.35 + c.r * 1.3), red);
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
            #pragma multi_compile_fog
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; half4 bare : COLOR; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; float3 w : TEXCOORD2; half fog : TEXCOORD3; half bare : TEXCOORD4; };
            V vert(A i)
            {
                V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = Flat(o.w); o.bare = i.bare.r;
                o.n = TransformObjectToWorldNormal(i.n); o.uv = TRANSFORM_TEX(i.uv, _BaseMap); o.fog = ComputeFogFactor(TransformWorldToHClip(o.w).z);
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
                c.rgb = lerp(c.rgb, half3(.085, .08, .115), _Cover * step(i.bare, .5));
                // One hard shadow, seen from the picture and not from the world: it stays at the lower left like in a drawing.
                float3 face = mul((float3x3)UNITY_MATRIX_V, n);
                half turn = dot(face, float3(.5, .62, .6));
                half lit = _Fighter > .5 ? max(_Face, step(.02, turn)) : .55 + .12 * step(.6, n.y);
                half3 o = c.rgb * lerp(_Shade.rgb, 1, lit);
                // Painted light on the hair: one torn band around the head.
                half band = abs(face.y - .55 + (Noise(i.uv * 16) - .5) * .16);
                o += _Shine * lit * step(band, .035) * half3(.3, .28, .24);

                // Void body: almost black, glowing cracks that breathe.
                half light = dot(c.rgb, half3(.3, .55, .15));
                float2 q = i.uv * 26;
                half crack = smoothstep(.07, .015, abs(Noise(q + Noise(q * .7) * 2) - .5)) * smoothstep(.42, .62, Noise(i.uv * 7 + 4) - (1 - _Dense) * .3);
                half3 dark = half3(.012, .01, .024) + light * half3(.05, .05, .085) * (.25 + lit * .75);
                dark += _Crack.rgb * crack * (.75 + .35 * sin(_Time.y * 2.4 + i.w.y * 5)) * (1 - _Face);
                o = lerp(o, dark, _Void);

                half rim = step(.74, edge) * step(.45, face.x) * _Fighter * (1 - _Face);
                o += _Rim.rgb * rim * (.12 + light * .35) * _Rim.a;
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
            struct A { float4 p : POSITION; float4 round : TANGENT; float2 uv : TEXCOORD0; };   // round: direction shared by all corners at one spot, so the line has no gaps
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half fog : TEXCOORD1; };
            V vert(A i)
            {
                V o; float3 w = TransformObjectToWorld(i.p.xyz);
                float d = min(distance(w, _WorldSpaceCameraPos), 8);
                // The line swells and thins like a pen stroke.
                w += normalize(TransformObjectToWorldDir(i.round.xyz)) * _Line * (.0012 + .0008 * Noise(i.uv * 9)) * d;
                o.p = Flat(w); o.uv = TRANSFORM_TEX(i.uv, _BaseMap); o.fog = ComputeFogFactor(TransformWorldToHClip(w).z);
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
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(float4 p : POSITION) : SV_POSITION { return Flat(TransformObjectToWorld(p.xyz)); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
