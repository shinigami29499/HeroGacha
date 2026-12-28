# near.py <page.html> <out.jpg> <0 left or 1 right> <height in metres> <shift> <from,to share of the width> <columns> <width of a whole picture> <frames,...> [x,z of a figure]: close pictures of a page of run.sh with a headless Edge, and the largest step of brightness in percent. Beam of Celestia: near.py page.html beam.jpg 0 4.2 0 .55,.88 6 1100 8,12,16,20,25,31 1.6,-.6
import sys, subprocess, os, tempfile, re
from PIL import Image
from concurrent.futures import ThreadPoolExecutor
page,out,which,high,shift,xs,cols,w,fr=sys.argv[1:10]; figure='' if len(sys.argv)<11 else 'bodies=[%s];' % ','.join('[%s,0,%s,0]' % tuple(f.split(',')) for f in sys.argv[10].split(';')); fr=[int(x) for x in fr.split(',')]; cols=int(cols); w=int(w); h=round(w*766/1438); x0,x1=[float(x) for x in xs.split(',')]
src=open(page,encoding='utf8').read(); key="play(); say('left: old, right: new');"; exe=r'C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe'
def edge(js,name,extra):
    t=f'{out}.{name}.html'; open(t,'w',encoding='utf8').write(src.replace(key,js)); r=subprocess.run([exe,'--headless=new','--hide-scrollbars','--force-device-scale-factor=1','--virtual-time-budget=9000',f'--user-data-dir={tempfile.mkdtemp()}',*extra,'file:///'+os.path.abspath(t).replace('\\','/')],capture_output=True,timeout=100); os.remove(t); return r.stdout.decode('utf8','ignore')
rows=-(-len(fr)//4); png=out+'.png'
def pics(): edge(f"{figure}high={high};shift={shift};sheet({[[f,int(which)] for f in fr]},4,{w});",'p',[f'--window-size={4*w},{rows*h+40}',f'--screenshot={png}'])
def step(): d=edge(f"say('STEP '+steps({which}).join(' at '));",'s',['--dump-dom']); m=re.findall(r'STEP [\d.]+ at \d+',d.split('id="say"')[-1]); print(m or d[-300:])
with ThreadPoolExecutor(2) as e: a=[e.submit(pics),e.submit(step)]; [x.result() for x in a]
im=Image.open(png).convert('RGB'); a,b=int(x0*w),int(x1*w); cw=b-a; res=Image.new('RGB',(cols*cw,-(-len(fr)//cols)*h))
for n in range(len(fr)): c,r=n%4,n//4; res.paste(im.crop((c*w+a,r*h,c*w+b,r*h+h)),((n%cols)*cw,(n//cols)*h))
res.save(out,quality=92); os.remove(png)
