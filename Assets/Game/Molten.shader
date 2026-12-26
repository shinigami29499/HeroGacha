// Solid things made of fire: the great fist and the dragon. Dark hot inside, bright glowing edges on every part, seams between the parts, embers flowing through.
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
                half3 deep = lerp(half3(.42, .02, .02), half3(.95, .20, .03), gold), mid = lerp(half3(1.0, .12, .03), half3(1.45, .55, .07), gold), warm = half3(1.75, .92, .22), white = half3(2.1, 1.75, .95);
                float h = light * .75 + (flow - .5) * .8; half3 c = lerp(deep, mid, smoothstep(.22, .34, h)); c = lerp(c, warm, smoothstep(.62, .74, h) * lerp(.55, 1, gold));
                if (kind > 2.5)
                {
                    float belly = smoothstep(.52, .60, i.more.x), plate = abs(frac(i.uv.y * 7) - .5) * 2, scale = abs(frac(i.uv.y * 9 + (frac(i.more.x * 3.5) > .5 ? .5 : 0)) - .5) * 2;
                    c = lerp(c, lerp(warm, white, .45) * lerp(.55, 1, smoothstep(.08, .22, plate)), belly); c *= lerp(lerp(.72, 1, smoothstep(.05, .30, scale)), 1, belly);
                }
                else if (kind > 1.5) c = white * 1.3; else if (kind > .5) c = lerp(warm, white, light);
                // the drawn edge: gold glowing lines on the fist, a red one on the golden dragon
                float edge = 1 - smoothstep(.30 - w, .30 + w, face), glow = 1 - smoothstep(.25, .62, face);
                half3 line_ = lerp(white, half3(.80, .06, .02), gold); c = lerp(c, lerp(warm, mid * .7, gold), glow * .55 * step(kind, 1.5)); c = lerp(c, line_, edge * (kind > 1.5 && kind < 2.5 ? 0 : lerp(.95, .85, gold)));
                c = lerp(c, white, step(.02, _Burst.x) * smoothstep(.16, .04, 1.02 - _Burst.x * 1.1 - flow * _Burst.x));        // burning rim where it falls apart
                return half4(lerp(c, 1, _Impact), 1);
            }
            ENDHLSL
        }
    }
}
