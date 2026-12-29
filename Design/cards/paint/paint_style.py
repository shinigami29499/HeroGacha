"""Paints a hero side by side with the first picture (Lielle, hush, seed 24), so that he or she takes over its way of drawing.
Both pictures are painted in one go with the recipe's own settings; in the self-attention the hero also looks at Lielle's picture
(the published StyleAligned method: shared keys and values, queries and keys brought to the same mean and spread). Nothing is downloaded or trained.
Job keys as in paint_cards.py, plus "share": list of 0..1, how much the hero looks at Lielle, "from": first step of the 28 at which this begins (colours settle in the first steps, lines and cloth later). "start" + "much": begins from start/<start>.png (832 x 1472) at these strengths instead of from nothing, while Lielle begins from her own finished picture; so the hero keeps his or her own colours and place. The size is always that of the first picture, unless the job has "square": then 1024 x 1024 (skill pictures), and Lielle's side is held at every step on a square piece of her finished picture. A start picture must have the same size.
Run from D:/AnimeArt: env/Scripts/python.exe HeroGacha/cards-xl/paint_style.py jobs.json [name filter]; DRAFT=1 = first pass only."""
import json, os, sys, time
from PIL import Image
os.environ["HF_HOME"] = "D:/AnimeArt/hf"
import torch
import torch.nn.functional as F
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

def pair(good, bad, n=4):
    assert max(len(pipe.tokenizer(t, add_special_tokens=False).input_ids) for t in (good, bad)) <= n * 75, "text too long"
    (c1, p1), (c2, p2) = encode(good, n), encode(bad, n)
    return torch.cat([c1, c2]), torch.cat([p1, p2])

hush = next(j for j in json.load(open("HeroGacha/rapier/jobs/drafts2.json", encoding="utf-8")) if j["name"] == "rapier2-hush")
rc, rp = (t.half() for t in pair(hush["prompt"] + QUALITY, NEGATIVE + ", " + hush["negative"]))
todo = []
for job in jobs:
    if only and only not in job["name"]: continue
    c, p = pair(job["prompt"] + QUALITY, NEGATIVE + ", " + job.get("negative", ""))
    todo.append((job, c.half(), p.half()))
pipe.text_encoder = pipe.text_encoder_2 = None; import gc; gc.collect(); torch.cuda.empty_cache()
pipe.vae.config.force_upcast = True
pipe.unet.enable_layerwise_casting(storage_dtype=torch.float8_e4m3fn, compute_dtype=torch.float16)

class Share:
    """Self-attention of a pair [Lielle, hero]; a single picture goes through as usual."""
    w = 1.0
    def __call__(self, attn, x, encoder_hidden_states=None, attention_mask=None, **_):
        b, n, _c = x.shape; h = attn.heads
        q, k, v = (f(x).view(b, n, h, -1).transpose(1, 2) for f in (attn.to_q, attn.to_k, attn.to_v))
        out = F.scaled_dot_product_attention(q, k, v)
        if b == 2 and Share.w > 0:
            def like(t):
                r, m = t[:1].float(), t[1:].float()
                return ((m - m.mean(2, True)) / (m.std(2, keepdim=True) + 1e-5) * r.std(2, keepdim=True) + r.mean(2, True)).to(t.dtype)
            both = F.scaled_dot_product_attention(like(q), torch.cat([like(k), k[:1]], 2), torch.cat([v[1:], v[:1]], 2))
            out = torch.cat([out[:1], out[1:] * (1 - Share.w) + both * Share.w])
        return attn.to_out[1](attn.to_out[0](out.transpose(1, 2).reshape(b, n, -1)))

old = pipe.unet.attn_processors
pipe.unet.set_attn_processor({k: Share() if "attn1" in k else p for k, p in old.items()})
plain = pipe.unet.forward
def halves(sample, t, encoder_hidden_states=None, added_cond_kwargs=None, **kw):
    """The four pictures of a step go through in two pairs, for the 8 GB of the card."""
    if sample.shape[0] != 4: return plain(sample, t, encoder_hidden_states=encoder_hidden_states, added_cond_kwargs=added_cond_kwargs, **kw)
    r = [plain(sample[i:i + 2], t, encoder_hidden_states=encoder_hidden_states[i:i + 2], added_cond_kwargs={k: a[i:i + 2] for k, a in added_cond_kwargs.items()}, **kw)[0] for i in (0, 2)]
    return (torch.cat(r),)
pipe.unet.forward = halves
held = None
if any(j.get("square") for j, _c, _p in todo):          # her upper body, as large as in a skill picture
    square_ref = Image.open("HeroGacha/cards-xl/out/ref-hush.png").convert("RGB").crop((0, 120, 832, 952)).resize((1024, 1024), 1)
    vae = pipe.vae.to("cuda", torch.float32)
    with torch.no_grad(): held = (vae.encode(pipe.image_processor.preprocess(square_ref).to("cuda", torch.float32)).latent_dist.mode() * vae.config.scaling_factor).cpu()
    pipe.vae.to("cpu", torch.float16); torch.cuda.empty_cache()
pipe.enable_model_cpu_offload()
pipe.vae.enable_tiling(); pipe.vae.enable_slicing()
refine = StableDiffusionXLImg2ImgPipeline(**pipe.components)
w, h = hush["size"]; draft = os.environ.get("DRAFT")
gen = lambda s: torch.Generator("cpu").manual_seed(s)
for job, c, p in todo:
    for seed in job["seeds"]:
        for share, much in [(a, b) for a in job.get("share", [1]) for b in job.get("much", [0])]:
            path = f"HeroGacha/cards-xl/out/{job['name']}-s{round(share * 100)}{'f%d' % job['from'] if job.get('from') else ''}{'m%d' % round(much * 100) if much else ''}-{seed}{'-draft' if draft else ''}.png"
            if os.path.exists(path): continue
            t = time.time(); Share.w = share
            Share.full, first = share, job.get('from', 0); Share.w = 0 if first else share
            def begin(p_, i, t_, kw, first=first, square=job.get("square")):
                Share.w = Share.full if i + 1 >= first else 0
                if square:
                    z, s = kw["latents"], p_.scheduler.sigmas[p_.scheduler.step_index]
                    z[:1] = held.to(z) + s.to(z) * torch.randn(held.shape, generator=torch.Generator("cpu").manual_seed(i)).to(z)
                return kw
            two = lambda a, i: torch.cat([(rc, rp)[a][i:i + 1], (c, p)[a][i:i + 1]])
            args = dict(prompt_embeds=two(0, 0), negative_prompt_embeds=two(0, 1), pooled_prompt_embeds=two(1, 0), negative_pooled_prompt_embeds=two(1, 1),
                        num_inference_steps=28, guidance_scale=5.5, callback_on_step_end=begin, generator=[gen(24), gen(seed)])
            if job.get("square"):
                if much: img = refine(image=[square_ref, Image.open(f"HeroGacha/cards-xl/start/{job['start']}.png").convert("RGB")], strength=much, **args).images[1]
                else: img = pipe(width=1024, height=1024, **args).images[1]
            elif much: ref, img = refine(image=[Image.open("HeroGacha/cards-xl/out/ref-hush.png").convert("RGB"), Image.open(f"HeroGacha/cards-xl/start/{job['start']}.png").convert("RGB")], strength=much, **args).images
            else: ref, img = pipe(width=w, height=h, **args).images
            if not os.path.exists("HeroGacha/cards-xl/out/ref-hush.png"): ref.save("HeroGacha/cards-xl/out/ref-hush.png")
            if not draft:
                img.save(path[:-4] + "-draft.png")
                big = img.resize((int(img.width * 1.5) // 8 * 8, int(img.height * 1.5) // 8 * 8), 1)
                img = refine(prompt_embeds=c[:1], negative_prompt_embeds=c[1:], pooled_prompt_embeds=p[:1], negative_pooled_prompt_embeds=p[1:],
                             image=big, strength=0.4, num_inference_steps=28, guidance_scale=5.5, generator=gen(seed)).images[0]
            img.save(path); print(path, round(time.time() - t), "s", flush=True)
