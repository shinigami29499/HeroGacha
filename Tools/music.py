"""Plays our own music on recorded instruments (VSCO 2 CE and VCSL, both CC0) and writes loops without a seam. The tunes stand in Design/sound/music/*.txt.

  music.py tune                                 checks which height and which octave every recording really has -> instruments/pitch.json (once)
  music.py play <piece> [<out folder>]          writes <piece>-<layer>.wav for each layer and <piece>.wav with all of them

A piece: lines "key: value", then "[part instrument layer loud pan room]" and its notes: "bar:beat  note+note  beats  strength"; "!" behind a note is an accent. Python: see Tools/hear.py."""
import json, re, sys, zlib
from concurrent.futures import ProcessPoolExecutor, ThreadPoolExecutor
from functools import lru_cache
from pathlib import Path
import numpy as np, soundfile as sf
from scipy import fft, signal
sys.dont_write_bytecode = True
from hear import lufs, phone, true_peak, weigh, windows

ROOT = Path(__file__).resolve().parent.parent
FROM = Path("D:/AnimeArt/HeroGacha/sound/instruments")
RATE = 44100
STEP = {"C": 0, "D": 2, "E": 4, "F": 5, "G": 7, "A": 9, "B": 11}
V, C = "vsco2/", "vcsl/"
# folder, which files, kind (hold: a long tone that is held as long as wanted; ring: struck or plucked, rings by itself; hit: no height), release in seconds
SET = {
    "piano":   (C + "Chordophones/Zithers/Grand Piano, Steinway B", r"NoSus_Close_([A-G]#?-?\d)_vl(\d)_rr(\d)", "ring", .5),
    "harp":    (C + "Chordophones/Composite Chordophones/Concert Harp", r"KSHarp_([A-G]#?\d)_(mp|mf|f)(\d)", "ring", 1.6),
    "tranh":   (C + "Chordophones/Zithers/Dan Tranh", r"^([A-G]#?\d)_(mf|f|ff)_(\d)", "ring", .9),
    "chime":   (C + "Idiophones/Struck Idiophones/Hand Chimes", r"sus_([A-G]#?\d)_(r)(\d+)", "ring", 2.0),
    "violin":  (V + "Strings/Solo Violin/Arco Vib", r"ArcoVib_([A-G]#?\d)_(p|f)()", "hold", .35),
    "violins": (V + "Strings/Violin Section/susVib", r"susVib_([A-G]#?\d)_v(\d)()", "hold", .5),
    "violas":  (V + "Strings/Viola Section/susvib", r"susvib_([A-G]#?\d)_v(\d)_(\d)", "hold", .55),
    "cellos":  (V + "Strings/Cello Section/susvib", r"susvib_([A-G]#?\d)_v(\d)_(\d)", "hold", .6),
    "bass":    (V + "Strings/Solo Contrabass/SusVib", r"SusVib_([A-G]#?\d)_v(\d)_rr(\d)", "hold", .5),
    "vshort":  (V + "Strings/Violin Section/Spic", r"Spic_([A-G]#?\d)_v(\d)_rr(\d)", "ring", .3),
    "ashort":  (V + "Strings/Viola Section/spic", r"spic_([A-G]#?\d)_v(\d)_rr(\d)", "ring", .3),
    "cshort":  (V + "Strings/Cello Section/spic", r"spic_([A-G]#?\d)_v(\d)_RR(\d)", "ring", .3),
    "bpluck":  (V + "Strings/Solo Contrabass/Pizz", r"Pizz_([A-G]#?\d)_v(\d)_rr(\d)", "ring", .4),
    "flute":   (V + "Woodwinds/Flute/susvib", r"susvib_([A-G]#?\d)_v(\d)_(\d)", "hold", .3),
    "horn":    (V + "Brass/F Horn/sus", r"sus_([A-G]#?\d)_v(\d)_(\d)", "hold", .35),
    "drum":    (V + "VSCO 1 Percussion/drums/bass", r"^bdrum_()(p|mp|mf|f|ff|fff)_(\d)", "hit", 0),
    "frame":   (C + "Membranophones/Struck Membranophones/Frame Drum", r"HDrumL_Hit()_v(\d)_rr(\d)", "hit", 0),
    "tap":     (C + "Membranophones/Struck Membranophones/Frame Drum", r"HDrumS_HitMuted()_v(\d)_rr(\d)", "hit", 0),
    "tom":     (C + "Membranophones/Struck Membranophones/Tom 1", r"TomH_HitS()_v(\d)_rr(\d)", "hit", 0),
    "shaker":  (C + "Idiophones/Struck Idiophones/Shaker, Small", r"Mid_ShakerHighFaster()_(Down|Up)_rr(\d)", "hit", 0),
    "swell":   (C + "Idiophones/Struck Idiophones/Suspended Cymbal 1", r"cresc()_(4)s()", "hit", 0),
    "splash":  (C + "Idiophones/Struck Idiophones/Suspended Cymbal 1", r"susCymb1_hit()_(mp|f|fff)(\d)", "hit", 0),
    "tree":    (C + "Idiophones/Struck Idiophones/Mark Trees", r"windchimes_slow()(Asc)(\d)", "hit", 0),
}
ORDER = {k: i for i, k in enumerate(["pp", "p", "mp", "mf", "f", "ff", "fff"])}


def height(name):
    m = re.fullmatch(r"([A-G])(#|b)?(-?\d)", name); return STEP[m[1]] + (1 if m[2] == "#" else -1 if m[2] == "b" else 0) + 12 * (int(m[3]) + 1)


@lru_cache(None)
def files(kind):
    folder, form, *_ = SET[kind]; out = []
    for f in sorted((FROM / folder).rglob("*.wav")):
        m = re.search(form, f.stem)
        if m: out.append((height(m[1]) if m[1] else 0, ORDER.get(m[2], 0) if not m[2].isdigit() else int(m[2]), m[3], f))
    if not out: sys.exit(f"no recordings for {kind}")
    return out


@lru_cache(400)
def read(path):
    x, rate = sf.read(str(path), always_2d=True, dtype="float32"); x = x[:, :2] if x.shape[1] > 1 else np.repeat(x, 2, 1)
    if rate != RATE: x = signal.resample_poly(x, RATE, rate, axis=0)
    e = np.abs(x).max(1); on = int(np.argmax(e > .02 * e.max())); return x[max(0, on - 60):].astype(np.float32)


def hz(x, near):
    """The height that is really there, close to the pitch class of the name: the comb of overtones that fits best, over four octaves."""
    y = x[int(.12 * RATE):int(.12 * RATE) + 65536].mean(1)
    if len(y) < 4096: y = x.mean(1)
    n = 262144; p = np.abs(fft.rfft(y * np.hanning(len(y)), n)); p = np.sqrt(p / max(p.max(), 1e-9)); best = (-1, 0)
    for octave in (-12, 0, 12, 24):
        for cent in range(-60, 61, 4):
            f = 440 * 2 ** ((near + octave + cent / 100 - 69) / 12); k = np.arange(1, 9) * f * n / RATE; k = k[k < len(p) - 2].astype(int)
            if f < 25 or not len(k): continue
            odd = ((np.arange(1, 9) - .5) * f * n / RATE); odd = odd[odd < len(p) - 2].astype(int); w = .8 ** np.arange(len(k)); score = (w * p[k]).sum() / w.sum() - .9 * p[odd].mean() + .25 * p[k[0]]
            if score > best[0]: best = (score, octave + cent / 100)
    return best[1]


def tune_one(kind):
    if SET[kind][2] == "hit": return kind, None
    rows = [(n, hz(read(f), n), f.name) for n, _, _, f in files(kind)]; octave = int(np.median([round(d / 12) * 12 for _, d, _ in rows]))
    return kind, dict(octave=octave, cents={name: round(d - octave, 2) if abs(d - octave) < .7 else 0 for _, d, name in rows}, odd=[name for _, d, name in rows if abs(d - octave) >= .7], low=min(n for n, *_ in rows) + octave, high=max(n for n, *_ in rows) + octave)


def tune():
    with ProcessPoolExecutor(8) as pool: all_ = {k: v for k, v in pool.map(tune_one, SET) if v}
    (FROM / "pitch.json").write_text(json.dumps(all_, indent=1))
    for k, v in all_.items(): c = list(v["cents"].values()); print(f"{k:8} octave {v['octave']:+d}, sounds from {v['low']} to {v['high']}, {len(c)} recordings, off by {min(c):+.2f} to {max(c):+.2f}, not clear: {len(v['odd'])}")


@lru_cache(1)
def pitches(): return json.loads((FROM / "pitch.json").read_text())


@lru_cache(600)
def shifted(path, ratio, most):
    """The recording at another height. Lengths that divide well: others take many times longer."""
    x = read(path)[:int(most * RATE * ratio)]
    if abs(ratio - 1) < 1e-4 or len(x) < 256: return x
    n = len(x)
    while fft.next_fast_len(n) != n: n -= 1
    return signal.resample(x[:n], fft.next_fast_len(max(64, round(n / ratio))), axis=0).astype(np.float32)


def tone(kind, note, seconds, strength, turn):
    """One note. strength 0..1 picks the recording and the loudness."""
    how, release = SET[kind][2:]; all_ = files(kind); move = pitches().get(kind) if how != "hit" else None
    near = min({n for n, *_ in all_}, key=lambda n: abs(n + move["octave"] - note)) if move else 0; mine = [a for a in all_ if a[0] == near]; steps = sorted({a[1] for a in mine}); level = steps[min(len(steps) - 1, int(strength * len(steps)))]; mine = [a for a in mine if a[1] == level]
    path = mine[turn % len(mine)][3]; ratio = 2 ** ((note - near - move["octave"] - move["cents"].get(path.name, 0)) / 12) if move else 1
    x = shifted(path, ratio, 12 if how == "hold" else np.ceil((seconds + release + .5) * 2) / 2 if move else 12)
    want = int((seconds + release) * RATE)
    if how == "hold":
        c = np.concatenate([[0], np.cumsum((x.astype(float) ** 2).mean(1))]); e = np.sqrt(np.maximum(c[4410:] - c[:-4410], 0) / 4410); good = np.nonzero(e > .35 * e.max())[0]; end = good[-1]
        x = x[:end]; lap = int(.35 * RATE)
        while len(x) < want and len(x) > 3 * lap:          # longer than the recording: its middle again, laid over softly
            again = x[int(len(x) * .35):]; f = np.sqrt(np.linspace(0, 1, lap))[:, None]; x = np.concatenate([x[:-lap], x[-lap:] * f[::-1] + again[:lap] * f, again[lap:]])
    x = x[:want].copy() if how != "hit" else x.copy(); x /= max(np.sqrt((x[:int(.4 * RATE)] ** 2).mean() * 2), 1e-6) * 4          # every recording equally loud first
    if how != "hit" and len(x) > int(release * RATE): r = int(release * RATE); hold = min(int(seconds * RATE), len(x) - r); x[hold:hold + r] *= (np.cos(np.linspace(0, np.pi / 2, r)) ** 2)[:, None]; x = x[:hold + r]
    if how == "hold": a = int((.09 + .16 * (1 - strength)) * RATE); x[:a] *= (np.sin(np.linspace(0, np.pi / 2, a)) ** 2)[:, None]
    tail = min(len(x), 400); x[-tail:] *= np.linspace(1, 0, tail)[:, None]; return x * (.12 + .88 * strength ** 1.5)


def room(seconds, bright, seed=3):
    """The echo of a stone court: a few early answers, then a tail that loses its brightness first."""
    n = int(seconds * 1.3 * RATE); r = np.random.default_rng(seed); t = np.arange(n) / RATE; out = np.zeros((n, 2))
    for low, high, part in ((120, 500, 1.0), (500, 2000, .9), (2000, 5000, .6 * bright), (5000, 11000, .33 * bright)):
        sos = signal.butter(2, [low, high], "band", fs=RATE, output="sos"); out += signal.sosfilt(sos, r.standard_normal((n, 2)), axis=0) * np.exp(-6.9 * t / (seconds * part))[:, None]
    out[:int(.022 * RATE)] = 0; out *= np.minimum(1, t / .06)[:, None]
    for ms, g in ((17, .5), (23, .42), (31, .36), (41, .3), (53, .22)): out[int(ms * RATE / 1000), ms % 2] += g * 12; out[int((ms + 5) * RATE / 1000), 1 - ms % 2] += g * 7
    return out / np.sqrt((out ** 2).sum() / 2)


def parse(piece):
    head, parts = {}, []
    for line in (ROOT / f"Design/sound/music/{piece}.txt").read_text(encoding="utf8").splitlines():
        line = line.split("//")[0].strip()
        if not line: continue
        if line[0] == "[": kind, layer, loud, pan, wet = line.strip("[]").split(); parts.append((kind, layer, float(loud), float(pan), float(wet), [])); continue
        if not parts: k, v = line.split(":"); head[k.strip()] = v.strip(); continue
        at, notes, beats, *more = line.split(); strength = float(more[0]) if more else .5; bars, beat = at.split(":") if ":" in at else (at, "1")
        for bar in bars.split(","):          # "3,7,11:1.5 A4 2 .4" plays the same in three bars; "D3>A3>D4 .5" plays them one after the other, half a beat each, "--" is a rest
            row = notes.split(">")
            for i, n in enumerate(row):
                if n.strip("-"): parts[-1][5].append((int(bar), float(beat) + i * float(beats), n.rstrip("!").split("+"), float(beats) * (1 if len(row) == 1 else 1.9 if parts[-1][0] in ("piano", "harp", "tranh") else .95), min(1, strength * (1.45 if n.endswith("!") else 1))))
    return head, parts


def measure(head):
    """Beats in a bar, seconds of a beat, samples of the loop. The length is moved by a few samples to one that is quick to work with, and the beat with it."""
    count = float(head.get("beats", 4)); long = fft.next_fast_len(int(round(int(head["bars"]) * count * 60 / float(head["tempo"]) * RATE))); return count, long / RATE / int(head["bars"]) / count, long


LOW = {"bass": 35, "bpluck": 35, "drum": 35, "cellos": 60, "cshort": 60, "piano": 45}


def part(job):
    piece, i = job; head, parts = parse(piece); kind, layer, loud, pan, wet, notes = parts[i]; count, beat, long = measure(head); extra = int(6 * RATE); out = np.zeros((long + extra, 2), np.float32); r = np.random.default_rng(zlib.crc32(f"{piece}{i}{kind}".encode())); loose = float(head.get("loose", .008)); turn = 0
    for bar, b, names, beats, strength in notes:
        for k, name in enumerate(names):
            t = ((bar - 1) * count + b - 1) * beat + (r.normal(0, loose) if loose else 0) + k * (.012 if kind in ("piano", "harp", "tranh") else 0); s = float(np.clip(strength * r.uniform(.93, 1.07), .02, 1)); x = tone(kind, height(name) if name != "x" else 60, beats * beat, s, turn); turn += 1; at = max(0, int(t * RATE)); x = x[:len(out) - at]; out[at:at + len(x)] += x
    loop = out[:long]; loop[:extra] += out[long:]; f = fft.rfftfreq(long, 1 / RATE); low = LOW.get(kind, 110); loop = fft.irfft(fft.rfft(loop, axis=0) * (1 / np.sqrt(1 + (low / np.maximum(f, .1)) ** 4)).astype(np.float32)[:, None], long, axis=0)          # what rings past the end lies over the beginning
    left, right = np.cos((pan + 1) * np.pi / 4), np.sin((pan + 1) * np.pi / 4); loop = ((.55 * loop + .45 * loop.mean(1, keepdims=True)) * np.array([left, right]) * 1.41 * 10 ** (loud / 20)).astype(np.float32)
    e = windows(weigh(phone(loop, RATE), RATE), RATE, .4, .2); l = 10 * np.log10(np.maximum(e, 1e-12)); return layer, loop, wet, kind, float(np.median(l[l > l.max() - 15]))


def ride(x, share):
    """Brings quiet and loud stretches nearer to each other, as slowly as a hand on the fader. share: 0 nothing, 1 all the same."""
    if not share: return np.ones(len(x), np.float32)
    n = RATE // 2; e = (weigh(x, RATE)[:len(x) // n * n] ** 2).sum(1).reshape(-1, n).mean(1); from scipy.ndimage import gaussian_filter1d
    l = 10 * np.log10(np.maximum(gaussian_filter1d(e, 5, mode="wrap"), 1e-9)); gain = gaussian_filter1d((l.max() - l) * share, 3, mode="wrap"); at = (np.arange(len(x)) / n) - .5
    return (10 ** (np.interp(at, np.arange(-1, len(gain) + 1), np.concatenate([gain[-1:], gain, gain[:1]])) / 20)).astype(np.float32)


def color(n, air, clear):
    """Less of the muddy middle, a little more clearness and air. clear: dB around 3,000 Hz; below nothing where blows need that height (the fight)."""
    f = np.maximum(fft.rfftfreq(n, 1 / RATE), 1); at = np.log2(f); bell = lambda c, w: np.exp(-((at - np.log2(c)) / w) ** 2)
    return (10 ** ((-3 * bell(300, .8) + clear * bell(3000, 1.2 if clear >= 0 else .9) + air / (1 + (6000 / f) ** 3)) / 20)).astype(np.float32)[:, None]


def calm(x, top=.8):
    """Turns the loudest moments down, a little ahead of them, and joins end and beginning."""
    n = int(.008 * RATE); need = np.minimum(1, top / np.maximum(np.abs(x).max(1), 1e-9)); wrap = np.concatenate([need[-RATE:], need, need[:RATE]]); from scipy.ndimage import minimum_filter1d, gaussian_filter1d
    return x * gaussian_filter1d(minimum_filter1d(wrap, 6 * n), n)[RATE:-RATE, None]


def play(piece, out):
    head, parts = parse(piece); out.mkdir(parents=True, exist_ok=True); dry, send, rows = {}, {}, []; long = measure(head)[2]
    with ProcessPoolExecutor(6) as pool:
        for layer, x, wet, kind, loud in pool.map(part, [(piece, i) for i in range(len(parts))]): dry[layer] = dry.get(layer, 0) + x; send[layer] = send.get(layer, 0) + wet * x; rows.append((layer, kind, loud))
    print("on a phone, dB against the loudest part: " + ", ".join(f"{l} {k} {v - max(r[2] for r in rows):+.0f}" for l, k, v in rows))
    echo = np.zeros((long, 2), np.float32); r = room(float(head["room"]), float(head.get("bright", 1))); echo[:len(r)] = r; echo = fft.rfft(echo, axis=0, workers=4); shape = color(long, float(head.get("air", 4)), float(head.get("clear", 2)))
    layers = {k: fft.irfft((fft.rfft(dry[k], axis=0, workers=4) + fft.rfft(send[k], axis=0, workers=4) * echo) * shape, long, axis=0, workers=4) for k in dry}; whole = sum(layers.values())
    hand = ride(whole, float(head.get("even", 0)))[:, None]; gain = 10 ** ((float(head.get("loud", -20)) - lufs(whole * hand, RATE)) / 20)
    for name, x in [*(layers.items() if len(layers) > 1 else ()), (None, whole)]:
        y = calm(x * hand * gain); path = out / (f"{piece}-{name}.wav" if name else f"{piece}.wav"); sf.write(str(path), y, RATE, subtype="PCM_16"); print(f"{path.name}: {len(y) / RATE:.2f} s, {lufs(y, RATE):.1f} LUFS, peak {true_peak(y):.1f} dB")


if __name__ == "__main__":
    what, *rest = sys.argv[1:] or [""]
    if what == "tune": tune()
    elif what == "play": play(rest[0], Path(rest[1]) if len(rest) > 1 else Path("D:/AnimeArt/HeroGacha/sound/music"))
    else: sys.exit(__doc__)
