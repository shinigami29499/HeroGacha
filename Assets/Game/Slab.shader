// Plates, lines and glows of the screen, worked out for every picture point instead of painted, so they are sharp at any size.
Shader "Game/Slab"
{
    Properties { [PerRendererData] _MainTex ("Picture", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            // A RectMask2D (the lists that are pushed) cuts the plates like it cuts the letters.
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            // The editor would else show a bright stand-in for one picture at the first use of a variant.
            #pragma editor_sync_compilation
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            float4 _ClipRect;
            sampler2D _MainTex;
            // box: place from the middle, half size. form: round corner (below 0: cut straight), width of the line (0 = full plate), width of the glow, how grey the picture is.
            struct A { float4 p : POSITION; half4 c : COLOR; float4 uv : TEXCOORD0; float4 box : TEXCOORD1; float4 form : TEXCOORD2; };
            float _Turn;              // 0 to 1: where the light that runs around an outline is now, the same for all
            struct V { float4 p : SV_POSITION; half4 c : COLOR; float4 uv : TEXCOORD0; float4 box : TEXCOORD1; float4 form : TEXCOORD2; float2 at : TEXCOORD3; };
            V vert(A i) { V o; o.p = UnityObjectToClipPos(i.p); o.c = i.c; o.uv = i.uv; o.box = i.box; o.form = i.form; o.at = i.p.xy; return o; }
            half4 frag(V i) : SV_Target
            {
                half4 c = tex2D(_MainTex, i.uv.xy); if (i.uv.w > .5) c.rgb = GammaToLinearSpace(c.rgb); c.rgb = lerp(c.rgb, dot(c.rgb, half3(.3, .59, .11)), i.form.w); c *= i.c;
                float r = i.form.x; float2 e = abs(i.box.xy) - i.box.zw, q = e + r; float d = r < 0 ? max(max(e.x, e.y), (e.x + e.y - r) * .7071) : length(max(q, 0)) + min(max(q.x, q.y), 0) - r, w = max(fwidth(d), 1e-4);
                if (i.uv.z > 0)
                {
                    // The light: a bright head, behind it a tail that fades over less than half the way.
                    float t = frac(atan2(i.box.x, i.box.y) * .1591549 - _Turn), g = saturate(1 - abs(d + i.form.y * .5) / i.form.z), edge = saturate(.5 - (abs(d + i.form.y * .5) - i.form.y * .5) / w);
                    c.rgb = lerp(c.rgb, half3(1, .92, .72), smoothstep(.80, .99, t)); c.a *= smoothstep(.36, .78, t) * saturate((1 - t) * 60) * max(edge, g * g * .5);
                }
                else if (i.form.z > 0) { float g = saturate(1 - max(d, 0) / i.form.z); c.a *= g * g * (d < 0 ? saturate(1 + d / (i.form.z * .3)) : 1); }
                else if (i.form.y > 0) c.a *= saturate(.5 - (abs(d + i.form.y * .5) - i.form.y * .5) / w);
                else if (r != 0) c.a *= saturate(.5 - d / w);
                #ifdef UNITY_UI_CLIP_RECT
                c.a *= UnityGet2DClipping(i.at, _ClipRect);
                #endif
                // Less than one step of brightness, another one at every point: a long dark fade shows no stripes. A plain colour is not changed by it.
                float n = frac(52.9829189 * frac(dot(i.p.xy, float2(.06711056, .00583715)))) - .5; float3 lit = max(c.rgb, 0); c.rgb = lit + n * .0089 * (lit * .6 + sqrt(lit) * .4);
                return c;
            }
            ENDHLSL
        }
    }
}
