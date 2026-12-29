using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// edge [fights] [seconds] [first seed]: whole fights of the game's team; who runs against the edge of the court, on the spot, and for how long at a time? Limit: nobody longer than half a second, and less than 1 % of the running.
public static partial class Sim{
 // "hall": Walk and Run of the training hall for every class: she really goes, and never against the edge.
 static void Hall_(){foreach(Job who in Enum.GetValues(typeof(Job))){Playground.Enter(who);Start(3,false);Ready();for(int i=0;i<90;i++)World.Frame(1/60f);
  foreach(var name in new[]{"Walk","Run"}){var act=Playground.Actions(who).Find(x=>x.name==name);if(act==null||!act.can()){Console.WriteLine($"hall, {who}, {name}: no such button");continue;}var h=Hero.Team[0];var home=h.transform.position;var was=home;float far=0,wall=0;int i=0;act.run();
   for(;i<1200&&(i<10||Playground.Busy);i++){World.Frame(1/60f);var at=h.transform.position;far=Mathf.Max(far,(at-home).magnitude);if(h.Runs&&(at-was).magnitude*60<.6f&&Mathf.Abs(at.x)>Fighter.Edge-.1f)wall+=1/60f;was=at;}
   Console.WriteLine($"hall, {who}, {name}: {i/60f:0.0} s, {far:0.0} m away from {home.x:0.0}, against the edge {wall:0.00} s {(far>1.8f&&wall<.1f&&i<600?"ok":"WRONG")}");for(int k=0;k<60;k++)World.Frame(1/60f);}}}
 static void Edge_(string[] a){int n=a.Length>1?int.Parse(a[1]):6,from=a.Length>3?int.Parse(a[3]):0;float limit=a.Length>2?float.Parse(a[2]):120;double runs=0,spot=0,longest=0;string worst="none";var by=new Dictionary<string,double>();
  for(int s=1+from;s<=n+from;s++){Start(s,false);Ready();var was=new Dictionary<Fighter,Vector3>();var held=new Dictionary<Fighter,double>();
   for(int i=0;i<limit*60&&!Hero.Beaten;i++){World.Frame(1/60f);Texts.Step(1/60f);foreach(var f in Fighter.All){if(!f.Alive||!f.Runs){held.Remove(f);was.Remove(f);continue;}var at=f.transform.position;runs++;
     if(was.TryGetValue(f,out var p)&&Mathf.Abs(at.x)>Fighter.Edge-.03f&&Mathf.Abs(at.x)<Fighter.Edge+.03f&&(at-p).magnitude*60<.6f){spot++;held[f]=held.GetValueOrDefault(f)+1/60.0;string who=(f is Hero?"hero ":"enemy ")+(f is Hero h_?h_.job:((Foe)f).job);by[who]=by.GetValueOrDefault(who)+1;if(held[f]>longest){longest=held[f];worst=$"{f.name}, a {who}, seed {s} at {Time.time:0.0} s";}}else held.Remove(f);was[f]=at;}}}
  double share=100*spot/Math.Max(1,runs);Console.WriteLine($"edge: {n} fights, {runs/60:0} s of running, against the edge {spot/60:0.0} s ({share:0.00} %), at most {longest:0.00} s at a time ({worst}); {string.Join(", ",by.Select(k=>$"{k.Key} {k.Value/60:0.0} s"))} {(longest<=.5&&share<1?"ok":"WRONG")}");}
}
