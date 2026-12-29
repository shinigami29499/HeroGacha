import json,os,subprocess,sys
T=[tuple(t) for t in json.load(open('tiles.json'))]; ids=[t[0] for t in T]; old=lambda n:os.path.exists('../flow-full/'+n)
A=dict(faces=[],big=[])
F=['lin_surprised','celeste_soft','lielle_surprised','lielle_soft','lielle_sad','lin_sad','lielle_angry']; f=[t for t in T if t[1].startswith(('Redraw woman','Woman redrawn','Redrawing woman'))]
assert len(f)==14,len(f)
for i,t in enumerate(f): A['faces']+=[t[0],f'talk-{F[i//2]}-{"ab"[i%2]}.png']
G=['more','angel','wolf','eva2','eva1','celestia','lielle','lin']; g=[t for t in T if 'kill' in t[1]]; print(len(g)); assert len(g)==16
for i,t in enumerate(g): A['big']+=[t[0],f'ic-{G[i//2]}-{"ab"[i%2]}.png']
A['big']+=['65ef3272-cef9-474a-a95c-ce2ca5399244','ev2-card2-b.png','f705b192-5291-4ebe-a3e1-ceff8334f17d','ev2-angel-a.png','bec04462-4ccc-4eb8-8547-c421ff1f5094','ev2-angel-b.png','b9094795-22e4-4f21-81de-eefa72f3689b','ev2-wolf-a.png','14bec576-e612-4bb6-bdab-527297f591b6','ev2-wolf-b.png']
for k,size in (('faces','1K'),('big','2K')):
    a=[v for i,n in zip(A[k][::2],A[k][1::2]) if not old(n) for v in (i,n)]
    if a: subprocess.run([sys.executable,'flow.py','save',*a],env={**os.environ,'SIZE':size})
print('ALL SAVED')
