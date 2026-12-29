// The skills of Evamor (SpiritArt.cs) in the stuff of her weapons (Spirit.hlsl): the same mesh, a draw of its own that exists only while one of them is seen, so that the weapons stay cheap.
// a: x along, y across (-1 .. 1), z what it is (2 closed ring of water, 6 stream of water, 7 of smoke, 8 closed ring of smoke, 9 wave, 10 what flies about, 11 whirl on the floor, 12 and more: see Paint), w clock; b: x how much of it is gone, y own number, z and w see each part.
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
                float w = max(fwidth(p.x), 1e-4), r = length(p); half4 o = 0; if (what < .5) { half k = smoothstep(.95, .35, r); o = half4(half3(.92, .93, 1.0), 1) * k * .95; } else if (what < 1.5) o = Drop(.80 - r, .80, w); else if (what > 2.7) { half k = smoothstep(-w, w, .72 - length(float2(p.x, p.y * .8))); o = half4(lerp(half3(.16, .006, .012), half3(.75, .06, .05), smoothstep(.55, .1, length(p - float2(-.18, .22)))), 1) * k; } else if (what > 1.7 && what < 2.3) { float2 q = float2(p.x * 1.25, p.y) + .10 * sin(p.yx * 6 + own * 9); float d = length(q); half k = smoothstep(.62, .30, d), glow = smoothstep(1.0, .15, d); glow *= glow; o = half4(lerp(Ember, half3(2.4, 1.5, .5), smoothstep(.42, .08, d)) * k + Ember * glow * .45, saturate(k + glow * .30)); }
                else { float open_ = 1 - saturate(abs(p.x) / .92); float d = abs(p.y + .10 * p.x) / max(.46 * sqrt(open_), 1e-3); half k = smoothstep(1.0, .75, d) * step(.001, open_), glow = saturate(1 - r); glow *= glow; o = half4(lerp(Ember * 1.2, half3(2.6, 1.9, .8), smoothstep(.75, .15, d)) * k + Ember * glow * .55, saturate(k + glow * .35)); } return o * (1 - gone);
            }
            // The whirl of Last Snow: arms of smoke that turn slowly inwards, a clear edge where the reach ends. extra: the blow has just fallen; thick: 0 the floor is seen through it .. 1 hardly.
            half4 Pool(float2 p, float t, float gone, float own, float hit, float thick)
            {
                p *= 1.06; float r = length(p), w = max(fwidth(r), 1e-4), turn = r * 2.6 - t * 1.5, s = sin(turn), c = cos(turn); float2 q = float2(p.x * c - p.y * s, p.x * s + p.y * c); float n = Noise(q * 2.3 + own), m = Noise(q * 5.6 + own * 2), e = Noise(q * 11 + own), arms = .55 * n + .30 * m + .15 * e, a = atan2(q.y, q.x), three = .5 + .5 * sin(a * 3 + r * 3.0);
                float dense = smoothstep(.40, .62, arms * .72 + three * .28 + .10 * smoothstep(.5, .95, r)), edge = 1.0 - r - (m - .5) * .07 * smoothstep(.1, .5, gone), out_ = smoothstep(-w * .5, w * 1.5, edge), hold = smoothstep(gone * 1.3 - .3, gone * 1.3, .55 * arms + .45 * r); half3 col = lerp(Haze * 1.3, Soot, dense); float vein = smoothstep(.10, .0, abs(arms * .72 + three * .28 - .50)) * .30; col = lerp(col, Pale, vein * (1 - .5 * r)); 
                float al = lerp(lerp(.10, .42, dense) * lerp(.65, 1, smoothstep(.1, .8, r)), lerp(.62, .93, dense), thick); float line_ = smoothstep(w * 1.6 + .012, .004, abs(edge - .016)); col = lerp(col, Pale * 1.5, line_ * .35); al = max(al, line_ * .35); half4 o = half4(col, 1) * al * out_ * hold; float s0 = sin(t * .9), c0 = cos(t * .9); float2 g = float2(p.x * c0 + p.y * s0, p.y * c0 - p.x * s0) * 8.5, z = frac(g) - .5, id = floor(g); float h1 = Hash(id + own), h2 = Hash(id.yx + own * 2), pulse = sin(3.1416 * frac(t * (.5 + h1) + h2)), spark = (.06 + .07 * h2) * pulse * step(.86 - .10 * hit, h1) - length(z - (float2(h2, h1) - .5) * .5); half k = smoothstep(-.02, .04, spark) * out_ * hold * dense; return Over(o, half4(Ember * k, k));
            }

            // ---- the second design (SpiritForms.cs)

            // The way of a blade: broad where the blade is, thin where it came from, sharp on its outer edge, torn into threads inside. more: its length in widths.
            half4 Cut(float2 p, float t, float gone, float own, float more, float dark)
            {
                float x = p.x, y = p.y * .5 + .5, w = max(fwidth(p.y) * .5, 1e-4), n = .6 * Noise(float2(x * more * .9 + own, y * 7 + own * 2)) + .4 * Noise(float2(x * more * 1.9 - t * 2, y * 19 + own)), there = smoothstep(gone * 1.4 - .4, gone * 1.4, x + .2 * (n - .5) + .001), env = pow(saturate(x * 1.1), .85) * pow(saturate((1 - x) * 4.0), .6) * there;
                float d = y - (1 - .96 * env) - (n - .30) * .36 * env; half in_ = smoothstep(-w, w * 1.5, d) * smoothstep(0, w * 1.6, 1 - y) * smoothstep(.02, .06, env); float heat = saturate(d / max(.9 * env, .05)), thread = .6 * Noise(float2(x * more * .45 + own, y * 17 + own)) + .4 * Noise(float2(x * more * .8 + 7, y * 41 + own * 2)), open = saturate(.10 + (1 - heat) * .95 + gone * .5) * .75, full = smoothstep(open - .04, open + .07, thread), s = max(fwidth(heat) * .8, .04);
                if (dark > .5) { half3 k = lerp(Haze * 1.5, Soot, smoothstep(.05, .40, heat)); float rim = smoothstep(.83, .97, y) * smoothstep(.2, .6, env), vein = smoothstep(.13, .0, abs(heat - .62 - (n - .5) * .4)) * smoothstep(.30, .50, thread); k = lerp(k, Pale * 1.3, rim * .6); k = lerp(k, Ember * 1.1, vein * .95 * (1 - gone)); return half4(k, 1) * in_ * lerp(.12, lerp(.72, .97, heat), max(full, rim)); }
                half3 c = lerp(Deep * 1.5, Clear, smoothstep(.14 - s, .14 + s, heat)); c = lerp(c, Light, smoothstep(.46 - s, .46 + s, heat)); c = lerp(c, Core, smoothstep(.80 - s, .80 + s, heat + (thread - .5) * .3)); return half4(c, 1) * in_ * lerp(.08, lerp(.62, .97, heat), full);
            }
            // A beam: a bright line in a soft body with streaks that run along it. more: metres long, less than 0 they run towards its foot; fades: it runs out at the far end.
            half4 Shaft(float2 p, float t, float gone, float own, float more, float fades)
            {
                float x = p.x, y = abs(p.y), l = abs(more), go = more < 0 ? 1 : -1, n = Noise(float2(x * l * 1.1 + t * 3.4 * go, own + p.y * 1.6)), f = Noise(float2(x * l * .32 + t * 1.9 * go, p.y * 9 + own * 2)), half_ = (1 - .65 * gone) * (.62 + .30 * n), soft = saturate(1 - y / max(half_, .02)), body = soft * soft * (3 - 2 * soft), line_ = smoothstep(.17 * (1 - .6 * gone) * (.8 + .4 * n), .02, y);
                float ends = lerp(1, pow(saturate(1 - x), 1.3), fades) * smoothstep(-.001, .03, x), a = saturate(body * (.14 + .55 * f) + line_ * .85) * ends * (1 - gone * gone); half3 c = lerp(lerp(Clear, Light, body), Core, line_); return half4(c * a, a * .85);
            }
            // The shell a form changes in. It closes from the floor upwards and tears open again. shut: 0 .. 1.
            half4 Shell(float2 p, float t, float gone, float own, float dark, float shut)
            {
                float x = p.x, n = Noise(float2(p.y * 1.6 + own, x * 2.6 - t * 1.7)), m = Noise(float2(p.y * 4.5 + own * 2, x * 5.5 - t * 3.4)), fine = Noise(float2(p.y * 13 + own, x * 3.2 - t * 2.6)), d = 1 - length(float2(p.y * 1.02, (x - .5) * 2.12)) - (n - .5) * .34 - (m - .5) * .16, hole = smoothstep(gone * 1.35 - .30, gone * 1.35, .55 * m + .45 * fine + .001), rises = smoothstep(0, .30, shut * 1.5 - x + (n - .5) * .35), a = smoothstep(.0, .17, d) * hole * rises * (1 - smoothstep(.8, 1, gone));
                float in_ = saturate(d * 1.7), streak = smoothstep(.45, .75, fine * .7 + m * .3);
                if (dark > .5) { half3 k = lerp(Haze * 1.7, Soot, smoothstep(.0, .35, in_)); k = lerp(k, Pale * .55, streak * .45 * (1 - in_ * .5)); float vein = smoothstep(.014, .0, abs(n * .5 + fine * .5 - .46)) * in_ * smoothstep(.45, .7, m); k = lerp(k, Ember * .8, vein * .8); return half4(k * a, a) * .97; }
                half3 c = lerp(Clear, Light, smoothstep(.0, .40, in_)); c = lerp(c, Core * .9, streak * smoothstep(.1, .5, in_)); return half4(c * a, a * .96);
            }
            // A low wall of ground smoke. more: its length in heights.
            half4 Curtain(float2 p, float t, float gone, float own, float more)
            {
                float a = p.x * 6.28319, y = p.y * .5 + .5; float2 q = float2(cos(a), sin(a)) * more * .16, up = float2(y * .75 - t * .22, y * .55 + t * .16); float n = Noise(q * 1.5 + up + own), m = Noise(q * 3.6 + up * 2.2 + own * 2 + t * .1), e = Noise(q * 8 + up * 4 + own), dense = .52 * n + .32 * m + .16 * e + .24 - y * .62, k = smoothstep(.30, .62, dense), al = k * smoothstep(-.02, .10, y) * (1 - smoothstep(.62, 1, y + .25 * (m - .5))) * .92 * (1 - gone);
                half3 c = lerp(Haze * 2.0, Soot * 1.6, smoothstep(.35, .75, dense)); float lip = smoothstep(.05, .0, abs(dense - .40)); c = lerp(c, Pale * .8, lip * .55); return half4(c * al, al);
            }
            // Light on the floor: one clear edge, a thin ring that turns inside, soft rays. extra: it has just been struck.
            half4 Dawn(float2 p, float t, float gone, float own, float extra)
            {
                p *= 1.06; float r = length(p), w = max(fwidth(r), 1e-4), a = atan2(p.y, p.x); float2 dir = p / max(r, .01); float rays = Noise(dir * 5.5 + own + t * .25) * .6 + Noise(dir * 13 - own - t * .4) * .4, in_ = smoothstep(-w, w, 1 - r), rim = smoothstep(w * 1.8 + .016, .004, abs(1 - r - .018)), ring = smoothstep(w * 1.6 + .008, .002, abs(r - .74)) * smoothstep(-.15, .25, sin(a * 9 + t * 1.3)), star = smoothstep(.10, .0, abs(sin(a * 4 - t * .22)) * r) * smoothstep(.74, .30, r) * smoothstep(.02, .16, r);
                float glow = (.10 + .26 * smoothstep(.35, .75, rays) * smoothstep(.05, .9, r)) * (1 + 1.1 * extra), al = saturate(glow + rim * .85 + ring * .65 + star * .35) * in_ * (1 - gone); half3 c = lerp(Clear * 1.2, Light, saturate(glow * 1.6 + star)); c = lerp(c, Core, saturate(rim + ring * .8)); return half4(c * al, al * .80);
            }
            // turn: how it lies, radians.
            half4 Feather(float2 p, float gone, float turn)
            {
                float s = sin(turn), k = cos(turn); p = float2(p.x * k - p.y * s, p.x * s + p.y * k); p.x *= 1.5 + .9 * abs(sin(turn * .8)); float x = p.x - .16 * p.y * p.y, w = max(fwidth(p.x), 1e-4), fat = .40 * sqrt(saturate(1 - p.y * p.y)) * (.62 + .38 * p.y), d = fat - abs(x) - .05 * abs(sin((p.y * 7 + abs(x) * 6))), in_ = smoothstep(-w * .5, w, d), quill = smoothstep(w + .035, .01, abs(x)) * step(abs(p.y), .96); half3 c = lerp(Clear * 1.25, Core * .8, smoothstep(.0, .22, d)); c = lerp(c, Light * .75, quill * .5); float a = max(in_, quill) * (1 - gone); return half4(c * a, a * .92);
            }
            // A piece of a circle that is swept: x from edge to edge, y outwards. front: how far it has come.
            half4 Fan(float2 p, float t, float gone, float own, float front, float arc)
            {
                float y = p.y * .5 + .5, w = max(fwidth(y), 1e-4), n = Noise(float2(p.x * arc * 2.6 + own, y * 2.2 - t * 3.2)), f = Noise(float2(p.x * arc * 7 + own * 2, y * 2.6 - t * 4.5)), edge = front - y - (n - .5) * .07, in_ = smoothstep(-w, w * 2, edge), head = smoothstep(.17, .0, edge) * in_, sides = smoothstep(0, .05, p.x) * smoothstep(1, .95, p.x), streak = smoothstep(.42, .78, .55 * f + .45 * n) * smoothstep(.75, .0, edge); float al = saturate(in_ * (.07 + .60 * streak) + head * .85) * sides * smoothstep(0, .22, y) * (1 - smoothstep(.2, 1, gone + .35 * (n - .5))); half3 c = lerp(lerp(Clear, Light, streak), Core, head); return half4(c * al, al * .86);
            }
            // What stands behind her when she calls an ultimate: a black moon with a burning edge, or a sun of clear light.
            half4 Moon(float2 p, float t, float gone, float own, float dark)
            {
                float r = length(p), w = max(fwidth(r), 1e-4); float2 dir = p / max(r, .01); float n = Noise(dir * 2.6 + own + t * .35) * .6 + Noise(dir * 7 - own + t * .6) * .4, ray = Noise(dir * 16 + own) * .6 + Noise(dir * 34 + own * 2) * .4, far = .60, out_ = r - far, in_ = smoothstep(w, -w, out_ - .004), halo = saturate(1 - out_ / (.10 + .28 * n)) * smoothstep(-w, w, out_), rim = smoothstep(.030 + w, .004, abs(out_)) * (.55 + .45 * smoothstep(.3, .6, n)), wide = saturate(1 - out_ / (.38 * ray + .02)) * smoothstep(-w, w, out_) * smoothstep(1, .8, r), there = 1 - gone;
                if (dark > .5) { float smoke_ = Noise(p * 3.2 + own + t * .3), k = in_ * (.80 + .14 * smoke_); half4 o = half4(lerp(Soot, Haze * 1.2, smoothstep(.55, .85, smoke_)), 1) * k; float g = halo * halo; o = Over(half4(Haze * 1.5, 1) * saturate(g * .75), o); o = Over(o, half4(lerp(Ember * .8, half3(2.2, 1.7, 1.2), rim), 1) * saturate(rim * .95 + wide * .16)); return o * there; }
                float a = saturate(rim + halo * halo * .45 + wide * .40 + in_ * (.10 + .10 * n)); half3 c = lerp(lerp(Clear, Light, halo), Core, rim); return half4(c * a, a * .75) * there;
            }
            // A spear of light: x from its point (0) to its end (1). more: metres long. A leaf of light for the head, a ring under it, a thin staff.
            half4 Lance(float2 p, float t, float gone, float own, float more, float high)
            {
                float m = p.x * more, y = p.y, w = max(fwidth(y), 1e-4), head = more * .30, u = saturate(m / head), leaf = 1.30 * u * pow(saturate(1 - u), .55), n = Noise(float2(m * 5 - t * 5, own + y * 2)), staff = .15 * smoothstep(head * .7, head, m) * smoothstep(1, .80, p.x), fat = max(leaf, staff) + (n - .5) * .07 * step(.01, u), d = fat - abs(y) - gone * (.5 + n) * .8, mid = saturate(1 - abs(y) / max(fat, .02)); half4 o = Water(d, saturate(.30 + mid * .75), w, high, gone * .7) * step(.012, fat);
                float knot = smoothstep(.16, .02, abs(length(float2((m - head * 1.02) * 5.5, y * 1.15)) - .46)); half q = saturate(knot) * (1 - gone); o = Over(o, half4(Core * .9 * q, q)); float halo = saturate(1 - abs(y) / (.35 + fat)) * smoothstep(1, .3, p.x) * smoothstep(0, .05, p.x) * (1 - gone); return Over(half4(Clear * halo * .35, halo * .22), o);
            }

            // The bow of the angel: a line of light that two threads wind around, thin at both ends; x from the lower end (-1) to the upper one (1). drawn: 0 .. 1, it glows more.
            half4 Bough(float2 p, float t, float gone, float own, float drawn, float high)
            {
                float x = p.x, y = p.y, c = abs(x), g = x < 0 ? -1 : 1, w = max(fwidth(y), 1e-4), body = pow(saturate(1 - c / 1.08), .55), n = Noise(float2(c * 3.2 - t * 1.5 + g * 7, own)), fine = Noise(float2(c * 8 - t * 3.6 + g * 3, own + y * 2)), hole = smoothstep(gone * 1.25 - .22, gone * 1.25 + .02, .6 * n + .4 * fine + .001); half4 o = half4(Clear, .6) * pow(saturate(1 - abs(y) / .95), 2.4) * body * (.16 + .30 * drawn) * hole;
                for (int k = 0; k < 2; k++) { float f = float(k) * 3.14159, a = c * 8.5 - t * 2.6 + f + own + g, fat = (.060 + .05 * n) * body * hole * step(c, 1.05); o = Over(o, Water(fat - abs(y - sin(a) * (.30 + .30 * c)), .66, w, high, .3 + gone) * step(.01, fat) * lerp(.55, 1, step(0, cos(a)))); }
                float fat = (.17 + .10 * drawn) * body * (.8 + .4 * n) * hole * smoothstep(1.07, .9, c); o = Over(o, Water(fat - abs(y), saturate(.45 + (1 - abs(y) / max(fat, .02)) * .6), w, high, gone) * step(.01, fat)); o = Over(o, Star(float2((c - .97) * 5.5, y), .42 * (1 - gone))); return Over(o, Drops(float2(c, y), float2(.6, .10), 9, -2.2, t, own + g, .45, float2(.35, .95), float2(.003, .008), 97) * (1 - gone));
            }
            // The shield of the angel: a disc of clear light with a bright rim and a star of eight rays. hit: it has just stopped a blow.
            half4 Shield(float2 p, float t, float gone, float own, float hit)
            {
                float r = length(p) * 1.08, w = max(fwidth(r), 1e-4), a = atan2(p.y, p.x), n = Noise(p * 3.2 + own + t * .5), f = Noise(p * 8 - own - t * .8), in_ = smoothstep(w, -w, r - .94), rim = smoothstep(.085 + w, .02, abs(r - .90 + .02 * (n - .5))), ring = smoothstep(.028 + w, .004, abs(r - .56)), ray = smoothstep(.13, .0, abs(sin(a * 4 + t * .15)) * r) * smoothstep(.54, .22, r) + smoothstep(.10, .0, abs(cos(a * 4 + t * .15)) * r) * smoothstep(.60, .64, r) * smoothstep(.86, .74, r) * .7, boss = smoothstep(.17, .08, r), hole = smoothstep(gone * 1.3 - .3, gone * 1.3, .5 * n + .5 * f + .001);
                float glass = .16 + .22 * smoothstep(.45, .75, n) * smoothstep(.1, .9, r) + .45 * hit, line_ = saturate(max(max(rim, ring * .8), max(ray * .8, boss))), al = saturate(glass + line_ * .9) * in_ * hole; half3 c = lerp(lerp(Clear, Light, saturate(n * .8 + hit)), Core, line_); half dark = smoothstep(.03 + w, .0, abs(r - .965)) * .5; return Over(half4(Edge * dark, dark) * hole, half4(c * al, al * .92));
            }

            half4 Paint(float2 p, float kind, float t, float gone, float own, float more, float extra, float high)
            {
                if (kind > 11.5)
                {
                    if (kind < 13.5) return Cut(p, t, gone, own, more, kind - 12); if (kind < 14.5) return Shaft(p, t, gone, own, more, extra); if (kind < 15.5) return Shell(p, t, gone, own, more, extra); if (kind < 16.5) return Curtain(p, t, gone, own, more); if (kind < 17.5) return Dawn(p, t, gone, own, extra); if (kind < 18.5) return Feather(p, gone, more); if (kind < 19.5) return Star(p, .97) * (1 - gone); if (kind < 20.5) return Fan(p, t, gone, own, more, extra); if (kind < 21.5) return Moon(p, t, gone, own, more); if (kind < 22.5) return Lance(p, t, gone, own, more, high); if (kind < 23.5) return Bough(p, t, gone, own, more, high); return Shield(p, t, gone, own, extra);
                }
                half4 o; if (kind < 2.5) o = Ring(p, t, gone, own, extra, high); else if (kind < 6.5) o = Water_(p, t, gone, own, more, extra, high); else if (kind < 7.5) o = Smoke_(p, t, gone, own, more, extra, high); else if (kind < 8.5) o = Hoop(p, t, gone, own, more, extra, high); else if (kind < 9.5) o = Wave_(p, t, gone, own, more, high); else if (kind < 10.5) o = Fleck(p, more, gone, own, t); else o = Pool(p, t, gone, own, extra, more); return o;
            }
            // END PAINT
            half4 frag(V i) : SV_Target { half4 c = Paint(i.a.xy, i.a.z, i.a.w, i.b.x, i.b.y, i.b.z, i.b.w, i.high); clip(c.a - .004); return Shine(c.rgb, c.a); }
            ENDHLSL
        }
    }
}
