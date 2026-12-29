"""Finds, measures and cuts the recordings of the game. The originals stay outside Git (their licence does not allow passing them on as sound files); only the short cuts go in.

  sounds.py find <folder> <word> <word>...     recordings whose path holds all the words; "a,b" means one of them
  sounds.py look <recording> [<from> <to>]     where its blows begin, how long and how bright they are (seconds, Hz)
  sounds.py cut <folder> [<sound>...]          makes Assets/Sounds/Resources/Sounds/<sound>-<n>.wav from Design/sounds.txt

A line of Design/sounds.txt:  LinPunch-1 | path below the folder | from (s) | later by (s) | dB | darker than (Hz) | speed
The last four may be missing; a speed below 1 makes it slower and deeper. Instead of a path, chime:<note> is a recorded bell with a harp string, play:<instrument>:<note> a tone of an instrument of Tools/music.py and back:<instrument>:<note> the same played backwards, so that it swells (note 69 is the A of 440 Hz). Lines with the same name are laid over each other. The longest length comes from Design/sound.md."""
import os, re, subprocess, sys, wave
from concurrent.futures import ProcessPoolExecutor
from pathlib import Path
import numpy as np

ROOT = Path(__file__).resolve().parent.parent
RATE = 32000
LOUD = -17.0          # the loudest tenth of a second of every file as a phone plays it, dB below full
BLOWS = {"LinPunch", "LinKick", "DomeHit", "FoeHit", "GiantHit", "Critical", "Block", "HeroFalls", "FoeShotHit", "CrushLands", "LinSlam", "DomeBurst", "CrushStopped", "Press", "LielleBlade", "LiellePierce", "LielleFall", "EvaBlade", "EvaParry", "EvaWeak", "MorHit", "WolfBite", "WolfMaul", "WolfRend", "AngelSlam", "AngelSpear", "AngelBash", "AngelHit", "AngelFall", "SteelHit", "SteelBlock"}          # these begin with the hit itself
OUT = ROOT / "Assets/Sounds/Resources/Sounds"
KINDS = {".wav", ".flac", ".ogg", ".mp3", ".aif", ".aiff"}


def read(path, start=0.0, length=None, dark=None, speed=1.0):
    cmd = ["ffmpeg", "-v", "error", "-ss", str(start)] + (["-t", str(length * speed)] if length else []) + ["-i", str(path), "-ac", "1"]
    way = [f"aresample=96000,asetrate={round(96000 * speed)}"] * (speed != 1) + [f"lowpass=f={dark}"] * bool(dark) + [f"aresample={RATE}"]; cmd += ["-af", ",".join(way)]
    done = subprocess.run(cmd + ["-f", "f32le", "-"], capture_output=True)
    if done.returncode: sys.exit(f"{path}: {done.stderr.decode(errors='replace')[:300]}")
    return np.frombuffer(done.stdout, "<f4").astype(float)


def loud(x, window=.1):
    """The loudest stretch of this length, dB."""
    n = min(len(x), int(window * RATE)); s = np.concatenate([[0], np.cumsum(x * x)])
    return 10 * np.log10(max((s[n:] - s[:-n]).max() / n, 1e-12)) if n else -120


def phone(x):
    """What the speaker of a phone leaves: hardly anything below 250 Hz."""
    return np.fft.irfft(np.fft.rfft(x) * np.clip((np.fft.rfftfreq(len(x), 1 / RATE) - 150) / 150, 0, 1), len(x))


# What each finished sound gets so that it is heard clearly: dB around 320 Hz (the mud), dB around 3500 Hz (the edge), dB above 7000 Hz (the air), dB below 130 Hz.
BLOW, AIR, WARM, SWEET, PLAIN, HUGE, STRING = (-5, 4, 3, -2), (-3, 2, 3, -2), (-6, 3, 4, 0), (-3, 2, 6, 0), (-3, 2, 2, 0), (-6, 9, 8, -5), (-10, 6, 4, -3)
SOFT = (-3, -8, -10, 0)          # a sound that is heard again and again and should never sting
ATTACK = {"CelestiaHeal": .12}          # seconds in which it comes up
ECHO = {"CelestiaHeal": .35}          # seconds in which the air around it fades to a third
TONE = {**{s: STRING for s in ("MorShot", "MorMark", "MorVolley")}, "CelestiaHeal": SOFT, **{s: BLOW for s in BLOWS | {"LinCounter", "LinLeap", "GiantFalls", "FoeFalls", "CrushRise", "SteelFalls"}}, **{s: AIR for s in ("Evade", "DomeRise", "LielleDash", "FoeShot", "EvaDash", "MorAway", "MorVeil", "WolfSmoke", "AngelCone", "SteelSign")},
        **{s: WARM for s in ("CelestiaCall", "CelestiaSanctuary", "LielleGone", "AngelHeaven", "AngelLeap", "WolfForm")}, **{s: SWEET for s in ("CelestiaReturn", "Victory", "Defeat", "Reward", "LevelUp", "Joined", "DrawWait", "DrawGather", "DrawCommon", "DrawRare", "DrawGreat", "DrawCard")}, **{s: HUGE for s in ("CrushLands", "LinSlam", "GiantFalls", "GiantHit", "FoeFalls")}}


def tone(x, how):
    mud, edge, air, deep = how; n = len(x) + RATE // 4; f = np.fft.rfftfreq(n, 1 / RATE); at = np.log2(np.maximum(f, 1))
    bell = lambda hz, wide: np.exp(-((at - np.log2(hz)) / wide) ** 2)
    db = mud * bell(320, .8) + edge * bell(3500, 1.1) + air / (1 + (7000 / np.maximum(f, 1)) ** 4) + deep / (1 + (f / 130) ** 4)
    return np.fft.irfft(np.fft.rfft(x, n) * 10 ** (db / 20) * np.clip((f - 35) / 35, 0, 1), n)[:len(x)]


def smaller(x, top=.85):
    """Turns the sound down just before and around a peak and lets it come back softly: nothing is bent or cut off."""
    need = np.minimum(1, top / np.maximum(np.abs(x), 1e-9)); n = 64
    low = np.array([need[max(0, i - n):i + n].min() for i in range(0, len(x), 16)]); g = 1.0; up = np.exp(-16 / (.03 * RATE))
    for i, v in enumerate(low): g = min(v, 1 - (1 - g) * up); low[i] = g
    return x * np.minimum(np.interp(np.arange(len(x)), np.arange(len(low)) * 16, low), need)


def chime(note, length):
    """A bell for healing, rewards and endings: a recorded hand chime with a recorded harp string (VCSL, CC0; see Tools/music.py), and a little room around it."""
    import music; from scipy.signal import resample_poly
    parts = []
    for kind, g in (("chime", 1.0), ("harp", .8)):
        y = music.tone(kind, note, length, .5, 0).mean(1)[:int(length * music.RATE)]; y = resample_poly(np.pad(y, (0, max(0, int(length * music.RATE) - len(y)))), RATE, music.RATE); parts.append(g * y / max(np.abs(y).max(), 1e-9))
    n = min(map(len, parts)); x = parts[0][:n] + parts[1][:n]
    size = int(.9 * RATE); room = np.random.default_rng(int(note)).standard_normal(size) * np.exp(-np.arange(size) / (.2 * RATE)); room[:int(.012 * RATE)] = 0; room /= np.sqrt((room * room).sum())
    k = n + size; return x + .3 * np.fft.irfft(np.fft.rfft(x, k) * np.fft.rfft(room, k), k)[:n]


def played(kind, note, length, back):
    """A tone of a recorded instrument, forwards or backwards. Backwards it ends at its strongest point."""
    import music; from scipy.signal import resample_poly
    x = music.tone(kind, note, max(.1, length - (0 if back else music.SET[kind][3])), .45, 0).mean(1)[:int(length * music.RATE)]; x = x[::-1] if back else x
    return resample_poly(x, RATE, music.RATE)


# The first instant of a blow, by what strikes: lowest and highest Hz of the noise, how fast it is gone (ms), tones that ring for a moment (Hz), dB against the blow.
SNAP = {"EvaBlade": (4500, 12500, 5, (3600, 5700), -3), "EvaParry": (3500, 12000, 10, (2700, 4400, 7100), -2), "EvaWeak": (3500, 11000, 9, (3100, 5200), -3), "MorShot": (1100, 4200, 4, (), -6), "MorMark": (1000, 3800, 5, (), -6), "MorVolley": (1100, 4500, 6, (), -5), "AngelShot": (3000, 8000, 3, (), -9), "AngelBeam": (4000, 11000, 6, (), -7), "MorHit": (1200, 3800, 6, (), -3), "WolfBite": (1500, 5200, 6, (), -2), "WolfMaul": (1000, 4000, 12, (), -2), "WolfRend": (2500, 8500, 7, (), -3),
        "AngelSlam": (1500, 7500, 16, (2350, 3500), -2), "AngelSpear": (3000, 10000, 6, (2900, 4700), -4), "AngelBash": (1500, 6000, 10, (1100, 1900), -2), "AngelHit": (3500, 9000, 6, (), -6), "AngelFall": (3500, 12000, 14, (3100, 4900), -2),
        "LinPunch": (1800, 5200, 7, (), -1), "LinKick": (1300, 4200, 10, (), -1), "LinCounter": (1500, 5000, 14, (), -3), "LinSlam": (1200, 5500, 16, (), -1), "DomeHit": (900, 3200, 9, (620,), -2), "DomeBurst": (1500, 6500, 14, (), -3),
        "LielleBlade": (5000, 12500, 6, (4300, 6900), -4), "LiellePierce": (4500, 12000, 8, (3900, 6400), -4), "LielleFall": (4000, 12000, 12, (3500, 5900), -5), "Critical": (2600, 9000, 6, (), 0), "Block": (900, 3000, 8, (), -1), "HeroFalls": (900, 2600, 12, (), -5),
        "FoeHit": (500, 1700, 9, (), -4), "FoeShotHit": (3000, 9000, 7, (), -4), "GiantHit": (700, 2600, 14, (), -1), "FoeFalls": (900, 2800, 10, (), -4), "CrushLands": (900, 5000, 18, (), 0), "CrushStopped": (2500, 10000, 12, (2900, 4700), -3), "Press": (1100, 3600, 4, (1450,), 1),
        "SteelHit": (3000, 9500, 6, (2600, 4300), -4), "SteelBlock": (1800, 7000, 9, (1500, 2700), -2), "SteelFalls": (1500, 6500, 10, (1900,), -4), "SteelSign": (4000, 11000, 6, (3300, 5200), -6),
        "Tap": (1400, 4200, 3, (), -4), "Tick": (1800, 5000, 2, (), -4), "HeroSet": (1000, 3200, 4, (), -3)}


def snap(sound, n, which):
    low, high, ms, tones, gain = SNAP[sound]; m = min(n, int(.12 * RATE)); t = np.arange(m) / RATE; r = np.random.default_rng(which * 7 + len(sound)); f = np.fft.rfftfreq(m, 1 / RATE)
    x = np.fft.irfft(np.fft.rfft(r.standard_normal(m)) * (f > low * r.uniform(.9, 1.1)) * (f < high), m); x = x / np.abs(x).max() * np.exp(-t / (ms / 1000)); x += sum(.3 * np.sin(2 * np.pi * h * r.uniform(.97, 1.03) * t) * np.exp(-t / (ms / 350)) for h in tones)
    x[:16] *= np.linspace(0, 1, 16); out = np.zeros(n); out[:m] = x / np.abs(x).max(); return out, 10 ** (gain / 20)


def strike(mix, sound, which):
    """The blow stands at the very beginning: what swells up before its strongest point is shortened, then the first instant is laid on top."""
    e = np.sqrt(np.convolve(mix * mix, np.ones(96) / 96, "same")); top = int(np.argmax(e[:int(.14 * RATE)])); mix = mix[max(0, top - int(.006 * RATE)):].copy(); go = min(len(mix), int(.004 * RATE)); mix[:go] *= np.linspace(0, 1, go) ** .5
    first, gain = snap(sound, len(mix), which); return mix + first * gain * np.abs(mix).max()


def lengths():
    rows = re.findall(r"^\| `(\w+)` \|.*\| ([\d.]+) \| -?\d+ \| (\d+) \|$", (ROOT / "Design/sound.md").read_text(encoding="utf8"), re.M)
    return {name: (float(sec), int(many)) for name, sec, many in rows}


def find(folder, words):
    for f in sorted(Path(folder).rglob("*")):
        if f.suffix.lower() in KINDS and all(any(p in str(f.relative_to(folder)).lower() for p in w.lower().split(",")) for w in words):
            sec = subprocess.run(["ffprobe", "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0", str(f)], capture_output=True, text=True).stdout.strip()
            print(f"{float(sec or 0):7.1f} s  {f.relative_to(folder).as_posix()}")


def look(path, a=0.0, b=None):
    x = read(path, a, None if b is None else b - a); hop = int(.01 * RATE); e = np.array([np.sqrt(np.mean(x[i:i + hop] ** 2) + 1e-12) for i in range(0, len(x) - hop, hop)]); db = 20 * np.log10(e); top = db.max(); i = 0
    while i < len(db):
        if db[i] < top - 24 or (i and db[i] < db[max(0, i - 6):i].min() + 9): i += 1; continue
        j = i
        while j + 1 < len(db) and db[j + 1] > top - 42 and j - i < 500: j += 1
        part = x[i * hop:(j + 1) * hop]; f = np.abs(np.fft.rfft(part * np.hanning(len(part)))) ** 2; hz = np.fft.rfftfreq(len(part), 1 / RATE); mid = (f * hz).sum() / max(f.sum(), 1e-20); low = f[hz < 200].sum() / max(f.sum(), 1e-20)
        peak = i + int(np.argmax(db[i:j + 1])); print(f"from {a + i * .01:6.2f}  long {(j - i + 1) * .01:5.2f}  strongest after {(peak - i) * .01:4.2f}  {db[peak] - top:5.1f} dB  middle {mid:5.0f} Hz  below 200 Hz {low * 100:3.0f} %")
        i = j + 1


RISES = {"CrushRise": -12, "DrawGather": -16}          # these grow until their end: dB at the beginning


def make(job):
    folder, name, layers, most = job; sound = name.rsplit("-", 1)[0]
    mix = np.zeros(int(most * RATE))
    for path, start, *more in layers:
        later, gain, dark, speed = (more + [""] * 4)[:4]; at = int(float(later or 0) * RATE)
        x = chime(float(path[6:]), most - at / RATE) if path.startswith("chime:") else played(path.split(":")[1], float(path.split(":")[2]), most - at / RATE, path[0] == "b") if path.startswith(("play:", "back:")) else read(Path(folder) / path, float(start), most - at / RATE, dark or None, float(speed or 1))
        x = x * 10 ** ((LOUD - loud(x) + float(gain or 0)) / 20); x = x[:len(mix) - at]; mix[at:at + len(x)] += x
    mix -= mix.mean(); heard = np.nonzero(np.abs(mix) > np.abs(mix).max() * .004)[0]; mix = mix[max(0, heard[0] - 32):heard[-1] + 1]
    if sound in BLOWS:
        e = np.sqrt(np.convolve(mix * mix, np.ones(160) / 160, "same")); mix = mix[max(0, int(np.argmax(e > .7 * e.max())) - 320):]
    if sound in ECHO:
        size = int(3 * ECHO[sound] * RATE); air = np.random.default_rng(int(name[-1])).standard_normal(size) * np.exp(-np.arange(size) / (ECHO[sound] * RATE)); air[:int(.02 * RATE)] = 0; air /= np.sqrt((air * air).sum())
        k = len(mix) + size; end = min(k, int(most * RATE)); mix = np.pad(mix, (0, k - len(mix))) + .35 * np.fft.irfft(np.fft.rfft(mix, k) * np.fft.rfft(air, k), k); mix = mix[:end]
    mix = tone(mix, TONE.get(sound, PLAIN)); mix /= np.abs(mix).max()
    if loud(phone(mix)) < loud(mix) - 3:          # a deep blow gets overtones of its lowest part only, so that a phone can play it and the rest stays clean
        f = np.fft.rfftfreq(len(mix), 1 / RATE); low = np.fft.irfft(np.fft.rfft(mix) / (1 + (f / 180) ** 4), len(mix)); over = np.tanh(3.5 * low / max(np.abs(low).max(), 1e-9))
        over = np.fft.irfft(np.fft.rfft(over) * np.clip((f - 150) / 100, 0, 1) / (1 + (f / 900) ** 4), len(mix)); mix = mix + .7 * over; mix /= np.abs(mix).max()
    if sound in SNAP: mix = strike(mix, sound, int(name.rsplit("-", 1)[1]))
    for _ in range(5): mix = smaller(mix * 10 ** (min(6, LOUD - loud(phone(mix))) / 20))          # turning peaks down costs loudness, so it is asked for again
    if sound in RISES: mix *= 10 ** (np.linspace(RISES[sound], 0, len(mix)) / 20); mix *= 10 ** ((LOUD - loud(phone(mix))) / 20); mix = smaller(mix)          # it grows until the blow
    go = int(ATTACK[sound] * RATE) if sound in ATTACK else min(48, len(mix) // 8); mix[:go] *= np.linspace(0, 1, go); end = 960 if sound in RISES else min(int(.35 * len(mix)), int(.4 * RATE)); mix[-end:] *= np.cos(np.linspace(0, np.pi / 2, end)) ** 2
    with wave.open(str(OUT / f"{name}.wav"), "wb") as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(RATE); w.writeframes((mix * 32767).astype("<i2").tobytes())
    return (f"{name}: {len(mix) / RATE:.2f} s, peak {20 * np.log10(np.abs(mix).max()):.1f} dB")


def cut(folder, only):
    long, many, bad = lengths(), {}, []
    lines = [l.split("|") for l in (ROOT / "Design/sounds.txt").read_text(encoding="utf8").splitlines() if l.strip() and not l.startswith("#")]
    parts = {}
    for l in lines: l = [c.strip() for c in l]; parts.setdefault(l[0], []).append(l[1:])
    OUT.mkdir(parents=True, exist_ok=True)
    jobs = []
    for name, layers in parts.items():
        sound = name.rsplit("-", 1)[0]
        if sound not in long: bad.append(f"{name} is not in Design/sound.md"); continue
        many[sound] = many.get(sound, 0) + 1
        if not only or sound in only: jobs.append((folder, name, layers, long[sound][0]))
    with ProcessPoolExecutor(int(os.environ.get("HANDS", 8))) as pool:
        for line in pool.map(make, jobs): print(line)
    for sound, (_, want) in long.items():
        if only and sound not in only: continue
        if many.get(sound, 0) != want: bad.append(f"{sound}: {many.get(sound, 0)} of {want}")
    print("missing or too many: " + (", ".join(bad) or "none"))


if __name__ == "__main__":
    what, *rest = sys.argv[1:] or [""]
    if what == "find": find(rest[0], rest[1:])
    elif what == "look": look(rest[0], *map(float, rest[1:3]))
    elif what == "cut": cut(rest[0], rest[1:])
    else: sys.exit(__doc__)
