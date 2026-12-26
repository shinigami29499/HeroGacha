// The barrier of the guard: a ball around the middle of the body, of hexagon plates of cooled lava, glowing seams between them, runes on most of them. Plate after plate catches fire, a blow sends a wave through the seams, at the end the plates fly apart.
// The more of its strength is used up, the further cracks run over the plates, the duller the seams glow, and plate after plate falls out, up to two in five. The outline stays whole.
// Its outline is a true circle on the screen, wherever it stands and however the camera looks: every point is drawn as if the ball stood in the middle of the picture (Round), without the stretching of the lens. The depth stays the real one, so whoever stands inside or before it is seen right; only what is below the floor is drawn as if it lay on it, so the floor never cuts the ball.
// _Burst: how far it is up 0..1, own number, breaking apart 0..1, flash of a stopped blow 1..0. _HitAt: where the blow met it. _Wear: how much of the strength is used up 0..1; 1: it is broken by force, the plates burst outwards.
Shader "Game/Dome"
{
    Properties { _Side ("Side", Float) = 2 }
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
            float4 _Burst, _HitAt, _Wear; float _Side;
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; float2 q : TEXCOORD1; };       // n: middle of the plate; uv: 0 in its middle .. 1 at its rim, own number; q: place on the plate
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float2 q : TEXCOORD1; float3 w : TEXCOORD2; float3 n : TEXCOORD3; float lit : TEXCOORD4; float3 v : TEXCOORD5; };       // v: place on the screen, 1 = the outline; x and y times z, or it would be bent between the corners
            // 0 the plate is in its place .. 1 it has fallen out.
            float Lost(float own) { return smoothstep(0, .10, _Wear.x - .22 - 1.9 * frac(own * 9.173)); }
            float4 Round(float3 w, out float3 v)
            {
                float3 mid = UNITY_MATRIX_M._m03_m13_m23, d = mul((float3x3)UNITY_MATRIX_V, w - mid), c = mul(UNITY_MATRIX_V, float4(mid, 1)).xyz; float2 off = (c.xy + d.xy) * ((c.z + d.z) / c.z) - (c.xy + d.xy);
                float3 at = w + mul(float3(off, 0), (float3x3)UNITY_MATRIX_V), eye = _WorldSpaceCameraPos; float4 p = TransformWorldToHClip(at), on = TransformWorldToHClip(eye + (at - eye) * ((.03 - eye.y) / min(at.y - eye.y, -.05))); if (at.y < .03) p.z = on.z / on.w * p.w;
                v = float3(d.xy / length(UNITY_MATRIX_M._m00_m10_m20) * p.w, p.w); return p;
            }
            V vert(A i)
            {
                float own = i.uv.y, b = _Burst.z; float3 c = i.n, d = i.p.xyz - c; V o;
                // the fire runs over the plates from one side of the top
                float far = distance(c, normalize(float3(.55, .75, -.35))) * .5; o.lit = saturate((_Burst.x * 1.5 - far - own * .12) * 3.2);
                d *= lerp(.55, 1, smoothstep(0, .5, o.lit)) * step(.001, o.lit) * (1 - b * b * .8) * (1 - Lost(own)); c = lerp(normalize(c + d) - d, c, saturate(b * 4));          // whole, it is bent like the ball
                float s, k; sincos(b * (2 + 6 * own) * (own > .5 ? 1 : -1), s, k); d.xy = float2(d.x * k - d.y * s, d.x * s + d.y * k); d.yz = float2(d.y * k - d.z * s, d.y * s + d.z * k);
                float fly = 1 - (1 - b) * (1 - b); c *= 1 + lerp(b * (.25 + .75 * own), fly * (.55 + 1.05 * own), _Wear.y); c.y -= b * b * .7 * own * (1 - _Wear.y);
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
            half4 frag(V i) : SV_Target
            {
                float round_ = length(i.q), own = i.uv.y, d = i.uv.x, e = fwidth(d) + .002, b = _Burst.z, t = _Time.y; half away = _Side > 1.5 ? 0 : 1;          // away: the half behind her
                float2 q = i.w.xy * 4 + i.w.z * 3 + own * 20; float n = Noise(q), fine = Noise(q * 3.1 + 4), out_ = length(i.v.xy / i.v.z), bowl = sqrt(saturate(1 - out_ * out_)), face = abs(dot(normalize(i.n), normalize(_WorldSpaceCameraPos - i.w))), rim = smoothstep(.50, .12, face);
                float far = distance(i.w, _HitAt.xyz), near = _Burst.w * _Burst.w * smoothstep(1.0, .1, far), wave = _Burst.w * smoothstep(.20, 0, abs(far - (1 - _Burst.w) * 2.8));
                half3 rock = half3(.17, .025, .02), ember = Lava(.16), red = Lava(.34), gold = Lava(.66), white = Lava(1); bool sign = frac(own * 3.77) > .30;
                float beat = .5 + .5 * sin(t * 3 + own * 6.28);
                half3 c = lerp(rock, ember, smoothstep(.42, .58, n * .7 + fine * .3 + rim * .25)); half a = lerp(.40, .70, away) + .10 * smoothstep(.42, .58, n);
                a = max(a, rim * .92); c = lerp(c, red * .75, rim * .55);
                float seam = smoothstep(.80, .97, d + (fine - .5) * .16), hot = smoothstep(.945 - e, .945 + e, d + (fine - .5) * .05);             // wide glow, thin bright heart
                float crack = smoothstep(.05, .0, abs(n - .5)) * smoothstep(.35, .75, fine) * (sign ? .35 : 1) * smoothstep(.2, .7, d);
                float rune = sign ? smoothstep(.05 + .02, .05, Rune(i.q * 1.05, own)) : 0, frame = sign ? smoothstep(.03, .012, abs(d - .70)) : 0;
                c = lerp(c, red, saturate(seam + crack * .8)); c = lerp(c, gold * lerp(.75, 1, beat), max(rune, frame * .7)); c = lerp(c, lerp(lerp(gold, white, .35), lerp(red, gold, .45), _Wear.x), hot);
                half solid = max(max(seam, hot), max(rune, max(frame * .8, crack * .7))); a = max(a, solid * lerp(1, .85, away)); c *= lerp(1, .62, away);
                a *= lerp(1, lerp(.20, 1, smoothstep(.35, .92, out_)), (1 - away) * (1 - .75 * solid) * step(b, .001));          // clearer in the middle, so that she is seen
                // The drawn line: along both sides of the hot seams, and where the bowl turns away from us.
                float ink = max(smoothstep(.945 - 3.2 * e, .945 - 1.8 * e, d + (fine - .5) * .05) * (1 - hot) * .70, max((1 - smoothstep(.13, .19, bowl)) * step(b, .001) * .80, smoothstep(.975 - e, .985, d) * step(.03, b) * .85)) * away;          // broken plates have it all around
                c = lerp(c, InkFire, ink); a = max(a, ink * .9);
                [branch] if (_Wear.x > .01) { float2 k = Cracks(i.q, own, e) * (1 - hot); c = lerp(c, red, k.y * (1 - k.x) * .45); a = max(a, k.y * .5); c = lerp(c, InkFire * lerp(1, .8, away), k.x); a = max(a, k.x * lerp(.95, .7, away)); }
                // just lit plates and struck ones glow white
                float fresh = smoothstep(1, .55, i.lit) * step(.01, i.lit), flare = saturate(near * 1.2 + wave * .9 + fresh * .8); c = lerp(c, lerp(gold, white, flare), smoothstep(.25, .6, flare) * lerp(.55, 1, solid)); a = max(a, smoothstep(.25, .6, flare) * .9);
                clip(1.02 - b - n * b * .8); a = max(a, step(.03, b) * .95);                                      // broken plates are solid and burn away
                a *= smoothstep(0, .25, i.lit);
                return half4(lerp(c, 1, _Impact) * a, a);
            }
            ENDHLSL
        }
    }
}
