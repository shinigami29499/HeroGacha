// The fire phoenix. Corner colour: place on the wing (0 shoulder .. 1 tip of the hand), chance, layer (0 flight feathers .. 1 small ones), kind (1 wing, .5 tail and crest, 0 body, .25 beak, .75 eye).
// _Move: beat of the arm, extra turn of the hand (both in degrees), sweep towards us, how far the wing is folded. _Fire: 0..1 burnt away, own number, how much is there already.
Shader "Game/Phoenix"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+12" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Noise.hlsl"
        float4 _Move, _Fire;
        struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; float4 c : COLOR; };
        struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; float4 c : TEXCOORD2; float3 to : TEXCOORD3; float3 o : TEXCOORD4; };
        float2 Spin(float2 v, float degrees) { float s, c; sincos(radians(degrees), s, c); return float2(v.x * c - v.y * s, v.x * s + v.y * c); }
        void Bend(inout float3 p, inout float3 n, float2 uv, float4 c)
        {
            float t = _Time.y, soft = uv.y * uv.y;
            if (c.a > .9)
            {
                // the hand follows the arm late, the feathers follow the hand
                const float2 wrist = float2(.72, .35); float hand = smoothstep(.45, .85, c.r);
                p.xy = lerp(p.xy, wrist + Spin(p.xy - wrist, _Move.y - 62 * _Move.w), hand); n.xy = Spin(n.xy, (_Move.y - 62 * _Move.w) * hand);
                float bow = _Move.z * .0065 * soft * (1 - c.b) * (.5 + c.r); p.z += bow; p.y += (1 - c.b) * soft * (-_Move.z * .0016 + .014 * sin(t * 13 + c.r * 9 + c.g * 4));
                p.xy = Spin(p.xy, _Move.x); n.xy = Spin(n.xy, _Move.x); p.xz = Spin(p.xz, _Move.z * .55 * saturate(p.x)); n.xz = Spin(n.xz, _Move.z * .4);
            }
            else if (c.a > .4 && c.a < .6) { p.x += soft * (.10 * sin(t * 5.2 - uv.y * 4.2 + c.r * 3) - _Move.x * .0012); p.z += soft * .05 * sin(t * 4.1 - uv.y * 3 + c.r * 5); }
        }
        ENDHLSL

        Pass
        {
            // the bird itself, feathers cover each other
            Tags { "LightMode"="UniversalForward" }
            Cull Off ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            V vert(A i) { V o; Bend(i.p.xyz, i.n, i.uv, i.c); float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.uv = i.uv; o.n = TransformObjectToWorldNormal(i.n); o.c = i.c; o.to = GetWorldSpaceViewDir(w); o.o = i.p.xyz; return o; }
            half4 frag(V i) : SV_Target
            {
                float x = i.uv.x * 2 - 1, side = abs(x), y = i.uv.y, t = _Time.y, layer = i.c.b, chance = i.c.g; float3 n = normalize(i.n), to = normalize(i.to); if (dot(n, to) < 0) n = -n;
                float light = saturate(dot(n, normalize(float3(-.25, .8, -.55))) * .55 + .45), rim = pow(1 - saturate(dot(n, to)), 2.5);
                if (i.c.a > .7 && i.c.a < .8) return half4(lerp(half3(2.2, 1.7, .7), half3(.05, .01, .02), step(.62, 1 - y)), 1);                       // eye
                if (i.c.a > .2 && i.c.a < .3) return half4(half3(.30, .13, .05) * (.4 + light) + half3(1.1, .7, .3) * pow(light, 6), 1);             // beak
                bool plume = i.c.a < .1;
                // the vane: slanting barbs, a pale shaft, here and there a gap
                float barb = y * (plume ? 26 : lerp(74, 34, layer)) + side * (plume ? 3 : 7) + chance * 9, hair = Noise(float2(barb, side * 2.5 + chance * 30)), gap = Noise(float2(barb * .22 + chance * 50, chance * 20));
                float edge = side + (hair - .5) * .22 + smoothstep(.70, .85, gap) * .45 * side; if (!plume) clip(1.0 - edge);
                // ends of the long feathers burn
                float longer = 1 - smoothstep(.15, .6, layer), flick = Noise(float2(x * 2.2 + chance * 40, y * 6 - t * 5)) * .6 + Noise(float2(x * 5 + chance * 17, y * 15 - t * 9)) * .4, left = 1.10 - smoothstep(.58, 1.02, y) * longer * 1.12 + (flick - .5) * .7 * longer * smoothstep(.4, .8, y);
                float eaten = Noise(i.o.xy * 5 + _Fire.y) * .65 + Noise(i.o.xy * 15 - t) * .35; left = min(left, eaten - _Fire.x * 1.12 + .30); left = min(left, _Fire.z * 1.6 - eaten); clip(left - .02);
                // plumage: gold at the shoulder and breast, orange, deep red towards the ends; every feather dark where the next one lies on it
                half3 gold = half3(1.15, .50, .07), amber = half3(.98, .21, .02), red = half3(.50, .022, .022), deep = half3(.13, .004, .02); float along = saturate(y * lerp(1.15, .75, layer) + (chance - .5) * .16);
                half3 c = lerp(lerp(gold, amber, smoothstep(.0, .26, along)), red, smoothstep(.22, .62, along)); if (layer > .7 && i.c.a > .9) c = lerp(half3(.55, .035, .02), lerp(amber, gold, .5), smoothstep(.45, 1, y)); if (plume) c = lerp(lerp(red, amber, smoothstep(.35, .85, y)), gold, smoothstep(.72, 1, y) * lerp(.35, .9, smoothstep(.35, .6, i.c.r) * (1 - smoothstep(.75, .9, i.c.r))));
                float root = smoothstep(0, plume ? .55 : .34, y); c = lerp(deep, c, lerp(.30, 1, root)); c *= .80 + .40 * hair; c = lerp(c, deep, smoothstep(.62, 1.0, edge) * .62);
                float shaft = 1 - smoothstep(.03, .03 + max(fwidth(x), .04), side); if (!plume) c = lerp(c, gold * 1.15, shaft * .75 * (1 - y * .6));
                c *= .42 + .95 * light; c += half3(1.0, .36, .06) * rim * .85;
                // glow from inside: veins of heat run out along the feathers
                float vein = smoothstep(.62, .92, Noise(float2(x * 3 + chance * 23, y * 5 - t * 2.6 + i.c.r * 5))); c += half3(1.5, .62, .10) * vein * (.55 - .3 * layer) * root;
                float burn = 1 - smoothstep(0, .16, left); c = lerp(c, half3(1.5, .42, .04), 1 - smoothstep(.05, .42, left)); c = lerp(c, half3(2.1, 1.15, .32), burn); return half4(lerp(c, 1, _Impact), 1);
            }
            ENDHLSL
        }

        Pass
        {
            // the dark line around it: every feather a little wider, some way behind the bird, so it only shows outside
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            V vert(A i)
            {
                V o; Bend(i.p.xyz, i.n, i.uv, i.c); float3 w = TransformObjectToWorld(i.p.xyz); o.n = TransformObjectToWorldNormal(i.n); o.to = GetWorldSpaceViewDir(w); o.p = TransformWorldToHClip(w - normalize(o.to) * .22);
                float2 side = mul((float3x3)UNITY_MATRIX_V, o.n).xy; o.p.xy += side / max(length(side), .2) * float2(_ScreenParams.y / _ScreenParams.x, 1) * .0125 * o.p.w; o.uv = i.uv; o.c = i.c; o.o = i.p.xyz; return o;
            }
            half4 frag(V i) : SV_Target
            {
                float t = _Time.y, longer = 1 - smoothstep(.15, .6, i.c.b), eaten = Noise(i.o.xy * 5 + _Fire.y) * .65 + Noise(i.o.xy * 15 - t) * .35; clip(min(eaten - _Fire.x * 1.12 + .28, _Fire.z * 1.6 - eaten) - .04); clip(1.02 - i.uv.y * longer);
                return half4(lerp(half3(.16, .012, .025), 1, _Impact), 1);
            }
            ENDHLSL
        }

        Pass
        {
            // a thin coat of flames that streams off the feathers
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off ZWrite Off Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            V vert(A i)
            {
                V o; Bend(i.p.xyz, i.n, i.uv, i.c); float soft = i.uv.y * i.uv.y, longer = 1 - smoothstep(.15, .6, i.c.b); float3 w = TransformObjectToWorld(i.p.xyz); o.n = TransformObjectToWorldNormal(i.n);
                float n = Noise(float2(w.x * 3 + _Fire.y, w.y * 3 - _Time.y * 3)); w += float3((n - .5) * .22, .10 + .26 * n, 0) * soft * longer + o.n * .02; o.p = TransformWorldToHClip(w); o.uv = i.uv; o.c = i.c; o.to = GetWorldSpaceViewDir(w); o.o = i.p.xyz; return o;
            }
            half4 frag(V i) : SV_Target
            {
                float x = abs(i.uv.x * 2 - 1), y = i.uv.y, t = _Time.y, longer = 1 - smoothstep(.15, .6, i.c.b); clip(longer - .05);
                float n = Noise(float2(i.uv.x * 3 + i.c.g * 40, y * 5 - t * 6)) * .6 + Noise(float2(i.uv.x * 8 + i.c.g * 11, y * 12 - t * 10)) * .4, h = smoothstep(.35, .95, y) * 1.1 - x * .55 + (n - .62) * 1.5; h *= longer * _Fire.z * (1 - smoothstep(.5, 1, _Fire.x));
                float m = smoothstep(.06, .30, h) * .85; half3 c = lerp(half3(.95, .07, .02), half3(1.5, .55, .06), smoothstep(.12, .5, h)); c = lerp(c, half3(2.0, 1.4, .6), smoothstep(.55, .9, h)); return half4(lerp(c, 1, _Impact) * m, m * .8);
            }
            ENDHLSL
        }
    }
}
