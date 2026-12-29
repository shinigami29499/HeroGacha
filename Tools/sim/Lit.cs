using System;using System.IO;using System.Linq;using UnityEngine;
// lit <model.bin> <out.bin> <name> [who=eva|mor] [way=right|left] [from=<picture>] [most=<pictures>]: Evamor with the light of her weapons (the real Spirits.cs) for Tools/look/spirit.py; the names are in Sister.cs, 60 pictures a second.
public static partial class Sim{
 static void Lit_(string[] a){Component.Dressed=true;Doll.Wavy=true;string Opt(string k,string d)=>a.FirstOrDefault(x=>x.StartsWith(k+"="))?[(k.Length+1)..]??d;string way=Opt("way","right"),name=a[3];bool mor=Opt("who","eva")=="mor";int from=int.Parse(Opt("from","0")),most=int.Parse(Opt("most","120"));
  var (star,dummy,eye)=Alone_(way,Job.Supporter);star=Sister_(star,dummy,way,mor);var doll=new Doll(a[1],star.GetComponent<Animator>());for(int i=0;i<20;i++){eye();World.Frame(1/60f);doll.Step();Spirits.Lay(Time.time,FollowCam.Near);}
  Sisters_[name](star,dummy);using var f=new BinaryWriter(File.Create(a[2]));f.Write(doll.now.Length);f.Write(doll.Tris.Length);foreach(var t in doll.Tris)f.Write(t);f.Write(doll.Tint);void V(Vector3 v){f.Write(v.x);f.Write(v.y);f.Write(v.z);}void W(Vector4 v){f.Write(v.x);f.Write(v.y);f.Write(v.z);f.Write(v.w);}
  int bad=0,room=0;for(int i=0;i<from+most;i++){eye();World.Frame(1/60f);Texts.Step(1/60f);doll.Step();int n=Spirits.Lay(Time.time,FollowCam.Near);room=Math.Max(room,Spirits.Count);if(i<from)continue;
   f.Write(1);V(star.transform.position);foreach(var p in doll.now)V(p);f.Write(Spirits.Count);f.Write(n);for(int k=0;k<Spirits.Count;k++){var p=Spirits.Points[k];if(!(p.at.sqrMagnitude<1e6f)||p.at.y<-3)bad++;V(p.at);W(p.a);W(p.b);}for(int k=0;k<n;k++)f.Write((int)Spirits.Order[k]);}
  f.Write(0);Console.WriteLine($"{(mor?"Mor":"Eva")}, {name}, {way}: at most {room} of {Spirits.Room} points{(bad>0||room>Spirits.Room*3/4?" WRONG":"")}, {bad} not a place");}
}
