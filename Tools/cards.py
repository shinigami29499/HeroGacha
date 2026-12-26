"""cards.py [folder for a trial]: cuts the drawn pictures of the heroes for the screen, out of Assets/Art/<hero>/ into Assets/UI/Resources/Cards/<hero>/.
The originals are only read. After a change run it again and let Unity import the files; no setup is needed.

  fight.png     all that the fight and the page of the team positions show, one sheet of 1024 x 1024. Its fields are the same for every hero and stand in Hud.cs (Pictures):
                five portraits, five bands with the eyes for the call of the ultimate, the skill and the ultimate as squares with the face or the main sign in the middle, the ultimate also as a small card
  portrait.png  the large card of the hero page
  loop.mp4      the large card moving, only for a hero with loop=(file, picture that looks like the still one). The video has the same frame as the drawing of portrait and no jump.
                It is turned round so that it begins with that picture, and written anew with the colours named in the file, else a phone may guess them wrong. Needs ffmpeg
  skill0-3.png  the four skills of the hero page as squares, in the order of Kit.skills; the skill and the ultimate look the same on the tiles of the fight

source: another place of the originals than Assets/Art/<hero>.
A new hero: add an entry to HEROES here, run the script, set art and faces in Kit.cs.
Areas are x, y, width, height in pixels of the original, y from the top. An area may reach below the picture: the last line goes on there."""
import subprocess, sys, uuid
from pathlib import Path
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
OUT = Path(sys.argv[1]) if len(sys.argv) > 1 else ROOT / "Assets/UI/Resources/Cards"
HEROES = {
    "lin": dict(
        faces=[("moving/still", (119, 75, 375, 561)), ("portrait2", (290, 170, 560, 837)), ("portrait3", (290, 130, 600, 897)), ("portrait4", (310, 110, 600, 897)), ("portrait5", (290, 180, 560, 837))],
        eyes=[("moving/still", (88, 231, 450, 166)), ("portrait2", (205, 365, 700, 258)), ("portrait3", (190, 350, 700, 258)), ("portrait4", (310, 385, 700, 258)), ("portrait5", (205, 370, 700, 258))],
        portrait=("moving/still", (0, 0, 720, 1247)), loop=("moving/loop.mp4", 60), cards=[("rising", (60, 330, 1090, 1090)), ("dome", (76, 440, 1030, 1030)), ("ember", (60, 300, 1080, 1080)), ("dragon", (154, 190, 900, 900))], ultimate=("dragon", (200, 50, 920, 1369))),
    "celeste": dict(
        faces=[("portrait", (250, 155, 600, 897)), ("portrait2", (279, 203, 600, 897)), ("portrait3", (241, 238, 600, 897)), ("portrait4", (353, 230, 600, 897)), ("portrait5", (283, 296, 600, 897))],
        eyes=[("portrait", (198, 329, 700, 258)), ("portrait2", (228, 359, 700, 258)), ("portrait3", (191, 415, 700, 258)), ("portrait4", (303, 440, 700, 258)), ("portrait5", (233, 465, 700, 258))],
        ultimate=("return", (116, 340, 920, 1369)),
        portrait=("moving/still", (0, 0, 720, 1247)), loop=("moving/loop.mp4", 15), cards=[("third", (60, 170, 1000, 1000)), ("sanctuary", (116, 340, 920, 920)), ("vow", (76, 250, 1060, 1060)), ("return", (140, 440, 880, 880))]),
}
SHEET = 1024
FACE, EYES, SKILL, ULTIMATE = (200, 299), (504, 186), (186, 186), (125, 186)
PORTRAIT, SQUARES = (668, 1156), [(176, 176), (440, 440), (176, 176), (440, 440)]       # about 1.33 times the place on a screen 1080 high; multiples of four, else the PC cannot compress them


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
    path.parent.mkdir(parents=True, exist_ok=True); im.save(path, optimize=True)
    meta = Path(str(path) + ".meta")            # an existing one stays, the scene and Unity know its number
    if not meta.exists(): meta.write_text(META.format(guid=uuid.uuid4().hex), newline="\n")
    w, h = im.size; size = 0
    while True:
        size += -(-w // 5) * -(-h // 5) * 16
        if w == h == 1: break
        w, h = max(1, w // 2), max(1, h // 2)
    print(f"  {path.name:14}{im.size[0]:5} x {im.size[1]:<5}{size / 1048576:.2f} MB on the phone"); return size


def film(hero, what):
    """H.264, profile Baseline, level 3.1, 4:2:0, no B-pictures: every Android phone must be able to play that, and Unity on Windows reads the times of the pictures right only like this. A new file only if there is none or the original is newer."""
    name, first = what; old = ROOT / "Assets/Art" / hero / name; new = OUT / hero / "loop.mp4"
    if not new.exists() or new.stat().st_mtime < old.stat().st_mtime:
        new.parent.mkdir(parents=True, exist_ok=True)
        subprocess.run(["ffmpeg", "-v", "error", "-y", "-i", str(old), "-an", "-filter_complex", f"[0]scale=in_color_matrix=bt601:out_color_matrix=bt709:in_range=tv:out_range=tv:flags=accurate_rnd+full_chroma_int+full_chroma_inp+bicubic,format=yuv420p,split[a][b];[a]trim=start_frame={first},setpts=PTS-STARTPTS[c];[b]trim=end_frame={first},setpts=PTS-STARTPTS[d];[c][d]concat",
            "-c:v", "libx264", "-profile:v", "baseline", "-level", "3.1", "-preset", "veryslow", "-bf", "0", "-crf", "20", "-g", "600", "-sc_threshold", "0", "-x264-params", "colorprim=bt709:transfer=bt709:colormatrix=bt709:fullrange=off", "-video_track_timescale", "30000", "-r", "30", "-movflags", "+faststart", str(new)], check=True)
    meta = Path(str(new) + ".meta")
    if not meta.exists(): meta.write_text(f"fileFormatVersion: 2\nguid: {uuid.uuid4().hex}\n", newline="\n")
    print(f"  loop.mp4      {new.stat().st_size / 1048576:.2f} MB in the game")


if __name__ == "__main__":
    for hero, h in HEROES.items():
        print(hero); sheet = Image.new("RGB", (SHEET, SHEET), (10, 5, 8)); place = fields()
        def put(key, what):
            x, y, w, t = place[key]; one = np.pad(np.asarray(cut(hero, what, (w, t))), ((2, 2), (2, 2), (0, 0)), "edge"); sheet.paste(Image.fromarray(one), (x - 2, y - 2))      # two points of edge, so that no neighbour shines through
        for i in range(5): put(f"face{i}", h["faces"][i % len(h["faces"])]); put(f"eyes{i}", h["eyes"][i % len(h["eyes"])])
        put("skill", h["cards"][1]); put("ultimate", h["ultimate"]); put("great", h["cards"][3]); fight = save(sheet, OUT / hero / "fight.png")
        page = save(cut(hero, h["portrait"], PORTRAIT), OUT / hero / "portrait.png") + sum(save(cut(hero, c, SQUARES[i]), OUT / hero / f"skill{i}.png") for i, c in enumerate(h["cards"]))
        if "loop" in h: film(hero, h["loop"])
        print(f"  in the fight {fight / 1048576:.2f} MB, hero page {page / 1048576:.2f} MB more while it is open")
