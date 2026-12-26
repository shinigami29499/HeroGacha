// After-image of a dodge (Ghosts.cs): one warm colour, a little shaded, with a dark edge. Drawn into the picture of the shades (Fx.DrawTrail), which lies behind all fighters.
// _Edge: colour, a = how strong; _Copy.y: how many images are newer: those lie in front.
Shader "Game/Ghost"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Name "Ghost"
            Tags { "LightMode"="Ghost" }
            Cull Off ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            half4 _Edge; float4 _Copy;
            struct A { float4 p : POSITION; float3 n : NORMAL; };
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float3 w : TEXCOORD1; };
            V vert(A i)
            {
                V o; o.w = TransformObjectToWorld(i.p.xyz); o.n = TransformObjectToWorldNormal(i.n); o.p = TransformWorldToHClip(o.w);
                float4 q = TransformWorldToHClip(o.w - UNITY_MATRIX_V[2].xyz * (_Copy.y * .8)); o.p.z = q.z / q.w * o.p.w; return o;          // only the depth is moved, not the size
            }
            half4 frag(V i) : SV_Target
            {
                float3 n = normalize(i.n), v = normalize(UNITY_MATRIX_V[2].xyz); half face = abs(dot(n, v)), lit = saturate(n.y * .5 + .55);
                half3 c = _Edge.rgb * lerp(.62, 1.08, smoothstep(.30, .62, lit)); c = lerp(half3(.10, .02, .03), c, smoothstep(.20, .42, face));
                return half4(saturate(c) * _Edge.a, _Edge.a);
            }
            ENDHLSL
        }
    }
}
