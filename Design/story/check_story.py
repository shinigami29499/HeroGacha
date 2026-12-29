import re,subprocess,sys
def chapters(t):
    out=[];part=''
    for l in t.split('\n'):
        l=l.strip()
        if not l or l.startswith('//'):continue
        if l.startswith('## '):out.append(dict(part=part,t=l[3:],x=[],p=False,h='',l=''))
        elif l.startswith('# '):part=l[2:]
        elif l.startswith('= '):out[-1]['h']=l[2:]
        elif l.startswith('> '):out[-1]['l']=l[2:]
        elif l.startswith('~'):out[-1]['p']=True
        else:out[-1]['x'].append(l)
    return out
def rows(c,w=84): # rough rows at the smallest letters, with the air between paragraphs
    import textwrap
    return round(sum(len(textwrap.wrap(x,w)) for x in [c['l']]+c['x'])+len(c['x'])*.67,1)
new=open('Assets/Game/Resources/chapters.txt',encoding='utf8').read()
old=subprocess.run(['git','show','origin/main:Assets/Game/Resources/chapters.txt'],capture_output=True).stdout.decode('utf8')
print('old longest',max((rows(c),sum(map(len,c['x'])),c['t']) for c in chapters(old)))
for i,c in enumerate(chapters(new)):print(i+1,c['part'],'|',c['t'],len(c['t']),c['h'],'line',len(c['l']),'text',sum(map(len,c['x'])),'rows',rows(c),'pending' if c['p'] else '')
s=open('Assets/Game/Resources/scenes.txt',encoding='utf8').read();n=0;bad=0
for l in s.split('\n'):
    l=l.strip()
    if not l or l.startswith('//') or l.startswith('['):continue
    if l.startswith('## '):n+=1;continue
    b=l[2:] if l[0] in '!>' else l.split(': ',1)[1]
    if l[0] not in '!>' and not re.match(r'^(Lin|Celestia|Lielle)( \((glad|soft|worried|sad|angry|surprised|sly)\))?: ',l):print('stranger',l);bad+=1
    if len(b)>72:print('LONG',n,len(b),b);bad+=1
print('scenes',n,'fights',sum(not c['p'] for c in chapters(new)),'bad',bad)
