"""Makes the sounds of the surroundings: loops without a seam, and the far bells and thunder that come now and then. The originals stay outside Git (see Design/sounds-sources.txt).

  surroundings.py make <folder of the originals> [<name>...]   writes Assets/Sounds/Resources/Surroundings/<name>.ogg
  surroundings.py seams                                        measures the place where each loop begins again

A loop has recorded layers and small things of our own (drops, gusts, chimes, crackles; Tools/synth.py has the bricks). Each recording is cut a little longer than it is wanted; what is too
much at the end is faded into the beginning, so the last sample is followed by the one that followed it in the recording. What we calculate is laid round the loop: what rings past the end lies over the beginning."""
import subprocess, sys, zlib
from pathlib import Path
import numpy as np
sys.dont_write_bytecode = True
from sounds import smaller
from hear import lufs
import synth

ROOT = Path(__file__).resolve().parent.parent
OUT = ROOT / "Assets/Sounds/Resources/Surroundings"
RATE, OVER = 32000, 3.0          # samples a second; seconds by which the end lies over the beginning

# name: (seconds, loudness of the whole loop in LUFS, recorded layers, our own layers). Several loops play at once (Beds in Cues.cs).
# A recorded layer: (recording, from (s), dB against the other layers, lowest Hz, highest Hz), then if wanted a dict:
#   breathe (waves in the loop, depth): the loudness rises and falls so many times; period (s) and speed: a short recording is made a loop of its own first and played round, slower if speed is under 1.
# A layer of our own: (kind, how many, loudest point in dB above the loudness of the loop).
LOOPS = {
    "Wind":    (30, -30, [("softwind.wav", 2, 0, 120, 7000, dict(breathe=(3, .35))), ("aspen.wav", 52, -6, 500, 7000, dict(breathe=(2, .5))), ("oak.wav", 60, -9, 100, 900)], [("gusts", 3, 8)]),
    "Birds":   (32, -32, [("blackcap.wav", 8, 0, 1300, 8000), ("willow.wav", 80, -7, 1500, 7500), ("leaves.wav", 68, -5, 200, 5000, dict(breathe=(3, .3)))], []),
    "Night":   (30, -31, [("woods.wav", 118, 0, 150, 7000), ("crickets.wav", 36, -6, 1800, 7000, dict(breathe=(4, .25))), ("owls.wav", 12, -7, 250, 1200), ("stream.wav", 6, -14, 200, 2500)], []),
    "Rain":    (24, -29, [("rainleaves.wav", 38, 0, 150, 9000), ("rainnight.wav", 230, -7, 90, 2500)], [("drops", 46, 9)]),
    "Storm":   (30, -28, [("rainnight.wav", 172, 0, 90, 7000), ("rainleaves.wav", 2, -7, 300, 9000), ("cherry.wav", 24, -4, 90, 1800, dict(breathe=(3, .55)))], [("gusts", 5, 8), ("drops", 20, 7)]),
    "Snow":    (28, -33, [("softwind.wav", 64, 0, 110, 2200, dict(breathe=(2, .45))), ("aspen.wav", 4, -10, 250, 1500, dict(breathe=(3, .7)))], [("gusts", 2, 6), ("frost", 9, 3)]),
    "Brazier": (24, -34, [("fire.wav", 0, 0, 180, 8000, dict(period=12)), ("fire.wav", 0, -3, 70, 900, dict(period=12, speed=.5)), ("softwind.wav", 40, -12, 120, 700)], [("crackles", 34, 13)]),
    "Court":   (36, -32, [("coaltit.wav", 38, -2, 350, 9000), ("softwind.wav", 28, -4, 150, 4000, dict(breathe=(3, .3))), ("stream.wav", 180, -7, 350, 5500), ("blackcap.wav", 40, -12, 1500, 6000)], [("chimes", 4, 7)]),
    "Lantern": (30, -34, [("woods.wav", 170, 0, 150, 5000), ("crickets.wav", 84, -9, 2000, 6000), ("softwind.wav", 4, -6, 150, 2500, dict(breathe=(2, .35))), ("fire.wav", 0, -12, 150, 2000, dict(period=10))], [("chimes", 2, 3)]),
}
HOME_NOTES = (1174.7, 1318.5, 1480.0, 1760.0, 1975.5)          # D, E, F sharp, A, B: the key of the home theme, so that the chimes in the court belong to it


def read(path, start, seconds, low, high, speed=1.0):
    cmd = ["ffmpeg", "-v", "error", "-ss", str(start), "-t", str(seconds * speed), "-i", str(path), "-ac", "1", "-af", f"highpass=f={low / speed},highpass=f={low / speed},lowpass=f={min(high / speed, 15000)}", "-ar", str(int(RATE / speed)), "-f", "f32le", "-"]
    return np.frombuffer(subprocess.run(cmd, capture_output=True, check=True).stdout, "<f4").astype(float)


def db(x): return 10 * np.log10(max(np.mean(x * x), 1e-12))


def keep(name, x, quality):
    OUT.mkdir(parents=True, exist_ok=True)
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "f32le", "-ar", str(RATE), "-ac", "1", "-i", "-", "-c:a", "libvorbis", "-q:a", str(quality), str(OUT / f"{name}.ogg")], input=x.astype("<f4").tobytes(), check=True)
    f = OUT / f"{name}.ogg"; print(f"{name}: {len(x) / RATE:.2f} s, {lufs(x[:, None], RATE):.1f} LUFS, peak {20 * np.log10(np.abs(x).max()):.1f} dB, {f.stat().st_size // 1024} KB")


def joined(path, start, seconds, low, high, speed=1.0, over=OVER):
    """A stretch of a recording that begins again without a seam."""
    long, lap = int(seconds * RATE), int(over * RATE); x = read(path, start, seconds + over + .5, low, high, speed)[:long + lap]
    if len(x) < long + lap: sys.exit(f"{path.name} from {start} s is too short for {seconds} s")
    fade = np.linspace(0, np.pi / 2, lap); out = x[:long].copy(); out[:lap] = x[:lap] * np.sin(fade) + x[long:] * np.cos(fade)
    return out


def layer(folder, seconds, file, start, low, high, breathe=None, period=None, speed=1.0, phase=0.0):
    n = int(seconds * RATE)
    if period:          # a short recording: a loop of its own, played round
        turn = period / speed; x = joined(Path(folder) / file, start, turn, low, high, speed); x = np.tile(x, int(np.ceil(n / len(x))))[:n]
        if abs(seconds / turn - round(seconds / turn)) > 1e-6: sys.exit(f"{file}: {seconds} s is not a whole number of {turn} s")
    else: x = joined(Path(folder) / file, start, seconds, low, high, speed)
    if breathe: x = x * (1 + breathe[1] * np.sin(2 * np.pi * breathe[0] * np.arange(n) / n + phase))
    return x


def ours(kind, many, rng, n):
    """Small things of our own, laid round the loop; the loudest point of the whole is 1."""
    out = np.zeros(n)
    def put(x, at, loud): np.add.at(out, (np.arange(len(x)) + int(at)) % n, x * loud)
    for i in range(many):
        at = (i + rng.uniform(.1, .9)) / many * n          # spread over the loop, never in step
        if kind == "drops":          # water off a roof edge
            f = rng.uniform(550, 1500); put(synth.chirp(f, f * rng.uniform(1.6, 2.4), rng.uniform(14, 34)), at, rng.uniform(.25, 1))
        elif kind == "gusts":
            f = rng.uniform(220, 420); put(synth.sweep(rng, f, f * rng.uniform(1.6, 2.8), rng.uniform(3, 5.5), .8, "swell"), at, rng.uniform(.6, 1))
        elif kind == "frost":          # a thin grain of ice
            put(synth.ring(rng, "glass", rng.choice((2349.0, 2637.0, 3136.0, 3520.0)), rng.uniform(500, 900), 3), at, rng.uniform(.4, 1))
        elif kind == "crackles":          # sparks: one, or a few close together
            for k in range(int(rng.integers(1, 4))): put(synth.contact(rng, rng.uniform(700, 1600), rng.uniform(3500, 7000), rng.uniform(3, 14)), at + k * rng.uniform(.02, .09) * RATE, rng.uniform(.2, 1) ** 2)
        elif kind == "chimes":          # hung chimes that the wind touches: two to four notes
            when = at
            for k in range(int(rng.integers(2, 5))):
                put(synth.ring(rng, "bell", HOME_NOTES[int(rng.integers(len(HOME_NOTES)))], rng.uniform(1800, 2800), 5), when, rng.uniform(.4, 1)); when += rng.uniform(.18, .55) * RATE
    return synth.unit(out)


def loop(folder, name):
    seconds, level, recorded, extra = LOOPS[name]; n = int(seconds * RATE); mix = np.zeros(n); rng = np.random.default_rng(zlib.crc32(name.encode()))
    for file, start, gain, low, high, *more in recorded:
        x = layer(folder, seconds, file, start, low, high, **(more[0] if more else {}), phase=rng.uniform(0, 6.28))
        mix += x * 10 ** ((gain - db(x)) / 20)
    mix *= 10 ** ((level - lufs(mix[:, None], RATE)) / 20)
    for kind, many, above in extra: mix += ours(kind, many, rng, n) * 10 ** ((level + above) / 20)
    mix *= 10 ** ((level - lufs(mix[:, None], RATE)) / 20)
    for turn in range(3):          # no single call or crackle jumps out, at the seam neither; what that takes of the loudness is given back
        mix = smaller(np.concatenate([mix[-RATE:], mix, mix[:RATE]]), .35)[RATE:-RATE]
        if turn < 2: mix *= 10 ** ((level - lufs(mix[:, None], RATE)) / 20)
    keep(name, mix, 3)


def bell(note, seconds=8.0):
    """A temple bell heard from far away: the tones of a cast bell, each with a close twin so that it beats slowly, the high ones gone first and lost on the way; one faint answer from the hills."""
    f, t = 440 * 2 ** ((note - 69) / 12), np.arange(int(seconds * RATE)) / RATE; x = np.zeros(len(t))
    for part, gain, fade in ((.5, .5, 3.0), (1, 1, 2.2), (1.2, .55, 1.5), (1.5, .3, 1.2), (2, .5, .9), (2.67, .2, .6), (3, .14, .4), (4.1, .07, .25)):
        for twin, g in ((1, 1), (1 + .6 / (f * part), .55)): x += gain * g * np.sin(2 * np.pi * f * part * twin * t) * np.exp(-t / fade)
    rng = np.random.default_rng(note); hit = synth.contact(rng, 300, 1800, 25); x[:len(hit)] += .5 * hit          # the wooden beam that strikes it
    x *= np.minimum(1, t / .015)
    size = int(2.6 * RATE); room = rng.standard_normal(size) * np.exp(-np.arange(size) / (.65 * RATE)); room = np.convolve(room, np.ones(12) / 12, "same"); room /= np.sqrt((room * room).sum())
    total = len(x) + size; wet = np.fft.irfft(np.fft.rfft(x, total) * np.fft.rfft(room, total), total)[:len(x)]; x = .5 * x + .6 * wet
    echo = int(1.15 * RATE); far = np.convolve(x, np.ones(16) / 16, "same"); x[echo:] += .18 * far[:-echo]
    x[-int(2.5 * RATE):] *= np.cos(np.linspace(0, np.pi / 2, int(2.5 * RATE))) ** 2
    return x * .5 / np.abs(x).max()


def rumble(folder, which, start, other, seconds):
    """Thunder: a crack of our own, the recorded roll, a second roll from farther off and a deep fall under it."""
    rng = np.random.default_rng(which); n = int(seconds * RATE); x = np.zeros(n)
    near = read(Path(folder) / "thunder.wav", start, seconds, 40, 2500); x[:len(near)] += synth.unit(near)[:n]
    far = read(Path(folder) / "thunder.wav", other, seconds, 35, 1200); x[:len(far)] += .7 * synth.unit(far)[:n]
    for part, gain, at in ((synth.crumble(rng, .7, 600, 3200, 30), .45, .05), (synth.thump(110, 34, 1400), .55, .12), (synth.body(rng, 60, 500, 2200, 40), .35, .15)):
        i = int(at * RATE); part = part[:n - i]; x[i:i + len(part)] += gain * part
    x /= np.abs(x).max(); x = np.tanh(1.8 * x)          # overtones, so that a phone can play it
    a, b = int(.04 * RATE), int(2.5 * RATE); x[:a] *= np.linspace(0, 1, a); x[-b:] *= np.cos(np.linspace(0, np.pi / 2, b)) ** 2
    return x * .5 / np.abs(x).max()


ONCE = {"Bell-1": lambda f: bell(62), "Bell-2": lambda f: bell(57), "Thunder-1": lambda f: rumble(f, 1, 5.8, 39.0, 7.0), "Thunder-2": lambda f: rumble(f, 2, 75.2, 110.0, 8.5)}


def seams():
    """For each finished loop, played twice in a row: the step from the last sample to the first against the steps inside, and the loudness of the 50 ms around the seam against all other stretches of 50 ms."""
    bad = 0
    for name, (seconds, *_) in LOOPS.items():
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
