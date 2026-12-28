import numpy as np,sys
from PIL import Image
fr=lambda a:a-np.floor(a)
def H(x,y):
    a=fr(x*.1031); b=fr(y*.1030); k=a*(b+33.33)+b*(a+33.33); a=a+k; b=b+k; return fr((a+b)*a)
def N(x,y):
    i,j=np.floor(x),np.floor(y); u,v=x-i,y-j; u=u*u*(3-2*u); v=v*v*(3-2*v)
    return (H(i,j)*(1-u)+H(i+1,j)*u)*(1-v)+(H(i,j+1)*(1-u)+H(i+1,j+1)*u)*v
def Bi(x,y): a=N(x,y)*2-1; b=N(x*2.1+5.7,y*2.1+5.7)*2-1; return np.clip(np.sqrt(a*a+.015)*1.05+np.sqrt(b*b+.015)*.42,0,1)
def ss(a,b,x): t=np.clip((x-a)/(b-a),0,1); return t*t*(3-2*t)
def le(a,b,t): return a+(b-a)*t
def Tones(h):
    c=np.array([.24,.010,.005])*np.ones(h.shape+(3,))
    w=.07 if LOOK==1 else .025
    for col,m in (((.88,.062,.004),.175),((1.38,.30,.007),.375),((1.60,.78,.040),.595),((1.85,1.50,.55),.845)): c=le(c,np.array(col),ss(m-w,m+w,h)[...,None])
    return c
def Curl(px,py,r,way,turn,slim=1.):
    # a rolling flame: long along its way, round at both ends; bright at its root, dark over its back, the tones hook round
    py=np.where(py>0,py*.74,py)*slim; l=np.hypot(px,py)/np.maximum(r,.001); w=np.arctan2(px*way,-py)+l*CURL+turn
    side=.5+.5*np.cos(w); return 1-l,ss(0,.20,1-l)*le(.30,.80,ss(.20,.80,side*.75+.35*(1-l)))
def Ball(x,y,seed,t,warm=1,far=0.,on=(1.,0.)):
    qx=x*(1+far); qy=(y*2-.74)*(1+far); fx,fy=qx,qy; room=(1-np.maximum(abs(x),abs(y*2-1)))*.8*(1+far); k=np.clip(qx*on[0]+qy*on[1],-far,far); qx=qx-on[0]*k; qy=qy-on[1]*k
    roll=Bi(fx*1.7+seed,fy*1.7+seed*1.7-t*1.6); r=np.hypot(qx,qy); d=.50+.07*roll-r; heat=le(.17,.50,warm)*ss(0,.16,d)+(roll-.35)*.30
    for k in range(4 if LOOK==1 else 6):
        u=t*1.05+k*.382+(.17 if k%2 else 0)+seed; turn=np.floor(u); f=u-turn; h=H(turn*.73+k*3.1,np.floor(seed*7)+k); g=H(turn*1.31+k,np.floor(seed*5)+9); way=1 if k%2 else -1
        size=(.17+.17*h)*(1 if way>0 else .82)*(1.18 if LOOK==3 else 1)*ss(-.1,.25,f)*(1-.62*ss(.50,1,f)); show=ss(0,.16,f)*(1-ss(.80,1,f)); s=far*(g*1.7-.85)*(1-.4*f); ax=way*le(.06+.26*g,.34-.16*h,np.sin(f*2.6))+on[0]*s; ay=le(-.30,{1:.46,2:.56,3:.68}[LOOK]+.14*g,f)+on[1]*s
        lean=way*(.55-1.1*f); cs,sn=np.cos(lean),np.sin(lean); px,py=fx-ax,fy-ay; e,c=Curl(px*cs-py*sn,px*sn+py*cs,size,way,(f-.5)*1.6); e=e*size-(1-show)*.20; m=ss(0,.035,e); heat=le(heat,np.maximum(c*le(.72,1.05,warm)*(1.10-.55*f),.42*(1-ss(.10,.40,f))),m*ss(.02,.25,f)); d=np.maximum(d,e)
    heat=np.maximum(heat,ss(.30,.02,np.hypot(fx,fy+.06)/(1+.8*far)+(roll-.4)*.30)*warm)
    d=np.maximum(np.minimum(d,room),.52-r); return Tones(heat),ss(0,.045,d)
def Tail(x,y,seed,t,far):
    s=y*far; bend=(N(s*.55-t*1.6+seed,seed*3.1+0*s)-.5)*.55*ss(0,.5,y); x=x-bend; roll=Bi(x*1.2+seed,s*.55-t*2.2); wide=le(.80,.42,y); start=np.minimum(1,s*.6+.55); d=wide*start*(.74+.42*roll)-abs(x)-1.5*ss(.42,.86,y)
    heat=ss(0,.24,d)*.44+(roll-.35)*.36; go=t*2.0; v=s*.52-go; cell=np.floor(v)
    for k in range(6):
        n=cell+k//2-1; way=1 if k%2 else -1; h=H(n*1.7+way,seed+way*3); g=H(n*.9+4,seed-way*5)
        ay=(n+.5+(g-.5)*.5+way*.25+go)/.52; al=ay/far; big=.20+.24*h; ax=way*(wide*(.30+.55*g)-.35*big); size=np.maximum(.27,big); show=ss(-.05,.10,al)*(1-ss(.58+.26*h,.66+.26*h,al))*((h+(al<.55))>.22)
        lean=way*(.10+.30*(g-.5)); px,py=x-ax,s-ay; e,c=Curl(px-py*lean,py,size,way,(h-.5)*1.2,.60); e=e*size-(1-show)*.45; heat=le(heat,c*1.04*(1-.40*al),ss(0,.05,e)); d=np.maximum(d,e)
    cover=ss(0,.06,d)*(1-.45*ss(.55,.95,y)); col=Tones(heat-.22*y); sm=ss(0,.45,wide*1.35*(.60+.55*roll)-abs(x))*ss(.28,.60,y)*(1-ss(.70,1,y))*(.5 if LOOK==1 else .7)
    sc=le(np.array([.030,.024,.026]),np.array([.12,.098,.094]),roll[...,None]); return col*cover[...,None]+sc*(sm*(1-cover))[...,None],cover+sm*(1-cover)
CURL=1.9
CORE=True; LOOK=2
def Ramp(h):
    c=np.array([.26,.010,.004])*np.ones(h.shape+(3,))
    for col,a,b in (((.78,.045,.003),.03,.21),((1.30,.25,.005),.21,.39),((1.70,.80,.035),.39,.57),((2.50,2.05,.95),.57,.75)): c=le(c,np.array(col),ss(a,b,h)[...,None])
    return c
def Ball0(x,y,seed,t,warm=1,far=0.,on=(1.,0.)):
    px,py=x*(1+far),y*2*(1+far); qx=x*(1+far); qy=(y*2-.74)*(1+far); lo=np.hypot(qx,qy); k=np.clip(qx*on[0]+qy*on[1],-far,far); qx=qx-on[0]*k; qy=qy-on[1]*k
    roll=Bi(px*1.45+seed,py*1.45+seed*1.7-t*1.5); wh=np.hypot(qx,qy); r=np.hypot(qx,np.where(qy>0,qy*.88,qy)); e=.55+.10*roll; d=np.maximum(np.minimum(e-r,(1-np.maximum(abs(x),abs(y*2-1)))*.8),.52-wh)
    return Ramp(.27+np.clip(1-le(r/e,lo/(e+far),.55*min(1,far*3)),0,1)*le(.10,.50,warm)+(roll-.4)*.17),ss(0,.045,d)
def Tail0(x,y,seed,t,far):
    roll=Bi(x*1.25+seed,y*far*.85-t*2.6); wide=le(.84,.70,y); rest=(1-y)*far; th=np.where(rest<wide,np.sqrt(np.maximum(0,wide*wide-(wide-rest)**2)),wide); d=th*(.82+.26*roll)-abs(x); a=ss(0,.10+.22*y,d)*(1-ss(.25,1,y))*.96
    return Ramp((.29+d*.40+(roll-.4)*.20)*(1-.38*y))*a[...,None],a

def show(c): c=c/(1+np.maximum(0,c-1)*.3); return (np.clip(c,0,1)**(1/2.2)*255).astype('uint8')
def sheet(path,px=230,small=40,t0=0):
    rows=[]
    for bg in ((.075,.085,.07),(.42,.40,.36)):
        row=[]
        for i in range(6):
            y,x=np.mgrid[0:px,0:int(px*.8)]/px; X=(x/.8)*2-1; Y=1-y; Y=Y*1.0
            c,a=Ball(X,Y,3.3+0*i,t0+i*.13); im=np.array(bg)*(1-a[...,None])+c*a[...,None]; row.append(show(im))
        for i in range(2):
            y,x=np.mgrid[0:px,0:int(px*.8)]/px; c,a=Ball((x/.8)*2-1,1-y,7.1,t0+i*.13,1,.45,(.94,.34)); row.append(show(np.array(bg)*(1-a[...,None])+c*a[...,None]))
        big=np.concatenate(row,1); rows.append(big)
        # small, about as in the game, blown up by 3
        t=[]
        for far in (5.,9.):
            for i in range(2):
                h=90; w=int(h/2*far); yy,xx=np.mgrid[0:h,0:w]; c,a=Tail(yy/h*2-1,xx/w*np.ones_like(yy),5.2,t0+i*.17,far); im=np.array(bg)*(1-a[...,None])+c
                hh=int(h*1.12*.5/.5); by,bx=np.mgrid[0:120,0:120]; # ball over its start
                can=np.ones((120,w+70,3))*np.array(bg); can[15:105,60:60+w]=im; BX=(by-60)/52.; BY=((bx-60)/52.+.74)/2; c2,a2=Ball(BX,BY,3.3,t0+i*.17); ok=((abs(BX)<1)&(BY<1)&(BY>0))[...,None]; a2=a2[...,None]*ok; can[:,:120]=can[:,:120]*(1-a2)+c2*a2; t.append(show(can))
        tr=np.concatenate(t,1); tr=tr[:,:big.shape[1]]; tr=np.pad(tr,((0,0),(0,big.shape[1]-tr.shape[1]),(0,0))); rows.append(tr)
        sm=Image.fromarray(big).resize((big.shape[1]*small//px,small),Image.LANCZOS); sm=np.array(sm.resize((sm.width*3,sm.height*3),Image.BICUBIC)); sm=np.pad(sm,((0,0),(0,big.shape[1]-sm.shape[1]),(0,0))); rows.append(sm)
    Image.fromarray(np.concatenate(rows,0)).save(path,quality=92)
if __name__=='__main__': sheet('Logs/look/np.jpg')
