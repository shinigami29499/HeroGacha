// The one fire of Lin: every spell takes its colours from here, so flames, dragon, fist, barrier, burst floor and explosions always belong together.
// Deep red, red, orange, yellow, cream; little blue, or bright places turn pink.
#ifndef GAME_LAVA
#define GAME_LAVA
half3 Lava(float h)
{
    half3 c = lerp(half3(.24, .012, .008), half3(.82, .055, .012), smoothstep(0, .24, h));
    c = lerp(c, half3(1.28, .24, .018), smoothstep(.24, .44, h)); c = lerp(c, half3(1.62, .66, .06), smoothstep(.46, .66, h)); return lerp(c, half3(2.0, 1.50, .52), smoothstep(.74, .96, h));
}
// The same steps for healing: moss, leaf, spring green, pale gold.
half3 Leaf(float h)
{
    half3 c = lerp(half3(.01, .16, .06), half3(.04, .52, .13), smoothstep(0, .24, h));
    c = lerp(c, half3(.20, 1.00, .22), smoothstep(.24, .44, h)); c = lerp(c, half3(.72, 1.45, .32), smoothstep(.46, .66, h)); return lerp(c, half3(1.65, 1.85, .95), smoothstep(.74, .96, h));
}
#endif
