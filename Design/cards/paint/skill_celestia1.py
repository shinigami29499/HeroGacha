"""Sanctuary: Celestia with closed eyes inside a white lily that closes round her."""
from skill_tools import *
A=Image.open('celestia-final.png').convert('RGB'); s=Sheet(dawn()); c=A.crop((653-360,619-330,653+360,619+390)).resize((1024,1024),1)
for g,L,w,b in ((-15,1290,330,120),(15,1290,330,-120),(-30,1180,270,150),(30,1180,270,-150),(-58,960,200,-60),(58,960,200,60)): s.petal((512,1190),g,L,w,bend=b)
from celestia_moods import mood,blot,curve
def calm(d):
    for x in (-61,61): blot(d,x,4,40,29); curve(d,((x-34,-2),(x,28),(x+34,-2)),7)
mood('mood-closed',calm); c=Image.open('start/mood-closed.png').crop((293,289,1013,1009)).resize((1024,1024),1)
m=Image.new('L',(1024,1024)); ImageDraw.Draw(m).polygon([tuple(p) for p in spline([(300,330),(330,170),(430,90),(560,80),(680,170),(730,330),(760,560),(860,760),(900,1100),(120,1100),(150,760),(250,560)],True)],fill=255); m=m.filter(ImageFilter.GaussianBlur(1))
q=1024*K*84//100; s.b.paste(c.resize((q,q),1),(82*K,170*K),m.resize((q,q),1)); s.d=ImageDraw.Draw(s.b)
s.petal((512,1230),-52,800,190,bend=120); s.petal((512,1230),52,800,190,bend=-120); s.petal((512,1260),-14,560,190,bend=-50,shade=(224,230,242)); s.petal((512,1260),14,540,180,bend=50)
s.done('sk-c1').save('../cards-redraw-2026-12-29/last.png')
