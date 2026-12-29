"""flow.py <shape> "<refs>" <prompt file> [<shape> "<refs>" <prompt file> ...] : still pictures in Google Flow through Orca's browser.
Model: MODEL (default 2.1). Starts only when Flow itself shows 0 credits. Every command has a time limit; a refused input is tried again. Log: one line for each picture."""
import subprocess, json, re, sys, time, os
CLI=os.environ['ORCA_CLI_COMMAND']; PG=os.environ.get('PG','8a4c7c88-2dc0-4a75-887a-6f5dbb830cbe'); MODEL=os.environ.get('MODEL','2.1'); os.chdir(os.path.dirname(os.path.abspath(__file__)))
URL='https://flow.google.com/project/2f4ce340-0452-4911-a9e9-bd138ccdef12'
def cli(c,*a,js=True,limit=25):
    try: r=subprocess.run([CLI,'browser',c,'--page',PG,*a,*(['--json'] if js else [])],capture_output=True,timeout=limit,stdin=subprocess.DEVNULL).stdout.decode('utf8','replace')
    except subprocess.TimeoutExpired: return {'ok':False,'error':{'message':'time limit'}} if js else ''
    if not js: return r
    if 'focus_guard' in r and c!='tab': subprocess.run([CLI,'browser','tab','switch','--page',PG,'--json'],capture_output=True,timeout=20)          # brings the tab to the front of its own workspace, not of the screen
    try: return json.loads(r)
    except ValueError: return {'ok':False,'error':{'message':r[:200]}}
def snap(full=False): return cli('snapshot',*([] if full else ['--interactive']),js=False)
def find(s,t): m=next((l for l in s.split('\n') if t in l and 'ref=e' in l and 'disabled' not in l),None); return m and re.search(r'ref=(e\d+)',m)[1]
class Stuck(Exception): pass
def click(t,then=None,gone=None,n=14):
    """Clicks what carries the text t, until 'then' is on the page (or 'gone' has left it)."""
    err=''
    for _ in range(n):
        s=snap()
        if then and then in s or gone and _ and gone not in s: return s
        r=find(s,t)
        if r:
            o=cli('click','--element','@'+r); err=str(o.get('error'))[:160]
            if o.get('ok') and not then and not gone: return s
            time.sleep(.7); s=snap()
            if (then and then in s) or (gone and gone not in s): return s
        else: err='not on the page'; time.sleep(.8)
    raise Stuck(f'{t}: {err}')
def esc(): cli('keypress','--key','Escape'); time.sleep(.4)
def ready():
    cli('goto','--url',URL,limit=40)
    for _ in range(15):
        if 'What do you want to create?' in snap(): time.sleep(3); return          # the loading page fades out
        time.sleep(1)
    raise Stuck('page')
def settings(shape):
    for _ in range(5):
        click('Settings trigger',then='Select model family'); s=snap(True); fam=s[s.index('Select model family'):][:160]
        if f'Nano Banana {MODEL}"' in fam and f'Aspect ratio: {shape}"' in s: 
            ok='link "0 credits"' in s; esc(); return ok
        if f'Nano Banana {MODEL}"' not in fam: click('Select model family',then='menuitem'); click(f'Nano Banana {MODEL}"')
        else: click('Aspect ratio',then='menuitemradio'); click(f'menuitemradio "{shape} ')
        time.sleep(.8); esc()
    raise Stuck('settings')
def attach(r):
    s=click('Add ingredients',then='Search assets')
    if f'{r} Image' not in s:
        if cli('upload','--element','@'+find(s,'Upload media'),'--files','ref/'+r,limit=60).get('ok') is not True: raise Stuck('upload '+r)
        for _ in range(20):
            s=snap()
            if 'Search assets' not in s: s=click('Add ingredients',then='Search assets')
            if f'{r} Image' in s: break
            time.sleep(1)
        else: raise Stuck('upload not seen '+r)
    have=s.count('button "Ingredient"')
    for _ in range(10):          # only pictures of this name may be left in the list, or a wrong one could be taken
        cli('fill','--element','@'+(find(s,'Search assets') or find(s,'textbox')),'--value',r); time.sleep(1.2); s=snap(); o=[l for l in s.split('\n') if ' option "' in l]
        if o and all(f'option "{r} Image"' in l for l in o): break
    else: raise Stuck('list not narrowed to '+r)
    for _ in range(12):
        s=snap(); o=[l for l in s.split('\n') if f'option "{r} Image"' in l]
        if s.count('button "Ingredient"')>have: break
        if not o: time.sleep(.7); continue
        cli('click','--element','@'+re.search(r'ref=(e\d+)',o[0])[1]); time.sleep(1)
        s=snap()
        if s.count('button "Ingredient"')==have and 'Add to prompt' in s and _>=2: cli('click','--element','@'+find(s,'Add to prompt')); time.sleep(1); s=snap()
        if s.count('button "Ingredient"')>have: break
    else: raise Stuck('not attached '+r)
def draw(shape,refs,prompt):
    ready(); [attach(r) for r in refs]; s=snap(); n=len(re.findall(r'button "Ingredient"',s))
    if n!=len(refs): raise Stuck(f'{n} references instead of {len(refs)}')
    if not settings(shape): raise Stuck('cost is not 0')
    t=open(prompt,encoding='utf8').read().strip(); s=snap(); cli('fill','--element','@'+find(s,'What do you want to create?'),'--value',t); time.sleep(.6)
    if t[:60] not in snap(): raise Stuck('prompt')
    for _ in range(8):
        s=snap(); r=find(s,'"Start generation"')
        if not r: return
        cli('click','--element','@'+r); time.sleep(1.5)
    raise Stuck('start button')
SIZE='menuitem "'+os.environ.get('SIZE','2K')          # or 1K
TILES="JSON.stringify([...document.querySelectorAll('img[data-media-id]')].map(i=>[i.dataset.mediaId,(i.closest('[role=group]')||{ariaLabel:''}).ariaLabel]))"
def tiles():
    """[(id, title), ...] of the pictures now on the page, newest first."""
    r=cli('eval','--expression',TILES); t=json.dumps(r); m=re.search(r'\[\[.*\]\]',r.get('result',{}).get('result','') if isinstance(r.get('result'),dict) else str(r)); return json.loads(m[0]) if m else [('?',t[:300])]
def menu():
    """Opens the list of sizes. In a narrow panel Flow keeps the download inside "More options"."""
    for _ in range(15):
        s=snap()
        if SIZE in s: return s
        if 'Download media' in s: return click('Download media',then=SIZE)
        if 'More options' in s: click('More options',then='Download media')
        time.sleep(.5)
    raise Stuck('no download on the page')
def save(i,name):
    """Saves the original size of picture i as flow-full/<name>."""
    out='D:/AnimeArt/HeroGacha/flow-full/'+name; cli('goto','--url',URL+'/edit/'+i,limit=40); s=menu()
    for _ in range(8):
        r=str(cli('download','--selector','@'+find(s,SIZE),'--path',out,limit=100))
        if os.path.exists(out): break
        time.sleep(.6); s=menu()
    if not os.path.exists(out): raise Stuck('download '+str(r)[:200])
    return os.path.getsize(out)
if __name__=='__main__':
    a=sys.argv[1:]
    if a[0]=='list': ready(); time.sleep(2); [print(*t) for t in tiles()]; sys.exit()
    if a[0]=='save':
        for i,n in zip(a[1::2],a[2::2]):
            for turn in range(3):
                try: print(n,save(i,n),flush=True); break
                except Exception as e: print('again',n,repr(e)[:200],flush=True); esc()
        sys.exit()
    for shape,refs,p in zip(a[::3],a[1::3],a[2::3]):
        for turn in range(3):
            t0=time.time()
            try: draw(shape,refs.split(),p); print('STARTED',p,round(time.time()-t0),'s',time.strftime('%T'),flush=True); break
            except Exception as e: print('again' if turn<2 else 'GIVEN UP',p,repr(e)[:260],round(time.time()-t0),'s',flush=True); esc()
        time.sleep(3); s=snap(True)
        if 'usage limit' in s: print('LIMIT on the page',flush=True)
