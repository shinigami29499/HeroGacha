"""The heroes cut out, for the story scenes and the hero page: Assets/UI/Resources/Cards/<hero>/stand.png, from the design lead's cut-outs on D:.
The whole figure, with Google's visible star where the source has it (ASSETS.md: it stays); the pages stand her so that it is seen. SCALE: the heads come out equally high, so that they stand in one room."""
import pathlib, uuid
from PIL import Image
FROM = pathlib.Path('D:/AnimeArt/HeroGacha/interface-art'); TO = pathlib.Path(__file__).parent.parent / 'Assets/UI/Resources/Cards'
SCALE = {'lin': ('hero-lin.png', .58), 'celeste': ('celestia.png', .60), 'lielle': ('lielle.png', .62)}
for hero, (name, scale) in SCALE.items():
    i = Image.open(FROM / name).convert('RGBA')
    small = i.convert('RGBa').resize((round(i.width * scale), round(i.height * scale)), Image.LANCZOS).convert('RGBA')
    out = TO / hero / 'stand.png'; small.save(out, optimize=True); print(out.name, hero, small.size)
    meta = out.with_name('stand.png.meta')
    if not meta.exists():
        m = (TO / 'lielle/fight.png.meta').read_text(); old = m.split('guid: ')[1][:32]
        meta.write_text(m.replace(old, uuid.uuid4().hex).replace('alphaUsage: 0', 'alphaUsage: 1').replace('alphaIsTransparency: 0', 'alphaIsTransparency: 1'), newline='\n')
