"""Paints one part of a picture again, bigger, and lays it back with a soft edge: faces, hands. The recipe's model, words and settings.
Run from D:/AnimeArt: env/Scripts/python.exe HeroGacha/cards-xl/paint_part.py jobs.json [name filter]
Job: name, picture (path below cards-xl), box [x0,y0,x1,y1] in its pixels, prompt, negative, much (list), seeds. The part is painted at about 1024 x 1024.
Results: out/<name>-<much>-<seed>.png, the whole picture. A job with "then": true begins from the result of the job before it."""
import sys, pathlib
s = open("HeroGacha/cards-xl/paint_over.py", encoding="utf-8").read(); exec(s[:s.index("for job, c, p in todo:")])
import numpy as np
from PIL import ImageFilter, ImageDraw
last = None
for job, c, p in todo:
    whole = last if job.get("then") else Image.open("HeroGacha/cards-xl/" + job["picture"]).convert("RGB"); b = job["box"]; part = whole.crop(b); k = (1024 * 1024 / (part.width * part.height)) ** .5
    size = round(part.width * k / 64) * 64, round(part.height * k / 64) * 64; first = part.resize(size, 1)
    for seed in job.get("seeds", [24]):
        for much in job["much"]:
            t = time.time(); args = dict(prompt_embeds=c[:1], negative_prompt_embeds=c[1:], pooled_prompt_embeds=p[:1], negative_pooled_prompt_embeds=p[1:])
            img = refine(**args, image=first, strength=much, num_inference_steps=28, guidance_scale=5.5, generator=torch.Generator("cpu").manual_seed(seed)).images[0].resize(part.size, 1)
            e = max(6, min(part.size) // 14); m = Image.new("L", part.size); ImageDraw.Draw(m).rounded_rectangle((e, e, part.width - e, part.height - e), e * 2, fill=255); out = whole.copy(); out.paste(img, b[:2], m.filter(ImageFilter.GaussianBlur(e / 2)))
            path = f"HeroGacha/cards-xl/out/{job['name']}-{round(much * 100)}-{seed}.png"; out.save(path); last = out; print(path, round(time.time() - t), "s", flush=True)
