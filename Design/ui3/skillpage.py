"""The skill page as Assets/Game/HudSkill.cs lays it out (same sizes), 1920 x 1080 in the middle of 2340."""
import re,sys,pathlib,base
from base import *
W_='E:/Project/HeroGacha/.claude/worktrees/interface-lead-3-dd015b/'; F=W_+'Assets/UI/Fonts/'; SRC=pathlib.Path(W_+'Assets/Game/Glossary.cs').read_text(encoding='utf-8'); KIT=pathlib.Path(W_+'Assets/Game/Kit.cs').read_text(encoding='utf-8')
CUT=lambda c:f'clip-path:polygon({c}px 0,calc(100% - {c}px) 0,100% {c}px,100% calc(100% - {c}px),calc(100% - {c}px) 100%,{c}px 100%,0 calc(100% - {c}px),0 {c}px);'
TX=pathlib.Path(W_+'Assets/Game/Texts.cs').read_text(encoding='utf-8')
def texts(n):
    m=re.search(r'\b'+n+r' = (?:new\(([^)]*)\)|Hex\(0x(\w{6})\))',TX); return '#'+m[2] if m[2] else '#%02x%02x%02x'%tuple(round(eval(x.strip().rstrip('f') if x.strip()!='1' else '1')*255) for x in m[1].split(',')[:3])
COL=dict(Event=texts('Event'),Number=texts('Gold'),Stun=texts('Dazed'),Burn=texts('Fire'),Heal=texts('Life'),Poison=texts('Venom'),Quiet='#9EA3AE',Plain='#D5D8DE',Strong='#F7FAFF')
G={m[0]:m[1:] for m in re.findall(r'E\("(\w+)", "([^"]*)", "(\w+)", (\w+), "([^"]*)"\)',SRC)}
V=dict(barrier='36',dometime='1.5',domeblast='30',domeburn='2',domeblastwide='1.9',domeheal='5',domeseconds='4',burnstep='4',haste='5',might='4',most='12',fresh='4',burnevery='2',hitburn='1',leap='7',core='1.4',slam='50',cyclone='2.4',slamouter='28',slamstun='1.5',slamlevel='1',flame='2',burnlasts='8')
fill=lambda t:re.sub(r'@(\w+)',lambda m:V.get(m[1],'?'),t)
def tone(m): h=m.split()[0]; return COL.get({'on':'Event','n':'Number','dim':'Quiet'}.get(h) or G[h][2],'#fff')
def prose(t,size): return ''.join('<div style="margin-top:%spx">'%(0 if i==0 else round(size*.42))+re.sub(r'\[([^:\]]+):([^\]]*)\]',lambda m:f'<b style="{"white-space:nowrap;" if m[1]=="n" else ""}color:{tone(m[1])};font-weight:{500 if m[1]=="dim" else 700}">{m[2]}</b>',l)+'</div>' for i,l in enumerate(fill(t).split('\\n')))
def tell(t,mark):
    vals=dict(v.split('=') for v in mark.split()[1:])
    def f(m):
        a,_,b=m[1].partition('|'); 
        for k,v in vals.items(): a=a.replace('$'+k,v)
        return b if '$' in a else a
    return re.sub(r'\{([^}]*)\}',f,t)
skill={m[0]:m[1:] for m in re.findall(r'S\("([^"]*)", "([^"]*)", "(\w+)", "((?:[^"\\]|\\.)*)"\)',KIT[:KIT.index('Own = S("Last Ember"')+600])}
def page(at):
    names=['Fire Dome','Dragon Flame','Rising Flame','Ember Step','Last Ember']; pics=['dome-square','dragon-square','rising-square','ember-square',None]; kinds=['AUTO SKILL','ULTIMATE','PASSIVE','PASSIVE','WARRIOR PASSIVE']; INK='#1c1f26'
    def face(i,s): return f'<img src="{U(D/"art"/(pics[i]+".png"))}" style="width:{s}px;height:{s}px;object-fit:cover;display:block;{CUT(10)}">' if pics[i] else f'<div style="width:{s}px;height:{s}px;background:#f07a1c;color:#fff;display:grid;place-items:center;{CUT(10)}">{sign("burn",round(s*.6))}</div>'
    b=f'<div class=a style="left:40px;top:28px;width:118px;height:64px;background:{INK};{CUT(12)}color:#fff;display:grid;place-items:center">{sign("back",38)}</div><div class=a style="left:184px;top:28px;font-size:36px;font-weight:700;line-height:64px">Lin</div><div class=a style="left:184px;top:90px;width:56px;height:6px;background:#ff8021"></div><div class=a style="left:246px;top:90px;width:14px;height:6px;background:{INK}"></div><div class=a style="left:1762px;top:28px;width:118px;height:88px;background:#fff;{CUT(20)}display:grid;place-items:center">{sign("home",48)}</div>'
    for i,n in enumerate(names):
        on=i==at; b+=f'<div class=a style="left:60px;top:{150+i*172}px;width:440px;height:156px;background:{INK if on else "#fff"};color:{"#fff" if on else INK};{CUT(18)}">'+('<div class=a style="left:0;top:24px;width:8px;height:108px;background:#ff8021"></div>' if on else '')+f'<div class=a style="left:22px;top:18px">{face(i,120)}</div><div class=a style="left:162px;top:0;width:258px;height:156px;display:flex;flex-direction:column;justify-content:center"><div style="font-size:31px;font-weight:700;line-height:1.14">{n}</div><div style="font-size:21px;font-weight:700;color:{"#c3cad6" if on else "#6b7380"};margin-top:4px">{kinds[i]}</div></div></div>'
    n=names[at]; text=skill[n][2]; great=at==1; marks=re.findall(r'\[([^:\]]+):',fill(text)); cost={0:('7','wait','sec'),1:('100','mana','mana')}.get(at)
    if cost: marks.append(cost[1])
    c=f'<div class=a style="left:36px;top:36px">{face(at,360)}</div><div class=a style="left:36px;top:36px;width:360px;height:360px;border:3px solid #fff"></div><div class=a style="left:420px;top:30px;width:300px;font-size:52px;font-weight:700;line-height:1.14;color:{"#ffc84f" if great else "#f7faff"}">'+'<br>'.join(n.split())+f'<div style="font-size:25px;line-height:32px;margin-top:8px;color:{COL["Burn"] if great else COL["Event"]}">{kinds[at]}</div>'+(f'<div style="display:inline-block;background:#26242f;{CUT(10)}padding:0 18px;height:60px;line-height:60px;font-size:38px;color:#fff;margin-top:16px">{cost[0]} <span style="font-size:25px;color:{tone(cost[1])}">{cost[2]}</span></div>' if cost else '')+'</div>'
    if at<4: c+=f'<div class=a style="left:420px;top:308px;width:300px;height:88px;background:linear-gradient(#ff8c2e,#e85e12);{CUT(18)}color:#fff;display:flex;gap:14px;align-items:center;justify-content:center;font-size:31px;font-weight:700">{sign("play",36)}Playground</div>'
    c+=f'<div class=a style="left:36px;top:426px;width:684px;font-size:{29 if at==0 else 31}px;line-height:1.32;color:#dfe3ea">{prose(text,29 if at==0 else 31)}</div><div class=a style="left:756px;top:36px;width:2px;height:772px;background:#ffffff38"></div>'
    r='';seen=set()
    for m in marks:
        h=m.split()[0]
        if h not in G or h in seen: continue
        seen.add(h); nm,sg,co,tx=G[h]; r+=('<div style="height:1.5px;background:#ffffff29;margin:13px 0 14px"></div>' if r else '')+f'<div style="position:relative;padding:0 14px 0 64px;min-height:50px"><div class=a style="left:0;top:2px;width:46px;height:46px;border-radius:23px;background:{COL[co]};color:#15141f;display:grid;place-items:center">{sign("star" if sg=="star" else sg,28)}</div><div style="font-size:29px;font-weight:700;line-height:36px;color:{COL[co]}">{nm}</div><div style="font-size:24px;line-height:1.32;color:#dfe3ea;margin-top:4px">{prose(tell(tx,m),24)}</div></div>'
    c+=f'<div class=a style="left:790px;top:36px;width:522px;height:772px;overflow:hidden">{r}</div>'+('<div class=a style="left:1307px;top:36px;width:5px;height:772px;background:#b8c2d140"></div><div class=a style="left:1307px;top:36px;width:5px;height:610px;background:#b8c2d1"></div>' if at==0 else '')
    b+=f'<div class=a style="left:532px;top:150px;width:1348px;height:844px;background:#120609;{CUT(24)}">{c}</div>'
    css=f'@font-face{{font-family:R;font-weight:500;src:url("{U(F+"Roboto-Medium.ttf")}")}}@font-face{{font-family:R;font-weight:700;src:url("{U(F+"Roboto-Bold.ttf")}")}}body{{font-family:R!important;background:#e6e8ec;color:{INK};font-weight:500}}'
    render(f'skill-page-{at}',css,f'<div class=a style="left:210px;top:0;width:1920px;height:1080px">{b}</div>')
page(int(sys.argv[1]))
