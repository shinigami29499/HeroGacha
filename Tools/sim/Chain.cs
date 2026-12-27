using UnityEngine;using System;using System.Collections.Generic;using System.IO;
// chain: every blow of the punch and the kick chain in pictures of 1/60 s, bones into run_chain.txt for a drawing: chain, blow, picture, hit yet, then x y z of the bones around her place.
public static partial class Sim{static void Chain_(string[] a){var o=new StringWriter();var cul=System.Globalization.CultureInfo.InvariantCulture;Start(1,false);Ready();Hero.Plain=true;var h=Hero.Team.Find(x=>x.job==Job.Warrior);
 for(int k=0;k<2;k++)for(int n=0;n<5;n++){foreach(var f in Fighter.All)if(f is Ranked r&&f!=h)r.Put(new Vector3(-9,0,f.transform.position.z));for(int i=0;i<20;i++)World.Frame(1/60f);h.Put(new Vector3(0,0,.3f));h.Try(k==1,n,null);
  for(int i=0;i<80&&h.Engrossed;i++){foreach(var f in Fighter.All)if(f is Ranked r&&f!=h){f.Leave(1);r.Put(new Vector3(-9,0,f.transform.position.z));}World.Frame(1/60f);var b=h.GetComponent<Animator>();var at=h.transform.position;o.Write(k+" "+n+" "+i);foreach(var x in All_){var p=b.GetBoneTransform(x).position-at;o.Write(" "+(p.x*h.Aim.x).ToString("0.000",cul)+" "+p.y.ToString("0.000",cul)+" "+p.z.ToString("0.000",cul));}o.WriteLine();}}
 File.WriteAllText("run_chain.txt",o.ToString());}}
// landing: the way back of one hero of every kind of landing, bones into run_landing.txt: number of the class, picture, then x y z of the bones.
public static partial class Sim{static void Landing_(string[] a){var o=new StringWriter();var cul=System.Globalization.CultureInfo.InvariantCulture;
 foreach(var job in new[]{Job.Warrior,Job.Knight,Job.Assassin,Job.Mage}){Start(1,true);Ready();Hero.Plain=true;Hero.Auto=false;var h=Hero.Team.Find(x=>x.job!=Job.Healer);h.job=job;
  void Far(){foreach(var f in Fighter.All)if(f is Ranked r&&f!=h){f.Leave(1);r.Put(new Vector3(-9,0,f.transform.position.z));}}
  for(int i=0;i<20;i++){Far();World.Frame(1/60f);}h.Put(new Vector3(0,0,.3f));h.Take(h,new Fighter.Strike{damage=99999,push=1,freeze=.05f,heavy=true},h.transform.position);for(int i=0;i<90;i++){Far();World.Frame(1/60f);}
  Holy.Return(h,5,f=>((Hero)f).Rise(.5f,false));for(int i=0;i<180;i++){Far();World.Frame(1/60f);var b=h.GetComponent<Animator>();var at=h.transform.position;o.Write((int)job+" "+i);foreach(var x in All_){var p=b.GetBoneTransform(x).position-at;o.Write(" "+(p.x*h.Aim.x).ToString("0.000",cul)+" "+p.y.ToString("0.000",cul)+" "+p.z.ToString("0.000",cul));}o.WriteLine();}}
 File.WriteAllText("run_landing.txt",o.ToString());}}
