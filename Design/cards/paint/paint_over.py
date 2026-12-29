"""Paints a hero over a starting picture (HeroGacha/cards-xl/start), whose head already sits on the mark, in the style of the first picture: same model, steps, guidance, quality words and second pass.
much: how strongly it is painted over, 0 to 1. Run from D:/AnimeArt: env/Scripts/python.exe HeroGacha/cards-xl/paint_over.py jobs.json [name filter]; DRAFT=1: only the first pass."""
import json, os, sys, time
os.environ["HF_HOME"] = "D:/AnimeArt/hf"
import torch
from PIL import Image
from diffusers import StableDiffusionXLPipeline, StableDiffusionXLImg2ImgPipeline, EulerAncestralDiscreteScheduler

QUALITY = ", safe, masterpiece, high score, great score, absurdres"
NEGATIVE = ("nsfw, cleavage, bare shoulders, midriff, child, loli, lowres, bad anatomy, bad hands, text, error, missing finger, "
            "extra digits, fewer digits, cropped, worst quality, low quality, low score, bad score, average score, "
            "signature, watermark, username, blurry, 3d, multiple views")

jobs = json.load(open(sys.argv[1], encoding="utf-8"))
only = sys.argv[2] if len(sys.argv) > 2 else ""
pipe = StableDiffusionXLPipeline.from_single_file("animagine-xl-4.0-opt.safetensors", torch_dtype=torch.float16,
                                                  config="D:/AnimeArt/config")
pipe.scheduler = EulerAncestralDiscreteScheduler.from_config(pipe.scheduler.config)
pipe.text_encoder.to('cuda', torch.float32); pipe.text_encoder_2.to('cuda', torch.float32)          # the words on the graphics card: 5 s instead of a minute

def encode(text, chunks):
    """Long texts go through the encoders in pieces of 75 tokens."""
    parts, pooled = [], None
    for tok, enc in ((pipe.tokenizer, pipe.text_encoder), (pipe.tokenizer_2, pipe.text_encoder_2)):
        ids = tok(text, add_special_tokens=False, truncation=False).input_ids
        out = []
        for i in range(chunks):
            piece = ids[i * 75:(i + 1) * 75]
            pad = tok.pad_token_id if tok.pad_token_id is not None else tok.eos_token_id
            row = [tok.bos_token_id] + piece + [tok.eos_token_id] + [pad] * (75 - len(piece))
            with torch.no_grad(): r = enc(torch.tensor([row], device='cuda'), output_hidden_states=True)
            out.append(r.hidden_states[-2].cpu())
            if i == 0 and enc is pipe.text_encoder_2: pooled = r[0].cpu()
        parts.append(torch.cat(out, 1))
    return torch.cat(parts, -1), pooled

def pair(good, bad):
    n = max(-(-len(pipe.tokenizer(t, add_special_tokens=False).input_ids) // 75) for t in (good, bad))
    (c1, p1), (c2, p2) = encode(good, n), encode(bad, n)
    return torch.cat([c1, c2]), torch.cat([p1, p2])

todo = []
for job in jobs:
    if only and only not in job["name"]: continue
    c, p = pair(job["prompt"] + QUALITY, NEGATIVE + ", " + job.get("negative", ""))
    todo.append((job, c.half(), p.half()))
pipe.text_encoder = pipe.text_encoder_2 = None; import gc; gc.collect(); torch.cuda.empty_cache()
pipe.vae.config.force_upcast = True
if os.environ.get("SMALL"): pipe.unet.enable_layerwise_casting(storage_dtype=torch.float8_e4m3fn, compute_dtype=torch.float16)  # half the memory, for when a game is running
pipe.enable_model_cpu_offload()
pipe.vae.enable_tiling()
refine = StableDiffusionXLImg2ImgPipeline(**pipe.components)
for job, c, p in todo:
    first = Image.open(f"HeroGacha/cards-xl/start/{job['start']}.png").convert("RGB"); w, h = first.size
    for seed in job.get("seeds", [1]):
        for much in job["much"]:
            path = f"HeroGacha/cards-xl/out/{job['name']}-{round(much * 100)}-{seed}{'-draft' if os.environ.get('DRAFT') else ''}.png"
            if os.path.exists(path): continue
            t = time.time(); args = dict(prompt_embeds=c[:1], negative_prompt_embeds=c[1:], pooled_prompt_embeds=p[:1], negative_pooled_prompt_embeds=p[1:])
            img = refine(**args, image=first, strength=much, num_inference_steps=28, guidance_scale=5.5, generator=torch.Generator("cpu").manual_seed(seed)).images[0]
            if job.get("fine") and not os.environ.get("DRAFT"):
                k = job["fine"]; big = img.resize((int(w * k) // 8 * 8, int(h * k) // 8 * 8), 1)
                img = refine(**args, image=big, strength=0.4, num_inference_steps=28, guidance_scale=5.5, generator=torch.Generator("cpu").manual_seed(seed)).images[0]
            img.save(path); print(path, round(time.time() - t), "s", flush=True)
