// Light and weather that floor, stones and figures share. No light sources of the engine: a few soft pools of light, passing shadows of clouds and leaves, wet ground, snow.
#ifndef GAME_LIGHT
#define GAME_LIGHT
float4 _Fires[6];             // burning figures: place, strength (set by Weather)
float4 _Air;                  // x: how strong the sun is, y: wet, z: snow, w: glow of a far lightning
float4 _Strike;               // place where lightning came down, w: its light
static const float3 Lamps[6] = { float3(-4.6, 1.3, 5.2), float3(3.4, 1.3, 5.2), float3(-7.6, 1.2, 4.7), float3(8.1, 1.2, 4.7), float3(-24.6, 1.3, 5.2), float3(23.4, 1.3, 5.2) };          // fire bowls and lanterns, see Stage.cs

// Warm light of bowls, lanterns and burning figures. n: which way the surface looks.
half3 Pools(float3 w, float3 n)
{
    float lamps = 0, fires = 0, t = _Time.y;
    for (int i = 0; i < 6; i++)
    {
        float3 d = Lamps[i] - w; float far = dot(d, d); lamps += exp(-far * .13) * (.35 + .65 * saturate(dot(n, d) * rsqrt(far + .01) * .5 + .5)) * (.93 + .07 * sin(t * (2.1 + i * .37) + i * 2));
        d = _Fires[i].xyz - w; far = dot(d, d); fires += exp(-far * .95) * _Fires[i].w * (.4 + .6 * saturate(dot(n, d) * rsqrt(far + .01) * .5 + .5));
    }
    float3 s = _Strike.xyz - w; return half3(1.0, .47, .15) * lamps * lerp(1.7, .95, _Air.x) + half3(1.0, .36, .09) * fires + half3(.35, .45, 1.0) * (_Strike.w * exp(-dot(s, s) * .05));
}

// The light from above: warm where it comes through, cool under clouds and leaves that slowly pass. Grey weather has one even light.
half3 Above(float3 w)
{
    float t = _Time.y, big = Noise(w.xz * .20 + float2(t * .035, t * .012)), leaf = Noise(w.xz * 1.15 + float2(sin(t * .55) * .22, t * .03)); float lit = smoothstep(.36, .60, big * .72 + leaf * .28);
    half3 c = lerp(half3(.70, .72, .86), half3(1.17, 1.07, .92), lit); c = lerp(half3(.86, .90, .98), c, _Air.x); return c + half3(.18, .22, .42) * _Air.w;
}

// 0..1 snow on a spot; high parts and places in the open first.
half Cover(float3 w, float up) { float s = Noise(w.xz * .8) * .6 + Noise(w.xz * 3.1 + 5) * .4; return saturate((_Air.z * 1.25 - s) * 5) * smoothstep(.35, .75, up); }
#endif
