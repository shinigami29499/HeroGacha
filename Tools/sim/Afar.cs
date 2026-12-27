using UnityEngine;using System;using System.Collections.Generic;
// afar <fights> <seconds> [loud [auto]]: from the live check of the mixed team (Autopilot.cs, Afar): who leaves a running duel for somebody from afar (warrior), and how the healer fights (the judged one who fights from afar).
public static partial class Sim{public static void Afar_(string[] a){int n=int.Parse(a[1]);float limit=float.Parse(a[2]);bool loud=a.Length>3;int left=0,duels=0,shots=0;float alive=0,longest=0,gaps=0,seen=0;
 static float Far_(Fighter x,Fighter y){var d=x.transform.position-y.transform.position;d.y=0;return d.magnitude;}
 for(int s=1;s<=n;s++){Start(s,true);Ready();Hero.Auto=a.Length>4;var eye=new Dictionary<Ranked,(Fighter against,bool duel)>();bool swings=false;float struck=0;
  while(!Hero.Beaten&&Time.time<limit){World.Frame(1/60f);if(!Arena.Fighting){eye.Clear();struck=Time.time;continue;}
   foreach(var f in Fighter.All){if(f is not Ranked r||!Judged.It(r))continue;if(!r.Alive){eye.Remove(r);continue;}
    if(!r.Far){if(!eye.TryGetValue(r,out var e))eye[r]=e=(r.Against,false);
     if(r.Class!=Job.Assassin&&r.Against!=e.against&&r.Against is Ranked{Far:true}now&&e.duel&&e.against is Ranked{Alive:true}old&&old.Against==r&&Far_(old,r)<2.8f&&!r.Avoids(old)){left++;if(loud)Console.WriteLine($"seed {s} {Time.time:0.00} {r.name} left {old.name} for {now.name}");}
     if(r.Duel)duels++;eye[r]=(r.Against,r.Duel);continue;}
    if(r is not Hero)continue;alive+=1/60f;float near=99;foreach(var y in Fighter.All)if(y is Ranked{Alive:true}o&&o is Foe&&o.Class!=Job.Assassin)near=Mathf.Min(near,Far_(o,r));if(near<90){gaps+=near/60;seen+=1/60f;}
    if(r.Striking&&!swings)shots++;swings=r.Striking;if(swings||r.Stunned||near>90||r is Hero{Casting:true}or Hero{Guarding:true})struck=Time.time;longest=Mathf.Max(longest,Time.time-struck);}
  }
 }
 Console.WriteLine($"hand to hand: {left} left a duel for somebody from afar {(left==0?"ok":"WRONG")} ({duels} pictures in a duel)");Console.WriteLine($"healer: {gaps/Math.Max(.01f,seen):0.0} m from the nearest opponent, {shots/Math.Max(.01f,alive/60):0} attacks a minute, longest time without one {longest:0.0} s ({alive:0} s alive)");}}
