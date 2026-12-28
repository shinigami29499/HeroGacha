"""Direction B, "The Colour": the whole screen takes the colour of the hero, as their card does. Black, cream and one colour; everything leans the same way; the names are huge."""
from base import *
from a import CH,LINE,FACE,face
INK='#17090b'; CREAM='#fff4e2'
CSS='''
body{background:#c94539;color:#17090b}
.k{font-weight:900;font-style:italic;letter-spacing:-.045em;line-height:.9}
.sl{position:absolute;overflow:hidden;transform:skewX(-10deg)}.sl>.in{position:absolute;inset:0 -60px;transform:skewX(10deg)}
.dia{position:absolute;width:28px;height:28px;background:#ffd23e;transform:rotate(45deg);border:4px solid #17090b;z-index:3}
'''
def slab(x,y,w,h,bg,inner,css=''): return f'<div class=sl style="left:{x}px;top:{y}px;width:{w}px;height:{h}px;background:{bg};{css}"><div class=in>{inner}</div></div>'
def img(p,css): return f'<img src="{U(D/("art/"+p))}" style="position:absolute;{css}">'
def money(right,y,c=INK,bg='rgba(23,9,11,0)'): return f'<div class=a style="right:{right}px;top:{y}px;display:flex;gap:36px;font-weight:800;font-size:36px;color:{c}">'+''.join(f'<span style="display:flex;gap:12px;align-items:center">{sign(s,42,"--under:"+("#c94539" if c==INK else INK))}{n}</span>' for s,n in (('gem','1,240'),('coin','36,500'),('ticket','3')))+'</div>'
def swirl(k1,k2):
    # long flat flames that carry the card's fire over the whole screen
    import random; r=random.Random(5); s=''
    for i in range(9):
        x=-200+i*330+r.random()*120; y=1130-r.random()*160; a=360+r.random()*560; w=130+r.random()*170
        s+=f'<path d="M{x} {y}C{x+w*.2} {y-a*.4} {x+w*1.7} {y-a*.5} {x+w*1.2} {y-a}C{x+w*2.3} {y-a*.62} {x+w*1.6} {y-a*.3} {x+w*1.9} {y}Z" fill="{k1 if i%2 else k2}"/>'
    return f'<svg class=a style="left:0;top:0" width="{W}" height="{H}">{s}</svg>'
def home():
    b='<div class=a style="inset:0;background:#c94539"></div>'+swirl('#b93a31','#d6553f')
    b+='<div class="a k" style="left:66px;top:66px;font-size:196px;color:#fff4e2;letter-spacing:-.07em">Lin</div>'
    b+=hero('lin',250,-40,1560,'-webkit-mask:linear-gradient(90deg,#000 86%,transparent 99%);')
    b+='<div class=sl style="left:1430px;top:-20px;width:1200px;height:1130px;background:#17090b"></div>'
    # Story: cream, the picture of the next chapter inside
    b+=slab(1330,128,1100,360,CREAM,'<div style="position:absolute;left:640px;top:0;width:700px;height:360px;overflow:hidden;transform:skewX(-10deg);border-left:14px solid #17090b"><canvas id=s width=760 height=360 style="position:absolute;left:-40px;transform:skewX(10deg)"></canvas></div><script>paint("s","chaos",.46,1.1)</script>'
        '<div class="k" style="position:absolute;left:112px;top:74px;font-size:176px">Story</div><div style="position:absolute;left:128px;top:268px;font-size:36px;font-weight:800;background:#17090b;color:#fff4e2;padding:6px 22px">A World in Chaos</div>','box-shadow:0 0 0 0')
    b+='<i class=dia style="left:1402px;top:112px"></i>'
    def tile(x,y,w,h,name,art,bg,c=CREAM,wait=False): return slab(x,y,w,h,bg,art+f'<div class="k" style="position:absolute;left:96px;bottom:22px;font-size:62px;color:{c};letter-spacing:-.03em;text-shadow:0 0 18px {bg},0 0 6px {bg}">{name}</div>')+(f'<i class=dia style="left:{x+26}px;top:{y-14}px"></i>' if wait else '')
    heroes=''.join(img(f'{w}-body.png',f'left:{l}px;top:{t}px;height:{h}px') for w,l,t,h in (('lin',20,-52,560),('celestia',250,-20,470)))
    b+=tile(1300,512,500,252,'Heroes',heroes,'#3c5f9e')
    team=''.join(f'<div style="position:absolute;left:{190+i*88}px;top:{26+i*0}px;transform:skewX(-10deg);overflow:hidden;width:80px;height:134px;background:#c94539">{face("lin" if i<4 else "celestia",150,f"margin-left:-34px;transform:skewX(10deg);{["","","","",""][i]}")}</div>' for i in range(4))
    b+=tile(1816,512,560,252,'Team',team,'#c94539')
    b+=tile(1254,788,340,252,'Recruit',img('lielle-body.png','left:118px;top:-30px;height:640px;filter:brightness(0) opacity(.55)'),'#e0a640',INK,True)
    b+=tile(1610,788,430,252,'Playground',img('dragon-square.png','left:110px;top:-60px;height:430px;-webkit-mask:linear-gradient(0deg,transparent 12%,#000 40%)'),'#2a0c0c')
    for i,(s,n) in enumerate((('bag','Items'),('shop','Shop'))): b+=slab(2056-i*22,788+i*132,360,120,CREAM,f'<div style="position:absolute;left:92px;top:32px">{sign(s,56,"--under:#fff4e2")}</div><div style="position:absolute;left:168px;top:30px;font-size:44px;font-weight:900;font-style:italic">{n}</div>')
    b+=money(250,46,CREAM)+f'<div class=a style="right:70px;top:38px;color:{CREAM}">{sign("gear",60,"--under:#17090b")}</div><div class="a" style="right:164px;top:24px;font-size:60px;font-weight:900;color:{CREAM}">?</div>'
    for i,(s,n,w) in enumerate((('tasks','Missions',1),('mail','Mail',1),('news','News',0),('book','Records',0))):
        y=776+i//2*142; x=70+i%2*166-i//2*25
        b+=slab(x,y,150,126,INK,f'<div style="position:absolute;left:103px;top:16px;color:{CREAM}">{sign(s,58,"--under:#17090b")}</div><div style="position:absolute;left:0;right:0;top:80px;text-align:center;font-size:27px;font-weight:700;color:{CREAM}">{n}</div>')+(f'<i class=dia style="left:{x+136}px;top:{y-10}px"></i>' if w else '')
    b+=f'<div class=a style="left:86px;top:52px"><div style="height:186px"></div><div style="display:flex;gap:12px;align-items:center;font-size:36px;font-weight:800;margin-top:22px;text-shadow:0 0 14px #c94539,0 0 6px #c94539;color:{CREAM}">{sign("burn",38)}Fire warrior</div><div style="font-size:34px;font-weight:600;margin-top:8px;color:{CREAM}">Level 12</div><div style="margin-top:20px;font-size:32px;font-weight:800;border-bottom:5px solid {INK};display:inline-block">Change</div></div>'
    render('B1-home',CSS,b)
def page():
    G='#d5ab75'
    b=f'<div class=a style="inset:0;background:{G}"></div>'+swirl('#cc9f66','#dfba88')
    b+='<div class="a k" style="left:270px;top:120px;font-size:330px;color:#fff4e2;letter-spacing:-.07em;white-space:nowrap">Celestia</div>'
    b+=hero('celestia',330,-60,1500)
    b+='<div class=sl style="left:1500px;top:-20px;width:1100px;height:1130px;background:#17090b"></div>'
    b+=f'<div class=a style="left:70px;top:44px;display:flex;align-items:center;gap:26px;font-size:50px;font-weight:900;font-style:italic">{sign("back",62)}Heroes</div>'
    for i,(w,j) in enumerate((('lin','knight'),('lin','warrior'),('lin','assassin'),('lin','mage'),('celestia','healer'))):
        on=i==4; x=140-i*27+(24 if on else 0); y=164+i*176
        b+=slab(x,y,190 if on else 150,158,INK if not on else CREAM,f'<div style="position:absolute;left:{58 if on else 54}px;top:-10px">{face(w,190,"" if on else "filter:grayscale(.75) brightness(.8)")}</div>',f'border:{8 if on else 0}px solid {INK}')+f'<div class=a style="left:{x+(150 if on else 116)}px;top:{y+100}px;width:52px;height:52px;background:{INK};color:{CREAM};display:grid;place-items:center">{sign(j,36)}</div>'
    X=1580
    b+=f'<div class=a style="left:{X}px;top:58px;color:{CREAM}"><div style="display:flex;gap:16px;align-items:center;font-size:40px;font-weight:800"><span style="color:#ffd98a">{sign("light",46)}</span>Light healer</div><div class=k style="font-size:92px;margin-top:26px;color:#ffd98a">Level 12</div></div>'
    b+=slab(2010,150,300,88,'#ffd23e',f'<div class=k style="position:absolute;left:52px;width:300px;text-align:center;top:22px;font-size:42px;letter-spacing:-.03em;color:{INK}">Level up</div>')+f'<div class=a style="right:80px;top:42px;color:{CREAM}">{sign("home",64)}</div>'
    st=[('Health','90',.45),('Attack','6 - 14',.4),('Defense','20%',.33),('Evade','10%',.17),('Block','5%',.09),('Attack speed','0.8/sec',.44)]
    for i,(n,v,f) in enumerate(st):
        x=X-8-(i//2)*13+(i%2)*330; w=[298,366][i%2]; y=300+i//2*86
        b+=f'<div class=a style="left:{x}px;top:{y}px;width:{w}px;color:{CREAM}"><div style="display:flex;justify-content:space-between;align-items:baseline;white-space:nowrap"><span style="font-size:{27 if len(n)>9 else 31}px;font-weight:600">{n}</span><b style="font-size:38px;font-weight:900;font-style:italic">{v}</b></div><div style="height:9px;background:#4b3432;margin-top:4px;transform:skewX(-10deg)"><div style="height:9px;width:{f*100}%;background:#ffd98a"></div></div></div>'
    sk=[('third.png','left:-30px;top:-30px;height:560px',0),('sanctuary-square.png','left:-10px;top:-50px;height:400px',1),('vow-square.png','left:-60px;top:-10px;height:330px',0),('return-square.png','left:-60px;top:-10px;height:330px',0)]
    x=1520
    for f,c,on in sk:
        w=330 if on else 150; b+=slab(x,576,w,276,INK,img(f,c.replace('left:-','left:') if on else c),f'border:{9 if on else 5}px solid {"#ffd23e" if on else CREAM};'); x+=w+14
    b+=f'<div class=a style="left:1500px;top:868px;width:780px;color:{CREAM}"><div style="font-size:46px;font-weight:900;font-style:italic">Sanctuary</div><div style="font-size:29px;line-height:1.36;margin-top:2px;font-weight:500">Cover herself and the ally in most danger for 5&nbsp;s.<br><b style="color:#ffd23e;font-weight:800">While covered:</b> -80% damage taken. Immune to push back and knockdown.</div></div>'
    render('B2-hero',CSS,b)
def story():
    b=f'<div class=a style="inset:0;background:{INK}"></div>'; T=['bright','fall','quiet','first','chaos']; n=4
    w=[200,186,186,186,850,186,186,186]; x=14
    for i in range(8):
        on=i==n; ww=w[i]
        if i<5: inn=f'<canvas id=c{i} width={ww+400} height=1080 style="position:absolute;left:-140px;top:0;{"" if on else "filter:saturate(1.1)"}"></canvas><script>paint("c{i}","{T[i]}",{ .5 if on else .42},{.95 if on else .9})</script>'
        else: inn=img(f'{["lin","lielle","celestia"][i-5]}-body.png','left:-190px;top:60px;height:1120px;filter:brightness(0) opacity(.55)')
        bg=['','','','','','#8a332d','#4a6c90','#96743f'][i]
        b+=f'<div class=sl style="left:{x}px;top:-20px;width:{ww}px;height:1130px;background:{bg};transform-origin:50% 50%"><div class=in style="inset:0 -100px">{inn}</div></div>'
        cx=x+ww/2
        if not on: b+=f'<div class="a k" style="left:{cx-100-60}px;width:200px;text-align:center;top:880px;font-size:120px;color:{CREAM if i<5 else "rgba(255,244,226,.4)"};text-shadow:0 0 24px rgba(23,9,11,.7)">{i+1}</div>'
        if i<n: b+=f'<div class=a style="left:{cx+62}px;top:150px;width:64px;height:64px;background:{CREAM};display:grid;place-items:center;transform:skewX(-10deg)">{sign("check",44)}</div>'
        if i>n: b+=f'<div class=a style="left:{cx-34}px;top:500px;color:{CREAM}">{sign("lock",76)}</div>'
        x+=ww+16
    X=850
    b+=f'<div class=a style="left:{X-70}px;top:0;width:900px;height:1080px;clip-path:polygon(18% 0,108% 0,88% 100%,-4% 100%);background:linear-gradient(0deg,rgba(11,7,38,.93) 0,rgba(11,7,38,.72) 40%,rgba(11,7,38,0) 66%)"></div>'
    b+=f'<div class=a style="left:{X+10}px;top:496px;color:{CREAM};width:800px"><div class=k style="font-size:142px;line-height:.94">A World<br>in Chaos</div></div><div class=a style="left:{X-26}px;top:786px;width:660px;color:{CREAM};font-size:33px;line-height:1.36;font-weight:500">Another awakened, and another, until the sleeping world woke into chaos.</div>'
    b+=slab(X-30,896,460,150,'#ffd23e',f'<div class=k style="position:absolute;left:66px;width:460px;text-align:center;top:42px;font-size:72px;color:{INK}">Fight</div>')+f'<div class=a style="left:{X+462}px;top:946px;font-size:40px;font-weight:800;font-style:italic;color:{CREAM}">5 rounds</div>'
    b+=slab(-40,28,480,96,INK,f'<div style="position:absolute;left:150px;top:18px;display:flex;gap:26px;align-items:center;color:{CREAM};font-size:50px;font-weight:900;font-style:italic">{sign("back",60)}Story</div>')+slab(2200,28,200,96,INK,f'<div style="position:absolute;left:100px;top:16px;color:{CREAM}">{sign("home",62)}</div>')
    render('B3-story',CSS,b)
if __name__=='__main__':
    for f in (sys.argv[1:] or ['home','page','story']): globals()[f]()
