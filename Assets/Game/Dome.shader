// The barrier of the guard: a ball cut off by the ground, a little more than half of it, so that there is room over her head, of hexagon plates of cooled lava, glowing seams between them, runes on most of them. Plate after plate catches fire, a blow sends a wave through the seams, at the end the plates fade away calmly.
// The more of its strength is used up, the further cracks run over the plates, the duller the seams glow, and plate after plate falls out, up to two in five. The outline stays whole.
// Whoever is inside or beside it has to be seen (28 December 2026): the plates before her are thin as glass, the lines between them finer than the burning rim, and where two domes overlap only the rims stay (_Near0, _Near1: xy the middle of another dome on the screen, z its size against this one, w how much it is there).
// The shell is closed, but some plates are unstable: they hover out of it and back, thick and tilted, with a gap under them; others in every dome, more and further with the wear, none straight before her and none over the outline. A struck plate jumps out for a moment. _Part: 0 all plates, 1 only those in their place, 2 only those that stand out, which are drawn last.
// Its outline is that of a true ball on the screen, wherever it stands and however the camera looks: every point is drawn as if the ball stood in the middle of the picture (Round), without the stretching of the lens. The depth stays the real one, so whoever stands inside or before it is seen right; only what is below the floor is drawn as if it lay on it, so the floor never cuts the ball.
// _Burst: how far it is up 0..1, own number, breaking apart 0..1, flash of a stopped blow 1..0. _HitAt: where the blow met it. _Wear: how much of the strength is used up 0..1; 1: it is broken by force, the plates burst outwards, fall to the floor and are gone; z: 1 for the checks, no plate stands out.
Shader "Game/Dome"
{
    Properties { _Side ("Side", Float) = 2 _Part ("Part", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull [_Side]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            #include "Lava.hlsl"
            #include "Ink.hlsl"
            float4 _Burst, _HitAt, _Wear, _Near0, _Near1; float _Side, _Part;
            static const float Cut = -.375;          // the ground in the ball: -Fx.BallHigh / Fx.BallWide
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; float2 q : TEXCOORD1; };       // n: middle of the plate; uv: 0 in its middle .. 1 at its rim .. 2 at the lower rim of its edge, own number; q: place on the plate
            // lit: how far it burns; 0 the plate is in its place .. 1 it stands out; height over the cut at the ground
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float2 q : TEXCOORD1; float3 w : TEXCOORD2; float3 n : TEXCOORD3; float3 lit : TEXCOORD4; float3 v : TEXCOORD5; };       // v: place on the screen, 1 = the outline; x and y times z, or it would be bent between the corners
            // The turn of this plate in this dome: those with a small one come loose first and fall out first.
            float Turn(float own) { return frac(own * 5.77 + _Burst.y * .618); }
            // 0 the plate is in its place .. 1 it has fallen out.
            float Lost(float own) { return smoothstep(0, .10, _Wear.x - .22 - 1.9 * Turn(own)); }
            // 0 the plate is in its place .. 1 it stands out.
            float Loose(float own, float3 n)
            {
                float3 to = normalize(_WorldSpaceCameraPos - UNITY_MATRIX_M._m03_m13_m23); float3 p = normalize(mul((float3x3)UNITY_MATRIX_M, n)) - float3(0, .14, 0); float along = dot(p, to), beside = length(p - to * along);          // beside: how far from the line on which we see the middle of her body
                float wild = frac(own * 31.7 + _Burst.y), hover = smoothstep(-.75, .75, sin(_Time.y * (1.0 + .8 * wild) + own * 40)); hover = lerp(hover, 1, .75 * _Wear.x);
                return hover * smoothstep(0, .12, .27 + .45 * _Wear.x - Turn(own)) * smoothstep(.55, 1, _Burst.x) * max(smoothstep(.30, .46, beside), step(along, 0)) * smoothstep(.90, .76, beside) * smoothstep(.10, .24, n.y - Cut) * (1 - _Wear.z);
            }
            float4 Round(float3 w, out float3 v)
            {
                float3 mid = UNITY_MATRIX_M._m03_m13_m23, d = mul((float3x3)UNITY_MATRIX_V, w - mid), c = mul(UNITY_MATRIX_V, float4(mid, 1)).xyz; float2 off = (c.xy + d.xy) * ((c.z + d.z) / c.z) - (c.xy + d.xy);
                float3 at = w + mul(float3(off, 0), (float3x3)UNITY_MATRIX_V), eye = _WorldSpaceCameraPos; float4 p = TransformWorldToHClip(at), on = TransformWorldToHClip(eye + (at - eye) * ((.03 - eye.y) / min(at.y - eye.y, -.05))); if (at.y < .03) p.z = on.z / on.w * p.w;
                v = float3(d.xy / length(UNITY_MATRIX_M._m00_m10_m20) * p.w, p.w); return p;
            }
            V vert(A i)
            {
                float own = i.uv.y, b = _Burst.z; float3 c = i.n, d = i.p.xyz - c; V o; o.lit.z = i.p.y - Cut;
                // the fire runs over the plates from one side of the top
                float far = distance(c, normalize(float3(.55, .75, -.35))) * .5; o.lit.x = saturate((_Burst.x * 1.5 - far - own * .12) * 3.2);
                d *= lerp(.55, 1, smoothstep(0, .5, o.lit.x)) * step(.001, o.lit.x) * (1 - b * b * .8) * (1 - .45 * saturate(b * 4) * _Wear.y) * (1 - Lost(own)); c = lerp(normalize(c + d) - d, c, saturate(b * 4));          // whole, it is bent like the ball
                // out of the ball: smaller, tilted, with an edge
                float out_ = Loose(own, i.n), jump = _Burst.w * smoothstep(1, .78, _Burst.w) * smoothstep(.70, .22, distance(TransformObjectToWorld(i.n), _HitAt.xyz)) * smoothstep(.10, .24, i.n.y - Cut) * (1 - _Wear.z), wild = frac(own * 23.71 + _Burst.y), any = max(max(out_, saturate(jump * 3)), saturate(b * 4)); o.lit.y = any;
                if (_Part > .5 && (_Part > 1.5) != (any > .001)) d = 0;
                float3 side = normalize(cross(i.n, float3(sin(wild * 6.28), cos(wild * 6.28), .3))); float drift = sin(_Time.y * (1.1 + wild) + own * 40);
                d *= 1 - .13 * out_; d += i.n * dot(d, side) * (out_ * (.30 + .35 * wild + .08 * drift) + .35 * jump);
                float lift = out_ * (.055 + .06 * wild + .018 * drift) * (1 + .8 * _Wear.x) + .14 * jump + .35 * Lost(own); d -= i.n * saturate(i.uv.x - 1) * .085 * any; c += i.n * lift;
                float s, k; sincos(b * (2 + 6 * own) * (own > .5 ? 1 : -1), s, k); d.xy = float2(d.x * k - d.y * s, d.x * s + d.y * k); d.yz = float2(d.y * k - d.z * s, d.y * s + d.z * k);
                float fly = 1 - (1 - b) * (1 - b); c *= 1 + lerp(b * (.06 + .14 * own), fly * (.35 + .55 * own), _Wear.y) * float3(1, .5, 1); c.y = max(c.y - b * b * lerp(.15 * own, 2.4, _Wear.y), min(c.y, Cut + .03));
                o.w = TransformObjectToWorld(c + d); o.p = Round(o.w, o.v); o.n = normalize(TransformObjectToWorldNormal(i.n)); o.uv = i.uv; o.q = i.q; return o;
            }
            float Bar(float2 p, float2 a, float2 b) { p -= a; b -= a; return length(p - b * saturate(dot(p, b) / dot(b, b))); }
            // Six signs of our own, made of a few strokes each.
            float Rune(float2 p, float own)
            {
                float k = floor(frac(own * 7.31) * 6), g = abs(abs(p.x) + abs(p.y) - .22);
                if (k < 1) return min(g, min(Bar(p, float2(0, .22), float2(0, .42)), Bar(p, float2(.11, -.11), float2(.26, -.36))));
                if (k < 2) return min(min(Bar(p, float2(-.22, -.34), float2(-.22, .26)), Bar(p, float2(-.22, .26), float2(.22, .26))), min(Bar(p, float2(.22, .26), float2(.22, -.08)), Bar(p, float2(.22, -.08), float2(0, -.08))));
                if (k < 3) return min(min(Bar(p, float2(-.24, .06), float2(0, .34)), Bar(p, float2(0, .34), float2(.24, .06))), min(g, Bar(p, float2(0, -.22), float2(0, -.42))));
                if (k < 4) return min(min(Bar(p, float2(-.2, .3), float2(.2, .3)), Bar(p, float2(.2, .3), float2(-.16, -.02))), min(Bar(p, float2(-.16, -.02), float2(.2, -.02)), Bar(p, float2(.2, -.02), float2(-.08, -.38))));
                if (k < 5) return min(abs(max(abs(p.x), abs(p.y - .04)) - .24), min(Bar(p, float2(0, .1), float2(0, -.38)), Bar(p, float2(0, -.38), float2(.16, -.30))));
                return min(min(Bar(p, float2(0, .4), float2(0, -.4)), Bar(p, float2(0, .3), float2(.24, .1))), min(Bar(p, float2(0, .02), float2(-.24, -.16)), Bar(p, float2(-.24, -.16), float2(-.24, .1))));
            }
            // Cracks over a plate, two for each, bent, growing from one rim to the other. x: the dark line, y: the glow beside it.
            float2 Cracks(float2 p, float own, float e)
            {
                float2 o = 0; for (int k = 0; k < 2; k++)
                {
                    float h = frac(own * (5.31 + 8.17 * k) + .37 * k), a = h * 6.28318, s, c; sincos(a, s, c); float2 l = float2(p.x * c + p.y * s, p.y * c - p.x * s);
                    float run = saturate((_Wear.x * 1.35 - .10 - .45 * frac(h * 7.7) - .18 * k) * 2) * 2.3 - 1.15, off = abs(l.y + (h - .5) * .5 + (Noise(float2(l.x * 4.2, own * 40 + k * 9)) - .5) * .80), w = (.030 + .035 * _Wear.x) * saturate((run - l.x) * 2.5);
                    o = max(o, float2(smoothstep(w + e, w * .5, off) * step(.004, w), smoothstep(w * 4 + .02, w, off) * step(.004, w)));
                }
                return o;
            }
            // 1 where another dome lies over this one on the screen.
            float Over(float2 at, float4 other) { return other.w * smoothstep(1, .90, length(at * other.z + other.xy)); }
            half4 frag(V i) : SV_Target
            {
                clip(i.lit.z);
                float round_ = length(i.q), own = i.uv.y, d = min(i.uv.x, 1), edge = saturate(i.uv.x - 1), loose = i.lit.y, e = fwidth(d) + .002, b = _Burst.z, t = _Time.y; half away = _Side > 1.5 ? 0 : 1;          // away: the half behind her
                float2 q = i.w.xy * 4 + i.w.z * 3 + own * 20; float n = Noise(q), fine = Noise(q * 3.1 + 4), out_ = length(i.v.xy / i.v.z), bowl = lerp(sqrt(saturate(1 - out_ * out_)), 1, smoothstep(0, .15, loose)), middle = length(i.v.xy / i.v.z - float2(0, .10)) * 1.25, face = abs(dot(normalize(i.n), normalize(_WorldSpaceCameraPos - i.w))), rim = smoothstep(.38, .10, face), over = max(Over(i.v.xy / i.v.z, _Near0), Over(i.v.xy / i.v.z, _Near1));
                float far = distance(i.w, _HitAt.xyz), near = _Burst.w * _Burst.w * smoothstep(1.0, .1, far), wave = _Burst.w * smoothstep(.20, 0, abs(far - (1 - _Burst.w) * 2.8));
                half3 rock = half3(.17, .025, .02), ember = Lava(.16), red = Lava(.34), gold = Lava(.66), white = Lava(1); bool sign = frac(own * 3.77) > .30;
                float beat = .5 + .5 * sin(t * 3 + own * 6.28);
                half3 c = lerp(rock, ember, smoothstep(.42, .58, n * .7 + fine * .3 + rim * .25)); half a = lerp(.22, .42, away) + .08 * smoothstep(.42, .58, n);
                a = max(a, rim * .92); c = lerp(c, red * .75, rim * .55);
                float seam = smoothstep(.88, .985, d + (fine - .5) * .10), hot = smoothstep(.966 - e, .966 + e, d + (fine - .5) * .03), foot = smoothstep(.060, .040, i.lit.z + (fine - .5) * .03) * (1 - loose); hot = max(hot, foot); seam = max(seam, smoothstep(.16, .02, i.lit.z) * (1 - loose));             // wide glow, thin bright heart
                float crack = smoothstep(.05, .0, abs(n - .5)) * smoothstep(.35, .75, fine) * (sign ? .35 : 1) * smoothstep(.2, .7, d);
                float rune = sign ? smoothstep(.05 + .02, .05, Rune(i.q * 1.05, own)) : 0, frame = sign ? smoothstep(.03, .012, abs(d - .70)) : 0;
                c = lerp(c, red, saturate(seam + crack * .8)); c = lerp(c, gold * lerp(.75, 1, beat), max(rune, frame * .7)); c = lerp(c, lerp(lerp(gold, white, .35), lerp(red, gold, .45), _Wear.x), hot);
                half solid = max(max(seam, hot), max(rune, max(frame * .8, crack * .7))); a = max(a, solid * lerp(.85, .70, away)); c *= lerp(1, .62, away);
                a *= lerp(1, lerp(lerp(.10, .30, away), 1, smoothstep(.40, .95, middle)), (1 - max(.55 * max(seam, hot), .15 * solid)) * step(b, .001));          // clearer in the middle, so that she is seen
                // The drawn line: along both sides of the hot seams, and where the bowl turns away from us.
                float ink = max(smoothstep(.966 - 3.2 * e, .966 - 1.8 * e, d + (fine - .5) * .03) * (1 - hot) * .70, max((1 - smoothstep(.13, .19, bowl)) * step(b, .001) * .80, smoothstep(.975 - e, .985, d) * step(.03, b) * .85)) * away;          // broken plates have it all around
                c = lerp(c, InkFire, ink); a = max(a, ink * .9);
                [branch] if (_Wear.x > .01) { float2 k = Cracks(i.q, own, e) * (1 - hot); c = lerp(c, red, k.y * (1 - k.x) * .45); a = max(a, k.y * .5); c = lerp(c, InkFire * lerp(1, .8, away), k.x); a = max(a, k.x * lerp(lerp(.45, .85, smoothstep(.35, .92, middle)), .6, away)); }
                // A plate that stands out: dark stone with its signs, a drawn rim, and an edge that glows from below.
                [branch] if (loose > .001)
                {
                    half show = max(rune, frame * .7); half3 stone = lerp(half3(.105, .045, .05), ember, smoothstep(.50, .75, n * .7 + fine * .3) * .55); stone = lerp(stone, half3(.34, .13, .07), smoothstep(.70, .78, d) * smoothstep(.93, .90, d)); stone = lerp(stone, gold, show); stone = lerp(stone, InkFire, smoothstep(.925 - e, .925 + e, d));
                    half most = lerp(.40, .80, smoothstep(.35, .75, middle)) * lerp(1, .8, away); [branch] if (_Wear.x > .01) { float2 k = Cracks(i.q, own, e); stone = lerp(stone, red, k.y * (1 - k.x) * .5); stone = lerp(stone, InkFire, k.x); }
                    half3 below = lerp(lerp(half3(.15, .05, .045), red, smoothstep(.25, .75, edge)), gold, smoothstep(.70, .95, edge)); half on = step(.004, edge); stone = lerp(stone, below, on); most = max(most, on * .85);
                    c = lerp(c, stone * lerp(1, .7, away), loose); a = lerp(a, most, loose);
                }
                // just lit plates and struck ones glow white
                float fresh = smoothstep(1, .55, i.lit.x) * step(.01, i.lit.x), flare = saturate(near * 1.2 + wave * .9 + fresh * .8); c = lerp(c, lerp(gold, white, flare), smoothstep(.25, .6, flare) * lerp(.55, 1, solid)); a = max(a, smoothstep(.25, .6, flare) * .9);
                clip(1.02 - b * 1.25 - n * b * .8); a = max(a, step(.03, b) * lerp(.45, .92, _Wear.y));          // plates that burst are solid and burn away before they reach anybody beside her; at the calm end they stay thin
                a *= lerp(1, .22, over * smoothstep(.97, .90, out_) * step(b, .001));          // only the rims overlap
                a *= smoothstep(0, .25, i.lit.x);
                return Shine(lerp(c, 1, _Impact) * a, a);
            }
            ENDHLSL
        }
    }
}
