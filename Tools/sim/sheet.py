"""sheet.py in.raw out.png|out.mp4 [columns]: puts the pictures of "draw" (Draw.cs) on one sheet, or makes a film of them (30 pictures a second when drawn with every=2)."""
import sys, struct, numpy as np
from PIL import Image, ImageDraw
f = open(sys.argv[1], "rb").read(); W, H, S = struct.unpack_from("<iii", f); o, step, pics = 12, 4 + W * H * 3 * S, []
while o + step <= len(f): i = struct.unpack_from("<i", f, o)[0]; pics.append((i, np.frombuffer(f, "u1", W * H * 3 * S, o + 4).reshape(S * H, W, 3))); o += step
if sys.argv[2].endswith(".mp4"):
    import cv2
    v = cv2.VideoWriter(sys.argv[2], cv2.VideoWriter_fourcc(*"mp4v"), 30, (W * S, H))
    for _, p in pics: v.write(np.concatenate(p.reshape(S, H, W, 3), 1)[:, :, ::-1].copy())
    v.release()
else:
    C = int(sys.argv[3]) if len(sys.argv) > 3 else 8; R = -(-len(pics) // C); sheet = Image.new("RGB", (C * W, R * S * H), "white"); d = ImageDraw.Draw(sheet)
    for n, (i, p) in enumerate(pics): x, y = n % C * W, n // C * S * H; sheet.paste(Image.fromarray(p), (x, y)); d.text((x + 4, y + 3), str(i), fill=(180, 0, 0))
    sheet.save(sys.argv[2])
print(len(pics), "pictures")
