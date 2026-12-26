// Afterimage: the last pose before a skipped piece of movement, as one flat see-through shape behind the figure.
Shader "Game/Ghost"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent-10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Back
            Stencil { Ref 7 Comp NotEqual Pass Replace }   // every point is painted once, so overlapping parts do not get darker
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            half4 _Edge; float _Row;
            float4 vert(float4 p : POSITION) : SV_POSITION
            {
                float3 w = TransformObjectToWorld(p.xyz);
                float4 o = TransformWorldToHClip(Side(w, _Row, .15)), far = TransformWorldToHClip(Side(w, _Row, 1) - UNITY_MATRIX_V[2].xyz * .5);
                o.z = far.z / far.w * o.w;
                return o;
            }
            half4 frag() : SV_Target { return _Edge; }
            ENDHLSL
        }
    }
}
