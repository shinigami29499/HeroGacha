"""amarante_marks.py: keeps the owner's four-view sheet of Amarante as plain numbers, because the Python inside Blender cannot read the picture itself. Tools/amarante_paint.py takes from it where gold, folds and strands of hair lie, and paints them in the colours of the game.
python Tools/amarante_marks.py <sheet.webp> Tools/amarante_marks.npz"""
import sys
import numpy as np
from PIL import Image
if __name__ == "__main__":
    a = np.asarray(Image.open(sys.argv[1]).convert("RGB")); print(a.shape); np.savez_compressed(sys.argv[2], sheet=a[20:740, 70:1280], at=np.array((70, 20)))
