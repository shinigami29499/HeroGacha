// Effects as round, dense bodies in the room: colour flows softly from white heat to deep red, fine streaks run along the movement, edges melt away.
// _Burst: age 0..1, shape, kind (0 arc of a blow, 1 splash, 2 ring, 3 fire column, 4 feathers of the phoenix, 5 ribbon of wind, 6 plain body, 7 flames along an edge, 8 flash,
// 9 torn shell, 10 crown of rays, 11 lace of sparks on the floor, 12 whirl on the floor, 13 loose strands, 14 fire behind a limb, here age = how strongly it burns, 15 small fire on the floor), extra (shell: 0 fire .. 1 second colour; arc: 1 = flies as a whole; ribbon: how hot; feathers: how far shown)
Shader "Game/Cel"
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
            float4 _Burst; half4 _Edge, _Core;
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; float3 to : TEXCOORD2; float far : TEXCOORD3; };
            float Flow(float2 p) { return Noise(p) * .55 + Noise(p.yx * 2.03 + 7.7) * .29 + Noise(p * 4.1 + 3.1) * .16; }
            V vert(float4 p : POSITION, float3 n : NORMAL, float2 uv : TEXCOORD0, float2 more : TEXCOORD1)
            {
                V o; float a = _Burst.x, s = _Burst.y, kind = _Burst.z;
                if (kind > 2.5 && kind < 3.5)
                {
                    float2 w = float2(sin(uv.x * 6.2832), cos(uv.x * 6.2832)) * 1.3 + s; float swell = Noise(w + float2(0, uv.y * 2.6 - a * 5)) - .45;
                    p.xz *= 1 + swell * 1.1 * saturate(uv.y * 4 + .3); p.x += (Noise(float2(s + 9, uv.y * 2.2 - a * 4)) - .5) * .6 * uv.y; p.y *= smoothstep(0, .25, a) * .75 + .35 * a;
                }
                float3 w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(w); o.uv = uv; o.far = more.x; o.n = TransformObjectToWorldNormal(n); o.to = GetWorldSpaceViewDir(w); return o;
            }
            // heat 0..1: deep, plain colour, orange, warm, white
            half3 Heat(float h)
            {
                if (_Edge.r > _Edge.g) return Lava(h);
                half3 mid = lerp(_Edge.rgb, _Core.rgb, .45), c = lerp(_Edge.rgb * .38, _Edge.rgb, smoothstep(.02, .24, h));
                c = lerp(c, mid, smoothstep(.30, .46, h)); c = lerp(c, _Core.rgb, smoothstep(.52, .66, h)); return lerp(c, _Core.rgb * .5 + 1.35, smoothstep(.74, .92, h));
            }
            // The second, cold colour against the fire: violet for red, blue for the enemies' green.
            half3 Second(float h) { if (_Edge.r > _Edge.g) return Lava(h * .5); half3 c = half3(.16, .26, 1.25); return lerp(lerp(c * .45, c, smoothstep(.05, .4, h)), c * .5 + 1.25, smoothstep(.6, .95, h)); }
            float Cut(float edge, float v) { float w = max(fwidth(v), .012) * 1.2; return smoothstep(edge - w, edge + w, v); }          // a clean edge that never gets jagged

            half4 frag(V i) : SV_Target
            {
                float a = _Burst.x, x = i.uv.x, y = i.uv.y, s = _Burst.y, kind = _Burst.z, h, m; float cold = 0; float face = abs(dot(normalize(i.n), normalize(i.to))), turn_ = x * 6.2832; float2 round_ = float2(cos(turn_), sin(turn_));
                if (kind < .5)
                {
                    float hair = Noise(float2(x * 1.6 + s, y * 13 + s)) * .6 + Noise(float2(x * 2.6 - s, y * 31)) * .4, tail = lerp(a * 1.25 - .15, a * a * .9 - .35, _Burst.w);
                    float body = smoothstep(tail, tail + .55, x + (hair - .5) * .45 * (1.15 - x)), front = 1 - smoothstep(.965, 1, x);
                    m = body * front * smoothstep(0, .62, y - (1 - x) * .25 * hair) * (1 - smoothstep(.94, 1, y)) * lerp(smoothstep(.25, .75, hair) * 1.1, 1, y * y * y); m *= 1 - smoothstep(.72, 1, a);
                    float torn = Noise(float2(x * 2.2 + s, y * 19 + s)); m *= lerp(1, Cut(.30 + .30 * (1 - x) + a * .35, torn + y * .25), saturate((1.15 - x) * 1.5) * .85);
                    h = saturate(pow(y, 2.6) * (.58 + .5 * x) + (hair - .5) * .5 + .14 - a * .25 + .25 * Cut(.72, torn) * x); cold = (1 - smoothstep(.12, .50, y + (hair - .5) * .5)) * (1 - _Burst.w * .5);
                }
                else if (kind < 1.5)
                {
                    // petals of flame shoot out and are eaten up from their roots
                    float n = Flow(float2(x * 1.6 + s, y * 2.2 - a * 2)), hair = Noise(float2(x * 9, y * 1.6 - a * 3 + s)), side = abs(x - .5) * 2, tip = sqrt(saturate(a * 4 + .35)), root = a * a * 1.35 - .12;
                    m = smoothstep(0, .30, tip - y + (n - .5) * .3) * smoothstep(root, root + .35, y + .12 + (hair - .5) * .5) * (1 - smoothstep(.55, 1, side + (n - .5) * .3)) * (1 - smoothstep(.7, 1, a));
                    float vein = Noise(float2(x * 15 + s, y * 2.2 - a * 4)); m *= lerp(1, Cut(.32 + a * .4, vein), smoothstep(.25, .8, y + a * .5));
                    h = saturate(1.12 - y * .72 - side * .35 + (hair - .5) * .5 - a * .35 + .22 * Cut(.66, vein)); cold = smoothstep(.62, 1, y + (n - .5) * .4) * .8;
                }
                else if (kind < 2.5)
                {
                    float w = x * 6.2832, n = Flow(float2(cos(w), sin(w)) * 2.2 + s), line_ = Noise(float2(cos(w), sin(w)) * 5 + float2(s, y * 7));
                    m = sin(saturate(y) * 3.1416); m = smoothstep(a * .55, a * .55 + .45, m * (.65 + .6 * n)) * (.55 + .45 * line_) * (1 - smoothstep(.55, 1, a)); m *= lerp(1, Cut(.38 + a * .3, line_), .7); h = saturate(m * .85 + .15 - a * .2);
                }
                else if (kind < 3.5)
                {
                    float2 w = float2(sin(x * 6.2832), cos(x * 6.2832)) * 1.6 + s; float n = Flow(w + float2(0, y * 3 - a * 6)), thin = Noise(w * 3 + float2(0, y * 5 - a * 11));
                    h = 1.12 - y * .85 - a * a * 1.1 + (n - .5) * 1.3 * (.35 + y) + (thin - .5) * .55; m = smoothstep(.10, .30, h) * smoothstep(.05, .45, face); h = saturate(h * (.55 + .5 * face));
                }
                else if (kind < 4.5)
                {
                    float n = Flow(float2(x * 2 + s, y * 3 - _Time.y * 3)), out_ = saturate(a * 3.2 - 2.2), side = abs(x - .5) * 2, barb = Noise(float2((y * 2.2 + side * .9) * 9, side * 1.3 + s));
                    m = smoothstep(0, .16, saturate(a * 7) * 1.3 - y * (1 - _Burst.w) + _Burst.w) * smoothstep(0, .3, n + 1.05 - y * .35 - out_ * 1.7) * (1 - smoothstep(.72, 1, side + (barb - .5) * .25)) * (1 - smoothstep(.86, 1, y));
                    h = saturate(1.10 - y * .80 - side * .34 + (n - .5) * .35 + (barb - .5) * .18 + .12 * (1 - smoothstep(0, .12, side)));
                }
                else if (kind < 5.5)
                {
                    float w = x * 6.2832, n = Noise(float2(cos(w), sin(w)) * 2.4 + float2(s, y * 9)); float ends = smoothstep(0, .35, x) * (1 - smoothstep(.55, .75, x));
                    m = ends * sin(y * 3.1416) * smoothstep(.2, .7, n + a * .4) * a; h = saturate(.35 + n * .5 + _Burst.w * .5);
                }
                else if (kind < 6.5) { float turn = dot(normalize(i.n), normalize(float3(.5, .62, -.6))) * .5 + .5; h = .30 + .55 * smoothstep(.25, .9, turn); m = 1; }
                else if (kind < 7.5)
                {
                    float n = Flow(float2(x * 9 + s, y * .9 - _Time.y * 2.1)), high = saturate((n * 2 - .55)) * a; m = smoothstep(0, .16, high - y) ; h = saturate((high - y) / max(high, .001) * 1.05);
                }
                else if (kind > 8.5 && kind < 9.5)
                {
                    // a ball cut into torn stripes that run around it; the stripes get thinner until nothing is left
                    float n = Noise(round_ * 1.3 + float2(s, y * 23 + round_.y * 2.4 + s)) * .7 + Noise(round_ * 3.1 + float2(y * 51, s)) * .3, c = lerp(.40, .84, sqrt(a)) + .10 * _Burst.w;
                    m = Cut(c, n) * smoothstep(0, .06, y) * smoothstep(1, .94, y) * (1 - smoothstep(.8, 1, a)); h = saturate(lerp(.95 - (n - c) * 2.4, .90 - (n - c) * 5.5, _Burst.w) - a * .3); cold = _Burst.w;
                }
                else if (kind > 9.5 && kind < 10.5)
                {
                    // thin rays stand up from a ring; they shoot out at once and are eaten up from below, so the middle is free again soon
                    m = 0; h = 0; float shown = saturate(a * 6), root = a * a * 1.15 - .06;
                    for (int k = 0; k < 2; k++)
                    {
                        float at = x * (k ? 38 : 104) + k * .5 + (Noise(float2(y * 3 + s, k)) - .5) * .8, id = fmod(floor(at) + 208, k ? 38 : 104), d = abs(frac(at) - .5) * 2, tall = (.35 + .65 * Hash(float2(id, s + k * 7))) * shown * (k ? .72 : 1);
                        float w = (k ? .62 : .50) * saturate(1 - y / max(tall, .01)) * (.4 + .6 * Hash(float2(id + 3, s))), px = fwidth(at) * 1.5; float ray = (1 - smoothstep(w, w + px + .10, d)) * step(.001, w) * smoothstep(root, root + .14, y + .12 * Hash(float2(id, 5)));
                        m = max(m, ray); h = max(h, ray * (1.06 - y * .75 + (1 - d) * .15));
                    }
                    m *= 1 - smoothstep(.78, 1, a); h = saturate(h - a * .25); cold = smoothstep(.55, 1, y) * .7;
                }
                else if (kind > 10.5 && kind < 11.5)
                {
                    // crooked sparks run outwards over the floor, a thin burning edge ahead of them
                    float2 d = i.uv * 2 - 1; float r = length(d), w = atan2(d.y, d.x), front = sqrt(saturate(a * 1.6)); float2 o = d / max(r, .001);
                    float at = (w / 6.2832 + .5) * 17 + (Noise(o * 1.6 + float2(s, r * 6)) - .5) * 2.4 + (Noise(o * 3 + float2(r * 17, s)) - .5) * .8, id = fmod(floor(at) + 34, 17), f = abs(frac(at) - .5);
                    float line_ = 1 - smoothstep(.012 / max(r, .12), .012 / max(r, .12) + .09 + fwidth(at) * step(fwidth(at), .5), f), len = front * (.45 + .55 * Hash(float2(id, s)));
                    float rim = smoothstep(front * .93 - .05, front * .93, r + (Noise(o * 5 + s) - .5) * .06) * (1 - smoothstep(front * .93, front * .93 + .035, r));
                    m = max(line_ * step(r, len) * smoothstep(a * .9 - .25, a * .9, r), rim * .9) * (1 - smoothstep(.6, 1, a)) * smoothstep(1, .96, r); h = saturate(lerp(1.05, .75, r) * lerp(.45, 1, line_ * line_) - a * .25 + rim * .2); cold = 1 - rim;
                }
                else if (kind > 11.5 && kind < 12.5)
                {
                    // torn bands wind around the spot and are sucked together
                    float2 d = i.uv * 2 - 1; float r = length(d), w = atan2(d.y, d.x) + 2.6 * log(max(r, .02)) + a * 7 + s; float2 o = float2(cos(w), sin(w));
                    float n = Noise(o * 2.1 + s) * .6 + Noise(o * 4.6 + float2(r * 5, s)) * .4, c = lerp(.42, .85, a * a); m = Cut(c, n) * smoothstep(1, .72, r + (n - .5) * .4) * smoothstep(.10 + a * .5, .24 + a * .5, r) * smoothstep(0, .12, a) * .9;
                    h = saturate(1.15 - r * 1.1 - (n - c) * 1.2); cold = smoothstep(.50, .90, r);
                }
                else if (kind > 14.5)
                {
                    float up_ = sin(saturate(pow(a, .55)) * 3.1416), n = Flow(round_ * 1.5 + float2(s, y * 1.1 - a * 5.5)), tall = saturate(n * 2.1 - .42) * up_ * 1.25;
                    m = smoothstep(0, .14, tall - y) * smoothstep(.02, .30, face); h = saturate((tall - y) / max(tall, .01) * .70 + .10);
                }
                else if (kind > 13.5)
                {
                    // hot and dense at the limb, torn into licking tongues towards its end
                    float side = abs(y - .5) * 2, t = _Time.y, l = i.far, n = Flow(float2(y * 1.7 + s, l * 5.5 + t * 3.4)), lick = Noise(float2(y * 4.2 + s, l * 13 + t * 7)), fine = Noise(float2(y * 11 + s, l * 9 + t * 5));
                    float body = 1.0 - x * .95 - side * (.55 + .75 * x) + (n - .5) * (.5 + 2.0 * x) + (lick - .5) * (.35 + 1.1 * x) + (fine - .5) * .8 * x;
                    m = smoothstep(.12, .24, body) * smoothstep(0, .08, x + .05) * saturate(a * 3); h = saturate(body * (.50 + .42 * a) + (fine - .5) * .25);
                }
                else if (kind > 12.5)
                {
                    // strands: thin at both ends, eaten from the tail
                    float tail = a * 1.5 - .45; m = sin(saturate(y) * 3.1416) * smoothstep(tail, tail + .3, x) * (1 - smoothstep(.97, 1, x)) * smoothstep(0, .25, x); m = smoothstep(.15, .5, m); h = saturate(.25 + x * .75 - a * .25); cold = 1 - smoothstep(.25, .75, x);
                }
                else
                {
                    float2 d = i.uv * 2 - 1; float r = length(d), ray = exp(-abs(d.x) * 26) * exp(-abs(d.y) * 2.6) + exp(-abs(d.y) * 26) * exp(-abs(d.x) * 2.6);
                    float left = (1 - a) * (1 - a); m = (exp(-r * r * 6) * .55 + ray * _Burst.w * .6) * smoothstep(0, .25, a) * left * smoothstep(1, .5, r); h = saturate(m * 1.5 + .2); half3 c = Heat(h) * m; return Shine(lerp(c, m, _Impact), saturate(m));
                }
                // Drawn like the figures: a thin dark line around every shape (Ink.hlsl), a shadow on the side away from the light. Loose sparks, wind and thin strands stay without.
                m = saturate(m); half ink = kind < 4.5 ? 1 : kind < 5.5 ? 0 : kind < 6.5 ? 1 : kind < 7.5 ? 1 : kind < 9.5 ? .85 : kind < 10.5 ? .45 : kind < 11.5 ? 0 : kind < 12.5 ? .6 : kind < 13.5 ? 0 : 1;
                float2 grow = float2(ddx(m), ddy(m) * -sign(ddy(i.to.y) + 1e-9)); float d = (m - .10) / max(abs(grow.x) + abs(grow.y), .0008);        // pixels from the edge
                if (kind > 5.5 && kind < 6.5) d = (face - .18) / max(fwidth(face), .001);
                half line_ = ink * Ink(max(d - .5, 0), smoothstep(-.55, .85, dot(normalize(grow + 1e-6), float2(.50, .86))), kind > 13.5 && kind < 14.5 ? smoothstep(.55, .95, x) : 0), full = lerp(m, saturate(d + .5) * saturate(.30 + m * 1.7), ink);
                float3 nn = normalize(i.n); if (dot(nn, i.to) < 0) nn = -nn;
                float under = max(smoothstep(.15, .75, dot(normalize(grow + 1e-6), float2(.63, .78))) * (1 - smoothstep(.30, .80, m)), .55 * (1 - smoothstep(-.35, .15, dot(nn, normalize(float3(.5, .62, -.6))))));
                h = lerp(h, Steps(h, .60), ink); half3 c = lerp(Heat(h), Second(h), saturate(cold)); c = lerp(c, c * half3(.72, .50, .50), under * .35 * ink * (1 - smoothstep(.74, .96, h))); c = lerp(c, _Edge.r > _Edge.g ? InkFire : InkCold, line_);
                return Shine(lerp(c, 1, _Impact) * full, full);
            }
            ENDHLSL
        }
    }
}
