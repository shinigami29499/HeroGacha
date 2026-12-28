// The drawn edge of all effects, so that they belong to the figures and the painted ground: a thin dark warm line, thicker below and in the shade, almost nothing in the light, open where a flame ends in a tip or burns away. Inside it two or three clear steps of colour.
// A bit of it: never black, never thick. Everything that is drawn as an effect takes line and steps from here.
#ifndef GAME_INK
#define GAME_INK
static const half3 InkFire = half3(.120, .014, .010), InkCold = half3(.008, .030, .130), InkHoly = half3(.170, .070, .018), InkLeaf = half3(.010, .070, .025), InkVenom = half3(.050, .010, .100);

// What glows by itself keeps its own colour on every ground and in every weather. _Own, set by Weather: xyz what is added to the colour so that the weather's exposure and colour filter cancel out,
// w how much more of a white ground it covers. All zero changes nothing. c is premultiplied, a how much of the ground it covers.
float4 _Own;
half4 Shine(half3 c, half a) { half k = 1 + (1 - a) * _Own.w; return half4(c * k * (1 + _Own.xyz), a * k); }

// How much line lies here. inside: pixels from the edge inwards; low: 0 in the light .. 1 below; open: 1 where the line stops.
half Ink(float inside, float low, float open)
{
    float unit = max(_ScreenParams.y, 360) / 720, wide = unit * lerp(.35, 1.75, saturate(low)) * saturate(1 - open);
    return (1 - smoothstep(wide, wide + unit * .9, inside)) * saturate(wide / unit * 2.2) * .82;
}
// The same for any field that is 0 at the edge and grows inwards. high: something that grows upwards on the screen, like the height in the world: it tells what is below. The light comes from above and a little from the right.
half Drawn(float field, float high, float open)
{
    float2 g = float2(ddx(field), ddy(field) * sign(ddy(high) + 1e-9)); float l = max(length(g), 1e-5);
    return Ink(max(field, 0) / l, smoothstep(-.55, .85, dot(g / l, float2(.50, .86))), open);
}
// Heat 0..1 in three steps that lie clearly apart, but still melt a little into each other. much: 0 as it was .. 1 only steps.
float Steps(float h, float much)
{
    float soft = clamp(fwidth(h) * .8, .035, .10); return lerp(h, .14 + .36 * smoothstep(.30 - soft, .30 + soft, h) + .32 * smoothstep(.62 - soft, .62 + soft, h) + .16 * smoothstep(.90 - soft, .90 + soft, h), much);
}
#endif
