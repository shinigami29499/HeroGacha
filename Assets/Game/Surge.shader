// The pressure of a slam: a low roll of dust that runs outwards over the ground, thick in front and torn behind. One ring of points, moved here (Fx.Slammed).
// _Life: x age 0..1, y radius in metres, z own number, w how warm the fire behind it shines.
Shader "Game/Surge"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-20" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Stage.hlsl"
            #include "Lava.hlsl"
            float4 _Life;
            struct V { float4 p : SV_POSITION; float3 q : TEXCOORD0; half4 c : TEXCOORD1; };
            V vert(float4 p : POSITION)
            {
                // p.xz: direction on the ring, p.y: place across the roll, 0 behind .. 1 in front
                V o; float a = _Life.x, v = p.y, swell = Noise(p.xz * 3.1 + _Life.z + a * .8), r = _Life.y + (v - .8) * lerp(.35, 1.15, a) * (.8 + .5 * swell), high = sin(3.1416 * pow(v, 1.5)) * lerp(.16, .46, a) * (.55 + .9 * swell);
                float3 w = TransformObjectToWorld(float3(p.x * r, .03 + high, p.z * r)); o.p = TransformWorldToHClip(w); o.q = float3(p.xz * (r - _Life.y * .55), v);
                half3 dust = Above(w, normalize(float3(p.x * (v - .4), .8, p.z * (v - .4)))) * half3(.50, .46, .45) + Pools(w, float3(0, 1, 0)) * .12;
                o.c = half4(lerp(dust, Lava(.18), _Life.w * (1 - v) * saturate(1 - a * 1.6) * .55), smoothstep(0, .10, a) * (1 - a) * (1 - a * .4)); return o;
            }
            half4 frag(V i) : SV_Target
            {
                float n = Noise(i.q.xy * 3.4 + _Life.z) * .62 + Noise(i.q.xy * 7.9 - _Life.z) * .38, v = i.q.z, body = sin(3.1416 * saturate(v)) * 1.25 - (1 - n) * (.35 + 1.0 * _Life.x) - (1 - v) * .25;
                half a = smoothstep(0, .55, body) * .62 * i.c.a; return half4(i.c.rgb * (.82 + .36 * n) * a, a);
            }
            ENDHLSL
        }
    }
}
