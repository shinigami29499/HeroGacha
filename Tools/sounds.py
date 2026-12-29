"""Finds, measures and cuts the recordings of the game. The originals stay outside Git (their licence does not allow passing them on as sound files); only the short cuts go in.

  sounds.py find <folder> <word> <word>...     recordings whose path holds all the words; "a,b" means one of them
  sounds.py look <recording> [<from> <to>]     where its blows begin, how long and how bright they are (seconds, Hz)
  sounds.py cut <folder> [<sound>...]          makes Assets/Sounds/Resources/Sounds/<sound>-<n>.wav from Design/sounds.txt

A line of Design/sounds.txt:  LinPunch-1 | path below the folder | from (s) | later by (s) | dB | darker than (Hz) | speed
The last four may be missing; a speed below 1 makes it slower and deeper. Lines with the same name are laid over each other. The longest length comes from Design/sound.md."""
import re, subprocess, sys, wave
from pathlib import Path
import numpy as np

ROOT = Path(__file__).resolve().parent.parent
RATE = 32000
LOUD = -17.0          # the loudest tenth of a second of every file as a phone plays it, dB below full
BLOWS = {"LinPunch", "LinKick", "DomeHit", "FoeHit", "GiantHit", "Critical", "Block", "HeroFalls", "FoeShotHit", "CrushLands", "LinSlam", "DomeBurst", "CrushStopped", "Press", "LielleBlade", "LiellePierce", "LielleFall"}          # these begin with the hit itself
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


def cut(folder, only):
    long, many, bad = lengths(), {}, []
    lines = [l.split("|") for l in (ROOT / "Design/sounds.txt").read_text(encoding="utf8").splitlines() if l.strip() and not l.startswith("#")]
    parts = {}
    for l in lines: l = [c.strip() for c in l]; parts.setdefault(l[0], []).append(l[1:])
    OUT.mkdir(parents=True, exist_ok=True)
    for name, layers in parts.items():
        sound = name.rsplit("-", 1)[0]
        if sound not in long: bad.append(f"{name} is not in Design/sound.md"); continue
        many[sound] = many.get(sound, 0) + 1
        if only and sound not in only: continue
        most = long[sound][0]; mix = np.zeros(int(most * RATE))
        for path, start, *more in layers:
            later, gain, dark, speed = (more + [""] * 4)[:4]; at = int(float(later or 0) * RATE); x = read(Path(folder) / path, float(start), most - at / RATE, dark or None, float(speed or 1))
            x = x * 10 ** ((LOUD - loud(x) + float(gain or 0)) / 20); x = x[:len(mix) - at]; mix[at:at + len(x)] += x
        mix -= mix.mean(); heard = np.nonzero(np.abs(mix) > np.abs(mix).max() * .004)[0]; mix = mix[max(0, heard[0] - 32):heard[-1] + 1]
        if sound in BLOWS:
            e = np.sqrt(np.convolve(mix * mix, np.ones(160) / 160, "same")); mix = mix[max(0, int(np.argmax(e > .7 * e.max())) - 320):]
        deep = np.fft.rfft(mix) * np.clip((np.fft.rfftfreq(len(mix), 1 / RATE) - 35) / 35, 0, 1); mix = np.fft.irfft(deep, len(mix)); mix /= np.abs(mix).max()
        if loud(phone(mix)) < loud(mix) - 3: mix = np.tanh(2.2 * mix); mix /= np.abs(mix).max()          # a deep blow gets overtones, so that a phone can play it
        mix *= 10 ** ((LOUD - loud(phone(mix))) / 20); mix = np.where(np.abs(mix) > .7, np.sign(mix) * (.7 + .25 * np.tanh((np.abs(mix) - .7) / .25)), mix)          # a soft limit: the rarest peaks only
        if sound == "CrushRise": mix *= 10 ** (np.linspace(-12, 0, len(mix)) / 20); mix *= 10 ** ((LOUD - loud(phone(mix))) / 20)          # it grows until the blow
        go = min(48, len(mix) // 8); mix[:go] *= np.linspace(0, 1, go); end = 960 if sound == "CrushRise" else min(int(.35 * len(mix)), int(.4 * RATE)); mix[-end:] *= np.cos(np.linspace(0, np.pi / 2, end)) ** 2
        with wave.open(str(OUT / f"{name}.wav"), "wb") as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(RATE); w.writeframes((mix * 32767).astype("<i2").tobytes())
        print(f"{name}: {len(mix) / RATE:.2f} s, peak {20 * np.log10(np.abs(mix).max()):.1f} dB")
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
