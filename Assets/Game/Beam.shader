// Beams of light that come down through the gaps of the clouds. Tall soft strips along the way of the light; each one looks whether there is a gap above its foot and fades in and out as the clouds pass.
// Drawn before the effects: fire and holy light lie over the beams, so the sun's colour is never laid on them.
// uv: x across, y from the ground upwards; uv2: random numbers. _Mid: middle of the picture, w: strength.
Shader "Game/Beam"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-70" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            #include "Light.hlsl"
            float4 _Mid;
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half a : TEXCOORD1; float own : TEXCOORD2; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0, float4 r : TEXCOORD1)
            {
                const float2 box = float2(24, 11); V o; o.uv = uv; o.own = r.w * 31; float2 f = frac((r.xz * box - _Mid.xz) / box) - .5; float3 foot = float3(f.x * box.x + _Mid.x, 0, f.y * box.y + _Mid.z);
                float3 side = normalize(cross(_Sun.xyz, normalize(foot - _WorldSpaceCameraPos))); float wide = .55 + 1.1 * r.y;
                o.a = smoothstep(.5, .36, abs(f.x)) * smoothstep(.5, .38, abs(f.y)) * smoothstep(.45, 1, Open(foot)) * _Mid.w; o.p = o.a > .003 ? TransformWorldToHClip(foot + _Sun.xyz * (uv.y * 8.5) + side * ((uv.x - .5) * wide * (1.2 - .5 * uv.y))) : 0; return o;
            }
            half4 frag(V i) : SV_Target
            {
                float x = i.uv.x * 2 - 1, streak = Noise(float2(i.uv.x * 5 + i.own, i.uv.y * .5 - SKY_CLOCK * .06)); float m = (1 - x * x) * (1 - x * x) * (.55 + .7 * streak) * smoothstep(0, .16, i.uv.y) * smoothstep(1, .30, i.uv.y);
                return half4((_SunTone.rgb + .06) * (m * i.a), 1);
            }
            ENDHLSL
        }
    }
}
