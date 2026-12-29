using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// guard: Lin in the playground, facing right and left. Measured against the stance the owner picked (after Ali, 29 December 2026; Design/BOXING.md), in lengths of her head (neck to head bone and as much again):
// the front hand is long and not above her eyes, the rear fist is just under the jaw, so that its flame ends below the mouth, and stands beside the face, seen from the front of her chest; back straight, knees soft. Standing, and between the blows of an attack.
public static partial class Sim{
 static void Guard_(string[] a){int bad=0;
  foreach(var name in new[]{"Idle","Attack 1","Attack 2"})foreach(var way in new[]{"right","left"}){
   Playground.Enter(Job.Warrior);Start(7,false);Ready();void Eye(){var h=Hero.Team[0];Camera.main.transform.position=h.transform.position+Vector3.up*.38f+Quaternion.Euler(44,0,0)*Vector3.back*12;Camera.main.transform.rotation=Quaternion.Euler(44,0,0);}
   for(int i=0;i<60;i++){Eye();World.Frame(1/60f);}var star=Hero.Team[0];Fighter dummy=null;foreach(var f in Fighter.All)if(f is Foe{Alive:true})dummy=f;star.Await(dummy.transform.position+new Vector3(way=="right"?-1.6f:1.6f,0,0));for(int i=0;i<75;i++){Eye();World.Frame(1/60f);}
   var act=Playground.Actions(Job.Warrior).Find(x=>x.name==name);if(act==null||!act.can()){Console.WriteLine($"{name}, {way}: no such button");continue;}
   var b=star.GetComponent<Animator>();Vector3 At(HumanBodyBones j)=>b.GetBoneTransform(j).position;var all=new List<float[]>();act.run();
   for(int i=0;i<300&&(i<6||Playground.Busy||i<90);i++){Eye();World.Frame(1/60f);if(!star.Alive||star.Striking||star.Runs)continue;
    Vector3 head=At(HumanBodyBones.Head),neck=At(HumanBodyBones.Neck),hips=At(HumanBodyBones.Hips),l=At(HumanBodyBones.LeftHand),r=At(HumanBodyBones.RightHand);float unit=Mathf.Max(.01f,(head-neck).magnitude*2);Vector3 ahead=star.transform.forward;bool east=star.Right;var lead=Vector3.Dot(l-hips,ahead)>Vector3.Dot(r-hips,ahead)?l:r;var rear=lead==l?r:l;
    float Knee(HumanBodyBones u,HumanBodyBones k,HumanBodyBones f)=>180-Vector3.Angle(At(u)-At(k),At(f)-At(k));
    Vector3 sh=At(HumanBodyBones.RightUpperArm)-At(HumanBodyBones.LeftUpperArm);sh.y=0;sh=sh.normalized*(rear==r?1:-1);all.Add(new[]{(lead.y-head.y)/unit,Vector3.Dot(lead-head,ahead)/unit,(rear.y-head.y)/unit,Vector3.Dot(rear-head,ahead)/unit,Vector3.Dot(head-hips,ahead)/unit,Vector3.Angle(neck-hips,Vector3.up),Knee(HumanBodyBones.LeftUpperLeg,HumanBodyBones.LeftLowerLeg,HumanBodyBones.LeftFoot),Knee(HumanBodyBones.RightUpperLeg,HumanBodyBones.RightLowerLeg,HumanBodyBones.RightFoot),Vector3.Dot(rear-head,sh)/unit});}
   if(all.Count==0){Console.WriteLine($"{name}, {way}: no picture between the blows");continue;}
   float Mid(int k)=>all.Select(x=>x[k]).OrderBy(x=>x).ElementAt(all.Count/2);float Low(int k)=>all.Min(x=>x[k]);
   bool ok=Mid(1)>1.1f&&Mid(0)is>-.95f and <.05f&&Mid(2)is>-.85f and <-.5f&&Mid(8)>.22f&&Mid(5)<(name=="Idle"?9:10.5f)&&Mid(6)<75&&Mid(7)<75;if(!ok)bad++;
   Console.WriteLine($"{name}, {way}: {all.Count} pictures, lead fist {Mid(0):0.00} above the head joint (lowest {Low(0):0.00}), {Mid(1):0.00} ahead; rear {Mid(2):0.00} (lowest {Low(2):0.00}), {Mid(3):0.00} ahead; head {Mid(4):0.00} ahead of the hips, back bent {Mid(5):0}, knees {Mid(6):0} and {Mid(7):0}; rear fist {Mid(8):0.00} beside the middle of the face {(ok?"ok":"WRONG")}");}
  Console.WriteLine(bad==0?"guard: ok":$"guard: {bad} WRONG");}
}
