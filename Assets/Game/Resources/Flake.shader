// The small things that come off the after-images of an evade (Wakes.cs, Ghosts.Flakes): sparks, petals, drops. All round, nothing pointed. Drawn into the picture of the shades, over the images; one mesh for all heroes.
Shader "Game/Flake"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Name "Ghost"
            Tags { "LightMode"="Ghost" }
            Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float4 p : POSITION; float4 q : TEXCOORD0; half4 low : TEXCOORD1; half4 top : TEXCOORD2; };
            struct V { float4 p : SV_POSITION; float3 q : TEXCOORD0; half4 low : TEXCOORD1; half4 top : TEXCOORD2; };
            // BEGIN PAINT
            // q: -1..1 over the square, z the kind (Wake.Bit); a of the colours: how much of it is there
            half4 Bit(float3 q, half4 low, half4 top)
            {
                float2 p = q.xy; float d, l = length(p); half3 c;
                if (q.z < .5) { d = .95 - l; c = lerp(low.rgb, top.rgb, smoothstep(.75, .35, l)); }          // a spark: a round light with a darker rim
                else if (q.z < 1.5) { float w = .66 * pow(saturate(1 - p.y * p.y), .62) * (1 + .22 * p.y); d = min(w - abs(p.x), length(p - float2(.12, 1.16)) - .32); c = lerp(low.rgb, top.rgb, smoothstep(-1, -.1, p.y - .25 * p.x)); c = lerp(lerp(low.rgb, top.rgb, .35), c, smoothstep(.02, .12, d)); }          // a petal: wide above with a round notch, round at its foot, a fine darker edge
                else { d = .92 - l; c = lerp(top.rgb, low.rgb, smoothstep(.10, .75, length(p - float2(-.25, .30)))); c = lerp(low.rgb * .45, c, smoothstep(.0, .22, d)); }          // a drop: a light above on the left, a dark edge
                float e = max(fwidth(d), .02); return half4(c, 1) * (smoothstep(0, e * 1.5, d) * low.a);
            }
            // END PAINT
            V vert(A i) { V o; o.p = TransformWorldToHClip(i.p.xyz); o.q = i.q.xyz; o.low = i.low; o.top = i.top; return o; }
            half4 frag(V i) : SV_Target { half4 o = Bit(i.q, i.low, i.top); clip(o.a - .004); return o; }
            ENDHLSL
        }
    }
}
