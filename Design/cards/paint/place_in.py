"""Puts a chosen place picture into the game: middle crop to 2048 x 944, and the import settings of the court (from main: no mipmaps, ASTC 5x5) under a new id.
Run from cards-xl: python place_in.py <out picture> <name>"""
import re, subprocess, sys, uuid
from pathlib import Path
from PIL import Image
tree = Path("E:/Project/HeroGacha/.claude/worktrees/design-lead-4"); places = tree / "Assets/UI/Resources/Places"
img = Image.open(sys.argv[1]).convert("RGB"); w, h = img.size; k = max(2048 / w, 944 / h)
img = img.resize((round(w * k), round(h * k)), 1); w, h = img.size; x, y = (w - 2048) // 2, (h - 944) // 2
img.crop((x, y, x + 2048, y + 944)).save(places / f"{sys.argv[2]}.png", optimize=True)
meta = places / f"{sys.argv[2]}.png.meta"
if not meta.exists():
    court = subprocess.run(["git", "-C", str(tree), "show", "origin/main:Assets/UI/Resources/Places/court.png.meta"], capture_output=True, text=True, check=True).stdout
    assert "enableMipMap: 0" in court and "textureFormat: 49" in court
    meta.write_text(re.sub(r"guid: \w+", "guid: " + uuid.uuid4().hex, court), newline="\n")
print(places / f"{sys.argv[2]}.png")
