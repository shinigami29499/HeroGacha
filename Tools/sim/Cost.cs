using UnityEngine;using System;using System.Collections.Generic;using System.Linq;using System.Diagnostics;
// cost [seeds]: how long the rules of one picture take, by how many enemies stand on the field; and how many stand there at most in each round. This machine, .NET and no graphics: good for comparing, not for the time in the game.
public static partial class Sim{
 static void Cost_(string[] a){int seeds=a.Length>1?int.Parse(a[1]):2;var by=new SortedDictionary<int,List<double>>();var most=new SortedDictionary<int,int>();var w=new Stopwatch();
  foreach(int round in new[]{1,3,5,8,10,15,20,30})for(int s=1;s<=seeds;s++){Start(s,false);Ready();Arena.Jump(round);Run_until(()=>Arena.Fighting);
   for(int i=0;i<60*12;i++){foreach(var h in Hero.Team)if(h.Alive)h.Leave(1);int n=Fighter.All.Count(f=>f is Foe{Alive:true});most[round]=Math.Max(most.GetValueOrDefault(round),n);w.Restart();World.Frame(1/60f);double ms=w.Elapsed.TotalMilliseconds;if(!Arena.Fighting)break;int k=n/10*10;if(!by.TryGetValue(k,out var l))by[k]=l=new();l.Add(ms);}}
  foreach(var (k,l) in by){l.Sort();Console.WriteLine($"  {k,3} to {k+9,3} enemies: {l.Average(),6:0.00} ms a picture, one in a hundred over {l[(int)(l.Count*.99)],6:0.00} ({l.Count} pictures)");}
  Console.WriteLine("  most enemies at once: "+string.Join(", ",most.Select(m=>$"round {m.Key}: {m.Value}")));}
}
