// The drawing of one blow for Hit.shader. Lin's fire is one round ball (RoundHit); all others have parts that follow each other: a small bright core where fist and body meet, a thin bow of pressure, tongues that shoot off the way of the blow and curl over, sparks that fly on, a wisp of smoke at the end. Quick at first, slow at the end.
#ifndef GAME_HITSHAPE
#define GAME_HITSHAPE
#include "Ink.hlsl"

// One tongue of flame that leaves the middle at an angle, thick near its root, and curls over at the end. Above 0 inside; s: 0 at the root, 1 at the tip.
float Tongue(float2 p, float angle, float size, float fat, float curl, float loose, float round_, out float s)
{
    float c = cos(angle), n = sin(angle); float2 q = float2(p.x * c + p.y * n, p.y * c - p.x * n);
    s = q.x / size; float k = saturate(s), bow = curl * k * k * (1.15 - .35 * k) * size; q.y -= bow;
    float body = sqrt(saturate((s - loose) / max(.30, 1 - loose) * 2.6)) * pow(saturate(1 - s), lerp(.80, .42, round_));          // loose: how much of the root has already burnt away
    return min(fat * size * body - abs(q.y), min(s - loose, 1 - s) * size * .7 + .02);
}
float Melt(float a, float b, float k) { float h = saturate(.5 + .5 * (a - b) / k); return lerp(b, a, h) + k * h * (1 - h); }          // the larger of two, melted together
// The side of the sign that is above on the screen: 1 or -1.
float Upwards(float2 p, float high) { float2 dx = ddx(p), dy = ddy(p); float hx = ddx(high), hy = ddy(high), det = dx.x * dy.y - dx.y * dy.x; return (dx.x * hy - dy.x * hx) * det >= 0 ? 1 : -1; }
void Over(inout half4 o, half3 c, float a) { o = half4(o.rgb * (1 - a) + c * a, o.a * (1 - a) + a); }

// A blow of fire (owner, 29 December 2026: "i don't like current. pointy flame is bad"): one round ball that rolls open along the way of the blow and turns to smoke from its edge inwards. No tongue, star or spark; while it goes out it gets soft and smooth, so that no scraps are left (the smoke that stays is Pyre.Puffs). The large half lies behind the struck body, a small bright one before it.
half4 RoundHit(float2 p, float t, float own, float size, float front, float form, half3 low, half3 mid, half3 top, half3 white)
{
    float go = 1 - (1 - t) * (1 - t) * (1 - t), big = step(1.5, size), stretch = form < .5 ? .70 : .84; float2 c = p - float2((front > .5 ? .04 : .12) + .20 * go, 0); c.x *= stretch;
    float full = front > .5 ? lerp(.15, .25 + .03 * big, go) * (1 - smoothstep(.22, .50, t)) : lerp(.20, .50 + .08 * big, go), roll = Billow(p * (front > .5 ? 3.6 : 2.7) + own * 3.1 - float2(t * 1.1, 0)), d = full * (.86 + .34 * lerp(roll, .42, smoothstep(.25, .6, t))) - length(c);
    float k = d / max(full, .01), cover = smoothstep(0, .035 + .42 * t * t, d) * step(.02, full), warm = .36 + k * .54 + (roll - .4) * .16 - (front > .5 ? .75 : .95) * smoothstep(.08, .78, t);
    half3 smoke = lerp(half3(.050, .042, .044), half3(.100, .084, .084), smoothstep(-.05, .30, (roll - .42) * 1.2 + .2)), fire = lerp(low, mid, smoothstep(.20, .34, warm)); fire = lerp(fire, top, smoothstep(.50, .66, warm)); fire = lerp(fire, white, smoothstep(.80, .98, warm));
    float burn = smoothstep(.0, .20, warm); cover *= lerp(.78, .96, burn) * (1 - smoothstep(.42, .88, t)); return half4(lerp(smoke, fire, burn) * cover, cover);
}

// p: x the way of the blow, 1 = the size of the sign; m: x age 0..1, y own number, z colours (0 fire, 1 lightning, 2 holy, 3 a broken heavy attack, 4 the enemies, 5 water, 6 herbs), w size (Hits.Size, 5 a stopped blow, 6 the stroke of a critical blow); front: 1 the half before the body, 0 the half behind it; form: what kind of blow (Hits.Form); high: height in the world. Gives colour times cover, cover.
half4 HitShape(float2 p, float4 m, float front, float form, float high)
{
    float t = m.x, own = m.y, look = m.z, size = m.w, px = max(fwidth(p.y), fwidth(p.x)), w = max(px, 1e-4) * 1.1; half3 low, mid, top, ink;
    if (look < .5) { low = half3(.80, .075, .02); mid = half3(1.30, .34, .035); top = half3(1.52, .88, .20); ink = InkFire; }
    else if (look < 1.5) { low = half3(.02, .20, .50); mid = half3(.06, .56, .80); top = half3(.62, 1.18, 1.22); ink = InkCold; }
    else if (look < 2.5) { low = half3(.80, .42, .34); mid = half3(1.18, .80, .34); top = half3(1.30, 1.18, .86); ink = InkHoly; }
    else if (look > 5.5) { low = half3(.10, .30, .08); mid = half3(.36, .74, .20); top = half3(.90, 1.22, .60); ink = half3(.012, .050, .008); }          // Tansy: the green of leaves
    else if (look > 4.5) { low = half3(.16, .30, .51); mid = half3(.30, .47, .72); top = half3(.84, .97, 1.14); ink = half3(.026, .054, .098); }          // Lielle: water, as on her rapier
    else if (look > 3.5) { low = half3(.010, .20, .19); mid = half3(.045, .62, .56); top = half3(.62, 1.34, 1.20); ink = half3(.004, .050, .055); }          // the Unquiet: the blue-green of the light they carry
    else { low = half3(.62, .010, .27); mid = half3(1.30, .10, .66); top = half3(1.45, .80, 1.15); ink = half3(.055, .002, .040); }          // a heavy attack is broken: the magenta of its ring (Area.shader, Plate)

    bool cool = abs(look - 1) < .5 || look > 3.5; half3 white = look > 5.5 ? half3(1.30, 1.50, 1.08) : look > 4.5 ? half3(1.36, 1.46, 1.56) : cool ? half3(1.12, 1.56, 1.48) : half3(1.62, 1.44, 1.04);          // the heart of a cold blow is never golden

    if (size > 5.5)          // a critical blow of fist or foot: a flash where it lands, then one broad curved stroke with round ends along the way of the blow
    {
        float side = frac(own * 5.7) < .5 ? -1 : 1, roll = Billow(p * 3.2 + own * 2.3 - float2(t * 2, 0)) - .42; float2 q = p - float2(.05, -.95 * side); q.y *= side;          // the stroke lies on a circle that touches the place of contact
        float a = atan2(q.x, q.y), u = saturate(t / .34), v = saturate((t - .24) / .76), head = -.62 + 1.62 * (1 - (1 - u) * (1 - u) * (1 - u)), tail = -.62 + 1.28 * v * v * (3 - 2 * v), fat = .20 * (1 - .55 * v), k = saturate((a - tail) / max(head - tail, .01));
        float e1 = saturate(1 - (head - a) / (fat * .72)), e0 = saturate(1 - (a - tail) / (fat * .5)), thick = fat * (.42 + .50 * sin(2.45 * pow(k, 1.2))) * sqrt(saturate(1 - e1 * e1)) * sqrt(saturate(1 - e0 * e0)) * step(tail, a) * step(a, head), d = thick + roll * .10 * thick / .2 - abs(length(q) - 1);
        float in_ = d / fat, cover = smoothstep(0, .02 + w, d) * step(.004, thick) * (1 - smoothstep(.58, .86, t)), warm = in_ * 1.15 + .30 * k - .55 * v + roll * .25;
        half3 c2 = lerp(low, mid, smoothstep(.16, .28, warm)); c2 = lerp(c2, top, smoothstep(.52, .66, warm)); c2 = lerp(c2, white, smoothstep(.92, 1.08, warm)); half4 o2 = half4(c2 * cover, cover) * .94;
        float r2 = length(p - float2(.05, .02)) / (1 + roll * .16), flash = 1 - smoothstep(.16, .42, t), a2 = smoothstep(.40, .06, r2) * flash; Over(o2, lerp(top, white, smoothstep(.30, .12, r2)), a2 * .92); float glow = exp(-r2 * r2 * 7) * flash * .35; o2.rgb += mid * glow * (1 - o2.a); return front * o2;
    }
    if (size > 4.5)          // stopped: a short bow of light that slides along the barrier and gets thin
    {
        float2 c = p - float2(-.95, 0); float a = atan2(c.y, c.x) * (frac(own) < .5 ? 1 : -1), r = length(c), go = 1 - (1 - t) * (1 - t);
        float head = -.35 + 1.15 * go, tail = head - .95 * (1 - .55 * go), k = saturate((a - tail) / (head - tail)), thick = .095 * (1 - .7 * t) * pow(k, .7) * sqrt(saturate((1 - k) * 7));
        float off = abs(r - 1.22 - .05 * go), in_ = thick - off, line_ = smoothstep(-w, w, in_) * step(.001, thick), glow = exp(-off * off * 90) * k * saturate((1 - k) * 5) * .30, gone = 1 - smoothstep(.55, 1, t);
        half3 cc = lerp(mid, top, smoothstep(.25, .45, in_ / max(thick, .001))); cc = lerp(cc, ink, line_ * Drawn(in_, high, smoothstep(.45, 0, k))); float aa = saturate(line_ + glow) * gone; return front * half4(cc * aa, aa * .9);
    }

    if (look < .5) return RoundHit(p, t, own, size, front, form, low, mid, top, white);

    float holy = step(1.5, look) * step(look, 2.5), big = step(1.5, size), turn = frac(own * 7.3) < .5 ? -1 : 1, up = Upwards(p, high), r = length(p); half4 o = 0;
    // Every blow has its own bundle: 0 straight, 1 swung, 2 knee, 3 kick, 4 the last of a chain, 5 the giant fist. spread: how wide the tongues open; lean: where the bundle looks, against the way of the blow; whirl: how far they curl to one side.
    float spread = form < .5 ? .42 : form < 1.5 ? .60 : form < 2.5 ? .55 : form < 3.5 ? .95 : 1.15, lean = form < .5 ? 0 : form < 1.5 ? .40 * turn : form < 2.5 ? .65 * up : form < 3.5 ? -.30 * up : 0, whirl = form < .5 ? .45 : form < 1.5 ? 1.15 : form < 2.5 ? .60 : .80;
    float count = front > .5 ? (form > 3.5 ? 5 : form > 2.5 ? 4 : 3) : 2;

    // The wisp of smoke: behind everything, late and thin; a holy blow has none.
    if (front < .5 && holy < .5)
    {
        float2 z = p - float2(.22 + .34 * t, (.10 + .30 * t) * up); float sway = (Noise(float2(z.x * 3 + own, z.y * 3 - t * 2)) - .5) * .30, zr = length((z + sway) * float2(1, .8)), late = smoothstep(.30, .55, t);
        float puff = (.16 + .20 * t) * (.75 + .5 * Noise(z * 5 + own)) - zr, haze = smoothstep(0, .10, puff) * late * (1 - smoothstep(.60, 1, t)) * .50; half3 grey = look < .5 ? half3(.21, .15, .14) : cool ? half3(.13, .19, .22) : half3(.17, .11, .22); Over(o, grey, haze);
    }

    // The bow of pressure: runs ahead of the flames, thin, open at both ends. A strong blow has a second one.
    if (front > .5)
        for (float j = 0; j < 1 + big; j += 1)
        {
            float b = saturate((t - .02 - .07 * j) / (.50 + .08 * j)), go = 1 - (1 - b) * (1 - b) * (1 - b); float2 c = p - float2(-.34 - .12 * j, .06 * turn * j); float a = abs(atan2(c.y, c.x) - .22 * lean), far = lerp(.42, 1.02 - .20 * j, go), wide = (.62 + .20 * big) * (1 - .35 * b);
            float thick = .034 * (1 - b) * smoothstep(wide, wide * .15, a) * step(b, .999), in_ = thick - abs(length(c) - far), a1 = smoothstep(-w * .5, w, in_) * step(.004, thick) * step(.001, b); Over(o, lerp(top, mid, saturate(b * 1.4)), a1 * .85); 
        }

    // The tongues. The air drags at them: they wave, more at the ends, always outwards.
    float2 way = p / max(r, .001), flow = p * 3.0 - way * t * 1.6 + own, wave = float2(Noise(flow), Noise(flow + 17.3)) - .5, q = p * (1 + (size < 3.5 ? 1.0 : .25) * max(0, r - .42)) + wave * (.06 + .46 * r) * (1 - .75 * holy);          // the squeeze: no tongue gets far away, yet its tip stays pointed
    float d = -1, heat = 0, tip = 0, s;
    for (float i = 0; i < count; i += 1)
    {
        float a = Hash(float2(i + 1.3 + front * 9, floor(own * 13) + 2)), b = Hash(float2(floor(own * 11) + 5, i + 7.7 + front * 9));          // uneven: every tongue has its own angle, length, thickness and moment
        float wait = .06 * i * (.5 + b), x = saturate((t - wait) / (.92 - wait)), go = 1 - pow(1 - x, 3.2); if (x <= 0) continue;
        float at = lean + ((i + .5) / count * 2 - 1) * spread * (front > .5 ? 1 : 1.5) * turn + (a - .5) * .35 + (front > .5 ? 0 : .55 * turn * (1 - holy)), main = 1 - abs((i + .5) / count * 2 - 1); b = max(b, .75 * step(.9, main));          // the pair behind turns to one side and the middle tongue is always long: otherwise they open to an even V, an arrowhead, and those are forbidden
        float far = lerp(.40 + .52 * b * lerp(.45, 1, main), .62 + .34 * main, holy) * lerp(.35, 1, go), fat = lerp(.25 + .13 * a, .27 + .08 * a, holy) * (1 - .35 * x), side = form > .5 && form < 1.5 ? turn : (at - lean >= 0 ? 1 : -1), curl = side * whirl * (.30 + 1.35 * x) * (.5 + .9 * a) * (1 - .4 * holy), loose = smoothstep(.16, 1, x) * (.72 + .22 * a);
        float e = Tongue(q, at, far, fat, curl, loose, holy, s); if (e > d) tip = smoothstep(.55, .92, s); d = Melt(e, d, lerp(.075, .03, holy)); heat = max(heat, saturate(e / max(fat * far, .001) * 1.35) * .55 + saturate(e * 30) * .62 * (1 - saturate((s - loose) / max(1 - loose, .01))));
    }
    // It burns away in patches at the end, so that torn pieces fly on.
    float eat = Noise(q * 5 - way * t * 2 + own * 5), lick = Noise(q * float2(5.5, 8.5) - way * t * 4 + own * 3) - .5, gone_ = smoothstep(.45, 1, t); d += lick * .17 * smoothstep(.12, .75, r) * (1 - .85 * max(holy, tip)); d -= gone_ * .16 * saturate(eat * 1.6 - .2) * (1 - .7 * holy);
    float fade = 1 - smoothstep(.80, 1, t), full = smoothstep(-w * .6, w * .9, d) * fade, warm = heat * (1.22 - .50 * t) + lick * .30 * (1 - holy);
    half3 c1 = lerp(low, mid, smoothstep(.24, .36, warm)); c1 = lerp(c1, top, smoothstep(.68, .82, warm)); c1 = lerp(c1, ink, Drawn(d, high, max(tip, gone_))); Over(o, c1, full);

    if (front > .5)
    {
        // The accent of the first moment: a hollow star of light, longer along the blow, that shuts to a point.
        float shut = 1 - smoothstep(.04, .34, t), arm = .50 + .12 * big; float2 z = abs(p - float2(.04, 0)) / float2(arm * (.55 + .45 * shut), arm * .62 * shut + .001); float in2 = (1 - sqrt(z.x) - sqrt(z.y)) * arm * .5, a3 = smoothstep(-w * .6, w * .9, in2) * step(.02, shut);
        Over(o, lerp(mid, lerp(top, white, holy > .5 ? .7 : .8 * smoothstep(.05, .09, in2)), smoothstep(.016, .040, in2)), a3);
        // The core: pressed flat against the body, gone after a moment.
        float k = saturate(t / .30), core = (.150 + .02 * big) * sin(3.1416 * pow(k, .45)) * step(k, .999), ray = atan2(p.y, p.x + .02), torn = .62 + .38 * sin(ray * 5 + own * 9) * sin(ray * 2 + own * 4), in_ = core * torn - length((p - float2(.03, 0)) * float2(1.25, .80)), a2 = smoothstep(-w * 1.5, w * 1.5, in_) * step(.01, core) * step(.5, abs(look - 3));          // the break has only its star
        Over(o, lerp(mid, lerp(top, white, look < .5 || holy > .5 ? .6 : .25), smoothstep(.0, .030, in_)), a2);
        // Sparks that fly on, small slivers along their way.
        float many = 3 + 3 * big + (form > 3.5 ? 2 : 0);
        for (float n = 0; n < many; n += 1)
        {
            float a = Hash(float2(n + 3.1, floor(own * 17) + 1)), b = Hash(float2(floor(own * 19) + 4, n + 9.2)), at = lean * .7 + (a - .5) * 2 * (spread + .35), x = saturate((t - .04 * b) / .96), go = .14 + (.55 + .60 * b) * (1 - pow(1 - x, 2.6)); float2 f = float2(cos(at), sin(at)), g = p - f * go;
            float len = .095 * (1 - x) + .020, over = abs(dot(g, float2(-f.y, f.x))), along = abs(dot(g, f)) / len, dot_ = .021 * (1 - .5 * x) * (1 - along * along) - over, cover = smoothstep(-w * .7, w * .7, dot_) * step(along, 1) * step(.05, x) * (1 - smoothstep(.75, 1, x)); Over(o, lerp(top, mid, x), cover);
        }
    }
    return o;
}
#endif
