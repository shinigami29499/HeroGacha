// Light and weather that floor, stones and figures share, computed here and not by the light sources of the engine: one sun or moon high above, clouds with gaps that pass between it and the ground,
// the light of the open sky from everywhere, and the fires. Weather.cs sets the values and computes the same clouds for the figures; keep Open here and Weather.Open alike.
#ifndef GAME_LIGHT
#define GAME_LIGHT
float4 _Fires[6];             // burning figures: place, strength (set by Weather)
float4 _Air;                  // x: how bright the day is, y: wet, z: snow, w: glow of a lightning in the clouds
float4 _Sun;                  // way to the sun or the moon
float4 _SunTone, _SkyTone;    // light that comes straight from it; light of the sky, which also reaches the shade
float4 _Cloud;                // xy: how far the clouds have drifted, z: how much of the sky they cover, w: how soft their edges are
float4 _Strike;               // place where lightning came down, w: its light
float _Since;                 // only for checks: the moment the clock of the weather starts at (Weather.Hold); 0 in the game
#define SKY_CLOCK (_Time.y - _Since)
static const float3 Lamps[6] = { float3(-4.6, 1.3, 5.2), float3(3.4, 1.3, 5.2), float3(-7.6, 1.2, 4.7), float3(8.1, 1.2, 4.7), float3(-24.6, 1.3, 5.2), float3(23.4, 1.3, 5.2) };          // fire bowls and lanterns, see Stage.cs

// Warm light of bowls, lanterns and burning figures. n: which way the surface looks.
half3 Pools(float3 w, float3 n)
{
    float lamps = 0, fires = 0, t = SKY_CLOCK;
    for (int i = 0; i < 6; i++)
    {
        float3 d = Lamps[i] - w; float far = dot(d, d); lamps += exp(-far * .13) * (.35 + .65 * saturate(dot(n, d) * rsqrt(far + .01) * .5 + .5)) * (.93 + .07 * sin(t * (2.1 + i * .37) + i * 2));
        d = _Fires[i].xyz - w; far = dot(d, d); fires += exp(-far * .95) * _Fires[i].w * (.4 + .6 * saturate(dot(n, d) * rsqrt(far + .01) * .5 + .5));
    }
    float3 s = _Strike.xyz - w; return half3(1.0, .47, .15) * lamps * lerp(2.3, .95, _Air.x) + half3(1.0, .36, .09) * fires + half3(.42, .52, 1.0) * (_Strike.w * exp(-dot(s, s) * .07) * (.35 + .65 * saturate(dot(n, s) * rsqrt(dot(s, s) + .01) * .5 + .5)));
}

// 0..1: how much of the sun or moon reaches a place. We go from there towards it up to the clouds, nine metres above the ground, and look whether there is a gap.
float Open(float3 w)
{
    float2 q = (w.xz + _Sun.xz / max(_Sun.y, .2) * (9 - w.y)) * .15 + _Cloud.xy; float n = Noise(q) * .60 + Noise(q * 2.3 + 4) * .27 + Noise(q * 5.1 + 9) * .13;
    return smoothstep(_Cloud.z - _Cloud.w, _Cloud.z + _Cloud.w, n);
}
// Leaves of the trees around the court break the light into spots.
float Leaves(float3 w) { float t = SKY_CLOCK; return lerp(.72, 1.06, smoothstep(.34, .58, Noise(w.xz * 1.15 + float2(sin(t * .55) * .22, t * .03)))); }

// All light from above on a surface that looks to n.
half3 Above(float3 w, float3 n) { return _SkyTone.rgb * (.80 + .20 * n.y) + _SunTone.rgb * (Open(w) * Leaves(w) * saturate(dot(n, _Sun.xyz) * 1.35)) + half3(.18, .22, .42) * _Air.w; }

// 0..1 snow on a spot; high parts and places in the open first.
half Cover(float3 w, float up) { float s = Noise(w.xz * .8) * .6 + Noise(w.xz * 3.1 + 5) * .4; return saturate((_Air.z * 1.25 - s) * 5) * smoothstep(.35, .75, up); }
#endif
