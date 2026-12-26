// Solid things made of fire: the great fist and the dragon. Dark hot inside, bright glowing edges on every part, a thin dark line around them (Ink.hlsl), seams between the parts, embers flowing through.
// _Burst: x eaten away 0..1, y 0 fist (deep red, gold lines) .. 1 dragon (gold, red edge), z own number. uv: x kind (0 plain, 1 bright horn or tooth, 2 eye, 3 body with belly plates), y length along the body; uv2: x how much it is belly.
Shader "Game/Molten"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite On Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            #include "Lava.hlsl"
            #include "Ink.hlsl"
            float4 _Burst;
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; float2 more : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float3 w : TEXCOORD1; float2 uv : TEXCOORD2; float2 more : TEXCOORD3; };
            V vert(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.n = TransformObjectToWorldNormal(i.n); o.uv = i.uv; o.more = i.more; return o; }
            half4 frag(V i) : SV_Target
            {
                float3 n = normalize(i.n), look = normalize(_WorldSpaceCameraPos - i.w); float face = saturate(dot(n, look)), t = _Time.y, kind = i.uv.x, gold = _Burst.y;
                float2 q = i.w.xy * 5 + i.w.z * 4 + _Burst.z; float flow = Noise(q + float2(0, -t * 4)) * .6 + Noise(q * 2.7 + float2(t * 2, -t * 6)) * .4;
                clip(1.02 - _Burst.x * 1.1 - flow * _Burst.x);
                float light = saturate(dot(n, normalize(float3(.3, .8, -.5))) * .5 + .5), w = fwidth(face) + .02;
                half3 warm = Lava(.72), white = Lava(1);
                float h = light * .75 + (flow - .5) * .45; h = lerp(h, .12 + .38 * smoothstep(.24, .36, h) + .42 * smoothstep(.60, .74, h), .55); half3 c = Lava(lerp(.16, .24, gold) + .46 * smoothstep(.10, 1, h));
                if (kind > 2.5)
                {
                    float belly = smoothstep(.52, .60, i.more.x), plate = abs(frac(i.uv.y * 7) - .5) * 2, scale = abs(frac(i.uv.y * 9 + (frac(i.more.x * 3.5) > .5 ? .5 : 0)) - .5) * 2;
                    c = lerp(c, lerp(warm, white, .45) * lerp(.55, 1, smoothstep(.08, .22, plate)), belly); c *= lerp(lerp(.86, 1, smoothstep(.05, .30, scale)), 1, belly);
                }
                else if (kind > 1.5) c = white * 1.3; else if (kind > .5) c = lerp(warm, white, light);
                // the drawn edge: gold glowing lines on the fist, a red one on the golden dragon
                float edge = 1 - smoothstep(lerp(.20, .30, gold) - w, lerp(.20, .30, gold) + w, face), glow = 1 - smoothstep(.25, .62, face);
                half3 line_ = lerp(Lava(.86), Lava(.16), gold); c = lerp(c, lerp(Lava(.46), Lava(.30), gold), glow * .6 * step(kind, 1.5)); c = lerp(c, line_, edge * (kind > 1.5 && kind < 2.5 ? 0 : lerp(.60, .45, gold)));
                // the line around it: where a part turns away from us, thicker below. Round parts turn slowly, so it is counted in the turn as well as in pixels.
                float low = smoothstep(.55, -.75, dot(n, float3(.42, .78, -.46))), rim = lerp(.16, .40, low); half ink = max((1 - smoothstep(rim, rim + .07 + w, face)) * lerp(.60, .85, low), Ink(face / max(fwidth(face), 1e-4), low, 0)); if (kind > 1.5 && kind < 2.5) ink = 0; c = lerp(c, InkFire, ink);
                c = lerp(c, white, step(.02, _Burst.x) * smoothstep(.16, .04, 1.02 - _Burst.x * 1.1 - flow * _Burst.x));        // burning rim where it falls apart
                return half4(lerp(c, 1, _Impact), 1);
            }
            ENDHLSL
        }
    }
}
