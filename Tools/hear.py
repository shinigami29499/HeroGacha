"""Measures sounds, for somebody who cannot listen. What it says about taste: nothing.

  hear.py effects [<folder of wav>]        a table: length, loudness as a phone plays it, peak, attack, brightness, share of each band; what stands out is marked
  hear.py check [<folder of wav>]          clipping, offset, click at the start, cut tail, true peak, level between the recordings of one sound
  hear.py music <file>...                  loudness over the whole (LUFS), its range, true peak, the seam of the loop, share of each band, mono fold
  hear.py mask <music file> [<level dB>]   how far each effect stands above the music in the band where it is strongest
  hear.py picture <out.png> <file>...      spectrograms below each other

Python: D:/AnimeArt/HeroGacha/sound/measure/env/Scripts/python.exe"""
import re, sys
from concurrent.futures import ThreadPoolExecutor
from pathlib import Path
import numpy as np, soundfile as sf
from scipy import signal

ROOT = Path(__file__).resolve().parent.parent
SOUNDS = ROOT / "Assets/Sounds/Resources/Sounds"
BANDS = [("deep", 20, 150), ("low", 150, 400), ("mid", 400, 1200), ("clear", 1200, 4000), ("edge", 4000, 8000), ("air", 8000, 16000)]


def load(path):
    x, rate = sf.read(str(path), always_2d=True); return x, rate


def db(v): return 10 * np.log10(max(float(v), 1e-12))


def phone(x, rate):
    """The small speaker: 12 dB an octave away below 400 Hz. A rough stand-in, every phone is different."""
    return signal.sosfilt(signal.butter(2, 400, "high", fs=rate, output="sos"), x, axis=0)


def weigh(x, rate):
    """K weighting of ITU-R BS.1770, worked out for any sample rate."""
    f0, g, q = 1681.974450955533, 3.999843853973347, .7071752369554196; k = np.tan(np.pi * f0 / rate); vh, vb = 10 ** (g / 20), 10 ** (g / 20 * .4996667741545416); a0 = 1 + k / q + k * k
    x = signal.lfilter([(vh + vb * k / q + k * k) / a0, 2 * (k * k - vh) / a0, (vh - vb * k / q + k * k) / a0], [1, 2 * (k * k - 1) / a0, (1 - k / q + k * k) / a0], x, axis=0)
    f0, q = 38.13547087602444, .5003270373238773; k = np.tan(np.pi * f0 / rate); a0 = 1 + k / q + k * k
    return signal.lfilter([1, -2, 1], [1, 2 * (k * k - 1) / a0, (1 - k / q + k * k) / a0], x, axis=0)


def windows(x, rate, seconds, step):
    n, h = min(len(x), int(seconds * rate)), int(step * rate); s = np.concatenate([[0], np.cumsum((x * x).sum(1))])
    return np.array([(s[i + n] - s[i]) / n for i in range(0, max(1, len(x) - n + 1), h)])


def lufs(x, rate):
    e = windows(weigh(x, rate), rate, .4, .1); l = -.691 + 10 * np.log10(np.maximum(e, 1e-12)); keep = e[l > -70]
    if not len(keep): return -99.
    keep2 = e[(l > -70) & (l > -.691 + db(keep.mean()) - 10)]; return -.691 + db(keep2.mean())


def span(x, rate):
    l = -.691 + 10 * np.log10(np.maximum(windows(weigh(x, rate), rate, 3, 1), 1e-12)); l = l[l > max(-70, l.max() - 20)]; return np.percentile(l, 95) - np.percentile(l, 10)


def true_peak(x): return 20 * np.log10(max(np.abs(signal.resample_poly(x, 4, 1, axis=0)).max(), 1e-9))


def share(x, rate):
    f, p = signal.welch(x.mean(1), rate, nperseg=min(len(x), 4096)); all_ = max(p.sum(), 1e-20)
    return [100 * p[(f >= a) & (f < b)].sum() / all_ for _, a, b in BANDS]


def one(path):
    x, rate = load(path); w = weigh(phone(x, rate), rate); loud = -.691 + db(windows(w, rate, .1, .01).max())
    e = np.sqrt(np.convolve(x.mean(1) ** 2, np.ones(int(.002 * rate)) / int(.002 * rate), "same")); top = int(np.argmax(e)); start = int(np.argmax(e > .1 * e.max()))
    f, p = signal.welch(x.mean(1), rate, nperseg=min(len(x), 2048)); bright = (f * p).sum() / max(p.sum(), 1e-20)
    return dict(name=path.stem, long=len(x) / rate, loud=loud, peak=true_peak(x), attack=1000 * (top - start) / rate, bright=bright, share=share(x, rate), step=max(np.abs(x[0]).max(), np.abs(x[-1]).max()))


def effects(folder):
    files = sorted(folder.glob("*.wav"))
    with ThreadPoolExecutor(8) as pool: rows = list(pool.map(one, files))
    mid = np.median([r["loud"] for r in rows]); print(f"{len(rows)} files, median {mid:.1f} LUFS (loudest tenth of a second, phone speaker)\n{'name':22} sec  loud  peak attack bright " + " ".join(f"{b[0]:>5}" for b in BANDS))
    kinds = {}
    for r in rows:
        note = []
        if abs(r["loud"] - mid) > 2: note.append(f"{r['loud'] - mid:+.1f} dB off")
        if r["peak"] > -.5: note.append("peak too high")
        if r["step"] > .01: note.append("starts or ends with a click")
        if r["share"][1] > 45: note.append("muddy")
        if r["share"][0] > 60: note.append("lost on a phone")
        print(f"{r['name']:22}{r['long']:4.2f} {r['loud']:5.1f} {r['peak']:5.1f} {r['attack']:6.0f} {r['bright']:6.0f} " + " ".join(f"{s:5.0f}" for s in r["share"]) + ("   " + ", ".join(note) if note else "")); kinds.setdefault(r["name"].rsplit("-", 1)[0], []).append(r)
    print("\nvariants of one sound that hardly differ (brightness and attack within 5 %):")
    for k, v in kinds.items():
        b = [r["bright"] for r in v]
        if len(v) > 1 and max(b) / max(min(b), 1) < 1.05: print("  " + k)


def check(folder):
    """Faults a machine can find in every file: clipping, offset, a click at the start, a cut tail, recordings of one sound that differ too much in level."""
    kinds, bad = {}, []
    for f in sorted(folder.glob("*.wav")):
        x, rate = load(f); y = x.mean(1); top = max(np.abs(y).max(), 1e-9); r = one(f); why = []
        if (np.abs(x) > .999).sum() > 2: why.append("clipped")
        if r["peak"] > -.9: why.append(f"true peak {r['peak']:.1f} dB")
        if abs(y.mean()) > .005: why.append("offset")
        if np.abs(x[0]).max() > .01: why.append("click at the start")
        if np.sqrt(np.mean(y[-int(.004 * rate):] ** 2)) > .03 * top: why.append("tail cut off")
        if why: bad.append(f"{f.stem}: {', '.join(why)}")
        kinds.setdefault(f.stem.rsplit("-", 1)[0], []).append(r["loud"])
    bad += [f"{k}: its recordings differ by {max(v) - min(v):.1f} dB" for k, v in kinds.items() if max(v) - min(v) > 3]
    print("\n".join(bad) or "all files ok"); print(f"{sum(map(len, kinds.values()))} files checked, {len(bad)} faults")


def seam(x, rate):
    y = x.mean(1); jump = abs(y[0] - y[-1]); steps = np.abs(np.diff(y)); n = rate // 20; parts = np.array([db(np.mean(y[i:i + n] ** 2)) for i in range(0, len(y) - n, n)]); at = db(np.mean(np.concatenate([y[-n // 2:], y[:n // 2]]) ** 2))
    return f"seam: step larger than {100 * np.mean(steps <= jump):.1f} % of all, loudness there {at:.1f} dB, louder than {100 * np.mean(parts <= at):.0f} % of the loop"


def music(files):
    def do(p):
        x, rate = load(p); side = db(np.mean((x[:, 0] - x[:, -1]) ** 2)) - db(np.mean((x[:, 0] + x[:, -1]) ** 2)); fold = lufs(np.repeat(x.mean(1, keepdims=True), x.shape[1], 1), rate) - lufs(x, rate)
        return f"{Path(p).name}: {len(x) / rate:.2f} s, {lufs(x, rate):.1f} LUFS, on a phone {lufs(phone(x, rate), rate):.1f}, range {span(x, rate):.1f} LU, true peak {true_peak(x):.1f} dB, side {side:.0f} dB, one channel {fold:+.1f} dB\n   " + "  ".join(f"{b[0]} {s:.0f} %" for b, s in zip(BANDS, share(x, rate))) + "\n   " + seam(x, rate)
    with ThreadPoolExecutor(6) as pool: print("\n".join(pool.map(do, files)))


def levels():
    return {m[0]: float(m[1]) for m in re.findall(r"^\| `(\w+)` \|.*\| [\d.]+ \| (-?\d+) \| \d+ \|$", (ROOT / "Design/sound.md").read_text(encoding="utf8"), re.M)}


def mask(path, level):
    x, rate = load(path); x = phone(x, rate) * 10 ** (level / 20); at = levels(); edges = [(a, b) for _, a, b in BANDS[1:]]
    def bands(y, r): f, p = signal.welch(y.mean(1), r, nperseg=min(len(y), 2048), scaling="spectrum"); return np.array([db(p[(f >= a) & (f < b)].sum()) for a, b in edges])
    n = rate // 2; under = np.array([bands(x[i:i + n], rate) for i in range(0, len(x) - n, n)]); loud = np.percentile(under, 90, axis=0); print(f"music at {level:+.0f} dB; each effect at its level in the game, in the band where it stands out most")
    for f in sorted(SOUNDS.glob("*-1.wav")):
        name = f.stem.rsplit("-", 1)[0]; y, r = load(f); k = int(.15 * r); e = np.array([np.mean(y[i:i + k] ** 2) for i in range(0, max(1, len(y) - k), k // 3)]); i = int(np.argmax(e)) * (k // 3)
        up = bands(phone(y, r)[i:i + k], r) + at.get(name, 0) - loud; best = int(np.argmax(up)); print(f"  {name:18} {up[best]:+5.1f} dB in {BANDS[best + 1][0]}" + ("   HIDDEN" if up[best] < 6 else ""))


def picture(out, files):
    import matplotlib; matplotlib.use("Agg"); import matplotlib.pyplot as plt
    fig, axes = plt.subplots(len(files), 1, figsize=(13, 2.6 * len(files)), squeeze=False)
    for ax, p in zip(axes[:, 0], files):
        x, rate = load(p); f, t, s = signal.spectrogram(x.mean(1), rate, nperseg=2048 if len(x) > rate * 5 else 512, noverlap=None); ax.pcolormesh(t, f, 10 * np.log10(s + 1e-12), vmin=-110, vmax=-35, cmap="magma", shading="auto"); ax.set_yscale("symlog", linthresh=200); ax.set_ylim(40, 16000); ax.set_title(Path(p).stem, fontsize=9)
    fig.tight_layout(); fig.savefig(out, dpi=80)


if __name__ == "__main__":
    what, *rest = sys.argv[1:] or [""]
    if what == "effects": effects(Path(rest[0]) if rest else SOUNDS)
    elif what == "check": check(Path(rest[0]) if rest else SOUNDS)
    elif what == "music": music(rest)
    elif what == "mask": mask(rest[0], float(rest[1]) if len(rest) > 1 else 0)
    elif what == "picture": picture(rest[0], rest[1:])
    else: sys.exit(__doc__)
