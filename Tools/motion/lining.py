import struct,sys,numpy as np
b=open(sys.argv[1],'rb').read();B,P,T=struct.unpack_from('<iii',b);p=12;names=[];rest=[]
for i in range(B):
    n=b[p];nm=b[p+1:p+1+n].decode();p+=1+n;n=b[p];p+=1+n;rest.append(struct.unpack_from('<3f',b,p));p+=12;names.append(nm)
pts=np.frombuffer(b,'<f4',P*3,p).reshape(P,3);p+=P*12;wi=np.frombuffer(b,'<i4',P*4,p).reshape(P,4);p+=P*16;ww=np.frombuffer(b,'<f4',P*4,p).reshape(P,4);p+=P*16;tr=np.frombuffer(b,'<i4',T*3,p).reshape(T,3);p+=T*12;tint=np.frombuffer(b,'u1',T*3,p).reshape(T,3).astype(int)
pre=sys.argv[2];sk=np.array([n.startswith(pre) for n in names]);own=(sk[wi]*ww).sum(1)>.5
t=own[tr].all(1);tri=tr[t];c=tint[t];navy=(c[:,2]>c[:,0]+25)&(c.sum(1)<330);print(pre,'tris',t.sum(),'navy',navy.sum())
if navy.sum()==0: sys.exit()
nv=np.unique(tri[navy]);wv=np.unique(tri[~navy]);d=np.array([np.linalg.norm(pts[wv]-pts[v],axis=1) for v in nv]);i=d.argmin(1);d=d.min(1);print('distance lining to robe cm',np.percentile(d*100,[0,10,50,90,100]).round(2))
def W(v):
    a=np.zeros((len(v),B))
    for k in range(4): np.add.at(a,(np.arange(len(v)),wi[v,k]),ww[v,k])
    return a
dw=np.abs(W(nv)-W(wv[i])).sum(1)/2;print('difference of weights',np.percentile(dw,[0,50,90,100]).round(3));print('heights',pts[nv][:,1].min(),pts[nv][:,1].max(),'rows used',np.round([ (ww[nv]*np.array([n.endswith('_%d'%r) for n in names])[wi[nv]]).sum()/len(nv) for r in range(5)],2),'robe',np.round([ (ww[wv]*np.array([n.endswith('_%d'%r) for n in names])[wi[wv]]).sum()/len(wv) for r in range(5)],2))
