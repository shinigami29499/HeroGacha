// What all parts of the arena share: light of a blow, darkness around it, warm haze in the distance.
#ifndef GAME_STAGE
#define GAME_STAGE
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Noise.hlsl"
#include "Light.hlsl"
float4 _HotAt, _Flare; half4 _FlareTone; half _Dim, _Night; half4 _HazeTone;   // set by Fx: place and size of a blow, z: its strength
half3 Air(half3 c, float3 w)
{
    float3 d = (w - _HotAt.xyz) / (_HotAt.w * 1.5 + .01);
    float far = saturate((w.z - 5) / 62) + .04 * smoothstep(7, 9, w.z); c = lerp(c, lerp(half3(.62, .25, .20), half3(.30, .15, .25), saturate(w.y / 11)) * _HazeTone.rgb, min(.58, 1 - (1 - far) * (1 - far)));     // evening haze: gold below, violet above
    c = lerp(c, dot(c, half3(.3, .59, .11)), .22); c = lerp(c, half3(.115, .15, .19) * (_SkyTone.rgb * .9 + _SunTone.rgb * .5), .24 + .10 * smoothstep(-1, 5, w.z));          // cool mist over everything: dark lines turn grey, the stage steps back behind the fighters
    half3 day = c; c = lerp(c, (dot(c, .33) * .75 + c * .25) * half3(.40, .13, .26), _Night * .92);
    c = c * (1 - _Dim) + (day * 1.7 + .03) * _FlareTone.rgb * (_Flare.z * exp(-dot(d, d)));
    return _Impact > .5 ? ImpactBack * (.25 + dot(c, .6)) : c;
}
#endif
