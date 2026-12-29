# python sheet.py <out> <pictures...> : side by side, 700 high, with names
import sys, os
from PIL import Image, ImageDraw
P=[(os.path.basename(f)[:-4],Image.open(f).convert('RGB')) for f in sys.argv[2:]]; Q=[(n,p.resize((round(p.width*700/p.height),700),3)) for n,p in P]
c=min(4,len(Q)); w=max(q.width for _,q in Q)+6; S=Image.new('RGB',(w*c,730*(-(-len(Q)//c))),'white'); d=ImageDraw.Draw(S)
for i,(n,q) in enumerate(Q): S.paste(q,(w*(i%c),730*(i//c)+24)); d.text((w*(i%c)+4,730*(i//c)+6),n,fill='black')
S.save(sys.argv[1])
