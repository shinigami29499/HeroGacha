# ghost.py mor.bin out.bin: today's Mor without legs and with a tube on Spirit_0.._7, until the Model lead's body is there
import struct,sys,numpy as np
d=open(sys.argv[1],'rb').read();B,P,T=struct.unpack_from('<iii',d);o=12;bones=[]
def S():
    global o
    n=d[o];s=d[o+1:o+1+n].decode();o+=1+n;return s
for i in range(B):
    a=S();u=S();v=struct.unpack_from('<3f',d,o);o+=12;bones.append((a,u,v))
def A(t,n,w):
    global o
    r=np.frombuffer(d,t,n*w,o).reshape(n,w).copy();o+=r.nbytes;return r
pts=A('<f4',P,3);wi=A('<i4',P,4);ww=A('<f4',P,4);tris=A('<i4',T,3);tint=A('u1',T,3)
leg=[i for i,b in enumerate(bones) if any(k in b[0] for k in('Leg','Foot','Toe','Knee','_Hip')) and 'Hips' not in b[0]]
on=wi[np.arange(P),ww.argmax(1)];gone=np.isin(on,leg);keep=~gone[tris].all(1);tris=tris[keep];tint=tint[keep]
S7=[(0,.88,-.01),(0,.74,-.04),(0,.60,-.09),(0,.46,-.13),(0,.33,-.14),(0,.21,-.11),(0,.12,-.05),(0,.08,.04)];tip=(0,.11,.13);R=[.10,.105,.095,.08,.062,.045,.03,.018,.004]
base=len(bones)
for i,p in enumerate(S7):bones.append((f'Spirit_{i}',f'Spirit_{i-1}' if i else 'J_Bip_C_Hips',p))
N=10;C=S7+[tip];q=[];qi=[];qw=[];t2=[]
for i,(c,r) in enumerate(zip(C,R)):
    for k in range(N):
        a=2*np.pi*k/N;q.append((c[0]+r*np.cos(a),c[1],c[2]+r*np.sin(a)*.8));j=min(i,7);qi.append((base+j,base+max(0,j-1),0,0));qw.append((.5,.5,0,0) if 0<i<8 else (1,0,0,0))
for i in range(len(C)-1):
    for k in range(N):
        x,y=P+i*N+k,P+i*N+(k+1)%N;t2+=[(x,y,y+N),(x,y+N,x+N)]
pts=np.r_[pts,np.array(q,'<f4')];wi=np.r_[wi,np.array(qi,'<i4')];ww=np.r_[ww,np.array(qw,'<f4')];tris=np.r_[tris,np.array(t2,'<i4')];tint=np.r_[tint,np.tile(np.array([[205,215,250]],'u1'),(len(t2),1))]
E=lambda s:bytes([len(s)])+s.encode();out=struct.pack('<iii',len(bones),len(pts),len(tris))
for a,u,v in bones:out+=E(a)+E(u)+struct.pack('<3f',*v)
open(sys.argv[2],'wb').write(out+pts.astype('<f4').tobytes()+wi.astype('<i4').tobytes()+ww.astype('<f4').tobytes()+tris.astype('<i4').tobytes()+tint.tobytes());print(len(bones),len(pts),len(tris))
