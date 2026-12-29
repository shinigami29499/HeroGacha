"""stand_in.py <hero folder> <cut-out> <eye x> <eye y> <hair top> <chin>: a finished cut-out into the game as Cards/<hero>/stand.png, at most 2048 high, sides a multiple of four; says the numbers for the table Measures in HudBook.cs."""
import sys; from pathlib import Path; from PIL import Image
hero,src=sys.argv[1:3]; x,y,t,c=map(float,sys.argv[3:7]); im=Image.open(src).convert('RGBA'); s=min(1,2048/im.height); w,h=round(im.width*s),round(im.height*s); q=im.convert('RGBa').resize((w,h),1); W,H=-(-w//4)*4,-(-h//4)*4; o=Image.new('RGBa',(W,H)); o.paste(q,(0,0)); o.convert('RGBA').save(Path('E:/Project/HeroGacha/.claude/worktrees/design-lead-4/Assets/UI/Resources/Cards')/hero/'stand.png',optimize=True)
print(f'{hero}: size {W} x {H}, eyes ({x*s:.0f}, {y*s:.0f}), head {(c-t)*s:.0f}')
