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
            // Full precision here, no half: with half the compiler for phones (both graphics) refuses this pass and nothing of it is drawn there.
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Stage.hlsl"
            #include "Lava.hlsl"
            #include "Ink.hlsl"
            TEXTURE2D(_Map); SAMPLER(sampler_Map); float4 _Size, _Life;
            struct A { float4 p : POSITION; float3 n : NORMAL; float4 was : TANGENT; float4 kind : TEXCOORD0; float4 start : TEXCOORD1; float2 edge : TEXCOORD2; };
            struct V { float4 p : SV_POSITION; float2 lay : TEXCOORD0; float3 w : TEXCOORD1; float4 kind : TEXCOORD2; float3 light : TEXCOORD3; float3 pools : TEXCOORD4; float4 glow : TEXCOORD5; float2 edge : TEXCOORD6; };          // lay: where the paving of this point lay; glow: x embers, y how far a crack has run, z snow, w solid
            float3 Turned(float3 p, float a) { float s = sin(a), c = cos(a); p.xy = float2(p.x * c - p.y * s, p.x * s + p.y * c); s = sin(a * .7); c = cos(a * .7); p.yz = float2(p.y * c - p.z * s, p.y * s + p.z * c); return p; }
            V vert(A i)
            {
                V o; o.edge = i.edge; float t = _Life.x, back = smoothstep(0, 1, _Life.y), tc = t * (1 + .9 * smoothstep(.6, .85, _Air.y)); bool cold = _Life.w > 1.5; float3 p, n = i.n, was = i.was.xyz; bool stone = i.kind.x > 2.5, crack = i.kind.x > 1.5 && !stone;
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
                float shade = crack ? .8 : lerp(1, i.kind.w, stone ? 1 : 1 - back); o.light = Above(w, n) * shade; o.pools = Pools(w, n) * shade; o.kind = float4(i.kind.x, crack ? 1 : i.kind.y, i.kind.w, stone ? 1 : i.kind.z);
                // The embers cool from the rim inwards. Faces that look into the hole take their light.
                float cool = cold ? smoothstep(.5, 2.2, tc) : smoothstep(.7, 3.5, tc), facing = saturate(dot(n, normalize(float3(UNITY_MATRIX_M._m03 - w.x, .35, UNITY_MATRIX_M._m23 - w.z))) * .8 + .2), heat = smoothstep(0, .12, t) * min(1, _Life.w) * (1 - back);          // rain puts them out sooner
                o.glow.x = i.start.w * heat * (i.kind.x > .5 ? facing * (1 - cool) * (1 - cool) * .5 : saturate(1.25 - cool * 1.35 / (.35 + .65 * i.start.w)));
                float front = saturate(1 - exp(-11 * max(0, t - .02))) * 1.1; o.glow.y = 0; if (crack) { o.glow.y = saturate((front - i.start.w) * 7); o.glow.x = heat * saturate(1.05 - i.start.w * .75 - cool * 1.35); }
                o.glow.z = Cover(w, n.y) * lerp(1, smoothstep(1.5, 2.1, length(i.p.xz)), stone ? 0 : heat);          // around hot ground the snow is gone
                o.glow.w = 1 - smoothstep(.45, 1, _Life.y); if (!stone) o.glow.w *= saturate((.45 + t * 24 - length(i.was.xz)) * 2);          // it opens from the middle outwards within a few pictures: all at once would be a jump of brightness, most of all in snow
                return o;
            }
            // Drawn like the figures (owner, 28 December 2026: "more outlined, sharper"): clear steps of light and colour, and a dark line at every edge.
            float Per(float f) { return max(length(float2(ddx(f), ddy(f))), 1e-5); }          // how much a field changes from one pixel to the next
            float Edge(float f, float at, float per) { float w = max(per * .7, 1e-4); return smoothstep(at - w, at + w, f); }
            float Line(float px, float wide) { return 1 - smoothstep(wide, wide + max(_ScreenParams.y, 360) / 720 * .8, px); }
            float3 Cel(float3 l) { float s = log2(max(dot(l, float3(.333, .333, .333)), .004)) * 1.7, e = frac(s), w = clamp(Per(s) * .7, .01, .3); return l * exp2((floor(s) + smoothstep(.5 - w, .5 + w, e) - s) / 1.7); }
            float4 frag(V i) : SV_Target
            {
                float2 at = (i.lay - float2(0, _Size.z)) / _Size.xy; float3 map = SAMPLE_TEXTURE2D(_Map, sampler_Map, at).rgb, soft = SAMPLE_TEXTURE2D_LOD(_Map, sampler_Map, at, 5).rgb; float n = Noise(i.lay * 3.3 + _Life.z), fine = Noise(i.lay * 9.1 + _Life.z);
                // Paving as in Floor.shader; earth: the soft colour of the place, warmer and darker, lumpy.
                float unit = max(_ScreenParams.y, 360) / 720, per = Per(i.edge.x), mould = i.kind.y + (n - .5) * .55 + (fine - .5) * .22, lumps = n * .66 + fine * .34, pl = Per(lumps), pm = Per(mould); bool ring = i.edge.y < -.5, crack = i.kind.x > 1.5 && i.kind.x < 2.5; float ink = 0;          // ring: the ground itself
                float3 o = lerp(dot(map, float3(.3, .59, .11)), map, .68) * float3(.80, .81, .84); float earth = i.kind.y;
                if (ring)
                {
                    // Where paving and broken earth meet there is a line; one on the lip of the hole, one at the foot of its wall, thin ones around two ledges further down.
                    earth = i.kind.y > .001 ? Edge(mould, .5, pm) : 0; ink = Line(abs(mould - .5) / pm, unit * .5) * step(.02, i.kind.y) * step(i.kind.y, .98) * .8; float down = i.edge.x + (n - .5) * 1.3 + (fine - .5) * .5, pd = Per(down);
                    ink = max(ink, max(Line(abs(i.edge.x - 7) / per, unit * 1.5), Line(abs(i.edge.x - 5) / per, unit * .7))); ink = max(ink, max(Line(abs(down - 3.6) / pd, unit * .45), Line(abs(down - 2.1) / pd, unit * .45)) * .75);
                }
                else if (i.edge.y > 0) ink = Line(i.edge.x / per, min(i.edge.y * unit, .20 / per)) * (i.kind.x < 1.5 ? smoothstep(.06, .18, _Life.x) : 1);          // a slab has no line before it has broken out of the floor
                o = lerp(o, float3(.52, .60, .74), i.glow.z * smoothstep(.0, .16, .30 - dot(map, .33) + Noise(i.lay * 5) * .10) * .90 * (1 - earth)); o = lerp(o, (dot(soft, .33) * .6 + soft * .4) * float3(.74, .60, .52) * (.70 + .24 * Edge(lumps, .40, pl) + .26 * Edge(lumps, .62, pl)), earth); o *= lerp(1, .78, _Air.y);
                float a = i.kind.w; if (ring) a = lerp(a, min(1, a * 2.4), earth); float g = i.glow.x; bool cold = _Life.w > 1.5; float line_ = 0;          // line_: the drawn edge of a crack
                if (cold) o *= lerp(.30, 1, smoothstep(.8, 2.0, distance(i.lay, UNITY_MATRIX_M._m03_m23) / length(UNITY_MATRIX_M._m00_m10_m20) + (n - .5) * .5));
                if (crack)
                {
                    // A crack: a dark cut with a clear edge, a glowing thread in it.
                    float side = abs(i.kind.z) + (fine - .5) * .35, ps = Per(side); a *= (1 - Edge(side, .86, ps)) * i.glow.y; line_ = Edge(side, .46, ps); o *= .16; g *= (1 - Edge(side, .46, ps)) * 1.05;
                }
                else if (i.kind.x < .5) { float vein = 1 - abs(n * .62 + fine * .38 - .5) * 2; g *= .20 + .42 * n + .42 * smoothstep(.55, 1, vein); }          // embers in the ground: a soft bed, brighter veins
                float3 c = o * Cel(i.light) + (o + .02) * i.pools * 1.5; float h = lerp(saturate(g), Steps(saturate(g), 1), .85 * step(.02, g)); c = Air(c, i.w); float x = smoothstep(.2, 1, _Life.x); float3 hot = cold ? float3(.34, .58, 1.45) * ((.35 + .9 * h) * (1 - x) * (1 - x)) + Lava(h * .34) * (x * x) : Lava(h * .72); c = lerp(c, hot * (1 + _Own.xyz), smoothstep(.04, .72, h) * .90); c = lerp(c, (cold ? InkCold : InkFire) * .8, line_ * .85); c = lerp(c, cold ? float3(.010, .016, .034) : float3(.034, .014, .012), ink * .92 * (1 - smoothstep(.2, .75, _Life.y))); a *= i.glow.w;
                return float4(c * a, a);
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
            #include "Ink.hlsl"
            TEXTURE2D(_Map); SAMPLER(sampler_Map); float4 _Size, _Spot[24], _Age[24], _Met[24];
            struct V { float4 p : SV_POSITION; float2 q : TEXCOORD0; float3 w : TEXCOORD1; half3 light : TEXCOORD2; nointerpolation float4 spot : TEXCOORD3; nointerpolation float4 life : TEXCOORD4; nointerpolation float3 met : TEXCOORD5; };
            V vert(float3 p : POSITION)
            {
                V o; int i = (int)(p.z + .5); float4 s = _Spot[i]; bool snow = _Air.z > .01; float wide = s.w > 2.5 && s.w < 3.5 ? 1.12 : snow ? 1.55 : 1.12; if (s.w > 3.5 && !snow) s.z = 0;          // melted ground is only seen in snow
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
                [branch] if (_Air.z > .01 && !dome)
                {
                    // The snow is gone here: the wet paving is painted over it. The patch opens and closes from its middle.
                    float open = smoothstep(0, .7, t) * (1 - smoothstep(0, 1, back)), rim = 1.32 * open; Lay(o, map * .76 * light, smoothstep(rim, rim - .30, r + (n - .5) * .45) * saturate(open * 4)); if (kind > 3.5) return half4(Air(o.rgb / max(o.a, .001), i.w) * o.a, o.a);
                }
                half3 soot = (half3(.050, .042, .046) + .035 * fine) * light + .004; float glow = 0; half3 hot = 0;
                [branch] if (dome)
                {
                    // The barrier on the floor: only a thin ring at her feet, at the edge of the place it keeps free. No plates and nothing dark inside: they read as lowered ground (owner, 28 December 2026).
                    float apart = i.met.z, ring = abs(r + (fine - .5) * .03 - 1.0), core = smoothstep(.040, .008, ring), band = smoothstep(.11, .02, ring), on = smoothstep(0.0, .5, t);
                    float near = i.life.w * i.life.w * smoothstep(1.1, .1, distance(i.w.xz, i.met.xy)), cool = (1 - smoothstep(0, .9, apart + (n - .5) * .3)) * (1 - smoothstep(.65, 1, back));
                    glow = saturate(max(core * .55, band * .18) * on + near * band * .4) * cool; hot = Lava(glow * .80);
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
                half3 c = Air(o.rgb / max(o.a, .001), i.w) * o.a; half g = smoothstep(.04, .72, glow) * .92; c = c * (1 - g) + hot * (1 + _Own.xyz) * g; return half4(c, o.a + g * (1 - o.a));
            }
            ENDHLSL
        }
    }
}
