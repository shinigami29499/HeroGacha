// Effects as solid bodies: plain hard colours, dark ink inside, eaten away instead of faded. They stand in the room, so they pass behind and in front of the fighters.
// _Burst: age 0..1, shape, kind (0 swing, 1 spikes, 2 shock ring, 3 fire column, 4 feathers of the phoenix, 5 ribbon of wind, 6 plain facets, 7 flames along an edge), 1 = the swing flies as a whole; for the ribbon: how hot
Shader "Game/Cel"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest+20" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            float4 _Burst; half4 _Edge, _Core;
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; };
            V vert(float4 p : POSITION, float3 n : NORMAL, float2 uv : TEXCOORD0)
            {
                V o; float a = _Burst.x;
                if (_Burst.z > 2.5 && _Burst.z < 3.5) { float2 q = p.xz; p.xz += q * (Noise(float2(sin(uv.x * 6.2832) * 2.2 + _Burst.y, uv.y * 5 - a * 8)) - .45) * 1.7; p.x += (Noise(float2(_Burst.y + 9, uv.y * 3.5 - a * 6)) - .5) * .55 * uv.y; p.y *= smoothstep(0, .25, a) * .75 + .35 * a; }
                o.p = TransformObjectToHClip(p.xyz); o.uv = uv; o.n = TransformObjectToWorldNormal(n); return o;
            }
            half4 frag(V i) : SV_Target
            {
                float a = _Burst.x, x = i.uv.x, y = i.uv.y, s = _Burst.y; half3 ink = _Edge.rgb * .10 + half3(.02, .005, .01), deep = _Edge.rgb * .48, c;
                if (_Burst.z < .5)
                {
                    float hair = Noise(float2(x * 3.2 + s, y * 10)), tail = lerp(a * 1.55 - .45, a * a * 1.3 - .3, _Burst.w);
                    float left = x - tail - hair * .38 * (1 - x * .6);
                    clip(min(left, lerp(a * 7 + .25, 2, _Burst.w) - x)); clip(y - hair * .42 * (1.1 - x) - .02);
                    c = y > .84 ? _Core.rgb * 1.25 + .5 : y > .66 ? _Core.rgb : y > .34 ? _Edge.rgb : y > .20 ? deep : ink;
                    c = (y < .72 && hair > .66) || left < .045 ? ink : c;
                }
                else if (_Burst.z < 1.5)
                {
                    clip(y - (a * 1.25 - .28)); clip(1.02 - y - a * .1);
                    half to = abs(normalize(i.n).z);
                    c = to > .55 ? _Core.rgb * .8 + 1.1 : to > .25 ? _Core.rgb * 1.1 : _Edge.rgb;
                }
                else if (_Burst.z < 2.5)
                {
                    float n = Noise(float2(cos(x * 6.2832), sin(x * 6.2832)) * 3.4 + s) * .65 + Noise(float2(x * 34 + s, y * 2)) * .35;
                    float left = n + .42 - a * 1.25 - abs(y - .5) * .5; clip(left);
                    c = left < .07 ? ink : left < .22 ? _Edge.rgb : left < .5 ? _Core.rgb : _Core.rgb + .7;
                }
                else if (_Burst.z < 3.5)
                {
                    float n = Noise(float2(x * 13 + s, y * 3.2 - a * 8)) * .6 + Noise(float2(x * 31 + s, y * 8 - a * 15)) * .4;
                    float heat = 1.18 - y * 1.05 - a * a * 1.05 + (n - .5) * 1.9 * (.45 + y); clip(heat - .22);
                    c = heat > .95 ? _Core.rgb + .6 : heat > .70 ? _Core.rgb : heat > .52 ? lerp(_Edge.rgb, _Core.rgb, .42) : heat > .38 ? _Edge.rgb * 1.05 : heat > .28 ? deep : ink;
                }
                else if (_Burst.z < 4.5)
                {
                    float n = Noise(float2(x * 3 + s, y * 4 - _Time.y * 5)), out_ = saturate(a * 3.2 - 2.2); half side = abs(x - .5) * 2;
                    clip(saturate(a * 7) * 1.3 - y * (1 - _Burst.w) + _Burst.w); clip(n + 1.02 - y * .25 - out_ * 1.5); clip(1.02 - y - (n - .5) * .35);
                    float heat = 1.12 - y * .92 - side * .28 + (n - .5) * .5;
                    c = heat > .82 ? _Core.rgb + .55 : heat > .56 ? _Core.rgb : heat > .40 ? lerp(_Edge.rgb, _Core.rgb, .42) : heat > .20 ? _Edge.rgb : deep;
                    c = side > .80 && y > .12 ? ink : side < .07 && y > .2 && y < .8 ? deep : c;
                }
                else if (_Burst.z < 5.5)
                {
                    float n = Noise(float2(x * 9 + s, y * 3 - _Time.y * 3)); half ends = 1 - pow(abs(x * 2 - 1), 3);
                    clip(a * 1.02 - abs(x * 2 - 1)); clip(y - lerp(.62, .12, _Burst.w) - n * .3);
                    c = y > .90 ? _Core.rgb + .7 : y > .78 ? _Core.rgb : y > .5 ? _Edge.rgb : y > .36 ? deep : ink; c = _Burst.w > .55 ? _Core.rgb + .9 : c;
                }
                else if (_Burst.z > 6.5)
                {
                    float n = Noise(float2(x * 15 + s, y * 1.5 - _Time.y * 2.6)) * .62 + Noise(float2(x * 33 + s, y * 3 - _Time.y * 4.6)) * .38, high = (n * 1.7 - .42) * a, heat = (high - y) / max(high, .001);
                    clip(high - y); c = heat > .80 ? _Core.rgb + .5 : heat > .52 ? _Core.rgb : heat > .32 ? lerp(_Edge.rgb, _Core.rgb, .42) : heat > .10 ? _Edge.rgb : deep;
                }
                else { float turn = dot(normalize(i.n), float3(.5, .62, -.6)); c = turn > .55 ? _Core.rgb + .5 : turn > .05 ? _Core.rgb : _Edge.rgb * .6; }
                return half4(lerp(c, 1, _Impact), 1);
            }
            ENDHLSL
        }
    }
}
