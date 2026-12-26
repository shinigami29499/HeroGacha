// The stars over a stunned head (Fx.Stars): pale warm yellow, nearly white in the middle, a blue-black edge that sets them off from fire, flat colours that never shine. All stars of one head are one mesh.
// Drawn after fire, smoke and rain and a little nearer to the camera than they are, so that no flame covers them. uv: x the place on the ring, y 0 in the middle of a star .. 1 at its rim.
Shader "Game/Stun"
{
    Properties { _Core ("Middle", Color) = (1, .965, .784, 1) _Tone ("Points", Color) = (1, .886, .478, 1) _Rim ("Edge", Color) = (.045, .055, .13, 1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+100" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Core, _Tone, _Rim;
            CBUFFER_END
            float4 _Head; float _Turn, _Third;          // where the head is, how large a star; how far the ring has turned; 1 three stars .. 0 only two, opposite each other
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float v : TEXCOORD0; };
            V vert(A i)
            {
                float last = step(4, i.uv.x), a = _Turn + i.uv.x * lerp(1.5, 1, _Third), back = sin(a), tilt = .35 * sin(_Turn * .7 + i.uv.x * 2), s, c; sincos(tilt, s, c);
                float3 mid = _Head.xyz + float3(cos(a) * .19, back * .02, back * .10), right = UNITY_MATRIX_V[0].xyz, up = UNITY_MATRIX_V[1].xyz;
                float2 q = float2(i.p.x * c - i.p.y * s, i.p.x * s + i.p.y * c) * (_Head.w * (1 - .14 * back) * lerp(1, _Third, last)); float3 at = mid + right * q.x + up * q.y;
                V o; o.p = TransformWorldToHClip(at); float4 near = TransformWorldToHClip(at + normalize(_WorldSpaceCameraPos - at) * .9); o.p.z = near.z / near.w * o.p.w; o.v = i.uv.y; return o;
            }
            half4 frag(V i) : SV_Target { float w = max(fwidth(i.v), 1e-4); half3 c = lerp(_Core.rgb, _Tone.rgb, smoothstep(.1, .6, i.v)); return half4(lerp(c, _Rim.rgb, smoothstep(.64 - w, .64 + w, i.v)), saturate((1 - i.v) / w)); }
            ENDHLSL
        }
    }
}
