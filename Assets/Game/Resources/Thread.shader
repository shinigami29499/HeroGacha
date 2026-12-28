// Fire made of threads (Threads.cs): one strip shows many thin streaks that run along it, bright ones over red ones over almost black red, with gaps between them. The hot part burns away first, the dark red last.
// uv: x metres along the strip, y across 0..1; uv2: x own number, y how many threads lie side by side; uv3: x 0 at the root .. 1 at the tip, y metres a second the threads run;
// y of uv2 at 0 or below: no threads, one soft flame made like the body of her dragon: full and round, deep gold with a pale heart, a softly darker rim.
// colour: r how hot, g burnt away, b how torn towards the tip (soft flame: how clear, 0 solid), a how rough: 0 a clean smooth line .. 1 all threads.
Shader "Game/Thread"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+20" }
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
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; float2 own : TEXCOORD1; float2 run : TEXCOORD2; half4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float4 own : TEXCOORD1; half4 c : COLOR; };
            V vert(A i) { V o; o.p = TransformObjectToHClip(i.p.xyz); o.uv = i.uv; o.own = float4(i.own, i.run); o.c = i.c; return o; }
            // BEGIN PAINT
            // Five tones that lie apart, the brightest over the smallest part.
            half3 Tone(float h)
            {
                half3 c = lerp(half3(.115, .008, .008), half3(.46, .022, .010), smoothstep(.10, .20, h)); c = lerp(c, half3(1.02, .115, .015), smoothstep(.30, .40, h));
                c = lerp(c, half3(1.42, .37, .03), smoothstep(.50, .60, h)); c = lerp(c, half3(1.66, .86, .14), smoothstep(.70, .79, h)); return lerp(c, half3(1.95, 1.60, .82), smoothstep(.88, .97, h));
            }
            // Red gold at the rim, deep gold, pale gold. The tones melt into each other.
            half3 Mild(float h) { half3 k = lerp(half3(.95, .13, .015), half3(1.36, .36, .03), smoothstep(.02, .34, h)); k = lerp(k, half3(1.55, .68, .08), smoothstep(.36, .66, h)); return lerp(k, half3(1.75, 1.22, .42), smoothstep(.70, 1, h)); }
            half4 Flame(float2 uv, float4 own, half4 c)
            {
                float y = uv.y * 2 - 1, x = own.z, l = uv.x - _Time.y * own.w, s = own.x, sway = Noise(float2(l * 4.2 + (y < 0 ? 0 : 23), s)) - .5, flow = Noise(float2(y * 1.1 + s, l * 5.0)) - .5;
                float f = 1 - abs(y) * (1 + .30 * sway) - c.g * (.22 + 1.25 * x), m = smoothstep(.0, max(.62, fwidth(f) * 1.5), f) * (1 - .80 * smoothstep(.45, 1, x));          // a wide soft edge, and the tip melts away instead of ending in a point
                
                float heart = smoothstep(.10, .85, f + .10 * y) * (1 - .55 * x); float h = saturate(.06 + heart * (.34 + .62 * c.r) + .34 * flow * f + .22 * (c.r - .5)); m *= (1 - c.b) * (1 - smoothstep(.45, 1, c.g)); return half4(Mild(h) * m, m * .97);
            }
            half4 Paint(float2 uv, float4 own, half4 c)
            {
                if (own.y < .01) return Flame(uv, own, c);
                float y = uv.y, side = abs(y - .5) * 2, x = own.z, l = uv.x - _Time.y * own.w, s = own.x, many = own.y, rough = c.a;
                float bow = (Noise(float2(l * 1.3, s)) - .5) * .35 * rough, across = (y + bow) * many;          // the threads sway together
                float a = Noise(float2(across + s, l * .8)), b = Noise(float2(across * 2.6 + s + 31, l * 1.5 + a)), torn = Noise(float2(y * 3 + s, l * 3.4));
                float body = 1.0 - side * (.25 + .35 * rough) * (.4 + .6 * side);
                float h = body * (.62 + .38 * c.r) + rough * ((a - .5) * 1.05 + (b - .5) * .95 - .20) - c.b * x * x * (.35 + 1.0 * torn) - c.g * (.85 + .75 * torn);
                h *= smoothstep(1, .90, side);
                float soft = max(fwidth(h), .02), m = smoothstep(.10 - soft, .10 + soft, h);
                return half4(Tone(h) * m, m * lerp(.94, 1.0, saturate(h * 3 - .3)));
            }
            // END PAINT
            half4 frag(V i) : SV_Target { half4 p = Paint(i.uv, i.own, i.c); return Shine(p.rgb, p.a); }
            ENDHLSL
        }
    }
}
