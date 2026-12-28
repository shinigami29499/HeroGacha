"""Direction A, "The Ring": tonight, under the broken ring of the gods. The world is cold; the hero is the only warm light. No boxes: words and lights stand in the scene."""
from base import *
import math
INK='#eaf4ff'; FIRE='#ff8a3c'
CSS='''
body{background:#081226;color:#eaf4ff}
.b{font-weight:700}.l{font-weight:300}.dim{color:#a9c4de}
.sh{text-shadow:0 2px 14px rgba(3,9,22,.85),0 0 3px rgba(3,9,22,.7)}
.money{display:flex;gap:38px;align-items:center;font-weight:600;font-size:34px}.money span{display:flex;gap:12px;align-items:center}
.dia{position:absolute;width:20px;height:20px;background:#ff8a3c;transform:rotate(45deg);box-shadow:0 0 16px #ff8a3c}
'''
def money(right,y): return f'<div class="a money sh" style="right:{right}px;top:{y}px">'+''.join(f'<span><b style="color:{k}">{sign(s,40,"--under:#10203e")}</b>{n}</span>' for s,k,n in (('gem','#b79bff','1,240'),('coin','#ffce6a','36,500'),('ticket','#7fd0ff','3')))+'</div>'
def node(x,y,r,s,name,sub='',hot=False,wait=False,size=50,al='right',lit=INK):
    core=f'radial-gradient(circle at 50% 42%,#fff2d8 0,#ffb35c 30%,#e4571a 68%,#7c1f0c 100%)' if hot else 'radial-gradient(circle at 50% 35%,#2f5f92 0,#132a4e 62%,#0b1a34 100%)'
    glow='box-shadow:0 0 90px rgba(255,130,50,.75),0 0 26px rgba(255,190,110,.9);' if hot else 'box-shadow:0 0 34px rgba(120,190,255,.28);'
    rays=''.join(f'<i class=a style="left:{r-2}px;top:{-r*.42 if i%2==0 else -r*.24}px;width:4px;height:{r*.3 if i%2==0 else r*.14}px;background:{"#ffd9a0" if hot else "#9cc8f0"};transform-origin:2px {r*1.42 if i%2==0 else r*1.24}px;transform:rotate({i*45}deg)"></i>' for i in range(8) if i!=6) if hot else ''
    s=f'<div class=a style="left:{x-r}px;top:{y-r}px;width:{2*r}px;height:{2*r}px">{rays}<div class=a style="inset:0;border-radius:50%;background:{core};{glow}border:{5 if hot else 3}px solid {"#ffe3b8" if hot else "#9cc8f0"};display:grid;place-items:center;color:{"#fff" if hot else INK}">{sign(s,int(r*.95),"--under:#1a3358")}</div>{"<i class=dia style=right:4px;top:4px></i>" if wait else ""}</div>'
    pos=f'right:{W-x+r+30}px;text-align:right' if al=='right' else f'left:{x+r+30}px'
    return s+f'<div class="a sh" style="{pos};top:{y-(size*.62 if not sub else size*.98)}px;white-space:nowrap"><div style="font-size:{size}px;line-height:1.2;font-weight:{800 if hot else 600}">{name}</div>'+(f'<div class=dim style="font-size:30px;font-weight:500;margin-top:6px;{"color:#ffd9b0" if hot else ""}">{sub}</div>' if sub else '')+'</div>'
def arc(cx,cy,R,wd=26,a0=95,a1=265,gaps=()):
    s=''; n=20
    for i in range(n):
        if i in gaps: continue
        p,q=[math.radians(a0+(a1-a0)*(i+t)/n) for t in (.03,.97)]
        for rr,ww,k in ((R,wd,'rgba(18,42,78,.86)'),(R+wd*.34,wd*.3,'rgba(150,200,245,.95)'),(R-wd*.42,3,'rgba(110,160,210,.8)')):
            s+=f'<path d="M{cx+rr*math.cos(p):.1f} {cy+rr*math.sin(p):.1f}A{rr} {rr} 0 0 1 {cx+rr*math.cos(q):.1f} {cy+rr*math.sin(q):.1f}" stroke="{k}" stroke-width="{ww}" fill="none"/>'
    return f'<svg class=a style="left:0;top:0;filter:drop-shadow(0 0 18px rgba(3,9,22,.7))" width="{W}" height="{H}">{s}</svg>'
def at(cx,cy,R,y): return cx-math.sqrt(R*R-(y-cy)**2)
def icon(x,y,s,name,wait=False): return f'<div class="a sh" style="left:{x}px;top:{y}px;width:150px;text-align:center"><div style="display:grid;place-items:center;height:72px;filter:drop-shadow(0 2px 8px rgba(3,9,22,.8))">{sign(s,62,"--under:#1a3a62")}</div><div style="font-size:28px;font-weight:600;margin-top:8px">{name}</div>{"<i class=dia style=right:26px;top:0></i>" if wait else ""}</div>'
def home():
    cx,cy,R=2760,560,830
    b=world('w','night',args='.47,1.02')
    b+=f'<div class=a style="inset:0;background:linear-gradient(90deg,rgba(5,11,26,.72) 0,rgba(5,11,26,0) 27%,rgba(5,11,26,0) 60%,rgba(5,11,26,.62) 100%)"></div>'
    b+=hero('lin',440,-8,1500,'-webkit-mask:linear-gradient(90deg,#000 86%,transparent 99%);filter:drop-shadow(0 0 60px rgba(255,120,40,.35))')
    b+='<div class=a style="left:0;right:0;bottom:0;height:300px;background:linear-gradient(0deg,rgba(6,12,28,.9),rgba(6,12,28,0))"></div>'
    b+='<div class=a style="left:1420px;top:440px;width:420px;height:260px;background:radial-gradient(closest-side,rgba(5,11,26,.85),rgba(5,11,26,0))"></div>'
    b+=arc(cx,cy,R,gaps=(1,2,18))
    ys=[(212,60,'heroes','Heroes',''),(372,60,'melee','Team',''),(770,60,'cards','Recruit',''),(925,60,'fist','Playground','')]
    for y,r,s,n,t in ys: b+=node(at(cx,cy,R,y),y,r,s,n,t,wait=n=='Recruit')
    b+=node(at(cx,cy,R,570),570,112,'book','Story','The First Awakening',hot=True,size=92)
    b+=f'<div class="a sh" style="left:90px;top:62px"><div style="font-size:150px;line-height:1;font-weight:200;letter-spacing:-.03em">Lin</div><div style="font-size:34px;font-weight:600;margin-top:20px;display:flex;gap:16px;align-items:center"><span style="color:#ffb35c">{sign("burn",38)}</span>Fire warrior</div><div style="font-size:34px;font-weight:300;margin-top:10px" class=dim>Level 12</div><div style="margin-top:34px;font-size:30px;font-weight:600;border-bottom:3px solid #ff8a3c;display:inline-block;padding-bottom:8px">Change</div></div>'
    for i,(s,n,w) in enumerate((('tasks','Missions',True),('mail','Mail',True),('bag','Items',False),('shop','Shop',False),('news','News',False),('cards','Records',False))):
        if n=='Records': s='book'
        b+=icon(60+(i%3)*160,790+(i//3)*136,s,n,w)
    b+=money(270,44)+f'<div class="a sh" style="right:80px;top:34px">{sign("gear",62,"--under:#1a3a62")}</div><div class="a sh" style="right:178px;top:28px;font-size:56px;font-weight:700">?</div>'
    render('A1-home',CSS,b)

CH=['When the World Was New','The Fall of the Gods','The Long Quiet','The First Awakening','A World in Chaos','The Warm Sun','Still Water','The Golden Child']
LINE=['The gods made the world, and they did not spare their colours.','A man whose heart the darkness had taken lifted his hand against the gods.','The world lay gentle and still while thousands of years drifted by.','A hundred years ago someone awakened with magic, and a whisper grew into prophecy.','Another awakened, and another, until the sleeping world woke into chaos.']
FACE={'lin':(330,230,250),'celestia':(330,235,270),'lielle':(340,230,280)}
def face(who,s,css=''):
    x,y,c=FACE[who]; k=s/c
    return f'<div style="width:{s}px;height:{s}px;background:url(&quot;{U(old.card(who))}&quot;) {-(x-c/2)*k:.0f}px {-(y-c/2)*k:.0f}px/{720*k:.0f}px {1008*k:.0f}px no-repeat;{css}"></div>'
def top(title): return f'<div class="a sh" style="left:80px;top:46px;display:flex;align-items:center;gap:34px;font-size:50px;font-weight:700">{sign("back",62)}{title}</div><div class="a sh" style="right:80px;top:40px">{sign("home",64)}</div>'
def page():
    b=world('w','night',args='.40,1.12,"#ffd98a"')
    b+='<div class=a style="inset:0;background:radial-gradient(900px 800px at 940px 420px,rgba(255,226,150,.34),rgba(255,214,130,0)),linear-gradient(90deg,rgba(5,11,26,.6) 0,rgba(5,11,26,0) 24%,rgba(5,11,26,0) 48%,rgba(5,11,26,.88) 72%,rgba(5,11,26,.94) 100%)"></div>'
    b+=hero('celestia',330,-70,1480,'filter:drop-shadow(0 0 50px rgba(255,226,150,.4))')
    b+='<div class=a style="left:0;width:2340px;bottom:0;height:240px;background:linear-gradient(0deg,rgba(6,12,28,.85),rgba(6,12,28,0))"></div>'+top('Heroes')
    b+='<div class=a style="left:149px;top:170px;width:3px;height:860px;background:linear-gradient(#9cc8f000,#9cc8f0 12%,#9cc8f0 88%,#9cc8f000)"></div>'
    for i,(w,j) in enumerate((('lin','knight'),('lin','warrior'),('lin','assassin'),('lin','mage'),('celestia','healer'))):
        on=i==4; r=74 if on else 62; y=258+i*164
        b+=f'<div class=a style="left:{150-r}px;top:{y-r}px;width:{2*r}px;height:{2*r}px;border-radius:50%;overflow:hidden;border:{6 if on else 3}px solid {"#ffd98a" if on else "#9cc8f0"};box-shadow:{"0 0 46px rgba(255,217,138,.8)" if on else "0 4px 16px rgba(3,9,22,.6)"}">{face(w,2*r,"" if on else "filter:brightness(.72) saturate(.8)")}</div><div class=a style="left:{150+r-30}px;top:{y+r-46}px;width:50px;height:50px;border-radius:50%;background:#0d1d38;border:2px solid {"#ffd98a" if on else "#9cc8f0"};display:grid;place-items:center;color:{"#ffd98a" if on else INK}">{sign(j,32)}</div>'
    X=1560
    b+=f'<div class="a sh" style="left:{X-6}px;top:128px;font-size:138px;line-height:1;font-weight:200;letter-spacing:-.03em">Celestia</div>'
    b+=f'<div class="a sh" style="left:{X}px;top:286px;display:flex;gap:16px;align-items:center;font-size:34px;font-weight:600"><span style="color:#ffd98a">{sign("light",42)}</span>Light healer</div><div class="a sh dim" style="right:80px;width:300px;text-align:right;top:206px;font-size:34px">Level 12</div>'
    b+=f'<div class=a style="right:80px;top:264px;width:300px;height:88px;border-radius:44px;background:linear-gradient(180deg,#ffe9b4,#f0b94a);box-shadow:0 0 44px rgba(255,205,110,.55);color:#2a1a04;font-size:36px;font-weight:700;display:grid;place-items:center">Level up</div>'
    st=[('health','Health','90'),('power','Attack','6 - 14'),('knight','Defense','20%'),('vanish','Evade','10%'),('guard','Block','5%'),('assassin','Attack speed','0.8/sec')]
    for i,(s,n,v) in enumerate(st):
        x=X+(i%2)*330; y=386+i//2*66; w=[300,370][i%2]
        b+=f'<div class=a style="left:{x}px;top:{y}px;width:{w}px;height:58px;border-bottom:2px solid rgba(156,200,240,.32);display:flex;align-items:center;font-size:30px"><span style="color:#9cc8f0;margin-right:14px">{sign(s,32)}</span><span class=dim style="flex:1;white-space:nowrap;font-size:{26 if len(n)>9 else 30}px">{n}</span><b style="font-weight:700;font-size:33px">{v}</b></div>'
    sk=[('third.png','55% 20%'),('sanctuary-square.png','50% 55%'),('vow-square.png','50% 40%'),('return-square.png','50% 60%')]
    for i,(f,p) in enumerate(sk):
        on=i==1; r=84 if on else 70; cx=X+78+i*181; cy=706
        b+=f'<div class=a style="left:{cx-r}px;top:{cy-r}px;width:{2*r}px;height:{2*r}px;border-radius:50%;border:{6 if on else 3}px solid {"#ffd98a" if on else "#9cc8f0"};background:url(&quot;{U(D/("art/"+f))}&quot;) {p}/{"150%" if f!="third.png" else "130%"};box-shadow:{"0 0 50px rgba(255,217,138,.65)" if on else "none"}"></div>'
    b+=f'<div class="a sh" style="left:{X}px;top:812px;font-size:42px;font-weight:700">Sanctuary</div><div class="a sh" style="left:{X}px;top:872px;width:712px;font-size:29px;line-height:1.42;color:#d6e6f5">Cover herself and the ally in most danger for 5&nbsp;s.<br><b style="color:#ffd98a">While covered:</b> -80% damage taken. Immune to push back and knockdown.</div>'
    render('A2-hero',CSS,b)
def story(n=3,name='A3-story'):
    t=['bright','fall','quiet','first','chaos'][n]; dark=n!=2
    b='<div class=a style="inset:0;background:#050d1c"></div>'+world('w',t,h=890,args='.64,1.05')
    b+='<div class=a style="inset:0;background:linear-gradient(90deg,rgba(4,14,28,.80) 0,rgba(4,14,28,.42) 30%,rgba(4,14,28,0) 50%),linear-gradient(0deg,#050d1c 0,#050d1c 17.8%,rgba(5,13,28,0) 32%)"></div>'+top('Story')
    b+=f'<div class="a sh" style="left:86px;top:212px;width:900px"><div style="font-size:104px;line-height:1.04;font-weight:800;letter-spacing:-.03em">{CH[n]}</div><div style="font-size:38px;line-height:1.42;margin-top:30px;width:760px;color:#e4f0f8">{LINE[n]}</div></div>'
    b+=f'<div class=a style="left:86px;top:656px;width:460px;height:150px;border-radius:75px;justify-content:center;background:radial-gradient(circle at 50% 0,#ffc27a,#f07a2c 60%,#d9541a);box-shadow:0 0 70px rgba(255,130,50,.6),inset 0 3px 0 rgba(255,240,210,.7);display:flex;align-items:center;gap:24px;font-size:60px;font-weight:800">Fight</div><div class="a sh" style="left:590px;top:708px;font-size:34px;font-weight:600">3 rounds</div>'
    cx,cy,R=1170,6010,5160
    import math
    seg=''
    for i in range(60):
        p=math.radians(-90-15+i*.5); q=math.radians(-90-15+i*.5+.47)
        for rr,ww,k in ((R,44,'rgba(10,24,48,.92)'),(R+17,9,'rgba(190,228,255,.95)'),(R-19,3,'rgba(130,175,220,.8)')): seg+=f'<path d="M{cx+rr*math.cos(p):.1f} {cy+rr*math.sin(p):.1f}A{rr} {rr} 0 0 1 {cx+rr*math.cos(q):.1f} {cy+rr*math.sin(q):.1f}" stroke="{k}" stroke-width="{ww}" fill="none"/>'
    b+=f'<svg class=a style="left:0;top:0" width="{W}" height="{H}">{seg}</svg>'
    for i in range(8):
        x=1170+(i-3.5)*284; y=cy-math.sqrt(R*R-(x-cx)**2); on=i==n; open_=i<=3; r=92 if on else 62
        im=f'<canvas id=c{i} width={2*r} height={2*r}></canvas><script>paint("c{i}","{["bright","fall","quiet","first","chaos"][i]}")</script>' if open_ else f'<div style="width:100%;height:100%;display:grid;place-items:center;background:#101f3a;color:#7f9cbc">{sign("lock",52)}</div>'
        b+=f'<div class=a style="left:{x-r}px;top:{y-r}px;width:{2*r}px;height:{2*r}px;border-radius:50%;overflow:hidden;border:{7 if on else 4}px solid {"#ffd9a0" if on else "#9cc8f0" if open_ else "#48627f"};box-shadow:{"0 0 70px rgba(255,170,90,.8)" if on else "0 4px 20px rgba(3,9,22,.7)"}">{im}</div>'
        if open_: b+=f'<div class="a sh" style="left:{x-150}px;width:300px;top:{y+r+14}px;text-align:center;font-size:{32 if on else 28}px;font-weight:{800 if on else 600};color:{"#ffd9a0" if on else INK}">{i+1}</div>'
        if i<n: b+=f'<div class=a style="left:{x+28}px;top:{y-r-2}px;width:44px;height:44px;border-radius:50%;background:#ffd9a0;color:#4a2208;display:grid;place-items:center">{sign("check",30)}</div>'
        if i==n: b+=f'<i class=dia style="left:{x+58}px;top:{y-r+8}px"></i>'
    render(name,CSS,b)
if __name__=='__main__':
    import sys
    for f in (sys.argv[1:] or ['home','page','story']): globals()[f]()
