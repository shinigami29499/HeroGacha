// Small shared helpers: cheap noise, and the switch for the two-colour picture on a heavy hit.
#ifndef GAME_NOISE
#define GAME_NOISE
float _Impact;                                        // set by Fx: 1 during the impact picture
static const half3 ImpactBack = half3(.62, .015, .04);

float Hash(float2 p) { p = frac(p * float2(.1031, .1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x); }
float Noise(float2 p)
{
    float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
    return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1), f.x), f.y);
}
// Rolling billows, 0..1: round hills with soft valleys between them, like the edge of a cloud. All fire and smoke of the heroes takes its edge from here, so nothing in it ends in a point (owner, 29 December 2026: "pointy flame is bad").
float Billow(float2 p) { float a = Noise(p) * 2 - 1, b = Noise(p * 2.1 + 5.7) * 2 - 1; return saturate(sqrt(a * a + .015) * 1.05 + sqrt(b * b + .015) * .42); }
#endif
