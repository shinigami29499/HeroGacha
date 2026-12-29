// After-image of an evade (Ghosts.cs), in the look of its hero (Wakes.cs). Drawn into the picture of the shades (Fx.DrawTrail), which lies behind all fighters; each point is drawn once, only the nearest image counts.
// _Edge: colour, a = how solid. _Copy: x age 0..1, y how many images are newer (those lie in front), z 0 the oldest .. 1 the youngest.
// _Melt: x grains for each metre, y from where it goes (1 feet, -1 head), z how (0 burns, 1 drops, 2 fades), w from which age on. _Flow: x sway in metres, y waves for each metre, z how much taller it gets, w how much wider in metres.
Shader "Game/Ghost"
{
    Properties { _Line ("Line", Color) = (.1,.02,.03,1) _Heart ("Heart", Color) = (1,.9,.5,1) _Melt ("Melt", Vector) = (6,.8,0,.2) _Flow ("Flow", Vector) = (0,5,0,0) }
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
            #include "../Noise.hlsl"
            half4 _Edge; float4 _Copy;
            CBUFFER_START(UnityPerMaterial)
            half4 _Line, _Heart; float4 _Melt, _Flow;
            CBUFFER_END
            struct A { float4 p : POSITION; float3 n : NORMAL; };
            struct V { float4 p : SV_POSITION; float3 n : TEXCOORD0; float3 w : TEXCOORD1; };
            // BEGIN PAINT
            // Where a point of the body has gone to while the image goes; side: to the right in the picture.
            float3 Moved(float3 w, float3 n, float3 side)
            {
                float t = smoothstep(_Melt.w * .5, 1, _Copy.x); return w + side * (_Flow.x * t * sin(w.y * _Flow.y + _Copy.x * 7 + _Copy.z * 5)) + float3(0, w.y * _Flow.z * t, 0) + n * (_Flow.w * _Copy.x);
            }
            // The nearest drop: 0 in its middle, about 1 half way to the next one.
            float Drops(float2 p)
            {
                float2 i = floor(p - .5); float d = 9; for (int k = 0; k < 4; k++) { float2 c = i + float2(k % 2, k / 2), at = c + .5 + .5 * (float2(Hash(c), Hash(c + 17.3)) - .5); d = min(d, length(p - at) * (1.15 + .5 * Hash(c + 5.1))); } return d;
            }
            // w: the point on the unmoved body; plane: the same in the plane of the picture; face: 1 where it looks at us, 0 at its outline; lit: 1 from above
            half4 Paint(float3 w, float2 plane, float face, float lit)
            {
                half3 c = _Edge.rgb * lerp(_Melt.z > 1.5 ? .76 : .62, 1.08, smoothstep(.30, .62, lit)); c = lerp(c, _Line.rgb, _Line.a * (1 - smoothstep(.20, .42, face)));
                float high = saturate(w.y / 1.45), gone = saturate((_Copy.x - _Melt.w) / (1 - _Melt.w)), spread = abs(_Melt.y), first = _Melt.y > 0 ? high : 1 - high, need = gone * (1 + spread) - first * spread, there = 1; float2 p = plane * _Melt.x + _Copy.z * 7.3;
                if (_Melt.z > 1.5) there = 1 - smoothstep(-.15, 1, need);
                else if (_Melt.z > .5) { float d = 1.45 - 1.45 * saturate(need) - Drops(p) * step(.001, need); there = smoothstep(0, .08, d); c = lerp(c, _Heart.rgb, smoothstep(.1, .6, need) * smoothstep(.25, .65, d) * .7); c = lerp(c, _Line.rgb, (1 - smoothstep(.08, .24, d)) * smoothstep(.30, .55, need) * .75); }
                else { float d = lerp(Noise(p), Noise(p * 2.3 + 3.1), .16) - need; there = smoothstep(0, .03, d) * (1 - smoothstep(.42, .70, need)); c = lerp(c, _Heart.rgb, (1 - smoothstep(.01, .13, d)) * smoothstep(0, .06, need)); }
                there *= 1 - smoothstep(.90, 1, _Copy.x); return half4(saturate(c), 1) * (_Edge.a * there);
            }
            // END PAINT
            V vert(A i)
            {
                V o; o.w = TransformObjectToWorld(i.p.xyz); o.n = TransformObjectToWorldNormal(i.n); float3 at = Moved(o.w, o.n, UNITY_MATRIX_V[0].xyz); o.p = TransformWorldToHClip(at);
                float4 q = TransformWorldToHClip(at - UNITY_MATRIX_V[2].xyz * (_Copy.y * .8)); o.p.z = q.z / q.w * o.p.w; return o;          // only the depth is moved, not the size
            }
            half4 frag(V i) : SV_Target
            {
                float3 n = normalize(i.n); half4 o = Paint(i.w, float2(dot(i.w, UNITY_MATRIX_V[0].xyz), dot(i.w, UNITY_MATRIX_V[1].xyz)), abs(dot(n, normalize(UNITY_MATRIX_V[2].xyz))), saturate(n.y * .5 + .55)); clip(o.a - .01); return o;
            }
            ENDHLSL
        }
    }
}
