// The modelled things of a place of the story (Tools/scenery, Scenery.cs), painted like the cards: soft shade, worn light edges, a thin line in the thing's own colour. The place stays quieter than the fighters.
// colour: sRGB, alpha 0: it glows; uv: metres on the thing, y along the grain; e: x what it is (LOOK in Tools/scenery/kit.py), y how much the wind moves it, z how much open sky it sees, w worn edge.
Shader "Game/Scene"
{
    Properties { _Brush ("Brushwork", 2D) = "grey" {} _Ink ("Width of the line", Float) = .0017 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "../../Stage.hlsl"
        TEXTURE2D(_Brush); SAMPLER(sampler_Brush); float _Ink;
        struct A { float4 p : POSITION; float4 n : NORMAL; float4 o : TANGENT; half4 c : COLOR; float2 uv : TEXCOORD0; float4 e : TEXCOORD1; };
        float3 Place(A i)
        {
            float3 w = TransformObjectToWorld(i.p.xyz); float t = SKY_CLOCK, k = i.e.y;
            w.x += k * (.16 * sin(t * 1.5 + w.x * .8 + w.z * .6) + .05 * sin(t * 3.7 + w.x * 3.1 + w.y * 2)); w.z += k * .10 * sin(t * 1.9 + w.y * 2.4 + w.x * 1.7); return w;
        }
        half3 Paint(half3 c) { return c * (c * (c * .305306 + .682171) + .012523); }          // sRGB to linear
        half Line(float x, float wide) { float d = abs(frac(x + .5) - .5), f = fwidth(x); return smoothstep(wide + f, wide, d) * saturate(1.5 - f * 3.2); }
        // What the thing is made of: changes the colour, returns what glows by itself.
        half3 Made(int look, float2 uv, float3 w, half s, float3 n, inout half3 c, inout half gloss)
        {
            half3 own = c;
            if (look == 1) { float g = uv.x * 15 + Noise(float2(uv.x * 9, uv.y * 1.3)) * 1.6; c *= (.90 + .20 * Noise(float2(uv.x * 34, uv.y * 2.2))) * (1 - .26 * Line(g, .09)); }
            else if (look == 2) { float g = Noise(float2(uv.x * 34 + w.z, uv.y * 3.1)), h = Noise(float2(uv.x * 11, uv.y * 1.4 + 7)); c *= .74 + .34 * g + .20 * h; }
            else if (look == 3)
            {
                float k = abs(Noise(w.xz * 4.1 + w.y * 3) - .5), hot = smoothstep(.45, .8, Noise(w.xz * .9 + SKY_CLOCK * .10)); c *= .75 + .5 * Noise(w.xz * 8 + w.y * 6);
                return (step(k, .035) * half3(1.35, .30, .05) + step(k, .013) * half3(.6, .6, .2)) * hot * (.8 + .2 * sin(SKY_CLOCK * 1.7 + w.x * 3));
            }
            else if (look == 5) c *= .95 + .05 * sin(uv.x * 70) * sin(uv.y * 70);
            else if (look == 6) gloss = .9;
            else if (look == 7) { half bars = max(Line(uv.x / .26, .10), Line(uv.y / .26, .10)); half3 glow = lerp(half3(1.2, .52, .16), half3(1.5, .95, .42), saturate(uv.y * 1.2)) * (1 - bars) * (.94 + .06 * sin(SKY_CLOCK * 2.3 + w.x)); c *= .3; return glow; }
            else if (look == 8) { float g = Noise(uv * 1.7 + w.xz * .3); c *= .86 + .22 * g; c = lerp(c, c * half3(.72, .66, .62), smoothstep(.62, .70, Noise(uv * 3.1 + 5)) * .6); }
            else if (look == 9) { float v = uv.y / .30, u = uv.x / .24 + floor(v) * .5; c *= (.86 + .26 * Hash(floor(float2(u, v)) + 7.5)) * (1 - .34 * max(Line(u, .05), Line(v, .07))); gloss = .25; }
            else if (look == 10) { float g = Noise(uv * 1.3 + Noise(uv * 2.9) * 1.6); c *= .95 + .07 * g; c *= 1 - .16 * smoothstep(.05, .0, abs(g - .5)); gloss = .45; }
            else if (look == 11) c = lerp(c, half3(.10, .17, .05), smoothstep(.35, .75, n.y + (Noise(w.xz * 3) - .5) * .7) * .8);
            else if (look == 12) { float3 eye = normalize(_WorldSpaceCameraPos - w), r = reflect(-eye, n); float k = frac((r.x * .9 + r.y * .5 + uv.x * .5 + uv.y * .35) * 1.4); half3 sky = lerp(_SkyTone.rgb * .35, _SkyTone.rgb * 1.1 + _SunTone.rgb * .3, saturate(uv.y * .5 + .2)); c *= .15; gloss = 1; return own * sky * (.55 + .8 * smoothstep(.12, .0, abs(k - .5) - .10) + .4 * smoothstep(.03, 0, abs(k - .72))); }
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
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; half4 c : COLOR; float2 uv : TEXCOORD1; float4 e : TEXCOORD2; float3 w : TEXCOORD3; };
            V vert(A i) { V o; o.w = Place(i); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n.xyz); o.c = half4(Paint(i.c.rgb), i.c.a); o.uv = i.uv; o.e = i.e; return o; }
            half4 frag(V i) : SV_Target
            {
                int look = (int)round(i.e.x * 255); half leaf = look == 4, s = SAMPLE_TEXTURE2D(_Brush, sampler_Brush, (leaf > .5 ? i.w.xz : i.uv) * .45).r * 2 - 1, gloss = 0; float3 n = dot(i.n, i.n) > 1e-6 ? normalize(i.n) : float3(0, 1, 0);
                half3 base = i.c.rgb * (1 + s * (leaf > .5 ? .12 : .38)), glow = Made(look, i.uv, i.w, s, n, base, gloss); half ao = i.e.z, wear = i.e.w * (1 - leaf);
                float turn = dot(n, _Sun.xyz) - .04 + s * .16; half lit = smoothstep(-.10, .22, turn) * .72 + saturate(turn) * .38, high = smoothstep(.60, .86, turn);
                base = lerp(base, base * 1.35 + .02, wear * (.55 + .45 * lit)); half snow = Cover(i.w, n.y); base = lerp(base, half3(.56, .63, .74), snow * .92) * lerp(1, .80, _Air.y);
                float open = Open(i.w) * Shade(i.w + n * .03); half dark = ao * ao * .55 + ao * .45;
                half3 o = base * (_SkyTone.rgb * lerp(.60, .94, n.y * .5 + .5) * lerp(half3(.30, .26, .36), 1, dark) + _SunTone.rgb * open * (lit + high * .22) * lerp(.45, 1, ao) + half3(.18, .22, .42) * _Air.w);
                o += leaf * base * _SunTone.rgb * (open * .22 * saturate(.5 - dot(n, _Sun.xyz)));          // light that comes through the leaves
                float3 eye = normalize(_WorldSpaceCameraPos - i.w); half shine = pow(saturate(dot(n, normalize(_Sun.xyz + eye))), 22); o += gloss * (_SunTone.rgb * (shine * open * .7) + _SkyTone.rgb * (pow(1 - saturate(dot(n, eye)), 3) * .35)) * ao;
                o += _Air.y * smoothstep(.7, 1, n.y) * base * (_SkyTone.rgb * .35 + _SunTone.rgb * open * .5); o += (base + .015) * Pools(i.w, n) * (1.15 * (ao * .6 + .4));
                o = lerp(i.c.rgb * 2.1, o, i.c.a) + glow;
                o = max(0, lerp(dot(o, half3(.3, .59, .11)), o, 1.12));          // the grading of the picture takes colour away, which suits the fighters' bright cloth more than stone and leaves
                return half4(Air(o, i.w), 1);
            }
            ENDHLSL
        }
        Pass
        {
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
            // The line around a thing: its own colour, much darker, and thin.
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; half3 c : COLOR; };
            V vert(A i) { V o; o.w = Place(i); o.w += TransformObjectToWorldDir(i.o.xyz) * (_Ink / abs(UNITY_MATRIX_P._m11) * distance(o.w, _WorldSpaceCameraPos)); o.p = TransformWorldToHClip(o.w); o.c = Paint(i.c.rgb) * .22 + half3(.012, .010, .020); return o; }
            half4 frag(V i) : SV_Target { return half4(Air(i.c * (_SkyTone.rgb + _SunTone.rgb * .4), i.w), 1); }
            ENDHLSL
        }
    }
}
