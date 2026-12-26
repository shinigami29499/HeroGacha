// The paving drawn by Tools/floor.py on a real floor; the lava in its cracks breathes. _Deep: the burning ground behind the arena.
Shader "Game/Floor"
{
    Properties { _Map ("Stones", 2D) = "black" {} _Deep ("Ground behind", Range(0,1)) = 0 _Size ("Metres of the picture, its lower edge", Vector) = (8,8,-3.2,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Stage.hlsl"
            TEXTURE2D(_Map); SAMPLER(sampler_Map); half _Deep; float4 _Size;
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.w); return o; }
            half4 frag(V i) : SV_Target
            {
                half4 f = SAMPLE_TEXTURE2D(_Map, sampler_Map, (i.w.xz - float2(0, _Size.z)) / _Size.xy); half fire = 1 - f.a; float t = _Time.y;      // alpha: lava in the cracks
                half3 o = f.rgb * lerp(1, half3(.62, .52, .66), _Deep);
                if (_Size.x > 9) o = lerp(dot(o, half3(.3, .59, .11)), o, .68) * half3(.80, .81, .84);                // duller and darker than the fighters, as in League of Legends
                else o *= lerp(half3(.62, .56, .66), half3(1.04, 1, .96), smoothstep(-2.3, .2, i.w.z));
                o = lerp(o, f.rgb * (1.9 + .45 * sin(t * 1.7 + i.w.x * 1.3) + .3 * sin(t * 3.1 - i.w.x * 2.9 + i.w.z * 2)), fire);
                return half4(Air(o, i.w), 1);
            }
            ENDHLSL
        }
    }
}
