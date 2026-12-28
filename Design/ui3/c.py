"""Direction C, "The Hall": the dark hall of the gods, lit only by its windows of coloured glass. What can be opened is a window with light behind it; what is locked is a dark one."""
from base import *
from a import CH,LINE,FACE,face
import math,random
INK='#f6ecd9'; GOLD='#e7b85a'
CSS='''
body{background:#120d20;color:#f6ecd9}
.sh{text-shadow:0 2px 14px rgba(10,6,20,.9),0 0 4px rgba(10,6,20,.8)}
.dia{position:absolute;width:22px;height:22px;background:#ffd977;transform:rotate(45deg);box-shadow:0 0 18px #ffb84a;border:3px solid #3a2408}
.gold{color:#ffdc8c}
'''
def lancet(w,h): r=w*.92; k=math.sqrt(r*r-(r-w/2)**2); return f'M0 {h}V{k:.1f}A{r:.1f} {r:.1f} 0 0 1 {w/2} 0A{r:.1f} {r:.1f} 0 0 1 {w} {k:.1f}V{h}Z'
N=[0]
def window(x,y,w,h,paint_,cell=44,lit=True,frame=12,glow='#b98cff',extra='',keep=.35,seed=3,hot=False):
    N[0]+=1; i=N[0]; p=lancet(w,h); f=frame
    inner=f'<canvas id=g{i} width={w} height={h} style="position:absolute;left:0;top:0"></canvas><script>{{const cv=document.getElementById("g{i}"),c=cv.getContext("2d"),w={w},h={h};{paint_};glass(cv,{cell},{{seed:{seed},keep:{keep}}})}}</script>'
    s=f'<div class=a style="left:{x}px;top:{y}px;width:{w}px;height:{h}px;{f"filter:drop-shadow(0 0 {46 if hot else 24}px {glow})" if lit else ""}"><div class=a style="inset:0;clip-path:path(&quot;{p}&quot;)">{inner}{extra}</div><svg class=a style="left:{-f*2}px;top:{-f*2}px;overflow:visible" width="{w+4*f}" height="{h+4*f}" viewBox="{-f*2} {-f*2} {w+4*f} {h+4*f}" fill="none"><path d="{p}" stroke="#0d0916" stroke-width="{f*2.4}"/><path d="{p}" stroke="{("#ffd98a" if hot else "#b98f4a") if lit else "#4a4058"}" stroke-width="{f*.9}"/><path d="{p}" stroke="{"#fff3cf" if lit else "#6a5f7c"}" stroke-width="{f*.22}" transform="translate(-{f*.25} -{f*.2})"/></svg></div>'
    return s
def flat(k1,k2): return f'const g=c.createLinearGradient(0,0,0,h);g.addColorStop(0,"{k1}");g.addColorStop(1,"{k2}");c.fillStyle=g;c.fillRect(0,0,w,h)'
def time(t,X=.5,Z=1): return f'TIMES["{t}"](c,w,h,{X},{Z})'
def hall(cx,cy,R,k1,k2,k3,floor=870,rays=16):
    """The hall: walls, ribs, the great round window behind the hero, its light on the floor."""
    js=f'''{{const el=document.getElementById('hall'),c=el.getContext('2d'),w=2340,h=1080;sky(c,w,h,[[0,'#0d0919'],[.55,'#1c1433'],[1,'#0d0817']]);
    c.fillStyle='#150f28';for(let i=0;i<9;i++){{const x=i*300-60;c.fillRect(x,0,64,{floor});c.fillStyle='#2a1f48';c.fillRect(x+8,0,10,{floor});c.fillStyle='#0f0a1e';c.fillRect(x+44,0,20,{floor});c.fillStyle='#150f28'}}
    for(let i=0;i<5;i++){{c.strokeStyle=i%2?'#2a1f48':'#1a1332';c.lineWidth=16-i*2;c.beginPath();c.arc({cx},{cy},{R}*1.12+i*46,0,TAU);c.stroke()}}
    glow(c,{cx},{cy},{R}*2.1,'{k2}',.55);const o=new OffscreenCanvas({2*R},{2*R}),q=o.getContext('2d'),r=rng(5);q.translate({R},{R});const ks=['{k1}','{k2}','{k3}'];
    const rings=[0,.2,.44,.70,.985],n=[6,{rays//2},{rays},{rays}];for(let j=3;j>=0;j--)for(let i=0;i<n[j]*2;i++){{const a0=i/(n[j]*2)*TAU,a1=(i+1)/(n[j]*2)*TAU,r0=rings[j]*{R},r1=rings[j+1]*{R};q.beginPath();q.arc(0,0,r1,a0,a1);q.arc(0,0,r0,a1,a0,true);q.closePath();q.fillStyle=ks[(i+j+(r()<.3?1:0))%3];q.fill();q.fillStyle='rgba(255,255,255,'+(r()*.28)+')';q.fill();q.fillStyle='rgba(20,8,30,'+(r()*.32)+')';q.fill()}}
    q.setTransform(1,0,0,1,0,0);glass(o,54,{{seed:8,keep:.72,lead:3}});c.save();c.beginPath();c.arc({cx},{cy},{R}*.985,0,TAU);c.clip();c.drawImage(o,{cx-R},{cy-R});c.restore();
    c.save();c.translate({cx},{cy});c.strokeStyle='#120b1f';for(let i=0;i<{rays};i++){{const a=i/{rays}*TAU;c.lineWidth=15;c.beginPath();c.moveTo(Math.cos(a)*{R}*.44,Math.sin(a)*{R}*.44);c.lineTo(Math.cos(a)*{R},Math.sin(a)*{R});c.stroke();const m=a+TAU/{rays}/2;c.lineWidth=11;c.beginPath();c.arc(Math.cos(m)*{R}*.86,Math.sin(m)*{R}*.86,{R}*.115,0,TAU);c.stroke()}}for(const t of[.2,.44,.70]){{c.lineWidth=13;c.beginPath();c.arc(0,0,{R}*t,0,TAU);c.stroke()}}
    for(const[t,k]of[[34,'#0e0918'],[16,'#b98f4a'],[4,'#fff0c4']]){{c.strokeStyle=k;c.lineWidth=t;c.beginPath();c.arc(0,0,{R},0,TAU);c.stroke()}}c.restore();
    const g=c.createLinearGradient(0,{floor},0,h);g.addColorStop(0,'#2b2047');g.addColorStop(1,'#0c0816');c.fillStyle=g;c.fillRect(0,{floor},w,h);c.save();c.beginPath();c.rect(0,{floor},w,h);c.clip();c.globalAlpha=.5;c.globalCompositeOperation='screen';c.filter='blur(5px)';c.translate({cx},{floor});c.scale(1.25,-.42);c.drawImage(o,{-R},{-2*R});c.restore();
    c.strokeStyle='rgba(10,6,20,.55)';c.lineWidth=4;for(let i=-9;i<10;i++){{c.beginPath();c.moveTo({cx}+i*170,{floor});c.lineTo({cx}+i*420,h);c.stroke()}}for(const y of[{floor}+26,{floor}+76,{floor}+160]){{c.beginPath();c.moveTo(0,y);c.lineTo(w,y);c.stroke()}}
    c.save();c.globalCompositeOperation='screen';for(let i=0;i<5;i++){{const a={cx}+(i-2)*{R}*.36,k=ks[i%3],G=c.createLinearGradient(a,{cy},a+(i-2)*160,h);G.addColorStop(0,rgba(k,0));G.addColorStop(.3,rgba(k,.3));G.addColorStop(1,rgba(k,0));c.fillStyle=G;c.beginPath();c.moveTo(a-40,{cy});c.lineTo(a+40,{cy});c.lineTo(a+(i-2)*170+130,h);c.lineTo(a+(i-2)*170-130,h);c.fill()}}c.restore();flakes(c,w,h,70,'#ffe9c0',4,4)}}'''
    return f'<canvas id=hall width=2340 height=1080 style="position:absolute;left:0;top:0"></canvas><script>{js}</script>'
def money(right,y): return f'<div class="a sh" style="right:{right}px;top:{y}px;display:flex;gap:36px;font-weight:600;font-size:34px">'+''.join(f'<span style="display:flex;gap:12px;align-items:center"><b style="color:{k}">{sign(s,40,"--under:#1a1330")}</b>{n}</span>' for s,k,n in (('gem','#c2a2ff','1,240'),('coin','#ffce6a','36,500'),('ticket','#7fd0ff','3')))+'</div>'
def home():
    b=hall(870,390,470,'#ffcf6a','#e86f8e','#5f7fe0')
    b+=hero('celestia',330,-20,1500,'filter:drop-shadow(0 0 50px rgba(255,226,150,.45)) drop-shadow(0 20px 30px rgba(10,6,20,.6))')
    b+='<div class=a style="inset:0;background:linear-gradient(90deg,rgba(13,9,25,.86) 0,rgba(13,9,25,0) 22%,rgba(13,9,25,0) 56%,rgba(13,9,25,.78) 68%),linear-gradient(0deg,rgba(13,9,25,.8) 0,rgba(13,9,25,0) 24%)"></div>'
    b+=window(1548,150,330,800,time('chaos',.5,.5),58,True,14,'rgba(214,110,220,.75)',f'<div class=a style="left:0;right:0;bottom:0;height:340px;background:linear-gradient(0deg,rgba(16,8,40,.92),rgba(16,8,40,0))"></div>',.8,hot=True)
    b+='<i class=dia style="left:1702px;top:118px"></i><div class="a sh" style="left:1548px;width:330px;top:776px;text-align:center"><div style="font-size:92px;font-weight:800;letter-spacing:-.03em;line-height:1">Story</div><div class=gold style="font-size:28px;font-weight:600;margin-top:14px;white-space:nowrap">A World in Chaos</div></div>'
    W2=[('heroes','Heroes','#7fb4ff','#2c4fb0',0),('melee','Team','#ff9a6a','#a82f2f',0),('cards','Recruit','#ffe08a','#c07a1e',1),('fist','Playground','#ff8fb0','#8a2a6a',0),('bag','Items','#8fe6c0','#1f7a72',0),('shop','Shop','#c9a2ff','#5b36a8',0)]
    for i,(s,n,k1,k2,wt) in enumerate(W2):
        x=1944+(i%2)*180; y=140+(i//2)*300
        b+=window(x,y,146,206,flat(k1,k2),30,True,8,k2,f'<div class=a style="inset:0;display:grid;place-items:center;padding-top:44px;color:#fff;filter:drop-shadow(0 0 10px rgba(20,8,30,.9)) drop-shadow(0 2px 3px rgba(20,8,30,.9))">{sign(s,82,"--under:"+k2)}</div>',.3,seed=i+4)
        b+=f'<div class="a sh" style="left:{x-30}px;width:206px;top:{y+218}px;text-align:center;font-size:{32 if len(n)<9 else 30}px;font-weight:700">{n}</div>'+(f'<i class=dia style="left:{x+124}px;top:{y+26}px"></i>' if wt else '')
    b+=money(270,38)+f'<div class="a sh" style="right:80px;top:30px">{sign("gear",60,"--under:#1a1330")}</div><div class="a sh" style="right:176px;top:22px;font-size:56px;font-weight:700">?</div>'
    b+=f'<div class="a sh" style="left:80px;top:54px"><div style="font-size:118px;line-height:1;font-weight:300;letter-spacing:-.03em">Celestia</div><div style="font-size:34px;font-weight:600;margin-top:18px;display:flex;gap:14px;align-items:center"><span class=gold>{sign("light",42)}</span>Light healer</div><div style="font-size:34px;font-weight:400;margin-top:8px;opacity:.85">Level 12</div><div style="margin-top:26px;font-size:30px;font-weight:600;border-bottom:3px solid {GOLD};display:inline-block;padding-bottom:6px">Change</div></div>'
    for i,(s,n,w) in enumerate((('tasks','Missions',1),('mail','Mail',1),('news','News',0),('book','Records',0))):
        x=70+i%2*170; y=770+i//2*142; b+=f'<div class="a sh" style="left:{x}px;top:{y}px;width:150px;text-align:center"><div style="display:grid;place-items:center;height:70px">{sign(s,60,"--under:#1a1330")}</div><div style="font-size:28px;font-weight:600;margin-top:6px">{n}</div>{"<i class=dia style=right:24px;top:0></i>" if w else ""}</div>'
    render('C1-home',CSS,b)
def page():
    b=hall(900,390,470,'#ffb347','#e0452c','#7a1c3c')
    b+=hero('lin',240,-10,1500,'-webkit-mask:linear-gradient(90deg,#000 86%,transparent 99%);filter:drop-shadow(0 20px 30px rgba(10,6,20,.6))')
    b+='<div class=a style="inset:0;background:linear-gradient(90deg,rgba(13,9,25,.8) 0,rgba(13,9,25,0) 20%,rgba(13,9,25,0) 54%,rgba(13,9,25,.92) 68%),linear-gradient(0deg,rgba(13,9,25,.8) 0,rgba(13,9,25,0) 20%)"></div>'
    b+=f'<div class="a sh" style="left:80px;top:46px;display:flex;align-items:center;gap:34px;font-size:50px;font-weight:700">{sign("back",62)}Heroes</div><div class="a sh" style="right:80px;top:40px">{sign("home",64)}</div>'
    for i,(w,j) in enumerate((('lin','knight'),('lin','warrior'),('lin','assassin'),('lin','mage'),('celestia','healer'))):
        on=i==1; ww=144 if on else 116; hh=172 if on else 146; x=150-ww//2; y=160+i*176; p=lancet(ww,hh)
        b+=f'<div class=a style="left:{x}px;top:{y}px;width:{ww}px;height:{hh}px;{"filter:drop-shadow(0 0 22px #ff9a3c)" if on else ""}"><div class=a style="inset:0;clip-path:path(&quot;{p}&quot;)">{face(w,190,f"margin-left:{(ww-190)//2}px;margin-top:4px;"+("" if on else "filter:brightness(.6) saturate(.8)"))}</div><svg class=a style="left:0;top:0;overflow:visible" width="{ww}" height="{hh}" fill="none"><path d="{p}" stroke="{"#ffd98a" if on else "#8a6f45"}" stroke-width="{8 if on else 5}"/></svg></div><div class=a style="left:{x+ww-30}px;top:{y+hh-46}px;width:50px;height:50px;border-radius:50%;background:#1a1330;border:3px solid {"#ffd98a" if on else "#8a6f45"};display:grid;place-items:center">{sign(j,32)}</div>'
    X=1590
    b+=f'<div class="a sh" style="left:{X-6}px;top:46px;font-size:158px;line-height:1;font-weight:300;letter-spacing:-.03em">Lin</div><div class="a sh" style="left:{X}px;top:216px;display:flex;gap:14px;align-items:center;font-size:34px;font-weight:600"><span style="color:#ff9a4a">{sign("burn",40)}</span>Fire warrior</div><div class="a sh" style="right:80px;width:300px;text-align:center;top:134px;font-size:34px;opacity:.85">Level 12</div>'
    b+=f'<div class=a style="right:80px;top:192px;width:300px;height:88px;clip-path:polygon(20px 0,calc(100% - 20px) 0,100% 20px,100% calc(100% - 20px),calc(100% - 20px) 100%,20px 100%,0 calc(100% - 20px),0 20px);background:linear-gradient(180deg,#ffe7a6,#e9a93c);color:#2a1604;font-size:36px;font-weight:700;display:grid;place-items:center">Level up</div>'
    st=[('health','Health','120'),('power','Attack','7 - 20'),('knight','Defense','35%'),('vanish','Evade','40%'),('guard','Block','15%'),('assassin','Attack speed','1.2/sec')]
    for i,(s,n,v) in enumerate(st):
        x=X+(i%2)*318; y=310+i//2*62; w=[290,352][i%2]
        b+=f'<div class=a style="left:{x}px;top:{y}px;width:{w}px;height:54px;border-bottom:2px solid rgba(231,184,90,.38);display:flex;align-items:center;font-size:30px;white-space:nowrap"><span class=gold style="margin-right:12px">{sign(s,30)}</span><span style="flex:1;opacity:.85;font-size:{26 if len(n)>9 else 30}px">{n}</span><b style="font-size:33px">{v}</b></div>'
    for i,(f,pos) in enumerate((('dome-square.png','50% 60%'),('dragon-square.png','40% 60%'),('rising-square.png','40% 40%'),('ember-square.png','60% 40%'))):
        on=i==0; x=X+6+i*172; w=146; h=270 if on else 240; y=530 if on else 552; p=lancet(w,h)
        b+=f'<div class=a style="left:{x}px;top:{y}px;width:{w}px;height:{h}px;{"filter:drop-shadow(0 0 28px #ff8a3c)" if on else ""}"><div class=a style="inset:0;clip-path:path(&quot;{p}&quot;);background:url(&quot;{U(D/("art/"+f))}&quot;) {pos}/auto {118 if on else 112}%"></div><svg class=a style="left:0;top:0;overflow:visible" width="{w}" height="{h}" fill="none"><path d="{p}" stroke="#0d0916" stroke-width="16"/><path d="{p}" stroke="{"#ffd98a" if on else "#a37f45"}" stroke-width="{8 if on else 5}"/></svg></div>'
    b+=f'<div class="a sh" style="left:{X}px;top:826px;font-size:42px;font-weight:700">Fire Dome</div><div class="a sh" style="left:{X}px;top:884px;width:690px;font-size:29px;line-height:1.4"><b class=gold>Before a hit:</b> a dome with a barrier of 36 for up to 1.5&nbsp;s. Push back the enemies inside and melee attackers. Deflect shots. Immune to crowd control.</div>'
    render('C2-hero',CSS,b)
def story():
    n=3; T=['bright','fall','quiet','first','chaos']
    b='''<canvas id=wall width=2340 height=1080 style="position:absolute;left:0;top:0"></canvas><script>{const c=document.getElementById('wall').getContext('2d'),w=2340,h=1080;sky(c,w,h,[[0,'#0c0817'],[.5,'#1d1536'],[1,'#0c0816']]);glow(c,1170,420,900,'#6a86c8',.5);
      const g=c.createLinearGradient(0,850,0,h);g.addColorStop(0,'#2a2046');g.addColorStop(1,'#0c0816');c.fillStyle=g;c.fillRect(0,850,w,230)}</script>'''
    ks=['#ffb24a','#ff4a2c','#dfeaff','#8df0a0','#d86ae0']; w=[204,204,204,540,204,204,204,204]; gap=36; x=(2340-sum(w)-gap*7)//2; light=''; win=''
    for i in range(8):
        on=i==n; op=i<=n; ww=w[i]; hh=760 if on else 560; y=88 if on else 240
        ex=f'<div class=a style="left:0;right:0;bottom:0;height:400px;background:linear-gradient(0deg,rgba(8,30,48,.95) 0,rgba(8,30,48,.8) 58%,rgba(8,30,48,0))"></div>' if on else ''
        if op: win+=window(x,y,ww,hh,time(T[i],.5,.62 if on else .34),74 if on else 44,True,14 if on else 10,ks[i],ex,.8,seed=i+2,hot=on)
        else: win+=window(x,y,ww,hh,flat('#2c2444','#171029'),42,False,10,'#000',f'<div class=a style="inset:0;display:grid;place-items:center;color:#8d80a8">{sign("lock",66)}</div>',.3,seed=i+2)
        if op: light+=f'<div class=a style="left:{x-(1170-x-ww/2)*-.10-40}px;top:856px;width:{ww+80}px;height:210px;background:linear-gradient(180deg,{ks[i]}{"99" if on else "77"},{ks[i]}00);clip-path:polygon(14% 0,86% 0,100% 100%,0 100%);filter:blur(12px)"></div>'
        if not on: win+=f'<div class="a sh" style="left:{x}px;width:{ww}px;top:{y+hh+26}px;text-align:center;font-size:44px;font-weight:700;color:{INK if op else "#8d80a8"}">{i+1}</div>'
        if i<n: win+=f'<div class=a style="left:{x+ww/2-27}px;top:{y+hh-80}px;width:54px;height:54px;border-radius:50%;background:#ffd98a;color:#4a2808;display:grid;place-items:center;box-shadow:0 0 0 5px #1a1024">{sign("check",36)}</div>'
        if on: cx=x+ww/2; win+=f'<i class=dia style="left:{cx-11}px;top:52px"></i><div class="a sh" style="left:{x}px;width:{ww}px;top:540px;text-align:center"><div style="font-size:78px;line-height:1.02;font-weight:800;letter-spacing:-.03em">The First<br>Awakening</div><div style="font-size:30px;line-height:1.36;margin:18px 44px 0;font-weight:500">{LINE[n]}</div></div><div class=a style="left:{cx-230}px;top:880px;width:460px;height:150px;clip-path:polygon(20px 0,calc(100% - 20px) 0,100% 20px,100% calc(100% - 20px),calc(100% - 20px) 100%,20px 100%,0 calc(100% - 20px),0 20px);background:linear-gradient(180deg,#ffe7a6,#e9a03c);color:#2a1604;font-size:60px;font-weight:800;display:grid;place-items:center">Fight</div><div class="a sh" style="left:{cx+254}px;top:934px;font-size:34px;font-weight:600">3 rounds</div>'
        x+=ww+gap
    b+=light+win+f'<div class="a sh" style="left:80px;top:46px;display:flex;align-items:center;gap:34px;font-size:50px;font-weight:700">{sign("back",62)}Story</div><div class="a sh" style="right:80px;top:40px">{sign("home",64)}</div>'
    render('C3-story',CSS,b)
if __name__=='__main__':
    for f in (sys.argv[1:] or ['home','page','story']): globals()[f]()
