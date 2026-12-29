"""Lays the mended hand and hilt (Flow, hilt-2.png) back into Lielle's big sheet: only this spot, soft edge. Run from D:/AnimeArt/HeroGacha."""
from PIL import Image, ImageDraw, ImageFilter
big=Image.open('cards-xl/lielle-big.png').convert('RGB'); new=Image.open('flow-full/hilt-2.png').convert('RGB').resize((600,600),3)
m=Image.new('L',(700,700),0)      # in the 700 view of the crop
ImageDraw.Draw(m).polygon([(20,95),(90,60),(150,75),(235,60),(330,75),(370,170),(440,215),(420,320),(560,440),(699,540),(699,610),(560,520),(400,425),(250,420),(215,515),(130,510),(85,330),(20,200)],fill=255)
m=m.filter(ImageFilter.GaussianBlur(9)).resize((600,600)); big.paste(new,(330,1640),m); big.save('cards-xl/lielle.png')
