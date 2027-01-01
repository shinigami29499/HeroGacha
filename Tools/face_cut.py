"""The story faces cut free of their ground, every hero's face the same size and at the same height (owner, 31 December 2026).
Nothing is painted: the flat ground is made see-through, the drawing is only scaled and moved, and where the drawing itself ends inside the new picture its edge fades out.
Usage: face_cut.py. Reads the face pictures as they are in Git at FROM (they still have their grounds), writes face-<mood>.png and faces.png. Evamor's faces fill their picture with no ground and stay as they are."""
import io, re, subprocess, sys, uuid
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parent.parent
FROM = "4565e896"          # the last commit with the grounds
# Per hero, in points of the 1024 picture: between the eyes, and the size of the face (half of eye distance plus half of eyes to chin). Then how far a colour may lie from the ground and still be ground.
HEROES = {"lin": (512, 479, 239, 36), "lielle": (512, 454, 160, 13), "tansy": (512, 506, 196, 28), "reinhart": (510, 480, 167, 30), "suyin": (514, 480, 267, 30), "amarante": None, "solenne": None, "celestia": None, "anselm": None}
SEEDS = { "suyin": ((8, 880, 60, 960),)}
# The underside of Suyin's hat is nearly the green of her ground.
KEEP = {"suyin": [(0, 395), (170, 300), (430, 140), (720, 97), (800, 100), (1024, 300), (1024, 430), (900, 520), (770, 590), (690, 590), (350, 742), (200, 772), (0, 783)]}
SHEET = {"lin": ("angry", "calm", "soft"), "lielle": ("glad", "calm", "sly"), "tansy": ("glad", "calm", "worried"), "reinhart": ("glad", "calm", "worried"), "suyin": ("glad", "calm", "worried"), "amarante": ("glad", "calm", "worried"), "solenne": ("glad", "calm", "worried"), "celestia": ("glad", "calm", "worried"), "anselm": ("glad", "calm", "worried")}
SIZE, EYES, FADE = 195, (512, 500), 40          # the size every face gets, where its eyes come to lie, and the width of the fade at a drawing's own edge


NEWER = {"lin": "e232c4b0", "tansy": "93b7b840", "lielle": "93c57cb5"}          # pictures cut again from a new card after FROM


def old(path, hero):
    return Image.open(io.BytesIO(subprocess.check_output(["git", "cat-file", "--filters", f"{NEWER.get(hero, FROM)}:{path}"], cwd=ROOT))).convert("RGB")


def flood(open_):
    """What of open_ hangs together with the border."""
    m = Image.fromarray(np.pad(open_, 1, constant_values=True).astype(np.uint8) * 255).copy()
    ImageDraw.floodfill(m, (0, 0), 128)
    return np.asarray(m)[1:-1, 1:-1] == 128


def cut(im, far, more):
    a = np.asarray(im, np.float32); h, w, _ = a.shape
    y, x = np.mgrid[0:h, 0:w].astype(np.float32); x /= w; y /= h
    terms = np.stack([np.ones_like(x), x, y, x * x, x * y, y * y, x ** 3, y ** 3], -1)
    ground = np.zeros((h, w), bool); ground[:90, :90] = ground[:90, -90:] = True          # the upper corners, without what stands there
    mid = np.median(a[ground], 0); ground &= np.linalg.norm(a - mid, axis=-1) < 30
    for x0, y0, x1, y1 in more:          # ground seen lower down, where the fit of the corners alone would not reach
        ground[y0:y1, x0:x1] = True
    for _ in range(12):
        fit = np.stack([np.linalg.lstsq(terms[ground][::7], a[..., c][ground][::7], rcond=None)[0] for c in range(3)], -1)
        d = np.linalg.norm(a - terms @ fit, axis=-1)
        ground = flood(d < far)
    # Gaps shut in by hair: small fields that are the ground's colour closely.
    shut = Image.fromarray(((d < min(far * .4, 12)) & ~ground).astype(np.uint8) * 255).copy()
    px = np.asarray(shut)
    for row, col in zip(*np.nonzero(px[::6, ::6])):
        at = (int(col) * 6, int(row) * 6)
        if shut.getpixel(at) != 255:
            continue
        ImageDraw.floodfill(shut, at, 128); field = np.asarray(shut) == 128
        if field.sum() > 900:          # smaller ones may be light in the hair, which is part of the drawing
            ground |= field
        shut.paste(0, mask=Image.fromarray(field.astype(np.uint8) * 255))
    alpha = Image.fromarray((~ground).astype(np.uint8) * 255).filter(ImageFilter.MinFilter(3)).filter(ImageFilter.GaussianBlur(.8))
    return np.asarray(alpha, np.float32) / 255


# Heroes whose owner's drawing is see-through by itself: nothing to find, the face is taken from the drawing. File, between the eyes and the size of the face in its pixels.
DRAWN = {"lin": ("lin-owner-2027-01-01", 483, 406, 129), "lielle": ("lielle-owner-2027-01-01b", 612, 428, 85), "tansy": ("tansy-owner-2027-01-01", 432, 252, 80), "reinhart": ("reinhart-owner-2027-01-01", 602, 267, 75), "suyin": ("suyin-owner-2027-01-01", 617, 295, 125), "amarante": ("redblade-owner-2027-01-01", 237, 171, 53), "solenne": ("mage-owner-2027-01-01/card-clean.png", 677, 216, 72), "celestia": ("celestia-owner-2027-01-01/card-clean.png", 711, 457, 86), "anselm": ("knight-owner-2027-01-01/card-clean.png", 427, 119, 54)}
WORK = Path("D:/AnimeArt/HeroGacha/work")


def placed(out, ex, ey, size):
    """Scaled and moved so that the face has the size and place of every face; the edges of the new picture fade."""
    s = SIZE / size
    out = out.convert("RGBa").transform((1024, 1024), Image.AFFINE, (1 / s, 0, ex - EYES[0] / s, 0, 1 / s, ey - EYES[1] / s), Image.BICUBIC).convert("RGBA")
    ramp = np.clip(np.minimum(np.arange(1024), 1023 - np.arange(1024)) / FADE, 0, 1)
    out.putalpha(Image.fromarray((np.asarray(out)[..., 3] * ramp[None, :] * ramp[:, None]).astype(np.uint8)))
    return out


def face(im, hero):
    ex, ey, size, far = HEROES[hero]
    alpha = cut(im, far, SEEDS.get(hero, ()))
    if hero in KEEP:          # drawing whose colour is too near the ground to be told from it
        keep_ = Image.new("L", im.size); ImageDraw.Draw(keep_).polygon(KEEP[hero], 255); alpha = np.maximum(alpha, np.asarray(keep_.filter(ImageFilter.GaussianBlur(.8)), np.float32) / 255)
    ramp = np.clip(np.minimum(np.arange(1024), 1023 - np.arange(1024)) / FADE, 0, 1)
    alpha *= ramp[None, :] * ramp[:, None]
    out = im.convert("RGBA"); out.putalpha(Image.fromarray((alpha * 255).astype(np.uint8)))
    s = SIZE / size
    return out.transform((1024, 1024), Image.AFFINE, (1 / s, 0, ex - EYES[0] / s, 0, 1 / s, ey - EYES[1] / s), Image.BICUBIC)


def keep(im, path):
    im.save(ROOT / path, optimize=True)
    meta = ROOT / (path + ".meta")
    if not meta.exists():          # a new hero: the settings of a face that is there, with a number of its own
        meta.write_bytes(re.sub(rb"guid: \w+", b"guid: " + uuid.uuid4().hex.encode(), (ROOT / "Assets/UI/Resources/Cards/reinhart/face-calm.png.meta").read_bytes()))
    meta.write_bytes(meta.read_bytes().replace(b"alphaIsTransparency: 0", b"alphaIsTransparency: 1").replace(b"alphaUsage: 0", b"alphaUsage: 1"))


for hero in sys.argv[1:] or HEROES:
    there = f"Assets/UI/Resources/Cards/{hero}"
    names = subprocess.check_output(["git", "ls-tree", "--name-only", NEWER.get(hero, FROM), there + "/"], cwd=ROOT, text=True).split() or [f"{there}/face-{m}.png" for m in SHEET[hero]]
    made = {}
    for path in names:
        stem = Path(path).stem
        if path.endswith(".png") and stem.startswith("face-"):
            if hero in DRAWN:
                folder, ex, ey, size = DRAWN[hero]; made[stem[5:]] = placed(Image.open(WORK / folder if folder.endswith(".png") else WORK / folder / "card.webp").convert("RGBA"), ex, ey, size)
            else:
                made[stem[5:]] = face(old(path, hero), hero)
            keep(made[stem[5:]], path)
    sheet = Image.new("RGBA", (1536, 512))
    for i, mood in enumerate(SHEET[hero]):
        sheet.paste(made[mood].resize((512, 512), Image.LANCZOS), (i * 512, 0))
    keep(sheet, there + "/faces.png")
    print(hero, " ".join(made))
