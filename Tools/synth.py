"""Sounds of our own, calculated: the building bricks (contact, thump, ring, sweep, string, fire, crumble) and what each sound of the fight gets
from them on top of its recordings (VOICE). A hit is contact, body, low thump and tail, each in its own band (Design/sound/PICKED.md);
what rings and how long tells the material. Used by Tools/sounds.py; the menu and pace sounds use the same bricks."""
import zlib
import numpy as np

RATE = 32000


def time(sec): return np.arange(max(1, int(sec * RATE))) / RATE


def unit(x): return x / max(np.abs(x).max(), 1e-9)


def soft(x, ms=1.0):
    """Comes up in a moment and ends in silence: no click at either end."""
    a = min(len(x), int(ms / 1000 * RATE) + 1); x[:a] *= np.sin(np.linspace(0, np.pi / 2, a)) ** 2
    z = min(len(x), max(32, len(x) // 6)); x[-z:] *= np.cos(np.linspace(0, np.pi / 2, z)) ** 2
    return x


def fall(t, ms):
    """Dies away: 60 dB down after ms thousandths of a second."""
    return np.exp(-6.9 * t / (ms / 1000))


def band(rng, n, low, high):
    """Noise between two heights, with soft edges."""
    size = max(256, n); f = np.maximum(np.fft.rfftfreq(size, 1 / RATE), 1); keep = 1 / np.sqrt(1 + (low / f) ** 8) / np.sqrt(1 + (f / high) ** 8)
    return unit(np.fft.irfft(np.fft.rfft(rng.standard_normal(size)) * keep, size)[:n])


def contact(rng, low, high, ms):
    """The first instant: a few thousandths of a second of noise, where a blow snaps."""
    t = time(ms * 1.5 / 1000); return unit(soft(band(rng, len(t), low, high) * fall(t, ms), .3))


def body(rng, low, high, ms, attack=2.0):
    """What says what hit what: a short burst of noise in the middle heights."""
    t = time(ms / 1000); return unit(soft(band(rng, len(t), low, high) * fall(t, ms), attack))


def thump(high, low, ms):
    """The weight: a sine whose pitch falls quickly, a little pressed so that a phone hears its overtones."""
    t = time(ms / 1000); pitch = low + (high - low) * np.exp(-t / (ms / 1000 / 6)); x = np.sin(2 * np.pi * np.cumsum(pitch) / RATE) * fall(t, ms)
    return unit(soft(np.tanh(1.8 * x), 1.5))


# How things ring: (times the base height, loudness, part of the whole time)
MODES = {
    "steel": ((1, 1, 1), (2.76, .7, .8), (5.4, .45, .55), (8.93, .25, .35)),
    "glass": ((1, 1, 1), (2.32, .55, .6), (4.25, .35, .4), (6.63, .2, .25)),
    "wood":  ((1, 1, 1), (2.57, .4, .5), (4.2, .2, .3)),
    "stone": ((1, 1, 1), (1.47, .7, .7), (2.09, .5, .5), (2.83, .3, .35)),
    "bell":  ((1, 1, 1), (2.0, .5, .7), (3.01, .3, .45), (4.17, .2, .3), (5.43, .1, .2)),
    "soft":  ((1, 1, 1), (2, .25, .6), (3, .08, .4)),
}


def ring(rng, material, base, ms, attack=.6):
    """A thing that was struck goes on ringing. Two close tones for each mode, so that it lives a little."""
    t = time(ms / 1000); x = np.zeros(len(t))
    for ratio, loud, part in MODES[material]:
        f = base * ratio * rng.uniform(.99, 1.01)
        if f < RATE * .42:
            for off, g in ((1, 1), (1.004, .45)): x += loud * g * np.sin(2 * np.pi * f * off * t + rng.uniform(0, 6.28)) * fall(t, ms * part)
    return unit(soft(x, attack))


def sweep(rng, start, end, sec, wide=.5, shape="swell"):
    """Air that moves: noise whose height goes from start to end. shape: swell (up and down), rise (grows until the end), fall (loud at once)."""
    n = len(time(sec)); size, hop = 1024, 256; out = np.zeros(n + size * 2); win = np.hanning(size); at = np.log2(np.maximum(np.fft.rfftfreq(size, 1 / RATE), 1))
    for i in range(0, n + size // 2, hop):
        part = min(1, i / n); mid = np.log2(start) + (np.log2(end) - np.log2(start)) * part; spec = np.fft.rfft(rng.standard_normal(size) * win) * np.exp(-((at - mid) / wide) ** 2)
        out[i:i + size] += np.fft.irfft(spec, size) * win
    x = out[size // 2:size // 2 + n]; u = np.linspace(0, 1, n)
    x = x * {"swell": np.sin(np.pi * u) ** 2, "rise": u ** 2, "fall": (1 - u) ** 2}[shape]
    return unit(soft(x, 3))


def pluck(rng, hz, ms, dull=.5):
    """A string let go: a short noise that goes round and round and loses its brightness."""
    n = len(time(ms / 1000)); period = max(2, int(RATE / hz)); line = band(rng, period * 4, 100, 6000)[:period]; out = np.zeros(n); keep = 10 ** (-3 * period / (ms / 1000 * RATE))
    for i in range(n):
        k = i % period; out[i] = line[k]; line[k] = keep * ((1 - dull) * line[k] + dull * line[(k + 1) % period])
    return unit(soft(out, .5))


def chirp(start, end, ms):
    """A tone that slides fast: a drop of water, a bow drawn."""
    t = time(ms / 1000); pitch = start * (end / start) ** (t / t[-1]); return unit(soft(np.sin(2 * np.pi * np.cumsum(pitch) / RATE) * fall(t, ms * 1.6), 2))


def cork(rng, p=1.0):
    """A cork that leaves its bottle: a dull snap and a short hollow note."""
    a, b = contact(rng, 600, 2600, 5), chirp(260 * p, 620 * p, 60); out = np.zeros(max(len(a), len(b))); out[:len(a)] += a * .6; out[:len(b)] += b
    return unit(out)


def bubbles(rng, sec, low, high, many):
    """Drops and bubbles of a liquid: short tones that slide upwards, one after another."""
    n = len(time(sec)); out = np.zeros(n)
    for i in range(many):
        f = rng.uniform(low, high); g = chirp(f, f * rng.uniform(1.5, 2.3), rng.uniform(18, 55)); at = int(rng.uniform(0, .9) * n); g = g[:n - at]; out[at:at + len(g)] += g * rng.uniform(.35, 1)
    return unit(soft(out, 1))


def pour(rng, sec, low, high):
    """Liquid that runs out of a bottle: a band of noise whose loudness gurgles, its tone rising as the bottle empties."""
    n = len(time(sec)); x = sweep(rng, low, high, sec, .6, "swell"); steps = rng.uniform(.2, 1, int(sec * 18) + 3)
    return unit(soft(x * np.interp(np.linspace(0, len(steps) - 1, n), np.arange(len(steps)), steps), 8))


def rustle(rng, sec, many):
    """Leaves that move against each other: many tiny dry strokes."""
    n = len(time(sec)); out = np.zeros(n)
    for i in range(many):
        g = body(rng, 2200, rng.uniform(5000, 8000), rng.uniform(25, 80), 8); at = int(rng.beta(1.6, 1.8) * (n - 1)); g = g[:n - at]; out[at:at + len(g)] += g * rng.uniform(.25, 1)
    return unit(soft(out, 3))


def fire(rng, sec, low=250, high=3200, shape="fall"):
    """A rush of flame: soft noise whose loudness stumbles, never a hiss."""
    n = len(time(sec)); x = band(rng, n, low, high); steps = rng.uniform(.25, 1, int(sec * 28) + 3); x = x * np.interp(np.linspace(0, len(steps) - 1, n), np.arange(len(steps)), steps); u = np.linspace(0, 1, n)
    x = x * {"fall": (1 - u) ** 1.6, "rise": u ** 1.5, "swell": np.sin(np.pi * u) ** 1.5}[shape]
    return unit(soft(x, 8))


def crumble(rng, sec, low, high, many):
    """Small pieces that fall one after another, thinner towards the end."""
    n = len(time(sec)); out = np.zeros(n)
    for i in range(many):
        at = int(rng.beta(1.2, 2.6) * n); g = contact(rng, low * rng.uniform(.8, 1.3), high * rng.uniform(.8, 1.2), rng.uniform(6, 22)); g = g[:n - at]; out[at:at + len(g)] += g * rng.uniform(.3, 1) * (1 - at / n)
    return unit(soft(out, .5))


def flutter(x, hz=62, deep=.6):
    """A shake too fast to count: it sounds uneasy. Only for dark things."""
    t = np.arange(len(x)) / RATE; return unit(x * (1 - deep * (.5 + .5 * np.sin(2 * np.pi * hz * t))))


def notes(rng, material, heights, apart, ms):
    """Ringing notes one after another: upwards for what opens or heals, downwards for what closes."""
    parts = [(ring(rng, material, hz, ms, 3), int(i * apart * RATE)) for i, hz in enumerate(heights)]; out = np.zeros(max(at + len(x) for x, at in parts))
    for x, at in parts: out[at:at + len(x)] += x
    return unit(out)


# Each sound of the fight: how loud its recordings stay (dB against the calculated layers, None: they are left out), then the layers as (what, dB, seconds later).
# r: its own random numbers, p: its own small change of height (each recording of a sound differs a little).
VOICE = {
    # Lin: fist, cloth and fire. A heavy low thump, a dull body, a soft flame behind.
    "LinPunch": (-2, lambda r, p: [(contact(r, 1500, 3600, 7), -4, 0), (body(r, 250 * p, 850 * p, 85), -3, 0), (thump(165 * p, 58, 110), -1, 0), (fire(r, .2), -13, .02)]),
    "LinKick": (-2, lambda r, p: [(contact(r, 1200, 3200, 10), -4, 0), (body(r, 180 * p, 700 * p, 130), -2, 0), (thump(150 * p, 48, 170), 0, 0), (body(r, 900, 2600, 60, 6), -14, .015), (fire(r, .26), -13, .025)]),
    "LinCounter": (-3, lambda r, p: [(contact(r, 1500, 4000, 12), -5, 0), (thump(150 * p, 44, 300), -1, 0), (fire(r, .6, 220, 2800), -3, .01), (sweep(r, 500, 1800, .45, .8, "fall"), -9, 0)]),
    "LinLeap": (-6, lambda r, p: [(sweep(r, 220, 2600, 1.2, .6, "rise"), -3, 0), (fire(r, 1.2, 300, 3400, "rise"), -5, 0), (chirp(90, 340, 1100), -14, 0)]),
    "LinSlam": (-3, lambda r, p: [(contact(r, 1200, 4500, 16), -3, 0), (thump(130 * p, 36, 650), 0, 0), (body(r, 200, 900, 260), -5, 0), (fire(r, 1.1), -7, .03), (crumble(r, 1.0, 500, 2400, 22), -12, .08)]),
    "DomeRise": (-8, lambda r, p: [(sweep(r, 350 * p, 2400, .6, .55, "rise"), -5, 0), (fire(r, .6, 300, 3000, "swell"), -6, 0), (chirp(150 * p, 420 * p, 500), -13, 0)]),
    "DomeHit": (-5, lambda r, p: [(contact(r, 900, 2800, 8), -6, 0), (ring(r, "wood", 330 * p, 160), -5, 0), (thump(130 * p, 70, 90), -5, 0), (fire(r, .18), -10, .005)]),
    "DomeBurst": (-3, lambda r, p: [(contact(r, 1500, 6000, 14), -4, 0), (thump(125 * p, 38, 550), 0, 0), (fire(r, .9, 250, 3600), -3, 0), (sweep(r, 2600, 300, .7, .9, "fall"), -8, 0)]),
    # Tansy (the cues keep Celestia's name): her bottles, the brew and her plants. No bells and no chimes.
    "CelestiaShot": (None, lambda r, p: [(cork(r, p), -3, 0), (sweep(r, 700, 2200 * p, .24, .6), -8, .01), (bubbles(r, .2, 500 * p, 1100, 4), -11, .03)]),
    "CelestiaHit": (None, lambda r, p: [(contact(r, 2500, 6500, 5), -7, 0), (ring(r, "glass", 1850 * p, 90), -9, 0), (body(r, 400, 2200, 130, 4), -3, .006), (bubbles(r, .24, 350 * p, 900, 6), -6, .02), (thump(190 * p, 90, 70), -10, 0)]),
    "CelestiaHeal": (None, lambda r, p: [(cork(r, p * .8), -8, 0), (pour(r, 1.0, 420 * p, 1300 * p), -3, .07), (bubbles(r, .9, 260 * p, 800, 14), -7, .2), (rustle(r, .8, 10), -13, .35)]),
    "CelestiaSanctuary": (None, lambda r, p: [(rustle(r, 1.2, 46), -3, 0), (sweep(r, 300, 1800, .8, .9), -8, 0), (thump(110, 72, 300), -8, 0), (ring(r, "wood", 210 * p, 180), -10, 0), (bubbles(r, .9, 250, 700, 8), -12, .2)]),
    "CelestiaCall": (None, lambda r, p: [(cork(r, p), -6, 0), (bubbles(r, 1.45, 220, 1200, 40), -4, .05), (rustle(r, 1.4, 34), -8, .1), (sweep(r, 250, 1600, 1.3, .8, "rise"), -9, 0)]),
    "CelestiaReturn": (None, lambda r, p: [(cork(r, p), -5, 0), (pour(r, .7, 500, 1500), -4, .08), (rustle(r, 1.3, 40), -7, .7), (bubbles(r, 1.2, 300, 1100, 22), -9, .5), (notes(r, "wood", (294, 392, 440, 587), .16, 500), -8, .9), (thump(120, 60, 260), -9, .75)]),
    # Lielle: water and a thin blade.
    "LielleBlade": (-4, lambda r, p: [(contact(r, 4000, 9000, 5), -4, 0), (ring(r, "steel", 2300 * p, 130), -9, 0), (chirp(1100 * p, 2500 * p, 45), -9, .012), (thump(190, 110, 45), -10, 0)]),
    "LielleDash": (-4, lambda r, p: [(sweep(r, 900 * p, 5200 * p, .34, .45), -3, 0), (chirp(700 * p, 1800 * p, 110), -13, .05)]),
    "LiellePierce": (-4, lambda r, p: [(contact(r, 3500, 8500, 8), -3, 0), (ring(r, "steel", 1760 * p, 380), -8, 0), (thump(170, 80, 100), -6, 0), (chirp(900 * p, 2700 * p, 80), -7, .025)]),
    "LielleGone": (-5, lambda r, p: [(sweep(r, 4800, 500, .5, .5, "fall"), -3, 0), (chirp(2400, 600, 220), -10, 0), (ring(r, "glass", 2093, 350), -12, .02)]),
    "LielleFall": (-3, lambda r, p: [(sweep(r, 5000, 700, .25, .5, "fall"), -10, 0), (contact(r, 3000, 9000, 14), -3, 0), (thump(140 * p, 40, 500), 0, 0), (ring(r, "steel", 1480 * p, 800), -9, 0), (crumble(r, .8, 1800, 6000, 26), -11, .04)]),
    # What all fighters share.
    "Critical": (-4, lambda r, p: [(contact(r, 2600, 7000, 6), -2, 0), (ring(r, "glass", 1976 * p, 260), -6, 0), (chirp(1300 * p, 2900 * p, 40), -8, 0), (thump(180 * p, 60, 90), -5, 0)]),
    "Block": (-3, lambda r, p: [(contact(r, 1400, 5000, 7), -2, 0), (ring(r, "steel", 620 * p, 230), -4, 0), (ring(r, "wood", 240 * p, 90), -7, 0), (thump(150, 70, 80), -7, 0)]),
    "Evade": (-7, lambda r, p: [(sweep(r, 2800 * p, 600 * p, .26, .55), -3, 0), (sweep(r, 900, 2200, .2, .4), -10, .02)]),
    "HeroFalls": (-4, lambda r, p: [(thump(120, 40, 500), -1, 0), (body(r, 250, 1000, 180), -5, 0), (notes(r, "soft", (440, 370, 294), .17, 600), -9, .08), (crumble(r, .6, 500, 1800, 10), -13, .12)]),
    # The Unquiet: stone and cloth, hollow, dull, no sparkle.
    "FoeHit": (-3, lambda r, p: [(contact(r, 600, 1800, 9), -5, 0), (ring(r, "stone", 270 * p, 110), -3, 0), (body(r, 200, 900, 80), -6, 0), (thump(140 * p, 62, 90), -5, 0)]),
    "FoeShot": (-6, lambda r, p: [(sweep(r, 420 * p, 1100 * p, .3, .45), -4, 0), (flutter(chirp(240 * p, 130 * p, 260), 58), -8, 0)]),
    "FoeShotHit": (-4, lambda r, p: [(contact(r, 1200, 3200, 7), -5, 0), (ring(r, "stone", 420 * p, 130), -5, 0), (sweep(r, 1600, 300, .2, .6, "fall"), -9, 0)]),
    "GiantHit": (-3, lambda r, p: [(contact(r, 700, 2400, 14), -3, 0), (thump(100 * p, 34, 420), 0, 0), (ring(r, "stone", 160 * p, 300), -4, 0), (crumble(r, .5, 400, 1600, 14), -10, .04)]),
    "FoeFalls": (-4, lambda r, p: [(ring(r, "stone", 230 * p, 120), -7, 0), (crumble(r, .7, 350 * p, 1500 * p, 20), -3, .02), (thump(105 * p, 55, 160), -9, .06), (ring(r, "soft", 587 * p, 280, 30), -17, .3)]),
    "GiantFalls": (-3, lambda r, p: [(thump(95, 30, 900), 0, 0), (ring(r, "stone", 130, 500), -5, 0), (crumble(r, 1.8, 250, 1700, 60), -4, .06), (thump(80, 32, 500), -4, .55), (ring(r, "soft", 440, 800, 60), -16, 1.0)]),
    "CrushRise": (-5, lambda r, p: [(flutter(sweep(r, 120, 900, 2.5, .8, "rise"), 60, .7), -3, 0), (flutter(chirp(55, 190, 2400), 9, .5), -8, 0), (sweep(r, 700, 3200, 2.5, .35, "rise"), -14, 0)]),
    "CrushStopped": (-4, lambda r, p: [(contact(r, 2500, 8000, 12), -2, 0), (ring(r, "glass", 1175 * p, 600), -6, 0), (ring(r, "steel", 540 * p, 500), -7, 0), (crumble(r, .7, 2000, 6500, 30), -8, .02), (thump(160, 55, 200), -4, 0)]),
    "CrushLands": (-3, lambda r, p: [(contact(r, 900, 4500, 20), -3, 0), (thump(95 * p, 28, 900), 0, 0), (thump(190 * p, 70, 300), -5, 0), (flutter(body(r, 150, 900, 600, 3), 60, .5), -5, 0), (crumble(r, 1.2, 300, 2200, 40), -8, .06)]),
    # Evamor. Eva: steel. Mor: a bowstring and dark air.
    "EvaBlade": (-3, lambda r, p: [(contact(r, 3200, 8000, 5), -4, 0), (ring(r, "steel", 1150 * p, 200), -7, 0), (thump(170, 85, 60), -8, 0), (sweep(r, 3500, 1500, .09, .5, "fall"), -10, 0)]),
    "EvaDash": (-6, lambda r, p: [(sweep(r, 500 * p, 3400 * p, .3, .55), -3, 0), (flutter(sweep(r, 200, 500, .3, .5), 58), -10, 0)]),
    "EvaParry": (-4, lambda r, p: [(contact(r, 2500, 8000, 9), -2, 0), (ring(r, "steel", 880 * p, 600), -3, 0), (ring(r, "steel", 1320 * p, 400), -9, 0), (thump(150, 75, 70), -8, 0)]),
    "EvaWeak": (-3, lambda r, p: [(contact(r, 2800, 7500, 9), -3, 0), (ring(r, "glass", 1244 * p, 300), -7, 0), (thump(160 * p, 50, 220), -2, 0), (body(r, 300, 1200, 90), -7, 0)]),
    "EvaDoom": (-4, lambda r, p: [(sweep(r, 200, 1200, .34, .6, "rise"), -9, 0), (contact(r, 1800, 6000, 14), -3, .34), (thump(120, 34, 700), 0, .34), (ring(r, "steel", 330, 800), -6, .34), (flutter(body(r, 120, 700, 600), 60), -9, .34)]),
    "MorShot": (-6, lambda r, p: [(pluck(r, 196 * p, 230), -2, 0), (contact(r, 1100, 3600, 4), -9, 0), (sweep(r, 2400, 900, .16, .45, "fall"), -10, .015)]),
    "MorHit": (-4, lambda r, p: [(contact(r, 1100, 3600, 6), -4, 0), (ring(r, "wood", 300 * p, 100), -3, 0), (thump(150 * p, 68, 80), -6, 0)]),
    "MorMark": (-5, lambda r, p: [(pluck(r, 147 * p, 500), -4, 0), (ring(r, "glass", 622 * p, 600, 30), -9, .03), (flutter(sweep(r, 300, 900, .6, .5), 62), -10, 0)]),
    "MorAway": (-6, lambda r, p: [(sweep(r, 1800 * p, 350 * p, .36, .6), -3, 0), (flutter(chirp(320, 140, 300), 55), -12, 0)]),
    "MorVolley": (-4, lambda r, p: [(pluck(r, 196 * p, 250), -6, 0), (pluck(r, 233 * p, 250), -7, .025), (pluck(r, 165 * p, 250), -7, .05), (sweep(r, 800, 3000 * p, .4, .6), -6, .05), (crumble(r, .35, 1000, 3200, 12), -8, .34)]),
    "MorVeil": (-6, lambda r, p: [(flutter(sweep(r, 260, 1100, 1.6, .7), 60, .5), -3, 0), (ring(r, "bell", 311, 1400, 250), -13, .1)]),
    "MorDark": (-4, lambda r, p: [(pluck(r, 98, 600), -5, 0), (flutter(sweep(r, 900, 160, .7, .7, "fall"), 60, .7), -3, .35), (thump(110, 33, 700), -1, .75)]),
    # The wolf: a throat (the recordings lead) over weight.
    "WolfForm": (0, lambda r, p: [(thump(115, 36, 800), -4, 0), (flutter(sweep(r, 150, 700, 1.2, .8), 58), -9, 0)]),
    "WolfBite": (-2, lambda r, p: [(contact(r, 1600, 4800, 6), -4, 0), (contact(r, 1100, 3200, 9), -8, .03), (thump(160 * p, 62, 80), -5, 0), (ring(r, "wood", 380 * p, 60), -10, 0)]),
    "WolfMaul": (-2, lambda r, p: [(contact(r, 1100, 4000, 12), -4, 0), (thump(140 * p, 42, 300), -1, 0), (crumble(r, .4, 800, 2800, 12), -8, .02)]),
    "WolfSmoke": (-6, lambda r, p: [(flutter(sweep(r, 1400 * p, 300, .5, .8), 48, .4), -3, 0)]),
    "WolfRend": (-3, lambda r, p: [(sweep(r, 3800 * p, 1200, .11, .5, "fall"), -4, 0), (contact(r, 2200, 7000, 6), -6, .02), (thump(170 * p, 80, 55), -8, .02)]),
    "WolfHowl": (0, lambda r, p: [(flutter(sweep(r, 200, 500, 2.4, .6), 7, .4), -15, 0)]),
    # The angel: steel, wings and bells.
    "AngelLeap": (-5, lambda r, p: [(sweep(r, 300, 2600, 1.0, .8, "rise"), -5, 0), (notes(r, "bell", (587, 880), .25, 800), -11, .2)]),
    "AngelSlam": (-3, lambda r, p: [(contact(r, 1500, 6000, 16), -3, 0), (thump(150 * p, 55, 420), -5, 0), (body(r, 500, 2200, 220), -2, 0), (ring(r, "bell", 392 * p, 1200), -5, 0), (crumble(r, .9, 500, 2200, 20), -11, .06)]),
    "AngelSpear": (-4, lambda r, p: [(contact(r, 2800, 7500, 6), -3, 0), (ring(r, "steel", 960 * p, 170), -7, 0), (thump(175 * p, 78, 70), -6, 0), (ring(r, "bell", 1175 * p, 200), -14, 0)]),
    "AngelBash": (-3, lambda r, p: [(contact(r, 1400, 5000, 10), -3, 0), (ring(r, "steel", 390 * p, 420), -3, 0), (thump(165 * p, 75, 150), -6, 0), (body(r, 350, 1400, 90), -6, 0)]),
    "AngelCone": (-5, lambda r, p: [(sweep(r, 700 * p, 3000 * p, .4, .7), -3, 0), (ring(r, "bell", 784 * p, 400, 40), -12, .08)]),
    "AngelSwap": (-6, lambda r, p: [(notes(r, "bell", (659, 988, 1319), .09, 600), -6, 0), (sweep(r, 800, 3200, .6, .6), -10, 0)]),
    "AngelShot": (-8, lambda r, p: [(pluck(r, 392 * p, 160, .3), -5, 0), (ring(r, "glass", 1480 * p, 200, 3), -8, 0), (sweep(r, 1600, 3600, .18, .5), -11, 0)]),
    "AngelHit": (-4, lambda r, p: [(contact(r, 2600, 6500, 5), -6, 0), (ring(r, "bell", 1319 * p, 280), -6, 0), (thump(165 * p, 90, 55), -10, 0)]),
    "AngelBeam": (-6, lambda r, p: [(notes(r, "bell", (784 * p, 1175 * p), .02, 800), -7, 0), (sweep(r, 900, 3000, .8, .6), -4, 0), (thump(110, 60, 300), -10, 0)]),
    "AngelRain": (-6, lambda r, p: [(notes(r, "glass", (1568 * p, 1319 * p, 1760 * p, 1175 * p, 1480 * p, 1047 * p, 1661 * p), .13, 350), -6, 0), (crumble(r, 1.2, 1500, 4500, 24), -9, .05)]),
    "AngelHeaven": (-4, lambda r, p: [(notes(r, "bell", (294, 440, 587, 740, 880), .07, 2200), -6, 0), (sweep(r, 300, 3400, 1.4, .8, "rise"), -9, 0), (thump(100, 45, 900), -7, 0)]),
    # Severine: a thin blade. Isveig: iron on chains and ice. Solenne: glass tones out of the dark.
    "SevBlade": (-4, lambda r, p: [(contact(r, 3800, 9000, 4), -5, 0), (sweep(r, 4600 * p, 1800, .10, .45, "fall"), -5, 0), (ring(r, "steel", 1568 * p, 170), -11, 0), (thump(175, 95, 45), -10, 0)]),
    "SevParry": (-4, lambda r, p: [(contact(r, 3200, 9000, 6), -3, 0), (ring(r, "steel", 1480 * p, 650), -4, 0), (ring(r, "bell", 1976 * p, 500), -12, 0), (thump(180, 100, 50), -12, 0)]),
    "SevCut": (-3, lambda r, p: [(sweep(r, 5200, 1500, .14, .5, "fall"), -6, 0), (contact(r, 3000, 8500, 10), -3, 0), (thump(150 * p, 48, 280), -3, 0), (ring(r, "steel", 1175 * p, 450), -8, 0)]),
    "SevStance": (-6, lambda r, p: [(contact(r, 1800, 5000, 8), -6, 0), (ring(r, "bell", 294, 1300, 4), -3, 0), (ring(r, "steel", 587, 900, 8), -10, .02), (thump(120, 60, 220), -6, 0)]),
    "SevSheathe": (-7, lambda r, p: [(sweep(r, 500, 5200, .58, .4, "rise"), -4, 0), (ring(r, "steel", 2093, 600, 400), -12, 0), (chirp(220, 440, 550), -16, 0)]),
    "SevSever": (-4, lambda r, p: [(sweep(r, 7000, 900, .3, .55, "fall"), -4, 0), (contact(r, 3000, 10000, 14), -2, 0), (thump(120, 34, 800), -1, 0), (ring(r, "steel", 988, 1400), -7, 0), (ring(r, "bell", 1480, 1300, 3), -11, .03), (crumble(r, .9, 2000, 6500, 24), -13, .08)]),
    "IsvAxe": (-3, lambda r, p: [(contact(r, 1800, 6000, 8), -4, 0), (thump(165 * p, 60, 100), -2, 0), (ring(r, "steel", 660 * p, 120), -8, 0), (ring(r, "glass", 2489 * p, 110), -14, .01), (crumble(r, .12, 3000, 8000, 6), -14, .01)]),
    "IsvShards": (-4, lambda r, p: [(contact(r, 3500, 9000, 7), -4, 0), (ring(r, "glass", 1865 * p, 220), -8, 0), (crumble(r, .5, 2500, 8000, 22), -5, .01)]),
    "IsvHaul": (-4, lambda r, p: [(sweep(r, 400, 2200, .34, .6), -4, 0), (sweep(r, 500, 2600, .3, .5), -7, .05), (crumble(r, .4, 1800, 5000, 18), -8, 0)]),
    "IsvHauled": (-4, lambda r, p: [(sweep(r, 1600, 350, .45, .7), -6, 0), (crumble(r, .45, 900, 3600, 26), -5, 0), (ring(r, "steel", 370, 250), -10, 0)]),
    "IsvRing": (-6, lambda r, p: [(sweep(r, 250, 1800, .6, .8, "rise"), -3, 0), (crumble(r, .6, 2000, 5500, 16), -11, 0), (ring(r, "glass", 1244, 600, 250), -13, .1)]),
    "IsvTurn": (-4, lambda r, p: [(sweep(r, 500 * p, 2400 * p, .32, .55), -3, 0), (contact(r, 1500, 5000, 7), -10, .12), (ring(r, "glass", 1661 * p, 200, 20), -13, .1)]),
    "IsvCrash": (-3, lambda r, p: [(contact(r, 1400, 6000, 18), -3, 0), (thump(125, 34, 750), 0, 0), (body(r, 300, 1600, 220), -4, 0), (ring(r, "glass", 932, 900), -9, .02), (crumble(r, 1.4, 1800, 7500, 55), -5, .05)]),
    "NashStar": (-6, lambda r, p: [(contact(r, 1500, 4500, 5), -8, 0), (chirp(2200 * p, 700 * p, 90), -8, 0), (ring(r, "glass", 1047 * p, 320), -6, .01), (thump(130 * p, 60, 110), -3, 0)]),
    "NashCall": (None, lambda r, p: [(sweep(r, 3600 * p, 1100, .45, .35, "rise"), -4, 0), (chirp(1760 * p, 880 * p, 430), -12, 0)]),
    "NashDark": (-6, lambda r, p: [(ring(r, "bell", 147, 850, 60), -4, 0), (flutter(sweep(r, 1600, 260, .55, .7, "fall"), 11, .5), -5, 0), (thump(95, 40, 300), -6, 0)]),
    "NashDraws": (-7, lambda r, p: [(flutter(sweep(r, 180, 900, 1.5, .8, "rise"), 9, .5), -3, 0), (flutter(chirp(60, 150, 1500), 6, .4), -8, 0), (sweep(r, 2400, 3600, 1.5, .3, "rise"), -16, 0)]),
    "NashBurst": (-5, lambda r, p: [(sweep(r, 3000, 200, .2, .8, "fall"), -7, 0), (thump(105, 30, 800), 0, 0), (body(r, 150, 900, 260, 4), -5, 0), (ring(r, "glass", 1397, 800), -10, .05), (crumble(r, .8, 2000, 6000, 18), -13, .1)]),
    "NashNight": (-8, lambda r, p: [(notes(r, "bell", (440, 349, 294, 220), .12, 1200), -5, 0), (sweep(r, 3200, 220, 1.2, .9, "fall"), -8, 0), (thump(75, 36, 900), -6, .1)]),
    "NashStarburst": (-5, lambda r, p: [(contact(r, 2500, 8500, 8), -3, 0), (ring(r, "glass", 1568 * p, 380), -6, 0), (thump(160 * p, 45, 220), -2, 0), (crumble(r, .3, 3000, 8000, 10), -10, .02)]),
    "NashDawn": (-8, lambda r, p: [(notes(r, "glass", (587, 880, 1175, 1760), .08, 1200), -5, 0), (sweep(r, 500, 3600, .8, .7), -10, 0), (thump(100, 55, 400), -8, 0)]),
    # Reinhart: a long sword and a round shield, broad and warm. Suyin: a light straight sword and her gourd.
    "RnhBlade": (None, lambda r, p: [(contact(r, 2200, 6500, 7), -4, 0), (sweep(r, 2600 * p, 900, .14, .55, "fall"), -6, 0), (ring(r, "steel", 880 * p, 190), -10, 0), (thump(140 * p, 55, 150), -3, 0)]),
    "RnhStand": (None, lambda r, p: [(contact(r, 1400, 4500, 12), -5, 0), (thump(125, 48, 320), 0, 0), (ring(r, "bell", 220, 900, 6), -5, .01), (ring(r, "wood", 165, 260), -8, 0), (crumble(r, .35, 500, 2200, 12), -13, .03)]),
    "RnhWall": (None, lambda r, p: [(sweep(r, 500, 2200, .09, .7, "rise"), -12, 0), (contact(r, 1200, 5000, 16), -3, .05), (thump(120, 36, 750), 0, .05), (ring(r, "bell", 196, 1400, 4), -4, .06), (ring(r, "steel", 392, 800), -10, .06), (notes(r, "bell", (294, 392, 587), .09, 700), -12, .16), (crumble(r, .7, 500, 2400, 20), -12, .08)]),
    "SuyBlade": (None, lambda r, p: [(sweep(r, 3000 * p, 6500, .09, .4, "swell"), -3, 0), (contact(r, 4500, 9500, 3), -7, .03), (ring(r, "steel", 2794 * p, 90), -13, .03), (thump(210, 130, 40), -11, .03)]),
    "SuyDraw": (None, lambda r, p: [(cork(r, p * .75), -4, 0), (bubbles(r, .2, 240, 600, 5), -6, .04), (sweep(r, 900, 4800, .28, .5), -3, .22), (ring(r, "steel", 2093, 320), -12, .3), (thump(170, 85, 120), -8, .3)]),
    "SuyCross": (None, lambda r, p: [x for k in range(3) for x in ((sweep(r, 5200, 1700, .12, .45, "fall"), -4, k * .22), (contact(r, 3500, 9000, 6), -5, k * .22 + .03), (ring(r, "steel", 1760 * (1 + .12 * k), 220), -11, k * .22 + .03))] + [(thump(150, 50, 420), -3, .47), (ring(r, "bell", 587, 700), -13, .48)]),
    "AngelFall": (-3, lambda r, p: [(sweep(r, 3800, 600, .12, .6, "fall"), -9, 0), (contact(r, 2500, 8000, 14), -3, 0), (thump(140 * p, 50, 500), -5, 0), (body(r, 300, 1700, 240), -4, 0), (ring(r, "bell", 440 * p, 1500), -6, 0), (crumble(r, 1.1, 700, 3200, 28), -9, .05)]),
}


def voice(sound, which, recorded, most):
    """The recordings of a sound with its calculated layers. which: the number of this recording; most: seconds the file may be long."""
    keep, layers = VOICE[sound]; r = np.random.default_rng(zlib.crc32(f"{sound}-{which}".encode())); parts = [(x, 10 ** (db / 20), int(at * RATE)) for x, db, at in layers(r, r.uniform(.94, 1.06))]
    n = int(most * RATE); out = np.zeros(n)
    if keep is not None and len(recorded):
        x = unit(recorded)[:n] * 10 ** (keep / 20); out[:len(x)] += x
    for x, g, at in parts:
        x = x[:n - at].copy()
        if at + len(x) == n: z = max(32, len(x) // 5); x[-z:] *= np.cos(np.linspace(0, np.pi / 2, z)) ** 2          # cut at the longest allowed: it ends softly all the same
        out[at:at + len(x)] += x * g
    used = np.nonzero(np.abs(out) > np.abs(out).max() * .002)[0]; return out[:used[-1] + 1]
