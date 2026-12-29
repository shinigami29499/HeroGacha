// The one flame of the game: hot and dense at its root, torn into licking tongues towards its end, three steps of colour, a thin drawn edge that is open at the tips (Ink.hlsl). All strips of Blaze.cs are drawn with it in one go.
// uv: x how old the flame is here (0 root .. 1 torn away), y across; uv2: x length along it in its own widths, y own number; colour: r how hot, g burnt away, b 1 = cold fire of the enemies, .85 = water of Lielle, .5 = healing, a 1 = plain white glow (eyes).
Shader "Game/Fire"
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
            #include "Noise.hlsl"
            #include "Lava.hlsl"
            #include "Ink.hlsl"
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; float2 l : TEXCOORD1; half4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float2 l : TEXCOORD1; half4 c : COLOR; float high : TEXCOORD2; };
            float Flow(float2 p) { return Noise(p) * .55 + Noise(p.yx * 2.03 + 7.7) * .29 + Noise(p * 4.1 + 3.1) * .16; }
            V vert(A i) { V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.uv = i.uv; o.l = i.l; o.c = i.c; o.high = w.y; return o; }
            half4 frag(V i) : SV_Target
            {
                if (i.c.a > .5) { half white = smoothstep(1, .5, abs(i.uv.y - .5) * 2 + abs(i.uv.x - .5)); return Shine(lerp(half3(2.2, 1.9, 1.2), 0, _Impact) * white, white); }
                float x = i.uv.x, y = i.uv.y, side = abs(y - .5) * 2, t = _Time.y, l = i.l.x, s = i.l.y;
                float n = Flow(float2(y * 1.7 + s, l * 5.5 - t * 3.4)), lick = Noise(float2(y * 4.2 + s, l * 13 - t * 7)), fine = Noise(float2(y * 11 + s, l * 9 - t * 5));
                float body = 1.0 - x * .95 - side * (.55 + .75 * x) + (n - .5) * (.5 + 2.0 * x) + (lick - .5) * (.35 + 1.1 * x) + (fine - .5) * .45 * x - i.c.g * (.55 + 1.1 * n + .5 * x);
                float m = saturate(smoothstep(.06, .30, body)), h = saturate(body * (.56 + .40 * i.c.r) + (fine - .5) * .08);
                bool sea = i.c.b > .75 && i.c.b < .93; half3 edge = sea ? half3(.16, .30, .51) : i.c.b > .75 ? half3(.03, .50, .52) : i.c.b > .25 ? half3(.04, .52, .13) : half3(.82, .055, .012), core = sea ? half3(.70, .93, 1.13) : half3(.55, 1.5, 1.3); h = Steps(h, .60);
                half3 c = lerp(edge * .38, edge, smoothstep(.02, .24, h)); c = lerp(c, lerp(edge, core, .45), smoothstep(.30, .46, h)); c = lerp(c, core, smoothstep(.52, .66, h)); c = lerp(c, core * .5 + 1.35, smoothstep(.76, .94, h)); if (i.c.b < .25) c = Lava(h); else if (i.c.b < .75) c = Leaf(h);
                // a slightly deeper tone on the lower side
                float2 grow = float2(ddx(m), ddy(m) * -sign(ddy(i.high) + 1e-9) * -1); 
                float under = smoothstep(.15, .75, dot(normalize(grow + 1e-6), float2(.63, .78))) * (1 - smoothstep(.30, .80, m)); c = lerp(c, c * half3(.72, .50, .50), under * .35 * (1 - smoothstep(.74, .96, h)));
                half full = m * (2 - m), ink = Drawn(body - .10, i.high, max(smoothstep(.55, .95, x), i.c.g));          // only the thinnest places let a little of the ground through, never enough to colour the fire
                c = lerp(c, i.c.b > .75 ? InkCold : i.c.b > .25 ? InkLeaf : InkFire, ink); full = max(full, ink * smoothstep(.05, .12, body)); return Shine(c * full, full * max(lerp(.92, .98, m), ink));
            }
            ENDHLSL
        }
    }
}
