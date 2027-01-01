// Water of a place of the story (Tools/scenery, Scenery.cs), still or slow. What stands in it has its mirror image modelled below it, which is seen through the water; this only gives the surface: its tone, small waves, light on them, a bright line at the shore.
// colour: tone of the deep water, alpha: how little shows through; uv: x metres along the shore, y metres away from it; e: y how much it moves.
Shader "Game/Water"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent-60" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "../../Stage.hlsl"
            struct A { float4 p : POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; float4 e : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; half4 c : COLOR; float2 uv : TEXCOORD0; float2 e : TEXCOORD1; float3 w : TEXCOORD2; };
            V vert(A i) { V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = TransformWorldToHClip(o.w); o.c = half4(i.c.rgb * (i.c.rgb * (i.c.rgb * .305306 + .682171) + .012523), i.c.a); o.uv = i.uv; o.e = i.e.yz; return o; }
            float Waves(float2 p, float t) { return Noise(p * float2(1.1, 2.6) + float2(t * .22, t * .10)) + .55 * Noise(p * float2(2.7, 6.1) + float2(-t * .31, t * .17) + 9) + .3 * Noise(p * float2(6.3, 13) + float2(t * .5, -t * .2) + 4); }
            half4 frag(V i) : SV_Target
            {
                float t = SKY_CLOCK * (.5 + i.e.x), k = .06; float2 p = i.w.xz; float h = Waves(p, t), much = .10 + .30 * i.e.x + .25 * _Air.y;
                float3 n = normalize(float3((h - Waves(p + float2(k, 0), t)) / k * much * .30, 1, (h - Waves(p + float2(0, k), t)) / k * much * .30)), eye = normalize(_WorldSpaceCameraPos - i.w);
                half see = pow(1 - saturate(dot(n, eye)), 2.2); half3 sky = _SkyTone.rgb * .75 + _SunTone.rgb * .12, o = lerp(i.c.rgb * (_SkyTone.rgb + _SunTone.rgb * .35), sky, saturate(see * 1.25));
                half band = smoothstep(.10, .0, abs(frac(h * 1.7) - .5) - .03) * smoothstep(.55, 1.0, Noise(p * float2(.5, 1.6) + t * .05)); o += sky * band * .35;          // painted light on the waves
                half shine = pow(saturate(dot(n, normalize(_Sun.xyz + eye))), 160); o += _SunTone.rgb * shine * 2.2 * Open(i.w);
                o += Pools(i.w, n) * .10 * (1 + 3 * band);
                half shore = smoothstep(.10, .02, abs(i.uv.y - .05 - .05 * Noise(float2(i.uv.x * 2.2, t * .4)))) * .5; o += (sky + .1) * shore;
                half a = saturate(i.c.a + see * .5 + band * .25 + shore * .6 + shine);
                return half4(Air(o, i.w), a);
            }
            ENDHLSL
        }
    }
}
