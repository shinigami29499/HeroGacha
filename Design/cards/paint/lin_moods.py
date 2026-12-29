"""lin_moods.py <picture 1248 x 2208>: Lin's small faces drawn roughly on her own card face: a shout, and shy and gentle. A light repaint (jobs/lin-faces.json) joins them. Coordinates are those of the enlarged face (460,420,820,780) x 3."""
import sys; import numpy as np
from PIL import Image, ImageDraw, ImageFilter
from skill_tools import spline
A=Image.open(sys.argv[1]).convert('RGB'); K=6; F=A.crop((460,420,820,780)); n=np.asarray(F); SKIN=tuple(int(v) for v in np.median(n[218:232,150:185].reshape(-1,3),0)); INK=(74,30,30); print(SKIN)
s=2; z=lambda p:[(x*s,y*s) for x,y in p]
def stroke(d,p,w,col=INK):
    q=spline(p); m=len(q)
    for i,(x,y) in enumerate(q): r=w*s/2*(.3+.7*np.sin(np.pi*i/(m-1))); d.ellipse((x*s-r,y*s-r,x*s+r,y*s+r),fill=col)
def shape(d,p,col): d.polygon(z(spline(p,True)),fill=col)
def mood(name,f):
    B=F.resize((2160,2160),1); B=f(B) or B; o=A.copy(); o.paste(B.resize(F.size,1),(460,420)); o.save(f'start/{name}.png')
def angry(B):
    d=ImageDraw.Draw(B); shape(d,[(445,800),(505,795),(560,815),(545,850),(490,850),(450,830)],SKIN)
    m=[(462,812),(500,798),(544,806),(568,856),(512,872),(446,858)]; shape(d,m,(120,40,44)); d.polygon(z([(464,816),(500,804),(541,811),(551,830),(503,826),(456,834)]),fill=(252,246,240)); shape(d,[(474,860),(510,850),(542,856),(512,868)],(206,96,92)); q=z(spline(m,True)); d.line(q+[q[0]],fill=INK,width=8,joint='curve')
    stroke(d,[(420,600),(436,618),(452,600)],3)
def soft(B):
    d=ImageDraw.Draw(B)
    shape(d,[(445,795),(505,795),(560,815),(548,842),(490,842),(450,825)],SKIN); stroke(d,[(452,808),(500,826),(548,800)],5); stroke(d,[(486,846),(502,850),(518,845)],3,(196,130,112))
    # the frown between the eyes goes; the hair strands in front of it stay
    shape(d,[(385,545),(430,530),(478,548),(480,600),(455,625),(410,620),(385,585)],SKIN)
    d.polygon(z([(212,452),(250,470),(330,500),(392,540),(392,560),(330,528),(250,500),(206,500),(202,470)]),fill=SKIN)
    d.polygon(z([(500,560),(520,520),(600,488),(690,440),(728,428),(740,450),(690,486),(620,500),(560,524),(520,552)]),fill=SKIN); shape(d,[(470,560),(520,536),(590,538),(606,566),(596,590),(540,592),(490,622),(470,610)],SKIN)
    stroke(d,[(206,540),(240,512),(300,518),(350,545),(382,584)],13); stroke(d,[(588,566),(616,516),(680,494),(740,500),(790,498)],14)
    stroke(d,[(232,478),(290,452),(352,440)],9,(120,30,30)); stroke(d,[(560,456),(620,448),(700,470)],9,(120,30,30))
    b=Image.new('L',(360,360)); e=ImageDraw.Draw(b); [e.ellipse((x-24,y-11,x+24,y+11),fill=95) for x,y in ((102,228),(222,226))]; b=b.filter(ImageFilter.GaussianBlur(7)).resize(B.size); return Image.composite(Image.new('RGB',B.size,(236,120,104)),B,b)
mood('fn-angry',angry); mood('fn-soft',soft)
o=Image.new('RGB',(1500,750)); [o.paste(Image.open(f'start/{q}.png').crop((380,360,920,900)).resize((750,750),1),(i*750,0)) for i,q in enumerate(('fn-angry','fn-soft'))]; o.save('../cards-redraw-2026-12-29/last.png')
