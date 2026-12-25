import cv2,glob,numpy as np,sys
f=sorted(glob.glob("E:/Project/HeroGacha/Logs/demo/*.png")); a=int(sys.argv[1]); st=int(sys.argv[2]); f=f[a::st][:12]
p=[cv2.imread(x) for x in f]; p=[x for x in p if x is not None]; print(len(p), p[0].shape)
p=[cv2.resize(x,(700,int(700*x.shape[0]/x.shape[1])),interpolation=cv2.INTER_AREA) for x in p]
while len(p)%3: p.append(p[-1]*0)
cv2.imwrite("E:/Project/HeroGacha/Logs/look.png",np.vstack([np.hstack(p[i:i+3]) for i in range(0,len(p),3)]))
