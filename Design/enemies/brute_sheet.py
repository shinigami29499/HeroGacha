"""Model sheet of the Kiln Brute: front, back, the great fist, colours. Run: python brute_sheet.py (writes brute-sheet.svg beside itself)."""
import os
CLAY, SHADE, LIGHT, DEEP = "#45414F", "#2F2C38", "#625D6E", "#1F1C26"
EMBER, GLOW, HORN = "#F2802A", "#FFC24A", "#2A2226"
out = []
def P(pts, fill, w=3): out.append(f'<polygon points="{pts}" fill="{fill}" stroke="#17151D" stroke-width="{w}" stroke-linejoin="round"/>')
def L(pts): out.append(f'<polyline points="{pts}" fill="none" stroke="{EMBER}" stroke-width="7" stroke-linejoin="bevel"/><polyline points="{pts}" fill="none" stroke="{GLOW}" stroke-width="2.5"/>')
def T(x, y, s, size=24, anchor="middle"): out.append(f'<text x="{x}" y="{y}" font-family="Segoe UI,sans-serif" font-size="{size}" fill="#222636" text-anchor="{anchor}">{s}</text>')

def figure(cx, back):
    s = 1 if not back else -1      # the great arm is its right: on the viewer's left in front, on the right from behind
    def Q(pts): return " ".join(f"{cx + s * float(a)},{b}" for a, b in (p.split(",") for p in pts.split()))
    # legs: short and thick
    P(Q("-95,600 -20,600 -25,720 -40,790 -120,790 -100,720"), SHADE); P(Q("20,600 95,600 100,720 125,790 40,790 28,720"), SHADE)
    P(Q("-120,760 -40,760 -30,800 -135,800"), DEEP); P(Q("40,760 120,760 135,800 30,800"), DEEP)
    # the small left arm under the slumped shoulder
    P(Q("95,370 150,350 180,430 135,450"), CLAY); P(Q("135,440 178,425 195,540 160,548"), SHADE); P(Q("150,535 205,530 210,590 160,600"), CLAY)
    # body: broad and hunched, high on the right, slumped on the left
    P(Q("-180,270 -100,190 0,215 80,300 150,345 130,470 90,615 -90,615 -140,450"), CLAY)
    P(Q("-90,615 90,615 70,560 -70,560"), SHADE)
    if not back:
        P(Q("-85,330 0,300 75,345 50,440 0,500 -60,430"), EMBER); P(Q("-60,345 0,325 50,355 25,420 0,455 -38,412"), GLOW, 2)
        L(Q("0,500 -10,545 15,585")); L(Q("-85,330 -125,300 -150,315")); L(Q("75,345 110,385"))
        # head low between the shoulders
        P(Q("-45,225 20,212 55,250 45,318 5,340 -40,312 -58,262"), LIGHT)
        P(Q("-45,235 -100,205 -92,140 -70,190 -32,215"), HORN); P(Q("18,218 70,205 82,155 92,215 48,250"), HORN)
        P(Q("-34,268 -10,276 -30,284"), GLOW, 2); P(Q("34,265 12,275 30,283"), GLOW, 2)
        L(Q("-22,310 -8,302 4,314 16,303 30,308"))
    else:
        P(Q("-70,230 -5,205 30,260 55,330 10,300 -35,315"), LIGHT)
        L(Q("5,240 -15,330 10,400 -10,480 5,560")); L(Q("-15,330 -90,350 -120,400")); L(Q("10,400 80,410 100,450")); L(Q("-10,480 -70,520"))
        P(Q("-40,215 15,202 45,232 35,250 -45,252"), SHADE)
        P(Q("-45,220 -100,200 -92,140 -70,188 -32,208"), HORN); P(Q("18,206 70,200 82,150 92,212 45,235"), HORN)
    # the great right arm: boulder shoulder, upper arm, forearm, fist almost on the ground
    P(Q("-140,215 -215,205 -275,270 -270,360 -190,385 -130,300"), LIGHT)
    for x, y in ((-175, 212), (-225, 224), (-262, 268)): P(Q(f"{x-14},{y+10} {x-6},{y-34} {x+18},{y}"), SHADE)
    P(Q("-255,355 -185,375 -200,480 -285,465"), CLAY)
    P(Q("-295,450 -195,465 -170,610 -310,620"), LIGHT)
    P(Q("-320,605 -165,595 -145,690 -190,740 -300,740 -340,670"), CLAY)
    for x in (-305, -262, -219): P(Q(f"{x},695 {x+36},695 {x+34},755 {x+4},755"), SHADE)
    L(Q("-215,235 -230,300 -195,345")); L(Q("-245,470 -225,535 -250,590")); L(Q("-320,650 -260,640 -200,665"))

figure(410, False); figure(960, True)
# the fist from the front, larger
out.append('<g transform="translate(190,0)">')
P("1180,330 1330,310 1400,380 1385,500 1220,520 1160,440", CLAY)
for x in (1185, 1237, 1289, 1341): P(f"{x},470 {x+48},466 {x+46},545 {x+6},550", SHADE)
P("1330,310 1400,380 1385,455 1330,420", LIGHT); L("1190,370 1255,390 1280,440 1350,430"); L("1255,390 1275,335")
out.append("</g>")
T(410, 865, "Front"); T(960, 865, "Back"); T(1475, 590, "Great fist (no weapon)")
for i, (n, c) in enumerate([("Clay", CLAY), ("Clay shade", SHADE), ("Clay light", LIGHT), ("Feet", DEEP), ("Horns", HORN), ("Seams, chest", EMBER), ("Glow, eyes", GLOW)]):
    x, y = 1630, 115 + i * 62
    P(f"{x},{y} {x+42},{y} {x+42},{y+44} {x},{y+44}", c, 2); T(x + 52, y + 20, n, 20, "start"); T(x + 52, y + 42, c, 18, "start")
T(1700, 90, "Colours", 30)
open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "brute-sheet.svg"), "w", encoding="utf-8").write(
    '<svg xmlns="http://www.w3.org/2000/svg" width="1820" height="900" viewBox="0 0 1820 900"><rect width="1820" height="900" fill="#EDEDEF"/>' + "".join(out) + "</svg>")
