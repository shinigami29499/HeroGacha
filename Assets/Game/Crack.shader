// The floor after the dragon struck it: burst slabs, lava glowing in the cracks between them, burnt dark around it. It cools from the rim inwards.
// _Burst: x how far the cracks have run 0..1, y cooled down 0..1, z own number.
Shader "Game/Crack"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-60" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off Offset -1, -1
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            #include "Lava.hlsl"
            #include "Ink.hlsl"
            float4 _Burst; half _Cold;                     // _Cold 1: struck by lightning, it glows blue
            half3 Heat(float h) { return _Cold > .5 ? lerp(lerp(half3(.05, .07, .42), half3(.22, .42, 1.5), smoothstep(0, .5, h)), half3(1.3, 1.6, 2.1), smoothstep(.45, 1, h)) : Lava(h); }
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0) { V o; o.p = TransformObjectToHClip(p.xyz); o.uv = uv * 2 - 1; return o; }
            float2 Spot(float2 c) { return float2(Hash(c + _Burst.z), Hash(c.yx + 7.3 + _Burst.z)) * .8 + .1; }
            half4 frag(V i) : SV_Target
            {
                float r = length(i.uv), n = Noise(i.uv * 6 + _Burst.z), cool = _Burst.y; if (r > 1) discard;
                float2 q = i.uv * 5.2 + (n - .5) * .35, cell = floor(q), f = q - cell; float2 best = 0; float least = 9, gap = 9;
                for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { float2 o = float2(x, y), d = o + Spot(cell + o) - f; float l = dot(d, d); if (l < least) { least = l; best = d; } }
                for (int v = -2; v <= 2; v++) for (int u = -2; u <= 2; u++) { float2 o = float2(u, v), d = o + Spot(cell + o) - f; if (dot(d - best, d - best) > .0001) gap = min(gap, dot(.5 * (d + best), normalize(d - best))); }
                float front = _Burst.x * 1.05, wide = lerp(.17, .015, saturate(r / max(front, .01))) * lerp(1, .35, cool), e = fwidth(gap) + .004;
                float on = step(r + (n - .5) * .25, front), line_ = smoothstep(wide + e, wide - e, gap) * on, heat = saturate(1.25 - r * .9 - cool * 1.5 + (n - .5) * .5), halo = smoothstep(wide * 3.5 + .06, 0, gap) * on * heat;
                half burnt = smoothstep(1, .35, r + (n - .5) * .5) * .62 * on * (1 - smoothstep(.7, 1, cool));
                half3 lava = Heat(.10 + .78 * heat * heat);
                half a = max(max(burnt, line_ * (1 - smoothstep(.75, 1, cool))), halo * .6 * (1 - line_)); half3 c = half3(.045, .03, .035) * burnt * (1 - line_) + (lava * line_ * (1 - smoothstep(.75, 1, cool)) + Heat(.24) * halo * .6 * (1 - line_)) * (1 + _Own.xyz);
                half ink = smoothstep(wide * 1.5 + e * 2.5, wide + e * .5, gap) * on * (1 - line_) * (1 - smoothstep(.6, 1, cool)) * .70; c = c * (1 - ink) + (_Cold > .5 ? InkCold : InkFire) * ink; a = max(a, ink);          // the drawn edge of the glowing cracks
                return half4(lerp(c, a, _Impact), a);
            }
            ENDHLSL
        }
    }
}
