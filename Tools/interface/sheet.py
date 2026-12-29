import sys;from PIL import Image,ImageDraw
out,w,*fs=sys.argv[1:];w=int(w);ims=[]
for f in fs:
    i=Image.open(f).convert('RGB');i=i.resize((w,i.height*w//i.width),1);ImageDraw.Draw(i).text((6,i.height-14),f.split('/')[-1],fill=(255,0,0));ims.append(i)
h=ims[0].height;o=Image.new('RGB',(2*w,((len(ims)+1)//2)*h))
for n,i in enumerate(ims):o.paste(i,(n%2*w,n//2*h))
o.save(out,quality=88)
