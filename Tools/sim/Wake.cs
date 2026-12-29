using System;using System.Collections.Generic;using System.IO;using System.Linq;using UnityEngine;
// wake <model.bin> <out.bin> <button> [who=lin|lielle|celestia] [way=right|left] [as=<name of an entry in Wakes.cs>] [most=<pictures>]: an evade with its after-images for Tools/look/wake.py. The images are taken where the game takes them (Wake.Steps, Ghosts.Leave and Jump), what comes off them is the real code of Wakes.cs; 60 pictures a second. "elude": the evade itself, for whoever has no button for it. "vow": the jump after Celestia's vow.
public static partial class Sim{
 static void Wake_(string[] a){Component.Dressed=true;Doll.Wavy=true;string Opt(string k,string d)=>a.FirstOrDefault(x=>x.StartsWith(k+"="))?[(k.Length+1)..]??d;string way=Opt("way","right"),name=a[3];var who=Opt("who","lin")switch{"lielle"=>Job.Assassin,"celestia"=>Job.Healer,_=>Job.Warrior};int most=int.Parse(Opt("most","75"));
  var (star,dummy,eye)=Alone_(way,who);var doll=new Doll(a[1],star.GetComponent<Animator>());void Hands(){if(who==Job.Warrior)doll.Fists();}for(int i=0;i<20;i++){eye();World.Frame(1/60f);Hands();doll.Step();}
  var told=new List<(int count,float way,float seconds,Vector3 jump)>();Ghosts.Told=(h,n,w,t,j)=>{if(h==star)told.Add((n,w,t,j));};var trails=new List<global::Wake.Steps>();var look=Opt("as","")is{Length:>0}n0?global::Wake.Named(n0):global::Wake.Of(star);
  if(name=="vow"){star.Renew();star.Take(dummy,new Fighter.Strike{damage=star.maxHealth*.8f,freeze=.05f,push=1,heavy=true},star.transform.position+Vector3.up*.6f);}else if(name=="elude")star.Elude(dummy);else{var act=Playground.Actions(who).Find(x=>x.name==name);if(act==null||!act.can()){Console.WriteLine($"{name}: not possible now; there are "+string.Join(", ",Playground.Actions(who).Select(x=>x.name)));return;}act.run();}
  using var f=new BinaryWriter(File.Create(a[2]));f.Write(doll.now.Length);f.Write(doll.Tris.Length);foreach(var t in doll.Tris)f.Write(t);f.Write(doll.Tint);
  void V(Vector3 v){f.Write(v.x);f.Write(v.y);f.Write(v.z);}void W(Vector4 v){f.Write(v.x);f.Write(v.y);f.Write(v.z);f.Write(v.w);}void C(Color c)=>W(new Vector4(c.r,c.g,c.b,c.a));
  C(look.old);C(look.young);C(look.line);C(look.heart);W(new Vector4(look.grain,look.order,(int)look.ends,look.begins));W(new Vector4(look.sway,look.waves,look.rise,look.swell));f.Write(look.life);
  int all=0,shot=0,first=-1,flakes=0;var at0=star.transform.position;
  for(int i=0;i<600&&shot<most;i++){
   before=star.Drawn;eye();World.Frame(1/60f);Texts.Step(1/60f);Hands();doll.Step();if(first<0&&told.Count==0){if(i<599)continue;Console.WriteLine($"{name}: no evade came");return;}if(first<0){first=i;at0=star.transform.position;}
   var laid=new List<(int copies,int count,float share,Vector3 jump)>();
   foreach(var t in told){if(t.jump!=default){laid.Add((t.count,t.count,1,t.jump));for(int k=0;k<t.count;k++)look.Shed(before+t.jump*k/t.count,k*.035f);}else trails.Add(new(t.count,t.way,t.seconds,star.Drawn));}told.Clear();
   for(int k=0;k<trails.Count;k++){var s=trails[k];if(s.Next(star.Drawn,1/60f)){laid.Add((1,s.count,s.left/(float)s.count,default));look.Shed(star.Drawn);}trails[k]=s;}
   f.Write(1);V(star.transform.position);foreach(var p in doll.now)V(p);f.Write(laid.Count);foreach(var l in laid){f.Write(l.copies);f.Write(l.count);f.Write(l.share);V(l.jump);all+=l.copies;}
   var bits=new List<(Vector3 at,float half,float turn,global::Wake.Bit kind,Color low,Color top,float there)>();global::Wake.Step(1/60f,(p,h,r,k,d,b,o)=>bits.Add((p,h,r,k,d,b,o)));flakes=Math.Max(flakes,bits.Count);f.Write(bits.Count);foreach(var b in bits){V(b.at);f.Write(b.half);f.Write(b.turn);f.Write((float)(int)b.kind);b.low.Out(f);b.top.Out(f);f.Write(b.there);}
   shot++;}
  f.Write(0);Console.WriteLine($"{name}, {look.name}: {shot} pictures, {all} images, at most {flakes} bits at once, {(star.transform.position-at0).magnitude:0.00} m from where it began, corners {doll.now.Length}, triangles {doll.Tris.Length/3}");}
 static Vector3 before;static void Out(this Color c,BinaryWriter f){f.Write(c.r);f.Write(c.g);f.Write(c.b);}
}
