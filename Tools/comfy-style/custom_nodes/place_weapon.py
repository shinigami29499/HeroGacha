import numpy as np, torch
from PIL import Image, ImageDraw


def _cut(rgb):
    """Weapon pictures on a plain background: clear what touches the border and matches its colour."""
    a = np.asarray(rgb).astype(np.int16)
    back = np.median(np.concatenate([a[0], a[-1], a[:, 0], a[:, -1]]), 0)
    plain = ((np.abs(a - back).max(-1) <= 18) * 255).astype(np.uint8)
    m = Image.fromarray(np.pad(plain, 1, constant_values=255)).copy()
    ImageDraw.floodfill(m, (0, 0), 128)
    alpha = Image.fromarray(np.where(np.asarray(m)[1:-1, 1:-1] == 128, 0, 255).astype(np.uint8))
    out = rgb.copy()
    out.putalpha(alpha)
    return out.crop(alpha.getbbox()) if alpha.getbbox() else out


class PlaceWeapon:
    """Pastes a weapon onto the picture before it is redrawn."""
    @classmethod
    def INPUT_TYPES(cls):
        f = lambda d, lo, hi, step: ("FLOAT", {"default": d, "min": lo, "max": hi, "step": step})
        return {"required": {"image": ("IMAGE",), "weapon": ("IMAGE",), "use": ("BOOLEAN", {"default": False}),
                             "left_right": f(0.5, -0.5, 1.5, 0.01), "up_down": f(0.5, -0.5, 1.5, 0.01),
                             "size": f(0.5, 0.05, 2.0, 0.01), "angle": f(0.0, -180.0, 180.0, 1.0),
                             "mirror": ("BOOLEAN", {"default": False})}}

    RETURN_TYPES = ("IMAGE",)
    FUNCTION = "run"
    CATEGORY = "image"

    def run(self, image, weapon, use, left_right, up_down, size, angle, mirror):
        if not use:
            return (image,)
        to_pil = lambda t: Image.fromarray((t.cpu().numpy() * 255).clip(0, 255).astype(np.uint8)).convert("RGB")
        w = _cut(to_pil(weapon[0]))
        if mirror:
            w = w.transpose(Image.FLIP_LEFT_RIGHT)
        out = []
        for img in image:
            base = to_pil(img)
            k = size * base.height / max(w.size)
            s = w.resize((max(1, round(w.width * k)), max(1, round(w.height * k))), Image.LANCZOS)
            s = s.rotate(-angle, expand=True, resample=Image.BICUBIC)   # positive turns clockwise
            base.paste(s, (round(left_right * base.width - s.width / 2), round(up_down * base.height - s.height / 2)), s)
            out.append(torch.from_numpy(np.asarray(base).astype(np.float32) / 255.0))
        return (torch.stack(out),)


NODE_CLASS_MAPPINGS = {"PlaceWeapon": PlaceWeapon}
NODE_DISPLAY_NAME_MAPPINGS = {"PlaceWeapon": "Place Weapon"}
