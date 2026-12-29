// The new shell of Lin's Fire Dome (owner, 29 December 2026, with a picture: "lin can u do bomb like this? if not keep current"): one smooth ball of fire, cut off by the ground, up which round tongues of fire climb. Our own drawing, nothing of the pack is used. Behind Storm.On; without it Dome.shader draws the plates.
// The bands are drawn in clear steps, like the rest of her fire: dark brown, red, orange, yellow. Whoever is inside or beside it has to be seen: before her the bands are few, thin and torn open, dense only near the outline and behind her; where two domes overlap only the rims stay (_Near0, _Near1: xy the middle of another dome on the screen, z its size against this one, w how much it is there).
// The more of its strength is used up, the slower, thinner and darker the bands; the ball stays closed. A stopped blow sends a bright wave from where it hit. Broken by force the shell tears and flies outwards; at the end of its time it spins faster (Storm) and goes out.
// Its outline is that of a true ball on the screen, see Round in Dome.shader.
// _Burst: how far it is up 0..1, own number, breaking apart 0..1, flash of a stopped blow 1..0. _HitAt: where the blow met it, w: how far the bands have run. _Wear: how much of the strength is used up 0..1; 1: broken by force.
Shader "Game/Firedome"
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
            #include "../Noise.hlsl"
            #include "../Ink.hlsl"
            float4 _Burst, _HitAt, _Wear, _Near0, _Near1; float _Side;
            static const float Cut = -.375;          // the ground in the ball: -Fx.BallHigh / Fx.BallWide
            struct A { float4 p : POSITION; };
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; float3 n : TEXCOORD1; float3 v : TEXCOORD2; };       // n: place on the ball, not turned; v: place on the screen, 1 = the outline; x and y times z
            float4 Round(float3 w, out float3 v)
            {
                float3 mid = UNITY_MATRIX_M._m03_m13_m23, d = mul((float3x3)UNITY_MATRIX_V, w - mid), c = mul(UNITY_MATRIX_V, float4(mid, 1)).xyz; float2 off = (c.xy + d.xy) * ((c.z + d.z) / c.z) - (c.xy + d.xy);
                float3 at = w + mul(float3(off, 0), (float3x3)UNITY_MATRIX_V), eye = _WorldSpaceCameraPos; float4 p = TransformWorldToHClip(at), on = TransformWorldToHClip(eye + (at - eye) * ((.03 - eye.y) / min(at.y - eye.y, -.05))); if (at.y < .03) p.z = on.z / on.w * p.w;
                v = float3(d.xy / length(UNITY_MATRIX_M._m00_m10_m20) * p.w, p.w); return p;
            }
            V vert(A i)
            {
                V o; float b = _Burst.z, fly = 1 - (1 - b) * (1 - b); float3 c = i.p.xyz; o.n = c;
                c *= 1 + fly * lerp(.06, .42, _Wear.y) * float3(1, .6, 1); c.y = max(c.y, Cut);
                o.w = TransformObjectToWorld(c); o.p = Round(o.w, o.v); return o;
            }
            // Moving noise that closes round the ball: x runs once round it in "round" steps.
            float Weave(float2 p, float round, float own)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f); float a = i.x - round * floor(i.x / round), b = i.x + 1 - round * floor((i.x + 1) / round), y = i.y + own;
                return lerp(lerp(Hash(float2(a, y)), Hash(float2(b, y)), f.x), lerp(Hash(float2(a, y + 1)), Hash(float2(b, y + 1)), f.x), f.y);
            }
            // 1 where another dome lies over this one on the screen.
            float Over(float2 at, float4 other) { return other.w * smoothstep(1, .90, length(at * other.z + other.xy)); }
            half4 frag(V i) : SV_Target
            {
                float3 p = normalize(i.n);
                float2 at = i.v.xy / i.v.z; float away = _Side > 1.5 ? 0 : 1, out_ = length(at), middle = length(at - float2(0, .10)) * 1.25, b = _Burst.z, worn = _Wear.x * (1 - _Wear.y), force = b * _Wear.y;
                float round_ = atan2(p.z, p.x) / 6.28318 + .5, high = (p.y - Cut) / (1 - Cut), own = floor(_Burst.y), run = _HitAt.w;
                // Tongues that climb up the ball from the ground, sway and close round it, about a third narrower than the bands before them; the higher, the fewer, so that whoever is inside stays seen (design lead and coordinator, 29 December 2026).
                float bend = Weave(float2(round_ * 7, high * 1.8 - run * .9 + 9), 7, own) - .5, curl = Weave(float2(round_ * 14, high * 3.8 - run * 1.6 + 70), 14, own + 20) - .5, y = round_ * 15 + bend * 2.0 * saturate(high * 2 + .3) + curl * .9;
                float band = 1 - abs(frac(y) - .5) * 2, body = Weave(float2(round_ * 9, high * 2.4 - run * 1.3 + 20), 9, own + 40), lump = Weave(float2(round_ * 24, high * 5 - run * 2.4 + 50), 24, own + 90) * 2 - 1, rolls = saturate(sqrt(lump * lump + .02) * 1.3), h = smoothstep(0, 1, band) * .42 + body * .38 + rolls * .20, crown = smoothstep(.74, .90, high); h *= 1 - .85 * crown;          // rolls: round billows, so no tongue ends in a point; crown: they end before the top, where all would meet in a star
                [branch] if (force > 0) h = lerp(h, Weave(float2(round_ * 18, high * 5.4 + 60), 18, own + 11) * .94 + body * .06, smoothstep(0, .20, force));          // broken by force it tears into round pieces, not along its bands, which would leave pointed slivers
                // Where her body is seen through the ball: before it the fire is nearly gone, behind it calm and dark, so that she stands out (owner, 29 December 2026: she was washed out inside).
                float body_ = smoothstep(1.20, .72, length((at - float2(0, .06)) * float2(1.70, 1.45))), window = body_ * (1 - away);
                // How hot a place has to be to burn at all: broad bands behind her and near the outline, narrow ones before her.
                float open = smoothstep(.45, .98, middle), need = lerp(lerp(.58, .44, open) + .20 * smoothstep(.25, .80, high) * (1 - .6 * open), .42 + .12 * smoothstep(.4, .9, high), away) + .03 * worn + crown * (1 - .7 * smoothstep(.86, .95, out_)) + b * lerp(1.1, .60, _Wear.y);
                [branch] if (worn > .05) need += smoothstep(.70 - .28 * worn, .80 - .28 * worn, Weave(float2(round_ * 6, high * 2.6 - run * .4 + 30), 6, own + 7)) * .16 * smoothstep(.05, .3, worn) * (1 - .7 * smoothstep(.85, .97, out_));          // worn: the bands get thinner in round places, but the ball stays closed; the darker colour tells the rest
                float edge = Noise(float2(at.x * 3.1 + own, at.y * 3.1 - run * 1.3)) - .5, fine = Noise(float2(at.x * 8 + own, at.y * 8 - run * 2.6)) - .5, ring = smoothstep(.925, .950, out_ + edge * .11 + fine * .05) * (1 - away) * (1 - smoothstep(0, lerp(.35, .14, _Wear.y), b)); need -= ring * .6;          // the outline burns all round, at every moment, now broad, now only a line, in flames that climb
                // It rises from the ground: the fire climbs up the ball.
                float climb = high - _Burst.x * 1.35 + .22 + (h - .5) * .5; need += saturate(climb * 4) * 2;
                float e = clamp(fwidth(h) * .8, .006, .05), full = smoothstep(need - e, need + e, h);
                // Clear steps from the ragged edge to the heart of a band.
                float heat = lerp((h - need) * 2.5 + .05, .10 + .55 * h * h + edge * .5 + fine * .4, ring) - .26 * worn + .30 * force; e = max(e * 3.4, .03);
                half3 c = lerp(half3(.30, .030, .006), half3(.95, .120, .006), smoothstep(.12 - e, .12 + e, heat)); c = lerp(c, half3(1.42, .42, .012), smoothstep(.34 - e, .34 + e, heat)); c = lerp(c, half3(1.80, .88, .045), smoothstep(.60 - e, .60 + e, heat)); c = lerp(c, half3(2.20, 1.50, .32), smoothstep(.96 - e, .96 + e, heat));
                half a = full * lerp(lerp(.66, .92, open), .80, away); c *= lerp(1, .60, away);
                // Dark brown smoke between the bands, only behind her and at the outline, so the bright bands stand out on bright ground too.
                half veil = lerp(.62 * smoothstep(.62, 1, out_), .58, away) * (1 - .45 * worn) * saturate(1 - 3 * b) * saturate(1 - climb * 4); c = lerp(half3(.075, .020, .010), c, saturate(full + .0001)); a = max(a, veil);
                half thin = (1 - a) * lerp(lerp(.07, .20, open), .16, away) * saturate(1 - 3 * b) * saturate(1 - climb * 4) * (1 - .5 * worn);          // a thin clear glow between the bands: the ball is there without hiding anybody
                // A stopped blow: bright where it met, and a wave that runs out from there.
                float far = distance(i.w, _HitAt.xyz), flare = saturate(_Burst.w * _Burst.w * smoothstep(.70, .05, far) * 1.2 + _Burst.w * smoothstep(.20, 0, abs(far - (1 - _Burst.w) * 2.8)) * .9), glow = flare + (h - .5) * 1.3, lit = smoothstep(.36, .42, glow) * step(.02, _Burst.w);
                c = lerp(c, lerp(half3(1.80, .88, .045), half3(2.3, 1.70, .55), smoothstep(.62, .68, glow)), lit); a = max(a, lit * .85);
                a *= 1 - .90 * window; thin *= 1 - .85 * window; c *= 1 - .42 * body_ * away;
                a *= lerp(1, .16, max(Over(at, _Near0), Over(at, _Near1)) * smoothstep(.97, .90, out_) * step(b, .001));          // only the rims overlap
                float there = smoothstep(0, .06, _Burst.x) * (1 - smoothstep(.75, 1, b)); a *= there; thin *= there;
                return Shine(lerp(c, 1, _Impact) * a + half3(1.0, .20, .02) * thin * (1 - _Impact), a + thin * .25);
            }
            ENDHLSL
        }
    }
}
