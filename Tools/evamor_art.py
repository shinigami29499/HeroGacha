"""evamor_art.py: Evamor's pictures for the game, cut from her card (1336 x 1872, areas in points of 720 x 1008, both sisters on it). The card is the design lead's (Design/cards/TWINS.md, both heads round the mark). Her skill squares come from evamor_signs.py.
Two bodies: the fight sheet has three faces and three bands of eyes, both sisters (0), Eva (1), Mor (2); Hud reads them by the name of who is meant (HudParts.cs, Whom_)."""
import sys, uuid
from pathlib import Path
from PIL import Image
sys.path.insert(0, str(Path(__file__).parent)); import cards
CARD = Path(sys.argv[1]) if len(sys.argv) > 1 else cards.ROOT / "Assets/Art/evamor/card.png"
OUT = cards.ROOT / "Assets/UI/Resources/Cards/evamor"; im = Image.open(CARD).convert("RGB"); K, V = im.width / 720, im.height / 1008; assert abs(K / V - 1) < .002; N = cards.SHARP
def cut(x, y, w, h, size): return im.resize(size, Image.LANCZOS, box=(x * K, y * V, (x + w) * K, (y + h) * V))
def pair(a, b, size, low):          # low: one above the other, else side by side
    W, H = size; out = Image.new("RGB", size)
    if low: out.paste(cut(*a, (W, H // 2)), (0, 0)); out.paste(cut(*b, (W, H - H // 2)), (0, H // 2))
    else: out.paste(cut(*a, (W // 2, H)), (0, 0)); out.paste(cut(*b, (W - W // 2, H)), (W // 2, 0))
    return out
EVA, MOR = (459, 308), (324, 323); NEAR = .58          # the middle of the face; how much of the old, larger heads these are (owner's card of 1 January 2027: Mor white, Eva black)
def round_(c, w, h, up=0): w, h, up = w * NEAR, h * NEAR, up * NEAR; return (c[0] - w / 2, c[1] - h / 2 - up, w, h)
F, E, SKILL, ULTIMATE = (tuple(v * N for v in s) for s in (cards.FACE, cards.EYES, cards.SKILL, cards.ULTIMATE)); places = cards.fields(); sheet = Image.new("RGB", (1024 * N, 1024 * N), (10, 5, 8)); S = cards.SQUARE
faces = [pair(round_(EVA, 204, 152), round_(MOR, 204, 152), F, True), cut(*round_(EVA, 178, 266, -28), F), cut(*round_(MOR, 178, 266, -28), F)]
eyes = [pair(round_(EVA, 146, 108), round_(MOR, 146, 108), E, False), cut(*round_(EVA, 250, 92), E), cut(*round_(MOR, 250, 92), E)]
call, veil = (Image.open(OUT / f"{n}.png").convert("RGB") for n in ("call", "veil"))          # the two ultimates of the sisters; all her squares: evamor_signs.py, which runs first
def put(p, key):
    x, y, w, h = (v * N for v in places[key]); e = 2 * N; sheet.paste(p.resize((w + 2 * e, h + 2 * e), Image.LANCZOS), (x - e, y - e)); sheet.paste(p, (x, y))
for i in range(5): put(faces[i if i < 3 else 0], f"face{i}"); put(eyes[i if i < 3 else 0], f"eyes{i}")
put(call.resize(SKILL, Image.LANCZOS), "skill"); put(veil.resize(SKILL, Image.LANCZOS), "great"); put(veil.resize(ULTIMATE, Image.LANCZOS, box=tuple(veil.width * v for v in (84 / 512, 0, 428 / 512, 1))), "ultimate")
OUT.mkdir(exist_ok=True); cards.save(sheet, OUT / "fight.png"); cards.save(im.resize((1336, 1872), Image.LANCZOS), OUT / "portrait.png")
row = Image.new("RGB", (1536, 512))          # three small square heads; the middle one stands for the hero
row.paste(cut(*round_(EVA, 200, 200, 10), (512, 512)), (0, 0)); row.paste(pair(round_(EVA, 100, 200), round_(MOR, 100, 200), (512, 512), False), (512, 0)); row.paste(cut(*round_(MOR, 200, 200, 10), (512, 512)), (1024, 0)); cards.save(row, OUT / "faces.png")
for n, c in (("eva", EVA), ("mor", MOR)): cards.save(cut(*round_(c, 200, 200, 10), (512, 512)), OUT / f"{n}.png")          # each sister alone
