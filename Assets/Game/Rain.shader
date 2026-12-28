// Rain and snow: one mesh of small squares that the graphics chip moves by itself. The drops live in a box that is laid like a tile over the world, so they do not travel with the camera.
// uv: corner of the square; uv2: random numbers. _Fall: x amount, y 1 = snow, z wind in metres a second, w: brightness. _Mid: middle of the box.
Shader "Game/Rain"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+60" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            #include "Light.hlsl"
            float4 _Fall, _Mid;
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half a : TEXCOORD1; half3 c : TEXCOORD2; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0, float4 r : TEXCOORD1)
            {
                const float3 box = float3(19, 9, 12); V o; o.uv = uv * 2 - 1; float t = SKY_CLOCK, snow = _Fall.y, speed = lerp(15 + r.w * 5, 1.0 + r.w * .8, snow);
                float3 at = r.xyz * box + float3(_Fall.z * t * lerp(1, .8 + .4 * r.w, snow), -speed * t, 0); if (snow > .5) at.xz += float2(sin(t * (.8 + r.w) + r.x * 40), cos(t * (.6 + r.y) + r.z * 40)) * .35;
                at.xz = (frac((at.xz - _Mid.xz) / box.xz) - .5) * box.xz + _Mid.xz; at.y = frac(at.y / box.y) * box.y;
                float open = Open(at); o.c = lerp(half3(.72, .82, .98), half3(.92, .96, 1.05), snow) * saturate(_SkyTone.rgb * .95 + _SunTone.rgb * open * 1.3 + _Air.w * .5);
                float3 way = normalize(float3(_Fall.z, -speed, 0)), look = normalize(at - _WorldSpaceCameraPos), side = normalize(cross(way, look));
                float near = lerp(.7, 1.5, r.w); if (snow > .5) { way = UNITY_MATRIX_V[1].xyz; side = UNITY_MATRIX_V[0].xyz; }
                at += side * o.uv.x * lerp(.0085, .034 * near, snow) + way * o.uv.y * lerp(.26 + .2 * r.w, .034 * near, snow);
                o.a = (r.x * .37 + r.y * .63 < _Fall.x ? 1 : 0) * smoothstep(0, .8, at.y) * _Fall.w * lerp(.75, 1.5, open);          // drops shine where a beam meets them
                o.p = o.a > 0 ? TransformWorldToHClip(at) : 0; return o;
            }
            half4 frag(V i) : SV_Target
            {
                float r = _Fall.y > .5 ? smoothstep(1, .25, length(i.uv)) * .85 : (1 - i.uv.x * i.uv.x) * (.5 - .5 * i.uv.y) * .42; return half4(i.c, saturate(r * i.a));
            }
            ENDHLSL
        }
    }
}
