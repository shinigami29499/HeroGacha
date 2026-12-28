// The barrier of the guard: a clear bowl of hot glass. Bright thin rim where it turns away from us, a second faint ring inside it, slow bands of heat, a wave where a blow meets it.
// _Burst: how far it is up 0..1, breaking apart 0..1, flash of a stopped blow 1..0. _HitAt: where the blow met it.
Shader "Game/Shell"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+15" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            #include "Lava.hlsl"
            #include "Ink.hlsl"
            float4 _Burst, _HitAt;
            struct V { float4 p : SV_POSITION; float3 o : TEXCOORD0; float3 w : TEXCOORD1; float3 n : TEXCOORD2; };
            V vert(float4 p : POSITION) { V v; v.o = p.xyz; v.w = TransformObjectToWorld(p.xyz); v.p = TransformWorldToHClip(v.w); v.n = TransformObjectToWorldNormal(p.xyz); return v; }
            half4 frag(V i) : SV_Target
            {
                float3 look = normalize(_WorldSpaceCameraPos - i.w), n = normalize(i.n); float f = dot(n, look), face = abs(f), high = i.o.y, t = _Time.y; half front = step(0, f);
                float turn = atan2(i.o.z, i.o.x), heat = Noise(float2(turn * 2 + high * 5 - t * 2.4, high * 5 - t * 1.6)) * .6 + Noise(float2(turn * 5 + high * 9 - t * 4, high * 10 - t * 3)) * .4;
                float rim = smoothstep(.42, .05, face), edge = smoothstep(.24, .13, face), ring = smoothstep(.05, .02, abs(face - .40)), foot = smoothstep(.07, .02, high), band = smoothstep(.56, .62, heat);
                float far = distance(i.w, _HitAt.xyz), wave = _Burst.z * (smoothstep(.16, .05, abs(far - (1 - _Burst.z) * 2.4)) + smoothstep(.55, .1, far) * _Burst.z);
                half3 red = Lava(.32), warm = Lava(.62);
                half3 c = lerp(red, warm, saturate(rim * .7 + band * .35)); half a = .17 + .15 * band + .38 * rim + .10 * ring;           // clear in the middle, so she stays visible
                a = max(a, saturate(edge + foot * .8) * .92); c = lerp(c, Lava(.80), saturate(edge + foot)); c = lerp(c, Lava(1), saturate(wave) * .8); a = max(a, saturate(wave) * .8);
                half ink = (1 - smoothstep(.10, .10 + fwidth(face) + .02, face)) * .75; c = lerp(c, InkFire, ink); a = max(a, ink);
                a *= lerp(.45, 1, front) * smoothstep(high - .05, high + .05, _Burst.x * 1.1); a *= 1 - smoothstep(-.12, .12, _Burst.y * 1.25 - heat);
                return Shine(lerp(c, 1, _Impact) * a, a);
            }
            ENDHLSL
        }
    }
}
