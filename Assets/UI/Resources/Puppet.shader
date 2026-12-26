// The layers of a drawing that moves (Puppet.cs). Everything is in the colours as painted, not linear; the layers are colour times cover. In Resources, so that it is in the game without the scene knowing it.
Shader "Game/Puppet"
{
    Properties { _MainTex ("Layers", 2D) = "black" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _MainTex; float4 _Flame, _Noise, _Window; float _Moment;          // _Window: the part of the card that is drawn: corner, size; _Flame, _Noise: where the shape of the flames and the two noises lie on the packed picture: corner, size; moment of the loop, 0 to 1
            struct A { float4 p : POSITION; float4 c : COLOR; float4 t : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float4 c : COLOR; float4 t : TEXCOORD0; };
            // The card is 0 to 1 in both directions and its window fills the picture; no matrix of a camera is asked. Where pictures begin at the top, Unity keeps those it draws into upside down.
            float4 Place(float2 p)
            {
                p = (p - _Window.xy) / _Window.zw * 2 - 1;
                #if UNITY_UV_STARTS_AT_TOP
                p.y = -p.y;
                #endif
                return float4(p, .5, 1);
            }
            V vert(A i) { V o; o.p = Place(i.p.xy); o.c = i.c; o.t = i.t; return o; }
            //<
            float Shape(float2 p) { p = saturate((p - float2(0, 760)) / float2(292, 520)); return tex2Dlod(_MainTex, float4(_Flame.xy + p * _Flame.zw, 0, 0)).r; }
            float2 Soft(float2 p) { return tex2Dlod(_MainTex, float4(_Noise.xy + (frac(p) * 128 + 2) / 132 * _Noise.zw, 0, 0)).rg; }
            // Flames round a fist with hard clean edges: their shape climbs and wavers, two copies take turns, noise eats into them.
            float4 Fire(float2 p, float u)
            {
                float rise = smoothstep(0, 1, (1230 - p.y) / 300), k = 3 + 7 * rise, v = 0; float2 h = (p - float2(98, 1190)) / 52; float hold = dot(h, h); hold = 1 - .8 * exp(-.5 * hold * hold);
                for (int i = 0; i < 2; i++) { float q = frac(u * 7 + i * .5), x = p.x + k * sin(p.y / 19 + 6.28319 * 8 * u + i * 2) + k * .5 * sin(p.y / 9 + p.x / 21 + 6.28319 * 13 * u); v += (1 - abs(2 * q - 1)) * Shape(float2(x, p.y + (q - .5) * 64 * hold)); }
                float n = Soft(float2(p.x / 170, p.y / 210 + 5 * u)).x * .6 + Soft(float2(p.x / 105 + .3, p.y / 150 + 9 * u)).y * .4; v += (n - .5) * .34 * smoothstep(.05, .3, v);
                float e = fwidth(v) * .75, r = max(.04, e), s = max(.045, e);          // edges are never thinner than a point of the picture, or they would look torn
                float3 c = lerp(float3(.68, .10, .05), lerp(float3(.95, .38, .10), lerp(float3(1, .79, .27), float3(1, .95, .70), smoothstep(.84, .93, v)), smoothstep(.70, .78, v)), smoothstep(.485 - s, .485 + s, v)); float a = smoothstep(.40 - r, .40 + r, v); return float4(c * a, a);
            }
            float4 Look(float4 c, float4 t)
            {
                if (t.z > 1.5) return Fire(t.xy, _Moment + t.w) * c.a;
                float4 l = tex2Dlod(_MainTex, float4(t.xy, 0, 0)) * c.a; return float4(l.rgb * c.rgb, l.a * t.z);
            }
            //>
            float4 frag(V i) : SV_Target { return Look(i.c, i.t); }
            ENDHLSL
        }
    }
}
