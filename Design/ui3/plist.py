"""The Playground as a list with play buttons (owner, 28 December 2026: "detail list with play button like epic seven"), in the look of the current screens. One whole screen and the other tabs beside it.
The lines are the UI writer's: they are read from Design/PLAYGROUND_LINES.md, a copy of which lies in words/; where one is missing a grey bar stands."""
import pathlib, base
from base import *
from PIL import Image
PIC='E:/Project/HeroGacha/Logs/demo/play-Warrior-Poses.png'; F='E:/Project/HeroGacha/.claude/worktrees/interface-lead-3-dd015b/Assets/UI/Fonts/'
LINES={}; f=pathlib.Path('D:/AnimeArt/HeroGacha/interface/words/PLAYGROUND_LINES.md')
if f.exists():
    for l in f.read_text(encoding='utf-8').splitlines():
        p=[x.strip() for x in l.split('|')]
        if len(p)==5: LINES[p[1],p[2]]=p[3]
CSS=f'@font-face{{font-family:R;font-weight:500;src:url("{U(F+"Roboto-Medium.ttf")}")}}@font-face{{font-family:R;font-weight:700;src:url("{U(F+"Roboto-Bold.ttf")}")}}body,.p{{font-family:R!important;color:#1c1f26}}'
CUT=lambda c:f'clip-path:polygon({c}px 0,calc(100% - {c}px) 0,100% {c}px,100% calc(100% - {c}px),calc(100% - {c}px) 100%,{c}px 100%,0 calc(100% - {c}px),0 {c}px);'
INK,LEAD,HAIR,FIRE='#1c1f26','#5c6470','#c3c8d0','#ff8021'
def row(board,y,name,icon,on=False):
    pic=icon.endswith('.png'); line=LINES.get((board,name))
    face=f'<img src="{U(D/"art"/icon)}" style="width:92px;height:92px;object-fit:cover">' if pic else f'<div style="width:92px;height:92px;background:{INK};color:#fff;display:grid;place-items:center">{sign(icon,58)}</div>'
    told=f'<div style="font-size:23px;line-height:1.2;color:{LEAD};margin-top:5px;font-weight:500">{line}</div>' if line else '<div style="width:300px;height:14px;background:#d5d9df;margin-top:14px"></div>'
    return (f'<div class=a style="left:12px;top:{y+4}px;width:576px;height:112px;background:#fff;{CUT(12)}"></div>'+(f'<div class=a style="left:12px;top:{y+16}px;width:7px;height:88px;background:{FIRE}"></div>' if on else '')+
     f'<div class=a style="left:28px;top:{y+14}px;{CUT(10)}">{face}</div><div class=a style="left:138px;top:{y+4}px;width:350px;height:112px;display:flex;flex-direction:column;justify-content:center"><div style="font-size:29px;font-weight:700;line-height:1.1">{name}</div>{told}</div>'
     f'<div class=a style="left:500px;top:{y+24}px;width:72px;height:72px;border-radius:36px;background:{FIRE if on else INK};color:#fff;display:grid;place-items:center">{sign("play",38)}</div>')
def panel(who,board,tabs,at,blocks,keys,on=None):
    b=f'<div class=a style="inset:0;background:#eceef0;{CUT(14)}"></div><div class=a style="left:12px;top:8px;width:576px;height:54px;background:{INK};{CUT(10)}color:#fff;font-size:32px;font-weight:700;line-height:54px;padding-left:24px">{who}</div>'
    w=576/len(tabs)
    for i,(t,s) in enumerate(tabs):
        now=i==at; b+=f'<div class=a style="left:{12+i*w+4}px;top:72px;width:{w-8}px;height:100px;background:{INK if now else "#fff"};color:{"#fff" if now else INK};{CUT(12)}text-align:center"><div style="display:grid;place-items:center;height:62px">{sign(s,36)}</div><div style="font-size:24px;font-weight:700;margin-top:-2px">{t}</div></div>'+(f'<div class=a style="left:{12+i*w+w/2-46}px;top:164px;width:92px;height:4px;background:{FIRE}"></div>' if now else '')
    y=0; r=''
    for head,rows in blocks:
        if head: r+=f'<div class=a style="left:20px;top:{y+6}px;font-size:25px;font-weight:700">{head}</div><div class=a style="left:20px;top:{y+38}px;width:560px;height:2px;background:{HAIR}"></div><div class=a style="left:20px;top:{y+36}px;width:40px;height:5px;background:{FIRE}"></div>'; y+=44
        for n,s in rows: r+=row(board,y,n,s,n==on); y+=120
    b+=f'<div class=a style="left:0;top:184px;width:600px;height:752px;overflow:hidden">{r}</div><div class=a style="left:12px;top:940px;width:576px;height:2px;background:{HAIR}"></div>'
    w=576/len(keys)
    for i,k in enumerate(keys): b+=f'<div class=a style="left:{12+i*w+4}px;top:976px;width:{w-8}px;height:68px;background:#fff;{CUT(12)}font-size:25px;font-weight:700;line-height:68px;text-align:center">{k}</div>'
    return f'<div class="a p" style="left:0;top:0;width:600px;height:1080px">{b}</div>'
TABS=[('Skills','star'),('Actions','fist'),('Defense','guard'),('Poses','heroes')]; KEYS=['Speed 1x','Repeat','By herself','Reset']
LIN='Lin  ·  Warrior'
skills=[(None,[('Fire Dome','dome-square.png'),('Ember Step','ember-square.png'),('Dragon Flame','dragon-square.png'),('Rising Flame','rising-square.png')])]
acts=[('Close',[('Attack 1','fist'),('Attack 2','step')]),('Dash attack',[('Dash','vanish'),('Flying knee','leap')]),('Her own way',[('Threat','eye')])]
guard=[('Block',[('Only block','guard'),('Block a shot','block' if 'block' in old.NAMES else 'wall'),('Deflect a shot','again'),('Dome breaks','dome')]),('Evade',[('Only evade','vanish'),('Evade a shot','arrow')]),('Counter',[('All in front','fist'),('Weak point','reach')]),('Reactions',[('Light hit','burn')])]
poses=[(None,[('Idle','warrior'),('Victory','bless'),('Defeated','skull')])]
struck=[(None,[('Light hit','fist'),('Heavy hit','hammer'),('Shot','arrow'),('Push back','wall'),('Drag','again'),('Knockdown','step'),('Stun','storm')])]
def screen():
    im=Image.open(PIC).convert('RGB').crop((0,100,985,726)); im.resize((1700,1080),Image.LANCZOS).save(D/'art/_yard.png')
    s=f'<img class=a style="left:0;top:0" src="{U(D/"art/_yard.png")}"><div class=a style="left:1700px;top:0;width:640px;height:1080px;background:#46503f"></div><div class=a style="left:1700px;top:0;width:600px;height:1080px">{panel(LIN,"Lin",TABS,1,acts,KEYS,"Attack 1")}</div>'
    s+=f'<div class=a style="left:40px;top:28px;width:118px;height:64px;background:{INK};{CUT(12)}color:#fff;display:grid;place-items:center">{sign("back",40)}</div>'
    render('playground-list',CSS,s)
def others():
    g=40; s='<div class=a style="inset:0;background:#23262d"></div>'
    for i,p in enumerate((panel(LIN,'Lin',TABS,0,skills,KEYS),panel(LIN,'Lin',TABS,2,guard,KEYS),panel(LIN,'Lin',TABS,3,poses,KEYS),panel('Everyone  ·  Shared moves','Everyone',[('Movement','step'),('Reactions','burn'),('Fall','skull')],1,struck,['Speed 1x','Repeat','Reset']))): s+=f'<div class=a style="left:{g+i*(600+g)}px;top:{g}px;width:600px;height:1080px">{p}</div>'
    render('playground-list-tabs',CSS,s,4*600+5*g,1080+2*g)
if __name__=='__main__':
    import sys; (screen if sys.argv[1]=='screen' else others)()
