// A pointed church window: a gold line, a ring of coloured glass between lead lines, and a picture behind it. Worked out for every picture point, so it is sharp at any size and is a single plate to draw.
Shader "Game/Glass"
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
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            // c: colour of the glass. uv: place on the picture; how far the light has risen (0 to 1); how grey. box: place from the middle, half size. form: width of the ring, height of the pointed part, 1 = lit, 1 = has a picture, 2 = open, 3 = filled with the colour itself.
            struct A { float4 p : POSITION; half4 c : COLOR; float4 uv : TEXCOORD0; float4 box : TEXCOORD1; float4 form : TEXCOORD2; };
            struct V { float4 p : SV_POSITION; half4 c : COLOR; float4 uv : TEXCOORD0; float4 box : TEXCOORD1; float4 form : TEXCOORD2; };
            V vert(A i) { V o; o.p = UnityObjectToClipPos(i.p); o.c = i.c; o.uv = i.uv; o.box = i.box; o.form = i.form; return o; }
            //<
            float Over(float deep, float from, float w) { return saturate((deep - from) / w + .5); }
            float3 Lin(float3 c) { return c * c * (c * .3 + .7); }
            float3 Window(float3 glass, float3 pic, float4 uv, float2 p, float2 a, float4 form, float d, float side, float2 heart, float w)
            {
                float ring = form.x, deep = -d, lead = max(1.2, ring * .14), bottom = -a.y - p.y, straight = heart.y + a.y; float t, size, zone;
                // Which pane of glass: they follow the edge, with a keystone at the top.
                if (bottom > side) { size = 2. * a.x / 4.; t = p.x / size + 8.; zone = 3.; }
                else if (p.y > heart.y) { float whole = atan2(a.y - heart.y, -heart.x); size = whole * (a.x - heart.x) / 5.5; t = atan2(p.y - heart.y, abs(p.x) - heart.x) / whole * 5.5; zone = p.x < 0. && t < 5. ? 1. : 2.; }
                else { float n = max(1., floor(straight / (max(ring, 1.) * 3.6) + .5)); size = straight / n; t = (heart.y - p.y) / size; zone = p.x < 0. ? 4. : 5.; }
                float id = floor(t), f = t - id, near = min(f, 1. - f) * size, chance = frac(sin(id * 12.99 + zone * 37.7) * 437.58);
                float3 g = glass * (.55 + .75 * chance); g = lerp(g, g + float3(.26, .20, .10), step(.72, chance)); g *= .82 + .22 * p.y / a.y; g = lerp(dot(g, float3(.3, .59, .11)) * float3(.42, .46, .56), g, form.z);
                float3 black = float3(.035, .04, .06), brass = lerp(float3(.24, .27, .33), float3(.86, .70, .42), form.z);
                g = lerp(black, g, Over(near, lead * .5, w));
                float3 c = lerp(brass, black, Over(deep, 2., w)); c = lerp(c, g, Over(deep, 2. + lead, w)); c = lerp(c, black, Over(deep, ring - lead, w)); c = lerp(c, brass, Over(deep, ring, w));
                // Behind the ring. The part the light has not reached yet is dark.
                float high = (p.y + a.y - ring) / max(1., 2. * a.y - 2. * ring), level = uv.z; float dark = level >= 1. ? 0. : Over((high - level) * (2. * a.y - 2. * ring), 0., w); float3 inner = pic * lerp(1., .20, dark);
                if (level > 0. && level < 1.) inner = lerp(inner, float3(1., .87, .56), 1. - saturate(abs(high - level) * (2. * a.y - 2. * ring) - 1.2));
                return lerp(Lin(c), Lin(inner), Over(deep, ring + 1.5, w));
            }
            //>
            half4 frag(V i) : SV_Target
            {
                float3 pic = tex2D(_MainTex, i.uv.xy).rgb; pic = lerp(float3(.066, .078, .115), sqrt(max(pic, 0)), i.form.w > 2.5 ? 0 : saturate(i.form.w)); if (i.form.w > 2.5) pic = sqrt(max(i.c.rgb, 0)); pic = lerp(pic, dot(pic, float3(.3, .59, .11)), i.uv.w);
                float2 p = i.box.xy, a = i.box.zw; float rise = i.form.y; float2 heart = float2((a.x * a.x - rise * rise) / (2 * a.x), a.y - rise);
                float side = p.y > heart.y ? length(float2(abs(p.x) - heart.x, p.y - heart.y)) - (a.x - heart.x) : abs(p.x) - a.x, d = max(side, -a.y - p.y), w = max(length(float2(ddx(p.x), ddy(p.x))), 1e-4);
                return half4(Window(sqrt(max(i.c.rgb, 0)), pic, i.uv, p, a, i.form, d, side, heart, w), i.c.a * saturate(.5 - d / w) * (i.form.w > 1.5 && i.form.w < 2.5 ? 1 - Over(-d, i.form.x + 1.5, w) : 1));
            }
            ENDHLSL
        }
    }
}
