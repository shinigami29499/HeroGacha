// The light of a draw (Omen.cs): it floats, gathers in the colour of the rank and opens, so that a card can stand in it. One square on a page of the interface, laid under the card; no picture is needed. Colour times cover: what glows adds light, the core covers.
// All of its movement is worked out here from four clocks, so the preview (Tools/look/omen.py) shows the same as the game.
Shader "Game/Omen"
{
    Properties { [PerRendererData] _MainTex ("Picture", 2D) = "white" {} _Low ("Low", Color) = (.3,.5,.9,1) _Top ("Top", Color) = (.8,.9,1,1) _Clock ("Clock", Vector) = (0,-1,-1,-1) _Kind ("Kind", Vector) = (1,0,.4,.56) _Wide ("Wide", Vector) = (1,1,0,0) }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma editor_sync_compilation
            #include "UnityCG.cginc"
            half4 _Low, _Top; float4 _Clock, _Kind, _Wide;          // _Clock: seconds since it began, gathers, opens, goes; below 0: not yet. _Kind: rank 1 to 3, how long it holds its breath, half the size of the card. _Wide: half the size of the square; both in halves of its shorter side
            struct A { float4 p : POSITION; half4 c : COLOR; float2 t : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; half4 c : COLOR; float2 t : TEXCOORD0; float4 a : TEXCOORD1; float4 b : TEXCOORD2; };
            float Hash(float2 p) { p = frac(p * float2(.1031, .1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
            // BEGIN PAINT
            // a: how much of it is there, how far it is gathered, how much it holds its breath, how far it is open. b: how far the sparks have come inwards, size of the core, how much of the colour of the rank is seen, how far the card's place has grown.
            void Curves(float4 clock, float4 kind, out float4 a, out float4 b)
            {
                float g = saturate(clock.y / 1.2), o = saturate(clock.z / .9), left = 1 - o; a.x = smoothstep(0, .6, clock.x) * (1 - smoothstep(0, .25, clock.w)); a.y = g; a.z = kind.y > 0 ? smoothstep(1.2, 1.2 + kind.y * .55, clock.y) * step(clock.z, 0) : 0; a.w = o;
                b.x = clock.x * .035 + .75 * g * g * g - .9 * (1 - left * left * left); b.y = lerp(lerp(.040, .070, g * g) * (1 + .09 * sin(clock.x * 2.1) * (1 - g)), .024, a.z); b.z = smoothstep(.12, .55, g); float w = 1 - saturate(clock.z / .34); b.w = 1 - w * w * w;
            }
            // Sparks on rays of their own; flow above 0 draws them in, falling flow throws them out.
            float Sparks(float2 p, float l, float rays, float flow, float seed)
            {
                float turn = atan2(p.y, p.x) * .1591549 * rays, i = floor(turn), own = Hash(float2(i + seed, seed * 3.1)), way = frac(own * 7.7 - flow * (.7 + .6 * own)), r = .09 + .86 * way, off = (frac(turn) - .5 - .5 * (Hash(float2(i, seed)) - .5)) / rays * 6.283 * l;
                float size = (.0055 + .0075 * own) * (.6 + .6 * way); return smoothstep(size, size * .35, length(float2(l - r, off))) * smoothstep(0, .12, way) * (1 - smoothstep(.55, .95, way));
            }
            float Frame(float2 p, float2 size, float round) { float2 q = abs(p) - size + round; return length(max(q, 0)) + min(max(q.x, q.y), 0) - round; }
            // p: from the middle, 1 is half of the shorter side
            half4 Paint(float2 p, float4 a, float4 b, float4 kind, float2 wide, float time, float3 low, float3 top)
            {
                float2 whole = p; p.y -= .018 * sin(time * 1.35) * (1 - a.y) * (1 - a.w); float l = length(p), turn = atan2(p.y, p.x), g = a.y, h = a.z, o = a.w, much = .70 + .15 * kind.x, e = max(fwidth(l), .001); low = lerp(float3(.26, .30, .40), low, b.z); top = lerp(float3(.80, .85, .95), top, b.z); float3 c = float3(0, 0, 0); float cover = 0, shut = 1 - smoothstep(0, .16, o);
                float3 white = lerp(top, float3(1, 1, 1), .8); float2 edge = wide - abs(whole); float rim = smoothstep(0, .34, min(edge.x, edge.y));
                // the light itself: a white core, one clear step round it, a glow without an edge
                float s = b.y * 5 + .10 * g * much * (1 - h), glow = exp(-l * l / (s * s)); c += low * (glow * (.55 + .5 * g) * shut); float halo = 1 - smoothstep(b.y * 1.9 - e, b.y * 1.9 + e, l), core = 1 - smoothstep(b.y - e, b.y + e, l); c = lerp(c, lerp(low, top, .55), halo * .8 * shut); c = lerp(c, white, core * shut); cover = max(halo * .8, core) * shut;
                // drawn rings close round it, as many as the rank: it can be read without the colour too. Each is thin and faint on one side, full on the other, and turns
                for (int k = 0; k < 3; k++)
                {
                    float on = step(k + .5, kind.x), t = saturate((g - .12 * k) / (1 - .12 * k)), in_ = t * t * (3 - 2 * t), r = lerp(.70 + .10 * k, .150 + .045 * k, in_) * (1 - .22 * h) + 1.1 * (1 - (1 - o) * (1 - o)) * (1 - .12 * k), head = .5 + .5 * cos(turn - time * (.9 - .25 * k) - k * 2.1 - in_ * 3), thin = .0012 + .0075 * head * head * (.55 + .45 * in_), off = abs(l - r - .008 * sin(turn * 3 + k * 2 + time) * (1 - in_)); float line_ = (1 - smoothstep(thin, thin + e * 1.5, off)) * (.30 + .70 * head) + exp(-off / .018) * .22 * head;
                    c += lerp(low, top, .6) * (line_ * on * smoothstep(0, .35, t) * (1 - smoothstep(.25, .75, o)) * .9);
                }
                float sparks = Sparks(p, l, 17, b.x, 3.0) + Sparks(p, l, 29, b.x * 1.3, 11.0); c += lerp(top, white, .3) * (sparks * (.35 + .75 * g) * (1 - .55 * h) * (1 - .6 * smoothstep(.5, 1, o)));
                // it opens: the light grows from round to the shape of the card and fills its place, then only the glow round the card stays
                if (o > 0)
                {
                    float2 size = lerp(float2(.07, .07), kind.zw, float2(b.w * b.w, b.w)); float d = Frame(whole, size, min(size.x, size.y) * lerp(1, .04, smoothstep(.35, 1, b.w))), veil = lerp(.10, e, smoothstep(.1, .75, o)), inside = 1 - smoothstep(-veil, e, d), out_ = max(d, 0), stay = lerp(1, .50 + .05 * sin(time * 1.7), smoothstep(.3, 1, o));
                    float beam = smoothstep(.15, 1.2, sin(turn * 7 + time * .16) * .6 + sin(turn * 12 - time * .11) * .6) * smoothstep(1.5, 3, kind.x);
                    c += low * (exp(-out_ / (.045 + .035 * kind.x)) * stay * (.55 + .35 * much)) + lerp(low, top, .5) * ((exp(-out_ / .016) * .55 + beam * exp(-out_ / .20) * .30) * stay);
                    float fill = inside * (1 - smoothstep(.34, .85, o)); c = lerp(c * (1 - inside * smoothstep(.34, .85, o)), lerp(white, lerp(low, top, .75), .75 * smoothstep(.25, 1, l) * smoothstep(.1, .5, o)), fill); cover = max(cover, fill);
                }
                // it holds its breath: the place around it darkens
                float dark = h * .55 * smoothstep(.05, .40, l); cover = max(cover, dark); c *= 1 - .35 * dark;
                cover = max(cover, saturate(max(c.r, max(c.g, c.b)) * .35)); return half4(c, cover) * (a.x * rim);
            }
            // END PAINT
            V vert(A i) { V o; o.p = UnityObjectToClipPos(i.p); o.c = i.c; o.t = i.t; Curves(_Clock, _Kind, o.a, o.b); return o; }
            half4 frag(V i) : SV_Target
            {
                half4 c = Paint(i.t, i.a, i.b, _Kind, _Wide.xy, _Clock.x, _Low.rgb, _Top.rgb) * i.c.a;
                float n = frac(52.9829189 * frac(dot(i.p.xy, float2(.06711056, .00583715)))) - .5; c.rgb = max(0, c.rgb + n * .0089 * sqrt(max(c.rgb, 0)) * .5); return c;          // as in Slab.shader: a long dark fade shows no stripes
            }
            ENDHLSL
        }
    }
}
