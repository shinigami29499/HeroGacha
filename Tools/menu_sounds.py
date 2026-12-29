"""The sounds of the menus, of the game's start and of the pace of a fight, calculated (the bricks of Tools/synth.py) with a recorded harp, chime and strings of Tools/music.py (CC0) under the tunes.

  menu_sounds.py [<sound>...]        makes Assets/Sounds/Resources/Sounds/<sound>-<n>.wav; without names, all of them

Taps are a fingertip on wood or paper. What rewards, opens or wins goes up, what closes or fails goes down. Everything that rewards sings one short tune, the first four notes of the home theme (A D E F sharp); the lost fight turns it round. Longest lengths as in Design/sound.md.
Python: see Tools/hear.py."""
import sys, uuid, wave, zlib
import numpy as np
from scipy.signal import resample_poly
sys.dont_write_bytecode = True
from synth import RATE, band, contact, crumble, flutter, ring, soft, sweep, thump, unit
from sounds import OUT, loud, phone, smaller
from hear import true_peak

LOUD = -17.0          # as in Tools/sounds.py: the loudest tenth of a second as a phone plays it, dB below full
A, D, E, FIS = 69, 74, 76, 78          # the tune


def hz(note): return 440 * 2 ** ((note - 69) / 12)


def lay(*parts):
    """Layers on top of each other: (what, dB, seconds later)."""
    out = np.zeros(max(int(at * RATE) + len(x) for x, _, at in parts))
    for x, db, at in parts: a = int(at * RATE); out[a:a + len(x)] += x * 10 ** (db / 20)
    return out


def played(kind, note, sec, strength=.45):
    """A tone of a recorded instrument (VSCO 2 CE and VCSL, CC0)."""
    import music
    y = music.tone(kind, note, max(.1, sec - music.SET[kind][3]), strength, 0).mean(1)[:int(sec * music.RATE)]
    return unit(soft(resample_poly(y, RATE, music.RATE), 1))


def sing(r, note, ms):
    """One note of the tune: a calculated bar struck softly, with a recorded harp string in it."""
    return lay((ring(r, "soft", hz(note), ms, 4), -3, 0), (ring(r, "bell", hz(note), ms * .55, 4), -11, 0), (played("harp", note, ms / 1000), -3, 0), (contact(r, 1200, 3000, 3), -20, 0))


def tune(r, notes, apart, ms, last=None):
    """Notes one after another; last: how long the last one rings."""
    return unit(lay(*((sing(r, n, last if last and i == len(notes) - 1 else ms), 0, i * apart) for i, n in enumerate(notes))))


def room(r, x, tail=.18, part=.25):
    """A little air around it, so that a tune does not end at a wall. Taps get none."""
    size = int(4 * tail * RATE); air = r.standard_normal(size) * np.exp(-np.arange(size) / (tail * RATE)); air[:int(.012 * RATE)] = 0; air /= np.sqrt((air * air).sum())
    n = len(x) + size; return np.pad(x, (0, size)) + part * np.fft.irfft(np.fft.rfft(x, n) * np.fft.rfft(air, n), n)


def knock(r, height, ms, snap=(1100, 3200)):
    """A fingertip or a wooden piece on wood: the touch, the wood, a little weight."""
    return unit(lay((contact(r, *snap, 4), -4, 0), (ring(r, "wood", height, ms), -2, 0), (thump(height * .55, height * .35, ms * .8), -11, 0)))


def paper(r, start, end, sec):
    """A leaf turned: air that moves and many small grains, no tone."""
    return unit(lay((sweep(r, start, end, sec, .65), -2, 0), (crumble(r, sec * .8, 1400, 3800, int(sec * 110)), -8, sec * .1)))


def bell_far(r, note, ms):
    return unit(lay((ring(r, "bell", hz(note), ms, 25), -4, 0), (played("chime", note, ms / 1000, .3), -2, 0)))


def press(r, p, i): return knock(r, 690 * p * (1, .91, 1.08)[i], 70, (1300, 3400))


def tap(r, p, i): return unit(lay((contact(r, 1500, 3600, 3), -5, 0), (ring(r, "wood", 860 * p * (1, 1.09, .93)[i], 42), -2, 0)))


def tick(r, p, i): return unit(lay((contact(r, 1800, 3800, 2), -9 - i % 2 * 2, 0), (ring(r, "soft", hz(D + 12), 34 + 3 * i, 1.5), -3, 0), (ring(r, "wood", hz(D), 22, 1), -10, 0)))          # a D, so that the steps of its climb agree with the music


def page_open(r, p, i): return paper(r, 1100 * p, 3300 * p, (.22, .2)[i])


def page_back(r, p, i): return paper(r, 2400, 850, .24)


def hero_lift(r, p, i): return unit(lay((sweep(r, 500 * p, 2200 * p, .16, .7), -7, 0), (played("harp", (A, E)[i] + 0, .28), -2, .012), (contact(r, 1200, 3000, 3), -12, 0)))


def hero_set(r, p, i): return unit(lay((knock(r, 540 * p * (1, .92)[i], 100), 0, 0), (played("harp", D, .28, .35), -8, .02)))


def no_place(r, p, i): return unit(lay((knock(r, 620, 60, (900, 2200)), 0, 0), (knock(r, 465, 90, (700, 1700)), -1, .085)))          # two dull knocks, the second lower: no


def reward(r, p, i): return unit(lay((knock(r, 700 * p, 40), -9, 0), (knock(r, 940 * p, 35), -13, .05 + .015 * i), (room(r, tune(r, (D, E, FIS), .075, 420, 800)), 0, .1)))


def level_up(r, p, i): return room(r, unit(lay((sweep(r, 500, 2800, .5, .7), -13, 0), (tune(r, (A, D, E, FIS), .085, 450, 750), 0, .08), (sing(r, A + 12, 900), -3, .44), (thump(150, 92, 260), -13, .44))))


def joined(r, p, i):
    return room(r, unit(lay((sweep(r, 350, 3000, .65, .7, "rise"), -9, 0), (tune(r, (A, D, E, FIS), .13, 800, 1300), 0, .55), (sing(r, A + 12, 1000), -4, 1.07), (sing(r, D + 12, 1100), -5, 1.2),
                             (played("violins", D, 1.5, .35), -13, .9), (thump(140, 70, 400), -11, .55))), .25, .3)


def draw_wait(r, p, i):
    a, b = ((E, A + 2), (FIS, A))[i]; return room(r, unit(lay((bell_far(r, a, 1800), 0, .05), (bell_far(r, b, 1800), -3, 1.3), (sweep(r, 500, 1300, 3.0, .8), -15, .3))), .3, .45)


def draw_gather(r, p, i):
    parts = [(sing(r, n, 700)[::-1], -3 + k, .08 * k) for k, n in enumerate((A, D, E, FIS, A + 12))]          # each note backwards: it swells to its end
    return unit(lay(*[(x, db, max(0, 1.2 - len(x) / RATE - (4 - k) * .09)) for k, (x, db, _) in enumerate(parts)], (sweep(r, 300, 3800, 1.2, .6, "rise"), -7, 0), (played("violins", A, 1.2, .3)[::-1], -13, 0)))


def draw_common(r, p, i): return room(r, unit(lay((knock(r, 600 * p, 50), -10, 0), (tune(r, ((A, D), (D, FIS))[i], .11, 550, 900), 0, .02))))


def draw_rare(r, p, i): return room(r, unit(lay((tune(r, (A, D, E, FIS), .14, 600, 1300), 0, 0), (played("violins", FIS - 12, 1.7, .35), -10, .1), (played("violas", D - 12, 1.7, .35), -12, .1))), .22, .3)


def draw_great(r, p, i):
    return room(r, unit(lay((thump(120, 46, 900), -6, 0), (sweep(r, 300, 3200, 1.0, .7, "rise"), -12, 0), (tune(r, (A, D, E, FIS), .2, 900, 1400), 0, .1), (sing(r, A + 12, 1400), -3, .96), (sing(r, D + 12, 1700), -3, 1.2),
                             (played("cellos", D - 24, 2.8, .45), -10, 0), (played("violins", A, 2.4, .4), -10, .7), (played("violins", FIS, 2.4, .4), -11, .7), (played("tree", 60, 1.6), -17, 1.2))), .3, .3)


def draw_card(r, p, i): return unit(lay((paper(r, 1500 * p, 3400 * p, .12), -4, 0), (contact(r, 1400, 3400, 3), -9, .005), (played("harp", (D, E, FIS, A + 12, D + 9)[i], .34, .35), -5, .03)))


def victory(r, p, i):
    """The tune climbs and settles on a warm chord; a deep breath out, no fanfare."""
    return room(r, unit(lay((tune(r, (A, D, E), .2, 700), 0, 0), *((sing(r, n, 2200), db, .62) for n, db in ((FIS, 0), (A, -5), (D - 12, -5))), (played("violins", FIS, 2.3, .35), -8, .62), (played("violas", A - 12, 2.3, .35), -11, .62),
                             (played("cellos", D - 24, 2.3, .4), -15, .62), (sweep(r, 2200, 600, 1.4, .8), -19, .8))), .3, .3)


def defeat(r, p, i):
    """The same tune turned round: lower, slower, it ends on B."""
    return room(r, unit(lay((tune(r, (FIS, E, D), .45, 900), 0, 0), (sing(r, D - 3, 2000), 0, 1.4), (played("violas", D, 2.0, .3), -10, 1.4), (played("cellos", D - 15, 2.0, .3), -13, 1.4), (thump(130, 70, 500), -17, 1.4))), .3, .3)


def opening(r, p, i):
    """The title appears: air opens upwards and the tune is heard for the first time, unhurried."""
    return room(r, unit(lay((sweep(r, 250, 2600, 1.4, .8, "swell"), -12, 0), (tune(r, (A, D, E, FIS), .27, 900, 1800), 0, .35), (played("violins", A, 2.6, .25), -14, .2), (played("cellos", D - 24, 2.6, .35), -13, .9))), .3, .35)


def embark(r, p, i):
    """A battle is entered: a drum, a clap of wood, two notes upwards."""
    return room(r, unit(lay((thump(190, 80, 300), -7, 0), (contact(r, 600, 2200, 30), -3, 0), (knock(r, 560, 90), -1, 0), (sweep(r, 400, 2400, .38, .6, "rise"), -12, 0), (sing(r, A, 300), -2, .14), (sing(r, D, 800), 0, .32), (thump(190, 90, 250), -10, .32), (knock(r, 750, 70), -7, .32), (played("horn", A - 12, .8, .45), -11, .32))), .15, .2)


def new_round(r, p, i):
    """A new round: two knocks of wood with a note in each, upwards."""
    return unit(lay((knock(r, 440 * p, 70), -5, 0), (sing(r, (D, E)[i], 260), -1, 0), (knock(r, 660 * p, 70), -5, .14), (sing(r, (A + 12, D + 9)[i], 520), 0, .14)))


def boss(r, p, i):
    """A giant comes: low, falling, with a shake of 60 a second that sounds uneasy; stone on top, so that a phone hears it too."""
    low = lay((played("cellos", D - 27, 1.6, .7), 0, 0), (played("cellos", D - 33, 1.4, .8), 0, .55), (played("horn", D - 27, 1.4, .6), -5, .55))
    return room(r, unit(lay((thump(150, 55, 700), -7, 0), (flutter(band(r, int(1.7 * RATE), 380, 1300) * np.sin(np.linspace(0, np.pi, int(1.7 * RATE))) ** .7, 60, .8), -3, 0), (flutter(unit(low), 60, .45), -2, 0),
                             (ring(r, "stone", 466, 500), -3, 0), (ring(r, "stone", 330, 700), -2, .55), (thump(130, 45, 700), -9, .55), (crumble(r, .8, 400, 1500, 16), -14, .6))), .2, .2)


def danger(r, p, i):
    """A hero is nearly down: a heart that beats twice and two notes a half step down; quiet, not a siren."""
    beat = lambda db, at: ((thump(230, 100, 120), db - 4, at), (ring(r, "wood", 430, 110, 3), db - 2, at), (contact(r, 500, 1200, 22), db - 6, at))
    return unit(lay(*beat(0, 0), *beat(-3, .17), (sing(r, D - 1, 330), -5, .3), (sing(r, D - 3, 520), -5, .47)))


def last_foe(r, p, i):
    """One enemy left: a small clear sign, high and light."""
    return room(r, unit(lay((ring(r, "glass", hz(D + 12), 420, 3), -7, 0), (sing(r, D + 12, 340), -2, 0), (sing(r, A + 12, 520), 0, .11), (sweep(r, 2000, 4200, .2, .5), -16, 0))), .12, .2)


def round_won(r, p, i): return room(r, unit(lay((tune(r, (E, FIS), .1, 400, 800), 0, 0), (played("harp", D - 12, .9, .35), -7, .1), (sweep(r, 1800, 700, .5, .7), -17, .15))))


# sound: how many recordings, seconds at most, what makes one
SOUNDS = {
    "Press": (3, .1, press), "Tap": (3, .07, tap), "Tick": (4, .04, tick), "PageOpen": (2, .28, page_open), "PageBack": (1, .28, page_back),
    "HeroLift": (2, .3, hero_lift), "HeroSet": (2, .3, hero_set), "NoPlace": (1, .22, no_place), "Reward": (2, 1.2, reward), "LevelUp": (1, 1.6, level_up), "Joined": (1, 2.6, joined),
    "DrawWait": (2, 4.0, draw_wait), "DrawGather": (1, 1.2, draw_gather), "DrawCommon": (2, 1.4, draw_common), "DrawRare": (1, 2.2, draw_rare), "DrawGreat": (1, 3.6, draw_great), "DrawCard": (5, .4, draw_card),
    "Victory": (1, 3.5, victory), "Defeat": (1, 3.5, defeat),
    "Opening": (1, 3.2, opening), "Embark": (1, 1.4, embark), "Wave": (2, .8, new_round), "Boss": (1, 2.2, boss), "Danger": (1, .9, danger), "LastFoe": (1, .8, last_foe), "RoundWon": (1, 1.2, round_won),
}
MADE = set(SOUNDS)
RISES = {"DrawGather": -16}          # grows until its end: dB at the beginning


def finish(x, name, most):
    """The same for all: no rumble and little above 6000 Hz, a soft start and end, one loudness, true peak at or below -1 dB."""
    x = x[:int(most * RATE)]; n = len(x) + RATE // 4; f = np.fft.rfftfreq(n, 1 / RATE)
    x = np.fft.irfft(np.fft.rfft(x, n) * np.clip((f - 40) / 50, 0, 1) / np.sqrt(1 + (f / 6500) ** 8), n)[:len(x)]
    used = np.nonzero(np.abs(x) > np.abs(x).max() * .003)[0]; x = x[:used[-1] + 1]; x = x / np.abs(x).max()
    if name in RISES: x = x * 10 ** (np.linspace(RISES[name], 0, len(x)) / 20)
    go = min(int(.002 * RATE), len(x) // 8); end = int(.03 * RATE) if name in RISES else max(32, min(int(.35 * len(x)), int(.4 * RATE)))
    x[:go] *= np.linspace(0, 1, go); x[-end:] *= np.cos(np.linspace(0, np.pi / 2, end)) ** 2
    for _ in range(8): x = smaller(x * 10 ** (min(6, LOUD - loud(phone(x))) / 20))
    x[0] = x[-1] = 0; top = true_peak(x[:, None])
    return x * 10 ** (min(0, -1.05 - top) / 20)


def meta(path):
    """Unity's file beside a new recording: like the one of its neighbours, with a number of its own."""
    to = path.with_name(path.name + ".meta")
    if to.exists(): return
    lines = (OUT / "Press-1.wav.meta").read_text().splitlines()
    to.write_text("\n".join(f"guid: {uuid.uuid4().hex}" if l.startswith("guid:") else l for l in lines) + "\n", newline="\n")


def make(name):
    many, most, how = SOUNDS[name]
    for i in range(many):
        r = np.random.default_rng(zlib.crc32(f"menu-{name}-{i}".encode())); x = finish(how(r, r.uniform(.97, 1.03), i), name, most); path = OUT / f"{name}-{i + 1}.wav"
        with wave.open(str(path), "wb") as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(RATE); w.writeframes(np.round(x * 32767).astype("<i2").tobytes())
        meta(path); print(f"{path.stem:14} {len(x) / RATE:.2f} s, loudest tenth on a phone {loud(phone(x)):.1f} dB, true peak {true_peak(x[:, None]):.1f} dB")


if __name__ == "__main__":
    for name in sys.argv[1:] or SOUNDS: make(name)
