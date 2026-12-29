// The weapons of Evamor (Spirits.cs), all in one draw. a: x along, y across (-1 .. 1), z what it is (0 blade, 1 its way in a blow, 2 ring, 3 bow, 4 string, 5 arrow), w own clock; b: x how much of it is gone, y own number, z and w see Spirits.cs.
// White water-light: a bright line, a clear body, a thin dark edge, drops that run off. Black smoke: a dense line, wisps, a thin pale edge so that it is seen on dark ground, a few embers.
Shader "Game/Spirit"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+14" }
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
            static const half3 Deep = half3(.150, .235, .360), Clear = half3(.420, .600, .800), Light = half3(.880, 1.040, 1.160), Core = half3(1.75, 1.85, 1.92), Edge = half3(.030, .050, .095);
            static const half3 Soot = half3(.0045, .0035, .0050), Haze = half3(.030, .025, .034), Pale = half3(.330, .290, .350), Ember = half3(2.10, .520, .040);
            // One layer over another, both with their share already in the colour.
            half4 Over(half4 low, half4 top) { return top + low * (1 - top.a); }
            // A drop: d how far inside, wide its size. Bright, with a darker lower half.
            half4 Drop(float d, float fat, float w) { half in_ = smoothstep(-w * .5, w * .8, d) * step(.003, fat); return half4(lerp(Clear, Core, smoothstep(.15, .65, d / max(fat, .002))) * in_, in_ * .95); }
            // Drops that run along x and drift away from the line. many: cells along; full: metres of the band along and across; run: how fast; far: where they begin and end.
            half4 Drops(float2 p, float2 full, float many, float run, float t, float own, float least, float2 far, float2 fat, float wrap)
            {
                float s = p.x * many - t * run, cell = floor(s), side = step(0, p.y), key = cell - wrap * floor(cell / wrap); float a = Hash(float2(key + .5, own + side * 3.7)), b = Hash(float2(own + 9.1, key + side * 5.3)), life = frac(t * (.7 + .5 * a) + b);
                float2 q = float2((frac(s) - .5 - (a - .5) * .5) / many * full.x, (abs(p.y) - lerp(far.x, far.y, life)) * full.y); float size = lerp(fat.x, fat.y, b * b) * sin(3.1416 * life) * step(least, a); float w = max(fwidth(p.y) * full.y, 1e-5); return Drop(size - length(q * float2(.72, 1)), size, w);
            }
            // A small star with four rays.
            half4 Star(float2 q, float size) { q = abs(q) / max(size, 1e-4); float d = saturate(1 - (sqrt(q.x) + sqrt(q.y))), in_ = smoothstep(.0, .22, d) * step(.002, size); return half4(Core * in_, in_ * .9); }

            half4 Water(float d, float mid, float w, float high, float open)          // d: how far inside, in parts of the half width; mid: 0 at the edge .. 1 on the line
            {
                float in_ = smoothstep(-w * .5, w, d), s = max(fwidth(mid) * .8, .05); half3 c = lerp(Deep, Clear, smoothstep(.16 - s, .16 + s, mid)); c = lerp(c, Light, smoothstep(.42 - s, .42 + s, mid)); c = lerp(c, Core, smoothstep(.74 - s, .74 + s, mid)); c = lerp(c, Edge, Drawn(d, high, open)); return half4(c, 1) * in_ * lerp(.78, .97, smoothstep(.1, .6, mid));
            }

            half4 Blade(float2 p, float t, float gone, float own, float fast, float high)
            {
                // Metres from the fist; the band is 1.162 m long and .10 m wide to each side.
                float x = p.x * 1.162 - .05, y = p.y, w = max(fwidth(y), 1e-4), whole = 1.012, end = whole * (1 - gone), f = saturate(x / whole);
                float thin = smoothstep(-.045, .10, x) * pow(saturate((end + .02 - x) / .34), .62), run = t * 1.9, n = Noise(float2(x * 9 - run * 3, own + y * 1.5 + step(0, y) * 5)), fine = Noise(float2(x * 24 - run * 7, own * 2 + step(0, y) * 9));
                // The edge is loose, the more the nearer to the point.
                float loose = .05 + .20 * f * f + .25 * gone, half_ = .30 * thin * (1 + .12 * fast) + ((n - .5) * loose + (fine - .55) * loose * .55) * smoothstep(0, .2, thin), d = half_ - abs(y); float mid = saturate(saturate(1 - abs(y) / max(.30 * thin, .02)) + (n - .5) * .22); half4 o = Water(d, mid, w, high, saturate(gone + smoothstep(.80, 1.0, f))) * step(.01, half_);
                // The line itself: from the fist to the point, whatever the edge does.
                float line_ = .062 * smoothstep(-.05, .02, x) * smoothstep(end + .03, end - .22, x) - abs(y); half k = smoothstep(-w * .5, w, line_); o = Over(o, half4(Core * 1.15 * k, k));
                // A thin thread of water winds around it and breaks off here and there.
                float turn = x * 13 - t * 4.2 + own, wind = sin(turn) * (.40 + .16 * f) * smoothstep(.02, .2, x) * (1 + .5 * gone), front = step(0, cos(turn)), cut = smoothstep(.34, .50, Noise(float2(x * 5 - t * 1.3, own + 3))) * smoothstep(end + .06, end - .05, x) * smoothstep(.0, .12, x); float th = .040 * cut - abs(y - wind) * .62; half q = smoothstep(-w * .4, w * .8, th) * step(.004, cut) * lerp(.55 * (1 - o.a), .95, front); o = Over(o, half4(lerp(Light, Core, .4) * q, q));
                o = Over(o, Drops(float2(x, y), float2(1, .10), 11, 5.0, t, own, .42 - .3 * gone, float2(.34, .95), float2(.0035, .0105), 97) * step(.04, x) * step(x, end + .10));
                // Two or three stars at the point and along the blade.
                float at = floor(t * 1.1 + own), when = frac(t * 1.1 + own), r1 = Hash(float2(at, own)), r2 = Hash(float2(own, at + 4)); o = Over(o, Star(float2(x - lerp(.35, 1.0, r1) * end, (y - (r2 - .5) * 1.0) * .10), .052 * sin(3.1416 * when) * (1 - gone))); return o;
            }
            // A clear sheet of water behind the blade: a crescent, broad at the blade, that runs out along the way of the point and tears into threads.
            half4 Wake(float2 p, float t, float gone, float own, float fast, float far)
            {
                float age = saturate(p.x), y = p.y * .5 + .5, w = max(fwidth(p.y), 1e-4), n = .6 * Noise(float2(far * 2.0 + own, y * 8 + own)) + .4 * Noise(float2(far * 3.5, y * 21 + own * 3)); float there = smoothstep(0, .5, fast) * (1 - gone);
                float low = lerp(.10, .97, pow(saturate(far), .75)) + age * .55 + (1 - there) * .9, d = (y - low) / 1.0 - (n - .30) * (.35 + .9 * age) * (1.1 - y * .55), top = 1 - y; half in_ = smoothstep(-.02, .05, d) * smoothstep(0, w * 1.2, top) * smoothstep(0, .15, there) * smoothstep(1.0, .75, age);
                float heat = saturate(d * 1.15) * (1 - .55 * far) + smoothstep(.80, .99, y) * (.75 - .55 * age) + (n - .5) * .35; float s = max(fwidth(heat) * .8, .04); half3 c = lerp(Deep * 1.5, Clear, smoothstep(.16 - s, .16 + s, heat)); c = lerp(c, Light, smoothstep(.48 - s, .48 + s, heat)); c = lerp(c, Core, smoothstep(.86 - s, .86 + s, heat)); return half4(c, 1) * in_ * lerp(.45, .92, smoothstep(.1, .7, heat));
            }
            half4 Ring(float2 p, float t, float gone, float own, float thick, float high)
            {
                float a = p.x * 6.28319, y = p.y, w = max(fwidth(y), 1e-4); float2 o_ = float2(cos(a - t * 2.4), sin(a - t * 2.4)), q = float2(cos(a - t * 4.1), sin(a - t * 4.1)); float n = Noise(o_ * 1.9 + own), m = Noise(q * 3.6 + own * 2), hole = smoothstep(gone * 1.25 - .22, gone * 1.25 + .02, Noise(o_ * 1.4 + own + 20) * .999); half4 o = 0;
                // Three streams that cross each other; the first carries the shape.
                for (int k = 0; k < 3; k++)
                {
                    float f = float(k), mid = f < .5 ? (n - .5) * .20 : .40 * sin(a * (f + 1.0) + own * f - t * (1.1 + f * .8)) * (.7 + .6 * n), fat = f < .5 ? .15 + .12 * m + .30 * thick : (.050 + .055 * Noise((f < 1.5 ? o_ : q) * 2.6 + own + f * 7)) * (1 + 1.6 * thick), cut = f < .5 ? 1 : smoothstep(.22, .42, Noise(o_.yx * 1.7 + own + f * 11)); fat *= hole * cut; float d = fat - abs(y - mid);
                    o = Over(o, Water(d, saturate(1 - abs(y - mid) / max(fat, .01) + .16 + thick * .5), w, high, f < .5 ? gone : .4 + gone) * step(.01, fat));
                }
                o = Over(o, Drops(float2(p.x, y), float2(1.476, .095), 18, 3.0, t, own, .55 - .45 * thick - .3 * gone, float2(.30, .98), float2(.003, .0095), 18) * (1 - gone)); return o;
            }

            // Smoke with one clear line of its own. d: how far inside; dense: 0 a wisp .. 1 the body.
            half4 Smoke(float d, float dense, float w, float high, float pale)
            {
                half in_ = smoothstep(-w * .5, w * 1.4, d) * lerp(.55, .97, dense); half3 c = lerp(Haze, Soot, dense); c = lerp(c, Pale, saturate(Drawn(d, -high, 0) * pale)); return half4(c * in_, in_);          // the light lies on the upper edge
            }
            // Embers: one in every few cells, glowing up and going out.
            half4 Embers(float2 p, float2 full, float many, float run, float t, float own, float least, float reach)
            {
                float s = p.x * many - t * run, cell = floor(s), a = Hash(float2(cell + .5, own)), b = Hash(float2(own + 2.3, cell + .5)), life = frac(t * (.55 + .5 * b) + a); float2 q = float2((frac(s) - .5 - (b - .5) * .6) / many * full.x, (p.y - (b * 2 - 1) * reach * (.4 + .6 * life)) * full.y); q = float2(q.x + q.y * .5, q.y - q.x * .5); float size = (.0045 + .0065 * a) * sin(3.1416 * life) * step(least, b); float d = size - (abs(q.x) * .62 + abs(q.y)), w = max(fwidth(p.y) * full.y, 1e-5); half k = smoothstep(-w * .5, w, d) * step(.002, size); return half4(lerp(Ember, half3(2.4, 1.5, .5), smoothstep(.3, .8, d / max(size, .001))) * k, k);
            }
            half4 Bow(float2 p, float t, float gone, float own, float drawn, float loose, float high)
            {
                float x = p.x, y = p.y, c = abs(x), sgn = x < 0 ? -1 : 1, w = max(fwidth(y), 1e-4), away = c * 2.6 - t * .60, out_ = saturate(gone + loose * .45);          // the smoke runs from the hand to both ends
                float body = pow(saturate(1 - c / 1.06), .60), n = Noise(float2(away * 1.5 + sgn * 9, y * 1.4 + own)), fine = Noise(float2(away * 3.4 + sgn * 5, y * 3.2 + own * 2));
                // A soft haze around it.
                float haze = saturate(1 - abs(y) / (.30 + .45 * c + .2 * out_)) * smoothstep(1.12, .85, c) * smoothstep(.25, .75, n * .6 + fine * .4); half4 o = half4(Haze, 1) * haze * haze * .55 * (1 - gone);
                // Two strands wound around each other are the body of it, one shape with one edge.
                float d = -1; for (int k = 0; k < 2; k++) { float f = float(k) * 3.14159, mid = sin(x * 4.2 + f + sin(t * .9) * .3) * (.10 + .07 * c) * (1 - .4 * drawn) + (n - .5) * (.12 + .6 * out_) * c, fat = (.185 * body + .030) * smoothstep(1.10, .72, c); d = max(d, fat - abs(y - mid)); }
                d -= (fine - .45) * .055 * (1 + 3.0 * out_) * smoothstep(.05, .3, c + out_) + max(0, out_ * 1.2 - n) * .24;
                // Licks: thin wisps that leave it to either side, bend towards the ends and thin out.
                for (int j = 0; j < 3; j++)
                {
                    float f = float(j), s = c * 1.9 - t * (.42 + .07 * f) + f * .37 + sgn * .21 + own, cell = floor(s), u = frac(s), a = Hash(float2(cell + f * 7.0, own)), side = a < .5 ? -1 : 1, from = .08 * body, mid = side * (from + (.22 + .50 * a + .2 * out_) * u * u * (1.2 + .3 * sin(u * 6 + a * 9))), fat = (.045 + .055 * a) * (1 + .6 * loose) * smoothstep(0, .25, u) * smoothstep(1.0, .35, u) * smoothstep(1.12, .9, c); d = max(d, fat - abs(y - mid) * .72 - .004);
                }
                o = Over(o, Smoke(d, .9, w, high, .55) * (1 - smoothstep(.55, 1, gone)));
                o = Over(o, Embers(float2(c * sgn, y), float2(.515, .125), 9, sgn * .55, t, own, .66 - .25 * loose - .10 * drawn, .55) * smoothstep(1.1, .9, c)); return o;
            }
            half4 Cord(float2 p, float gone, float loose, float t, float own)
            {
                float w = max(fwidth(p.y), 1e-4), y = p.y + loose * .8 * sin(p.x * 9 + t * 60) * (1 - p.x * p.x), whole = (1 - smoothstep(.1, .5, gone)) * (1 - .6 * loose), d = .42 - abs(y), k = smoothstep(-w, w, d), e = smoothstep(-w, w, .95 - abs(y)) * (1 - k); return (half4(Soot, 1) * k * .92 + half4(Pale * 1.2, 1) * e * .42) * whole;
            }
            half4 Arrow(float2 p, float t, float gone, float own, float flies, float high)
            {
                float x = p.x, y = p.y, w = max(fwidth(y), 1e-4), n = Noise(float2(x * 7 + t * 9 * flies + own, y * 2 + own)), fine = Noise(float2(x * 17 + t * 20 * flies, y * 4 + own)); float head = 1 - x; float point_ = min(head * lerp(3.2, 6.0, flies), 1) * smoothstep(lerp(.26, .16, flies), lerp(.12, .07, flies), head) * .52;          // a slim leaf of smoke, broad behind the point
                float shaft = lerp(.12, .10 + .16 * x, flies) * smoothstep(0, .12, x) * step(.02, head), tail = flies * .62 * smoothstep(0, .35, x) * smoothstep(.02, .30, head); half4 o = 0; if (flies > .5) o = Smoke(tail - abs(y + (n - .5) * .5 * head) - (1 - n) * .50 - fine * .14, .30, w * 2, high, .6);
                o = Over(o, Smoke(max(point_, shaft) - abs(y) - (fine - .4) * .08 - gone * .5, 1, w, high, 1)); return Over(o, Embers(float2(x, y), float2(lerp(.62, 1.15, flies), .075), 9, -7 * flies, t, own, .55, .6) * smoothstep(0, .2, x) * (1 - gone));
            }

            half4 Paint(float2 p, float kind, float t, float gone, float own, float more, float extra, float high)
            {
                half4 o; if (kind < .5) o = Blade(p, t, gone, own, more, high); else if (kind < 1.5) o = Wake(p, t, gone, own, more, extra); else if (kind < 2.5) o = Ring(p, t, gone, own, extra, high); else if (kind < 3.5) o = Bow(p, t, gone, own, more, extra, high); else if (kind < 4.5) o = Cord(p, gone, extra, t, own); else o = Arrow(p, t, gone, own, more, high); return o;
            }
            // END PAINT
            half4 frag(V i) : SV_Target { half4 c = Paint(i.a.xy, i.a.z, i.a.w, i.b.x, i.b.y, i.b.z, i.b.w, i.high); clip(c.a - .004); return Shine(c.rgb, c.a); }
            ENDHLSL
        }
    }
}
