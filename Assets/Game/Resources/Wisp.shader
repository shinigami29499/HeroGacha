// What of the drawn fire is see-through (Pyre.cs): flat puffs of dark smoke, and the small glow round a burning fist. One draw for both.
// uv: place in Drawn.png; uv2: as in Cels.shader; colour: r 1 a glow (it only adds light), g how far it is eaten away, b its own number, a how much of it is there.
Shader "Game/Wisp"
{
    Properties { _Tex ("Sprites", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+12" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "../Noise.hlsl"
            #include "../Ink.hlsl"
            TEXTURE2D(_Tex); SAMPLER(sampler_Tex);
            struct A { float4 p : POSITION; float2 uv : TEXCOORD0; float2 deep : TEXCOORD1; half4 c : COLOR; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half4 c : COLOR; };
            V vert(A i)
            {
                V o; float3 w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(w); o.uv = i.uv; o.c = i.c;
                float3 on = -UNITY_MATRIX_V[2].xyz; float far = i.deep.x; if (far > 0 && on.y < -.05) far = min(far, max(0, w.y - .03) / -on.y);          // never under the floor, which would cut it off flat
                float4 behind = TransformWorldToHClip(w + on * far); o.p.z = behind.z / behind.w * o.p.w;
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half4 c = SAMPLE_TEXTURE2D(_Tex, sampler_Tex, i.uv);
                // A glow tints and adds: on the light floor light alone would only look pale.
                if (i.c.r > .5) { half g = c.a * i.c.a * (_Impact > .5 ? 0 : 1); return half4(c.rgb * g * 1.25, g * .42); }
                // Eaten away in holes at its end, not only faded: it stays a drawn shape to the last.
                half left = Noise(i.uv * 46 + i.c.b * 17) - i.c.g * 1.15 + .12;
                half a = c.a * i.c.a * saturate(left * 8) * (_Impact > .5 ? 0 : .72); c.rgb = lerp(c.rgb, half3(.42, .35, .31), .45);          // thin and light: a dark, hard puff looks like a pebble at this size
                return half4(c.rgb * a, a);
            }
            ENDHLSL
        }
    }
}
