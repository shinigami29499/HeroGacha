"""Bring a 2K picture from Flow to card size: python card.py <in.png> <out.png>. 1152 x 2048, the few spare rows are cut half above, half below."""
import sys
from PIL import Image
i = Image.open(sys.argv[1]).convert("RGB")
h = round(i.height * 1152 / i.width)
assert h >= 2048, h
y = (h - 2048) // 2
i.resize((1152, h), Image.LANCZOS).crop((0, y, 1152, y + 2048)).save(sys.argv[2])
