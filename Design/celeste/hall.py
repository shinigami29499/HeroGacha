"""The sanctuary behind Celeste in right perspective: two rows of columns, round arches, open end towards the light.
Use: python Design/celeste/hall.py out.png"""
import sys, math
from PIL import Image, ImageDraw
S = 2; W, H = 1080, 1920; VX, VY, F = 560, 1330, 1500         # vanishing point at hip height, one lens for all
EYE, X, SPRING, R = 1.2, 2.3, 6.6, .24                          # metres: eye, half width, start of the arches, column
Z = [13, 11, 9, 7, 5]                                           # columns, far to near
im = Image.new("RGB", (W*S, H*S), "#fbfaf6"); d = ImageDraw.Draw(im)
P = lambda x, y, z: ((VX+x*F/z)*S, (VY-(y-EYE)*F/z)*S)
def mix(a, b, t): return tuple(round(p+(q-p)*t) for p, q in zip(a, b))
def tone(z, k=0): return mix((150, 146, 172), (232, 226, 226), min(1, max(0, (z-4.5)/9+k)))
def poly(p, c, l=(112, 104, 128)): d.polygon(p, c); d.line(p+p[:2], l, 2*S)
def arc(cx, z, r, a0=0, a1=180): return [(cx+r*math.cos(math.radians(a)), SPRING+r*math.sin(math.radians(a)), z) for a in range(a0, a1+1, 5)]
poly([P(-X, 0, 13), P(X, 0, 13), P(X, 0, 2.9), P(-X, 0, 2.9)], (222, 214, 214))                         # floor
for z in (12, 11, 10, 9, 8, 7, 6, 5): d.line([P(-X, 0, z), P(X, 0, z)], (190, 180, 190), 2*S)
for x in (-1.15, 0, 1.15): d.line([P(x, 0, 13), P(x, 0, 2.9)], (190, 180, 190), 2*S)
for n, z in enumerate(Z):
    if n:                                                      # vault and side arches between this pair and the one behind
        b = Z[n-1]
        for a in range(0, 180, 6):
            q = [(X*math.cos(math.radians(t)), SPRING+X*math.sin(math.radians(t))) for t in (a, a+6)]
            c = tone((z+b)/2, .12*math.sin(math.radians(a))-.08); d.polygon([P(*q[0], b), P(*q[1], b), P(*q[1], z), P(*q[0], z)], c)
        for s in (-1, 1):                                      # wall with a round opening
            m, r = (z+b)/2, (b-z)/2-.18; top = SPRING-1.2
            hole = [(s*X, top+r*math.sin(math.radians(a)), m+r*math.cos(math.radians(a))) for a in range(0, 181, 6)]
            poly([P(s*X, SPRING, b), P(s*X, SPRING, z), P(s*X, top, z)]+[P(*v) for v in reversed(hole)]+[P(s*X, top, b)], tone(m))
    o, i = arc(0, z, X), arc(0, z, X-.28)
    poly([P(*v) for v in o]+[P(*v) for v in reversed(i)], tone(z, .06))                                 # rib across
    for s in (-1, 1):
        c = s*(X-.1)
        poly([P(c-R, .5, z), P(c+R, .5, z), P(c+R, SPRING-.35, z), P(c-R, SPRING-.35, z)], tone(z))
        for h0, h1, w in ((0, .5, .36), (SPRING-.35, SPRING, .36)): poly([P(c-w, h0, z), P(c+w, h0, z), P(c+w, h1, z), P(c-w, h1, z)], tone(z, .05))
im.resize((W, H), 1).save(sys.argv[1])
