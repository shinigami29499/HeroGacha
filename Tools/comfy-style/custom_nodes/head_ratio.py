import os, subprocess, tempfile
import numpy as np, torch
from PIL import Image, ImageDraw


def _find(a):
    """Head top, chin and middle (pixels) from the anime face finder, or None. It runs in D:/AnimeArt/env."""
    with tempfile.TemporaryDirectory() as d:
        src = os.path.join(d, "f.png")
        Image.fromarray((a * 255).astype(np.uint8)).save(src)
        r = subprocess.run([r"D:\AnimeArt\env\Scripts\python.exe", "-I", r"D:\AnimeArt\comfy-style\find_face.py", src],
                           capture_output=True, text=True).stdout.split()
    if len(r) != 4:
        return None
    x, y, w = float(r[0]), float(r[1]), float(r[2])
    return y - 0.32 * w, y + 0.80 * w, x + w / 2


def _warp(a, cx, cy, rx, ry, s):
    """Scales what is inside the head's ellipse by s and eases back to no change at 1.8 times its size."""
    h, w = a.shape[:2]
    y, x = np.mgrid[0:h, 0:w].astype(np.float32)
    r = np.sqrt(((x - cx) / (rx * s)) ** 2 + ((y - cy) / (ry * s)) ** 2)
    t = np.clip((r - 1.0) / 0.8, 0, 1)
    k = s + (1 - s) * (t * t * (3 - 2 * t))
    sx, sy = np.clip(cx + (x - cx) / k, 0, w - 1.001), np.clip(cy + (y - cy) / k, 0, h - 1.001)
    x0, y0 = sx.astype(int), sy.astype(int)
    fx, fy = (sx - x0)[..., None], (sy - y0)[..., None]
    return (a[y0, x0] * (1 - fx) * (1 - fy) + a[y0, x0 + 1] * fx * (1 - fy)
            + a[y0 + 1, x0] * (1 - fx) * fy + a[y0 + 1, x0 + 1] * fx * fy)


class HeadRatio:
    """Resizes the head so a full-body figure on a plain background stands the chosen number of heads tall."""
    @classmethod
    def INPUT_TYPES(cls):
        f = lambda d, lo, hi, step: ("FLOAT", {"default": d, "min": lo, "max": hi, "step": step})
        return {"required": {"image": ("IMAGE",), "use": ("BOOLEAN", {"default": True}), "find_face": ("BOOLEAN", {"default": True}),
                             "heads": f(7.0, 4.0, 10.0, 0.1), "head_top": f(0.05, 0.0, 1.0, 0.005),
                             "chin": f(0.19, 0.0, 1.0, 0.005), "head_middle": f(0.5, 0.0, 1.0, 0.005)}}

    RETURN_TYPES = ("IMAGE", "IMAGE")
    RETURN_NAMES = ("image", "guide")
    FUNCTION = "run"
    CATEGORY = "image"

    def run(self, image, use, find_face, heads, head_top, chin, head_middle):
        out, guides = [], []
        for img in image:
            a = img.cpu().numpy().astype(np.float32)
            h, w = a.shape[:2]
            top, low, cx = head_top * h, chin * h, head_middle * w
            found = _find(a) if find_face else None
            if found:
                top, low, cx = found
            g = Image.fromarray((a * 255).astype(np.uint8))
            d = ImageDraw.Draw(g)
            t = max(8, w // 60)                        # thick enough to see in the small preview
            box = [cx - w * .16, top, cx + w * .16, low]
            d.rectangle(box, outline=(0, 0, 0), width=t + 6)
            d.rectangle([box[0] + 3, box[1] + 3, box[2] - 3, box[3] - 3], outline=(0, 255, 0), width=t)
            guides.append(torch.from_numpy(np.asarray(g).astype(np.float32) / 255.0))
            if use and (found or not find_face) and low - top > 4:
                back = np.median(np.concatenate([a[0], a[-1], a[:, 0], a[:, -1]]), 0)
                rows = np.where((np.abs(a - back).max(-1) > 0.07).sum(1) > w * 0.004)[0]
                feet = rows[-1] if len(rows) else h - 1
                if feet >= h - 4:      # reaches the bottom edge: cut-off figure or no plain background
                    print("HeadRatio: not a full figure on a plain background, left as it is")
                    out.append(img.cpu())
                    continue
                want = (feet - low) / (heads - 1)          # head height that gives the chosen ratio
                s = float(np.clip(want / (low - top), 0.6, 1.6))
                half = (low - top) / 2
                a = _warp(a, cx, top + half, half * 1.05, half * 1.1, s).astype(np.float32)
                print(f"HeadRatio: was {(feet - top) / (low - top):.2f} heads, head scaled {s:.2f}")
            out.append(torch.from_numpy(a.copy()))
        return (torch.stack(out), torch.stack(guides))


NODE_CLASS_MAPPINGS = {"HeadRatio": HeadRatio}
NODE_DISPLAY_NAME_MAPPINGS = {"HeadRatio": "Head Ratio"}
