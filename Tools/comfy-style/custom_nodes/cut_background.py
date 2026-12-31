import os, subprocess, tempfile
import numpy as np, torch
from PIL import Image

PYTHON = r"D:\AnimeArt\env\Scripts\python.exe"
SCRIPT = r"D:\AnimeArt\comfy-style\cut_one.py"


class CutBackground:
    """Makes the plain background transparent (runs the cut in D:/AnimeArt/env)."""
    @classmethod
    def INPUT_TYPES(cls):
        return {"required": {"image": ("IMAGE",)}}

    RETURN_TYPES = ("IMAGE",)
    FUNCTION = "run"
    CATEGORY = "image"

    def run(self, image):
        out = []
        with tempfile.TemporaryDirectory() as d:
            for img in image:
                src, dst = os.path.join(d, "in.png"), os.path.join(d, "out.png")
                Image.fromarray((img.cpu().numpy() * 255).clip(0, 255).astype(np.uint8)).save(src)
                subprocess.run([PYTHON, "-I", SCRIPT, src, dst], check=True)
                with Image.open(dst) as cut:
                    out.append(torch.from_numpy(np.asarray(cut).astype(np.float32) / 255.0))
        return (torch.stack(out),)


NODE_CLASS_MAPPINGS = {"CutBackground": CutBackground}
NODE_DISPLAY_NAME_MAPPINGS = {"CutBackground": "Cut Background (transparent)"}
