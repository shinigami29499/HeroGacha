"""paint_eyes.py : the own eyes, brows and lids of the heroes, drawn by us in the places of the pictures of our VRoid hero: round soft irises, a thin clean lid line, bright eyeballs, light brows.
python Tools/paint_eyes.py [folder] [red | healer | celeste | lielle | eva | mor | nashira | isveig | severine | reinhart | solenne | amarante | suyin | celestia]     writes picture3, 4, 7, 8, 9 and 10; without a word Celeste's, into Assets/Celeste. Run after make_celeste.py, which writes the pictures of the source there. Lielle's go to Assets/Lielle, make_lielle.py takes them from there."""
import os, sys
import numpy as np
from PIL import Image, ImageDraw
root = os.path.dirname(os.path.dirname(os.path.abspath(__file__))); folder = sys.argv[1] if len(sys.argv) > 1 else os.path.join(root, "Assets", "Celeste")
K, R = 4, 2          # drawn K times as fine, kept R times the size of the source's pictures (owner, 30 December 2026: more detail in the face)
HUE = {"red": dict(ground=(.24, .09, .03), top=(.36, .14, .04), mid=(.82, .46, .11), low=(1.0, .86, .50), pupil=(.24, .10, .04), lid=(.24, .09, .04), rim=(.30, .11, .05), line=(.09, .03, .04), warm=(.10, .03, .02), crease=(.66, .38, .34), under=(.30, .12, .12), brow=(.34, .06, .07), white=(.72, .64, .70), heavy=2.15, arch=.18, bold=2.8, flick=1, slit=.72, top_cut=70, low_cut=79, under_=4.5),          # Lin: dark amber above, light gold below, narrow and stern (owner's sheet, 1 January 2027)
       "celeste": dict(ground=(.42, .22, .50), top=(.50, .28, .60), mid=(.76, .47, .80), low=(1.0, .80, .93), pupil=(.34, .15, .42), lid=(.30, .14, .38), rim=(.38, .18, .44), line=(.27, .16, .18), warm=(.22, .10, .08), crease=(.80, .58, .53), under=(.66, .43, .44), brow=(.66, .49, .38), white=(.86, .79, .86)),
       "healer": dict(ground=(.26,.10,.03), top=(.40,.15,.04), mid=(.88,.44,.12), low=(1.0,.76,.36), pupil=(.24,.12,.04), lid=(.22,.11,.08), rim=(.34,.18,.06), line=(.16,.10,.10), warm=(.14,.07,.04), crease=(.80,.58,.53), under=(.62,.40,.40), brow=(.20,.15,.18), white=(.86,.82,.86), heavy=1.20),          # Tansy: warm orange amber (sheet of 1 January 2027 and card)
       "lielle": dict(ground=(.28, .28, .46), top=(.30, .30, .50), mid=(.52, .52, .74), low=(.84, .82, .96), pupil=(.19, .17, .34), lid=(.21, .19, .36), rim=(.25, .23, .42), line=(.16, .14, .22), warm=(.12, .10, .13), crease=(.76, .60, .60), under=(.56, .50, .58), brow=(.62, .62, .72), white=(.84, .84, .91)),
       "eva": dict(ground=(.26, .26, .40), top=(.30, .30, .45), mid=(.52, .52, .72), low=(.82, .82, .96), pupil=(.16, .15, .27), lid=(.16, .14, .24), rim=(.21, .19, .33), line=(.09, .08, .14), warm=(.12, .07, .08), crease=(.80, .58, .53), under=(.60, .40, .42), brow=(.17, .15, .20), white=(.80, .78, .84), heavy=1.20, arch=.30, bold=1.20),
       "mor": dict(ground=(.33, .29, .56), top=(.38, .33, .64), mid=(.60, .55, .86), low=(.88, .84, 1.0), pupil=(.23, .19, .45), lid=(.25, .21, .47), rim=(.30, .25, .52), line=(.22, .19, .31), warm=(.12, .08, .12), crease=(.76, .60, .64), under=(.60, .50, .62), brow=(.58, .53, .68), white=(.82, .82, .92), heavy=1.30),
       "severine": dict(ground=(.38, .13, .17), top=(.42, .14, .18), mid=(.70, .30, .33), low=(.88, .55, .55), pupil=(.26, .06, .09), lid=(.10, .05, .07), rim=(.18, .04, .05), line=(.07, .06, .09), warm=(.16, .05, .06), crease=(.74, .54, .54), under=(.48, .36, .40), brow=(.12, .12, .17), white=(.80, .81, .87), heavy=1.05, arch=.06, bold=1.75, slit=.85, top_cut=88, flick=2, lean=.33),          # Severine: muted rose red, a heavy lid (sheet, 30 December 2026)
       "amarante": dict(ground=(.34, .03, .06), top=(.40, .03, .07), mid=(.70, .10, .15), low=(.90, .36, .38), pupil=(.24, .02, .04), lid=(.16, .06, .07), rim=(.30, .04, .06), line=(.10, .06, .07), warm=(.16, .06, .06), crease=(.78, .56, .52), under=(.50, .34, .36), brow=(.17, .11, .11), white=(.80, .78, .83), heavy=1.45, arch=.15, bold=1.9, slit=.90, top_cut=96, flick=2, lean=.36),          # Amarante: bright red, round, a calm stern lid (sheet, 1 January 2027)
       "suyin": dict(ground=(.27, .24, .29), top=(.33, .29, .35), mid=(.50, .46, .54), low=(.74, .70, .76), pupil=(.21, .17, .24), lid=(.26, .14, .18), rim=(.30, .25, .31), line=(.17, .06, .08), warm=(.62, .12, .13), crease=(.74, .44, .42), under=(.76, .24, .24), brow=(.17, .15, .18), white=(.85, .83, .85), heavy=1.15, ring=0, glow=.22, edge=.45, arch=.55, bold=1.05, slit=1.05, top_cut=97, flick=4, lean=.46, lashes=0),          # Suyin: calm, a little narrowed grey eyes, red at the lids (sheet and card, 1 January 2027)
       "reinhart": dict(ground=(.30, .07, .05), top=(.42, .10, .07), mid=(.80, .27, .15), low=(1.0, .60, .34), pupil=(.26, .05, .04), lid=(.24, .06, .05), rim=(.33, .07, .05), line=(.11, .05, .05), warm=(.16, .06, .05), crease=(.72, .47, .38), under=(.62, .38, .32), brow=(.36, .11, .10), white=(.86, .84, .86), heavy=2.0, arch=.14, bold=2.3, slit=.8, top_cut=80, flick=2, lean=.40, lashes=0),          # Reinhart: red-brown, straight thick brows (sheet of 1 January 2027)
       "isveig": dict(ground=(.05, .30, .28), top=(.06, .37, .34), mid=(.16, .66, .54), low=(.70, .97, .84), pupil=(.02, .20, .22), lid=(.04, .19, .21), rim=(.05, .25, .27), line=(.10, .10, .16), warm=(.10, .06, .08), crease=(.78, .60, .60), under=(.50, .42, .48), brow=(.27, .29, .38), white=(.80, .83, .90), heavy=1.35, arch=.10, bold=1.35, slit=.72, top_cut=94, flick=2, lean=.36),          # Isveig: calm and green, a narrow pupil
       "nashira": dict(ground=(.24, .15, .42), top=(.26, .16, .46), mid=(.45, .33, .68), low=(.80, .68, .96), pupil=(.15, .08, .30), lid=(.16, .09, .28), rim=(.21, .13, .36), line=(.13, .09, .18), warm=(.14, .06, .10), crease=(.76, .56, .58), under=(.54, .40, .50), brow=(.40, .22, .33), white=(.84, .83, .90), heavy=.95, arch=.60, bold=1.45, slit=.92, top_cut=106, low_cut=114),          # Nashira: violet, round and gentle, a fine lid line, clear brows (Design lead, 30 December 2026), cool
       "celestia": dict(ground=(.10, .33, .35), top=(.11, .36, .38), mid=(.27, .68, .64), low=(.74, .97, .89), pupil=(.05, .20, .24), lid=(.17, .11, .12), rim=(.13, .35, .35), line=(.21, .13, .12), warm=(.34, .17, .12), crease=(.84, .62, .55), under=(.68, .46, .42), brow=(.64, .46, .32), white=(.88, .85, .89), heavy=1.0, arch=.50, bold=.95, slit=.97, top_cut=98, flick=3, lean=.15),          # Celestia: turquoise green, wide open and gentle (sheet and card of 1 January 2027)
       "solenne": dict(ground=(.13, .20, .44), top=(.15, .24, .52), mid=(.29, .55, .86), low=(.72, .93, 1.0), pupil=(.07, .12, .33), lid=(.11, .13, .32), rim=(.13, .19, .42), line=(.20, .11, .14), warm=(.30, .12, .09), crease=(.82, .58, .51), under=(.64, .40, .38), brow=(.56, .28, .19), white=(.87, .83, .89), heavy=1.20, arch=.40, bold=1.05, slit=.88, top_cut=100, low_cut=114, flick=3, lean=.40)          # Solenne: clear blue, light below, a calm full lid (sheet and card of 1 January 2027)
       }[sys.argv[2] if len(sys.argv) > 2 else "celeste"]
HEAVY, ARCH, BOLD, FLICK, SLIT, TOP_CUT, LOW_CUT, UNDER_, LEAN, LASHES, RING, GLOW, EDGE = 1, 1, 1, 0, 1, 999, 999, 2.2, .42, 1, .45, .55, 1                   # heavier upper lid, flatter and bolder brows, a flick at the outer corner
globals().update({k.upper(): np.array(v) for k, v in HUE.items()})
def grid(w, h): return np.meshgrid((np.arange(w * R) + .5) / R, (np.arange(h * R) + .5) / R)
def soft(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def save(n, rgb, alpha): Image.fromarray((np.clip(np.dstack([rgb, alpha]), 0, 1) * 255).astype(np.uint8)).save(os.path.join(folder, f"picture{n}.png"))
def mask(w, h, draw):
    im = Image.new("L", (w * K, h * K)); draw(ImageDraw.Draw(im)); return np.array(im.resize((w * R, h * R), Image.BOX)) / 255.
def shape(d, pts): d.polygon([(x * K, y * K) for x, y in pts], 255)
def flip(a): return np.maximum(a, a[:, ::-1])                                          # the right half mirrors the left one

# iris: a circle of radius 118 around (255, 248) and (769, 248); the light comes from the same side in both eyes
x, y = grid(1024, 512); rgb = np.zeros(x.shape + (3,)) + GROUND; alpha = np.zeros(x.shape)
for cx in (255, 769):
    dx, dy = x - cx, y - 248; r = np.hypot(dx, dy); t = np.clip((dy + 118) / 236, 0, 1)[..., None]; here = r < 140
    c = np.where(t < .5, TOP + (MID - TOP) * t * 2, MID + (LOW - MID) * (t - .5) * 2)
    def lay(m, colour): return c * (1 - m[..., None]) + np.array(colour) * m[..., None]
    c = lay(.75 * (1 - soft(.80, 1.12, np.hypot(dx / (40 * SLIT), dy / 48))), PUPIL)                       # pupil, soft at its edge
    turn = np.arctan2(dy, dx); rays = np.maximum(0, np.sin(turn * 23 + 2.1 * np.sin(turn * 7))) ** 3 * soft(34, 62, r) * (1 - soft(82, 100, r))
    c = lay(.34 * rays * soft(-20, 60, dy), LOW); c = lay(.22 * rays * soft(-30, 40, -dy), PUPIL)                  # fine rays: light below, dark above
    c = lay(RING * np.exp(-((np.hypot(dx / SLIT, dy / 1.2) - 50) / 7.) ** 2), RIM)                                  # ring round the pupil
    c = lay(GLOW * np.exp(-((r - 82) / 9.) ** 2) * soft(20, 80, dy), (1, .98, .86))                                 # crescent of light below
    c = lay(.55 * soft(60, 110, -dy + abs(dx) * .15), LID)                                      # shade of the lid
    c = lay(EDGE * soft(100, 108, r), RIM)                                                             # rim
    c = lay(1 - soft(.92, 1.08, np.hypot((dx + 40) / 35, (dy + 46) / 41)), (1, 1, 1))                       # the large light
    c = lay(1 - soft(.88, 1.12, np.hypot((dx - 42) / 17, (dy - 48) / 19)), (1, .97, 1))                     # the small one across
    rgb[here] = c[here]; alpha = np.where(here, (1 - soft(117, 120, r)) * soft(-TOP_CUT - 2, -TOP_CUT + 2, dy) * (1 - soft(LOW_CUT - 2, LOW_CUT + 2, dy)), alpha)          # TOP_CUT, LOW_CUT: between narrow lids the iris ends there, it is drawn a little before the skin
save(3, rgb, alpha)
save(4, np.ones(x.shape + (3,)), np.zeros(x.shape))                                # the lights are in the iris

# eyeball: nearly white, only a narrow soft shade under the upper lid
edge = 176 + 46 * (np.minimum(abs(x - 250), abs(x - 774)) / 230) ** 2; k = soft(-10, 14, y - edge)[..., None]
save(7, WHITE * (1 - k) + np.array([.985, .96, .97]) * k, np.ones(x.shape))

# lids, 1024 x 256. The lower edge of the band (y 113) lies on the rim of the upper lid
def arc(xs, base, high, power=1.0, lean=.5):
    t = (np.array(xs) - xs[0]) / (xs[-1] - xs[0]); return base - high * np.sin(np.pi * t ** (np.log(.5) / np.log(lean))) ** power
xs = np.linspace(106, 496, 60); top = arc(xs, 113, 43 * HEAVY, .72, LEAN)
# the outer end of the lid: a short hook down, or for Lin and Severine (hers smaller and level) a tapered flick up and out (owner's four pictures, 29 December 2026)
if FLICK == 3: top = 113 - (113 - top) * (1 - .62 * soft(300, 470, xs))          # Solenne: thin towards the nose, or the lid stood there as a tuft from the side
FLICK_ = [(172, 78), (140, 82), (110, 78), (78, 65), (98, 89), (118, 104), (140, 114), (172, 114)] if FLICK == 3 else [(190, 80), (150, 88), (120, 85), (96, 77), (80, 68), (92, 84), (108, 98), (124, 109), (150, 114)] if FLICK == 4 else [(150, 84), (124, 80), (100, 72), (78, 60), (92, 78), (110, 96), (126, 110), (150, 114)] if FLICK == 1 else [(160, 66), (132, 70), (106, 72), (82, 70), (94, 82), (108, 96), (122, 108), (150, 114)] if FLICK else [(100, 88), (150, 84), (150, 114), (128, 114), (123, 126), (117, 138), (110, 124), (104, 106)]
lid = mask(1024, 256, lambda d: (shape(d, [q for q in zip(xs, top) if FLICK != 3 or q[0] > 140] + [(496, 114), (140 if FLICK == 3 else 106, 114)]), shape(d, FLICK_), FLICK in (1, 2) and shape(d, [(138, 120), (126, 126), (112, 138), (124, 129), (140, 124)])))          # with the flick a small lash under the outer corner
xs2 = np.linspace(200, 366, 50); fold = arc(xs2, 62 - 14 * (HEAVY - 1), 30, .9, .5); crease = mask(1024, 256, lambda d: shape(d, list(zip(xs2, fold - 1.6)) + list(zip(xs2[::-1], fold[::-1] + 1.6))))
xs3 = np.linspace(196, 372, 40); low = 124 + 5 * np.sin(np.pi * (xs3 - 196) / 176); under = mask(1024, 256, lambda d: shape(d, list(zip(xs3, low - 1.2)) + list(zip(xs3[::-1], low[::-1] + UNDER_))))
def lash(d, i, long_, wide):          # at point i of the lid's upper edge (0 .. 59, from the outer end), leaning outwards
    a, b = xs[i], top[i]; shape(d, [(a - wide, b + 3), (a - long_ * .95, b - long_ * .62), (a + wide, b + 1)])
lashes = mask(1024, 256, lambda d: None if LASHES == 0 else [lash(d, i, n, 4.5) for i, n in ((5, 20), (9, 24), (14, 21), (19, 16), (25, 12))[2 * (FLICK == 3):]])
lid = np.maximum(lid, lashes)
lid, crease, under = flip(lid), flip(crease), flip(under); x, y = grid(1024, 256); rgb = np.zeros(x.shape + (3,)) + LINE
rgb += (WARM * (soft(84, 112, y) * soft(150, 260, np.minimum(x, 1024 - x)) * (1 - soft(330, 430, np.minimum(x, 1024 - x))))[..., None])      # warmer and lighter at the rim
rgb = np.where((crease > .02)[..., None], CREASE, rgb); rgb = np.where((under > .02)[..., None], UNDER, rgb)
save(10, rgb, np.maximum(np.maximum(lid, crease), under))
save(9, np.zeros(x.shape + (3,)) + (.30, .18, .19), np.zeros(x.shape))          # no single lashes: from the side they stood as thin lines before the iris
# brows: thin, light, round
xs = np.linspace(104, 452, 60); t = (xs - 104) / 348; mid = 170 - 26 * ARCH * np.sin(np.pi * t ** 1.35) ** .9; half = 10.5 * BOLD * np.minimum(1, t * 1.6 + .12) * np.minimum(1, (1 - t) * 6 + .35)
save(8, np.zeros(x.shape + (3,)) + BROW, flip(mask(1024, 256, lambda d: shape(d, list(zip(xs, mid - half)) + list(zip(xs[::-1], (mid + half)[::-1]))))))
