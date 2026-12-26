"""Draws Celeste's sign sheet: the halo with one missing ray, the staff head, the star brooch.
Use: python Design/celeste/halo.py out.png"""
import sys, math
from PIL import Image, ImageDraw
S = 4; W, H = 1536, 864
im = Image.new("RGB", (W*S, H*S), "#8d97a5"); d = ImageDraw.Draw(im)
GOLD, LIGHT, LINE, NAVY = "#e9b949", "#fff0b8", "#5a3a1c", "#23233f"
def poly(p, f): q = [(x*S, y*S) for x, y in p]; d.polygon(q, f); d.line(q+q[:2], LINE, 3*S, joint="curve")
def at(c, a, r): return c[0]+r*math.sin(a), c[1]-r*math.cos(a)
def ray(c, a, r0, r1, w):
    a = math.radians(a); n = (math.cos(a)*w, math.sin(a)*w); mid = at(c, a, r0+(r1-r0)*.25); b = at(c, a, r0); t = at(c, a, r1)
    poly([b, (mid[0]+n[0], mid[1]+n[1]), t, (mid[0]-n[0], mid[1]-n[1])], GOLD)
    d.line([(b[0]*S, b[1]*S), (t[0]*S, t[1]*S)], LIGHT, 3*S)
def halo(c, k):
    R, B, gap = 170*k, 26*k, 17                       # ring, band, half opening in degrees at the lost ray (45)
    p = [at(c, math.radians(g), R) for g in range(45+gap, 405-gap+1)]
    p += [at(c, math.radians(g), R-B) for g in range(405-gap, 45+gap-1, -1)]
    poly(p, GOLD)
    d.line([(x*S, y*S) for x, y in (at(c, math.radians(g), R-B*.35) for g in range(47+gap, 403-gap))], LIGHT, int(4*S*k))
    for a in (0, 90, 135, 180, 225, 270, 315): ray(c, a, R-6*k, R+(150 if a % 90 == 0 else 80)*k, 15*k)
def star(c, r, f=GOLD): poly([at(c, math.radians(45*i), r if i % 2 == 0 else r*.24) for i in range(8)], f)
halo((400, 430), 1)
# staff head: open ring, white-gold crystal floating in it, collar, dark shaft
x, y = 960, 300
d.ellipse([(x-150)*S, (y-150)*S, (x+150)*S, (y+150)*S], None, LINE, 34*S); d.ellipse([(x-147)*S, (y-147)*S, (x+147)*S, (y+147)*S], None, GOLD, 28*S)
poly([(x, y-92), (x+34, y-38), (x+26, y+52), (x, y+92), (x-30, y+44), (x-34, y-34)], "#ffe08a")
poly([(x, y-92), (x+34, y-38), (x+4, y-14), (x-34, y-34)], "#fffdf2")
poly([(x-24, y+146), (x+24, y+146), (x+34, y+184), (x-34, y+184)], GOLD); poly([(x-18, y+184), (x+18, y+184), (x+18, y+300), (x-18, y+300)], GOLD)
poly([(x-13, y+300), (x+13, y+300), (x+13, y+540), (x-13, y+540)], NAVY)
star((1320, 400), 130)
poly([(1320, 372), (1342, 400), (1320, 428), (1298, 400)], "#e0699f")
im.resize((W, H), 1).save(sys.argv[1])
