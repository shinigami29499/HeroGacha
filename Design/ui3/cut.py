"""Heroes free of their cards, for the drawings: the anime cut-out model for the body, the difference from the flat ground for fire, halo and water."""
import cv2,numpy as np,onnxruntime as ort
A="D:/AnimeArt/HeroGacha/interface/"; s=ort.InferenceSession("D:/AnimeArt/seg/isnetis.onnx",providers=["CPUExecutionProvider"])
GROUND=dict(lin=(200,55,48),celestia=None,lielle=None)
prev=[]
for n in ("lin","celestia","lielle"):
    im=cv2.imread(A+f"mock/art/{n}.jpg"); h,w=im.shape[:2]; S=1024; k=S/max(h,w); r=cv2.resize(im,(round(w*k),round(h*k)),interpolation=cv2.INTER_AREA)
    p=np.zeros((S,S,3),np.float32); y,x=(S-r.shape[0])//2,(S-r.shape[1])//2; p[y:y+r.shape[0],x:x+r.shape[1]]=r/255.
    m=s.run(None,{s.get_inputs()[0].name:p.transpose(2,0,1)[None]})[0][0,0]; m=cv2.resize(m[y:y+r.shape[0],x:x+r.shape[1]],(w,h),interpolation=cv2.INTER_CUBIC).clip(0,1)
    f=im.astype(np.float32)
    # the ground: the most common colour where no body is
    q=(im[m<.02]//6).astype(int); key=q[:,0]*10000+q[:,1]*100+q[:,2]; v,c=np.unique(key,return_counts=True); b=v[c.argmax()]; G=np.array([b//10000,b//100%100,b%100])*6+3; print(n,"ground bgr",G)
    lab=cv2.cvtColor(im,cv2.COLOR_BGR2LAB).astype(np.float32); g=cv2.cvtColor(np.uint8([[G]]),cv2.COLOR_BGR2LAB).astype(np.float32)[0,0]
    if n=="lin": d=np.clip((f[...,1]-f[...,2]*.0-85)/70,0,1)*(f[...,2]>150)                      # fire: more green in it than the red ground
    elif n=="celestia": d=np.clip((lab[...,0]-g[0]-17)/18,0,1)                                    # halo, petals, light: brighter than the gold
    else: d=np.clip((np.abs(lab-g).max(-1)-10)/22,0,1)
    d=cv2.GaussianBlur(d.astype(np.float32),(0,0),.9)
    body=np.clip((m-.12)/.6,0,1); a=np.maximum(body,d)
    col=f.copy(); w0=(a<.98)[...,None]; un=(f-np.array(G)*(1-a[...,None]))/np.maximum(a[...,None],.15); col=np.where(w0,np.clip(un,0,255),f)
    if n=="lin": col=f.copy()                                                                    # fire keeps the warm red of its ground at the edge
    # the card ends in a straight line, the hero does not: near the sides fire, hair and cloth run out in torn tongues
    R=np.random.default_rng(4); T=sum(cv2.resize(R.random((max(2,h//q),max(2,w//(q*3)))).astype(np.float32),(w,h),interpolation=cv2.INTER_CUBIC)*z for q,z in ((46,.6),(20,.4)))
    X=np.tile(np.arange(w,dtype=np.float32),(h,1)); edge=np.minimum(X,w-1-X); reach=np.where(X<w/2,34,140) if n=="lin" else 26
    a=a*np.clip((edge-T.clip(0,1)*reach+4)/5,0,1) if n=="lin" else a*np.clip(edge/14,0,1); soft=np.clip((edge-T.clip(0,1)*26)/8,0,1); body=body*soft; a=np.maximum(a,body*(m>.9)) if n=="lin" else a
    big=(w*2,h*2); C=cv2.resize(col.astype(np.uint8),big,interpolation=cv2.INTER_LANCZOS4); C=cv2.addWeighted(C,1.35,cv2.GaussianBlur(C,(0,0),1.6),-.35,0)
    for name,al in (("",a),("-body",body)): cv2.imwrite(A+f"ui3/art/{n}{name}.png",np.dstack([C,(cv2.resize(al.astype(np.float32),big,interpolation=cv2.INTER_CUBIC).clip(0,1)*255).astype(np.uint8)]))
    prev.append(np.hstack([(col*a[...,None]+np.array((40,22,16))*(1-a[...,None])),(col*body[...,None]+np.array((40,22,16))*(1-body[...,None]))]))
cv2.imwrite(A+"ui3/art/_look.jpg",np.hstack(prev).astype(np.uint8))
