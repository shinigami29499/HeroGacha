using UnityEngine;using System;using System.Collections.Generic;
// afar <fights> <seconds> [loud]: two live checks of the mixed team (Autopilot.cs): must those who fight from afar shoot at the free knight, and do they; who leaves a running duel for somebody from afar.
public static partial class Sim{public static void Afar_(string[] a){int n=int.Parse(a[1]);float limit=float.Parse(a[2]);bool loud=a.Length>3;int forced=0,broken=0,pictures=0,left=0,duels=0;var lost=new HashSet<Ranked>();
 static float Far_(Fighter x,Fighter y){var d=x.transform.position-y.transform.position;d.y=0;return d.magnitude;}
 for(int s=1;s<=n;s++){Start(s,true);Ready();Hero.Auto=a.Length>4;var since=new Dictionary<Ranked,(Ranked must,float when)>();var eye=new Dictionary<Ranked,(Fighter against,bool duel)>();
  while(!Hero.Beaten&&Time.time<limit){World.Frame(1/60f);if(!Arena.Fighting){since.Clear();eye.Clear();continue;}
   foreach(var f in Fighter.All){if(f is not Ranked r)continue;if(!r.Alive){eye.Remove(r);since.Remove(r);continue;}
    if(!r.Far){if(!eye.TryGetValue(r,out var e))eye[r]=e=(r.Against,false);
     if(r.Class!=Job.Assassin&&r.Against!=e.against&&r.Against is Ranked{Far:true}now&&e.duel&&r.Class!=Job.Knight&&e.against is Ranked{Alive:true}old&&old.Against==r&&Far_(old,r)<2.8f&&!r.Avoids(old)){left++;if(loud)Console.WriteLine($"seed {s} {Time.time:0.00} {r.name} left {old.name} ({Far_(old,r):0.00} m, {old.Showing}, stunned {old.Stunned}, duel {old.Duel}) for {now.name} {Far_(now,r):0.00} m; driven off from it {r.Avoids(old)} class {r.Class}; rival {(r.Rivals(now))} called {r.Called_} close {r.Close} showing {r.Showing} stunned {r.Stunned}");}
     if(r.Duel)duels++;eye[r]=(r.Against,r.Duel);continue;}
    var must=r.Must;if(!since.TryGetValue(r,out var was)||was.must!=must)since[r]=was=(must,Time.time);if(r.Stunned||r.Dashing){since[r]=(must,Time.time);continue;}
    if(Time.time-was.when<1||!must){lost.Remove(r);continue;}forced++;if(r.Against==must){lost.Remove(r);continue;}pictures++;if(lost.Add(r))continue;broken++;if(loud)Console.WriteLine($"seed {s} {Time.time:0.00} {r.name} has {(r.Against?r.Against.name:"none")} must {must.name}: showing {r.Showing} close {r.Close}");
   }}
 }
 Console.WriteLine($"knight nobody fights: ranged have him in {forced-broken} of {forced} pictures, {pictures} single and double ones without him {(broken==0?"ok":"WRONG")}");Console.WriteLine($"hand to hand: {left} left a duel for somebody from afar {(left==0?"ok":"WRONG")} ({duels} pictures in a duel)");}}
