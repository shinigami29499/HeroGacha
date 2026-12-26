"""Mannequins with the right proportions (7.5 heads) as a layout guide for the design sheet.
Use: python Design/celeste/guide.py out.png"""
import sys
from PIL import Image, ImageDraw
S = 3; W, H = 1536, 864; TOP, H0 = 140, 660; U = H0/7.5            # U = one head
im = Image.new("RGB", (W*S, H*S), "#d4d6d8"); d = ImageDraw.Draw(im); C = "#8a93a3"; L = "#6b7280"
Y = lambda h: TOP+h*U
def poly(p): d.polygon([(x*S, y*S) for x, y in p], C)
def ell(x, y, rx, ry): d.ellipse([(x-rx)*S, (y-ry)*S, (x+rx)*S, (y+ry)*S], C)
def limb(p, w0, w1):
    n = 200
    for (x0, y0), (x1, y1) in zip(p, p[1:]):
        for i in range(n+1):
            t = i/n; r = w0+(w1-w0)*t; ell(x0+(x1-x0)*t, y0+(y1-y0)*t, r, r)
for i, h in enumerate([0, 1, 7.5]): d.line([(40*S, Y(h)*S), (1290*S, Y(h)*S)], "#b3b8c0", 2*S)
for x in (230, 1020):                                                        # front, back
    ell(x, Y(.5), U*.36, U*.5); limb([(x, Y(.95)), (x, Y(1.4))], 12, 13)
    poly([(x-70, Y(1.5)), (x+70, Y(1.5)), (x+44, Y(2.75)), (x+58, Y(3.55)), (x-58, Y(3.55)), (x-44, Y(2.75))])
    for s in (-1, 1):
        limb([(x+s*66, Y(1.6)), (x+s*112, Y(2.75))], 16, 12); limb([(x+s*112, Y(2.75)), (x+s*158, Y(3.8))], 12, 8); ell(x+s*166, Y(3.98), 10, 17)
        limb([(x+s*30, Y(3.5)), (x+s*32, Y(5.4))], 28, 18); limb([(x+s*32, Y(5.4)), (x+s*33, Y(7.2))], 19, 11); ell(x+s*36, Y(7.4), 16, 9)
x = 625                                                                      # side, facing left
ell(x-4, Y(.5), U*.41, U*.5); limb([(x+4, Y(.9)), (x+8, Y(1.45))], 12, 14)
limb([(x+6, Y(1.75)), (x+4, Y(2.8))], 36, 27); limb([(x+4, Y(2.8)), (x+8, Y(3.5))], 28, 38)
limb([(x+6, Y(3.6)), (x+2, Y(5.4))], 32, 19); limb([(x+2, Y(5.4)), (x+8, Y(7.2))], 20, 12); poly([(x-46, Y(7.5)), (x+22, Y(7.5)), (x+20, Y(7.15)), (x-6, Y(7.15))])
x = 1390; limb([(x, Y(.8)), (x, Y(7.5))], 7, 7); d.ellipse([(x-52)*S, (Y(.2)-52)*S, (x+52)*S, (Y(.2)+52)*S], None, C, 12*S); ell(x, Y(.2), 10, 26)
im.resize((W, H), 1).save(sys.argv[1])
