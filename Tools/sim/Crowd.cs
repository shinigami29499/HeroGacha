using UnityEngine;using System;using System.Collections.Generic;
// crowd <fights> <seconds> <lin|mixed>: how far feet slide because neighbours push, see CrowdCheck.cs.
// ALL STANCE: the same for a standing foot that moves over the floor for whatever reason, pushed or not.
public static partial class Sim{public static void Crowd(string[] a){int n=int.Parse(a[1]);float limit=float.Parse(a[2]);CrowdCheck.Begin();CrowdCheck.Loud=a.Length>4;CrowdCheck.Told=Console.WriteLine;int rounds=0;double idle=0,drag=0,far=0;int lifts=0;var drags=new List<float>();
for(int s=1;s<=n;s++){Start(s,a[3]!="lin");if(a.Length>4)Console.WriteLine($"fight {s}");Ready();var last=new Dictionary<Fighter,(Vector3 x,Vector3 y,bool a,bool b,int f,Vector3 at,float go)>();while(!Hero.Beaten&&Time.time<limit){World.Frame(1/60f);CrowdCheck.Step();if(!Arena.Fighting)continue;
 foreach(var f in Fighter.All){if(!f.Alive)continue;bool id=f.Showing=="idle"&&!f.Striking&&!f.Stunned;var at=f.transform.position;at.y=0;bool sa=f.Frame.Foot(0,out var p0),sb=f.Frame.Foot(1,out var p1);if(!f.Frame.Then){(sa,sb)=(sb,sa);(p0,p1)=(p1,p0);}p0.y=p1.y=0;float go=0;
  if(last.TryGetValue(f,out var l)&&Time.frameCount-l.f==1&&(at-l.at).magnitude<.3f&&id){idle+=1/60.0;go=l.go;float d=0;if(sa&&l.a)d+=(p0-l.x).magnitude;if(sb&&l.b)d+=(p1-l.y).magnitude;if(d>.01f){drag+=d;go+=d;}else if(go>0){drags.Add(go);go=0;}if(l.a&&!sa)lifts++;if(l.b&&!sb)lifts++;}else if(l.go>0)drags.Add(l.go);
  last[f]=(p0,p1,sa&&id,sb&&id,Time.frameCount,at,go);}}rounds+=Arena.Round;}
drags.Sort();int c=drags.Count;int o10=drags.FindAll(v=>v>.10f).Count,o20=drags.FindAll(v=>v>.20f).Count;Console.WriteLine($"ALL STANCE: {idle:0} s, standing feet dragged {drag*100/(idle/60):0.0} cm a minute, drags over 10 cm {o10}, over 20 cm {o20}, longest {(c>0?drags[c-1]*100:0):0.0} cm, lifts a second {lifts/idle:0.00}");
Console.WriteLine($"{a[3]}, rounds {rounds/(float)n:0.00}, {CrowdCheck.Tell()}");}}
