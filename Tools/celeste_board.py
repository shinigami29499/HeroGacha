"""celeste_board.py: puts the pictures of make_celeste.py beside the sheet, for the owner.
python Tools/celeste_board.py model-sheet.png pictures out.png"""
import sys
from PIL import Image, ImageDraw, ImageFont
sheet, folder, out = sys.argv[1:4]; sheet = Image.open(sheet).convert("RGB"); f = lambda n: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", n)
METRE = 1 / .001413; H = 620; tall = 2.13; k = H / tall; SOLES = 1428
def crop(mid, left, right):
    """A figure of the sheet at the size of our pictures: 2.13 m high, .93 m in the middle."""
    y = SOLES - .93 * METRE; b = (mid + left * METRE, y - tall / 2 * METRE, mid + right * METRE, y + tall / 2 * METRE); return sheet.crop([round(v) for v in b]).resize((round((right - left) * k), H), 1)
def own(name, left, right, centre=0, high=tall):
    im = Image.open(f"{folder}/{name}.png").convert("RGB"); q = im.height / high; m = im.width / 2 - centre * q; im = im.crop((round(m + left * q), 0, round(m + right * q), im.height)); return im.resize((round((right - left) * k * tall / high), H), 1)
rows = [("The sheet", [crop(423, -.55, .55), crop(1132, -.40, .62), crop(1845, -.55, .55), crop(2491, -.2, .2)]),
        ("Grown, for close-ups", [own("grown-front", -.55, .55, .12), own("grown-side", -.40, .62, .05), own("grown-back", -.55, .55, .12), own("grown-front", .66, 1.06, .12)]),
        ("Small, for the fight", [own("small-front", -.5, .92, .12, 1.86), own("small-side", -.40, .60, .05, 1.86), own("small-back", -.55, .55, .12, 1.86)]),
        ("From the camera of the game", [Image.open(f"{folder}/{n}.png").convert("RGB").crop((190, 0, 840, 1000)).resize((round(650 * H / 1000), H), 1) for n in ("game", "game-turned")] + [Image.open(f"{folder}/game-real.png").convert("RGB")])]
gap, head = 10, 40; wide = [sum(i.width for i in r) + gap * (len(r) - 1) for _, r in rows]; W = max(wide[0], wide[1]) + max(wide[2], wide[3]) + 50; im = Image.new("RGB", (W, 2 * (H + head) + 10), "#20242c"); d = ImageDraw.Draw(im)
for n, (title, r) in enumerate(rows):
    x = 10 if n < 2 else max(wide[0], wide[1]) + 40; y = n % 2 * (H + head); d.text((x, y + 4), title, "white", f(22))
    for i in r: im.paste(i, (x, y + head)); x += i.width + gap
im.save(out)
