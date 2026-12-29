import re,json
import os
S=os.path.dirname(os.path.abspath(__file__)).replace('\\','/')+'/'; W=S+'../../Assets/Game/'
j=open(W+'Joints.cs',encoding='utf8').read()
c={k:float(re.search(k+r' = (\.\d+)f',j).group(1)) for k in('Legs','Feet','Hips')}
z={'Hips':c['Hips']}
for n in 'Spine Chest UpperChest Neck Head'.split(): z[n]=float(re.search(r'Bones\.'+n+r'\), ([\d.]+)f\)',j).group(1))
for n in 'Shoulder UpperArm LowerArm Hand'.split(): z[n]=float(re.search(r'Bones\.Right'+n+r'\), ([\d.]+)f\)',j).group(1))
z['UpperLeg']=z['LowerLeg']=c['Legs']; z['Foot']=z['Toes']=c['Feet']
up=dict(Spine='Hips',Chest='Spine',UpperChest='Chest',Neck='UpperChest',Head='Neck',Shoulder='UpperChest',UpperArm='Shoulder',LowerArm='UpperArm',Hand='LowerArm',UpperLeg='Hips',LowerLeg='UpperLeg',Foot='LowerLeg')
b='P(HumanBodyBones.Hips,%gf);'%z['Hips']
for n,u in up.items():
    v='%.6ff/%.6ff'%(z[n],z[u])
    b+=f'P(HumanBodyBones.{n},{v});' if n in('Spine','Chest','UpperChest','Neck','Head') else f'P(HumanBodyBones.Left{n},{v});P(HumanBodyBones.Right{n},{v});'
g=open(S+'Game.cs',encoding='utf8').read()
g=re.sub(r'^public class Joints:.*$',lambda m:'public class Joints:MonoBehaviour{public const float Legs=%gf,Feet=%gf,Hips=%gf;Animator a;public void Wake(){a=GetComponent<Animator>();}void P(HumanBodyBones b,float s){a.GetBoneTransform(b).localScale=Vector3.one*s;}public void Build(bool small){if(!small)return;%s}public void Fit(){}public void Settle(Animator body){Transform foot=body.GetBoneTransform(HumanBodyBones.LeftFoot),hips=body.GetBoneTransform(HumanBodyBones.Hips);float ankle=(foot.position.y-transform.position.y)*Feet;Build(true);hips.position-=Vector3.up*(foot.position.y-transform.position.y-ankle);}}'%(c['Legs'],c['Feet'],c['Hips'],b),g,flags=re.M)
open(S+'Game.cs','w',encoding='utf8').write(g)
