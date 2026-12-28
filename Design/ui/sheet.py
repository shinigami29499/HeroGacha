"""Puts pictures of ui2 two a row on one sheet: python sheet.py <out.jpg> <name> ..."""
import sys
from PIL import Image
from kit import OUT, W, H
names = sys.argv[2:]; rows = (len(names) + 1) // 2
sheet = Image.new('RGB', (W, rows * H // 2), 'white')
for i, n in enumerate(names):
    sheet.paste(Image.open(OUT / f'{n}.png').convert('RGB').resize((W // 2, H // 2), Image.LANCZOS), (i % 2 * W // 2, i // 2 * H // 2))
sheet.save(sys.argv[1], quality=88)
