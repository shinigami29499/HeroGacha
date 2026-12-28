using UnityEngine;using System;using System.Collections.Generic;
// aims <fights> <seconds> <lin|mixed>: how often the target changes, and how ranged fighters drawn into melee get out again (threat and target rules, Design/TARGETS.md).
public static partial class Sim{
 static Fighter Goal_(Fighter f)=>f is Hero h?h.Chosen:f is Foe x?x.Prey:null;
 public static void Aims_(string[] a){if(a[1]=="behind"){Behind_(a);return;}if(a[1]=="check"){Start(1,true);Ready();while(!Ranked.Scenes&&Time.time<60)World.Frame(1/60f);foreach(var l in Ranked.Aimed())Console.WriteLine(l);foreach(var l in Hero.Angles())Console.WriteLine(l);return;}int n=int.Parse(a[1]);float limit=float.Parse(a[2]);bool mixed=a[3]!="lin";var changes=new int[2];var quick=new int[2];var time=new float[2];float ranged=0,close=0,helped=0;int rounds=0,war=0,ass=0,crit=0,stopped=0;float wt=0,at=0;
  for(int s=1;s<=n;s++){Start(s,mixed);Ranked.Set_=(w,t)=>{if(w.Class==Job.Warrior)war++;else ass++;};Ranked.Stopped=(w,by)=>stopped++;Ranked.Backstab=(w,t)=>crit++;Ready();var last=new Dictionary<Fighter,(Fighter now,Fighter before,float at)>();
   while(!Hero.Beaten&&Time.time<limit){World.Frame(1/60f);if(!Arena.Fighting){last.Clear();continue;}
    foreach(var f in Fighter.All){if(f is not Ranked r||!r.Alive||r is Foe{Dummy:true})continue;int side=r is Hero?0:1;time[side]+=1/60f;var goal=Goal_(r);if(r.Class==Job.Warrior&&(r is Hero||r is Foe{Drilled:true}))wt+=1/60f;if(r.Class==Job.Assassin)at+=1/60f;
     if(goal&&goal.Alive){if(!last.TryGetValue(r,out var l))last[r]=(goal,null,Time.time);else if(l.now!=goal){if(l.now&&l.now.Alive){changes[side]++;if(l.before==goal&&Time.time-l.at<2)quick[side]++;}last[r]=(goal,l.now,Time.time);}}
     if(!r.Far)continue;ranged+=1/60f;if(!r.Close)continue;close+=1/60f;
     foreach(var o in Fighter.All)if(o is Ranked{Alive:true}m&&m!=r&&m.Class==Job.Warrior&&m is Hero==r is Hero&&Goal_(m) is Ranked e&&e.Against==r&&!e.Far){helped+=1/60f;break;}}
   }rounds+=Arena.Round;}Ranked.Set_=null;Ranked.Stopped=null;Ranked.Backstab=null;
  Console.WriteLine($"{a[3]}, rounds {rounds/(float)n:0.00}");
  for(int i=0;i<2;i++)Console.WriteLine($"  {(i==0?"heroes":"foes")}: {changes[i]/Math.Max(1e-3f,time[i]/60):0.00} changes of a living target a minute, {quick[i]/Math.Max(1e-3f,time[i]/60):0.00} of them back again within 2 s");
  Console.WriteLine($"  ranged: {100*close/Math.Max(1,ranged):0.0}% of their time hand to hand, a warrior of their own after the attacker in {100*helped/Math.Max(1e-3f,close):0}% of that time");
  Console.WriteLine($"  dashes a minute of life: warrior {war/Math.Max(1e-3f,wt/60):0.00} ({war}), assassin {ass/Math.Max(1e-3f,at/60):0.00} ({ass}); of the assassins stopped {100f*stopped/Math.Max(1,ass):0}%; critical first hits {crit/Math.Max(1e-3f,at/60):0.00} a minute of an assassin");}
}
public static partial class Sim{
 // aims behind <fights> <seconds> <lin|mixed>: how much of the damage on warriors and knights comes from outside their front angle, by who strikes.
 static void Behind_(string[] a){int n=int.Parse(a[2]);float limit=float.Parse(a[3]);var all=new Dictionary<string,float>();var back=new Dictionary<string,float>();
  for(int s=1;s<=n;s++){Start(s,a[4]!="lin");Ready();var was=Fighter.Landed;Fighter.Landed=(f,b,k)=>{was?.Invoke(f,b,k);if(f==b||f is not Ranked r||!r.Guarder||b is not Ranked o)return;string who=o.Class==Job.Assassin?"assassins":"others";all[who]=all.GetValueOrDefault(who)+k.damage;if(!r.Inside(o,k,Stats.Of(r.Class).angle))back[who]=back.GetValueOrDefault(who)+k.damage;if(r==Hero.One){all["the leader"]=all.GetValueOrDefault("the leader")+k.damage;if(!r.Inside(o,k,Stats.Of(r.Class).angle))back["the leader"]=back.GetValueOrDefault("the leader")+k.damage;}};
   while(!Hero.Beaten&&Time.time<limit)World.Frame(1/60f);Fighter.Landed=was;}
  foreach(var k in all.Keys)Console.WriteLine($"{a[4]}, {k}: {100*back.GetValueOrDefault(k)/all[k]:0.0} % of the damage on warriors and knights from outside the angle");}
}
