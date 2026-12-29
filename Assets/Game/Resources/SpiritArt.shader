// The skills of Evamor (SpiritArt.cs) in the stuff of her weapons (Spirit.hlsl): the same mesh, a draw of its own that exists only while one of them is seen, so that the weapons stay cheap.
// a: x along, y across (-1 .. 1), z what it is (2 closed ring of water, 6 stream of water, 7 of smoke, 8 closed ring of smoke, 9 wave, 10 what flies about, 11 whirl on the floor), w clock; b: x how much of it is gone, y own number, z and w see each part.
Shader "Game/SpiritArt"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+13" }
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
            #include "../Spirit.hlsl"
            struct A { float3 p : POSITION; float4 a : TEXCOORD0; float4 b : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; float4 a : TEXCOORD0; float4 b : TEXCOORD1; float high : TEXCOORD2; };
            V vert(A i) { V o; float3 at = TransformObjectToWorld(i.p); o.p = TransformWorldToHClip(at); o.a = i.a; o.b = i.b; o.high = at.y; return o; }
            // BEGIN PAINT
            // ---- the skills. more: how many half widths long the band is.

            // How thick a stream is along its way: a long thin end, a full round head.
            float Body(float x, float thin) { return pow(saturate(x * lerp(1, 1.35, thin)), .75) * pow(saturate((1 - x) * lerp(5, 1.9, thin)), lerp(.55, .85, thin)); }
            half4 Water_(float2 p, float t, float gone, float own, float more, float thin, float high)
            {
                float xm = p.x * more, y = p.y, w = max(fwidth(y), 1e-4), env = Body(p.x, thin), n = Noise(float2(xm * .42 - t * 2.2, own)), m = Noise(float2(xm * 1.15 - t * 4.0, own * 2 + y * .8)), fine = Noise(float2(xm * 2.6 - t * 7, own * 3 + y * 2.5)), hole = smoothstep(gone * 1.25 - .22, gone * 1.25 + .02, .65 * m + .35 * fine); half4 o = 0;
                // The body, and two thin streams that wind around it; the far side of each lies behind.
                for (int k = 1; k < 3; k++) { float f = float(k), a = xm * (.62 + .16 * f) - t * (3.0 + f) + own + f * 2.2, fat = (.055 + .06 * n) * env * hole * step(.03, p.x); o = Over(o, Water(fat - abs(y - sin(a) * (.52 + .16 * n) * (.25 + .75 * env)), .62, w, high, .35 + gone) * step(.012, fat) * lerp(.55, 1, step(0, cos(a)))); }
                float mid = (n - .5) * .34, fat = (.30 + .16 * m) * env, d = fat - abs(y - mid) - (fine - .45) * .13 * (1 - .4 * env) - (1 - hole) * .5, deep = saturate(1 - abs(y - mid) / max(fat, .02)); deep = saturate(deep * .72 + (fine - .4) * .55 + .10 + .30 * smoothstep(.72, .97, p.x)); o = Over(o, Water(d, deep, w, high, gone * .6) * step(.01, fat));
                float line_ = .050 * env * hole - abs(y - mid + .10 * sin(xm * .9 - t * 5)); half q = smoothstep(-w * .5, w, line_) * step(.012, env * hole); o = Over(o, half4(Core * q, q));
                o = Over(o, Drops(float2(p.x, y), float2(more, 1), floor(more * .55), 2.2, t, own, .45 - .25 * gone, float2(.38, .96), float2(.035, .105), 97) * smoothstep(.02, .2, p.x) * smoothstep(1.0, .97, p.x) * (1 - gone * gone)); return o;
            }
            // xm along, any: noise that fits it. A body of two strands with one edge, licks that leave it, haze and embers. For the stream and the closed ring.
            half4 Smokes(float xm, float y, float env, float n, float fine, float licks, float t, float gone, float own, float thick, float w, float high, float wrap)
            {
                float haze = saturate(1 - abs(y) / (.25 + .60 * env)) * smoothstep(.25, .75, n * .6 + fine * .4); half4 o = half4(Haze, 1) * haze * haze * .50 * env * (1 - gone);
                float mid = (n - .5) * .36, d = -1; for (int k = 0; k < 2; k++) { float f = float(k) * 3.14159; d = max(d, (.24 + .10 * n + .16 * thick) * env - abs(y - mid - sin(licks * 1.35 + f + sin(t) * .3) * .13 * env)); }
                d -= (fine - .45) * .13 + max(0, gone * 1.2 - n * .75 - fine * .25) * .75;
                for (int j = 0; j < 3; j++) { float f = float(j), s = licks * .42 - t * (.9 + .15 * f) * step(wrap, 0) + f * .37 + own * step(wrap, 0), cell = floor(s), key = wrap > 0 ? cell - wrap * floor(cell / max(wrap, 1)) : cell, u = frac(s), a = Hash(float2(key + f * 7 + .5, own)), side = a < .5 ? -1 : 1, at = mid + side * (.12 * env + (.30 + .55 * a) * u * u * (.4 + .6 * env)), fat = (.05 + .06 * a) * smoothstep(0, .35, u) * pow(saturate(1 - u), 1.2) * 1.5 * smoothstep(.05, .35, env) * (1 - gone); d = max(d, fat - abs(y - at) * .75 - .006); }
                half4 k_ = Smoke(d, .92, w + .035, high, .60);          // a soft edge, then streaks along its way: grey where the light lies on it, a thread of glow deep inside
                float in_ = saturate(d / .10), across = y - mid, str = .6 * Noise(float2(across * 9 + n * 5 + own, fine * 2.4 + n * 1.5)) + .4 * fine, light = smoothstep(.52, .78, str) * in_ * smoothstep(-.45, .35, across * sign(ddy(high) + 1e-9) * sign(ddy(y) + 1e-9)), glow = smoothstep(.055, .0, abs(across - (fine - .5) * .22)) * smoothstep(.52, .72, n * .5 + fine * .5) * in_; k_.rgb = lerp(k_.rgb, Pale * .55 * k_.a, light * .75); k_.rgb = lerp(k_.rgb, Ember * .75 * k_.a, glow * .8 * (1 - gone));
                return Over(o, k_ * step(.02, env) * (1 - smoothstep(.40, .95, gone)));
            }
            half4 Smoke_(float2 p, float t, float gone, float own, float more, float thin, float high)
            {
                float xm = p.x * more, y = p.y, w = max(fwidth(y), 1e-4), env = Body(p.x, thin), n = Noise(float2(xm * .45 - t * 2.0, own + y * .5)), fine = Noise(float2(xm * 1.5 - t * 4.2, own * 2 + y * 2.4)); half4 o = Smokes(xm, y, env, n, fine, xm - t * 2, t, gone, own, .35 * smoothstep(.6, .95, p.x) * (1 - thin), w, high, 0);
                return Over(o, Embers(float2(p.x, y), float2(more, 1) * .16, floor(more * .75), 2.0, t, own, .50, .75) * smoothstep(.05, .3, p.x) * smoothstep(1, .95, p.x) * (1 - gone));
            }
            half4 Hoop(float2 p, float t, float gone, float own, float more, float thick, float high)
            {
                float a = p.x * 6.28319, y = p.y, w = max(fwidth(y), 1e-4), big = max(more * .07, 1), many = max(3, floor(more * .30)); float2 q = float2(cos(a - t * 1.1), sin(a - t * 1.1)) * big; float n = Noise(q * 1.1 + own), env = lerp(.42, 1.12, smoothstep(.25, .75, Noise(q * .85 + own + 13))) + .25 * thick, fine = Noise(q * 3.4 + own * 2 + y * .8); half4 o = Smokes(0, y, env, n, fine, (p.x + frac(t * .06)) * many / .42, t, gone, own, thick, w, high, many);
                return Over(o, Embers(float2(p.x, y), float2(more, 1) * .16, floor(more * .8), 1.4, t, own, .55, .7) * (1 - gone));
            }
            // A wall of water: a crest that breaks into drops, streaks that fall down to a foot of foam.
            half4 Wave_(float2 p, float t, float gone, float own, float more, float high)
            {
                float a = p.x * 6.28319, y = p.y * .5 + .5, w = max(fwidth(p.y) * .5, 1e-4), big = max(more * .16, .8); float2 dir = float2(cos(a), sin(a)), q = dir * big; float n = Noise(q * .80 + own + t * .5), m = Noise(q * 2.1 + own * 2 - t * .7), crest = (.50 + .26 * n + .16 * m) * (1 - .5 * gone);
                // Threads of light that run along the wave and cross each other, over a clear body; the crest is foam.
                float2 lean = float2(-dir.y, dir.x) * (y * .9 - t * .8); float bend = Noise((q + lean) * .95 + own * 3), fine = Noise((q + lean * 1.4) * 2.6 + own), v = y * 2.6 + bend * 2.4 + fine * .7 - t * .5, l1 = abs(frac(v) - .5) * 2, l2 = abs(frac(y * 3.4 - bend * 2.0 + m * 1.3 + t * .4) - .5) * 2, thread = max(smoothstep(.62, .98, l1) * smoothstep(.25, .6, fine), smoothstep(.72, 1.0, l2) * smoothstep(.35, .7, bend) * .8);
                float d = crest - y - max(0, gone * 1.3 - .55 * bend - .45 * m) * .8, top = saturate(1 - (crest - y) / .20), heat = max(top * (.55 + .45 * fine) * 1.1, thread * .95) + .10 + .14 * bend; half4 o = Water(d, saturate(heat), w, high, gone) * lerp(.38, 1, saturate(max(top * 1.3, thread))) * smoothstep(-.02, .28, y + .14 * fine) * (1 - smoothstep(.75, 1, gone));
                float s = p.x * floor(more * 1.6), cell = floor(s), r = Hash(float2(cell, own)), b = Hash(float2(own + 3, cell)), life = frac(t * (1.2 + r) + b); float2 z = float2((frac(s) - .5 - (r - .5) * .4) / 1.6, y - lerp(crest, min(crest + .34, .97), life * (2 - life))); float size = (.018 + .045 * b * b) * sin(3.1416 * life) * step(.35, r) * (1 - gone); return Over(o, Drop(size - length(z), size, w));
            }
            half4 Fleck(float2 p, float what, float gone, float own, float t)
            {
                float w = max(fwidth(p.x), 1e-4), r = length(p); half4 o = 0; if (what < .5) { half k = smoothstep(.95, .35, r); o = half4(half3(.92, .93, 1.0), 1) * k * .95; } else if (what < 1.5) o = Drop(.80 - r, .80, w); else { half k = smoothstep(-w, w, .85 - abs(p.x) - abs(p.y) * .7); o = half4(lerp(Ember, half3(2.4, 1.5, .5), smoothstep(.6, .1, r)), 1) * k; } return o * (1 - gone);
            }
            // The whirl of Last Snow: arms of smoke that turn slowly inwards, a clear edge where the reach ends. extra: the blow has just fallen.
            half4 Pool(float2 p, float t, float gone, float own, float hit)
            {
                p *= 1.06; float r = length(p), w = max(fwidth(r), 1e-4), turn = r * 2.6 - t * 1.5, s = sin(turn), c = cos(turn); float2 q = float2(p.x * c - p.y * s, p.x * s + p.y * c); float n = Noise(q * 2.3 + own), m = Noise(q * 5.6 + own * 2), e = Noise(q * 11 + own), arms = .55 * n + .30 * m + .15 * e, a = atan2(q.y, q.x), three = .5 + .5 * sin(a * 3 + r * 3.0);
                float dense = smoothstep(.40, .62, arms * .72 + three * .28 + .10 * smoothstep(.5, .95, r)), edge = 1.0 - r - (m - .5) * .07 * smoothstep(.1, .5, gone), out_ = smoothstep(-w * .5, w * 1.5, edge), hold = smoothstep(gone * 1.3 - .3, gone * 1.3, .55 * arms + .45 * r); half3 col = lerp(Haze * 1.3, Soot, dense); float vein = smoothstep(.10, .0, abs(arms * .72 + three * .28 - .50)) * .30; col = lerp(col, Pale, vein * (1 - .5 * r)); 
                float al = lerp(.10, .42, dense) * lerp(.65, 1, smoothstep(.1, .8, r)); float line_ = smoothstep(w * 1.6 + .012, .004, abs(edge - .016)); col = lerp(col, Pale * 1.5, line_ * .35); al = max(al, line_ * .35); half4 o = half4(col, 1) * al * out_ * hold; float s0 = sin(t * .9), c0 = cos(t * .9); float2 g = float2(p.x * c0 + p.y * s0, p.y * c0 - p.x * s0) * 8.5, z = frac(g) - .5, id = floor(g); float h1 = Hash(id + own), h2 = Hash(id.yx + own * 2), pulse = sin(3.1416 * frac(t * (.5 + h1) + h2)), spark = (.06 + .07 * h2) * pulse * step(.86 - .10 * hit, h1) - length(z - (float2(h2, h1) - .5) * .5); half k = smoothstep(-.02, .04, spark) * out_ * hold * dense; return Over(o, half4(Ember * k, k));
            }

            half4 Paint(float2 p, float kind, float t, float gone, float own, float more, float extra, float high)
            {
                half4 o; if (kind < 2.5) o = Ring(p, t, gone, own, extra, high); else if (kind < 6.5) o = Water_(p, t, gone, own, more, extra, high); else if (kind < 7.5) o = Smoke_(p, t, gone, own, more, extra, high); else if (kind < 8.5) o = Hoop(p, t, gone, own, more, extra, high); else if (kind < 9.5) o = Wave_(p, t, gone, own, more, high); else if (kind < 10.5) o = Fleck(p, more, gone, own, t); else o = Pool(p, t, gone, own, extra); return o;
            }
            // END PAINT
            half4 frag(V i) : SV_Target { half4 c = Paint(i.a.xy, i.a.z, i.a.w, i.b.x, i.b.y, i.b.z, i.b.w, i.high); clip(c.a - .004); return Shine(c.rgb, c.a); }
            ENDHLSL
        }
    }
}
