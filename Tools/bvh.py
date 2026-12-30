import sys,re,numpy as np
def load(p):
    t=open(p).read().split()
    i=0;names=[];par=[];off=[];ch=[];stack=[];end=False
    while t[i]!='MOTION':
        w=t[i]
        if w in('ROOT','JOINT'):
            names.append(t[i+1]);par.append(stack[-1] if stack else -1);off.append(None);ch.append([]);cur=len(names)-1;i+=2;continue
        if w=='{': stack.append(None if end else cur);i+=1;continue
        if w=='}': stack.pop();end=False;i+=1;continue
        if w=='End': end=True;i+=2;continue
        if w=='OFFSET':
            if not end: off[cur]=np.array([float(x) for x in t[i+1:i+4]])
            i+=4;continue
        if w=='CHANNELS':
            n=int(t[i+1]);ch[cur]=t[i+2:i+2+n];i+=2+n;continue
        i+=1
    n=int(t[i+2]);dt=float(t[i+5]);d=np.array(t[i+6:],float).reshape(n,-1)
    P=np.zeros((n,len(names),3))
    for f in range(n):
        k=0;R=[None]*len(names)
        for j in range(len(names)):
            M=np.eye(3);pos=off[j].copy()
            for c in ch[j]:
                v=d[f,k];k+=1
                if c.endswith('position'): pos['XYZ'.index(c[0])]=v
                else:
                    a=np.radians(v);s,co=np.sin(a),np.cos(a)
                    m={'X':[[1,0,0],[0,co,-s],[0,s,co]],'Y':[[co,0,s],[0,1,0],[-s,0,co]],'Z':[[co,-s,0],[s,co,0],[0,0,1]]}[c[0]]
                    M=M@np.array(m)
            p=par[j]
            if p<0: R[j]=M;P[f,j]=pos
            else: R[j]=R[p]@M;P[f,j]=P[f,p]+R[p]@pos
    return names,par,P,dt
