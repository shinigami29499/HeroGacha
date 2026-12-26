"""Draws Celeste's sign sheet: the halo with one missing ray, the lost ray in the lantern, the four-pointed star.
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
# lantern head: six-sided glass cage, hook, collar, the lost ray inside
x, y = 960, 400
d.ellipse([(x-44)*S, (y-330)*S, (x+44)*S, (y-242)*S], None, LINE, 26*S); d.ellipse([(x-41)*S, (y-327)*S, (x+41)*S, (y-245)*S], None, GOLD, 19*S)
poly([(x-22, y-246), (x+22, y-246), (x+120, y-160), (x-120, y-160)], GOLD)
poly([(x-88, y-160), (x+88, y-160), (x+70, y+110), (x-70, y+110)], "#ffd873")
poly([(x, y-140), (x+22, y-10), (x, y+92), (x-22, y-10)], "#fffbe6")
for a, b in ((-88, -70), (88, 70)): poly([(x+a-9, y-160), (x+a+9, y-160), (x+b+9, y+110), (x+b-9, y+110)], GOLD)
poly([(x-86, y+110), (x+86, y+110), (x+40, y+170), (x-40, y+170)], GOLD)
poly([(x-28, y+170), (x+28, y+170), (x+20, y+250), (x-20, y+250)], GOLD)
poly([(x-14, y+250), (x+14, y+250), (x+14, y+440), (x-14, y+440)], NAVY)
star((1320, 400), 130)
im.resize((W, H), 1).save(sys.argv[1])
