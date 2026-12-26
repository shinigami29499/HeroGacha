// The drawing of one blow for Hit.shader. Only plain functions, so that the same text can also be drawn outside Unity for a look at the shapes.
#ifndef GAME_HITSHAPE
#define GAME_HITSHAPE

// One tongue of flame that leaves the middle at an angle, thick near its root, and curls over at the end. Above 0 inside; s: 0 at the root, 1 at the tip.
float Tongue(float2 p, float angle, float size, float fat, float curl, float loose, float round_, out float s)
{
    float c = cos(angle), n = sin(angle); float2 q = float2(p.x * c + p.y * n, p.y * c - p.x * n);
    s = q.x / size; float k = saturate(s), bow = curl * k * k * (1.15 - .35 * k) * size; q.y -= bow;
    float body = sqrt(saturate((s - loose) / max(.30, 1 - loose) * 2.6)) * pow(saturate(1 - s), lerp(.75, .42, round_));          // loose: how much of the root has already burnt away
    return min(fat * size * body - abs(q.y), min(s - loose, 1 - s) * size * .7 + .02);
}
float Melt(float a, float b, float k) { float h = saturate(.5 + .5 * (a - b) / k); return lerp(b, a, h) + k * h * (1 - h); }          // the larger of two, melted together

// p: x the way of the blow, 1 = the size of the sign; m: x age 0..1, y own number, z colours (0 fire, 1 enemies, 2 holy, 3 poison), w size (Hits.Size); front: 1 the half before the body, 0 the half behind it; px: size of a pixel. Gives colour times cover, cover.
half4 HitShape(float2 p, float4 m, float front, float px)
{
    float t = m.x, own = m.y, look = m.z, size = m.w, w = px * 1.3; half3 low, mid, top, ink;
    if (look < .5) { low = half3(.62, .055, .02); mid = half3(1.22, .36, .045); top = half3(1.42, 1.00, .42); ink = half3(.20, .02, .015); }
    else if (look < 1.5) { low = half3(.02, .16, .42); mid = half3(.05, .56, .80); top = half3(.66, 1.20, 1.22); ink = half3(.01, .05, .17); }
    else if (look < 2.5) { low = half3(.74, .42, .50); mid = half3(1.20, .86, .42); top = half3(1.32, 1.24, .98); ink = half3(.42, .22, .10); }
    else { low = half3(.26, .05, .44); mid = half3(.50, .16, .76); top = half3(.84, .58, 1.06); ink = half3(.06, .01, .12); }

    if (size > 5.5)          // a drop of poison
    {
        float r0 = length(p), a0 = smoothstep(-w, w, .72 - r0) * (1 - smoothstep(.6, 1.0, t)); half3 c0 = lerp(low, mid, smoothstep(.75, .35, r0)); c0 = lerp(c0, top, smoothstep(.34, .18, length(p - float2(.2, .22)))); return front * half4(c0 * a0, a0);
    }
    if (size > 4.5)          // stopped: a short bow of light that slides along the barrier and gets thin
    {
        float2 c = p - float2(-.95, 0); float a = atan2(c.y, c.x) * (frac(own) < .5 ? 1 : -1), r = length(c), go = 1 - (1 - t) * (1 - t);
        float head = -.35 + 1.15 * go, tail = head - .95 * (1 - .55 * go), k = saturate((a - tail) / (head - tail)), thick = .085 * (1 - .7 * t) * pow(k, .7) * sqrt(saturate((1 - k) * 7));
        float off = abs(r - 1.22 - .05 * go), line_ = smoothstep(thick + w, thick - w, off) * step(.001, thick), glow = exp(-off * off * 90) * k * saturate((1 - k) * 5) * .42; float gone = 1 - smoothstep(.55, 1, t);
        half3 cc = lerp(mid, top, saturate(line_ * (1.3 - off / max(thick, .001)))); float aa = saturate(line_ + glow) * gone; return front * half4(cc * aa, aa * .85);
    }

    float holy = step(1.5, look) * step(look, 2.5), big = step(1.5, size), open = 1 - pow(1 - saturate(t * 3.6), 3), gone_ = smoothstep(.30, 1, t), turn = frac(own * 7.3) < .5 ? -1 : 1;
    // The air drags at it: the fire waves, more at its ends, and always outwards.
    float r = length(p); float2 way = p / max(r, .001), flow = p * 2.6 - way * t * 1.5 + own; float2 wave = float2(Noise(flow), Noise(flow + 17.3)) - .5; float2 q = p + wave * (.16 + .42 * r) * (1 - .7 * holy);
    float lick = Noise(q * 6.5 - way * t * 4 + own * 3) - .5, eat = Noise(q * 4 - way * t * 2 + own * 5), d = -1, heat = 0, s;
    float count = holy > .5 ? 3 : big > .5 ? 4 : 3;
    for (float i = 0; i < count; i += 1)
    {
        float a = Hash(float2(i + 1.3 + front * 9, floor(own * 13) + 2)), b = Hash(float2(floor(own * 11) + 5, i + 7.7 + front * 9));          // uneven: every tongue has its own angle, length, thickness and moment
        float at = ((i + .5) / count * 2 - 1) * lerp(1.25, 1.45, holy) * turn + (a - .5) * 1.1 + (.5 - front) * .5, forward = .5 + .5 * cos(at), late = saturate(t * 1.2 - b * .14);
        float far = (.24 + .50 * forward * forward + lerp(.42 * b * b, .34 * b, holy)) * lerp(.30, 1, 1 - pow(1 - saturate(late * 3.4), 3)) * (1 + .25 * t), fat = lerp(.26 + .16 * a, .30 + .10 * a, holy) * (1 - .30 * t);
        float curl = turn * lerp(.55 + .80 * b, .60, holy) * (.35 + 1.25 * t), loose = gone_ * (.45 + .4 * a);
        float e = Tongue(q, at, min(far, 1.2), fat, curl, loose, holy, s); d = Melt(e, d, lerp(.13, .04, holy)); heat = max(heat, saturate(e * 8) * (1.10 - s));
    }
    float core = (.17 + .05 * big) * open * (1 - smoothstep(.10, .55, t)) - length((q - float2(.08, 0)) * float2(.8, 1.1)); d = lerp(d, Melt(core, d, .14), front); heat = max(heat, saturate(core * 6 + .2) * 1.15 * front);
    d += lick * lerp(.10, .015, holy) * (.5 + r) - gone_ * lerp(.26 * saturate(eat * 1.5 - .15), .06, holy);          // it burns away in patches, so that torn pieces fly on

    // Fire: soft thin dark edge, dark red at the ends, light only near the place of contact.
    float fade = 1 - smoothstep(.74, 1, t), full = smoothstep(-w - .008, w + .008, d) * fade, warm = saturate(heat * (1.10 - .55 * t) + lick * .55 - .30 * saturate(r - .25) * (1 - holy));
    half3 c1 = lerp(low, mid, smoothstep(.06, .50, warm)); c1 = lerp(c1, top, smoothstep(.50, .98, warm)); c1 = lerp(lerp(ink, c1, .30), c1, smoothstep(.004, .030 + w, d)); half4 o = half4(c1 * full, full);

    // Behind it a small swirl of smoke that comes late and is thin; a holy blow has none.
    if (front < .5 && holy < .5)
    {
        float2 z = p - float2(.18 + .30 * t, .10 * t); float zr = length(z), spin = atan2(z.y, z.x) * turn + zr * 7 - t * 3 + own; float puff = (.20 + .30 * open + .12 * t) * (.80 + .20 * sin(spin * 2)) + (Noise(z * 6 + own) - .5) * .20 - zr;
        float haze = smoothstep(0, .16, puff) * smoothstep(.10, .35, t) * (1 - smoothstep(.45, 1, t)) * .55 * (1 - full); half3 grey = look < .5 ? half3(.20, .13, .12) : look < 1.5 ? half3(.13, .19, .27) : half3(.17, .11, .22); o += half4(grey * haze, haze);
    }
    // Sparks that fly on.
    if (front > .5)
    {
        for (float j = 0; j < 4; j += 1)
        {
            float a = Hash(float2(j + 3.1, floor(own * 17) + 1)), b = Hash(float2(floor(own * 19) + 4, j + 9.2)), at = (a - .5) * 3.4, go = (.25 + .75 * b) * (1 - pow(saturate(1 - t), 2.2)); float2 f = float2(cos(at), sin(at)), g = p - f * go - float2(0, .06 * t);
            float along = dot(g, f), over = dot(g, float2(-f.y, f.x)), dot_ = 1 - length(float2(along * .55, over)) / (.030 * (1 - .6 * t)), cover = saturate(dot_ * .030 / w * .5) * step(.08, t) * fade; half3 sc = lerp(mid, top, .6); o = half4(o.rgb * (1 - cover) + sc * cover, o.a * (1 - cover) + cover);
        }
    }
    return o;
}
#endif
