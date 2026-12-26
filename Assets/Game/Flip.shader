// Plays one picture of a painted effect sheet. The sheet stands in the room like the figures: it can lean, pass behind a body and in front of it.
Shader "Game/Flip"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Noise.hlsl"
            TEXTURE2D(_Sheet);
            float4 _Cell, _Kind;                      // cell: corner and size in the sheet; kind: bend towards us in metres, cold colours 0 or 1, brightness, strength
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0)
            {
                V o; float3 w = TransformObjectToWorld(p.xyz); float2 q = uv * 2 - 1;
                w += UNITY_MATRIX_V[2].xyz * (_Kind.x * (.5 - dot(q, q) * .5));         // a bowl: the middle comes nearer
                o.p = TransformWorldToHClip(w); o.uv = _Cell.xy + uv * _Cell.zw; return o;
            }
            half4 frag(V i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D_LOD(_Sheet, sampler_LinearClamp, i.uv, 0);
                c.rgb = lerp(c.rgb, half3(c.b * .8, c.r * .5 + c.g * .5, c.r * .55 + c.g * .35), _Kind.y);
                c.rgb *= lerp(lerp(half3(1, .3, .15), half3(.3, .8, 1), _Kind.y), 1, _Kind.w);        // dying fire turns red, not olive
                half hot = dot(c.rgb, half3(.3, .55, .15));
                c.rgb *= _Kind.z * (1 + hot * hot * .9);
                return half4(lerp(c.rgb, c.a, _Impact), c.a) * _Kind.w;
            }
            ENDHLSL
        }
    }
}
