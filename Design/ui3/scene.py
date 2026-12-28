import sys; sys.path.insert(0,'.')
from base import *
R='E:/Project/HeroGacha/.claude/worktrees/interface-lead-3-dd015b/Assets/UI/Resources/Cards/'
C={'lin':('#f0a08f','#dd7466'),'celeste':('#f3d995','#e0b04e'),'lielle':('#aecbf0','#6f9ed6')}
def slab(x,y,w,h,who,o=1): a,b=C[who]; return f'<div class=a style="left:{x}px;top:{y}px;width:{w}px;height:{h}px;transform:skewX(-14deg);background:linear-gradient({a},{b});opacity:{o}"></div>'
def fig(who,x,y,k,on): return f'<img class=a src="{U(R+who+"/stand.png")}" style="left:{x}px;top:{y}px;height:{dict(lin=1188,celeste=1210,lielle=1250)[who]*k}px;{"transform:scaleX(-1);" if who!="lielle" else ""}{"" if on else "filter:brightness(.55) saturate(.7)"}">'
def scene(name,who,said,three,front=False,alone=None):
    lit=lambda w: alone is None and w==who; o=lambda w:1 if lit(w) else .4
    b='<div class=a style="inset:0;background:linear-gradient(115deg,#eef0f4,#cfd4de)"></div>'
    b+=slab(150,120,760,250,'lin',o('lin'))+slab(60,410,560,330,'lin',o('lin'))+slab(1500,120,760,250,'celeste',o('celeste'))+slab(1780,410,560,330,'celeste',o('celeste'))
    if three: b+=slab(1110,250,300,420,'lielle',o('lielle'))
    L=fig('lielle',1020 if not front else 1060,30 if not front else -10,.94 if not front else 1,lit('lielle')) if three else ''
    b+=fig('lin',-150,10,1,lit('lin'))+('' if front else L)+fig('celeste',1440,-20,1,lit('celeste'))+(L if front else '')
    if alone: b+=f'<div class=a style="left:0;right:0;top:430px;height:200px;background:#17181ef0"></div><div class=a style="left:0;right:0;top:430px;height:200px;line-height:200px;text-align:center;color:#fff;font-size:52px;font-weight:600">{alone}</div>'
    else:
        px=270; b+=f'<div class=a style="left:{px}px;top:770px;width:1800px;height:270px;border-radius:12px;background:#ffffff80"></div><div class=a style="left:{px+10}px;top:780px;width:1780px;height:250px;background:#fffffff2;overflow:hidden"><div class=a style="{"left" if who=="lin" else "right"}:0;top:0;width:520px;height:76px;background:#17181e;color:#fff;font-size:44px;font-weight:700;line-height:74px;text-align:center">{dict(lin="Lin",celeste="Celestia",lielle="Lielle")[who]}</div><div class=a style="left:60px;right:60px;top:76px;height:174px;display:flex;align-items:center;font-size:48px;font-weight:500;color:#1f2027">{said}</div></div>'
    b+='<div class=a style="right:60px;top:40px;width:300px;height:88px;background:#fff;line-height:86px;text-align:center;font-size:36px;font-weight:700;box-shadow:0 6px 18px #0003">Skip</div>'
    render(name,'',b)
scene('scene-1','lin',"Don't light it yet. There's a nest in it.",False)
scene('scene-7','lielle',"...Not today, then. Stay behind me.",True,True)
scene('scene-3','celeste',"You poor thing! Come and sit with us. I'm Celestia.",True)
scene('scene-8','',"",True,True,'The Lantern Eater has swallowed seven lights, and it wants the last.')
