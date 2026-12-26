// The one marker for every area skill (Areas.cs): shape says where, colour and edge say who, the growing surface says when.
// All markers are squares of one mesh. They lie on the floor, above craters and burns, under all figures and their shadows. The outer rim of the drawn edge is exactly the reach of the rule.
// Ours: one line that swells like a brush stroke. Danger: broad rounded dashes and a striped surface, so it is known without its colour. Help: two thin lines with pearls between them.
// _Place: x z of the middle (circle) or of the point it starts from (fan, line), reach in metres, shape 0 circle 1 fan 2 line. _Look: x z the way it points, half the angle (fan, radians) or half the width (line, metres), kind + a tenth of the sign.
// _Now: how far the surface has grown 0..1, how far the marker is there 0..1, the soft pulse 0..1, 1 only an edge.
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
                float far = length(q), reach = place.z; float2 v; const float turn = .10;          // turn: how round the corners are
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

            half4 Paint(float2 q, float3 w, float4 place, float4 look, float4 now)
            {
                float on, run, kind = floor(look.w + .01), sign = floor(frac(look.w + .01) * 10.0 + .5), d = Edge(q, place, look, on, run), in_ = -d, px = max(length(float2(ddx(d), ddy(d))), .0005);
                if (d > px) return half4(0, 0, 0, 0);
                float n = Noise(w.xz * 3.1 + 7.0), snow = saturate(_Air.z * 1.6), grown = now.x, there = now.y, pulse = now.z, dash = abs(frac(on) - .5);
                // Three flat tones for each kind: edge, surface, dark line.
                half3 edge, ground, ink;
                if (kind < .5) { edge = half3(1.32, .47, .035); ground = half3(1.05, .27, .02); ink = InkFire; }
                else if (kind < 1.5) { edge = half3(1.25, .075, .04); ground = half3(.72, .012, .018); ink = half3(.09, .006, .012); }
                else { edge = lerp(half3(1.12, .98, .66), half3(1.00, .66, .20), snow); ground = lerp(half3(.95, .78, .42), half3(.86, .56, .16), snow); ink = InkHoly; }

                // The surface: faint everywhere, denser where it has already grown to, with a soft brighter front.
                float front = grown + (n - .5) * .05 * saturate(grown * 6.0) * saturate((1.0 - grown) * 6.0), soft = .045 / place.z, full = smoothstep(front + soft, front - soft, run) * step(.001, grown), lip = full * smoothstep(front - .10, front, run) * saturate((1.0 - grown) * 9.0);
                float a = lerp(.15, .36, full) + .18 * lip; if (kind > .5 && kind < 1.5) { float stripe = abs(frac((w.x + w.z) * 1.35) - .5) * 2.0; a += (.20 * full + .08) * smoothstep(.40, .52, stripe); }
                if (place.w < 1.5) a *= lerp(1.0, .66, smoothstep(1.2, 3.4, place.z));          // a large one covers much of the picture: calmer
                a *= 1.0 - now.w; half3 c = ground; half4 o = half4(c * a, a);

                // The edge. Its outer rim is the reach. body: metres from the rim inwards to the middle of the line, less half its width.
                float body, bed = 0.0;
                if (kind < .5) { float swell = .5 + .5 * cos(on * 2.0944); float wide = .042 + .040 * swell * swell; body = abs(in_ - .012 - wide * .5) - wide * .5; }
                else if (kind < 1.5) { float2 e = float2(max(dash * .52 - .135, 0.0), in_ - .066); body = min(length(e) - .046, abs(in_ - .013) - .010); bed = smoothstep(.142 + px, .142 - px, in_) * .72; }          // the dashes lie on a dark band: seen without any colour
                else { float2 e = float2(dash * .52, in_ - .082); body = min(min(abs(in_ - .022) - .012, abs(in_ - .142) - .007), length(e) - .026); }
                float line_ = smoothstep(px * .6, -px * .6, body), dark = smoothstep(.012 + px, .0, body) * (1.0 - line_) * .62;
                float lit = (.90 + .22 * pulse); dark = max(dark, bed * (1.0 - line_)); o = o * (1.0 - dark) + half4(ink, 1) * dark; o = o * (1.0 - line_ * .94) + half4(edge * lit, 1) * line_ * .94;

                // The sign of the element, upright for us whatever way the marker points.
                if (sign > .5 && now.w < .5)
                {
                    float size = place.w < .5 ? place.z * .22 : place.w < 1.5 ? place.z * .30 * sin(look.z) : look.z * .50; size = clamp(size, .13, .42); float2 mid = place.w < .5 ? float2(0, 0) : float2(place.z * (place.w < 1.5 ? .62 : .5), 0), p = q - mid; p = look.xy * p.x + float2(-look.y, look.x) * p.y; p = float2(p.x, p.y * .74) / size;
                    if (max(abs(p.x), abs(p.y)) < 1.4)
                    {
                        float f = (sign < 1.5 ? Flame(p) : sign < 2.5 ? Light(p) : Bolt(p)) * size, e = px * .8, shape = smoothstep(e, -e, f), rim = smoothstep(.016 + e, .0, f) * (1.0 - shape) * .55;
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
