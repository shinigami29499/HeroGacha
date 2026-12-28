// The drawn flames (Pyre.cs): sprites with a dark drawn edge and flat steps of colour, cut out and not blended, so many of them cost little.
// uv: place in Drawn.png; uv2: x how far behind (+) or in front of (-) its place a sprite lies for the depth test alone, metres. It is seen where it stands, but the body covers it, or it covers the body.
Shader "Game/Cels"
{
    Properties { _Tex ("Sprites", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest+40" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../Noise.hlsl"
            #include "../Ink.hlsl"
            TEXTURE2D(_Tex); SAMPLER(sampler_Tex);
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; float2 deep : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(A i)
            {
                V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.uv = i.uv;
                float3 on = -UNITY_MATRIX_V[2].xyz; float far = i.deep.x; if (far > 0 && on.y < -.05) far = min(far, max(0, w.y - .03) / -on.y);          // never under the floor, which would cut it off flat
                float4 behind = TransformWorldToHClip(w + on * far); o.p.z = behind.z / behind.w * o.p.w;
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_Tex, sampler_Tex, i.uv);
                clip(c.a - .5);
                if (_Impact > .5) return 1;
                c.rgb *= 1 + .18 * smoothstep(.2, .6, c.g) + .65 * smoothstep(.55, .95, c.b);          // yellow glows, the white heart glows hot (the bloom makes the soft light round it)
                return half4(Shine(c.rgb, 1).rgb, 1);
            }
            ENDHLSL
        }
    }
}
