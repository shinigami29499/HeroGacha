// Small shared helpers: cheap noise, and the switch for the two-colour picture on a heavy hit.
#ifndef GAME_NOISE
#define GAME_NOISE
float _Impact;                                        // set by Fx: 1 during the impact picture
static const half3 ImpactBack = half3(.62, .015, .04);
static const half3 StageFar = half3(.50, .58, .68);     // where floor and backdrop meet

float Hash(float2 p) { p = frac(p * float2(.1031, .1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
float Noise(float2 p)
{
    float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
    return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1), f.x), f.y);
}
// A figure stands upright in the picture on its spot of the floor, however far the camera looks down. depth: how much of its own depth is left.
float3 Side(float3 w, float row, float depth)
{
    return float3(w.x, 0, row) + UNITY_MATRIX_V[1].xyz * w.y - UNITY_MATRIX_V[2].xyz * (w.z - row) * depth;
}
#endif
