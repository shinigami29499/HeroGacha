"""Cuts the figure out of its plain background, same size: python cut_one.py in.png out.png"""
import sys, numpy as np, onnxruntime as ort
from PIL import Image
S = ort.InferenceSession("D:/AnimeArt/seg/isnetis.onnx", providers=["CPUExecutionProvider"])
im = Image.open(sys.argv[1]).convert("RGB"); w, h = im.size; k = 1024 / max(w, h)
a = np.zeros((1024, 1024, 3), np.float32); nw, nh = int(w * k), int(h * k); x, y = (1024 - nw) // 2, (1024 - nh) // 2
a[y:y+nh, x:x+nw] = np.asarray(im.resize((nw, nh), 1), np.float32) / 255
m = S.run(None, {S.get_inputs()[0].name: a.transpose(2, 0, 1)[None]})[0][0, 0][y:y+nh, x:x+nw]
m = np.asarray(Image.fromarray((m.clip(0, 1) * 255).astype(np.uint8)).resize((w, h), 1), np.float32) / 255
m = ((m - .1) / .8).clip(0, 1)[..., None]
rgb = np.asarray(im, np.float32); back = np.median(np.concatenate([rgb[:8].reshape(-1, 3), rgb[:, :8].reshape(-1, 3)]), 0)
rgb = np.where(m > .02, ((rgb - back * (1 - m)) / np.maximum(m, .02)).clip(0, 255), 0)
Image.fromarray(np.concatenate([rgb, m * 255], 2).astype(np.uint8), "RGBA").save(sys.argv[2])
