using System;using System.Collections.Generic;using System.Linq;using UnityEngine;
// skirt <model.bin> who=eva|mor|lielle|healer [button,...] [rate=60] [strict] [loud]: does a leg come through the closed skirt? Measured on the model itself: every corner of a leg that the skirt covers when she stands must stay inside the cloth.
// out: how far the worst corner is outside; often: corners outside by more than a centimetre, summed over all pictures, for each picture; hem: how fast the hem goes against her body; WRONG: more than ten corners a picture. jump: the largest change of speed of the cloth from one picture to the next. loud: where the points of each chain are, seen from its uppermost one, centimetres.
public partial class Doll{
 /// the bone that moves a corner most
 public (string bone,float share) Holds(int i){int n=0;for(int k=1;k<4;k++)if(ww[i*4+k]>ww[i*4+n])n=k;return (all[wi[i*4+n]].name,ww[i*4+n]);}
 public int Corners=>pts.Length;public Vector3 At(int i)=>pts[i];
}
public static partial class Sim{
 static long took_,stepped_;
 static void Skirt_(string[] a){Component.Dressed=true;string Opt(string k,string or)=>a.FirstOrDefault(x=>x.StartsWith(k+"="))?[(k.Length+1)..]??or;string of=Opt("who","eva");var job=of=="healer"?Job.Healer:Job.Assassin;bool twin=of is "eva" or "mor",loud=a.Contains("loud");int rate=int.Parse(Opt("rate","60"));
  bool strict=a.Contains("strict");
  var only=a.Skip(2).FirstOrDefault(x=>!x.Contains('=')&&x is not("loud" or "strict"))?.Split(',')??(twin?new[]{"stands","attack","runs","walks","won","weighs","closes","knocked down","thrown up","thrown away"}:job==Job.Healer?new[]{"Walk","run","Holy shot","Third Light","Heal an ally","Staff push","Sanctuary","knocked down","thrown up","thrown away"}:new[]{"Idle","Attack 1","Attack 2","walk","run","knocked down","thrown up","thrown away"});float worst=0,sum=0;int bad=0,runs=0;
  foreach(var name in only)foreach(var way in new[]{"right","left"}){var (star,dummy,eye)=Alone_(way,twin?Job.Supporter:job);if(twin)star=Sister_(star,dummy,way,of=="mor");var doll=new Doll(a[1],star.GetComponent<Animator>());for(int i=0;i<30;i++){eye();World.Frame(1f/rate);doll.Step(false);}
   var s=doll.dress.Sheets().First(x=>x.name=="Skirt");int n=s.now.Length,rows=s.rows;float hem=0;for(int i=0;i<doll.Corners;i++){var (b,w)=doll.Holds(i);if(b.StartsWith("Cloth_Skirt")&&int.Parse(b.Split('_')[3])==rows-1)hem=hem==0?doll.At(i).y:Mathf.Min(hem,doll.At(i).y);}
   float top=0;for(int i=0;i<doll.Corners;i++)if(doll.Holds(i).bone.StartsWith("Cloth_Skirt"))top=Mathf.Max(top,doll.At(i).y);
   var leg=Enumerable.Range(0,doll.Corners).Where(i=>{var (b,w)=doll.Holds(i);return w>.6f&&(b.Contains("UpperLeg")||b.Contains("LowerLeg")||b.Contains("Knee"))&&doll.At(i).y>hem+.03f&&doll.At(i).y<top-.06f;}).ToArray();
   // which side of the cloth is outside: as she is cut
   int Next(int i)=>(i+rows)%n;float sign=0;{var mid=s.anchor.position;for(int i=0;i<n;i++)if(i%rows>0){var p=s.aim[i];var f=Vector3.Cross(s.aim[Next(i)]-p,s.aim[i-1]-p);sign+=Mathf.Sign(Vector3.Dot(f,Vector3.ProjectOnPlane(p-mid,Vector3.up)));}sign=Mathf.Sign(sign);}
   var act=twin?null:Playground.Actions(job).Find(x=>x.name==name);if(Hurt_.ContainsKey(name))Hurt_[name](star,dummy);else if(twin)Sisters_[name](star,dummy);else if(act==null||!act.can()){Console.WriteLine($"{name}: not possible now");continue;}else act.run();
   float most=0,fast=0,jump=0,low=9;int often=0,shots=0,atPic=0,who=0;var was=s.now.Select(p=>star.transform.InverseTransformPoint(p)).ToArray();var speed=new Vector3[n];bool side=star.Right;int since=9;
   for(int i=0;i<rate*5/2;i++){eye();World.Frame(1f/rate);Texts.Step(1f/rate);bool look=strict||i%(rate/30)==0;doll.Cape();var clock=System.Diagnostics.Stopwatch.GetTimestamp();doll.dress.Step();took_+=System.Diagnostics.Stopwatch.GetTimestamp()-clock;stepped_++;s=doll.dress.Sheets().First(x=>x.name=="Skirt");doll.Skin(look);since=star.Right!=side?0:since+1;side=star.Right;
    for(int k=0;k<n;k++){var p=star.transform.InverseTransformPoint(s.now[k]);var v=(p-was[k])*rate;if(since>2&&i>2){fast=Mathf.Max(fast,v.magnitude);jump=Mathf.Max(jump,(v-speed[k]).magnitude);}speed[k]=v;was[k]=p;if(k%rows>0)low=Mathf.Min(low,s.now[k].y);}
    if(!look)continue;shots++;if(loud&&i%8==0){var u=s.anchor.rotation*Vector3.up;Console.WriteLine($"  {i}");for(int c=0;c<s.chains;c++){var w=s.now[c*rows];var o=Vector3.ProjectOnPlane(s.aim[c*rows+rows-1]-s.anchor.position,u).normalized;Console.WriteLine($"   chain {c} looks {star.transform.InverseTransformDirection(o)}: "+string.Join("  ",Enumerable.Range(1,rows-1).Select(r=>{var d=s.now[c*rows+r]-w;return $"out {Vector3.Dot(d,o)*100:0} up {Vector3.Dot(d,u)*100:0} aside {Vector3.Dot(d,Vector3.Cross(u,o))*100:0}";})));}}
    foreach(int c in leg){var p=doll.now[c];float near=.12f,o=0;for(int k=0;k<n;k++){if(k%rows==0)continue;int q=Next(k);Panel_(p,s.now[k],s.now[q],s.now[k-1],sign,ref near,ref o);Panel_(p,s.now[q],s.now[q-1],s.now[k-1],sign,ref near,ref o);}
     if(o>.01f)often++;if(o>most){most=o;atPic=i;who=c;if(strict&&o>.02f)Console.WriteLine($"diagnostic {name} {way} {i} {o:0.0000}, tumble={star.RobeTumbling}, down={star.Downed}, going={star.Going.magnitude:0.00}");}}}
   runs++;worst=Mathf.Max(worst,most);sum+=(float)often/shots;bool ok=strict?most<.001f:(float)often/shots<10;if(!ok)bad++;
   Console.WriteLine($"{name}, {way}: out {most*100:0.0} cm at {atPic} ({doll.Holds(who).bone}), often {(float)often/shots:0.0} of {leg.Length}, hem {fast:0.0} m/s, jump {jump:0.0}, lowest {low*100:0} cm{(ok?" ok":" WRONG")}");}
  Console.WriteLine($"skirt {of}, {rate} a second: worst {worst*100:0.0} cm, outside on average {sum/Mathf.Max(1,runs):0.00} corners a picture, {bad} of {runs} WRONG; the cloth takes {took_*1000.0/System.Diagnostics.Stopwatch.Frequency/stepped_:0.000} ms a picture here");}
 /// how far p lies outside the piece of cloth abc, if that is the nearest one so far; a corner beside it, below the hem, is not through it
 static void Panel_(Vector3 p,Vector3 a,Vector3 b,Vector3 c,float sign,ref float near,ref float o){Vector3 u=b-a,v=c-a,w=p-a;float uu=Vector3.Dot(u,u),uv=Vector3.Dot(u,v),vv=Vector3.Dot(v,v),wu=Vector3.Dot(w,u),wv=Vector3.Dot(w,v),d=uu*vv-uv*uv;if(d<1e-12f)return;float s=Mathf.Clamp01((vv*wu-uv*wv)/d),t=Mathf.Clamp01((uu*wv-uv*wu)/d);if(s+t>1){float k=s+t;s/=k;t/=k;}
  var at=a+u*s+v*t;var off=p-at;float far=off.magnitude;if(far>=near)return;near=far;float side=Vector3.Dot(off,Vector3.Cross(u,v).normalized)*sign;o=side>.85f*far?side:0;}
}
