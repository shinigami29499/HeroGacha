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
                V o; int k = (int)(i.p.z + .5); float4 s = _Place[k], l = _Look[k]; float far = s.z + .06; float2 q = i.p.xy * far;          // the same sum as in Areas.Point
                if (s.w > 1.5) q = float2((i.p.x * .5 + .5) * (s.z + .12) - .06, i.p.y * (l.z + .06)); else if (s.w > .5) q = float2((i.p.x * .5 + .5) * (far + .06) - .06, i.p.y * (s.z * sin(l.z) + .06));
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
                float on, run, kind = floor(look.w + .01), add = floor(now.w * .5 + .01), rest = now.w - 2.0 * add, thin = floor(rest + .01), hush = saturate((rest - thin) * 2.5), sign = floor(frac(look.w + .01) * 10.0 + .5), d = Edge(q, place, look, on, run), in_ = -d, px = max(length(float2(ddx(d), ddy(d))), .0005);
                if (d > .05) return half4(0, 0, 0, 0);
                if (kind > 2.5 && kind < 3.5) { half4 p = Plate(q, place.z, now.x, now.z, in_, px); float light = dot(_SkyTone.rgb + _SunTone.rgb * .5, half3(.3, .59, .11)); p.rgb *= lerp(.72, 1.0, saturate(light * 1.15)); return p * now.y; }
                float n = Noise(w.xz * 3.1 + 7.0), grain = Noise(w.xz * 11.0 + 3.0), snow = saturate(_Air.z * 1.6), grown = now.x, there = now.y, pulse = now.z, dash = abs(frac(on) - .5), aim = step(3.5, kind), faint = 1.0 - .55 * aim * thin;
                // Three flat tones for each kind: edge, surface, dark line.
                half3 edge, ground, ink;
                if (kind < .5) { edge = half3(1.32, .47, .035); ground = half3(1.05, .27, .02); ink = InkFire; if (sign > 3.5) { edge = half3(.80, .74, .86); ground = half3(.035, .028, .042); ink = half3(.006, .005, .008); } }          // Smoke: a pale line around dark smoke
                else if (kind < 1.5) { edge = half3(1.25, .075, .04); ground = half3(.72, .012, .018); ink = half3(.09, .006, .012); }
                else if (aim > .5) { edge = half3(1.06, 1.02, .94); ground = half3(.80, .76, .68); ink = half3(.045, .040, .050); }          // only a choice: pale, near to white; the inner area keeps the colour of the hero
                else { edge = lerp(half3(1.12, .98, .66), half3(1.00, .66, .20), snow); ground = lerp(half3(.95, .78, .42), half3(.86, .56, .16), snow); ink = InkHoly; }

                // The surface: faint everywhere, denser where it has already grown to, with a soft brighter front.
                float front = grown + (n - .5) * .05 * saturate(grown * 6.0) * saturate((1.0 - grown) * 6.0), soft = .09 / place.z, full = smoothstep(front + soft, front - soft, run) * step(.001, grown), lip = full * smoothstep(front - .10, front, run) * saturate((1.0 - grown) * 9.0);
                float core = place.w < .5 ? look.z : 0.0, far = length(q), deep = core > 0.0 ? smoothstep(core + px, core - px, far) : 0.0, a = lerp(.15, .36, full) + .18 * lip; if (kind > .5 && kind < 1.5) { float stripe = abs(frac((w.x + w.z) * 1.35) - .5) * 2.0; a += (.20 * full + .08) * smoothstep(.40, .52, stripe); }
                if (place.w < 1.5) a *= lerp(1.0, .66, smoothstep(1.2, 3.4, place.z));          // a large one covers much of the picture: calmer
                if (core > 0.0) a = lerp(a * .62, a * 1.55 + .10, deep);          // the inner area is the hot one
                a = (a * (1.0 - thin) + (.30 - .10 * thin) * exp(-max(in_, 0.0) * 6.5) * (.7 + .6 * n)) * smoothstep(-px, px, in_ - .004) * faint; half3 c = kind < .5 ? lerp(ground, half3(1.10, .10, .015), deep * .8) : lerp(ground, half3(1.05, .34, .05), aim * deep * step(.5, sign) * step(sign, 1.5)); half4 o = half4(c * a, a);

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
                half3 seen = Air(o.rgb / max(o.a, .001), w); o.rgb = lerp(seen, o.rgb / max(o.a, .001), _Impact > .5 ? 0.0 : .72 * (1.0 - _Night)) * o.a;
                return o * there;
            }
            // END PAINT
            half4 frag(V i) : SV_Target { return Paint(i.q, i.w, i.place, i.look, i.now); }
            ENDHLSL
        }
    }
}
