// The hole after a slam (Crater.cs). The floor is flat and stays whole: every point of the hole is moved along our line of sight onto the floor. On the screen it is where it would be in a real hole,
// for the depth it lies on the floor, below all figures and their shadows. Only the flying stones are really in the air.
// _Life: x seconds since the blow, y how far it has closed again 0..1, z own number, w 1 embers glow in it .. 0 none.
Shader "Game/Crater"
{
    Properties { _Map ("Paving", 2D) = "grey" {} _Size ("Metres of the picture, its lower edge", Vector) = (20,14,-7,0) _Write ("Writes depth", Float) = 0 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+2" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Blend One OneMinusSrcAlpha ZWrite [_Write] Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Stage.hlsl"
            #include "Lava.hlsl"
            TEXTURE2D(_Map); SAMPLER(sampler_Map); float4 _Size, _Life;
            struct A { float4 p : POSITION; float3 n : NORMAL; float4 was : TANGENT; float4 kind : TEXCOORD0; float4 start : TEXCOORD1; };
            struct V { float4 p : SV_POSITION; float2 lay : TEXCOORD0; float3 w : TEXCOORD1; half4 kind : TEXCOORD2; half3 light : TEXCOORD3; half3 pools : TEXCOORD4; half4 glow : TEXCOORD5; };          // lay: where the paving of this point lay; glow: x embers, y how far a crack has run, z snow, w solid
            float3 Turned(float3 p, float a) { float s = sin(a), c = cos(a); p.xy = float2(p.x * c - p.y * s, p.x * s + p.y * c); s = sin(a * .7); c = cos(a * .7); p.yz = float2(p.y * c - p.z * s, p.y * s + p.z * c); return p; }
            V vert(A i)
            {
                V o; float t = _Life.x, back = smoothstep(0, 1, _Life.y); float3 p, n = i.n, was = i.was.xyz; bool stone = i.kind.x > 2.5, crack = i.kind.x > 1.5 && !stone;
                if (stone)
                {
                    // Up, down, one bounce, still. Heavy: gravity is stronger than real.
                    const float g = 14; float up = i.was.y, t1 = 2 * up / g, t2 = t1 * .30, a = min(t, t1), b = clamp(t - t1, 0, t2), rest = i.kind.z;
                    p = i.start.xyz + float3(i.was.x, 0, i.was.z) * (a + b * .45); p.y = max(0, up * a - .5 * g * a * a) + max(0, up * .30 * b - .5 * g * b * b); float turn = i.was.w * (a + b * .7);
                    float grow = smoothstep(0, .05, t) * (1 - smoothstep(.15, .95, _Life.y)); p += Turned(i.p.xyz, turn) * grow; p.y += rest * grow; n = Turned(n, turn); was = p;
                }
                else
                {
                    // The ground gives way at once, slabs swing a little too far and settle; at the end everything sinks back.
                    float d = max(0, t - i.was.w), k = i.kind.x > .5 ? 1 - exp(-13 * d) * cos(16 * d) : 1 - exp(-24 * d) * (1 + 10 * d); k *= 1 - back; p = lerp(was, i.p.xyz, k); n = lerp(float3(0, 1, 0), n, saturate(k));
                }
                float3 w = TransformObjectToWorld(p); n = normalize(TransformObjectToWorldNormal(n)); o.w = w; o.lay = TransformObjectToWorld(was).xz;
                float3 place = w; if (!stone) { float3 eye = _WorldSpaceCameraPos; place = eye + (w - eye) * ((.004 - eye.y) / min(w.y - eye.y, -.05)); } o.p = TransformWorldToHClip(place);
                half shade = crack ? .8 : lerp(1, i.kind.w, stone ? 1 : 1 - back); o.light = Above(w, n) * shade; o.pools = Pools(w, n) * shade; o.kind = half4(i.kind.x, crack ? 1 : i.kind.y, i.kind.w, stone ? 1 : i.kind.z);
                // The embers cool from the rim inwards. Faces that look into the hole take their light.
                float cool = smoothstep(.7, 3.5, t), facing = saturate(dot(n, normalize(float3(UNITY_MATRIX_M._m03 - w.x, .35, UNITY_MATRIX_M._m23 - w.z))) * .8 + .2), heat = smoothstep(0, .12, t) * _Life.w * (1 - back);
                o.glow.x = i.start.w * heat * (i.kind.x > .5 ? facing * (1 - cool) * (1 - cool) * .5 : saturate(1.25 - cool * 1.35 / (.35 + .65 * i.start.w)));
                float front = saturate(1 - exp(-11 * max(0, t - .02))) * 1.1; o.glow.y = 0; if (crack) { o.glow.y = saturate((front - i.start.w) * 7); o.glow.x = heat * saturate(1.05 - i.start.w * .75 - cool * 1.35); }
                o.glow.z = Cover(w, n.y); o.glow.w = 1 - smoothstep(.45, 1, _Life.y); return o;
            }
            half4 frag(V i) : SV_Target
            {
                float2 at = (i.lay - float2(0, _Size.z)) / _Size.xy; half3 map = SAMPLE_TEXTURE2D(_Map, sampler_Map, at).rgb, soft = SAMPLE_TEXTURE2D_LOD(_Map, sampler_Map, at, 5).rgb; float n = Noise(i.lay * 3.3 + _Life.z), fine = Noise(i.lay * 9.1 + _Life.z);
                // Paving as in Floor.shader; earth: the soft colour of the place, warmer and darker, lumpy.
                half3 o = lerp(dot(map, half3(.3, .59, .11)), map, .68) * half3(.80, .81, .84); half earth = saturate(i.kind.y + (fine - .5) * .5 * step(.01, i.kind.y));
                o = lerp(o, half3(.52, .60, .74), i.glow.z * smoothstep(.0, .16, .30 - dot(map, .33) + Noise(i.lay * 5) * .10) * .90 * (1 - earth)); o = lerp(o, (dot(soft, .33) * .6 + soft * .4) * half3(.74, .60, .52) * (.62 + .50 * n + .26 * fine), earth); o *= lerp(1, .78, _Air.y);
                half a = i.kind.w; float g = i.glow.x;
                if (i.kind.x > 1.5 && i.kind.x < 2.5)
                {
                    // A crack: dark, soft at the edge, a glowing thread in it.
                    float side = abs(i.kind.z) + (fine - .5) * .5; a *= smoothstep(1, .45, side) * i.glow.y * .9; o *= .30; g *= smoothstep(.75, .0, side) * 1.05;
                }
                else if (i.kind.x < .5) { float vein = 1 - abs(n * .62 + fine * .38 - .5) * 2; g *= .20 + .42 * n + .42 * smoothstep(.55, 1, vein); }          // embers in the ground: a soft bed, brighter veins
                half3 c = o * i.light + (o + .02) * i.pools * 1.5; half h = saturate(g); c = Air(c, i.w); c = lerp(c, Lava(h * .72), smoothstep(.04, .72, h) * .90); a *= i.glow.w;
                return half4(c * a, a);
            }
            ENDHLSL
        }
    }
}
