// Lielle's ultimate (Deluge.cs), all in one draw. a: x, y, z kind, w age; b: x how far it is gone, y own number (ring: how far it has turned), z how much of it there is.
// kinds: 0 a body of water along a way (x tail..head, y across), 1 a ring (x round it, y across), 2 a drop, 3 mist, 4 the lance, 5 water that stands on the floor (x, y -1..1), 6 a billow of splash.
// Every outline is soft: no drawn line. Weight comes from light and shade: bright above, deep blue below, foam at the head.
Shader "Game/Deluge"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+54" }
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
            struct A { float3 p : POSITION; float4 a : TEXCOORD0; float4 b : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; float4 a : TEXCOORD0; float4 b : TEXCOORD1; float high : TEXCOORD2; };
            V vert(A i) { V o; float3 at = TransformObjectToWorld(i.p); o.p = TransformWorldToHClip(at); o.a = i.a; o.b = i.b; o.high = at.y; return o; }
            // BEGIN PAINT
            half4 Paint(float2 p, float kind, float t, float gone, float own, float much)
            {
                half3 deep = half3(.012, .055, .230), mid = half3(.035, .270, .760), top = half3(.280, .800, 1.200), white = half3(1.45, 1.66, 1.80);
                half3 c; float a;
                if (kind < .5 || (kind > 3.5 && kind < 4.5))
                {
                    float x = p.x, y = p.y, lance = step(3.5, kind);
                    float n = Noise(float2(x * 3.5 - t * 11.0, y * 3.2 + own)), m = Noise(float2(x * 7.0 - t * 17.0, y * 5.5 + own * 3.0));          // long streaks along the way
                    float edge = 1.0 - abs(y) - (n - .5) * lerp(.80, .34, lance) * smoothstep(.0, .25, x) - gone * (.35 + .9 * (m - .2)) * (1.15 - x * .4);
                    a = smoothstep(.0, .46, edge) * smoothstep(.0, .18, x) * (1.0 - smoothstep(.75, 1.0, gone));
                    a *= 1.0 - (1.0 - lance) * smoothstep(.72, 1.0, x + (m - .5) * .5) * .85;          // the head of a tongue breaks up, no point
                    // lit from above: the upper side bright, the lower deep
                    float light = y * .55 + (m - .5) * .9 + (n - .5) * .4 + x * .35 - gone * .4;
                    c = lerp(deep, mid, smoothstep(-.45, -.15, light)); c = lerp(c, top, smoothstep(.22, .50, light)); c = lerp(c, white, smoothstep(.68, .86, light + x * x * .22));
                    // the lance: a white heart
                    float heart = lance * smoothstep(.45, .08, abs(y) + (m - .5) * .25 + gone * .5) * smoothstep(.1, .5, x);
                    c = lerp(c, mid, lance * .5); c = lerp(c, top, lance * smoothstep(.62, .30, abs(y + (n - .5) * .5)) * .85); c = lerp(c, white, heart);
                    a *= .96;
                }
                else if (kind < 1.5)
                {
                    float x = p.x * 6.2831853, y = p.y;
                    float run = .5 + .5 * sin(x * 2.0 + own), bit = .5 + .5 * sin(x * 5.0 - own * 1.7);          // thick and thin round it, never a drawn circle
                    float body = 1.0 - abs(y) / (.45 + .55 * run * (.6 + .4 * bit));
                    a = smoothstep(.0, .9, body) * (1.0 - gone) * much * (.35 + .65 * run);
                    float light = y * .5 + run * .8 + bit * .25 - .55;
                    c = lerp(deep, mid, smoothstep(-.35, .0, light)); c = lerp(c, top, smoothstep(.12, .40, light)); c = lerp(c, white, smoothstep(.55, .75, light));
                }
                else if (kind < 2.5)
                {
                    float r = length(float2(p.x * (1.0 + .5 * max(-p.y, 0.0)), p.y));          // round in front, a tail behind
                    a = smoothstep(1.0, .62, r) * (1.0 - gone);
                    float shine = 1.0 - length(float2(p.x + .28, p.y - .35) * float2(1.7, 1.3));
                    c = lerp(deep, mid, smoothstep(.9, .5, r)); c = lerp(c, top, smoothstep(.62, .25, r + p.x * .2)); c = lerp(c, white, smoothstep(.1, .5, shine));
                }
                else if (kind < 3.5)
                {
                    float n = Billow(p * 1.7 + float2(own, own * .7 - t * .9)), r = length(p) + (n - .55) * .55;
                    a = smoothstep(1.0, .15, r) * (1.0 - gone) * much;
                    c = lerp(mid, top, smoothstep(-.35, .55, p.y + (n - .5))); c = lerp(c, white, smoothstep(.65, 1.0, much) * smoothstep(.75, .1, r));
                }
                else if (kind > 5.5)
                {
                    // round lumps with a bright crown and a deep belly: water with weight
                    float2 q = p * 1.15 + float2(own, own * .37 - t * 1.6); float n = Billow(q), up_ = Billow(q + float2(-.30, .45));
                    float r = length(p) * 1.30 + (n - .55) * .45 + gone * (Noise(q * 2.0) * .9);
                    a = smoothstep(1.0, .74, r) * (1.0 - smoothstep(.65, 1.0, gone)) * .97;
                    float light = p.y * .75 + p.x * .25 + (n - up_) * .75 + (n - .5) * .15;
                    c = lerp(deep, mid, smoothstep(-.55, -.30, light)); c = lerp(c, top, smoothstep(.00, .22, light)); c = lerp(c, white, smoothstep(.45, .62, light));
                }
                else
                {
                    float n = Noise(p * 3.0 + float2(own, t * 2.0)), r = length(p) + (n - .5) * .22;
                    float wave = sin(r * 17.0 - t * 4.0 + n * 3.0 - _Time.y * 7.0);
                    a = smoothstep(1.0, .55, r) * (1.0 - gone) * .80 * much;
                    c = lerp(deep, mid, smoothstep(.35, .95, r + (n - .5) * .7)); c = lerp(c, top, smoothstep(.72, 1.0, wave) * smoothstep(.15, .5, r) * smoothstep(.35, .7, n) * .75);
                }
                return half4(c * a, a);
            }
            // END PAINT
            half4 frag(V i) : SV_Target { half4 c = Paint(i.a.xy, i.a.z, i.a.w, i.b.x, i.b.y, i.b.z); clip(c.a - .004); return Shine(c.rgb, c.a); }
            ENDHLSL
        }
    }
}
