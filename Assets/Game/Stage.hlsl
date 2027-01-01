// What all parts of the arena share: light of a blow, darkness around it, warm haze in the distance.
#ifndef GAME_STAGE
#define GAME_STAGE
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Noise.hlsl"
#include "Light.hlsl"
float4 _HotAt, _Flare; half4 _FlareTone; half _Dim; half4 _HazeTone, _AirLow, _AirHigh, _GroundTone;   // _AirLow, _AirHigh: the air of a place of the story (Scenery.cs), near the ground and above; a of the first 1: it counts, a of the second: metres in which it thickens. The others are set by Fx: place and size of a blow, z: its strength
// The picture of the ground in the colour of the place, for places that share one picture of stones (Scenery.cs). a 0: as it is; a up to .5: a picture of its own, a x 2 is how much of its colour stays.
half3 Paved(half3 map) { return _GroundTone.a > .0 ? lerp(dot(map, half3(.3, .59, .11)), map, _GroundTone.a > .5 ? .30 : _GroundTone.a * 2) * _GroundTone.rgb : map; }
half3 Air(half3 c, float3 w)
{
    float3 d = (w - _HotAt.xyz) / (_HotAt.w * 1.5 + .01);
    float far = saturate((w.z - 5) / 62) + .04 * smoothstep(7, 9, w.z); half3 low = half3(.62, .25, .20), high = half3(.30, .15, .25); if (_AirLow.a > .5) { low = _AirLow.rgb; high = _AirHigh.rgb; far = saturate((w.z - 4.5) / _AirHigh.a) * .8 + saturate(-w.y / 7) * .25 * saturate(26 / _AirHigh.a); }
    c = lerp(c, lerp(low, high, saturate(w.y / 11)) * _HazeTone.rgb, min(.58, 1 - (1 - far) * (1 - far)));     // evening haze: gold below, violet above
    half own = step(.5, _AirLow.a); c = lerp(c, dot(c, half3(.3, .59, .11)), .22 - .16 * own); c = lerp(c, lerp(half3(.115, .15, .19) * (_SkyTone.rgb * .9 + _SunTone.rgb * .5), _AirLow.rgb * .8, own), (.24 + .10 * smoothstep(-1, 5, w.z)) * (1 - .55 * own));          // cool mist over everything: dark lines turn grey, the stage steps back behind the fighters
    half3 day = c;
    c = c * (1 - _Dim) + (day * 1.7 + .03) * _FlareTone.rgb * (_Flare.z * exp(-dot(d, d)));
    return _Impact > .5 ? ImpactBack * (.25 + dot(c, .6)) : c;
}
#endif
