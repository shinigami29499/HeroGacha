"""The faces of the story talk, 1024 each: Assets/UI/Resources/Cards/<hero>/face-<mood>.png.
Usage: talk_faces.py <folder with <hero>-<mood>.png>. The moods and what they mean: Design/story/STORYMODE.md, "The faces"."""
import sys
from pathlib import Path
from PIL import Image
sys.path.insert(0, str(Path(__file__).parent)); import cards

for f in sorted(Path(sys.argv[1]).glob("*-*.png")):
    hero, mood = f.stem.split("-", 1); im = Image.open(f).convert("RGB"); assert im.size == (1024, 1024), (f.name, im.size)
    cards.save(im, cards.ROOT / "Assets/UI/Resources/Cards" / hero / f"face-{mood}.png"); print(hero, mood)
