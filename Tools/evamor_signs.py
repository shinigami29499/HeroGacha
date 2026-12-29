"""Evamor's skill squares, 1024 each: Assets/UI/Resources/Cards/evamor/<key>.png. One picture for each skill, by its own key, because five kits share them (two sisters, wolf, angel with spear, angel with bow).
Usage: evamor_signs.py <folder with <key>.png>. The painted originals and how they are made: Design/cards/RULE.md, point 9."""
import sys
from pathlib import Path
from PIL import Image
sys.path.insert(0, str(Path(__file__).parent)); import cards

NAMES = dict(breath="Shared Breath", arrow="Follow My Arrow", slip="Slip Away", call="Call Her Down", step="Unseen Step", turned="Turned Blade", veil="Black Veil", trail="Red Trail", smoke="Made of Smoke", fang="Black Fang",
    night="Moonless Night", howl="Howl of Grief", descent="Descent", guard="Guarding Light", far="Far Light", wings="Under Her Wings", star="Falling Star", steady="Steady Shield", aim="Long Aim", twinsoul="the class Twinsoul")
for key, name in NAMES.items():
    f = Path(sys.argv[1]) / f"{key}.png"
    if not f.exists(): print("missing", key, name); continue
    im = Image.open(f).convert("RGB"); assert im.size == (1024, 1024), (key, im.size); cards.save(im, cards.ROOT / "Assets/UI/Resources/Cards/evamor" / f"{key}.png")
