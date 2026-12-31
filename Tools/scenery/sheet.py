"""sheet.py : puts pictures of a turn side by side, to look at. D:/AnimeArt/env/Scripts/python.exe -I Tools/scenery/sheet.py <out.jpg> <columns> <width of one> <picture>..."""
import sys
from PIL import Image
out, n, w = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]); pics = [Image.open(p).convert('RGB') for p in sys.argv[4:]]; pics = [p.resize((w, round(p.height * w / p.width)), Image.LANCZOS) for p in pics]; h = max(p.height for p in pics)
s = Image.new('RGB', (n * w, -(-len(pics) // n) * h)); [s.paste(p, (i % n * w, i // n * h)) for i, p in enumerate(pics)]; s.save(out, quality=88)
