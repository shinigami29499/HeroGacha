"""A clip to judge the sounds by ear: first each sound with its name on the screen, then a stretch of a real fight with the sounds the game played in it.
Usage: listen.py <film folder of a chapter, with sounds.txt> <from (s)> <to (s)> <out.mp4>
       listen.py new [<film folder> <from> <to>] <out.mp4>          the names of the sounds the owner has not heard yet"""
import re, subprocess, sys, tempfile, wave
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parent.parent
SOUNDS = ROOT / "Assets/Sounds/Resources/Sounds"
RATE, WIDE, HIGH, PACE = 32000, 1280, 676, 15
FONT = str(ROOT / "Assets/UI/Fonts/Roboto-Bold.ttf")
FIRST = [("LinPunch", "Lin: punch"), ("LinKick", "Lin: kick"), ("LinCounter", "Lin: fist of fire after a block"), ("LinLeap", "Lin: ultimate, the leap"), ("LinSlam", "Lin: ultimate, the landing"),
         ("DomeRise", "Fire Dome: rises"), ("DomeHit", "Fire Dome: takes a blow"), ("DomeBurst", "Fire Dome: bursts"), ("CelestiaShot", "Celestia: sends a light"), ("CelestiaHit", "Celestia: the light lands"),
         ("CelestiaHeal", "Celestia: heals"), ("CelestiaSanctuary", "Celestia: Sanctuary"), ("CelestiaCall", "Celestia: ultimate, she calls"), ("CelestiaReturn", "Celestia: a hero comes back"), ("Critical", "Critical hit"), ("Block", "Block"), ("Evade", "Evade"), ("HeroFalls", "A hero falls"), ("FoeHit", "Enemy: a blow lands"),
         ("GiantHit", "Giant: a blow lands"), ("FoeFalls", "Enemy: falls"), ("CrushRise", "Crushing blow: rises"), ("CrushStopped", "Crushing blow: stopped"), ("CrushLands", "Crushing blow: lands"), ("Press", "Menu: a button"), ("Victory", "Victory")]
NEW = [("LielleBlade", "Lielle: her rapier lands"), ("LielleDash", "Lielle: the dash"), ("LiellePierce", "Lielle: the weak point"), ("LielleGone", "Lielle: ultimate, she is gone"), ("LielleFall", "Lielle: ultimate, the blow"), ("GiantFalls", "Giant: falls"), ("Defeat", "Defeat"), ("Reward", "Menu: a reward"), ("LevelUp", "Menu: a hero grows stronger"), ("Joined", "Menu: a new hero joins")]          # not heard by the owner yet; after their word they move up into FIRST


def sound(name):
    with wave.open(str(SOUNDS / f"{name}.wav")) as w: return np.frombuffer(w.readframes(w.getnframes()), "<i2") / 32768


def level(cue): return 10 ** (float(re.search(rf"^\| `{cue}` \|.*\| (-?\d+) \| \d+ \|$", (ROOT / "Design/sound.md").read_text(encoding="utf8"), re.M)[1]) / 20)


def main(film, a, b, out):
    film, a, b = Path(film) if film else None, float(a), float(b); font, small = ImageFont.truetype(FONT, 58), ImageFont.truetype(FONT, 26)
    how_many = {c: len(list(SOUNDS.glob(f"{c}-*.wav"))) for c, _ in FIRST}
    plan, at = [], .5
    for cue, name in FIRST:          # two of a kind if they are short, one after the other; all by the levels of the game, but at least -10 dB, so that the quiet ones can be judged
        start = at
        for i in range(1, min(2 if len(sound(cue + "-1")) < .8 * RATE else 1, how_many[cue]) + 1): x = sound(f"{cue}-{i}"); plan.append((at, x, max(level(cue), .316))); at += max(.45, len(x) / RATE + .05)
        at += .3; plan.append((start, name, at))
    head = at + .6; mix = np.zeros(int((head + b - a + .6) * RATE)); live = []
    for t, x, g in plan:
        if not isinstance(x, str): mix[int(t * RATE):int(t * RATE) + len(x)] += x * g
    for line in (film / "sounds.txt").read_text().splitlines() if film else []:
        step, what, pitch, loud = line.split("|"); t = int(step) / 60
        if what.startswith("stop "):
            for v in live:
                if v[1].startswith(what[5:] + "-") and v[0] <= t: v[4] = min(v[4], t)
        elif t < b: live.append([t, what, float(pitch), float(loud), 1e9])
    for t, what, pitch, loud, end in live:
        x = sound(what); x = np.interp(np.arange(0, len(x) - 1, pitch), np.arange(len(x)), x) * loud
        if end < t + len(x) / RATE: n = int((end - t) * RATE); f = min(int(.08 * RATE), len(x) - n); x = x[:n + f].copy(); x[n:] *= np.linspace(1, 0, len(x) - n)
        i = int((head + t - a) * RATE)
        if i < 0: x = x[-i:]; i = 0
        if t >= a - 3 and i >= int(head * RATE) - 1: mix[i:i + len(x)] += x[:max(0, len(mix) - i)]
    mix *= 1.6; hold = np.ones(len(mix)); n = 160; peaks = np.array([np.abs(mix[i:i + n]).max() for i in range(0, len(mix), n)]); g = 1.0
    for k, p in enumerate(peaks): g = min(.9 / p if p > .9 else 1, g + .004); hold[k * n:(k + 1) * n] = g
    mix = np.clip(mix * np.convolve(hold, np.ones(n) / n, "same"), -.98, .98)
    with tempfile.TemporaryDirectory() as tmp:
        tmp = Path(tmp)
        with wave.open(str(tmp / "a.wav"), "wb") as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(RATE); w.writeframes((mix * 32767).astype("<i2").tobytes())
        run = subprocess.Popen(["ffmpeg", "-v", "error", "-y", "-f", "rawvideo", "-pix_fmt", "rgb24", "-s", f"{WIDE}x{HIGH}", "-r", str(PACE), "-i", "-", "-i", str(tmp / "a.wav"), "-c:v", "libx264", "-crf", "21", "-pix_fmt", "yuv420p", "-c:a", "aac", "-b:a", "192k", "-ar", "48000", "-movflags", "+faststart", str(out)], stdin=subprocess.PIPE)
        names, pictures, last = [p for p in plan if isinstance(p[1], str)], sorted(film.glob("*.jpg")) if film else [], None
        for k in range(int(len(mix) / RATE * PACE)):
            t = k / PACE
            if t >= head and film: im = Image.open(pictures[min(len(pictures) - 1, int((a + t - head) * PACE))]).convert("RGB").resize((WIDE, HIGH), Image.LANCZOS)
            else:
                now = next((i for i, p in enumerate(names) if p[0] <= t < p[2]), None)
                if last != (now,) or k == 0:
                    im = Image.new("RGB", (WIDE, HIGH), (14, 15, 22)); d = ImageDraw.Draw(im)
                    if now is not None: d.text((WIDE / 2, HIGH / 2), names[now][1], font=font, fill=(250, 250, 252), anchor="mm"); d.text((WIDE / 2, HIGH / 2 + 70), f"{now + 1} of {len(names)}", font=small, fill=(150, 155, 170), anchor="mm")
                    elif t > 1 and film: d.text((WIDE / 2, HIGH / 2), "In a fight", font=font, fill=(250, 250, 252), anchor="mm")
                last = (now,)
            run.stdin.write(im.tobytes())
        run.stdin.close(); run.wait()
    print(f"{out}: names until {head:.0f} s, whole {len(mix) / RATE:.0f} s, {len([v for v in live if v[0] >= a])} sounds in the fight, loudest before the limit {peaks.max():.2f}")


if __name__ == "__main__" and sys.argv[1:2] == ["new"] and len(sys.argv) in (3, 6): FIRST[:] = NEW; main(*(sys.argv[2:] if len(sys.argv) == 6 else (None, 0, 0, sys.argv[2])))
elif __name__ == "__main__": main(*sys.argv[1:]) if len(sys.argv) == 5 else sys.exit(__doc__)
