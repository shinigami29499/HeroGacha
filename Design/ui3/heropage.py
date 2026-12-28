"""The hero page after the owner's CZN picture (28 December 2026): the part of it that can be seen, measured in its own pixels (568 x 855) and drawn 1080 high. Original at the left, ours at the right.
Ours: hero, ground, shapes, signs and letters. The two lines wait for the writers: grey bars. original() is never written into the repo."""
import sys,base
from base import *
Z=1080/855; HERE_W=1060; M=142; REF='D:/AnimeArt/HeroGacha/interface/czn-screens/hero-intro-layers-owner-2026-12-28.webp'
LAY='D:/AnimeArt/HeroGacha/interface-art/'; LIN=U(LAY+'hero-lin.png'); INK='#1f2027'; T1,T2='#f0a08f','#dd7466'
P={'spoken':('Watch your step.','Small things live here too.'),'role':('Fights up close, grows stronger with every hit','and strikes back after a block or an evade.')} # the writers' final words: story lead 662c2a0d, UI writer bb031798
# M: how far everything stands right of the original, so that both fists are whole
FACES=885          # past her braid, so that they cover neither her arm nor her fire
def bars(key,x,y,ws,h,step,centre=False,size=18):
    if key in P: return ''.join(f'<div class=a style="left:{x}px;top:{y+i*step}px;{"width:"+str(ws[0])+"px;text-align:center;" if centre else ""}font-size:{size}px;font-weight:{600 if centre else 500};line-height:{step}px;color:{INK};white-space:nowrap">{r}</div>' for i,r in enumerate(P[key]))
    return ''.join(f'<div class=a style="left:{x+((ws[0]-w)/2 if centre else 0)}px;top:{y+i*step+3}px;width:{w}px;height:{h}px;border-radius:3px;background:#1f202733"></div>' for i,w in enumerate(ws[1:]))
def ours(theirs=False):          # theirs: the design lead's ground and shapes instead of the pale ones
    grid='background-image:linear-gradient(#ffffff66 1px,transparent 1px),linear-gradient(90deg,#ffffff66 1px,transparent 1px);background-size:36px 36px;'
    dots='background-image:radial-gradient(#9aa3b5 1.3px,transparent 1.6px);background-size:15px 15px;-webkit-mask:radial-gradient(closest-side,#000,transparent);opacity:.55;'
    b=f'<div class=a style="inset:0;background:linear-gradient(115deg,#e9eaee,#c9ced8 70%,#d9dce3)"></div><div class=a style="inset:0;{grid}"></div><div class=a style="left:120px;top:0;width:420px;height:200px;{dots}"></div>'
    poly=lambda pts,a,o=1:f'<polygon points="{pts}" fill="{a}" opacity="{o}"/>'
    # the large shapes: slabs with torn, slanted ends, as heavy and in the same places as in the original
    b+=f'<svg class=a style="left:0;top:0;filter:drop-shadow(0 4px 5px #0003)" width="{HERE_W}" height="855"><defs><linearGradient id="g" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="{T1}"/><stop offset="1" stop-color="{T2}"/></linearGradient></defs>'
    b+=poly('70,104 470,104 432,150 452,158 372,268 47,268 60,214 47,206','url(#g)')+poly('300,300 517,264 517,452 470,470 482,486 236,486','url(#g)')+poly('62,470 214,498 196,578 40,578','url(#g)')+poly('430,578 517,560 517,648 410,648','url(#g)')
    b+=poly('70,104 190,104 96,268 47,268 60,214 47,206','#fff',.10)+poly('410,282 517,264 517,360','#fff',.10)+'</svg>'
    if theirs: b=f'<img class=a src="{U(LAY+"back-lin.png")}" style="left:0;top:0;height:855px"><img class=a src="{U(LAY+"shape-lin.png")}" style="left:0;top:0;height:855px">'
    b+=f'<img class=a src="{LIN}" style="left:26px;top:103px;height:942px;filter:drop-shadow(5px 8px 7px #2a12124d)">'
    # the name panel
    b+=f'<div class=a style="left:{17+M-28}px;top:645px;width:528px;height:178px;border-radius:12px;background:#ffffff80"></div><div class=a style="left:{23+M-28}px;top:651px;width:516px;height:165px;border-radius:8px;overflow:hidden;background:#fffffff0"><div class=a style="left:0;top:0;width:516px;height:45px;background:#17181ef0;color:#fff;font-size:27px;font-weight:700;line-height:44px;text-align:center">Lin</div>'
    tile=lambda x,bg,s:f'<div class=a style="left:{x}px;top:58px;width:38px;height:38px;border-radius:5px;background:{bg};color:#fff;display:grid;place-items:center">{sign(s,27)}</div>'
    b+=tile(124,'linear-gradient(#f28a1c,#dd6a0c)','burn')+f'<div class=a style="left:174px;top:58px;line-height:38px;font-size:22px;font-weight:700">Fire</div>'+tile(254,'#17181e','warrior')+f'<div class=a style="left:304px;top:58px;line-height:38px;font-size:22px;font-weight:700">Warrior</div><div class=a style="left:40px;top:108px;width:436px;height:1px;background:#1f202744"></div>'
    b+=bars('role',0,119,[516,264,334],12,19,True,14.5)+'</div>'
    # the spoken line, the faces, the mark at the upper right, the way back
    b+=bars('spoken',474+M,150,[0,250,215],13,20)
    for i in range(3): b+=f'<div class=a style="left:{FACES}px;top:{260+i*104}px;width:91px;height:91px;border-radius:4px;overflow:hidden;background:linear-gradient(#f3e3df,#e9b3a8);border:1.5px solid #fff;box-shadow:0 2px 6px #0005;{"" if i==0 else "opacity:.72"}"><img src="{LIN}" style="position:absolute;height:470px;left:-177px;top:-10px"></div>'
    b+=f'<div class=a style="left:{FACES-6}px;top:49px;width:168px;height:35px;border-radius:18px;background:repeating-linear-gradient(125deg,#17181e 0 9px,#26272f 9px 18px);color:#fff;font-size:17px;font-weight:700;line-height:34px;padding-left:44px">In the team<i style="position:absolute;left:15px;top:7px">{sign("star",20)}</i></div>'
    b+=f'<div class=a style="left:18px;top:38px;color:{INK};display:flex;gap:12px;align-items:center;font-size:22px;font-weight:700">{sign("back",30)}Heroes</div>'
    b+=f'<div class=a style="left:0;top:0;right:0;height:13px;background:#0c0c10"></div><div class=a style="left:0;bottom:0;right:0;height:11px;background:{INK}"></div>'
    return f'<div class=a style="left:0;top:0;width:{HERE_W}px;height:855px;overflow:hidden;zoom:{Z};color:{INK}">{b}</div>'
w=round(568*Z); g=40; one=round(HERE_W*Z)
for name,theirs in (('czn-hero-beside',True),):          # False: the first drawing, with ground and shapes drawn here
    body=f'<div class=a style="inset:0;background:#111"></div><img class=a style="left:0;top:0;height:1080px" src="{U(REF)}"><div class=a style="left:{w+g}px;top:0;width:{one}px;height:1080px;overflow:hidden">{ours(theirs)}</div>'
    render(name,'',body,w+g+one,1080)
