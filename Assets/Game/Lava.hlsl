// The one fire of Lin: every spell takes its colours from here, so flames, dragon, fist, barrier, burst floor and explosions always belong together.
// Deep red, red, orange, yellow, cream; little blue, or bright places turn pink.
#ifndef GAME_LAVA
#define GAME_LAVA
// The steps melt into each other and lie close together: a flame is one glowing body, not rings of colour.
half3 Lava(float h)
{
    half3 c = lerp(half3(.62, .04, .015), half3(1.10, .13, .02), smoothstep(-.05, .32, h));
    c = lerp(c, half3(1.45, .34, .03), smoothstep(.20, .62, h)); c = lerp(c, half3(1.66, .76, .08), smoothstep(.50, .90, h)); return lerp(c, half3(1.9, 1.36, .40), smoothstep(.80, 1.12, h));
}
// The same steps for healing: moss, leaf, spring green, pale gold.
half3 Leaf(float h)
{
    half3 c = lerp(half3(.01, .16, .06), half3(.04, .52, .13), smoothstep(0, .24, h));
    c = lerp(c, half3(.20, 1.00, .22), smoothstep(.24, .44, h)); c = lerp(c, half3(.72, 1.45, .32), smoothstep(.46, .66, h)); return lerp(c, half3(1.65, 1.85, .95), smoothstep(.74, .96, h));
}
#endif
