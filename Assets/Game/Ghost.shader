// Shade: a pose that stays standing for a blink. Drawn small into its own picture, which Soft.shader blurs and lays behind the figures.
Shader "Game/Ghost"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            ZWrite Off ZTest Always Cull Back
            Stencil { Ref 7 Comp NotEqual Pass Replace }   // every point is painted once, so overlapping parts do not get darker
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            half4 _Edge; float _Row;
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float up : TEXCOORD1; };
            V vert(float4 p : POSITION, float3 n : NORMAL)
            {
                V o; float3 w = TransformObjectToWorld(p.xyz);
                o.p = TransformWorldToHClip(Side(w, _Row, .15));
                o.n = TransformObjectToWorldNormal(n); o.up = w.y;
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half lit = smoothstep(-.15, .15, dot(normalize(i.n), float3(.5, .62, -.6)));
                half a = _Edge.a * smoothstep(-.35, .3, i.up);         // the feet are a little fainter
                half rim = 1 - abs(dot(normalize(i.n), UNITY_MATRIX_V[2].xyz)); rim *= rim;      // clear outline, thin inside: poses that overlap stay readable
                a *= lerp(.62, 1.25, rim);
                return half4(lerp(_Edge.rgb * lerp(.6, 1.1, lit), 1, rim * .35) * a, a);
            }
            ENDHLSL
        }
    }
}
