"""evamor_art.py: Evamor's pictures for the game, cut from her card (720 x 1008, both sisters on it). Until the design lead's finished set is there: then change CARD and the areas, or replace the files.
Two bodies: the fight sheet has three faces and three bands of eyes, both sisters (0), Eva (1), Mor (2); Hud reads them by the name of who is meant (HudParts.cs, Whom_)."""
import sys, uuid
from pathlib import Path
from PIL import Image
sys.path.insert(0, str(Path(__file__).parent)); import cards
CARD = Path(sys.argv[1]) if len(sys.argv) > 1 else Path("D:/AnimeArt/HeroGacha/cards-redraw-2026-12-29/card-evamor.png")
OUT = cards.ROOT / "Assets/UI/Resources/Cards/evamor"; im = Image.open(CARD).convert("RGB"); assert im.size == (720, 1008)
def cut(x, y, w, h, size): return im.crop((x, y, x + w, y + h)).resize(size, Image.LANCZOS)
def pair(a, b, size, low):          # low: one above the other, else side by side
    W, H = size; out = Image.new("RGB", size)
    if low: out.paste(cut(*a, (W, H // 2)), (0, 0)); out.paste(cut(*b, (W, H - H // 2)), (0, H // 2))
    else: out.paste(cut(*a, (W // 2, H)), (0, 0)); out.paste(cut(*b, (W - W // 2, H)), (W // 2, 0))
    return out
EVA, MOR = (507, 188), (244, 238)          # the middle of the face
def round_(c, w, h, up=0): return (round(c[0] - w / 2), round(c[1] - h / 2 - up), round(w), round(h))
F, E = cards.FACE, cards.EYES; places = cards.fields(); sheet = Image.new("RGB", (1024, 1024), (10, 5, 8))
faces = [pair(round_(EVA, 204, 152), round_(MOR, 204, 152), F, True), cut(*round_(EVA, 178, 266, -28), F), cut(*round_(MOR, 178, 266, -28), F)]
eyes = [pair(round_(EVA, 146, 108), round_(MOR, 146, 108), E, False), cut(*round_(EVA, 250, 92), E), cut(*round_(MOR, 250, 92), E)]
skills = [cut(*a, (512, 512)) for a in ((110, 402, 212, 212), (0, 62, 214, 214), (506, 600, 214, 214), (140, 30, 480, 480))]          # in the order of Kit.pair: Eva's ring, Mor's bow, Eva's blade, both sisters
def put(p, key):
    x, y, w, h = places[key]; sheet.paste(p.resize((w + 4, h + 4), Image.LANCZOS), (x - 2, y - 2)); sheet.paste(p, (x, y))
for i in range(5): put(faces[i if i < 3 else 0], f"face{i}"); put(eyes[i if i < 3 else 0], f"eyes{i}")
put(skills[1].resize(cards.SKILL, Image.LANCZOS), "skill"); put(skills[3].resize(cards.SKILL, Image.LANCZOS), "great"); put(cut(210, 30, 323, 480, cards.ULTIMATE), "ultimate")
OUT.mkdir(exist_ok=True); cards.save(sheet, OUT / "fight.png"); cards.save(im.resize((668, 936), Image.LANCZOS), OUT / "portrait.png")
for i, p in enumerate(skills): cards.save(p, OUT / f"skill{i}.png")
row = Image.new("RGB", (768, 256))          # three small square heads; the middle one stands for the hero
row.paste(cut(*round_(EVA, 200, 200), (256, 256)), (0, 0)); row.paste(pair(round_(EVA, 100, 200), round_(MOR, 100, 200), (256, 256), False), (256, 0)); row.paste(cut(*round_(MOR, 200, 200), (256, 256)), (512, 0)); cards.save(row, OUT / "faces.png")
