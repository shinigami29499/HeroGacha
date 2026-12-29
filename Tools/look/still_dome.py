# the closed Fire Dome on one core: still_dome.py <out> ; formulas of Firedome.shader
import sys,math; import os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); import numpy as np; from still_paint import H,ss,le,fr,show; from PIL import Image
CUT=-.375
def Weave(px,py,rnd,own):
    i,j=np.floor(px),np.floor(py); u,v=px-i,py-j; u=u*u*(3-2*u); v=v*v*(3-2*v); a=i-rnd*np.floor(i/rnd); b=i+1-rnd*np.floor((i+1)/rnd); y=j+own
    return (H(a,y)*(1-u)+H(b,y)*u)*(1-v)+(H(a,y+1)*(1-u)+H(b,y+1)*u)*v
AX=np.array([-.470,.635,.613]); SI=np.array([.883,.338,.327]); DE=np.array([0,.695,-.719])
def shade(p,ox,oy,away,up,worn_,apart,force_,run,own,over):
    out=np.hypot(ox,oy); mid=np.hypot(ox,oy-.10)*1.25; b=apart; worn=worn_*(1-force_); ac=p@AX; al=np.arctan2(p@DE,p@SI)/6.28318+.5
    bend=Weave(al*4+run*.5,ac*2.2+9,4,own)-.5; curl=Weave(al*9+run*1.1,ac*4.2+70,9,own+20)-.5; y=ac*3.1+bend*1.9+curl*.75
    band=1-abs(fr(y)-.5)*2; body=Weave(al*5+run,y*1.6+20,5,own+40); lump=Weave(al*20+run*2.4,ac*4.6+bend*2+50,20,own+90)*2-1; rolls=np.clip(np.sqrt(lump*lump+.02)*1.3,0,1); h=ss(0,1,band)*.60+body*.20+rolls*.22
    op=ss(.45,.98,mid); need=le(le(.63,.42,op),.47,away)+.05*worn+b*le(1.1,.60,force_)
    if worn_>.05: need=need+ss(.70-.28*worn,.80-.28*worn,Weave(al*6+run*.4,ac*3.4+30,6,own+7))*.5*ss(.05,.3,worn)*(1-.7*ss(.85,.97,out))
    ring=ss(.91,.945,out+(rolls-.5)*.07)*(1-away)*(1-ss(0,.35,b)); need=need-ring*.6
    climb=(p[...,1]-CUT)/(1-CUT)-up*1.35+.22+(h-.5)*.5; need=need+np.clip(climb*4,0,1)*2; e=.02; full=ss(need-e,need+e,h)
    heat=le((h-need)*2.5+.05,.16+.62*h*h,ring)-.26*worn+.30*b*force_; e=.035; c=np.array([.30,.030,.006])*np.ones(p.shape)
    for col,m in (((.95,.12,.006),.12),((1.42,.42,.012),.34),((1.8,.88,.045),.60),((2.2,1.5,.32),.96)): c=le(c,np.array(col),ss(m-e,m+e,heat)[...,None])
    a=full*le(le(.66,.92,op),.80,away); c=c*le(1,.60,away); veil=le(.62*ss(.62,1,out),.58,away)*(1-.45*worn)*np.clip(1-3*b,0,1)*np.clip(1-climb*4,0,1)
    c=le(np.array([.075,.020,.010]),c,np.clip(full+.0001,0,1)[...,None]); a=np.maximum(a,veil); thin=(1-a)*le(le(.07,.20,op),.16,away)*np.clip(1-3*b,0,1)*np.clip(1-climb*4,0,1)*(1-.5*worn)
    k=le(1,.16,over*ss(.97,.90,out)*(b<.001)); a=a*k; there=ss(0,.06,up)*(1-ss(.75,1,b)); a=a*there; thin=thin*there
    return c*a[...,None]+np.array([1.0,.20,.02])*thin[...,None],a+thin*.25
S,C=math.sin(math.radians(44)),math.cos(math.radians(44)); R=np.array([1,0,0]); U=np.array([0,C,S]); B=np.array([0,S,-C])
def pic(px,domes,up,worn,apart,force,run,bg):
    w,h=int(3.0*px),int(2.7*px); yy,xx=np.mgrid[0:h,0:w]+.5; X=(xx/px-1.5); Y=(1.45-yy/px); img=np.ones((h,w,3))*np.array(bg); r=.96; info=[]
    for (dx,dz) in domes: m=np.array([dx,.36,dz]); info.append(((m@R),(m@U)-.0))
    def layer(away):
        for n,(cx,cy) in enumerate(info):
            ox,oy=(X-cx)/r,(Y-cy)/r; q=ox*ox+oy*oy; z=np.sqrt(np.maximum(0,1-q))*(-1 if away else 1); p=ox[...,None]*R+oy[...,None]*U+z[...,None]*B
            ok=(q<1)&(p[...,1]>CUT); ov=0*X
            for k,(ax,ay) in enumerate(info):
                if k!=n: ov=np.maximum(ov,ss(1,.90,np.hypot((X-ax)/r,(Y-ay)/r)))
            c,a=shade(p,ox,oy,1 if away else 0,up,worn,apart,force,run+n*1.7,5+n*9,ov); a=a*ok; img[:]=img*(1-a[...,None])+c*ok[...,None]
    def man(x,z_,col):
        for (cy,rr,s) in ((.95,.19,1),(.62,.15,1),(.45,.14,1),(.25,.07,1),(.12,.07,1)):
            m=np.array([x,cy,z_]); d=np.hypot(X-m@R,Y-m@U)/rr; sh=.55+.45*((X-m@R)*.3+(Y-m@U)*.7>-.02); ok=d<1; img[ok]=(np.array(col)*sh[...,None])[ok]
    layer(True)
    for n,(dx,dz) in enumerate(domes): man(dx,dz,(.75,.42,.30))
    man(domes[0][0]+.45,domes[0][1]-.3,(.22,.24,.36)); layer(False); return show(img)
if __name__=='__main__':
    t=[]; one=[(0,0)]; two=[(-.45,.30),(.50,-.22)]
    for bg in ((.085,.095,.08),(.40,.38,.34)):
        t+=[pic(150,one,.45,0,0,0,3.2,bg),pic(150,one,1,0,0,0,3.6,bg),pic(150,one,1,.1,0,0,4.4,bg),pic(150,one,1,.75,0,0,4.9,bg),pic(150,two,1,0,0,0,4.0,bg),pic(150,one,1,1,.3,1,5.1,bg)]
    h,w=t[0].shape[:2]; o=np.concatenate([np.concatenate(t[i:i+6],1) for i in (0,6)],0); Image.fromarray(o).save(sys.argv[1],quality=92)
