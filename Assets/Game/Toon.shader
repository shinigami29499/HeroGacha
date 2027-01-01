// Meant to look drawn, not 3D: flat colours, one painted shadow at the far side, thin line in a darker tone of the colour beside it. Light enough for phones.
Shader "Game/Toon"
{
    Properties
    {
        _BaseMap ("Picture", 2D) = "white" {}
        _Tint ("Tint", Color) = (1,1,1,1)
        _Shade ("Shadow colour", Color) = (.4,.4,.56,1)
        _Accent ("Colour that replaces strong colours", Color) = (.8,.08,.12,1)
        _Plain ("Colour that replaces white and grey", Color) = (.3,.31,.37,1)
        _Grade ("How much is recoloured", Range(0,1)) = 0
        _Dye ("Only red cloth takes the accent colour", Range(0,1)) = 0
        _Rim ("Edge light", Color) = (.9,.95,1,1)
        _Void ("Void body with glowing cracks", Range(0,1)) = 0
        [HDR] _Crack ("Crack glow", Color) = (.1,1.6,1.4,1)
        _Dense ("How many cracks", Range(0,1)) = 1
        _Eye ("Glowing eye", Range(0,1)) = 0
        _Fighter ("Fighter, not scenery", Range(0,1)) = 0
        _Cutoff ("Cut-out", Range(0,1)) = 0
        _Line ("Outline", Range(0,3)) = 1
        _Face ("No shadows from hair", Range(0,1)) = 0
        _Cover ("Undershirt closes the neckline", Range(0,1)) = 0
        _Shine ("Band of light on the hair", Range(0,1)) = 0
        _Backlight ("How much of the two edge lights from behind it takes", Range(0,1)) = 1
        _Stand ("Figure: x, row in depth, shake sideways, stretch upwards", Vector) = (0,0,0,0)
        _One ("One plain colour; strength 1: all of it, .5: only the bright part, which is skin", Color) = (1,1,1,0)
        _Painted ("The picture is a palette of plain colours", Range(0,1)) = 0
        _Gone ("Dissolved", Range(0,1)) = 0
        _Lamp ("The Unquiet: the light in field 6 of 16 of the palette glows", Range(0,1)) = 0
        _Lamps ("The Lantern Eater: how many of its seven lights burn, fields 9 to 15", Range(0,7)) = 0
        _Front ("Pulled to the front, metres", Range(0,.05)) = 0
        [HideInInspector] _Key ("Light: way, share of sun or moon", Vector) = (0,0,0,0)
        [HideInInspector] _KeyTone ("Light: colour", Vector) = (0,0,0,0)
        [HideInInspector] _Drop ("Shadow: throw and darkness", Vector) = (0,0,0,0)
        [HideInInspector] _Fist0 ("A burning fist: middle, reach", Vector) = (0,0,0,0)
        [HideInInspector] _Fist1 ("The other burning fist", Vector) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
        #include "Noise.hlsl"
        #include "Light.hlsl"
        half4 _HazeTone;
        TEXTURE2D(_BaseMap); SAMPLER(sampler_BaseMap);
        CBUFFER_START(UnityPerMaterial)
        float4 _BaseMap_ST; half4 _Tint, _One, _Shade, _Accent, _Plain, _Rim, _Crack; half _Grade, _Dye, _Void, _Dense, _Eye, _Fighter, _Cutoff, _Line, _Face, _Cover, _Shine, _Backlight, _Painted, _Lamp, _Lamps; float _Front, _Gone; float4 _Stand;
        float4 _Key, _KeyTone, _Drop;         // set for every figure by Fighter: way to the light that is strongest where it stands, share of the sun there; its colour; how far and how dark it throws its shadow
        float4 _Fist0, _Fist1;                 // set for Lin by Flames: fists that are alight; xyz the middle, w how far the fire reaches, 0: not burning
        CBUFFER_END

        // The fist itself on fire (owner, 28 December 2026: "the fire cover the hand"): how far out of the fire a spot of the body lies, 0 the heart of a fist, 1 where it ends. The border licks upwards, never twice the same.
        float Alight(float3 w)
        {
            float d = 9;
            if (_Fist0.w > 0) d = distance(w, _Fist0.xyz) / _Fist0.w;
            if (_Fist1.w > 0) d = min(d, distance(w, _Fist1.xyz) / _Fist1.w);
            if (d > 3.2) return 9;
            return d + (Noise(float2(w.x * 34 + w.z * 29, w.y * 26 - _Time.y * 9)) - .5) * .55;
        }

        float4 Flat(float3 w)
        {
            if (_Fighter < .5) return TransformWorldToHClip(w);
            w.y *= 1 + _Stand.w; w.x = _Stand.x + (w.x - _Stand.x) * (1 - _Stand.w * .8) + _Stand.z;
            return TransformWorldToHClip(w + UNITY_MATRIX_V[2].xyz * _Front);
        }

        // Strong colours of the picture become the accent, white and grey become the plain colour; light and dark stay.
        half3 Recolour(half3 c)
        {
            half top = max(c.r, max(c.g, c.b)), low = min(c.r, min(c.g, c.b)), light = dot(c, half3(.3, .55, .15));
            half red = smoothstep(.4, .6, (c.r - max(c.g, c.b)) / max(c.r, .01)) * _Dye;
            c = lerp(c, _Accent.rgb * (.35 + c.r * 1.3), red);
            half strong = smoothstep(.25, .6, (top - low) / max(top, .01));
            return lerp(c, lerp(_Plain.rgb * light, _Accent.rgb * (.25 + top * .85), strong), _Grade);
        }

        // The picture as plain areas of colour: fine shading and strands are wiped away, strong drawn lines stay, light falls into few steps.
        half4 Areas(float2 uv)
        {
            half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, uv);
            if (_Fighter < .5 || _Painted > .5) return c;
            half3 wide = SAMPLE_TEXTURE2D_BIAS(_BaseMap, sampler_BaseMap, uv, 3).rgb, fine = c.rgb - wide;
            half3 plain = wide + fine * smoothstep(.1, .22, length(fine));
            half tone = sqrt(dot(plain, half3(.3, .55, .15)) + 1e-4), steps = 5, k = tone * steps, w = fwidth(k) + .02;
            half flat = (floor(k) + smoothstep(.5 - w, .5 + w, frac(k))) / steps;
            flat = max(flat, .5 / steps);
            if (_One.a > .7) return half4(_One.rgb, c.a);
            if (_One.a > .2 && tone > .62) return half4(_One.rgb, c.a);
            c.rgb = lerp(plain * (flat * flat) / (tone * tone), c.rgb, _Face);          // eyes and mouth stay as drawn
            return c;
        }

        float _Soften;          // Settings, shade and outline: the share of the fighters' toon shade and outline that is taken away (0 to .75)

        float3 Key() { return _KeyTone.a > .5 ? _Key.xyz : float3(.5, .62, -.6); }
        // One soft shadow, only on what is really turned away.
        half Lit(float3 n)
        {
            float turn = dot(n, Key()) - .06, w = fwidth(turn) + .02;
            return max(_Face, smoothstep(-w, w, turn));
        }

        // Colour in light and shadow: a big plain shadow, a second darker one deep in it, and less light towards the feet.
        half3 Paint(half3 c, float3 n, half lit, float high)
        {
            float turn = dot(n, Key()) + .52, w = fwidth(turn) + .20;
            w = fwidth(turn) + .03; half deep = smoothstep(w, -w, turn) * (1 - _Face);
            return c * lerp(lerp(_Shade.rgb, 1, lit) * lerp(1, _Shade.g - _Shade.b > .03 ? half3(.90, .84, .82) : half3(.84, .78, .84), deep), 1, _Soften) * lerp(half3(.80, .70, .70), 1, smoothstep(0, .75, high));
        }

        // A line wherever one part of the figure lies in front of another, seen from the viewer: chin over neck, nose over cheek, hair over face, arm over body.
        float Deep(float2 at) { return LinearEyeDepth(LoadSceneDepth(at), _ZBufferParams); }
        half Contour(float4 at)
        {
            float wide = max(1, _ScaledScreenParams.y / 820), step_ = _Face > .5 ? .025 : .02, here = Deep(at.xy);
            float4 d = here - float4(Deep(at.xy + float2(wide, 0)), Deep(at.xy - float2(wide, 0)), Deep(at.xy + float2(0, wide)), Deep(at.xy - float2(0, wide)));
            d = d < -.12 ? 0 : d;                     // the stage behind
            float2 jump = min(max(d.xz, d.yw), d.xz + d.yw);         // a slope goes on to the other side, an edge does not
            return smoothstep(step_, step_ * 1.6, max(jump.x, jump.y));
        }

        // The hard shadow a part in front throws on what lies under it (bangs on the forehead, chin on the neck, locks on locks, belts and coat on the body): a look into the depth a little way up, towards the light. One more look, so phones can have it too.
        half Under(float4 at, float3 w, float3 n)
        {
            if (_Front > 0 || _Face > .5) return 0;          // none on a face: it lay as blotches on the forehead and across an eye (Design lead, 30 December 2026). The shade of the bangs is painted.
            float here = Deep(at.xy), px = .024 * abs(UNITY_MATRIX_P._m11) * _ScaledScreenParams.y * .5 / here;
            float up = ddy(TransformWorldToView(w).y) < 0 ? -1 : 1;          // which way is up on this screen
            half sum = 0;          // three looks side by side, so that the edge of the shade is a line and not a stair
            for (int k = -1; k <= 1; k++) { float gap = here - Deep(at.xy + float2(.45, up) * px + float2(k * 1.2, k * .5 * up)); sum += step(.018, gap) * step(gap, .22); }          // farther than .22 it is not lying on her
            return sum / 3;
        }

        // Light of a hit on the bodies: one hard edge like the shadow, so it shapes them.
        float4 _HotAt, _Flare; half4 _FlareTone;
        half3 Hot(float3 w, float3 n, half3 c)
        {
            float3 to = _HotAt.xyz - w; float far = length(to) / (_HotAt.w + .01);
            float3 round = float3(n.x, 0, 0) + UNITY_MATRIX_V[1].xyz * n.y - UNITY_MATRIX_V[2].xyz * n.z;
            half on = smoothstep(.18, .26, dot(round, normalize(to)));
            return (c + .08) * _FlareTone.rgb * (on * _Flare.z * 1.5 * exp(-far * far));
        }

        // A beaten enemy falls apart in torn flakes. Returns what is left at this spot, 0 = just gone.
        float Left(float3 w)
        {
            float left = _Gone > 0 ? Noise(w.xy * 9) * .7 + Noise(w.xy * 27) * .3 - _Gone * 1.02 : 1;
            clip(left); return left;
        }
        // The one light an enemy of the Unquiet carries. x: 1 on their cold light, y: 1 on a burning light of the Lantern Eater, z: 1 on one that is dark.
        half3 Lamp(float2 uv)
        {
            float field = floor(uv.x * 16), warm = step(8.5, field), on = step(field - 8.5, _Lamps);
            return half3(step(abs(field - 6), .5), warm * on, warm * (1 - on)) * step(.5, _Lamp);
        }
        ENDHLSL

        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            Cull Off
            Stencil { Ref 8 WriteMask 8 Pass Replace }     // marks the figures: shades are painted only beside them
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; half4 bare : COLOR; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; float3 w : TEXCOORD2; half fog : TEXCOORD3; half bare : TEXCOORD4; };
            V vert(A i)
            {
                V o; o.w = TransformObjectToWorld(i.p.xyz); o.p = Flat(o.w); o.bare = i.bare.r;
                o.n = TransformObjectToWorldNormal(i.n); o.uv = TRANSFORM_TEX(i.uv, _BaseMap); o.fog = ComputeFogFactor(TransformWorldToHClip(o.w).z);
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half4 c = Areas(i.uv);
                clip(c.a - _Cutoff);
                half3 lamp = Lamp(i.uv); float left = 1;
                if (lamp.x + lamp.y > .5) clip(.94 - _Gone); else left = Left(i.w);          // the light goes out last
                float3 n = normalize(i.n), v = _Fighter > .5 ? float3(0, 0, -1) : normalize(GetWorldSpaceViewDir(i.w));
                half edge = 1 - saturate(dot(n, v));
                if (_Impact > .5) return half4(_Fighter > .5 ? (half3)(step(.7, edge) * (1 - _Face)) : ImpactBack * .45, 1);

                c.rgb = Recolour(c.rgb) * _Tint.rgb;
                c.rgb = lerp(c.rgb, half3(.085, .08, .115), _Cover * step(i.bare, .5));
                // One hard shadow, seen from the picture and not from the world: it stays at the lower left like in a drawing.
                float3 face = float3(n.xy, -n.z);
                half lit = _Fighter > .5 ? Lit(n) * (1 - Under(i.p, i.w, normalize(i.n))) : .55 + .12 * step(.6, n.y);
                // What stands between them and the sun takes its light away. Their own body does not: the look starts beyond it, so faces stay as drawn.
                half sun = _Fighter > .5 ? _Key.w * Shade(i.w + _Sun.xyz * .55) : 1;
                half3 o = _Fighter > .5 ? Paint(c.rgb, n, lit, i.w.y) : c.rgb * lerp(_Shade.rgb, 1, lit);
                // The burning city behind her draws a hard warm edge on the side away from the light.
                o += _Fighter * (1 - _Void) * (1 - _Face) * smoothstep(.55, .85, edge) * smoothstep(.15, .45, -face.x) * step(-.5, face.y) * (c.rgb * .9 + .10) * half3(1.0, .50, .28) * (_KeyTone.a > .5 ? _HazeTone.rgb * .8 : 1) * _Backlight;
                // Sun or moon behind them draws a bright edge.
                o += _Fighter * (1 - _Face) * smoothstep(.45, .80, edge) * smoothstep(.10, .55, dot(n, _Sun.xyz)) * (c.rgb * .8 + .12) * _KeyTone.rgb * _KeyTone.a * sun * 1.5 * _Backlight;
                o += _Fighter * Hot(i.w, n, c.rgb) * (1 - .6 * _Face);
                // They stand in the same light as the ground: warm near a fire, cool under a cloud.
                if (_Fighter > .5 && _KeyTone.a > .5) { half3 light = _SkyTone.rgb + _KeyTone.rgb * sun * lit + half3(.18, .22, .42) * _Air.w; o = o * lerp(1, light, .62) + c.rgb * Pools(i.w, n) * lerp(1, .45, _Face) * .75; }
                o = lerp(o, c.rgb * .5, step(abs(floor(i.uv.x * 16) - 5), .5) * step(.5, _Lamp));          // inside the hoods and sleeves of the Unquiet it stays black: no edge light, no sun
                half line_ = _Fighter * Contour(i.p) * (1 - _Soften);
                o = lerp(o, c.rgb * half3(.26, .15, .15), line_ * (_Face > .5 ? .75 : .65));
                // Painted light on the hair: one torn band around the head.
                half band = abs(face.y - .55 + (Noise(i.uv * 16) - .5) * .16);
                o += _Shine * lit * smoothstep(.09, 0, band) * half3(.20, .19, .17);

                // Void body: almost black, glowing cracks that breathe.
                half light = dot(c.rgb, half3(.3, .55, .15));
                float2 at = i.uv * (1 - .45 * _Painted), q = at * 26;          // on a palette the places lie wider apart
                half crack = smoothstep(.07, .015, abs(Noise(q + Noise(q * .7) * 2) - .5)) * smoothstep(.42, .62, Noise(at * 7 + 4) - (1 - _Dense) * .3);
                half3 dark = half3(.026, .024, .058) + light * half3(.15, .16, .30) * (.25 + lit * .75);
                dark += _Crack.rgb * crack * (.75 + .35 * sin(_Time.y * 2.4 + i.w.y * 5)) * (1 - _Face);
                o = lerp(o, dark, _Void);

                half rim = step(.74, edge) * step(.45, face.x) * _Void * (1 - _Face);          // only the dark enemies need a light edge
                o += _Rim.rgb * rim * (.12 + light * .35) * _Rim.a;
                o = lerp(o, _Crack.rgb * (.5 + light), _Eye);
                o *= lerp(1, lerp(half3(.60, .60, .74), half3(1.10, 1.08, 1.03), smoothstep(.05, 1.15, i.w.y)), _Fighter);          // light above, dark feet: head, chest and fists are read first, as in League of Legends
                o = lerp(o, _Crack.rgb * 1.3, smoothstep(.09, .03, left));
                if (_Fist0.w + _Fist1.w > 0)
                {
                    float d = Alight(i.w);
                    // White-hot on the knuckles, then yellow and orange, fading into her own colour; the drawn lines between the fingers stay. Further up the arm only the warm light of the fire.
                    half3 fire = lerp(half3(2.00, 1.62, .72), half3(1.70, .62, .02), smoothstep(.20, .85, d));
                    fire = lerp(fire, half3(.85, .12, .006), line_ * .7);
                    o += half3(.55, .17, .012) * smoothstep(2.8, .9, d) * (1 - _Face);
                    o = lerp(o, fire, smoothstep(1.25, .35, d) * .88 * (1 - _Face));
                }
                // Brighter than anything else on the body, whatever light it stands in, with a slow breath.
                half breath = .86 + .14 * sin(_Time.y * 1.8 + UNITY_MATRIX_M._m03 * 2 + UNITY_MATRIX_M._m23);
                o = lerp(o, half3(.80, 2.15, 1.95) * breath, lamp.x); o = lerp(o, half3(2.20, 1.25, .40) * breath, lamp.y); o = lerp(o, c.rgb * half3(.10, .09, .12), lamp.z);
                return half4(MixFog(o, i.fog), 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Outline"
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Front
            Stencil { Ref 8 WriteMask 8 Pass Replace }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #define BOLD 1.9          // fighters only: the line this much wider, and darker (by its square root), so that it holds at the size of a fight
            struct A { float4 p : POSITION; float4 round : TANGENT; float2 uv : TEXCOORD0; };   // round: direction shared by all corners at one spot, so the line has no gaps
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; half fog : TEXCOORD1; float3 w : TEXCOORD2; };
            V vert(A i)
            {
                V o; float3 w = TransformObjectToWorld(i.p.xyz);
                o.w = w;
                float d = min(distance(w, _WorldSpaceCameraPos), 14);
                // An even line, a bit stronger than inside the figure.
                w += normalize(TransformObjectToWorldDir(i.round.xyz)) * _Line * lerp(1, BOLD, _Fighter) * (1 - _Soften * _Fighter) * (.0008 + .0006 * Noise(i.uv * 9 + i.p.y * 14)) * d * 3 / abs(UNITY_MATRIX_P._m11);          // swells like a brush line
                o.p = Flat(w); o.uv = TRANSFORM_TEX(i.uv, _BaseMap); o.fog = ComputeFogFactor(TransformWorldToHClip(w).z);
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                clip(_Line - .01); Left(i.w);
                if (_Impact > .5) return 1;
                half4 c = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv);
                half3 o = Recolour(c.rgb) * _Tint.rgb * lerp(half3(.34, .20, .21), half3(.24, .25, .34), _Void) * rsqrt(lerp(1, BOLD, _Fighter));
                if (_Fist0.w + _Fist1.w > 0) o = lerp(o, half3(.90, .12, .006), step(Alight(i.w), 1.1) * (1 - _Face));
                return half4(MixFog(o, i.fog), 1);
            }
            ENDHLSL
        }

        Pass
        {
            // One copy of the ghost trail: the figure in its own colours. Fx draws it into a picture of its own; Soft.shader lays that behind the fighters.
            Name "Ghost"
            Tags { "LightMode"="Ghost" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            half4 _Edge; float4 _Copy;                    // colour and strength; row in depth, how many copies are newer, share of the trail colour
            struct A { float4 p : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; float3 n : TEXCOORD1; float3 w : TEXCOORD2; };
            V vert(A i)
            {
                V o; float3 w = TransformObjectToWorld(i.p.xyz); o.w = w;
                o.p = TransformWorldToHClip(w + UNITY_MATRIX_V[2].xyz * (_Front - _Copy.y * .8));       // newer copies lie in front of older ones
                o.n = TransformObjectToWorldNormal(i.n); o.uv = TRANSFORM_TEX(i.uv, _BaseMap);
                return o;
            }
            half4 frag(V i) : SV_Target
            {
                half4 c = Areas(i.uv);
                clip(c.a - _Cutoff);
                c.rgb = Recolour(c.rgb) * _Tint.rgb;
                float3 n = normalize(i.n);
                half lit = Lit(n);
                c.rgb = Paint(c.rgb, n, lit, 1);
                c.rgb = lerp(lerp(c.rgb, _Edge.rgb, _Copy.z), lerp(half3(.02, .025, .06), _Edge.rgb * .55, smoothstep(.35, .75, 1 - abs(n.z))), _Void);       // the dark enemies trail as dark shapes with an edge in their glow colour
                // The copy burns away: holes with a glowing edge eat upwards through it, what is left glows.
                float gone = 1 - saturate(_Edge.a / .72), n_ = Noise(float2(i.w.x * 7 + i.w.z * 5, i.w.y * 6 - _Time.y * 2.6)) * .65 + Noise(float2(i.w.x * 17 - i.w.z * 13, i.w.y * 14 - _Time.y * 4)) * .35, left = n_ - gone * 1.05 + .10; clip(left);
                half3 hot = _Edge.r > _Edge.g ? half3(1.0, .30, .03) : half3(.45, 1.0, .9), ember = lerp(_Edge.rgb * .55, lerp(_Edge.rgb, hot, .55), saturate(lit * .8 + .1 - gone * .5)); c.rgb = lerp(c.rgb, ember, saturate(.72 + gone));
                c.rgb = lerp(c.rgb, hot, 1 - smoothstep(0, .06, left)); float see = saturate(_Edge.a * 1.05); return half4(saturate(c.rgb) * see, see);
            }
            ENDHLSL
        }

        Pass
        {
            // The body thrown flat onto the floor as one dark shape: it ties the figure to the ground.
            Name "Cast"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off ZWrite Off Blend DstColor Zero
            Stencil { Ref 16 ReadMask 16 WriteMask 16 Comp NotEqual Pass Replace }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 p : SV_POSITION; float high : TEXCOORD0; float2 at : TEXCOORD1; };
            V vert(float4 p : POSITION)
            {
                V o; float3 w = TransformObjectToWorld(p.xyz); o.high = w.y;
                w.x += _Stand.z + w.y * _Drop.x; w.z += w.y * _Drop.y; w.y = .012;
                o.at = w.xz; o.p = _Fighter > .5 ? TransformWorldToHClip(w) : 0; return o;
            }
            half4 frag(V i) : SV_Target { clip(_Line - .01 + _Face); clip(.5 - _Gone); clip(i.high + .05); float far = saturate(dot(i.at - _Stand.xy, _Drop.xy * rsqrt(dot(_Drop.xy, _Drop.xy) + .001)) * .85); return half4(1 - (1 - half3(.36, .33, .47)) * lerp(1, .42, far) * _Drop.z, 1); }          // deep at the feet, lighter further away; faint where no sun comes through
            ENDHLSL
        }

        Pass
        {
            // The same body as the sun sees it, for the real shadows of the upper levels (Quality).
            Tags { "LightMode"="ShadowCaster" }
            ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0)
            {
                V o; float3 w = TransformObjectToWorld(p.xyz); w.y *= 1 + _Stand.w; w.x = _Stand.x + (w.x - _Stand.x) * (1 - _Stand.w * .8) + _Stand.z;
                o.p = _Fighter > .5 ? TransformWorldToHClip(w) : 0; o.uv = TRANSFORM_TEX(uv, _BaseMap); return o;
            }
            half4 frag(V i) : SV_Target { clip(_Line - .01 + _Face); clip(.5 - _Gone); clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a - _Cutoff); return 0; }
            ENDHLSL
        }

        // Where each spot of a figure was one picture ago. Only DLSS asks for it; without it a running figure leaves a smear.
        Pass
        {
            Name "MotionVectors"
            Tags { "LightMode"="MotionVectors" }
            ColorMask RG
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/ObjectMotionVectors.hlsl"
            ENDHLSL
        }
        Pass
        {
            Tags { "LightMode"="DepthOnly" }
            ColorMask R Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 p : SV_POSITION; float2 uv : TEXCOORD0; };
            V vert(float4 p : POSITION, float2 uv : TEXCOORD0) { V o; o.p = Flat(TransformObjectToWorld(p.xyz)); o.uv = TRANSFORM_TEX(uv, _BaseMap); return o; }
            half4 frag(V i) : SV_Target { clip(SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, i.uv).a - _Cutoff); return 0; }
            ENDHLSL
        }
    }
}
