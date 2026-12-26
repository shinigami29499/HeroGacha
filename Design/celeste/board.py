"""Puts the pictures side by side for the owner: python board.py owner.png new.png sheet.png out.png"""
import sys
from PIL import Image, ImageDraw, ImageFont, ImageChops
COLOURS = [("robe", "#f6f6f8"), ("robe shade", "#b9bcd8"), ("halo", "#f7e6b4"), ("crystal, spell", "#fff6da"), ("bronze", "#b0835a"), ("bronze dark", "#7d573c"), ("lining", "#4a5078"), ("leggings, belt", "#34344e"),
           ("hair", "#efdfb4"), ("hair shade", "#cfae8a"), ("skin", "#fbe6da"), ("skin shade", "#dcaea6"), ("rose", "#d9647c"), ("tassel", "#94405c"), ("eyes", "#b45fb4"), ("line", "#4a3034")]
f = lambda n: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", n)
own, new, sheet = (Image.open(p).convert("RGB") for p in sys.argv[1:4])
W, H, T = 2080, 1000, 64; im = Image.new("RGB", (W, H), "#20242c"); d = ImageDraw.Draw(im)
fit = lambda i, h: i.resize((round(i.width*h/i.height), h), 1)
x = 30
for i, t in ((own, "1  Your style picture"), (new, "2  Celeste, main picture")):
    i = fit(i, 870); im.paste(i, (x, T)); d.text((x, 16), t, "white", f(28)); x += i.width+26
w = W-30-x; s = sheet.resize((w, round(sheet.height*w/sheet.width)), 1); im.paste(s, (x, T)); d.text((x, 16), "3  Sheet for the 3D model", "white", f(28))
y = T+s.height+46; d.text((x, y-34), "16 colours", "#c8ccd4", f(20)); c = w/8
for i, (n, h) in enumerate(COLOURS):
    X, Y = x+i % 8*c, y+i//8*76; d.rectangle([X, Y, X+c-8, Y+44], h); d.text((X, Y+46), n, "#c8ccd4", f(15))
y += 176; d.text((x, y-10), "60 pixels tall, as in the fight (left real size, right twice as large)", "#c8ccd4", f(20))
k = sheet.crop((18, 4, 262, 486)); g = ImageChops.difference(k, Image.new("RGB", k.size, sheet.getpixel((280, 480)))).convert("L").point(lambda v: 255 if v > 13 else 0)
h = round(60*482/412); r = (round(k.width*h/482), h)                    # she is 412 of the 482 pixels, the rest is halo
bg = Image.new("RGB", (r[0]+24, h+12), "#6f7f5a"); bg.paste(k.resize(r, 1), (12, 6), g.resize(r, 1)); im.paste(bg, (x, y+26)); b2 = bg.resize((bg.width*2, bg.height*2), 0)
im.paste(b2, (x+bg.width+30, y+26))
im.save(sys.argv[4])
