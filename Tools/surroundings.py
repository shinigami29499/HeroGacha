"""Makes the sounds of the surroundings: loops without a seam, and the far bells and thunder that come now and then. The originals stay outside Git (see Design/sounds-sources.txt).

  surroundings.py make <folder of the originals> [<name>...]   writes Assets/Sounds/Resources/Surroundings/<name>.ogg
  surroundings.py seams                                        measures the place where each loop begins again

A loop is cut a little longer than it is wanted; what is too much at the end is faded into the beginning, so the last sample is followed by the one that followed it in the recording."""
import subprocess, sys, tempfile
from pathlib import Path
import numpy as np
sys.dont_write_bytecode = True
from sounds import smaller

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "Assets/Sounds/Resources/Surroundings"
RATE, OVER = 32000, 3.0          # samples a second; seconds by which the end lies over the beginning

# name: (seconds, loudness dB over the whole loop, layers). A layer: recording, from (s), dB against the loop, lowest Hz, highest Hz.
LOOPS = {
    "Wind":    (30, -28, [("softwind.wav", 2, 0, 120, 9000)]),
    "Birds":   (32, -31, [("blackcap.wav", 8, 0, 1300, 11000)]),
    "Night":   (30, -30, [("woods.wav", 118, 0, 150, 9000), ("crickets.wav", 36, -7, 1800, 7500), ("owls.wav", 12, -9, 250, 1200)]),
    "Rain":    (24, -27, [("rainleaves.wav", 38, 0, 150, 10000)]),
    "Storm":   (30, -25, [("rainnight.wav", 172, 0, 90, 8000), ("rainleaves.wav", 2, -7, 300, 10000)]),
    "Snow":    (28, -31, [("softwind.wav", 64, 0, 110, 2600)]),
    "Brazier": (11.5, -31, [("fire.wav", 0, 0, 180, 9000), ("softwind.wav", 40, -9, 120, 700)]),
    "Court":   (32, -31, [("coaltit.wav", 38, 0, 350, 10000), ("softwind.wav", 28, -5, 150, 5000)]),
    "Lantern": (30, -33, [("woods.wav", 170, 0, 150, 6000), ("crickets.wav", 84, -9, 2000, 6500), ("softwind.wav", 0, -6, 150, 3000)]),
}


def read(path, start, seconds, low, high):
    cmd = ["ffmpeg", "-v", "error", "-ss", str(start), "-t", str(seconds), "-i", str(path), "-ac", "1", "-af", f"highpass=f={low},highpass=f={low},lowpass=f={high}", "-ar", str(RATE), "-f", "f32le", "-"]
    return np.frombuffer(subprocess.run(cmd, capture_output=True, check=True).stdout, "<f4").astype(float)


def db(x): return 10 * np.log10(max(np.mean(x * x), 1e-12))


def keep(name, x, quality):
    OUT.mkdir(parents=True, exist_ok=True)
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "f32le", "-ar", str(RATE), "-ac", "1", "-i", "-", "-c:a", "libvorbis", "-q:a", str(quality), str(OUT / f"{name}.ogg")], input=x.astype("<f4").tobytes(), check=True)
    f = OUT / f"{name}.ogg"; print(f"{name}: {len(x) / RATE:.2f} s, {db(x):.1f} dB, peak {20 * np.log10(np.abs(x).max()):.1f} dB, {f.stat().st_size // 1024} KB")


def loop(folder, name):
    seconds, level, layers = LOOPS[name]; long, over = int(seconds * RATE), int(OVER * RATE); mix = np.zeros(long + over)
    for file, start, gain, low, high in layers:
        x = read(Path(folder) / file, start, seconds + OVER + .5, low, high)[:long + over]
        if len(x) < long + over: sys.exit(f"{file} is too short for {name}")
        mix += x * 10 ** ((gain - db(x)) / 20)
    mix *= 10 ** ((level - db(mix)) / 20); mix = smaller(mix, .35)          # no single call or crackle jumps out
    fade = np.linspace(0, np.pi / 2, over); out = mix[:long].copy(); out[:over] = mix[:over] * np.sin(fade) + mix[long:] * np.cos(fade)
    keep(name, out, 4)


def bell(note, seconds=7.0):
    """A temple bell heard from far away: the tones of a cast bell, the high ones gone first and lost on the way."""
    f, t = 440 * 2 ** ((note - 69) / 12), np.arange(int(seconds * RATE)) / RATE; x = np.zeros(len(t))
    for part, gain, fade in ((.5, .5, 2.6), (1, 1, 1.9), (1.004, .6, 1.9), (1.2, .55, 1.3), (1.5, .3, 1.0), (2, .5, .8), (2.67, .2, .5), (3, .14, .35), (4.1, .07, .2)):
        x += gain * np.sin(2 * np.pi * f * part * t) * np.exp(-t / fade)
    x *= np.minimum(1, t / .02)
    size = int(2.2 * RATE); room = np.random.default_rng(note).standard_normal(size) * np.exp(-np.arange(size) / (.55 * RATE)); room = np.convolve(room, np.ones(12) / 12, "same"); room /= np.sqrt((room * room).sum())
    n = len(x) + size; wet = np.fft.irfft(np.fft.rfft(x, n) * np.fft.rfft(room, n), n)[:len(x)]; x = .5 * x + .6 * wet
    x[-int(2 * RATE):] *= np.cos(np.linspace(0, np.pi / 2, int(2 * RATE))) ** 2
    return x * .5 / np.abs(x).max()


def rumble(folder, start, seconds):
    x = read(Path(folder) / "thunder.wav", start, seconds, 40, 2500); x /= np.abs(x).max(); x = np.tanh(1.6 * x)          # overtones, so that a phone can play it
    a, b = int(.6 * RATE), int(2.5 * RATE); x[:a] *= np.linspace(0, 1, a); x[-b:] *= np.cos(np.linspace(0, np.pi / 2, b)) ** 2
    return x * .7 / np.abs(x).max()


ONCE = {"Bell-1": lambda f: bell(62), "Bell-2": lambda f: bell(57), "Thunder-1": lambda f: rumble(f, 2.6, 6.5), "Thunder-2": lambda f: rumble(f, 74.6, 8)}


def seams():
    """For each finished loop, played twice in a row: the step from the last sample to the first against the steps inside, and the loudness of the 50 ms around the seam against all other stretches of 50 ms."""
    bad = 0
    for name, (seconds, _, _) in LOOPS.items():
        cmd = ["ffmpeg", "-v", "error", "-i", str(OUT / f"{name}.ogg"), "-f", "f32le", "-"]; x = np.frombuffer(subprocess.run(cmd, capture_output=True, check=True).stdout, "<f4").astype(float)
        steps = np.abs(np.diff(x)); jump = abs(x[0] - x[-1]); rank = 100 * np.mean(steps <= jump); n = RATE // 20
        all_ = [db(x[i:i + n]) for i in range(0, len(x) - n, n)]; at = db(np.concatenate([x[-n // 2:], x[:n // 2]])); place = 100 * np.mean(np.array(all_) <= at)
        near = db(np.concatenate([x[-RATE:], x[:RATE]])) - db(x)
        ok = len(x) == int(seconds * RATE) and rank < 99.5 and 1 <= place <= 99; bad += not ok
        print(f"{name:8} {len(x)} samples (wanted {int(seconds * RATE)}); step at the seam {jump:.4f}, larger than {rank:4.1f} % of all steps; 50 ms at the seam {at:6.1f} dB, louder than {place:3.0f} % of the loop; 2 s around it {near:+.1f} dB against the whole   {'ok' if ok else 'LOOK'}")
    print("seams: all ok" if not bad else f"seams: {bad} to look at")


if __name__ == "__main__":
    what, *rest = sys.argv[1:] or [""]
    if what == "make":
        folder, only = rest[0], rest[1:]
        for name in LOOPS:
            if not only or name in only: loop(folder, name)
        for name, make in ONCE.items():
            if not only or name in only: keep(name, make(folder), 3)
    elif what == "seams": seams()
    else: sys.exit(__doc__)
