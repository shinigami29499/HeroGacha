using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// staff [loud] [button,...]: Celestia with her real body code (HealerBody.cs), every button of hers, facing right and left. Measured on the staff as it hangs on her left hand:
// how far the shaft is from the palm that holds it, from the second one while both hold it, how far it is tipped, and how high her free hand is against the shoulder.
public static partial class Sim{
 static void Staff_(string[] a){Component.Dressed=true;bool loud=a.Contains("loud");var only=a.Length>1&&a[^1]!="loud"?a[^1].Split(','):null;int bad=0;
  foreach(var name in Playground.Actions(Job.Healer).Select(x=>x.name).Distinct().ToArray())foreach(var way in new[]{"right","left"}){if(only!=null&&!only.Contains(name))continue;
   Playground.Enter(Job.Healer);Start(7,false);Ready();void Eye(){var h=Hero.Team[0];Camera.main.transform.position=h.transform.position+Vector3.up*.38f+Quaternion.Euler(44,0,0)*Vector3.back*12;Camera.main.transform.rotation=Quaternion.Euler(44,0,0);var c=h.GetComponent<Cloth>();if(c)c.Fold=h.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Hips).position+h.transform.forward*.15f-Vector3.up*.2f;}
   for(int i=0;i<60;i++){Eye();World.Frame(1/60f);}var star=Hero.Team[0];Fighter dummy=null;foreach(var f in Fighter.All)if(f is Foe{Alive:true})dummy=f;star.Await(dummy.transform.position+new Vector3(way=="right"?-2.6f:2.6f,0,0));for(int i=0;i<75;i++){Eye();World.Frame(1/60f);}
   var act=Playground.Actions(Job.Healer).Find(x=>x.name==name);if(act==null||!act.can())continue;if(star.Hers==null){Console.WriteLine("no body");return;}
   float held=0,both=0,tip=0,free=-9;int n=0,off=0,leant=0;var b=star.GetComponent<Animator>();act.run();
   for(int i=0;i<420&&(i<6||Playground.Busy);i++){Eye();World.Frame(1/60f);Texts.Step(1/60f);var h=star.Hers;if(h.Lies>.01f||!star.Alive)continue;n++;bool east=star.Right;var other=b.GetBoneTransform(east?HumanBodyBones.RightHand:HumanBodyBones.LeftHand).position;var sh=b.GetBoneTransform(east?HumanBodyBones.RightUpperArm:HumanBodyBones.LeftUpperArm).position;
    held=Mathf.Max(held,h.Grasp);both=Mathf.Max(both,h.Gap);tip=Mathf.Max(tip,h.Tipped);free=Mathf.Max(free,other.y-sh.y);if(h.Grasp>.02f)off++;if(h.Tipped>30)leant++;
    if(loud&&i%6==0)Console.WriteLine($"  {name}, {way} {i}: palm {h.Grasp*100:0.0} cm, second {h.Gap*100:0.0} cm, tipped {h.Tipped:0}, free hand {other.y-sh.y:0.00} over the shoulder, {(star.Glides?"own":"common")}");}
   if(off>0)bad++;Console.WriteLine($"{name}, {way}: {n} pictures, palm off the shaft at most {held*100:0.0} cm ({off} pictures over 2), second hand {both*100:0.0} cm, tipped at most {tip:0} ({leant} pictures over 30), free hand at most {free:0.00} over the shoulder");}
  Console.WriteLine(bad==0?"staff: always in her hand ok":$"staff: {bad} out of her hand WRONG");}
}
