"""Return to Light (3): she reaches her open hand to the one who has fallen; the light of the dawn falls behind her."""
import re; exec(re.split(r'\n# 0:',open('skill_celestia2.py').read())[0])
p=Image.open('out/skc3-s50-24-draft.png').convert('RGB'); a=np.asarray(p); g=np.median(a[:40].reshape(-1,3),0); m=cut(p,g,13); sky=np.asarray(dawn()).astype(float); y,x=np.mgrid[0:1024,0:1024]
for w,k in ((330,.45),(210,.5),(90,.6)): f=np.clip(1-np.abs(x-520-(y-200)*.10)/w,0,1)**.5*k; sky=sky*(1-f[...,None])+np.array([255,247,222])*f[...,None]
o=Image.composite(gold(p),Image.fromarray(sky.astype('uint8')),m).crop((0,0,900,900)).resize((1024,1024),1); s=Sheet(o); put_rose(s,428,190,1.0); s.done('sk-c3')
# skin of the profile in Third Light clear, not in shadow
q=Image.open('start/sk-c0.png'); v=np.asarray(q).astype(np.float32); h=cv2.cvtColor(v/255,cv2.COLOR_RGB2HSV); z=Image.new('L',(1024,1024)); ImageDraw.Draw(z).polygon([(590,120),(760,150),(800,300),(850,310),(830,380),(700,440),(590,370)],fill=255)
w=(np.asarray(z)>0)&(h[...,0]<30)&(h[...,1]>.12)&(h[...,1]<.36)&(h[...,2]>.52); w=cv2.GaussianBlur(w.astype(np.float32),(0,0),1)[...,None]; v=v*(1-w)+np.clip(v*np.array([1.27,1.36,1.40]),0,250)*w; Image.fromarray(v.astype('uint8')).save('start/sk-c0.png')
