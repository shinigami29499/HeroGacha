// The hole after a slam (Crater.cs). The floor is flat and stays whole: every point of the hole is moved along our line of sight onto the floor. On the screen it is where it would be in a real hole,
// for the depth it lies on the floor, below all figures and their shadows. Only the flying stones are really in the air.
// _Life: x seconds since the blow, y how far it has closed again 0..1, z own number, w 1 embers glow in it .. 0 none, 2 struck by lightning: burnt black, a blue glow that turns to dull orange.
Shader "Game/Crater"
{
    Properties { _Map ("Paving", 2D) = "grey" {} _Size ("Metres of the picture, its lower edge", Vector) = (20,14,-7,0) _Write ("Writes depth", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+2" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite [_Write] Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Stage.hlsl"
            #include "Lava.hlsl"
            #include "Ink.hlsl"
            TEXTURE2D(_Map); SAMPLER(sampler_Map); float4 _Size, _Life;
            struct A { float4 p : POSITION; float3 n : NORMAL; float4 was : TANGENT; float4 kind : TEXCOORD0; float4 start : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; float2 lay : TEXCOORD0; float3 w : TEXCOORD1; half4 kind : TEXCOORD2; half3 light : TEXCOORD3; half3 pools : TEXCOORD4; half4 glow : TEXCOORD5; };          // lay: where the paving of this point lay; glow: x embers, y how far a crack has run, z snow, w solid
            float3 Turned(float3 p, float a) { float s = sin(a), c = cos(a); p.xy = float2(p.x * c - p.y * s, p.x * s + p.y * c); s = sin(a * .7); c = cos(a * .7); p.yz = float2(p.y * c - p.z * s, p.y * s + p.z * c); return p; }
            V vert(A i)
            {
                V o; float t = _Life.x, back = smoothstep(0, 1, _Life.y), tc = t * (1 + .9 * smoothstep(.6, .85, _Air.y)); bool cold = _Life.w > 1.5; float3 p, n = i.n, was = i.was.xyz; bool stone = i.kind.x > 2.5, crack = i.kind.x > 1.5 && !stone;
                if (stone)
                {
                    // Up, down, one bounce, still. Heavy: gravity is stronger than real.
                    const float g = 14; float up = i.was.y, t1 = 2 * up / g, t2 = t1 * .30, a = min(t, t1), b = clamp(t - t1, 0, t2), rest = i.kind.z;
                    p = i.start.xyz + float3(i.was.x, 0, i.was.z) * (a + b * .45); p.y = max(0, up * a - .5 * g * a * a) + max(0, up * .30 * b - .5 * g * b * b); float turn = i.was.w * (a + b * .7);
                    float grow = smoothstep(0, .05, t) * (1 - smoothstep(.15, .95, _Life.y)); p += Turned(i.p.xyz, turn) * grow; p.y += rest * grow; n = Turned(n, turn); was = p;
                }
                else
                {
                    // The ground gives way at once, slabs swing a little too far and settle; at the end everything sinks back.
                    float d = max(0, t - i.was.w), k = i.kind.x > .5 ? 1 - exp(-13 * d) * cos(16 * d) : 1 - exp(-24 * d) * (1 + 10 * d); k *= 1 - back; p = lerp(was, i.p.xyz, k); n = lerp(float3(0, 1, 0), n, saturate(k));
                }
                float3 w = TransformObjectToWorld(p); n = normalize(TransformObjectToWorldNormal(n)); o.w = w; o.lay = TransformObjectToWorld(was).xz;
                float3 place = w; if (!stone) { float3 eye = _WorldSpaceCameraPos; place = eye + (w - eye) * ((.004 - eye.y) / min(w.y - eye.y, -.05)); } o.p = TransformWorldToHClip(place);
                half shade = crack ? .8 : lerp(1, i.kind.w, stone ? 1 : 1 - back); o.light = Above(w, n) * shade; o.pools = Pools(w, n) * shade; o.kind = half4(i.kind.x, crack ? 1 : i.kind.y, i.kind.w, stone ? 1 : i.kind.z);
                // The embers cool from the rim inwards. Faces that look into the hole take their light.
                float cool = cold ? smoothstep(.5, 2.2, tc) : smoothstep(.7, 3.5, tc), facing = saturate(dot(n, normalize(float3(UNITY_MATRIX_M._m03 - w.x, .35, UNITY_MATRIX_M._m23 - w.z))) * .8 + .2), heat = smoothstep(0, .12, t) * min(1, _Life.w) * (1 - back);          // rain puts them out sooner
                o.glow.x = i.start.w * heat * (i.kind.x > .5 ? facing * (1 - cool) * (1 - cool) * .5 : saturate(1.25 - cool * 1.35 / (.35 + .65 * i.start.w)));
                float front = saturate(1 - exp(-11 * max(0, t - .02))) * 1.1; o.glow.y = 0; if (crack) { o.glow.y = saturate((front - i.start.w) * 7); o.glow.x = heat * saturate(1.05 - i.start.w * .75 - cool * 1.35); }
                o.glow.z = Cover(w, n.y) * lerp(1, smoothstep(1.5, 2.1, length(i.p.xz)), stone ? 0 : heat);          // around hot ground the snow is gone
                o.glow.w = 1 - smoothstep(.45, 1, _Life.y); if (!stone) o.glow.w *= saturate((.45 + t * 24 - length(i.was.xz)) * 2);          // it opens from the middle outwards within a few pictures: all at once would be a jump of brightness, most of all in snow
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                float2 at = (i.lay - float2(0, _Size.z)) / _Size.xy; half3 map = SAMPLE_TEXTURE2D(_Map, sampler_Map, at).rgb, soft = SAMPLE_TEXTURE2D_LOD(_Map, sampler_Map, at, 5).rgb; float n = Noise(i.lay * 3.3 + _Life.z), fine = Noise(i.lay * 9.1 + _Life.z);
                // Paving as in Floor.shader; earth: the soft colour of the place, warmer and darker, lumpy.
                half3 o = lerp(dot(map, half3(.3, .59, .11)), map, .68) * half3(.80, .81, .84); half earth = saturate(i.kind.y + (fine - .5) * .5 * step(.01, i.kind.y));
                o = lerp(o, half3(.52, .60, .74), i.glow.z * smoothstep(.0, .16, .30 - dot(map, .33) + Noise(i.lay * 5) * .10) * .90 * (1 - earth)); o = lerp(o, (dot(soft, .33) * .6 + soft * .4) * half3(.74, .60, .52) * (.62 + .50 * n + .26 * fine), earth); o *= lerp(1, .78, _Air.y);
                half a = i.kind.w; float g = i.glow.x; bool cold = _Life.w > 1.5; half line_ = 0;          // line_: the drawn edge of a crack
                if (cold) o *= lerp(.30, 1, smoothstep(.8, 2.0, distance(i.lay, UNITY_MATRIX_M._m03_m23) / length(UNITY_MATRIX_M._m00_m10_m20) + (n - .5) * .5));
                if (i.kind.x > 1.5 && i.kind.x < 2.5)
                {
                    // A crack: dark, soft at the edge, a glowing thread in it.
                    float side = abs(i.kind.z) + (fine - .5) * .5; a *= smoothstep(1, .62, side) * i.glow.y * .92; line_ = smoothstep(.38, .62, side); o *= .30; g *= smoothstep(.75, .0, side) * 1.05;
                }
                else if (i.kind.x < .5) { float vein = 1 - abs(n * .62 + fine * .38 - .5) * 2; g *= .20 + .42 * n + .42 * smoothstep(.55, 1, vein); }          // embers in the ground: a soft bed, brighter veins
                half3 c = o * i.light + (o + .02) * i.pools * 1.5; half h = saturate(g); c = Air(c, i.w); float x = smoothstep(.2, 1, _Life.x); half3 hot = cold ? half3(.34, .58, 1.45) * ((.35 + .9 * h) * (1 - x) * (1 - x)) + Lava(h * .34) * (x * x) : Lava(h * .72); c = lerp(c, hot, smoothstep(.04, .72, h) * .90); c = lerp(c, (cold ? InkCold : InkFire) * .8, line_ * .75); a *= i.glow.w;
                return half4(c * a, a);
            }
            ENDHLSL
        }
        // Everything flat that spells leave behind (Marks.cs): many squares in one draw, painted here. The second pass, so that marks and craters share one material.
        // _Spot: x z of the middle, radius, kind + a tenth of the tone; _Age: seconds, how far it has closed, own number (dome: how far it is up, how far its ring has gone, own number, flash of a blow); _Met: x z of that blow, how far the dome has broken apart.
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Stage.hlsl"
            #include "Lava.hlsl"
            TEXTURE2D(_Map); SAMPLER(sampler_Map); float4 _Size, _Spot[24], _Age[24], _Met[24];
            struct V { float4 p : SV_POSITION; float2 q : TEXCOORD0; float3 w : TEXCOORD1; half3 light : TEXCOORD2; nointerpolation float4 spot : TEXCOORD3; nointerpolation float4 life : TEXCOORD4; nointerpolation float3 met : TEXCOORD5; };
            V vert(float3 p : POSITION)
            {
                V o; int i = (int)(p.z + .5); float4 s = _Spot[i]; bool snow = _Air.z > .01; float wide = s.w > 2.5 && s.w < 3.5 ? snow ? 2.10 : 1.70 : snow ? 1.55 : 1.12; if (s.w > 3.5 && !snow) s.z = 0;          // melted ground is only seen in snow
                o.q = p.xy * wide; o.w = float3(s.x + o.q.x * s.z, .003, s.y + o.q.y * s.z); o.p = TransformWorldToHClip(o.w); o.spot = s; o.life = _Age[i]; o.met = _Met[i].xyz; float3 up = float3(0, 1, 0); o.light = Above(o.w, up) + Pools(o.w, up) * 1.5; return o;
            }
            void Lay(inout half4 o, half3 c, half a) { o.rgb = o.rgb * (1 - a) + c * a; o.a = o.a + a * (1 - o.a); }
            // A line with corners.
            float Zig(float x, float own) { float i = floor(x); return lerp(Hash(float2(i, own)), Hash(float2(i + 1, own)), x - i) - .5; }
            // Jagged lines that run out from the middle. 0..1: how much a place belongs to one. n: how many, wild: how far they swerve, thick: at their root, from: where they begin.
            float Rays(float2 q, float r, float n, float own, float wild, float thick, float from, float reach)
            {
                float x = (atan2(q.y, q.x) / 6.28318 + .5) * n, c = floor(x), best = 0; float2 next = float2(c, c + (x - c > .5 ? 1 : -1));
                for (int k = 0; k < 2; k++)
                {
                    float id = fmod(next[k] + n, n) + own * 1.37, h = Hash(float2(id, 3.7)), far = (.55 + .45 * h) * reach, off = (x - next[k] - .5 - (h - .5) * .8) / n * 6.28318 * r + (Zig(r * 5.5 + h * 9, id) * wild + Zig(r * 15 + h * 5, id + 9) * wild * .45) * min(1, r * 2.2);
                    float w = thick * (1 - .8 * saturate(r / far)); best = max(best, smoothstep(w, w * .35, abs(off)) * smoothstep(far, far * .8, r) * smoothstep(from * .7, from, r));
                }
                return best;
            }
            half3 Hot(float h, float tone, float t)
            {
                if (tone < .5) return Lava(h * .72); if (tone > 1.5) return half3(.06, .62, .56) * (.35 + 1.1 * h);
                float x = smoothstep(.2, 1, t); return half3(.34, .58, 1.45) * ((.35 + .9 * h) * (1 - x) * (1 - x)) + Lava(h * .34) * (x * x);          // lightning: blue-white, dark for a moment, then dull orange: straight from one to the other would be pink
            }
            half4 frag(V i) : SV_Target
            {
                float2 q = i.q; float r = length(q), size = i.spot.z, kind = floor(i.spot.w + .01), tone = round(frac(i.spot.w + .01) * 10), t = i.life.x, back = i.life.y, own = i.life.z; bool dome = kind == 3;
                float n = Noise(i.w.xz * 3.3 + own), fine = Noise(i.w.xz * 9.1 + own), rain = smoothstep(.6, .85, _Air.y), tc = t * (1 + .9 * rain); half4 o = 0; float pix = fwidth(i.w.x);
                half3 map = SAMPLE_TEXTURE2D(_Map, sampler_Map, (i.w.xz - float2(0, _Size.z)) / _Size.xy).rgb; map = lerp(dot(map, half3(.3, .59, .11)), map, .68) * half3(.80, .81, .84) * lerp(1, .78, _Air.y); half3 light = i.light;
                [branch] if (_Air.z > .01)
                {
                    // The snow is gone here: the wet paving is painted over it. The patch opens and closes from its middle.
                    float open = dome ? t * (1 - smoothstep(.15, 1, back)) : smoothstep(0, .7, t) * (1 - smoothstep(0, 1, back)), rim = (dome ? 1.95 : 1.32) * open; Lay(o, map * .76 * light, smoothstep(rim, rim - .30, r + (n - .5) * .45) * saturate(open * 4)); if (kind > 3.5) return half4(Air(o.rgb / max(o.a, .001), i.w) * o.a, o.a);
                }
                half3 soot = (half3(.050, .042, .046) + .035 * fine) * light + .004; float glow = 0; half3 hot = 0;
                [branch] if (dome)
                {
                    // The plates of the barrier (Dome.shader), seen flat: they catch fire from her feet outwards up to where the ball stands in the floor (r = 1), only a little past it: more would look like a flat foot under the ball. Calmer than the dome; one plate after the other fades out at the edge.
                    const float cell = .36; float2 s = float2(1, 1.7320508), h = s * .5, p = q * size / cell, a = p - s * floor(p / s) - h, b = p - h - s * floor((p - h) / s) - h, g = dot(a, a) < dot(b, b) ? a : b, id = p - g; float ap = abs(g.x) * 2, d = max(ap, dot(abs(g), h) * 2), e = pix * 2 / cell + .002;
                    float apart = i.met.z, plate = Hash(id + own), lit = saturate((t * 2.1 - length(id) * cell / size - plate * .15) * 3.2), dim = lerp(.35, 1, smoothstep(.45, .95, r)), in_ = smoothstep(1.24, 1.04, r + (plate - .5) * .22 + (n - .5) * .10), cool = 1 - smoothstep(0, .9, apart + (n - .5) * .3);
                    float seam = smoothstep(.80, .97, d + (fine - .5) * .16), heart = smoothstep(.945 - e, .945 + e, d + (fine - .5) * .05), beat = .5 + .5 * sin(_Time.y * 3 + plate * 6.28);
                    float ring = r + (fine - .5) * .05, band = ring > 1 ? exp((1 - ring) * 5) : smoothstep(.86, 1, ring), core = smoothstep(.06, .0, abs(ring - 1.0)), on = smoothstep(.5, .95, t), ash = smoothstep(.36, .08, abs(r - 1.06) + (n - .5) * .24) * smoothstep(1.50, 1.38, r);          // where the dome stands: a bright line, its light on the ground outside
                    float near = i.life.w * i.life.w * smoothstep(1.1, .1, distance(i.w.xz, i.met.xy)), fresh = smoothstep(1, .4, lit) * step(.01, lit);
                    Lay(o, soot * .8, max(ash * .92, seam * in_ * .50) * smoothstep(0, .5, apart) * (1 - smoothstep(.65, 1, back)));          // what stays: a scorched ring and the burnt seams
                    Lay(o, lerp(half3(.075, .026, .026), half3(.17, .035, .02), smoothstep(.42, .60, n)) * (.2 + light * .9), in_ * lit * lerp(.55, .86, smoothstep(.2, .9, r)) * cool);
                    glow = max(max(seam * .30 * dim, heart * (.52 + .12 * beat) * dim) * in_ * lit, max(band * .46, core * .80) * on); glow = saturate(glow + (near * .5 + fresh * .30) * in_ * (.25 + seam)) * cool; glow = max(glow, smoothstep(.60, .95, fine) * ash * smoothstep(.4, .9, apart) * .55 * (1 - smoothstep(.1, .6, back)));
                    hot = Lava(glow * .80);
                }
                else
                {
                    float run = 1 - exp(-12 * t), left = smoothstep(1.11, 1.0, r) * (1 - smoothstep(.15, 1, back + (n - .5) * .2 * step(.001, back)));
                    [branch] if (kind < .5)
                    {
                        float e = r + (n - .5) * .75 + (fine - .5) * .25; Lay(o, lerp(soot, soot * 2.2, smoothstep(.35, 0, e)), smoothstep(.92, .22, e) * .66 * left * run); glow = smoothstep(.60, .05, e) * (.35 + .65 * fine) * (1 - smoothstep(.1, 1.1, tc)) * run;
                    }
                    else [branch] if (kind < 1.5)
                    {
                        // A shallow dent: the paving once more, lit as if it sloped towards the middle, then soot and cracks.
                        float rd = r / .58 + (n - .5) * .22, slope = smoothstep(1.02, .80, rd) * smoothstep(.15, .75, rd); float2 way = q / max(r, .001), sun = normalize(_Sun.xz + .0001); half shade = (1 - .95 * slope * dot(way, sun)) * lerp(1, .74, smoothstep(1, .55, rd));
                        Lay(o, map * light * max(shade, .3), smoothstep(1.08, .95, rd) * left * run); Lay(o, soot, smoothstep(.95, .10, rd + (fine - .5) * .5) * .42 * left * run);
                        float line_ = max(Rays(q, r, 6, own, .30, .042, .02, 1), Rays(q, r, 11, own + 20, .30, .020, .30, .80)) * smoothstep(run * 1.1, run * 1.1 - .12, r); Lay(o, soot * .8, line_ * .86 * left); glow = line_ * (1 - smoothstep(.0, .70, r)) * (1 - smoothstep(.15, 1.3, tc)) * .62;
                    }
                    else
                    {
                        float e = r * 2.0 + (n - .5) * .7 + (fine - .5) * .2, line_ = max(Rays(q, r, 8, own, .34, .040, .12, 1), Rays(q, r, 15, own + 20, .36, .020, .34, .80)); float soft = max(line_, .55 * Rays(q, r, 8, own, .34, .115, .12, 1)); float shown = smoothstep(run * 1.15, run * 1.15 - .15, r);
                        Lay(o, soot, max(smoothstep(1.25, .45, e) * .72, soft * shown * .80) * left * run); glow = max(line_ * shown * (1 - .55 * r), smoothstep(.8, .3, e) * .35) * (1 - smoothstep(.35, 1.9, tc + r * .5)) * .9;
                    }
                    hot = Hot(glow, tone, t);
                }
                half3 c = Air(o.rgb / max(o.a, .001), i.w) * o.a; half g = smoothstep(.04, .72, glow) * .92; c = c * (1 - g) + hot * g; return half4(c, o.a + g * (1 - o.a));
            }
            ENDHLSL
        }
    }
}
