// The sign of a blow that lands (Hits.cs): tongues of fire that shoot out of the place of contact, curl, and are eaten from the middle until only their torn points fly on. A dark edge around it, flat colours inside, never brighter than the fire of Lin.
// One draw for all of them. uv: the square, x the way of the blow; more: x age 0..1, y own number, z colours (0 fire, 1 enemies, 2 holy, 3 poison), w size (Hits.Size; 5 is a stopped blow, 6 a drop of poison).
Shader "Game/Hit"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+60" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../Noise.hlsl"
            struct A { float4 p : POSITION; float4 uv : TEXCOORD0; float4 m : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; nointerpolation float4 m : TEXCOORD1; };
            V vert(A i)
            {
                // As deep as if it stood nearer to the camera: neither the struck body nor the one who strikes hides it.
                float3 at = TransformObjectToWorld(i.p.xyz); V o; o.p = TransformWorldToHClip(at); float4 near = TransformWorldToHClip(at + normalize(_WorldSpaceCameraPos - at) * 1.1); o.p.z = near.z / near.w * o.p.w; o.uv = i.uv.xy; o.m = i.m; return o;
            }
            half4 frag(V i) : SV_Target
            {
                float2 p = i.uv; float t = i.m.x, own = i.m.y, r = length(p), size = i.m.w, look = i.m.z, d, h;
                half3 low, mid, top, ink;
                if (look < .5) { low = half3(.86, .07, .02); mid = half3(1.25, .30, .03); top = half3(1.40, .80, .16); ink = half3(.10, .012, .015); }
                else if (look < 1.5) { low = half3(.02, .36, .52); mid = half3(.06, .72, .80); top = half3(.62, 1.15, 1.12); ink = half3(.008, .04, .11); }
                else if (look < 2.5) { low = half3(.86, .50, .14); mid = half3(1.12, .84, .38); top = half3(1.24, 1.14, .84); ink = half3(.20, .09, .02); }
                else { low = half3(.28, .06, .48); mid = half3(.52, .16, .80); top = half3(.86, .58, 1.10); ink = half3(.05, .008, .10); }
                float fade = 1 - smoothstep(.72, 1, t), n = Noise(p * 5 + own) - .5;
                if (size > 5.5) { d = min(.80 - r, 1); h = .35 + .8 * saturate(1 - length(p - float2(.25, .25)) * 1.8); }          // a drop
                else if (size > 4.5)
                {
                    // Stopped: two bows of light stand against the blow and give way a little, no points fly.
                    float a = abs(atan2(p.y, p.x)), push = .50 + .30 * (1 - (1 - t) * (1 - t)), w = .15 * (1 - .75 * t); d = min(w - abs(r - push), (1.15 - a) * .4);
                    d = max(d, min(.7 * w - abs(r - push + .26), (.75 - a) * .3)); h = .22 + d * 4;
                }
                else
                {
                    float count = size < 1.5 ? 7 : size < 2.5 ? 9 : 11, turn = frac(own) < .5 ? -1 : 1, open = 1 - pow(1 - saturate(t * 3.2), 3);          // it has its size after a third of its life
                    float bend = Noise(p * 3.1 + float2(-own, own)) - .5, torn = Noise(p * 11 + float2(own, -own)) - .5, a = atan2(p.y, p.x) + turn * r * .22 + bend * .75 * r, k = a / 6.28318 * count + own, cell = floor(k), f = abs(frac(k) - .5) * 2, id = cell - count * floor(cell / count);
                    float rnd = Hash(float2(id * 1.7 + 3, floor(own) + 1)), lean = .74 + .26 * cos((cell + .5 - own) / count * 6.28318);          // longer on the side it goes to
                    float tip = (.30 + .72 * rnd * rnd) * lean + .12, rim = lerp(tip, .20, sqrt(f)) * (.45 + .47 * open + .10 * t) + n * .08 + torn * .09 * r;
                    float hole = (-.14 + 1.05 * smoothstep(.15, 1.2, t)) * (.45 + .75 * tip) + n * .22 + torn * .10;          // eaten from the middle
                    d = min(rim - r, (r - hole) * .8); h = saturate((rim - r) * 2.3) * (1 - .55 * t) + n * .22;
                }
                float w = max(fwidth(i.uv.x), 1e-4) * 1.2, edge = max(.030, w * 1.5);          // the dark edge is never thinner than the picture can show
                float full = smoothstep(-w, w, d) * fade; if (full <= .003) discard;
                half3 c = lerp(low, mid, smoothstep(.12, .36, h)); c = lerp(c, top, smoothstep(.46, .74, h)); c = lerp(ink, c, smoothstep(edge - w, edge + w, d));
                return half4(c * full, full);
            }
            ENDHLSL
        }
    }
}
