"""Brings the tracks made with Google Flow Music into the game: cuts them to the length of their place, joins end and beginning, sets their loudness
and writes Assets/Sounds/Resources/Music/<name>.ogg; the two short ones become the sounds Victory and Defeat.

  flow_music.py [<folder of wav>]          default D:/AnimeArt/HeroGacha/sound/flow-2026-12-30 (title.wav, home.wav ...)

Which track is which and their prompts: Teams/sound.md. Python: see Tools/hear.py."""
import subprocess, sys, wave
from pathlib import Path
import numpy as np, soundfile as sf
from scipy import signal
sys.dont_write_bytecode = True
from hear import lufs, true_peak
from music import calm
from sounds import LOUD, loud, phone, smaller

ROOT = Path(__file__).resolve().parent.parent
FROM = Path("D:/AnimeArt/HeroGacha/sound/flow-2026-12-30")
MUSIC, SOUNDS = ROOT / "Assets/Sounds/Resources/Music", ROOT / "Assets/Sounds/Resources/Sounds"
RATE = 44100
# source: name in the game, seconds at most, LUFS of the file, dB taken out around 2,500 Hz (where the blows of a fight have their edge)
LOOPS = {"title": ("Title", 80, -20, 0), "home": ("Home", 96, -23, 0), "battle": ("Battle", 90, -19, 5), "boss": ("Boss", 68, -18, 4),
         "world1": ("World1", 64, -23, 0), "world2": ("World2", 64, -22, 0), "world3": ("World3", 64, -24, 0), "tender": ("Tender", 64, -24, 0), "shatter": ("Shatter", 56, -18, 0)}
STINGS = {"victory": ("Victory-1", 12.0), "defeat": ("Defeat-1", 11.0)}
FOLD = 3.0          # seconds in which the end of a loop passes into its beginning


def read(path, rate):
    x, was = sf.read(str(path), always_2d=True); x = signal.resample_poly(x, rate, was, axis=0) if was != rate else x
    w = rate // 10; e = np.sqrt([np.mean(x[i:i + w] ** 2) for i in range(0, len(x), w)]); heard = np.nonzero(e > e.max() * 10 ** (-42 / 20))[0]          # silence at both ends goes
    return x[heard[0] * w:(heard[-1] + 1) * w]


def loop(x, most):
    """At most so long, cut at a quiet place near the end; what comes after the cut passes into the beginning, so that there is no seam."""
    fold = int(FOLD * RATE); want = int(most * RATE)
    if len(x) > want + fold:
        w = RATE // 2; places = range(want - 8 * RATE, want, w // 2); at = min(places, key=lambda i: np.mean(x[i:i + w] ** 2)); x = x[:at + fold]
    body = x[fold:].copy(); up = np.sin(np.linspace(0, np.pi / 2, fold))[:, None]; body[-fold:] = body[-fold:] * np.sqrt(1 - up ** 2) + x[:fold] * up
    return body


def dip(x, db):
    if not db: return x
    n = len(x); f = np.maximum(np.fft.rfftfreq(n, 1 / RATE), 1); g = 10 ** (-db * np.exp(-((np.log2(f) - np.log2(2500)) / .9) ** 2) / 20)
    return np.fft.irfft(np.fft.rfft(x, axis=0) * g[:, None], n, axis=0)


def music(source, folder):
    name, most, target, room = LOOPS[source]; x = dip(loop(read(folder / f"{source}.wav", RATE), most), room)
    x = x * 10 ** ((target - lufs(x, RATE)) / 20); x = calm(x, .8)
    out = MUSIC / f"{name}.ogg"; raw = subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "f32le", "-ar", str(RATE), "-ac", "2", "-i", "-", "-c:a", "libvorbis", "-q:a", "5", str(out)], input=x.astype("<f4").tobytes())
    if raw.returncode: sys.exit(f"{name}: ffmpeg failed")
    print(f"{name}: {len(x) / RATE:.1f} s, {lufs(x, RATE):.1f} LUFS, peak {true_peak(x):.1f} dB, {out.stat().st_size / 1e6:.2f} MB")


def sting(source, folder):
    name, most = STINGS[source]; x = read(folder / f"{source}.wav", 32000).mean(1)[:int(most * 32000)]
    for _ in range(4): x = smaller(x * 10 ** (min(12, LOUD - loud(phone(x))) / 20))
    x *= min(1, .885 / np.abs(signal.resample_poly(x, 4, 1)).max()); go = 160; x[:go] *= np.linspace(0, 1, go); end = int(1.5 * 32000); x[-end:] *= np.cos(np.linspace(0, np.pi / 2, end)) ** 2
    with wave.open(str(SOUNDS / f"{name}.wav"), "wb") as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(32000); w.writeframes((x * 32767).astype("<i2").tobytes())
    print(f"{name}: {len(x) / 32000:.1f} s")


if __name__ == "__main__":
    folder = Path(sys.argv[1]) if len(sys.argv) > 1 else FROM
    for source in LOOPS: music(source, folder)
    for source in STINGS: sting(source, folder)
