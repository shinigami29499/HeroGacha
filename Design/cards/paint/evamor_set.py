"""evamor_set.py: Evamor's pictures of the second design into the working copy as one set: card.png from the mark, all squares (painted/<key>.png) by Tools/evamor_signs.py, then Tools/evamor_art.py cuts portrait, fight sheet and faces; sheet cuts/set-evamor.jpg."""
import sys, subprocess, pathlib, importlib.util
from PIL import Image
W=pathlib.Path('E:/Project/HeroGacha/.claude/worktrees/design-lead-4'); X=pathlib.Path('D:/AnimeArt/HeroGacha/cards-xl'); art=W/'Assets/Art/evamor'; ui=W/'Assets/UI/Resources/Cards/evamor'
m=importlib.util.spec_from_file_location('mark',W/'Design/cards/mark.py'); mark=importlib.util.module_from_spec(m); m.loader.exec_module(mark); mark.cut(mark.HEROES['evamor'],mark.FULL)[0].save(art/'card.png')
for t in (['Tools/evamor_signs.py',str(X/'painted')],['Tools/evamor_art.py']): subprocess.run([sys.executable,*t],cwd=W,check=True)
o=Image.new('RGB',(1720,1010),(28,30,40)); o.paste(Image.open(ui/'portrait.png').resize((668,936),1),(10,37))
for i,n in enumerate(('call','veil','breath','step')): o.paste(Image.open(ui/f'{n}.png').resize((336,336),1),(690+i%2*346,10+i//2*346))
o.paste(Image.open(ui/'faces.png').resize((768,256),1),(690,712)); o.paste(Image.open(ui/'fight.png').resize((1024,1024),1).crop((0,0,408,500)).resize((300,368),1),(1392,230)); o.save(X/'cuts/set-evamor.jpg',quality=92); print('set evamor')
