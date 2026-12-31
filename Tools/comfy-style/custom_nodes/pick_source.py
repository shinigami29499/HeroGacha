class PickSource:
    """Draws from the pose sketch when switched on, else from the character art."""
    @classmethod
    def INPUT_TYPES(cls):
        f = lambda d: ("FLOAT", {"default": d, "min": 0.0, "max": 1.0, "step": 0.05})
        return {"required": {"art": ("IMAGE",), "sketch": ("IMAGE",), "use_sketch": ("BOOLEAN", {"default": False}),
                             "denoise_art": f(0.5), "denoise_sketch": f(0.75)}}

    RETURN_TYPES = ("IMAGE", "FLOAT")
    RETURN_NAMES = ("image", "denoise")
    FUNCTION = "run"
    CATEGORY = "image"

    def run(self, art, sketch, use_sketch, denoise_art, denoise_sketch):
        return (sketch, denoise_sketch) if use_sketch else (art, denoise_art)


NODE_CLASS_MAPPINGS = {"PickSource": PickSource}
NODE_DISPLAY_NAME_MAPPINGS = {"PickSource": "Art or Pose Sketch"}
