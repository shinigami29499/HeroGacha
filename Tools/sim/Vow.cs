using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// vow [seeds] | vow real [fights]: Celestia in the mixed team. Enemies are put around her, one blow goes through a line of Unbroken Vow, then what happens is measured every picture:
// (one of the three may end short: somebody else may hit him meanwhile; whoever lies or is dead is not pushed, by the common rule) she goes to a place with room, stays on the court, three pulses come there, and an enemy put beside her is pushed back by each of them. near: how far from an attacker stands whom he strikes.
public static partial class Sim{
 // vow real [fights]: nothing is arranged; how many enemies the pushes reach in fights as they are played, and how near the nearest one is at each push.
 static void Real_(int fights){int v=0,p=0,hit=0,empty=0;var near=new List<float>[]{new(),new(),new()};
  for(int s=1;s<=fights;s++){Start(s,true);Ready();int v0=Hero.Vows;for(int i=0;i<60*150&&Hero.Team.Exists(h=>h.Alive&&h.job==Job.Healer);i++){int q=Hero.Pulses,g=Hero.Pulsed;var her=Hero.Team.Find(h=>h.job==Job.Healer);int k=Mathf.Min(2,q%Celeste.Pulses);World.Frame(1/60f);if(Hero.Pulses>q){p++;hit+=Hero.Pulsed-g;if(Hero.Pulsed==g)empty++;near[k].Add(Fighter.All.OfType<Foe>().Where(f=>f.Alive).Select(f=>Gap(f,her)).DefaultIfEmpty(99).Min());}}v+=Hero.Vows-v0;}
  Console.WriteLine($"{fights} fights, {v} vows, {p} pushes, {hit} enemies pushed, {empty} pushes reached nobody");for(int k=0;k<3;k++){near[k].Sort();if(near[k].Count>0)Console.WriteLine($"push {k+1}: nearest enemy {near[k][0]:0.0} to {near[k][^1]:0.0} m, middle {near[k][near[k].Count/2]:0.0}");}}
 static void Vow_(string[] a){if(a.Length>1&&a[1]=="real"){Real_(a.Length>2?int.Parse(a[2]):12);return;}int seeds=a.Length>1?int.Parse(a[1]):6,bad=0,judged=0;var near=new List<float>();
  for(int s=1;s<=seeds;s++){Start(s,true);Ready();foreach(var k in Hero.Team)k.maxHealth*=1;for(int i=0;i<60*3+s*11;i++){World.Frame(1/60f);foreach(var f in Fighter.All)if(f is Foe{Alive:true,Far:false,Striking:true} r&&r.Against is Hero o)near.Add(Gap(r,o));}
   var her=Hero.Team.Find(h=>h.job==Job.Healer);if(her==null||!her.Alive){Console.WriteLine($"{s}: she has fallen before");continue;}
   var foes=Fighter.All.OfType<Foe>().Where(f=>f.Alive&&!f.Giant).Take(3).ToArray();if(foes.Length<2){Console.WriteLine($"{s}: no enemy");continue;}
   her.Renew();her.Leave(.7f);for(int i=0;i<90&&(her.Safe||her.Sheltered);i++){her.Leave(.7f);World.Frame(1/60f);}
   // the last one stands far off, so the first push does not throw him down
   var by=foes[^1];for(int i=0;i<foes.Length-1;i++)foes[i].Put(her.transform.position+Quaternion.Euler(0,i*120,0)*Vector3.right*1.1f);by.Put(new Vector3(her.transform.position.x>0?-13:13,0,0));by.Fresh();
   int was=Hero.Vows,esc=Hero.Escapes,pul=Hero.Pulses,hit=Hero.Pulsed;var at=her.transform.position;her.Hurt(foes[0],new Fighter.Strike{damage=her.maxHealth},at);if(Hero.Vows==was){Console.WriteLine($"{s}: no vow ({her.Health/her.maxHealth:0.00}) WRONG");bad++;continue;}
   float room=0,far=0,when=0,since=0;bool court=true;var pushed=new List<float>();var free=new List<string>();bool reacted=false;Fighter.Reacted=(f,what,st,got,st2)=>{if(f==by&&what==Fighter.Reaction.Push)reacted|=got==Fighter.Reaction.Push;};
   for(int i=1;i<=300&&by;i++){int e=Hero.Escapes,p=Hero.Pulses;var was_=(by.Safe?"safe ":"")+(by.Lying?"lies ":"")+(by.Unmovable?"firm ":"")+(by.Alive?"":"dead ")+(by.Dashing?"dashes ":"");reacted=false;World.Frame(1/60f);if(!by)break;if(Hero.Escapes>e){when=i/60f;far=Vector3.Distance(at,her.transform.position);room=Fighter.All.OfType<Foe>().Where(f=>f.Alive).Select(f=>Gap(f,her)).DefaultIfEmpty(99).Min();}
    var q=her.transform.position;court&=Mathf.Abs(q.x)<=Fighter.Edge&&q.z<=Fighter.Back&&q.z>=Fighter.Front_;
    float t=i/60f-when;if(when>0&&pushed.Count<Celeste.Pulses){float next=since+Celeste.PulseSoon;if(t>next-.05f&&t<next-.03f&&by.Alive)by.Put(her.transform.position+Vector3.right*(her.transform.position.x>0?-1.1f:1.1f));}
    if(Hero.Pulses>p){since=t;float from=Gap(by,her);free.Add(was_+(reacted?"":"no push ")+$"{from:0.0}m "+by.job);for(int k=0;k<21&&by&&Hero.Pulses==p+1;k++){World.Frame(1/60f);i++;}if(by)pushed.Add(Gap(by,her)-from);}}
   if(!by){Console.WriteLine($"{s}: the enemy who is watched has fallen, not judged");continue;}
   int n=Hero.Pulses-pul;bool ok=Hero.Escapes-esc==1&&n==Celeste.Pulses&&court&&room>Celeste.PulseWide&&free.All(x=>x.StartsWith("lies")||!x.Contains("no push"))&&pushed.Zip(free).Count(x=>!x.Second.StartsWith("lies")&&x.First<=.5f)<=1;judged+=free.Count(x=>!x.StartsWith("lies"));if(!ok)bad++;
   Console.WriteLine($"{s}: gone after {when:0.00} s, {far:0.0} m away, nearest enemy then {room:0.0} m, on the court {court}, pulses {n}, enemy beside her pushed {string.Join(" ",pushed.Select(x=>x.ToString("0.0")))} m, pushed in all {Hero.Pulsed-hit} [{string.Join(", ",free)}], health {her.Health/her.maxHealth:0.00} {(ok?"ok":"WRONG")}");}
  if(near.Count>0){near.Sort();Console.WriteLine($"an enemy who strikes by hand stands {near[0]:0.00} to {near[^1]:0.00} m away, middle {near[near.Count/2]:0.00} ({near.Count} pictures)");}
  if(judged<seeds)bad++;Console.WriteLine($"{judged} pushes on somebody who stood; "+(bad==0?"vow: ok":$"vow: {bad} WRONG"));}
}
