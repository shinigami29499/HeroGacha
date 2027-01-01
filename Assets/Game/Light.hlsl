// Light and weather that floor, stones and figures share, computed here and not by the light sources of the engine: one sun or moon high above, clouds with gaps that pass between it and the ground,
// the light of the open sky from everywhere, and the fires. Weather.cs sets the values and computes the same clouds for the figures; keep Open here and Weather.Open alike.
#ifndef GAME_LIGHT
#define GAME_LIGHT
#define FIRES 8                // Weather.FiresMost
float4 _Fires[FIRES];             // burning figures: place, strength (set by Weather)
float4 _Air;                  // x: how bright the day is, y: wet, z: snow, w: glow of a lightning in the clouds
float4 _Sun;                  // way to the sun or the moon
float4 _SunTone, _SkyTone;    // light that comes straight from it; light of the sky, which also reaches the shade
float4 _Cloud;                // xy: how far the clouds have drifted, z: how much of the sky they cover, w: how soft their edges are
float4 _Strike;               // place where lightning came down, w: its light
float _Since;                 // only for checks: the moment the clock of the weather starts at (Weather.Hold); 0 in the game
float4 _Real;                 // the level of the picture (Quality): x 1: the sun throws real shadows, y: samples for their edge, z 1: the stones of the ground stand out, w: metres up to which there are shadows
float4 _Glow[16], _GlowTone[16]; float _Glows;          // lights of effects (Glows): place, 1 / reach squared; colour times strength; how many
TEXTURE2D_SHADOW(_MainLightShadowmapTexture); SAMPLER_CMP(sampler_LinearClampCompare); float4x4 _MainLightWorldToShadow[5];          // by the pipeline
#define SKY_CLOCK (_Time.y - _Since)
static const float3 Lamps[6] = { float3(-4.6, 1.3, 5.2), float3(3.4, 1.3, 5.2), float3(-7.6, 1.2, 4.7), float3(8.1, 1.2, 4.7), float3(-24.6, 1.3, 5.2), float3(23.4, 1.3, 5.2) };          // fire bowls and lanterns, see Stage.cs

// A place of the story brings its own lamps (Scenery.cs): place, w: strength; _PlaceTone: their colour, a 1: they count instead of those of the court.
float4 _PlaceLamp[6]; half4 _PlaceTone;
float4 LampAt(int i) { return _PlaceTone.a > .5 ? _PlaceLamp[i] : float4(Lamps[i], 1); }
half3 LampGlow() { return _PlaceTone.a > .5 ? _PlaceTone.rgb : half3(1.0, .47, .15); }

// Warm light of bowls, lanterns and burning figures. n: which way the surface looks.
half3 Pools(float3 w, float3 n)
{
    float lamps = 0, fires = 0, t = SKY_CLOCK;
    for (int i = 0; i < 6; i++)
    {
        float4 lamp = LampAt(i); float3 d = lamp.xyz - w; float far = dot(d, d); lamps += lamp.w * exp(-far * .13) * (.35 + .65 * saturate(dot(n, d) * rsqrt(far + .01) * .5 + .5)) * (.93 + .07 * sin(t * (2.1 + i * .37) + i * 2));
    }
    for (int k = 0; k < FIRES; k++)
    {
        float3 d = _Fires[k].xyz - w; float far = dot(d, d); fires += exp(-far * .95) * _Fires[k].w * (.4 + .6 * saturate(dot(n, d) * rsqrt(far + .01) * .5 + .5));
    }
    float3 glow = 0; int n_ = (int)_Glows;
    for (int j = 0; j < n_; j++) { float3 to = _Glow[j].xyz - w; float off = dot(to, to); glow += _GlowTone[j].rgb * (exp(-off * _Glow[j].w) * (.35 + .65 * saturate(dot(n, to) * rsqrt(off + .01) * .6 + .4))); }
    float3 s = _Strike.xyz - w; return glow + LampGlow() * lamps * lerp(2.3, .95, _Air.x) + half3(1.0, .36, .09) * fires + half3(.42, .52, 1.0) * (_Strike.w * exp(-dot(s, s) * .07) * (.35 + .65 * saturate(dot(n, s) * rsqrt(dot(s, s) + .01) * .5 + .5)));
}

// 0..1: how much of the sun or moon reaches a place. We go from there towards it up to the clouds, nine metres above the ground, and look whether there is a gap.
float Open(float3 w)
{
    float2 q = (w.xz + _Sun.xz / max(_Sun.y, .2) * (9 - w.y)) * .15 + _Cloud.xy; float n = Noise(q) * .60 + Noise(q * 2.3 + 4) * .27 + Noise(q * 5.1 + 9) * .13;
    return smoothstep(_Cloud.z - _Cloud.w, _Cloud.z + _Cloud.w, n);
}
// Leaves of the trees around the court break the light into spots.
float Leaves(float3 w) { float t = SKY_CLOCK; return lerp(.72, 1.06, smoothstep(.34, .58, Noise(w.xz * 1.15 + float2(sin(t * .55) * .22, t * .03)))); }

// 0..1: does anything stand between this place and the sun? 1 everywhere while the shadows are the painted ones. The edge is sharp where the thing is near and soft where it is far.
float Shade(float3 w)
{
    [branch] if (_Real.x < .5) return 1;
    float far = distance(w, _WorldSpaceCameraPos); float4x4 m = _MainLightWorldToShadow[0]; float3 at = mul(m, float4(w + _Sun.xyz * .02, 1)).xyz;
    if (far > _Real.w || any(at < .002) || any(at > .998)) return 1;
    float metre = length(m[0].xyz); float3 up = mul((float3x3)m, _Sun.xyz); float near = 0, high = 0;
    for (int k = 0; k < 4; k++)
    {
        float2 o = float2(k < 2 ? -1 : 1, k % 2 ? 1 : -1) * metre;          // how far away is what is in the way: look again from further up
        near += SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture, sampler_LinearClampCompare, float3(at.xy + o * .05, at.z) + up * .30); high += SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture, sampler_LinearClampCompare, float3(at.xy + o * .09, at.z) + up * 1.1);
    }
    float wide = (.014 + .026 * (1 - near * .25) + .07 * (1 - high * .25)) * metre, sum = 0; int taps = (int)_Real.y;
    for (int i = 0; i < taps; i++) { float a = i * 2.39996, r = sqrt((i + .5) / taps); sum += SAMPLE_TEXTURE2D_SHADOW(_MainLightShadowmapTexture, sampler_LinearClampCompare, float3(at.xy + float2(cos(a), sin(a)) * (r * wide), at.z)); }
    return lerp(sum / taps, 1, smoothstep(_Real.w * .75, _Real.w, far));
}

// All light from above on a surface that looks to n.
half3 Above(float3 w, float3 n) { return _SkyTone.rgb * (.80 + .20 * n.y) + _SunTone.rgb * (Open(w) * Leaves(w) * Shade(w) * saturate(dot(n, _Sun.xyz) * 1.35)) + half3(.18, .22, .42) * _Air.w; }

// 0..1 snow on a spot; high parts and places in the open first.
half Cover(float3 w, float up) { float s = Noise(w.xz * .8) * .6 + Noise(w.xz * 3.1 + 5) * .4; return saturate((_Air.z * 1.25 - s) * 5) * smoothstep(.35, .75, up); }
#endif
