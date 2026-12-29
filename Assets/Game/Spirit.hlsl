// What the weapons (Spirit.shader) and the skills (SpiritArt.shader) of Evamor are painted with: white water-light and black smoke, drops, stars and embers.
#ifndef GAME_SPIRIT
#define GAME_SPIRIT
static const half3 Deep = half3(.150, .235, .360), Clear = half3(.420, .600, .800), Light = half3(.880, 1.040, 1.160), Core = half3(1.75, 1.85, 1.92), Edge = half3(.030, .050, .095);
static const half3 Soot = half3(.0045, .0035, .0050), Haze = half3(.030, .025, .034), Pale = half3(.330, .290, .350), Ember = half3(2.10, .520, .040);
// One layer over another, both with their share already in the colour.
half4 Over(half4 low, half4 top) { return top + low * (1 - top.a); }
// A drop: d how far inside, wide its size. Bright, with a darker lower half.
half4 Drop(float d, float fat, float w) { half in_ = smoothstep(-w * .5, w * .8, d) * step(.003, fat); return half4(lerp(Clear, Core, smoothstep(.15, .65, d / max(fat, .002))) * in_, in_ * .95); }
// Drops that run along x and drift away from the line. many: cells along; full: metres of the band along and across; run: how fast; far: where they begin and end.
half4 Drops(float2 p, float2 full, float many, float run, float t, float own, float least, float2 far, float2 fat, float wrap)
{
    float s = p.x * many - t * run, cell = floor(s), side = step(0, p.y), key = cell - wrap * floor(cell / wrap); float a = Hash(float2(key + .5, own + side * 3.7)), b = Hash(float2(own + 9.1, key + side * 5.3)), life = frac(t * (.7 + .5 * a) + b);
    float2 q = float2((frac(s) - .5 - (a - .5) * .5) / many * full.x, (abs(p.y) - lerp(far.x, far.y, life)) * full.y); float size = lerp(fat.x, fat.y, b * b) * sin(3.1416 * life) * step(least, a); float w = max(fwidth(p.y) * full.y, 1e-5); return Drop(size - length(q * float2(.72, 1)), size, w);
}
// A small star with four rays.
half4 Star(float2 q, float size) { q = abs(q) / max(size, 1e-4); float d = saturate(1 - (sqrt(q.x) + sqrt(q.y))), in_ = smoothstep(.0, .22, d) * step(.002, size); return half4(Core * in_, in_ * .9); }

half4 Water(float d, float mid, float w, float high, float open)          // d: how far inside, in parts of the half width; mid: 0 at the edge .. 1 on the line
{
    float in_ = smoothstep(-w * .5, w, d), s = max(fwidth(mid) * .8, .05); half3 c = lerp(Deep, Clear, smoothstep(.16 - s, .16 + s, mid)); c = lerp(c, Light, smoothstep(.42 - s, .42 + s, mid)); c = lerp(c, Core, smoothstep(.74 - s, .74 + s, mid)); c = lerp(c, Edge, Drawn(d, high, open)); return half4(c, 1) * in_ * lerp(.78, .97, smoothstep(.1, .6, mid));
}

// Smoke with one clear line of its own. d: how far inside; dense: 0 a wisp .. 1 the body.
half4 Smoke(float d, float dense, float w, float high, float pale)
{
    half in_ = smoothstep(-w * .5, w * 1.4, d) * lerp(.55, .97, dense); half3 c = lerp(Haze, Soot, dense); c = lerp(c, Pale, saturate(Drawn(d, -high, 0) * pale)); return half4(c * in_, in_);          // the light lies on the upper edge
}
// Embers: one in every few cells, glowing up and going out.
half4 Embers(float2 p, float2 full, float many, float run, float t, float own, float least, float reach)
{
    float s = p.x * many - t * run, cell = floor(s), a = Hash(float2(cell + .5, own)), b = Hash(float2(own + 2.3, cell + .5)), life = frac(t * (.55 + .5 * b) + a); float2 q = float2((frac(s) - .5 - (b - .5) * .6) / many * full.x, (p.y - (b * 2 - 1) * reach * (.4 + .6 * life)) * full.y); q = float2(q.x + q.y * .5, q.y - q.x * .5); float size = (.0045 + .0065 * a) * sin(3.1416 * life) * step(least, b); float d = size - (abs(q.x) * .62 + abs(q.y)), w = max(fwidth(p.y) * full.y, 1e-5); half k = smoothstep(-w * .5, w, d) * step(.002, size); return half4(lerp(Ember, half3(2.4, 1.5, .5), smoothstep(.3, .8, d / max(size, .001))) * k, k);
}
// A turning ring of water-light: Eva's shield, and the rings of her skills. thick: 0 .. 1, thicker there.
half4 Ring(float2 p, float t, float gone, float own, float thick, float high)
{
    float a = p.x * 6.28319, y = p.y, w = max(fwidth(y), 1e-4); float2 o_ = float2(cos(a - t * 2.4), sin(a - t * 2.4)), q = float2(cos(a - t * 4.1), sin(a - t * 4.1)); float n = Noise(o_ * 1.9 + own), m = Noise(q * 3.6 + own * 2), hole = smoothstep(gone * 1.25 - .22, gone * 1.25 + .02, Noise(o_ * 1.4 + own + 20) * .999); half4 o = 0;
    // Three streams that cross each other; the first carries the shape.
    for (int k = 0; k < 3; k++)
    {
        float f = float(k), mid = f < .5 ? (n - .5) * .20 : .40 * sin(a * (f + 1.0) + own * f - t * (1.1 + f * .8)) * (.7 + .6 * n), fat = f < .5 ? .15 + .12 * m + .30 * thick : (.050 + .055 * Noise((f < 1.5 ? o_ : q) * 2.6 + own + f * 7)) * (1 + 1.6 * thick), cut = f < .5 ? 1 : smoothstep(.22, .42, Noise(o_.yx * 1.7 + own + f * 11)); fat *= hole * cut; float d = fat - abs(y - mid);
        o = Over(o, Water(d, saturate(1 - abs(y - mid) / max(fat, .01) + .16 + thick * .5), w, high, f < .5 ? gone : .4 + gone) * step(.01, fat));
    }
    o = Over(o, Drops(float2(p.x, y), float2(1.476, .095), 18, 3.0, t, own, .55 - .45 * thick - .3 * gone, float2(.30, .98), float2(.003, .0095), 18) * (1 - gone)); return o;
}
#endif
