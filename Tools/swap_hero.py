"""One hero takes another's place in the code: python swap_hero.py <worktree> Nashira Solenne [dry]
Renames in game code, editor code, simulator, look and the picture tools; moves the painted skill squares; takes away the old body, card and builder (all of it stays in Git).
Never touches the text files in Assets/Game/Resources (*.txt): those are the writers'. Run it only when the new body is in Assets/<New> and works."""
import re,subprocess,sys
from pathlib import Path
R=Path(sys.argv[1]); A,B=sys.argv[2:4]; dry='dry' in sys.argv; a,b=A.lower(),B.lower()
git=lambda *w: subprocess.run(['git','-C',str(R),*w],check=True,capture_output=True,text=True,encoding='utf-8').stdout
files=git('ls-files').splitlines()
for need in (f'Assets/{B}/Hero.fbx',f'Assets/Art/{b}/card.png',f'Assets/UI/Resources/Cards/{b}/fight.png'):
    if not (R/need).exists(): print('MISSING',need); dry or sys.exit(1)
gone=[f for f in files if f.startswith((f'Assets/{A}/',f'Assets/{A}.meta',f'Assets/UI/Resources/Cards/{a}/',f'Assets/UI/Resources/Cards/{a}.meta')) or f in (f'Tools/make_{a}.py',f'Tools/{a}_parts.py',f'Tools/drafts/{a}.py') or f in (f'Assets/Art/{a}/card.png',f'Assets/Art/{a}/card.png.meta',f'Assets/Art/{a}.meta')]
moves=[(f,f'Assets/Art/{b}/'+f.split('/')[-1]) for f in files if f.startswith(f'Assets/Art/{a}/') and f not in gone]
moves+=[(f,f.replace(A,B)) for f in files if re.search(rf'^(Assets/Game|Tools/sim)/{A}[^/]*$',f)]
code=[f for f in files if f not in gone and (f.startswith(('Assets/Game/','Assets/Editor/','Assets/UI/')) and f.endswith(('.cs','.shader')) or f.startswith(('Tools/sim/','Tools/look/')) or f in ('Tools/cards.py','Tools/face_cut.py','Tools/synth.py','Tools/hero_dress.py','Tools/show_form.py'))]
print(len(gone),'files out,',len(moves),'moved')
n=0; texts={}
for f in code:
    p=R/f
    try: s=p.read_bytes().decode('utf-8')
    except UnicodeDecodeError: continue
    if A not in s and a not in s: continue
    if f=='Tools/cards.py':          # the old hero's own entry goes, the new one's squares lie in its own folder now
        s2=re.sub(rf'(?ms)^    "{a}": dict\(.*?\)\),?\r?\n(?=    ["#]|\}})','',s,count=1); assert s2!=s,'cards.py: entry of '+a; s2=s2.replace(f'../{a}/','')
    else: s2=s
    if f=='Assets/Game/HudBook.cs':          # where the face is on the card: the new hero's own numbers
        head=re.search(rf'"{b}": dict\(faces=\[head\(([^)]*)\)',(R/'Tools/cards.py').read_text(encoding='utf-8')).group(1); s2,m=re.subn(rf'\{{ "{a}", new\([^)]*\) \}}',f'{{ "{a}", new({head}) }}',s2); assert m==1; print('face',head)
    k=s2.count(A)+s2.count(a); s2=s2.replace(A,B).replace(a,b); n+=k; texts[p]=s2
    if dry: print(f'{k:4} {f}')
print(n,'words in',len(texts),'files')
if dry: sys.exit()
for p,s in texts.items(): p.write_bytes(s.encode('utf-8'))
for f,g in moves: (R/g).parent.mkdir(parents=True,exist_ok=True); git('mv','-f',f,g)
git('rm','-q','-f',*gone)
print('left:'); print(subprocess.run(['git','-C',str(R),'grep','-n','-i','-I',a,'--','Assets','Tools'],capture_output=True,text=True,encoding='utf-8').stdout[:3000])
