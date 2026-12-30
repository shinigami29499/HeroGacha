"""Model sheet of the silver knight captain: front, back, halberd, colours. Run: python captain_sheet.py (writes captain-sheet.svg beside itself)."""
import os
SILVER, SHADE, LIGHT = "#C9D3E0", "#8E9BB0", "#EEF3FA"
BLUE, BLUED = "#2F5AA8", "#1F3A70"
GOLD, DARK, LEATHER, SKIN, HAIR, WOOD = "#D9B45A", "#2E3345", "#6A4630", "#E8C3A4", "#D9DCE4", "#4A3A36"
out = []
def P(pts, fill, w=3): out.append(f'<polygon points="{pts}" fill="{fill}" stroke="#222636" stroke-width="{w}" stroke-linejoin="round"/>')
def C(x, y, r, fill, w=3): out.append(f'<circle cx="{x}" cy="{y}" r="{r}" fill="{fill}" stroke="#222636" stroke-width="{w}"/>')
def D(d, fill, w=3): out.append(f'<path d="{d}" fill="{fill}" stroke="#222636" stroke-width="{w}" stroke-linejoin="round"/>')
def T(x, y, s, size=24, anchor="middle"): out.append(f'<text x="{x}" y="{y}" font-family="Segoe UI,sans-serif" font-size="{size}" fill="#222636" text-anchor="{anchor}">{s}</text>')
def mirror(pts, cx): return " ".join(f"{2*cx-float(a)},{b}" for a, b in (p.split(",") for p in pts.split()))
def both(cx, pts, fill):
    """pts are given left of the middle, as offsets from it."""
    abs_ = " ".join(f"{cx+float(a)},{b}" for a, b in (p.split(",") for p in pts.split()))
    P(abs_, fill); P(mirror(abs_, cx), fill)

def figure(cx, back):
    s = 1 if not back else -1          # the captain's left is on the viewer's right in front, on the left from behind
    X = lambda dx: cx + s * dx
    def Q(pts): return " ".join(f"{X(float(a))},{b}" for a, b in (p.split(",") for p in pts.split()))
    if not back:                       # cape hangs behind, seen past the left side
        P(Q("40,268 135,290 150,560 118,700 80,620 50,520"), BLUED)
    both(cx, "-62,480 -8,480 -14,620 -54,620", DARK)          # thighs
    both(cx, "-60,610 -10,610 -16,760 -54,760", SILVER)       # greaves
    both(cx, "-66,590 -34,572 -6,590 -14,640 -52,640", LIGHT) # knees
    both(cx, "-58,750 -14,750 -10,800 -74,800 -70,775", SHADE)# boots
    both(cx, "-112,300 -78,295 -82,400 -108,405", DARK)       # upper arms
    both(cx, "-114,390 -78,388 -86,480 -112,484", SILVER)     # gauntlet cuffs
    both(cx, "-114,478 -84,478 -84,520 -108,522", DARK)       # hands
    P(f"{cx-80},262 {cx+80},262 {cx+66},380 {cx+48},440 {cx-48},440 {cx-66},380", SILVER)   # breast or back plate
    P(f"{cx-48},432 {cx+48},432 {cx+52},462 {cx-52},462", LEATHER)
    both(cx, "-52,460 -10,462 -18,545 -66,535", SILVER)       # tassets
    both(cx, "-58,500 -12,505 -16,520 -62,515", SHADE)
    P(f"{cx-24},462 {cx+24},462 {cx+32},{640 if not back else 600} {cx},{668 if not back else 620} {cx-32},{640 if not back else 600}", BLUE)  # waist cloth
    both(cx, "-48,238 -8,250 -8,272 -56,266", LIGHT)          # collar
    # head
    both(cx, "-44,165 -52,185 -42,200", SKIN)
    if not back:
        D(f"M{cx-42},160 Q{cx-44},232 {cx},248 Q{cx+44},232 {cx+42},160 Q{cx},130 {cx-42},160Z", SKIN)
        D(f"M{cx-46},182 Q{cx-58},112 {cx},108 Q{cx+60},108 {cx+48},182 L{cx+36},146 Q{cx+4},156 {cx-12},134 Q{cx-24},154 {cx-36},150Z", HAIR)
        both(cx, "-30,172 -8,177 -8,182 -30,178", DARK)
        both(cx, "-25,184 -12,185 -12,192 -25,191", "#4F7FD0")
        D(f"M{cx-36},206 Q{cx-20},250 {cx},258 Q{cx+20},250 {cx+36},206 Q{cx+18},228 {cx},216 Q{cx-18},228 {cx-36},206Z", HAIR)
    else:
        D(f"M{cx-48},190 Q{cx-60},106 {cx},106 Q{cx+60},106 {cx+48},190 Q{cx+34},228 {cx+14},236 L{cx},258 L{cx-14},236 Q{cx-34},228 {cx-48},190Z", HAIR)
        P(f"{cx-13},222 {cx+13},222 {cx+10},238 {cx-10},238", BLUE)   # tie
    # small right shoulder, great left shoulder
    P(Q("-70,262 -118,270 -132,320 -84,322"), SILVER); P(Q("-84,305 -130,305 -130,335 -86,338"), SHADE)
    P(Q("56,240 128,240 160,285 158,330 74,318"), SILVER); P(Q("78,306 158,318 154,352 82,344"), LIGHT); P(Q("86,338 152,346 146,374 90,370"), SHADE)
    P(Q("56,240 128,240 160,285 150,285 122,252 62,254"), GOLD)
    if not back:
        C(cx, 325, 30, GOLD); C(cx+9, 318, 23, SILVER)            # crescent moon
        D(f"M{cx-30},372 q15,-12 30,0 t30,0 l0,8 q-15,12 -30,0 t-30,0Z", GOLD)  # one wave under it
        C(X(92), 272, 14, GOLD)                                    # cape clasp
    else:
        D(f"M{X(30)},252 L{X(132)},262 Q{X(150)},470 {X(142)},690 L{X(96)},660 L{X(62)},700 L{X(30)},650 Q{X(10)},440 {X(30)},252Z", BLUE)
        C(X(100), 530, 28, GOLD); C(X(100)+8, 523, 21, BLUE)       # moon on the cape
        D(f"M{X(100)-30},575 q15,-12 30,0 t30,0 l0,8 q-15,12 -30,0 t-30,0Z", GOLD)

def halberd(x):
    P(f"{x-9},170 {x+9},170 {x+9},790 {x-9},790", WOOD)
    for y in (430, 560): P(f"{x-12},{y} {x+12},{y} {x+12},{y+44} {x-12},{y+44}", BLUE)
    P(f"{x-13},784 {x+13},784 {x},830", SHADE)
    D(f"M{x-12},150 C{x-90},130 {x-130},190 {x-118},290 C{x-95},225 {x-60},215 {x-12},232Z", LIGHT)   # crescent blade
    D(f"M{x-12},150 C{x-62},146 {x-96},176 {x-108},216 C{x-78},188 {x-48},182 {x-12},188Z", SILVER, 2)
    P(f"{x+12},176 {x+74},192 {x+12},212", SILVER)                                                       # back spike
    P(f"{x-12},150 {x},62 {x+12},150", LIGHT)                                                            # top spike
    P(f"{x-18},146 {x+18},146 {x+18},238 {x-18},238", GOLD)
    C(x, 192, 14, "#4F9BE0")

figure(300, False); figure(760, True); halberd(1150)
T(300, 860, "Front"); T(760, 860, "Back"); T(1150, 860, "Crescent halberd (right hand)")
T(1440, 90, "Colours", 30)
for i, (n, c) in enumerate([("Plate", SILVER), ("Plate shade", SHADE), ("Plate light", LIGHT), ("Cape, cloth", BLUE), ("Cape inside", BLUED), ("Moon, trim", GOLD), ("Under-suit", DARK), ("Belt", LEATHER), ("Hair, beard", HAIR), ("Skin", SKIN), ("Haft", WOOD), ("Blade stone", "#4F9BE0")]):
    y = 115 + i * 60
    P(f"1330,{y} 1380,{y} 1380,{y+44} 1330,{y+44}", c, 2); T(1395, y + 20, n, 22, "start"); T(1395, y + 42, c, 20, "start")
open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "captain-sheet.svg"), "w", encoding="utf-8").write(
    '<svg xmlns="http://www.w3.org/2000/svg" width="1600" height="900" viewBox="0 0 1600 900"><rect width="1600" height="900" fill="#EDEDEF"/>' + "".join(out) + "</svg>")
