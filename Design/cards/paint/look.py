"""look.py <out> <height> <x0,y0,x1,y1 or -> <pictures>: the same piece of several pictures side by side."""
import sys; from PIL import Image
h=int(sys.argv[2]); b=None if sys.argv[3]=='-' else [int(v) for v in sys.argv[3].split(',')]; L=[]
for p in sys.argv[4:]:
    a=Image.open(p).convert('RGB'); a=a.crop(b) if b else a; L.append(a.resize((round(a.width*h/a.height),h),1))
o=Image.new('RGB',(sum(a.width+6 for a in L),h),(40,40,40)); x=0
for a in L: o.paste(a,(x,0)); x+=a.width+6
o.save(sys.argv[1])
