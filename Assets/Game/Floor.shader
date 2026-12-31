// The paving drawn by Tools/floor.py on a real floor; the lava in its cracks breathes. _Deep: the burning ground behind the arena.
Shader "Game/Floor"
{
    Properties { _Map ("Stones", 2D) = "black" {} _Deep ("Ground behind", Range(0,1)) = 0 _Size ("Metres of the picture, its lower edge", Vector) = (8,8,-3.2,0) _ShadeMap ("Soft shade of the scenery", 2D) = "white" {} _Area ("Where that lies: x and z from, width, depth", Vector) = (0,0,0,0) }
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
            TEXTURE2D(_Map); SAMPLER(sampler_Map); TEXTURE2D(_ShadeMap); SAMPLER(sampler_ShadeMap); half _Deep; float4 _Size, _Area;
            // In a place of the story (_Area) the picture is mirrored behind its far edge, so that it never shows a second road there.
            float2 Lies(float3 w) { float z = _Area.z > 0 && w.z > _Size.z + _Size.y ? 2 * (_Size.z + _Size.y) - w.z : w.z; return (float2(w.x, z) - float2(0, _Size.z)) / _Size.xy; }
            struct V { float4 p : SV_POSITION; float3 w : TEXCOORD0; };
            V vert(float4 p : POSITION) { V o; o.w = TransformObjectToWorld(p.xyz); o.p = TransformWorldToHClip(o.w); return o; }
            // Rings where drops fall: every cell has one drop at a time.
            float Rings(float2 p, float t)
            {
                float2 c = floor(p), f = frac(p) - .5; float own = Hash(c + .5), age = frac(t * .9 + own * 7), gen = floor(t * .9 + own * 7); float2 at = float2(Hash(c + gen * 1.7), Hash(c.yx + gen * 2.3 + 4)) * .5 - .25;
                float r = length(f - at), e = r - age * .24; return smoothstep(.035, .0, abs(e)) * (1 - age) * (1 - age) * 1.4;
            }
            // The picture of the stones read as heights: light ones are high, joints low. Gives back which way the ground looks here; low: 0..1 how deep this place lies between its neighbours.
            float High(float2 uv, float soft) { half4 c = SAMPLE_TEXTURE2D_BIAS(_Map, sampler_Map, uv, soft); return dot(c.rgb, half3(.3, .59, .11)) * c.a; }
            float3 Relief(float2 uv, out float low)
            {
                float2 e = float2(.014, 0); float here = High(uv, 0), x = High(uv + e.xy / _Size.xy, 0) - High(uv - e.xy / _Size.xy, 0), z = High(uv + e.yx / _Size.xy, 0) - High(uv - e.yx / _Size.xy, 0);
                low = saturate((High(uv, 4.5) - here) * 4); return normalize(float3(-x * 2.6, 1, -z * 2.6));
            }
            half4 frag(V i) : SV_Target
            {
                half4 f = SAMPLE_TEXTURE2D(_Map, sampler_Map, Lies(i.w)); f.rgb = Paved(f.rgb); half fire = 1 - f.a; float t = SKY_CLOCK;      // alpha: lava in the cracks
                half3 o = f.rgb * lerp(1, half3(.62, .52, .66), _Deep);
                if (_Size.x > 9) o = lerp(dot(o, half3(.3, .59, .11)), o, .68) * half3(.80, .81, .84);                // duller and darker than the fighters, as in League of Legends
                else o *= lerp(half3(.62, .56, .66), half3(1.04, 1, .96), smoothstep(-2.3, .2, i.w.z));
                o = lerp(o, f.rgb * (1.9 + .45 * sin(t * 1.7 + i.w.x * 1.3) + .3 * sin(t * 3.1 - i.w.x * 2.9 + i.w.z * 2)), fire);
                float3 n0 = float3(0, 1, 0); float low = 0; half3 sheen = 0;
                [branch] if (_Real.z > .5 && _Size.x > 9)
                {
                    float far = distance(i.w, _WorldSpaceCameraPos); n0 = normalize(lerp(Relief(Lies(i.w), low), n0, saturate(_Air.z * .7 + smoothstep(14, 26, far)))); low *= 1 - fire;
                    // Worn stone shines a little where the light meets it flat.
                    float3 half_ = normalize(_Sun.xyz - normalize(i.w - _WorldSpaceCameraPos)); sheen = _SunTone.rgb * (pow(saturate(dot(n0, half_)), 26) * .16 * (1 - low) * (1 - _Air.z) * Open(i.w) * Shade(i.w));
                }
                half shade = _Area.z > 0 ? SAMPLE_TEXTURE2D(_ShadeMap, sampler_ShadeMap, (i.w.xz - _Area.xy) / _Area.zw).r : 1; low = max(low, (1 - shade) * 1.5);
                half3 light = Above(i.w, n0) * (1 - .35 * low) + sheen, pools = Pools(i.w, n0) * (1 - .35 * low);
                if (_Size.x > 9)
                {
                    half snow = Cover(i.w, 1) * smoothstep(.0, .16, .30 - dot(f.rgb, .33) + Noise(i.w.xz * 5) * .10); float wet = _Air.y; o = lerp(o, half3(.52, .60, .74), snow * .90);
                    if (wet > .01)
                    {
                        // Wet stone is darker and shines; in the low places water stands: it shows the sky and the fires upside down.
                        float n = Noise(i.w.xz * .62 + 3) * .7 + Noise(i.w.xz * 2.1) * .3, pool = smoothstep(.585, .625, n + (.12 - dot(f.rgb, .33)) * .25) * wet, rings = Rings(i.w.xz * 1.7, t) + Rings(i.w.xz * 2.3 + 9.4, t + .4); o *= lerp(1, .78, wet);
                        float2 q = i.w.xz + (Noise(i.w.xz * 5 + t * 1.3) - .5) * .16 + rings * .05; half3 mirror = lerp(_SkyTone.rgb * half3(.10, .12, .15), _SkyTone.rgb * .20 + _SunTone.rgb * .36, smoothstep(_Cloud.z - .16, _Cloud.z + .16, Noise(q * float2(.5, .9) + _Cloud.xy * 3) * .8 + .1)) + half3(.12, .15, .26) * _Air.w;
                        // The moon or a low sun itself, mirrored: a disc in calm water, a trail of glitter where drops stir it.
                        float3 look = normalize(i.w - _WorldSpaceCameraPos); float2 stir = (float2(Noise(i.w.xz * 7 + t * 1.1), Noise(i.w.zx * 7 - t * .9 + 5)) - .5) * .07 + rings * .03; float3 back = normalize(float3(look.x + stir.x, -look.y, look.z + stir.y)); float hit = saturate(dot(back, _Sun.xyz));
                        mirror += _SunTone.rgb * (pow(hit, 1400) * 7 + pow(hit, 90) * .8);
                        for (int k = 0; k < 6; k++) { float4 lamp = LampAt(k); float2 d = lamp.xz - float2(0, 2.6) - q; mirror += LampGlow() * (1.2 * lamp.w) * exp(-d.x * d.x * 2.4 - d.y * d.y * .32); }
                        for (int j = 0; j < FIRES; j++)
                        {
                            float2 d = _Fires[j].xz - float2(0, .75) - q; mirror += half3(1.3, .46, .10) * _Fires[j].w * exp(-d.x * d.x * 9 - d.y * d.y * 1.8);
                        }
                        o = lerp(o, mirror, pool * .62 + wet * .07); o += half3(.30, .36, .44) * rings * wet * (.35 + .65 * pool);
                    }
                }
                return half4(Air(o * light + (o + .02) * pools * 1.5, i.w), 1);
            }
            ENDHLSL
        }
    }
}
