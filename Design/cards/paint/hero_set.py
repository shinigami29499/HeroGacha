"""hero_set.py <celeste|lielle|lin> : puts one hero's new pictures into the working copy as one set: card.png and the four skill squares in Assets/Art/<hero>, three small faces in Design/cards/faces, still.png; then Tools/cards.py and Tools/face_sheet.py cut the rest. The moving card of the old picture goes."""
import sys, subprocess, pathlib, json, importlib.util
from PIL import Image
W=pathlib.Path('E:/Project/HeroGacha/.claude/worktrees/design-lead-4'); X=pathlib.Path('D:/AnimeArt/HeroGacha/cards-xl'); h=sys.argv[1]
S=json.load(open(X/'jobs/sets.json'))[h]; art=W/'Assets/Art'/h; ui=W/'Assets/UI/Resources/Cards'/h
m=importlib.util.spec_from_file_location('mark',W/'Design/cards/mark.py'); mark=importlib.util.module_from_spec(m); m.loader.exec_module(mark)
mark.cut(mark.HEROES[S['mark']],mark.FULL)[0].save(art/'card.png')
for name,src in S['skills'].items():
    a=Image.open(X/src).convert('RGB'); assert a.width==a.height,(src,a.size); a.resize((1024,1024),Image.LANCZOS).save(art/f'{name}-square.png')
for i,(src,box) in enumerate(S['faces']): Image.open(X/src).convert('RGB').crop(box).resize((512,512),Image.LANCZOS).save(W/f'Design/cards/faces/{h}-{i+1}.png')
for t in ('Tools/cards.py',f'Tools/face_sheet.py Design/cards/faces'): subprocess.run([sys.executable,*t.split()],cwd=W,check=True)
if (ui/'still.png').exists(): Image.open(ui/'portrait.png').save(ui/'still.png')
for f in ('loop.mp4','loop.mp4.meta'): (ui/f).unlink(missing_ok=True)
o=Image.new('RGB',(1720,1010),(28,30,40)); o.paste(Image.open(ui/'portrait.png').resize((668,936)),(10,37))
for i in range(4): o.paste(Image.open(ui/f'skill{i}.png').resize((336,336)),(690+i%2*346,10+i//2*346)); o.paste(Image.open(ui/f'skill{i}.png').resize((96,96),1),(1392+i%3*104,10+i//3*104))
o.paste(Image.open(ui/'faces.png').resize((768,256)),(690,712)); o.paste(Image.open(ui/'fight.png').resize((1024,1024),1).crop((0,0,408,500)).resize((300,368)),(1392,230)); o.save(X/f'cuts/set-{h}.jpg',quality=92); print('set',h)
