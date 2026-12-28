"""All nine drawings on one sheet, each direction a column."""
from PIL import Image, ImageDraw, ImageFont
P='D:/AnimeArt/HeroGacha/interface/ui3/pictures/'; F='E:/Project/HeroGacha/.claude/worktrees/interface-lead-3-dd015b/Assets/UI/Fonts/Roboto-Bold.ttf'
w,h,g=1170,540,24; r=Image.new('RGB',(3*w+4*g,3*(h+g)+130),(16,16,20)); d=ImageDraw.Draw(r); f=ImageFont.truetype(F,62)
for i,(k,n) in enumerate((('A','A  The Ring'),('B','B  The Colour'),('C','C  The Hall'))):
    x=g+i*(w+g); d.text((x,30),n,font=f,fill=(255,255,255))
    for j,s in enumerate(('1-home','2-hero','3-story')): r.paste(Image.open(P+k+s+'.png').convert('RGB').resize((w,h),Image.LANCZOS),(x,124+j*(h+g)))
r.save(P+'three-directions.jpg',quality=92); print(r.size)
