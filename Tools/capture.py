import numpy as np,sys
from bvh import load
B='D:/AnimeArt/HeroGacha/work/motifect-martial-arts/BVH/'
# move: clip, first frame, frame that hits, last frame, striking side of the capture
MOVES={ 'linhook':('muay_thai_elbow_cut',6,22,40,'?'),
 'backhook':('muay_thai_combination',82,96,110,'Right'),
 'leadjab':('muay_thai_combination',112,121,134,'Left'),
 'coverfist':('muay_thai_combination',62,73,86,'Right'),
 'evadeblow':('muay_thai_combination',76,87,98,'Left'),
 'linkick':('muay_thai_roundhouse',60,76,98,'Right'),
 'linlow':('muay_thai_body_kick',12,31,52,'Right'),
 'linside':('tkd_front_kick_high',6,19,38,'Left'),
}
cl=lambda v,a,b:float(np.clip(v,a,b))
def unit(v): return v/(np.linalg.norm(v)+1e-9)
def poses(nm,frames):
    n,par,P,dt=load(B+nm+'.bvh');i=lambda s:n.index(s)
    up=np.array([0,1.,0])
    a=P[0,i('LeftLeg')]-P[0,i('RightLeg')]
    # enemy: the way the feet stand apart (front foot minus back foot), else the hips' front
    front=unit(np.cross(a,up))
    fe=P[0,i('LeftFoot')]-P[0,i('RightFoot')];fe[1]=0
    e=unit(unit(fe)+front) if nm!='x' else front
    z=np.cross(e,up)           # viewer: her right when facing the enemy
    if z@(-a)<0: z=-z
    leg=np.linalg.norm(P[0,i('LeftShin')]-P[0,i('LeftLeg')])+np.linalg.norm(P[0,i('LeftFoot')]-P[0,i('LeftShin')])
    arm=np.linalg.norm(P[0,i('LeftForeArm')]-P[0,i('LeftArm')])+np.linalg.norm(P[0,i('LeftHand')]-P[0,i('LeftForeArm')])
    floor=min(P[0,i('LeftFoot'),1],P[0,i('RightFoot'),1])
    spot=(P[0,i('LeftFoot')]+P[0,i('RightFoot')])/2
    X=lambda v:np.array([v@e,v@up,v@z])
    rest={s:None for s in('Left','Right')}
    for s in rest:
        d=unit(P[0,i(s+'ToeBase')]-P[0,i(s+'Foot')]);rest[s]=np.degrees(np.arcsin(-d[1]))
    out=[]
    for f in frames:
        p=P[f];g=lambda s:p[i(s)]
        hips=(g('LeftLeg')+g('RightLeg'))/2
        rel=X(hips-spot);o={}
        o['hip']=(cl(rel[0]/leg,-.34,.36),cl((hips[1]-floor)/leg,.45,1.05))
        def yaw(l,r):
            v=np.cross(l-r,up);v=unit(v);q=X(v);return float(np.degrees(np.arctan2(q[2],q[0])))
        o['turn']=cl(yaw(g('LeftLeg'),g('RightLeg')),-20,115);o['twist']=cl(yaw(g('LeftArm'),g('RightArm')),-30,135)
        def lean(lo,hi):
            q=X(unit(hi-lo));return float(np.degrees(np.arctan2(q[0],q[1])))
        o['pelvis']=cl(lean(g('Hips'),g('Chest')),-35,25);o['chest']=cl(lean(g('Chest'),g('Neck2')),-45,30)
        for who,s in(('lead','Left'),('rear','Right')):
            sh,el,ha=g(s+'Arm'),g(s+'ForeArm'),g(s+'Hand')
            o[who]=X(ha-sh)/arm
            o[who+'Elbow']=unit(X(el-(sh+ha)/2))
            hp,kn,an,toe=g(s+'Leg'),g(s+'Shin'),g(s+'Foot'),g(s+'ToeBase')
            h=(an[1]-floor)/leg;free=cl((h-.14)/.16,0,1)
            plant=X(an-hips)/leg;plant=np.array([o['hip'][0]+cl(plant[0],-.55,.55),0,cl(plant[2],-.2,.2)])
            air=X(an-hp)/leg
            o[who+'Foot']=plant*(1-free)+air*free
            o[who+'Free']=free
            o[who+'Knee']=unit(X(kn-(hp+an)/2))
            d=unit(toe-an);o[who+'Heel']=cl(np.degrees(np.arcsin(-d[1]))-rest[s],-15,62)
        out.append(o)
    return out
def fmt(o):
    f=lambda x:('%.2f'%x).replace('0.','.') if abs(x)<1 else '%.2f'%x
    n=lambda x:f(x)+'f' if '.' in f(x) else f(x)
    V=lambda v:'V(%s, %s, %s)'%tuple(n(c) for c in v)
    s=['hip = H(%s, %s)'%(n(o['hip'][0]),n(o['hip'][1]))]
    for k in('turn','twist','pelvis','chest'): s.append('%s = %d'%(k,round(o[k])))
    for w in('lead','rear'):
        for k in('','Elbow','Foot','Knee'): s.append('%s = %s'%(w+k,V(o[w+k])))
        for k in('Free','Heel'):
            if abs(o[w+k])>.005: s.append('%s = %s'%(w+k,n(o[w+k]) if k=='Free' else int(round(o[w+k]))))
    return 'new() { '+', '.join(s)+' }'
if __name__=='__main__':
    L=['using UnityEngine;','',
    '/// <summary>Lin\'s blows from captured Muay Thai and taekwondo (the pack in ASSETS.md; owner, 31 December 2026). Poses sampled from the clips into the format of Poses.cs;',
    '/// the raw files are not in Git. Made by Tools/capture.py; do not edit by hand.</summary>','public static partial class Poses','{',
    '    static Vector3 V(float x, float y, float z) => new(x, y, z);','']
    for m,(clip,a,h,b,side) in MOVES.items():
        wind=list(np.linspace(a,h,9).round().astype(int));after=list(np.linspace(h,b,7).round().astype(int))[1:]
        L.append('    // %s: %s, frames %d to %d, hit %d.'%(m,clip,a,b,h))
        L.append('    static readonly Pose[] %sRun = {'%m)
        for o in poses(clip,wind+after): L.append('        '+fmt(o)+',')
        L.append('    };');L.append('')
    L.append('    static readonly Pose Thai = %s;'%fmt(poses('muay_thai_guard_stance',[0])[0]))
    L.append('}')
    open(sys.argv[1],'w').write('\n'.join(L)+'\n')
