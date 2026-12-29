// Solid objects of the arena, drawn like the figures: one hard shadow with a brushed edge, worn light corners, an ink line around them.
// uv: place on the face in metres; uv2: size of the face, z: how much it waves (cloth), w: surface (0 stone, 1 roof tiles, 2 wood, 3 blocks, 4 lit lattice window, 5 rock with lava, 6 leaves); colour alpha 0: it glows.
Shader "Game/Stone"
{
    Properties { _Brush ("Brushwork", 2D) = "grey" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Stage.hlsl"
        TEXTURE2D(_Brush); SAMPLER(sampler_Brush);
        struct A { float4 p : POSITION; float3 n : NORMAL; float4 round : TANGENT; half4 c : COLOR; float2 uv : TEXCOORD0; float4 size : TEXCOORD1; };
        float3 Place(A i)
        {
            float3 w = TransformObjectToWorld(i.p.xyz); float k = i.size.z;
            w.z += k * .22 * sin(w.y * 2.6 + w.x * 1.7 + SKY_CLOCK * 2.6); w.x += k * .10 * sin(w.y * 3.4 + SKY_CLOCK * 1.9 + w.z);
            return w;
        }
        // A drawn line at every whole number; it melts away where it would only flicker.
        half Line(float x, float wide) { float d = abs(frac(x + .5) - .5), f = fwidth(x); return smoothstep(wide + f, wide, d) * saturate(1.5 - f * 3.2); }
        // The drawn surface: changes the colour, returns what glows by itself.
        half3 Surface(int kind, float2 uv, float2 size, half s, inout half3 c)
        {
            if (kind == 1)
            {
                float u = uv.x / .30, v = uv.y / .42, f = fwidth(u), round = abs(frac(u) - .5) * 2; half t = round < .42 ? 1.22 : round < .78 ? .92 : .42;
                c *= lerp(t, .92, saturate(f * 2.4 - .4)) * (1 - .3 * Line(v, .05)) * (.86 + .3 * Hash(floor(float2(u, v)) + .5));
            }
            else if (kind == 2) c *= (1 - .3 * Line(uv.x / .34, .035)) * (.9 + .2 * Hash(floor(uv.x / .34).xx + 3.5));
            else if (kind == 3)
            {
                float v = uv.y / .36, u = uv.x / .82 + floor(v) * .5;
                c *= (.84 + .32 * Hash(floor(float2(u, v)) + 7.5)) * (1 - .3 * max(Line(u, .018), Line(v, .04)));
            }
            else if (kind == 4)
            {
                half bars = max(max(Line(uv.x / .24, .13), Line(uv.y / .24, .13)), step(min(min(uv.x, size.x - uv.x), min(uv.y, size.y - uv.y)), .07));
                half3 glow = lerp(half3(1.5, .62, .16), half3(1.7, 1.05, .42), saturate(uv.y / size.y * 1.3)) * (1 - bars); c *= bars; return glow;
            }
            else if (kind == 5)
            {
                float n = Noise(float2(uv.x * .55, uv.y * .16 + 3)) + (Noise(uv * .9) - .5) * .22, k = abs(n - .5); half on = step(k, .030);
                return on * (k < .013 ? half3(2, 1.3, .4) : half3(1.5, .34, .07)) * (.85 + .2 * sin(SKY_CLOCK * 1.3 + uv.y));
            }
            return 0;
        }
        ENDHLSL
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; half4 c : COLOR; float2 uv : TEXCOORD1; float4 size : TEXCOORD2; float3 w : TEXCOORD3; };
            V vert(A i) { V o; o.w = Place(i); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.c = i.c; o.uv = i.uv; o.size = i.size; return o; }
            half4 frag(V i) : SV_Target
            {
                half s = SAMPLE_TEXTURE2D(_Brush, sampler_Brush, i.uv * .55).r * 2 - 1; float3 n = dot(i.n, i.n) > 1e-6 ? normalize(i.n) : float3(0, 1, 0);          // the tips of leaves have no direction
                int kind = round(i.size.w); half3 base = i.c.rgb * (1 + s * (kind == 6 ? .2 : .55)), glow = Surface(kind, i.uv, i.size.xy, s, base);
                float turn = dot(n, _Sun.xyz) - .06 + s * .45, soft = fwidth(turn) + .16;
                half lit = smoothstep(-soft, soft, turn), high = smoothstep(.62, .62 + soft, turn);
                half snow = Cover(i.w, n.y); base = lerp(base, half3(.56, .63, .74), snow * .92) * lerp(1, .80, _Air.y); float open = Open(i.w) * Shade(i.w + n * .03);
                half3 o = base * (_SkyTone.rgb * lerp(.62, .92, n.y * .5 + .5) + _SunTone.rgb * open * (lit * 1.05 + high * .30) + half3(.18, .22, .42) * _Air.w);           // the sky lights everything, the sun only what looks to it
                float2 e = min(i.uv, i.size.xy - i.uv); float side = min(e.x, e.y);
                if (kind == 0 || kind == 3) o = lerp(o, base * 1.45 + .03, step(side, .014 + s * .045) * (.08 + .25 * lit * open));
                o *= lerp(.72, 1, smoothstep(-.2, 1.4, i.w.y));                                                    // darker towards the ground
                o += i.c.rgb * half3(1.4, .42, .10) * saturate(.5 - n.y) * exp(-max(0, i.w.y) * 2.4) * .35;        // glow of the lava from below
                o += _Air.y * smoothstep(.7, 1, n.y) * base * (_SkyTone.rgb * .35 + _SunTone.rgb * open * .5); o += (base + .02) * Pools(i.w, n) * 1.3;
                o = lerp(i.c.rgb * 2.2, o, i.c.a) + glow;
                return half4(Air(o, i.w), 1);
            }
            ENDHLSL
        }
        Pass
        {
            // What the sun sees of it, for the real shadows of the upper levels (Quality).
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(A i) : SV_POSITION { return TransformWorldToHClip(Place(i)); }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
            V vert(A i) { V o; o.w = Place(i); o.w += TransformObjectToWorldDir(i.round.xyz) * (.0026 / abs(UNITY_MATRIX_P._m11) * distance(o.w, _WorldSpaceCameraPos)); o.p = TransformWorldToHClip(o.w); return o; }
            half4 frag(V i) : SV_Target { return half4(Air(half3(.13, .12, .17), i.w), 1); }
            ENDHLSL
        }
    }
}
