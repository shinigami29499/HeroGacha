using System;using System.Collections;using System.Collections.Generic;using System.Globalization;using System.IO;using UnityEngine;
// film <file> <warrior|healer> <button>[,<button>...]: plays buttons of the playground, facing right and then left, and writes for each picture where the bones of the hero and of the nearest dummy are.
// Tools/sim/film.py draws stick figures from it, also two files under each other (before and after). A button with "+" in front: written is the dummy alone, thrown (+Throw, +Launch, +Slam).
public static partial class Sim{
 static readonly HumanBodyBones[] Drawn_={HumanBodyBones.Hips,HumanBodyBones.Spine,HumanBodyBones.Chest,HumanBodyBones.UpperChest,HumanBodyBones.Neck,HumanBodyBones.Head,HumanBodyBones.LeftUpperArm,HumanBodyBones.LeftLowerArm,HumanBodyBones.LeftHand,HumanBodyBones.RightUpperArm,HumanBodyBones.RightLowerArm,HumanBodyBones.RightHand,HumanBodyBones.LeftUpperLeg,HumanBodyBones.LeftLowerLeg,HumanBodyBones.LeftFoot,HumanBodyBones.LeftToes,HumanBodyBones.RightUpperLeg,HumanBodyBones.RightLowerLeg,HumanBodyBones.RightFoot,HumanBodyBones.RightToes};
 static void Film(string[] a){var o=new StringWriter();var job=(Job)Enum.Parse(typeof(Job),a[2],true);Component.Dressed=true;
  foreach(var asked in a[3].Split(','))foreach(var way in new[]{"right","left"}){bool runs=asked=="Run";
   Playground.Enter(job);Start(7,false);Ready();for(int i=0;i<60;i++)World.Frame(1/60f);var star=Hero.Team[0];Fighter dummy=null;foreach(var f in Fighter.All)if(f is Foe{Alive:true})dummy=f;
   star.Await(dummy.transform.position+new Vector3((runs?5.6f:2.6f)*(way=="right"?-1:1),0,0));for(int i=0;i<75;i++)World.Frame(1/60f);
   if(asked is "Stand" or "Way"){bool way_=asked=="Way";if(way=="left")continue;int n=0;
    void Keep(){var b=star.GetComponent<Animator>();o.WriteLine($"{asked}, {way}|{n++}||{string.Join(" ",Array.ConvertAll(Drawn_,k=>{var p=b.GetBoneTransform(k).position;return FormattableString.Invariant($"{p.x:0.000} {p.y:0.000} {p.z:0.000}");}))}|");}
    if(way_){star.Await(dummy.transform.position+new Vector3(-9,0,0));for(int i=0;i<75;i++)World.Frame(1/60f);var at=star.transform.position;for(int i=0;i<200;i++){World.Frame(1/60f);if(i==0)Playground.Actions(job).Find(x=>x.name=="Attack 1").run();if(star.Runs&&i%2==0)Keep();}}
    else for(int i=0;i<840;i++){World.Frame(1/60f);if(i%2==0)Keep();}
    Console.WriteLine($"{job} {asked}: {n} pictures, runs {star.Runs}, shows {star.Showing}");continue;}
   bool other=asked.StartsWith("+");string name=other?asked[1..]:asked;Playground.Act act=null;if(!other){act=Playground.Actions(job).Find(x=>x.name.Equals(runs?"Attack 1":name,StringComparison.OrdinalIgnoreCase));if(act==null){Console.WriteLine($"{name}: no such button");continue;}}
   int shot=0,hits=0;string mark="";Action<Fighter,Fighter,Fighter.Strike> met=(who,by,s)=>{hits++;mark="hit";};Fighter.Landed+=met;
   void Put(){string One(Fighter f){var b=f.GetComponent<Animator>();return string.Join(" ",Array.ConvertAll(Drawn_,k=>{var p=b.GetBoneTransform(k).position;return FormattableString.Invariant($"{p.x:0.000} {p.y:0.000} {p.z:0.000}");}));}
    o.WriteLine($"{asked}, {way}|{shot++}|{mark}|{(other?"":One(star))}|{One(dummy)}");mark="";}
   for(int i=0;i<6;i++){World.Frame(1/60f);Put();}
   if(other){var off=dummy.transform.position-star.transform.position;off.y=0;dummy.React((Fighter.Reaction)Enum.Parse(typeof(Fighter.Reaction),name,true),off.normalized*1.7f,name=="Slam");for(int i=0;i<150;i++){World.Frame(1/60f);Texts.Step(1/60f);Put();}}
   else{act.run();for(int i=0;i<900&&(i<6||Playground.Busy);i++){World.Frame(1/60f);Texts.Step(1/60f);Put();}for(int i=0;i<20;i++){World.Frame(1/60f);Put();}}
   Fighter.Landed-=met;Console.WriteLine($"{asked}, {way}: {shot} pictures, {hits} hits");}
  File.WriteAllText(a[1],o.ToString());}}
