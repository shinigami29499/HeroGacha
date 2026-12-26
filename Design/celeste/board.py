"""Puts the pictures side by side for the owner: python board.py owner.png new.png sheet.png out.png"""
import sys
from PIL import Image, ImageDraw, ImageFont, ImageChops
COLOURS = [("robe", "#f5f6f5"), ("robe shade", "#cfd0e6"), ("gold light", "#ffe9a8"), ("gold", "#dfae50"), ("gold dark", "#9a6f2c"), ("lining", "#3b3b66"), ("leggings", "#2c2b42"), ("belt, staff", "#23223a"),
           ("hair", "#f1deb4"), ("hair shade", "#d3b37e"), ("skin", "#fbe6da"), ("skin shade", "#e9bda9"), ("rose", "#d9647c"), ("rose dark", "#a63f58"), ("eyes", "#a45fb0"), ("flame", "#ffd873")]
f = lambda n: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", n)
own, new, sheet = (Image.open(p).convert("RGB") for p in sys.argv[1:4])
W, H, T = 2080, 1000, 64; im = Image.new("RGB", (W, H), "#20242c"); d = ImageDraw.Draw(im)
fit = lambda i, h: i.resize((round(i.width*h/i.height), h), 1)
x = 30
for i, t in ((own, "1  Your picture"), (new, "2  New version")):
    i = fit(i, 870); im.paste(i, (x, T)); d.text((x, 16), t, "white", f(28)); x += i.width+26
w = W-30-x; s = sheet.resize((w, round(sheet.height*w/sheet.width)), 1); im.paste(s, (x, T)); d.text((x, 16), "3  Sheet for the 3D model", "white", f(28))
y = T+s.height+46; d.text((x, y-34), "16 colours", "#c8ccd4", f(20)); c = w/8
for i, (n, h) in enumerate(COLOURS):
    X, Y = x+i % 8*c, y+i//8*76; d.rectangle([X, Y, X+c-8, Y+44], h); d.text((X, Y+46), n, "#c8ccd4", f(15))
y += 176; d.text((x, y-10), "60 pixels tall, as in the fight (left real size, right twice as large)", "#c8ccd4", f(20))
k = sheet.crop((22, 0, 210, 405)); g = ImageChops.difference(k, Image.new("RGB", k.size, "#d5d5d6")).convert("L").point(lambda v: 255 if v > 13 else 0)
g.paste(0, (0, 0, 12, 12)); h = round(60*405/345); r = (round(k.width*h/405), h)
bg = Image.new("RGB", (r[0]+24, h+12), "#6f7f5a"); bg.paste(k.resize(r, 1), (12, 6), g.resize(r, 1)); im.paste(bg, (x, y+26)); b2 = bg.resize((bg.width*2, bg.height*2), 0)
im.paste(b2, (x+bg.width+30, y+26))
im.save(sys.argv[4])
