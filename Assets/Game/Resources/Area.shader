// The one marker for every area skill (Areas.cs): shape says where, colour and edge say who, the growing surface says when.
// All markers are squares of one mesh. They lie on the floor, above craters and burns, under all figures and their shadows. The outer rim of the drawn edge is exactly the reach of the rule.
// No edge is a hard even line (owner, 29 December 2026: "ground marker make outliner softer so it does not looked raw"), and none is broad or blurred (the same day, later: "ground marker should have thinner outliner and sharper resolution"):
// each line is thin and ends within a point or two of the picture, is only a little uneven like paint on stone, and the surface is brighter along it. The widths are in metres, but never under what a phone can draw.
// Ours: one line that swells like a brush stroke. Danger: broad rounded dashes and a striped surface, so it is known without its colour. Help: two thin lines with pearls between them.
// Aim: the line of ours in a pale colour, for a place the player is only choosing.
// Break: a heavy attack that can be broken. A solid rim round a cracked plate; the cracks light up from the middle outwards. This magenta is used for nothing else in the game.
// _Place: x z of the middle (circle) or of the point it starts from (fan, line), reach in metres, shape 0 circle 1 fan 2 line. _Look: x z the way it points, half the angle (fan, radians) or half the width (line, metres), kind + a tenth of the sign.
// For a circle _Look z is the reach of its inner area, 0 without one: that area is denser, has a solid edge of its own and holds the drawing; around it stand short strokes of even width with blunt ends, the way whoever stands there is thrown.
// _Now: how far the surface has grown 0..1, how far the marker is there 0..1, the soft pulse 0..1 (above 1: a broken plate falls to pieces, 1..2), 1 only an edge + twice the add-on + .4 if that is hidden.
// On top of the common marker every skill of a hero has a drawing of its own between edge and sign (Extra), in the same tones: thin while it waits, full where the surface has reached it.
Shader "Game/Area"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+4" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "../Stage.hlsl"
            #include "../Ink.hlsl"
            float4 _Place[12], _Look[12], _Now[12];
            struct A { float3 p : POSITION; float2 ride : TEXCOORD0; };          // p: place on the square -1..1, number of the marker; ride: how far a crater moves this point
            struct V { float4 p : SV_POSITION; float2 q : TEXCOORD0; float3 w : TEXCOORD1; nointerpolation float4 place : TEXCOORD2; nointerpolation float4 look : TEXCOORD3; nointerpolation float4 now : TEXCOORD4; };
            V vert(A i)
            {
                V o; int k = (int)(i.p.z + .5); float4 s = _Place[k], l = _Look[k]; float shape = fmod(s.w + .01, 4.0); float far = s.z + .06; float2 q = i.p.xy * far;          // the same sum as in Areas.Point
                if (shape > 1.5) q = float2((i.p.x * .5 + .5) * (s.z + .12) - .06, i.p.y * (l.z + .06)); else if (shape > .5) q = float2((i.p.x * .5 + .5) * (far + .06) - .06, i.p.y * (s.z * sin(l.z) + .06));
                float2 at = s.xy + l.xy * q.x + float2(-l.y, l.x) * q.y + i.ride; o.w = float3(at.x, .003, at.y); o.p = TransformWorldToHClip(o.w); if (_Now[k].y <= 0) o.p = float4(0, 0, -9, 1);
                o.q = q; o.place = s; o.look = l; o.now = _Now[k]; return o;
            }
            // BEGIN PAINT
            // Metres to the edge, below 0 inside. on: place along the edge in dashes; run: 0 where the surface begins .. 1 at the edge.
            float Edge(float2 q, float4 place, float4 look, out float on, out float run)
            {
                float far = length(q), reach = place.z, turn = place.w > .5 && place.w < 1.5 ? min(.34, reach * .16) : .10; float2 v;          // turn: how round the corners are, those of a fan more
                if (place.w < .5) { float n = max(6.0, 6.0 * floor(reach * 6.2832 / .52 / 6.0 + .5)); on = (atan2(q.y, q.x) / 6.2832 + .5) * n; run = far / reach; return far - reach; }
                if (place.w < 1.5) { float y = sqrt(q.y * q.y + .0009); v = float2(far - reach, y * cos(look.z) - q.x * sin(look.z)); run = far / reach; on = v.x > v.y ? atan2(y, q.x) * reach / .52 : far / .52; }
                else { v = float2(abs(q.x - reach * .5) - reach * .5, abs(q.y) - look.z); run = q.x / reach; on = v.x > v.y ? q.y / .52 : q.x / .52; }
                v += turn; return length(max(v, 0.0)) + min(max(v.x, v.y), 0.0) - turn;
            }
            float Shard(float y, float h, float tall) { return max(abs(y) * .95 + max(h - tall + .08, 0.0) * .40 - .036, max(-h, h - tall)); }
            // The shapes of a hero inside the edge, below 0 inside. on: place along the edge, one unit about half a metre; h: metres inwards from where the row stands.
            float Motif(float theme, float on, float h, float t)
            {
                float x = (frac(on) - .5) * .52, id = floor(on), even = step(abs(frac(id * .5) - .25), .3), d = 9.0;
                if (theme < 1.5)          // fire: tongues that lick inwards, a small one between two
                {
                    float tall = .19 + .045 * sin(id * 2.4 + t * 5.0), s = saturate(h / tall), y = x + .035 * sin(h * 24.0 - t * 6.0 + id) * s; d = max(abs(y) - .10 * (1.0 - s) * (.55 + s), max(-h, h - tall));
                    float s2 = saturate(h / .10); return min(d, max(abs(abs(x) - .24) - .055 * (1.0 - s2), max(-h, h - .10)));
                }
                if (theme < 2.5)          // herbs: a vine with leaves to both sides
                {
                    d = abs(h - .075 - .028 * sin(on * 6.2832)) - .009; float2 a = float2(x + .10, h - .145), b = float2(x - .13, h - .035), c = float2(x - .09, h - .165);
                    d = min(d, length(float2((a.x - a.y) * .40, (a.x + a.y) * .707)) - .030); d = min(d, length(float2((b.x - b.y) * .40, (b.x + b.y) * .707)) - .022); return min(d, length(float2((c.x + c.y) * .40, (c.x - c.y) * .707)) - .030);
                }
                if (theme < 3.5)          // water: two waves that run against each other, drops above
                {
                    d = min(abs(h - .045 - .032 * sin(on * 6.2832 + t * 1.8)) - .016, abs(h - .125 - .030 * sin(on * 6.2832 + 2.4 - t * 1.3)) - .009); return min(d, length(float2(x - .06 * even, h - .21 + .02 * even)) - .022);
                }
                if (theme < 4.5)          // ice: clusters of shards
                {
                    d = Shard(x + .12 + (h - .05) * .04, h, .11); d = min(d, Shard(x, h, .25)); d = min(d, Shard(x - .11 - (h - .05) * .04, h, .15));
                    return d;
                }
                if (theme < 5.5)          // ink: a wet brush band with dry gaps, and a thin cut of steel inside it
                {
                    d = max(-h, h - (.085 + (Noise(float2(on * 2.3, 1.7)) - .45) * .17)); d = max(d, (Noise(float2(on * 9.0, h * 46.0)) - .72) * .10);
                    return min(d, max(abs(h - .185 - x * .16) - .010 * saturate(1.0 - abs(x) / .21), abs(x) - .21));
                }
                if (theme < 6.5)          // steel: plates with a rivet at each end
                {
                    float2 q = abs(float2(x, h - .095)) - float2(.205, .060); float box = length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - .018; d = abs(box) - .013; return min(d, length(float2(abs(x) - .145, h - .095)) - .024);
                }
                if (theme < 7.5)          // her gourd and the stroke of a blade, in turn
                {
                    if (even > .5) { d = min(length(float2(x, h - .095)) - .090, length(float2(x, h - .212)) - .056); return min(d, max(abs(x - (h - .265) * .4) - .015, abs(h - .280) - .028)); }
                    return max(abs(h - .11 - x * .45) - .018 * saturate(1.0 - abs(x) / .23), abs(x) - .23);
                }
                if (theme < 8.5)          // night: a star and a crescent in turn, small stars between
                {
                    float2 q = float2(x, h - .11); d = length(float2(abs(x) - .24, h - .20)) - .016;
                    if (even > .5) { float2 p = abs(q) / .115; return min(d, (sqrt(p.x + .004) + sqrt(p.y + .004) - 1.03) * .07); }
                    return min(d, max(length(q) - .085, .074 - length(q - float2(.042, .028))));
                }
                if (theme < 9.5)          // light: rays, long and short in turn
                {
                    float y = (frac(on * 3.0) - .5) * .1733, long_ = step(abs(frac(floor(on * 3.0) * .5) - .25), .3); return min(max(abs(y) - .020, max(-h, h - lerp(.12, .24, long_))), abs(h - .012) - .012);
                }
                float s3 = saturate(h / .23), y3 = x + .065 * sin(h * 24.0 + id * 1.7 + t * 1.6) * saturate(h * 9.0); d = max(abs(y3) - .046 * (1.0 - s3), max(-h, h - .23));          // dark: wisps that curl up
                float s4 = saturate(h / .14), y4 = abs(x) - .22 + .04 * sin(h * 30.0 - t * 1.9) * saturate(h * 9.0); return min(d, max(abs(y4) - .030 * (1.0 - s4), max(-h, h - .14)));
            }

            // Signs, below 0 inside, one unit high from -1 to 1.
            float Flame(float2 p) { p.x += .16 * sin(p.y * 2.6 + .5) * smoothstep(-.8, 1.0, p.y); float t = saturate((p.y + 1.0) * .5), wide = .62 * sqrt(max(t, 0.0)) * (1.0 - t) * 2.1; float outer = max(abs(p.x) - wide, abs(p.y) - 1.0), low = saturate((p.y + .92) / 1.05), heart = abs(p.x + .03) - .30 * sqrt(max(low, 0.0)) * (1.0 - low) * 2.1; return max(outer, -max(heart, abs(p.y + .40) - .52)) * .8; }
            float Light(float2 p) { p = abs(p); return (sqrt(p.x + .004) + sqrt(p.y + .004) - 1.03) * .62; }
            float Half(float2 p) { return max(max(dot(p - float2(.15, 1.0), float2(-.865, .502)), dot(p - float2(.15, 1.0), float2(.997, -.080))), -.12 - p.y); }
            float Bolt(float2 p) { return min(Half(p), Half(-p)); }

            // The drawing of a skill: metres to it, below 0 inside. a: the angle, r: metres from the middle, u: the same as a share of the reach. Everything turns slowly or not at all.
            float Leaf_(float u, float from, float to, float side, float wide) { float t = saturate((u - from) / (to - from)); return side - wide * sqrt(t) * (1.0 - t) * 2.6 + .02 * step(.001, abs(u - clamp(u, from, to))); }
            // One dragon seen from above, in shares of the reach: the snout at the angle 0, the body behind it in a spiral that gets wider, the tail at the edge. Fins on its back, scales as thin gaps, two horns.
            float Dragon(float u, float a)
            {
                float back = frac(a / 6.28318) * 6.28318; back -= 6.28318 * step(6.0, back); float x = back * (.40 + .05 * back), side = (u - .40 - .10 * back) * .97, y = abs(side);          // x: from the snout backwards
                float fin = frac(x * 7.0) * step(0.0, side) * smoothstep(.20, .30, x) * smoothstep(2.4, 1.2, x), body = .044 * smoothstep(2.45, .35, x) + .026 * fin, gap = abs(frac(x * 14.0 - y * 9.0) - .5) / 14.0;
                float shape = max(max(y - body, .16 - x), max((.0035 - gap) * step(.22, x), x - 2.4)), head = max(y - .020 - .042 * smoothstep(.0, .11, x) * smoothstep(.24, .13, x), max(-x, x - .20));
                head = max(head, .011 - length(float2(x - .10, y - .030))); float horn = max(abs(y - .050 - (x - .15) * .40) - .013 * saturate((.34 - x) / .18), max(.15 - x, x - .34)); return min(min(shape, head), horn);
            }
            float Extra(float add, float2 q, float reach, float halfway)
            {
                float r = length(q), a = atan2(q.y, q.x), u = r / reach, t = _Time.y;
                if (add < 1.5) return min(Dragon(u, a + t * .5), Dragon(u, a + t * .5 + 3.14159)) * reach;          // they coil inwards
                if (add < 2.5)          // the burning fist: tongues of fire that shoot out of it
                {
                    float gap = halfway * .40, i = clamp(floor(a / gap + .5), -2.0, 2.0), far = .92 - .07 * abs(i), v = saturate((u - .26) / (far - .26)); return length(float2(abs(a - i * gap - .07 * sin(v * 5.0 + i)) * r, r - clamp(r, .32 * reach, (far - .05) * reach))) - reach * lerp(.048, .024, v);          // round at both ends
                }
                if (add < 3.5)          // the wall: two rows of scales, each a round shield that lies over the next row
                {
                    float n = floor(6.2832 * reach * .80 / .80 + .5), row = r > .80 * reach ? 0.0 : .5, wide = 6.2832 / n * .80 * reach, cell = (frac(a / 6.2832 * n + row) - .5) * wide, high = r - (row < .25 ? .80 : .66) * reach, round_ = wide * .5;
                    float arc = abs(length(float2(cell, high * 1.05)) - round_ + .024) - .020; return max(min(arc, max(abs(cell) - .012, high - round_ * .55)), -high);
                }
                if (add < 4.5)          // the rain: drops of fire that point at the middle
                {
                    float i = (frac(a / 2.0944 + .25) - .5) * 2.0944; return Leaf_(1.0 - u, .16, .62, abs(i) * r, reach * .075);
                }
                if (add < 5.5)          // the shelter: an open flower of eight petals, drawn in one line, a smaller one turned in it
                {
                    float w = (a + t * .10) * 4.0, c0 = abs(cos(w)), c1 = abs(sin(w)); float2 way = float2(.50 + .32 * sqrt(c0 + .02), .34 + .22 * sqrt(c1 + .02)); float2 g = float2(.64 * sin(w * 2.0) / sqrt(c0 + .02) / max(c0, .15), .44 * sin(w * 2.0) / sqrt(c1 + .02) / max(c1, .15)) * .5 / max(u, .1);
                    float large = abs(u - way.x) / sqrt(1.0 + g.x * g.x) * reach - .016, small_ = abs(u - way.y) / sqrt(1.0 + g.y * g.y) * reach - .011, vein = max(abs(sin(w)) * r * .25 * step(.7, c0) + 9.0 * step(c0, .7) - .007, abs(u - .66) * reach - .07 * reach); return min(min(large, small_), vein);
                }
                if (add > 7.5)          // Last Draught: four sprigs that grow outwards, each a stem with leaves in pairs and one at its tip
                {
                    float i8 = (frac(a / 1.5708 + .5) - .5) * 1.5708, along8 = r * cos(i8), off8 = abs(r * sin(i8)), v8 = along8 / reach, stem = max(off8 - .012, max(.26 - v8, v8 - .86) * reach);
                    float k8 = clamp(floor((v8 - .34) / .15), 0.0, 2.0); float2 g8 = float2(along8 - (.36 + .15 * k8) * reach, off8), w8 = float2(.72, .69); float f8 = dot(g8, w8) / (reach * (.30 - .05 * k8)), s8 = abs(dot(g8, float2(-w8.y, w8.x)));
                    return min(stem, min(Leaf_(f8, 0.0, 1.0, s8, reach * .060), Leaf_(v8, .72, .94, off8, reach * .050)));
                }
                if (add > 6.5)          // Herb Screen: a wreath, two rings of leaves that lie one behind the other round her, each with a vein
                {
                    float d7 = 9.0; for (int j7 = 0; j7 < 2; j7++)
                    {
                        float n7 = j7 < 1 ? 10.0 : 7.0, ring7 = (j7 < 1 ? .76 : .47) * reach, wide7 = 6.28318 / n7, b7 = a + (j7 < 1 ? t * .12 : -t * .12), i7 = (frac(b7 / wide7) - .5), side7 = r - ring7 - (j7 < 1 ? 1.0 : -1.0) * (i7 * .16) * reach;
                        float leaf7 = Leaf_(i7 + .5, .04, .96, abs(side7), reach * (j7 < 1 ? .105 : .080)); d7 = min(d7, max(leaf7, (.006 - abs(side7)) * step(i7, .28)));
                    }
                    return d7;
                }
                // The vow: feathers of light that spread outwards from her, every second one shorter, with a quill.
                float w6 = a / .5236 + .5, i6 = (frac(w6) - .5) * .5236, small = abs(frac(floor(w6) * .5) - .5) * 2.0, bow = i6 - .05 * sin((u - .3) * 5.0); float side6 = abs(bow) * r, leaf = Leaf_(u, .28, .90 - .16 * small, side6, reach * .046);
                return max(max(leaf, (.007 - side6) * step(u, .74 - .14 * small)), (.006 - abs(frac((u + side6 * .5) * 9.0) - .5) * reach / 9.0) * step(.45, u) * step(0.0, bow));
            }

            // The plate of a heavy attack: seven jagged cracks from the middle, each piece split once more.
            half4 Plate(float2 q, float reach, float grown, float pulse, float in_, float px)
            {
                const half3 hot = half3(1.30, .10, .66), deep = half3(.62, .010, .27), pale = half3(1.45, .80, 1.15), ink = half3(.055, .002, .040);
                float gone = saturate(pulse - 1.0), r = length(q), u = r / reach, soft = .045 / reach, e = px * .8;
                float s = (atan2(q.y, q.x) / 6.2832 + .5) * 7.0, id = floor(s + .5), kink = frac((id - 7.0 * floor(id / 7.0)) * .618 + .21), bend = u * (1.1 + .5 * kink) + kink * 3.0;          // every crack bends at places of its own: no row of zigzags
                float off = s - id + (abs(frac(bend) - .5) - .25) * .9 + (abs(frac(bend * 2.7 + kink) - .5) - .25) * .22, left = id + (off < 0.0 ? -1.0 : 0.0), own = frac((left - 7.0 * floor(left / 7.0)) * .618 + .13), f = off + (off < 0.0 ? .5 : -.5);
                float crack = min(abs(off) * .8976 * r, abs(u - .36 - .34 * own - f * (own > .5 ? .26 : -.22)) * reach);
                float full = smoothstep(grown + soft, grown - soft, u) * step(.001, grown), lip = full * smoothstep(grown - .09, grown, u) * saturate((1.0 - grown) * 9.0);
                float a = (lerp(.20, .50, full) + .22 * lip) * smoothstep(-px, px, in_); half4 o = half4(lerp(deep, hot, lip * .6) * a, a);
                float bed = smoothstep(.052 + e, .0, crack) * lerp(.45, .75, full), line_ = smoothstep(e, -e, crack - lerp(.006, .024, full)) * lerp(.25, .95, full);
                o = o * (1.0 - bed) + half4(ink, 1) * bed; o = o * (1.0 - line_) + half4(lerp(hot, pale, full), 1) * line_;
                float rim = abs(in_ - .034 + (Noise(q * 5.0) - .5) * .016) - max(.024, px), dark = smoothstep(.022 + e, .0, rim) * .7, edge = smoothstep(e, -e, rim) * .96; o = o * (1.0 - dark) + half4(ink, 1) * dark; o = o * (1.0 - edge) + half4(hot * (.92 + .25 * saturate(pulse)), 1) * edge;
                if (gone > 0.0) { float piece = smoothstep(-e, e, crack - gone * gone * .46), glow = smoothstep(.10, .0, crack - gone * gone * .46); o.rgb = lerp(o.rgb, pale * o.a, glow * .7); o *= piece * (1.0 - gone * gone); }
                return o;
            }

            half4 Paint(float2 q, float3 w, float4 place, float4 look, float4 now)
            {
                float theme = floor(place.w * .25 + .01); place.w -= 4.0 * theme; float on, run, kind = floor(look.w + .01), add = floor(now.w * .5 + .01), rest = now.w - 2.0 * add, thin = floor(rest + .01), hush = saturate((rest - thin) * 2.5), sign = floor(frac(look.w + .01) * 10.0 + .5), d = Edge(q, place, look, on, run), in_ = -d, px = max(length(float2(ddx(d), ddy(d))), .0005);
                if (d > .05) return half4(0, 0, 0, 0);
                if (kind > 2.5 && kind < 3.5) { half4 p = Plate(q, place.z, now.x, now.z, in_, px); float light = dot(_SkyTone.rgb + _SunTone.rgb * .5, half3(.3, .59, .11)); p.rgb *= lerp(.72, 1.0, saturate(light * 1.15)); return p * now.y; }
                float n = Noise(w.xz * 3.1 + 7.0), grain = Noise(w.xz * 11.0 + 3.0), snow = saturate(_Air.z * 1.6), grown = now.x, there = now.y, pulse = now.z, dash = abs(frac(on) - .5), aim = step(3.5, kind), faint = 1.0 - .55 * aim * thin;
                // Three flat tones for each kind: edge, surface, dark line.
                half3 edge, ground, ink;
                if (kind < .5) { edge = half3(1.32, .47, .035); ground = half3(1.05, .27, .02); ink = InkFire; if (sign > 3.5) { edge = half3(.80, .74, .86); ground = half3(.035, .028, .042); ink = half3(.006, .005, .008); } }          // Smoke: a pale line around dark smoke
                else if (kind < 1.5) { edge = half3(1.25, .075, .04); ground = half3(.72, .012, .018); ink = half3(.09, .006, .012); }
                else if (aim > .5) { edge = half3(1.06, 1.02, .94); ground = half3(.80, .76, .68); ink = half3(.045, .040, .050); }          // only a choice: pale, near to white; the inner area keeps the colour of the hero
                else { edge = lerp(half3(1.12, .98, .66), half3(1.00, .66, .20), snow); ground = lerp(half3(.95, .78, .42), half3(.86, .56, .16), snow); ink = InkHoly; }

                if (theme > .5 && aim < .5)          // the colours of the hero
                {
                    if (theme < 1.5) { edge = half3(1.32, .47, .035); ground = half3(1.05, .27, .02); ink = InkFire; }
                    else if (theme < 2.5) { edge = half3(.66, 1.05, .26); ground = half3(.19, .48, .07); ink = half3(.022, .085, .012); }
                    else if (theme < 3.5) { edge = half3(.50, .90, 1.18); ground = half3(.07, .34, .66); ink = half3(.008, .045, .13); }
                    else if (theme < 4.5) { edge = half3(.92, 1.12, 1.28); ground = half3(.34, .68, 1.00); ink = half3(.025, .11, .40); }
                    else if (theme < 5.5) { edge = half3(.82, .85, .93); ground = half3(.055, .045, .085); ink = half3(.012, .008, .022); }
                    else if (theme < 6.5) { edge = half3(1.00, .95, .80); ground = half3(.26, .30, .42); ink = half3(.035, .040, .070); }
                    else if (theme < 7.5) { edge = half3(1.10, .92, .58); ground = half3(.46, .24, .08); ink = half3(.085, .040, .010); }
                    else if (theme < 8.5) { edge = half3(1.00, .74, 1.40); ground = half3(.19, .07, .46); ink = half3(.018, .007, .060); }
                    else if (theme < 9.5) { edge = lerp(half3(1.28, 1.16, .74), half3(1.00, .66, .20), snow); ground = lerp(half3(.95, .78, .42), half3(.86, .56, .16), snow); ink = InkHoly; }
                    else { edge = half3(.74, .42, .96); ground = half3(.040, .020, .062); ink = half3(.006, .003, .012); }
                }
                // The surface: faint everywhere, denser where it has already grown to, with a soft brighter front.
                float front = grown + (n - .5) * .05 * saturate(grown * 6.0) * saturate((1.0 - grown) * 6.0), soft = .09 / place.z, full = smoothstep(front + soft, front - soft, run) * step(.001, grown), lip = full * smoothstep(front - .10, front, run) * saturate((1.0 - grown) * 9.0);
                float core = place.w < .5 ? look.z : 0.0, far = length(q), deep = core > 0.0 ? smoothstep(core + px, core - px, far) : 0.0, a = lerp(.15, .36, full) + .18 * lip; if (kind > .5 && kind < 1.5) { float stripe = abs(frac((w.x + w.z) * 1.35) - .5) * 2.0; a += (.20 * full + .08) * smoothstep(.40, .52, stripe); }
                if (place.w < 1.5) a *= lerp(1.0, .66, smoothstep(1.2, 3.4, place.z));          // a large one covers much of the picture: calmer
                if (core > 0.0) a = lerp(a * .62, a * 1.55 + .10, deep);          // the inner area is the hot one
                a = (a * (1.0 - thin) + (.30 - .10 * thin) * exp(-max(in_, 0.0) * 6.5) * (.7 + .6 * n)) * smoothstep(-px, px, in_ - .004) * faint; half3 c = kind < .5 ? lerp(ground, theme > 1.5 ? ground * 1.5 : half3(1.10, .10, .015), deep * .8) : lerp(ground, half3(1.05, .34, .05), aim * deep * step(.5, sign) * step(sign, 1.5)); half4 o = half4(c * a, a);

                // The edge. Its outer rim is the reach. body: metres to the middle of the line, less half its width; aa: half the width over which it ends, about a point of the picture.
                // thinnest: half the width a line needs so that it does not break up on a small screen.
                float body, bed = 0.0, aa = px * .75 + .003, thinnest = px * .7, uneven = (n - .5) * .010 + (grain - .5) * .004, inn = in_ + uneven;
                if (kind < .5 || aim > .5) { float swell = .5 + .5 * cos(on * 2.0944); body = abs(inn - .024) - max(.011 + .008 * swell * swell, thinnest); }
                else if (kind < 1.5) { float2 e = float2(max(dash * .52 - .135, 0.0), inn - .046); body = min(length(e) - max(.022, thinnest), abs(inn - .008) - max(.005, thinnest * .5)); bed = smoothstep(.13, .06, in_) * smoothstep(-px, px, in_) * .66; }          // the dashes lie on a dark band: seen without any colour
                else { float2 e = float2(dash * .52, inn - .062); body = min(min(abs(inn - .016) - max(.008, thinnest), abs(inn - .108) - max(.005, thinnest * .6)), length(e) - max(.014, thinnest)); }
                float line_ = smoothstep(aa, -aa, body); line_ *= .92 + .14 * grain; float dark = smoothstep(.026 + aa, .0, body) * (1.0 - saturate(line_)) * .34;
                line_ = saturate(line_) * faint; float lit = (.90 + .22 * pulse); dark = max(dark, bed * (1.0 - line_)); o = o * (1.0 - dark) + half4(ink, 1) * dark; o = o * (1.0 - line_ * .94) + half4(edge * lit, 1) * line_ * .94;

                if (core > 0.0)
                {
                    float rim_ = abs(far - core + .028) - max(.019, thinnest), many = floor(6.2832 * (core + place.z) * .5 / 1.05 + .5), side = abs((frac(atan2(q.y, q.x) / 6.2832 * many) - .5) * 6.2832 / many * far), to = (far - lerp(core, place.z, .54)) / .13;          // solid edge; short strokes, as wide outside as inside: a pointed one is read as an arrow head (never a chevron or an arrow, owner, 28 December 2026)
                    float ray = max((abs(to) - 1.0) * .13, side - .019), f = min(rim_, ray) + uneven * .6, shape = smoothstep(aa, -aa, f), under = smoothstep(.026 + aa, .0, f) * (1.0 - shape) * .55, shown = rim_ < ray ? .96 : lerp(.55, .92, max(full, thin));
                    o = o * (1.0 - under * shown) + half4(ink, 1) * (under * shown); o = o * (1.0 - shape * shown) + half4(edge * lit, 1) * (shape * shown);
                }
                if (theme > .5 && aim < .5 && thin < .5)
                {
                    float grow_ = clamp(place.z / 1.5, .65, 1.0), h = (inn - (kind > 1.5 ? .125 : .050)) / grow_, f = Motif(theme, on, h, _Time.y) * grow_, e = px * .75 + .002;
                    f = max(f, -h * grow_); float shape = smoothstep(e, -e, f), rim = smoothstep(.016 + e, .0, f) * (1.0 - shape) * .34, shown = lerp(.62, .92, max(full, thin)) * faint;
                    o = o * (1.0 - rim * shown) + half4(ink, 1) * (rim * shown); o = o * (1.0 - shape * shown) + half4(edge * lit, 1) * (shape * shown);
                }
                if (add > .5)
                {
                    float f = Extra(add, q, core > 0.0 ? core * .97 : place.z, look.z) + 9.0 * step(core, far) * step(.01, core), e = px * .75 + .002, shape = smoothstep(e, -e, f), rim = smoothstep(.016 + e, .0, f) * (1.0 - shape) * .30, shown = lerp(.34, .78, max(full, thin)) * step(d, -.10) * (1.0 - hush);
                    o = o * (1.0 - rim * shown) + half4(ink, 1) * (rim * shown); o = o * (1.0 - shape * shown) + half4(edge * lit, 1) * (shape * shown);
                }
                // The sign of the element, upright for us whatever way the marker points.
                if (sign > .5 && sign < 3.5 && thin < .5)
                {
                    float size = place.w < .5 ? (core > 0.0 ? core * .30 : place.z * .22) : place.w < 1.5 ? place.z * .30 * sin(look.z) : look.z * .50; size = clamp(size, .13, .42); float2 mid = place.w < .5 ? float2(0, 0) : float2(place.z * (place.w < 1.5 ? .62 : .5), 0), p = q - mid; p = look.xy * p.x + float2(-look.y, look.x) * p.y; p = float2(p.x, p.y * .74) / size;
                    if (max(abs(p.x), abs(p.y)) < 1.4)
                    {
                        float f = (sign < 1.5 ? Flame(p) : sign < 2.5 ? Light(p) : Bolt(p)) * size, e = px * .75 + .002, shape = smoothstep(e, -e, f), rim = smoothstep(.018 + e, .0, f) * (1.0 - shape) * .36;
                        o = o * (1.0 - rim) + half4(ink, 1) * rim; o = o * (1.0 - shape * .85) + half4(edge * lit, 1) * shape * .85;
                    }
                }
                // Paint on the floor, not a lamp: it takes a part of the light of the place, so it is calm at night.
                float day = dot(_SkyTone.rgb + _SunTone.rgb * .5, half3(.3, .59, .11)); o.rgb *= lerp(.62, 1.0, saturate(day * 1.15));
                half3 seen = Air(o.rgb / max(o.a, .001), w); o.rgb = lerp(seen, o.rgb / max(o.a, .001), _Impact > .5 ? 0.0 : .72) * o.a;
                return o * there;
            }
            // END PAINT
            half4 frag(V i) : SV_Target { return Paint(i.q, i.w, i.place, i.look, i.now); }
            ENDHLSL
        }
    }
}
