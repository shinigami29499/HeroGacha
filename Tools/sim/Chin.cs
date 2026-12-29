using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// chin [loud]: how far the heads of Lin and Celestia are lowered (degrees, + down, - up), standing, walking, running, blocking and between and in their usual blows, facing right and left. The owner's rule (START.md): the chin is level, never up to the camera; lowered it hides the face behind the hair.
public static partial class Sim{
 static void Chin_(string[] a){int bad=0;bool loud=a.Contains("loud");
  foreach(var job in new[]{Job.Warrior,Job.Healer})foreach(var name in job==Job.Warrior?new[]{"Idle","Dash","Attack 1","Attack 2","Flying knee","Only block"}:new[]{"Idle","Walk","Holy shot","Sanctuary"})foreach(var way in new[]{"right","left"}){
   Playground.Enter(job);Start(7,false);Ready();void Eye(){var h=Hero.Team[0];Camera.main.transform.position=h.transform.position+Vector3.up*.38f+Quaternion.Euler(44,0,0)*Vector3.back*12;Camera.main.transform.rotation=Quaternion.Euler(44,0,0);}
   for(int i=0;i<60;i++){Eye();World.Frame(1/60f);}var star=Hero.Team[0];Fighter dummy=null;foreach(var f in Fighter.All)if(f is Foe{Alive:true})dummy=f;star.Await(dummy.transform.position+new Vector3(way=="right"?-3f:3f,0,0));for(int i=0;i<90;i++){Eye();World.Frame(1/60f);}
   var act=Playground.Actions(job).Find(x=>x.name==name);if(act==null){if(name!="Idle"&&name!="Walk")Console.WriteLine($"{job}, {name}: no such button");}else act.run();
   var all=new Dictionary<string,List<float>>();
   for(int i=0;i<300&&(i<90||Playground.Busy);i++){Eye();World.Frame(1/60f);if(!star.Alive||star.Dizzy||star.Lying)continue;string what=star.Striking?"striking":star.Runs?"running":"standing";if(!all.TryGetValue(what,out var l))all[what]=l=new();l.Add(star.Frame.Tilt(HumanBodyBones.Head).x);}
   foreach(var (what,l) in all){if(l.Count<6)continue;l.Sort();float low=l[l.Count/20],mid=l[l.Count/2],high=l[l.Count-1-l.Count/20];bool ok=what=="striking"||mid is >-4 and <8&&high<12;if(!ok)bad++;if(loud||!ok)Console.WriteLine($"{job}, {name}, {way}, {what}: {l.Count} pictures, head lowered {mid:0} degrees, most of the time {low:0} to {high:0} {(ok?"ok":"WRONG")}");}}
  Console.WriteLine(bad==0?"chin: ok":$"chin: {bad} WRONG");}
}
