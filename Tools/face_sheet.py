"""The three face cards of each hero in one picture, side by side, 512 each: Assets/UI/Resources/Cards/<hero>/faces.png.
Usage: face_sheet.py <folder with <hero>-1.png to -3.png>. The second one is the calm face, which also stands for the hero wherever a small head is shown."""
import sys
from pathlib import Path
from PIL import Image

there, out = Path(sys.argv[1]), Path(__file__).resolve().parent.parent / "Assets/UI/Resources/Cards"
for hero in ("lin", "celeste", "lielle"):
    sheet = Image.new("RGB", (1536, 512))
    for i in range(3):
        sheet.paste(Image.open(there / f"{hero}-{i + 1}.png").convert("RGB").resize((512, 512), Image.LANCZOS), (i * 512, 0))
    sheet.save(out / hero / "faces.png")
