// Dust in the air of the upper levels (Quality): it is seen only where the sun comes through the clouds or a fire is near, and drifts slowly. The mesh is the one of the rain; the box lies like a tile over the world.
// uv: corner of the square; uv2: random numbers. _Fall: x amount, w: brightness. _Mid: middle of the box.
Shader "Game/Motes"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-60" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One One ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../Noise.hlsl"
            #include "../Light.hlsl"
            float4 _Fall, _Mid;
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half3 c : TEXCOORD1; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0, float4 r : TEXCOORD1)
            {
                const float3 box = float3(17, 3.6, 10); V o; o.uv = uv * 2 - 1; float t = SKY_CLOCK;
                float3 at = r.xyz * box + float3(t * (.05 + .10 * r.w), t * (.02 + .05 * r.x), t * .03) + float3(sin(t * .31 + r.x * 40), sin(t * .43 + r.y * 40), cos(t * .27 + r.z * 40)) * .22;
                at.xz = (frac((at.xz - _Mid.xz) / box.xz) - .5) * box.xz + _Mid.xz; at.y = frac(at.y / box.y) * box.y;
                float rim = smoothstep(0, .5, at.y) * smoothstep(box.y, box.y - 1, at.y) * smoothstep(.5, .4, abs((at.x - _Mid.x) / box.x)) * smoothstep(.5, .4, abs((at.z - _Mid.z) / box.z));
                float breath = .6 + .4 * sin(t * (.5 + .5 * r.y) + r.z * 40);          // slow, never a twinkle
                half3 light = _SunTone.rgb * (Open(at) * .55) + Pools(at, float3(0, 1, 0)) * .8;
                o.c = light * (rim * breath * _Fall.w * (r.w * .37 + r.y * .63 < _Fall.x ? 1 : 0)); float size = lerp(.006, .015, r.w * r.w);
                at += UNITY_MATRIX_V[0].xyz * (o.uv.x * size) + UNITY_MATRIX_V[1].xyz * (o.uv.y * size); o.p = dot(o.c, 1) > .01 ? TransformWorldToHClip(at) : 0; return o;
            }
            half4 frag(V i) : SV_Target { float r = saturate(1 - dot(i.uv, i.uv)); return half4(i.c * (r * r * (1 - _Impact)), 0); }
            ENDHLSL
        }
    }
}
