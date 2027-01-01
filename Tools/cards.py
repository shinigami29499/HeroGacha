"""cards.py [folder for a trial]: cuts the drawn pictures of the heroes for the screen, out of Assets/Art/<hero>/ into Assets/UI/Resources/Cards/<hero>/.
The originals are only read. After a change run it again and let Unity import the files; no setup is needed.

  fight.png     all that the fight and the page of the team positions show, one sheet of 2048 x 2048. Its fields are written down for a sheet of 1024 points, are the same for every hero and stand in Hud.cs (Pictures):
                five portraits, five bands with the eyes for the call of the ultimate, the skill and the ultimate as squares with the face or the main sign in the middle, the ultimate also as a small card
  portrait.png  the large card of the hero page, in the shape of the hero's card: 5:7 (1336 x 1872); the same for every hero
                Where the card moves (moving.py) it is one moment of the same loop, so both fit over each other
  skill0-3.png  the four skills of the hero page as squares, in the order of Kit.skills; the skill and the ultimate look the same on the tiles of the fight

source: another place of the originals than Assets/Art/<hero>.
A new hero: add an entry to HEROES here, run the script, set art and faces in Kit.cs.
Areas are x, y, width, height, y from the top: for a card in points of 720 x 1008, for a square in points of 512, whatever size the file has; for any other picture in its own pixels.
The large sizes are for the PC (owner, 29 December 2026: the limits for the phone are lifted). Every file has mipmaps, so a lower graphics level can leave out the largest one (globalTextureMipmapLimit) and has the lighter picture without a second file. An area may reach below the picture: the last line goes on there."""
import sys, uuid
from pathlib import Path
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
OUT = Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT / "Assets/UI/Resources/Cards"
# Since 29 December 2026 the head of every new card sits on the same mark (Design/cards/RULE.md), so the same two areas serve every hero.
MARK_FACE, MARK_EYES = ("card", (257, 128, 206, 308)), ("card", (220, 212, 280, 103))
def head(x, y, d):
    """The face alone for the small cards (owner, 31 December 2026: every face the same share of its card). x, y: between the eyes; d: from there down to the chin; in points of the 720 x 1008 card."""
    h = 3.2 * d; w = h * 206 / 308
    return ("card", (round(x - w / 2), round(y - .45 * h), round(w), round(h)))


HEROES = {
    "lin": dict(          # her 5:7 card ("card"), 720 x 1008: one face and one band of the eyes for all five places
        faces=[head(352, 268, 100)], eyes=[MARK_EYES], portrait=("card", (0, 0, 720, 1008)), shape=(1336, 1872),
        cards=[("rising-square", (0, 0, 512, 512)), ("dome-square", (0, 0, 512, 512)), ("ember-square", (0, 0, 512, 512)), ("dragon-square", (0, 0, 512, 512))], ultimate=("dragon-square", (168, 0, 344, 512))),
    "lielle": dict(       # her 5:7 card, as Lin's
        faces=[head(354, 264, 82)], eyes=[MARK_EYES], portrait=("card", (0, 0, 720, 1008)), shape=(1336, 1872),
        cards=[("water-square", (0, 0, 512, 512)), ("current-square", (0, 0, 512, 512)), ("trust-square", (0, 0, 512, 512)), ("smile-square", (0, 0, 512, 512))], ultimate=("smile-square", (84, 0, 344, 512))),
    "tansy": dict(faces=[head(352, 262, 80)], eyes=[MARK_EYES], portrait=("card", (0, 0, 720, 1008)), shape=(1336, 1872),
        cards=[("remedy-square", (0, 0, 512, 512)), ("cover-square", (0, 0, 512, 512)), ("belt-square", (0, 0, 512, 512)), ("hand-square", (0, 0, 512, 512))], ultimate=("hand-square", (84, 0, 344, 512))),
    "severine": dict(faces=[head(338, 260, 82)], eyes=[MARK_EYES], portrait=("card", (0, 0, 720, 1008)), shape=(1336, 1872),
        cards=[("answer-square", (0, 0, 512, 512)), ("closer-square", (0, 0, 512, 512)), ("lesson-square", (0, 0, 512, 512)), ("cut-square", (0, 0, 512, 512))], ultimate=("cut-square", (84, 0, 344, 512))),
    # Takes Severine's place. Until her own skill pictures are painted the squares are Severine's.
    "amarante": dict(faces=[head(360, 263, 56)], eyes=[MARK_EYES], portrait=("card", (0, 0, 720, 1008)), shape=(1336, 1872),
        cards=[("../severine/answer-square", (0, 0, 512, 512)), ("../severine/closer-square", (0, 0, 512, 512)), ("../severine/lesson-square", (0, 0, 512, 512)), ("../severine/cut-square", (0, 0, 512, 512))], ultimate=("../severine/cut-square", (84, 0, 344, 512))),
    "reinhart": dict(faces=[head(360, 263, 60)], eyes=[MARK_EYES], portrait=("card", (0, 0, 720, 1008)), shape=(1336, 1872),
        cards=[("rim-square", (0, 0, 512, 512)), ("wall-square", (0, 0, 512, 512)), ("oath-square", (0, 0, 512, 512)), ("unbroken-square", (0, 0, 512, 512))], ultimate=("unbroken-square", (84, 0, 344, 512))),
    "suyin": dict(faces=[head(360, 264, 88)], eyes=[MARK_EYES], portrait=("card", (0, 0, 720, 1008)), shape=(1336, 1872),
        cards=[("measured-square", (0, 0, 512, 512)), ("draw-square", (0, 0, 512, 512)), ("unwatched-square", (0, 0, 512, 512)), ("crossings-square", (0, 0, 512, 512))], ultimate=("crossings-square", (84, 0, 344, 512))),
    # No skill pictures yet: their places on the sheet stay dark.
    "celestia": dict(faces=[head(415, 263, 55)], eyes=[("card", (275, 212, 280, 103))], portrait=("card", (0, 0, 720, 1008)), shape=(1336, 1872), cards=[]),
    "anselm": dict(faces=[head(360, 263, 58)], eyes=[MARK_EYES], portrait=("card", (0, 0, 720, 1008)), shape=(1336, 1872), cards=[]),
    # Takes Nashira's place. Until her own skill pictures (fire) are painted the squares are Nashira's.
    "solenne": dict(faces=[head(394, 263, 58)], eyes=[("card", (254, 212, 280, 103))], portrait=("card", (0, 0, 720, 1008)), shape=(1336, 1872),
        cards=[("../nashira/rain-square", (0, 0, 512, 512)), ("../nashira/darkstar-square", (0, 0, 512, 512)), ("../nashira/reach-square", (0, 0, 512, 512)), ("../nashira/nightfall-square", (0, 0, 512, 512))], ultimate=("../nashira/nightfall-square", (84, 0, 344, 512))),
    "nashira": dict(faces=[head(360, 265, 66)], eyes=[MARK_EYES], portrait=("card", (0, 0, 720, 1008)), shape=(1336, 1872),
        cards=[("rain-square", (0, 0, 512, 512)), ("darkstar-square", (0, 0, 512, 512)), ("reach-square", (0, 0, 512, 512)), ("nightfall-square", (0, 0, 512, 512))], ultimate=("nightfall-square", (84, 0, 344, 512))),
    "isveig": dict(faces=[head(360, 263, 57)], eyes=[MARK_EYES], portrait=("card", (0, 0, 720, 1008)), shape=(1336, 1872),
        cards=[("frostbite-square", (0, 0, 512, 512)), ("haul-square", (0, 0, 512, 512)), ("shatter-square", (0, 0, 512, 512)), ("ring-square", (0, 0, 512, 512))], ultimate=("ring-square", (84, 0, 344, 512))),
}
SHEET, SHARP = 1024, 2          # the points of the sheet, and how many pixels each point has
FACE, EYES, SKILL, ULTIMATE = (200, 299), (504, 186), (186, 186), (125, 186)
PORTRAIT, SQUARE = (668, 1156), 1024          # multiples of four, else the PC cannot compress them; a square that was painted smaller stays as it is


def cut(hero, what, size):
    name, (x, y, w, h) = what
    a = np.asarray(Image.open(ROOT / HEROES[hero].get("source", f"Assets/Art/{hero}") / f"{name}.png").convert("RGB")); H, W = a.shape[:2]
    k, v = (W / 720, H / 1008) if name == "card" else (W / 512, H / 512) if name.endswith("-square") else (1, 1); x, y, w, h = x * k, y * v, w * k, h * v; up, down, left, right = (int(np.ceil(max(0, e))) for e in (-y, y + h - H, -x, x + w - W))
    a = np.pad(a, ((up, down), (left, right), (0, 0)), "edge"); x += left; y += up
    if abs(w / h - size[0] / size[1]) > .01: print(f"  {hero}/{name}: area {w / h:.3f}, field {size[0] / size[1]:.3f}: it will be stretched")
    return Image.fromarray(a).resize(size, Image.LANCZOS, box=(x, y, x + w, y + h))


def own(hero, name):
    return min(SQUARE, Image.open(ROOT / HEROES[hero].get("source", f"Assets/Art/{hero}") / f"{name}.png").width)


def fields():
    """The places on the sheet, x and y of the upper left corner. Pictures.* in Hud.cs says the same."""
    f = {f"face{i}": (2 + i * 204, 2, *FACE) for i in range(5)}
    f |= {f"eyes{i}": (2 + i % 2 * 508, 306 + i // 2 * 190, *EYES) for i in range(5)}
    f["skill"] = (510, 686, *SKILL); f["ultimate"] = (700, 686, *ULTIMATE); f["great"] = (829, 686, *SKILL); return f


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
    path.parent.mkdir(parents=True, exist_ok=True); im.save(path)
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
        print(hero); sheet = Image.new("RGB", (SHEET * SHARP, SHEET * SHARP), (10, 5, 8)); place = fields()
        def put(key, what):
            x, y, w, t = (v * SHARP for v in place[key]); e = 2 * SHARP; one = np.pad(np.asarray(cut(hero, what, (w, t))), ((e, e), (e, e), (0, 0)), "edge"); sheet.paste(Image.fromarray(one), (x - e, y - e))      # two points of edge, so that no neighbour shines through
        for i in range(5): put(f"face{i}", h["faces"][i % len(h["faces"])]); put(f"eyes{i}", h["eyes"][i % len(h["eyes"])])
        if h["cards"]: put("skill", h["cards"][1]); put("ultimate", h["ultimate"]); put("great", h["cards"][3])
        fight = save(sheet, OUT / hero / "fight.png")
        page = save(cut(hero, h["portrait"], h.get("shape", PORTRAIT)), OUT / hero / "portrait.png") + sum(save(cut(hero, c, (own(hero, c[0]),) * 2), OUT / hero / f"skill{i}.png") for i, c in enumerate(h["cards"]))
        print(f"  in the fight {fight / 1048576:.2f} MB, hero page {page / 1048576:.2f} MB more while it is open")
