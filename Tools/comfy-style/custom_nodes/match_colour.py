import numpy as np, torch
from PIL import Image


def _lab(t):
    a = np.asarray(Image.fromarray((t.cpu().numpy() * 255).clip(0, 255).astype(np.uint8)).convert('LAB')).astype(np.float32)
    a[..., 1:] = np.where(a[..., 1:] > 127, a[..., 1:] - 256, a[..., 1:])
    return a


class MatchColour:
    """Moves a picture's colour and light towards a reference picture."""
    @classmethod
    def INPUT_TYPES(cls):
        return {"required": {"image": ("IMAGE",), "reference": ("IMAGE",),
                             "strength": ("FLOAT", {"default": 0.8, "min": 0.0, "max": 1.0, "step": 0.05})}}

    RETURN_TYPES = ("IMAGE",)
    FUNCTION = "run"
    CATEGORY = "image"

    def run(self, image, reference, strength):
        r = _lab(reference[0])
        out = []
        for img in image:
            a = _lab(img)
            o = (a - a.mean((0, 1))) / (a.std((0, 1)) + 1e-5) * r.std((0, 1)) + r.mean((0, 1))
            o = a + (o - a) * strength
            o[..., 0] = o[..., 0].clip(0, 255)
            o[..., 1:] = o[..., 1:].clip(-128, 127)
            o = np.round(o).astype(np.int16)
            o[..., 1:] %= 256
            rgb = Image.fromarray(o.astype(np.uint8), 'LAB').convert('RGB')
            out.append(torch.from_numpy(np.asarray(rgb).astype(np.float32) / 255.0))
        return (torch.stack(out),)


NODE_CLASS_MAPPINGS = {"MatchColour": MatchColour}
NODE_DISPLAY_NAME_MAPPINGS = {"MatchColour": "Match Colour to Reference"}
