"""cards.py [folder for a trial]: cuts the drawn pictures of the heroes for the screen, out of Assets/Art/<hero>/ into Assets/UI/Resources/Cards/<hero>/.
The originals are only read. After a change run it again and let Unity import the files; no setup is needed.

  fight.png     all that the fight and the page of the team positions show, one sheet of 1024 x 1024. Its fields are the same for every hero and stand in Hud.cs (Pictures):
                five portraits, five bands with the eyes for the call of the ultimate, the skill as a square (round medal), the ultimate as a small card
  portrait.png  the large card of the hero page
  skill0-3.png  the four skill cards of the hero page, in the order of Kit.skills

A hero without skill cards leaves out portrait and cards: then only fight.png is made. source: another place of the originals than Assets/Art/<hero>.
A new hero: add an entry to HEROES here, run the script, set art and faces in Kit.cs.
Areas are x, y, width, height in pixels of the original, y from the top. An area may reach below the picture: the last line goes on there."""
import sys, uuid
from pathlib import Path
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
OUT = Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT / "Assets/UI/Resources/Cards"
CARD = (18, 0, 1116, 2278)                      # full width of the drawing, a little longer than it is
HEROES = {
    "lin": dict(
        faces=[("portrait", (400, 390, 560, 837)), ("portrait2", (330, 300, 620, 926)), ("portrait3", (230, 340, 620, 926)), ("portrait4", (300, 330, 620, 926)), ("portrait5", (280, 400, 620, 926))],
        eyes=[("portrait", (258, 566, 894, 330)), ("portrait2", (170, 700, 1000, 369)), ("portrait3", (130, 550, 1000, 369)), ("portrait4", (170, 620, 960, 354)), ("portrait5", (170, 740, 960, 354))],
        skill=("dome", (76, 440, 1000, 1000)), ultimate=("dragon", (350, 380, 800, 1190)),
        portrait=("portrait", (0, 0, 1152, 1995)), cards=[("rising", CARD), ("dome", CARD), ("ember", CARD), ("dragon", CARD)]),
    # Until her skills are drawn, everything comes out of the owner's picture: her face, the golden star of her cape for Sanctuary, the lantern for Return to Light.
    "celeste": dict(source="Design/celeste",
        faces=[("owner-picture", (262, 84, 330, 493))], eyes=[("owner-picture", (212, 205, 440, 162))],
        skill=("owner-picture", (520, 436, 170, 170)), ultimate=("owner-picture", (0, 172, 245, 364))),
}
SHEET = 1024
FACE, EYES, SKILL, ULTIMATE = (200, 299), (504, 186), (186, 186), (125, 186)
PORTRAIT, LARGE = (668, 1156), (392, 800)       # about 1.33 times the place on a screen 1080 high; multiples of four, else the PC cannot compress them


def cut(hero, what, size):
    name, (x, y, w, h) = what
    a = np.asarray(Image.open(ROOT / HEROES[hero].get("source", f"Assets/Art/{hero}") / f"{name}.png").convert("RGB")); H, W = a.shape[:2]
    a = np.pad(a, ((max(0, -y), max(0, y + h - H)), (max(0, -x), max(0, x + w - W)), (0, 0)), "edge")
    x, y = max(x, 0), max(y, 0)
    if abs(w / h - size[0] / size[1]) > .01: print(f"  {hero}/{name}: area {w / h:.3f}, field {size[0] / size[1]:.3f}: it will be stretched")
    return Image.fromarray(a[y:y + h, x:x + w]).resize(size, Image.LANCZOS)


def fields():
    """The places on the sheet, x and y of the upper left corner. Pictures.* in Hud.cs says the same."""
    f = {f"face{i}": (2 + i * 204, 2, *FACE) for i in range(5)}
    f |= {f"eyes{i}": (2 + i % 2 * 508, 306 + i // 2 * 190, *EYES) for i in range(5)}
    f["skill"] = (510, 686, *SKILL); f["ultimate"] = (700, 686, *ULTIMATE); return f


META = """fileFormatVersion: 2
guid: {guid}
TextureImporter:
  serializedVersion: 13
  mipmaps:
    mipMapMode: 0
    enableMipMap: 1
    sRGBTexture: 1
  isReadable: 0
  maxTextureSize: 2048
  textureSettings:
    serializedVersion: 2
    filterMode: 2
    aniso: 1
    mipBias: -0.6
    wrapU: 1
    wrapV: 1
    wrapW: 1
  nPOTScale: 0
  compressionQuality: 50
  spriteMode: 0
  alphaUsage: 0
  alphaIsTransparency: 0
  textureType: 0
  textureShape: 1
  platformSettings:
  - serializedVersion: 4
    buildTarget: DefaultTexturePlatform
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: -1
    textureCompression: 2
    compressionQuality: 50
    crunchedCompression: 0
    overridden: 0
  - serializedVersion: 4
    buildTarget: Android
    maxTextureSize: 2048
    resizeAlgorithm: 0
    textureFormat: 49
    textureCompression: 2
    compressionQuality: 100
    crunchedCompression: 0
    overridden: 1
  userData: 
  assetBundleName: 
  assetBundleVariant: 
"""                                             # format 49: ASTC with fields of 5 x 5


def save(im, path):
    path.parent.mkdir(parents=True, exist_ok=True); im.save(path, optimize=True)
    meta = Path(str(path) + ".meta")            # an existing one stays, the scene and Unity know its number
    if not meta.exists(): meta.write_text(META.format(guid=uuid.uuid4().hex), newline="\n")
    w, h = im.size; size = 0
    while True:
        size += -(-w // 5) * -(-h // 5) * 16
        if w == h == 1: break
        w, h = max(1, w // 2), max(1, h // 2)
    print(f"  {path.name:14}{im.size[0]:5} x {im.size[1]:<5}{size / 1048576:.2f} MB on the phone"); return size


if __name__ == "__main__":
    for hero, h in HEROES.items():
        print(hero); sheet = Image.new("RGB", (SHEET, SHEET), (10, 5, 8)); place = fields()
        def put(key, what):
            x, y, w, t = place[key]; one = np.pad(np.asarray(cut(hero, what, (w, t))), ((2, 2), (2, 2), (0, 0)), "edge"); sheet.paste(Image.fromarray(one), (x - 2, y - 2))      # two points of edge, so that no neighbour shines through
        for i in range(5): put(f"face{i}", h["faces"][i % len(h["faces"])]); put(f"eyes{i}", h["eyes"][i % len(h["eyes"])])
        put("skill", h["skill"]); put("ultimate", h["ultimate"]); fight = save(sheet, OUT / hero / "fight.png")
        if "cards" not in h: continue
        page = save(cut(hero, h["portrait"], PORTRAIT), OUT / hero / "portrait.png") + sum(save(cut(hero, c, LARGE), OUT / hero / f"skill{i}.png") for i, c in enumerate(h["cards"]))
        print(f"  in the fight {fight / 1048576:.2f} MB, hero page {page / 1048576:.2f} MB more while it is open")
