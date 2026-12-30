using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// braid <lin.bin> [button,...]: Lin's long braid in the real game code, both ways. How deep it gets into her trunk (hips to neck) and her arms, and how much of the time its lower half is behind her.
public static partial class Sim{
 static void Braid_(string[] a){Component.Dressed=true;Doll.Wavy=true;int bad=0;var only=a.Skip(2).FirstOrDefault()?.Split(',')??new[]{"Idle","run","Attack 1","Attack 2","Dragon Flame","staggered","thrown up","knocked down","steps"};
  foreach(var name in only)foreach(var way in new[]{"right","left"}){var (star,dummy,eye)=Alone_(way,Job.Warrior);var body=star.GetComponent<Animator>();var doll=new Doll(a[1],body);for(int i=0;i<30;i++){eye();World.Frame(1/60f);doll.Step(false);}
   var act=Playground.Actions(Job.Warrior).Find(x=>x.name==name);bool own=Hurt_.ContainsKey(name);if(name=="steps")star.StartCoroutine(Steps_(star));else if(own)Hurt_[name](star,dummy);else if(act==null||!act.can()){Console.WriteLine($"{name}: not possible now");continue;}else act.run();
   var braid=doll.Braid();if(braid.Length==0){Console.WriteLine("no braid found");return;}Transform B(HumanBodyBones b)=>body.GetBoneTransform(b);
   float trunk=-1,arm=-1;int back=0,all=0,at=0;
   for(int i=0;i<150;i++){eye();World.Frame(1/60f);Texts.Step(1/60f);doll.Step(false);var hips=B(HumanBodyBones.Hips).position;var neck=B(HumanBodyBones.Neck).position;
    for(int k=braid.Length/2;k<braid.Length;k++){var p=braid[k].position;var spine=neck-hips;float u=Mathf.Clamp01(Vector3.Dot(p-hips,spine)/spine.sqrMagnitude);var off=p-hips-spine*u;if(u<.97f){float deep=.09f-off.magnitude;if(deep>trunk){trunk=deep;at=i;}all++;if(Vector3.Dot(off,star.Front)<0)back++;}
     foreach(var (x,y,r) in new[]{(HumanBodyBones.LeftUpperArm,HumanBodyBones.LeftLowerArm,.045f),(HumanBodyBones.LeftLowerArm,HumanBodyBones.LeftHand,.035f),(HumanBodyBones.RightUpperArm,HumanBodyBones.RightLowerArm,.045f),(HumanBodyBones.RightLowerArm,HumanBodyBones.RightHand,.035f)}){var s=B(y).position-B(x).position;var w=p-B(x).position;arm=Mathf.Max(arm,r-(w-s*Mathf.Clamp01(Vector3.Dot(w,s)/s.sqrMagnitude)).magnitude);}}}
   bool ok=trunk<.0205f&&arm<.0205f;if(!ok)bad++;Console.WriteLine($"{name}, {way}: trunk {trunk*100:0.0} cm at {at}, arm {arm*100:0.0} cm, lower half behind her {(all>0?100*back/all:0)} %"+(ok?" ok":" WRONG"));}
  Console.WriteLine(bad==0?"braid: ok":$"braid: {bad} WRONG");}
}
public partial class Doll{public Transform[] Braid()=>all.Where(b=>b.name.StartsWith("Hair_tail_")&&int.TryParse(b.name.Substring(10),out _)).OrderBy(b=>int.Parse(b.name.Substring(10))).Select(b=>b.t).ToArray();}
