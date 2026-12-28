using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// sleeve [loud] [button,...]: Celestia's two wide sleeves with the real rules of HealerCloth.cs (as RealCloth, like Cape.cs), on the bones of make_celeste.py (function sleeve). Measured on the hem, seen from her hand:
// hangs: how far the deep side of the sleeve is turned away from hanging straight down, degrees (only while the forearm is not upright); shakes: how far a point of the hem jumps back in the very next picture, added up over a fifth of a second;
// swings: how far it is from where it would hang stiffly; calm after: seconds it still moves once the arm is still. Good: hangs within 25 degrees, and shakes no more than her hand does and 3 cm (thrown or down: 10 cm).
public partial class RealCloth{
 static Vector3 Cuff(float s,float v,float a){float x=.3f+.275f*v,r=Mix(v,.050f,.054f,.060f,.066f,.070f),deep=Mix(v,.052f,.078f,.112f,.146f,.172f),up=Mathf.Cos(a),d=Mathf.Max(0,-up);return new Vector3(-s*(x+.020f*v*d),1.331f+up*(up>0?r*.86f:deep),-(.022f+Mathf.Sin(a)*r*(1-.18f*v*d)));}
 public void Cuffs(Animator b){body=b;b.Rest();var all=new List<Transform>();var root=b.transform;
  foreach(var k in new[]{"L","R"})for(int c=0;c<3;c++){var up=b.GetBoneTransform(k=="L"?HumanBodyBones.LeftLowerArm:HumanBodyBones.RightLowerArm);for(int r=0;r<2;r++){var t=new Transform{gameObject=b.gameObject,up=up,name=$"Cloth_Sleeve{k}_{c}_{r}"};t.position=root.position+root.rotation*(Cuff(k=="L"?1:-1,r==0?.25f:1,2*Mathf.PI*c/3)*root.localScale.x);up=t;all.Add(t);}}
  b.GetComponent<Joints>().Build(true);Sew(b,all.GroupBy(t=>t.name.Split('_')[1]).ToArray());before=root.localToWorldMatrix;fwd=root.forward;}
 public Vector3 Hem(int s,int c)=>hers[s].now[c,1];public Vector3 Stiff(int s,int c)=>hers[s].aim[c,1];public Vector3 Top(int s,int c)=>hers[s].now[c,0];public Transform Arm_(int s)=>lowerArm[hers[s].left?0:1];public Transform Hand_(int s)=>hand[hers[s].left?0:1];public Transform Bone_(int s,int c)=>hers[s].bone[c,1];
}
public static partial class Sim{
 static System.Collections.IEnumerator Tossed_(Fighter.Reaction what,float way,bool stun){var h=Hero.Team[0];h.Fresh();h.React(what,h.transform.forward*way,stun);for(int i=0;i<220&&(i<20||h.Lying||h.Stunned);i++)yield return null;for(int i=0;i<20;i++)yield return null;}
 static void Sleeve_(string[] a){Component.Dressed=true;Celeste.OwnBody=true;bool loud=a.Contains("loud");var only=a.Length>1&&a[^1]!="loud"?a[^1].Split(','):new[]{"Idle","Walk","Holy shot","Staff push","Third Light","Heal an ally","Sanctuary","Light hit","Push","Stun","Return to Light","Unbroken Vow","Victory","(slammed)","(thrown)","(down; dizzy)"};int bad=0;float hangs=0,all=0;
  var extra=new Dictionary<string,Func<System.Collections.IEnumerator>>{["(down; dizzy)"]=Playground.Down,["(slammed)"]=Playground.GetUp,["(thrown)"]=()=>Tossed_(Fighter.Reaction.Throw,-1.7f,false)};
  foreach(var name in only)foreach(var way in new[]{"right","left"}){Playground.Enter(Job.Healer);Start(7,false);Ready();var h=Hero.Team[0];
   void Eye(){Camera.main.transform.position=h.transform.position+Vector3.up*.38f+Quaternion.Euler(44,0,0)*Vector3.back*12;Camera.main.transform.rotation=Quaternion.Euler(44,0,0);}
   for(int i=0;i<60;i++){Eye();World.Frame(1/60f);}Fighter dummy=null;foreach(var f in Fighter.All)if(f is Foe{Alive:true})dummy=f;h.Await(dummy.transform.position+new Vector3(way=="right"?-2.6f:2.6f,0,0));for(int i=0;i<75;i++){Eye();World.Frame(1/60f);}
   var b=h.GetComponent<Animator>();var cloth=new RealCloth{gameObject=h.gameObject};cloth.Cuffs(b);
   Transform B(HumanBodyBones k)=>b.GetBoneTransform(k);var act=Playground.Actions(Job.Healer).Find(x=>x.name==name);bool own=extra.TryGetValue(name,out var push);if(!own&&(act==null||!act.can())){Console.WriteLine($"{name}: no such button");continue;}
   float self=0,turned=0,most=0,shake=0,swing=0,late=0;int n=0,shaky=0;var was=new Vector3[2,4,13];var idle=new float[2];var arm=new (Vector3,Quaternion)[2];
   for(int i=0;i<420;i++){if(i==60){if(own)typeof(Playground).GetMethod("Want",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,new object[]{name,push});else act.run();}
    float Jerk(int s,int c){float j=0;for(int k=0;k<11;k++){Vector3 a1=was[s,c,k]-was[s,c,k+1],a2=was[s,c,k+1]-was[s,c,k+2];if(Vector3.Dot(a1,a2)<0)j+=Mathf.Min(a1.magnitude,a2.magnitude);}return j;}
    Eye();World.Frame(1/60f);Texts.Step(1/60f);cloth.Step();
    for(int s=0;s<2;s++){var low=cloth.Arm_(s);var hand=cloth.Hand_(s).position;var along=(hand-low.position).normalized;float worst=0,fast=0;
     for(int c=0;c<4;c++){var x=c==3?hand-B(HumanBodyBones.UpperChest).position:cloth.Hem(s,c)-hand;for(int k=12;k>0;k--)was[s,c,k]=was[s,c,k-1];was[s,c,0]=x;if(c<3)fast=Mathf.Max(fast,(was[s,c,0]-was[s,c,1]).magnitude*60);
      if(i<30)continue;if(c==3){self=Mathf.Max(self,Jerk(s,3));continue;}swing=Mathf.Max(swing,(cloth.Hem(s,c)-cloth.Stiff(s,c)).magnitude);worst=Mathf.Max(worst,Jerk(s,c));}
     if(i<30){arm[s]=(low.position,low.rotation);continue;}
     n++;shake=Mathf.Max(shake,worst);if(worst>.01f){shaky++;if(loud)Console.WriteLine($"  shaky {i} {(s==0?"left":"right")}: {worst*100:0.0}, forearm {along}, hem {string.Join(" ",Enumerable.Range(0,6).Select(k=>was[s,1,k].ToString()))}");}
     var deep=Vector3.ProjectOnPlane((cloth.Hem(s,1)+cloth.Hem(s,2))/2-cloth.Hem(s,0),along);var down=Vector3.ProjectOnPlane(Vector3.down,along);if(down.magnitude>.5f&&deep.magnitude>.01f){float off=Vector3.Angle(deep,down);turned+=off;all++;hangs+=off;most=Mathf.Max(most,off);if(loud&&(i%10==0||worst>.05f))Console.WriteLine($"  {name}, {way} {i} {h.Showing} {(h.Glides?"own":"common")} {(s==0?"left":"right")}: off {off:0}, forearm {along}, shakes {worst*100:0.0}, hem speed {fast:0.00}, down {down.magnitude:0.00}");}
     if(loud&&i>30){Vector3 d1=was[s,3,0]-was[s,3,1],d2=was[s,3,1]-was[s,3,2];if(Vector3.Dot(d1,d2)<0&&Mathf.Min(d1.magnitude,d2.magnitude)>.004f)Console.WriteLine($"  hand {i} {(s==0?"left":"right")}: back {Mathf.Min(d1.magnitude,d2.magnitude)*100:0.0} cm, {(h.Glides?"own":"common")}, shows {h.Showing}, at {F(was[s,3,0])} {F(was[s,3,1])} {F(was[s,3,2])} {F(was[s,3,3])}");string F(Vector3 v)=>$"({v.x*100:0.0} {v.y*100:0.0} {v.z*100:0.0})";}
     bool still=(low.position-arm[s].Item1).magnitude<.0015f&&Quaternion.Angle(low.rotation,arm[s].Item2)<.35f;arm[s]=(low.position,low.rotation);idle[s]=still?idle[s]+1/60f:0;if(still&&fast>.05f)late=Mathf.Max(late,idle[s]);}}
   bool ok=shake<(name[0]=='('?.10f:.03f)+self&&turned/Mathf.Max(1,n)<25;if(!ok)bad++;Console.WriteLine($"{name}, {way}: hangs {turned/Mathf.Max(1,n):0} degrees off, at most {most:0}; shakes at most {shake*100:0.0} cm ({shaky} pictures over 1), her hand itself {self*100:0.0}; swings {swing*100:0.0} cm; calm after {late:0.00} s {(ok?"ok":"WRONG")}");}
  Console.WriteLine($"sleeve: {hangs/Mathf.Max(1,all):0.0} degrees off on average, {(bad==0?"ok":$"{bad} WRONG")}");}
}
