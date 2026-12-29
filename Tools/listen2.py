"""Clips for the owner's ears: old, then new. Pictures only name what is heard.
  listen2.py effects <folder of the old wav> <out.mp4> <sound>...      each sound: twice as it was, twice as it is now, at its loudness in the game
  listen2.py new <out.mp4> <sound>...                          sounds that have no old version; Tick and DrawCard ten times in a row, as in the game
  listen2.py music <out.mp4> <title>=<wav>[:<from>-<to>]...            pieces one after the other
Python: see Tools/hear.py."""
import subprocess, sys, tempfile
from pathlib import Path
import numpy as np, soundfile as sf
from PIL import Image, ImageDraw, ImageFont
from scipy.signal import resample_poly
sys.dont_write_bytecode = True
from hear import ROOT, SOUNDS, levels
from listen import FIRST, NEW

RATE = 48000
DRAW = [("DrawWait", "Recruiting: a light floats"), ("DrawGather", "Recruiting: it gathers"), ("DrawCommon", "Recruiting: common"), ("DrawRare", "Recruiting: rare"), ("DrawGreat", "Recruiting: great"), ("DrawCard", "Recruiting: a card is turned"),
        ("Tap", "Menu: a light tap"), ("Tick", "Menu: a number counts up"), ("PageOpen", "Menu: a page opens"), ("PageBack", "Menu: a page goes back"), ("HeroLift", "Team: a hero is picked up"), ("HeroSet", "Team: the hero is set down"), ("NoPlace", "Team: does not go there")]
EVAMOR = [("EvaBlade", "Eva: two swords"), ("EvaDash", "Eva: a dash, unseen"), ("EvaParry", "Eva: she turns a blow away"), ("EvaWeak", "Eva: the weak point"),
          ("EvaDoom", "Eva: Black Veil"), ("MorShot", "Mor: an arrow leaves"), ("MorHit", "Mor: it lands"), ("MorMark", "Mor: the arrow that marks"),
          ("MorAway", "Mor: she slips away"), ("MorVolley", "Mor: a volley"), ("MorVeil", "Mor: black smoke"), ("MorDark", "Mor: Call Her Down"),
          ("WolfForm", "Mor becomes the wolf"), ("WolfBite", "Wolf: teeth and claws"), ("WolfMaul", "Wolf: thrown to the ground"), ("WolfSmoke", "Wolf: gone in smoke"),
          ("WolfRend", "Wolf: Night Hunt"), ("WolfHowl", "Wolf: the howl"), ("AngelLeap", "Eva becomes the angel"), ("AngelSlam", "Angel: she comes down"),
          ("AngelSpear", "Angel: the spear"), ("AngelBash", "Angel: the shield"), ("AngelCone", "Angel: a wide blow"), ("AngelSwap", "Angel: spear to bow"),
          ("AngelShot", "Angel: an arrow leaves"), ("AngelHit", "Angel: it lands"), ("AngelBeam", "Angel: arrow of light"), ("AngelRain", "Angel: arrows rain down"),
          ("AngelHeaven", "Angel: Under Her Wings"), ("AngelFall", "Angel: the spear from heaven")]
FONT = str(ROOT / "Assets/UI/Fonts/Roboto-Bold.ttf")


def wav(path):
    x, rate = sf.read(str(path), always_2d=True); x = np.repeat(x, 2, 1) if x.shape[1] == 1 else x
    return x if rate == RATE else resample_poly(x, RATE, rate, axis=0)


def card(title, line, color, path):
    im = Image.new("RGB", (1280, 720), (18, 20, 30)); d = ImageDraw.Draw(im); big, small = ImageFont.truetype(FONT, 60), ImageFont.truetype(FONT, 44)
    d.text((640, 310), title, font=big, fill=(240, 236, 226), anchor="mm"); d.text((640, 410), line, font=small, fill=color, anchor="mm"); im.save(path)


def film(parts, out):
    """parts: (title, line, colour, sound)"""
    with tempfile.TemporaryDirectory() as tmp:
        tmp = Path(tmp); rows = []
        for i, (title, line, color, x) in enumerate(parts): card(title, line, color, tmp / f"{i}.png"); rows += [f"file '{i}.png'", f"duration {len(x) / RATE:.4f}"]
        (tmp / "list.txt").write_text("\n".join(rows + [f"file '{len(parts) - 1}.png'"])); sf.write(str(tmp / "a.wav"), np.concatenate([p[3] for p in parts]), RATE)
        subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "concat", "-i", str(tmp / "list.txt"), "-i", str(tmp / "a.wav"), "-vf", "fps=10,format=yuv420p", "-c:v", "libx264", "-crf", "24", "-c:a", "aac", "-b:a", "192k", "-shortest", "-movflags", "+faststart", str(out)], check=True)
    print(f"{out}: {sum(len(p[3]) for p in parts) / RATE:.0f} s")


if __name__ == "__main__":
    what, *rest = sys.argv[1:] or [""]; Path(rest[1 if what == "effects" else 0]).parent.mkdir(parents=True, exist_ok=True)
    if what == "effects":
        names, at, parts = dict(FIRST + NEW + DRAW + EVAMOR), levels(), []
        for cue in rest[2:]:
            for folder, line, color in ((Path(rest[0]), "before", (190, 150, 120)), (SOUNDS, "now", (150, 210, 160))):
                files = sorted(folder.glob(f"{cue}-*.wav"))[:2]; row = [np.zeros((int(.15 * RATE), 2))]
                for f in files if len(files) > 1 else files * (1 if len(wav(files[0])) > RATE else 2): x = wav(f) * 10 ** (max(at[cue], -10) / 20) * 1.05; row += [x, np.zeros((max(int(.12 * RATE), int(.55 * RATE) - len(x)), 2))]
                parts.append((names[cue], line, color, np.concatenate(row + [np.zeros((int(.2 * RATE), 2))])))
        film(parts, rest[1])
    elif what == "new":
        names, at, parts = dict(FIRST + NEW + DRAW + EVAMOR), levels(), []; pace = {"Tick": .05, "DrawCard": .22, "WolfRend": .14}
        for cue in rest[1:]:
            files = sorted(SOUNDS.glob(f"{cue}-*.wav")); many = 10 if cue in pace else max(2, min(3, len(files))) if len(wav(files[0])) < RATE else 1; row = np.zeros((int(5.5 * RATE), 2)); t = .3
            for i in range(many): x = wav(files[(i * 3) % len(files) if cue in pace else i % len(files)]) * 10 ** ((max(at[cue], -14) - min(6, 2 * i if cue in pace else 0)) / 20) * 1.05; k = int(t * RATE); row[k:k + len(x)] += x; end = k + len(x); t += pace.get(cue, .6)
            parts.append((names[cue], "", (150, 210, 160), row[:end + RATE // 2]))
        film(parts, rest[0])
    elif what == "music":
        parts = []
        for item in rest[1:]:
            title, path = item.split("="); a, b = 0, None
            if path.count(":") > 1: path, span = path.rsplit(":", 1); a, b = map(float, span.split("-"))
            x = wav(path)[int(a * RATE):int(b * RATE) if b else None].copy(); n = int(1.5 * RATE); x[-n:] *= np.linspace(1, 0, n)[:, None]; name, _, line = title.partition("/"); parts.append((name, line, (200, 190, 150), np.concatenate([x, np.zeros((RATE // 2, 2))])))
        film(parts, rest[0])
    else: sys.exit(__doc__)
