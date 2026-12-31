import math
import numpy as np, torch
from PIL import Image, ImageDraw

# OpenPose body points: nose neck r_shoulder r_elbow r_wrist l_shoulder l_elbow l_wrist r_hip r_knee r_ankle l_hip l_knee l_ankle r_eye l_eye r_ear l_ear
# Measured in head heights, 7 to a standing figure: x from the middle, y from the top of the head.
# Bones keep the same length in every pose; "r" is the character's right, on the left of the picture.
def _pose(head, neck, arms, hips, legs):
    """head (x, y of the face), neck, then each limb as two angles in degrees (0 = straight down, + = picture right)."""
    def step(p, deg, n):
        a = math.radians(deg)
        return (p[0] + n * math.sin(a), p[1] + n * math.cos(a))
    hx, hy = head
    limbs = []
    for side, (upper, lower) in zip((-1, 1), arms):
        sh = (neck[0] + side * 0.75, neck[1] + 0.1)
        el = step(sh, upper, 1.15)
        limbs.append((sh, el, step(el, lower, 1.0)))
    for side, (thigh, shin) in zip((-1, 1), legs):
        hip = (hips[0] + side * 0.4, hips[1])
        knee = step(hip, thigh, 1.6)
        limbs.append((hip, knee, step(knee, shin, 1.6)))
    face = [(hx - 0.17, hy - 0.1), (hx + 0.17, hy - 0.1), (hx - 0.36, hy), (hx + 0.36, hy)]
    return [(hx, hy), neck] + [p for limb in limbs for p in limb] + face


POSES = {
    "stand": _pose((0, 0.62), (0, 1.25), [(-9, -4), (9, 4)], (0, 3.45), [(-2, 0), (2, 0)]),
    "lunge": _pose((-0.5, 1.22), (-0.3, 1.85), [(-80, -90), (115, 135)], (0, 3.9), [(-72, -8), (48, 58)]),
    "ready": _pose((-0.1, 0.92), (0, 1.55), [(-45, -115), (40, 70)], (0, 3.75), [(-32, -12), (32, 14)]),
    "raise both": _pose((0, 0.72), (0, 1.35), [(-125, -160), (125, 160)], (0, 3.55), [(-5, -2), (5, 2)]),
}
LIMBS = [(1,2),(1,5),(2,3),(3,4),(5,6),(6,7),(1,8),(8,9),(9,10),(1,11),(11,12),(12,13),(1,0),(0,14),(14,16),(0,15),(15,17)]
COLOURS = [(255,0,0),(255,85,0),(255,170,0),(255,255,0),(170,255,0),(85,255,0),(0,255,0),(0,255,85),(0,255,170),(0,255,255),(0,170,255),(0,85,255),(0,0,255),(85,0,255),(170,0,255),(255,0,255),(255,0,170),(255,0,85)]


class StickPose:
    """Draws an OpenPose stick figure for the pose ControlNet."""
    @classmethod
    def INPUT_TYPES(cls):
        return {"required": {"pose": (list(POSES),), "mirror": ("BOOLEAN", {"default": False}),
                             "width": ("INT", {"default": 832, "min": 256, "max": 2048, "step": 64}),
                             "height": ("INT", {"default": 1216, "min": 256, "max": 2048, "step": 64})}}

    RETURN_TYPES = ("IMAGE",)
    FUNCTION = "run"
    CATEGORY = "image"

    def run(self, pose, mirror, width, height):
        # one unit is a head: the same figure on any canvas shape, so the ratio never stretches
        u = min(height * 0.92 / 7.0, width * 0.46 / max(abs(x) for x, _ in POSES[pose]))
        top = (height - 7.0 * u) / 2
        pts = [(width / 2 + (-x if mirror else x) * u, top + y * u) for x, y in POSES[pose]]
        lines = Image.new("RGB", (width, height))
        d, t = ImageDraw.Draw(lines), max(6, width // 100)
        for (a, b), c in zip(LIMBS, COLOURS):
            d.line([pts[a], pts[b]], fill=c, width=t)
        img = Image.fromarray((np.asarray(lines) * 0.6).astype(np.uint8))
        d = ImageDraw.Draw(img)
        for (x, y), c in zip(pts, COLOURS):
            d.ellipse([x - t, y - t, x + t, y + t], fill=c)
        return (torch.from_numpy(np.asarray(img).astype(np.float32) / 255.0)[None],)


NODE_CLASS_MAPPINGS = {"StickPose": StickPose}
NODE_DISPLAY_NAME_MAPPINGS = {"StickPose": "Stick Pose"}
