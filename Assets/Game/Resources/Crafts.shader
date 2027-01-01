// The effects of Isveig, Amarante and Solenne (Crafts.cs), all in one draw. uv and how: x the paint, y own number; the colour comes from the mesh.
// paints: 0 a face of a solid body (crisp, lit where it was laid), 1 a soft cloud, 2 light that adds, 3 a band with soft long edges, 4 a beam of light, 5 a small star of four soft rays, 6 the dark star, 7 a soft ring on the floor, 8 the night on the floor.
// Only the bodies have a hard edge: light, frost, ink and night have no drawn outline.
Shader "Game/Crafts"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+56" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../Noise.hlsl"
            #include "../Ink.hlsl"
            struct A { float3 p : POSITION; float4 c : COLOR; float2 uv : TEXCOORD0; float2 how : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; float4 c : TEXCOORD0; float2 uv : TEXCOORD1; float2 how : TEXCOORD2; };
            V vert(A i) { V o; o.p = TransformWorldToHClip(TransformObjectToWorld(i.p)); o.c = i.c; o.uv = i.uv; o.how = i.how; return o; }
            // BEGIN PAINT
            half4 Paint(float2 uv, float kind, float own, float4 col)
            {
                float r = length(uv), a, t = _Time.y;
                if (kind < .5) { float g = .92 + .16 * Noise(uv * 6.0 + own); return half4(col.rgb * g * col.a, col.a); }
                if (kind < 1.5) { a = col.a * smoothstep(1.0, .08, r + (Noise(uv * 2.3 + own) - .5) * .8 + (Noise(uv * 5.0 - own) - .5) * .25); return half4(col.rgb * a, a); }
                if (kind < 2.5) { float f = saturate(1.0 - r); return half4(col.rgb * (f * f * col.a), f * f * col.a * .12); }
                if (kind < 4.5)
                {
                    float x = uv.x, v = abs(uv.y), ends = smoothstep(.0, .07, x) * smoothstep(1.0, .93, x);
                    if (kind < 3.5) { a = col.a * ends * smoothstep(1.0, .50, v + (Noise(float2(x * 16.0 + own, uv.y * 2.0)) - .5) * .45); return half4(col.rgb * a, a); }
                    a = col.a * ends * (1.0 - v) * sqrt(saturate(1.0 - v)); return half4(col.rgb * a, a * .35);
                }
                if (kind < 5.5)
                {
                    float2 q = abs(uv); float rays = exp(-q.y * 24.0) * (1.0 - q.x) * (1.0 - q.x) + exp(-q.x * 24.0) * (1.0 - q.y) * (1.0 - q.y);
                    a = saturate(rays + exp(-r * r * 30.0)) * col.a; return half4(col.rgb * a, a * .45);
                }
                if (kind < 6.5)
                {
                    float an = atan2(uv.y, uv.x), m = Noise(float2(an * 2.2 + r * 5.0 - t * 2.6, r * 4.0 + own)), core = smoothstep(.70, .58, r), d = (r - .71) / .075, rim = exp(-d * d) * (.75 + .5 * m);
                    float inner = core * smoothstep(.58, .82, Noise(float2(an * 3.0 - r * 9.0 + t * 3.4, r * 6.0))) * smoothstep(.1, .45, r), halo = saturate(1.0 - (r - .7) / .3) * step(.7, r) * m * .5;
                    a = core * .96 * col.a; float3 c = float3(.020, .006, .060) * a + col.rgb * ((rim * 1.5 + inner * .55 + halo) * col.a); return half4(c, saturate(a + rim * .5 * col.a));
                }
                if (kind < 7.5) { float d = (r - .86) / .042; a = col.a * exp(-d * d) * (.55 + .7 * Noise(float2(atan2(uv.y, uv.x) * 6.0 + own, r * 4.0))) * step(r, 1.0); a = saturate(a); return half4(col.rgb * a, a); }
                // the night: darker inside, soft at the rim, a few stars lie in it
                a = col.a * smoothstep(1.0, .72, r + (Noise(uv * 4.0 + own) - .5) * .16);
                float2 cell = uv * 8.0, at = floor(cell), in_ = frac(cell) - .5; float pick = Noise(at * 1.7 + own), where = Noise(at * 2.3 + 4.1);
                float star = exp(-dot(in_ - (float2(pick, where) - .5) * .6, in_ - (float2(pick, where) - .5) * .6) * 700.0) * step(.68, pick) * (.55 + .45 * sin(t * (2.0 + where * 4.0) + pick * 20.0)) * smoothstep(1.0, .6, r);
                float veil = smoothstep(.35, .9, Noise(uv * 2.4 + float2(t * .12, own))) * a * .5;
                return half4(col.rgb * a + float3(.045, .012, .14) * veil + float3(1.2, 1.1, 1.7) * (star * col.a * 2.4), saturate(a));
            }
            // END PAINT
            half4 frag(V i) : SV_Target { half4 o = Paint(i.uv, i.how.x, i.how.y, i.c); if (o.a < .002 && max(o.r, max(o.g, o.b)) < .004) discard; return Shine(o.rgb, o.a); }
            ENDHLSL
        }
    }
}
