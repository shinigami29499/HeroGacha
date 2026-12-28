// Live fire (owner, 28 December 2026: "i want sth more of a burning"): flames, swirls, their light, thin smoke and embers, all drawn here from moving noise, so nothing repeats and nothing has a drawn outline.
// One mesh and one draw for all of it (Pyre.cs), premultiplied: what glows mostly adds, what is thick covers. Tools/flame_look.py does the same sums outside Unity: change both together.
// uv: x across -1..1, y along 0 root .. 1 tip; uv1: push behind (+) or in front (-) for the depth alone (metres), kind, own number, speed of its own clock; uv2: strength, how hollow its middle is, how far beside and above a head it lies, counted in heads (Pyre.Face): there it burns away.
Shader "Game/Blaze"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+12" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../Noise.hlsl"
            #include "../Ink.hlsl"
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; float4 one : TEXCOORD1; float4 two : TEXCOORD2; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 kind : TEXCOORD1; float4 two : TEXCOORD2; };
            V vert(A i)
            {
                V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.uv = i.uv; o.kind = i.one.yzw; o.two = i.two;
                float3 on = -UNITY_MATRIX_V[2].xyz; float far = i.one.x; if (on.y < -.05 && (far > 0 || o.kind.x > 1.5 && o.kind.x < 2.5)) far = min(far, (w.y - .03) / -on.y);          // never under the floor, which would cut it off flat; what hangs below it comes forward
                float4 behind = TransformWorldToHClip(w + on * far); o.p.z = behind.z / behind.w * o.p.w;
                return o;
            }
            // Colour of fire by its heat: dark red tips, red, orange, yellow, the white-yellow heart (it blooms).
            float3 Ramp(float heat)
            {
                float3 c = float3(.26, .010, .004);
                c = lerp(c, float3(.78, .045, .003), smoothstep(.03, .21, heat));
                c = lerp(c, float3(1.30, .25, .005), smoothstep(.21, .39, heat));
                c = lerp(c, float3(1.70, .80, .035), smoothstep(.39, .57, heat));
                return lerp(c, float3(2.50, 2.05, .95), smoothstep(.57, .75, heat));
            }
            float4 Flame(float x, float y, float seed, float t, float power, float hollow, float bare)
            {
                float n1 = Noise(float2(x * 2.3 + seed, y * 3.0 - t * 3.6 + seed * 1.3));
                float n2 = Noise(float2(x * 5.0 - seed * 2.1, y * 6.4 - t * 7.4));
                float bent = x + (Noise(float2(seed + y * 1.9 - t * 2.4, seed * 3.7 + y * .4)) - .5) * 1.30 * y;
                float low = sqrt(saturate(1 - pow(abs(.28 - y) / .28, 2)));
                float wide = y < .28 ? low : pow(saturate((1 - y) / .72), .85);
                float body = max(1 - abs(bent) / max(wide * .80, .001), -.55);
                float d = body * .72 + (n1 * .58 + n2 * .42 - .5) * (.60 + 2.10 * y) - .24 * y * y;
                d -= (1 - smoothstep(0, .10, y)) * .4;
                d *= (1 - smoothstep(.86, 1, y)) * (1 - smoothstep(.80, 1, abs(x))); d -= bare * 1.6;
                float cover = smoothstep(-.02, .24, d) * (.94 - .24 * y) * power;
                if (hollow > 0) cover *= 1 - hollow * (1 - smoothstep(.15, .75, length(float2(x * 1.15, (y - .27) * 2.6))));
                return float4(Ramp(d * (1.42 - .95 * y)) * cover, cover);
            }
            float4 Strip(float x, float y, float seed, float t, float power, float bare)
            {
                float n1 = Noise(float2(x * 1.3 + seed, y * 5.0 - t * 4.2));
                float n2 = Noise(float2(x * 3.0 - seed, y * 11.0 - t * 7.0));
                float bent = x + (Noise(float2(seed + y * 4.0 - t * 3.0, seed * 2.3)) - .5) * .7;
                float thick = pow(saturate(sin(PI * saturate(.06 + .92 * y))), .6) * (1 - .45 * y);
                float d = (1 - abs(bent) / max(thick * .80, .001)) * .58 + (n1 * .60 + n2 * .40 - .5) * (.80 + 1.3 * y);
                d *= 1 - smoothstep(.75, 1, abs(x)); d -= bare * 1.6;
                float cover = smoothstep(-.02, .30, d) * .88 * power;
                return float4(Ramp(d * (1.05 - .55 * y)) * cover, cover);
            }
            float4 Fume(float x, float y, float seed, float t, float power)
            {
                float n1 = Noise(float2(x * 2.0 + seed, y * 2.6 - t * 1.3));
                float n2 = Noise(float2(x * 4.5 - seed, y * 5.5 - t * 2.1));
                float bent = x + (Noise(float2(seed + y * 2.2 - t * .9, seed)) - .5) * 1.1;
                float d = 1 - length(float2(bent * 1.35, (y - .5) * 2.1)) + (n1 * .6 + n2 * .4 - .5) * 1.5;
                float cover = smoothstep(0, .65, d) * (1 - smoothstep(.72, 1, length(float2(x, (y - .5) * 2)))) * .40 * power;
                return float4(float3(.085, .070, .072) * cover, cover);
            }
            half4 frag(V i) : SV_Target
            {
                float x = i.uv.x, y = i.uv.y, seed = i.kind.y, t = _Time.y * i.kind.z, power = i.two.x, kind = i.kind.x, bare = 1 - smoothstep(.80, 1.30, length(i.two.zw));
                if (kind < 1.5)
                {
                    float4 c = kind < .5 ? Flame(x, y, seed, t, power, i.two.y, bare) : Strip(x, y, seed, t, power, bare);
                    if (_Impact > .5) return half4(1, 1, 1, 1) * step(.4, c.a);
                    return Shine(c.rgb, c.a);
                }
                if (_Impact > .5) return half4(0, 0, 0, 0); power *= 1 - bare;
                if (kind > 2.5 && kind < 3.5) return Fume(x, y, seed, t, power);
                float r = length(float2(x, (y - .5) * 2));
                if (kind < 2.5) { float k = pow(saturate(1 - r), 2) * power; return Shine(float3(1, .34, .035) * k, k * .10); }          // light: it hardly covers
                float spark = saturate(1 - r) * power;
                return Shine(float3(2.6, 1.0, .08) * spark, saturate(spark * 1.4));
            }
            ENDHLSL
        }
    }
}
