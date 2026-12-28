"""Second round of drawings (owner, 28 December 2026: CZN as the base, no limit). Screens are HTML at 2340 x 1080, the owner's phone; the world behind them is painted by world.js."""
import subprocess, pathlib, sys, tempfile
from PIL import Image
sys.path.insert(0,'E:/Project/HeroGacha/.claude/worktrees/interface-lead-3-dd015b/Design/ui')
import kit as old
D=pathlib.Path('D:/AnimeArt/HeroGacha/interface/ui3'); OUT=D/'pictures'; W,H=2340,1080
U=lambda p: pathlib.Path(p).as_uri()
FONT=''.join(f'@font-face{{font-family:V;font-weight:{w};font-style:{s};src:url("{U(D/f"fonts/be-vietnam-pro-latin-{w}-{s}.woff2")}")}}' for w,s in [(200,'normal'),(300,'normal'),(400,'normal'),(500,'normal'),(600,'normal'),(700,'normal'),(800,'normal'),(900,'normal'),(800,'italic'),(900,'italic')])
def sign(name,size,css=''):
    if name in old.SVG: return f'<svg viewBox="0 0 48 48" width="{size}" height="{size}" fill="currentColor" style="display:block;{css}">{old.SVG[name]}</svg>'
    return f'<i style="display:block;width:{size}px;height:{size}px;background:currentColor;-webkit-mask:url(&quot;{U(old.sheet_sign(name,"#ffffff"))}&quot;) center/contain no-repeat;{css}"></i>'
def world(id,time,w=W,h=H,args='',css=''): return f'<canvas id="{id}" width="{w}" height="{h}" style="position:absolute;left:0;top:0;{css}"></canvas><script>paint("{id}","{time}"{","+args if args else ""})</script>'
def hero(who,x,y,h,css='',body=False): return f'<img src="{U(D/f"art/{who}{"-body" if body else ""}.png")}" style="position:absolute;left:{x}px;top:{y}px;height:{h}px;{css}">'
def render(name,css,body,w=W,h=H):
    OUT.mkdir(exist_ok=True); p=D/f'_{name}.html'; p.write_text(f'<!doctype html><meta charset=utf-8><style>{FONT}*{{box-sizing:border-box;margin:0}}body{{width:{w}px;height:{h}px;overflow:hidden;position:relative;font-family:V;font-variant-numeric:tabular-nums}}.a{{position:absolute}}{css}</style><script src="{U(D/"world.js")}"></script><body>{body}',encoding='utf-8')
    out=OUT/f'{name}.png'; subprocess.run([old.CHROME,'--headless','--disable-gpu','--allow-file-access-from-files','--hide-scrollbars','--force-device-scale-factor=1',f'--window-size={w},{h}','--virtual-time-budget=9000',f'--user-data-dir={old.WORK/("chrome3-"+pathlib.Path(sys.argv[0]).stem)}',f'--screenshot={out}',U(p)],stderr=subprocess.DEVNULL,timeout=110,check=True); print(out)
