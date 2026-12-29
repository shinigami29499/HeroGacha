// The way of a sword or spear of the soldiers in the air (Steel.cs), all of them in one draw. a: x age 0 .. 1, y across, 1 at the way of the point; z how fast it was; w 1 a cut, 0 a thrust.
// Three clear steps like everything drawn here: a white edge, a pale sheet, a blue rim that runs out.
Shader "Game/Steel"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+13" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct A { float3 p : POSITION; float4 a : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float4 a : TEXCOORD0; };
            V vert(A i) { V o; o.p = TransformWorldToHClip(TransformObjectToWorld(i.p)); o.a = i.a; return o; }
            half4 frag(V i) : SV_Target
            {
                float age = saturate(i.a.x), y = i.a.y, cut = saturate(i.a.w), there = smoothstep(0, .6, i.a.z);
                float side = lerp(1 - abs(y * 2 - 1), y, cut);          // a thrust is brightest in its middle, a cut along the way of the point
                float low = lerp(.08, 1.02, age * (1.25 - .25 * age)) + (1 - there), w = max(fwidth(side), .02);
                float rim = smoothstep(low - w, low + w, side), sheet = smoothstep(low + .22 - w, low + .22 + w, side), edge = smoothstep(low + .52 - w, low + .52 + w, side);
                half3 c = lerp(half3(.34, .50, .86), half3(.74, .85, 1), sheet); c = lerp(c, half3(1.12, 1.16, 1.22), edge);
                half k = rim * lerp(.42, lerp(.66, .96, edge), sheet) * (1 - age * age * .6); return half4(c * k, k);
            }
            ENDHLSL
        }
    }
}
