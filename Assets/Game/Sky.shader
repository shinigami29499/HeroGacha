// Drawn evening sky: plain bands of colour, a huge low sun, two layers of drawn clouds that pass slowly. Sizes in metres of the fight plane, seen from the middle of the picture.
Shader "Game/Sky"
{
    Properties { _Clouds ("Clouds", 2D) = "black" {} }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Stage.hlsl"
            TEXTURE2D(_Clouds); SAMPLER(sampler_Clouds);
            float4 _Pan;                              // camera x and y, half width and half height of the picture
            struct V { float4 p : SV_POSITION; float4 s : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.p = TransformObjectToHClip(p.xyz); o.s = o.p; o.s.y *= _ProjectionParams.x; return o; }
            half3 Layer(half3 c, float2 uv, half3 dark, half3 mid, half3 bright)
            {
                half4 k = SAMPLE_TEXTURE2D(_Clouds, sampler_Clouds, float2(uv.x, saturate(uv.y))) * step(uv.y, 1) * step(0, uv.y);
                return lerp(c, lerp(lerp(dark, mid, k.g), bright, k.r), k.a);
            }
            half4 frag(V i) : SV_Target
            {
                float2 at = i.s.xy / i.s.w * _Pan.zw; at.y += _Pan.y; float t = SKY_CLOCK, h = at.y - .1;
                half3 c = lerp(half3(1.0, .50, .17), half3(.86, .23, .17), smoothstep(.0, .42, h)); c = lerp(c, half3(.24, .10, .24), smoothstep(.35, 1.0, h)); c = lerp(c, half3(.045, .05, .15), smoothstep(.85, 1.75, h));
                c = Layer(c, float2((at.x + _Pan.x * .05) / 9 + t * .0011, (h + .05) / 1.45), half3(.40, .14, .22), half3(.72, .24, .20), half3(1.12, .55, .27));
                float2 s = at - float2(.42 - _Pan.x * .045, 1.02); float d = length(s);
                c += half3(.65, .26, .08) * exp(-d * d * 1.6); c = lerp(c, half3(1.45, 1.02, .52), smoothstep(.405, .40, d));
                c = Layer(c, float2((at.x + _Pan.x * .09) / 6.2 + .37 + t * .0021, (h - .42) / 1.5), half3(.12, .055, .16), half3(.27, .10, .21), half3(.86, .33, .24));
                c *= _HazeTone.rgb * (1 - _Dim * .8); c = lerp(c, (dot(c, .33) * .7 + c * .3) * half3(.62, .14, .24), _Night * .9);
                if (_Impact > .5) c = ImpactBack * (.25 + dot(c, .6));
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
