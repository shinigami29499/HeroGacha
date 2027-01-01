"""backgrounds.py : the one flow for all background art (Design/BACKGROUNDS.md), in the owner's ComfyUI at 127.0.0.1:8188.

Run with ComfyUI's own Python (it has Pillow and numpy), from the project folder:
    python backgrounds.py save                      puts the four workflows into ComfyUI's list (folder "Backgrounds")
    python backgrounds.py draw story "subject" [--seed 7] [--name gold] [--out folder]
    python backgrounds.py draw picture "subject" --from place.png [--far 0.55]   a new picture from a given one
    python backgrounds.py place ford,kiln story,ground   the story's places (Design/backgrounds/places.json), same words and seed every time
    python backgrounds.py preview ground.png out.jpg   the ground as the battle camera sees it
    python backgrounds.py free                      unloads ComfyUI's models ("draw" and "place" do it when they end, unless COMFY_KEEP is set)
kinds: story, theme, menu, ground, picture. "draw" is heavy work: run it through .claude/scripts/heavy.py.
"""
import io, json, os, re, sys, time, urllib.parse, urllib.request, uuid
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

sys.dont_write_bytecode = True
HERE = os.path.dirname(os.path.abspath(__file__))
HOST = os.environ.get('COMFY', 'http://127.0.0.1:8188')
MODEL = 'waiIllustrious-v17.safetensors'
GUIDE = 'ground_layout.png'
OUT = 'D:/AnimeArt/HeroGacha/work/backgrounds-2027-01-01'
PLACES = os.path.join(HERE, '..', '..', 'Design', 'backgrounds', 'places.json')
REFERENCE = 'place_reference.png'

# The style, the same words for every kind (Design/BACKGROUNDS.md). Only the subject changes.
STYLE = ('no humans, anime background art, painterly, soft gradient shading, delicate thin lineart, soft diffuse warm light, '
         'gentle rim light, pastel colors, large simple shapes, clean composition, masterpiece, best quality, amazing quality, very aesthetic, absurdres')
AVOID = ('1girl, 1boy, person, people, crowd, silhouette of a person, character, animal, face, text, watermark, signature, logo, '
         'frame, border, white border, black border, letterbox, picture frame, 3d, photorealistic, photo, high contrast, oversaturated, hard shading, flat color, sketch, modern, '
         'car, technology, power lines, hooded figure, cross, crucifix, clock, lowres,blurry, bad quality, worst quality, jpeg artifacts, nsfw')

# first: width and height of the first pass; up: how much larger the detail pass is; size: what comes out
KINDS = {
    'story': dict(title='1 Story background', first=(1536, 704), up=1.5, size=(2048, 944),
                  words='scenery, wide shot, eye level view, deep space with foreground, middle ground and far distance, calm lower third',
                  subject='holy city of white stone with golden domes, long golden banners, broad stairs up to a great cathedral, sunrise, pale blue and cream sky'),
    'theme': dict(title='2 Theme art', first=(1344, 768), up=1.5, size=(2560, 1440),
                  words='scenery, cinematic wide shot, epic vista, one great landmark as focal point, dramatic sky, low horizon, light rays, floating petals',
                  subject='a lone great white tower above four realms, golden city, silver lake, red mountain fortress and misty bamboo hills, broken halo of light in the dawn sky'),
    'menu': dict(title='3 Menu screen background', first=(1536, 640), up=1.5, size=(2592, 1080),
                 words='scenery, wide shot, focal point on the right side, large calm empty space on the left, soft depth of field, low contrast, quiet mood',
                 subject='stone terrace with white columns and flowering branches overlooking a sea of clouds, golden morning'),
    'ground': dict(title='4 Battle ground, seen from above', first=(1280, 896), up=1.5, size=(2560, 1792),
                   words='scenery, ground texture, top-down view, directly from above, orthographic, flat ground filling the whole picture, '
                         'no horizon, no sky, open middle, seen from high above, small scale details, fine painted ground texture everywhere, muted midtones, '
                         'evenly lit, overcast noon daylight, everything lies flat',
                   subject='old temple courtyard, large irregular flagstones of pale stone, moss in the joints, a few fallen petals, short grass, moss and tiny flowers at the far and near edges'),
}
FROM = dict(title='5 From a picture', words='scenery, ' + STYLE, subject='the same place at night, moonlight, lanterns lit')
# ground only: the drawing is done in stages, and between two stages the half finished picture is shifted by half its
# width, so that its left and right sides are drawn in the middle too and meet. (first step, last step, of how many)
GROUND_PASS = [(19, 25, 42), (25, 31, 42), (31, 36, 42), (36, 42, 42)]
EARTH_PASS = [(21, 26, 42), (26, 31, 42), (31, 36, 42), (36, 42, 42)]          # closer to the layout, or its pebbles are painted away
SNOW_PASS = [(28, 32, 42), (32, 36, 42), (36, 39, 42), (39, 42, 42)]          # closest, or the wind ridges are smoothed away
GROUND_DETAIL = [(27, 33, 45), (33, 39, 45), (39, 45, 45)]


def graph(kind, seed=7, subject=None, prefix=None, guide=GUIDE, far=.55, paved=True):
    if kind == 'picture':
        return from_picture(seed, subject, prefix, guide if guide != GUIDE else REFERENCE, far)
    k = KINDS[kind]; w, h = k['first']; ground = kind == 'ground'
    g = {}
    def node(i, cls, title, **inputs):
        g[str(i)] = {'class_type': cls, '_meta': {'title': title}, 'inputs': inputs}
    node(1, 'CheckpointLoaderSimple', 'Model', ckpt_name=MODEL)
    node(2, 'PrimitiveStringMultiline', 'SUBJECT: change only this', value=subject or k['subject'])
    node(3, 'StringConcatenate', 'Style words (leave)', string_a=['2', 0], string_b=k['words'] + ', ' + (STYLE.replace('gentle rim light, ', '').replace('large simple shapes, clean composition', 'richly detailed ground') if ground else STYLE), delimiter=', ')
    node(4, 'CLIPTextEncode', 'Prompt', text=['3', 0], clip=['1', 1])
    node(5, 'CLIPTextEncode', 'Avoid (leave)', text=AVOID + (', perspective, vanishing point, horizon, sky, building, wall, brick wall, bricks, side view, cart, basket, crate, barrel, lamp, lantern, furniture, table, bottle, weapon, fire, flame, campfire, glow, sparks, spotlight, hole, pit, crater, vortex, night, darkness, shadow, cast shadow, vignette, tall grass, grass blades, boulder, hedge, fence, post, concentric circles, raindrops, dog, cat, bird, insect, white line, road marking, stripe, streak, smooth flat colour, blurry ground, close-up, blade of grass, egg, emblem, ornament, filigree, broom, stick, tool, wheel, tire, ripple rings, mouse, rat, rodent, fish, ring, circle, radial pattern, candle' if ground else ''), clip=['1', 1])
    if ground:
        node(6, 'LoadImage', 'Layout from above (leave)', image=guide)
        node(12, 'SeamlessTilingVAE', 'Left meets right', vae=['1', 2], tile_x=True, tile_y=False)
        node(7, 'VAEEncode', 'Layout', pixels=['6', 0], vae=['12', 0])
        node(13, 'PrimitiveInt', 'SEED: which picture', value=seed)
        next_id = [100]

        def add(cls, title, **inputs):
            next_id[0] += 1
            node(next_id[0] - 1, cls, title, **inputs)
            return [str(next_id[0] - 1), 0]

        def shift(latent, width, height):
            half = width // 2
            left = add('LatentCrop', 'Left half', samples=latent, width=half, height=height, x=0, y=0)
            right = add('LatentCrop', 'Right half', samples=latent, width=half, height=height, x=half, y=0)
            moved = add('LatentComposite', 'Right half goes left', samples_to=latent, samples_from=right, x=0, y=0, feather=0)
            return add('LatentComposite', 'Left half goes right', samples_to=moved, samples_from=left, x=half, y=0, feather=0)

        def stages(latent, plan, width, height, cfg, title, shift_first):
            for i, (first, last, total) in enumerate(plan):
                if i or shift_first:
                    latent = shift(latent, width, height)
                latent = add('KSamplerAdvanced', title, model=['1', 0], add_noise='disable' if i else 'enable', noise_seed=['13', 0], steps=total,
                             cfg=cfg, sampler_name='euler', scheduler='normal', positive=['4', 0], negative=['5', 0], latent_image=latent,
                             start_at_step=first, end_at_step=last, return_with_leftover_noise='disable' if last == total else 'enable')
            return latent

        drawn = stages(['7', 0], SNOW_PASS if paved == 'snow' else EARTH_PASS if paved in (False, 'ice') else GROUND_PASS, w, h, 5.0, 'Draw', False)
    else:
        node(7, 'EmptyLatentImage', 'Size (leave)', width=w, height=h, batch_size=1)
        node(8, 'KSampler', 'Draw (seed = which picture)', model=['1', 0], positive=['4', 0], negative=['5', 0], latent_image=['7', 0],
             seed=seed, steps=30, cfg=5.0, sampler_name='euler_ancestral', scheduler='normal', denoise=1.0)
        drawn = ['8', 0]
    if ground:
        big, tall = int(w * k['up']), int(h * k['up'])
        node(9, 'VAEDecodeTiled', 'First picture', samples=drawn, vae=['12', 0], tile_size=512, overlap=64, temporal_size=64, temporal_overlap=8)
        node(14, 'ImageScale', 'Larger', image=['9', 0], upscale_method='lanczos', width=big, height=tall, crop='disabled')
        node(10, 'VAEEncodeTiled', 'Back in', pixels=['14', 0], vae=['12', 0], tile_size=512, overlap=64, temporal_size=64, temporal_overlap=8)
        fine = stages(['10', 0], GROUND_DETAIL, big, tall, 4.5, 'Detail pass', True)
    else:
        node(9, 'LatentUpscaleBy', 'Larger', samples=drawn, upscale_method='bislerp', scale_by=k['up'])
        node(10, 'KSampler', 'Detail pass', model=['1', 0], positive=['4', 0], negative=['5', 0], latent_image=['9', 0],
             seed=seed, steps=18, cfg=4.5, sampler_name='euler_ancestral', scheduler='normal', denoise=.4)
        fine = ['10', 0]
    node(11, 'VAEDecodeTiled', 'Picture', samples=fine, vae=['12', 0] if ground else ['1', 2], tile_size=512, overlap=64, temporal_size=64, temporal_overlap=8)
    last = ['11', 0]
    node(17, 'ImageScale', 'Game size', image=last, upscale_method='lanczos', width=k['size'][0], height=k['size'][1], crop='center')
    node(18, 'SaveImage', 'Saved', images=['17', 0], filename_prefix=prefix or 'backgrounds/' + kind)
    return g


def from_picture(seed, subject, prefix, picture, far):
    """A new picture from a given one: how far it may leave it, and how much of its colours it keeps. The sizes follow the given picture."""
    g = {}
    def node(i, cls, title, **inputs):
        g[str(i)] = {'class_type': cls, '_meta': {'title': title}, 'inputs': inputs}
    node(1, 'CheckpointLoaderSimple', 'Model', ckpt_name=MODEL)
    node(2, 'PrimitiveStringMultiline', 'SUBJECT: change only this', value=subject or FROM['subject'])
    node(3, 'StringConcatenate', 'Style words (leave)', string_a=['2', 0], string_b=FROM['words'], delimiter=', ')
    node(4, 'CLIPTextEncode', 'Prompt', text=['3', 0], clip=['1', 1])
    node(5, 'CLIPTextEncode', 'Avoid (leave)', text=AVOID, clip=['1', 1])
    node(6, 'LoadImage', 'PICTURE: the place to keep', image=picture)
    node(19, 'ImageScaleToTotalPixels', 'Working size (leave)', image=['6', 0], upscale_method='lanczos', megapixels=1.0, resolution_steps=64)
    node(7, 'VAEEncode', 'Picture in', pixels=['19', 0], vae=['1', 2])
    node(8, 'KSampler', 'Draw. HOW FAR = denoise: 0.35 same picture, 0.55 new light, 0.75 new view', model=['1', 0], positive=['4', 0], negative=['5', 0],
         latent_image=['7', 0], seed=seed, steps=30, cfg=5.0, sampler_name='euler_ancestral', scheduler='normal', denoise=far)
    node(9, 'LatentUpscaleBy', 'Larger', samples=['8', 0], upscale_method='bislerp', scale_by=1.5)
    node(10, 'KSampler', 'Detail pass', model=['1', 0], positive=['4', 0], negative=['5', 0], latent_image=['9', 0],
         seed=seed, steps=18, cfg=4.5, sampler_name='euler_ancestral', scheduler='normal', denoise=.3)
    node(11, 'VAEDecodeTiled', 'Picture', samples=['10', 0], vae=['1', 2], tile_size=512, overlap=64, temporal_size=64, temporal_overlap=8)
    node(12, 'MatchColour', 'KEEP COLOURS: 0 new colours, 1 those of the picture', image=['11', 0], reference=['6', 0], strength=.3)
    node(18, 'SaveImage', 'Saved', images=['12', 0], filename_prefix=prefix or 'backgrounds/picture')
    return g


def get(path):
    with urllib.request.urlopen(HOST + path, timeout=60) as r:
        return r.read()


def post(path, data, kind='application/json'):
    with urllib.request.urlopen(urllib.request.Request(HOST + path, data=data, headers={'Content-Type': kind}), timeout=60) as r:
        return r.read()


def layout(lane='#a89c8e', rim='#686a5c', paved=True, even=False):
    """The plan of the battle ground, flat from above: a paved lane in the middle, soft ground at the far and near edges.
    Neutral colours, so that the subject chooses them. The drawing keeps the view from above because of this picture."""
    w, h = KINDS['ground']['first']; r = np.random.default_rng(3)
    mode, paved = paved, paved is True or paved == 'planks'          # False earth, 'ice', 'snow' are bare floors
    if even:
        rim = lane
    low, high = (0, 1) if even else (.2, .84)                        # the band that stones and cracks lie in
    y = np.linspace(0, 1, h)[:, None] * np.ones((1, w))
    edge = np.clip((np.abs(y - .53) - .27) / .12, 0, 1)[..., None]
    def tint(c, least=0):
        rgb = np.array([int(c[i:i + 2], 16) for i in (1, 3, 5)], float)
        return np.minimum(255, rgb * max(1.0, least / max(1.0, rgb @ (.299, .587, .114)))).astype(int)
    lane_, rim_ = tint(lane, 115), tint(rim, 92)
    lane, rim = '#%02x%02x%02x' % tuple(lane_), '#%02x%02x%02x' % tuple(rim_)
    a = tint(lane) * (1 - edge) + tint(rim) * edge
    im = Image.fromarray(a.astype(np.uint8)); d = ImageDraw.Draw(im)
    # irregular flagstones, not rows: rows read as a brick wall. Everything repeats every w pixels, so left meets right.
    cols = round(w / 165); step = w / cols
    base = [(col * step + (j % 2) * step / 2 + r.uniform(-52, 52), y_ + r.uniform(-42, 42))
            for j, y_ in enumerate(range(int(h * (.02 if even else .22)), int(h * (1.0 if even else .86)), 108)) for col in range(cols)]
    pts = np.array([(x + dx, y_) for x, y_ in base for dx in (-w, 0, w)])
    if mode == 'planks':          # boards from left to right, their ends staggered; they repeat too
        for y_ in range(int(h * .2), int(h * .84), 44):
            ends = np.sort(r.uniform(0, w, 3))
            for a_, b_ in zip(ends, [*ends[1:], ends[0] + w]):
                shade = r.uniform(.86, 1.12)
                for dx in (-w, 0, w):
                    d.rectangle([a_ + dx, y_, b_ + dx, y_ + 43], fill=tuple(int(min(255, c * shade)) for c in tint(lane)),
                                outline=tuple(int(c * .42) for c in tint(lane)), width=4)
    for px, py in base if paved and mode != 'planks' else []:
        if not even and (py < h * .32 or py > h * .72) and r.random() < .45:
            continue
        top, bottom = max(py - 240, 0 if even else h * .2), min(py + 240, h if even else h * .85)
        cell = [(px - 240, top), (px + 240, top), (px + 240, bottom), (px - 240, bottom)]
        for qx, qy in pts[(np.hypot(pts[:, 0] - px, pts[:, 1] - py) < 420)]:
            far = np.hypot(qx - px, qy - py)
            if far < 1:
                continue
            nx, ny, lim = (qx - px) / far, (qy - py) / far, far / 2 - 4
            cut = []
            for (ax, ay), (bx, by) in zip(cell, cell[1:] + cell[:1]):
                da, db = (ax - px) * nx + (ay - py) * ny - lim, (bx - px) * nx + (by - py) * ny - lim
                if da <= 0:
                    cut.append((ax, ay))
                if (da < 0) != (db < 0) and da != db:
                    cut.append((ax + (bx - ax) * da / (da - db), ay + (by - ay) * da / (da - db)))
            cell = cut
            if len(cell) < 3:
                break
        if len(cell) >= 3:
            shade = r.uniform(.9, 1.13)
            for dx in (-w, 0, w):
                d.polygon([(x + dx, y_) for x, y_ in cell], fill=tuple(int(min(255, c * shade)) for c in tint(lane)),
                          outline=tuple(int(c * .42) for c in tint(lane)), width=4)
    for n in range(0 if even else 1200 if paved else 2100):
        x, far = r.uniform(0, w), r.random() < .5
        yy = r.uniform(0, h * .22) if far else r.uniform(h * .84, h); s = r.uniform(4, 12); base_ = rim
        if not paved and n >= 1200:          # loose dabs over the lane, so that it is earth and not a flat band
            yy, s, base_ = r.uniform(h * .28, h * .76), r.uniform(5, 16), lane
        shade = r.uniform(.88, 1.12) if base_ == rim else r.uniform(.9, 1.1)
        for dx in (-w, 0, w):
            d.ellipse([x + dx - s, yy - s * .7, x + dx + s, yy + s * .7], fill=tuple(int(min(255, c * shade)) for c in tint(base_)))
    pebbles = np.random.default_rng(11)
    shaded = lambda c, k_: tuple(int(min(255, v * k_)) for v in tint(c))
    if mode == 'snow':
        for n in range(150):                  # long soft wind ridges from left to right, then a few patches of flat rock
            x, yy = pebbles.uniform(0, w), pebbles.uniform(0, h)
            if n < 142:
                rx, ry, shade = pebbles.uniform(50, 170), pebbles.uniform(2, 6), pebbles.choice((.86, 1.14))
            else:
                rx, ry, shade = pebbles.uniform(90, 160), pebbles.uniform(30, 55), .94          # ragged, so that it is rock and not a hole
            turns = np.linspace(0, 2 * np.pi, 13)[:-1]; reach = pebbles.uniform(.6, 1.25, 12) if n >= 142 else np.ones(12)
            for dx in (-w, 0, w):
                d.polygon([(x + dx + np.cos(t) * q * rx, yy + np.sin(t) * q * ry) for t, q in zip(turns, reach)], fill=shaded(lane, shade))
    elif not paved:
        for n in range(900):                  # flat stones (the first 60), pebbles, cracks and straw on the earth
            x, yy = pebbles.uniform(0, w), pebbles.uniform(h * low, h * high)
            if mode == 'ice' and not 520 <= n < 600:
                continue
            if n < 520:
                s = pebbles.uniform(16, 34) if n < 60 else pebbles.uniform(3, 9)
                turns = np.sort(pebbles.uniform(0, 2 * np.pi, 8)); reach = pebbles.uniform(.7, 1.2, 8) * s
                shade = pebbles.uniform(1.05, 1.3) if n % 3 else pebbles.uniform(.72, .9)
                for dx in (-w, 0, w):
                    d.polygon([(x + dx + np.cos(t) * q, yy + np.sin(t) * q * .7) for t, q in zip(turns, reach)],
                              fill=shaded(lane, shade), outline=shaded(lane, .55), width=2)
            else:
                crack = n < 600; way = pebbles.uniform(0, 2 * np.pi); step_ = pebbles.uniform(12, 26) if crack else pebbles.uniform(9, 20)
                line = [(x, yy)]
                for _ in range(4 if crack else 1):
                    way += pebbles.uniform(-.7, .7)
                    line.append((line[-1][0] + np.cos(way) * step_, line[-1][1] + np.sin(way) * step_ * .7))
                for dx in (-w, 0, w):
                    d.line([(a_ + dx, b_) for a_, b_ in line], fill=shaded(lane, .6 if crack else 1.35), width=2)
    im = im.filter(ImageFilter.GaussianBlur(.8))
    soft = pebbles.normal(0, 1, (h // 32, w // 32))          # large patches, repeating from left to right
    soft = np.asarray(Image.fromarray(np.tile(soft, (1, 3)).astype(np.float32)).resize((w * 3, h), Image.BICUBIC))[:, w:2 * w]
    a = np.asarray(im, np.float32) * (1 + soft * (.025 if paved else .06))[..., None] + pebbles.normal(0, 3, (h, w, 1))
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))


def upload(picture=None, name=GUIDE):
    buf = io.BytesIO(); (picture or layout()).save(buf, 'PNG')
    mark = uuid.uuid4().hex
    body = (f'--{mark}\r\nContent-Disposition: form-data; name="image"; filename="{name}"\r\nContent-Type: image/png\r\n\r\n').encode() + buf.getvalue() \
        + f'\r\n--{mark}\r\nContent-Disposition: form-data; name="overwrite"\r\n\r\ntrue\r\n--{mark}--\r\n'.encode()
    post('/upload/image', body, 'multipart/form-data; boundary=' + mark)


def screen(kind, info):
    """The same graph in the form the ComfyUI page opens (its own workflow file)."""
    api = graph(kind)
    title = FROM['title'] if kind == 'picture' else KINDS[kind]['title']
    places = {'1': (0, 0), '2': (0, 160), '3': (460, 160), '4': (900, 0), '5': (900, 260), '6': (460, 480), '7': (900, 520), '8': (1340, 0),
              '9': (1340, 320), '10': (1700, 0), '11': (1700, 320), '12': (2080, 0), '13': (2080, 140), '14': (2080, 280), '15': (2080, 420),
              '16': (2080, 560), '17': (2460, 0), '18': (2460, 170), '19': (460, 800)}
    if kind == 'ground':
        places.update({'12': (460, 800), '13': (900, 800), '17': (3400, 0), '18': (3400, 170)})
        places.update({i: (1340 + (int(i) - 100) // 12 * 300, (int(i) - 100) % 12 * 60) for i in api if int(i) >= 100})
        places.update({'9': (1340, 760), '14': (1700, 760), '10': (2060, 760), '11': (2420, 760)})
    sizes = {'2': (420, 230), '3': (400, 260), '4': (380, 200), '5': (380, 200), '6': (380, 300), '8': (320, 270), '10': (320, 270), '18': (900, 700)}
    nodes, links = [], []
    for i, n in api.items():
        d = info[n['class_type']]
        nodes.append({'id': int(i), 'type': n['class_type'], 'title': n['_meta']['title'], 'pos': list(places[i]), 'size': list(sizes.get(i, (300, 110))),
                      'flags': {'collapsed': True} if int(i) >= 100 else {}, 'order': len(nodes), 'mode': 0, 'properties': {'Node name for S&R': n['class_type']}, 'inputs': [],
                      'outputs': [{'name': name, 'type': t, 'links': []} for name, t in zip(d['output_name'], d['output'])], 'widgets_values': []})
    by = {n['id']: n for n in nodes}
    for i, n in api.items():
        me = by[int(i)]; d = info[n['class_type']]['input']
        for name, spec in {**d.get('required', {}), **d.get('optional', {})}.items():
            t = 'COMBO' if isinstance(spec[0], list) else spec[0]
            widget = t in ('COMBO', 'INT', 'FLOAT', 'STRING', 'BOOLEAN')
            value = n['inputs'].get(name)
            link = isinstance(value, list)
            if widget:
                me['widgets_values'].append((spec[1].get('default', '') if len(spec) > 1 else '') if link else value)
                if len(spec) > 1 and spec[1].get('control_after_generate') is True:
                    me['widgets_values'].append('randomize')
            if link or not widget:
                entry = {'name': name, 'type': t, 'link': None}
                if widget:
                    entry['widget'] = {'name': name}
                if link:
                    source, slot = int(value[0]), value[1]
                    entry['link'] = len(links) + 1
                    by[source]['outputs'][slot]['links'].append(entry['link'])
                    links.append([entry['link'], source, slot, int(i), len(me['inputs']), by[source]['outputs'][slot]['type']])
                me['inputs'].append(entry)
    size = 'about twice the pixels of the given picture' if kind == 'picture' else '%d x %d' % KINDS[kind]['size']
    note = ('## ' + title + '\nWrite what to draw in **SUBJECT** and press Run. Leave the other boxes.\n'
            'Each run makes a new picture (the seed is random; set "control after generate" to fixed to keep one: the SEED box on the battle floor).\n'
            'Result: ' + size + ', in `D:/AnimeArt/comfy-style/out/backgrounds`.\nStyle rule: Design/BACKGROUNDS.md in the project.')
    nodes.append({'id': 900, 'type': 'MarkdownNote', 'title': 'How to use', 'pos': [0, 450], 'size': [420, 240], 'flags': {}, 'order': len(nodes),
                  'mode': 0, 'properties': {}, 'inputs': [], 'outputs': [], 'widgets_values': [note], 'color': '#432', 'bgcolor': '#653'})
    return {'id': str(uuid.uuid5(uuid.NAMESPACE_URL, 'herogacha-backgrounds-' + kind)), 'revision': 0, 'last_node_id': 900, 'last_link_id': len(links),
            'nodes': nodes, 'links': links, 'groups': [], 'config': {}, 'extra': {}, 'version': 0.4}


def save():
    info = json.loads(get('/object_info'))
    upload()
    upload(Image.new('RGB', (1536, 704), (90, 100, 130)), REFERENCE)
    folder = os.path.join(HERE, 'workflows', 'Backgrounds'); os.makedirs(folder, exist_ok=True)
    for kind, k in [*KINDS.items(), ('picture', FROM)]:
        text = json.dumps(screen(kind, info), indent=1)
        with open(os.path.join(folder, k['title'] + '.json'), 'w', encoding='utf-8', newline='\n') as f:
            f.write(text)
        name = urllib.parse.quote('workflows/Backgrounds/' + k['title'] + '.json', safe='')
        post('/userdata/' + name + '?overwrite=true', text.encode())
        print('saved: Backgrounds/' + k['title'])


def busy():
    q = json.loads(get('/queue'))
    return [x[1] for x in q['queue_running'] + q['queue_pending']]


def free():
    """Unloads ComfyUI's models after a batch: they hold about 11 GB that builds and renders need. With a job running, ComfyUI does it after that job."""
    post('/free', json.dumps({'unload_models': True, 'free_memory': True}).encode())


def draw(kind, subject, seed, name, out, guide=GUIDE, far=.55, paved=True, avoid=None):
    if kind == 'ground' and guide == GUIDE:
        upload()
    if os.path.exists(os.path.join(OUT, 'HOLD')):          # somebody else needs the memory (a release build)
        sys.exit('held: remove ' + OUT + '/HOLD to draw again')
    g = graph(kind, seed, subject, 'backgrounds/' + (name or kind), guide, far, paved)
    if not re.search(r'\b(snow|ice|icy)\b', g['2']['inputs']['value']):
        g['5']['inputs']['text'] += ', snow, winter'
    if avoid:
        g['5']['inputs']['text'] += ', ' + avoid
    start = time.time()
    while busy():          # somebody else is drawing (the owner's cards go first)
        if time.time() - start > 3600:
            sys.exit('ComfyUI was busy for an hour, nothing added')
        time.sleep(10)
    pid = json.loads(post('/prompt', json.dumps({'prompt': g}).encode()))['prompt_id']
    start = time.time()
    while True:
        done = json.loads(get('/history/' + pid))
        if pid in done:
            break
        if pid not in busy():
            time.sleep(5); done = json.loads(get('/history/' + pid))
            if pid in done:
                break
            sys.exit('the job was taken out of the queue, not drawn')
        if time.time() - start > 1800:
            sys.exit('no result after 30 minutes, job ' + pid)
        time.sleep(3)
    if done[pid]['status']['status_str'] != 'success':
        sys.exit(json.dumps(done[pid]['status'])[-2000:])
    pic = done[pid]['outputs']['18']['images'][0]
    data = get('/view?' + urllib.parse.urlencode(pic))
    os.makedirs(out, exist_ok=True)
    path = os.path.join(out, f'{name or kind}-{seed}.png').replace('\\', '/')
    with open(path, 'wb') as f:
        f.write(data)
    print(f'{path}  {time.time() - start:.0f} s')


def place(ids, kinds, seed, out):
    """Draws the named places of the story; the floor layout takes the place's colours, the floor layout its paving."""
    with open(PLACES, encoding='utf-8') as f:
        all_ = {p['id']: p for p in json.load(f)}
    for i in ids:
        p = all_[i]
        for kind in kinds:
            number = seed or p.get('seeds', {}).get(kind, p['seed'])
            if os.path.exists(os.path.join(out, 'places', f'{i}-{kind}-{number}.png')):
                print('there already:', i, kind); continue
            guide = GUIDE
            if kind == 'ground':
                guide = f'ground_{i}.png'; upload(layout(p['lane'], p['edge'], p['paved'], p.get('even', False)), guide)
            words = p['ground'] + ', ' + p['tone'] if kind == 'ground' else p['story'] + ', ' + p['look']
            draw(kind, words, number, f'{i}-{kind}', os.path.join(out, 'places'), guide, paved=p['paved'], avoid=p.get('avoid', {}).get(kind))


def preview(source, target, high=6.2, away=12.0, slope=44.0, size=(2000, 923)):
    """The ground picture (20 x 14 m, the near edge 7 m before the middle) through the battle camera of FollowCam.cs, with the dimming of Floor.shader."""
    tex = np.asarray(Image.open(source).convert('RGB'), np.float32); th, tw = tex.shape[:2]
    w, h = size; s, c = np.sin(np.radians(slope)), np.cos(np.radians(slope))
    eye = np.array([0, .38 + away * s, -.62 - away * c])
    ys, xs = np.mgrid[0:h, 0:w].astype(np.float64)
    tall = high / 2 / away
    u = (xs / w * 2 - 1) * tall * w / h; v = (1 - ys / h * 2) * tall
    dx, dy, dz = u, v * c - s, v * s + c
    t = -eye[1] / dy
    x, z = eye[0] + dx * t, eye[2] + dz * t
    col = np.mod((x / 20 + .5) * tw, tw).astype(int); row = np.clip((1 - (z + 7) / 14) * th, 0, th - 1).astype(int)
    a = tex[row, col]
    grey = a @ np.array([.299, .587, .114], np.float32)
    a = (grey[..., None] * .32 + a * .68) * np.array([.80, .81, .84], np.float32)
    im = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)); d = ImageDraw.Draw(im)
    for px, pz in ((-2.5, 0), (-1.4, .9), (-1.6, -1), (1.8, .2), (2.9, 1.2), (3.0, -.8)):          # where fighters 1.5 m tall would stand
        def at(y):
            rel = np.array([px, y, pz]) - eye; cz = rel[1] * -s + rel[2] * c; cy = rel[1] * c + rel[2] * s
            return ((rel[0] / cz / (tall * w / h) + 1) * w / 2, (1 - cy / cz / tall) * h / 2)
        (fx, fy), (_, ty) = at(0), at(1.5); r = (fy - ty) * .16
        d.ellipse([fx - r * 1.3, fy - r * .5, fx + r * 1.3, fy + r * .5], outline=(255, 255, 255), width=2)
        d.rounded_rectangle([fx - r, ty, fx + r, fy], r, outline=(255, 255, 255), width=2)
    im.save(target, quality=92)
    print(target)


def main():
    a = sys.argv[1:]
    def option(name, default):
        if name in a:
            i = a.index(name); value = a[i + 1]; del a[i:i + 2]; return value
        return default
    seed, name, out = option('--seed', None), option('--name', None), option('--out', OUT)
    source, far = option('--from', None), float(option('--far', .55))
    given, seed = seed, int(seed or 7)
    if a[:1] == ['save']:
        save()
    elif (a[:1] == ['draw'] and a[1] in [*KINDS, 'picture']) or a[:1] == ['place']:
        try:
            if a[0] == 'place':
                place(a[1].split(','), a[2].split(',') if len(a) > 2 else ['story', 'ground'], int(given or 0), out)
            else:
                if a[1] == 'picture':
                    upload(Image.open(source).convert('RGB'), REFERENCE)
                draw(a[1], a[2] if len(a) > 2 else None, seed, name, out, far=far)
        finally:
            if not os.environ.get('COMFY_KEEP'):          # a script of many batches sets it and runs "free" at its end
                free()
    elif a[:1] == ['free']:
        free()
    elif a[:1] == ['preview']:
        preview(a[1], a[2])
    else:
        sys.exit(__doc__)


main()
