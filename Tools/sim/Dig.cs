using UnityEngine;using System;using System.Collections.Generic;using System.Linq;
public static partial class Sim{public static bool Holes;public static int Digs;
 public static void Dig(Vector3 a,float s){if(!Holes)return;Digs++;var r=UnityEngine.Random.R;UnityEngine.Random.R=new System.Random(5);Crater.Dig(a,s,1);UnityEngine.Random.R=r;}
 public static void Ready(){Camera.main.transform.position=new Vector3(0,8.7f,-8.6f);Crater.Begin(new GameObject("c"),new Material());}
 public static void Test(){Start(1,true);Ready();Console.WriteLine($"mesh diff {Crater.Clay.Wrong()*1000:0.00} mm");
  var h=Hero.One;Hero.Auto=false;for(int i=0;i<200;i++)World.Frame(1/60f);
  foreach(int fps in new[]{60,30})foreach(float v in new[]{1.95f,4f,8f}){Crater.Shut();for(int i=0;i<90;i++)World.Frame(1/60f);var m=new Vector3(0,0,.4f);Crater.Dig(m,1.4f,1);for(int i=0;i<20;i++){h.Stand(.3f);h.Put(m+Vector3.left*2.6f);World.Frame(1/60f);}
   float last=h.Seat,jump=0,behind=0,low=0,acc=0,pv=0;for(float x=-2.6f;x<2.6f;x+=v/fps){h.Stand(.3f);h.Put(m+Vector3.right*x);World.Frame(1f/fps);float d=h.Seat-last;last=h.Seat;jump=MathF.Max(jump,MathF.Abs(d));acc=MathF.Max(acc,MathF.Abs(d-pv));pv=d;low=MathF.Min(low,last);behind=MathF.Max(behind,MathF.Abs(last-Crater.Level(h.transform.position)));}
   Console.WriteLine($"fps {fps} v {v}: jump {jump*100:0.00} cm low {low:0.00} behind {behind*100:0.0} cm, change of step {acc*100:0.00}");}
  Crater.Shut();for(int i=0;i<90;i++)World.Frame(1/60f);h.Stand(3);h.Put(new Vector3(0,0,.4f));Crater.Dig(new Vector3(0,0,.4f),1.4f,1);string t="";for(int i=0;i<330;i++){h.Stand(.3f);World.Frame(1/60f);if(i<30?i%2==0:i>195&&i%8==0)t+=$" {i}:{h.Seat:0.00}/{Crater.Ground(h.transform.position):0.00}";}Console.WriteLine(t);
  Console.WriteLine($"shift at bottom {Crater.Shift(new Vector3(0,0,.4f),-.8f)}");}}
public class Slim:MonoBehaviour{public void Wear(SkinnedMeshRenderer on,int step){}}
