// The sign of a blow that lands (Hits.cs): for fire one round ball that turns to smoke, for all others core, bow of pressure, tongues in the way of the blow, sparks. Most of it lies before the body, some behind it, and the body hides that. The drawing itself: HitShape.hlsl.
// One draw for all of them. uv: xy the square, x the way of the blow; z 1 before the body, 0 behind it; w what kind of blow (Hits.Form); more: x age 0..1, y own number, z colours (0 fire, 1 enemies, 2 holy, 3 poison), w size (Hits.Size; 5 is a stopped blow, 6 a drop of poison).
Shader "Game/Hit"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+60" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../Noise.hlsl"
            #include "../HitShape.hlsl"
            struct A { float4 p : POSITION; float4 uv : TEXCOORD0; float4 m : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; float4 uv : TEXCOORD0; nointerpolation float4 m : TEXCOORD1; float high : TEXCOORD2; };
            V vert(A i)
            {
                // The front half is as deep as if it stood nearer to the camera, so nobody hides it; the other half stands just behind the struck body.
                float3 at = TransformObjectToWorld(i.p.xyz); V o; o.p = TransformWorldToHClip(at); float4 deep = TransformWorldToHClip(at + normalize(_WorldSpaceCameraPos - at) * (i.uv.z > .5 ? 1.1 : -.4)); o.p.z = deep.z / deep.w * o.p.w; o.uv = i.uv; o.m = i.m; o.high = at.y; return o;
            }
            half4 frag(V i) : SV_Target { half4 c = HitShape(i.uv.xy, i.m, i.uv.z > .5 ? 1 : 0, i.uv.w, i.high); clip(c.a - .004); return Shine(c.rgb, c.a); }
            ENDHLSL
        }
    }
}
