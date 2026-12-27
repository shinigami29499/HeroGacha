using System;using System.Collections;using System.Collections.Generic;using UnityEngine;
// "leap": the "out of reach" case of Autopilot.Leap, which the simulator cannot compile: how far from the middle of the slam whoever it did not touch stood.
public static partial class Sim{
 static void Leap_(string[] a){for(int s=int.Parse(a[1]);s<int.Parse(a[2]);s++){Start(s+1,a[3]!="lin");Ready();Hero.Plain=true;Hero.Auto=false;Arena.Jump(3);for(int i=0;i<150+40*(s%10);i++){World.Frame(1/60f);Texts.Step(1/60f);}
  static float Gap(Vector3 p,Vector3 q){p.y=q.y=0;return(p-q).magnitude;}
  void Step(){foreach(var f in Fighter.All)f.Leave(1);World.Frame(1/60f);Texts.Step(1/60f);}
  Hero hero=null;for(int i=0;i<600&&!hero;i++){hero=Hero.Team.Find(h=>h.job==Job.Warrior&&h.Alive&&!h.Casting&&!h.Safe&&!h.Stunned&&!h.Carried&&!h.Firm);if(!hero)Step();}
  Foe nearest=null;foreach(var f in Fighter.All)if(f is Foe{Alive:true}x&&Mathf.Abs(x.transform.position.x)<Fighter.Edge&&(!nearest||x.transform.position.x<nearest.transform.position.x))nearest=x;if(!hero||!nearest){Console.WriteLine($"{s}: nobody");continue;}
  float want=10;var goal=nearest.transform.position;bool turn=goal.x-want<-Fighter.Edge+.8f;if(turn)foreach(var f in Fighter.All)if(f is Foe{Alive:true}x&&x.transform.position.x>goal.x)goal=x.transform.position;if(turn&&goal.x+want>Fighter.Edge-.8f){Console.WriteLine($"{s}: no room");continue;}
  hero.Put(new Vector3(goal.x+(turn?want:-want),0,Mathf.Clamp(goal.z,-1.5f,2.3f)));Step();var here=hero.transform.position;var stay=new Dictionary<Fighter,Vector3>();foreach(var f in Fighter.All)if(f is Foe{Alive:true})stay[f]=f.transform.position;for(int i=0;i<70;i++){Step();hero.Put(here);foreach(var p in stay)if(p.Key&&p.Key.Alive)((Foe)p.Key).Put(p.Value);}
  int before=Hero.Slams;hero.Show(5);for(int i=0;i<200&&Hero.Slams==before&&hero.Alive;i++){World.Frame(1/60f);Texts.Step(1/60f);}if(Hero.Slams==before){Console.WriteLine($"{s}: no slam");continue;}
  var mid=hero.transform.position+hero.Aim*.5f;int old=0,now=0,hit=0;string far="";foreach(var f in Fighter.All)if(f is Foe x&&(x.Alive||Gap(x.transform.position,mid)<3.6f)){float d=Gap(x.transform.position,mid);if(x.Alive&&x.Dizzy&&x.Burning)hit++;else if(x.Alive&&!x.Safe){if(d<3.2f){old++;far+=$" {d:0.00}";}if(d<2.2f)now++;}}
  Console.WriteLine($"{s}: {hit} stunned and burning; untouched within 3.2 m: {old}, at{far} m; within 2.2 m: {now}");}}
}
