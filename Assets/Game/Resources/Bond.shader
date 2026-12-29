// The thread on Evamor's health bar (Bond.cs): two fine strands that wind around each other, clear water for Eva, black smoke with a pale edge for Mor. A ripple runs along it when hurt (black) or healing (white) goes over from one sister to the other.
// at: x along (0 .. 1), y across (-1 .. 1), z how much of the bar is full, w 1 = black; ripple: x how far it has come (1 and more: none), y 1 = black, z own clock.
Shader "Game/Bond"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend One OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma editor_sync_compilation
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            float4 _ClipRect;
            struct A { float4 p : POSITION; half4 c : COLOR; float4 at : TEXCOORD0; float4 ripple : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; half4 c : COLOR; float4 at : TEXCOORD0; float4 ripple : TEXCOORD1; float2 place : TEXCOORD2; };
            V vert(A i) { V o; o.p = UnityObjectToClipPos(i.p); o.c = i.c; o.at = i.at; o.ripple = i.ripple; o.place = i.p.xy; return o; }
            // BEGIN PAINT
            half4 Strand(float d, float w, float dark, float heat)
            {
                half in_ = smoothstep(-w, w, d), rim = smoothstep(-w * 1.6 - .16, -.02, d); half4 k = half4(lerp(half3(.50, .46, .54), half3(.012, .009, .014), in_), 1) * max(in_, rim * .75);
                half3 c = lerp(half3(.45, .66, .90), half3(1, 1, 1), saturate(in_ * .75 + heat)); return lerp(half4(c, 1) * max(in_ * .96, rim * .45), k, dark);
            }
            half4 Bond(float4 at, float4 ripple)
            {
                float x = at.x * 100, y = at.y, t = ripple.z, w = max(fwidth(y), .02), ends = smoothstep(0, .03, at.x) * smoothstep(at.z + .004, at.z - .03, at.x), near_ = ripple.x < 1 ? exp(-pow((at.x - ripple.x * 1.25 + .1) * 9, 2)) * smoothstep(0, .12, ripple.x) * smoothstep(1, .8, ripple.x) : 0; half4 o = 0; float swell = 1 + .5 * near_, dark = lerp(at.w, ripple.y, smoothstep(.12, .55, near_));
                for (int k = 0; k < 2; k++) { float a = x * .17 - t * 1.5 + k * 3.14159, wave = sin(a) * (.40 + .10 * sin(x * .06 + t * .8)) * swell, fat = (.17 + .07 * sin(x * .11 - t * 2.1 + k * 2)) * swell; half4 s = Strand(fat - abs(y - wave), w, dark, near_) * ends * lerp(.72, 1, smoothstep(-.6, .6, cos(a))); o = s + o * (1 - s.a); }
                return o;
            }
            // END PAINT
            half4 frag(V i) : SV_Target
            {
                half4 c = Bond(i.at, i.ripple) * i.c.a;
                #ifdef UNITY_UI_CLIP_RECT
                c *= UnityGet2DClipping(i.place, _ClipRect);
                #endif
                return c;
            }
            ENDHLSL
        }
    }
}
