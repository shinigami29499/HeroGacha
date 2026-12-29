"""Evamor's starting picture in the owner's outfit: from the silver grey card, Mor moved closer behind Eva, Eva's head on the mark."""
from PIL import Image, ImageDraw, ImageFilter
import numpy as np
from lin_start import place
im=Image.open('E:/Project/HeroGacha/.claude/worktrees/design-lead-4/Design/cards/waiting/card-evamor.png').convert('RGB'); a=np.asarray(im).astype(float).copy(); g=np.median(a[4:40].reshape(-1,3),0); a[855:915,580:640]=g; im=Image.fromarray(a.astype('uint8'))
m=Image.new('L',im.size); d=ImageDraw.Draw(m)
d.polygon([(418,142),(428,95),(470,58),(520,52),(562,78),(580,135),(612,170),(616,210),(645,240),(698,285),(698,345),(664,408),(612,405),(645,520),(676,622),(695,645),(720,940),(690,905),(655,720),(672,785),(600,820),(574,822),(582,1008),(505,1008),(508,832),(447,805),(432,900),(396,1008),(320,1008),(348,880),(370,796),(280,750),(238,692),(300,628),(345,560),(425,450),(415,405),(385,408),(362,412),(335,460),(284,514),(250,522),(192,556),(152,548),(188,520),(155,492),(198,450),(238,486),(300,436),(338,388),(320,350),(340,318),(382,298),(396,262),(366,205),(392,170),(390,138)],fill=255)
d.ellipse((104,402,332,612),outline=255,width=36)
far=Image.new('RGB',im.size,tuple(int(v) for v in g)); D=72; far.paste(im.crop((0,0,560,1008)),(D,0))
hole=Image.new('L',im.size); ImageDraw.Draw(hole).rectangle((430,0,720,1008),fill=255); far.paste(Image.new('RGB',im.size,tuple(int(v) for v in g)),(0,0),hole)
c=lambda *p:[(x/1.235+171,(y-175)/1.235) for x,y in p]; e=ImageDraw.Draw(far); G=tuple(int(v) for v in g)
e.polygon(c((95,668),(140,640),(215,655),(330,650),(340,800),(250,930),(120,960),(-10,935),(-10,800),(40,700)),fill=(236,237,243)); [e.line(c(*p),fill=(176,180,200),width=3) for p in (((120,720),(90,940)),((180,720),(170,930)),((230,700),(235,900)))]
e.polygon(c((100,668),(320,650),(320,672),(105,690)),fill=(206,208,222)); e.polygon(c((258,1240),(330,1240),(330,1480),(258,1480)),fill=G)
far.paste(im,(0,0),m.filter(ImageFilter.GaussianBlur(1)))
b=np.asarray(far).astype(float); o=place(b,(508,186),200,g); ImageDraw.Draw(o).rectangle((678,1290,832,1472),fill=G)
o.save('start/evamor-outfit2.png'); o.save('../cards-redraw-2026-12-29/last.png')
